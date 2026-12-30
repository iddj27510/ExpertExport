using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Microsoft.Data.Sqlite;

namespace InventorExport.Core.History;

public sealed class SessionHistoryStore
{
    private const int CurrentSchemaVersion = 1;
    private readonly object _sync = new object();
    private readonly SessionHistoryOptions _options;
    private readonly Func<DateTimeOffset> _utcNow;

    public SessionHistoryStore(SessionHistoryOptions? options = null, Func<DateTimeOffset>? utcNow = null)
    {
        _options = options ?? new SessionHistoryOptions();
        _utcNow = utcNow ?? (() => DateTimeOffset.UtcNow);
    }

    public string DatabasePath => _options.DatabasePath;

    public void Record(SessionHistoryRecord record)
    {
        ValidateRecord(record);
        lock (_sync)
        {
            EnsureParentDirectory();
            using var connection = OpenConnection();
            EnsureSchema(connection);
            using var transaction = connection.BeginTransaction();
            using (var command = connection.CreateCommand())
            {
                command.Transaction = transaction;
                command.CommandText = @"INSERT INTO Sessions
(Id, StartedUtc, EndedUtc, AppVersion, InventorVersion, CandidateCount, SelectedCount, ExportedCount, VerifiedCount, SkippedCount, FailedCount, Cancelled, Summary)
VALUES
($id, $started, $ended, $app, $inventor, $candidates, $selected, $exported, $verified, $skipped, $failed, $cancelled, $summary);";
                AddSessionParameters(command, record.Session);
                command.ExecuteNonQuery();
            }
            foreach (var output in record.Outputs)
            {
                using var command = connection.CreateCommand();
                command.Transaction = transaction;
                command.CommandText = @"INSERT INTO Outputs
(SessionId, Ordinal, SourcePath, OutputPath, ExportStatus, VerifyStatus)
VALUES
($id, $ordinal, $source, $output, $exportStatus, $verifyStatus);";
                command.Parameters.AddWithValue("$id", record.Session.Id);
                command.Parameters.AddWithValue("$ordinal", output.Ordinal);
                command.Parameters.AddWithValue("$source", output.SourcePath ?? string.Empty);
                command.Parameters.AddWithValue("$output", output.OutputPath ?? string.Empty);
                command.Parameters.AddWithValue("$exportStatus", output.ExportStatus ?? string.Empty);
                command.Parameters.AddWithValue("$verifyStatus", output.VerifyStatus ?? string.Empty);
                command.ExecuteNonQuery();
            }
            PruneCore(connection, transaction, _utcNow());
            transaction.Commit();
        }
    }

    public IReadOnlyList<SessionHistoryRecord> GetRecent(int limit = 100)
    {
        if (limit <= 0) throw new ArgumentOutOfRangeException(nameof(limit));
        if (!File.Exists(DatabasePath)) return Array.Empty<SessionHistoryRecord>();
        lock (_sync)
        {
            using var connection = OpenConnection();
            EnsureSchema(connection);
            var ids = new List<string>();
            using (var command = connection.CreateCommand())
            {
                command.CommandText = "SELECT Id FROM Sessions ORDER BY EndedUtc DESC, Id DESC LIMIT $limit;";
                command.Parameters.AddWithValue("$limit", limit);
                using var reader = command.ExecuteReader();
                while (reader.Read()) ids.Add(reader.GetString(0));
            }
            var records = new List<SessionHistoryRecord>(ids.Count);
            foreach (var id in ids)
            {
                var record = ReadRecordCore(connection, id);
                if (record is not null) records.Add(record);
            }
            return records;
        }
    }

    public SessionHistoryRecord? Get(string id)
    {
        if (string.IsNullOrWhiteSpace(id)) return null;
        if (!File.Exists(DatabasePath)) return null;
        lock (_sync)
        {
            using var connection = OpenConnection();
            EnsureSchema(connection);
            return ReadRecordCore(connection, id);
        }
    }

    public bool Delete(string id)
    {
        if (string.IsNullOrWhiteSpace(id) || !File.Exists(DatabasePath)) return false;
        lock (_sync)
        {
            using var connection = OpenConnection();
            EnsureSchema(connection);
            using var transaction = connection.BeginTransaction();
            using (var command = connection.CreateCommand())
            {
                command.Transaction = transaction;
                command.CommandText = "DELETE FROM Outputs WHERE SessionId = $id;";
                command.Parameters.AddWithValue("$id", id);
                command.ExecuteNonQuery();
            }
            int affected;
            using (var command = connection.CreateCommand())
            {
                command.Transaction = transaction;
                command.CommandText = "DELETE FROM Sessions WHERE Id = $id;";
                command.Parameters.AddWithValue("$id", id);
                affected = command.ExecuteNonQuery();
            }
            transaction.Commit();
            return affected > 0;
        }
    }

    public void DeleteAll()
    {
        if (!File.Exists(DatabasePath)) return;
        lock (_sync)
        {
            using var connection = OpenConnection();
            EnsureSchema(connection);
            using var transaction = connection.BeginTransaction();
            using (var command = connection.CreateCommand())
            {
                command.Transaction = transaction;
                command.CommandText = "DELETE FROM Outputs; DELETE FROM Sessions;";
                command.ExecuteNonQuery();
            }
            transaction.Commit();
        }
    }

    public void Prune()
    {
        if (!File.Exists(DatabasePath)) return;
        lock (_sync)
        {
            using var connection = OpenConnection();
            EnsureSchema(connection);
            using var transaction = connection.BeginTransaction();
            PruneCore(connection, transaction, _utcNow());
            transaction.Commit();
        }
    }

    public SessionHistoryExport ExportAll()
    {
        return new SessionHistoryExport
        {
            ExportedUtc = _utcNow(),
            Records = GetRecent(int.MaxValue)
        };
    }

    public void BackupDatabase(string path)
    {
        if (string.IsNullOrWhiteSpace(path)) throw new ArgumentException("Backup path is required.", nameof(path));
        var fullPath = Path.GetFullPath(path);
        if (File.Exists(fullPath)) throw new IOException("Backup file already exists.");
        var directory = Path.GetDirectoryName(fullPath);
        if (!string.IsNullOrEmpty(directory)) Directory.CreateDirectory(directory);
        lock (_sync)
        {
            using var source = OpenConnection();
            EnsureSchema(source);
            using var destination = new SqliteConnection(new SqliteConnectionStringBuilder
            {
                DataSource = fullPath,
                Mode = SqliteOpenMode.ReadWriteCreate,
                Pooling = false
            }.ToString());
            destination.Open();
            source.BackupDatabase(destination);
        }
    }

    public string RestoreDatabase(string path)
    {
        if (string.IsNullOrWhiteSpace(path)) throw new ArgumentException("Restore path is required.", nameof(path));
        var sourcePath = Path.GetFullPath(path);
        if (!File.Exists(sourcePath)) throw new FileNotFoundException("History backup was not found.", sourcePath);
        if (string.Equals(sourcePath, Path.GetFullPath(DatabasePath), StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Restore source must be a backup file, not the active database.");
        ValidateDatabase(sourcePath);
        var directory = Path.GetDirectoryName(Path.GetFullPath(DatabasePath));
        if (!string.IsNullOrEmpty(directory)) Directory.CreateDirectory(directory);
        var tempPath = DatabasePath + ".restore-" + Guid.NewGuid().ToString("N");
        string? safetyPath = null;
        try
        {
            File.Copy(sourcePath, tempPath, false);
            ValidateDatabase(tempPath);
            lock (_sync)
            {
                if (File.Exists(DatabasePath))
                {
                    safetyPath = DatabasePath + ".before-restore-" + DateTime.UtcNow.ToString("yyyyMMdd-HHmmss-fff") + "-" + Guid.NewGuid().ToString("N");
                    File.Copy(DatabasePath, safetyPath, false);
                    File.Replace(tempPath, DatabasePath, null);
                }
                else
                {
                    File.Move(tempPath, DatabasePath);
                }
                foreach (var suffix in new[] { "-wal", "-shm" })
                {
                    var sidecar = DatabasePath + suffix;
                    if (File.Exists(sidecar)) File.Delete(sidecar);
                }
            }
            return safetyPath ?? string.Empty;
        }
        finally
        {
            if (File.Exists(tempPath)) File.Delete(tempPath);
        }
    }

    private static void ValidateDatabase(string path)
    {
        using var connection = new SqliteConnection(new SqliteConnectionStringBuilder
        {
            DataSource = path,
            Mode = SqliteOpenMode.ReadOnly,
            Pooling = false
        }.ToString());
        connection.Open();
        int version;
        using (var command = connection.CreateCommand())
        {
            command.CommandText = "PRAGMA user_version;";
            version = Convert.ToInt32(command.ExecuteScalar() ?? 0, CultureInfo.InvariantCulture);
        }
        if (version != CurrentSchemaVersion)
            throw new NotSupportedException($"History backup schema {version} is not supported.");
        using (var command = connection.CreateCommand())
        {
            command.CommandText = "SELECT COUNT(*) FROM sqlite_master WHERE type='table' AND name IN ('Sessions','Outputs');";
            if (Convert.ToInt32(command.ExecuteScalar(), CultureInfo.InvariantCulture) != 2)
                throw new InvalidDataException("Backup does not contain the Expert Export history schema.");
        }
    }
    private SqliteConnection OpenConnection()
    {
        var builder = new SqliteConnectionStringBuilder
        {
            DataSource = DatabasePath,
            Mode = SqliteOpenMode.ReadWriteCreate,
            Pooling = false
        };
        var connection = new SqliteConnection(builder.ToString());
        connection.Open();
        using (var command = connection.CreateCommand())
        {
            command.CommandText = $"PRAGMA busy_timeout={RuntimeDefaults.SessionHistoryBusyTimeoutMilliseconds}; PRAGMA foreign_keys=ON;";
            command.ExecuteNonQuery();
        }
        return connection;
    }

    private static void EnsureSchema(SqliteConnection connection)
    {
        int version;
        using (var command = connection.CreateCommand())
        {
            command.CommandText = "PRAGMA user_version;";
            version = Convert.ToInt32(command.ExecuteScalar() ?? 0, CultureInfo.InvariantCulture);
        }
        if (version > CurrentSchemaVersion)
            throw new NotSupportedException($"Session history schema {version} is newer than supported schema {CurrentSchemaVersion}.");
        if (version == CurrentSchemaVersion) return;

        // Serialize first-run schema creation across processes.
        using var transaction = connection.BeginTransaction(deferred: false);
        using (var command = connection.CreateCommand())
        {
            command.Transaction = transaction;
            command.CommandText = @"
CREATE TABLE IF NOT EXISTS Sessions (
    Id TEXT PRIMARY KEY,
    StartedUtc TEXT NOT NULL,
    EndedUtc TEXT NOT NULL,
    AppVersion TEXT NOT NULL,
    InventorVersion INTEGER NOT NULL,
    CandidateCount INTEGER NOT NULL,
    SelectedCount INTEGER NOT NULL,
    ExportedCount INTEGER NOT NULL,
    VerifiedCount INTEGER NOT NULL,
    SkippedCount INTEGER NOT NULL,
    FailedCount INTEGER NOT NULL,
    Cancelled INTEGER NOT NULL,
    Summary TEXT NOT NULL
);
CREATE TABLE IF NOT EXISTS Outputs (
    SessionId TEXT NOT NULL,
    Ordinal INTEGER NOT NULL,
    SourcePath TEXT NOT NULL,
    OutputPath TEXT NOT NULL,
    ExportStatus TEXT NOT NULL,
    VerifyStatus TEXT NOT NULL,
    PRIMARY KEY (SessionId, Ordinal),
    FOREIGN KEY (SessionId) REFERENCES Sessions(Id) ON DELETE CASCADE
);
CREATE INDEX IF NOT EXISTS IX_Sessions_EndedUtc ON Sessions(EndedUtc DESC);
PRAGMA user_version = 1;";
            command.ExecuteNonQuery();
        }
        transaction.Commit();
    }

    private void PruneCore(SqliteConnection connection, SqliteTransaction transaction, DateTimeOffset now)
    {
        var cutoff = now.AddDays(-(_options.RetentionDays - 1));
        using (var command = connection.CreateCommand())
        {
            command.Transaction = transaction;
            command.CommandText = "DELETE FROM Sessions WHERE EndedUtc < $cutoff;";
            command.Parameters.AddWithValue("$cutoff", FormatUtc(cutoff));
            command.ExecuteNonQuery();
        }
        using (var command = connection.CreateCommand())
        {
            command.Transaction = transaction;
            command.CommandText = @"DELETE FROM Sessions
WHERE Id NOT IN (SELECT Id FROM Sessions ORDER BY EndedUtc DESC, Id DESC LIMIT $limit);";
            command.Parameters.AddWithValue("$limit", _options.MaxSessions);
            command.ExecuteNonQuery();
        }
    }

    private static SessionHistoryRecord? ReadRecordCore(SqliteConnection connection, string id)
    {
        SessionHistoryEntry? session = null;
        using (var command = connection.CreateCommand())
        {
            command.CommandText = @"SELECT Id, StartedUtc, EndedUtc, AppVersion, InventorVersion, CandidateCount, SelectedCount,
ExportedCount, VerifiedCount, SkippedCount, FailedCount, Cancelled, Summary FROM Sessions WHERE Id = $id;";
            command.Parameters.AddWithValue("$id", id);
            using var reader = command.ExecuteReader();
            if (reader.Read())
            {
                session = new SessionHistoryEntry
                {
                    Id = reader.GetString(0),
                    StartedUtc = DateTimeOffset.Parse(reader.GetString(1), CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind),
                    EndedUtc = DateTimeOffset.Parse(reader.GetString(2), CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind),
                    AppVersion = reader.GetString(3),
                    InventorVersion = reader.GetInt32(4),
                    CandidateCount = reader.GetInt32(5),
                    SelectedCount = reader.GetInt32(6),
                    ExportedCount = reader.GetInt32(7),
                    VerifiedCount = reader.GetInt32(8),
                    SkippedCount = reader.GetInt32(9),
                    FailedCount = reader.GetInt32(10),
                    Cancelled = reader.GetInt64(11) != 0,
                    Summary = reader.GetString(12)
                };
            }
        }
        if (session is null) return null;

        var outputs = new List<SessionHistoryOutput>();
        using (var command = connection.CreateCommand())
        {
            command.CommandText = @"SELECT Ordinal, SourcePath, OutputPath, ExportStatus, VerifyStatus
FROM Outputs WHERE SessionId = $id ORDER BY Ordinal;";
            command.Parameters.AddWithValue("$id", id);
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                outputs.Add(new SessionHistoryOutput
                {
                    Ordinal = reader.GetInt32(0),
                    SourcePath = reader.GetString(1),
                    OutputPath = reader.GetString(2),
                    ExportStatus = reader.GetString(3),
                    VerifyStatus = reader.GetString(4)
                });
            }
        }
        return new SessionHistoryRecord { Session = session, Outputs = outputs };
    }

    private static void AddSessionParameters(SqliteCommand command, SessionHistoryEntry session)
    {
        command.Parameters.AddWithValue("$id", session.Id);
        command.Parameters.AddWithValue("$started", FormatUtc(session.StartedUtc));
        command.Parameters.AddWithValue("$ended", FormatUtc(session.EndedUtc));
        command.Parameters.AddWithValue("$app", session.AppVersion ?? string.Empty);
        command.Parameters.AddWithValue("$inventor", session.InventorVersion);
        command.Parameters.AddWithValue("$candidates", session.CandidateCount);
        command.Parameters.AddWithValue("$selected", session.SelectedCount);
        command.Parameters.AddWithValue("$exported", session.ExportedCount);
        command.Parameters.AddWithValue("$verified", session.VerifiedCount);
        command.Parameters.AddWithValue("$skipped", session.SkippedCount);
        command.Parameters.AddWithValue("$failed", session.FailedCount);
        command.Parameters.AddWithValue("$cancelled", session.Cancelled ? 1 : 0);
        command.Parameters.AddWithValue("$summary", session.Summary ?? string.Empty);
    }

    private static string FormatUtc(DateTimeOffset value) => value.ToUniversalTime().ToString("O", CultureInfo.InvariantCulture);

    private static void ValidateRecord(SessionHistoryRecord record)
    {
        if (record is null) throw new ArgumentNullException(nameof(record));
        if (record.Session is null) throw new ArgumentException("Session is required.", nameof(record));
        if (string.IsNullOrWhiteSpace(record.Session.Id)) throw new ArgumentException("Session id is required.", nameof(record));
        if (record.Session.EndedUtc < record.Session.StartedUtc) throw new ArgumentException("Session end cannot precede start.", nameof(record));
        if (record.Outputs is null) throw new ArgumentException("Outputs collection is required.", nameof(record));
        var ordinals = new HashSet<int>();
        foreach (var output in record.Outputs)
        {
            if (output is null) throw new ArgumentException("Output rows cannot be null.", nameof(record));
            if (output.Ordinal < 0 || !ordinals.Add(output.Ordinal)) throw new ArgumentException("Output ordinals must be unique and non-negative.", nameof(record));
        }
    }

    private void EnsureParentDirectory()
    {
        var directory = Path.GetDirectoryName(DatabasePath);
        if (!string.IsNullOrEmpty(directory)) Directory.CreateDirectory(directory);
    }
}
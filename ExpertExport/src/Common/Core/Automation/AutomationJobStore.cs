using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Microsoft.Data.Sqlite;
using InventorExport.Core;
using InventorExport.Core.Platform;

namespace InventorExport.Core.Automation;

/// <summary>Cross-process local automation inbox. The CLI and add-in share one SQLite store.</summary>
public sealed class AutomationJobStore
{
    private const string Columns = "Id, IdempotencyKey, SourcePath, DisplayName, OccurrencePath, ScopeRoot, OutputFolder, OutputLayout, FileNameTemplate, Format, CollisionMode, DxfVersion, KeepFlatPattern, OuterProfileLayer, InteriorProfilesLayer, ModelState, AutomationProfileId, DeliveryMode, PackageName, DeliveryGroupId, Status, Attempts, LastError, LastOutputPath, VerifyStatus, VerifyMessage, CreatedUtc, UpdatedUtc, TargetLengthUnit";
    private readonly string _path;

    public static event Action? WorkAvailable;

    public AutomationJobStore(string? path = null)
    {
        var automationOverride = Environment.GetEnvironmentVariable("EXPERTEXPORT_AUTOMATION_DB");
        var queueOverride = Environment.GetEnvironmentVariable("EXPERTEXPORT_QUEUE_PATH");
        var configuredPath = !string.IsNullOrWhiteSpace(queueOverride)
            ? Path.ChangeExtension(queueOverride, ".db")
            : automationOverride;
        _path = SafePath.GetFullPath(path ?? (string.IsNullOrWhiteSpace(configuredPath)
            ? ApplicationPaths.AutomationJobsDatabaseFilePath
            : configuredPath));
    }

    public string FilePath => _path;

    public string Submit(AutomationJobRequest request)
    {
        if (request is null) throw new ArgumentNullException(nameof(request));
        var source = NormalizePath(request.SourcePath, "SourcePath", false);
        var output = NormalizePath(request.OutputFolder, "OutputFolder", true);
        if (source.Length == 0) throw new ArgumentException("SourcePath is required.", nameof(request));
        if (output.Length == 0) throw new ArgumentException("OutputFolder is required.", nameof(request));
        var id = Guid.NewGuid().ToString("N");
        var now = DateTimeOffset.UtcNow;
        var key = (request.IdempotencyKey ?? string.Empty).Trim();
        var normalizedFormat = request.Format?.Trim().ToUpperInvariant();
        var format = normalizedFormat switch
        {
            "STEP" or "STEP AP214" => "STEP",
            "PDF" => "PDF",
            "STL" => "STL",
            _ => "DXF"
        };
        var targetLengthUnit = string.IsNullOrWhiteSpace(request.TargetLengthUnit) ? "Document units" : request.TargetLengthUnit.Trim();
        if (targetLengthUnit is not ("Document units" or "Millimeter" or "Centimeter" or "Meter" or "Inch" or "Foot"))
            throw new ArgumentException("Target length unit is not supported.", nameof(request));
        var collision = string.Equals(request.CollisionMode?.Trim(), "SKIP", StringComparison.OrdinalIgnoreCase)
            ? "SKIP" : "VERSION";
        var template = string.IsNullOrWhiteSpace(request.FileNameTemplate) ? "{doc:Name}" : request.FileNameTemplate.Trim();

        using var connection = OpenConnection();
        using var transaction = connection.BeginTransaction(deferred: false);
        if (key.Length > 0)
        {
            using var find = connection.CreateCommand();
            find.Transaction = transaction;
            find.CommandText = "SELECT Id FROM AutomationJobs WHERE IdempotencyKey = $key LIMIT 1;";
            find.Parameters.AddWithValue("$key", key);
            var existing = find.ExecuteScalar() as string;
            if (existing is not null)
            {
                transaction.Commit();
                return existing;
            }
        }

        using var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = @"
INSERT INTO AutomationJobs
(Id, IdempotencyKey, SourcePath, DisplayName, OccurrencePath, ScopeRoot, OutputFolder, OutputLayout, FileNameTemplate, Format, CollisionMode, DxfVersion, KeepFlatPattern, OuterProfileLayer, InteriorProfilesLayer, ModelState, AutomationProfileId, DeliveryMode, PackageName, DeliveryGroupId, Status, Attempts, LastError, LastOutputPath, VerifyStatus, VerifyMessage, CreatedUtc, UpdatedUtc, TargetLengthUnit)
VALUES
($id, $key, $source, $display, $occurrence, $scope, $output, $layout, $template, $format, $collision, $dxf, $keep, $outer, $inner, $state, $profile, $delivery, $package, $group, $status, 0, '', '', 'Not verified', '', $created, $updated, $unit)
ON CONFLICT DO NOTHING;";
        command.Parameters.AddWithValue("$id", id);
        command.Parameters.AddWithValue("$key", key);
        command.Parameters.AddWithValue("$source", source);
        command.Parameters.AddWithValue("$display", request.DisplayName ?? string.Empty);
        command.Parameters.AddWithValue("$occurrence", request.OccurrencePath ?? string.Empty);
        command.Parameters.AddWithValue("$scope", request.ScopeRoot ?? string.Empty);
        command.Parameters.AddWithValue("$output", output);
        command.Parameters.AddWithValue("$layout", string.IsNullOrWhiteSpace(request.OutputLayout) ? "Flat" : request.OutputLayout.Trim());
        command.Parameters.AddWithValue("$template", template);
        command.Parameters.AddWithValue("$format", format);
        command.Parameters.AddWithValue("$unit", targetLengthUnit);
        command.Parameters.AddWithValue("$collision", collision);
        command.Parameters.AddWithValue("$dxf", string.IsNullOrWhiteSpace(request.DxfVersion) ? "2018" : request.DxfVersion.Trim());
        command.Parameters.AddWithValue("$keep", request.KeepFlatPattern ? 1 : 0);
        command.Parameters.AddWithValue("$outer", string.IsNullOrWhiteSpace(request.OuterProfileLayer) ? "0" : request.OuterProfileLayer.Trim());
        command.Parameters.AddWithValue("$inner", string.IsNullOrWhiteSpace(request.InteriorProfilesLayer) ? "0" : request.InteriorProfilesLayer.Trim());
        command.Parameters.AddWithValue("$state", request.ModelState ?? string.Empty);
        command.Parameters.AddWithValue("$profile", request.AutomationProfileId ?? string.Empty);
        command.Parameters.AddWithValue("$delivery", string.IsNullOrWhiteSpace(request.DeliveryMode) ? "NONE" : request.DeliveryMode.Trim().ToUpperInvariant());
        command.Parameters.AddWithValue("$package", request.PackageName ?? string.Empty);
        command.Parameters.AddWithValue("$group", request.DeliveryGroupId ?? string.Empty);
        command.Parameters.AddWithValue("$status", AutomationJobStatuses.Pending);
        command.Parameters.AddWithValue("$created", now.ToString("O", CultureInfo.InvariantCulture));
        command.Parameters.AddWithValue("$updated", now.ToString("O", CultureInfo.InvariantCulture));
        if (command.ExecuteNonQuery() == 0)
        {
            using var existing = connection.CreateCommand();
            existing.Transaction = transaction;
            existing.CommandText = "SELECT Id FROM AutomationJobs WHERE IdempotencyKey = $key LIMIT 1;";
            existing.Parameters.AddWithValue("$key", key);
            var existingId = existing.ExecuteScalar() as string;
            transaction.Commit();
            return existingId ?? throw new InvalidOperationException("The automation job could not be inserted and no existing idempotent job was found.");
        }
        transaction.Commit();
        WorkAvailable?.Invoke();
        return id;
    }

    public AutomationJob? Get(string id)
    {
        if (string.IsNullOrWhiteSpace(id)) return null;
        using var connection = OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = $"SELECT {Columns} FROM AutomationJobs WHERE Id = $id LIMIT 1;";
        command.Parameters.AddWithValue("$id", id);
        using var reader = command.ExecuteReader();
        return reader.Read() ? ReadJob(reader) : null;
    }

    public IReadOnlyList<AutomationJob> GetRecent(int limit = RuntimeDefaults.AutomationDefaultRecentJobLimit)
    {
        if (limit < 1) limit = 1;
        if (limit > RuntimeDefaults.AutomationMaxRecentJobLimit) limit = RuntimeDefaults.AutomationMaxRecentJobLimit;
        using var connection = OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = $"SELECT {Columns} FROM AutomationJobs ORDER BY CreatedUtc LIMIT $limit;";
        command.Parameters.AddWithValue("$limit", limit);
        using var reader = command.ExecuteReader();
        var jobs = new List<AutomationJob>();
        while (reader.Read()) jobs.Add(ReadJob(reader));
        return jobs;
    }

    public IReadOnlyDictionary<string, int> GetStatusCounts()
    {
        using var connection = OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT Status, COUNT(*) FROM AutomationJobs GROUP BY Status;";
        using var reader = command.ExecuteReader();
        var counts = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        while (reader.Read())
        {
            var status = reader.GetString(0);
            counts[status] = reader.GetInt32(1);
        }
        return counts;
    }

    public AutomationJob? ClaimNext() => Claim(null);

    public AutomationJob? Claim(string? id)
    {
        using var connection = OpenConnection();
        using var transaction = connection.BeginTransaction(deferred: false);
        AutomationJob? job;
        using (var select = connection.CreateCommand())
        {
            select.Transaction = transaction;
            select.CommandText = string.IsNullOrWhiteSpace(id)
                ? $"SELECT {Columns} FROM AutomationJobs WHERE Status = 'Pending' ORDER BY CreatedUtc LIMIT 1;"
                : $"SELECT {Columns} FROM AutomationJobs WHERE Id = $id AND Status = 'Pending' LIMIT 1;";
            if (!string.IsNullOrWhiteSpace(id)) select.Parameters.AddWithValue("$id", id);
            using var reader = select.ExecuteReader();
            if (!reader.Read()) return null;
            job = ReadJob(reader);
        }
        try
        {
            // SEC-06: revalidate queue paths when the worker claims the job.
            NormalizePath(job.SourcePath, "SourcePath", false);
            NormalizePath(job.OutputFolder, "OutputFolder", true);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidOperationException or ArgumentException or System.Security.SecurityException)
        {
            using var fail = connection.CreateCommand();
            fail.Transaction = transaction;
            fail.CommandText = "UPDATE AutomationJobs SET Status = 'Failed', LastError = 'Path validation failed before processing.', UpdatedUtc = $updated WHERE Id = $id;";
            fail.Parameters.AddWithValue("$updated", DateTimeOffset.UtcNow.ToString("O", CultureInfo.InvariantCulture));
            fail.Parameters.AddWithValue("$id", job.Id);
            fail.ExecuteNonQuery();
            transaction.Commit();
            return null;
        }
        var now = DateTimeOffset.UtcNow;
        using (var update = connection.CreateCommand())
        {
            update.Transaction = transaction;
            update.CommandText = "UPDATE AutomationJobs SET Status = 'Processing', Attempts = Attempts + 1, UpdatedUtc = $updated WHERE Id = $id AND Status = 'Pending';";
            update.Parameters.AddWithValue("$updated", now.ToString("O", CultureInfo.InvariantCulture));
            update.Parameters.AddWithValue("$id", job.Id);
            if (update.ExecuteNonQuery() != 1) return null;
        }
        transaction.Commit();
        job.Status = AutomationJobStatuses.Processing;
        job.Attempts++;
        job.UpdatedUtc = now;
        return job;
    }

    public bool RequestCancel(string id)
    {
        if (string.IsNullOrWhiteSpace(id)) return false;
        using var connection = OpenConnection();
        using var transaction = connection.BeginTransaction(deferred: false);
        using var select = connection.CreateCommand();
        select.Transaction = transaction;
        select.CommandText = "SELECT Status FROM AutomationJobs WHERE Id = $id;";
        select.Parameters.AddWithValue("$id", id);
        var status = select.ExecuteScalar() as string;
        if (status is null) return false;
        if (status == AutomationJobStatuses.Cancelled || status == AutomationJobStatuses.CancelRequested)
        {
            transaction.Commit();
            return true;
        }
        if (status != AutomationJobStatuses.Pending && status != AutomationJobStatuses.Processing) return false;
        var next = status == AutomationJobStatuses.Pending ? AutomationJobStatuses.Cancelled : AutomationJobStatuses.CancelRequested;
        using var update = connection.CreateCommand();
        update.Transaction = transaction;
        update.CommandText = "UPDATE AutomationJobs SET Status = $status, UpdatedUtc = $updated WHERE Id = $id;";
        update.Parameters.AddWithValue("$status", next);
        update.Parameters.AddWithValue("$updated", DateTimeOffset.UtcNow.ToString("O", CultureInfo.InvariantCulture));
        update.Parameters.AddWithValue("$id", id);
        update.ExecuteNonQuery();
        transaction.Commit();
        return true;
    }

    public int RecoverInterrupted()
    {
        using var connection = OpenConnection();
        using var transaction = connection.BeginTransaction(deferred: false);
        var now = DateTimeOffset.UtcNow.ToString("O", CultureInfo.InvariantCulture);
        var recovered = 0;
        using (var command = connection.CreateCommand())
        {
            command.Transaction = transaction;
            command.CommandText = "UPDATE AutomationJobs SET Status = 'Failed', LastError = 'Interrupted before completion; recovered at add-in startup.', UpdatedUtc = $updated WHERE Status = 'Processing';";
            command.Parameters.AddWithValue("$updated", now);
            recovered += command.ExecuteNonQuery();
        }
        using (var command = connection.CreateCommand())
        {
            command.Transaction = transaction;
            command.CommandText = "UPDATE AutomationJobs SET Status = 'Cancelled', LastError = 'Cancelled after interrupted worker.', UpdatedUtc = $updated WHERE Status = 'CancelRequested';";
            command.Parameters.AddWithValue("$updated", now);
            recovered += command.ExecuteNonQuery();
        }
        transaction.Commit();
        return recovered;
    }

    public bool MarkSucceeded(string id, string outputPath) => UpdateResult(id, AutomationJobStatuses.Succeeded, string.Empty, outputPath);

    public bool MarkFailed(string id, string error) => UpdateResult(id, AutomationJobStatuses.Failed, error ?? string.Empty, null);

    public bool MarkVerificationFailed(string id, string outputPath, string error) =>
        UpdateResult(id, AutomationJobStatuses.Failed, error ?? string.Empty, outputPath);

    public bool MarkCancelled(string id, string? outputPath = null) => UpdateResult(id, AutomationJobStatuses.Cancelled, "Cancelled by user.", outputPath, preserveOutput: true);

    public bool MarkVerified(string id, bool success, string message)
    {
        using var connection = OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "UPDATE AutomationJobs SET VerifyStatus = $status, VerifyMessage = $message, UpdatedUtc = $updated WHERE Id = $id;";
        command.Parameters.AddWithValue("$status", success ? "Passed" : "Failed");
        command.Parameters.AddWithValue("$message", message ?? string.Empty);
        command.Parameters.AddWithValue("$updated", DateTimeOffset.UtcNow.ToString("O", CultureInfo.InvariantCulture));
        command.Parameters.AddWithValue("$id", id);
        return command.ExecuteNonQuery() == 1;
    }

    public int RetryFailed()
    {
        using var connection = OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "UPDATE AutomationJobs SET Status = 'Pending', LastError = '', UpdatedUtc = $updated WHERE Status = 'Failed';";
        command.Parameters.AddWithValue("$updated", DateTimeOffset.UtcNow.ToString("O", CultureInfo.InvariantCulture));
        var count = command.ExecuteNonQuery();
        if (count > 0) WorkAvailable?.Invoke();
        return count;
    }

    public bool Remove(string id)
    {
        if (string.IsNullOrWhiteSpace(id)) return false;
        using var connection = OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM AutomationJobs WHERE Id = $id AND Status <> 'Processing';";
        command.Parameters.AddWithValue("$id", id);
        return command.ExecuteNonQuery() == 1;
    }

    public int ClearCompleted()
    {
        using var connection = OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM AutomationJobs WHERE Status IN ('Succeeded', 'Failed', 'Cancelled');";
        return command.ExecuteNonQuery();
    }

    private bool UpdateResult(string id, string status, string error, string? outputPath, bool preserveOutput = false)
    {
        using var connection = OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = preserveOutput
            ? "UPDATE AutomationJobs SET Status = $status, LastError = $error, LastOutputPath = CASE WHEN $output = '' THEN LastOutputPath ELSE $output END, UpdatedUtc = $updated WHERE Id = $id;"
            : "UPDATE AutomationJobs SET Status = $status, LastError = $error, LastOutputPath = $output, UpdatedUtc = $updated WHERE Id = $id;";
        command.Parameters.AddWithValue("$status", status);
        command.Parameters.AddWithValue("$error", error);
        command.Parameters.AddWithValue("$output", outputPath ?? string.Empty);
        command.Parameters.AddWithValue("$updated", DateTimeOffset.UtcNow.ToString("O", CultureInfo.InvariantCulture));
        command.Parameters.AddWithValue("$id", id);
        return command.ExecuteNonQuery() == 1;
    }

    private SqliteConnection OpenConnection()
    {
        SafePath.AssertNoReparsePoint(_path);
        var directory = Path.GetDirectoryName(_path);
        if (!string.IsNullOrEmpty(directory)) SafePath.EnsureDirectory(directory, create: true);
        var connection = new SqliteConnection(new SqliteConnectionStringBuilder
        {
            DataSource = _path,
            Mode = SqliteOpenMode.ReadWriteCreate,
            DefaultTimeout = RuntimeDefaults.AutomationBusyTimeoutMilliseconds / 1000,
            Pooling = false
        }.ToString());
        connection.Open();
        using (var pragma = connection.CreateCommand())
        {
            pragma.CommandText = $"PRAGMA journal_mode=WAL; PRAGMA busy_timeout={RuntimeDefaults.AutomationBusyTimeoutMilliseconds};";
            pragma.ExecuteNonQuery();
        }
        EnsureSchema(connection);
        return connection;
    }

    private static void EnsureSchema(SqliteConnection connection)
    {
        using var command = connection.CreateCommand();
        command.CommandText = @"
CREATE TABLE IF NOT EXISTS AutomationJobs
(
    Id TEXT PRIMARY KEY,
    IdempotencyKey TEXT NOT NULL DEFAULT '',
    SourcePath TEXT NOT NULL,
    DisplayName TEXT NOT NULL DEFAULT '',
    OccurrencePath TEXT NOT NULL DEFAULT '',
    ScopeRoot TEXT NOT NULL DEFAULT '',
    OutputFolder TEXT NOT NULL,
    OutputLayout TEXT NOT NULL DEFAULT 'Flat',
    FileNameTemplate TEXT NOT NULL,
    Format TEXT NOT NULL,
    CollisionMode TEXT NOT NULL,
    DxfVersion TEXT NOT NULL,
    KeepFlatPattern INTEGER NOT NULL,
    OuterProfileLayer TEXT NOT NULL,
    InteriorProfilesLayer TEXT NOT NULL,
    ModelState TEXT NOT NULL,
    AutomationProfileId TEXT NOT NULL,
    DeliveryMode TEXT NOT NULL,
    PackageName TEXT NOT NULL,
    DeliveryGroupId TEXT NOT NULL,
    Status TEXT NOT NULL,
    Attempts INTEGER NOT NULL,
    LastError TEXT NOT NULL,
    LastOutputPath TEXT NOT NULL,
    VerifyStatus TEXT NOT NULL,
    VerifyMessage TEXT NOT NULL,
    CreatedUtc TEXT NOT NULL,
    UpdatedUtc TEXT NOT NULL,
    TargetLengthUnit TEXT NOT NULL DEFAULT 'Document units'
);
CREATE UNIQUE INDEX IF NOT EXISTS UX_AutomationJobs_IdempotencyKey
ON AutomationJobs(IdempotencyKey) WHERE IdempotencyKey <> '';
CREATE INDEX IF NOT EXISTS IX_AutomationJobs_Status_Created
ON AutomationJobs(Status, CreatedUtc);";
        command.ExecuteNonQuery();

        var columns = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        using (var pragma = connection.CreateCommand())
        {
            pragma.CommandText = "PRAGMA table_info(AutomationJobs);";
            using var reader = pragma.ExecuteReader();
            while (reader.Read()) columns.Add(reader.GetString(1));
        }
        AddColumnIfMissing(connection, columns, "DisplayName", "TEXT NOT NULL DEFAULT ''");
        AddColumnIfMissing(connection, columns, "OccurrencePath", "TEXT NOT NULL DEFAULT ''");
        AddColumnIfMissing(connection, columns, "ScopeRoot", "TEXT NOT NULL DEFAULT ''");
        AddColumnIfMissing(connection, columns, "OutputLayout", "TEXT NOT NULL DEFAULT 'Flat'");
        AddColumnIfMissing(connection, columns, "TargetLengthUnit", "TEXT NOT NULL DEFAULT 'Document units'");
    }

    private static void AddColumnIfMissing(SqliteConnection connection, HashSet<string> columns, string name, string definition)
    {
        if (columns.Contains(name)) return;
        using var command = connection.CreateCommand();
        command.CommandText = $"ALTER TABLE AutomationJobs ADD COLUMN {name} {definition};";
        command.ExecuteNonQuery();
        columns.Add(name);
    }

    private static AutomationJob ReadJob(SqliteDataReader reader)
    {
        return new AutomationJob
        {
            Id = reader.GetString(0),
            IdempotencyKey = reader.GetString(1),
            SourcePath = reader.GetString(2),
            DisplayName = reader.GetString(3),
            OccurrencePath = reader.GetString(4),
            ScopeRoot = reader.GetString(5),
            OutputFolder = reader.GetString(6),
            OutputLayout = reader.GetString(7),
            FileNameTemplate = reader.GetString(8),
            Format = reader.GetString(9),
            CollisionMode = reader.GetString(10),
            DxfVersion = reader.GetString(11),
            KeepFlatPattern = reader.GetInt64(12) != 0,
            OuterProfileLayer = reader.GetString(13),
            InteriorProfilesLayer = reader.GetString(14),
            ModelState = reader.GetString(15),
            AutomationProfileId = reader.GetString(16),
            DeliveryMode = reader.GetString(17),
            PackageName = reader.GetString(18),
            DeliveryGroupId = reader.GetString(19),
            Status = reader.GetString(20),
            Attempts = reader.GetInt32(21),
            LastError = reader.GetString(22),
            LastOutputPath = reader.GetString(23),
            VerifyStatus = reader.GetString(24),
            VerifyMessage = reader.GetString(25),
            CreatedUtc = DateTimeOffset.Parse(reader.GetString(26), CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind),
            UpdatedUtc = DateTimeOffset.Parse(reader.GetString(27), CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind),
            TargetLengthUnit = reader.GetString(28)
        };
    }

    private static string NormalizePath(string? value, string parameterName, bool folder)
    {
        if (value is null) return string.Empty;
        var trimmed = value.Trim();
        if (trimmed.Length == 0) return string.Empty;
        try
        {
            var full = SafePath.GetFullPath(trimmed.Trim('"'));
            SafePath.AssertNoReparsePoint(full);
            if (!folder) return full;
            var normalized = full.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
            return normalized.Length == 2 && normalized[1] == ':' ? full : normalized;
        }
        catch (Exception ex) when (ex is ArgumentException or NotSupportedException or PathTooLongException)
        {
            throw new ArgumentException($"{parameterName} is not a valid path.", parameterName, ex);
        }
    }
}

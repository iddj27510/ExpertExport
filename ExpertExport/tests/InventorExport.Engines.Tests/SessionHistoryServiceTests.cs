using System;
using System.IO;
using System.Linq;
using InventorExport.Core;
using InventorExport.Core.History;
using Microsoft.Data.Sqlite;
using Xunit;

namespace InventorExport.Engines.Tests;

public sealed class SessionHistoryServiceTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), "ExpertExport-History-Tests", Guid.NewGuid().ToString("N"));
    private readonly DateTimeOffset _now = new(2026, 12, 15, 12, 0, 0, TimeSpan.Zero);

    [Fact]
    public void ImplementedFeatureCanRecordAndReadSession()
    {
        var service = CreateService();
        var result = service.Record(CreateRecord("one", _now));

        Assert.True(result.Success, result.Message);
        var recent = service.GetRecent();
        Assert.True(recent.Success);
        var record = Assert.Single(recent.Records);
        Assert.Equal("one", record.Session.Id);
        Assert.Equal(2, record.Outputs.Count);
    }

    [Fact]
    public void SessionHistoryIsAvailableWithoutLicense()
    {
        var service = CreateService();
        var result = service.Record(CreateRecord("free", _now));
        Assert.True(result.Success, result.Message);
        Assert.Equal("free", Assert.Single(service.GetRecent().Records).Session.Id);
    }

    [Fact]
    public void ExportAndDeleteRemainAvailable()
    {
        var service = CreateService();
        Assert.True(service.Record(CreateRecord("keep", _now)).Success);
        var path = Path.Combine(_root, "history.json");

        Assert.True(service.GetRecent().Success);
        Assert.True(service.ExportJson(path).Success);
        Assert.True(File.Exists(path));
        Assert.True(service.Delete("keep").Success);
        Assert.Empty(service.GetRecent().Records);
    }

    [Fact]
    public void RetentionPrunesByCount()
    {
        var options = new SessionHistoryOptions(Path.Combine(_root, "sessions.db"), 90, 2);
        var store = new SessionHistoryStore(options, () => _now);
        store.Record(CreateRecord("one", _now.AddMinutes(-3)));
        store.Record(CreateRecord("two", _now.AddMinutes(-2)));
        store.Record(CreateRecord("three", _now.AddMinutes(-1)));

        Assert.Equal(new[] { "three", "two" }, store.GetRecent().Select(record => record.Session.Id).ToArray());
    }

    [Fact]
    public void RetentionPrunesByAge()
    {
        var options = new SessionHistoryOptions(Path.Combine(_root, "sessions.db"), 30, 500);
        var store = new SessionHistoryStore(options, () => _now);
        store.Record(CreateRecord("old", _now.AddDays(-31)));
        store.Record(CreateRecord("new", _now));

        Assert.Equal("new", Assert.Single(store.GetRecent()).Session.Id);
    }

    [Fact]
    public void ExplicitPruneRemovesSessionsOutsideRetention()
    {
        var path = Path.Combine(_root, "sessions.db");
        var initial = new SessionHistoryStore(
            new SessionHistoryOptions(path, retentionDays: 500, maxSessions: 500), () => _now);
        initial.Record(CreateRecord("old", _now.AddDays(-31)));
        initial.Record(CreateRecord("new", _now));

        var pruned = new SessionHistoryStore(
            new SessionHistoryOptions(path, retentionDays: 30, maxSessions: 500), () => _now);
        pruned.Prune();

        Assert.Equal("new", Assert.Single(pruned.GetRecent()).Session.Id);
        Assert.Null(pruned.Get("old"));
    }

    [Fact]
    public void ExplicitPruneEnforcesMaximumSessionCount()
    {
        var path = Path.Combine(_root, "sessions.db");
        var initial = new SessionHistoryStore(
            new SessionHistoryOptions(path, retentionDays: 90, maxSessions: 500), () => _now);
        initial.Record(CreateRecord("one", _now.AddMinutes(-3)));
        initial.Record(CreateRecord("two", _now.AddMinutes(-2)));
        initial.Record(CreateRecord("three", _now.AddMinutes(-1)));

        var pruned = new SessionHistoryStore(
            new SessionHistoryOptions(path, retentionDays: 90, maxSessions: 2), () => _now);
        pruned.Prune();

        Assert.Equal(new[] { "three", "two" }, pruned.GetRecent().Select(record => record.Session.Id).ToArray());
        Assert.Null(pruned.Get("one"));
    }

    [Fact]
    public void ExplicitPruneDoesNotCreateMissingDatabase()
    {
        var path = Path.Combine(_root, "missing", "sessions.db");
        var store = new SessionHistoryStore(new SessionHistoryOptions(path), () => _now);

        store.Prune();

        Assert.False(File.Exists(path));
    }

    [Fact]
    public void DeleteRemovesOutputsWithSession()
    {
        var store = new SessionHistoryStore(new SessionHistoryOptions(Path.Combine(_root, "sessions.db")), () => _now);
        store.Record(CreateRecord("one", _now));
        store.Record(CreateRecord("two", _now));

        Assert.True(store.Delete("one"));
        Assert.Equal("two", Assert.Single(store.GetRecent()).Session.Id);
        Assert.Null(store.Get("one"));
    }

    [Fact]
    public void CorruptDatabaseFailsSafelyAndIsPreserved()
    {
        var path = Path.Combine(_root, "sessions.db");
        Directory.CreateDirectory(_root);
        File.WriteAllText(path, "not a sqlite database");
        var service = CreateService(path);

        var result = service.Record(CreateRecord("one", _now));
        Assert.False(result.Success);
        Assert.Equal("HISTORY_ERROR", result.Code);
        Assert.True(File.Exists(path));
        Assert.Equal("not a sqlite database", File.ReadAllText(path));
    }

    [Fact]
    public void NewerSchemaIsRejectedSafely()
    {
        var path = Path.Combine(_root, "sessions.db");
        Directory.CreateDirectory(_root);
        using (var connection = new SqliteConnection($"Data Source={path}"))
        {
            connection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = "PRAGMA user_version=2;";
            command.ExecuteNonQuery();
        }
        var service = CreateService(path);
        Assert.False(service.Record(CreateRecord("one", _now)).Success);
    }

    [Fact]
    public void BackupAndRestoreRoundTripPreservesSessionsAndOutputs()
    {
        var service = CreateService();
        Assert.True(service.Record(CreateRecord("one", _now)).Success);
        var backup = Path.Combine(_root, "history-backup.db");
        Assert.True(service.BackupDatabase(backup).Success);
        Assert.True(service.DeleteAll().Success);
        Assert.Empty(service.GetRecent().Records);
        var restore = service.RestoreDatabase(backup);
        Assert.True(restore.Success, restore.Message);
        var restored = Assert.Single(service.GetRecent().Records);
        Assert.Equal("one", restored.Session.Id);
        Assert.Equal(2, restored.Outputs.Count);
        Assert.Contains(Directory.GetFiles(_root, "sessions.db.before-restore-*"), path => path.Length > 0);
    }

    [Fact]
    public void BackupRefusesToOverwriteExistingFile()
    {
        var service = CreateService();
        var backup = Path.Combine(_root, "history-backup.db");
        Directory.CreateDirectory(_root);
        File.WriteAllText(backup, "keep");
        var result = service.BackupDatabase(backup);
        Assert.False(result.Success);
        Assert.Equal("keep", File.ReadAllText(backup));
    }

    [Fact]
    public void RestoreRejectsInvalidDatabaseAndPreservesCurrentHistory()
    {
        var service = CreateService();
        Assert.True(service.Record(CreateRecord("keep", _now)).Success);
        var invalid = Path.Combine(_root, "invalid.db");
        File.WriteAllText(invalid, "not sqlite");
        var result = service.RestoreDatabase(invalid);
        Assert.False(result.Success);
        Assert.Equal("keep", Assert.Single(service.GetRecent().Records).Session.Id);
    }
    private SessionHistoryService CreateService(string? path = null)
    {
        var entitlements = new EntitlementService();
        var store = new SessionHistoryStore(new SessionHistoryOptions(path ?? Path.Combine(_root, "sessions.db")), () => _now);
        return new SessionHistoryService(store, entitlements);
    }

    private static SessionHistoryRecord CreateRecord(string id, DateTimeOffset endedUtc)
    {
        var started = endedUtc.AddMinutes(-1);
        return new SessionHistoryRecord
        {
            Session = new SessionHistoryEntry
            {
                Id = id,
                StartedUtc = started,
                EndedUtc = endedUtc,
                AppVersion = "0.5.0",
                InventorVersion = 31,
                CandidateCount = 2,
                SelectedCount = 2,
                ExportedCount = 2,
                VerifiedCount = 2,
                Summary = "test summary"
            },
            Outputs = new[]
            {
                new SessionHistoryOutput { Ordinal = 0, SourcePath = "a.ipt", OutputPath = "a.dxf", ExportStatus = "Success", VerifyStatus = "Verified" },
                new SessionHistoryOutput { Ordinal = 1, SourcePath = "b.ipt", OutputPath = "b.dxf", ExportStatus = "Success", VerifyStatus = "Verified" }
            }
        };
    }

    public void Dispose()
    {
        try { if (Directory.Exists(_root)) Directory.Delete(_root, true); }
        catch (IOException) { }
        catch (UnauthorizedAccessException) { }
    }
}
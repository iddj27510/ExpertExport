using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Newtonsoft.Json;

namespace InventorExport.Core.History;

public sealed class SessionHistoryService
{
    private readonly SessionHistoryStore _store;
    private readonly EntitlementService _entitlements;

    public SessionHistoryService(SessionHistoryStore store, EntitlementService entitlements)
    {
        _store = store ?? throw new ArgumentNullException(nameof(store));
        _entitlements = entitlements ?? throw new ArgumentNullException(nameof(entitlements));
    }

    public string DatabasePath => _store.DatabasePath;
    public bool IsRecordingAvailable => _entitlements.IsAvailable(Feature.SessionHistory);

    public SessionHistoryOperationResult Record(SessionHistoryRecord record)
    {
        if (!IsRecordingAvailable) return SessionHistoryOperationResult.Denied();
        try
        {
            _store.Record(record);
            return SessionHistoryOperationResult.Ok();
        }
        catch (Exception ex)
        {
            return SessionHistoryOperationResult.Failed(ex.Message);
        }
    }

    public SessionHistoryQueryResult GetRecent(int limit = 100)
    {
        try { return SessionHistoryQueryResult.Ok(_store.GetRecent(limit)); }
        catch (Exception ex) { return SessionHistoryQueryResult.Failed(ex.Message); }
    }

    public SessionHistoryOperationResult Delete(string id)
    {
        try { return SessionHistoryOperationResult.Ok("DELETED", _store.Delete(id) ? "Session deleted." : "Session not found."); }
        catch (Exception ex) { return SessionHistoryOperationResult.Failed(ex.Message); }
    }

    public SessionHistoryOperationResult DeleteAll()
    {
        try { _store.DeleteAll(); return SessionHistoryOperationResult.Ok("DELETED_ALL"); }
        catch (Exception ex) { return SessionHistoryOperationResult.Failed(ex.Message); }
    }

    public SessionHistoryOperationResult Prune()
    {
        try { _store.Prune(); return SessionHistoryOperationResult.Ok("PRUNED"); }
        catch (Exception ex) { return SessionHistoryOperationResult.Failed(ex.Message); }
    }

    public SessionHistoryOperationResult BackupDatabase(string path)
    {
        try
        {
            _store.BackupDatabase(path);
            return SessionHistoryOperationResult.Ok("BACKED_UP", path);
        }
        catch (Exception ex) { return SessionHistoryOperationResult.Failed(ex.Message); }
    }

    public SessionHistoryOperationResult RestoreDatabase(string path)
    {
        try
        {
            var safetyPath = _store.RestoreDatabase(path);
            return SessionHistoryOperationResult.Ok("RESTORED", safetyPath);
        }
        catch (Exception ex) { return SessionHistoryOperationResult.Failed(ex.Message); }
    }
    public SessionHistoryOperationResult ExportJson(string path)
    {
        if (string.IsNullOrWhiteSpace(path)) return SessionHistoryOperationResult.Failed("Export path is required.");
        string? tempPath = null;
        try
        {
            var fullPath = Path.GetFullPath(path);
            if (File.Exists(fullPath)) return SessionHistoryOperationResult.Failed("Export file already exists.");
            var directory = Path.GetDirectoryName(fullPath);
            if (!string.IsNullOrEmpty(directory)) Directory.CreateDirectory(directory);
            var export = _store.ExportAll();
            var json = JsonConvert.SerializeObject(export, Formatting.Indented);
            tempPath = fullPath + ".tmp-" + Guid.NewGuid().ToString("N");
            using (var stream = new FileStream(tempPath, FileMode.CreateNew, FileAccess.Write, FileShare.None))
            using (var writer = new StreamWriter(stream, new UTF8Encoding(false)))
                writer.Write(json);
            File.Move(tempPath, fullPath);
            tempPath = null;
            return SessionHistoryOperationResult.Ok("EXPORTED", fullPath);
        }
        catch (Exception ex) { return SessionHistoryOperationResult.Failed(ex.Message); }
        finally
        {
            if (tempPath is not null && File.Exists(tempPath)) File.Delete(tempPath);
        }
    }
}
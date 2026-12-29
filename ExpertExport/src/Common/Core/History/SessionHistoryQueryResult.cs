using System.Collections.Generic;

namespace InventorExport.Core.History;

public sealed class SessionHistoryQueryResult
{
    private SessionHistoryQueryResult(bool success, IReadOnlyList<SessionHistoryRecord> records, string? error)
    {
        Success = success;
        Records = records;
        Error = error;
    }

    public bool Success { get; }
    public IReadOnlyList<SessionHistoryRecord> Records { get; }
    public string? Error { get; }

    public static SessionHistoryQueryResult Ok(IReadOnlyList<SessionHistoryRecord> records) => new(true, records, null);
    public static SessionHistoryQueryResult Failed(string error) => new(false, System.Array.Empty<SessionHistoryRecord>(), error);
}
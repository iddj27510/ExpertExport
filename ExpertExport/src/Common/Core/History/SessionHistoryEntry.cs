using System;

namespace InventorExport.Core.History;

public sealed class SessionHistoryEntry
{
    public string Id { get; set; } = string.Empty;
    public DateTimeOffset StartedUtc { get; set; }
    public DateTimeOffset EndedUtc { get; set; }
    public string AppVersion { get; set; } = string.Empty;
    public int InventorVersion { get; set; }
    public int CandidateCount { get; set; }
    public int SelectedCount { get; set; }
    public int ExportedCount { get; set; }
    public int VerifiedCount { get; set; }
    public int SkippedCount { get; set; }
    public int FailedCount { get; set; }
    public bool Cancelled { get; set; }
    public string Summary { get; set; } = string.Empty;
}
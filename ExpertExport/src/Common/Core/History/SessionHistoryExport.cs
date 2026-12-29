using System;
using System.Collections.Generic;

namespace InventorExport.Core.History;

public sealed class SessionHistoryExport
{
    public const int CurrentSchemaVersion = 1;
    public int SchemaVersion { get; set; } = CurrentSchemaVersion;
    public DateTimeOffset ExportedUtc { get; set; }
    public IReadOnlyList<SessionHistoryRecord> Records { get; set; } = Array.Empty<SessionHistoryRecord>();
}
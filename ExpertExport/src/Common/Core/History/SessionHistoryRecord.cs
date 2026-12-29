using System.Collections.Generic;

namespace InventorExport.Core.History;

public sealed class SessionHistoryRecord
{
    public SessionHistoryEntry Session { get; set; } = new SessionHistoryEntry();
    public IReadOnlyList<SessionHistoryOutput> Outputs { get; set; } = System.Array.Empty<SessionHistoryOutput>();
}
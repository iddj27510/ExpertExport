using System;

namespace InventorExport.Engines;

/// <summary>Persistent local schedule. Recurrence is evaluated in UTC.</summary>
public sealed class ScheduledExportDefinition
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    public string Name { get; set; } = string.Empty;
    public string ProfileId { get; set; } = string.Empty;
    public DateTimeOffset RunAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public string Recurrence { get; set; } = "ONCE";
    public bool Enabled { get; set; } = true;
    public DateTimeOffset? LastRunUtc { get; set; }
    public string LastError { get; set; } = string.Empty;
    public DateTimeOffset CreatedUtc { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset UpdatedUtc { get; set; } = DateTimeOffset.UtcNow;

    public ScheduledExportDefinition Clone() => (ScheduledExportDefinition)MemberwiseClone();
}

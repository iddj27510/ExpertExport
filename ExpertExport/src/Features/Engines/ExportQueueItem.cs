using System;

namespace InventorExport.Engines;

/// <summary>Persistent export job. Settings are snapshotted when the job is queued.</summary>
public sealed class ExportQueueItem
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    public string SourcePath { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string OccurrencePath { get; set; } = string.Empty;
    public string ScopeRoot { get; set; } = string.Empty;
    public string OutputFolder { get; set; } = string.Empty;
    public string OutputLayout { get; set; } = "Flat";
    public string FileNameTemplate { get; set; } = "{doc:Name}";
    public string Format { get; set; } = "DXF";
    public string TargetLengthUnit { get; set; } = "Document units";
    public string CollisionMode { get; set; } = "VERSION";
    public string DxfVersion { get; set; } = "2018";
    public bool KeepFlatPattern { get; set; }
    public string OuterProfileLayer { get; set; } = "0";
    public string InteriorProfilesLayer { get; set; } = "0";
    public string ModelState { get; set; } = string.Empty;
    public string AutomationProfileId { get; set; } = string.Empty;
    public string DeliveryMode { get; set; } = "NONE";
    public string PackageName { get; set; } = string.Empty;
    public string DeliveryGroupId { get; set; } = string.Empty;
    public string Status { get; set; } = "Pending";
    public int Attempts { get; set; }
    public string LastError { get; set; } = string.Empty;
    public string LastOutputPath { get; set; } = string.Empty;
    public DateTimeOffset CreatedUtc { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset UpdatedUtc { get; set; } = DateTimeOffset.UtcNow;
}
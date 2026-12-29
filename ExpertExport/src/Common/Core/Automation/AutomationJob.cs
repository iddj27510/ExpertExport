using System;

namespace InventorExport.Core.Automation;

public sealed class AutomationJobRequest
{
    public string IdempotencyKey { get; set; } = string.Empty;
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
}

public sealed class AutomationJob
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    public string IdempotencyKey { get; set; } = string.Empty;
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
    public string Status { get; set; } = AutomationJobStatuses.Pending;
    public int Attempts { get; set; }
    public string LastError { get; set; } = string.Empty;
    public string LastOutputPath { get; set; } = string.Empty;
    public string VerifyStatus { get; set; } = "Not verified";
    public string VerifyMessage { get; set; } = string.Empty;
    public DateTimeOffset CreatedUtc { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset UpdatedUtc { get; set; } = DateTimeOffset.UtcNow;
}

public static class AutomationJobStatuses
{
    public const string Pending = "Pending";
    public const string Processing = "Processing";
    public const string CancelRequested = "CancelRequested";
    public const string Succeeded = "Succeeded";
    public const string Failed = "Failed";
    public const string Cancelled = "Cancelled";
}

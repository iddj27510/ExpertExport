using System;
using System.Collections.Generic;

namespace InventorExport.Engines;

public sealed class ExportBatchManifest
{
    public const int CurrentSchemaVersion = 1;
    public int SchemaVersion { get; set; } = CurrentSchemaVersion;
    public string BatchId { get; set; } = string.Empty;
    public DateTimeOffset CreatedUtc { get; set; }
    public DateTimeOffset CompletedUtc { get; set; }
    public DateTimeOffset? VerificationCompletedUtc { get; set; }
    public string OutputFolder { get; set; } = string.Empty;
    public string RunLabel { get; set; } = string.Empty;
    public string Result { get; set; } = string.Empty;
    public IReadOnlyList<ExportBatchManifestItem> Items { get; set; } = Array.Empty<ExportBatchManifestItem>();
}

public sealed class ExportBatchManifestItem
{
    public string SourcePath { get; set; } = string.Empty;
    public string OutputPath { get; set; } = string.Empty;
    public string Format { get; set; } = string.Empty;
    public string SourceLengthUnit { get; set; } = string.Empty;
    public string TargetLengthUnit { get; set; } = string.Empty;
    public string UnitFactor { get; set; } = string.Empty;
    public string UnitWarning { get; set; } = string.Empty;
    public string ModelState { get; set; } = string.Empty;
    public long Length { get; set; }
    public string Sha256 { get; set; } = string.Empty;
    public DateTimeOffset TimestampUtc { get; set; }
    public string Status { get; set; } = string.Empty;
    public string ErrorCode { get; set; } = string.Empty;
    public string ErrorMessage { get; set; } = string.Empty;
    public string VerificationStatus { get; set; } = "NotRun";
    public string VerificationMessage { get; set; } = string.Empty;
}
namespace InventorExport.Core.Telemetry;

/// <summary>
/// Closed allowlist of discrete options whose use and allowlisted values may be counted anonymously.
/// Free-form values are never transmitted; only counts for closed option/value pairs are sent.
/// </summary>
public enum TelemetryOption
{
    Unknown = 0,
    WorkspaceLevel,
    SourceMode,
    IncludeSubfolders,
    IncludeAssemblies,
    AutoCollect,
    OutputLayout,
    CollisionMode,
    DxfVersion,
    ExportFormat,
    TargetLengthUnit,
    ZipCompression,
    KeepFlatPattern,
    ShowCanonicalThickness,
    BatchApplyToCandidateNames,
    BatchApplyToOutputTemplate,
    BatchCaseSensitive,
    WatchIncludeSubfolders,
    QueuePaused,
    HistoryEnabled,
    LocalInsightsEnabled,
    LoggingEnabled,
    LogLevel,
    Language
}

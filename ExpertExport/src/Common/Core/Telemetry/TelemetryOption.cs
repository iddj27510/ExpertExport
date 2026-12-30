namespace InventorExport.Core.Telemetry;

/// <summary>
/// Closed allowlist of discrete options whose use may be counted anonymously. The selected value is
/// not transmitted; only the number of times the option changed or was used is counted.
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

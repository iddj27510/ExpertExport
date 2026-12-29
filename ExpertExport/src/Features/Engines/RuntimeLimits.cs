namespace InventorExport.Engines;

/// <summary>Shared runtime limits and timing values used by engines and UI services.</summary>
public static class RuntimeLimits
{
    public const int DefaultMaxAssemblyDepth = 50;
    public const int MaxOutputVersion = 9999;
    public const int MaxFileNameLength = 180;
    public const int AutoCollectDebounceMilliseconds = 650;
    public const int DataGridSettleDebounceMilliseconds = 180;
    public const int DxfMaxAttempts = 2;
    public const int DxfRetryDelayMilliseconds = 1500;
    public const int ExportRecoveryMaxAttempts = 2;
    public const int ExportRecoveryBaseDelayMilliseconds = 250;
    public const int ExportRecoveryMaxDelayMilliseconds = 2000;

    public const int LongPathStagingThreshold = 248;
    public const int DependencyProbeMaxAttempts = 3;
    public const int DependencyProbeRetryDelayMilliseconds = 300;
    public const int WatchFolderPollingMilliseconds = 750;
    public const int WatchFolderMaxSeenSignatures = 4096;
    public const int SchedulePollingSeconds = 30;
    public const int LocalUiAutomationPollDelayMilliseconds = 250;
    public const int AutomationDebounceMilliseconds = 250;
    public const int QuickExportStatusRefreshMilliseconds = 1000;
    public const int ThemeRefreshSeconds = 5;
    public const long VerificationMaxTextBytes = 512L * 1024L * 1024L;
    public const int InitializationYieldDelayMilliseconds = 80;
    public const int ExportYieldDelayMilliseconds = 30;
}

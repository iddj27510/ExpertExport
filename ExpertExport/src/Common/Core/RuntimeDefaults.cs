namespace InventorExport.Core;

/// <summary>Shared numeric defaults and limits used across Core, Engines and UI services.</summary>
public static class RuntimeDefaults
{
    public const long BytesPerKilobyte = 1024L;
    public const long BytesPerMegabyte = BytesPerKilobyte * 1024L;

    public const int AutomationDefaultRecentJobLimit = 100;
    public const int AutomationMaxRecentJobLimit = 1000;
    public const int AutomationMaxWorkflowFolderJobs = 1000;
    public const int AutomationMaxSubmissionJobs = 1000;
    public const int AutomationMaxWorkflowActions = 100;
    public const int AutomationMaxWorkflowJsonBytes = 1024 * 1024;
    public const int AutomationBusyTimeoutMilliseconds = 5000;
    public const int SessionHistoryBusyTimeoutMilliseconds = 3000;

    public const long DefaultMaxLogBytesPerFile = 2L * BytesPerMegabyte;
    public const long DefaultMaxTotalLogBytes = 10L * BytesPerMegabyte;
}

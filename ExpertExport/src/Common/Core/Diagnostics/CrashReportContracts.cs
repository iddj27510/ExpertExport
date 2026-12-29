using System;
using System.Collections.Generic;

namespace InventorExport.Core.Diagnostics;

public enum CrashReportSource
{
    Unknown = 0,
    Ui = 1,
    BackgroundTask = 2,
    Process = 3
}

public enum CrashReportOperation
{
    Unknown = 0,
    Startup = 1,
    CollectCandidates = 2,
    ExportDxf = 3,
    ExportStep = 4,
    ExportPdf = 5,
    ExportStl = 6,
    VerifyExports = 7,
    Queue = 8,
    WatchFolder = 9,
    Scheduling = 10,
    Automation = 11,
    Settings = 12,
    Support = 13
}

public enum CrashReportAction
{
    Unknown = 0,
    AppStarted = 1,
    MainWindowOpened = 2,
    CollectStarted = 3,
    CollectCompleted = 4,
    CollectFailed = 5,
    ExportStarted = 6,
    ExportCompleted = 7,
    ExportFailed = 8,
    VerifyStarted = 9,
    VerifyCompleted = 10,
    VerifyFailed = 11,
    QueueOpened = 12,
    JobQueued = 13,
    WatchFolderStarted = 14,
    WatchFolderStopped = 15,
    ScheduleProcessed = 16,
    AutomationOpened = 17,
    SettingsOpened = 18,
    DiagnosticsOpened = 19,
    SupportOpened = 20,
    FeedbackOpened = 21,
    CrashReportOpened = 22
}

public enum CrashReportErrorCategory
{
    Unknown = 0,
    Ui = 1,
    BackgroundTask = 2,
    Process = 3,
    InventorCom = 4,
    FileSystem = 5,
    Cancelled = 6,
    Licensing = 7,
    Automation = 8
}

public enum CrashReportExportErrorCategory
{
    None = 0,
    Unknown = 1,
    InventorApi = 2,
    FileSystem = 3,
    Permission = 4,
    Network = 5,
    OutOfMemory = 6,
    Timeout = 7,
    Licensing = 8,
    Translator = 9,
    Cancelled = 10,
    Validation = 11,
    Output = 12,
    Verification = 13
}

public enum CrashReportExportRecoveryAction
{
    None = 0,
    Retry = 1,
    Skip = 2,
    Cancel = 3,
    Rollback = 4,
    Fail = 5
}

public sealed class CrashReportExportState
{
    public static CrashReportExportState None { get; } = new(
        CrashReportExportErrorCategory.None,
        CrashReportExportRecoveryAction.None,
        0,
        false);

    public CrashReportExportState(
        CrashReportExportErrorCategory errorCategory,
        CrashReportExportRecoveryAction recoveryAction,
        int attempts,
        bool rolledBack)
    {
        ErrorCategory = errorCategory;
        RecoveryAction = recoveryAction;
        Attempts = attempts < 0 ? 0 : attempts;
        RolledBack = rolledBack;
    }

    public CrashReportExportErrorCategory ErrorCategory { get; }

    public CrashReportExportRecoveryAction RecoveryAction { get; }

    public int Attempts { get; }

    public bool RolledBack { get; }
}

public sealed class CrashReportState
{
    public CrashReportState(
        CrashReportOperation activeOperation,
        IReadOnlyList<CrashReportAction> recentActions)
    {
        ActiveOperation = activeOperation;
        RecentActions = recentActions ?? Array.Empty<CrashReportAction>();
    }

    public CrashReportOperation ActiveOperation { get; }

    public IReadOnlyList<CrashReportAction> RecentActions { get; }
}

public sealed class CrashReportSnapshot
{
    public CrashReportSnapshot(
        string applicationVersion,
        string inventorVersion,
        string windowsVersion,
        CrashReportSource source,
        CrashReportErrorCategory errorCategory,
        CrashReportState state,
        bool processTerminating,
        bool screenshotIncluded,
        CrashReportExportState? exportState = null)
    {
        ApplicationVersion = applicationVersion;
        InventorVersion = inventorVersion;
        WindowsVersion = windowsVersion;
        Source = source;
        ErrorCategory = errorCategory;
        State = state ?? new CrashReportState(CrashReportOperation.Unknown, Array.Empty<CrashReportAction>());
        ProcessTerminating = processTerminating;
        ScreenshotIncluded = screenshotIncluded;
        ExportState = exportState ?? CrashReportExportState.None;
    }

    public string ApplicationVersion { get; }

    public string InventorVersion { get; }

    public string WindowsVersion { get; }

    public CrashReportSource Source { get; }

    public CrashReportErrorCategory ErrorCategory { get; }

    public CrashReportState State { get; }

    public bool ProcessTerminating { get; }

    public bool ScreenshotIncluded { get; }

    public CrashReportExportState ExportState { get; }

    public CrashReportSnapshot WithScreenshot(bool included) => new(
        ApplicationVersion,
        InventorVersion,
        WindowsVersion,
        Source,
        ErrorCategory,
        State,
        ProcessTerminating,
        included,
        ExportState);
}

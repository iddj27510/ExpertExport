using System;
using System.IO;
using System.Runtime.InteropServices;
using InventorExport.Core.Diagnostics;
using InventorExport.Core.Telemetry;
using InventorExport.Engines;

namespace InventorExport.UI;

/// <summary>
/// Creates privacy-safe local crash/error context from coarse runtime values only.
/// Exception text and stack traces are deliberately not copied into the report.
/// </summary>
internal static class CrashReportSnapshotFactory
{
    public static CrashReportSnapshot Create(
        string source,
        Exception? exception,
        bool processTerminating = false) =>
        Create(source, exception, processTerminating, ExportDiagnosticsContext.Capture());

    internal static CrashReportSnapshot Create(
        string source,
        Exception? exception,
        bool processTerminating,
        ExportDiagnosticsSnapshot exportDiagnostics)
    {
        var reportSource = ParseSource(source);
        var environment = SystemDetectionService.Current;
        var applicationVersion = typeof(CrashReportSnapshotFactory).Assembly.GetName().Version?.ToString(3) ?? "Unknown";
        var inventorVersion = environment.InventorVersion.Year?.ToString() ?? "Unknown";
        var windowsVersion = TelemetryEnvironment.CoarsenWindowsVersion(Environment.OSVersion.Version);

        return new CrashReportSnapshot(
            applicationVersion,
            inventorVersion,
            windowsVersion,
            reportSource,
            Categorize(exception, reportSource),
            CrashReportTracker.Default.CaptureState(),
            processTerminating,
            screenshotIncluded: false,
            MapExportState(exportDiagnostics));
    }

    private static CrashReportExportState MapExportState(ExportDiagnosticsSnapshot? snapshot)
    {
        if (snapshot is null || !snapshot.HasFailure)
            return CrashReportExportState.None;

        return new CrashReportExportState(
            MapExportCategory(snapshot.Category),
            MapRecoveryAction(snapshot.RecoveryAction),
            snapshot.Attempts,
            snapshot.RolledBack);
    }

    private static CrashReportExportErrorCategory MapExportCategory(ExportErrorCategory category) => category switch
    {
        ExportErrorCategory.InventorApi => CrashReportExportErrorCategory.InventorApi,
        ExportErrorCategory.FileSystem => CrashReportExportErrorCategory.FileSystem,
        ExportErrorCategory.Permission => CrashReportExportErrorCategory.Permission,
        ExportErrorCategory.Network => CrashReportExportErrorCategory.Network,
        ExportErrorCategory.OutOfMemory => CrashReportExportErrorCategory.OutOfMemory,
        ExportErrorCategory.Timeout => CrashReportExportErrorCategory.Timeout,
        ExportErrorCategory.Licensing => CrashReportExportErrorCategory.Licensing,
        ExportErrorCategory.Translator => CrashReportExportErrorCategory.Translator,
        ExportErrorCategory.Cancelled => CrashReportExportErrorCategory.Cancelled,
        ExportErrorCategory.Validation => CrashReportExportErrorCategory.Validation,
        ExportErrorCategory.Output => CrashReportExportErrorCategory.Output,
        ExportErrorCategory.Verification => CrashReportExportErrorCategory.Verification,
        _ => CrashReportExportErrorCategory.Unknown
    };

    private static CrashReportExportRecoveryAction MapRecoveryAction(ExportRecoveryAction action) => action switch
    {
        ExportRecoveryAction.Retry => CrashReportExportRecoveryAction.Retry,
        ExportRecoveryAction.Skip => CrashReportExportRecoveryAction.Skip,
        ExportRecoveryAction.Cancel => CrashReportExportRecoveryAction.Cancel,
        ExportRecoveryAction.Rollback => CrashReportExportRecoveryAction.Rollback,
        ExportRecoveryAction.Fail => CrashReportExportRecoveryAction.Fail,
        _ => CrashReportExportRecoveryAction.None
    };

    private static CrashReportSource ParseSource(string? source) => source switch
    {
        "UI" => CrashReportSource.Ui,
        "TASK" => CrashReportSource.BackgroundTask,
        "PROCESS" => CrashReportSource.Process,
        _ => CrashReportSource.Unknown
    };

    private static CrashReportErrorCategory Categorize(
        Exception? exception,
        CrashReportSource source)
    {
        if (exception is null)
            return source switch
            {
                CrashReportSource.Ui => CrashReportErrorCategory.Ui,
                CrashReportSource.BackgroundTask => CrashReportErrorCategory.BackgroundTask,
                CrashReportSource.Process => CrashReportErrorCategory.Process,
                _ => CrashReportErrorCategory.Unknown
            };

        if (exception is OperationCanceledException)
            return CrashReportErrorCategory.Cancelled;
        if (exception is COMException)
            return CrashReportErrorCategory.InventorCom;
        if (exception is IOException or UnauthorizedAccessException)
            return CrashReportErrorCategory.FileSystem;
        if (exception is InvalidOperationException && source == CrashReportSource.Ui)
            return CrashReportErrorCategory.Ui;

        return source switch
        {
            CrashReportSource.Ui => CrashReportErrorCategory.Ui,
            CrashReportSource.BackgroundTask => CrashReportErrorCategory.BackgroundTask,
            CrashReportSource.Process => CrashReportErrorCategory.Process,
            _ => CrashReportErrorCategory.Unknown
        };
    }
}

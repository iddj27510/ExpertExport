using System;
using InventorExport.Core.Diagnostics;
using Xunit;

namespace InventorExport.Engines.Tests;

public sealed class CrashReportCoreTests
{
    [Fact]
    public void TrackerKeepsBoundedRecentActionsAndClearsCompletedOperation()
    {
        var tracker = new CrashReportTracker();
        for (var index = 0; index < CrashReportTracker.RecentActionCapacity + 5; index++)
            tracker.RecordAction(CrashReportAction.CollectStarted);

        var scope = tracker.BeginOperation(CrashReportOperation.ExportDxf);
        var active = tracker.CaptureState();
        Assert.Equal(CrashReportOperation.ExportDxf, active.ActiveOperation);
        Assert.Equal(CrashReportTracker.RecentActionCapacity, active.RecentActions.Count);

        scope.Dispose();
        scope.Dispose();
        Assert.Equal(CrashReportOperation.Unknown, tracker.CaptureState().ActiveOperation);
    }

    [Fact]
    public void FormatterSanitizesVersionsAndNeverEmitsSensitiveInput()
    {
        var tracker = new CrashReportTracker();
        tracker.RecordAction(CrashReportAction.ExportStarted);
        tracker.RecordAction(CrashReportAction.ExportCompleted);
        var snapshot = new CrashReportSnapshot(
            "Alice secret",
            "2027 alice@example.com",
            @"C:\Users\Alice\secret",
            CrashReportSource.Ui,
            CrashReportErrorCategory.Ui,
            tracker.CaptureState(),
            processTerminating: false,
            screenshotIncluded: false);

        var report = CrashReportFormatter.Format(snapshot);

        Assert.Contains("ApplicationVersion=Unknown", report, StringComparison.Ordinal);
        Assert.Contains("InventorVersion=Unknown", report, StringComparison.Ordinal);
        Assert.Contains("WindowsVersion=Unknown", report, StringComparison.Ordinal);
        Assert.Contains("ActiveOperation=Unknown", report, StringComparison.Ordinal);
        Assert.Contains("RecentActions=ExportStarted,ExportCompleted", report, StringComparison.Ordinal);
        Assert.Contains("NetworkDelivery=Disabled", report, StringComparison.Ordinal);
        Assert.DoesNotContain("Alice", report, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("secret", report, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("example.com", report, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("C:\\", report, StringComparison.Ordinal);
        Assert.DoesNotContain("Timestamp=", report, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("Exception=", report, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void FormatterMarksScreenshotAndTerminatingStateWithoutAddingDetail()
    {
        var snapshot = new CrashReportSnapshot(
            "0.8.12",
            "2027",
            "Windows 10-11",
            CrashReportSource.Process,
            CrashReportErrorCategory.Process,
            new CrashReportState(CrashReportOperation.Unknown, Array.Empty<CrashReportAction>()),
            processTerminating: true,
            screenshotIncluded: true);

        var report = CrashReportFormatter.Format(snapshot);

        Assert.Contains("ProcessTerminating=Yes", report, StringComparison.Ordinal);
        Assert.Contains("Screenshot=IncludedLocally", report, StringComparison.Ordinal);
        Assert.Contains("RecentActions=None", report, StringComparison.Ordinal);
        Assert.Contains("ExportErrorCategory=None", report, StringComparison.Ordinal);
        Assert.Contains("ExportRecoveryAction=None", report, StringComparison.Ordinal);
        Assert.Contains("ExportAttempts=0", report, StringComparison.Ordinal);
        Assert.Contains("ExportRolledBack=No", report, StringComparison.Ordinal);
    }

    [Fact]
    public void FormatterIncludesCoarseExportTaxonomyWithoutSensitiveData()
    {
        var snapshot = new CrashReportSnapshot(
            "0.8.12",
            "2027",
            "Windows 10-11",
            CrashReportSource.Ui,
            CrashReportErrorCategory.Ui,
            new CrashReportState(CrashReportOperation.ExportDxf, Array.Empty<CrashReportAction>()),
            processTerminating: false,
            screenshotIncluded: false,
            new CrashReportExportState(
                CrashReportExportErrorCategory.Permission,
                CrashReportExportRecoveryAction.Fail,
                2,
                false));

        var report = CrashReportFormatter.Format(snapshot);

        Assert.Contains("ExportErrorCategory=Permission", report, StringComparison.Ordinal);
        Assert.Contains("ExportRecoveryAction=Fail", report, StringComparison.Ordinal);
        Assert.Contains("ExportAttempts=2", report, StringComparison.Ordinal);
        Assert.Contains("ExportRolledBack=No", report, StringComparison.Ordinal);
    }
}

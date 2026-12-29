using System;
using System.Collections.Generic;
using System.IO;
using InventorExport.Core.Diagnostics;
using InventorExport.Core.Telemetry;
using InventorExport.UI;
using Xunit;

namespace InventorExport.UI.Tests;

public sealed class GlobalExceptionHandlerTests
{
    [Fact]
    public void DispatcherExceptionIsHandledLoggedAndNotified()
    {
        var logs = new List<string>();
        var notifications = new List<Exception>();
        var boundary = new ExceptionBoundary(logs.Add, notifications.Add);
        var error = new InvalidOperationException("ui failure");

        var handled = boundary.HandleDispatcherException(error);

        Assert.True(handled);
        Assert.Same(error, Assert.Single(notifications));
        Assert.Contains(logs, line => line.StartsWith("ERROR | UI | ", StringComparison.Ordinal));
    }

    [Fact]
    public void UnobservedTaskExceptionIsLoggedAndNotShownToUser()
    {
        var logs = new List<string>();
        var notifications = new List<Exception>();
        var boundary = new ExceptionBoundary(logs.Add, notifications.Add);

        boundary.HandleUnobservedTaskException(new InvalidOperationException("background failure"));

        Assert.Empty(notifications);
        Assert.Contains(logs, line => line.StartsWith("WARNING | TASK | ", StringComparison.Ordinal));
    }

    [Fact]
    public void TerminatingProcessExceptionIsLoggedAsFatalWithoutNotification()
    {
        var logs = new List<string>();
        var notifications = new List<Exception>();
        var boundary = new ExceptionBoundary(logs.Add, notifications.Add);

        boundary.HandleUnhandledException(new OutOfMemoryException("fatal"), true);

        Assert.Empty(notifications);
        Assert.Contains(logs, line => line.StartsWith("FATAL | PROCESS | ", StringComparison.Ordinal));
    }

    [Fact]
    public void BackgroundExceptionWritesPrivacySafeSnapshotToReportSink()
    {
        var reports = new List<CrashReportSnapshot>();
        var boundary = new ExceptionBoundary(
            _ => { },
            _ => { },
            reports.Add);

        boundary.HandleUnobservedTaskException(new InvalidOperationException("background failure"));

        var report = Assert.Single(reports);
        Assert.Equal(CrashReportSource.BackgroundTask, report.Source);
        Assert.Equal(CrashReportErrorCategory.BackgroundTask, report.ErrorCategory);
        Assert.False(report.ProcessTerminating);
    }

    [Fact]
    public void TerminatingExceptionWritesPrivacySafeSnapshotToReportSink()
    {
        var reports = new List<CrashReportSnapshot>();
        var boundary = new ExceptionBoundary(
            _ => { },
            _ => { },
            reports.Add);

        boundary.HandleUnhandledException(new OutOfMemoryException("fatal"), true);

        var report = Assert.Single(reports);
        Assert.Equal(CrashReportSource.Process, report.Source);
        Assert.Equal(CrashReportErrorCategory.Process, report.ErrorCategory);
        Assert.True(report.ProcessTerminating);
    }

    [Fact]
    public void DispatcherExceptionRecordsExactlyOneCrashTelemetryEvent()
    {
        var categories = new List<TelemetryErrorCategory>();
        var boundary = new ExceptionBoundary(_ => { }, _ => { }, crashTelemetrySink: categories.Add);

        var handled = boundary.HandleDispatcherException(new InvalidOperationException("ui failure"));

        Assert.True(handled);
        Assert.Single(categories);
    }

    [Fact]
    public void BackgroundExceptionRecordsExactlyOneCrashTelemetryEvent()
    {
        var categories = new List<TelemetryErrorCategory>();
        var boundary = new ExceptionBoundary(_ => { }, _ => { }, crashTelemetrySink: categories.Add);

        boundary.HandleUnobservedTaskException(new InvalidOperationException("background failure"));

        Assert.Single(categories);
    }

    [Fact]
    public void TerminatingExceptionRecordsExactlyOneCrashTelemetryEvent()
    {
        var categories = new List<TelemetryErrorCategory>();
        var boundary = new ExceptionBoundary(_ => { }, _ => { }, crashTelemetrySink: categories.Add);

        boundary.HandleUnhandledException(new OutOfMemoryException("fatal"), true);

        Assert.Single(categories);
    }

    [Fact]
    public void CancelledExceptionRecordsCancelledTelemetryCategory()
    {
        var categories = new List<TelemetryErrorCategory>();
        var boundary = new ExceptionBoundary(_ => { }, _ => { }, crashTelemetrySink: categories.Add);

        boundary.HandleUnobservedTaskException(new OperationCanceledException("cancelled"));

        Assert.Equal(TelemetryErrorCategory.Cancelled, Assert.Single(categories));
    }

    [Fact]
    public void TelemetrySinkFailureIsContainedAndLogged()
    {
        var logs = new List<string>();
        var boundary = new ExceptionBoundary(
            logs.Add,
            _ => { },
            crashTelemetrySink: _ => throw new IOException("telemetry failure"));

        var handled = boundary.HandleDispatcherException(new Exception("ui failure"));

        Assert.True(handled);
        Assert.Contains(logs, line => line.StartsWith("TELEMETRY_FAILED | ", StringComparison.Ordinal));
    }

    [Fact]
    public void NotificationFailureDoesNotDuplicateCrashTelemetry()
    {
        var categories = new List<TelemetryErrorCategory>();
        var boundary = new ExceptionBoundary(
            _ => { },
            _ => throw new InvalidOperationException("notifier failure"),
            crashTelemetrySink: categories.Add);

        var handled = boundary.HandleDispatcherException(new Exception("ui failure"));

        Assert.True(handled);
        Assert.Single(categories);
    }

    [Fact]
    public void ExceptionBoundaryUpdatesSharedTelemetryService()
    {
        var telemetry = new TelemetryService(
            new TelemetryEnvironment("0.8.12", "2027", "Windows 10-11"),
            TelemetryLevel.DetailedOptIn);
        var boundary = new ExceptionBoundary(
            _ => { },
            _ => { },
            crashTelemetrySink: telemetry.RecordCrash);

        boundary.HandleDispatcherException(new InvalidOperationException("ui failure"));

        Assert.Equal(1, telemetry.Snapshot().CrashCount);
    }

    [Fact]
    public void DisabledSharedTelemetryServiceIgnoresExceptionBoundaryEvents()
    {
        var telemetry = new TelemetryService(
            new TelemetryEnvironment("0.8.12", "2027", "Windows 10-11"),
            TelemetryLevel.Disabled);
        var boundary = new ExceptionBoundary(
            _ => { },
            _ => { },
            crashTelemetrySink: telemetry.RecordCrash);

        boundary.HandleUnobservedTaskException(new InvalidOperationException("background failure"));

        Assert.Equal(0, telemetry.EventCount);
        Assert.Equal(0, telemetry.Snapshot().CrashCount);
    }

    [Fact]
    public void ReportSinkFailureIsContainedAndLogged()
    {
        var logs = new List<string>();
        var boundary = new ExceptionBoundary(
            logs.Add,
            _ => { },
            _ => throw new IOException("report failure"));

        boundary.HandleUnobservedTaskException(new Exception("background failure"));

        Assert.Contains(logs, line => line.StartsWith("CRASH_REPORT_FAILED | ", StringComparison.Ordinal));
    }

    [Fact]
    public void NotificationFailureIsContainedAndLogged()
    {
        var logs = new List<string>();
        var boundary = new ExceptionBoundary(logs.Add, _ => throw new InvalidOperationException("notifier failure"));

        var handled = boundary.HandleDispatcherException(new Exception("ui failure"));

        Assert.True(handled);
        Assert.Contains(logs, line => line.StartsWith("NOTIFICATION_FAILED | ", StringComparison.Ordinal));
    }

    [Fact]
    public void LoggingFailureIsContained()
    {
        var notifications = new List<Exception>();
        var boundary = new ExceptionBoundary(_ => throw new IOException("log failure"), notifications.Add);

        var handled = boundary.HandleDispatcherException(new Exception("ui failure"));

        Assert.True(handled);
        Assert.Single(notifications);
    }
}

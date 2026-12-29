using System;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Threading;
using InventorExport.Core.Diagnostics;
using InventorExport.Core.Telemetry;

namespace InventorExport.UI;

/// <summary>
/// Installs process-wide exception boundaries for the Expert Export add-in.
/// WPF dispatcher exceptions are recoverable; AppDomain unhandled exceptions are only logged
/// because the CLR is already terminating. Each boundary event also updates the shared anonymous
/// in-memory telemetry aggregate when a sink is configured.
/// </summary>
public static class GlobalExceptionHandler
{
    private static int _installed;
    private static ExceptionBoundary? _boundary;

    public static bool IsInstalled => Volatile.Read(ref _installed) == 1;

    public static void Install(
        Action<string>? logger = null,
        Action<Exception>? notifier = null,
        Action<CrashReportSnapshot>? reportSink = null,
        Action<TelemetryErrorCategory>? crashTelemetrySink = null)
    {
        var boundary = new ExceptionBoundary(logger, notifier, reportSink, crashTelemetrySink);
        Volatile.Write(ref _boundary, boundary);
        if (Interlocked.Exchange(ref _installed, 1) != 0)
            return;

        Dispatcher.CurrentDispatcher.UnhandledException += (_, eventArgs) => Volatile.Read(ref _boundary)?.HandleDispatcherException(eventArgs);
        TaskScheduler.UnobservedTaskException += (_, eventArgs) => Volatile.Read(ref _boundary)?.HandleUnobservedTaskException(eventArgs);
        AppDomain.CurrentDomain.UnhandledException += (_, eventArgs) => Volatile.Read(ref _boundary)?.HandleUnhandledException(eventArgs);
    }
}

internal sealed class ExceptionBoundary
{
    private readonly Action<string>? _logger;
    private readonly Action<Exception>? _notifier;
    private readonly Action<CrashReportSnapshot>? _reportSink;
    private readonly Action<TelemetryErrorCategory>? _crashTelemetrySink;

    public ExceptionBoundary(
        Action<string>? logger,
        Action<Exception>? notifier,
        Action<CrashReportSnapshot>? reportSink = null,
        Action<TelemetryErrorCategory>? crashTelemetrySink = null)
    {
        _logger = logger;
        _notifier = notifier;
        _reportSink = reportSink;
        _crashTelemetrySink = crashTelemetrySink;
    }

    public void HandleDispatcherException(DispatcherUnhandledExceptionEventArgs eventArgs)
    {
        eventArgs.Handled = HandleDispatcherException(eventArgs.Exception);
    }

    internal bool HandleDispatcherException(Exception exception)
    {
        Report("UI", exception, notify: true);
        return true;
    }

    public void HandleUnobservedTaskException(UnobservedTaskExceptionEventArgs eventArgs)
    {
        eventArgs.SetObserved();
        HandleUnobservedTaskException(eventArgs.Exception);
    }

    internal void HandleUnobservedTaskException(Exception exception)
    {
        Report("TASK", exception, notify: false);
    }

    public void HandleUnhandledException(UnhandledExceptionEventArgs eventArgs)
    {
        HandleUnhandledException(
            eventArgs.ExceptionObject as Exception ?? new InvalidOperationException("Non-Exception object reached AppDomain.UnhandledException."),
            eventArgs.IsTerminating);
    }

    internal void HandleUnhandledException(Exception exception, bool terminating)
    {
        Report("PROCESS", exception, notify: false, terminating);
    }

    private void Report(string source, Exception exception, bool notify, bool terminating = false)
    {
        var level = terminating ? "FATAL" : notify ? "ERROR" : "WARNING";
        SafeLog(level + " | " + source + " | " + exception);
        SafeRecordCrashTelemetry(exception);

        if (!notify)
        {
            SafeReport(source, exception, terminating);
            return;
        }

        if (_notifier is null)
            return;

        try
        {
            _notifier(exception);
        }
        catch (Exception notificationException)
        {
            SafeLog("NOTIFICATION_FAILED | " + notificationException);
        }
    }

    private void SafeRecordCrashTelemetry(Exception exception)
    {
        if (_crashTelemetrySink is null)
            return;

        try
        {
            var operation = CrashReportTracker.Default.CaptureState().ActiveOperation;
            _crashTelemetrySink(TelemetryCrashCategoryMapper.Create(exception, operation));
        }
        catch (Exception telemetryException)
        {
            SafeLog("TELEMETRY_FAILED | " + telemetryException);
        }
    }

    private void SafeReport(string source, Exception exception, bool terminating)
    {
        if (_reportSink is null)
            return;

        try
        {
            _reportSink(CrashReportSnapshotFactory.Create(source, exception, terminating));
        }
        catch (Exception reportException)
        {
            SafeLog("CRASH_REPORT_FAILED | " + reportException);
        }
    }

    private void SafeLog(string message)
    {
        if (_logger is null)
            return;

        try
        {
            _logger(message);
        }
        catch
        {
            // Exception reporting must never create a second failure.
        }
    }
}

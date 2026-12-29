using System;
using System.IO;
using System.Runtime.ExceptionServices;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using InventorExport.Core.Diagnostics;
using InventorExport.Engines;
using InventorExport.UI;
using Xunit;

namespace InventorExport.UI.Tests;

public sealed class CrashReportTests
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
    public void FactoryUsesCoarseCategoryAndOmitsExceptionText()
    {
        var snapshot = CrashReportSnapshotFactory.Create(
            "UI",
            new InvalidOperationException(@"C:\Users\Alice\secret alice@example.com"));

        var report = CrashReportFormatter.Format(snapshot);

        Assert.Equal(CrashReportSource.Ui, snapshot.Source);
        Assert.Equal(CrashReportErrorCategory.Ui, snapshot.ErrorCategory);
        Assert.DoesNotContain("Alice", report, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("secret", report, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("example.com", report, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("InvalidOperationException", report, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void FactoryMapsLastExportTaxonomyWithoutExceptionText()
    {
        var exportDiagnostics = new ExportDiagnosticsSnapshot(
            true,
            ExportErrorCategory.Verification,
            ExportRecoveryAction.Rollback,
            2,
            true);
        var snapshot = CrashReportSnapshotFactory.Create(
            "UI",
            new InvalidOperationException(@"C:\Users\Alice\secret alice@example.com"),
            false,
            exportDiagnostics);

        var report = CrashReportFormatter.Format(snapshot);

        Assert.Equal(CrashReportExportErrorCategory.Verification, snapshot.ExportState.ErrorCategory);
        Assert.Equal(CrashReportExportRecoveryAction.Rollback, snapshot.ExportState.RecoveryAction);
        Assert.Contains("ExportErrorCategory=Verification", report, StringComparison.Ordinal);
        Assert.Contains("ExportRecoveryAction=Rollback", report, StringComparison.Ordinal);
        Assert.Contains("ExportAttempts=2", report, StringComparison.Ordinal);
        Assert.Contains("ExportRolledBack=Yes", report, StringComparison.Ordinal);
        Assert.DoesNotContain("Alice", report, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("secret", report, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("example.com", report, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void DialogExposesRequiredControls()
    {
        RunSta(() =>
        {
            var window = new CrashReportWindow(CreateSnapshot(), owner: null);
            try
            {
                Assert.IsType<TextBox>(window.FindName("CrashReportText"));
                Assert.IsType<Button>(window.FindName("ContinueButton"));
                Assert.IsType<Button>(window.FindName("CopyReportButton"));
                Assert.IsType<Button>(window.FindName("CloseApplicationButton"));
                Assert.IsType<Button>(window.FindName("AddScreenshotButton"));
                Assert.IsType<Button>(window.FindName("RemoveScreenshotButton"));
            }
            finally { window.Close(); }
        });
    }

    [Fact]
    public void ContinueActionSetsResultAndClosesDialog()
    {
        RunSta(() =>
        {
            var window = new CrashReportWindow(CreateSnapshot(), owner: null);
            try
            {
                Click(window, "ContinueButton");

                Assert.Equal(CrashReportDialogResult.Continue, window.Result);
                Assert.False(window.IsVisible);
            }
            finally { window.Close(); }
        });
    }

    [Fact]
    public void CopyActionWritesOnlyTheSanitizedReport()
    {
        RunSta(() =>
        {
            string? copied = null;
            var window = new CrashReportWindow(
                CreateSnapshot(),
                owner: null,
                clipboardWriter: (text, _) => copied = text);
            try
            {
                Click(window, "CopyReportButton");

                Assert.NotNull(copied);
                Assert.Contains("Schema=expert-export-crash-v2", copied!, StringComparison.Ordinal);
                Assert.Contains("NetworkDelivery=Disabled", copied!, StringComparison.Ordinal);
                Assert.DoesNotContain("Alice", copied!, StringComparison.OrdinalIgnoreCase);
                Assert.DoesNotContain("secret", copied!, StringComparison.OrdinalIgnoreCase);
            }
            finally { window.Close(); }
        });
    }

    [Fact]
    public void ClipboardFailureIsContained()
    {
        RunSta(() =>
        {
            var window = new CrashReportWindow(
                CreateSnapshot(),
                owner: null,
                clipboardWriter: (_, _) => throw new InvalidOperationException("clipboard failure"));
            try
            {
                Click(window, "CopyReportButton");

                var status = Assert.IsType<TextBlock>(window.FindName("CrashReportStatus"));
                Assert.Contains("Clipboard unavailable", status.Text, StringComparison.Ordinal);
                Assert.Equal(CrashReportDialogResult.None, window.Result);
            }
            finally { window.Close(); }
        });
    }

    [Fact]
    public void ScreenshotActionCapturesSanitizesAndSavesOnlyAfterExplicitClick()
    {
        RunSta(() =>
        {
            var captureCount = 0;
            byte[]? saved = null;
            var window = new CrashReportWindow(
                CreateSnapshot(),
                owner: null,
                screenshotCapture: () =>
                {
                    captureCount++;
                    return CreateImage();
                },
                screenshotSaver: content =>
                {
                    saved = content;
                    return "local-screenshot.png";
                });
            try
            {
                Assert.Equal(0, captureCount);
                Click(window, "AddScreenshotButton");

                Assert.Equal(1, captureCount);
                Assert.NotNull(saved);
                Assert.True(saved!.Length > 0);
                Assert.Equal(Visibility.Visible, Assert.IsType<System.Windows.Controls.Image>(window.FindName("ScreenshotPreview")).Visibility);
                Assert.True(Assert.IsType<Button>(window.FindName("RemoveScreenshotButton")).IsEnabled);
                Assert.Contains("Screenshot=IncludedLocally", Assert.IsType<TextBox>(window.FindName("CrashReportText")).Text, StringComparison.Ordinal);
            }
            finally { window.Close(); }
        });
    }

    [Fact]
    public void ScreenshotSaveFailureIsContainedAndNotReportedAsIncludedLocally()
    {
        RunSta(() =>
        {
            var window = new CrashReportWindow(
                CreateSnapshot(),
                owner: null,
                screenshotCapture: () => CreateImage(),
                screenshotSaver: _ => null);
            try
            {
                Click(window, "AddScreenshotButton");

                var status = Assert.IsType<TextBlock>(window.FindName("CrashReportStatus"));
                Assert.Contains("could not be saved", status.Text, StringComparison.Ordinal);
                Assert.Contains("Screenshot=NotIncluded", Assert.IsType<TextBox>(window.FindName("CrashReportText")).Text, StringComparison.Ordinal);
                Assert.True(Assert.IsType<Button>(window.FindName("RemoveScreenshotButton")).IsEnabled);
            }
            finally { window.Close(); }
        });
    }

    [Fact]
    public void RemoveScreenshotDeletesLocalFileAndClearsReportState()
    {
        RunSta(() =>
        {
            var path = Path.Combine(Path.GetTempPath(), "ExpertExport-crash-test-" + Guid.NewGuid().ToString("N") + ".png");
            File.WriteAllBytes(path, new byte[] { 1, 2, 3 });
            var window = new CrashReportWindow(
                CreateSnapshot(),
                owner: null,
                screenshotCapture: () => CreateImage(),
                screenshotSaver: _ => path);
            try
            {
                Click(window, "AddScreenshotButton");
                Click(window, "RemoveScreenshotButton");

                Assert.False(File.Exists(path));
                Assert.Contains("Screenshot=NotIncluded", Assert.IsType<TextBox>(window.FindName("CrashReportText")).Text, StringComparison.Ordinal);
                Assert.Equal(Visibility.Collapsed, Assert.IsType<System.Windows.Controls.Image>(window.FindName("ScreenshotPreview")).Visibility);
                Assert.False(Assert.IsType<Button>(window.FindName("RemoveScreenshotButton")).IsEnabled);
            }
            finally
            {
                window.Close();
                if (File.Exists(path)) File.Delete(path);
            }
        });
    }

    [Fact]
    public void ScreenshotFailureIsContained()
    {
        RunSta(() =>
        {
            var window = new CrashReportWindow(
                CreateSnapshot(),
                owner: null,
                screenshotCapture: () => throw new InvalidOperationException("capture failure"));
            try
            {
                Click(window, "AddScreenshotButton");

                var status = Assert.IsType<TextBlock>(window.FindName("CrashReportStatus"));
                Assert.Contains("Screenshot capture failed", status.Text, StringComparison.Ordinal);
                Assert.False(Assert.IsType<Button>(window.FindName("RemoveScreenshotButton")).IsEnabled);
            }
            finally { window.Close(); }
        });
    }

    [Fact]
    public void CloseApplicationActionUsesInjectedCallback()
    {
        RunSta(() =>
        {
            var closed = false;
            var window = new CrashReportWindow(
                CreateSnapshot(),
                owner: null,
                closeApplication: () => closed = true);
            try
            {
                Click(window, "CloseApplicationButton");

                Assert.True(closed);
                Assert.Equal(CrashReportDialogResult.CloseApplication, window.Result);
            }
            finally { window.Close(); }
        });
    }

    [Fact]
    public void CloseApplicationFailureIsContained()
    {
        RunSta(() =>
        {
            var window = new CrashReportWindow(
                CreateSnapshot(),
                owner: null,
                closeApplication: () => throw new InvalidOperationException("close failure"));
            try
            {
                Click(window, "CloseApplicationButton");

                var status = Assert.IsType<TextBlock>(window.FindName("CrashReportStatus"));
                Assert.Contains("could not be closed", status.Text, StringComparison.Ordinal);
                Assert.Equal(CrashReportDialogResult.None, window.Result);
            }
            finally { window.Close(); }
        });
    }

    private static CrashReportSnapshot CreateSnapshot() => new(
        "0.8.12",
        "2027",
        "Windows 10-11",
        CrashReportSource.Ui,
        CrashReportErrorCategory.Ui,
        new CrashReportState(
            CrashReportOperation.ExportDxf,
            new[] { CrashReportAction.ExportStarted, CrashReportAction.ExportFailed }),
        processTerminating: false,
        screenshotIncluded: false);

    private static BitmapSource CreateImage()
    {
        var image = new WriteableBitmap(2, 2, 96, 96, PixelFormats.Bgra32, null);
        image.Lock();
        try
        {
            image.WritePixels(new Int32Rect(0, 0, 2, 2), new byte[16], 8, 0);
        }
        finally
        {
            image.Unlock();
        }
        image.Freeze();
        return image;
    }

    private static void Click(CrashReportWindow window, string name) =>
        Assert.IsType<Button>(window.FindName(name))
            .RaiseEvent(new RoutedEventArgs(Button.ClickEvent));

    private static void RunSta(Action action)
    {
        Exception? failure = null;
        var thread = new Thread(() =>
        {
            try { action(); }
            catch (Exception ex) { failure = ex; }
        });
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        thread.Join();
        if (failure is not null)
            ExceptionDispatchInfo.Capture(failure).Throw();
    }
}

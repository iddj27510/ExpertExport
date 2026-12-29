using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using ExpertExport.Common.UI;
using InventorExport.Core.Diagnostics;
using InventorExport.UI.Accessibility;
using InventorExport.UI.Localization;

namespace InventorExport.UI;

internal enum CrashReportDialogResult
{
    None = 0,
    Continue = 1,
    CloseApplication = 2
}

public sealed partial class CrashReportWindow : Window
{
    private readonly Func<BitmapSource?> _screenshotCapture;
    private readonly Action<string, BitmapSource?> _clipboardWriter;
    private readonly Action? _closeApplication;
    private readonly Func<byte[], string?> _screenshotSaver;
    private CrashReportSnapshot _snapshot;
    private BitmapSource? _screenshot;
    private string? _screenshotPath;

    internal CrashReportWindow(
        CrashReportSnapshot snapshot,
        Window? owner,
        Func<BitmapSource?>? screenshotCapture = null,
        Action<string, BitmapSource?>? clipboardWriter = null,
        Action? closeApplication = null,
        Func<byte[], string?>? screenshotSaver = null,
        bool reportSaved = false)
    {
        _snapshot = snapshot ?? throw new ArgumentNullException(nameof(snapshot));
        _screenshotCapture = screenshotCapture ?? ScreenCaptureService.CapturePrimaryScreen;
        _clipboardWriter = clipboardWriter ?? WriteClipboard;
        _closeApplication = closeApplication ?? ShutdownApplication;
        _screenshotSaver = screenshotSaver ?? CrashReportLocalStore.SaveScreenshot;

        InitializeComponent();
        InventorThemeService.Apply(this);
        if (owner is { IsVisible: true })
            Owner = owner;

        CrashReportText.Text = CrashReportFormatter.Format(_snapshot);
        CrashReportStatus.Text = LocalizationService.Translate(reportSaved
            ? "A local report was saved. Nothing was uploaded."
            : "The local report could not be saved. You can still copy it.");

        Loaded += (_, _) =>
        {
            LocalizationService.Apply(this);
            AccessibilityService.Apply(this);
        };
    }

    internal CrashReportDialogResult Result { get; private set; }

    private void Continue_Click(object sender, RoutedEventArgs e)
    {
        Result = CrashReportDialogResult.Continue;
        Close();
    }

    private void CopyReport_Click(object sender, RoutedEventArgs e) => CopyReport();

    private void AddScreenshot_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            AddScreenshotButton.IsEnabled = false;
            BitmapSource screenshot;
            var handle = new WindowInteropHelper(this).Handle;
            var hidden = handle != IntPtr.Zero && ShowWindow(handle, SW_HIDE);
            try
            {
                screenshot = _screenshotCapture() ?? throw new InvalidOperationException("Screenshot capture returned no image.");
            }
            finally
            {
                if (hidden)
                    ShowWindow(handle, SW_SHOW);
            }

            var attachment = FeedbackImageProcessor.SanitizeScreenshot(screenshot);
            _screenshotPath = _screenshotSaver(attachment.Content);
            _snapshot = _snapshot.WithScreenshot(_screenshotPath is not null);
            using var stream = new MemoryStream(attachment.Content);
            var decoder = new PngBitmapDecoder(stream, BitmapCreateOptions.None, BitmapCacheOption.OnLoad);
            var sanitized = decoder.Frames[0];
            sanitized.Freeze();
            _screenshot = sanitized;
            CrashReportText.Text = CrashReportFormatter.Format(_snapshot);
            ScreenshotPreview.Source = sanitized;
            ScreenshotPreview.Visibility = Visibility.Visible;
            RemoveScreenshotButton.IsEnabled = true;
            CrashReportStatus.Text = LocalizationService.Translate(_screenshotPath is null
                ? "Screenshot captured and metadata removed, but the local file could not be saved."
                : "Screenshot captured, metadata removed and saved locally.");
        }
        catch
        {
            CrashReportStatus.Text = LocalizationService.Translate("Screenshot capture failed. You can still copy or continue.");
        }
        finally
        {
            AddScreenshotButton.IsEnabled = true;
        }
    }

    private void RemoveScreenshot_Click(object sender, RoutedEventArgs e)
    {
        var localFileRemoved = true;
        try
        {
            if (!string.IsNullOrWhiteSpace(_screenshotPath) && File.Exists(_screenshotPath))
                File.Delete(_screenshotPath);
        }
        catch
        {
            localFileRemoved = false;
            // Removing the in-memory screenshot must remain available if file deletion fails.
        }

        _screenshot = null;
        _screenshotPath = null;
        _snapshot = _snapshot.WithScreenshot(false);
        CrashReportText.Text = CrashReportFormatter.Format(_snapshot);
        ScreenshotPreview.Source = null;
        ScreenshotPreview.Visibility = Visibility.Collapsed;
        RemoveScreenshotButton.IsEnabled = false;
        CrashReportStatus.Text = LocalizationService.Translate(localFileRemoved
            ? "Screenshot removed."
            : "Screenshot removed from this report, but the local file could not be deleted.");
    }

    private void CloseApplication_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            Result = CrashReportDialogResult.CloseApplication;
            _closeApplication?.Invoke();
            Close();
        }
        catch
        {
            Result = CrashReportDialogResult.None;
            CrashReportStatus.Text = LocalizationService.Translate("The application could not be closed.");
        }
    }

    private void CopyReport()
    {
        try
        {
            var report = CrashReportFormatter.Format(_snapshot);
            _clipboardWriter(report, _screenshot);
            CrashReportStatus.Text = LocalizationService.Translate("Report copied to clipboard.");
        }
        catch
        {
            CrashReportStatus.Text = LocalizationService.Translate("Clipboard unavailable. You can still continue or close the application.");
        }
    }

    private static void WriteClipboard(string report, BitmapSource? screenshot)
    {
        var data = new DataObject();
        data.SetText(report);
        if (screenshot is not null)
            data.SetImage(screenshot);
        Clipboard.SetDataObject(data, copy: true);
    }

    private static void ShutdownApplication()
    {
        Application.Current?.Shutdown();
        Environment.Exit(0);
    }

    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

    private const int SW_HIDE = 0;
    private const int SW_SHOW = 5;
}

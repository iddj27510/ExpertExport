using InventorExport.Engines;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Interop;
using InventorExport.Engines.Diagnostics;
using InventorExport.Engines.Feedback;
using InventorExport.Engines.Support;
using Microsoft.Win32;

namespace ExpertExport.Common.UI
{
    public partial class FeedbackWindow : Window
    {
        private readonly FeedbackPackageService _service = new();
        private readonly ZipCompressionMode _compressionMode;
        private readonly ObservableCollection<AttachmentRow> _attachments = new();
        private FeedbackPackageResult? _result;

        public FeedbackWindow(Window owner, ZipCompressionMode compressionMode = ZipCompressionMode.Optimal)
        {
            InitializeComponent();
            _compressionMode = compressionMode;
        InventorExport.UI.InventorThemeService.Apply(this);
            if (owner is { IsVisible: true })
                Owner = owner;
            AttachmentList.ItemsSource = _attachments;
            Loaded += (_, _) =>
            {
                InventorExport.UI.Localization.LocalizationService.Apply(this);
                InventorExport.UI.Accessibility.AccessibilityService.Apply(this);
                PruneOldDrafts();
                PopulateCaptureModes();
                RefreshPrivacyPreview(this, new RoutedEventArgs());
            };
            PreviewKeyDown += OnPreviewKeyDown;
        }

        private sealed class AttachmentRow
        {
            public AttachmentRow(FeedbackAttachment attachment, int ordinal)
            {
                Model = attachment;
                Model.NeutralFileName = FeedbackAttachmentPolicy.NeutralName(ordinal);
                DisplayName = Model.NeutralFileName;
                Details = $"{Model.PixelWidth} x {Model.PixelHeight} px | {Model.Content.Length / 1024.0:N1} KB | metadata removed" + (Model.WasResized ? " | resized" : string.Empty);
                Thumbnail = CreateThumbnail(Model.Content);
            }

            public FeedbackAttachment Model { get; }
            public string DisplayName { get; }
            public string Details { get; }
            public ImageSource Thumbnail { get; }

            private static ImageSource CreateThumbnail(byte[] content)
            {
                using var stream = new MemoryStream(content, writable: false);
                var image = new BitmapImage();
                image.BeginInit();
                image.CacheOption = BitmapCacheOption.OnLoad;
                image.DecodePixelWidth = 64;
                image.StreamSource = stream;
                image.EndInit();
                image.Freeze();
                return image;
            }
        }

        private void CategoryCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (SeverityPanel is null || BugDetailsPanel is null) return;
            var showBugFields = CategoryCombo.SelectedIndex is >= 0 and <= 2;
            SeverityPanel.Visibility = showBugFields ? Visibility.Visible : Visibility.Collapsed;
            BugDetailsPanel.Visibility = showBugFields ? Visibility.Visible : Visibility.Collapsed;
            if (IsLoaded) RefreshPrivacyPreview(this, new RoutedEventArgs());
        }

        private FeedbackDraft CreateDraft()
        {
            var category = CategoryCombo.SelectedIndex switch
            {
                0 => FeedbackCategory.Bug,
                1 => FeedbackCategory.Crash,
                2 => FeedbackCategory.ProblemReport,
                3 => FeedbackCategory.Praise,
                4 => FeedbackCategory.Comment,
                5 => FeedbackCategory.Suggestion,
                6 => FeedbackCategory.FeatureRequest,
                _ => FeedbackCategory.Other
            };
            var severity = SeverityCombo.SelectedIndex switch
            {
                0 => FeedbackSeverity.Low,
                1 => FeedbackSeverity.Medium,
                2 => FeedbackSeverity.High,
                _ => FeedbackSeverity.Critical
            };
            var includeDiagnostics = DiagnosticsCheck.IsChecked == true;
            var exportDiagnostics = ExportDiagnosticsContext.Capture();
            return new FeedbackDraft
            {
                Category = category,
                Severity = severity,
                Subject = SubjectText.Text.Trim(),
                Description = DescriptionText.Text.Trim(),
                StepsToReproduce = StepsText.Text.Trim(),
                ExpectedBehavior = ExpectedText.Text.Trim(),
                ActualBehavior = ActualText.Text.Trim(),
                OptionalEmail = EmailText.Text.Trim(),
                OptionalContactConsent = ContactConsentCheck.IsChecked == true && !string.IsNullOrWhiteSpace(EmailText.Text),
                IncludeDiagnostics = includeDiagnostics,
                PrivacyConsent = PrivacyConsentCheck.IsChecked == true,
                DiagnosticsText = includeDiagnostics ? BuildDiagnosticsPreview() : string.Empty,
                ExportErrorCategory = includeDiagnostics && exportDiagnostics.HasFailure ? exportDiagnostics.Category : (ExportErrorCategory?)null,
                ExportRecoveryAction = includeDiagnostics && exportDiagnostics.HasFailure ? exportDiagnostics.RecoveryAction : (ExportRecoveryAction?)null,
                ExportAttempts = includeDiagnostics && exportDiagnostics.HasFailure ? exportDiagnostics.Attempts : 0,
                ExportRolledBack = includeDiagnostics && exportDiagnostics.HasFailure && exportDiagnostics.RolledBack
            };
        }

        private FeedbackPackageOptions CreateOptions() => new()
        {
            ApplicationVersion = typeof(FeedbackWindow).Assembly.GetName().Version?.ToString(3) ?? "UNKNOWN",
            EnvironmentLines = GetInventorReleases(),
            CompressionMode = _compressionMode
        };

        private void RefreshPrivacyPreview(object sender, RoutedEventArgs e)
        {
            if (!IsLoaded) return;
            try
            {
                var attachments = _attachments.Select(row => row.Model).ToList();
                for (var i = 0; i < attachments.Count; i++) attachments[i].NeutralFileName = FeedbackAttachmentPolicy.NeutralName(i + 1);
                var preview = _service.Preview(CreateDraft(), attachments, CreateOptions());
                PrivacyPreview.Text = preview.PreviewText;
                CreateButton.IsEnabled = PrivacyConsentCheck.IsChecked == true &&
                                         !string.IsNullOrWhiteSpace(SubjectText.Text) &&
                                         !string.IsNullOrWhiteSpace(DescriptionText.Text);
            }
            catch (Exception ex)
            {
                PrivacyPreview.Text = "Privacy preview failed: " + ex.Message;
                CreateButton.IsEnabled = false;
            }
        }

        private void AddImages_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog
            {
                Filter = "Images (*.png;*.jpg;*.jpeg;*.bmp)|*.png;*.jpg;*.jpeg;*.bmp",
                Multiselect = true,
                Title = "Add feedback images"
            };
            if (dialog.ShowDialog(this) != true) return;
            foreach (var file in dialog.FileNames) AddFile(file);
        }

        private void AddFile(string path)
        {
            try
            {
                if (_attachments.Count >= FeedbackAttachmentPolicy.MaxFiles)
                    throw new InvalidOperationException($"A maximum of {FeedbackAttachmentPolicy.MaxFiles} images is allowed.");
                var attachment = FeedbackImageProcessor.SanitizeFile(path);
                _attachments.Add(new AttachmentRow(attachment, _attachments.Count + 1));
                RenumberAttachments();
                FeedbackResult.Text = "Image added and metadata removed: " + attachment.NeutralFileName;
            }
            catch (Exception ex)
            {
                FeedbackResult.Text = "Image was not added: " + ex.Message;
            }
            RefreshPrivacyPreview(this, new RoutedEventArgs());
        }

        private void PopulateCaptureModes()
        {
            for (var monitor = 1; monitor < ScreenCaptureService.MonitorCount; monitor++)
                CaptureModeCombo.Items.Add($"Monitor {monitor + 1}");
        }

        private void CaptureScreenshot_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (_attachments.Count >= FeedbackAttachmentPolicy.MaxFiles)
                    throw new InvalidOperationException($"A maximum of {FeedbackAttachmentPolicy.MaxFiles} images are allowed.");
                var handle = new WindowInteropHelper(this).Handle;
                ShowWindow(handle, SW_HIDE);
                BitmapSource screenshot;
                try
                {
                    var mode = CaptureModeCombo.SelectedIndex;
                    if (mode == 2)
                    {
                        var selector = new ScreenRegionSelectionWindow();
                        if (selector.ShowDialog() != true)
                            return;
                        if (selector.SelectedBounds is not { } bounds)
                            return;
                        screenshot = ScreenCaptureService.CaptureBounds(bounds);
                    }
                    else if (mode == 1)
                    {
                        screenshot = ScreenCaptureService.CaptureActiveWindow();
                    }
                    else if (mode >= 3)
                    {
                        screenshot = ScreenCaptureService.CaptureMonitor(mode - 3);
                    }
                    else
                    {
                        screenshot = ScreenCaptureService.CapturePrimaryScreen();
                    }
                }
                finally { ShowWindow(handle, SW_SHOW); }
                var attachment = FeedbackImageProcessor.SanitizeScreenshot(screenshot);
                _attachments.Add(new AttachmentRow(attachment, _attachments.Count + 1));
                RenumberAttachments();
                FeedbackResult.Text = "Screenshot captured, resized if needed and metadata removed.";
            }
            catch (Exception ex)
            {
                FeedbackResult.Text = "Screenshot capture failed: " + ex.Message;
            }
            RefreshPrivacyPreview(this, new RoutedEventArgs());
        }

        private void RemoveAttachment_Click(object sender, RoutedEventArgs e)
        {
            if (AttachmentList.SelectedItem is not AttachmentRow row) return;
            _attachments.Remove(row);
            RenumberAttachments();
            FeedbackResult.Text = "Image removed.";
            RefreshPrivacyPreview(this, new RoutedEventArgs());
        }

        private void RenumberAttachments()
        {
            var rows = _attachments.ToList();
            _attachments.Clear();
            for (var i = 0; i < rows.Count; i++) _attachments.Add(new AttachmentRow(rows[i].Model, i + 1));
        }

        private void AttachmentArea_DragEnter(object sender, DragEventArgs e)
        {
            e.Effects = e.Data.GetDataPresent(DataFormats.FileDrop) ? DragDropEffects.Copy : DragDropEffects.None;
            e.Handled = true;
        }

        private void AttachmentArea_Drop(object sender, DragEventArgs e)
        {
            if (!e.Data.GetDataPresent(DataFormats.FileDrop)) return;
            foreach (var file in (string[])e.Data.GetData(DataFormats.FileDrop)) AddFile(file);
            e.Handled = true;
        }

        private void OnPreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key != Key.V || (Keyboard.Modifiers & ModifierKeys.Control) == 0) return;
            if (!Clipboard.ContainsImage()) return;
            try
            {
                if (_attachments.Count >= FeedbackAttachmentPolicy.MaxFiles)
                    throw new InvalidOperationException($"A maximum of {FeedbackAttachmentPolicy.MaxFiles} images is allowed.");
                var image = Clipboard.GetImage() ?? throw new InvalidOperationException("Clipboard contains no image.");
                var attachment = FeedbackImageProcessor.SanitizeScreenshot(image);
                _attachments.Add(new AttachmentRow(attachment, _attachments.Count + 1));
                RenumberAttachments();
                FeedbackResult.Text = "Clipboard image added and metadata removed.";
            }
            catch (Exception ex)
            {
                FeedbackResult.Text = "Clipboard image was not added: " + ex.Message;
            }
            RefreshPrivacyPreview(this, new RoutedEventArgs());
            e.Handled = true;
        }

        private void Create_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                _result = null;
                CopyZipButton.IsEnabled = false;
                CreateButton.IsEnabled = false;
                FeedbackResult.Text = "Creating feedback ZIP...";
                var draft = CreateDraft();
                var attachments = _attachments.Select(row => row.Model).ToList();
                _result = _service.Create(draft, attachments, CreateOptions());
                FeedbackResult.Text = "ZIP: " + _result.ZipPath + Environment.NewLine + "SHA256: " + _result.Sha256;
                CopyZipButton.IsEnabled = true;
            }
            catch (Exception ex)
            {
                FeedbackResult.Text = "Feedback ZIP failed: " + ex.Message;
            }
            finally
            {
                RefreshPrivacyPreview(this, new RoutedEventArgs());
            }
        }

        private void CreateAndEmail_Click(object sender, RoutedEventArgs e)
        {
            _result = null;
            Create_Click(sender, new RoutedEventArgs());
            if (_result is not null)
            {
                CopyZipToClipboard();
                Email_Click(sender, new RoutedEventArgs());
            }
        }

        private void CopyZip_Click(object sender, RoutedEventArgs e) => CopyZipToClipboard();

        private void CopyZipToClipboard()
        {
            if (_result is null) return;
            try
            {
                Clipboard.SetFileDropList(new StringCollection { _result.ZipPath });
                FeedbackResult.Text = "ZIP copied to clipboard. Paste it into your email with Ctrl+V.";
            }
            catch (Exception ex)
            {
                FeedbackResult.Text = "Clipboard unavailable: " + ex.Message + Environment.NewLine +
                                      "Open the ZIP manually: " + _result.ZipPath;
            }
        }

        private void CopyEmail_Click(object sender, RoutedEventArgs e)
        {
            if (_result is null) return;
            try
            {
                Clipboard.SetText(_result.EmailDraft);
                FeedbackResult.Text = "Feedback email draft copied. Attach the ZIP manually.";
            }
            catch (Exception ex) { FeedbackResult.Text = "Clipboard unavailable: " + ex.Message; }
        }

        private void Email_Click(object sender, RoutedEventArgs e)
        {
            if (_result is null) return;
            var mailto = "mailto:" + ProductInfo.SupportEmail + "?subject=" + Uri.EscapeDataString(ProductInfo.DisplayName + " feedback - " + DateTime.Now.ToString("yyyy-MM-dd")) +
                         "&body=" + Uri.EscapeDataString(_result.EmailDraft);
            Process.Start(new ProcessStartInfo(mailto) { UseShellExecute = true });
        }

        private void OpenFolder_Click(object sender, RoutedEventArgs e)
        {
            if (_result is null) return;
            Process.Start(new ProcessStartInfo("explorer.exe", "/select,\"" + _result.ZipPath + "\"") { UseShellExecute = true });
        }

        private string BuildDiagnosticsPreview()
        {
            try
            {
                var options = new SupportBundleOptions
                {
                    OutputDirectory = Path.GetTempPath(),
                    IncludeSettingsSummary = false,
                    ApplicationVersion = typeof(FeedbackWindow).Assembly.GetName().Version?.ToString(3) ?? "UNKNOWN",
                    EnvironmentLines = GetInventorReleases(),
                    CompressionMode = _compressionMode
                };
                return new SupportBundleService().Preview(options).PreviewText;
            }
            catch (Exception ex)
            {
                return "Diagnostics preview unavailable: " + ex.Message;
            }
        }

        private static IEnumerable<string> GetInventorReleases()
        {
            const string root = @"SOFTWARE\Autodesk\Inventor\Releases";
            var lines = new List<string>();
            try
            {
                using var key = Registry.LocalMachine.OpenSubKey(root);
                if (key is null) { lines.Add("InventorRelease=REGISTRY_ROOT_NOT_FOUND"); return lines; }
                foreach (var name in key.GetSubKeyNames())
                {
                    using var release = key.OpenSubKey(name);
                    var version = release?.GetValue("ProductVersion") ?? release?.GetValue("Version") ?? "UNKNOWN";
                    lines.Add("InventorRelease=" + name + ";Version=" + version);
                }
            }
            catch (Exception ex) when (ex is System.Security.SecurityException or UnauthorizedAccessException or IOException)
            {
                lines.Add("InventorRelease=UNAVAILABLE");
            }
            return lines;
        }

        private static void PruneOldDrafts()
        {
            try
            {
                var folder = Path.Combine(Path.GetTempPath(), LogNames.AppDataFolderName, "Feedback");
                if (!Directory.Exists(folder)) return;
                var cutoff = DateTime.UtcNow.AddDays(-7);
                foreach (var file in Directory.EnumerateFiles(folder, LogNames.FeedbackPackagePrefix + "-*.zip"))
                {
                    if (File.GetLastWriteTimeUtc(file) < cutoff) File.Delete(file);
                }
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
        }

        private void Close_Click(object sender, RoutedEventArgs e) => Close();

        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);
        private const int SW_HIDE = 0;
        private const int SW_SHOW = 5;
    }
}
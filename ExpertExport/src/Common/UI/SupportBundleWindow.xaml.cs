using InventorExport.Engines;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using InventorExport.Engines.Support;
using Microsoft.Win32;

namespace ExpertExport.Common.UI
{
    public partial class SupportBundleWindow : Window
    {
        private readonly SupportBundleService _service = new();
        private readonly ZipCompressionMode _compressionMode;
        private SupportBundleResult? _result;

        public SupportBundleWindow(Window owner, ZipCompressionMode compressionMode = ZipCompressionMode.Optimal)
        {
            InitializeComponent();
            _compressionMode = compressionMode;
        InventorExport.UI.InventorThemeService.Apply(this);
            if (owner is { IsVisible: true })
                Owner = owner;
            Loaded += (_, _) =>
        {
            InventorExport.UI.Localization.LocalizationService.Apply(this);
            InventorExport.UI.Accessibility.AccessibilityService.Apply(this);
            RefreshPreview(this, new RoutedEventArgs());
        };
        }

        private SupportBundleOptions CreateOptions() => new()
        {
            OutputDirectory = Path.GetTempPath(),
            IncludeSettingsSummary = IncludeSettingsCheck.IsChecked == true,
            ApplicationVersion = typeof(SupportBundleWindow).Assembly.GetName().Version?.ToString() ?? "UNKNOWN",
            EnvironmentLines = GetInventorReleases(),
            CompressionMode = _compressionMode
        };

        private static IEnumerable<string> GetInventorReleases()
        {
            const string root = @"SOFTWARE\Autodesk\Inventor\Releases";
            var lines = new List<string>();
            try
            {
                using var key = Registry.LocalMachine.OpenSubKey(root);
                if (key is null)
                {
                    lines.Add("InventorRelease=REGISTRY_ROOT_NOT_FOUND");
                    return lines;
                }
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

        private void RefreshPreview(object sender, RoutedEventArgs e)
        {
            try
            {
                var preview = _service.Preview(CreateOptions());
                SupportPreview.Text = preview.PreviewText;
                SupportResult.Text = "Preview ready. No files have been collected or changed.";
            }
            catch (Exception ex)
            {
                SupportResult.Text = "Preview failed: " + ex.Message;
            }
        }

        private void Create_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                CreateButton.IsEnabled = false;
                SupportResult.Text = "Creating support bundle...";
                _result = _service.Create(CreateOptions());
                SupportResult.Text = "ZIP: " + _result.ZipPath + Environment.NewLine + "SHA256: " + _result.Sha256;
                CopyEmailButton.IsEnabled = true;
                EmailButton.IsEnabled = true;
                OpenFolderButton.IsEnabled = true;
            }
            catch (Exception ex)
            {
                SupportResult.Text = "Support bundle failed: " + ex.Message;
            }
            finally
            {
                CreateButton.IsEnabled = true;
            }
        }

        private void CopyEmail_Click(object sender, RoutedEventArgs e)
        {
            if (_result is null) return;
            try
            {
                Clipboard.SetText(_result.EmailDraft);
                SupportResult.Text = "Support email draft copied. ZIP: " + _result.ZipPath;
            }
            catch (Exception ex)
            {
                SupportResult.Text = "Clipboard unavailable: " + ex.Message;
            }
        }

        private void Email_Click(object sender, RoutedEventArgs e)
        {
            if (_result is null) return;
            var mailto = "mailto:" + ProductInfo.SupportEmail + "?subject=" + Uri.EscapeDataString(ProductInfo.DisplayName + " support - " + DateTime.Now.ToString("yyyy-MM-dd")) +
                         "&body=" + Uri.EscapeDataString(_result.EmailDraft);
            Process.Start(new ProcessStartInfo(mailto) { UseShellExecute = true });
        }

        private void OpenFolder_Click(object sender, RoutedEventArgs e)
        {
            if (_result is null) return;
            var argument = "/select,\"" + _result.ZipPath + "\"";
            Process.Start(new ProcessStartInfo("explorer.exe", argument) { UseShellExecute = true });
        }

        private void Close_Click(object sender, RoutedEventArgs e) => Close();
    }
}
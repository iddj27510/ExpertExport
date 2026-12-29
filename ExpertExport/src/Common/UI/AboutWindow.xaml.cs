using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Navigation;
using System.Windows.Threading;
using InventorExport.Core;
using InventorExport.Engines;

namespace InventorExport.UI;

public partial class AboutWindow : Window
{
    private readonly EntitlementService _entitlements;
    private CancellationTokenSource? _inventoryCts;
    private bool _isInventoryLoaded;

    public AboutWindow(Window owner, EntitlementService? entitlements = null)
    {
        _entitlements = entitlements ?? new EntitlementService();
        InitializeComponent();
        Owner = owner ?? throw new ArgumentNullException(nameof(owner));
        DataContext = this;
        InventorThemeService.Apply(this);
        Title = "About " + ProductInfo.DisplayName;
        ProductNameTextBlock.Text = ProductInfo.DisplayName;
        VersionTextBlock.Text = "Version " + GetDisplayVersion() + " (Build " + GetFileVersion() + ")";
        PublisherTextBlock.Text = ProductInfo.PublisherName;
        CopyrightTextBlock.Text = GetCopyright();
        HostTextBlock.Text = GetInventorHostName();
        RuntimeSupportTextBlock.Text = ProductInfo.RuntimeSupportSummary;
        RefreshLicenseStatus();
        _entitlements.Changed += OnEntitlementsChanged;
        Localization.LocalizationService.Apply(this);
        Closed += (_, _) =>
        {
            _inventoryCts?.Cancel();
            _entitlements.Changed -= OnEntitlementsChanged;
        };
    }

    public IReadOnlyList<SystemInventoryService.InventoryColorItem> Colors { get; private set; }
        = Array.Empty<SystemInventoryService.InventoryColorItem>();

    private async void ShowSysButton_Click(object sender, RoutedEventArgs e)
    {
        AboutPanel.Visibility = Visibility.Collapsed;
        AboutActions.Visibility = Visibility.Collapsed;
        SysPanel.Visibility = Visibility.Visible;
        SysActions.Visibility = Visibility.Visible;
        ReportTextBox.Focus();
        await LoadInventoryAsync(force: false);
    }

    private async void RefreshButton_Click(object sender, RoutedEventArgs e)
    {
        await LoadInventoryAsync(force: true);
    }

    private async Task LoadInventoryAsync(bool force)
    {
        if (_isInventoryLoaded && !force) return;
        _inventoryCts?.Cancel();
        _inventoryCts = new CancellationTokenSource();
        var token = _inventoryCts.Token;
        SysActions.IsEnabled = false;
        ReportTextBox.Text = "Collecting local system information...";
        try
        {
            var snapshot = await Dispatcher.InvokeAsync(
                () => SystemInventoryService.BuildSnapshot(),
                DispatcherPriority.Background);
            if (token.IsCancellationRequested) return;
            ReportTextBox.Text = snapshot.Report;
            Colors = snapshot.Colors;
            ColorItemsControl.ItemsSource = null;
            ColorItemsControl.ItemsSource = Colors;
            ReportTextBox.ScrollToHome();
            _isInventoryLoaded = true;
        }
        catch (OperationCanceledException)
        {
            // The window was closed or a newer refresh replaced this request.
        }
        catch (Exception ex)
        {
            ReportTextBox.Text = "The system information could not be collected completely." + Environment.NewLine +
                                 ex.GetType().Name + ": " + ex.Message;
            Colors = Array.Empty<SystemInventoryService.InventoryColorItem>();
            ColorItemsControl.ItemsSource = Colors;
        }
        finally
        {
            SysActions.IsEnabled = true;
        }
    }

    private void BackButton_Click(object sender, RoutedEventArgs e)
    {
        SysPanel.Visibility = Visibility.Collapsed;
        SysActions.Visibility = Visibility.Collapsed;
        AboutPanel.Visibility = Visibility.Visible;
        AboutActions.Visibility = Visibility.Visible;
    }

    private void CopyAboutButton_Click(object sender, RoutedEventArgs e)
    {
        var builder = new StringBuilder();
        builder.AppendLine(ProductInfo.DisplayName);
        builder.AppendLine("Version: " + GetDisplayVersion());
        builder.AppendLine("Build: " + GetFileVersion());
        builder.AppendLine("Publisher: " + ProductInfo.PublisherName);
        builder.AppendLine("Copyright: " + GetCopyright());
        builder.AppendLine("Host: " + GetInventorHostName());
        builder.AppendLine("Runtime support: " + ProductInfo.RuntimeSupportSummary);
        builder.AppendLine("License: Proprietary EULA");
        builder.AppendLine("Edition: " + (_entitlements.EffectiveEdition == Edition.Paid ? "Pro" : "Free"));
        builder.AppendLine("Licence model: Free 0 USD; Pro 45 USD one-time; no subscription.");
        builder.AppendLine(_entitlements.GetSupportSummary());
        builder.AppendLine("Website: " + ProductInfo.ProductUrl);
        builder.AppendLine("Support: " + ProductInfo.SupportEmail);
        builder.AppendLine("Support page: " + ProductInfo.SupportUrl);
        builder.AppendLine("EULA: https://iddj27510.github.io/ExpertExport-Public/eula.html");
        builder.AppendLine("Expert Export is an independent add-in and is not an Autodesk product.");
        CopyToClipboard(builder.ToString(), "Product information copied to clipboard.");
    }

    private void CopyButton_Click(object sender, RoutedEventArgs e)
    {
        CopyToClipboard(ReportTextBox.Text, "Report copied to clipboard.");
    }

    private void CopyColorsButton_Click(object sender, RoutedEventArgs e)
    {
        var builder = new StringBuilder();
        builder.AppendLine("EXPERT EXPORT - SYSTEM COLORS");
        builder.AppendLine("Generated UTC: " + DateTimeOffset.UtcNow.ToString("O", CultureInfo.InvariantCulture));
        builder.AppendLine();
        foreach (var color in Colors)
        {
            builder.AppendLine(color.Name + " | " + color.Argb + " | " + color.Rgb + " | " + color.Source);
        }
        CopyToClipboard(builder.ToString(), "Color values copied to clipboard.");
    }

    private void CopyColorButton_Click(object sender, RoutedEventArgs e)
    {
        if (sender is FrameworkElement element && element.Tag is SystemInventoryService.InventoryColorItem color)
        {
            CopyToClipboard(color.Name + " | " + color.Argb + " | " + color.Rgb, "Color copied to clipboard.");
        }
    }

    private void OpenLink_RequestNavigate(object sender, RequestNavigateEventArgs e)
    {
        try
        {
            Process.Start(new ProcessStartInfo(e.Uri.AbsoluteUri)
            {
                UseShellExecute = true
            });
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, "The link could not be opened." + Environment.NewLine + ex.Message,
                ProductInfo.DisplayName, MessageBoxButton.OK, MessageBoxImage.Warning);
        }
        e.Handled = true;
    }

    private void CopyToClipboard(string text, string successMessage)
    {
        try
        {
            Clipboard.SetText(text);
            ActionStatusText.Text = successMessage;
            ActionStatusText.Visibility = Visibility.Visible;
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, "Clipboard is not available." + Environment.NewLine + ex.Message,
                ProductInfo.DisplayName, MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private void ApprenticeServerInstallButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var inventorYear = SystemDetectionService.Current.InventorVersion.Year;
            var window = new ApprenticeServerInstallWindow(this, inventorYear);
            window.ShowDialog();
        }
        catch (Exception ex)
        {
            MessageBox.Show(this,
                "The Apprentice Server assistant could not be opened." + Environment.NewLine + ex.Message,
                ProductInfo.DisplayName, MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }
    private void LicenseButton_Click(object sender, RoutedEventArgs e)
    {
        var window = new LicenseWindow(this, _entitlements);
        window.ShowDialog();
        RefreshLicenseStatus();
    }

    private void OnEntitlementsChanged(object? sender, EventArgs e) => RefreshLicenseStatus();

    private void RefreshLicenseStatus()
    {
        EditionTextBlock.Text = _entitlements.EffectiveEdition == Edition.Paid ? "Pro" : "Free";
        LicenseStatusTextBlock.Text = _entitlements.StatusMessage;
    }

    private void CloseButton_Click(object sender, RoutedEventArgs e) => Close();

    private static string GetDisplayVersion()
    {
        var version = typeof(AboutWindow).Assembly.GetName().Version;
        if (version is null) return "Unknown";
        return version.Major + "." + version.Minor + "." + version.Build;
    }

    private static string GetFileVersion()
    {
        try
        {
            return FileVersionInfo.GetVersionInfo(typeof(AboutWindow).Assembly.Location).FileVersion ?? "Unknown";
        }
        catch
        {
            return "Unknown";
        }
    }

    private static string GetCopyright()
    {
        var copyright = typeof(AboutWindow).Assembly.GetCustomAttribute<AssemblyCopyrightAttribute>()?.Copyright;
        if (!string.IsNullOrWhiteSpace(copyright)) return copyright!;
        return "© " + DateTime.Now.Year + " " + ProductInfo.PublisherName + ". All rights reserved.";
    }

    private static string GetInventorHostName()
    {
        try
        {
            using var process = Process.GetCurrentProcess();
            var path = process.MainModule?.FileName;
            if (string.IsNullOrWhiteSpace(path)) return "Autodesk Inventor";
            return FileVersionInfo.GetVersionInfo(path).ProductName ?? "Autodesk Inventor";
        }
        catch
        {
            return "Autodesk Inventor";
        }
    }
}

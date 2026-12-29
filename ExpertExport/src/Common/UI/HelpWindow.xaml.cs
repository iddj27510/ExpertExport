using System;
using System.Windows;
using ExpertExport.Common.UI;
using InventorExport.Engines;

namespace InventorExport.UI;

public partial class HelpWindow : Window
{
    private readonly string _outputFolder;
    private readonly ZipCompressionMode _compressionMode;

    public HelpWindow(Window owner, string outputFolder, ZipCompressionMode compressionMode, string initialTab = "QuickStart")
    {
        InitializeComponent();
        _outputFolder = outputFolder;
        _compressionMode = compressionMode;
        InventorThemeService.Apply(this);
        VersionSupportTextBlock.Text = "Version " + GetDisplayVersion() + " | " + ProductInfo.RuntimeSupportSummary;
        if (owner is { IsVisible: true }) Owner = owner;
        if (string.Equals(initialTab, "Shortcuts", StringComparison.OrdinalIgnoreCase)) ShortcutsTab.IsSelected = true;
        if (string.Equals(initialTab, "Troubleshooting", StringComparison.OrdinalIgnoreCase)) TroubleshootingTab.IsSelected = true;
        Loaded += (_, _) =>
        {
            Localization.LocalizationService.Apply(this);
            Accessibility.AccessibilityService.Apply(this);
        };
    }

    private void OpenOutput_Click(object sender, RoutedEventArgs e)
    {
        try { UiFolderLauncher.OpenFolder(_outputFolder); }
        catch (System.Exception ex) { MessageBox.Show("Output folder could not be opened: " + ex.Message, ProductInfo.DisplayName, MessageBoxButton.OK, MessageBoxImage.Warning); }
    }

    private void OpenLogs_Click(object sender, RoutedEventArgs e)
    {
        try { UiFolderLauncher.OpenLogsFolder(); }
        catch (System.Exception ex) { MessageBox.Show("Logs folder could not be opened: " + ex.Message, ProductInfo.DisplayName, MessageBoxButton.OK, MessageBoxImage.Warning); }
    }
    private void Diagnostics_Click(object sender, RoutedEventArgs e) => new DiagnosticsWindow(this).ShowDialog();
    private void Support_Click(object sender, RoutedEventArgs e) => new SupportBundleWindow(this, _compressionMode).ShowDialog();

    private void OpenFullHelp_Click(object sender, RoutedEventArgs e)
    {
        var topic = HelpTabs.SelectedIndex switch
        {
            1 => "shortcuts",
            2 => "troubleshooting",
            _ => "quick-start"
        };
        try { HelpService.Open(topic); }
        catch (System.Exception ex) { MessageBox.Show("Help could not be opened: " + ex.Message, ProductInfo.DisplayName, MessageBoxButton.OK, MessageBoxImage.Warning); }
    }

    private void Close_Click(object sender, RoutedEventArgs e) => Close();

    private static string GetDisplayVersion()
    {
        var version = typeof(HelpWindow).Assembly.GetName().Version;
        return version is null ? "Unknown" : version.ToString(3);
    }
}
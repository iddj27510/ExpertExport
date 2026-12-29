using System;
using System.IO;
using System.Windows;
using InventorExport.Engines;
using Microsoft.Win32;

namespace InventorExport.UI;

public partial class DiagnosticsWindow : Window
{
    public DiagnosticsWindow(Window owner)
    {
        InitializeComponent();
        InventorThemeService.Apply(this);
        if (owner is { IsVisible: true }) Owner = owner;
        RefreshReport();
        Loaded += (_, _) =>
        {
            Localization.LocalizationService.Apply(this);
            Accessibility.AccessibilityService.Apply(this);
        };
    }

    private void RefreshReport() => ReportText.Text = SystemInventoryService.BuildReport();
    private void Refresh_Click(object sender, RoutedEventArgs e) => RefreshReport();
    private void Copy_Click(object sender, RoutedEventArgs e) => Clipboard.SetText(ReportText.Text);

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new SaveFileDialog
        {
            Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*",
            FileName = "ExpertExport-Diagnostics-" + DateTime.Now.ToString("yyyyMMdd-HHmmss") + ".txt",
            DefaultExt = ".txt",
            AddExtension = true
        };
        if (dialog.ShowDialog(this) == true) File.WriteAllText(dialog.FileName, ReportText.Text);
    }

    private void OpenLogs_Click(object sender, RoutedEventArgs e)
    {
        try { UiFolderLauncher.OpenLogsFolder(); }
        catch (Exception ex) { MessageBox.Show("Logs folder could not be opened: " + ex.Message, ProductInfo.DisplayName, MessageBoxButton.OK, MessageBoxImage.Warning); }
    }
    private void Close_Click(object sender, RoutedEventArgs e) => Close();
}
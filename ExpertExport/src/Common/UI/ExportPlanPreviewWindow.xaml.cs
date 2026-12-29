using System;
using System.Windows;
using InventorExport.Engines;

namespace InventorExport.UI;

public enum ExportPlanPreviewDecision
{
    Cancel,
    Edit,
    Continue
}

public partial class ExportPlanPreviewWindow : Window
{
    public ExportPlanPreviewWindow(ExportPlanPreview preview)
    {
        InitializeComponent();
        InventorThemeService.Apply(this);
        InventorExport.UI.Accessibility.AccessibilityService.Apply(this);
        DataContext = preview ?? throw new ArgumentNullException(nameof(preview));
    }

    public ExportPlanPreviewDecision Decision { get; private set; } = ExportPlanPreviewDecision.Cancel;

    private void ContinueButton_Click(object sender, RoutedEventArgs e) => Finish(ExportPlanPreviewDecision.Continue, true);

    private void EditButton_Click(object sender, RoutedEventArgs e) => Finish(ExportPlanPreviewDecision.Edit, false);

    private void CancelButton_Click(object sender, RoutedEventArgs e) => Finish(ExportPlanPreviewDecision.Cancel, false);

    private void Finish(ExportPlanPreviewDecision decision, bool dialogResult)
    {
        Decision = decision;
        try
        {
            DialogResult = dialogResult;
        }
        catch (InvalidOperationException)
        {
            Close();
        }
    }
}
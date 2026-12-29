using System;
using System.Windows;
using InventorExport.UI.Accessibility;
using InventorExport.UI.Localization;

namespace InventorExport.UI;

public partial class LocalInsightsNoticeWindow : Window
{
    private readonly MainViewModel _viewModel;

    public LocalInsightsNoticeWindow(Window owner, MainViewModel viewModel)
    {
        InitializeComponent();
        InventorExport.UI.InventorThemeService.Apply(this);
        Owner = owner ?? Application.Current?.MainWindow;
        _viewModel = viewModel;
        Closed += OnClosed;
        Loaded += (_, _) =>
        {
            LocalizationService.Apply(this);
            AccessibilityService.Apply(this);
        };
    }

    private void KeepEnabled_Click(object sender, RoutedEventArgs e)
    {
        if (_viewModel.AcknowledgeLocalInsightsNoticeCommand.CanExecute(null))
            _viewModel.AcknowledgeLocalInsightsNoticeCommand.Execute(null);
        Close();
    }

    private void Disable_Click(object sender, RoutedEventArgs e)
    {
        if (_viewModel.DisableLocalInsightsFromNoticeCommand.CanExecute(null))
            _viewModel.DisableLocalInsightsFromNoticeCommand.Execute(null);
        Close();
    }

    private void OnClosed(object? sender, EventArgs e)
    {
        if (_viewModel.AcknowledgeLocalInsightsNoticeCommand.CanExecute(null))
            _viewModel.AcknowledgeLocalInsightsNoticeCommand.Execute(null);
    }
}
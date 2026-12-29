using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using InventorExport.Core;
using InventorExport.Engines;
using InventorExport.UI.Accessibility;
using InventorExport.UI.Localization;

namespace InventorExport.UI;

public partial class ExportScopeWindow : Window
{
    private readonly ExportScopeViewModel _viewModel;

    public ExportScopeWindow(
        IDocumentCollector collector,
        UserSettings settings,
        IActiveProjectStatusProvider? projectStatusProvider = null)
    {
        InitializeComponent();
        InventorExport.UI.InventorThemeService.Apply(this);
        _viewModel = new ExportScopeViewModel(collector, settings, projectStatusProvider);
        DataContext = _viewModel;
        Loaded += OnLoaded;
        Closed += OnClosed;
    }

    public CandidateCollectionResult? Result { get; private set; }

    private void ThicknessFilter_TextChanged(object sender, TextChangedEventArgs e)
    {
        if (TryFindResource("ScopeCandidateView") is CollectionViewSource source)
            source.View.Refresh();
    }

    private void ScopeCandidate_Filter(object sender, FilterEventArgs e)
    {
        if (e.Item is not ExportCandidate candidate)
        {
            e.Accepted = false;
            return;
        }
        e.Accepted = _viewModel is null || _viewModel.MatchesThicknessFilter(candidate.ThicknessMm);
    }

    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        LocalizationService.Apply(this);
        AccessibilityService.Apply(this);
    }

    private void ApplyButton_Click(object sender, RoutedEventArgs e)
    {
        if (_viewModel.Result is null)
            return;
        Result = _viewModel.Result;
        DialogResult = true;
    }

    private void CloseButton_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
    }

    private void OnClosed(object? sender, EventArgs e)
    {
        _viewModel.CancelPreviewCommand.Execute(null);
        Loaded -= OnLoaded;
        Closed -= OnClosed;
    }
}

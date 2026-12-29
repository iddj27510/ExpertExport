using System;
using System.ComponentModel;
using InventorExport.UI.Accessibility;
using InventorExport.UI.Localization;
using InventorExport.UI.Automation;
using System.Linq;
using System.Diagnostics;
using System.IO;
using System.Windows.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using InventorExport.Core;
using InventorExport.Core.Diagnostics;
using InventorExport.Core.Telemetry;
using InventorExport.Engines;

namespace InventorExport.UI;

public partial class MainWindow : Window
{
    private readonly UserSettings _settings;
    private MainViewModel? _viewModel;
    private DataGridColumnSizer? _columnSizer;
    private bool _themeRefreshScheduled;

    public MainWindow(UserSettings settings, IDocumentCollector collector, IExportEngine? exportEngine = null, string? inventorLanguage = null, AutomationWorkerService? automationWorker = null, EntitlementService? entitlements = null, TelemetryService? telemetry = null, IExportWorkflowService? exportWorkflow = null)
    {
        automationWorker?.AttachToDispatcher(Dispatcher);
        WindowKeyboardService.Initialize();
        InitializeComponent();
        InventorExport.UI.InventorThemeService.Apply(this);
        _settings = settings ?? throw new ArgumentNullException(nameof(settings));
        var viewModel = new MainViewModel(settings, collector, exportEngine, inventorLanguage, automationWorker: automationWorker, entitlements: entitlements, telemetry: telemetry, exportWorkflow: exportWorkflow);
        _viewModel = viewModel;
        viewModel.CloseRequested += Close;
        viewModel.LayoutSettled += OnLayoutSettled;
        viewModel.PropertyChanged += OnViewModelPropertyChanged;
        Loaded += OnLoaded;
        SystemParameters.StaticPropertyChanged += OnSystemParametersChanged;
        Closed += OnClosed;
        LocalUiAutomationBridge.Start(this);
    }

    private async void OnLoaded(object sender, RoutedEventArgs e)
    {
        // Return from Loaded promptly so WPF can show the window before full visual-tree passes.
        await Dispatcher.Yield(DispatcherPriority.ApplicationIdle);

        LocalizationService.Apply(this);
        AccessibilityService.Apply(this);
        if (_viewModel is not null)
            DataContext = _viewModel;
        MainContentGrid.Visibility = Visibility.Visible;
        LoadingOverlay.Visibility = Visibility.Collapsed;
        if (_viewModel is not null && _viewModel.ShowOnboarding)
        {
            var onboarding = new OnboardingWindow(this, _settings);
            onboarding.ShowDialog();
        }

        if (_viewModel is { ShowLocalInsightsNotice: true })
        {
            var notice = new LocalInsightsNoticeWindow(this, _viewModel);
            notice.ShowDialog();
        }

        if (!_themeRefreshScheduled)
        {
            _themeRefreshScheduled = true;
            _ = Dispatcher.BeginInvoke(new Action(() =>
            {
                try
                {
                    InventorThemeService.RefreshIfNeeded();
                    InventorThemeService.Apply(this);
                }
                catch
                {
                    // Cached/default theme remains usable if live COM inspection is unavailable.
                }
            }), System.Windows.Threading.DispatcherPriority.ApplicationIdle);
        }

        _columnSizer = new DataGridColumnSizer(CandidateGrid);
        _columnSizer.Attach();
        _columnSizer.RequestSettle();

        if (_viewModel is not null)
            await _viewModel.InitializeAsync();
    }

    private void ThicknessFilter_TextChanged(object sender, TextChangedEventArgs e)
    {
        if (TryFindResource("CandidateView") is CollectionViewSource source)
            source.View.Refresh();
    }

    private void Candidate_Filter(object sender, FilterEventArgs e)
    {
        if (e.Item is not PreFlightCandidate candidate || _viewModel is null)
        {
            e.Accepted = _viewModel is null;
            return;
        }
        e.Accepted = _viewModel.MatchesThicknessFilter(candidate.Model.ThicknessMm);
    }

    private void OnSystemParametersChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (string.Equals(e.PropertyName, nameof(SystemParameters.HighContrast), StringComparison.Ordinal))
            AccessibilityService.Apply(this);
    }

    private void OnAboutRequested(object sender, RoutedEventArgs e)
    {
        try
        {
            var window = new AboutWindow(this, _viewModel?.Entitlements);
            window.ShowDialog();
            _viewModel?.RefreshEntitlements();
        }
        catch (Exception ex)
        {
            InventorExport.Engines.Diagnostics.LocalLog.Write(
                InventorExport.Core.Diagnostics.LocalLogLevel.Error,
                "About window failed: " + ex);
            MessageBox.Show(this, "About window failed: " + ex.Message, ProductInfo.DisplayName, MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private static void OpenButtonMenu(object sender)
    {
        if (sender is not Button button || button.ContextMenu is null) return;
        button.ContextMenu.PlacementTarget = button;
        button.ContextMenu.IsOpen = true;
    }

    private void OnHelpMenuRequested(object sender, RoutedEventArgs e) => OpenButtonMenu(sender);
    private void OnSupportMenuRequested(object sender, RoutedEventArgs e) => OpenButtonMenu(sender);

    private void OnHelpRequested(object sender, RoutedEventArgs e)
    {
        var tab = (sender as MenuItem)?.Tag as string ?? "QuickStart";
        var compression = ZipCompressionModeExtensions.ParseValue(_settings.ZipCompression);
        new HelpWindow(this, _viewModel?.OutputFolder ?? string.Empty, compression, tab).ShowDialog();
    }

    private void OnDiagnosticsRequested(object sender, RoutedEventArgs e)
    {
        CrashReportTracker.Default.RecordAction(CrashReportAction.DiagnosticsOpened);
        new DiagnosticsWindow(this).ShowDialog();
    }

    private void OnSupportRequested(object sender, RoutedEventArgs e)
    {
        CrashReportTracker.Default.RecordAction(CrashReportAction.SupportOpened);
        var compression = ZipCompressionModeExtensions.ParseValue(_settings.ZipCompression);
        new ExpertExport.Common.UI.SupportBundleWindow(this, compression).ShowDialog();
    }

    private void OnFeedbackRequested(object sender, RoutedEventArgs e)
    {
        CrashReportTracker.Default.RecordAction(CrashReportAction.FeedbackOpened);
        var compression = ZipCompressionModeExtensions.ParseValue(_settings.ZipCompression);
        new ExpertExport.Common.UI.FeedbackWindow(this, compression).ShowDialog();
    }

    private void OnOpenOutputFolderRequested(object sender, RoutedEventArgs e)
    {
        var path = _viewModel?.OutputFolder ?? string.Empty;
        if (string.IsNullOrWhiteSpace(path))
        {
            MessageBox.Show(this, "Configure an export output folder first.", ProductInfo.DisplayName, MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        try { UiFolderLauncher.OpenFolder(path); }
        catch (Exception ex) { MessageBox.Show(this, "Output folder could not be opened: " + ex.Message, ProductInfo.DisplayName, MessageBoxButton.OK, MessageBoxImage.Warning); }
    }

    private void OnOpenLogsFolderRequested(object sender, RoutedEventArgs e)
    {
        try { UiFolderLauncher.OpenLogsFolder(); }
        catch (Exception ex) { MessageBox.Show(this, "Logs folder could not be opened: " + ex.Message, ProductInfo.DisplayName, MessageBoxButton.OK, MessageBoxImage.Warning); }
    }
    private void OnLayoutSettled()
    {
        if (_viewModel is { IsBusy: true })
            return;

        _columnSizer?.RequestSettle();
    }

    private void OnViewModelPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(MainViewModel.IsBatchReplaceExpanded))
        {
            OnLayoutSettled();
            return;
        }

        if (e.PropertyName == nameof(MainViewModel.IsSummaryExpanded) &&
            _viewModel is { IsSummaryExpanded: false })
        {
            OnLayoutSettled();
        }
    }

    private void TestResizeNameColumn_Click(object sender, RoutedEventArgs e)
    {
        var column = CandidateGrid.Columns.FirstOrDefault(candidate =>
            string.Equals(candidate.Header?.ToString(), "Name", StringComparison.Ordinal));
        if (column is null)
            return;

        var target = Math.Max(column.MinWidth, column.ActualWidth - 70);
        column.Width = new DataGridLength(target, DataGridLengthUnitType.Pixel);
    }

    internal void ExecuteLocalAutomationCommand(string command)
    {
        switch ((command ?? string.Empty).Trim())
        {
            case "OpenDiagnostics":
                OnDiagnosticsRequested(this, new RoutedEventArgs());
                break;
            case "OpenHelpQuickStart":
                OnHelpRequested(new MenuItem { Tag = "QuickStart" }, new RoutedEventArgs());
                break;
            case "OpenSupportBundle":
                OnSupportRequested(this, new RoutedEventArgs());
                break;
            case "OpenFeedback":
                OnFeedbackRequested(this, new RoutedEventArgs());
                break;
            case "CrashReportSmoke":
                Dispatcher.BeginInvoke(new Action(() =>
                {
                    throw new InvalidOperationException("Expert Export crash report runtime smoke.");
                }), DispatcherPriority.ApplicationIdle);
                break;
            case "OpenAbout":
                OnAboutRequested(this, new RoutedEventArgs());
                break;
            default:
                throw new InvalidOperationException("Unknown local UI automation command: " + command);
        }
    }

    private void OnClosed(object? sender, EventArgs e)
    {
        LocalUiAutomationBridge.Detach(this);
        if (_viewModel is not null)
        {
            _viewModel.CloseRequested -= Close;
            SystemParameters.StaticPropertyChanged -= OnSystemParametersChanged;
            _viewModel.LayoutSettled -= OnLayoutSettled;
            _viewModel.PropertyChanged -= OnViewModelPropertyChanged;
        }

        _columnSizer?.Dispose();
        _columnSizer = null;
        _viewModel?.Shutdown();
    }


}
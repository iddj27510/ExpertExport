using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Windows.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using InventorExport.Core;
using InventorExport.Core.Diagnostics;
using InventorExport.Core.History;
using InventorExport.Core.Telemetry;

using Microsoft.Win32;
using System.Windows;
using InventorExport.Engines;
using InventorExport.Engines.Diagnostics;
using InventorExport.UI.Localization;
using InventorExport.UI.Automation;

namespace InventorExport.UI;

public sealed partial class MainViewModel : ObservableObject
{
    private LanguageOption _selectedLanguage = LocalizationService.GetLanguageOption("en");
    private readonly Func<ExportPlanPreview, ExportPlanPreviewDecision> _confirmExportPlan;
    private readonly Action _editExportScope;
    private readonly Action<string> _openOutputFolder;
    private readonly IExportWorkflowService? _exportWorkflow;
    public MainViewModel(UserSettings settings, IDocumentCollector collector, IExportEngine? exportEngine = null, string? inventorLanguage = null, AutomationWorkerService? automationWorker = null, EntitlementService? entitlements = null, TelemetryService? telemetry = null, Func<ExportPlanPreview, ExportPlanPreviewDecision>? confirmExportPlan = null, Action? editExportScope = null, IExportWorkflowService? exportWorkflow = null, Action<string>? openOutputFolder = null, ITelemetryTransport? telemetryTransport = null)
    {
        _settings = settings ?? throw new ArgumentNullException(nameof(settings));
        _collector = collector ?? throw new ArgumentNullException(nameof(collector));
        _exportEngine = exportEngine;
        _exportWorkflow = exportWorkflow ?? (exportEngine is null ? null : new ExportWorkflowService(exportEngine));
        _confirmExportPlan = confirmExportPlan ?? (preview =>
        {
            var window = new ExportPlanPreviewWindow(preview);
            var owner = System.Windows.Application.Current?.MainWindow;
            if (owner is not null && owner.IsVisible)
            {
                window.Owner = owner;
            }
            else
            {
                window.WindowStartupLocation = System.Windows.WindowStartupLocation.CenterScreen;
            }
            window.ShowDialog();
            return window.Decision;
        });
        _editExportScope = editExportScope ?? OpenExportScope;
        _openOutputFolder = openOutputFolder ?? UiFolderLauncher.OpenFolder;
        _automationWorker = automationWorker;
        if (_automationWorker is not null)
        {
            _automationWorker.StatusChanged += OnAutomationWorkerStatusChanged;
            _automationWorker.ProcessingChanged += OnAutomationWorkerProcessingChanged;
            _automationWorker.StoreChanged += OnAutomationWorkerStoreChanged;
            _automationWorkerIsProcessing = _automationWorker.IsProcessing;
            QueueStatusText = _automationWorker.CurrentStatus;
        }
        _entitlements = entitlements ?? new EntitlementService();
        _entitlements.Changed += OnEntitlementsChanged;
        _historyService = new SessionHistoryService(new SessionHistoryStore(), _entitlements);
        _historyEnabled = _settings.SessionHistoryEnabled;
        _localInsightsEnabled = _settings.LocalInsightsEnabled;
        var telemetryEnvironment = SystemDetectionService.Current;
        var telemetryStateStore = telemetryTransport is null ? null : new TelemetryStateStore();
        _telemetry = telemetry ?? new TelemetryService(
            new TelemetryEnvironment(
                typeof(MainViewModel).Assembly.GetName().Version?.ToString() ?? "Unknown",
                telemetryEnvironment.InventorVersion.Year?.ToString() ?? "Unknown",
                TelemetryEnvironment.CoarsenWindowsVersion(Environment.OSVersion.Version)),
            _settings.TelemetryLevel,
            telemetryTransport,
            telemetryStateStore);
        _telemetryDelivery = new TelemetryDeliveryCoordinator(_telemetry);
        _telemetryDeliveryTimer = new DispatcherTimer { Interval = TimeSpan.FromMinutes(1) };
        _telemetryDeliveryTimer.Tick += async (_, _) => await FlushTelemetryAutomaticAsync();
        if (_telemetry.IsTransportConfigured)
            _telemetryDeliveryTimer.Start();
        _selectedTelemetryLevelOption = TelemetryLevelOptions.FirstOrDefault(option => option.Level == _telemetry.Level)
                                       ?? TelemetryLevelOptions[0];
        _loggingEnabled = _settings.EnableLogging;
        _selectedLogLevel = LogLevelOptions.FirstOrDefault(option => option.Level == _settings.LogLevel)
                            ?? LogLevelOptions.First(option => option.Level == LocalLogLevel.Info);
        LocalLog.Configure(_loggingEnabled, _settings.LogLevel);
        RefreshLoggingStatus();

        _selectedLevel = Enum.TryParse(_settings.UserLevel, true, out UserLevel level)
            ? level
            : UserLevel.Standard;
        var configuredLanguage = _settings.GetValue<string>("Language", string.Empty);
        LocalizationService.SetLanguage(string.IsNullOrWhiteSpace(configuredLanguage)
            ? LocalizationService.DetectInventorLanguage(inventorLanguage)
            : configuredLanguage);
        _selectedLanguage = LocalizationService.GetLanguageOption(LocalizationService.CurrentLanguage);
        _selectedSourceMode = _settings.SourceMode switch
        {
            "FOLDER" => "Folder Scan",
            "ACTIVE" => "Active Document",
            _ => "Smart"
        };
        _sourceFolder = _settings.SourceFolder;
        _outputFolder = _settings.OutputFolder;
        _selectedOutputLayout = OutputLayoutExtensions.ToDisplayName(OutputLayoutExtensions.Parse(_settings.GetValue("OutputLayoutMode", "Flat")));
        _fileNameTemplate = _settings.FileNameTemplate;
        _outerProfileLayer = _settings.OuterProfileLayer;
        _interiorProfilesLayer = _settings.InteriorProfilesLayer;
        _selectedCollisionMode = string.Equals(_settings.CollisionMode, "SKIP", StringComparison.OrdinalIgnoreCase)
            ? "Skip"
            : "Version";
        _selectedDxfVersion = _settings.DxfVersion;
        var configuredTargetLengthUnit = _settings.GetValue("TargetLengthUnit", "Document units") ?? "Document units";
        _selectedTargetLengthUnit = TargetLengthUnits.Contains(configuredTargetLengthUnit, StringComparer.OrdinalIgnoreCase)
            ? configuredTargetLengthUnit
            : "Document units";
        _selectedZipCompression = ZipCompressionModeExtensions.ParseValue(_settings.ZipCompression).ToDisplayName();
        try { _selectedExportFormat = ExportFormatExtensions.Parse(_settings.GetValue("ExportFormat", "DXF")).ToDisplayName(); }
        catch { _selectedExportFormat = "DXF"; }
        ExportFormats = BuildAvailableExportFormats();
        if (ExportFormats.Count > 0 && !ExportFormats.Contains(_selectedExportFormat, StringComparer.OrdinalIgnoreCase))
            _selectedExportFormat = ExportFormats[0];
        _keepFlatPattern = _settings.KeepFlatPattern;
        _includeSubfolders = _settings.IncludeSubfolders;
        _includeAssemblies = _settings.IncludeAssemblies;
        _autoCollectEnabled = _settings.GetValue("AutoCollect", true);

        _watchFolder = _settings.GetValue("WatchFolder", string.Empty) ?? string.Empty;
        _watchIncludeSubfolders = _settings.GetValue("WatchSubfolders", false);
        _isQueuePaused = _settings.GetValue("QueuePaused", false);
        _automationWorker?.SetPaused(_isQueuePaused);
        _scheduleTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(RuntimeLimits.SchedulePollingSeconds) };
        _scheduleTimer.Tick += (_, _) => ProcessDueSchedules();
        _queueStore.Changed += OnQueueStoreChanged;
        _watchMonitor.Detected += OnWatchFileDetected;
        _scheduleTimer.Start();

        _autoCollectTimer = new DispatcherTimer { Interval = AutoCollectDebounce };
        _autoCollectTimer.Tick += async (_, _) =>
        {
            _autoCollectTimer.Stop();
            await CollectAsync();
        };

        ApplyCommand = new RelayCommand(Apply);
        OpenExportScopeCommand = new RelayCommand(OpenExportScope);
        ExportSettingsCommand = new RelayCommand(ExportSettings);
        ImportSettingsCommand = new RelayCommand(ImportSettings);
        CollectCommand = new AsyncRelayCommand(CollectAsync);
        UseSelectedSmartDocumentCommand = new RelayCommand(UseSelectedSmartDocument);
        ScanConfiguredFolderCommand = new RelayCommand(ScanConfiguredFolder);
        // Public command names remain stable for XAML bindings; the handlers support every selected format.
        ExportDxfCommand = new AsyncRelayCommand(ExportSelectedAsync);
        RetryFailedCommand = new AsyncRelayCommand(RetryFailedAsync);
        SkipFailedCommand = new RelayCommand(SkipFailed, () => !_isBusy);
        OpenOutputFolderCommand = new RelayCommand(OpenOutputFolder, () => !_isBusy);
        PauseExportCommand = new RelayCommand(PauseExport, () => _exportCts is not null && !_isExportPaused);
        ResumeExportCommand = new RelayCommand(ResumeExport, () => _isExportPaused);
        ExportBomCsvCommand = new RelayCommand(() => SaveBomReport(false));
        ExportBomJsonCommand = new RelayCommand(() => SaveBomReport(true));
        OpenExportManifestCommand = new RelayCommand(OpenExportManifest, () => !string.IsNullOrWhiteSpace(LastExportManifestPath) && File.Exists(LastExportManifestPath));
        VerifyDxfCommand = new AsyncRelayCommand(VerifyExportsAsync);
        SummaryCommand = new RelayCommand(GenerateSummary);
        RefreshNamingPreviewCommand = new RelayCommand(() =>
        {
            RefreshNamingPreview();
            NotifyLayoutSettled();
        });
        SavePresetCommand = new RelayCommand(SavePreset, () => !string.IsNullOrWhiteSpace(PresetName));
        DeletePresetCommand = new RelayCommand(DeletePreset, () => SelectedPreset is not null);
        ApplyPresetCommand = new RelayCommand(ApplyPreset, () => SelectedPreset is not null);
        ToggleBatchReplaceCommand = new RelayCommand(() => IsBatchReplaceExpanded = !IsBatchReplaceExpanded);
        ApplyBatchRenameCommand = new RelayCommand(ApplyBatchRename);
        UndoBatchRenameCommand = new RelayCommand(UndoBatchRename, () => _activeBatchRename is not null);
        ResetBatchRenameCommand = new RelayCommand(ResetBatchRename);
        CloseSummaryCommand = new RelayCommand(() => IsSummaryExpanded = false);
        CopySummaryCommand = new RelayCommand(CopySummary, () => !string.IsNullOrWhiteSpace(_sessionSummary));
        SaveSummaryCommand = new RelayCommand(SaveSummary, () => !string.IsNullOrWhiteSpace(_sessionSummary));
        RefreshHistoryCommand = new RelayCommand(RefreshHistory);
        BackupHistoryCommand = new RelayCommand(BackupHistory);
        RestoreHistoryCommand = new RelayCommand(RestoreHistory);
        SaveHistoryCommand = new RelayCommand(SaveCurrentSessionToHistory, () => HistoryEnabled && _historyService.IsRecordingAvailable && !string.IsNullOrWhiteSpace(_sessionSummary));
        ExportHistoryCommand = new RelayCommand(ExportHistory, () => HistoryRecords.Count > 0);
        DeleteHistoryCommand = new RelayCommand(DeleteSelectedHistory, () => SelectedHistoryRecord is not null);
        DeleteAllHistoryCommand = new RelayCommand(DeleteAllHistory, () => HistoryRecords.Count > 0);
        ApplyLocalSuggestionCommand = new RelayCommand(ApplyLocalSuggestion, () => LocalInsightsEnabled && !IsBusy && _localSuggestion?.HasSuggestion == true);
        ClearLocalInsightsCommand = new RelayCommand(ClearLocalInsights, () => LocalInsightsEnabled && !IsBusy);
        AcknowledgeLocalInsightsNoticeCommand = new RelayCommand(AcknowledgeLocalInsightsNotice, () => ShowLocalInsightsNotice);
        DisableLocalInsightsFromNoticeCommand = new RelayCommand(DisableLocalInsightsFromNotice, () => ShowLocalInsightsNotice);
        CopyTelemetrySummaryCommand = new RelayCommand(CopyTelemetrySummary, () => _telemetry.EventCount > 0);
        ClearTelemetryDataCommand = new RelayCommand(ClearTelemetryData, () => _telemetry.EventCount > 0);
        SendTelemetryNowCommand = new AsyncRelayCommand(SendTelemetryNowAsync, () => _telemetry.EventCount >= TelemetryService.MinimumTransportEventCount);
        OpenLogFolderCommand = new RelayCommand(OpenLogFolder);
        CancelExportCommand = new RelayCommand(
            () => { _exportCts?.Cancel(); _verifyCts?.Cancel(); _automationWorker?.RequestCancelCurrent(); },
            () => _exportCts is not null || _verifyCts is not null || _automationWorkerIsProcessing);
        SelectAllCommand = new RelayCommand(() => SetAllSelections(true));
        SelectNoneCommand = new RelayCommand(() => SetAllSelections(false));
        ValidateSelectionCommand = new RelayCommand(ValidateSelection);
        CloseCommand = new RelayCommand(Close);
        ResetToDefaultsCommand = new RelayCommand(ResetToDefaults, () => !IsBusy);
        OpenQueueCommand = new RelayCommand(OpenQueue);
        OpenAutomationCommand = new RelayCommand(OpenAutomation, () => CanUseAutomation);
        EnqueueSelectedCommand = new RelayCommand(EnqueueSelected);
        PackageQueueOutputsCommand = new RelayCommand(PackageQueueOutputs);
        StartWatchCommand = new RelayCommand(StartWatch, () => CanUseWatchFolder && !IsWatchRunning && !string.IsNullOrWhiteSpace(WatchFolder));
        StopWatchCommand = new RelayCommand(StopWatch, () => IsWatchRunning);
        PauseQueueCommand = new RelayCommand(PauseQueue, () => !IsQueuePaused);
        ResumeQueueCommand = new RelayCommand(ResumeQueue, () => IsQueuePaused);
        CancelQueueCommand = new RelayCommand(() => _automationWorker?.RequestCancelCurrent(), () => _automationWorkerIsProcessing);
        RetryQueueFailedCommand = new RelayCommand(RetryQueueFailed);
        RemoveQueueItemCommand = new RelayCommand(RemoveSelectedQueueItem, () => SelectedQueueItem is not null && SelectedQueueItem.Status != "Processing");
        ClearQueueCompletedCommand = new RelayCommand(ClearCompletedQueueItems);
        if (IsQueuePaused)
            QueueStatusText = LocalizationService.Translate("Queue paused.");

        RefreshTelemetrySummary();
        _telemetry.Changed += OnTelemetryChanged;
        CrashReportTracker.Default.RecordAction(CrashReportAction.MainWindowOpened);
        _suppressAutoCollect = false;
    }

    public RelayCommand ResetToDefaultsCommand { get; }

    public IReadOnlyList<LanguageOption> SupportedLanguages => LocalizationService.GetSupportedLanguages();

    public LanguageOption SelectedLanguage
    {
        get => _selectedLanguage;
        set
        {
            if (value is null || !SetProperty(ref _selectedLanguage, value))
                return;

            LocalizationService.SetLanguage(value.Code);
            _settings.SetValue("User", "Language", value.Code);
            _settings.Save();
            OnPropertyChanged(nameof(ModeDescription));
            OnPropertyChanged(nameof(QuickExportSettingsSummary));
            OnPropertyChanged(nameof(ExportActionText));
            OnPropertyChanged(nameof(VerifyActionText));
            OnPropertyChanged(nameof(IssuesHeader));
        }
    }

    public bool ShowOnboarding => !_settings.OnboardingCompleted;

    public event Action? CloseRequested;

    public event Action? LayoutSettled;

public sealed class SmartDocumentOption
{
    public SmartDocumentOption(OpenDocumentSnapshot document)
    {
        FullPath = document.FullPath;
        Kind = document.Kind;
        Label = string.IsNullOrWhiteSpace(document.DisplayName) ? FullPath : document.DisplayName + " [" + Kind + "]";
    }

    public string FullPath { get; }

    public InventorDocumentKind Kind { get; }

    public string Label { get; }
}
}

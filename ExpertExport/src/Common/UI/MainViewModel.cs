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

        ApplyCommand = CreateTrackedCommand(Apply, TelemetryFeature.ApplyWorkspace);
        OpenExportScopeCommand = CreateTrackedCommand(OpenExportScope, TelemetryFeature.OpenExportScope);
        ExportSettingsCommand = CreateTrackedCommand(ExportSettings, TelemetryFeature.ExportSettings);
        ImportSettingsCommand = CreateTrackedCommand(ImportSettings, TelemetryFeature.ImportSettings);
        CollectCommand = CreateTrackedAsyncCommand(CollectAsync, TelemetryFeature.CollectDocuments);
        UseSelectedSmartDocumentCommand = CreateTrackedCommand(UseSelectedSmartDocument, TelemetryFeature.UseSmartDocument);
        ScanConfiguredFolderCommand = CreateTrackedCommand(ScanConfiguredFolder, TelemetryFeature.ScanConfiguredFolder);
        // Public command names remain stable for XAML bindings; the handlers support every selected format.
        ExportDxfCommand = CreateTrackedAsyncCommand(ExportSelectedAsync, TelemetryFeature.ExportSelected);
        RetryFailedCommand = CreateTrackedAsyncCommand(RetryFailedAsync, TelemetryFeature.RetryFailed);
        SkipFailedCommand = CreateTrackedCommand(SkipFailed, TelemetryFeature.SkipFailed, () => !_isBusy);
        OpenOutputFolderCommand = CreateTrackedCommand(OpenOutputFolder, TelemetryFeature.OpenOutputFolder, () => !_isBusy);
        PauseExportCommand = CreateTrackedCommand(PauseExport, TelemetryFeature.PauseExport, () => _exportCts is not null && !_isExportPaused);
        ResumeExportCommand = CreateTrackedCommand(ResumeExport, TelemetryFeature.ResumeExport, () => _isExportPaused);
        ExportBomCsvCommand = CreateTrackedCommand(() => SaveBomReport(false), TelemetryFeature.ExportBomCsv);
        ExportBomJsonCommand = CreateTrackedCommand(() => SaveBomReport(true), TelemetryFeature.ExportBomJson);
        OpenExportManifestCommand = CreateTrackedCommand(OpenExportManifest, TelemetryFeature.OpenExportManifest, () => !string.IsNullOrWhiteSpace(LastExportManifestPath) && File.Exists(LastExportManifestPath));
        VerifyDxfCommand = CreateTrackedAsyncCommand(VerifyExportsAsync, TelemetryFeature.VerifyExports);
        SummaryCommand = CreateTrackedCommand(GenerateSummary, TelemetryFeature.GenerateSummary);
        RefreshNamingPreviewCommand = CreateTrackedCommand(() =>
        {
            RefreshNamingPreview();
            NotifyLayoutSettled();
        }, TelemetryFeature.RefreshNamingPreview);
        SavePresetCommand = CreateTrackedCommand(SavePreset, TelemetryFeature.SavePreset, () => !string.IsNullOrWhiteSpace(PresetName));
        DeletePresetCommand = CreateTrackedCommand(DeletePreset, TelemetryFeature.DeletePreset, () => SelectedPreset is not null);
        ApplyPresetCommand = CreateTrackedCommand(ApplyPreset, TelemetryFeature.ApplyPreset, () => SelectedPreset is not null);
        ToggleBatchReplaceCommand = CreateTrackedCommand(() => IsBatchReplaceExpanded = !IsBatchReplaceExpanded, TelemetryFeature.ToggleBatchReplace);
        ApplyBatchRenameCommand = CreateTrackedCommand(ApplyBatchRename, TelemetryFeature.ApplyBatchRename);
        UndoBatchRenameCommand = CreateTrackedCommand(UndoBatchRename, TelemetryFeature.UndoBatchRename, () => _activeBatchRename is not null);
        ResetBatchRenameCommand = CreateTrackedCommand(ResetBatchRename, TelemetryFeature.ResetBatchRename);
        CloseSummaryCommand = CreateTrackedCommand(() => IsSummaryExpanded = false, TelemetryFeature.CloseSummary);
        CopySummaryCommand = CreateTrackedCommand(CopySummary, TelemetryFeature.CopySummary, () => !string.IsNullOrWhiteSpace(_sessionSummary));
        SaveSummaryCommand = CreateTrackedCommand(SaveSummary, TelemetryFeature.SaveSummary, () => !string.IsNullOrWhiteSpace(_sessionSummary));
        RefreshHistoryCommand = CreateTrackedCommand(RefreshHistory, TelemetryFeature.RefreshHistory);
        BackupHistoryCommand = CreateTrackedCommand(BackupHistory, TelemetryFeature.BackupHistory);
        RestoreHistoryCommand = CreateTrackedCommand(RestoreHistory, TelemetryFeature.RestoreHistory);
        SaveHistoryCommand = CreateTrackedCommand(SaveCurrentSessionToHistory, TelemetryFeature.SaveHistory, () => HistoryEnabled && _historyService.IsRecordingAvailable && !string.IsNullOrWhiteSpace(_sessionSummary));
        ExportHistoryCommand = CreateTrackedCommand(ExportHistory, TelemetryFeature.ExportHistory, () => HistoryRecords.Count > 0);
        DeleteHistoryCommand = CreateTrackedCommand(DeleteSelectedHistory, TelemetryFeature.DeleteHistory, () => SelectedHistoryRecord is not null);
        DeleteAllHistoryCommand = CreateTrackedCommand(DeleteAllHistory, TelemetryFeature.DeleteAllHistory, () => HistoryRecords.Count > 0);
        ApplyLocalSuggestionCommand = CreateTrackedCommand(ApplyLocalSuggestion, TelemetryFeature.ApplyLocalSuggestion, () => LocalInsightsEnabled && !IsBusy && _localSuggestion?.HasSuggestion == true);
        ClearLocalInsightsCommand = CreateTrackedCommand(ClearLocalInsights, TelemetryFeature.ClearLocalInsights, () => LocalInsightsEnabled && !IsBusy);
        AcknowledgeLocalInsightsNoticeCommand = CreateTrackedCommand(AcknowledgeLocalInsightsNotice, TelemetryFeature.AcknowledgeLocalInsightsNotice, () => ShowLocalInsightsNotice);
        DisableLocalInsightsFromNoticeCommand = CreateTrackedCommand(DisableLocalInsightsFromNotice, TelemetryFeature.DisableLocalInsights, () => ShowLocalInsightsNotice);
        CopyTelemetrySummaryCommand = new RelayCommand(CopyTelemetrySummary, () => _telemetry.EventCount > 0);
        ClearTelemetryDataCommand = new RelayCommand(ClearTelemetryData, () => _telemetry.EventCount > 0);
        SendTelemetryNowCommand = new AsyncRelayCommand(SendTelemetryNowAsync, () => _telemetry.EventCount >= TelemetryService.MinimumTransportEventCount);
        OpenLogFolderCommand = CreateTrackedCommand(OpenLogFolder, TelemetryFeature.OpenLogFolder);
        CancelExportCommand = CreateTrackedCommand(
            () => { _exportCts?.Cancel(); _verifyCts?.Cancel(); _automationWorker?.RequestCancelCurrent(); },
            TelemetryFeature.CancelExport,
            () => _exportCts is not null || _verifyCts is not null || _automationWorkerIsProcessing);
        SelectAllCommand = CreateTrackedCommand(() => SetAllSelections(true), TelemetryFeature.SelectAll);
        SelectNoneCommand = CreateTrackedCommand(() => SetAllSelections(false), TelemetryFeature.SelectNone);
        ValidateSelectionCommand = CreateTrackedCommand(ValidateSelection, TelemetryFeature.ValidateSelection);
        CloseCommand = CreateTrackedCommand(Close, TelemetryFeature.CloseApplication);
        ResetToDefaultsCommand = CreateTrackedCommand(ResetToDefaults, TelemetryFeature.ResetToDefaults, () => !IsBusy);
        OpenQueueCommand = CreateTrackedCommand(OpenQueue, TelemetryFeature.OpenQueue);
        OpenAutomationCommand = CreateTrackedCommand(OpenAutomation, TelemetryFeature.OpenAutomation, () => CanUseAutomation);
        EnqueueSelectedCommand = CreateTrackedCommand(EnqueueSelected, TelemetryFeature.EnqueueSelected);
        PackageQueueOutputsCommand = CreateTrackedCommand(PackageQueueOutputs, TelemetryFeature.PackageQueueOutputs);
        StartWatchCommand = CreateTrackedCommand(StartWatch, TelemetryFeature.StartWatch, () => CanUseWatchFolder && !IsWatchRunning && !string.IsNullOrWhiteSpace(WatchFolder));
        StopWatchCommand = CreateTrackedCommand(StopWatch, TelemetryFeature.StopWatch, () => IsWatchRunning);
        PauseQueueCommand = CreateTrackedCommand(PauseQueue, TelemetryFeature.PauseQueue, () => !IsQueuePaused);
        ResumeQueueCommand = CreateTrackedCommand(ResumeQueue, TelemetryFeature.ResumeQueue, () => IsQueuePaused);
        CancelQueueCommand = CreateTrackedCommand(() => _automationWorker?.RequestCancelCurrent(), TelemetryFeature.CancelQueue, () => _automationWorkerIsProcessing);
        RetryQueueFailedCommand = CreateTrackedCommand(RetryQueueFailed, TelemetryFeature.RetryQueueFailed);
        RemoveQueueItemCommand = CreateTrackedCommand(RemoveSelectedQueueItem, TelemetryFeature.RemoveQueueItem, () => SelectedQueueItem is not null && SelectedQueueItem.Status != "Processing");
        ClearQueueCompletedCommand = CreateTrackedCommand(ClearCompletedQueueItems, TelemetryFeature.ClearQueueCompleted);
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
            RecordTelemetryOption(TelemetryOption.Language, value.Code);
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

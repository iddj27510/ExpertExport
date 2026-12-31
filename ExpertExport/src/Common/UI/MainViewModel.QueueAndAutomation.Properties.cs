using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Windows.Input;
using CommunityToolkit.Mvvm.Input;
using InventorExport.Core;
using InventorExport.Core.History;
using InventorExport.Core.Telemetry;
using InventorExport.Engines;

namespace InventorExport.UI;

public sealed partial class MainViewModel
{
    public ObservableCollection<ExportQueueItem> QueueItems { get; } = new();
    public ExportQueueItem? SelectedQueueItem
    {
        get => _selectedQueueItem;
        set
        {
            if (!SetProperty(ref _selectedQueueItem, value)) return;
            RemoveQueueItemCommand.NotifyCanExecuteChanged();
        }
    }
    public string WatchFolder
    {
        get => _watchFolder;
        set
        {
            if (!SetProperty(ref _watchFolder, value)) return;
            StartWatchCommand.NotifyCanExecuteChanged();
        }
    }
    public bool IncludeWatchSubfolders
    {
        get => _watchIncludeSubfolders;
        set
        {
            if (SetProperty(ref _watchIncludeSubfolders, value))
                RecordTelemetryOption(TelemetryOption.WatchIncludeSubfolders, value.ToString());
        }
    }
    public bool IsWatchRunning
    {
        get => _isWatchRunning;
        private set
        {
            if (!SetProperty(ref _isWatchRunning, value)) return;
            StartWatchCommand.NotifyCanExecuteChanged();
            StopWatchCommand.NotifyCanExecuteChanged();
        }
    }
    public bool IsQueuePaused
    {
        get => _isQueuePaused;
        private set
        {
            if (!SetProperty(ref _isQueuePaused, value)) return;
            RecordTelemetryOption(TelemetryOption.QueuePaused, value.ToString());
            PauseQueueCommand.NotifyCanExecuteChanged();
            ResumeQueueCommand.NotifyCanExecuteChanged();
        }
    }
    public string QueueStatusText
    {
        get => _queueStatusText;
        private set => SetProperty(ref _queueStatusText, value);
    }
    public string QueueSummary
    {
        get => _queueSummary;
        private set => SetProperty(ref _queueSummary, value);
    }

    public ICommand OpenQueueCommand { get; }
    public RelayCommand OpenAutomationCommand { get; }
    public ICommand EnqueueSelectedCommand { get; }
    public RelayCommand StartWatchCommand { get; }
    public RelayCommand StopWatchCommand { get; }
    public RelayCommand PauseQueueCommand { get; }
    public RelayCommand ResumeQueueCommand { get; }
    public RelayCommand CancelQueueCommand { get; }
    public ICommand RetryQueueFailedCommand { get; }
    public RelayCommand RemoveQueueItemCommand { get; }
    public ICommand ClearQueueCompletedCommand { get; }
    public RelayCommand PackageQueueOutputsCommand { get; }


    // V1 exposes only ProAutomation. Later capabilities remain compiled but unreachable.
    // V1 exposes only ProAutomation. Later capabilities remain compiled but unreachable.
    public bool CanUseProAutomation => _entitlements.IsAvailable(Feature.ProAutomation);
    public bool CanUseWatchFolder => false;
    public bool CanUseAutomation => false;
    public bool CanUseScheduling => false;
    internal AutomationProfileStore AutomationProfiles => _automationProfiles;
    internal ScheduledExportStore ScheduledExports => _scheduledExports;
    internal string CurrentOutputFolder => OutputFolder;

}

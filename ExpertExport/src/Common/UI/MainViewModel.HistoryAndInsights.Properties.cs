using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Windows.Input;
using CommunityToolkit.Mvvm.Input;
using InventorExport.Core;
using InventorExport.Core.History;
using InventorExport.Core.Telemetry;
using InventorExport.Engines;

namespace InventorExport.UI;

public sealed partial class MainViewModel
{
    public ObservableCollection<SessionHistoryRecord> HistoryRecords { get; } = new();

    public SessionHistoryRecord? SelectedHistoryRecord
    {
        get => _selectedHistoryRecord;
        set
        {
            if (!SetProperty(ref _selectedHistoryRecord, value)) return;
            DeleteHistoryCommand.NotifyCanExecuteChanged();
        }
    }

    public bool HistoryEnabled
    {
        get => _historyEnabled;
        set
        {
            if (!SetProperty(ref _historyEnabled, value)) return;
            RecordTelemetryOption(TelemetryOption.HistoryEnabled, value.ToString());
            _settings.SetValue("User", "SessionHistoryEnabled", value);
            try { _settings.Save(); }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                HistoryStatus = "History setting could not be saved: " + ex.Message;
            }
            SaveHistoryCommand.NotifyCanExecuteChanged();
        }
    }

    public string HistoryStatus
    {
        get => _historyStatus;
        private set => SetProperty(ref _historyStatus, value);
    }

    public string HistoryRecordingStatus => _historyService.IsRecordingAvailable
        ? "Free. New sessions can be saved locally."
        : "Local recording is free. Existing history can still be exported, backed up, restored or deleted.";

    public bool LocalInsightsEnabled
    {
        get => _localInsightsEnabled;
        set
        {
            if (!SetProperty(ref _localInsightsEnabled, value)) return;
            RecordTelemetryOption(TelemetryOption.LocalInsightsEnabled, value.ToString());
            _settings.SetValue("User", "LocalInsightsEnabled", value);
            try { _settings.Save(); }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                LocalInsightsSummary = "Local suggestion setting could not be saved: " + ex.Message;
            }
            RefreshLocalInsights();
            OnPropertyChanged(nameof(ShowLocalInsightsNotice));
            ApplyLocalSuggestionCommand.NotifyCanExecuteChanged();
            ClearLocalInsightsCommand.NotifyCanExecuteChanged();
            AcknowledgeLocalInsightsNoticeCommand.NotifyCanExecuteChanged();
            DisableLocalInsightsFromNoticeCommand.NotifyCanExecuteChanged();
        }
    }

    public bool ShowLocalInsightsNotice => LocalInsightsEnabled && !_settings.LocalInsightsNoticeAcknowledged;

    public string LocalInsightsSummary
    {
        get => _localInsightsSummary;
        private set => SetProperty(ref _localInsightsSummary, value);
    }

    public RelayCommand ApplyLocalSuggestionCommand { get; }
    public RelayCommand ClearLocalInsightsCommand { get; }
    public RelayCommand AcknowledgeLocalInsightsNoticeCommand { get; }
    public RelayCommand DisableLocalInsightsFromNoticeCommand { get; }

    public string HistoryDatabasePath => _historyService.DatabasePath;

    public RelayCommand RefreshHistoryCommand { get; }
    public RelayCommand BackupHistoryCommand { get; }
    public RelayCommand RestoreHistoryCommand { get; }
    public RelayCommand SaveHistoryCommand { get; }
    public RelayCommand ExportHistoryCommand { get; }
    public RelayCommand DeleteHistoryCommand { get; }
    public RelayCommand DeleteAllHistoryCommand { get; }

}

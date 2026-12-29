using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Windows.Input;
using CommunityToolkit.Mvvm.Input;
using InventorExport.Core;
using InventorExport.Core.History;
using InventorExport.Engines;

namespace InventorExport.UI;

public sealed partial class MainViewModel
{
    public bool IsBusy
    {
        get => _isBusy;
        private set
        {
            if (!SetProperty(ref _isBusy, value))
                return;
            ExportDxfCommand.NotifyCanExecuteChanged();
            RetryFailedCommand.NotifyCanExecuteChanged();
            SkipFailedCommand.NotifyCanExecuteChanged();
            OpenOutputFolderCommand.NotifyCanExecuteChanged();
            PauseExportCommand.NotifyCanExecuteChanged();
            ResumeExportCommand.NotifyCanExecuteChanged();
            VerifyDxfCommand.NotifyCanExecuteChanged();
            CancelExportCommand.NotifyCanExecuteChanged();
            ApplyLocalSuggestionCommand?.NotifyCanExecuteChanged();
            ClearLocalInsightsCommand?.NotifyCanExecuteChanged();
        }
    }

    public string StatusText
    {
        get => _statusText;
        private set => SetProperty(ref _statusText, value);
    }

    public string StatusTone
    {
        get => _statusTone;
        private set => SetProperty(ref _statusTone, value);
    }

    public string LastScanText
    {
        get => _lastScanText;
        private set => SetProperty(ref _lastScanText, value);
    }

    public string SmartPreviewSummary
    {
        get => _smartPreviewSummary;
        private set => SetProperty(ref _smartPreviewSummary, value);
    }

    public string ExportSummary
    {
        get => _exportSummary;
        private set => SetProperty(ref _exportSummary, value);
    }

    public string VerifySummary
    {
        get => _verifySummary;
        private set => SetProperty(ref _verifySummary, value);
    }

    public string SessionSummary
    {
        get => _sessionSummary;
        private set
        {
            if (!SetProperty(ref _sessionSummary, value))
                return;
            CopySummaryCommand.NotifyCanExecuteChanged();
            SaveSummaryCommand.NotifyCanExecuteChanged();
            SaveHistoryCommand.NotifyCanExecuteChanged();
        }
    }

    public string LastSummaryPath
    {
        get => _lastSummaryPath;
        private set => SetProperty(ref _lastSummaryPath, value);
    }


    public bool IsSummaryExpanded
    {
        get => _isSummaryExpanded;
        set => SetProperty(ref _isSummaryExpanded, value);
    }

    public double ExportProgress
    {
        get => _exportProgress;
        private set => SetProperty(ref _exportProgress, value);
    }

    public bool IsExportPaused
    {
        get => _isExportPaused;
        private set
        {
            if (!SetProperty(ref _isExportPaused, value))
                return;
            PauseExportCommand.NotifyCanExecuteChanged();
            ResumeExportCommand.NotifyCanExecuteChanged();
        }
    }

    public string LastBomPath
    {
        get => _lastBomPath;
        private set => SetProperty(ref _lastBomPath, value);
    }

    public string LastExportManifestPath
    {
        get => _lastExportManifestPath;
        private set
        {
            if (!SetProperty(ref _lastExportManifestPath, value))
                return;
            OpenExportManifestCommand?.NotifyCanExecuteChanged();
        }
    }

    public int CandidateCount
    {
        get => _candidateCount;
        private set => SetProperty(ref _candidateCount, value);
    }

    public int IssueCount
    {
        get => _issueCount;
        private set
        {
            if (!SetProperty(ref _issueCount, value))
                return;
            OnPropertyChanged(nameof(IssuesHeader));
        }
    }

    public int SelectedCount
    {
        get => _selectedCount;
        private set => SetProperty(ref _selectedCount, value);
    }

    public ICommand ApplyCommand { get; }
    public ICommand OpenExportScopeCommand { get; }
    public ICommand ExportSettingsCommand { get; }
    public ICommand ImportSettingsCommand { get; }

    public ICommand CollectCommand { get; }

    public AsyncRelayCommand ExportDxfCommand { get; }

    public AsyncRelayCommand RetryFailedCommand { get; }

    public RelayCommand SkipFailedCommand { get; }

    public RelayCommand OpenOutputFolderCommand { get; }

    public RelayCommand PauseExportCommand { get; }

    public RelayCommand ResumeExportCommand { get; }

    public RelayCommand ExportBomCsvCommand { get; }

    public RelayCommand ExportBomJsonCommand { get; }

    public RelayCommand OpenExportManifestCommand { get; }

    public AsyncRelayCommand VerifyDxfCommand { get; }

    public RelayCommand SummaryCommand { get; }

    public RelayCommand RefreshNamingPreviewCommand { get; }

    public RelayCommand SavePresetCommand { get; }

    public RelayCommand DeletePresetCommand { get; }

    public RelayCommand ApplyPresetCommand { get; }

    public RelayCommand ToggleBatchReplaceCommand { get; }

    public RelayCommand ApplyBatchRenameCommand { get; }

    public RelayCommand UndoBatchRenameCommand { get; }

    public RelayCommand ResetBatchRenameCommand { get; }

    public RelayCommand CloseSummaryCommand { get; }

    public RelayCommand CopySummaryCommand { get; }

    public RelayCommand SaveSummaryCommand { get; }

    public RelayCommand CancelExportCommand { get; }

    public ICommand SelectAllCommand { get; }

    public ICommand SelectNoneCommand { get; }

    public ICommand ValidateSelectionCommand { get; }

    public ICommand CloseCommand { get; }

}

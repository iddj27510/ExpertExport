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
using InventorExport.Core.History;

using Microsoft.Win32;
using System.Windows;
using InventorExport.Engines;
using InventorExport.Engines.Diagnostics;
using InventorExport.UI.Localization;
using InventorExport.UI.Automation;

namespace InventorExport.UI;

public sealed partial class MainViewModel
{
    private void GenerateSummary()
    {
        SessionSummary = BuildSessionSummary();
        IsSummaryExpanded = true;
        StatusText = "Session summary generated.";
        StatusTone = "Success";
        SafeLog($"{DateTime.Now:O} | SUMMARY_GENERATED | candidates={Candidates.Count}");
    }

    private void AcknowledgeLocalInsightsNotice()
    {
        if (!ShowLocalInsightsNotice) return;
        _settings.SetValue("User", "LocalInsightsNoticeAcknowledged", true);
        try { _settings.Save(); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            StatusText = "Local insight notice state could not be saved: " + ex.Message;
            StatusTone = "Error";
            return;
        }
        OnPropertyChanged(nameof(ShowLocalInsightsNotice));
        AcknowledgeLocalInsightsNoticeCommand.NotifyCanExecuteChanged();
        DisableLocalInsightsFromNoticeCommand.NotifyCanExecuteChanged();
    }

    private void DisableLocalInsightsFromNotice()
    {
        if (!ShowLocalInsightsNotice) return;
        LocalInsightsEnabled = false;
        _settings.SetValue("User", "LocalInsightsNoticeAcknowledged", true);
        try { _settings.Save(); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            StatusText = "Local insight notice state could not be saved: " + ex.Message;
            StatusTone = "Error";
            return;
        }
        OnPropertyChanged(nameof(ShowLocalInsightsNotice));
        AcknowledgeLocalInsightsNoticeCommand.NotifyCanExecuteChanged();
        DisableLocalInsightsFromNoticeCommand.NotifyCanExecuteChanged();
    }

    private void RefreshLocalInsights()
    {
        if (!LocalInsightsEnabled)
        {
            _localSuggestion = null;
            LocalInsightsSummary = "Local suggestions are off. Data stays on this PC.";
            ApplyLocalSuggestionCommand.NotifyCanExecuteChanged();
            ClearLocalInsightsCommand.NotifyCanExecuteChanged();
            return;
        }

        _localSuggestion = _localInsights.GetSuggestion(new LocalUsageContext
        {
            Format = SelectedExportFormat,
            OutputFolder = OutputFolder,
            FileNameTemplate = FileNameTemplate,
            SourceMode = SelectedSourceMode
        });
        if (_localSuggestion is null || !_localSuggestion.HasSuggestion)
        {
            LocalInsightsSummary = "Local suggestions: not enough completed exports yet.";
        }
        else
        {
            LocalInsightsSummary = _localSuggestion.IsCurrentPattern
                ? "Current settings match your most successful local pattern. " + _localSuggestion.Reason
                : $"Suggested: {_localSuggestion.Format} -> {_localSuggestion.OutputFolder} | {_localSuggestion.FileNameTemplate} | Source: {_localSuggestion.SourceMode}. {_localSuggestion.Reason}";
        }
        if (_localSuggestion is not null && !string.IsNullOrWhiteSpace(_localSuggestion.RiskWarning))
            LocalInsightsSummary += " " + _localSuggestion.RiskWarning;
        if (!string.IsNullOrWhiteSpace(_localInsights.LastWarning))
            LocalInsightsSummary += " " + _localInsights.LastWarning;
        ApplyLocalSuggestionCommand.NotifyCanExecuteChanged();
        ClearLocalInsightsCommand.NotifyCanExecuteChanged();
    }

    private void ApplyLocalSuggestion()
    {
        if (!LocalInsightsEnabled || _localSuggestion is null || !_localSuggestion.HasSuggestion) return;
        OutputFolder = _localSuggestion.OutputFolder;
        FileNameTemplate = _localSuggestion.FileNameTemplate;
        SelectedExportFormat = _localSuggestion.Format;
        var matchingSourceMode = SourceModes.FirstOrDefault(mode =>
            string.Equals(mode, _localSuggestion.SourceMode, StringComparison.OrdinalIgnoreCase));
        if (!string.IsNullOrWhiteSpace(matchingSourceMode))
            SelectedSourceMode = matchingSourceMode;
        PersistSourceSettings();
        RefreshLocalInsights();
        StatusText = "Local suggestion applied. Review the output folder, filename template, format and source mode before exporting.";
        StatusTone = "Success";
    }

    private void ClearLocalInsights()
    {
        if (!LocalInsightsEnabled) return;
        try
        {
            _localInsights.Clear();
            RefreshLocalInsights();
            StatusText = "Local usage suggestion data deleted from this PC.";
            StatusTone = "Success";
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            LocalInsightsSummary = "Local suggestion data could not be deleted: " + ex.Message;
            StatusText = LocalInsightsSummary;
            StatusTone = "Error";
        }
    }

    private void RecordLocalInsights(string format, string outputFolder, string fileNameTemplate, string sourceMode, int success, int failure)
    {
        if (!LocalInsightsEnabled || (success == 0 && failure == 0)) return;
        try
        {
            _localInsights.Record(new LocalUsageEvent
            {
                Format = format,
                OutputFolder = outputFolder,
                FileNameTemplate = fileNameTemplate,
                SourceMode = sourceMode,
                SuccessCount = success,
                FailureCount = failure
            });
            RefreshLocalInsights();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            LocalInsightsSummary = "Local suggestions could not be saved: " + ex.Message;
        }
    }

    private void RefreshHistory()
    {
        HistoryRecords.Clear();
        var result = _historyService.GetRecent();
        if (!result.Success)
        {
            HistoryStatus = "History could not be loaded: " + result.Error;
        }
        else
        {
            foreach (var record in result.Records) HistoryRecords.Add(record);
            HistoryStatus = $"{HistoryRecords.Count} local session(s).";
        }
        ExportHistoryCommand.NotifyCanExecuteChanged();
        DeleteAllHistoryCommand.NotifyCanExecuteChanged();
        DeleteHistoryCommand.NotifyCanExecuteChanged();
    }

    private void SaveCurrentSessionToHistory()
    {
        if (!HistoryEnabled || !_historyService.IsRecordingAvailable || string.IsNullOrWhiteSpace(SessionSummary)) return;
        var now = DateTimeOffset.Now;
        var outputs = Candidates.Where(candidate => !string.IsNullOrWhiteSpace(candidate.OutputPath)).ToList();
        var record = new SessionHistoryRecord
        {
            Session = new SessionHistoryEntry
            {
                Id = Guid.NewGuid().ToString("N"),
                StartedUtc = now,
                EndedUtc = now,
                AppVersion = typeof(MainViewModel).Assembly.GetName().Version?.ToString(3) ?? "unknown",
                CandidateCount = Candidates.Count,
                SelectedCount = Candidates.Count(candidate => candidate.IsSelected),
                ExportedCount = Candidates.Count(candidate => string.Equals(candidate.ExportStatus, "Success", StringComparison.OrdinalIgnoreCase)),
                VerifiedCount = Candidates.Count(candidate => string.Equals(candidate.VerifyStatus, "Verified", StringComparison.OrdinalIgnoreCase)),
                SkippedCount = Candidates.Count(candidate => string.Equals(candidate.ExportStatus, "Skipped", StringComparison.OrdinalIgnoreCase) || string.Equals(candidate.VerifyStatus, "Skipped", StringComparison.OrdinalIgnoreCase)),
                FailedCount = Candidates.Count(candidate => string.Equals(candidate.ExportStatus, "Failed", StringComparison.OrdinalIgnoreCase) || string.Equals(candidate.VerifyStatus, "Failed", StringComparison.OrdinalIgnoreCase)),
                Summary = SessionSummary
            },
            Outputs = outputs.Select((candidate, index) => new SessionHistoryOutput
            {
                Ordinal = index,
                SourcePath = candidate.FullPath,
                OutputPath = candidate.OutputPath,
                ExportStatus = candidate.ExportStatus,
                VerifyStatus = candidate.VerifyStatus
            }).ToList()
        };
        var result = _historyService.Record(record);
        HistoryStatus = result.Success ? "Current session saved to local history." : "History save failed: " + result.Message;
        if (result.Success) RefreshHistory();
    }

    private void BackupHistory()
    {
        var dialog = new SaveFileDialog
        {
            Title = "Save local history backup",
            Filter = "SQLite database (*.db)|*.db",
            FileName = $"{LogNames.HistoryExportPrefix}-{DateTime.Now:yyyyMMdd-HHmmss}.db",
            DefaultExt = ".db",
            AddExtension = true
        };
        if (dialog.ShowDialog() != true) return;
        var result = _historyService.BackupDatabase(dialog.FileName);
        HistoryStatus = result.Success ? "History backup saved: " + dialog.FileName : "History backup failed: " + result.Message;
    }

    private void RestoreHistory()
    {
        var dialog = new OpenFileDialog
        {
            Title = "Restore local history backup",
            Filter = "SQLite database (*.db)|*.db",
            CheckFileExists = true
        };
        if (dialog.ShowDialog() != true) return;
        if (MessageBox.Show("Replace local history with the selected backup? A safety copy of the current database will be kept.", ProductInfo.DisplayName, MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes) return;
        var result = _historyService.RestoreDatabase(dialog.FileName);
        HistoryStatus = result.Success ? "History restored. Safety copy: " + result.Message : "History restore failed: " + result.Message;
        RefreshHistory();
    }
    private void ExportHistory()
    {
        if (HistoryRecords.Count == 0) return;
        var dialog = new SaveFileDialog
        {
            Filter = "JSON files (*.json)|*.json",
            FileName = $"{LogNames.HistoryExportPrefix}-{DateTime.Now:yyyyMMdd-HHmmss}.json",
            DefaultExt = ".json",
            AddExtension = true
        };
        if (dialog.ShowDialog() != true) return;
        var result = _historyService.ExportJson(dialog.FileName);
        HistoryStatus = result.Success ? "History exported: " + dialog.FileName : "History export failed: " + result.Message;
    }

    private void DeleteSelectedHistory()
    {
        if (SelectedHistoryRecord is null) return;
        if (MessageBox.Show("Delete the selected local history session?", ProductInfo.DisplayName, MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;
        var result = _historyService.Delete(SelectedHistoryRecord.Session.Id);
        HistoryStatus = result.Success ? result.Message : "History delete failed: " + result.Message;
        RefreshHistory();
    }

    private void DeleteAllHistory()
    {
        if (HistoryRecords.Count == 0) return;
        if (MessageBox.Show("Delete all local session history? This cannot be undone.", ProductInfo.DisplayName, MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes) return;
        var result = _historyService.DeleteAll();
        HistoryStatus = result.Success ? "All local history deleted." : "History delete failed: " + result.Message;
        RefreshHistory();
    }
    private void CopySummary()
    {
        if (string.IsNullOrWhiteSpace(SessionSummary))
            return;
        try
        {
            System.Windows.Clipboard.SetText(SessionSummary);
            StatusText = "Session summary copied to clipboard.";
            StatusTone = "Success";
            SafeLog($"{DateTime.Now:O} | SUMMARY_COPIED | chars={SessionSummary.Length}");
        }
        catch (Exception ex)
        {
            StatusText = "Session summary copy failed: " + ex.Message;
            StatusTone = "Error";
        }
    }

    private void SaveSummary()
    {
        if (string.IsNullOrWhiteSpace(SessionSummary))
            return;
        var folder = OutputFolder.Trim().Trim('"');
        if (string.IsNullOrWhiteSpace(folder) || !Directory.Exists(folder))
        {
            StatusText = "Session summary: choose an existing output folder before saving.";
            StatusTone = "Warning";
            return;
        }

        try
        {
            var path = Path.Combine(folder, $"{LogNames.SummaryExportPrefix}-{DateTime.Now:yyyyMMdd-HHmmss-fff}.txt");
            File.WriteAllText(path, SessionSummary);
            LastSummaryPath = path;
            StatusText = $"Session summary saved: {path}";
            StatusTone = "Success";
            SafeLog($"{DateTime.Now:O} | SUMMARY_SAVED | {path}");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            StatusText = "Session summary save failed: " + ex.Message;
            StatusTone = "Error";
        }
    }
}

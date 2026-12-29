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

using Microsoft.Win32;
using System.Windows;
using InventorExport.Engines;
using InventorExport.Engines.Diagnostics;
using InventorExport.UI.Localization;
using InventorExport.UI.Automation;

namespace InventorExport.UI;

public sealed partial class MainViewModel
{
    private void ScheduleAutoCollect()
    {
        if (_suppressAutoCollect || !_autoCollectEnabled)
            return;
        _autoCollectTimer.Stop();
        _autoCollectTimer.Start();
    }

    private void RefreshNamingPreview()
    {
        if (Candidates.Count == 0)
        {
            NamingPreviewSummary = "Naming preview: no candidates.";
            BatchRenameSummary = _activeBatchRename is null
                ? "No batch rename applied."
                : "Batch rename: no candidates.";
            return;
        }
        if (string.IsNullOrWhiteSpace(OutputFolder))
        {
            foreach (var row in Candidates)
            {
                row.PreviewStatus = "Error";
                row.PreviewOutputPath = string.Empty;
                row.PreviewMessage = "Choose an output folder.";
                row.PreviewChanged = false;
                row.PreviewMatchCount = 0;
                row.PreviewOriginalPath = string.Empty;
                row.PreviewEffectiveTemplate = string.Empty;
            }
            NamingPreviewSummary = "Naming preview: choose an output folder.";
            BatchRenameSummary = _activeBatchRename is null
                ? "No batch rename applied."
                : "Batch rename: choose an output folder.";
            return;
        }

        var collisionMode = string.Equals(SelectedCollisionMode, "Skip", StringComparison.OrdinalIgnoreCase)
            ? CollisionMode.Skip
            : CollisionMode.Version;
        IReadOnlyList<NamingPreviewItem> preview;
        try
        {
            preview = _namingPreviewService.Build(OutputFolder, FileNameTemplate, collisionMode,
                Candidates.Select(candidate => candidate.Model).ToList(), _activeBatchRename, ExportFormatExtensions.Parse(SelectedExportFormat),
                OutputLayoutExtensions.Parse(SelectedOutputLayout));
        }
        catch (Exception ex) when (ex is ArgumentException or NotSupportedException or PathTooLongException or
                                   IOException or UnauthorizedAccessException)
        {
            foreach (var row in Candidates)
            {
                row.PreviewStatus = "Error";
                row.PreviewOutputPath = string.Empty;
                row.PreviewMessage = ex.Message;
                row.PreviewChanged = false;
                row.PreviewMatchCount = 0;
                row.PreviewOriginalPath = string.Empty;
                row.PreviewEffectiveTemplate = string.Empty;
            }
            NamingPreviewSummary = "Naming preview: " + ex.Message;
            BatchRenameSummary = _activeBatchRename is null
                ? "No batch rename applied."
                : "Batch rename: preview failed.";
            return;
        }

        var planned = 0;
        var skipped = 0;
        var errors = 0;
        var changed = 0;
        var matches = 0;
        for (var index = 0; index < preview.Count; index++)
        {
            var item = preview[index];
            var row = Candidates[index];
            row.PreviewOutputPath = item.OutputPath;
            row.PreviewMessage = item.HasError ? item.ErrorMessage : item.Message;
            row.PreviewChanged = item.WasRenamed;
            row.PreviewMatchCount = item.MatchCount;
            row.PreviewOriginalPath = item.OriginalOutputPath;
            row.PreviewEffectiveTemplate = item.EffectiveTemplate;
            row.PreviewDiffKind = item.DiffKind;
            if (item.WasRenamed)
            {
                changed++;
                matches += item.MatchCount;
            }
            if (item.HasError)
            {
                row.PreviewStatus = "Error";
                errors++;
            }
            else if (item.IsSkipped)
            {
                row.PreviewStatus = "Skipped";
                skipped++;
            }
            else
            {
                row.PreviewStatus = "Planned";
                planned++;
            }
        }
        var newFiles = preview.Count(item => item.DiffKind == ExportDiffKind.New);
        var unchanged = preview.Count(item => item.DiffKind == ExportDiffKind.Unchanged);
        var sourceNewer = preview.Count(item => item.DiffKind == ExportDiffKind.SourceNewer);
        NamingPreviewSummary = $"Naming preview: {planned} planned | {skipped} skipped | {errors} errors | Diff: {newFiles} new, {unchanged} unchanged, {sourceNewer} source newer";
        BatchRenameSummary = _activeBatchRename is null
            ? "No batch rename applied."
            : $"Batch rename: {changed} changed | {matches} matches";
    }

    private void LoadPresets()
    {
        Presets.Clear();
        foreach (var preset in _presetStore.Presets)
            Presets.Add(preset);
    }

    private void SavePreset()
    {
        if (string.IsNullOrWhiteSpace(PresetName))
            return;

        try
        {
            var preset = new ExportPreset
            {
                Name = PresetName,
                OutputFolder = OutputFolder,
                FileNameTemplate = FileNameTemplate,
                CollisionMode = SelectedCollisionMode,
                DxfVersion = SelectedDxfVersion,
                ExportFormat = ExportFormatExtensions.Parse(SelectedExportFormat).ToString().ToUpperInvariant(),
                TargetLengthUnit = SelectedTargetLengthUnit,
                ZipCompression = SelectedZipCompressionMode.ToStorageValue(),
                KeepFlatPattern = KeepFlatPattern,
                OuterProfileLayer = OuterProfileLayer,
                InteriorProfilesLayer = InteriorProfilesLayer,
                SourceMode = SelectedSourceMode switch
                {
                    "Folder Scan" => "FOLDER",
                    "Active Document" => "ACTIVE",
                    _ => "SMART"
                },
                SourceFolder = SourceFolder,
                IncludeSubfolders = IncludeSubfolders,
                IncludeAssemblies = IncludeAssemblies,
                AutoCollect = AutoCollectEnabled
            };
            _presetStore.SavePreset(preset);
            LoadPresets();
        RefreshHistory();
            SelectedPreset = Presets.FirstOrDefault(item =>
                string.Equals(item.Name, preset.Name, StringComparison.OrdinalIgnoreCase));
            StatusText = $"Preset saved: {preset.Name}";
            StatusTone = "Success";
        }
        catch (Exception ex) when (ex is ArgumentException or IOException or UnauthorizedAccessException)
        {
            StatusText = "Preset save failed: " + ex.Message;
            StatusTone = "Warning";
        }
        NotifyLayoutSettled();
    }

    private void DeletePreset()
    {
        if (SelectedPreset is null)
            return;
        var name = SelectedPreset.Name;
        _presetStore.DeletePreset(name);
        LoadPresets();
        RefreshHistory();
        SelectedPreset = null;
        PresetName = string.Empty;
        StatusText = $"Preset deleted: {name}";
        StatusTone = "Info";
        NotifyLayoutSettled();
    }

    private void ApplyPreset()
    {
        if (SelectedPreset is null)
            return;
        var preset = SelectedPreset.Clone();
        OutputFolder = preset.OutputFolder;
        FileNameTemplate = preset.FileNameTemplate;
        SelectedCollisionMode = string.Equals(preset.CollisionMode, "SKIP", StringComparison.OrdinalIgnoreCase)
            ? "Skip"
            : "Version";
        SelectedDxfVersion = preset.DxfVersion;
        SelectedExportFormat = ExportFormatExtensions.Parse(preset.ExportFormat).ToDisplayName();
        SelectedTargetLengthUnit = TargetLengthUnits.Contains(preset.TargetLengthUnit, StringComparer.OrdinalIgnoreCase)
            ? preset.TargetLengthUnit
            : "Document units";
        SelectedZipCompression = ZipCompressionModeExtensions.ParseValue(preset.ZipCompression).ToDisplayName();
        OuterProfileLayer = preset.OuterProfileLayer;
        InteriorProfilesLayer = preset.InteriorProfilesLayer;
        KeepFlatPattern = preset.KeepFlatPattern;
        SelectedSourceMode = preset.SourceMode switch
        {
            "FOLDER" => "Folder Scan",
            "ACTIVE" => "Active Document",
            _ => "Smart"
        };
        SourceFolder = preset.SourceFolder;
        IncludeSubfolders = preset.IncludeSubfolders;
        IncludeAssemblies = preset.IncludeAssemblies;
        AutoCollectEnabled = preset.AutoCollect;
        PersistSourceSettings();
        RefreshNamingPreview();
        StatusText = $"Preset applied: {preset.Name}";
        StatusTone = "Success";
        NotifyLayoutSettled();
    }
    private void ApplyBatchRename()
    {
        if (string.IsNullOrEmpty(BatchFindText))
        {
            BatchRenameSummary = "Batch rename: find text is required.";
            StatusText = "Batch rename: enter find text.";
            StatusTone = "Warning";
            return;
        }
        if (!BatchApplyToCandidateNames && !BatchApplyToOutputTemplate)
        {
            BatchRenameSummary = "Batch rename: select at least one target.";
            StatusText = "Batch rename: select candidate names or output filename template.";
            StatusTone = "Warning";
            return;
        }

        _undoBatchRename = _activeBatchRename;
        _activeBatchRename = new BatchRenameOptions(BatchFindText, BatchReplaceText,
            BatchApplyToCandidateNames, BatchApplyToOutputTemplate, BatchCaseSensitive);
        UndoBatchRenameCommand.NotifyCanExecuteChanged();
        RefreshNamingPreview();
        StatusText = "Batch rename applied to the naming preview and the next export.";
        StatusTone = "Success";
        NotifyLayoutSettled();
    }

    private void UndoBatchRename()
    {
        _activeBatchRename = _undoBatchRename;
        _undoBatchRename = null;
        LoadBatchRenameDraft(_activeBatchRename);
        UndoBatchRenameCommand.NotifyCanExecuteChanged();
        RefreshNamingPreview();
        StatusText = "Batch rename undone.";
        StatusTone = "Info";
        NotifyLayoutSettled();
    }

    private void ResetBatchRename()
    {
        _activeBatchRename = null;
        _undoBatchRename = null;
        LoadBatchRenameDraft(null);
        UndoBatchRenameCommand.NotifyCanExecuteChanged();
        RefreshNamingPreview();
        StatusText = "Batch rename reset.";
        StatusTone = "Info";
        NotifyLayoutSettled();
    }

    private void LoadBatchRenameDraft(BatchRenameOptions? options)
    {
        BatchFindText = options?.Find ?? string.Empty;
        BatchReplaceText = options?.Replace ?? string.Empty;
        BatchApplyToCandidateNames = options?.ApplyToCandidateNames ?? true;
        BatchApplyToOutputTemplate = options?.ApplyToOutputTemplate ?? false;
        BatchCaseSensitive = options?.CaseSensitive ?? true;
    }

    private void ExportSettings()
    {
        var dialog = new SaveFileDialog
        {
            Title = "Export Expert Export settings",
            Filter = "Expert Export settings (*.json)|*.json",
            FileName = $"{LogNames.SettingsExportPrefix}-{DateTime.Now:yyyyMMdd-HHmmss}.json",
            DefaultExt = ".json",
            AddExtension = true
        };
        if (dialog.ShowDialog() != true) return;
        try
        {
            _settings.Export(dialog.FileName);
            StatusText = "Settings exported. The file may contain local paths; keep it private.";
            StatusTone = "Success";
        }
        catch (Exception ex)
        {
            StatusText = "Settings export failed: " + ex.Message;
            StatusTone = "Error";
        }
        NotifyLayoutSettled();
    }

    private void ImportSettings()
    {
        var dialog = new OpenFileDialog
        {
            Title = "Import Expert Export settings",
            Filter = "Expert Export settings (*.json)|*.json",
            CheckFileExists = true
        };
        if (dialog.ShowDialog() != true) return;
        if (MessageBox.Show("Replace current settings with this file? A safety copy of the current settings will be kept.", ProductInfo.DisplayName, MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes) return;
        try
        {
            var safetyPath = _settings.Import(dialog.FileName);
            ReloadSettingsFromViewModel();
            StatusText = string.IsNullOrEmpty(safetyPath) ? "Settings imported." : "Settings imported. Safety copy: " + safetyPath;
            StatusTone = "Success";
        }
        catch (Exception ex)
        {
            StatusText = "Settings import failed: " + ex.Message;
            StatusTone = "Error";
        }
        NotifyLayoutSettled();
    }

    private void ReloadSettingsFromViewModel()
    {
        _suppressAutoCollect = true;
        try
        {
            SelectedLevel = Enum.TryParse(_settings.UserLevel, true, out UserLevel level) ? level : UserLevel.Standard;
            SelectedSourceMode = _settings.SourceMode switch
            {
                "FOLDER" => "Folder Scan",
                "ACTIVE" => "Active Document",
                _ => "Smart"
            };
            SourceFolder = _settings.SourceFolder;
            OutputFolder = _settings.OutputFolder;
            FileNameTemplate = _settings.FileNameTemplate;
            OuterProfileLayer = _settings.OuterProfileLayer;
            InteriorProfilesLayer = _settings.InteriorProfilesLayer;
            SelectedCollisionMode = string.Equals(_settings.CollisionMode, "SKIP", StringComparison.OrdinalIgnoreCase) ? "Skip" : "Version";
            SelectedDxfVersion = DxfVersions.Contains(_settings.DxfVersion, StringComparer.OrdinalIgnoreCase) ? _settings.DxfVersion : "2018";
            SelectedTargetLengthUnit = TargetLengthUnits.Contains(_settings.GetValue("TargetLengthUnit", "Document units"), StringComparer.OrdinalIgnoreCase)
                ? _settings.GetValue("TargetLengthUnit", "Document units")
                : "Document units";
            SelectedZipCompression = ZipCompressionModeExtensions.ParseValue(_settings.ZipCompression).ToDisplayName();
            try { SelectedExportFormat = ExportFormatExtensions.Parse(_settings.GetValue("ExportFormat", "DXF")).ToDisplayName(); }
            catch { SelectedExportFormat = "DXF"; }
            KeepFlatPattern = _settings.KeepFlatPattern;
            IncludeSubfolders = _settings.IncludeSubfolders;
            IncludeAssemblies = _settings.IncludeAssemblies;
            AutoCollectEnabled = _settings.AutoCollect;
            HistoryEnabled = _settings.SessionHistoryEnabled;
            _selectedTelemetryLevelOption = TelemetryLevelOptions.FirstOrDefault(option => option.Level == _settings.TelemetryLevel)
                                           ?? TelemetryLevelOptions[0];
            _telemetry.SetLevel(_settings.TelemetryLevel);
            OnPropertyChanged(nameof(SelectedTelemetryLevelOption));
            OnPropertyChanged(nameof(SelectedTelemetryDescription));
            RefreshTelemetrySummary();
            _loggingEnabled = _settings.EnableLogging;
            _selectedLogLevel = LogLevelOptions.FirstOrDefault(option => option.Level == _settings.LogLevel)
                                ?? LogLevelOptions.First(option => option.Level == LocalLogLevel.Info);
            LocalLog.Configure(_loggingEnabled, _settings.LogLevel);
            OnPropertyChanged(nameof(LoggingEnabled));
            OnPropertyChanged(nameof(SelectedLogLevel));
            RefreshLoggingStatus();
            WatchFolder = _settings.GetValue("WatchFolder", string.Empty) ?? string.Empty;
            IncludeWatchSubfolders = _settings.GetValue("WatchSubfolders", false);
        }
        finally { _suppressAutoCollect = false; }
        LoadPresets();
        RefreshHistory();
        RefreshNamingPreview();
    }
    private void ResetToDefaults()
    {
        if (IsBusy)
        {
            StatusText = "Wait for the current operation to finish before resetting defaults.";
            StatusTone = "Warning";
            return;
        }

        var confirmation = MessageBox.Show(
            "Reset all Expert Export settings, presets, local history and local usage data to defaults? A backup will be kept.",
            ProductInfo.DisplayName,
            MessageBoxButton.YesNo,
            MessageBoxImage.Warning);
        if (confirmation != MessageBoxResult.Yes)
            return;

        try
        {
            var stamp = DateTime.UtcNow.ToString("yyyyMMdd-HHmmssfff");
            var settingsDirectory = Path.GetDirectoryName(_settings.FilePath);
            if (string.IsNullOrEmpty(settingsDirectory))
                throw new InvalidOperationException("Settings path has no parent directory.");
            var backupDirectory = Path.Combine(settingsDirectory, "reset-backups", stamp);
            Directory.CreateDirectory(backupDirectory);

            if (HistoryRecords.Count > 0)
            {
                var historyBackup = Path.Combine(backupDirectory, "history.db");
                var historyBackupResult = _historyService.BackupDatabase(historyBackup);
                if (!historyBackupResult.Success)
                    throw new InvalidOperationException("History backup failed: " + historyBackupResult.Message);
            }

            var presetBackup = _presetStore.ClearAll();
            var historyDeleteResult = _historyService.DeleteAll();
            if (!historyDeleteResult.Success)
                throw new InvalidOperationException("History delete failed: " + historyDeleteResult.Message);
            _localInsights.Clear();
            var settingsBackup = _settings.ResetToDefaults();

            Candidates.Clear();
            SelectedPreset = null;
            PresetName = string.Empty;
            SessionSummary = string.Empty;
            IsSummaryExpanded = false;
            ReloadSettingsFromViewModel();
            RefreshLocalInsights();
            ResetToDefaultsCommand.NotifyCanExecuteChanged();

            var backupPaths = new[] { settingsBackup, presetBackup }
                .Where(path => !string.IsNullOrWhiteSpace(path));
            StatusText = "Defaults restored. Backup: " + backupDirectory +
                (backupPaths.Any() ? " | " + string.Join(" | ", backupPaths) : string.Empty);
            StatusTone = "Success";
        }
        catch (Exception ex)
        {
            StatusText = "Reset to defaults failed: " + ex.Message;
            StatusTone = "Error";
        }
    }

    private void OpenExportScope()
    {
        StatusText = "Opening export scope preview...";
        try
        {
            var owner = Application.Current?.Windows.OfType<Window>().FirstOrDefault(window => window.IsVisible);
            var window = new ExportScopeWindow(_collector, _settings, _collector as IActiveProjectStatusProvider);
            if (owner is not null)
                window.Owner = owner;
            if (window.ShowDialog() == true && window.Result is not null)
                ApplyExportScopeResult(window.Result);
        }
        catch (Exception ex)
        {
            StatusText = "Export scope preview is unavailable: " + ex.Message;
            StatusTone = "Error";
        }
    }

    public void ApplyExportScopeResult(CandidateCollectionResult result)
    {
        if (result is null)
            return;
        _autoCollectTimer.Stop();
        Candidates.Clear();
        Issues.Clear();
        foreach (var candidate in result.Candidates)
        {
            var row = new PreFlightCandidate(candidate);
            row.PropertyChanged += (_, e) =>
            {
                if (e.PropertyName == nameof(PreFlightCandidate.IsSelected))
                    UpdateSelectedCount();
            };
            Candidates.Add(row);
        }
        RefreshAvailableExportFormats();
        foreach (var issue in result.Issues)
            Issues.Add(issue);
        _candidateCount = Candidates.Count;
        _issueCount = Issues.Count;
        OnPropertyChanged(nameof(CandidateCount));
        OnPropertyChanged(nameof(IssueCount));
        UpdateSelectedCount();
        RefreshNamingPreview();
        StatusText = $"Export scope preview applied: {CandidateCount} candidates, {IssueCount} issues.";
        StatusTone = IssueCount == 0 ? "Success" : "Info";
        LastScanText = $"Scanned files: {result.ScannedFiles}";
        SmartPreviewSummary = $"Explicit scope preview: {result.Candidates.Count} candidates | {result.Issues.Count} issues | {result.ScannedFiles} files scanned";
        NotifyLayoutSettled();
    }
}

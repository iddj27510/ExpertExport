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
    private void OpenQueue()
    {
        if (!CanUseProAutomation)
        {
            StatusText = _entitlements.GetUnavailableReason(Feature.ProAutomation);
            StatusTone = "Warning";
            return;
        }
        CrashReportTracker.Default.RecordAction(CrashReportAction.QueueOpened);
        if (_queueWindow is { IsVisible: true })
        {
            _queueWindow.Activate();
            return;
        }
        var owner = Application.Current?.Windows.OfType<Window>().FirstOrDefault(window => window.IsVisible && window is MainWindow);
        _queueWindow = new QueueWindow { DataContext = this };
        if (owner is not null) _queueWindow.Owner = owner;
        _queueWindow.Closed += (_, _) => _queueWindow = null;
        _queueWindow.Show();
    }

    private void OpenAutomation()
    {
        StatusText = "Automation profiles and scheduling are planned for a later release.";
        StatusTone = "Info";
    }

    internal void AutomationWindowClosed(AutomationWindow window)
    {
        if (ReferenceEquals(_automationWindow, window)) _automationWindow = null;
    }

    internal bool EnqueueAutomationJob(ExportQueueItem item)
    {
        if (!CanUseProAutomation)
            throw new InvalidOperationException(_entitlements.GetUnavailableReason(Feature.ProAutomation));
        return _queueStore.Enqueue(item);
    }

    internal string PackageAutomationOutputs(string outputFolder, string packageName)
    {
        if (!CanUseProAutomation)
            throw new InvalidOperationException(_entitlements.GetUnavailableReason(Feature.ProAutomation));
        var outputs = _queueStore.GetItems()
            .Where(item => item.Status == "Succeeded" && !string.IsNullOrWhiteSpace(item.LastOutputPath) && File.Exists(item.LastOutputPath))
            .Select(item => item.LastOutputPath)
            .ToArray();
        return _deliveryPackagingService.CreateZip(outputs, outputFolder, packageName, SelectedZipCompressionMode);
    }

    internal PrioritySupportRequest CreatePrioritySupportRequest(string subject, string description, string outputFolder)
    {
        throw new InvalidOperationException("Priority support is not offered in Expert Export V1. Use the free support bundle or feedback workflow.");
    }

    internal int RunDueSchedulesNow()
    {
        return ProcessDueSchedules();
    }

    private int ProcessDueSchedules()
    {
        if (_isShutdown || !CanUseScheduling) return 0;
        var now = DateTimeOffset.UtcNow;
        var due = _scheduledExportService.GetDue(_scheduledExports, now);
        var processed = 0;
        foreach (var schedule in due)
        {
            var profile = _automationProfiles.GetProfiles().FirstOrDefault(item => item.Id == schedule.ProfileId);
            if (profile is null)
            {
                schedule.LastError = "Automation profile was not found.";
                schedule.RunAtUtc = now.AddMinutes(5);
                _scheduledExports.Save(schedule);
                continue;
            }
            try
            {
                var matches = AutomationRuleEngine.EvaluateFolder(profile, RuntimeDefaults.AutomationMaxSubmissionJobs);
                var truncated = matches.Count > RuntimeDefaults.AutomationMaxSubmissionJobs;
                if (truncated)
                    matches = matches.Take(RuntimeDefaults.AutomationMaxSubmissionJobs).ToArray();
                var added = 0;
                foreach (var match in matches)
                {
                    if (_queueStore.Enqueue(AutomationJobFactory.Create(profile, match.SourcePath))) added++;
                }
                var advanced = _scheduledExportService.Advance(schedule, now);
                advanced.LastError = $"Queued {added} job(s) from {matches.Count} matched file(s). Truncated={truncated}.";
                _scheduledExports.Save(advanced);
                processed++;
            }
            catch (Exception ex)
            {
                schedule.LastError = ex.Message;
                schedule.RunAtUtc = now.AddMinutes(5);
                _scheduledExports.Save(schedule);
            }
        }
        if (processed > 0)
        {
            CrashReportTracker.Default.RecordAction(CrashReportAction.ScheduleProcessed);
            QueueStatusText = $"Scheduled export: {processed} schedule(s) processed.";
        }
        return processed;
    }

    private void EnqueueSelected()
    {
        if (!CanUseProAutomation)
        {
            StatusText = _entitlements.GetUnavailableReason(Feature.ProAutomation);
            StatusTone = "Warning";
            return;
        }
        if (string.IsNullOrWhiteSpace(OutputFolder))
        {
            StatusText = "Queue: choose an output folder first.";
            StatusTone = "Warning";
            return;
        }
        var selected = Candidates.Where(candidate => candidate.IsSelected).ToList();
        if (selected.Count == 0)
        {
            QueueStatusText = "Queue: select at least one candidate.";
            return;
        }
        if (selected.Count > RuntimeDefaults.AutomationMaxSubmissionJobs)
        {
            QueueStatusText = $"Queue: submission is limited to {RuntimeDefaults.AutomationMaxSubmissionJobs} jobs. Select fewer candidates.";
            return;
        }
        var added = 0;
        foreach (var row in selected)
        {
            if (_queueStore.Enqueue(CreateQueueItem(row.FullPath, row.DisplayName, row.Model.OccurrencePath, row.Model.ScopeRoot, row.ModelState)))
                added++;
        }
        RefreshQueueItems();
        CrashReportTracker.Default.RecordAction(CrashReportAction.JobQueued);
        QueueStatusText = $"Queue: {added} job(s) added, {selected.Count - added} duplicate(s) ignored.";
        StatusText = QueueStatusText;
        StatusTone = "Info";
    }

    private void PackageQueueOutputs()
    {
        try
        {
            var packageName = "ExpertExport-Package-" + DateTime.Now.ToString("yyyyMMdd-HHmmss");
            var path = PackageAutomationOutputs(OutputFolder, packageName);
            QueueStatusText = "ZIP package created: " + path;
            StatusText = QueueStatusText;
            StatusTone = "Success";
        }
        catch (Exception ex)
        {
            QueueStatusText = "ZIP packaging failed: " + ex.Message;
            StatusText = QueueStatusText;
            StatusTone = "Error";
        }
    }

    private void OnWatchFileDetected(string path)
    {
        Application.Current?.Dispatcher.BeginInvoke(new Action(() =>
        {
            if (!IsWatchRunning || string.IsNullOrWhiteSpace(OutputFolder)) return;
            var added = _queueStore.Enqueue(CreateQueueItem(path, Path.GetFileNameWithoutExtension(path), string.Empty, string.Empty, string.Empty));
            QueueStatusText = added ? "Watch folder: job added." : "Watch folder: duplicate ignored.";
        }));
    }

    private ExportQueueItem CreateQueueItem(string sourcePath, string displayName, string occurrencePath, string scopeRoot, string modelState)
    {
        var format = ExportFormatExtensions.Parse(SelectedExportFormat);
        return new ExportQueueItem
        {
            SourcePath = sourcePath,
            DisplayName = displayName,
            OccurrencePath = occurrencePath,
            ScopeRoot = scopeRoot,
            OutputFolder = OutputFolder.Trim().Trim('"'),
            OutputLayout = SelectedOutputLayout,
            FileNameTemplate = FileNameTemplate,
            Format = format.ToString().ToUpperInvariant(),
            TargetLengthUnit = SelectedTargetLengthUnit,
            CollisionMode = SelectedCollisionMode,
            DxfVersion = SelectedDxfVersion,
            KeepFlatPattern = KeepFlatPattern,
            OuterProfileLayer = OuterProfileLayer,
            InteriorProfilesLayer = InteriorProfilesLayer,
            ModelState = modelState
        };
    }

    private void OnQueueStoreChanged() => RefreshQueueItems();

    private void RefreshQueueItems()
    {
        var selectedId = SelectedQueueItem?.Id;
        QueueItems.Clear();
        foreach (var item in _queueStore.GetItems())
            QueueItems.Add(item);
        SelectedQueueItem = QueueItems.FirstOrDefault(item => item.Id == selectedId);
        var pending = QueueItems.Count(item => item.Status == "Pending");
        var processing = QueueItems.Count(item => item.Status == "Processing");
        var succeeded = QueueItems.Count(item => item.Status == "Succeeded");
        var failed = QueueItems.Count(item => item.Status == "Failed");
        var cancelled = QueueItems.Count(item => item.Status == "Cancelled");
        QueueSummary = $"Pending {pending} | Processing {processing} | Succeeded {succeeded} | Failed {failed} | Cancelled {cancelled}";
        RemoveQueueItemCommand.NotifyCanExecuteChanged();
    }

    private void StartWatch()
    {
        if (!CanUseWatchFolder)
        {
            StatusText = _entitlements.GetUnavailableReason(Feature.WatchFolder);
            StatusTone = "Warning";
            return;
        }
        if (string.IsNullOrWhiteSpace(OutputFolder))
        {
            StatusText = "Watch folder: choose an output folder first.";
            StatusTone = "Warning";
            return;
        }
        try
        {
            _watchMonitor.Start(WatchFolder, IncludeWatchSubfolders, scanExisting: false);
            IsWatchRunning = true;
            CrashReportTracker.Default.RecordAction(CrashReportAction.WatchFolderStarted);
            PersistWatchSettings();
            QueueStatusText = "Watch folder: running.";
        }
        catch (Exception ex) when (ex is ArgumentException or IOException or UnauthorizedAccessException)
        {
            QueueStatusText = "Watch folder: " + ex.Message;
            StatusTone = "Error";
        }
    }

    private void StopWatch()
    {
        _watchMonitor.Stop();
        IsWatchRunning = false;
        CrashReportTracker.Default.RecordAction(CrashReportAction.WatchFolderStopped);
        QueueStatusText = "Watch folder: stopped.";
    }

    private void PersistWatchSettings()
    {
        _settings.SetValue("User", "WatchFolder", WatchFolder.Trim().Trim('"'));
        _settings.SetValue("User", "WatchSubfolders", IncludeWatchSubfolders);
        _settings.SetValue("User", "QueuePaused", IsQueuePaused);
        _settings.Save();
    }

    private void PauseQueue()
    {
        IsQueuePaused = true;
        _automationWorker?.SetPaused(true);
        QueueStatusText = "Queue paused.";
        PersistWatchSettings();
    }

    private void ResumeQueue()
    {
        IsQueuePaused = false;
        _automationWorker?.SetPaused(false);
        QueueStatusText = "Queue resumed.";
        PersistWatchSettings();
    }

    private void RetryQueueFailed()
    {
        var count = _queueStore.RetryFailed();
        QueueStatusText = $"Queue: {count} failed job(s) queued for retry.";
    }

    private void RemoveSelectedQueueItem()
    {
        if (SelectedQueueItem is null) return;
        var removed = _queueStore.Remove(SelectedQueueItem.Id);
        QueueStatusText = removed ? "Queue: job removed." : "Queue: job was not removed.";
    }

    private void ClearCompletedQueueItems()
    {
        var count = _queueStore.ClearCompleted();
        QueueStatusText = $"Queue: {count} completed/failed job(s) cleared.";
    }
}

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Globalization;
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
    private void Apply()
    {
        PersistSourceSettings();
        RefreshNamingPreview();
        _settings.SetUserLevel(SelectedLevel.ToString().ToUpperInvariant());
        _settings.Save();
        StatusText = $"Settings saved - {SelectedLevel.ToString().ToUpperInvariant()} - {_settings.FilePath}";
        StatusTone = "Success";
        NotifyLayoutSettled();
    }

    private void Close()
    {
        Shutdown();
        CloseRequested?.Invoke();
    }

    private async Task CollectAsync()
    {
        if (_isBusy)
            return;

        IsBusy = true;
        using var operation = CrashReportTracker.Default.BeginOperation(CrashReportOperation.CollectCandidates);
        CrashReportTracker.Default.RecordAction(CrashReportAction.CollectStarted);
        SessionSummary = string.Empty;
        LastSummaryPath = string.Empty;
        IsSummaryExpanded = false;
        _lastExportDuration = null;
        _lastVerifyDuration = null;
        StatusText = "Auto Collect: scanning...";
        StatusTone = "Info";
        var stopwatch = Stopwatch.StartNew();

        try
        {
            PersistSourceSettings();
            await Task.Delay(RuntimeLimits.ExportYieldDelayMilliseconds);
            var result = CollectSmart();
            stopwatch.Stop();

            ApplyCollectionResult(result, stopwatch);
            CrashReportTracker.Default.RecordAction(CrashReportAction.CollectCompleted);
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            Candidates.Clear();
            Issues.Clear();
            UpdateSmartSourceActions(null);
            CandidateCount = 0;
            SelectedCount = 0;
            IssueCount = 0;
            LastScanText = $"Last scan failed: {DateTime.Now:HH:mm:ss} | {stopwatch.ElapsedMilliseconds} ms";
            StatusText = "Collect FAIL: " + ex.Message;
            StatusTone = "Error";
            CrashReportTracker.Default.RecordAction(CrashReportAction.CollectFailed);
            SafeLog($"{DateTime.Now:O} | RESULT=FAIL | {ex}");
        }
        finally
        {
            IsBusy = false;
            NotifyLayoutSettled();
        }
    }

    private void ApplyCollectionResult(CandidateCollectionResult result, Stopwatch stopwatch)
    {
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
        UpdateSelectedCount();
        RefreshNamingPreview();
        foreach (var issue in result.Issues)
            Issues.Add(issue);

        CandidateCount = result.Candidates.Count;
        IssueCount = result.Issues.Count;
        UpdateSmartSourceActions(result.Decision);
        LastScanText = (result.Decision is null ? string.Empty : result.Decision.Message + " | ") + $"Last scan: {DateTime.Now:HH:mm:ss} | {stopwatch.ElapsedMilliseconds} ms";
        SmartPreviewSummary = result.Decision is null
            ? $"Smart preview: {result.Candidates.Count} candidates | {result.Issues.Count} issues | {result.ScannedFiles} files scanned"
            : $"Smart preview: {result.Decision.ReasonCode} | {result.Decision.Message} | Source: {result.Decision.SourceMode} | Candidates: {result.Candidates.Count} | Issues: {result.Issues.Count}";

        SafeLog(
            $"{DateTime.Now:O} | RESULT=PASS | candidates={result.Candidates.Count} | issues={result.Issues.Count} | scanned={result.ScannedFiles}");
        foreach (var candidate in result.Candidates)
            SafeLog(
                $"{DateTime.Now:O} | CANDIDATE | {candidate.FullPath} | {candidate.DisplayName} | {candidate.Material} | {candidate.ThicknessDisplay} | canonical_mm={candidate.ThicknessMm:F4} | {candidate.Qty} | {candidate.ModelState}");
        foreach (var issue in result.Issues)
            SafeLog($"{DateTime.Now:O} | ISSUE | {issue.Path} | {issue.Message}");

        if (result.Issues.Count > 0)
        {
            StatusTone = "Warning";
            StatusText = $"Collect: {result.Candidates.Count} candidate(s), {result.Issues.Count} issue(s). First issue: {result.Issues[0].Message}";
        }
        else if (result.Candidates.Count > 0)
        {
            StatusTone = "Success";
            StatusText = $"Auto Collect: {result.Candidates.Count} sheet-metal candidate(s) ready.";
        }
        else
        {
            StatusTone = "Info";
            StatusText = "Auto Collect: no sheet-metal candidates found. Open a sheet-metal part or choose a folder.";
        }
    }

    private void UpdateSmartSourceActions(SmartSourceDecision? decision)
    {
        _smartDecision = decision;
        var ambiguous = string.Equals(decision?.ReasonCode, "AMBIGUOUS_OPEN_DOCUMENTS", StringComparison.Ordinal);
        HasAmbiguousSmartSource = ambiguous;
        CanScanConfiguredFolder = ambiguous && decision!.FolderFallbackAvailable;
        SmartSourceMessage = decision?.Message ?? string.Empty;
        SmartEligibleDocuments.Clear();
        if (!ambiguous || decision is null)
        {
            SelectedSmartDocument = null;
            return;
        }

        foreach (var document in decision.EligibleDocuments)
            SmartEligibleDocuments.Add(new SmartDocumentOption(document));
        SelectedSmartDocument = SmartEligibleDocuments.FirstOrDefault();
    }

    private void UseSelectedSmartDocument()
    {
        if (_isBusy || SelectedSmartDocument is null)
            return;

        IsBusy = true;
        using var operation = CrashReportTracker.Default.BeginOperation(CrashReportOperation.CollectCandidates);
        CrashReportTracker.Default.RecordAction(CrashReportAction.CollectStarted);
        StatusText = "Collecting the selected Smart document...";
        StatusTone = "Info";
        var stopwatch = Stopwatch.StartNew();
        try
        {
            var result = _collector.CollectDocumentByPath(SelectedSmartDocument.FullPath, CreateCandidateCollectionOptions());
            ApplyCollectionResult(result, stopwatch);
            CrashReportTracker.Default.RecordAction(CrashReportAction.CollectCompleted);
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            Candidates.Clear();
            Issues.Clear();
            UpdateSmartSourceActions(null);
            CandidateCount = 0;
            SelectedCount = 0;
            IssueCount = 0;
            StatusText = "Selected document collect failed: " + ex.Message;
            StatusTone = "Error";
            CrashReportTracker.Default.RecordAction(CrashReportAction.CollectFailed);
            SafeLog($"{DateTime.Now:O} | USER_SELECTED_DOCUMENT_FAIL | {ex}");
        }
        finally
        {
            IsBusy = false;
            NotifyLayoutSettled();
        }
    }

    private void ScanConfiguredFolder()
    {
        if (_isBusy || !CanScanConfiguredFolder || _smartDecision is null || string.IsNullOrWhiteSpace(_smartDecision.FolderPath))
            return;

        IsBusy = true;
        using var operation = CrashReportTracker.Default.BeginOperation(CrashReportOperation.CollectCandidates);
        CrashReportTracker.Default.RecordAction(CrashReportAction.CollectStarted);
        StatusText = "Scanning the configured folder by user choice...";
        StatusTone = "Info";
        var stopwatch = Stopwatch.StartNew();
        try
        {
            var options = CreateCandidateCollectionOptions();
            options.SourceMode = SourceMode.FolderScan;
            options.SourceFolder = _smartDecision.FolderPath;
            var scan = _collector.Collect(options);
            var decision = new SmartSourceDecision
            {
                SourceMode = SourceMode.FolderScan,
                FolderPath = _smartDecision.FolderPath,
                ReasonCode = "USER_SELECTED_FOLDER",
                Message = "Smart: scanned the configured folder by user choice."
            };
            ApplyCollectionResult(new CandidateCollectionResult(scan.Candidates, scan.Issues, scan.ScannedFiles, decision), stopwatch);
            CrashReportTracker.Default.RecordAction(CrashReportAction.CollectCompleted);
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            Candidates.Clear();
            Issues.Clear();
            UpdateSmartSourceActions(null);
            CandidateCount = 0;
            SelectedCount = 0;
            IssueCount = 0;
            StatusText = "Configured folder scan failed: " + ex.Message;
            StatusTone = "Error";
            CrashReportTracker.Default.RecordAction(CrashReportAction.CollectFailed);
            SafeLog($"{DateTime.Now:O} | USER_SELECTED_FOLDER_FAIL | {ex}");
        }
        finally
        {
            IsBusy = false;
            NotifyLayoutSettled();
        }
    }

    private async Task ExportSelectedAsync()
    {
        if (_isBusy)
            return;
        var selected = Candidates.Where(candidate => candidate.IsSelected).ToList();
        await ExportCandidatesAsync(selected, SelectedExportFormat + " export");
    }

    private async Task RetryFailedAsync()
    {
        if (_isBusy)
            return;
        var selected = Candidates
            .Where(candidate => string.Equals(candidate.ExportStatus, "Failed", StringComparison.OrdinalIgnoreCase))
            .ToList();
        if (selected.Count == 0)
        {
            StatusText = SelectedExportFormat + " retry: no failed candidates.";
            StatusTone = "Warning";
            return;
        }
        await ExportCandidatesAsync(selected, SelectedExportFormat + " retry");
    }

    private void SkipFailed()
    {
        if (_isBusy)
            return;
        var failed = Candidates
            .Where(candidate => string.Equals(candidate.ExportStatus, "Failed", StringComparison.OrdinalIgnoreCase))
            .ToList();
        if (failed.Count == 0)
        {
            StatusText = SelectedExportFormat + " skip: no failed candidates.";
            StatusTone = "Warning";
            return;
        }

        foreach (var candidate in failed)
        {
            candidate.ExportStatus = "Skipped";
            candidate.ExportMessage = "Skipped by user.";
            candidate.VerifyStatus = "Skipped";
            candidate.VerifyMessage = "Skipped by user.";
            candidate.IsSelected = false;
            SafeLog($"{DateTime.Now:O} | USER_SKIP_FAILED | {candidate.FullPath}");
        }

        RefreshExportSummaryFromCandidates();
        StatusText = $"{failed.Count} failed export(s) skipped by user.";
        StatusTone = "Warning";
    }

    private void OpenOutputFolder()
    {
        if (_isBusy)
            return;
        var path = OutputFolder;
        if (string.IsNullOrWhiteSpace(path))
        {
            StatusText = "Choose an output folder first.";
            StatusTone = "Warning";
            return;
        }

        try
        {
            _openOutputFolder(path);
            StatusText = "Output folder opened: " + path;
            StatusTone = "Success";
            SafeLog($"{DateTime.Now:O} | USER_OPEN_OUTPUT_FOLDER | {path}");
        }
        catch (Exception ex)
        {
            StatusText = "Output folder could not be opened: " + ex.Message;
            StatusTone = "Error";
            SafeLog($"{DateTime.Now:O} | USER_OPEN_OUTPUT_FOLDER_FAIL | {path} | {ex}");
        }
    }

    private void RefreshExportSummaryFromCandidates()
    {
        var success = Candidates.Count(candidate => string.Equals(candidate.ExportStatus, "Success", StringComparison.OrdinalIgnoreCase));
        var skipped = Candidates.Count(candidate => string.Equals(candidate.ExportStatus, "Skipped", StringComparison.OrdinalIgnoreCase));
        var failed = Candidates.Count(candidate => string.Equals(candidate.ExportStatus, "Failed", StringComparison.OrdinalIgnoreCase));
        ExportSummary = $"{success} exported | {skipped} skipped | {failed} failed";
    }

    private async Task ExportCandidatesAsync(IReadOnlyList<PreFlightCandidate> selected, string runLabel)
    {
        if (_isBusy)
            return;
        if (_exportEngine is null)
        {
            StatusText = "Export is unavailable because the Inventor export engine is not loaded.";
            StatusTone = "Error";
            return;
        }
        var selectedFormat = ExportFormatExtensions.Parse(SelectedExportFormat);
        var unsupported = selected.FirstOrDefault(candidate =>
            !ExportFormatCapabilities.IsSupported(candidate.FullPath, selectedFormat));
        if (unsupported is not null)
        {
            StatusText = SelectedExportFormat + " is not supported for " + unsupported.FullPath + ". " +
                         ExportFormatCapabilities.GetUnsupportedReason(unsupported.FullPath, selectedFormat);
            StatusTone = "Warning";
            return;
        }
        var formatCapability = TranslatorCapabilityService.Current.Find(selectedFormat);
        if (formatCapability?.State == CapabilityState.Unavailable)
        {
            StatusText = SelectedExportFormat + " is unavailable in this Inventor runtime. " + formatCapability.Reason;
            StatusTone = "Warning";
            return;
        }

        _activeExportLabel = runLabel;
        if (selected.Count == 0)
        {
            StatusText = $"{runLabel}: select at least one candidate.";
            StatusTone = "Warning";
            return;
        }
        if (string.IsNullOrWhiteSpace(OutputFolder))
        {
            StatusText = runLabel + ": choose an output folder.";
            StatusTone = "Warning";
            return;
        }

        var collisionMode = string.Equals(SelectedCollisionMode, "Skip", StringComparison.OrdinalIgnoreCase)
            ? CollisionMode.Skip
            : CollisionMode.Version;
        IReadOnlyList<NamingPreviewItem> exportPlan;
        try
        {
            exportPlan = _namingPreviewService.Build(OutputFolder, FileNameTemplate, collisionMode,
                selected.Select(candidate => candidate.Model).ToList(), _activeBatchRename, selectedFormat,
                OutputLayoutExtensions.Parse(SelectedOutputLayout));
        }
        catch (Exception ex) when (ex is ArgumentException or NotSupportedException or PathTooLongException or
                                   IOException or UnauthorizedAccessException)
        {
            StatusText = runLabel + ": naming preview failed. " + ex.Message;
            StatusTone = "Error";
            return;
        }

        var preview = ExportPlanPreviewBuilder.Build(exportPlan, OutputFolder, FileNameTemplate,
            selectedFormat, collisionMode, OutputLayoutExtensions.Parse(SelectedOutputLayout),
            TargetLengthUnit, KeepFlatPattern, SelectedDxfVersion, OuterProfileLayer, InteriorProfilesLayer);
        if (!preview.CanContinue)
        {
            StatusText = runLabel + ": preview contains errors or no exportable files.";
            StatusTone = "Error";
            return;
        }
        var previewDecision = _confirmExportPlan(preview);
        if (previewDecision == ExportPlanPreviewDecision.Edit)
        {
            _editExportScope();
            StatusText = runLabel + ": export cancelled. Edit the scope, then run preview again.";
            StatusTone = "Info";
            return;
        }
        if (previewDecision != ExportPlanPreviewDecision.Continue)
        {
            StatusText = runLabel + ": cancelled before export.";
            StatusTone = "Info";
            return;
        }

        PersistSourceSettings();
        IsBusy = true;
        using var operation = CrashReportTracker.Default.BeginOperation(GetCrashOperation(selectedFormat));
        CrashReportTracker.Default.RecordAction(CrashReportAction.ExportStarted);
        ExportProgress = 0;
        ExportSummary = runLabel + " running...";
        StatusText = $"{runLabel}: 0/{selected.Count}";
        StatusTone = "Info";
        var stopwatch = Stopwatch.StartNew();
        var success = 0;
        var skipped = 0;
        var failed = 0;
        var completed = 0;
        var cancelled = false;
        using var cts = new CancellationTokenSource();
        _exportCts = cts;
        PauseExportCommand.NotifyCanExecuteChanged();
        ResumeExportCommand.NotifyCanExecuteChanged();
        CancelExportCommand.NotifyCanExecuteChanged();
        SafeLog($"{DateTime.Now:O} | BATCH_START | run={runLabel} | selected={selected.Count} | output={OutputFolder}");
        var manifestItems = new List<ExportBatchManifestItem>();
        var manifest = new ExportBatchManifest
        {
            BatchId = DateTime.Now.ToString("yyyyMMdd-HHmmss-fff") + "-" + Guid.NewGuid().ToString("N").Substring(0, 8),
            CreatedUtc = DateTimeOffset.UtcNow,
            OutputFolder = OutputFolder,
            RunLabel = runLabel,
            Items = Array.Empty<ExportBatchManifestItem>()
        };
        _lastExportManifest = manifest;
        LastExportManifestPath = string.Empty;

        try
        {
            for (var index = 0; index < selected.Count; index++)
            {
                var row = selected[index];
                var unitPlan = ExportUnitPolicy.Resolve(selectedFormat, row.Model.LengthUnit, TargetLengthUnit);
                var manifestItem = new ExportBatchManifestItem
                {
                    SourcePath = row.FullPath,
                    Format = SelectedExportFormat,
                    SourceLengthUnit = row.Model.LengthUnit.ToString(),
                    TargetLengthUnit = unitPlan.EffectiveUnit.ToString(),
                    UnitFactor = unitPlan.Factor?.ToString("G17", CultureInfo.InvariantCulture) ?? string.Empty,
                    UnitWarning = string.IsNullOrWhiteSpace(unitPlan.Warning) ? unitPlan.Error : unitPlan.Warning,
                    ModelState = row.ModelState,
                    TimestampUtc = DateTimeOffset.UtcNow,
                    Status = "Pending"
                };
                manifestItems.Add(manifestItem);
                if (cts.IsCancellationRequested)
                {
                    cancelled = true;
                    row.ExportStatus = "Skipped";
                    row.ExportMessage = "Cancelled before export.";
                    manifestItem.Status = "Skipped";
                    manifestItem.ErrorCode = "E_USER_CANCEL";
                    manifestItem.ErrorMessage = row.ExportMessage;
                    manifestItem.TimestampUtc = DateTimeOffset.UtcNow;
                    skipped++;
                    continue;
                }

                try
                {
                    await _exportPauseGate.WaitAsync(cts.Token);
                    _exportPauseGate.Release();
                }
                catch (OperationCanceledException) when (cts.IsCancellationRequested)
                {
                    cancelled = true;
                    row.ExportStatus = "Skipped";
                    row.ExportMessage = "Cancelled while paused.";
                    manifestItem.Status = "Skipped";
                    manifestItem.ErrorCode = "E_USER_CANCEL";
                    manifestItem.ErrorMessage = row.ExportMessage;
                    manifestItem.TimestampUtc = DateTimeOffset.UtcNow;
                    skipped++;
                    continue;
                }

                row.ExportStatus = "Exporting";
                row.ExportMessage = string.Empty;
                row.OutputPath = string.Empty;
                row.VerifyStatus = "Not verified";
                row.VerifyMessage = string.Empty;
                StatusText = $"{runLabel}: {completed}/{selected.Count} - {row.DisplayName}";
                ExportProgress = (double)completed / selected.Count * 100.0;
                await Task.Yield();

                try
                {
                    var testDelayMs = ReadTestExportDelayMs();
                    if (testDelayMs > 0)
                    {
                        SafeLog($"{DateTime.Now:O} | TEST_DELAY | ms={testDelayMs}");
                        await Task.Delay(testDelayMs, cts.Token);
                    }

                    var naming = exportPlan[index];
                    if (naming.HasError)
                    {
                        failed++;
                        row.ExportStatus = "Failed";
                        row.ExportMessage = naming.ErrorMessage;
                        manifestItem.Status = "Failed";
                        manifestItem.ErrorCode = "E_NAMING";
                        manifestItem.ErrorMessage = naming.ErrorMessage;
                        manifestItem.TimestampUtc = DateTimeOffset.UtcNow;
                        SafeLog($"{DateTime.Now:O} | ITEM_FAIL | {row.FullPath} | naming | {naming.ErrorMessage}");
                        continue;
                    }
                    if (naming.IsSkipped)
                    {
                        row.ExportStatus = "Skipped";
                        row.ExportMessage = naming.Message;
                        manifestItem.Status = "Skipped";
                        manifestItem.ErrorCode = "E_SKIP";
                        manifestItem.ErrorMessage = naming.Message;
                        manifestItem.TimestampUtc = DateTimeOffset.UtcNow;
                        skipped++;
                        SafeLog($"{DateTime.Now:O} | ITEM_SKIP | {row.FullPath} | collision");
                        continue;
                    }

                    var workflowResult = await _exportWorkflow!.ExportAsync(new ExportRequest
                    {
                        FullName = row.FullPath,
                        OutputFolder = OutputFolder,
                        OutputPath = naming.OutputPath,
                        FileNameTemplate = FileNameTemplate,
                        Format = selectedFormat,
                        TargetLengthUnit = TargetLengthUnit,
                        CollisionMode = collisionMode,
                        KeepFlatPattern = KeepFlatPattern,
                        DxfVersion = SelectedDxfVersion,
                        OuterProfileLayer = OuterProfileLayer,
                        InteriorProfilesLayer = InteriorProfilesLayer,
                        ModelState = row.ModelState
                    }, cts.Token);
                    var result = workflowResult.Result;

                    if (result.Success)
                    {
                        success++;
                        row.ExportStatus = "Success";
                        row.ExportMessage = result.OutputPath ?? string.Empty;
                        row.OutputPath = result.OutputPath ?? string.Empty;
                        manifestItem.Status = "Success";
                        manifestItem.OutputPath = row.OutputPath;
                        manifestItem.TimestampUtc = DateTimeOffset.UtcNow;
                        SafeLog($"{DateTime.Now:O} | ITEM_PASS | {row.FullPath} | {result.OutputPath} | model_state={row.ModelState}");
                    }
                    else if (result.ErrorCode == "E_USER_CANCEL" || cts.IsCancellationRequested)
                    {
                        cancelled = true;
                        skipped++;
                        row.ExportStatus = "Skipped";
                        row.ExportMessage = "Cancelled.";
                        manifestItem.Status = "Skipped";
                        manifestItem.ErrorCode = "E_USER_CANCEL";
                        manifestItem.ErrorMessage = row.ExportMessage;
                        manifestItem.TimestampUtc = DateTimeOffset.UtcNow;
                        SafeLog($"{DateTime.Now:O} | ITEM_CANCEL | {row.FullPath}");
                    }
                    else if (result.ErrorCode == "E_SKIP")
                    {
                        skipped++;
                        row.ExportStatus = "Skipped";
                        row.ExportMessage = result.ErrorMessage ?? "Skipped.";
                        manifestItem.Status = "Skipped";
                        manifestItem.ErrorCode = "E_SKIP";
                        manifestItem.ErrorMessage = row.ExportMessage;
                        manifestItem.TimestampUtc = DateTimeOffset.UtcNow;
                        SafeLog($"{DateTime.Now:O} | ITEM_SKIP | {row.FullPath} | {result.ErrorMessage}");
                    }
                    else
                    {
                        failed++;
                        row.ExportStatus = "Failed";
                        row.ExportMessage = result.ErrorMessage ?? result.ErrorCode ?? "Unknown export error.";
                        manifestItem.Status = "Failed";
                        manifestItem.ErrorCode = result.ErrorCode ?? "E_EXPORT";
                        manifestItem.ErrorMessage = row.ExportMessage;
                        manifestItem.TimestampUtc = DateTimeOffset.UtcNow;
                        SafeLog($"{DateTime.Now:O} | ITEM_FAIL | {row.FullPath} | {result.ErrorCode} | {result.ErrorMessage} | category={workflowResult.ErrorCategory} | attempts={workflowResult.Attempts} | model_state={row.ModelState} | {workflowResult.Exception}");
                    }
                }
                catch (OperationCanceledException) when (cts.IsCancellationRequested)
                {
                    cancelled = true;
                    skipped++;
                    row.ExportStatus = "Skipped";
                    row.ExportMessage = "Cancelled.";
                    manifestItem.Status = "Skipped";
                    manifestItem.ErrorCode = "E_USER_CANCEL";
                    manifestItem.ErrorMessage = row.ExportMessage;
                    manifestItem.TimestampUtc = DateTimeOffset.UtcNow;
                    SafeLog($"{DateTime.Now:O} | ITEM_CANCEL | {row.FullPath}");
                }
                catch (Exception ex)
                {
                    failed++;
                    row.ExportStatus = "Failed";
                    row.ExportMessage = ex.Message;
                    manifestItem.Status = "Failed";
                    manifestItem.ErrorCode = "E_EXPORT";
                    manifestItem.ErrorMessage = ex.Message;
                    manifestItem.TimestampUtc = DateTimeOffset.UtcNow;
                    SafeLog($"{DateTime.Now:O} | ITEM_FAIL | {row.FullPath} | {ex}");
                }
                finally
                {
                    completed++;
                    ExportProgress = (double)completed / selected.Count * 100.0;
                }
            }
        }
        finally
        {
            _exportCts = null;
            PauseExportCommand.NotifyCanExecuteChanged();
            ResumeExportCommand.NotifyCanExecuteChanged();
            IsExportPaused = false;
            if (_exportPauseGate.CurrentCount == 0)
                _exportPauseGate.Release();
            CancelExportCommand.NotifyCanExecuteChanged();
            ExportProgress = 100;
            ExportSummary = $"{success} exported | {skipped} skipped | {failed} failed";
            manifest.CompletedUtc = DateTimeOffset.UtcNow;
            manifest.Items = manifestItems;
            manifest.Result = cancelled ? "CANCELED" : failed == 0 ? "PASS" : "FAIL";
            try
            {
                LastExportManifestPath = _exportManifestService.Write(manifest);
                SafeLog($"{DateTime.Now:O} | MANIFEST | {LastExportManifestPath}");
            }
            catch (Exception ex)
            {
                SafeLog($"{DateTime.Now:O} | MANIFEST_FAIL | {ex}");
            }
            RecordLocalInsights(SelectedExportFormat, OutputFolder, FileNameTemplate, SelectedSourceMode, success, failed);
            stopwatch.Stop();
            _lastExportDuration = stopwatch.Elapsed;
            RecordExportTelemetry(selectedFormat, failed == 0 && !cancelled, selected.Count, stopwatch.Elapsed, cancelled, failed > 0);
            SessionSummary = BuildSessionSummary();
            StatusText = cancelled
                ? $"{runLabel} cancelled. {ExportSummary}"
                : $"{runLabel} complete. {ExportSummary}";
            StatusTone = failed > 0 ? "Error" : cancelled || skipped > 0 ? "Warning" : "Success";
            SafeLog($"{DateTime.Now:O} | BATCH_RESULT={(cancelled ? "CANCELED" : failed == 0 ? "PASS" : "FAIL")} | success={success} | skipped={skipped} | failed={failed}");
            CrashReportTracker.Default.RecordAction(failed > 0
                ? CrashReportAction.ExportFailed
                : CrashReportAction.ExportCompleted);
            IsBusy = false;
            RefreshNamingPreview();
            NotifyLayoutSettled();
        }
    }

    private void PauseExport()
    {
        if (_exportCts is null || _isExportPaused)
            return;
        if (!_exportPauseGate.Wait(0))
            return;
        IsExportPaused = true;
        StatusText = _activeExportLabel + " paused.";
        StatusTone = "Warning";
    }

    private void ResumeExport()
    {
        if (!_isExportPaused)
            return;
        IsExportPaused = false;
        _exportPauseGate.Release();
        StatusText = _activeExportLabel + " resumed.";
        StatusTone = "Info";
    }

    private async Task VerifyExportsAsync()
    {
        if (_isBusy)
            return;

        var rows = Candidates
            .Where(candidate => candidate.IsSelected &&
                                string.Equals(candidate.ExportStatus, "Success", StringComparison.OrdinalIgnoreCase) &&
                                !string.IsNullOrWhiteSpace(candidate.OutputPath))
            .ToList();
        if (rows.Count == 0)
        {
            StatusText = "Export verify: select at least one successfully exported candidate.";
            StatusTone = "Warning";
            return;
        }

        PersistSourceSettings();
        IsBusy = true;
        using var operation = CrashReportTracker.Default.BeginOperation(CrashReportOperation.VerifyExports);
        CrashReportTracker.Default.RecordAction(CrashReportAction.VerifyStarted);
        ExportProgress = 0;
        VerifySummary = "Export verification running...";
        StatusText = $"Export verify: 0/{rows.Count}";
        StatusTone = "Info";
        var stopwatch = Stopwatch.StartNew();
        var verifier = new ExportFileVerifier();
        var verified = 0;
        var skipped = 0;
        var failed = 0;
        var completed = 0;
        var cancelled = false;
        using var cts = new CancellationTokenSource();
        _verifyCts = cts;
        CancelExportCommand.NotifyCanExecuteChanged();
        SafeLog($"{DateTime.Now:O} | VERIFY_START | selected={rows.Count}");

        try
        {
            foreach (var row in rows)
            {
                if (cts.IsCancellationRequested)
                {
                    cancelled = true;
                    row.VerifyStatus = "Skipped";
                    row.VerifyMessage = "Cancelled before verification.";
                    skipped++;
                    continue;
                }

                row.VerifyStatus = "Verifying";
                row.VerifyMessage = string.Empty;
                var manifestItem = _lastExportManifest?.Items.FirstOrDefault(item =>
                    string.Equals(item.SourcePath, row.FullPath, StringComparison.OrdinalIgnoreCase) &&
                    string.Equals(item.OutputPath, row.OutputPath, StringComparison.OrdinalIgnoreCase));
                if (manifestItem is not null)
                {
                    manifestItem.VerificationStatus = "Running";
                    manifestItem.VerificationMessage = string.Empty;
                }
                StatusText = $"Export verify: {completed}/{rows.Count} - {row.DisplayName}";
                ExportProgress = (double)completed / rows.Count * 100.0;
                await Task.Yield();

                try
                {
                    var outputFormat = ExportFormatExtensions.FromExtension(row.OutputPath) ?? ExportFormat.Dxf;
                    var result = await verifier.VerifyAsync(row.OutputPath, outputFormat, cts.Token, row.Model.LengthUnit);
                    if (result.Success)
                    {
                        verified++;
                        row.VerifyStatus = "Verified";
                        var length = new FileInfo(row.OutputPath).Length;
                        row.VerifyMessage = $"Geometry sanity PASS | {length:N0} bytes";
                        if (manifestItem is not null)
                        {
                            manifestItem.VerificationStatus = "Verified";
                            manifestItem.VerificationMessage = row.VerifyMessage;
                        }
                        SafeLog($"{DateTime.Now:O} | ITEM_PASS | {row.OutputPath} | bytes={length}");
                    }
                    else if (result.ErrorCode == "E_USER_CANCEL" || cts.IsCancellationRequested)
                    {
                        cancelled = true;
                        skipped++;
                        row.VerifyStatus = "Skipped";
                        row.VerifyMessage = "Cancelled.";
                        if (manifestItem is not null)
                        {
                            manifestItem.VerificationStatus = "Skipped";
                            manifestItem.VerificationMessage = row.VerifyMessage;
                        }
                        SafeLog($"{DateTime.Now:O} | ITEM_CANCEL | {row.OutputPath}");
                    }
                    else
                    {
                        failed++;
                        row.VerifyStatus = "Failed";
                        row.VerifyMessage = $"{result.ErrorCode}: {result.ErrorMessage}";
                        if (manifestItem is not null)
                        {
                            manifestItem.VerificationStatus = "Failed";
                            manifestItem.VerificationMessage = row.VerifyMessage;
                        }
                        SafeLog($"{DateTime.Now:O} | ITEM_FAIL | {row.OutputPath} | {result.ErrorCode} | {result.ErrorMessage}");
                    }
                }
                catch (OperationCanceledException) when (cts.IsCancellationRequested)
                {
                    cancelled = true;
                    skipped++;
                    row.VerifyStatus = "Skipped";
                    row.VerifyMessage = "Cancelled.";
                    if (manifestItem is not null)
                    {
                        manifestItem.VerificationStatus = "Skipped";
                        manifestItem.VerificationMessage = row.VerifyMessage;
                    }
                    SafeLog($"{DateTime.Now:O} | ITEM_CANCEL | {row.OutputPath}");
                }
                catch (Exception ex)
                {
                    failed++;
                    row.VerifyStatus = "Failed";
                    row.VerifyMessage = ex.Message;
                    if (manifestItem is not null)
                    {
                        manifestItem.VerificationStatus = "Failed";
                        manifestItem.VerificationMessage = row.VerifyMessage;
                    }
                    SafeLog($"{DateTime.Now:O} | ITEM_FAIL | {row.OutputPath} | {ex}");
                }
                finally
                {
                    completed++;
                    ExportProgress = (double)completed / rows.Count * 100.0;
                }
            }
        }
        finally
        {
            _verifyCts = null;
            CancelExportCommand.NotifyCanExecuteChanged();
            ExportProgress = 100;
            VerifySummary = $"{verified} verified | {skipped} skipped | {failed} failed";
            if (_lastExportManifest is not null)
            {
                _lastExportManifest.VerificationCompletedUtc = DateTimeOffset.UtcNow;
                try
                {
                    LastExportManifestPath = _exportManifestService.Write(_lastExportManifest);
                    SafeLog($"{DateTime.Now:O} | MANIFEST_VERIFY | {LastExportManifestPath}");
                }
                catch (Exception ex)
                {
                    SafeLog($"{DateTime.Now:O} | MANIFEST_VERIFY_FAIL | {ex}");
                }
            }
            stopwatch.Stop();
            _lastVerifyDuration = stopwatch.Elapsed;
            SessionSummary = BuildSessionSummary();
            StatusText = cancelled
                ? $"DXF verify cancelled. {VerifySummary}"
                : $"DXF verify complete. {VerifySummary}";
            StatusTone = failed > 0 ? "Error" : cancelled || skipped > 0 ? "Warning" : "Success";
            SafeLog($"{DateTime.Now:O} | VERIFY_RESULT={(cancelled ? "CANCELED" : failed == 0 ? "PASS" : "FAIL")} | verified={verified} | skipped={skipped} | failed={failed}");
            CrashReportTracker.Default.RecordAction(failed > 0
                ? CrashReportAction.VerifyFailed
                : CrashReportAction.VerifyCompleted);
            IsBusy = false;
            NotifyLayoutSettled();
        }
    }

    private static CrashReportOperation GetCrashOperation(ExportFormat format) => format switch
    {
        ExportFormat.Dxf => CrashReportOperation.ExportDxf,
        ExportFormat.Step => CrashReportOperation.ExportStep,
        ExportFormat.Pdf => CrashReportOperation.ExportPdf,
        ExportFormat.Stl => CrashReportOperation.ExportStl,
        _ => CrashReportOperation.Unknown
    };
}

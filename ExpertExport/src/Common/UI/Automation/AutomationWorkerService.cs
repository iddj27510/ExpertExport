using System;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Threading;
using InventorExport.Core.Automation;
using InventorExport.Core.Diagnostics;
using InventorExport.Engines;
using InventorExport.Engines.Diagnostics;

namespace InventorExport.UI.Automation;

/// <summary>Processes the shared local automation inbox without idle polling.</summary>
public sealed class AutomationWorkerService : IDisposable
{
    private readonly AutomationJobStore _store = new();
    private readonly IExportEngine? _exportEngine;
    private readonly IExportWorkflowService? _exportWorkflow;
    private readonly Func<string, CandidateCollectionResult>? _candidateCollector;
    private readonly NamingPreviewService _namingPreviewService = new();
    private Dispatcher? _dispatcher;
    private FileSystemWatcher? _watcher;
    private DispatcherTimer? _debounce;
    private CancellationTokenSource? _cts;
    private string? _currentJobId;
    private bool _isProcessing;
    private bool _isStopped;
    private bool _isPaused;
    private bool _processQueued;

    public event Action<string>? StatusChanged;
    public event Action<bool>? ProcessingChanged;
    public event Action? StoreChanged;

    public AutomationWorkerService(IExportEngine? exportEngine,
        Func<string, CandidateCollectionResult>? candidateCollector = null,
        IExportWorkflowService? exportWorkflow = null)
    {
        _exportEngine = exportEngine;
        _exportWorkflow = exportWorkflow ?? (exportEngine is null ? null : new ExportWorkflowService(exportEngine));
        _candidateCollector = candidateCollector;
    }

    public string CurrentStatus { get; private set; } = "Automation: idle.";
    public bool IsProcessing => _isProcessing;

    public void Start()
    {
        if (_watcher is not null) return;
        _isStopped = false;
        try
        {
            var recovered = _store.RecoverInterrupted();
            if (recovered > 0)
                SetStatus($"Automation: recovered {recovered} interrupted job(s).");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or Microsoft.Data.Sqlite.SqliteException)
        {
            SetStatus("Automation recovery unavailable: " + ex.Message);
        }

        AutomationJobStore.WorkAvailable += OnWorkAvailable;
        var directory = Path.GetDirectoryName(_store.FilePath);
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
            _watcher = new FileSystemWatcher(directory, Path.GetFileName(_store.FilePath) + "*")
            {
                NotifyFilter = NotifyFilters.FileName | NotifyFilters.LastWrite | NotifyFilters.Size,
                EnableRaisingEvents = true
            };
            _watcher.Changed += OnStoreFileChanged;
            _watcher.Created += OnStoreFileChanged;
            _watcher.Deleted += OnStoreFileChanged;
            _watcher.Renamed += OnStoreFileRenamed;
        }

        _processQueued = true;
        EnsureDebounceTimer();
        QueueProcess();
    }

    /// <summary>Binds queue processing to the dispatcher that owns the WPF UI.</summary>
    public void AttachToDispatcher(Dispatcher dispatcher)
    {
        if (dispatcher is null) throw new ArgumentNullException(nameof(dispatcher));
        if (ReferenceEquals(_dispatcher, dispatcher)) return;

        _debounce?.Stop();
        _debounce = null;
        _dispatcher = dispatcher;
        if (_isStopped) return;

        EnsureDebounceTimer();
        if (_processQueued) QueueProcess();
    }

    private void EnsureDebounceTimer()
    {
        if (_isStopped || _dispatcher is null || _debounce is not null) return;
        _debounce = new DispatcherTimer(DispatcherPriority.Normal, _dispatcher)
        {
            Interval = TimeSpan.FromMilliseconds(RuntimeLimits.AutomationDebounceMilliseconds)
        };
        _debounce.Tick += OnDebounceTick;
    }

    private async void OnDebounceTick(object? sender, EventArgs e)
    {
        _debounce?.Stop();
        StoreChanged?.Invoke();
        await ProcessNextAsync();
    }

    public void Stop()
    {
        _isStopped = true;
        _processQueued = false;
        AutomationJobStore.WorkAvailable -= OnWorkAvailable;
        if (_watcher is not null)
        {
            _watcher.Changed -= OnStoreFileChanged;
            _watcher.Created -= OnStoreFileChanged;
            _watcher.Deleted -= OnStoreFileChanged;
            _watcher.Renamed -= OnStoreFileRenamed;
            _watcher.Dispose();
            _watcher = null;
        }
        _debounce?.Stop();
        _debounce = null;
        _cts?.Cancel();
    }

    public void SetPaused(bool paused)
    {
        _isPaused = paused;
        if (!paused) QueueProcess();
    }

    public void RequestCancelCurrent()
    {
        try
        {
            var id = _currentJobId;
            if (!string.IsNullOrWhiteSpace(id))
                _store.RequestCancel(id!);
            _cts?.Cancel();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or Microsoft.Data.Sqlite.SqliteException)
        {
            SetStatus("Automation cancel unavailable: " + ex.Message);
        }
    }

    public void Dispose() => Stop();

    private void OnWorkAvailable() => QueueProcess();

    private void OnStoreFileChanged(object sender, FileSystemEventArgs e) => QueueProcess();

    private void OnStoreFileRenamed(object sender, RenamedEventArgs e) => QueueProcess();

    private void QueueProcess()
    {
        if (_isStopped) return;
        _processQueued = true;
        if (_dispatcher is null) return;

        EnsureDebounceTimer();
        if (_debounce is null) return;
        _dispatcher.BeginInvoke(new Action(() =>
        {
            if (_isStopped || _debounce is null) return;
            _processQueued = false;
            _debounce.Stop();
            _debounce.Start();
        }));
    }

    private async Task ProcessNextAsync()
    {
        if (_isStopped || _isPaused || _isProcessing || _exportEngine is null) return;
        AutomationJob? job;
        try
        {
            job = _store.ClaimNext();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or Microsoft.Data.Sqlite.SqliteException)
        {
            SetStatus("Automation inbox unavailable: " + ex.Message);
            return;
        }
        if (job is null) return;

        using var operation = CrashReportTracker.Default.BeginOperation(CrashReportOperation.Automation);
        _currentJobId = job.Id;
        _isProcessing = true;
        ProcessingChanged?.Invoke(true);
        SetStatus($"Automation: processing {job.Id}...");
        try
        {
            if (string.Equals(_store.Get(job.Id)?.Status, AutomationJobStatuses.CancelRequested, StringComparison.OrdinalIgnoreCase))
            {
                _store.MarkCancelled(job.Id);
                SetStatus("Automation: job cancelled.");
                return;
            }

            var format = ExportFormatExtensions.Parse(job.Format);
            var collisionMode = string.Equals(job.CollisionMode, "SKIP", StringComparison.OrdinalIgnoreCase)
                ? CollisionMode.Skip
                : CollisionMode.Version;
            var candidate = CreateCandidate(job, _candidateCollector);
            var naming = _namingPreviewService.Build(job.OutputFolder, job.FileNameTemplate, collisionMode,
                new[] { candidate }, null, format, OutputLayoutExtensions.Parse(job.OutputLayout)).Single();
            if (naming.HasError)
            {
                _store.MarkFailed(job.Id, naming.ErrorMessage);
                SetStatus("Automation: naming failed.");
                return;
            }
            if (naming.IsSkipped)
            {
                _store.MarkFailed(job.Id, naming.Message);
                SetStatus("Automation: job skipped by collision policy.");
                return;
            }

            using var cts = new CancellationTokenSource();
            _cts = cts;
            var workflowResult = await _exportWorkflow!.ExportAsync(new ExportRequest
            {
                FullName = job.SourcePath,
                OutputFolder = job.OutputFolder,
                OutputPath = naming.OutputPath,
                FileNameTemplate = job.FileNameTemplate,
                Format = format,
                TargetLengthUnit = ExportUnitPolicy.ParseTargetUnit(job.TargetLengthUnit),
                CollisionMode = collisionMode,
                KeepFlatPattern = job.KeepFlatPattern,
                DxfVersion = job.DxfVersion,
                OuterProfileLayer = job.OuterProfileLayer,
                InteriorProfilesLayer = job.InteriorProfilesLayer,
                ModelState = job.ModelState
            }, cts.Token);
            var result = workflowResult.Result;

            var currentStatus = _store.Get(job.Id)?.Status;
            if (string.Equals(currentStatus, AutomationJobStatuses.CancelRequested, StringComparison.OrdinalIgnoreCase) ||
                string.Equals(result.ErrorCode, "E_USER_CANCEL", StringComparison.OrdinalIgnoreCase))
            {
                _store.MarkCancelled(job.Id, result.OutputPath);
                SetStatus("Automation: job cancelled.");
            }
            else if (result.Success)
            {
                var outputPath = result.OutputPath ?? string.Empty;
                var verifyResult = await new ExportFileVerifier().VerifyAsync(
                    outputPath,
                    format,
                    cts.Token,
                    ExportUnitPolicy.ParseTargetUnit(job.TargetLengthUnit));

                if (verifyResult.ErrorCode == "E_USER_CANCEL" || cts.IsCancellationRequested)
                {
                    _store.MarkCancelled(job.Id, outputPath);
                    SetStatus("Automation: job cancelled.");
                }
                else if (verifyResult.Success)
                {
                    _store.MarkSucceeded(job.Id, outputPath);
                    _store.MarkVerified(job.Id, true,
                        $"Geometry sanity PASS | {new FileInfo(outputPath).Length:N0} bytes");
                    SetStatus("Automation: job completed.");
                }
                else
                {
                    var message = $"{verifyResult.ErrorCode}: {verifyResult.ErrorMessage}";
                    _store.MarkVerificationFailed(job.Id, outputPath,
                        "Output verification failed: " + message);
                    _store.MarkVerified(job.Id, false, message);
                    SetStatus("Automation: job verification failed.");
                }
            }
            else
            {
                _store.MarkFailed(job.Id, AutomationErrorFormatter.Format(result.ErrorCode, result.ErrorMessage) +
                    " | category=" + workflowResult.ErrorCategory + " | attempts=" + workflowResult.Attempts);
                SetStatus("Automation: job failed.");
            }
        }
        catch (OperationCanceledException)
        {
            _store.MarkCancelled(job.Id);
            SetStatus("Automation: job cancelled.");
        }
        catch (Exception ex)
        {
            var currentStatus = _store.Get(job.Id)?.Status;
            if (string.Equals(currentStatus, AutomationJobStatuses.CancelRequested, StringComparison.OrdinalIgnoreCase))
                _store.MarkCancelled(job.Id);
            else
            {
                LocalLog.Write(LocalLogLevel.Error, "Automation job failed: " + ex);
                _store.MarkFailed(job.Id, ex.Message);
            }
            SetStatus("Automation: job failed.");
        }
        finally
        {
            _cts = null;
            _currentJobId = null;
            _isProcessing = false;
            ProcessingChanged?.Invoke(false);
            QueueProcess();
        }
    }

    public static ExportCandidate CreateCandidate(AutomationJob job,
        Func<string, CandidateCollectionResult>? candidateCollector)
    {
        if (job is null) throw new ArgumentNullException(nameof(job));

        var fallback = new ExportCandidate
        {
            FullPath = job.SourcePath,
            DisplayName = string.IsNullOrWhiteSpace(job.DisplayName) ? Path.GetFileNameWithoutExtension(job.SourcePath) : job.DisplayName,
            OccurrencePath = job.OccurrencePath,
            ScopeRoot = job.ScopeRoot,
            ModelState = job.ModelState
        };

        if (candidateCollector is null)
            return fallback;

        try
        {
            var result = candidateCollector(job.SourcePath);
            if (result is null || result.Candidates.Count == 0)
                return fallback;

            var candidates = result.Candidates;
            var match = candidates.FirstOrDefault(candidate =>
                string.Equals(candidate.FullPath, job.SourcePath, StringComparison.OrdinalIgnoreCase));
            if (!string.IsNullOrWhiteSpace(job.OccurrencePath))
            {
                match = candidates.FirstOrDefault(candidate =>
                    string.Equals(candidate.OccurrencePath, job.OccurrencePath, StringComparison.OrdinalIgnoreCase)) ?? match;
            }
            if (!string.IsNullOrWhiteSpace(job.ModelState))
            {
                match = candidates.FirstOrDefault(candidate =>
                    string.Equals(candidate.FullPath, job.SourcePath, StringComparison.OrdinalIgnoreCase) &&
                    string.Equals(candidate.ModelState, job.ModelState, StringComparison.OrdinalIgnoreCase)) ?? match;
            }
            if (match is null)
                return fallback;

            match.OccurrencePath = job.OccurrencePath;
            match.ScopeRoot = job.ScopeRoot;
            match.ModelState = job.ModelState;
            return match;
        }
        catch
        {
            return fallback;
        }
    }

    private void SetStatus(string status)
    {
        CurrentStatus = status;
        StatusChanged?.Invoke(status);
    }
}

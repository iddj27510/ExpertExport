using System.IO;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using InventorExport.Core;
using InventorExport.Core.Automation;
using InventorExport.Core.Diagnostics;
using InventorExport.Core.Platform;
using InventorExport.Core.Telemetry;
using InventorExport.Engines;
using InventorExport.UI;
using InventorExport.UI.Automation;
using ExpertExport.Common.UI;

namespace InventorExport.AddIn;

internal sealed class LazyExportEngine : IExportEngine
{
    private readonly Lazy<IExportEngine> _inner;

    public LazyExportEngine(Lazy<IExportEngine> inner)
    {
        _inner = inner ?? throw new ArgumentNullException(nameof(inner));
    }

    public Task<ExportResult> ExportAsync(ExportRequest request, CancellationToken cancellationToken)
        => _inner.Value.ExportAsync(request, cancellationToken);
}

internal sealed class AddInRuntime : IDisposable
{
    private readonly dynamic _application;
    private readonly UserSettings _settings;
    private readonly SystemEnvironmentSnapshot _environment;
    private IDocumentCollector? _collector;
    private readonly Lazy<IExportEngine> _exportEngine;
    private readonly IExportEngine _exportEngineProxy;
    private readonly IExportWorkflowService _exportWorkflow;
    private readonly AutomationWorkerService _automationWorker;
    private readonly EntitlementService _entitlements;
    private readonly TelemetryService _telemetry;
    private readonly HttpTelemetryTransport _telemetryTransport;
    private readonly TelemetryDeliveryCoordinator _telemetryDelivery;
    private readonly System.Threading.Timer _telemetryTimer;
    private readonly SemaphoreSlim _telemetryFlushGate = new(1, 1);
    private MainWindow? _window;
    private SupportBundleWindow? _supportWindow;
    private FeedbackWindow? _feedbackWindow;

    public AddInRuntime(dynamic application)
    {
        InventorThreadGuard.Assert();
        CrashReportTracker.Default.RecordAction(CrashReportAction.AppStarted);
        _application = application;
        try
        {
            var systemDetectionTask = SystemDetectionService.InitializeAsync((object)_application);
            _environment = SystemDetectionService.Current;
            AddInDiagnostics.WriteSource(_environment.ToLogLine());
            foreach (var line in _environment.ToItemLogLines()) AddInDiagnostics.WriteSource(line);
            _ = systemDetectionTask.ContinueWith(
                _ =>
                {
                    var current = SystemDetectionService.Current;
                    AddInDiagnostics.WriteSource(current.ToLogLine());
                    foreach (var line in current.ToItemLogLines()) AddInDiagnostics.WriteSource(line);
                },
                TaskScheduler.Default);
            var translatorCapabilities = TranslatorCapabilityService.InitializePending();
            AddInDiagnostics.WriteSource(translatorCapabilities.GetReport());
        }
        catch (Exception ex)
        {
            _environment = SystemEnvironmentSnapshot.Unknown();
            AddInDiagnostics.WriteSource("SystemDetection: FAIL " + ex);
        }
        _settings = new UserSettings();
        AddInDiagnostics.Configure(_settings.EnableLogging, _settings.LogLevel);
        var telemetryStateStore = new TelemetryStateStore();
        var telemetryTransport = new HttpTelemetryTransport(
            new Uri("https://expert-export-telemetry.iddj27510.workers.dev/v1/batches", UriKind.Absolute));
        _telemetryTransport = telemetryTransport;
        _telemetry = new TelemetryService(
            new TelemetryEnvironment(
                typeof(AddInRuntime).Assembly.GetName().Version?.ToString() ?? "Unknown",
                _environment.InventorVersion.Year?.ToString() ?? "Unknown",
                TelemetryEnvironment.CoarsenWindowsVersion(Environment.OSVersion.Version)),
            _settings.TelemetryLevel,
            transport: telemetryTransport,
            stateStore: telemetryStateStore);
        _telemetryDelivery = new TelemetryDeliveryCoordinator(_telemetry);
        _telemetryTimer = new System.Threading.Timer(_ =>
        {
            _ = Task.Run(async () =>
            {
                try
                {
                    if (!await _telemetryFlushGate.WaitAsync(0).ConfigureAwait(false))
                        return;
                    try
                    {
                        await _telemetryDelivery.FlushAsync().ConfigureAwait(false);
                    }
                    finally
                    {
                        _telemetryFlushGate.Release();
                    }
                }
                catch
                {
                }
            });
        }, null, TimeSpan.FromSeconds(30), TimeSpan.FromMinutes(5));
        _telemetry.RecordStartup();
        GlobalExceptionHandler.Install(
            AddInDiagnostics.Write,
            UiExceptionNotifier.Show,
            snapshot => CrashReportLocalStore.SaveText(snapshot),
            _telemetry.RecordCrash);
        _entitlements = new EntitlementService();
        _exportEngine = new Lazy<IExportEngine>(() => new FormatExportEngine(_application));
        _exportEngineProxy = new LazyExportEngine(_exportEngine);
        _exportWorkflow = new ExportWorkflowService(_exportEngineProxy);
        var automationCollector = new InventorDocumentCollector(_application);
        _collector = automationCollector;
        _automationWorker = new AutomationWorkerService(_exportEngineProxy,
            path => automationCollector.CollectDocumentForAutomation(path), _exportWorkflow);
        _automationWorker.AttachToDispatcher(
            System.Windows.Application.Current?.Dispatcher ?? System.Windows.Threading.Dispatcher.CurrentDispatcher);
        _automationWorker.Start();
    }

    public SystemEnvironmentSnapshot SystemEnvironment => _environment;

    public InventorRibbonContext CurrentRibbonContext
    {
        get
        {
            try
            {
                var document = _application.ActiveDocument;
                if (document is null)
                    return InventorRibbonContext.ZeroDoc;
                return Convert.ToString(document.DocumentType) switch
                {
                    "kPartDocumentObject" => InventorRibbonContext.Part,
                    "kAssemblyDocumentObject" => InventorRibbonContext.Assembly,
                    "kDrawingDocumentObject" => InventorRibbonContext.Drawing,
                    "kPresentationDocumentObject" => InventorRibbonContext.Presentation,
                    _ => InventorRibbonContext.Unknown
                };
            }
            catch
            {
                return InventorRibbonContext.Unknown;
            }
        }
    }

    public string QuickExportDescription
    {
        get
        {
            var format = _settings.GetValue("ExportFormat", "DXF");
            var output = _settings.OutputFolder;
            var context = CurrentRibbonContext switch
            {
                InventorRibbonContext.Part => "active part",
                InventorRibbonContext.Assembly => "active assembly",
                InventorRibbonContext.Drawing => "active drawing",
                InventorRibbonContext.Presentation => "active presentation",
                InventorRibbonContext.ZeroDoc => "current Inventor session",
                _ => "current Inventor context"
            };
            return "Export the " + context + " by using the saved Expert Export settings. Format: " + format +
                   ". Output: " + (string.IsNullOrWhiteSpace(output) ? "(not configured)" : output) + ".";
        }
    }

    public void ShowMainWindow()
    {
        InventorThreadGuard.Assert();
        if (_window is { IsVisible: true })
        {
            _window.Activate();
            return;
        }

        _automationWorker.AttachToDispatcher(
            System.Windows.Application.Current?.Dispatcher ?? System.Windows.Threading.Dispatcher.CurrentDispatcher);
        _collector ??= new InventorDocumentCollector(_application);
        _window = new MainWindow(
            _settings,
            _collector,
            _exportEngineProxy,
            automationWorker: _automationWorker,
            entitlements: _entitlements,
            telemetry: _telemetry,
            exportWorkflow: _exportWorkflow);
        var handle = (IntPtr)_application.MainFrameHWND;
        if (handle != IntPtr.Zero)
            new System.Windows.Interop.WindowInteropHelper(_window).Owner = handle;
        _window.Closed += (_, _) => _window = null;
        _window.Show();
        if (!TranslatorCapabilityService.Current.IsCaptured)
        {
            _ = System.Windows.Threading.Dispatcher.CurrentDispatcher.BeginInvoke(new Action(() =>
            {
                try
                {
                    var captured = TranslatorCapabilityService.Initialize((object)_application);
                    AddInDiagnostics.WriteSource(captured.GetReport());
                }
                catch (Exception ex)
                {
                    AddInDiagnostics.WriteSource("TranslatorCapabilities: FAIL " + ex);
                }
            }), System.Windows.Threading.DispatcherPriority.Background);
        }
    }

    public void QuickExport()
    {
        InventorThreadGuard.Assert();
        try
        {
            var document = _application.ActiveDocument;
            var source = document == null ? string.Empty : Convert.ToString(document.FullFileName);
            if (string.IsNullOrWhiteSpace(source))
            {
                AddInDiagnostics.WriteSource("QuickExport: no clear active document; opening main window.");
                ShowMainWindow();
                return;
            }

            AutomationJobRequest request;
            try
            {
                request = QuickExportRequestFactory.Create(_settings, source);
            }
            catch (Exception ex) when (ex is ArgumentException or IOException or UnauthorizedAccessException)
            {
                AddInDiagnostics.WriteSource("QuickExport: source/settings need review; opening main window. " + ex.Message);
                ShowMainWindow();
                return;
            }

            if (_collector is not InventorDocumentCollector inventorCollector)
            {
                AddInDiagnostics.WriteSource("QuickExport: collector unavailable; opening main window.");
                ShowMainWindow();
                return;
            }

            CandidateCollectionResult collected;
            try
            {
                collected = inventorCollector.CollectDocumentForAutomation(source);
            }
            catch (Exception ex)
            {
                AddInDiagnostics.WriteSource("QuickExport: smart collect failed; opening main window. " + ex);
                ShowMainWindow();
                return;
            }
            if (collected.Candidates.Count == 0)
            {
                AddInDiagnostics.WriteSource("QuickExport: no candidates; opening main window.");
                ShowMainWindow();
                return;
            }
            if (collected.Candidates.Count > RuntimeDefaults.AutomationMaxSubmissionJobs)
            {
                AddInDiagnostics.WriteSource($"QuickExport: submission limited to {RuntimeDefaults.AutomationMaxSubmissionJobs} jobs; found {collected.Candidates.Count}.");
                ShowMainWindow();
                return;
            }

            _automationWorker.AttachToDispatcher(
                System.Windows.Application.Current?.Dispatcher ?? System.Windows.Threading.Dispatcher.CurrentDispatcher);
            var store = new AutomationJobStore();
            var groupId = "quick-" + Guid.NewGuid().ToString("N");
            var jobIds = new List<string>();
            foreach (var candidate in collected.Candidates)
            {
                var candidateRequest = new AutomationJobRequest
                {
                    IdempotencyKey = groupId + ":" + jobIds.Count,
                    SourcePath = candidate.FullPath,
                    DisplayName = candidate.DisplayName,
                    OccurrencePath = candidate.OccurrencePath,
                    ScopeRoot = candidate.ScopeRoot,
                    OutputFolder = request.OutputFolder,
                    OutputLayout = request.OutputLayout,
                    FileNameTemplate = request.FileNameTemplate,
                    Format = request.Format,
                    TargetLengthUnit = request.TargetLengthUnit,
                    CollisionMode = request.CollisionMode,
                    DxfVersion = request.DxfVersion,
                    KeepFlatPattern = request.KeepFlatPattern,
                    OuterProfileLayer = request.OuterProfileLayer,
                    InteriorProfilesLayer = request.InteriorProfilesLayer,
                    ModelState = candidate.ModelState,
                    AutomationProfileId = request.AutomationProfileId,
                    DeliveryMode = request.DeliveryMode,
                    DeliveryGroupId = groupId
                };
                jobIds.Add(store.Submit(candidateRequest));
            }
            var window = new QuickExportStatusWindow(store, jobIds);
            var handle = (IntPtr)_application.MainFrameHWND;
            if (handle != IntPtr.Zero)
                new System.Windows.Interop.WindowInteropHelper(window).Owner = handle;
            window.Show();
        }
        catch (Exception ex)
        {
            AddInDiagnostics.WriteSource("QuickExport: FAIL " + ex);
        }
    }

    public void ShowHelp()
    {
        InventorThreadGuard.Assert();
        try
        {
            Process.Start(new ProcessStartInfo(ProductInfo.ProductUrl)
            {
                UseShellExecute = true
            });
        }
        catch (Exception ex)
        {
            AddInDiagnostics.WriteSource("Help: FAIL " + ex);
            System.Windows.MessageBox.Show(
                "Help could not be opened." + Environment.NewLine + ProductInfo.ProductUrl,
                ProductInfo.DisplayName,
                System.Windows.MessageBoxButton.OK,
                System.Windows.MessageBoxImage.Warning);
        }
    }

    public void ShowSupport()
    {
        InventorThreadGuard.Assert();
        try
        {
            if (_supportWindow is { IsVisible: true })
            {
                _supportWindow.Activate();
                return;
            }

            _settings.Reload();
            _supportWindow = new SupportBundleWindow(null!, ZipCompressionModeExtensions.ParseValue(_settings.ZipCompression));
            var handle = (IntPtr)_application.MainFrameHWND;
            if (handle != IntPtr.Zero)
                new System.Windows.Interop.WindowInteropHelper(_supportWindow).Owner = handle;
            _supportWindow.Closed += (_, _) => _supportWindow = null;
            _supportWindow.Show();
        }
        catch (Exception ex)
        {
            AddInDiagnostics.WriteSource("Support: FAIL " + ex);
            System.Windows.MessageBox.Show(
                "Support window could not be opened." + Environment.NewLine + ex.Message,
                ProductInfo.DisplayName,
                System.Windows.MessageBoxButton.OK,
                System.Windows.MessageBoxImage.Error);
        }
    }

    public void ShowFeedback()
    {
        InventorThreadGuard.Assert();
        try
        {
            if (_feedbackWindow is { IsVisible: true })
            {
                _feedbackWindow.Activate();
                return;
            }

            _settings.Reload();
            _feedbackWindow = new FeedbackWindow(null!, ZipCompressionModeExtensions.ParseValue(_settings.ZipCompression));
            var handle = (IntPtr)_application.MainFrameHWND;
            if (handle != IntPtr.Zero)
                new System.Windows.Interop.WindowInteropHelper(_feedbackWindow).Owner = handle;
            _feedbackWindow.Closed += (_, _) => _feedbackWindow = null;
            _feedbackWindow.Show();
        }
        catch (Exception ex)
        {
            AddInDiagnostics.WriteSource("Feedback: FAIL " + ex);
            System.Windows.MessageBox.Show(
                "Feedback window could not be opened." + Environment.NewLine + ex.Message,
                ProductInfo.DisplayName,
                System.Windows.MessageBoxButton.OK,
                System.Windows.MessageBoxImage.Error);
        }
    }

    public void Dispose()
    {
        _telemetryTimer?.Dispose();
        try
        {
            if (_telemetryFlushGate.Wait(TimeSpan.FromSeconds(3)))
            {
                try
                {
                    using var cancellation = new CancellationTokenSource(TimeSpan.FromSeconds(3));
                    _telemetryDelivery.FlushAsync(manual: true, cancellation.Token).GetAwaiter().GetResult();
                }
                catch
                {
                }
                finally
                {
                    _telemetryFlushGate.Release();
                }
            }
        }
        catch
        {
        }
        _telemetryDelivery?.Dispose();
        _telemetryTransport?.Dispose();
        _telemetryFlushGate?.Dispose();
        _window?.Close();
        _supportWindow?.Close();
        _feedbackWindow?.Close();
        _automationWorker.Dispose();
    }
}
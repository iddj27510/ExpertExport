using System;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Runtime.ExceptionServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Threading;
using InventorExport.Core;
using InventorExport.Engines;
using InventorExport.UI;
using InventorExport.UI.Automation;
using Xunit;

namespace InventorExport.UI.Tests;

[Collection("MainViewModel boundary")]
[Trait("Category", "V1")]
public sealed class MainViewModelBoundaryTests
{
    [Fact]
    public void FreeEditionRejectsQueueAndZipAutomationBoundaries()
    {
        RunSta(() =>
        {
            using var fixture = new ViewModelFixture(pro: false);
            var viewModel = fixture.CreateViewModel();
            var item = fixture.CreateQueueItem("free.ipt");

            Assert.False(viewModel.CanUseProAutomation);
            var enqueueError = Assert.Throws<InvalidOperationException>(() =>
            {
                viewModel.EnqueueAutomationJob(item);
            });
            var packageError = Assert.Throws<InvalidOperationException>(() =>
            {
                viewModel.PackageAutomationOutputs(fixture.OutputFolder, "free-package");
            });

            Assert.Equal("A valid Pro licence is required.", enqueueError.Message);
            Assert.Equal("A valid Pro licence is required.", packageError.Message);
            Assert.Empty(viewModel.QueueItems);
            Assert.Empty(Directory.GetFiles(fixture.OutputFolder, "*.zip", SearchOption.AllDirectories));
        });
    }

    [Fact]
    public void ProEditionQueuesJobsAndPackagesOnlyCompletedOutputs()
    {
        RunSta(() =>
        {
            using var fixture = new ViewModelFixture(pro: true);
            var viewModel = fixture.CreateViewModel();
            var completedItem = fixture.CreateQueueItem("completed.ipt");
            var pendingItem = fixture.CreateQueueItem("pending.ipt");

            Assert.True(viewModel.CanUseProAutomation);
            Assert.True(viewModel.EnqueueAutomationJob(completedItem));
            Assert.True(viewModel.EnqueueAutomationJob(pendingItem));
            Assert.Equal(2, viewModel.QueueItems.Count);

            var completedId = Assert.Single(viewModel.QueueItems, item => item.SourcePath == completedItem.SourcePath).Id;
            var completedOutput = Path.Combine(fixture.OutputFolder, "Nested", "completed.dxf");
            Directory.CreateDirectory(Path.GetDirectoryName(completedOutput)!);
            File.WriteAllText(completedOutput, "completed-output");
            var queueStore = new ExportQueueStore(fixture.QueuePath);
            queueStore.MarkSucceeded(completedId, completedOutput);
            Assert.Equal("Succeeded", Assert.Single(queueStore.GetItems(), item => item.Id == completedId).Status);

            var packagePath = viewModel.PackageAutomationOutputs(fixture.OutputFolder, "pro-package");

            Assert.True(File.Exists(packagePath));
            using (var archive = ZipFile.OpenRead(packagePath))
            {
                Assert.Equal(new[] { "Nested/completed.dxf" }, archive.Entries.Select(entry => entry.FullName).ToArray());
                using var reader = new StreamReader(archive.GetEntry("Nested/completed.dxf")!.Open());
                Assert.Equal("completed-output", reader.ReadToEnd());
            }
            Assert.True(File.Exists(completedOutput));
        });
    }

    [Fact]
    public void ExternalQueueSubmissionRefreshesSummaryWhilePaused()
    {
        RunSta(() =>
        {
            using var fixture = new ViewModelFixture(pro: true);
            fixture.Settings.SetValue("User", "QueuePaused", true);
            fixture.Settings.Save();
            using var worker = new AutomationWorkerService(new FakeExportEngine());
            worker.AttachToDispatcher(Dispatcher.CurrentDispatcher);
            worker.SetPaused(true);
            worker.Start();
            var viewModel = fixture.CreateViewModel(worker);
            Assert.True(viewModel.IsQueuePaused);
            Pump(TimeSpan.FromMilliseconds(500));

            Assert.Empty(viewModel.QueueItems);
            var externalStore = new ExportQueueStore(fixture.QueuePath);
            var item = fixture.CreateQueueItem("external.ipt");
            Assert.True(externalStore.Enqueue(item));

            PumpUntil(() => viewModel.QueueItems.Count == 1, TimeSpan.FromSeconds(5));
            var queued = Assert.Single(viewModel.QueueItems);
            Assert.Equal(item.SourcePath, queued.SourcePath);
            Assert.Equal("Pending", queued.Status);
            Assert.Contains("Pending 1", viewModel.QueueSummary);
        });
    }

    private static void Pump(TimeSpan duration)
    {
        var frame = new DispatcherFrame();
        var timer = new DispatcherTimer(DispatcherPriority.ApplicationIdle) { Interval = duration };
        timer.Tick += (_, _) =>
        {
            timer.Stop();
            frame.Continue = false;
        };
        timer.Start();
        Dispatcher.PushFrame(frame);
    }

    private static void PumpUntil(Func<bool> condition, TimeSpan timeout)
    {
        var stopwatch = Stopwatch.StartNew();
        while (!condition() && stopwatch.Elapsed < timeout)
            Pump(TimeSpan.FromMilliseconds(50));
        Assert.True(condition(), "The queue view did not refresh before the timeout.");
    }

    private static void RunSta(Action action)
    {
        Exception? failure = null;
        var thread = new Thread(() =>
        {
            try { action(); }
            catch (Exception ex) { failure = ex; }
        });
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        thread.Join();
        if (failure is not null) ExceptionDispatchInfo.Capture(failure).Throw();
    }

    private sealed class ViewModelFixture : IDisposable
    {
        private const string MachineHash = "EXPERTEXPORT-VIEWMODEL-BOUNDARY-TEST";
        private readonly string? _previousQueuePath;
        private MainViewModel? _viewModel;
        private ECDsa? _verificationKey;

        public ViewModelFixture(bool pro)
        {
            Root = Path.Combine(Path.GetTempPath(), "ExpertExport-ViewModelBoundary-" + Guid.NewGuid().ToString("N"));
            OutputFolder = Path.Combine(Root, "output");
            Directory.CreateDirectory(OutputFolder);
            SettingsPath = Path.Combine(Root, "settings.json");
            QueuePath = Path.Combine(Root, "queue.json");
            _previousQueuePath = Environment.GetEnvironmentVariable("EXPERTEXPORT_QUEUE_PATH");
            Environment.SetEnvironmentVariable("EXPERTEXPORT_QUEUE_PATH", QueuePath);

            var settings = new UserSettings(SettingsPath);
            settings.SetValue("User", "OnboardingCompleted", true);
            settings.SetValue("User", "LocalInsightsNoticeAcknowledged", true);
            settings.SetValue("User", "AutoCollect", false);
            settings.SetValue("User", "SessionHistoryEnabled", false);
            settings.Save();
            Settings = settings;
            Entitlements = CreateEntitlements(Root, pro);
        }

        public string Root { get; }
        public string OutputFolder { get; }
        public string SettingsPath { get; }
        public string QueuePath { get; }
        public UserSettings Settings { get; }
        public EntitlementService Entitlements { get; }

        public MainViewModel CreateViewModel(AutomationWorkerService? worker = null)
        {
            _viewModel = new MainViewModel(
                Settings,
                new FakeCollector(),
                new FakeExportEngine(),
                entitlements: Entitlements,
                automationWorker: worker)
            {
                OutputFolder = OutputFolder
            };
            return _viewModel;
        }

        public ExportQueueItem CreateQueueItem(string sourcePath) => new()
        {
            SourcePath = Path.Combine(Root, sourcePath),
            DisplayName = Path.GetFileNameWithoutExtension(sourcePath),
            OutputFolder = OutputFolder,
            Format = "DXF"
        };

        private EntitlementService CreateEntitlements(string root, bool pro)
        {
            var service = new EntitlementService(new EntitlementServiceOptions
            {
                EnablePersistence = false,
                MachineHash = MachineHash,
                LicenseFilePath = Path.Combine(root, "license.key"),
                StateFilePath = Path.Combine(root, "license-state.json")
            });
            if (!pro) return service;

            using var signer = ECDsa.Create(ECCurve.NamedCurves.nistP256);
            _verificationKey = ECDsa.Create();
            _verificationKey.ImportParameters(signer.ExportParameters(false));
            var options = new EntitlementServiceOptions
            {
                EnablePersistence = false,
                MachineHash = MachineHash,
                LicenseFilePath = Path.Combine(root, "license.key"),
                StateFilePath = Path.Combine(root, "license-state.json"),
                VerificationKey = _verificationKey
            };
            var proService = new EntitlementService(options);
            var payload = new
            {
                schemaVersion = 1,
                licenseId = "LIC-VIEWMODEL-" + Guid.NewGuid().ToString("N"),
                edition = "PAID",
                issuedAtUtc = DateTimeOffset.UtcNow,
                updatesUntilUtc = (DateTimeOffset?)null,
                features = new[] { nameof(Feature.ProAutomation) },
                machineHash = MachineHash,
                nonce = Guid.NewGuid().ToString("N")
            };
            var bytes = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(payload));
            var signature = signer.SignData(bytes, HashAlgorithmName.SHA256);
            var key = "EE1." + LicenseKeyParser.EncodeBase64Url(bytes) + "." + LicenseKeyParser.EncodeBase64Url(signature);
            var activation = proService.Activate(key);
            Assert.True(activation.IsValid, activation.Message);
            Assert.True(proService.IsAvailable(Feature.ProAutomation));
            return proService;
        }

        public void Dispose()
        {
            _viewModel?.Shutdown();
            _verificationKey?.Dispose();
            Environment.SetEnvironmentVariable("EXPERTEXPORT_QUEUE_PATH", _previousQueuePath);
            try { Directory.Delete(Root, true); }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }
    }

    private sealed class FakeCollector : IDocumentCollector
    {
        public CandidateCollectionResult Collect(CandidateCollectionOptions options) => Empty();
        public CandidateCollectionResult CollectSmart(CandidateCollectionOptions options, System.Collections.Generic.IEnumerable<string>? recentFolders = null) => Empty();
        public CandidateCollectionResult CollectDocumentByPath(string fullPath, CandidateCollectionOptions options) => Empty();
        private static CandidateCollectionResult Empty() => new(Array.Empty<ExportCandidate>(), Array.Empty<CandidateCollectionIssue>(), 0);
    }

    private sealed class FakeExportEngine : IExportEngine
    {
        public Task<ExportResult> ExportAsync(ExportRequest request, CancellationToken cancellationToken) =>
            Task.FromResult(ExportResult.Ok(request.OutputPath));
    }
}

[CollectionDefinition("MainViewModel boundary", DisableParallelization = true)]
public sealed class MainViewModelBoundaryCollection
{
}

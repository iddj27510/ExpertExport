using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.ExceptionServices;
using System.Threading;
using System.Threading.Tasks;
using InventorExport.Core;
using InventorExport.Engines;
using InventorExport.UI;
using Xunit;

namespace InventorExport.UI.Tests;

[Collection("MainViewModel boundary")]
[Trait("Category", "V1")]
public sealed class MainViewModelExportPreviewTests
{
    [Fact]
    public void CancelledPreviewDoesNotCallExportEngineOrWriteFiles()
    {
        RunSta(() =>
        {
            using var fixture = new Fixture();
            ExportPlanPreview? captured = null;
            var viewModel = fixture.CreateViewModel(preview =>
            {
                captured = preview;
                return ExportPlanPreviewDecision.Cancel;
            });
            viewModel.Candidates.Add(new PreFlightCandidate(fixture.Candidate()));

            viewModel.ExportDxfCommand.ExecuteAsync(null).GetAwaiter().GetResult();

            Assert.NotNull(captured);
            Assert.Equal(0, fixture.Engine.CallCount);
            Assert.False(File.Exists(captured!.Items.Single().OutputPath));
            Assert.Contains("cancelled before export", viewModel.StatusText, StringComparison.OrdinalIgnoreCase);
            Assert.Equal("Info", viewModel.StatusTone);
        });
    }

    [Fact]
    public void ConfirmedPreviewUsesTheExactPlannedOutputPath()
    {
        RunSta(() =>
        {
            using var fixture = new Fixture();
            ExportPlanPreview? captured = null;
            var viewModel = fixture.CreateViewModel(preview =>
            {
                captured = preview;
                return ExportPlanPreviewDecision.Continue;
            });
            viewModel.Candidates.Add(new PreFlightCandidate(fixture.Candidate()));

            viewModel.ExportDxfCommand.ExecuteAsync(null).GetAwaiter().GetResult();

            Assert.NotNull(captured);
            Assert.Equal(1, fixture.Engine.CallCount);
            Assert.Equal(captured!.Items.Single().OutputPath, fixture.Engine.LastRequest!.OutputPath);
            Assert.Equal("Success", viewModel.StatusTone);
        });
    }

    [Fact]
    public void EditDecisionOpensScopeEditorWithoutCallingExportEngine()
    {
        RunSta(() =>
        {
            using var fixture = new Fixture();
            var editCalls = 0;
            var viewModel = fixture.CreateViewModel(_ => ExportPlanPreviewDecision.Edit, () => editCalls++);
            viewModel.Candidates.Add(new PreFlightCandidate(fixture.Candidate()));

            viewModel.ExportDxfCommand.ExecuteAsync(null).GetAwaiter().GetResult();

            Assert.Equal(1, editCalls);
            Assert.Equal(0, fixture.Engine.CallCount);
            Assert.Contains("Edit the scope", viewModel.StatusText, StringComparison.OrdinalIgnoreCase);
            Assert.Equal("Info", viewModel.StatusTone);
        });
    }

    [Fact]
    public void ExportEngineUnavailableProducesErrorWithoutPreview()
    {
        RunSta(() =>
        {
            using var fixture = new Fixture();
            var previewCalls = 0;
            var viewModel = fixture.CreateViewModel(_ =>
            {
                previewCalls++;
                return ExportPlanPreviewDecision.Continue;
            }, includeEngine: false);
            viewModel.Candidates.Add(new PreFlightCandidate(fixture.Candidate()));

            viewModel.ExportDxfCommand.ExecuteAsync(null).GetAwaiter().GetResult();

            Assert.Equal(0, previewCalls);
            Assert.Equal(0, fixture.Engine.CallCount);
            Assert.Equal("Error", viewModel.StatusTone);
            Assert.Contains("engine is not loaded", viewModel.StatusText, StringComparison.OrdinalIgnoreCase);
        });
    }

    [Fact]
    public void NoCandidatesProducesWarningWithoutPreviewOrExport()
    {
        RunSta(() =>
        {
            using var fixture = new Fixture();
            var previewCalls = 0;
            var viewModel = fixture.CreateViewModel(_ =>
            {
                previewCalls++;
                return ExportPlanPreviewDecision.Continue;
            });

            viewModel.ExportDxfCommand.ExecuteAsync(null).GetAwaiter().GetResult();

            Assert.Equal(0, previewCalls);
            Assert.Equal(0, fixture.Engine.CallCount);
            Assert.Equal("Warning", viewModel.StatusTone);
            Assert.Contains("select at least one candidate", viewModel.StatusText, StringComparison.OrdinalIgnoreCase);
        });
    }

    [Fact]
    public void MissingOutputFolderProducesWarningWithoutPreviewOrExport()
    {
        RunSta(() =>
        {
            using var fixture = new Fixture();
            var previewCalls = 0;
            var viewModel = fixture.CreateViewModel(_ =>
            {
                previewCalls++;
                return ExportPlanPreviewDecision.Continue;
            });
            viewModel.OutputFolder = string.Empty;
            viewModel.Candidates.Add(new PreFlightCandidate(fixture.Candidate()));

            viewModel.ExportDxfCommand.ExecuteAsync(null).GetAwaiter().GetResult();

            Assert.Equal(0, previewCalls);
            Assert.Equal(0, fixture.Engine.CallCount);
            Assert.Equal("Warning", viewModel.StatusTone);
            Assert.Contains("choose an output folder", viewModel.StatusText, StringComparison.OrdinalIgnoreCase);
        });
    }

    [Fact]
    public void UnsupportedFormatProducesWarningWithoutPreviewOrExport()
    {
        RunSta(() =>
        {
            using var fixture = new Fixture();
            var previewCalls = 0;
            var viewModel = fixture.CreateViewModel(_ =>
            {
                previewCalls++;
                return ExportPlanPreviewDecision.Continue;
            });
            var candidate = fixture.Candidate();
            candidate.FullPath = Path.Combine(fixture.Root, "unsupported.txt");
            viewModel.Candidates.Add(new PreFlightCandidate(candidate));

            viewModel.ExportDxfCommand.ExecuteAsync(null).GetAwaiter().GetResult();

            Assert.Equal(0, previewCalls);
            Assert.Equal(0, fixture.Engine.CallCount);
            Assert.Equal("Warning", viewModel.StatusTone);
            Assert.Contains("not supported", viewModel.StatusText, StringComparison.OrdinalIgnoreCase);
        });
    }

    [Fact]
    public void InvalidOutputPathProducesPreviewErrorWithoutConfirmationOrExport()
    {
        RunSta(() =>
        {
            using var fixture = new Fixture();
            var previewCalls = 0;
            var viewModel = fixture.CreateViewModel(_ =>
            {
                previewCalls++;
                return ExportPlanPreviewDecision.Continue;
            });
            viewModel.OutputFolder = "C:\bad\0folder";
            viewModel.Candidates.Add(new PreFlightCandidate(fixture.Candidate()));

            viewModel.ExportDxfCommand.ExecuteAsync(null).GetAwaiter().GetResult();

            Assert.Equal(0, previewCalls);
            Assert.Equal(0, fixture.Engine.CallCount);
            Assert.Equal("Error", viewModel.StatusTone);
            Assert.Contains("preview contains errors", viewModel.StatusText, StringComparison.OrdinalIgnoreCase);
        });
    }

    [Fact]
    public void FailedExportProducesErrorStatus()
    {
        RunSta(() =>
        {
            using var fixture = new Fixture();
            fixture.Engine.Result = ExportResult.Fail("E_TEST", "Synthetic export failure.");
            var viewModel = fixture.CreateViewModel(_ => ExportPlanPreviewDecision.Continue);
            viewModel.Candidates.Add(new PreFlightCandidate(fixture.Candidate()));

            viewModel.ExportDxfCommand.ExecuteAsync(null).GetAwaiter().GetResult();

            Assert.Equal(1, fixture.Engine.CallCount);
            Assert.Equal("Error", viewModel.StatusTone);
            Assert.Contains("complete", viewModel.StatusText, StringComparison.OrdinalIgnoreCase);
        });
    }

    [Fact]
    public void RetryWithoutFailedCandidatesProducesWarning()
    {
        RunSta(() =>
        {
            using var fixture = new Fixture();
            var viewModel = fixture.CreateViewModel(_ => ExportPlanPreviewDecision.Continue);

            viewModel.RetryFailedCommand.ExecuteAsync(null).GetAwaiter().GetResult();

            Assert.Equal(0, fixture.Engine.CallCount);
            Assert.Equal("Warning", viewModel.StatusTone);
            Assert.Contains("no failed candidates", viewModel.StatusText, StringComparison.OrdinalIgnoreCase);
        });
    }

    [Fact]
    public void SkipFailedMarksOnlyFailedCandidatesAsSkippedWithoutExporting()
    {
        RunSta(() =>
        {
            using var fixture = new Fixture();
            var viewModel = fixture.CreateViewModel(_ => ExportPlanPreviewDecision.Continue);
            var failed = new PreFlightCandidate(fixture.Candidate()) { ExportStatus = "Failed", ExportMessage = "Synthetic failure." };
            var successful = new PreFlightCandidate(fixture.Candidate()) { ExportStatus = "Success" };
            viewModel.Candidates.Add(failed);
            viewModel.Candidates.Add(successful);

            viewModel.SkipFailedCommand.Execute(null);

            Assert.Equal("Skipped", failed.ExportStatus);
            Assert.Equal("Skipped by user.", failed.ExportMessage);
            Assert.Equal("Skipped", failed.VerifyStatus);
            Assert.False(failed.IsSelected);
            Assert.Equal("Success", successful.ExportStatus);
            Assert.Equal(0, fixture.Engine.CallCount);
            Assert.Equal("Warning", viewModel.StatusTone);
            Assert.Contains("skipped by user", viewModel.StatusText, StringComparison.OrdinalIgnoreCase);
            Assert.Contains("1 skipped", viewModel.ExportSummary, StringComparison.OrdinalIgnoreCase);
        });
    }

    [Fact]
    public void SkipWithoutFailedCandidatesProducesWarning()
    {
        RunSta(() =>
        {
            using var fixture = new Fixture();
            var viewModel = fixture.CreateViewModel(_ => ExportPlanPreviewDecision.Continue);

            viewModel.SkipFailedCommand.Execute(null);

            Assert.Equal(0, fixture.Engine.CallCount);
            Assert.Equal("Warning", viewModel.StatusTone);
            Assert.Contains("no failed candidates", viewModel.StatusText, StringComparison.OrdinalIgnoreCase);
        });
    }

    [Fact]
    public void OpenOutputFolderUsesConfiguredOutputPath()
    {
        RunSta(() =>
        {
            using var fixture = new Fixture();
            string? opened = null;
            var viewModel = fixture.CreateViewModel(_ => ExportPlanPreviewDecision.Continue, openOutputFolder: path => opened = path);

            viewModel.OpenOutputFolderCommand.Execute(null);

            Assert.Equal(fixture.OutputFolder, opened);
            Assert.Equal("Success", viewModel.StatusTone);
            Assert.Contains("Output folder opened", viewModel.StatusText, StringComparison.OrdinalIgnoreCase);
        });
    }

    [Fact]
    public void OpenOutputFolderWithoutPathProducesWarning()
    {
        RunSta(() =>
        {
            using var fixture = new Fixture();
            var calls = 0;
            var viewModel = fixture.CreateViewModel(_ => ExportPlanPreviewDecision.Continue, openOutputFolder: _ => calls++);
            viewModel.OutputFolder = string.Empty;

            viewModel.OpenOutputFolderCommand.Execute(null);

            Assert.Equal(0, calls);
            Assert.Equal("Warning", viewModel.StatusTone);
            Assert.Contains("output folder first", viewModel.StatusText, StringComparison.OrdinalIgnoreCase);
        });
    }

    [Fact]
    public void VerifyWithoutSuccessfulCandidatesProducesWarning()
    {
        RunSta(() =>
        {
            using var fixture = new Fixture();
            var viewModel = fixture.CreateViewModel(_ => ExportPlanPreviewDecision.Continue);

            viewModel.VerifyDxfCommand.ExecuteAsync(null).GetAwaiter().GetResult();

            Assert.Equal("Warning", viewModel.StatusTone);
            Assert.Contains("select at least one successfully exported candidate", viewModel.StatusText, StringComparison.OrdinalIgnoreCase);
        });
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

    private sealed class Fixture : IDisposable
    {
        private readonly string? _previousQueuePath;
        private MainViewModel? _viewModel;

        public Fixture()
        {
            Root = Path.Combine(Path.GetTempPath(), "ExpertExport-ExportPreview-" + Guid.NewGuid().ToString("N"));
            OutputFolder = Path.Combine(Root, "output");
            Directory.CreateDirectory(OutputFolder);
            File.WriteAllText(Path.Combine(Root, "sheet.ipt"), "source");
            SettingsPath = Path.Combine(Root, "settings.json");
            _previousQueuePath = Environment.GetEnvironmentVariable("EXPERTEXPORT_QUEUE_PATH");
            Environment.SetEnvironmentVariable("EXPERTEXPORT_QUEUE_PATH", Path.Combine(Root, "queue.json"));
            var settings = new UserSettings(SettingsPath);
            settings.SetValue("User", "OnboardingCompleted", true);
            settings.SetValue("User", "LocalInsightsNoticeAcknowledged", true);
            settings.SetValue("User", "AutoCollect", false);
            settings.SetValue("User", "SessionHistoryEnabled", false);
            settings.Save();
            Settings = settings;
            Engine = new RecordingExportEngine();
        }

        public string Root { get; }
        public string OutputFolder { get; }
        public string SettingsPath { get; }
        public UserSettings Settings { get; }
        public RecordingExportEngine Engine { get; }

        public MainViewModel CreateViewModel(Func<ExportPlanPreview, ExportPlanPreviewDecision> confirm, Action? editScope = null, bool includeEngine = true, Action<string>? openOutputFolder = null)
        {
            _viewModel = new MainViewModel(Settings, new EmptyCollector(), includeEngine ? Engine : null,
                confirmExportPlan: confirm, editExportScope: editScope, openOutputFolder: openOutputFolder)
            {
                OutputFolder = OutputFolder,
                SelectedExportFormat = "DXF",
                SelectedCollisionMode = "Version",
                FileNameTemplate = "{doc:Name}"
            };
            return _viewModel;
        }

        public ExportCandidate Candidate() => new()
        {
            FullPath = Path.Combine(Root, "sheet.ipt"),
            DisplayName = "sheet",
            Kind = InventorDocumentKind.Part,
            IsSheetMetal = true,
            Status = ExportCandidateStatus.Ok,
            Qty = 1
        };

        public void Dispose()
        {
            _viewModel?.Shutdown();
            Environment.SetEnvironmentVariable("EXPERTEXPORT_QUEUE_PATH", _previousQueuePath);
            try { Directory.Delete(Root, true); }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }
    }

    private sealed class EmptyCollector : IDocumentCollector
    {
        public CandidateCollectionResult Collect(CandidateCollectionOptions options) => Empty();
        public CandidateCollectionResult CollectSmart(CandidateCollectionOptions options, IEnumerable<string>? recentFolders = null) => Empty();
        public CandidateCollectionResult CollectDocumentByPath(string fullPath, CandidateCollectionOptions options) => Empty();
        private static CandidateCollectionResult Empty() => new(Array.Empty<ExportCandidate>(), Array.Empty<CandidateCollectionIssue>(), 0);
    }

    private sealed class RecordingExportEngine : IExportEngine
    {
        private int _callCount;
        public int CallCount => Volatile.Read(ref _callCount);
        public ExportRequest? LastRequest { get; private set; }
        public ExportResult? Result { get; set; }
        public Task<ExportResult> ExportAsync(ExportRequest request, CancellationToken cancellationToken)
        {
            Interlocked.Increment(ref _callCount);
            LastRequest = request;
            return Task.FromResult(Result ?? ExportResult.Ok(request.OutputPath));
        }
    }
}
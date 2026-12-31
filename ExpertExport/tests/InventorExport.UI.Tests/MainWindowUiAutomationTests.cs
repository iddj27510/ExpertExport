using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.ExceptionServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Threading;
using InventorExport.Core;
using InventorExport.Core.Telemetry;
using InventorExport.Engines;
using InventorExport.UI;
using Xunit;

namespace InventorExport.UI.Tests;

[Trait("Category", "UIAutomation")]
public sealed class MainWindowUiAutomationTests
{
    [Fact]
    public void MainWindowExposesKeyControlsWithoutInventor()
    {
        RunSta(() =>
        {
            using var fixture = new MainWindowFixture();

            Assert.NotNull(fixture.Find("ExpertExport_OutputFolder"));
            Assert.NotNull(fixture.Find("ExpertExport_ExportFormat"));
            Assert.NotNull(fixture.Find("ExpertExport_RefreshBtn"));
            Assert.NotNull(fixture.Find("ExpertExport_ExportDxfBtn"));
            Assert.NotNull(fixture.Find("ExpertExport_ExportProgress"));
        });
    }

    [Fact]
    public void CandidateGridAlwaysAutoSizesRowsAndColumns()
    {
        RunSta(() =>
        {
            using var fixture = new MainWindowFixture();
            var grid = (DataGrid)fixture.Window.FindName("CandidateGrid");
            Assert.False(grid.CanUserResizeColumns);
            Assert.False(grid.CanUserResizeRows);
            Assert.True(double.IsNaN(grid.RowHeight));
            Assert.All(grid.Columns, column => Assert.True(column.MinWidth > 0));
        });
    }

    [Fact]
    public void QueueGridAlwaysAutoSizesRowsAndColumns()
    {
        RunSta(() =>
        {
            var window = new QueueWindow();
            var grid = (DataGrid)window.FindName("QueueGrid");

            Assert.False(grid.CanUserResizeColumns);
            Assert.False(grid.CanUserResizeRows);
            Assert.True(double.IsNaN(grid.RowHeight));
            Assert.All(grid.Columns, column => Assert.True(column.MinWidth > 0));
        });
    }

    [Fact]
    public void MainWindowDoesNotExposeResizeTestControl()
    {
        RunSta(() =>
        {
            using var fixture = new MainWindowFixture();
            var element = fixture.Root.FindFirst(
                TreeScope.Descendants,
                new PropertyCondition(AutomationElement.AutomationIdProperty, "ExpertExport_TestResizeNameColumn"));

            Assert.Null(element);
        });
    }

    [Fact]
    public void OutputFolderCanBeChangedThroughUiAutomation()
    {
        RunSta(() =>
        {
            using var fixture = new MainWindowFixture();
            var output = Path.Combine(fixture.TempRoot, "ua-output");
            var textBox = fixture.Find("ExpertExport_OutputFolder");
            var valuePattern = textBox.GetCurrentPattern(ValuePattern.Pattern) as ValuePattern;

            Assert.NotNull(valuePattern);
            textBox.SetFocus();
            valuePattern.SetValue(string.Empty);
            fixture.Pump(TimeSpan.FromMilliseconds(50));
            valuePattern.SetValue(output);

            var deadline = DateTime.UtcNow.AddSeconds(2);
            while (!string.Equals(fixture.ViewModel.OutputFolder, output, StringComparison.OrdinalIgnoreCase) &&
                   DateTime.UtcNow < deadline)
            {
                fixture.Pump(TimeSpan.FromMilliseconds(50));
            }

            Assert.Equal(output, fixture.ViewModel.OutputFolder);
        });
    }

    [Fact]
    public void RefreshButtonInvokesTheInjectedCollector()
    {
        RunSta(() =>
        {
            using var fixture = new MainWindowFixture();
            var refresh = fixture.Find("ExpertExport_RefreshBtn");

            fixture.Invoke(refresh);

            Assert.True(fixture.Collector.Calls > 0);
        });
    }

    [Fact]
    public void TelemetryDefaultsToEssentialAnonymousAndCanBeChanged()
    {
        RunSta(() =>
        {
            using var fixture = new MainWindowFixture();

            Assert.Equal(TelemetryLevel.EssentialAnonymous, fixture.ViewModel.SelectedTelemetryLevelOption.Level);
            fixture.ViewModel.SelectedTelemetryLevelOption = fixture.ViewModel.TelemetryLevelOptions
                .FirstOrDefault(option => option.Level == TelemetryLevel.Disabled)!;

            Assert.Equal(TelemetryLevel.Disabled, fixture.ViewModel.SelectedTelemetryLevelOption.Level);
            var reloaded = new UserSettings(Path.Combine(fixture.TempRoot, "settings.json"));
            Assert.Equal(TelemetryLevel.Disabled, reloaded.TelemetryLevel);
        });
    }

    [Fact]
    public void LaterAutomationCapabilitiesAreDisabledInV1()
    {
        RunSta(() =>
        {
            using var fixture = new MainWindowFixture();

            Assert.False(fixture.ViewModel.CanUseWatchFolder);
            Assert.False(fixture.ViewModel.CanUseAutomation);
            Assert.False(fixture.ViewModel.CanUseScheduling);
        });
    }

        private static void RunSta(Action action)
    {
        Exception? failure = null;
        var thread = new Thread(() =>
        {
            try
            {
                action();
            }
            catch (Exception ex)
            {
                failure = ex;
            }
        });
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        thread.Join();

        if (failure is not null)
            ExceptionDispatchInfo.Capture(failure).Throw();
    }

    private sealed class MainWindowFixture : IDisposable
    {
        private readonly TimeSpan _pumpInterval = TimeSpan.FromMilliseconds(50);

        public MainWindowFixture()
        {
            TempRoot = Path.Combine(Path.GetTempPath(), "ExpertExport-UIA-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(TempRoot);
            var settingsPath = Path.Combine(TempRoot, "settings.json");
            var settings = new UserSettings(settingsPath);
            settings.SetValue("User", "OnboardingCompleted", true);
            settings.SetValue("User", "LocalInsightsNoticeAcknowledged", true);
            settings.SetValue("User", "AutoCollect", false);
            settings.Save();

            Collector = new FakeCollector();
            Window = new MainWindow(settings, Collector, new FakeExportEngine())
            {
                ShowInTaskbar = false,
                WindowStartupLocation = WindowStartupLocation.CenterScreen
            };
            Window.Show();
            Pump(TimeSpan.FromMilliseconds(350));
            ViewModel = (MainViewModel)Window.DataContext;
            Root = AutomationElement.FromHandle(new WindowInteropHelper(Window).Handle);
        }

        public string TempRoot { get; }
        public FakeCollector Collector { get; }
        public MainWindow Window { get; }
        public MainViewModel ViewModel { get; }
        public AutomationElement Root { get; }

        public AutomationElement Find(string automationId)
        {
            var deadline = DateTime.UtcNow.AddSeconds(5);
            do
            {
                var element = Root.FindFirst(
                    TreeScope.Descendants,
                    new PropertyCondition(AutomationElement.AutomationIdProperty, automationId));
                if (element is not null)
                    return element;
                Pump(_pumpInterval);
            } while (DateTime.UtcNow < deadline);

            throw new InvalidOperationException("UI Automation element not found: " + automationId);
        }

        public void Invoke(AutomationElement element)
        {
            var invokePattern = element.GetCurrentPattern(InvokePattern.Pattern) as InvokePattern;
            Assert.NotNull(invokePattern);
            invokePattern.Invoke();
            Pump(TimeSpan.FromMilliseconds(250));
        }

        public void Pump(TimeSpan duration)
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

        public void Dispose()
        {
            Window.Close();
            if (Directory.Exists(TempRoot))
                Directory.Delete(TempRoot, recursive: true);
        }
    }

    private sealed class FakeCollector : IDocumentCollector
    {
        private int _calls;
        public int Calls => Volatile.Read(ref _calls);

        public CandidateCollectionResult Collect(CandidateCollectionOptions options)
        {
            Interlocked.Increment(ref _calls);
            return Empty();
        }

        public CandidateCollectionResult CollectSmart(CandidateCollectionOptions options, IEnumerable<string>? recentFolders = null)
        {
            Interlocked.Increment(ref _calls);
            return Empty();
        }

        public CandidateCollectionResult CollectDocumentByPath(string fullPath, CandidateCollectionOptions options)
        {
            Interlocked.Increment(ref _calls);
            return Empty();
        }

        private static CandidateCollectionResult Empty() =>
            new(Array.Empty<ExportCandidate>(), Array.Empty<CandidateCollectionIssue>(), 0);
    }

    private sealed class FakeExportEngine : IExportEngine
    {
        public Task<ExportResult> ExportAsync(ExportRequest request, CancellationToken cancellationToken) =>
            Task.FromResult(ExportResult.Ok(request.OutputPath));
    }
}

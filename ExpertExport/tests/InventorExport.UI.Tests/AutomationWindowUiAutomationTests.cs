using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.ExceptionServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Interop;
using System.Windows.Threading;
using InventorExport.Core;
using InventorExport.Engines;
using InventorExport.UI;
using Xunit;

namespace InventorExport.UI.Tests;

[CollectionDefinition("UI automation serial", DisableParallelization = true)]
public sealed class UiAutomationSerialCollection
{
}

[Trait("Category", "UIAutomation")]
[Collection("UI automation serial")]
public sealed class AutomationWindowUiAutomationTests
{
    [Fact]
    public void AutomationWindowOpensWithExpectedAutomationIdAndCoreControls()
    {
        RunSta(() =>
        {
            using var fixture = new AutomationWindowFixture();

            Assert.Equal("ExpertExport_AutomationWindow", fixture.Root.Current.AutomationId);
            Assert.NotNull(fixture.Find("ExpertExport_AutomationProfiles"));
            Assert.NotNull(fixture.Find("ExpertExport_AutomationProfileName"));
            Assert.NotNull(fixture.Find("ExpertExport_AutomationInputFolder"));
            Assert.NotNull(fixture.Find("ExpertExport_AutomationOutputFolder"));
            Assert.NotNull(fixture.Find("ExpertExport_AutomationSaveProfile"));
            Assert.NotNull(fixture.Find("ExpertExport_AutomationRunProfile"));

            fixture.SelectTab("Scheduled export");
            Assert.NotNull(fixture.Find("ExpertExport_AutomationSchedules"));
            Assert.NotNull(fixture.Find("ExpertExport_AutomationSaveSchedule"));
            Assert.NotNull(fixture.Find("ExpertExport_AutomationStatus"));
        });
    }

    [Fact]
    public void AutomationWindowProfileSavePersistsThroughTheRuntimeStore()
    {
        RunSta(() =>
        {
            using var fixture = new AutomationWindowFixture();
            var input = Path.Combine(fixture.TempRoot, "input");
            var output = Path.Combine(fixture.TempRoot, "output");
            Directory.CreateDirectory(input);
            Directory.CreateDirectory(output);

            fixture.SetValue(fixture.Find("ExpertExport_AutomationProfileName"), "Runtime profile");
            fixture.SetValue(fixture.Find("ExpertExport_AutomationInputFolder"), input);
            fixture.SetValue(fixture.Find("ExpertExport_AutomationOutputFolder"), output);
            fixture.Invoke(fixture.Find("ExpertExport_AutomationSaveProfile"));
            fixture.Pump(TimeSpan.FromMilliseconds(500));

            var profile = Assert.Single(fixture.ViewModel.AutomationProfiles.GetProfiles());
            Assert.Equal("Runtime profile", profile.Name);
            Assert.Equal(input, profile.InputFolder);
            Assert.Equal(output, profile.OutputFolder);
            Assert.Contains("Profile saved", fixture.Find("ExpertExport_AutomationStatus").Current.Name);
        });
    }

    [Fact]
    public void AutomationWindowRemainsUnreachableFromV1WithoutChangingEntitlementPolicy()
    {
        RunSta(() =>
        {
            using var fixture = new AutomationWindowFixture();

            Assert.False(fixture.ViewModel.CanUseAutomation);
            Assert.False(fixture.ViewModel.CanUseScheduling);
            Assert.False(fixture.ViewModel.OpenAutomationCommand.CanExecute(null));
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

    private sealed class AutomationWindowFixture : IDisposable
    {
        private static readonly string[] EnvironmentNames =
        {
            "EXPERTEXPORT_QUEUE_PATH",
            "EXPERTEXPORT_AUTOMATION_PATH",
            "EXPERTEXPORT_SCHEDULE_PATH"
        };

        private readonly Dictionary<string, string?> _originalEnvironment = new();
        private readonly TimeSpan _pumpInterval = TimeSpan.FromMilliseconds(50);

        public AutomationWindowFixture()
        {
            TempRoot = Path.Combine(Path.GetTempPath(), "ExpertExport-AutomationWindow-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(TempRoot);
            foreach (var name in EnvironmentNames)
            {
                _originalEnvironment[name] = Environment.GetEnvironmentVariable(name);
                Environment.SetEnvironmentVariable(name, Path.Combine(TempRoot, name + ".json"));
            }

            var settingsPath = Path.Combine(TempRoot, "settings.json");
            var settings = new UserSettings(settingsPath);
            settings.SetValue("User", "OnboardingCompleted", true);
            settings.SetValue("User", "LocalInsightsNoticeAcknowledged", true);
            settings.SetValue("User", "AutoCollect", false);
            settings.Save();

            ViewModel = new MainViewModel(settings, new FakeCollector(), new FakeExportEngine());
            Window = new AutomationWindow(ViewModel)
            {
                ShowInTaskbar = false,
                WindowStartupLocation = WindowStartupLocation.CenterScreen
            };
            Window.Show();
            Pump(TimeSpan.FromMilliseconds(350));
            Root = AutomationElement.FromHandle(new WindowInteropHelper(Window).Handle);
        }

        public string TempRoot { get; }
        public MainViewModel ViewModel { get; }
        public AutomationWindow Window { get; }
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

        public void SelectTab(string name)
        {
            var condition = new AndCondition(
                new PropertyCondition(AutomationElement.ControlTypeProperty, ControlType.TabItem),
                new PropertyCondition(AutomationElement.NameProperty, name));
            var tab = Root.FindFirst(TreeScope.Descendants, condition);
            if (tab is null)
                throw new InvalidOperationException("UI Automation tab not found: " + name);
            var selection = tab.GetCurrentPattern(SelectionItemPattern.Pattern) as SelectionItemPattern;
            if (selection is null)
                throw new InvalidOperationException("SelectionItemPattern not supported: " + name);
            selection.Select();
            Pump(TimeSpan.FromMilliseconds(350));
        }
        public void SetValue(AutomationElement element, string value)
        {
            var valuePattern = element.GetCurrentPattern(ValuePattern.Pattern) as ValuePattern;
            Assert.NotNull(valuePattern);
            element.SetFocus();
            valuePattern.SetValue(string.Empty);
            Pump(_pumpInterval);
            valuePattern.SetValue(value);
            Pump(_pumpInterval);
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
            ViewModel.Shutdown();
            foreach (var pair in _originalEnvironment)
                Environment.SetEnvironmentVariable(pair.Key, pair.Value);
            if (Directory.Exists(TempRoot))
                Directory.Delete(TempRoot, recursive: true);
        }
    }

    private sealed class FakeCollector : IDocumentCollector
    {
        public CandidateCollectionResult Collect(CandidateCollectionOptions options) => Empty();

        public CandidateCollectionResult CollectSmart(CandidateCollectionOptions options, IEnumerable<string>? recentFolders = null) => Empty();

        public CandidateCollectionResult CollectDocumentByPath(string fullPath, CandidateCollectionOptions options) => Empty();

        private static CandidateCollectionResult Empty() =>
            new(Array.Empty<ExportCandidate>(), Array.Empty<CandidateCollectionIssue>(), 0);
    }

    private sealed class FakeExportEngine : IExportEngine
    {
        public Task<ExportResult> ExportAsync(ExportRequest request, CancellationToken cancellationToken) =>
            Task.FromResult(ExportResult.Ok(request.OutputPath));
    }
}

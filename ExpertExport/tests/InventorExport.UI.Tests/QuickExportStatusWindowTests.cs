using System;
using System.IO;
using System.Runtime.ExceptionServices;
using System.Threading;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Threading;
using InventorExport.Core.Automation;
using InventorExport.UI.Automation;
using Xunit;

namespace InventorExport.UI.Tests;

public sealed class QuickExportStatusWindowTests
{
    [Fact]
    public void ConstructorRejectsNullStoreAndBlankJobId()
    {
        RunSta(() =>
        {
            var root = CreateRoot();
            try
            {
                var store = new AutomationJobStore(Path.Combine(root, "jobs.db"));

                Assert.Throws<ArgumentNullException>(() => new QuickExportStatusWindow(null!, "job"));
                Assert.Throws<ArgumentException>(() => new QuickExportStatusWindow(store, " "));
            }
            finally { DeleteRoot(root); }
        });
    }

    [Fact]
    public void MultiJobStatusWindowExposesAccessibilityMetadata()
    {
        RunSta(() =>
        {
            var root = CreateRoot();
            try
            {
                var store = new AutomationJobStore(Path.Combine(root, "jobs.db"));
                var first = Submit(store, root);
                var second = Submit(store, root);
                var window = new QuickExportStatusWindow(store, new[] { first, second });
                try
                {
                    var grid = Assert.IsType<Grid>(window.Content);
                    var detail = Assert.IsType<TextBlock>(grid.Children[1]);
                    var progress = Assert.IsType<ProgressBar>(grid.Children[2]);
                    var status = Assert.IsType<TextBlock>(grid.Children[3]);
                    var action = Assert.IsType<Button>(grid.Children[4]);

                    Assert.Equal("ExpertExport_QuickExportStatusWindow", AutomationProperties.GetAutomationId(window));
                    Assert.Equal("ExpertExport_QuickExportDetailText", AutomationProperties.GetAutomationId(detail));
                    Assert.Equal("ExpertExport_QuickExportProgress", AutomationProperties.GetAutomationId(progress));
                    Assert.Equal("ExpertExport_QuickExportStatusText", AutomationProperties.GetAutomationId(status));
                    Assert.Equal("ExpertExport_QuickExportActionBtn", AutomationProperties.GetAutomationId(action));
                    Assert.Equal("Quick Export status: " + status.Text, AutomationProperties.GetName(status));
                    Assert.Equal(AutomationLiveSetting.Polite, AutomationProperties.GetLiveSetting(status));
                    Assert.True(action.IsDefault);
                    Assert.True(action.Focusable);
                }
                finally { window.Close(); }
            }
            finally { DeleteRoot(root); }
        });
    }

    [Fact]
    public void MissingJobShowsCloseState()
    {
        RunSta(() =>
        {
            var root = CreateRoot();
            try
            {
                var store = new AutomationJobStore(Path.Combine(root, "jobs.db"));
                var window = new QuickExportStatusWindow(store, "missing");
                try
                {
                    var (status, action) = GetStatusAndAction(window);

                    Assert.Contains("Job was not found.", status.Text, StringComparison.Ordinal);
                    Assert.Equal("Close", action.Content);
                    Assert.Equal("Close Quick Export status", AutomationProperties.GetName(action));
                    Assert.True(action.IsEnabled);
                }
                finally { window.Close(); }
            }
            finally { DeleteRoot(root); }
        });
    }

    [Fact]
    public void PendingJobShowsQueuedStateAndCancelAction()
    {
        RunSta(() =>
        {
            var root = CreateRoot();
            try
            {
                var store = new AutomationJobStore(Path.Combine(root, "jobs.db"));
                var id = Submit(store, root);
                var window = new QuickExportStatusWindow(store, id);
                try
                {
                    var (status, action) = GetStatusAndAction(window);

                    Assert.Contains("Pending", status.Text, StringComparison.Ordinal);
                    Assert.Equal("Cancel", action.Content);
                }
                finally { window.Close(); }
            }
            finally { DeleteRoot(root); }
        });
    }

    [Fact]
    public void FailedJobShowsErrorDetailAndCloseAction()
    {
        RunSta(() =>
        {
            var root = CreateRoot();
            try
            {
                var store = new AutomationJobStore(Path.Combine(root, "jobs.db"));
                var id = Submit(store, root);
                store.Claim(id);
                store.MarkFailed(id, "boom");
                var window = new QuickExportStatusWindow(store, id);
                try
                {
                    var (status, action) = GetStatusAndAction(window);

                    Assert.Contains("Failed: boom", status.Text, StringComparison.Ordinal);
                    Assert.Equal("Close", action.Content);
                }
                finally { window.Close(); }
            }
            finally { DeleteRoot(root); }
        });
    }

    [Fact]
    public void SucceededJobVerifiesOutputAndShowsSuccess()
    {
        RunSta(() =>
        {
            var root = CreateRoot();
            try
            {
                var store = new AutomationJobStore(Path.Combine(root, "jobs.db"));
                var id = Submit(store, root);
                store.Claim(id);
                var output = Path.Combine(root, "part.dxf");
                File.WriteAllText(output, "0\nSECTION\n2\nENTITIES\n0\nLINE\n8\n0\n10\n0\n20\n0\n11\n1\n21\n0\n0\nENDSEC\n0\nEOF\n");
                store.MarkSucceeded(id, output);
                var window = new QuickExportStatusWindow(store, id);
                try
                {
                    Pump(TimeSpan.FromMilliseconds(100));
                    var (status, action) = GetStatusAndAction(window);

                    Assert.Contains("Succeeded and verified", status.Text, StringComparison.Ordinal);
                    Assert.Contains("Succeeded and verified", AutomationProperties.GetName(status), StringComparison.Ordinal);
                    Assert.Equal("Close", action.Content);
                }
                finally { window.Close(); }
            }
            finally { DeleteRoot(root); }
        });
    }

    [Fact]
    public void CancelActionRequestsCancellationAndDisablesButton()
    {
        RunSta(() =>
        {
            var root = CreateRoot();
            try
            {
                var store = new AutomationJobStore(Path.Combine(root, "jobs.db"));
                var id = Submit(store, root);
                var window = new QuickExportStatusWindow(store, id);
                try
                {
                    var (status, action) = GetStatusAndAction(window);

                    action.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));

                    Assert.Equal(AutomationJobStatuses.Cancelled, store.Get(id)!.Status);
                    Assert.False(action.IsEnabled);
                    Assert.Contains("Cancel requested", status.Text, StringComparison.Ordinal);
                }
                finally { window.Close(); }
            }
            finally { DeleteRoot(root); }
        });
    }

    [Fact]
    public void MultipleJobsShowAggregateProgressAndCancelAll()
    {
        RunSta(() =>
        {
            var root = CreateRoot();
            try
            {
                var store = new AutomationJobStore(Path.Combine(root, "jobs.db"));
                var first = Submit(store, root);
                var second = Submit(store, root);
                var window = new QuickExportStatusWindow(store, new[] { first, second });
                try
                {
                    var (status, action) = GetStatusAndAction(window);

                    Assert.Contains("0/2", status.Text, StringComparison.Ordinal);
                    action.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));

                    Assert.Equal(AutomationJobStatuses.Cancelled, store.Get(first)!.Status);
                    Assert.Equal(AutomationJobStatuses.Cancelled, store.Get(second)!.Status);
                    Assert.False(action.IsEnabled);
                }
                finally { window.Close(); }
            }
            finally { DeleteRoot(root); }
        });
    }

    [Fact]
    public void MultipleJobsShowPartialFailureSummary()
    {
        RunSta(() =>
        {
            var root = CreateRoot();
            try
            {
                var store = new AutomationJobStore(Path.Combine(root, "jobs.db"));
                var first = Submit(store, root);
                var second = Submit(store, root);
                store.Claim(first);
                store.MarkFailed(first, "boom");
                store.Claim(second);
                store.MarkCancelled(second);
                var window = new QuickExportStatusWindow(store, new[] { first, second });
                try
                {
                    var (status, action) = GetStatusAndAction(window);

                    Assert.Contains("0 succeeded | 1 failed | 1 cancelled", status.Text, StringComparison.Ordinal);
                    Assert.Equal("Close", action.Content);
                }
                finally { window.Close(); }
            }
            finally { DeleteRoot(root); }
        });
    }

    private static string Submit(AutomationJobStore store, string root) =>
        store.Submit(new AutomationJobRequest
        {
            SourcePath = Path.Combine(root, "Part.ipt"),
            OutputFolder = Path.Combine(root, "out"),
            Format = "DXF"
        });

    private static (TextBlock Status, Button Action) GetStatusAndAction(QuickExportStatusWindow window)
    {
        var grid = Assert.IsType<Grid>(window.Content);
        var status = Assert.IsType<TextBlock>(grid.Children[3]);
        var action = Assert.IsType<Button>(grid.Children[4]);
        return (status, action);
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

    private static string CreateRoot()
    {
        var root = Path.Combine(Path.GetTempPath(), "ExpertExport-QuickStatus-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        return root;
    }

    private static void DeleteRoot(string root)
    {
        try { Directory.Delete(root, recursive: true); }
        catch (IOException) { }
        catch (UnauthorizedAccessException) { }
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
}

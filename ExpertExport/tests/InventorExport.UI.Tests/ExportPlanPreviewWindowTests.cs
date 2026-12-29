using System;
using System.IO;
using System.Runtime.ExceptionServices;
using System.Threading;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Interop;
using System.Windows.Threading;
using InventorExport.Engines;
using InventorExport.UI;
using Xunit;

namespace InventorExport.UI.Tests;

[Trait("Category", "UIAutomation")]
public sealed class ExportPlanPreviewWindowTests
{
    [Fact]
    public void PreviewWindowExposesNamedControlsAndExplicitDecisions()
    {
        RunSta(() =>
        {
            var window = new ExportPlanPreviewWindow(ValidPreview());
            window.Show();
            Pump(TimeSpan.FromMilliseconds(150));
            var root = AutomationElement.FromHandle(new WindowInteropHelper(window).Handle);

            var items = Find(root, "ExpertExport_ExportPlanItems");
            var edit = Find(root, "ExpertExport_ExportPlanEditBtn");
            var cancel = Find(root, "ExpertExport_ExportPlanCancelBtn");
            var continueButton = Find(root, "ExpertExport_ExportPlanContinueBtn");

            Assert.False(string.IsNullOrWhiteSpace(items.Current.Name));
            Assert.False(string.IsNullOrWhiteSpace(edit.Current.Name));
            Assert.False(string.IsNullOrWhiteSpace(cancel.Current.Name));
            Assert.True(continueButton.Current.IsEnabled);

            Invoke(edit);
            Pump(TimeSpan.FromMilliseconds(50));
            Assert.Equal(ExportPlanPreviewDecision.Edit, window.Decision);
            Assert.False(window.IsVisible);
        });
    }

    [Fact]
    public void ContinueButtonUsesContinueDecision()
    {
        RunSta(() =>
        {
            var window = new ExportPlanPreviewWindow(ValidPreview());
            window.Show();
            Pump(TimeSpan.FromMilliseconds(150));
            var root = AutomationElement.FromHandle(new WindowInteropHelper(window).Handle);

            Invoke(Find(root, "ExpertExport_ExportPlanContinueBtn"));
            Pump(TimeSpan.FromMilliseconds(50));

            Assert.Equal(ExportPlanPreviewDecision.Continue, window.Decision);
            Assert.False(window.IsVisible);
        });
    }

    [Fact]
    public void InvalidPreviewDisablesContinueButKeepsCancelAvailable()
    {
        RunSta(() =>
        {
            var preview = ValidPreview();
            preview.Items = new[]
            {
                new ExportPlanPreviewItem
                {
                    DisplayName = "bad",
                    OutputPath = string.Empty,
                    Status = "Error",
                    Message = "Invalid filename.",
                    ExistingOutputAction = "Fix naming error"
                }
            };
            var window = new ExportPlanPreviewWindow(preview);
            window.Show();
            Pump(TimeSpan.FromMilliseconds(150));
            var root = AutomationElement.FromHandle(new WindowInteropHelper(window).Handle);

            Assert.False(Find(root, "ExpertExport_ExportPlanContinueBtn").Current.IsEnabled);
            Assert.True(Find(root, "ExpertExport_ExportPlanCancelBtn").Current.IsEnabled);

            Invoke(Find(root, "ExpertExport_ExportPlanCancelBtn"));
            Pump(TimeSpan.FromMilliseconds(50));
            Assert.Equal(ExportPlanPreviewDecision.Cancel, window.Decision);
            Assert.False(window.IsVisible);
        });
    }

    private static ExportPlanPreview ValidPreview() => new()
    {
        OutputFolder = @"C:\out",
        FileNameTemplate = "{doc:Name}",
        Format = ExportFormat.Dxf,
        CollisionMode = CollisionMode.Version,
        TargetLengthUnit = DocumentLengthUnit.Millimeter,
        Items = new[]
        {
            new ExportPlanPreviewItem
            {
                DisplayName = "part",
                OutputPath = @"C:\out\part.dxf",
                Status = "Planned",
                ExistingOutputAction = "New file"
            }
        }
    };

    private static AutomationElement Find(AutomationElement root, string automationId) =>
        root.FindFirst(TreeScope.Descendants,
            new PropertyCondition(AutomationElement.AutomationIdProperty, automationId))
        ?? throw new InvalidOperationException("UI Automation element not found: " + automationId);

    private static void Invoke(AutomationElement element)
    {
        var pattern = element.GetCurrentPattern(InvokePattern.Pattern) as InvokePattern;
        Assert.NotNull(pattern);
        pattern.Invoke();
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
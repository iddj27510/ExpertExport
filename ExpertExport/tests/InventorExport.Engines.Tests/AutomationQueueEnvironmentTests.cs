using System;
using System.IO;
using InventorExport.Core.Automation;
using InventorExport.Engines;
using Xunit;

namespace InventorExport.Engines.Tests;

[Collection("Automation environment")]
public sealed class AutomationQueueEnvironmentTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), "ExpertExport-Automation-Environment", Guid.NewGuid().ToString("N"));
    private readonly string? _previousQueuePath;
    private readonly string? _previousAutomationPath;

    public AutomationQueueEnvironmentTests()
    {
        _previousQueuePath = Environment.GetEnvironmentVariable("EXPERTEXPORT_QUEUE_PATH");
        _previousAutomationPath = Environment.GetEnvironmentVariable("EXPERTEXPORT_AUTOMATION_DB");
        Directory.CreateDirectory(_root);
    }

    [Fact]
    public void QueuePathOverrideIsSharedByAutomationWorkerAndUiQueue()
    {
        var queueJsonPath = Path.Combine(_root, "export-queue.json");
        var unrelatedAutomationPath = Path.Combine(_root, "automation.db");
        Environment.SetEnvironmentVariable("EXPERTEXPORT_QUEUE_PATH", queueJsonPath);
        Environment.SetEnvironmentVariable("EXPERTEXPORT_AUTOMATION_DB", unrelatedAutomationPath);

        var automationStore = new AutomationJobStore();
        var uiQueue = new ExportQueueStore();
        var expectedDbPath = Path.ChangeExtension(queueJsonPath, ".db");

        Assert.Equal(expectedDbPath, automationStore.FilePath, ignoreCase: true);
        Assert.Equal(expectedDbPath, uiQueue.FilePath, ignoreCase: true);

        var id = automationStore.Submit(new AutomationJobRequest
        {
            IdempotencyKey = "environment-override",
            SourcePath = Path.Combine(_root, "Part.ipt"),
            OutputFolder = Path.Combine(_root, "out"),
            Format = "STEP AP214"
        });

        var item = Assert.Single(uiQueue.GetItems());
        Assert.Equal(id, item.Id);
        Assert.Equal("Pending", item.Status);
    }

    public void Dispose()
    {
        Environment.SetEnvironmentVariable("EXPERTEXPORT_QUEUE_PATH", _previousQueuePath);
        Environment.SetEnvironmentVariable("EXPERTEXPORT_AUTOMATION_DB", _previousAutomationPath);
        if (Directory.Exists(_root)) Directory.Delete(_root, recursive: true);
    }
}
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text.Json;
using System.Threading;
using InventorExport.AddIn;
using InventorExport.Core;
using InventorExport.Core.Automation;
using InventorExport.Engines;
using InventorExport.UI;
using InventorExport.UI.Automation;
using Xunit;

namespace InventorExport.UI.Tests;

[Collection("Inventor runtime")]
[Trait("Category", "Performance")]
[Trait("Category", "InventorRuntime")]
public sealed class InventorRuntimePerformanceTests
{
    private readonly InventorRuntimeFixture _fixture;

    public InventorRuntimePerformanceTests(InventorRuntimeFixture fixture) => _fixture = fixture;

    [InventorRuntimeFact]
    public void AddInStartupComponentsAreMeasured()
    {
        var measurement = _fixture.Run(() =>
        {
            var root = Path.Combine(Path.GetTempPath(), "ExpertExport-StartupPerf-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(root);
            var oldAutomationDb = Environment.GetEnvironmentVariable("EXPERTEXPORT_AUTOMATION_DB");
            var oldQueuePath = Environment.GetEnvironmentVariable("EXPERTEXPORT_QUEUE_PATH");
            AutomationWorkerService? worker = null;
            try
            {
                Environment.SetEnvironmentVariable("EXPERTEXPORT_AUTOMATION_DB", Path.Combine(root, "automation-jobs.db"));
                Environment.SetEnvironmentVariable("EXPERTEXPORT_QUEUE_PATH", null);
                var application = _fixture.GetApplication();
                GC.Collect();
                GC.WaitForPendingFinalizers();
                GC.Collect();
                var memoryBefore = GC.GetTotalMemory(true);
                var cpuBefore = Process.GetCurrentProcess().TotalProcessorTime;
                var stages = new List<StartupStageMeasurement>();
                var totalStopwatch = Stopwatch.StartNew();
                var stopwatch = Stopwatch.StartNew();
                var systemDetectionTask = SystemDetectionService.InitializeAsync(application);
                stages.Add(new StartupStageMeasurement("SystemDetectionSchedule", stopwatch.Elapsed.TotalMilliseconds));
                stopwatch.Restart();
                AddInDiagnostics.WriteSource("Performance startup probe.");
                stages.Add(new StartupStageMeasurement("DiagnosticsWrite1", stopwatch.Elapsed.TotalMilliseconds));
                stopwatch.Restart();
                var capabilities = TranslatorCapabilityService.InitializePending();
                stages.Add(new StartupStageMeasurement("TranslatorCapabilitiesPending", stopwatch.Elapsed.TotalMilliseconds));
                stopwatch.Restart();
                AddInDiagnostics.WriteSource(capabilities.GetReport());
                stages.Add(new StartupStageMeasurement("DiagnosticsWrite2", stopwatch.Elapsed.TotalMilliseconds));
                stopwatch.Restart();
                var settings = new UserSettings(Path.Combine(root, "settings.json"));
                stages.Add(new StartupStageMeasurement("UserSettings", stopwatch.Elapsed.TotalMilliseconds));
                stopwatch.Restart();
                var entitlements = new EntitlementService(new EntitlementServiceOptions
                {
                    EnablePersistence = true,
                    LicenseFilePath = Path.Combine(root, "license.key"),
                    StateFilePath = Path.Combine(root, "license-state.json")
                });
                stages.Add(new StartupStageMeasurement("Entitlements", stopwatch.Elapsed.TotalMilliseconds));
                stopwatch.Restart();
                var exportEngine = new Lazy<IExportEngine>(() => new FormatExportEngine(application));
                stages.Add(new StartupStageMeasurement("ExportEngineLazyConstruct", stopwatch.Elapsed.TotalMilliseconds));
                stopwatch.Restart();
                worker = new AutomationWorkerService(new LazyExportEngine(exportEngine));
                stages.Add(new StartupStageMeasurement("AutomationWorkerConstruct", stopwatch.Elapsed.TotalMilliseconds));
                stopwatch.Restart();
                worker.Start();
                stages.Add(new StartupStageMeasurement("AutomationWorkerStart", stopwatch.Elapsed.TotalMilliseconds));
                stopwatch.Stop();
                totalStopwatch.Stop();
                _ = exportEngine.Value;
                _ = TranslatorCapabilityService.Initialize(application);
                systemDetectionTask.GetAwaiter().GetResult();
                var process = Process.GetCurrentProcess();
                return new StartupMeasurement(
                    totalStopwatch.Elapsed.TotalMilliseconds,
                    memoryBefore,
                    GC.GetTotalMemory(true),
                    process.WorkingSet64,
                    process.PrivateMemorySize64,
                    (process.TotalProcessorTime - cpuBefore).TotalMilliseconds,
                    settings.FilePath,
                    worker.CurrentStatus,
                    stages);
            }
            finally
            {
                worker?.Dispose();
                Environment.SetEnvironmentVariable("EXPERTEXPORT_AUTOMATION_DB", oldAutomationDb);
                Environment.SetEnvironmentVariable("EXPERTEXPORT_QUEUE_PATH", oldQueuePath);
                try { Directory.Delete(root, true); }
                catch (IOException) { }
                catch (UnauthorizedAccessException) { }
            }
        });

        var outputPath = Environment.GetEnvironmentVariable("EXPERTEXPORT_PERF_STARTUP_OUTPUT");
        if (!string.IsNullOrWhiteSpace(outputPath))
        {
            var fullOutputPath = Path.GetFullPath(outputPath);
            var directory = Path.GetDirectoryName(fullOutputPath);
            if (!string.IsNullOrEmpty(directory)) Directory.CreateDirectory(directory);
            File.WriteAllText(fullOutputPath, JsonSerializer.Serialize(new
            {
                TimestampUtc = DateTimeOffset.UtcNow,
                ProcessId = Environment.ProcessId,
                Measurement = measurement
            }, new JsonSerializerOptions { WriteIndented = true }));
        }

        Assert.True(measurement.Milliseconds < 5000,
            $"Add-in startup components took {measurement.Milliseconds:F1} ms; baseline budget was 5000 ms.");
    }

    private sealed record StartupMeasurement(
        double Milliseconds,
        long ManagedMemoryBeforeBytes,
        long ManagedMemoryAfterBytes,
        long WorkingSetBytes,
        long PrivateMemoryBytes,
        double CpuMilliseconds,
        string SettingsPath,
        string AutomationStatus,
        IReadOnlyList<StartupStageMeasurement> Stages);

    private sealed record StartupStageMeasurement(string Name, double Milliseconds);
}

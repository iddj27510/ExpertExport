using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.ExceptionServices;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Threading;
using InventorExport.Core;
using InventorExport.Engines;
using InventorExport.UI;
using Xunit;

namespace InventorExport.UI.Tests;

[Trait("Category", "Performance")]
public sealed class MainWindowPerformanceTests
{
    [Fact]
    public void MainWindowOpenMeasurementsAreWritten()
    {
        RunSta(() =>
        {
            var root = Path.Combine(Path.GetTempPath(), "ExpertExport-WindowPerf-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(root);
            try
            {
                var settingsPath = Path.Combine(root, "settings.json");
                var settings = new UserSettings(settingsPath);
                settings.SetValue("User", "OnboardingCompleted", true);
                settings.SetValue("User", "LocalInsightsNoticeAcknowledged", true);
                settings.SetValue("User", "AutoCollect", false);
                settings.SetValue("User", "SessionHistoryEnabled", false);
                settings.Save();

                var entitlements = new EntitlementService(new EntitlementServiceOptions
                {
                    EnablePersistence = false,
                    MachineHash = "EXPERTEXPORT-PERFORMANCE-TEST",
                    LicenseFilePath = Path.Combine(root, "license.key"),
                    StateFilePath = Path.Combine(root, "license-state.json")
                });

                var emptyWindowBaselines = new List<double>();
                for (var index = 0; index < 3; index++)
                {
                    var stopwatch = Stopwatch.StartNew();
                    var empty = new Window
                    {
                        Width = 1100,
                        Height = 680,
                        ShowInTaskbar = false,
                        WindowStartupLocation = WindowStartupLocation.CenterScreen
                    };
                    empty.Show();
                    stopwatch.Stop();
                    emptyWindowBaselines.Add(stopwatch.Elapsed.TotalMilliseconds);
                    Pump(TimeSpan.FromMilliseconds(50));
                    empty.Close();
                }

                WindowMeasurement MeasureMainWindow(string kind)
                {
                    GC.Collect();
                    GC.WaitForPendingFinalizers();
                    GC.Collect();
                    var memoryBefore = GC.GetTotalMemory(true);
                    var stopwatch = Stopwatch.StartNew();
                    var window = new MainWindow(settings, new FakeCollector(), new FakeExportEngine(), entitlements: entitlements)
                    {
                        ShowInTaskbar = false,
                        WindowStartupLocation = WindowStartupLocation.CenterScreen
                    };
                    var constructMilliseconds = stopwatch.Elapsed.TotalMilliseconds;
                    stopwatch.Restart();
                    window.Show();
                    stopwatch.Stop();
                    var measurement = new WindowMeasurement(
                        kind,
                        constructMilliseconds,
                        stopwatch.Elapsed.TotalMilliseconds,
                        constructMilliseconds + stopwatch.Elapsed.TotalMilliseconds,
                        memoryBefore,
                        GC.GetTotalMemory(true),
                        Process.GetCurrentProcess().WorkingSet64);
                    Pump(TimeSpan.FromMilliseconds(100));
                    window.Close();
                    return measurement;
                }

                var measurements = new List<WindowMeasurement> { MeasureMainWindow("Cold") };
                for (var index = 0; index < 3; index++) MeasureMainWindow("Warmup");
                for (var index = 0; index < 9; index++) measurements.Add(MeasureMainWindow("Warm"));
                var warmMeasurements = measurements.FindAll(item => item.Kind == "Warm");
                var warmMedian = Median(warmMeasurements.ConvertAll(item => item.Milliseconds));
                var warmP90 = Percentile(warmMeasurements.ConvertAll(item => item.Milliseconds), 0.90);

                var outputPath = Environment.GetEnvironmentVariable("EXPERTEXPORT_PERF_UI_OUTPUT");
                if (!string.IsNullOrWhiteSpace(outputPath))
                {
                    var fullOutputPath = Path.GetFullPath(outputPath);
                    var directory = Path.GetDirectoryName(fullOutputPath);
                    if (!string.IsNullOrEmpty(directory)) Directory.CreateDirectory(directory);
                    File.WriteAllText(fullOutputPath, JsonSerializer.Serialize(new
                    {
                        TimestampUtc = DateTimeOffset.UtcNow,
                        ProcessId = Environment.ProcessId,
                        EmptyWindowBaselineMilliseconds = emptyWindowBaselines,
                        WarmMedianMilliseconds = warmMedian,
                        WarmP90Milliseconds = warmP90,
                        Measurements = measurements
                    }, new JsonSerializerOptions { WriteIndented = true }));
                }

                Assert.True(measurements[0].Milliseconds < 2000,
                    $"Cold MainWindow open took {measurements[0].Milliseconds:F1} ms; baseline budget was 2000 ms.");
                Assert.True(warmMedian < 1000,
                    $"Warm MainWindow open median took {warmMedian:F1} ms; baseline budget was 1000 ms.");
            }
            finally
            {
                try { Directory.Delete(root, true); }
                catch (IOException) { }
                catch (UnauthorizedAccessException) { }
            }
        });
    }

    private static double Median(IReadOnlyList<double> values)
    {
        var sorted = new List<double>(values);
        sorted.Sort();
        var middle = sorted.Count / 2;
        return sorted.Count % 2 == 1 ? sorted[middle] : (sorted[middle - 1] + sorted[middle]) / 2d;
    }

    private static double Percentile(IReadOnlyList<double> values, double percentile)
    {
        var sorted = new List<double>(values);
        sorted.Sort();
        var index = Math.Max(0, (int)Math.Ceiling(percentile * sorted.Count) - 1);
        return sorted[index];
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

    private sealed record WindowMeasurement(
        string Kind,
        double ConstructMilliseconds,
        double ShowMilliseconds,
        double Milliseconds,
        long ManagedMemoryBeforeBytes,
        long ManagedMemoryAfterBytes,
        long WorkingSetBytes);

    private sealed class FakeCollector : IDocumentCollector
    {
        public CandidateCollectionResult Collect(CandidateCollectionOptions options) => Empty();
        public CandidateCollectionResult CollectSmart(CandidateCollectionOptions options, IEnumerable<string>? recentFolders = null) => Empty();
        public CandidateCollectionResult CollectDocumentByPath(string fullPath, CandidateCollectionOptions options) => Empty();
        private static CandidateCollectionResult Empty() => new(Array.Empty<ExportCandidate>(), Array.Empty<CandidateCollectionIssue>(), 0);
    }

    private sealed class FakeExportEngine : IExportEngine
    {
        public Task<ExportResult> ExportAsync(ExportRequest request, CancellationToken cancellationToken) =>
            Task.FromResult(ExportResult.Ok(request.OutputPath));
    }
}

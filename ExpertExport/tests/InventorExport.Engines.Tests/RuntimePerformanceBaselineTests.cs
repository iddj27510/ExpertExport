using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text.Json;
using InventorExport.Engines.ExportScope;
using Xunit;

namespace InventorExport.Engines.Tests;

[Trait("Category", "Performance")]
public sealed class RuntimePerformanceBaselineTests
{
    [Fact]
    public void KeyRuntimeOperationsCompleteWithinGenerousBudgets()
    {
        var templateContext = new DocumentTemplateContext("bracket.ipt");
        templateContext.Properties["Part Number"] = "BRK-1000";
        var templates = new FilenameTemplateEngine();
        templates.ResolveWithDiagnostics("{prop:Part Number}-{counter:000}", templateContext);

        var sourceRoot = Path.Combine(Path.GetTempPath(), "ExpertExportPerfSrc");
        var sourcePath = Path.Combine(sourceRoot, "assembly", "part.ipt");
        var results = new List<PerformanceResult>
        {
            Measure("FilenameTemplateResolve", 20_000, () =>
                templates.ResolveWithDiagnostics("{prop:Part Number}-{counter:000}", templateContext), 10),
            Measure("DocumentUnitsConvert", 200_000, () =>
            {
                var millimeters = DocumentUnits.ToMillimetersFromDatabase(2.5);
                _ = DocumentUnits.FromMillimeters(millimeters, DocumentLengthUnit.Millimeter);
            }, 5),
            Measure("ExportScopePlan", 10_000, () =>
                ExportScopePolicy.CreatePlan(new ExportScopeRequest
                {
                    RootKind = ExportRootKind.ActiveDocument,
                    Expansion = ExportExpansionKind.None
                }), 5),
            Measure("OutputLayoutResolve", 50_000, () =>
                OutputLayoutPlanner.Resolve(Path.Combine(Path.GetTempPath(), "ExpertExportPerfOut"), new ExportCandidate
                {
                    FullPath = sourcePath,
                    ScopeRoot = sourceRoot
                }, OutputLayoutMode.MirrorSourceFolders), 10)
        };

        var tempRoot = Path.Combine(Path.GetTempPath(), "ExpertExportPerf-" + Guid.NewGuid().ToString("N"));
        try
        {
            var pathPlanner = new OutputPathPlanner();
            var reserved = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            results.Add(Measure("OutputPathReserve", 500, () =>
                pathPlanner.Reserve(templateContext, tempRoot, "{doc:Name}", ExportFormat.Dxf,
                    CollisionMode.Version, reserved), 10));
        }
        finally
        {
            if (Directory.Exists(tempRoot)) Directory.Delete(tempRoot, recursive: true);
        }

        var outputPath = Environment.GetEnvironmentVariable("EXPERTEXPORT_PERF_OUTPUT");
        if (!string.IsNullOrWhiteSpace(outputPath))
        {
            var fullOutputPath = Path.GetFullPath(outputPath);
            var directory = Path.GetDirectoryName(fullOutputPath);
            if (!string.IsNullOrEmpty(directory)) Directory.CreateDirectory(directory);
            File.WriteAllText(fullOutputPath, JsonSerializer.Serialize(results, new JsonSerializerOptions
            {
                WriteIndented = true
            }));
        }
    }

    private static PerformanceResult Measure(string name, int operations, Action action, double maximumSeconds)
    {
        action();
        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();

        var stopwatch = Stopwatch.StartNew();
        for (var index = 0; index < operations; index++) action();
        stopwatch.Stop();

        var elapsed = stopwatch.Elapsed.TotalSeconds;
        Assert.True(elapsed <= maximumSeconds,
            $"{name} took {elapsed:F3}s for {operations} operations; budget was {maximumSeconds:F3}s.");
        return new PerformanceResult(name, operations, elapsed, elapsed / operations * 1000.0);
    }

    private sealed record PerformanceResult(
        string Name,
        int Operations,
        double TotalSeconds,
        double MillisecondsPerOperation);
}

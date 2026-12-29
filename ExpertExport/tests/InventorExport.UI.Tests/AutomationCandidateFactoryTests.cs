using System;
using System.IO;
using InventorExport.Core.Automation;
using InventorExport.Engines;
using InventorExport.UI.Automation;
using Xunit;

namespace InventorExport.UI.Tests;

public sealed class AutomationCandidateFactoryTests
{
    [Fact]
    public void UsesCollectedCandidateMetadataForNamingPreview()
    {
        var job = new AutomationJob
        {
            SourcePath = @"C:\src\drawing.idw",
            DisplayName = "Drawing"
        };
        var collected = new ExportCandidate
        {
            FullPath = job.SourcePath,
            DisplayName = "Drawing",
            SheetNumber = "A2",
            SheetName = "Layout"
        };

        var candidate = AutomationWorkerService.CreateCandidate(job,
            _ => new CandidateCollectionResult(new[] { collected }, Array.Empty<CandidateCollectionIssue>(), 1));

        Assert.Same(collected, candidate);
        var output = Path.Combine(Path.GetTempPath(), "ExpertExport-AutomationNaming-" + Guid.NewGuid().ToString("N"));
        var naming = new NamingPreviewService().Build(output, "{sheet:Number}_{sheet:Name}",
            CollisionMode.Version, new[] { candidate }, null, ExportFormat.Pdf);
        Assert.Equal(Path.Combine(output, "A2_Layout.pdf"), Assert.Single(naming).OutputPath);
    }

    [Fact]
    public void SelectsOccurrenceCandidateAndPreservesJobScopeFields()
    {
        var job = new AutomationJob
        {
            SourcePath = @"C:\src\assembly.iam",
            OccurrencePath = "Assembly/B",
            ScopeRoot = @"C:\src",
            ModelState = "Flat"
        };
        var first = new ExportCandidate
        {
            FullPath = @"C:\src\part.ipt",
            OccurrencePath = "Assembly/A"
        };
        var second = new ExportCandidate
        {
            FullPath = @"C:\src\part.ipt",
            OccurrencePath = "Assembly/B",
            ScopeRoot = "Old",
            ModelState = "Old"
        };

        var candidate = AutomationWorkerService.CreateCandidate(job,
            _ => new CandidateCollectionResult(new[] { first, second }, Array.Empty<CandidateCollectionIssue>(), 1));

        Assert.Same(second, candidate);
        Assert.Equal(job.OccurrencePath, candidate.OccurrencePath);
        Assert.Equal(job.ScopeRoot, candidate.ScopeRoot);
        Assert.Equal(job.ModelState, candidate.ModelState);
    }

    [Fact]
    public void FallsBackWhenCollectorReturnsNoCandidates()
    {
        var job = new AutomationJob
        {
            SourcePath = @"C:\src\part.ipt",
            DisplayName = "Part",
            OccurrencePath = "A",
            ScopeRoot = @"C:\src",
            ModelState = "Flat"
        };

        var candidate = AutomationWorkerService.CreateCandidate(job,
            _ => new CandidateCollectionResult(Array.Empty<ExportCandidate>(), Array.Empty<CandidateCollectionIssue>(), 0));

        Assert.Equal(job.SourcePath, candidate.FullPath);
        Assert.Equal(job.DisplayName, candidate.DisplayName);
        Assert.Equal(job.OccurrencePath, candidate.OccurrencePath);
        Assert.Equal(job.ScopeRoot, candidate.ScopeRoot);
        Assert.Equal(job.ModelState, candidate.ModelState);
    }

    [Fact]
    public void FallsBackWhenCollectorThrows()
    {
        var job = new AutomationJob { SourcePath = @"C:\src\part.ipt" };

        var candidate = AutomationWorkerService.CreateCandidate(job, _ => throw new InvalidOperationException("COM failed."));

        Assert.Equal(job.SourcePath, candidate.FullPath);
        Assert.Equal("part", candidate.DisplayName);
    }

    [Fact]
    public void NullCollectorKeepsManualCandidateBehavior()
    {
        var job = new AutomationJob { SourcePath = @"C:\src\part.ipt", DisplayName = "Manual" };

        var candidate = AutomationWorkerService.CreateCandidate(job, null);

        Assert.Equal(job.SourcePath, candidate.FullPath);
        Assert.Equal("Manual", candidate.DisplayName);
    }
}
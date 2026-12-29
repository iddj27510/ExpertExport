using System.Collections.Generic;
using InventorExport.Engines;
using Xunit;

namespace InventorExport.Engines.Tests;

public sealed class CandidateCollectionResultTests
{
    [Fact]
    public void ConstructorSnapshotsCandidateAndIssueLists()
    {
        var candidate = new ExportCandidate { FullPath = "Part.ipt" };
        var candidates = new List<ExportCandidate> { candidate };
        var issues = new List<CandidateCollectionIssue>
        {
            new("Other.step", "Unsupported file.")
        };
        var decision = new SmartSourceDecision { SourceMode = SourceMode.ActiveDocument, DocumentPath = "Part.ipt" };

        var result = new CandidateCollectionResult(candidates, issues, scannedFiles: 4, decision);
        candidates.Clear();
        issues.Clear();

        Assert.Same(candidate, Assert.Single(result.Candidates));
        Assert.Equal("Unsupported file.", Assert.Single(result.Issues).Message);
        Assert.Equal(4, result.ScannedFiles);
        Assert.Same(decision, result.Decision);
    }

    [Fact]
    public void EmptyResultHasEmptyReadOnlyListsAndNoDecision()
    {
        var result = new CandidateCollectionResult(
            new List<ExportCandidate>(),
            new List<CandidateCollectionIssue>(),
            scannedFiles: 0);

        Assert.Empty(result.Candidates);
        Assert.Empty(result.Issues);
        Assert.Equal(0, result.ScannedFiles);
        Assert.Null(result.Decision);
    }

    [Fact]
    public void CandidateCollectionIssuePreservesPathAndMessage()
    {
        var issue = new CandidateCollectionIssue("Part.ipt", "Message");

        Assert.Equal("Part.ipt", issue.Path);
        Assert.Equal("Message", issue.Message);
    }

    [Fact]
    public void CandidateCollectionOptionsHaveSafeDefaults()
    {
        var options = new CandidateCollectionOptions();

        Assert.Equal(SourceMode.ActiveDocument, options.SourceMode);
        Assert.Equal(string.Empty, options.SourceFolder);
        Assert.False(options.IncludeSubfolders);
        Assert.False(options.IncludeAssemblies);
        Assert.True(options.MaxDepth > 0);
        Assert.Null(options.Scope);
    }
}

using System;
using System.IO;
using InventorExport.Engines;
using Xunit;

namespace InventorExport.Engines.Tests;

public sealed class OutputLayoutPlannerTests
{
    [Fact]
    public void FlatReturnsRoot()
    {
        var candidate = new ExportCandidate { FullPath = @"C:\src\part.ipt", ScopeRoot = @"C:\src" };

        Assert.Equal(Path.GetFullPath(@"C:\out"), OutputLayoutPlanner.Resolve(@"C:\out", candidate, OutputLayoutMode.Flat));
    }

    [Fact]
    public void MirrorSourceFoldersPreservesRelativeDirectory()
    {
        var candidate = new ExportCandidate { FullPath = @"C:\src\sheets\part.ipt", ScopeRoot = @"C:\src" };

        var resolved = OutputLayoutPlanner.Resolve(@"C:\out", candidate, OutputLayoutMode.MirrorSourceFolders);

        Assert.Equal(Path.GetFullPath(@"C:\out\sheets"), resolved);
    }

    [Fact]
    public void PerAssemblyFolderUsesParentAssemblyName()
    {
        var candidate = new ExportCandidate
        {
            FullPath = @"C:\src\part.ipt",
            ParentAssemblyPath = @"C:\src\main.iam"
        };

        var resolved = OutputLayoutPlanner.Resolve(@"C:\out", candidate, OutputLayoutMode.PerAssemblyFolder);

        Assert.Equal(Path.GetFullPath(@"C:\out\main"), resolved);
    }

    [Fact]
    public void ExternalSourceFallsBackToRootInMirrorMode()
    {
        var candidate = new ExportCandidate { FullPath = @"D:\external\part.ipt", ScopeRoot = @"C:\src" };

        var resolved = OutputLayoutPlanner.Resolve(@"C:\out", candidate, OutputLayoutMode.MirrorSourceFolders);

        Assert.Equal(Path.GetFullPath(@"C:\out"), resolved);
    }

    [Fact]
    public void MirrorFileDirectlyUnderScopeReturnsRoot()
    {
        var candidate = new ExportCandidate { FullPath = @"C:\src\part.ipt", ScopeRoot = @"C:\src" };

        Assert.Equal(Path.GetFullPath(@"C:\out"), OutputLayoutPlanner.Resolve(@"C:\out", candidate, OutputLayoutMode.MirrorSourceFolders));
    }

    [Fact]
    public void PerAssemblyFolderWithoutParentReturnsRoot()
    {
        var candidate = new ExportCandidate { FullPath = @"C:\src\part.ipt" };

        Assert.Equal(Path.GetFullPath(@"C:\out"), OutputLayoutPlanner.Resolve(@"C:\out", candidate, OutputLayoutMode.PerAssemblyFolder));
    }

    [Fact]
    public void UnknownLayoutModeReturnsRoot()
    {
        var candidate = new ExportCandidate { FullPath = @"C:\src\part.ipt", ScopeRoot = @"C:\src" };

        Assert.Equal(Path.GetFullPath(@"C:\out"), OutputLayoutPlanner.Resolve(@"C:\out", candidate, (OutputLayoutMode)999));
    }

    [Fact]
    public void QuotedOutputRootIsTrimmed()
    {
        var candidate = new ExportCandidate { FullPath = @"C:\src\part.ipt" };

        Assert.Equal(Path.GetFullPath(@"C:\out"), OutputLayoutPlanner.Resolve(" \"C:\\out\" ", candidate, OutputLayoutMode.Flat));
    }

    [Fact]
    public void EmptyOutputRootThrowsArgumentException()
    {
        var candidate = new ExportCandidate();

        Assert.Throws<ArgumentException>(() => OutputLayoutPlanner.Resolve(" ", candidate, OutputLayoutMode.Flat));
    }

    [Fact]
    public void NullCandidateThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => OutputLayoutPlanner.Resolve("out", null!, OutputLayoutMode.Flat));
    }

    [Fact]
    public void MirrorSourcePathTraversalCannotEscapeOutputRoot()
    {
        var root = Path.Combine(Path.GetTempPath(), "ExpertExport-Layout-" + Guid.NewGuid().ToString("N"));
        var candidate = new ExportCandidate
        {
            ScopeRoot = root,
            FullPath = Path.Combine(root, "nested", "..", "..", "escape.ipt")
        };

        var resolved = OutputLayoutPlanner.Resolve(root, candidate, OutputLayoutMode.MirrorSourceFolders);

        Assert.Equal(Path.GetFullPath(root), resolved);
    }
}

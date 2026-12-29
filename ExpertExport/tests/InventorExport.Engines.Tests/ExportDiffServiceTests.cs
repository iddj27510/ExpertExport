using System;
using System.IO;
using InventorExport.Engines;
using Xunit;

namespace InventorExport.Engines.Tests;

public sealed class ExportDiffServiceTests
{
    [Fact]
    public void MissingOutputIsNew()
    {
        var root = CreateRoot();
        try
        {
            var source = Path.Combine(root, "part.ipt");
            var output = Path.Combine(root, "part.dxf");
            File.WriteAllText(source, "source");

            Assert.Equal(ExportDiffKind.New, ExportDiffService.Classify(source, output));
        }
        finally { Directory.Delete(root, true); }
    }

    [Fact]
    public void NewerOutputIsUnchanged()
    {
        var root = CreateRoot();
        try
        {
            var source = Path.Combine(root, "part.ipt");
            var output = Path.Combine(root, "part.dxf");
            File.WriteAllText(source, "source");
            File.WriteAllText(output, "output");
            File.SetLastWriteTimeUtc(source, DateTime.UtcNow.AddMinutes(-10));
            File.SetLastWriteTimeUtc(output, DateTime.UtcNow);

            Assert.Equal(ExportDiffKind.Unchanged, ExportDiffService.Classify(source, output));
        }
        finally { Directory.Delete(root, true); }
    }

    [Fact]
    public void NewerSourceIsSourceNewer()
    {
        var root = CreateRoot();
        try
        {
            var source = Path.Combine(root, "part.ipt");
            var output = Path.Combine(root, "part.dxf");
            File.WriteAllText(source, "source");
            File.WriteAllText(output, "output");
            File.SetLastWriteTimeUtc(source, DateTime.UtcNow);
            File.SetLastWriteTimeUtc(output, DateTime.UtcNow.AddMinutes(-10));

            Assert.Equal(ExportDiffKind.SourceNewer, ExportDiffService.Classify(source, output));
        }
        finally { Directory.Delete(root, true); }
    }

    [Fact]
    public void EqualTimestampsAreUnchanged()
    {
        var root = CreateRoot();
        try
        {
            var source = Path.Combine(root, "part.ipt");
            var output = Path.Combine(root, "part.dxf");
            File.WriteAllText(source, "source");
            File.WriteAllText(output, "output");
            var timestamp = DateTime.UtcNow;
            File.SetLastWriteTimeUtc(source, timestamp);
            File.SetLastWriteTimeUtc(output, timestamp);

            Assert.Equal(ExportDiffKind.Unchanged, ExportDiffService.Classify(source, output));
        }
        finally { Directory.Delete(root, true); }
    }

    [Theory]
    [InlineData(null, "output.dxf")]
    [InlineData("", "output.dxf")]
    [InlineData("source.ipt", null)]
    [InlineData("source.ipt", "")]
    [InlineData(" ", "output.dxf")]
    [InlineData("source.ipt", " ")]
    public void EmptyPathsAreUnknown(string? source, string? output)
    {
        Assert.Equal(ExportDiffKind.Unknown, ExportDiffService.Classify(source!, output!));
    }

    [Fact]
    public void MissingSourceWithExistingOutputIsUnknown()
    {
        var root = CreateRoot();
        try
        {
            var source = Path.Combine(root, "missing.ipt");
            var output = Path.Combine(root, "part.dxf");
            File.WriteAllText(output, "output");

            Assert.Equal(ExportDiffKind.Unknown, ExportDiffService.Classify(source, output));
        }
        finally { Directory.Delete(root, true); }
    }

    [Theory]
    [InlineData(ExportDiffKind.Unknown, "UNKNOWN")]
    [InlineData(ExportDiffKind.New, "NEW")]
    [InlineData(ExportDiffKind.Unchanged, "UNCHANGED")]
    [InlineData(ExportDiffKind.SourceNewer, "SOURCE_NEWER")]
    [InlineData((ExportDiffKind)999, "UNKNOWN")]
    public void DescribeReturnsStableTokens(ExportDiffKind kind, string expected)
    {
        Assert.Equal(expected, ExportDiffService.Describe(kind));
    }

    private static string CreateRoot()
    {
        var root = Path.Combine(Path.GetTempPath(), "ExpertExport-Diff-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        return root;
    }
}

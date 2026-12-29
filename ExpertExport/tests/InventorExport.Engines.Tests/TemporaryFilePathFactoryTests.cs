using System;
using System.IO;
using InventorExport.Core.Platform;
using Xunit;

namespace InventorExport.Engines.Tests;

public sealed class TemporaryFilePathFactoryTests
{
    [Fact]
    public void CreatedPathUsesRequestedDirectoryAndExtension()
    {
        var root = Path.Combine(Path.GetTempPath(), "ExpertExport-test-" + Guid.NewGuid().ToString("N"));

        var path = TemporaryFilePathFactory.CreatePath("export-", ".dxf", root);

        Assert.Equal(Path.GetFullPath(root), Path.GetFullPath(Path.GetDirectoryName(path)!));
        Assert.StartsWith("export-", Path.GetFileName(path), StringComparison.Ordinal);
        Assert.EndsWith(".dxf", path, StringComparison.Ordinal);
    }

    [Fact]
    public void CreatedPathsAreUnique()
    {
        var first = TemporaryFilePathFactory.CreatePath("export-", ".step");
        var second = TemporaryFilePathFactory.CreatePath("export-", ".step");

        Assert.NotEqual(first, second);
    }

    [Theory]
    [InlineData("../escape-")]
    [InlineData("..\\escape-")]
    [InlineData("folder/escape-")]
    [InlineData("folder\\escape-")]
    public void PrefixCannotIntroducePathTraversal(string prefix)
    {
        Assert.Throws<ArgumentException>(() => TemporaryFilePathFactory.CreatePath(prefix, ".step"));
    }

    [Theory]
    [InlineData("")]
    [InlineData(".")]
    [InlineData("step")]
    [InlineData("../step")]
    public void InvalidExtensionIsRejected(string extension)
    {
        Assert.Throws<ArgumentException>(() => TemporaryFilePathFactory.CreatePath("export-", extension));
    }

    [Fact]
    public void CreateEmptyFileCreatesFileExclusively()
    {
        var root = Path.Combine(Path.GetTempPath(), "ExpertExport-test-" + Guid.NewGuid().ToString("N"));
        try
        {
            var path = TemporaryFilePathFactory.CreateEmptyFile("export-", ".pdf", root);

            Assert.True(File.Exists(path));
            Assert.Equal(0, new FileInfo(path).Length);
        }
        finally
        {
            if (Directory.Exists(root)) Directory.Delete(root, true);
        }
    }
}

using System;
using System.IO;
using InventorExport.Core.Platform;
using Xunit;

namespace InventorExport.Engines.Tests;

public sealed class PortablePathTests
{
    [Theory]
    [InlineData(@"C:\folder\file.ipt", true)]
    [InlineData("C:/folder/file.ipt", true)]
    [InlineData(@"\\server\share\file.ipt", true)]
    [InlineData(@"\folder\file.ipt", false)]
    [InlineData("/folder/file.ipt", false)]
    [InlineData("C:relative.ipt", false)]
    [InlineData("1:/folder/file.ipt", false)]
    [InlineData("", false)]
    [InlineData(null, false)]
    public void LooksWindowsRecognizesOnlyDriveRootedOrUncPaths(string? path, bool expected)
    {
        Assert.Equal(expected, PortablePath.LooksWindows(path));
    }

    [Fact]
    public void ForHostConvertsWindowsSeparatorsToHostSeparator()
    {
        var path = @"C:\folder/file.ipt";
        var expected = path.Replace('\\', Path.DirectorySeparatorChar).Replace('/', Path.DirectorySeparatorChar);

        Assert.Equal(expected, PortablePath.ForHost(path));
    }

    [Theory]
    [InlineData(@"C:\folder\Part.ipt", "Part")]
    [InlineData("C:/folder/Assembly.iam", "Assembly")]
    [InlineData(@"\\server\share\Drawing.idw", "Drawing")]
    public void GetFileNameWithoutExtensionHandlesWindowsPaths(string path, string expected)
    {
        Assert.Equal(expected, PortablePath.GetFileNameWithoutExtension(path));
    }

    [Theory]
    [InlineData(@"C:\folder\Part.ipt", @"C:\folder")]
    [InlineData("C:/folder/Part.ipt", "C:/folder")]
    [InlineData(@"\\server\share\Part.ipt", @"\\server\share")]
    public void GetDirectoryNameHandlesWindowsPaths(string path, string expected)
    {
        Assert.Equal(expected, PortablePath.GetDirectoryName(path));
    }

    [Fact]
    public void GetRelativePathReturnsContainedHostPath()
    {
        var root = Path.Combine(Path.GetTempPath(), "ExpertExport-RelativeRoot");
        var path = Path.Combine(root, "sub", "Part.ipt");

        Assert.Equal(Path.Combine("sub", "Part.ipt"), PortablePath.GetRelativePath(root, path));
        Assert.Equal(string.Empty, PortablePath.GetRelativePath(root, root));
    }

    [Fact]
    public void GetRelativePathRejectsPathOutsideRoot()
    {
        var root = Path.Combine(Path.GetTempPath(), "ExpertExport-RelativeRoot");
        var outside = Path.Combine(Path.GetTempPath(), "ExpertExport-RelativeOther", "Part.ipt");

        Assert.Throws<ArgumentException>(() => PortablePath.GetRelativePath(root, outside));
    }

    [Fact]
    public void GetDirectoryNameUsesHostSemanticsForNonWindowsPath()
    {
        var path = Path.Combine("folder", "Part.ipt");

        Assert.Equal("folder", PortablePath.GetDirectoryName(path));
    }

    [Fact]
    public void GetDirectoryNameUsesHostSemanticsForDriveRelativePath()
    {
        const string path = "C:Part.ipt";

        Assert.Equal(Path.GetDirectoryName(path) ?? string.Empty, PortablePath.GetDirectoryName(path));
    }
}

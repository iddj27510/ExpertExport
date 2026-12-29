using System;
using System.Diagnostics;
using System.IO;
using InventorExport.Core.Platform;
using Xunit;

namespace InventorExport.Engines.Tests;

public sealed class SafePathTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), "ExpertExport-SafePath-" + Guid.NewGuid().ToString("N"));

    public SafePathTests() => Directory.CreateDirectory(_root);

    [Fact]
    public void ResolveWithinRootAcceptsNestedPath()
    {
        var candidate = Path.Combine(_root, "nested", "part.step");

        var resolved = SafePath.ResolveWithinRoot(_root, candidate);

        Assert.Equal(Path.GetFullPath(candidate), resolved);
    }

    [Fact]
    public void ResolveWithinRootRejectsTraversal()
    {
        var candidate = Path.Combine(_root, "..", "escape", "part.step");

        Assert.Throws<InvalidOperationException>(() => SafePath.ResolveWithinRoot(_root, candidate));
    }

    [Fact]
    public void ResolveWithinRootLexicallyAcceptsNestedPathWithoutRequiringItToExist()
    {
        var candidate = Path.Combine(_root, "missing", "part.step");

        var resolved = SafePath.ResolveWithinRootLexically(_root, candidate);

        Assert.Equal(Path.GetFullPath(candidate), resolved);
        Assert.False(File.Exists(candidate));
    }

    [Fact]
    public void ResolveWithinRootLexicallyRejectsTraversal()
    {
        var candidate = Path.Combine(_root, "..", "escape", "part.step");

        Assert.Throws<InvalidOperationException>(() => SafePath.ResolveWithinRootLexically(_root, candidate));
    }

    [Fact]
    public void ResolveWithinRootRejectsSiblingFolderWithCommonPrefix()
    {
        var candidate = Path.Combine(_root + "_outside", "part.step");

        Assert.Throws<InvalidOperationException>(() => SafePath.ResolveWithinRoot(_root, candidate));
    }

    [Fact]
    public void PrepareOutputDirectoryRejectsReparsePointRoot()
    {
        var target = Directory.CreateDirectory(Path.Combine(_root, "target")).FullName;
        var link = Path.Combine(_root, "linked-output");
        CreateDirectoryLink(link, target);
        try
        {
            Assert.Throws<InvalidOperationException>(() => FileAccessPolicy.PrepareOutputDirectory(link));
        }
        finally
        {
            if (Directory.Exists(link)) Directory.Delete(link);
        }
    }

    [Fact]
    public void ValidateExistingFileRejectsReparsePointInPath()
    {
        var target = Directory.CreateDirectory(Path.Combine(_root, "target")).FullName;
        var targetFile = Path.Combine(target, "part.dxf");
        File.WriteAllText(targetFile, "dxf");
        var link = Path.Combine(_root, "linked-source");
        CreateDirectoryLink(link, target);
        try
        {
            Assert.Throws<InvalidOperationException>(() =>
                FileAccessPolicy.ValidateExistingFile(Path.Combine(link, "part.dxf")));
        }
        finally
        {
            if (Directory.Exists(link)) Directory.Delete(link);
        }
    }

    [Fact]
    public void OpenReadRejectsExclusivelyLockedFile()
    {
        var file = Path.Combine(_root, "locked.dxf");
        File.WriteAllText(file, "dxf");
        using var locked = new FileStream(file, FileMode.Open, FileAccess.ReadWrite, FileShare.None);

        Assert.Throws<IOException>(() => FileAccessPolicy.OpenRead(file));
    }

    [Fact]
    public void ValidateExistingFileRejectsDirectory()
    {
        Assert.Throws<FileNotFoundException>(() => FileAccessPolicy.ValidateExistingFile(_root));
    }

    [Fact]
    public void EnsureDirectoryRejectsExistingFile()
    {
        var file = Path.Combine(_root, "not-a-directory");
        File.WriteAllText(file, "x");

        Assert.Throws<IOException>(() => SafePath.EnsureDirectory(file, create: true));
    }

    private static void CreateDirectoryLink(string link, string target)
    {
        if (!OperatingSystem.IsWindows())
        {
            Directory.CreateSymbolicLink(link, target);
            return;
        }

        var startInfo = new ProcessStartInfo("cmd.exe")
        {
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true
        };
        startInfo.ArgumentList.Add("/c");
        startInfo.ArgumentList.Add("mklink");
        startInfo.ArgumentList.Add("/J");
        startInfo.ArgumentList.Add(link);
        startInfo.ArgumentList.Add(target);
        using var process = Process.Start(startInfo);
        Assert.NotNull(process);
        var output = process!.StandardOutput.ReadToEnd() + process.StandardError.ReadToEnd();
        process.WaitForExit();
        Assert.True(process.ExitCode == 0, output);
    }

    public void Dispose()
    {
        try { Directory.Delete(_root, true); }
        catch (IOException) { }
        catch (UnauthorizedAccessException) { }
    }
}

using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using InventorExport.Core.Platform;
using Xunit;

namespace InventorExport.Engines.Tests;

public sealed class SafeFileEnumerationTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), "ExpertExport-SafeEnumeration-" + Guid.NewGuid().ToString("N"));

    public SafeFileEnumerationTests() => Directory.CreateDirectory(_root);

    [Fact]
    public void NonRecursiveEnumerationDoesNotEnterChildDirectories()
    {
        var child = Directory.CreateDirectory(Path.Combine(_root, "child")).FullName;
        var top = Path.Combine(_root, "Top.ipt");
        var nested = Path.Combine(child, "Nested.ipt");
        File.WriteAllText(top, "x");
        File.WriteAllText(nested, "x");

        var files = SafeFileEnumeration.EnumerateFiles(_root, "*.ipt", false).ToArray();

        Assert.Equal(new[] { top }, files);
    }

    [Fact]
    public void RecursiveEnumerationSkipsReparsePointLoops()
    {
        var child = Directory.CreateDirectory(Path.Combine(_root, "child")).FullName;
        var nested = Path.Combine(child, "Nested.ipt");
        File.WriteAllText(nested, "x");
        var link = Path.Combine(_root, "loop");
        CreateDirectoryLink(link, _root);
        try
        {
            var files = SafeFileEnumeration.EnumerateFiles(_root, "*.ipt", true).ToArray();

            Assert.Equal(new[] { nested }, files);
        }
        finally
        {
            if (Directory.Exists(link)) Directory.Delete(link);
        }
    }

    [Fact]
    public void RecursiveEnumerationSkipsReparsePointFiles()
    {
        var target = Path.Combine(_root, "Target.ipt");
        var link = Path.Combine(_root, "Linked.ipt");
        File.WriteAllText(target, "x");
        try
        {
            File.CreateSymbolicLink(link, target);
        }
        catch (UnauthorizedAccessException)
        {
            // Windows can deny symlink creation without Developer Mode or elevation.
            return;
        }

        var files = SafeFileEnumeration.EnumerateFiles(_root, "*.ipt", true).ToArray();

        Assert.Equal(new[] { target }, files);
    }

    [Fact]
    public void RecursiveEnumerationSkipsOldVersionsCaseInsensitively()
    {
        var oldVersions = Directory.CreateDirectory(Path.Combine(_root, "OldVersions")).FullName;
        var keep = Directory.CreateDirectory(Path.Combine(_root, "Keep")).FullName;
        var skipped = Path.Combine(oldVersions, "Skipped.ipt");
        var kept = Path.Combine(keep, "Kept.ipt");
        File.WriteAllText(skipped, "x");
        File.WriteAllText(kept, "x");

        var files = SafeFileEnumeration.EnumerateFiles(_root, "*.ipt", true).ToArray();

        Assert.Equal(new[] { kept }, files);
    }

    [Fact]
    public void OldVersionsRootIsNeverScanned()
    {
        var oldVersions = Directory.CreateDirectory(Path.Combine(_root, "oldversions")).FullName;
        File.WriteAllText(Path.Combine(oldVersions, "Skipped.ipt"), "x");

        var files = SafeFileEnumeration.EnumerateFiles(oldVersions, "*.ipt", true).ToArray();

        Assert.Empty(files);
    }


    [Theory]
    [InlineData("Backup")]
    [InlineData("backup_2026")]
    [InlineData("daily_backup")]
    [InlineData("Temp")]
    [InlineData("tmp_old")]
    [InlineData("~scratch")]
    public void RecursiveEnumerationDoesNotApplyProjectOnlyExclusions(string directoryName)
    {
        var included = Directory.CreateDirectory(Path.Combine(_root, directoryName)).FullName;
        var keep = Directory.CreateDirectory(Path.Combine(_root, "Keep")).FullName;
        var includedFile = Path.Combine(included, "Included.ipt");
        var kept = Path.Combine(keep, "Kept.ipt");
        File.WriteAllText(includedFile, "x");
        File.WriteAllText(kept, "x");

        var files = SafeFileEnumeration.EnumerateFiles(_root, "*.ipt", true).ToArray();

        Assert.Equal(2, files.Length);
        Assert.Contains(includedFile, files);
        Assert.Contains(kept, files);
    }

    [Fact]
    public void TempNamedRootCanStillBeScanned()
    {
        var root = Directory.CreateDirectory(Path.Combine(_root, "temp")).FullName;
        var file = Path.Combine(root, "Kept.ipt");
        File.WriteAllText(file, "x");

        var files = SafeFileEnumeration.EnumerateFiles(root, "*.ipt", true).ToArray();

        Assert.Equal(new[] { file }, files);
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

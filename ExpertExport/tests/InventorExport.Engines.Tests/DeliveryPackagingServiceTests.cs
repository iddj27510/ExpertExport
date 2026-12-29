using System;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Linq;
using InventorExport.Engines;
using Xunit;

namespace InventorExport.Engines.Tests;

public sealed class DeliveryPackagingServiceTests
{
    [Fact]
    public void CreateZipHonorsCompressionMode()
    {
        var root = Path.Combine(Path.GetTempPath(), "ExpertExport-Delivery-Compression-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        try
        {
            var content = new string('A', 200_000);
            var optimalFolder = Path.Combine(root, "optimal");
            var noneFolder = Path.Combine(root, "none");
            Directory.CreateDirectory(optimalFolder);
            Directory.CreateDirectory(noneFolder);
            var optimalOutput = Path.Combine(optimalFolder, "Part.dxf");
            var noneOutput = Path.Combine(noneFolder, "Part.dxf");
            File.WriteAllText(optimalOutput, content);
            File.WriteAllText(noneOutput, content);
            var service = new DeliveryPackagingService();

            var optimal = service.CreateZip(new[] { optimalOutput }, optimalFolder, "Test", ZipCompressionMode.Optimal);
            var none = service.CreateZip(new[] { noneOutput }, noneFolder, "Test", ZipCompressionMode.None);

            Assert.True(new FileInfo(none).Length > new FileInfo(optimal).Length);
        }
        finally { Directory.Delete(root, true); }
    }

    [Fact]
    public void CreateZip_ContainsAllCompletedOutputs()
    {
        var root = Path.Combine(Path.GetTempPath(), "ExpertExport-Delivery-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        try
        {
            var first = Path.Combine(root, "PartA.dxf");
            var second = Path.Combine(root, "PartB.step");
            File.WriteAllText(first, "dxf");
            File.WriteAllText(second, "step");

            var package = new DeliveryPackagingService().CreateZip(new[] { first, second }, root, "Test Package");

            using var archive = ZipFile.OpenRead(package);
            Assert.Equal(new[] { "PartA.dxf", "PartB.step" }, archive.Entries.Select(entry => entry.FullName).OrderBy(name => name).ToArray());
        }
        finally { Directory.Delete(root, true); }
    }

    [Fact]
    public void CreateZip_PreservesRelativePathsAndDuplicateFileNames()
    {
        var root = Path.Combine(Path.GetTempPath(), "ExpertExport-Delivery-Relative-" + Guid.NewGuid().ToString("N"));
        var outputRoot = Path.Combine(root, "output");
        Directory.CreateDirectory(Path.Combine(outputRoot, "NestedA"));
        Directory.CreateDirectory(Path.Combine(outputRoot, "NestedB"));
        try
        {
            var first = Path.Combine(outputRoot, "NestedA", "Part.dxf");
            var second = Path.Combine(outputRoot, "NestedB", "Part.dxf");
            File.WriteAllText(first, "first");
            File.WriteAllText(second, "second");

            var package = new DeliveryPackagingService().CreateZip(new[] { first, second }, outputRoot, "Test");

            using var archive = ZipFile.OpenRead(package);
            Assert.Equal(
                new[] { "NestedA/Part.dxf", "NestedB/Part.dxf" },
                archive.Entries.Select(entry => entry.FullName).OrderBy(name => name).ToArray());
            using var firstReader = new StreamReader(archive.GetEntry("NestedA/Part.dxf")!.Open());
            using var secondReader = new StreamReader(archive.GetEntry("NestedB/Part.dxf")!.Open());
            Assert.Equal("first", firstReader.ReadToEnd());
            Assert.Equal("second", secondReader.ReadToEnd());
        }
        finally { Directory.Delete(root, true); }
    }

    [Fact]
    public void CreateZip_RejectsFileOutsideOutputRoot()
    {
        var root = Path.Combine(Path.GetTempPath(), "ExpertExport-Delivery-Outside-" + Guid.NewGuid().ToString("N"));
        var outputRoot = Path.Combine(root, "output");
        Directory.CreateDirectory(outputRoot);
        Directory.CreateDirectory(Path.Combine(root, "outside"));
        try
        {
            var outside = Path.Combine(root, "outside", "Part.dxf");
            File.WriteAllText(outside, "dxf");

            var service = new DeliveryPackagingService();

            Assert.Throws<InvalidOperationException>(() => service.CreateZip(new[] { outside }, outputRoot, "Test"));
            Assert.Throws<InvalidOperationException>(() => service.CreateZip(
                new[] { Path.Combine(outputRoot, "..", "outside", "Part.dxf") }, outputRoot, "Test"));
        }
        finally { Directory.Delete(root, true); }
    }

    [Fact]
    public void CreateZipRejectsReparsePointSourcePath()
    {
        var root = Path.Combine(Path.GetTempPath(), "ExpertExport-Delivery-Reparse-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        try
        {
            var target = Directory.CreateDirectory(Path.Combine(root, "target")).FullName;
            File.WriteAllText(Path.Combine(target, "Part.dxf"), "dxf");
            var link = Path.Combine(root, "linked-source");
            CreateDirectoryLink(link, target);
            try
            {
                var service = new DeliveryPackagingService();

                Assert.Throws<InvalidOperationException>(() => service.CreateZip(
                    new[] { Path.Combine(link, "Part.dxf") }, root, "Test"));
            }
            finally
            {
                if (Directory.Exists(link)) Directory.Delete(link);
            }
        }
        finally { Directory.Delete(root, true); }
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
}

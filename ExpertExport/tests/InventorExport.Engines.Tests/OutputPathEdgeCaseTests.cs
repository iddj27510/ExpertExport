using System;
using System.Diagnostics;
using System.IO;
using InventorExport.Engines;
using Xunit;

namespace InventorExport.Engines.Tests;

public sealed class OutputPathEdgeCaseTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), "ExpertExport_OutputPathEdgeCases_" + Guid.NewGuid().ToString("N"));

    public OutputPathEdgeCaseTests()
    {
        Directory.CreateDirectory(_root);
    }

    [Fact]
    public void MissingOutputFolderIsCreatedWhenPlannerIsAllowedToCreateIt()
    {
        var output = Path.Combine(_root, "missing", "nested");
        var context = new DocumentTemplateContext("Part.ipt");

        var path = new OutputPathPlanner().Reserve(context, output, "{doc:Name}", ExportFormat.Dxf,
            CollisionMode.Version, new System.Collections.Generic.HashSet<string>(StringComparer.OrdinalIgnoreCase));

        Assert.Equal(Path.Combine(output, "Part.dxf"), path);
        Assert.True(Directory.Exists(output));
    }

    [Fact]
    public void OutputFolderPathThatIsAFileFailsClearly()
    {
        var outputFile = Path.Combine(_root, "not-a-folder");
        File.WriteAllText(outputFile, "x");
        var context = new DocumentTemplateContext("Part.ipt");

        Assert.Throws<IOException>(() => new OutputPathPlanner().Reserve(context, outputFile, "{doc:Name}",
            ExportFormat.Dxf, CollisionMode.Version,
            new System.Collections.Generic.HashSet<string>(StringComparer.OrdinalIgnoreCase)));
    }

    [Fact]
    public void ExistingReadOnlyFileIsVersionedInsteadOfOverwritten()
    {
        var output = Path.Combine(_root, "output");
        Directory.CreateDirectory(output);
        var existing = Path.Combine(output, "Part.dxf");
        File.WriteAllText(existing, "original");
        File.SetAttributes(existing, FileAttributes.ReadOnly);
        try
        {
            var context = new DocumentTemplateContext("Part.ipt");
            var path = new OutputPathPlanner().Reserve(context, output, "{doc:Name}", ExportFormat.Dxf,
                CollisionMode.Version, new System.Collections.Generic.HashSet<string>(StringComparer.OrdinalIgnoreCase));

            Assert.Equal(Path.Combine(output, "Part_v0001.dxf"), path);
            Assert.Equal("original", File.ReadAllText(existing));
        }
        finally
        {
            File.SetAttributes(existing, FileAttributes.Normal);
        }
    }

    [Fact]
    public void ExistingLockedFileIsVersionedInsteadOfOverwritten()
    {
        var output = Path.Combine(_root, "output");
        Directory.CreateDirectory(output);
        var existing = Path.Combine(output, "Part.dxf");
        File.WriteAllText(existing, "original");
        using var lockStream = new FileStream(existing, FileMode.Open, FileAccess.ReadWrite, FileShare.None);
        var context = new DocumentTemplateContext("Part.ipt");

        var path = new OutputPathPlanner().Reserve(context, output, "{doc:Name}", ExportFormat.Dxf,
            CollisionMode.Version, new System.Collections.Generic.HashSet<string>(StringComparer.OrdinalIgnoreCase));

        Assert.Equal(Path.Combine(output, "Part_v0001.dxf"), path);
        Assert.Equal(8, lockStream.Length);
    }

    [Fact]
    public void CaseInsensitiveExistingCollisionIsVersioned()
    {
        var output = Path.Combine(_root, "output");
        Directory.CreateDirectory(output);
        var existing = Path.Combine(output, "Part.dxf");
        File.WriteAllText(existing, "original");
        var context = new DocumentTemplateContext("part.ipt");

        var path = new OutputPathPlanner().Reserve(context, output, "{doc:Name}", ExportFormat.Dxf,
            CollisionMode.Version, new System.Collections.Generic.HashSet<string>(StringComparer.OrdinalIgnoreCase));

        Assert.Equal(Path.Combine(output, "part_v0001.dxf"), path);
        Assert.Equal("original", File.ReadAllText(existing));
    }

    [Fact]
    public void UnicodeAndDiacriticsArePreservedInOutputPath()
    {
        var output = Path.Combine(_root, "Izlaz_čćžšđ_Ж");
        var context = new DocumentTemplateContext("Nosač_Ж_čćžšđ.ipt");
        var reserved = new System.Collections.Generic.HashSet<string>(StringComparer.OrdinalIgnoreCase);

        var path = new OutputPathPlanner().Reserve(context, output, "{doc:Name}", ExportFormat.Dxf,
            CollisionMode.Version, reserved);

        Assert.Equal(Path.Combine(output, "Nosač_Ж_čćžšđ.dxf"), path);
        Assert.True(Directory.Exists(output));
    }

    [Theory]
    [InlineData("../escape")]
    [InlineData("..\\escape")]
    [InlineData("/absolute/escape")]
    [InlineData("C:\\absolute\\escape")]
    public void FilenameTemplateCannotEscapeOutputFolder(string template)
    {
        var output = Path.Combine(_root, "output");
        var context = new DocumentTemplateContext("Part.ipt");

        var path = new OutputPathPlanner().Reserve(context, output, template, ExportFormat.Dxf,
            CollisionMode.Version, new System.Collections.Generic.HashSet<string>(StringComparer.OrdinalIgnoreCase));

        var rootPrefix = Path.GetFullPath(output + Path.DirectorySeparatorChar);
        Assert.StartsWith(rootPrefix, Path.GetFullPath(path!), StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void OutputFolderReparsePointIsRejected()
    {
        var target = Directory.CreateDirectory(Path.Combine(_root, "target")).FullName;
        var linkedOutput = Path.Combine(_root, "linked-output");
        CreateDirectoryLink(linkedOutput, target);
        try
        {
            var context = new DocumentTemplateContext("Part.ipt");

            Assert.Throws<InvalidOperationException>(() => new OutputPathPlanner().Reserve(
                context, linkedOutput, "{doc:Name}", ExportFormat.Dxf, CollisionMode.Version,
                new System.Collections.Generic.HashSet<string>(StringComparer.OrdinalIgnoreCase)));
        }
        finally
        {
            if (Directory.Exists(linkedOutput)) Directory.Delete(linkedOutput);
        }
    }

    [Fact]
    public void InvalidOutputFolderFailsClearly()
    {
        var context = new DocumentTemplateContext("Part.ipt");

        Assert.ThrowsAny<ArgumentException>(() => new OutputPathPlanner().Reserve(context, "bad\0path", "{doc:Name}",
            ExportFormat.Dxf, CollisionMode.Version,
            new System.Collections.Generic.HashSet<string>(StringComparer.OrdinalIgnoreCase)));
    }

    [Fact]
    public void VersioningFillsFirstReservedGap()
    {
        var output = Path.Combine(_root, "output");
        var reserved = new System.Collections.Generic.HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            Path.Combine(output, "Part.dxf"),
            Path.Combine(output, "Part_v0001.dxf"),
            Path.Combine(output, "Part_v0003.dxf")
        };

        var path = new OutputPathPlanner().Reserve(new DocumentTemplateContext("Part.ipt"), output,
            "{doc:Name}", ExportFormat.Dxf, CollisionMode.Version, reserved);

        Assert.Equal(Path.Combine(output, "Part_v0002.dxf"), path);
    }

    [Fact]
    public void VersionedOutputAlsoRemainsInsideOutputFolder()
    {
        var output = Path.Combine(_root, "output");
        Directory.CreateDirectory(output);
        File.WriteAllText(Path.Combine(output, "Part.dxf"), "existing");
        var context = new DocumentTemplateContext("Part.ipt");

        var path = new OutputPathPlanner().Reserve(context, output, "{doc:Name}", ExportFormat.Dxf,
            CollisionMode.Version, new System.Collections.Generic.HashSet<string>(StringComparer.OrdinalIgnoreCase));

        Assert.Equal(Path.Combine(output, "Part_v0001.dxf"), path);
    }

    [Theory]
    [InlineData("CON.ipt", "_CON")]
    [InlineData("nul.ipt", "_nul")]
    [InlineData("COM1.ipt", "_COM1")]
    [InlineData("lpt9.ipt", "_lpt9")]
    public void ReservedNamesWithExtensionsAreSanitized(string documentName, string expected)
    {
        var context = new DocumentTemplateContext(documentName);
        var result = new FilenameTemplateEngine().ResolveWithDiagnostics("{doc:Name}", context);

        Assert.Equal(expected, result.FileName);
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
        if (Directory.Exists(_root))
            Directory.Delete(_root, recursive: true);
    }
}

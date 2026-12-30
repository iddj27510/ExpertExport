using System;
using System.IO;
using System.Threading;
using InventorExport.Engines;
using Xunit;

namespace InventorExport.Engines.Tests;

public sealed class ExportFileTransactionTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), "ExpertExport_TransactionTests_" + Guid.NewGuid().ToString("N"));

    public ExportFileTransactionTests() => Directory.CreateDirectory(_root);

    [Fact]
    public void ValidateOutputPathAcceptsReservedFileInsideOutputFolder()
    {
        var output = Path.Combine(_root, "nested", "part.step");
        var request = new ExportRequest { OutputFolder = _root, OutputPath = output };

        var result = ExportFileTransaction.ValidateOutputPath(request, ExportFormat.Step, "STEP", out var finalPath);

        Assert.True(result.Success);
        Assert.Equal(Path.GetFullPath(output), finalPath);
    }

    [Theory]
    [InlineData("part.dxf", ExportFormat.Step)]
    [InlineData("part.step", ExportFormat.Pdf)]
    [InlineData("part.pdf", ExportFormat.Dxf)]
    public void ValidateOutputPathRejectsWrongExtension(string fileName, ExportFormat format)
    {
        var request = new ExportRequest
        {
            OutputFolder = _root,
            OutputPath = Path.Combine(_root, fileName)
        };

        var result = ExportFileTransaction.ValidateOutputPath(request, format, format.ToString(), out _);

        Assert.False(result.Success);
        Assert.Equal("E_OUTPUT_PATH", result.ErrorCode);
    }

    [Fact]
    public void ValidateOutputPathRejectsSiblingFolderWithCommonPrefix()
    {
        var request = new ExportRequest
        {
            OutputFolder = _root,
            OutputPath = Path.Combine(_root + "_outside", "part.step")
        };

        var result = ExportFileTransaction.ValidateOutputPath(request, ExportFormat.Step, "STEP", out _);

        Assert.False(result.Success);
        Assert.Equal("E_OUTPUT_PATH", result.ErrorCode);
    }

    [Fact]
    public void CreateStagingPathUsesOutputDirectoryAndCleanupDeletesFile()
    {
        var finalPath = Path.Combine(_root, "part.pdf");
        var staging = ExportFileTransaction.CreateStagingPath(
            finalPath, ExportFormat.Pdf, "PDF", _ => { });
        File.WriteAllText(staging.TempPath, "%PDF-1.7\n%%EOF\n");

        Assert.Equal(_root, Path.GetDirectoryName(staging.TempPath));
        Assert.False(staging.UseLongPathStaging);
        Assert.EndsWith(".pdf", staging.TempPath, StringComparison.OrdinalIgnoreCase);

        ExportFileTransaction.CleanupStagingPath(staging.TempPath, "PDF", _ => { });

        Assert.False(File.Exists(staging.TempPath));
    }

    [Theory]
    [InlineData(ExportFormat.Dxf, "0\nSECTION\n2\nENTITIES\n0\nLINE\n8\n0\n10\n0\n20\n0\n11\n1\n21\n0\n0\nENDSEC\n0\nEOF\n")]
    [InlineData(ExportFormat.Step, "ISO-10303-21;\nHEADER;\nFILE_DESCRIPTION((''),'2;1');\nFILE_SCHEMA(('AUTOMOTIVE_DESIGN'));\nENDSEC;\nDATA;\n#1=CARTESIAN_POINT('',(0,0,0));\n#2=CARTESIAN_POINT('',(10,0,0));\n#3=CARTESIAN_POINT('',(0,10,0));\n#4=CARTESIAN_POINT('',(0,0,10));\n#5=DIRECTION('',(0,0,1));\n#6=CLOSED_SHELL('',(#1,#2,#3,#4));\n#7=MANIFOLD_SOLID_BREP('model',#6);\nENDSEC;\nEND-ISO-10303-21;\n")]
    [InlineData(ExportFormat.Pdf, "%PDF-1.7\n1 0 obj\n<< /Type /Catalog >>\nendobj\ntrailer\n<< /Root 1 0 R >>\n%%EOF\n")]
    public void VerifyAndCommitMovesValidTemporaryFile(ExportFormat format, string content)
    {
        var finalPath = Path.Combine(_root, "part" + GetExtension(format));
        var tempPath = Path.Combine(_root, "temporary" + GetExtension(format));
        File.WriteAllText(tempPath, content);
        var staging = new ExportStagingPath(finalPath, tempPath, false);

        var result = ExportFileTransaction.VerifyAndCommit(
            new ExportFileVerifier(), staging, format, CancellationToken.None,
            format.ToString(), null, _ => { });

        Assert.True(result.Success, result.ErrorMessage);
        Assert.Equal(finalPath, result.OutputPath);
        Assert.True(File.Exists(finalPath));
        Assert.False(File.Exists(tempPath));
    }

    [Fact]
    public void VerifyAndCommitCopiesValidTemporaryFileForLongPathStaging()
    {
        var finalPath = Path.Combine(_root, "part.pdf");
        var tempPath = Path.Combine(_root, "temporary.pdf");
        File.WriteAllText(tempPath, "%PDF-1.7\n%%EOF\n");
        var staging = new ExportStagingPath(finalPath, tempPath, true);

        var result = ExportFileTransaction.VerifyAndCommit(
            new ExportFileVerifier(), staging, ExportFormat.Pdf, CancellationToken.None,
            "PDF", null, _ => { });

        Assert.True(result.Success, result.ErrorMessage);
        Assert.Equal(finalPath, result.OutputPath);
        Assert.True(File.Exists(finalPath));
        Assert.False(File.Exists(tempPath));
    }

    [Fact]
    public void VerifyAndCommitReturnsOutputCommitFailureWhenLongPathDestinationIsDirectory()
    {
        var finalPath = Path.Combine(_root, "part.pdf");
        var tempPath = Path.Combine(_root, "temporary.pdf");
        Directory.CreateDirectory(finalPath);
        File.WriteAllText(tempPath, "%PDF-1.7\n%%EOF\n");
        var staging = new ExportStagingPath(finalPath, tempPath, true);

        var result = ExportFileTransaction.VerifyAndCommit(
            new ExportFileVerifier(), staging, ExportFormat.Pdf, CancellationToken.None,
            "PDF", null, _ => { });

        Assert.False(result.Success);
        Assert.Equal("E_OUTPUT_COMMIT", result.ErrorCode);
        Assert.True(Directory.Exists(finalPath));
        Assert.True(File.Exists(tempPath));
    }

    [Fact]
    public void VerifyAndCommitCancelledTokenDoesNotMoveTemporaryFile()
    {
        var finalPath = Path.Combine(_root, "part.pdf");
        var tempPath = Path.Combine(_root, "temporary.pdf");
        File.WriteAllText(tempPath, "%PDF-1.7\n%%EOF\n");
        var staging = new ExportStagingPath(finalPath, tempPath, false);

        var result = ExportFileTransaction.VerifyAndCommit(
            new ExportFileVerifier(), staging, ExportFormat.Pdf, new CancellationToken(true),
            "PDF", null, _ => { });

        Assert.False(result.Success);
        Assert.Equal("E_USER_CANCEL", result.ErrorCode);
        Assert.True(File.Exists(tempPath));
        Assert.False(File.Exists(finalPath));
    }

    [Fact]
    public void VerifyAndCommitDoesNotOverwriteOutputThatAppearsDuringExport()
    {
        var finalPath = Path.Combine(_root, "part.pdf");
        var tempPath = Path.Combine(_root, "temporary.pdf");
        File.WriteAllText(tempPath, "%PDF-1.7\n%%EOF\n");
        File.WriteAllText(finalPath, "existing");
        var staging = new ExportStagingPath(finalPath, tempPath, false);

        var result = ExportFileTransaction.VerifyAndCommit(
            new ExportFileVerifier(), staging, ExportFormat.Pdf, CancellationToken.None,
            "PDF", null, _ => { });

        Assert.False(result.Success);
        Assert.Equal("E_OUTPUT_RACE", result.ErrorCode);
        Assert.Equal("existing", File.ReadAllText(finalPath));
        Assert.True(File.Exists(tempPath));
    }

    [Fact]
    public void VerifyAndCommitPreservesFailedDxfBeforeReturningFailure()
    {
        var finalPath = Path.Combine(_root, "part.dxf");
        var tempPath = Path.Combine(_root, "temporary.dxf");
        File.WriteAllText(tempPath, "invalid");
        var staging = new ExportStagingPath(finalPath, tempPath, false);
        string? preservedPath = null;

        var result = ExportFileTransaction.VerifyAndCommit(
            new ExportFileVerifier(), staging, ExportFormat.Dxf, CancellationToken.None,
            "DXF", null, _ => { }, preserveFailedTemp: path => preservedPath = path);

        Assert.False(result.Success);
        Assert.Equal("E_VERIFY_DXF", result.ErrorCode);
        Assert.Equal(tempPath, preservedPath);
        Assert.False(File.Exists(finalPath));
    }

    public void Dispose()
    {
        if (Directory.Exists(_root))
            Directory.Delete(_root, true);
    }

    private static string GetExtension(ExportFormat format) => format switch
    {
        ExportFormat.Dxf => ".dxf",
        ExportFormat.Step => ".step",
        ExportFormat.Pdf => ".pdf",
        _ => throw new ArgumentOutOfRangeException(nameof(format))
    };
}

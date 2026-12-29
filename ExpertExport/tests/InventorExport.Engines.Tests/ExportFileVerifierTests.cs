using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using InventorExport.Engines;
using Xunit;

namespace InventorExport.Engines.Tests;

public sealed class ExportFileVerifierTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), "ExpertExport_VerifierTests_" + Guid.NewGuid().ToString("N"));

    public ExportFileVerifierTests()
    {
        Directory.CreateDirectory(_root);
    }

    [Fact]
    public async Task ValidDxfPassesStructuralVerification()
    {
        var path = Path.Combine(_root, "valid.dxf");
        File.WriteAllText(path, ValidDxf);

        var result = await new ExportFileVerifier().VerifyAsync(path, ExportFormat.Dxf, CancellationToken.None);

        Assert.True(result.Success, result.ErrorMessage);
    }

    [Fact]
    public async Task CorruptDxfFailsStructuralVerification()
    {
        var path = Path.Combine(_root, "corrupt.dxf");
        File.WriteAllText(path, "0\nSECTION\n2\nENTITIES\n0\nENDSEC\n0\nEOF\n");

        var result = await new ExportFileVerifier().VerifyAsync(path, ExportFormat.Dxf, CancellationToken.None);

        Assert.False(result.Success);
        Assert.Equal("E_VERIFY_DXF", result.ErrorCode);
    }

    [Fact]
    public async Task MissingDxfFailsClearly()
    {
        var path = Path.Combine(_root, "missing.dxf");

        var result = await new ExportFileVerifier().VerifyAsync(path, ExportFormat.Dxf, CancellationToken.None);

        Assert.False(result.Success);
        Assert.Equal("E_VERIFY_MISSING", result.ErrorCode);
    }

    [Fact]
    public async Task EmptyDxfFailsClearly()
    {
        var path = Path.Combine(_root, "empty.dxf");
        File.WriteAllBytes(path, Array.Empty<byte>());

        var result = await new ExportFileVerifier().VerifyAsync(path, ExportFormat.Dxf, CancellationToken.None);

        Assert.False(result.Success);
        Assert.Equal("E_VERIFY_EMPTY", result.ErrorCode);
    }

    [Fact]
    public async Task NonFiniteDxfFailsGeometryVerification()
    {
        var path = Path.Combine(_root, "non-finite.dxf");
        File.WriteAllText(path, ValidDxf.Replace("11\n1\n21\n0", "11\nNaN\n21\n0"));

        var result = await new ExportFileVerifier().VerifyAsync(path, ExportFormat.Dxf, CancellationToken.None);

        Assert.False(result.Success);
        Assert.Equal("E_VERIFY_DXF", result.ErrorCode);
        Assert.Contains("not a finite number", result.ErrorMessage, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task DxfWithMatchingUnitPassesUnitVerification()
    {
        var path = Path.Combine(_root, "millimetres.dxf");
        File.WriteAllText(path, ValidDxfWithUnits);

        var result = await new ExportFileVerifier().VerifyAsync(path, ExportFormat.Dxf, CancellationToken.None, DocumentLengthUnit.Millimeter);

        Assert.True(result.Success, result.ErrorMessage);
    }

    [Fact]
    public async Task DxfWithMismatchedUnitFailsClearly()
    {
        var path = Path.Combine(_root, "wrong-unit.dxf");
        File.WriteAllText(path, ValidDxfWithUnits);

        var result = await new ExportFileVerifier().VerifyAsync(path, ExportFormat.Dxf, CancellationToken.None, DocumentLengthUnit.Inch);

        Assert.False(result.Success);
        Assert.Equal("E_VERIFY_DXF_UNIT", result.ErrorCode);
        Assert.Contains("Expected in", result.ErrorMessage, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("INSUNITS=4", result.ErrorMessage, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task ValidPdfPassesHeaderAndEndMarkerVerification()
    {
        var path = Path.Combine(_root, "valid.pdf");
        File.WriteAllText(path, "%PDF-1.4\n1 0 obj\n<<>>\nendobj\n%%EOF\n");

        var result = await new ExportFileVerifier().VerifyAsync(path, ExportFormat.Pdf, CancellationToken.None);

        Assert.True(result.Success, result.ErrorMessage);
    }

    [Fact]
    public async Task PdfWithInvalidHeaderFailsClearly()
    {
        var path = Path.Combine(_root, "invalid-header.pdf");
        File.WriteAllText(path, "NOTPDF-1.4\n%%EOF\n");

        var result = await new ExportFileVerifier().VerifyAsync(path, ExportFormat.Pdf, CancellationToken.None);

        Assert.False(result.Success);
        Assert.Equal("E_VERIFY_PDF", result.ErrorCode);
    }

    [Fact]
    public async Task PdfWithoutEndMarkerFailsClearly()
    {
        var path = Path.Combine(_root, "missing-eof.pdf");
        File.WriteAllText(path, "%PDF-1.4\n1 0 obj\n<<>>\nendobj\n");

        var result = await new ExportFileVerifier().VerifyAsync(path, ExportFormat.Pdf, CancellationToken.None);

        Assert.False(result.Success);
        Assert.Equal("E_VERIFY_PDF", result.ErrorCode);
        Assert.Contains("end marker", result.ErrorMessage, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task PdfBelowMinimumSizeFailsClearly()
    {
        var path = Path.Combine(_root, "tiny.pdf");
        File.WriteAllText(path, "%PDF");

        var result = await new ExportFileVerifier().VerifyAsync(path, ExportFormat.Pdf, CancellationToken.None);

        Assert.False(result.Success);
        Assert.Equal("E_VERIFY_PDF", result.ErrorCode);
        Assert.Contains("too small", result.ErrorMessage, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task UnsupportedFormatFailsClearly()
    {
        var path = Path.Combine(_root, "unknown.bin");
        File.WriteAllText(path, "content");

        var result = await new ExportFileVerifier().VerifyAsync(path, (ExportFormat)999, CancellationToken.None);

        Assert.False(result.Success);
        Assert.Equal("E_VERIFY_FORMAT", result.ErrorCode);
    }

    [Fact]
    public async Task CancelledTokenReturnsUserCancel()
    {
        var path = Path.Combine(_root, "valid.dxf");
        File.WriteAllText(path, ValidDxf);

        var result = await new ExportFileVerifier().VerifyAsync(path, ExportFormat.Dxf, new CancellationToken(true));

        Assert.False(result.Success);
        Assert.Equal("E_USER_CANCEL", result.ErrorCode);
    }

    [Fact]
    public async Task LockedFileReturnsVerificationIoError()
    {
        var path = Path.Combine(_root, "locked.dxf");
        File.WriteAllText(path, ValidDxf);
        using var locked = new FileStream(path, FileMode.Open, FileAccess.ReadWrite, FileShare.None);

        var result = await new ExportFileVerifier().VerifyAsync(path, ExportFormat.Dxf, CancellationToken.None);

        Assert.False(result.Success);
        Assert.Equal("E_VERIFY_IO", result.ErrorCode);
    }
    private const string ValidDxfWithUnits = "0\nSECTION\n2\nHEADER\n9\n$INSUNITS\n70\n4\n9\n$MEASUREMENT\n70\n1\n0\nENDSEC\n0\nSECTION\n2\nENTITIES\n0\nLINE\n8\n0\n10\n0\n20\n0\n11\n1\n21\n0\n0\nENDSEC\n0\nEOF\n";

    private const string ValidDxf = "0\nSECTION\n2\nENTITIES\n0\nLINE\n8\n0\n10\n0\n20\n0\n11\n1\n21\n0\n0\nENDSEC\n0\nEOF\n";

    public void Dispose()
    {
        try { Directory.Delete(_root, recursive: true); }
        catch (IOException) { }
        catch (UnauthorizedAccessException) { }
    }
}

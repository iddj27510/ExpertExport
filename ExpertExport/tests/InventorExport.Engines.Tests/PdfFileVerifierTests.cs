using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using InventorExport.Engines;
using Xunit;

namespace InventorExport.Engines.Tests;

public sealed class PdfFileVerifierTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), "ExpertExport_PdfVerifierTests_" + Guid.NewGuid().ToString("N"));

    public PdfFileVerifierTests() => Directory.CreateDirectory(_root);

    [Fact]
    public async Task ValidPdfPassesHeaderAndEndMarkerVerification()
    {
        var path = Path.Combine(_root, "valid.pdf");
        File.WriteAllText(path, "%PDF-1.7\n1 0 obj\n<< /Type /Catalog >>\nendobj\ntrailer\n<< /Root 1 0 R >>\n%%EOF\n");

        var result = await new ExportFileVerifier().VerifyAsync(path, ExportFormat.Pdf, CancellationToken.None);

        Assert.True(result.Success, result.ErrorMessage);
    }

    [Fact]
    public async Task PdfWithoutEndMarkerFailsClearly()
    {
        var path = Path.Combine(_root, "corrupt.pdf");
        File.WriteAllText(path, "%PDF-1.7\n1 0 obj\n<< /Type /Catalog >>\nendobj\n");

        var result = await new ExportFileVerifier().VerifyAsync(path, ExportFormat.Pdf, CancellationToken.None);

        Assert.False(result.Success);
        Assert.Equal("E_VERIFY_PDF", result.ErrorCode);
    }

    public void Dispose()
    {
        try { Directory.Delete(_root, recursive: true); }
        catch (IOException) { }
        catch (UnauthorizedAccessException) { }
    }
}
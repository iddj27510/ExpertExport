using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using InventorExport.Engines;
using Xunit;

namespace InventorExport.Engines.Tests;

public sealed class ExportFileVerifierSynchronousContractTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), "ExpertExport_VerifierContractTests_" + Guid.NewGuid().ToString("N"));

    public ExportFileVerifierSynchronousContractTests()
    {
        Directory.CreateDirectory(_root);
    }

    [Fact]
    public async Task SynchronousAndAsynchronousVerificationReturnSameContract()
    {
        var path = Path.Combine(_root, "valid.pdf");
        File.WriteAllText(path, "%PDF-1.7\n%%EOF\n");
        var verifier = new ExportFileVerifier();

        var synchronous = verifier.Verify(path, ExportFormat.Pdf, CancellationToken.None);
        var asynchronous = await verifier.VerifyAsync(path, ExportFormat.Pdf, CancellationToken.None);

        Assert.True(synchronous.Success, synchronous.ErrorMessage);
        Assert.Equal(synchronous.Success, asynchronous.Success);
        Assert.Equal(synchronous.ErrorCode, asynchronous.ErrorCode);
        Assert.Equal(synchronous.ErrorMessage, asynchronous.ErrorMessage);
        Assert.Equal(synchronous.OutputPath, asynchronous.OutputPath);
    }

    public void Dispose()
    {
        if (Directory.Exists(_root))
            Directory.Delete(_root, true);
    }
}

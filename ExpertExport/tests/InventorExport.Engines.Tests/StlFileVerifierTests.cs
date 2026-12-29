using System;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using InventorExport.Engines;
using InventorExport.Engines.Verification;
using Xunit;

namespace InventorExport.Engines.Tests;

public sealed class StlFileVerifierTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), "ExpertExport_StlTests_" + Guid.NewGuid().ToString("N"));

    public StlFileVerifierTests() => Directory.CreateDirectory(_root);

    [Fact]
    public async Task ValidAsciiStlPassesVerification()
    {
        var path = Path.Combine(_root, "triangle.stl");
        File.WriteAllText(path, ValidAscii);

        var result = await new ExportFileVerifier().VerifyAsync(path, ExportFormat.Stl, CancellationToken.None);

        Assert.True(result.Success, result.ErrorMessage);
    }

    [Fact]
    public async Task ValidBinaryStlPassesVerification()
    {
        var path = Path.Combine(_root, "triangle.stl");
        File.WriteAllBytes(path, BuildBinaryTriangle());

        var result = await new ExportFileVerifier().VerifyAsync(path, ExportFormat.Stl, CancellationToken.None);

        Assert.True(result.Success, result.ErrorMessage);
    }

    [Theory]
    [InlineData("solid x\nfacet normal 0 0 1\nouter loop\nvertex 0 0 0\nvertex 1 0 0\nendloop\nendfacet\nendsolid x\n")]
    [InlineData("solid x\nfacet normal 0 0 1\nouter loop\nvertex 0 0 0\nvertex NaN 0 0\nvertex 1 0 0\nendloop\nendfacet\nendsolid x\n")]
    [InlineData("not an stl")]
    public async Task MalformedAsciiStlFailsClearly(string content)
    {
        var path = Path.Combine(_root, "bad.stl");
        File.WriteAllText(path, content);

        var result = await new ExportFileVerifier().VerifyAsync(path, ExportFormat.Stl, CancellationToken.None);

        Assert.False(result.Success);
        Assert.Equal("E_VERIFY_STL", result.ErrorCode);
    }

    [Fact]
    public async Task BinaryStlWithNonFiniteCoordinateFails()
    {
        var path = Path.Combine(_root, "nan.stl");
        File.WriteAllBytes(path, BuildBinaryTriangle(84 + 12, float.PositiveInfinity));

        var result = await new ExportFileVerifier().VerifyAsync(path, ExportFormat.Stl, CancellationToken.None);

        Assert.False(result.Success);
        Assert.Contains("non-finite", result.ErrorMessage, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task BinaryStlWithWrongLengthFails()
    {
        var path = Path.Combine(_root, "truncated.stl");
        var bytes = BuildBinaryTriangle();
        Array.Resize(ref bytes, bytes.Length - 1);
        File.WriteAllBytes(path, bytes);

        var result = await new ExportFileVerifier().VerifyAsync(path, ExportFormat.Stl, CancellationToken.None);

        Assert.False(result.Success);
        Assert.Equal("E_VERIFY_STL", result.ErrorCode);
    }

    [Fact]
    public void ParserReportsBinaryTriangleAndBounds()
    {
        var path = Path.Combine(_root, "bounds.stl");
        File.WriteAllBytes(path, BuildBinaryTriangle());

        var report = IndependentStlParser.ParseFile(path, CancellationToken.None);

        Assert.True(report.IsValid, string.Join(" ", report.Errors));
        Assert.True(report.IsBinary);
        Assert.Equal(1, report.TriangleCount);
        Assert.Equal(0, report.BoundingBox.MinX);
        Assert.Equal(1, report.BoundingBox.MaxX);
    }

    [Fact]
    public void StlOptionsMatchInventorTranslatorContract()
    {
        Assert.Equal(0, StlExportOptions.BinaryOutput);
        Assert.Equal(5, StlExportOptions.MillimeterUnits);
        Assert.Equal(0, StlExportOptions.OneFile);
        Assert.Equal(0, StlExportOptions.HighResolution);
        Assert.True(StlExportOptions.ExportColor);
    }

    private static byte[] BuildBinaryTriangle(int invalidOffset = -1, float invalidValue = float.NaN)
    {
        var bytes = new byte[134];
        Encoding.ASCII.GetBytes("Expert Export binary STL").CopyTo(bytes, 0);
        BitConverter.GetBytes(1).CopyTo(bytes, 80);
        var offset = 84;
        WriteFloat(bytes, offset, 0); offset += 4;
        WriteFloat(bytes, offset, 0); offset += 4;
        WriteFloat(bytes, offset, 1); offset += 4;
        WriteVertex(bytes, ref offset, 0, 0, 0);
        WriteVertex(bytes, ref offset, 1, 0, 0);
        WriteVertex(bytes, ref offset, 0, 1, 0);
        if (invalidOffset >= 0)
            BitConverter.GetBytes(invalidValue).CopyTo(bytes, invalidOffset);
        return bytes;
    }

    private static void WriteVertex(byte[] bytes, ref int offset, float x, float y, float z)
    {
        WriteFloat(bytes, offset, x); offset += 4;
        WriteFloat(bytes, offset, y); offset += 4;
        WriteFloat(bytes, offset, z); offset += 4;
    }

    private static void WriteFloat(byte[] bytes, int offset, float value) =>
        BitConverter.GetBytes(value).CopyTo(bytes, offset);

    private const string ValidAscii =
        "solid triangle\n" +
        "facet normal 0 0 1\n" +
        "outer loop\n" +
        "vertex 0 0 0\n" +
        "vertex 1 0 0\n" +
        "vertex 0 1 0\n" +
        "endloop\n" +
        "endfacet\n" +
        "endsolid triangle\n";

    public void Dispose()
    {
        try { Directory.Delete(_root, recursive: true); }
        catch (IOException) { }
        catch (UnauthorizedAccessException) { }
    }
}

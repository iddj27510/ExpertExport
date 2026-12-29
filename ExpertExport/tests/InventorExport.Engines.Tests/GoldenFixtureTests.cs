using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using InventorExport.Engines;
using InventorExport.Engines.Verification;
using Xunit;

namespace InventorExport.Engines.Tests;

public sealed class GoldenFixtureTests
{
    [Fact]
    public void GoldenManifestCoversAllFormatsAndDocumentKinds()
    {
        var manifest = File.ReadAllText(FixturePath("manifest.json"));

        Assert.Contains("\"canonicalUnit\": \"mm\"", manifest, StringComparison.Ordinal);
        Assert.Contains("\"knownDimensionMm\": 10", manifest, StringComparison.Ordinal);
        Assert.Contains("\"Part\"", manifest, StringComparison.Ordinal);
        Assert.Contains("\"Assembly\"", manifest, StringComparison.Ordinal);
        Assert.Contains("\"Drawing\"", manifest, StringComparison.Ordinal);
        Assert.Contains("\"Presentation\"", manifest, StringComparison.Ordinal);
        Assert.DoesNotContain("PENDING_RUNTIME", manifest, StringComparison.Ordinal);
        Assert.Equal(4, System.Text.RegularExpressions.Regex.Matches(manifest,
            @"""sourceFixtureStatus""\s*:\s*""PASS_RUNTIME""").Count);
    }

    [Fact]
    public async Task DxfGoldenFixtureHasTenMillimetreLineAndMatchingUnit()
    {
        var path = FixturePath("known-dimension-10mm.dxf");
        var report = IndependentDxfParser.Parse(File.ReadAllText(path), CancellationToken.None);

        Assert.True(report.IsValid, string.Join(" ", report.Errors));
        Assert.Equal(4, report.InsUnits);
        Assert.Equal(10.0, report.BoundingBox.MaxX - report.BoundingBox.MinX, 6);
        var result = await new ExportFileVerifier().VerifyAsync(path, ExportFormat.Dxf, CancellationToken.None, DocumentLengthUnit.Millimeter);
        Assert.True(result.Success, result.ErrorMessage);
    }

    [Fact]
    public async Task StepGoldenFixtureHasTenMillimetreEnvelopeAndMatchingUnit()
    {
        var path = FixturePath("known-dimension-10mm.step");
        var report = IndependentStepParser.Parse(File.ReadAllText(path), CancellationToken.None);

        Assert.True(report.IsValid, string.Join(" ", report.Errors));
        Assert.Equal(DocumentLengthUnit.Millimeter, report.LengthUnit);
        Assert.Equal(10.0, report.BoundingBox.MaxX - report.BoundingBox.MinX, 6);
        Assert.Equal(10.0, report.BoundingBox.MaxY - report.BoundingBox.MinY, 6);
        Assert.Equal(10.0, report.BoundingBox.MaxZ - report.BoundingBox.MinZ, 6);
        var result = await new ExportFileVerifier().VerifyAsync(path, ExportFormat.Step, CancellationToken.None, DocumentLengthUnit.Millimeter);
        Assert.True(result.Success, result.ErrorMessage);
    }

    [Fact]
    public async Task StlGoldenFixtureHasTenMillimetreNumericExtent()
    {
        var path = FixturePath("known-dimension-10mm.stl");
        var report = IndependentStlParser.ParseFile(path, CancellationToken.None);

        Assert.True(report.IsValid, string.Join(" ", report.Errors));
        Assert.Equal(10.0, report.BoundingBox.MaxX - report.BoundingBox.MinX, 6);
        Assert.Equal(10.0, report.BoundingBox.MaxY - report.BoundingBox.MinY, 6);
        var result = await new ExportFileVerifier().VerifyAsync(path, ExportFormat.Stl, CancellationToken.None);
        Assert.True(result.Success, result.ErrorMessage);
    }

    [Fact]
    public async Task PdfGoldenFixturePassesStructuralVerification()
    {
        var path = FixturePath("known-dimension-10mm.pdf");
        var result = await new ExportFileVerifier().VerifyAsync(path, ExportFormat.Pdf, CancellationToken.None);

        Assert.True(result.Success, result.ErrorMessage);
    }

    [Fact]
    public async Task DxfGoldenFixtureRejectsMismatchedExpectedUnit()
    {
        var path = FixturePath("known-dimension-10mm.dxf");
        var result = await new ExportFileVerifier().VerifyAsync(path, ExportFormat.Dxf, CancellationToken.None, DocumentLengthUnit.Inch);

        Assert.False(result.Success);
        Assert.Equal("E_VERIFY_DXF_UNIT", result.ErrorCode);
    }

    [Fact]
    public async Task StepGoldenFixtureRejectsMismatchedExpectedUnit()
    {
        var path = FixturePath("known-dimension-10mm.step");
        var result = await new ExportFileVerifier().VerifyAsync(path, ExportFormat.Step, CancellationToken.None, DocumentLengthUnit.Inch);

        Assert.False(result.Success);
        Assert.Equal("E_VERIFY_STEP_UNIT", result.ErrorCode);
    }

    private static string FixturePath(string name) =>
        Path.Combine(AppContext.BaseDirectory, "Fixtures", "Golden", name);
}

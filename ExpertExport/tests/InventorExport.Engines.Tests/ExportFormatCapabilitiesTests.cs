using System.Linq;
using InventorExport.Engines;
using Xunit;

namespace InventorExport.Engines.Tests;

public sealed class ExportFormatCapabilitiesTests
{
    [Theory]
    [InlineData("Part.ipt")]
    [InlineData("Part.IPT")]
    public void PartsExposePdfDxfStepAndStl(string path)
    {
        Assert.Equal(
            new[] { ExportFormat.Pdf, ExportFormat.Dxf, ExportFormat.Step, ExportFormat.Stl },
            ExportFormatCapabilities.ForDocument(path));
    }

    [Theory]
    [InlineData("Assembly.iam")]
    [InlineData("Assembly.IAM")]
    public void AssembliesExposePdfStepAndStl(string path)
    {
        Assert.Equal(
            new[] { ExportFormat.Pdf, ExportFormat.Step, ExportFormat.Stl },
            ExportFormatCapabilities.ForDocument(path));
    }

    [Theory]
    [InlineData("Drawing.idw")]
    [InlineData("Drawing.IDW")]
    [InlineData("Drawing.dwg")]
    [InlineData("Drawing.DWG")]
    public void DrawingsExposePdfOnly(string path)
    {
        Assert.Equal(
            new[] { ExportFormat.Pdf },
            ExportFormatCapabilities.ForDocument(path));
    }

    [Theory]
    [InlineData("Presentation.ipn")]
    [InlineData("Presentation.IPN")]
    public void PresentationsExposePdfOnly(string path)
    {
        Assert.Equal(new[] { ExportFormat.Pdf }, ExportFormatCapabilities.ForDocument(path));
    }

    [Theory]
    [InlineData("")]
    [InlineData("Part.step")]
    [InlineData("Part.txt")]
    [InlineData("Part")]
    public void UnsupportedDocumentsExposeNoFormats(string path)
    {
        Assert.Empty(ExportFormatCapabilities.ForDocument(path));
    }

    [Fact]
    public void V1FormatsContainOnlyImplementedEngines()
    {
        Assert.Equal(
            new[] { ExportFormat.Pdf, ExportFormat.Dxf, ExportFormat.Step, ExportFormat.Stl },
            ExportFormatCapabilities.V1Formats);
    }

    [Fact]
    public void UnsupportedDocumentFormatHasClearReason()
    {
        var reason = ExportFormatCapabilities.GetUnsupportedReason("Drawing.idw", ExportFormat.Step);

        Assert.Contains("not supported", reason, System.StringComparison.OrdinalIgnoreCase);
        Assert.Contains(".idw", reason, System.StringComparison.Ordinal);
    }

    [Fact]
    public void KindMatrixMatchesExtensionMatrix()
    {
        Assert.Equal(ExportFormatCapabilities.ForDocument("Part.ipt"), ExportFormatCapabilities.ForDocumentKind(InventorDocumentKind.Part));
        Assert.Equal(ExportFormatCapabilities.ForDocument("Assembly.iam"), ExportFormatCapabilities.ForDocumentKind(InventorDocumentKind.Assembly));
        Assert.Equal(ExportFormatCapabilities.ForDocument("Drawing.idw"), ExportFormatCapabilities.ForDocumentKind(InventorDocumentKind.Drawing));
        Assert.Equal(ExportFormatCapabilities.ForDocument("Presentation.ipn"), ExportFormatCapabilities.ForDocumentKind(InventorDocumentKind.Presentation));
        Assert.Empty(ExportFormatCapabilities.ForDocumentKind(InventorDocumentKind.Unknown));
    }

    [Fact]
    public void KindValidationUsesCanonicalMatrix()
    {
        Assert.False(ExportFormatCapabilities.IsSupported(InventorDocumentKind.Drawing, ExportFormat.Dxf));
        Assert.False(ExportFormatCapabilities.IsSupported(InventorDocumentKind.Drawing, ExportFormat.Step));
        Assert.True(ExportFormatCapabilities.IsSupported(InventorDocumentKind.Presentation, ExportFormat.Pdf));
        Assert.False(ExportFormatCapabilities.IsSupported(InventorDocumentKind.Presentation, ExportFormat.Dxf));
        Assert.False(ExportFormatCapabilities.IsSupported(InventorDocumentKind.Assembly, ExportFormat.Dxf));
        Assert.True(ExportFormatCapabilities.IsSupported(InventorDocumentKind.Assembly, ExportFormat.Step));
        Assert.True(ExportFormatCapabilities.IsSupported(InventorDocumentKind.Assembly, ExportFormat.Stl));
    }

    [Fact]
    public void ReturnedFormatOrderIsStable()
    {
        var first = ExportFormatCapabilities.ForDocument("Part.ipt").ToArray();
        var second = ExportFormatCapabilities.ForDocument("Part.ipt").ToArray();

        Assert.Equal(first, second);
    }
}

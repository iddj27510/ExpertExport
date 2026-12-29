using InventorExport.Engines;
using Xunit;

namespace InventorExport.Engines.Tests;

public sealed class ExportFormatExtensionsTests
{
    [Theory]
    [InlineData("DXF", ExportFormat.Dxf)]
    [InlineData("STEP", ExportFormat.Step)]
    [InlineData("STEP AP214", ExportFormat.Step)]
    [InlineData("ap214", ExportFormat.Step)]
    [InlineData("PDF", ExportFormat.Pdf)]
    [InlineData("STL", ExportFormat.Stl)]
    public void ParseSupportsDxfStepPdfAndStl(string value, ExportFormat expected)
    {
        Assert.Equal(expected, ExportFormatExtensions.Parse(value));
    }

    [Fact]
    public void ParseRejectsUnsupportedFormat()
    {
        Assert.Throws<System.ArgumentException>(() => ExportFormatExtensions.Parse("IGES"));
        Assert.Throws<System.ArgumentException>(() => ExportFormatExtensions.Parse("DWG"));
    }

    [Fact]
    public void ExtensionsAreStable()
    {
        Assert.Equal(".dxf", ExportFormat.Dxf.GetExtension());
        Assert.Equal(".step", ExportFormat.Step.GetExtension());
        Assert.Equal(".pdf", ExportFormat.Pdf.GetExtension());
        Assert.Equal(".stl", ExportFormat.Stl.GetExtension());
        Assert.Equal("STL", ExportFormat.Stl.ToDisplayName());
        Assert.Equal(ExportFormat.Step, ExportFormatExtensions.FromExtension("part.stp"));
        Assert.Equal(ExportFormat.Pdf, ExportFormatExtensions.FromExtension("part.pdf"));
        Assert.Equal(ExportFormat.Stl, ExportFormatExtensions.FromExtension("part.STL"));
        Assert.Null(ExportFormatExtensions.FromExtension("part.dwg"));
    }
}
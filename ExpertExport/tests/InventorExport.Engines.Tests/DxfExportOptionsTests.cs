using System;
using InventorExport.Core;
using InventorExport.Engines;
using Xunit;

namespace InventorExport.Engines.Tests;

public sealed class DxfExportOptionsTests
{
    [Fact]
    public void BuildIncludesDefaultLayers()
    {
        var options = DxfExportOptions.Build("2018", "0", "0");

        Assert.Equal("FLAT PATTERN DXF?AcadVersion=2018&SimplifySplines=True&RebaseGeometry=True&OuterProfileLayer=0&InteriorProfilesLayer=0", options);
    }

    [Fact]
    public void BuildIncludesCustomLayers()
    {
        var options = DxfExportOptions.Build("2018", "OUTER", "INNER");

        Assert.Contains("&OuterProfileLayer=OUTER", options);
        Assert.Contains("&InteriorProfilesLayer=INNER", options);
    }

    [Theory]
    [InlineData("OUTER&AcadVersion=2000")]
    [InlineData("OUTER?BAD")]
    [InlineData("OUTER\nBAD")]
    public void BuildRejectsOptionInjection(string layer)
    {
        Assert.Throws<ArgumentException>(() => DxfExportOptions.Build("2018", layer, "INNER"));
    }

    [Fact]
    public void EmptyLayerUsesDefaultZero()
    {
        Assert.Equal("0", DxfExportOptions.NormalizeLayerName(" "));
    }

    [Fact]
    public void PresetNormalizesLayerNames()
    {
        var preset = new ExportPreset
        {
            Name = "Layers",
            OuterProfileLayer = " OUTER ",
            InteriorProfilesLayer = ""
        };

        preset.Validate();

        Assert.Equal("OUTER", preset.OuterProfileLayer);
        Assert.Equal("0", preset.InteriorProfilesLayer);
    }
}

using InventorExport.Engines;
using Xunit;

namespace InventorExport.Engines.Tests;

public sealed class FilenameTemplateEngineTests
{
    [Fact]
    public void PropertyAliasResolvesInventorDesignTrackingName()
    {
        var context = new DocumentTemplateContext("Part.ipt");
        context.Properties["Part Number"] = "PN-100";

        var result = new FilenameTemplateEngine().ResolveWithDiagnostics("{prop:PartNumber}", context);

        Assert.Equal("PN-100", result.FileName);
        Assert.Equal(0, result.UnresolvedTokenCount);
    }

    [Fact]
    public void CustomTokenResolvesOnlyCustomProperties()
    {
        var context = new DocumentTemplateContext("Part.ipt");
        context.Properties["Finish"] = "Standard";
        context.CustomProperties["Finish"] = "Galvanized";

        var standard = new FilenameTemplateEngine().ResolveWithDiagnostics("{prop:Finish}", context);
        var custom = new FilenameTemplateEngine().ResolveWithDiagnostics("{custom:Finish}", context);

        Assert.Equal("Standard", standard.FileName);
        Assert.Equal("Galvanized", custom.FileName);
    }

    [Fact]
    public void PropertyLookupIsCaseInsensitiveAndIgnoresSpaces()
    {
        var context = new DocumentTemplateContext("Part.ipt");
        context.Properties["Part Number"] = "PN-200";

        var result = new FilenameTemplateEngine().ResolveWithDiagnostics("{prop:partnumber}", context);

        Assert.Equal("PN-200", result.FileName);
        Assert.Equal(0, result.UnresolvedTokenCount);
    }

    [Fact]
    public void BareStandardTokensResolveFromProperties()
    {
        var context = new DocumentTemplateContext("Part.ipt");
        context.Properties["Part Number"] = "PN-400";
        context.Properties["Revision"] = "B";
        context.Properties["Description"] = "Bracket";
        context.Properties["Material"] = "Steel";
        context.Properties["Author"] = "Jane";
        context.Properties["Length"] = "120";
        context.Properties["Width"] = "40";

        var result = new FilenameTemplateEngine().ResolveWithDiagnostics(
            "{PartNumber}_{Revision}_{Description}_{Material}_{Author}_{Length}_{Width}", context);

        Assert.Equal("PN-400_B_Bracket_Steel_Jane_120_40", result.FileName);
        Assert.Equal(0, result.UnresolvedTokenCount);
    }

    [Fact]
    public void FormatTokenUsesContextFormat()
    {
        var context = new DocumentTemplateContext("Part.ipt") { Format = "STEP" };

        var result = new FilenameTemplateEngine().ResolveWithDiagnostics("{doc:Name}_{Format}", context);

        Assert.Equal("Part_STEP", result.FileName);
        Assert.Equal(0, result.UnresolvedTokenCount);
    }

    [Fact]
    public void ThicknessTokenUsesContextThickness()
    {
        var context = new DocumentTemplateContext("Part.ipt") { Thickness = "3 mm" };

        var result = new FilenameTemplateEngine().ResolveWithDiagnostics("{doc:Name}_{Thickness}", context);

        Assert.Equal("Part_3 mm", result.FileName);
        Assert.Equal(0, result.UnresolvedTokenCount);
    }

    [Fact]
    public void SheetTokensUseContextMetadata()
    {
        var context = new DocumentTemplateContext("Drawing.idw")
        {
            SheetNumber = "A2",
            SheetName = "Layout"
        };

        var namespaced = new FilenameTemplateEngine().ResolveWithDiagnostics("{sheet:Number}_{sheet:Name}", context);
        var bare = new FilenameTemplateEngine().ResolveWithDiagnostics("{SheetNumber}_{SheetName}", context);

        Assert.Equal("A2_Layout", namespaced.FileName);
        Assert.Equal("A2_Layout", bare.FileName);
        Assert.Equal(0, namespaced.UnresolvedTokenCount);
        Assert.Equal(0, bare.UnresolvedTokenCount);
    }

    [Fact]
    public void EscapedBracesBecomeLiteralCharacters()
    {
        var context = new DocumentTemplateContext("Part.ipt");

        var result = new FilenameTemplateEngine().ResolveWithDiagnostics("{{PartNumber}}", context);

        Assert.Equal("{PartNumber}", result.FileName);
        Assert.Equal(0, result.UnresolvedTokenCount);
    }
}

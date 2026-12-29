using System;
using System.Linq;
using InventorExport.Core.Platform;
using Xunit;

namespace InventorExport.Engines.Tests;

public sealed class RibbonCommandCatalogTests
{
    [Fact]
    public void Catalog_is_valid_and_has_unique_command_identity()
    {
        Assert.Empty(RibbonCommandCatalog.Validate());
        Assert.Equal(RibbonCommandCatalog.Commands.Count, RibbonCommandCatalog.Commands.Select(item => item.Id).Distinct().Count());
        Assert.Equal(RibbonCommandCatalog.Commands.Count, RibbonCommandCatalog.Commands.Select(item => item.InternalName).Distinct().Count());
        Assert.Equal(RibbonCommandCatalog.Commands.Count, RibbonCommandCatalog.Commands.Select(item => item.KeyTip).Distinct().Count());
        Assert.Equal(RibbonCommandCatalog.Commands.Count, RibbonCommandCatalog.Commands.Select(item => item.Shortcut).Distinct().Count());
    }

    [Theory]
    [InlineData("Part", InventorRibbonContext.Part)]
    [InlineData("assembly", InventorRibbonContext.Assembly)]
    [InlineData("DRAWING", InventorRibbonContext.Drawing)]
    [InlineData("ZeroDoc", InventorRibbonContext.ZeroDoc)]
    [InlineData("Presentation", InventorRibbonContext.Presentation)]
    [InlineData("Unknown", InventorRibbonContext.Unknown)]
    public void Ribbon_names_resolve_to_expected_contexts(string ribbonName, InventorRibbonContext expected)
    {
        Assert.Equal(expected, RibbonCommandCatalog.ResolveContext(ribbonName));
    }

    [Theory]
    [InlineData(InventorRibbonContext.Part)]
    [InlineData(InventorRibbonContext.Assembly)]
    [InlineData(InventorRibbonContext.Drawing)]
    public void Quick_export_is_available_in_document_contexts(InventorRibbonContext context)
    {
        Assert.True(RibbonCommandCatalog.QuickExport.Supports(context));
        Assert.Contains(context.ToString().ToLowerInvariant(), RibbonCommandCatalog.QuickExport.GetToolTip(context));
    }

    [Theory]
    [InlineData(InventorRibbonContext.ZeroDoc)]
    [InlineData(InventorRibbonContext.Presentation)]
    [InlineData(InventorRibbonContext.Unknown)]
    public void Quick_export_is_hidden_without_a_supported_document(InventorRibbonContext context)
    {
        Assert.False(RibbonCommandCatalog.QuickExport.Supports(context));
    }

    [Fact]
    public void Non_export_commands_are_available_in_every_standard_ribbon()
    {
        var contexts = new[]
        {
            InventorRibbonContext.ZeroDoc,
            InventorRibbonContext.Part,
            InventorRibbonContext.Assembly,
            InventorRibbonContext.Drawing,
            InventorRibbonContext.Presentation
        };
        foreach (var command in RibbonCommandCatalog.Commands.Where(item => item != RibbonCommandCatalog.QuickExport))
        {
            foreach (var context in contexts)
                Assert.True(command.Supports(context));
        }
    }

    [Fact]
    public void Panel_internal_names_are_stable_and_context_specific()
    {
        var part = RibbonCommandCatalog.GetPanelInternalName(ExpertExportRibbonPanel.Export, InventorRibbonContext.Part);
        var assembly = RibbonCommandCatalog.GetPanelInternalName(ExpertExportRibbonPanel.Export, InventorRibbonContext.Assembly);
        var drawing = RibbonCommandCatalog.GetPanelInternalName(ExpertExportRibbonPanel.Export, InventorRibbonContext.Drawing);

        Assert.Equal("ExpertExport_ExportPanel_Part", part);
        Assert.Equal("ExpertExport_ExportPanel_Assembly", assembly);
        Assert.Equal("ExpertExport_ExportPanel_Drawing", drawing);
        Assert.Equal(3, new[] { part, assembly, drawing }.Distinct().Count());
    }

    [Fact]
    public void Tooltips_include_default_keyboard_shortcuts()
    {
        foreach (var command in RibbonCommandCatalog.Commands)
            Assert.Contains(command.Shortcut, command.GetToolTip(InventorRibbonContext.Part));
    }

    [Fact]
    public void Every_command_has_a_distinct_embedded_icon_resource()
    {
        var icons = RibbonCommandCatalog.Commands.Select(item => item.IconResourceName).ToArray();
        Assert.Equal(icons.Length, icons.Distinct().Count());
        Assert.All(icons, icon => Assert.StartsWith("InventorExport.AddIn.Ribbon.", icon));
    }
}

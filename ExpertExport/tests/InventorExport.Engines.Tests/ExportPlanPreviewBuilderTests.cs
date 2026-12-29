using System;
using System.IO;
using InventorExport.Engines;
using Xunit;

namespace InventorExport.Engines.Tests;

public sealed class ExportPlanPreviewBuilderTests
{
    [Fact]
    public void BuildClassifiesPlanWithoutCreatingOutputDirectory()
    {
        var root = Path.Combine(Path.GetTempPath(), "ExpertExport-ExportPlan-" + Guid.NewGuid().ToString("N"));
        var output = Path.Combine(root, "output");
        var existing = Path.Combine(root, "existing.dxf");
        Directory.CreateDirectory(root);
        File.WriteAllText(existing, "existing");
        var plan = new[]
        {
            new NamingPreviewItem
            {
                SourcePath = Path.Combine(root, "new.ipt"),
                OriginalDisplayName = "new",
                OutputPath = Path.Combine(output, "new.dxf"),
                DiffKind = ExportDiffKind.New
            },
            new NamingPreviewItem
            {
                SourcePath = Path.Combine(root, "existing.ipt"),
                OriginalDisplayName = "existing",
                OutputPath = existing,
                DiffKind = ExportDiffKind.Unchanged
            },
            new NamingPreviewItem
            {
                SourcePath = Path.Combine(root, "skip.ipt"),
                OriginalDisplayName = "skip",
                IsSkipped = true,
                Message = "Filename collision; Skip mode is active."
            },
            new NamingPreviewItem
            {
                SourcePath = Path.Combine(root, "error.ipt"),
                OriginalDisplayName = "error",
                ErrorMessage = "Invalid filename."
            }
        };

        var preview = ExportPlanPreviewBuilder.Build(plan, output, "{doc:Name}", ExportFormat.Dxf,
            CollisionMode.Version, OutputLayoutMode.Flat, null, false, "2018", "0", "0");

        Assert.False(Directory.Exists(output));
        Assert.Equal(2, preview.PlannedCount);
        Assert.Equal(1, preview.SkippedCount);
        Assert.Equal(1, preview.ErrorCount);
        Assert.Equal(1, preview.ExistingOutputCount);
        Assert.Equal("Document units", preview.TargetLengthUnitDisplay);
        Assert.False(preview.CanContinue);
        Assert.Equal("New file", preview.Items[0].ExistingOutputAction);
        Assert.Equal("Create version", preview.Items[1].ExistingOutputAction);
        Assert.Equal("Skip existing file", preview.Items[2].ExistingOutputAction);
        Assert.Equal("Fix naming error", preview.Items[3].ExistingOutputAction);
    }

    [Fact]
    public void BuildIncludesFormatAndExportOptions()
    {
        var plan = new[]
        {
            new NamingPreviewItem
            {
                SourcePath = @"C:\src\part.ipt",
                OriginalDisplayName = "part",
                OutputPath = @"C:\out\part.step",
                DiffKind = ExportDiffKind.New
            }
        };

        var preview = ExportPlanPreviewBuilder.Build(plan, @"C:\out", "{doc:Name}", ExportFormat.Step,
            CollisionMode.Skip, OutputLayoutMode.MirrorSourceFolders, DocumentLengthUnit.Millimeter, true, "2018", "OUTER", "INNER");

        Assert.Equal(ExportFormat.Step, preview.Format);
        Assert.Equal(CollisionMode.Skip, preview.CollisionMode);
        Assert.Equal(OutputLayoutMode.MirrorSourceFolders, preview.OutputLayout);
        Assert.Equal(DocumentLengthUnit.Millimeter, preview.TargetLengthUnit);
        Assert.Equal("Millimeter", preview.TargetLengthUnitDisplay);
        Assert.True(preview.KeepFlatPattern);
        Assert.Equal("2018", preview.DxfVersion);
        Assert.Equal("OUTER", preview.OuterProfileLayer);
        Assert.Equal("INNER", preview.InteriorProfilesLayer);
        Assert.True(preview.CanContinue);
    }
}
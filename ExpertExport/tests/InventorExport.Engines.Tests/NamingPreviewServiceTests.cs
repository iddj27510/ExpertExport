using System;
using System.IO;
using System.Linq;
using InventorExport.Engines;
using Xunit;

namespace InventorExport.Engines.Tests;

public sealed class NamingPreviewServiceTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), "ExpertExport_NamingTests_" + Guid.NewGuid().ToString("N"));

    public NamingPreviewServiceTests()
    {
        Directory.CreateDirectory(_root);
    }

    [Fact]
    public void PreviewDoesNotCreateOutputDirectoryAndReservesUniqueVersionedNames()
    {
        var output = Path.Combine(_root, "not-created-yet");
        var candidates = new[]
        {
            new ExportCandidate { FullPath = @"C:\models\a.ipt", DisplayName = "Part" },
            new ExportCandidate { FullPath = @"C:\models\b.ipt", DisplayName = "Part" }
        };

        var result = new NamingPreviewService().Build(output, "{doc:Name}", CollisionMode.Version, candidates);

        Assert.False(Directory.Exists(output));
        Assert.Equal(2, result.Count);
        Assert.Equal(Path.Combine(output, "Part.dxf"), result[0].OutputPath);
        Assert.Equal(Path.Combine(output, "Part_v0001.dxf"), result[1].OutputPath);
        Assert.All(result, item => Assert.False(item.HasError));
    }

    [Fact]
    public void SkipModeMarksExistingCollisionWithoutTouchingTheFile()
    {
        var output = Path.Combine(_root, "output");
        Directory.CreateDirectory(output);
        var existing = Path.Combine(output, "Part.dxf");
        File.WriteAllText(existing, "existing");

        var result = new NamingPreviewService().Build(output, "{doc:Name}", CollisionMode.Skip,
            new[] { new ExportCandidate { FullPath = @"C:\models\a.ipt", DisplayName = "Part" } });

        var item = Assert.Single(result);
        Assert.True(item.IsSkipped);
        Assert.False(item.HasError);
        Assert.Equal(string.Empty, item.OutputPath);
        Assert.Equal("existing", File.ReadAllText(existing));
    }

    [Fact]
    public void CounterTokenUsesTheSameOneBasedOrderAsExport()
    {
        var output = Path.Combine(_root, "output");
        var candidates = new[]
        {
            new ExportCandidate { FullPath = @"C:\models\a.ipt", DisplayName = "A" },
            new ExportCandidate { FullPath = @"C:\models\b.ipt", DisplayName = "B" }
        };

        var result = new NamingPreviewService().Build(output, "{counter:000}", CollisionMode.Version, candidates);

        Assert.Equal(Path.Combine(output, "001.dxf"), result[0].OutputPath);
        Assert.Equal(Path.Combine(output, "002.dxf"), result[1].OutputPath);
    }

    [Fact]
    public void PreviewUsesInventorPropertiesAndCustomProperties()
    {
        var output = Path.Combine(_root, "output");
        var candidate = new ExportCandidate { FullPath = @"C:\models\a.ipt", DisplayName = "Part" };
        candidate.Properties["Part Number"] = "PN-300";
        candidate.CustomProperties["Finish"] = "Painted";

        var result = new NamingPreviewService().Build(output,
            "{prop:PartNumber}_{custom:Finish}", CollisionMode.Version, new[] { candidate });

        Assert.Equal(Path.Combine(output, "PN-300_Painted.dxf"), Assert.Single(result).OutputPath);
    }

    [Fact]
    public void MissingPropertyFallsBackToDocumentName()
    {
        var output = Path.Combine(_root, "output");
        var result = new NamingPreviewService().Build(output, "{prop:PartNumber}", CollisionMode.Version,
            new[] { new ExportCandidate { FullPath = @"C:\models\a.ipt", DisplayName = "Part" } });

        Assert.Equal(Path.Combine(output, "Part.dxf"), Assert.Single(result).OutputPath);
    }

    [Fact]
    public void CandidateNameReplaceChangesDocNameTokenAndRecordsOriginalPath()
    {
        var output = Path.Combine(_root, "output");
        var options = new BatchRenameOptions("Mounting", "Bracket", true, false, true);
        var candidates = new[]
        {
            new ExportCandidate { FullPath = @"C:\models\a.ipt", DisplayName = "Mounting Bracket" }
        };

        var result = new NamingPreviewService().Build(output, "{doc:Name}", CollisionMode.Version,
            candidates, options);

        var item = Assert.Single(result);
        Assert.Equal(Path.Combine(output, "Bracket Bracket.dxf"), item.OutputPath);
        Assert.Equal(Path.Combine(output, "Mounting Bracket.dxf"), item.OriginalOutputPath);
        Assert.Equal("Bracket Bracket", item.DisplayName);
        Assert.Equal(1, item.MatchCount);
        Assert.True(item.WasRenamed);
    }

    [Fact]
    public void TemplateReplaceChangesLiteralTemplateText()
    {
        var output = Path.Combine(_root, "output");
        var options = new BatchRenameOptions("OLD", "NEW", false, true, true);
        var candidates = new[]
        {
            new ExportCandidate { FullPath = @"C:\models\a.ipt", DisplayName = "Part" }
        };

        var item = Assert.Single(new NamingPreviewService().Build(output, "OLD_{doc:Name}",
            CollisionMode.Version, candidates, options));

        Assert.Equal(Path.Combine(output, "NEW_Part.dxf"), item.OutputPath);
        Assert.Equal(Path.Combine(output, "OLD_Part.dxf"), item.OriginalOutputPath);
        Assert.Equal("NEW_{doc:Name}", item.EffectiveTemplate);
        Assert.Equal(1, item.MatchCount);
        Assert.True(item.WasRenamed);
    }

    [Fact]
    public void EmptyReplacementCanRemoveTextFromCandidateName()
    {
        var output = Path.Combine(_root, "output");
        var options = new BatchRenameOptions("OLD_", string.Empty, true, false, true);
        var candidates = new[]
        {
            new ExportCandidate { FullPath = @"C:\models\a.ipt", DisplayName = "OLD_Part" }
        };

        var item = Assert.Single(new NamingPreviewService().Build(output, "{doc:Name}",
            CollisionMode.Version, candidates, options));

        Assert.Equal(Path.Combine(output, "Part.dxf"), item.OutputPath);
        Assert.True(item.WasRenamed);
    }

    [Fact]
    public void RepeatedPreviewBuildsUseTheSameBatchRenamePlan()
    {
        var output = Path.Combine(_root, "output");
        var options = new BatchRenameOptions("Part", "Assembly", true, true, true);
        var candidates = new[]
        {
            new ExportCandidate { FullPath = @"C:\models\a.ipt", DisplayName = "Part A" },
            new ExportCandidate { FullPath = @"C:\models\b.ipt", DisplayName = "Part B" }
        };
        var service = new NamingPreviewService();

        var preview = service.Build(output, "Part_{doc:Name}", CollisionMode.Version, candidates, options);
        var exportPlan = service.Build(output, "Part_{doc:Name}", CollisionMode.Version, candidates, options);

        Assert.Equal(preview.Select(item => item.OutputPath), exportPlan.Select(item => item.OutputPath));
        Assert.All(preview, item => Assert.True(item.WasRenamed));
        Assert.All(preview, item => Assert.Equal(2, item.MatchCount));
    }

    [Fact]
    public void FormatTokenUsesSelectedExportFormat()
    {
        var output = Path.Combine(_root, "output");
        var candidates = new[] { new ExportCandidate { FullPath = @"C:\models\a.ipt", DisplayName = "Part" } };

        var result = new NamingPreviewService().Build(output, "{doc:Name}_{Format}",
            CollisionMode.Version, candidates, null, ExportFormat.Step);

        Assert.Equal(Path.Combine(output, "Part_STEP.step"), Assert.Single(result).OutputPath);
    }

    [Fact]
    public void ThicknessTokenUsesCandidateThickness()
    {
        var output = Path.Combine(_root, "output");
        var candidate = new ExportCandidate
        {
            FullPath = @"C:\models\a.ipt",
            DisplayName = "Part",
            ThicknessMm = 3,
            ThicknessValue = 3,
            LengthUnit = DocumentLengthUnit.Millimeter
        };

        var result = new NamingPreviewService().Build(output, "{doc:Name}_{Thickness}",
            CollisionMode.Version, new[] { candidate });

        Assert.Equal(Path.Combine(output, "Part_" + candidate.ThicknessDisplay + ".dxf"), Assert.Single(result).OutputPath);
    }

    [Fact]
    public void SheetTokensUseCandidateMetadata()
    {
        var output = Path.Combine(_root, "output");
        var candidate = new ExportCandidate
        {
            FullPath = @"C:\models\a.idw",
            DisplayName = "Drawing",
            SheetNumber = "A2",
            SheetName = "Layout"
        };

        var result = new NamingPreviewService().Build(output, "{sheet:Number}_{sheet:Name}",
            CollisionMode.Version, new[] { candidate });

        Assert.Equal(Path.Combine(output, "A2_Layout.dxf"), Assert.Single(result).OutputPath);
    }

    public void Dispose()
    {
        if (Directory.Exists(_root))
            Directory.Delete(_root, recursive: true);
    }
}

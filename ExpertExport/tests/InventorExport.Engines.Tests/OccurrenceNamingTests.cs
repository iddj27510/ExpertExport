using System;
using System.IO;
using InventorExport.Engines;
using Xunit;

namespace InventorExport.Engines.Tests;

public sealed class OccurrenceNamingTests
{
    [Fact]
    public void OccurrencePathTokenDistinguishesEveryOccurrenceCandidates()
    {
        var root = Path.Combine(Path.GetTempPath(), "ExpertExport-OccurrenceNaming-" + Guid.NewGuid().ToString("N"));
        try
        {
            var candidates = new[]
            {
                new ExportCandidate
                {
                    FullPath = @"C:\fixtures\Part.ipt", DisplayName = "Part", Qty = 1,
                    OccurrencePath = "Root/First", ScopeRoot = "ActiveAssemblyTree"
                },
                new ExportCandidate
                {
                    FullPath = @"C:\fixtures\Part.ipt", DisplayName = "Part", Qty = 1,
                    OccurrencePath = "Root/Second", ScopeRoot = "ActiveAssemblyTree"
                }
            };

            var result = new NamingPreviewService().Build(root, "{doc:Name}_{occ:Path}",
                CollisionMode.Version, candidates);

            Assert.Equal(Path.Combine(root, "Part_Root_First.dxf"), result[0].OutputPath);
            Assert.Equal(Path.Combine(root, "Part_Root_Second.dxf"), result[1].OutputPath);
            Assert.All(result, item => Assert.False(item.HasError));
        }
        finally { if (Directory.Exists(root)) Directory.Delete(root, true); }
    }

    [Fact]
    public void QuantityAndScopeTokensAreResolved()
    {
        var root = Path.Combine(Path.GetTempPath(), "ExpertExport-QuantityNaming-" + Guid.NewGuid().ToString("N"));
        try
        {
            var candidate = new ExportCandidate
            {
                FullPath = @"C:\fixtures\Part.ipt", DisplayName = "Part", Qty = 3,
                ScopeRoot = "ActiveAssemblyTree"
            };

            var item = Assert.Single(new NamingPreviewService().Build(root,
                "{doc:Name}_q{qty}_{scope:Root}", CollisionMode.Version, new[] { candidate }));

            Assert.Equal(Path.Combine(root, "Part_q3_ActiveAssemblyTree.dxf"), item.OutputPath);
            Assert.False(item.HasError);
        }
        finally { if (Directory.Exists(root)) Directory.Delete(root, true); }
    }

    [Fact]
    public void OccurrenceNameTokenUsesLastSegment()
    {
        var root = Path.Combine(Path.GetTempPath(), "ExpertExport-OccurrenceName-" + Guid.NewGuid().ToString("N"));
        try
        {
            var candidate = new ExportCandidate
            {
                FullPath = @"C:\fixtures\Part.ipt", DisplayName = "Part", Qty = 1,
                OccurrencePath = "Root/Assembly/Leaf"
            };

            var item = Assert.Single(new NamingPreviewService().Build(root,
                "{doc:Name}_{occ:Name}", CollisionMode.Version, new[] { candidate }));

            Assert.Equal(Path.Combine(root, "Part_Leaf.dxf"), item.OutputPath);
        }
        finally { if (Directory.Exists(root)) Directory.Delete(root, true); }
    }
}

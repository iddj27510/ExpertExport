using System;
using System.IO;
using InventorExport.Core;
using InventorExport.Engines;
using Xunit;

namespace InventorExport.Engines.Tests;

public sealed class ExportFormatNamingTests
{
    [Fact]
    public void StepPreviewUsesStepExtensionAndVersionSuffix()
    {
        var root = Path.Combine(Path.GetTempPath(), "ExpertExportStepNaming", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        try
        {
            File.WriteAllText(Path.Combine(root, "Part.step"), "existing");
            var service = new NamingPreviewService();
            var candidate = new ExportCandidate
            {
                FullPath = Path.Combine(root, "Part.ipt"),
                DisplayName = "Part"
            };
            var result = service.Build(root, "{doc:Name}", CollisionMode.Version,
                new[] { candidate, candidate }, null, ExportFormat.Step);
            Assert.Equal(Path.Combine(root, "Part_v0001.step"), result[0].OutputPath);
            Assert.Equal(Path.Combine(root, "Part_v0002.step"), result[1].OutputPath);
        }
        finally
        {
            Directory.Delete(root, true);
        }
    }
}
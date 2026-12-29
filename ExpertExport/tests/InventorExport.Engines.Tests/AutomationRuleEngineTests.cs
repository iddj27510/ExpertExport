using System;
using System.IO;
using System.Linq;
using InventorExport.Engines;
using Xunit;

namespace InventorExport.Engines.Tests;

public sealed class AutomationRuleEngineTests
{
    [Fact]
    public void EvaluateFolder_AppliesIncludeExcludeAndSupportedExtensions()
    {
        var root = Path.Combine(Path.GetTempPath(), "ExpertExport-Automation-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        try
        {
            File.WriteAllText(Path.Combine(root, "Keep.ipt"), "x");
            File.WriteAllText(Path.Combine(root, "Skip.iam"), "x");
            File.WriteAllText(Path.Combine(root, "Drawing.idw"), "x");
            var profile = new AutomationProfile
            {
                InputFolder = root,
                IncludePattern = "*",
                ExcludePattern = "Skip.*"
            };

            var matches = AutomationRuleEngine.EvaluateFolder(profile);
            var matched = matches.Where(match => match.Matched).ToArray();

            Assert.Equal(2, matches.Count);
            Assert.Single(matched);
            Assert.Equal("Keep.ipt", Path.GetFileName(matched[0].SourcePath));
            Assert.Contains(matches, match => !match.Matched && Path.GetFileName(match.SourcePath) == "Skip.iam");
        }
        finally { Directory.Delete(root, true); }
    }

    [Fact]
    public void EvaluateFolder_Bounded_ReturnsMaxPlusOneMatchedEntries()
    {
        var root = Path.Combine(Path.GetTempPath(), "ExpertExport-Automation-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        try
        {
            for (var index = 0; index < 5; index++)
                File.WriteAllText(Path.Combine(root, $"Keep{index}.ipt"), "x");
            File.WriteAllText(Path.Combine(root, "Skip.iam"), "x");
            File.WriteAllText(Path.Combine(root, "Notes.txt"), "x");
            var profile = new AutomationProfile
            {
                InputFolder = root,
                IncludePattern = "Keep*",
                ExcludePattern = "Skip.*"
            };

            var matches = AutomationRuleEngine.EvaluateFolder(profile, 2);

            Assert.Equal(3, matches.Count);
            Assert.All(matches, match =>
            {
                Assert.True(match.Matched);
                Assert.StartsWith("Keep", Path.GetFileName(match.SourcePath), StringComparison.Ordinal);
            });
        }
        finally { Directory.Delete(root, true); }
    }

    [Fact]
    public void EvaluateFolder_Bounded_RejectsNegativeLimit()
    {
        var profile = new AutomationProfile { InputFolder = Path.GetTempPath() };
        Assert.Throws<ArgumentOutOfRangeException>(() => AutomationRuleEngine.EvaluateFolder(profile, -1));
    }

    [Fact]
    public void EvaluateFolder_IncludesSubfolders_WhenEnabled()
    {
        var root = Path.Combine(Path.GetTempPath(), "ExpertExport-Automation-" + Guid.NewGuid().ToString("N"));
        var sub = Path.Combine(root, "sub");
        Directory.CreateDirectory(sub);
        try
        {
            File.WriteAllText(Path.Combine(sub, "Nested.iam"), "x");
            var profile = new AutomationProfile { InputFolder = root, IncludeSubfolders = true };

            var matches = AutomationRuleEngine.EvaluateFolder(profile);

            Assert.Single(matches);
            Assert.Equal("Nested.iam", Path.GetFileName(matches[0].SourcePath));
        }
        finally { Directory.Delete(root, true); }
    }
}

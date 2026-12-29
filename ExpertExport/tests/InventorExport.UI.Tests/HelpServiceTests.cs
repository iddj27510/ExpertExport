using System;
using System.IO;
using System.Text.RegularExpressions;
using InventorExport.UI;
using Xunit;

namespace InventorExport.UI.Tests;

public sealed class HelpServiceTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), "ExpertExport-HelpTests", Guid.NewGuid().ToString("N"));

    [Fact]
    public void HelpResourceIsEmbeddedInUiAssembly()
    {
        using var stream = typeof(HelpService).Assembly.GetManifestResourceStream("ExpertExport.Help.index.html");

        Assert.NotNull(stream);
        Assert.True(stream!.Length > 0);
    }

    [Fact]
    public void MaterializeHelpCreatesStandaloneHtml()
    {
        var path = HelpService.MaterializeHelp(_root);

        Assert.Equal(Path.Combine(_root, "index.html"), path);
        Assert.True(File.Exists(path));
        var html = File.ReadAllText(path);
        Assert.Contains("<!doctype html>", html, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("Expert Export Help", html, StringComparison.Ordinal);
    }

    [Fact]
    public void MaterializeHelpReplacesStaleContent()
    {
        Directory.CreateDirectory(_root);
        var path = Path.Combine(_root, "index.html");
        File.WriteAllText(path, "stale");

        var result = HelpService.MaterializeHelp(_root);

        Assert.Equal(path, result);
        Assert.Contains("Quick start", File.ReadAllText(result), StringComparison.Ordinal);
    }

    [Fact]
    public void HelpDocumentContainsRequiredAnchorsAndNoNetworkDependencies()
    {
        var html = File.ReadAllText(HelpService.MaterializeHelp(_root));
        var markup = Regex.Replace(html, @"<!--.*?-->", string.Empty, RegexOptions.Singleline);

        foreach (var anchor in new[] { "quick-start", "editions", "naming", "formats", "presets", "shortcuts", "troubleshooting", "faq", "privacy", "evidence" })
            Assert.Contains("id=\"" + anchor + "\"", html, StringComparison.Ordinal);
        Assert.DoesNotContain("http://", markup, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("https://", markup, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("<script src=", markup, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("<link ", markup, StringComparison.OrdinalIgnoreCase);
    }

    [Theory]
    [InlineData("QuickStart", "quick-start")]
    [InlineData("shortcuts", "shortcuts")]
    [InlineData("Troubleshooting", "troubleshooting")]
    [InlineData("naming", "naming")]
    [InlineData("formats", "formats")]
    [InlineData("presets", "presets")]
    [InlineData("faq", "faq")]
    [InlineData("privacy", "privacy")]
    [InlineData("evidence", "evidence")]
    [InlineData("unknown", "quick-start")]
    [InlineData(null, "quick-start")]
    public void NormalizeTopicMapsSupportedTopics(string? topic, string expected)
    {
        Assert.Equal(expected, HelpService.NormalizeTopic(topic));
    }

    [Fact]
    public void GetHelpLaunchUriUsesFileSchemeAndNormalizedAnchor()
    {
        var uri = HelpService.GetHelpLaunchUri(_root, "Naming");

        Assert.StartsWith("file:///", uri, StringComparison.OrdinalIgnoreCase);
        Assert.EndsWith("#naming", uri, StringComparison.Ordinal);
    }
    [Fact]
    public void GetHelpUriAppendsNormalizedAnchor()
    {
        var uri = HelpService.GetHelpUri(_root, "Naming");

        Assert.Equal(Path.Combine(_root, "index.html") + "#naming", uri);
    }

    public void Dispose()
    {
        if (Directory.Exists(_root))
            Directory.Delete(_root, recursive: true);
    }
}

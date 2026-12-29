using System;
using System.IO;
using InventorExport.Core;
using InventorExport.Core.Automation;
using Xunit;

namespace InventorExport.Engines.Tests;

public sealed class QuickExportRequestFactoryTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), "ExpertExportQuickExportTests", Guid.NewGuid().ToString("N"));

    public QuickExportRequestFactoryTests()
    {
        Directory.CreateDirectory(_root);
    }

    [Fact]
    public void CreateUsesSavedSettingsAndNormalizesStepAp214()
    {
        var source = Path.Combine(_root, "Part.ipt");
        File.WriteAllText(source, "test");
        var settings = new UserSettings(Path.Combine(_root, "settings.json"));
        settings.SetValue("User", "OutputFolder", _root);
        settings.SetValue("User", "FileNameTemplate", "{doc:Name}-QUICK");
        settings.SetValue("User", "ExportFormat", "STEP AP214");
        settings.SetValue("User", "CollisionMode", "SKIP");
        settings.SetValue("User", "DxfVersion", "2018");
        settings.SetValue("User", "KeepFlatPattern", true);
        settings.SetValue("User", "OuterProfileLayer", "7");
        settings.SetValue("User", "InteriorProfilesLayer", "8");

        var request = QuickExportRequestFactory.Create(settings, source);

        Assert.Equal(source, request.SourcePath);
        Assert.Equal(_root, request.OutputFolder);
        Assert.Equal("{doc:Name}-QUICK", request.FileNameTemplate);
        Assert.Equal("STEP", request.Format);
        Assert.Equal("SKIP", request.CollisionMode);
        Assert.Equal("2018", request.DxfVersion);
        Assert.True(request.KeepFlatPattern);
        Assert.Equal("7", request.OuterProfileLayer);
        Assert.Equal("8", request.InteriorProfilesLayer);
        Assert.Equal("quick-export", request.AutomationProfileId);
        Assert.StartsWith("quick:", request.IdempotencyKey);
    }

    [Fact]
    public void CreateUsesPdfWhenSavedFormatIsPdf()
    {
        var source = Path.Combine(_root, "Part.ipt");
        File.WriteAllText(source, "test");
        var settings = new UserSettings(Path.Combine(_root, "settings.json"));
        settings.SetValue("User", "OutputFolder", _root);
        settings.SetValue("User", "ExportFormat", "PDF");

        var request = QuickExportRequestFactory.Create(settings, source);

        Assert.Equal("PDF", request.Format);
    }

    [Fact]
    public void CreateUsesStlWhenSavedFormatIsStl()
    {
        var source = Path.Combine(_root, "Part.ipt");
        File.WriteAllText(source, "test");
        var settings = new UserSettings(Path.Combine(_root, "settings.json"));
        settings.SetValue("User", "OutputFolder", _root);
        settings.SetValue("User", "ExportFormat", "STL");

        var request = QuickExportRequestFactory.Create(settings, source);

        Assert.Equal("STL", request.Format);
    }

    [Fact]
    public void CreateRejectsMissingOutputFolder()
    {
        var source = Path.Combine(_root, "Part.ipt");
        File.WriteAllText(source, "test");
        var settings = new UserSettings(Path.Combine(_root, "settings.json"));
        settings.SetValue("User", "OutputFolder", string.Empty);

        Assert.Throws<ArgumentException>(() => QuickExportRequestFactory.Create(settings, source));
    }

    [Fact]
    public void CreateRejectsMissingSourceDocument()
    {
        var settings = new UserSettings(Path.Combine(_root, "settings.json"));
        settings.SetValue("User", "OutputFolder", _root);

        Assert.Throws<FileNotFoundException>(() =>
            QuickExportRequestFactory.Create(settings, Path.Combine(_root, "Missing.ipt")));
    }

    public void Dispose()
    {
        if (Directory.Exists(_root))
            Directory.Delete(_root, true);
    }
}
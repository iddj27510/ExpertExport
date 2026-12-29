using System;
using System.IO;
using InventorExport.Core;
using Xunit;

namespace InventorExport.Engines.Tests;

public sealed class UserSettingsTransferTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), "ExpertExport-Settings-Tests", Guid.NewGuid().ToString("N"));

    public UserSettingsTransferTests() => Directory.CreateDirectory(_root);

    [Fact]
    public void ExportImportRoundTripPreservesSettings()
    {
        var source = new UserSettings(Path.Combine(_root, "source.json"));
        source.SetUserLevel("ADVANCED");
        source.SetValue("User", "OutputFolder", @"D:\DXF");
        source.SetValue("User", "FileNameTemplate", "{doc:Name}-{rev}");
        source.SetValue("User", "SessionHistoryEnabled", true);
        source.Save();
        var export = Path.Combine(_root, "export.json");
        source.Export(export);
        Assert.True(File.Exists(export));

        var target = new UserSettings(Path.Combine(_root, "target.json"));
        target.Import(export);
        Assert.Equal("ADVANCED", target.UserLevel);
        Assert.Equal(@"D:\DXF", target.OutputFolder);
        Assert.Equal("{doc:Name}-{rev}", target.FileNameTemplate);
        Assert.True(target.SessionHistoryEnabled);
    }

    [Fact]
    public void ImportRejectsFutureSchemaAndPreservesCurrentSettings()
    {
        var settings = new UserSettings(Path.Combine(_root, "settings.json"));
        settings.SetUserLevel("BASIC");
        settings.Save();
        var import = Path.Combine(_root, "future.json");
        File.WriteAllText(import, "{\"SchemaVersion\":99,\"Machine\":{}}");
        Assert.Throws<NotSupportedException>(() => settings.Import(import));
        Assert.Equal("BASIC", settings.UserLevel);
    }

    [Fact]
    public void ImportRejectsNonSettingsJsonAndPreservesCurrentSettings()
    {
        var settings = new UserSettings(Path.Combine(_root, "settings.json"));
        settings.SetUserLevel("STANDARD");
        settings.Save();
        var import = Path.Combine(_root, "other.json");
        File.WriteAllText(import, "{\"hello\":\"world\"}");
        Assert.Throws<InvalidDataException>(() => settings.Import(import));
        Assert.Equal("STANDARD", settings.UserLevel);
    }

    [Fact]
    public void ImportCreatesSafetyCopyOfExistingSettings()
    {
        var settings = new UserSettings(Path.Combine(_root, "settings.json"));
        settings.SetUserLevel("BASIC");
        settings.Save();
        var export = Path.Combine(_root, "export.json");
        var source = new UserSettings(Path.Combine(_root, "source.json"));
        source.SetUserLevel("ADVANCED");
        source.Save();
        source.Export(export);
        var safety = settings.Import(export);
        Assert.True(File.Exists(safety));
        Assert.Equal("ADVANCED", settings.UserLevel);
    }

    public void Dispose()
    {
        try { Directory.Delete(_root, true); } catch { }
    }
}
using System;
using System.IO;
using InventorExport.Core;
using Xunit;

namespace InventorExport.Engines.Tests;

public sealed class ResetToDefaultsTests
{
    [Fact]
    public void ResetToDefaultsRestoresFactoryValuesAndKeepsBackup()
    {
        var root = Path.Combine(Path.GetTempPath(), "ExpertExportTests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        try
        {
            var path = Path.Combine(root, "settings.json");
            var settings = new UserSettings(path);
            settings.SetUserLevel("ADVANCED");
            settings.SetValue("User", "OutputFolder", root);
            settings.SetValue("Project", "IncludeSubfolders", true);
            settings.Save();

            var backup = settings.ResetToDefaults();

            Assert.Equal("STANDARD", settings.UserLevel);
            Assert.Equal(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), settings.OutputFolder);
            Assert.False(settings.IncludeSubfolders);
            Assert.True(File.Exists(backup));
        }
        finally
        {
            if (Directory.Exists(root)) Directory.Delete(root, true);
        }
    }

    [Fact]
    public void ClearAllRemovesPresetsAndKeepsBackup()
    {
        var root = Path.Combine(Path.GetTempPath(), "ExpertExportTests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        try
        {
            var path = Path.Combine(root, "presets.json");
            var store = new ExportPresetStore(path);
            store.SavePreset(new ExportPreset { Name = "Reset test", OutputFolder = root, FileNameTemplate = "{doc:Name}" });
            Assert.Single(store.Presets);

            var backup = store.ClearAll();

            Assert.Empty(store.Presets);
            Assert.True(File.Exists(backup));
        }
        finally
        {
            if (Directory.Exists(root)) Directory.Delete(root, true);
        }
    }
}
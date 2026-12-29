using System;
using System.IO;
using System.Linq;
using InventorExport.Core;
using Xunit;

namespace InventorExport.Engines.Tests;

public sealed class ExportPresetStoreTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), "ExpertExport_PresetTests_" + Guid.NewGuid().ToString("N"));

    public ExportPresetStoreTests() => Directory.CreateDirectory(_root);

    [Fact]
    public void SaveAndLoadRoundTripsPresetValues()
    {
        var path = Path.Combine(_root, "presets.json");
        var store = new ExportPresetStore(path);
        store.SavePreset(new ExportPreset
        {
            Name = "Sheet Metal",
            OutputFolder = @"D:\exports",
            FileNameTemplate = "{doc:Name}_{date:yyyy-MM-dd}",
            CollisionMode = "SKIP",
            DxfVersion = "2018",
            KeepFlatPattern = true,
            SourceMode = "FOLDER",
            SourceFolder = @"D:\models",
            IncludeSubfolders = true,
            IncludeAssemblies = false,
            AutoCollect = false
        });

        var reloaded = new ExportPresetStore(path).Get("sheet metal");
        Assert.NotNull(reloaded);
        Assert.Equal(@"D:\exports", reloaded!.OutputFolder);
        Assert.Equal("SKIP", reloaded.CollisionMode);
        Assert.Equal("FOLDER", reloaded.SourceMode);
        Assert.True(reloaded.IncludeSubfolders);
        Assert.False(reloaded.AutoCollect);
    }

    [Fact]
    public void ZipCompressionRoundTripsThroughPreset()
    {
        var path = Path.Combine(_root, "presets.json");
        var store = new ExportPresetStore(path);
        store.SavePreset(new ExportPreset { Name = "Fast ZIP", ZipCompression = "FASTEST" });

        Assert.Equal("FASTEST", new ExportPresetStore(path).Get("Fast ZIP")!.ZipCompression);
    }

    [Fact]
    public void PdfFormatRoundTripsThroughPreset()
    {
        var path = Path.Combine(_root, "presets.json");
        var store = new ExportPresetStore(path);
        store.SavePreset(new ExportPreset { Name = "PDF", ExportFormat = "PDF" });

        Assert.Equal("PDF", new ExportPresetStore(path).Get("PDF")!.ExportFormat);
    }

    [Fact]
    public void StlFormatRoundTripsThroughPreset()
    {
        var path = Path.Combine(_root, "presets.json");
        var store = new ExportPresetStore(path);
        store.SavePreset(new ExportPreset { Name = "STL", ExportFormat = "STL" });

        Assert.Equal("STL", new ExportPresetStore(path).Get("STL")!.ExportFormat);
    }

    [Fact]
    public void TargetLengthUnitRoundTripsThroughPreset()
    {
        var path = Path.Combine(_root, "presets.json");
        var store = new ExportPresetStore(path);
        store.SavePreset(new ExportPreset { Name = "Metric STL", ExportFormat = "STL", TargetLengthUnit = "Millimeter" });

        Assert.Equal("Millimeter", new ExportPresetStore(path).Get("Metric STL")!.TargetLengthUnit);
    }

    [Fact]
    public void InvalidTargetLengthUnitIsRejected()
    {
        var store = new ExportPresetStore(Path.Combine(_root, "presets.json"));
        Assert.Throws<ArgumentException>(() => store.SavePreset(new ExportPreset { Name = "Bad Unit", TargetLengthUnit = "Yard" }));
    }

    [Fact]
    public void InvalidZipCompressionIsRejected()
    {
        var store = new ExportPresetStore(Path.Combine(_root, "presets.json"));
        Assert.Throws<ArgumentException>(() => store.SavePreset(new ExportPreset { Name = "Bad ZIP", ZipCompression = "MAXIMUM" }));
    }

    [Fact]
    public void SavePresetUpsertsCaseInsensitiveName()
    {
        var path = Path.Combine(_root, "presets.json");
        var store = new ExportPresetStore(path);
        store.SavePreset(new ExportPreset { Name = "Default", DxfVersion = "2013" });
        store.SavePreset(new ExportPreset { Name = "default", DxfVersion = "2018" });

        var preset = Assert.Single(store.Presets);
        Assert.Equal("default", preset.Name);
        Assert.Equal("2018", preset.DxfVersion);
    }

    [Fact]
    public void ReturnedPresetIsAnIsolatedCopy()
    {
        var store = new ExportPresetStore(Path.Combine(_root, "presets.json"));
        store.SavePreset(new ExportPreset { Name = "Default", DxfVersion = "2018" });
        store.Get("Default")!.DxfVersion = "R12";
        Assert.Equal("2018", store.Get("Default")!.DxfVersion);
    }

    [Fact]
    public void DeletePresetRemovesOnlyMatchingName()
    {
        var path = Path.Combine(_root, "presets.json");
        var store = new ExportPresetStore(path);
        store.SavePreset(new ExportPreset { Name = "A" });
        store.SavePreset(new ExportPreset { Name = "B" });

        Assert.True(store.DeletePreset("a"));
        Assert.False(store.DeletePreset("A"));
        Assert.Equal("B", Assert.Single(new ExportPresetStore(path).Presets).Name);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("bad/name")]
    [InlineData("bad\\name")]
    public void InvalidPresetNamesAreRejected(string name)
    {
        var store = new ExportPresetStore(Path.Combine(_root, "presets.json"));
        Assert.Throws<ArgumentException>(() => store.SavePreset(new ExportPreset { Name = name }));
    }

    [Fact]
    public void SavePresetIoFailureKeepsPreviousPreset()
    {
        var path = Path.Combine(_root, "presets.json");
        var store = new ExportPresetStore(path);
        store.SavePreset(new ExportPreset { Name = "Default", DxfVersion = "2013" });

        File.Delete(path);
        Directory.CreateDirectory(path);

        Assert.ThrowsAny<IOException>(() => store.SavePreset(new ExportPreset { Name = "Default", DxfVersion = "2018" }));
        var preset = store.Get("Default");
        Assert.NotNull(preset);
        Assert.Equal("2013", preset!.DxfVersion);
        Assert.Empty(Directory.GetFiles(_root, "presets.json.tmp-*"));
    }

    [Fact]
    public void DeletePresetIoFailureKeepsPreset()
    {
        var path = Path.Combine(_root, "presets.json");
        var store = new ExportPresetStore(path);
        store.SavePreset(new ExportPreset { Name = "A" });
        store.SavePreset(new ExportPreset { Name = "B" });

        File.Delete(path);
        Directory.CreateDirectory(path);

        Assert.ThrowsAny<IOException>(() => store.DeletePreset("A"));
        Assert.Equal(2, store.Presets.Count);
        Assert.NotNull(store.Get("A"));
        Assert.NotNull(store.Get("B"));
        Assert.Empty(Directory.GetFiles(_root, "presets.json.tmp-*"));
    }

    [Fact]
    public void ClearAllIoFailureKeepsPresetList()
    {
        var path = Path.Combine(_root, "presets.json");
        var store = new ExportPresetStore(path);
        store.SavePreset(new ExportPreset { Name = "A" });
        store.SavePreset(new ExportPreset { Name = "B" });

        File.Delete(path);
        Directory.CreateDirectory(path);

        Assert.ThrowsAny<IOException>(() => store.ClearAll());
        Assert.Equal(2, store.Presets.Count);
        Assert.NotNull(store.Get("A"));
        Assert.NotNull(store.Get("B"));
        Assert.Empty(Directory.GetFiles(_root, "presets.json.tmp-*"));
    }

    [Fact]
    public void CorruptFileIsBackedUpAndStoreStartsEmpty()
    {
        var path = Path.Combine(_root, "presets.json");
        File.WriteAllText(path, "{ not json");
        var store = new ExportPresetStore(path);

        Assert.Empty(store.Presets);
        Assert.NotNull(store.LastLoadWarning);
        Assert.Contains(Directory.GetFiles(_root, "presets.json.corrupt.*.bak"), file => File.Exists(file));
    }

    public void Dispose()
    {
        if (Directory.Exists(_root))
            Directory.Delete(_root, recursive: true);
    }
}
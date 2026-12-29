using System;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using InventorExport.Engines.Support;
using Xunit;

namespace InventorExport.Engines.Tests;

public sealed class SupportBundleServiceTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), "ExpertExport_SupportBundle_" + Guid.NewGuid().ToString("N"));

    public SupportBundleServiceTests() => Directory.CreateDirectory(_root);

    [Fact]
    public void PreviewListsRecentLogsWithoutCreatingZip()
    {
        var logs = Directory.CreateDirectory(Path.Combine(_root, "logs")).FullName;
        File.WriteAllText(Path.Combine(logs, "ExpertExport_Test.log"), "PASS");
        var service = new SupportBundleService();

        var preview = service.Preview(Options(logs));

        Assert.Contains(preview.Entries, entry => entry.RelativePath == "logs/ExpertExport_Test.log");
        Assert.Contains("SUPPORT EMAIL", preview.PreviewText);
        Assert.Empty(Directory.GetFiles(_root, "*.zip"));
    }

    [Fact]
    public void PreviewIncludesDailyLocalLogFiles()
    {
        var logs = Directory.CreateDirectory(Path.Combine(_root, "logs")).FullName;
        var daily = Path.Combine(logs, "ExpertExport-" + DateTime.Today.ToString("yyyy-MM-dd") + ".log");
        File.WriteAllText(daily, "PASS");
        var service = new SupportBundleService();

        var preview = service.Preview(Options(logs));

        Assert.Contains(preview.Entries, entry => entry.RelativePath == "logs/" + Path.GetFileName(daily));
    }

    [Fact]
    public void CreateBuildsZipWithLogsEnvironmentManifestAndHash()
    {
        var logs = Directory.CreateDirectory(Path.Combine(_root, "logs")).FullName;
        File.WriteAllText(Path.Combine(logs, "ExpertExport_Test.log"), "PASS | test");
        var service = new SupportBundleService();

        var result = service.Create(Options(logs));

        Assert.True(File.Exists(result.ZipPath));
        Assert.Equal(64, result.Sha256.Length);
        using var zip = ZipFile.OpenRead(result.ZipPath);
        Assert.NotNull(zip.GetEntry("logs/ExpertExport_Test.log"));
        Assert.NotNull(zip.GetEntry("environment.txt"));
        Assert.NotNull(zip.GetEntry("support-report.txt"));
        Assert.NotNull(zip.GetEntry("manifest.csv"));
        Assert.Contains("SHA256: " + result.Sha256, result.EmailDraft);
    }

    [Fact]
    public void SettingsSummaryIncludesOnlySafeKeys()
    {
        var logs = Directory.CreateDirectory(Path.Combine(_root, "logs")).FullName;
        var settings = Path.Combine(_root, "settings.json");
        File.WriteAllText(settings, "{\"AutoCollect\":true,\"OutputFolder\":\"C:\\\\secret\",\"FileNameTemplate\":\"secret\",\"DxfVersion\":\"2018\"}");
        var options = Options(logs);
        options.SettingsPath = settings;
        options.IncludeSettingsSummary = true;
        var service = new SupportBundleService();

        var result = service.Create(options);

        using var zip = ZipFile.OpenRead(result.ZipPath);
        var entry = zip.GetEntry("settings-summary.txt");
        Assert.NotNull(entry);
        using var reader = new StreamReader(entry!.Open());
        var text = reader.ReadToEnd();
        Assert.Contains("AutoCollect=true", text);
        Assert.Contains("DxfVersion=\"2018\"", text);
        Assert.DoesNotContain("secret", text);
        Assert.DoesNotContain("OutputFolder", text);
    }

    [Fact]
    public void OversizedLogIsTruncatedToBundleLimit()
    {
        var logs = Directory.CreateDirectory(Path.Combine(_root, "logs")).FullName;
        File.WriteAllText(Path.Combine(logs, "ExpertExport_Large.log"), new string('X', 4096));
        var options = Options(logs);
        options.MaxLogBytesPerFile = 1024;
        var service = new SupportBundleService();

        var result = service.Create(options);

        using var zip = ZipFile.OpenRead(result.ZipPath);
        var entry = zip.GetEntry("logs/ExpertExport_Large.log");
        Assert.NotNull(entry);
        Assert.True(entry!.Length <= 1024);
        Assert.Contains(result.Preview.Warnings, warning => warning.Contains("truncated"));
    }

    [Fact]
    public void EveryPreviewEntryExistsInCreatedZip()
    {
        var logs = Directory.CreateDirectory(Path.Combine(_root, "logs")).FullName;
        File.WriteAllText(Path.Combine(logs, "ExpertExport_Test.log"), "PASS");
        var options = Options(logs);
        var service = new SupportBundleService();
        var preview = service.Preview(options);

        var result = service.Create(options);

        using var zip = ZipFile.OpenRead(result.ZipPath);
        foreach (var entry in preview.Entries)
            Assert.NotNull(zip.GetEntry(entry.RelativePath));
    }

    [Fact]
    public void ManifestHashesMatchEveryEntry()
    {
        var logs = Directory.CreateDirectory(Path.Combine(_root, "logs")).FullName;
        File.WriteAllText(Path.Combine(logs, "ExpertExport_Test.log"), "PASS | hash test");
        var result = new SupportBundleService().Create(Options(logs));

        using var zip = ZipFile.OpenRead(result.ZipPath);
        var rows = ReadEntry(zip, "manifest.csv").Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries).Skip(1).ToArray();
        Assert.NotEmpty(rows);
        foreach (var row in rows)
        {
            var parts = row.Split(',');
            Assert.Equal(3, parts.Length);
            var entry = zip.GetEntry(parts[0]);
            Assert.NotNull(entry);
            using var stream = entry!.Open();
            using var sha = SHA256.Create();
            var hash = BitConverter.ToString(sha.ComputeHash(stream)).Replace("-", string.Empty).ToUpperInvariant();
            Assert.Equal(parts[2], hash);
        }
    }

    [Fact]
    public void OldLogsAreExcludedFromPreview()
    {
        var logs = Directory.CreateDirectory(Path.Combine(_root, "logs")).FullName;
        var oldLog = Path.Combine(logs, "ExpertExport_Old.log");
        File.WriteAllText(oldLog, "old");
        File.SetLastWriteTimeUtc(oldLog, DateTime.UtcNow.AddDays(-30));
        var options = Options(logs);
        options.LogDays = 14;

        var preview = new SupportBundleService().Preview(options);

        Assert.DoesNotContain(preview.Entries, entry => entry.RelativePath.EndsWith("ExpertExport_Old.log", StringComparison.Ordinal));
    }

    [Fact]
    public void TotalLogLimitIsEnforced()
    {
        var logs = Directory.CreateDirectory(Path.Combine(_root, "logs")).FullName;
        File.WriteAllText(Path.Combine(logs, "ExpertExport_One.log"), new string('A', 1024));
        File.WriteAllText(Path.Combine(logs, "ExpertExport_Two.log"), new string('B', 1024));
        var options = Options(logs);
        options.MaxLogBytesPerFile = 1024;
        options.MaxTotalLogBytes = 1500;

        var result = new SupportBundleService().Create(options);

        using var zip = ZipFile.OpenRead(result.ZipPath);
        var total = zip.Entries.Where(entry => entry.FullName.StartsWith("logs/", StringComparison.Ordinal)).Sum(entry => entry.Length);
        Assert.True(total <= 1500);
        Assert.Contains(result.Preview.Warnings, warning => warning.Contains("Total log size limit", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void CreateNeverIncludesNonLogSourceFiles()
    {
        var logs = Directory.CreateDirectory(Path.Combine(_root, "logs")).FullName;
        File.WriteAllText(Path.Combine(logs, "ExpertExport_Test.log"), "PASS");
        File.WriteAllText(Path.Combine(logs, "model.ipt"), "secret model");
        File.WriteAllText(Path.Combine(logs, "drawing.dxf"), "secret drawing");
        File.WriteAllText(Path.Combine(logs, "settings.json"), "{\"OutputFolder\":\"secret\"}");

        var result = new SupportBundleService().Create(Options(logs));

        using var zip = ZipFile.OpenRead(result.ZipPath);
        Assert.DoesNotContain(zip.Entries, entry => entry.FullName.EndsWith(".ipt", StringComparison.OrdinalIgnoreCase));
        Assert.DoesNotContain(zip.Entries, entry => entry.FullName.EndsWith(".dxf", StringComparison.OrdinalIgnoreCase));
        Assert.DoesNotContain(zip.Entries, entry => entry.FullName.EndsWith(".json", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void NoCompressionProducesLargerZipThanOptimalForCompressibleLogs()
    {
        var logs = Directory.CreateDirectory(Path.Combine(_root, "logs")).FullName;
        File.WriteAllText(Path.Combine(logs, "ExpertExport_Compression.log"), new string('A', 200_000));
        var optimalOptions = Options(logs);
        optimalOptions.OutputDirectory = Path.Combine(_root, "optimal");
        optimalOptions.CompressionMode = ZipCompressionMode.Optimal;
        var noneOptions = Options(logs);
        noneOptions.OutputDirectory = Path.Combine(_root, "none");
        noneOptions.CompressionMode = ZipCompressionMode.None;
        var service = new SupportBundleService();

        var optimal = service.Create(optimalOptions);
        var none = service.Create(noneOptions);

        Assert.True(new FileInfo(none.ZipPath).Length > new FileInfo(optimal.ZipPath).Length);
        Assert.Contains("ZIP compression: No compression", none.Preview.PreviewText, StringComparison.Ordinal);
    }

    [Fact]
    public void SettingsSummaryIncludesZipCompression()
    {
        var logs = Directory.CreateDirectory(Path.Combine(_root, "logs")).FullName;
        var settings = Path.Combine(_root, "settings.json");
        File.WriteAllText(settings, "{\"ZipCompression\":\"FASTEST\",\"OutputFolder\":\"secret\"}");
        var options = Options(logs);
        options.SettingsPath = settings;
        options.IncludeSettingsSummary = true;

        var result = new SupportBundleService().Create(options);

        using var zip = ZipFile.OpenRead(result.ZipPath);
        Assert.Contains("ZipCompression=\"FASTEST\"", ReadEntry(zip, "settings-summary.txt"), StringComparison.Ordinal);
        Assert.DoesNotContain("secret", ReadEntry(zip, "settings-summary.txt"), StringComparison.Ordinal);
    }

    [Fact]
    public void PreviewIncludesManifestsWithSanitizedRelativePaths()
    {
        var logs = Directory.CreateDirectory(Path.Combine(_root, "logs")).FullName;
        var manifestRoot = Directory.CreateDirectory(Path.Combine(_root, "manifests", "ExpertExport-Test")).FullName;
        File.WriteAllText(Path.Combine(manifestRoot, "ExpertExport.addin"), "manifest");
        var options = Options(logs);
        options.ManifestDirectories = new[] { manifestRoot };

        var preview = new SupportBundleService().Preview(options);

        Assert.Contains(preview.Entries, entry => entry.RelativePath == "manifests/ExpertExport-Test/ExpertExport.addin");
    }

    [Fact]
    public void CreateIncludesManifestAndEscapesCsvPath()
    {
        var logs = Directory.CreateDirectory(Path.Combine(_root, "logs")).FullName;
        var manifestRoot = Directory.CreateDirectory(Path.Combine(_root, "manifests", "ExpertExport,Test")).FullName;
        File.WriteAllText(Path.Combine(manifestRoot, "ExpertExport.addin"), "manifest");
        var options = Options(logs);
        options.ManifestDirectories = new[] { manifestRoot };

        var result = new SupportBundleService().Create(options);

        using var zip = ZipFile.OpenRead(result.ZipPath);
        Assert.NotNull(zip.GetEntry("manifests/ExpertExport,Test/ExpertExport.addin"));
        Assert.Contains("\"manifests/ExpertExport,Test/ExpertExport.addin\"", ReadEntry(zip, "manifest.csv"), StringComparison.Ordinal);
    }

    [Fact]
    public void MissingSettingsSummaryIsRecorded()
    {
        var logs = Directory.CreateDirectory(Path.Combine(_root, "logs")).FullName;
        var options = Options(logs);
        options.IncludeSettingsSummary = true;
        options.SettingsPath = Path.Combine(_root, "missing-settings.json");

        var result = new SupportBundleService().Create(options);

        using var zip = ZipFile.OpenRead(result.ZipPath);
        Assert.Contains("SETTINGS: NOT FOUND", ReadEntry(zip, "settings-summary.txt"), StringComparison.Ordinal);
    }

    [Fact]
    public void SettingsWithoutSafeKeysIsRecorded()
    {
        var logs = Directory.CreateDirectory(Path.Combine(_root, "logs")).FullName;
        var settings = Path.Combine(_root, "settings.json");
        File.WriteAllText(settings, "{\"OutputFolder\":\"secret\"}");
        var options = Options(logs);
        options.IncludeSettingsSummary = true;
        options.SettingsPath = settings;

        var result = new SupportBundleService().Create(options);

        using var zip = ZipFile.OpenRead(result.ZipPath);
        Assert.Contains("SETTINGS: PRESENT, NO SAFE VALUES PARSED", ReadEntry(zip, "settings-summary.txt"), StringComparison.Ordinal);
    }

    [Fact]
    public void EnvironmentLinesAreIncluded()
    {
        var logs = Directory.CreateDirectory(Path.Combine(_root, "logs")).FullName;
        var options = Options(logs);
        options.EnvironmentLines = new[] { "CustomSetting=Value" };

        var result = new SupportBundleService().Create(options);

        using var zip = ZipFile.OpenRead(result.ZipPath);
        Assert.Contains("CustomSetting=Value", ReadEntry(zip, "environment.txt"), StringComparison.Ordinal);
    }

    [Fact]
    public void DefaultPreviewDoesNotScanTempDirectory()
    {
        var tempLog = Path.Combine(Path.GetTempPath(), "ExpertExport_TempOnly_" + Guid.NewGuid().ToString("N") + ".log");
        File.WriteAllText(tempLog, "temp only");
        try
        {
            var options = new SupportBundleOptions
            {
                OutputDirectory = _root,
                LogDirectory = null,
                ManifestDirectories = Array.Empty<string>()
            };

            var preview = new SupportBundleService().Preview(options);

            Assert.DoesNotContain(preview.Entries, entry =>
                string.Equals(entry.SourcePath, tempLog, StringComparison.OrdinalIgnoreCase));
        }
        finally
        {
            File.Delete(tempLog);
        }
    }

    [Fact]
    public void NullOptionsThrowArgumentNullException()
    {
        var service = new SupportBundleService();

        Assert.Throws<ArgumentNullException>(() => service.Preview(null!));
        Assert.Throws<ArgumentNullException>(() => service.Create(null!));
    }

    [Fact]
    public void ZeroTotalLogLimitOmitsLogsAndAddsWarning()
    {
        var logs = Directory.CreateDirectory(Path.Combine(_root, "logs")).FullName;
        File.WriteAllText(Path.Combine(logs, "ExpertExport_Test.log"), "PASS");
        var options = Options(logs);
        options.MaxTotalLogBytes = 0;

        var result = new SupportBundleService().Create(options);

        using var zip = ZipFile.OpenRead(result.ZipPath);
        Assert.DoesNotContain(zip.Entries, entry => entry.FullName.StartsWith("logs/", StringComparison.Ordinal));
        Assert.Contains(result.Preview.Warnings, warning => warning.Contains("Total log size limit", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void ManifestTraversalRootProducesContainedRelativePath()
    {
        var logs = Directory.CreateDirectory(Path.Combine(_root, "logs")).FullName;
        var manifestRoot = Directory.CreateDirectory(Path.Combine(_root, "manifests", "ExpertExport-Test")).FullName;
        var outside = Directory.CreateDirectory(Path.Combine(manifestRoot, "outside")).FullName;
        File.WriteAllText(Path.Combine(outside, "ExpertExport.addin"), "manifest");
        var options = Options(logs);
        options.ManifestDirectories = new[] { Path.Combine(manifestRoot, "..", "ExpertExport-Test") };

        var preview = new SupportBundleService().Preview(options);
        var entry = Assert.Single(preview.Entries, item => item.Kind == "MANIFEST");
        Assert.Equal("manifests/ExpertExport-Test/outside/ExpertExport.addin", entry.RelativePath);

        var result = new SupportBundleService().Create(options);
        using var zip = ZipFile.OpenRead(result.ZipPath);
        Assert.NotNull(zip.GetEntry("manifests/ExpertExport-Test/outside/ExpertExport.addin"));
        Assert.DoesNotContain(zip.Entries, item => item.FullName.StartsWith("../", StringComparison.Ordinal));
    }

    [Fact]
    public void EnvironmentDoesNotIncludeMachineNameByDefault()
    {
        var logs = Directory.CreateDirectory(Path.Combine(_root, "logs")).FullName;
        var result = new SupportBundleService().Create(Options(logs));

        using var zip = ZipFile.OpenRead(result.ZipPath);
        var environment = ReadEntry(zip, "environment.txt");
        Assert.DoesNotContain("MachineName=", environment, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain(Environment.MachineName, environment, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void OutputDirectoryThatIsAFileIsRejected()
    {
        var logs = Directory.CreateDirectory(Path.Combine(_root, "logs")).FullName;
        var outputFile = Path.Combine(_root, "blocked-output");
        File.WriteAllText(outputFile, "x");
        var options = Options(logs);
        options.OutputDirectory = outputFile;

        Assert.Throws<IOException>(() => new SupportBundleService().Create(options));
    }

    [Fact]
    public void CreateDoesNotDeleteExistingSameTimestampPackageName()
    {
        var logs = Directory.CreateDirectory(Path.Combine(_root, "logs")).FullName;
        var options = Options(logs);
        Directory.CreateDirectory(options.OutputDirectory);
        var existing = Path.Combine(options.OutputDirectory, LogNames.SupportPackagePrefix + "-20261215-100000-000.zip");
        File.WriteAllText(existing, "preserve");

        var result = new SupportBundleService().Create(options);

        Assert.True(File.Exists(existing));
        Assert.Equal("preserve", File.ReadAllText(existing));
        Assert.NotEqual(existing, result.ZipPath);
    }

    private static string ReadEntry(ZipArchive zip, string name)
    {
        var entry = zip.GetEntry(name);
        Assert.NotNull(entry);
        using var reader = new StreamReader(entry!.Open(), Encoding.UTF8);
        return reader.ReadToEnd();
    }

    private static SupportBundleOptions Options(string logs) => new()
    {
        OutputDirectory = Path.Combine(Path.GetDirectoryName(logs)!, "out"),
        LogDirectory = logs,
        ManifestDirectories = Array.Empty<string>(),
        ApplicationVersion = "0.5.0.0",
        IncludeSettingsSummary = false
    };

    public void Dispose()
    {
        try { Directory.Delete(_root, recursive: true); }
        catch (IOException) { }
        catch (UnauthorizedAccessException) { }
    }
}

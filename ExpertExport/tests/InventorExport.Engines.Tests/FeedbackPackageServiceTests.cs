using System;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using InventorExport.Engines;
using InventorExport.Engines.Feedback;
using Xunit;

namespace InventorExport.Engines.Tests;

public sealed class FeedbackPackageServiceTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), "ExpertExport-Feedback-Tests", Guid.NewGuid().ToString("N"));

    [Fact]
    public void PreviewContainsOnlyNeutralNamesAndNoOriginalPaths()
    {
        var draft = new FeedbackDraft { Subject = "Bug", Description = "Description" };
        var attachment = new FeedbackAttachment { OriginalFileName = @"C:\secret\original-name.png", Content = new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A } };
        var preview = new FeedbackPackageService().Preview(draft, new[] { attachment }, new FeedbackPackageOptions());
        Assert.Contains("images/image-001.png", preview.PreviewText);
        Assert.DoesNotContain("original-name", preview.PreviewText);
        Assert.DoesNotContain(@"C:\secret", preview.PreviewText);
    }

    [Fact]
    public void CreateBuildsPrivateZipWithHashesAndNoOriginalNames()
    {
        Directory.CreateDirectory(_root);
        var draft = new FeedbackDraft { Subject = "Bug", Description = "Description", PrivacyConsent = true };
        var attachment = new FeedbackAttachment { OriginalFileName = "original-name.png", Content = new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A } };
        var result = new FeedbackPackageService().Create(draft, new[] { attachment }, new FeedbackPackageOptions { OutputDirectory = _root, CreatedUtc = new DateTimeOffset(2026, 12, 15, 10, 0, 0, TimeSpan.Zero) });
        Assert.True(File.Exists(result.ZipPath));
        Assert.Equal(64, result.Sha256.Length);
        using var zip = ZipFile.OpenRead(result.ZipPath);
        var names = zip.Entries.Select(entry => entry.FullName).ToList();
        Assert.Contains("feedback.txt", names);
        Assert.Contains("manifest.json", names);
        Assert.Contains("environment.txt", names);
        Assert.Contains("images/image-001.png", names);
        Assert.Contains("SHA256SUMS.txt", names);
        Assert.DoesNotContain(names, name => name.Contains("original-name"));
        Assert.DoesNotContain(names, name => name.Contains("sessions.db"));
        Assert.DoesNotContain(names, name => name.Contains("diagnostics/"));
        var feedback = zip.GetEntry("feedback.txt");
        using var reader = new StreamReader(feedback!.Open());
        Assert.Contains("Subject: Bug", reader.ReadToEnd());
    }

    [Fact]
    public void PreviewAndPackageIncludeCoarseExportTaxonomy()
    {
        Directory.CreateDirectory(_root);
        var draft = new FeedbackDraft
        {
            Subject = "Export failure",
            Description = "The export failed with a network error.",
            PrivacyConsent = true,
            IncludeDiagnostics = true,
            ExportErrorCategory = ExportErrorCategory.Network,
            ExportRecoveryAction = ExportRecoveryAction.Retry,
            ExportAttempts = 3,
            ExportRolledBack = false
        };
        var service = new FeedbackPackageService();
        var options = new FeedbackPackageOptions { OutputDirectory = _root };

        var preview = service.Preview(draft, Array.Empty<FeedbackAttachment>(), options);
        Assert.Contains("Export error category: Network", preview.PreviewText, StringComparison.Ordinal);
        Assert.Contains("Export recovery action: Retry", preview.PreviewText, StringComparison.Ordinal);
        Assert.Contains("Export attempts: 3", preview.PreviewText, StringComparison.Ordinal);
        Assert.Contains("Export rolled back: NO", preview.PreviewText, StringComparison.Ordinal);

        var result = service.Create(draft, Array.Empty<FeedbackAttachment>(), options);
        using var zip = ZipFile.OpenRead(result.ZipPath);
        var feedback = ReadEntry(zip, "feedback.txt");
        var manifest = ReadEntry(zip, "manifest.json");
        Assert.Contains("Error category: Network", feedback, StringComparison.Ordinal);
        Assert.Contains("Recovery action: Retry", feedback, StringComparison.Ordinal);
        Assert.Contains("Attempts: 3", feedback, StringComparison.Ordinal);
        Assert.Contains("Rolled back: NO", feedback, StringComparison.Ordinal);
        Assert.Contains("\"export_error_category\": \"Network\"", manifest, StringComparison.Ordinal);
        Assert.Contains("\"export_recovery_action\": \"Retry\"", manifest, StringComparison.Ordinal);
        Assert.Contains("\"export_attempts\": 3", manifest, StringComparison.Ordinal);
        Assert.Contains("\"export_rolled_back\": false", manifest, StringComparison.Ordinal);
    }

    [Fact]
    public void ExportTaxonomyIsOmittedWhenDiagnosticsAreNotSelected()
    {
        Directory.CreateDirectory(_root);
        var draft = new FeedbackDraft
        {
            Subject = "Export failure",
            Description = "The export failed with a network error.",
            PrivacyConsent = true,
            IncludeDiagnostics = false,
            ExportErrorCategory = ExportErrorCategory.Network,
            ExportRecoveryAction = ExportRecoveryAction.Retry,
            ExportAttempts = 3,
            ExportRolledBack = true
        };
        var service = new FeedbackPackageService();
        var options = new FeedbackPackageOptions { OutputDirectory = _root };

        var preview = service.Preview(draft, Array.Empty<FeedbackAttachment>(), options);
        Assert.Contains("Diagnostics: NO", preview.PreviewText, StringComparison.Ordinal);
        Assert.Contains("Export error category: None", preview.PreviewText, StringComparison.Ordinal);
        Assert.Contains("Export recovery action: None", preview.PreviewText, StringComparison.Ordinal);
        Assert.Contains("Export attempts: 0", preview.PreviewText, StringComparison.Ordinal);
        Assert.Contains("Export rolled back: NO", preview.PreviewText, StringComparison.Ordinal);
        Assert.DoesNotContain("Network", preview.PreviewText, StringComparison.Ordinal);
        Assert.DoesNotContain("Retry", preview.PreviewText, StringComparison.Ordinal);

        var result = service.Create(draft, Array.Empty<FeedbackAttachment>(), options);
        using var zip = ZipFile.OpenRead(result.ZipPath);
        var feedback = ReadEntry(zip, "feedback.txt");
        var manifest = ReadEntry(zip, "manifest.json");
        Assert.Contains("Error category: None", feedback, StringComparison.Ordinal);
        Assert.Contains("Recovery action: None", feedback, StringComparison.Ordinal);
        Assert.Contains("Attempts: 0", feedback, StringComparison.Ordinal);
        Assert.Contains("Rolled back: NO", feedback, StringComparison.Ordinal);
        Assert.DoesNotContain("Network", feedback, StringComparison.Ordinal);
        Assert.DoesNotContain("Retry", feedback, StringComparison.Ordinal);
        Assert.Contains("\"export_error_category\": \"None\"", manifest, StringComparison.Ordinal);
        Assert.Contains("\"export_recovery_action\": \"None\"", manifest, StringComparison.Ordinal);
        Assert.Contains("\"export_attempts\": 0", manifest, StringComparison.Ordinal);
        Assert.Contains("\"export_rolled_back\": false", manifest, StringComparison.Ordinal);
        Assert.DoesNotContain("Network", manifest, StringComparison.Ordinal);
        Assert.DoesNotContain(zip.Entries.Select(entry => entry.FullName), name => name.StartsWith("diagnostics/", StringComparison.Ordinal));
    }

    [Fact]
    public void CreateRequiresPrivacyConsent()
    {
        var draft = new FeedbackDraft { Subject = "Bug", Description = "Description", PrivacyConsent = false };
        Assert.Throws<InvalidOperationException>(() => new FeedbackPackageService().Create(draft, Array.Empty<FeedbackAttachment>(), new FeedbackPackageOptions { OutputDirectory = _root }));
    }

    [Fact]
    public void DiagnosticsAreIncludedOnlyWhenExplicitlySelected()
    {
        Directory.CreateDirectory(_root);
        var draft = new FeedbackDraft { Subject = "Bug", Description = "Description", PrivacyConsent = true, IncludeDiagnostics = true, DiagnosticsText = "safe diagnostics" };
        var result = new FeedbackPackageService().Create(draft, Array.Empty<FeedbackAttachment>(), new FeedbackPackageOptions { OutputDirectory = _root });
        using var zip = ZipFile.OpenRead(result.ZipPath);
        Assert.NotNull(zip.GetEntry("diagnostics/diagnostics.txt"));
    }

    [Fact]
    public void PreviewEntriesMatchCreatedZipEntries()
    {
        Directory.CreateDirectory(_root);
        var draft = new FeedbackDraft { Subject = "Bug", Description = "Description", PrivacyConsent = true };
        var attachment = new FeedbackAttachment { OriginalFileName = "private-name.png", Content = new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A } };
        var options = new FeedbackPackageOptions { OutputDirectory = _root, CreatedUtc = new DateTimeOffset(2026, 12, 15, 10, 0, 0, TimeSpan.Zero) };
        var service = new FeedbackPackageService();
        var preview = service.Preview(draft, new[] { attachment }, options);

        var result = service.Create(draft, new[] { attachment }, options);

        using var zip = ZipFile.OpenRead(result.ZipPath);
        var expected = preview.Entries.Select(entry => entry.RelativePath).OrderBy(name => name, StringComparer.Ordinal).ToArray();
        var actual = zip.Entries.Select(entry => entry.FullName).OrderBy(name => name, StringComparer.Ordinal).ToArray();
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void PackageHashesMatchEveryEntry()
    {
        Directory.CreateDirectory(_root);
        var draft = new FeedbackDraft { Subject = "Bug", Description = "Description", PrivacyConsent = true };
        var attachment = new FeedbackAttachment { OriginalFileName = "image.png", Content = new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A } };
        var result = new FeedbackPackageService().Create(draft, new[] { attachment }, new FeedbackPackageOptions { OutputDirectory = _root });

        using var zip = ZipFile.OpenRead(result.ZipPath);
        var sums = ReadEntry(zip, "SHA256SUMS.txt").Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries);
        Assert.NotEmpty(sums);
        foreach (var line in sums)
        {
            var parts = line.Split(new[] { "  " }, StringSplitOptions.None);
            Assert.Equal(2, parts.Length);
            var entry = zip.GetEntry(parts[1]);
            Assert.NotNull(entry);
            using var stream = entry!.Open();
            using var sha = SHA256.Create();
            var hash = BitConverter.ToString(sha.ComputeHash(stream)).Replace("-", string.Empty).ToUpperInvariant();
            Assert.Equal(parts[0], hash);
        }
    }

    [Fact]
    public void ContactEmailIsNotIncludedWithoutConsent()
    {
        Directory.CreateDirectory(_root);
        var draft = new FeedbackDraft
        {
            Subject = "Bug",
            Description = "Description",
            PrivacyConsent = true,
            OptionalEmail = "private@example.com",
            OptionalContactConsent = false
        };
        var result = new FeedbackPackageService().Create(draft, Array.Empty<FeedbackAttachment>(), new FeedbackPackageOptions { OutputDirectory = _root });

        using var zip = ZipFile.OpenRead(result.ZipPath);
        Assert.DoesNotContain("private@example.com", ReadEntry(zip, "feedback.txt"), StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void InvalidAttachmentDoesNotCreateOutputDirectory()
    {
        var output = Path.Combine(_root, "not-created");
        var draft = new FeedbackDraft { Subject = "Bug", Description = "Description", PrivacyConsent = true };
        var attachment = new FeedbackAttachment { OriginalFileName = "fake.png", Content = new byte[] { 0x42, 0x4D, 0, 0 } };

        Assert.Throws<InvalidOperationException>(() => new FeedbackPackageService().Create(draft, new[] { attachment }, new FeedbackPackageOptions { OutputDirectory = output }));
        Assert.False(Directory.Exists(output));
    }

    [Fact]
    public void StagingDirectoryIsRemovedAfterSuccess()
    {
        Directory.CreateDirectory(_root);
        var stamp = "20261215-100000-000";
        var draft = new FeedbackDraft { Subject = "Bug", Description = "Description", PrivacyConsent = true };
        new FeedbackPackageService().Create(draft, Array.Empty<FeedbackAttachment>(), new FeedbackPackageOptions
        {
            OutputDirectory = _root,
            CreatedUtc = new DateTimeOffset(2026, 12, 15, 10, 0, 0, TimeSpan.Zero)
        });

        Assert.Empty(StagingDirectories(stamp));
    }

    [Fact]
    public void SameTimestampCreatesDistinctZipsWithoutDeletingExistingPackage()
    {
        Directory.CreateDirectory(_root);
        var stamp = "20261215-100000-000";
        var draft = new FeedbackDraft { Subject = "Bug", Description = "Description", PrivacyConsent = true };
        var options = new FeedbackPackageOptions
        {
            OutputDirectory = _root,
            CreatedUtc = new DateTimeOffset(2026, 12, 15, 10, 0, 0, TimeSpan.Zero)
        };
        var service = new FeedbackPackageService();

        var first = service.Create(draft, Array.Empty<FeedbackAttachment>(), options);
        var second = service.Create(draft, Array.Empty<FeedbackAttachment>(), options);

        Assert.NotEqual(first.ZipPath, second.ZipPath);
        Assert.True(File.Exists(first.ZipPath));
        Assert.True(File.Exists(second.ZipPath));
        Assert.Empty(StagingDirectories(stamp));
    }

    [Fact]
    public void OutputDirectoryThatIsAFileIsRejected()
    {
        Directory.CreateDirectory(_root);
        var outputFile = Path.Combine(_root, "blocked-output");
        File.WriteAllText(outputFile, "x");
        var draft = new FeedbackDraft { Subject = "Bug", Description = "Description", PrivacyConsent = true };

        Assert.Throws<IOException>(() => new FeedbackPackageService().Create(draft, Array.Empty<FeedbackAttachment>(), new FeedbackPackageOptions { OutputDirectory = outputFile }));
    }

    [Fact]
    public void NoCompressionProducesLargerZipThanOptimalForCompressibleDiagnostics()
    {
        var draft = new FeedbackDraft
        {
            Subject = "Compression",
            Description = "Compression test",
            PrivacyConsent = true,
            IncludeDiagnostics = true,
            DiagnosticsText = new string('A', 200_000)
        };
        var optimalFolder = Path.Combine(_root, "optimal");
        var noneFolder = Path.Combine(_root, "none");
        var service = new FeedbackPackageService();
        var optimal = service.Create(draft, Array.Empty<FeedbackAttachment>(), new FeedbackPackageOptions { OutputDirectory = optimalFolder, CompressionMode = ZipCompressionMode.Optimal });
        var none = service.Create(draft, Array.Empty<FeedbackAttachment>(), new FeedbackPackageOptions { OutputDirectory = noneFolder, CompressionMode = ZipCompressionMode.None });

        Assert.True(new FileInfo(none.ZipPath).Length > new FileInfo(optimal.ZipPath).Length);
        Assert.Contains("ZIP compression: No compression", none.Preview.PreviewText, StringComparison.Ordinal);
    }

    private static string ReadEntry(ZipArchive zip, string name)
    {
        var entry = zip.GetEntry(name);
        Assert.NotNull(entry);
        using var reader = new StreamReader(entry!.Open(), Encoding.UTF8);
        return reader.ReadToEnd();
    }

    private static string[] StagingDirectories(string stamp) =>
        Directory.EnumerateDirectories(Path.GetTempPath(), LogNames.FeedbackPackagePrefix + "-" + stamp + "-*").ToArray();

    public void Dispose()
    {
        try { if (Directory.Exists(_root)) Directory.Delete(_root, true); }
        catch (IOException) { }
        catch (UnauthorizedAccessException) { }
    }
}
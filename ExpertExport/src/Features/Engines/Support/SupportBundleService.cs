using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using InventorExport.Core;
using InventorExport.Core.Platform;

namespace InventorExport.Engines.Support;

public sealed class SupportBundleOptions
{
    public string OutputDirectory { get; set; } = Path.GetTempPath();
    public int LogDays { get; set; } = 14;
    public bool IncludeSettingsSummary { get; set; }
    public long MaxLogBytesPerFile { get; set; } = RuntimeDefaults.DefaultMaxLogBytesPerFile;
    public long MaxTotalLogBytes { get; set; } = RuntimeDefaults.DefaultMaxTotalLogBytes;
    public string? LogDirectory { get; set; }
    public string? SettingsPath { get; set; }
    public IEnumerable<string>? ManifestDirectories { get; set; }
    public IEnumerable<string>? EnvironmentLines { get; set; }
    public string? ApplicationVersion { get; set; }
    public string SupportEmail { get; set; } = ProductInfo.SupportEmail;
    public ZipCompressionMode CompressionMode { get; set; } = ZipCompressionMode.Optimal;
}

public sealed class SupportBundleEntry
{
    public string RelativePath { get; set; } = string.Empty;
    public string SourcePath { get; set; } = string.Empty;
    public long Length { get; set; }
    public string Kind { get; set; } = string.Empty;
}

public sealed class SupportBundlePreview
{
    public List<SupportBundleEntry> Entries { get; } = new();
    public List<string> Warnings { get; } = new();
    public string PreviewText { get; set; } = string.Empty;
    public long TotalBytes => Entries.Sum(entry => entry.Length);
}

public sealed class SupportBundleResult
{
    public string ZipPath { get; set; } = string.Empty;
    public string Sha256 { get; set; } = string.Empty;
    public string EmailDraft { get; set; } = string.Empty;
    public SupportBundlePreview Preview { get; set; } = new();
}

public sealed class SupportBundleService
{
    private const string SafeSettingsPattern =
        "SchemaVersion|UserLevel|AutoCollect|KeepFlatPattern|EnableLogging|LogLevel|SourceMode|IncludeSubfolders|IncludeAssemblies|DxfVersion|ZipCompression|OuterProfileLayer|InteriorProfilesLayer";

    public SupportBundlePreview Preview(SupportBundleOptions options)
    {
        if (options is null) throw new ArgumentNullException(nameof(options));
        var preview = new SupportBundlePreview();
        var configuredLogDirectory = options.LogDirectory;
        var logDirectories = string.IsNullOrWhiteSpace(configuredLogDirectory)
            ? new[] { ApplicationPaths.LogDirectoryPath }
            : new[] { configuredLogDirectory! };
        var cutoff = DateTime.UtcNow.AddDays(-Math.Max(0, options.LogDays));
        var logFiles = new List<FileInfo>();
        foreach (var directory in logDirectories)
        {
            if (!Directory.Exists(directory))
                continue;
            foreach (var path in SafeFileEnumeration.EnumerateFiles(directory, LogNames.LogSearchPattern, recursive: false))
            {
                try
                {
                    var file = new FileInfo(path);
                    if (file.LastWriteTimeUtc >= cutoff)
                        logFiles.Add(file);
                }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException)
                {
                    // A single inaccessible log must not block the support bundle.
                }
            }
        }

        foreach (var file in logFiles
                     .GroupBy(file => file.Name, StringComparer.OrdinalIgnoreCase)
                     .Select(group => group.First())
                     .OrderByDescending(file => file.LastWriteTimeUtc)
                     .ThenBy(file => file.Name, StringComparer.OrdinalIgnoreCase))
        {
            preview.Entries.Add(new SupportBundleEntry
            {
                RelativePath = "logs/" + file.Name,
                SourcePath = file.FullName,
                Length = file.Length,
                Kind = "LOG"
            });
        }

        foreach (var manifest in EnumerateManifests(options))
        {
            preview.Entries.Add(new SupportBundleEntry
            {
                RelativePath = "manifests/" + SanitizeRelativePath(manifest.Root, manifest.Path),
                SourcePath = manifest.Path,
                Length = new FileInfo(manifest.Path).Length,
                Kind = "MANIFEST"
            });
        }

        if (options.IncludeSettingsSummary && File.Exists(options.SettingsPath ?? DefaultSettingsPath()))
        {
            preview.Entries.Add(new SupportBundleEntry
            {
                RelativePath = "settings-summary.txt",
                SourcePath = options.SettingsPath ?? DefaultSettingsPath(),
                Length = 0,
                Kind = "SAFE_SETTINGS"
            });
        }

        var estimated = preview.Entries.Where(entry => entry.Kind == "LOG").Sum(entry => entry.Length);
        if (estimated > options.MaxTotalLogBytes)
            preview.Warnings.Add("Recent logs exceed the bundle limit. Older or oversized logs may be omitted.");
        if (preview.Entries.Count(entry => entry.Kind == "LOG") == 0)
            preview.Warnings.Add("No recent Expert Export logs were found.");
        preview.Warnings.Add("Logs can contain local file paths and document names. Review the preview before sharing.");
        preview.Warnings.Add("The bundle never includes source models, DXF files, presets, clipboard content or screenshots.");

        var text = new StringBuilder();
        text.AppendLine("EXPERT EXPORT SUPPORT BUNDLE PREVIEW");
        text.AppendLine("Generated: " + DateTimeOffset.Now.ToString("o"));
        text.AppendLine($"Logs: {preview.Entries.Count(entry => entry.Kind == "LOG")}");
        text.AppendLine($"Manifests: {preview.Entries.Count(entry => entry.Kind == "MANIFEST")}");
        text.AppendLine($"Safe settings summary: {(options.IncludeSettingsSummary ? "YES" : "NO")}");
        text.AppendLine("ZIP compression: " + options.CompressionMode.ToDisplayName());
        text.AppendLine();
        text.AppendLine("INCLUDED FILES");
        if (preview.Entries.Count == 0) text.AppendLine("(none)");
        foreach (var entry in preview.Entries)
            text.AppendLine($"{entry.Kind,-12} {entry.Length,10:N0} bytes  {entry.RelativePath}");
        text.AppendLine();
        text.AppendLine("PRIVACY");
        foreach (var warning in preview.Warnings) text.AppendLine("- " + warning);
        text.AppendLine();
        text.AppendLine("SUPPORT EMAIL");
        text.AppendLine(options.SupportEmail);
        text.AppendLine("Attach the ZIP privately. Do not publish logs or source documents.");
        preview.PreviewText = text.ToString().TrimEnd();
        return preview;
    }

    public SupportBundleResult Create(SupportBundleOptions options)
    {
        if (options is null) throw new ArgumentNullException(nameof(options));
        var preview = Preview(options);
        var stamp = DateTime.Now.ToString("yyyyMMdd-HHmmss-fff", CultureInfo.InvariantCulture);
        var outputRoot = SafePath.EnsureDirectory(options.OutputDirectory, create: true);
        var stage = Path.Combine(Path.GetTempPath(), LogNames.SupportPackagePrefix + "-" + stamp + "-" + Guid.NewGuid().ToString("N"));
        SafePath.EnsureDirectory(stage, create: true);

        try
        {
            long totalLogBytes = 0;
            foreach (var entry in preview.Entries.Where(entry => entry.Kind == "LOG"))
            {
                var remaining = options.MaxTotalLogBytes - totalLogBytes;
                if (remaining <= 0)
                {
                    preview.Warnings.Add("Total log size limit reached; remaining logs were omitted.");
                    break;
                }

                var limit = Math.Min(options.MaxLogBytesPerFile, remaining);
                var source = new FileInfo(entry.SourcePath);
                if (!source.Exists) continue;
                var destination = SafePath.ResolveWithinRoot(stage, Path.Combine(stage, entry.RelativePath));
                Directory.CreateDirectory(Path.GetDirectoryName(destination)!);
                var copied = CopyWithLimit(source.FullName, destination, limit);
                if (source.Length > limit)
                {
                    if (limit < options.MaxLogBytesPerFile)
                        preview.Warnings.Add("Total log size limit reached; log content was truncated.");
                    preview.Warnings.Add($"Log truncated to bundle limit: {source.Name}");
                }
                totalLogBytes += copied;
            }

            foreach (var entry in preview.Entries.Where(entry => entry.Kind == "MANIFEST"))
            {
                if (!File.Exists(entry.SourcePath)) continue;
                // SEC-01: resolve the final destination inside the staging root before copying.
                var destination = SafePath.ResolveWithinRoot(stage, Path.Combine(stage, entry.RelativePath));
                Directory.CreateDirectory(Path.GetDirectoryName(destination)!);
                File.Copy(entry.SourcePath, destination, overwrite: true);
            }

            var settings = BuildSettingsSummary(options);
            if (!string.IsNullOrWhiteSpace(settings))
                File.WriteAllText(ResolveStagePath(stage, "settings-summary.txt"), settings, new UTF8Encoding(false));

            var environment = BuildEnvironment(options);
            File.WriteAllText(ResolveStagePath(stage, "environment.txt"), environment, new UTF8Encoding(false));

            var report = BuildReport(options, preview);
            File.WriteAllText(ResolveStagePath(stage, "support-report.txt"), report, new UTF8Encoding(false));
            WriteManifest(stage);

            var zipName = LogNames.SupportPackagePrefix + "-" + stamp + "-" + Guid.NewGuid().ToString("N") + ".zip";
            var zipPath = SafePath.ResolveWithinRoot(outputRoot, Path.Combine(outputRoot, zipName));
            ZipFile.CreateFromDirectory(stage, zipPath, options.CompressionMode.ToCompressionLevel(), includeBaseDirectory: false);
            var hash = ComputeSha256(zipPath);
            var email = BuildEmail(options, Path.GetFileName(zipPath), hash, preview);
            return new SupportBundleResult { ZipPath = zipPath, Sha256 = hash, EmailDraft = email, Preview = preview };
        }
        finally
        {
            try { if (Directory.Exists(stage)) Directory.Delete(stage, recursive: true); }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                // The package is already complete; staging cleanup is best effort.
            }
        }
    }

    // SEC-01: preserve the canonical root so ZIP-relative paths can be contained.
    private IEnumerable<(string Root, string Path)> EnumerateManifests(SupportBundleOptions options)
    {
        IEnumerable<string> roots;
        if (options.ManifestDirectories is not null)
        {
            roots = options.ManifestDirectories;
        }
        else if (Directory.Exists(ApplicationPaths.AutodeskApplicationPluginsFolder))
        {
            roots = Directory.EnumerateDirectories(ApplicationPaths.AutodeskApplicationPluginsFolder, "ExpertExport-*");
        }
        else
        {
            roots = Array.Empty<string>();
        }
        foreach (var configuredRoot in roots)
        {
            if (!Directory.Exists(configuredRoot)) continue;
            var root = Path.GetFullPath(configuredRoot);
            foreach (var manifest in SafeFileEnumeration.EnumerateFiles(root, "*.addin", true)
                         .OrderBy(path => path, StringComparer.OrdinalIgnoreCase))
                yield return (root, manifest);
        }
    }

    private static string DefaultSettingsPath() => ApplicationPaths.SettingsFilePath;

    private static string BuildSettingsSummary(SupportBundleOptions options)
    {
        if (!options.IncludeSettingsSummary) return string.Empty;
        var configuredPath = options.SettingsPath ?? DefaultSettingsPath();
        if (!File.Exists(configuredPath)) return "SETTINGS: NOT FOUND";
        var path = FileAccessPolicy.ValidateExistingFile(configuredPath);
        var raw = File.ReadAllText(path);
        var matches = SupportBundleRegex.Matches(raw,
            "\"(" + SafeSettingsPattern + ")\"\\s*:\\s*(\"(?:\\\\.|[^\"\\\\])*\"|true|false|-?\\d+)");
        if (matches.Count == 0) return "SETTINGS: PRESENT, NO SAFE VALUES PARSED";
        return string.Join(Environment.NewLine, matches.Cast<System.Text.RegularExpressions.Match>()
            .Select(match => match.Groups[1].Value + "=" + match.Groups[2].Value));
    }

    private static string BuildEnvironment(SupportBundleOptions options)
    {
        var lines = new List<string>
        {
            "GeneratedUtc=" + DateTime.UtcNow.ToString("o"),
            "ApplicationVersion=" + (options.ApplicationVersion ?? "UNKNOWN"),
            "DotNet=" + Environment.Version.ToString(),
            // SEC-03: machine name is intentionally excluded from the default bundle.
            "OS=" + Environment.OSVersion.VersionString
        };
        if (options.EnvironmentLines is not null) lines.AddRange(options.EnvironmentLines);
        return string.Join(Environment.NewLine, lines);
    }

    private static string BuildReport(SupportBundleOptions options, SupportBundlePreview preview)
    {
        var text = new StringBuilder();
        text.AppendLine("EXPERT EXPORT SUPPORT BUNDLE");
        text.AppendLine("Generated: " + DateTimeOffset.Now.ToString("o"));
        text.AppendLine("Support email: " + options.SupportEmail);
        text.AppendLine();
        text.AppendLine("PRIVACY-SAFE INSTRUCTIONS");
        text.AppendLine("1. Review the preview and ZIP contents before sharing.");
        text.AppendLine("2. Logs may contain local paths and document names. Remove anything sensitive.");
        text.AppendLine("3. Attach the ZIP privately to the support email. Do not publish it.");
        text.AppendLine("4. Include the steps that reproduce the problem and the expected result.");
        text.AppendLine();
        text.AppendLine("WARNINGS");
        foreach (var warning in preview.Warnings.Distinct(StringComparer.OrdinalIgnoreCase)) text.AppendLine("- " + warning);
        text.AppendLine();
        text.AppendLine("FILES");
        foreach (var entry in preview.Entries) text.AppendLine($"{entry.RelativePath} | {entry.Length:N0} bytes");
        return text.ToString().TrimEnd();
    }

    private static void WriteManifest(string stage)
    {
        var rows = new List<string> { "RelativePath,Length,SHA256" };
        foreach (var file in Directory.EnumerateFiles(stage, "*", SearchOption.AllDirectories)
                     .Select(path => new FileInfo(path))
                     .Where(file => !string.Equals(file.Name, "manifest.csv", StringComparison.OrdinalIgnoreCase))
                     .OrderBy(file => file.FullName, StringComparer.OrdinalIgnoreCase))
        {
            var relative = file.FullName.Substring(stage.Length)
                .TrimStart(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)
                .Replace(Path.DirectorySeparatorChar, '/');
            rows.Add(EscapeCsv(relative) + "," + file.Length.ToString(CultureInfo.InvariantCulture) + "," + ComputeSha256(file.FullName));
        }
        File.WriteAllLines(ResolveStagePath(stage, "manifest.csv"), rows, new UTF8Encoding(false));
    }

    private static string BuildEmail(SupportBundleOptions options, string zipName, string hash, SupportBundlePreview preview)
    {
        var body = new StringBuilder();
        body.AppendLine("Hello,");
        body.AppendLine();
        body.AppendLine("I need help with Expert Export " + (options.ApplicationVersion ?? "") + ".");
        body.AppendLine();
        body.AppendLine("Steps to reproduce:");
        body.AppendLine("1.");
        body.AppendLine("2.");
        body.AppendLine();
        body.AppendLine("Expected result:");
        body.AppendLine("Actual result:");
        body.AppendLine();
        body.AppendLine("Support bundle: " + zipName);
        body.AppendLine("SHA256: " + hash);
        body.AppendLine("Logs included: " + preview.Entries.Count(entry => entry.Kind == "LOG"));
        body.AppendLine();
        body.AppendLine("I reviewed the bundle and removed sensitive information before sending.");
        body.AppendLine();
        body.AppendLine("Thank you.");
        return "To: " + options.SupportEmail + Environment.NewLine +
               "Subject: Expert Export support - " + DateTime.Now.ToString("yyyy-MM-dd") + Environment.NewLine +
               Environment.NewLine + body.ToString().TrimEnd();
    }

    private static string ResolveStagePath(string stage, string relative) =>
        SafePath.ResolveWithinRoot(stage, Path.Combine(stage, relative.Replace('/', Path.DirectorySeparatorChar)));

    private static long CopyWithLimit(string source, string destination, long limit)
    {
        using var input = FileAccessPolicy.OpenRead(source);
        using var output = new FileStream(destination, FileMode.CreateNew, FileAccess.Write, FileShare.None);
        var buffer = new byte[81920];
        long remaining = limit;
        int read;
        while (remaining > 0 && (read = input.Read(buffer, 0, (int)Math.Min(buffer.Length, remaining))) > 0)
        {
            output.Write(buffer, 0, read);
            remaining -= read;
        }
        return output.Length;
    }

    private static string ComputeSha256(string path)
    {
        using var stream = File.OpenRead(path);
        using var sha = SHA256.Create();
        return BitConverter.ToString(sha.ComputeHash(stream)).Replace("-", string.Empty);
    }

    // SEC-01: derive a contained relative path from the canonical manifest root.
    private static string SanitizeRelativePath(string root, string path)
    {
        var fullRoot = Path.GetFullPath(root).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
        var fullPath = Path.GetFullPath(path);
        var relativeToRoot = GetRelativePath(fullRoot, fullPath);
        if (Path.IsPathRooted(relativeToRoot) ||
            relativeToRoot == ".." ||
            relativeToRoot.StartsWith(".." + Path.DirectorySeparatorChar, StringComparison.Ordinal) ||
            relativeToRoot.StartsWith(".." + Path.AltDirectorySeparatorChar, StringComparison.Ordinal) ||
            relativeToRoot.IndexOf(':') >= 0 ||
            relativeToRoot.IndexOfAny(new[] { '\r', '\n' }) >= 0)
        {
            throw new InvalidOperationException("Manifest path is outside the configured root or has an invalid name.");
        }

        var parentRoot = Path.GetDirectoryName(fullRoot);
        var relative = string.IsNullOrEmpty(parentRoot) ? relativeToRoot : GetRelativePath(parentRoot, fullPath);
        var normalized = relative.Replace(Path.DirectorySeparatorChar, '/').Replace(Path.AltDirectorySeparatorChar, '/');
        if (normalized.Split('/').Any(segment => segment is "." or ".."))
            throw new InvalidOperationException("Manifest path contains an invalid relative segment.");
        return string.IsNullOrWhiteSpace(normalized) ? "manifest.addin" : normalized;
    }

    private static string GetRelativePath(string root, string path)
    {
        var fullRoot = Path.GetFullPath(root).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
        var fullPath = Path.GetFullPath(path);
        var comparison = Path.DirectorySeparatorChar == '\\' ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
        if (string.Equals(fullRoot, fullPath, comparison)) return string.Empty;
        var rootPrefix = fullRoot + Path.DirectorySeparatorChar;
        if (!fullPath.StartsWith(rootPrefix, comparison))
            throw new InvalidOperationException("Manifest path is outside the configured root.");
        return fullPath.Substring(rootPrefix.Length);
    }

    private static string EscapeCsv(string value)
    {
        if (value.IndexOfAny(new[] { ',', '"', '\r', '\n' }) < 0) return value;
        return "\"" + value.Replace("\"", "\"\"") + "\"";
    }
}

internal static class SupportBundleRegex
{
    public static System.Text.RegularExpressions.MatchCollection Matches(string input, string pattern) =>
        System.Text.RegularExpressions.Regex.Matches(input, pattern, System.Text.RegularExpressions.RegexOptions.IgnoreCase);
}

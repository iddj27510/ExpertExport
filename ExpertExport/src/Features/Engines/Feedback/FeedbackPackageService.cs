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

namespace InventorExport.Engines.Feedback;

public sealed class FeedbackPackageService
{
    public FeedbackPackagePreview Preview(FeedbackDraft draft, IReadOnlyList<FeedbackAttachment> attachments, FeedbackPackageOptions options)
    {
        if (draft is null) throw new ArgumentNullException(nameof(draft));
        if (attachments is null) throw new ArgumentNullException(nameof(attachments));
        if (options is null) throw new ArgumentNullException(nameof(options));
        var preview = new FeedbackPackagePreview();
        preview.Entries.Add(new FeedbackPackageEntry { RelativePath = "feedback.txt", Kind = "REPORT" });
        preview.Entries.Add(new FeedbackPackageEntry { RelativePath = "manifest.json", Kind = "MANIFEST" });
        preview.Entries.Add(new FeedbackPackageEntry { RelativePath = "environment.txt", Kind = "ENVIRONMENT" });
        if (draft.IncludeDiagnostics && !string.IsNullOrWhiteSpace(draft.DiagnosticsText))
            preview.Entries.Add(new FeedbackPackageEntry { RelativePath = "diagnostics/diagnostics.txt", Kind = "DIAGNOSTICS" });
        for (var i = 0; i < attachments.Count; i++)
            preview.Entries.Add(new FeedbackPackageEntry
            {
                RelativePath = "images/" + FeedbackAttachmentPolicy.NeutralName(i + 1),
                Kind = "IMAGE",
                Length = attachments[i].Content?.Length ?? 0
            });
        preview.Entries.Add(new FeedbackPackageEntry { RelativePath = "SHA256SUMS.txt", Kind = "HASHES" });
        preview.Warnings.Add("Original image names and paths are not included.");
        preview.Warnings.Add("Images are re-encoded as PNG to remove metadata.");
        preview.Warnings.Add("Screenshots can contain sensitive information. Review them before sharing.");
        if (draft.IncludeDiagnostics) preview.Warnings.Add("Diagnostics are included because you explicitly selected them.");
        else preview.Warnings.Add("Diagnostics and the history database are not included.");
        var text = new StringBuilder();
        text.AppendLine("EXPERT EXPORT FEEDBACK PRIVACY PREVIEW");
        text.AppendLine("Category: " + draft.Category);
        text.AppendLine("Severity: " + draft.Severity);
        text.AppendLine("Subject: " + draft.Subject);
        text.AppendLine("Attachments: " + attachments.Count);
        text.AppendLine("Contact permission: " + (draft.OptionalContactConsent ? "YES" : "NO"));
        text.AppendLine("Diagnostics: " + (draft.IncludeDiagnostics ? "YES" : "NO"));
        text.AppendLine("Export error category: " + (draft.IncludeDiagnostics ? (draft.ExportErrorCategory?.ToString() ?? "None") : "None"));
        text.AppendLine("Export recovery action: " + (draft.IncludeDiagnostics ? (draft.ExportRecoveryAction?.ToString() ?? "None") : "None"));
        text.AppendLine("Export attempts: " + (draft.IncludeDiagnostics ? draft.ExportAttempts.ToString(CultureInfo.InvariantCulture) : "0"));
        text.AppendLine("Export rolled back: " + (draft.IncludeDiagnostics && draft.ExportRolledBack ? "YES" : "NO"));
        text.AppendLine("ZIP compression: " + options.CompressionMode.ToDisplayName());
        text.AppendLine();
        text.AppendLine("PACKAGE ENTRIES");
        foreach (var entry in preview.Entries) text.AppendLine(entry.Kind.PadRight(12) + " " + entry.RelativePath);
        text.AppendLine();
        text.AppendLine("PRIVACY");
        foreach (var warning in preview.Warnings) text.AppendLine("- " + warning);
        preview.PreviewText = text.ToString().TrimEnd();
        return preview;
    }

    public FeedbackPackageResult Create(FeedbackDraft draft, IReadOnlyList<FeedbackAttachment> attachments, FeedbackPackageOptions options)
    {
        if (draft is null) throw new ArgumentNullException(nameof(draft));
        if (attachments is null) throw new ArgumentNullException(nameof(attachments));
        if (options is null) throw new ArgumentNullException(nameof(options));
        if (!draft.PrivacyConsent) throw new InvalidOperationException("Explicit privacy consent is required before creating a feedback ZIP.");
        if (string.IsNullOrWhiteSpace(draft.Subject)) throw new InvalidOperationException("A feedback subject is required.");
        if (string.IsNullOrWhiteSpace(draft.Description)) throw new InvalidOperationException("A feedback description is required.");
        var validation = FeedbackAttachmentPolicy.ValidateSet(attachments);
        if (!validation.Success) throw new InvalidOperationException(validation.Message);

        var preview = Preview(draft, attachments, options);
        var created = options.CreatedUtc ?? DateTimeOffset.UtcNow;
        var stamp = created.ToString("yyyyMMdd-HHmmss-fff", CultureInfo.InvariantCulture);
        var outputRoot = SafePath.EnsureDirectory(options.OutputDirectory, create: true);
        var stage = Path.Combine(Path.GetTempPath(), LogNames.FeedbackPackagePrefix + "-" + stamp + "-" + Guid.NewGuid().ToString("N"));
        SafePath.EnsureDirectory(stage, create: true);
        try
        {
            var files = new List<FeedbackPackageEntry>();
            AddText(stage, "feedback.txt", BuildFeedbackText(draft), "REPORT", files);
            var environment = BuildEnvironment(options, created);
            AddText(stage, "environment.txt", environment, "ENVIRONMENT", files);
            if (draft.IncludeDiagnostics && !string.IsNullOrWhiteSpace(draft.DiagnosticsText))
                AddText(stage, "diagnostics/diagnostics.txt", draft.DiagnosticsText, "DIAGNOSTICS", files);

            for (var i = 0; i < attachments.Count; i++)
            {
                var attachment = attachments[i];
                var relative = "images/" + FeedbackAttachmentPolicy.NeutralName(i + 1);
                var destination = SafePath.ResolveWithinRoot(stage, Path.Combine(stage, relative.Replace('/', Path.DirectorySeparatorChar)));
                Directory.CreateDirectory(Path.GetDirectoryName(destination)!);
                File.WriteAllBytes(destination, attachment.Content);
                files.Add(new FeedbackPackageEntry { RelativePath = relative, Kind = "IMAGE", Length = attachment.Content.Length });
            }

            var manifest = BuildManifest(draft, files, created);
            AddText(stage, "manifest.json", manifest, "MANIFEST", files, includeInManifest: false);
            var sums = new List<string>();
            foreach (var file in Directory.EnumerateFiles(stage, "*", SearchOption.AllDirectories)
                         .Select(path => new FileInfo(path))
                         .Where(file => !string.Equals(file.Name, "SHA256SUMS.txt", StringComparison.OrdinalIgnoreCase))
                         .OrderBy(file => file.FullName, StringComparer.OrdinalIgnoreCase))
            {
                var relative = file.FullName.Substring(stage.Length).TrimStart(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar).Replace(Path.DirectorySeparatorChar, '/');
                sums.Add(ComputeSha256(file.FullName) + "  " + relative);
            }
            File.WriteAllLines(ResolveStagePath(stage, "SHA256SUMS.txt"), sums, new UTF8Encoding(false));

            var zipName = LogNames.FeedbackPackagePrefix + "-" + stamp + "-" + Guid.NewGuid().ToString("N") + ".zip";
            var zipPath = SafePath.ResolveWithinRoot(outputRoot, Path.Combine(outputRoot, zipName));
            ZipFile.CreateFromDirectory(stage, zipPath, options.CompressionMode.ToCompressionLevel(), includeBaseDirectory: false);
            var hash = ComputeSha256(zipPath);
            return new FeedbackPackageResult
            {
                ZipPath = zipPath,
                Sha256 = hash,
                Preview = preview,
                EmailDraft = BuildEmail(draft, Path.GetFileName(zipPath), hash, options)
            };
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

    private static void AddText(string stage, string relative, string text, string kind, List<FeedbackPackageEntry> files, bool includeInManifest = true)
    {
        var destination = ResolveStagePath(stage, relative);
        Directory.CreateDirectory(Path.GetDirectoryName(destination)!);
        File.WriteAllText(destination, text, new UTF8Encoding(false));
        if (includeInManifest) files.Add(new FeedbackPackageEntry { RelativePath = relative, Kind = kind, Length = new FileInfo(destination).Length });
    }

    private static string BuildFeedbackText(FeedbackDraft draft)
    {
        var text = new StringBuilder();
        text.AppendLine("EXPERT EXPORT FEEDBACK");
        text.AppendLine("Category: " + draft.Category);
        text.AppendLine("Severity: " + draft.Severity);
        text.AppendLine("Subject: " + draft.Subject);
        text.AppendLine();
        text.AppendLine("DESCRIPTION");
        text.AppendLine(draft.Description);
        if (!string.IsNullOrWhiteSpace(draft.StepsToReproduce)) { text.AppendLine(); text.AppendLine("STEPS TO REPRODUCE"); text.AppendLine(draft.StepsToReproduce); }
        if (!string.IsNullOrWhiteSpace(draft.ExpectedBehavior)) { text.AppendLine(); text.AppendLine("EXPECTED BEHAVIOR"); text.AppendLine(draft.ExpectedBehavior); }
        if (!string.IsNullOrWhiteSpace(draft.ActualBehavior)) { text.AppendLine(); text.AppendLine("ACTUAL BEHAVIOR"); text.AppendLine(draft.ActualBehavior); }
        text.AppendLine();
        text.AppendLine("CONTACT");
        text.AppendLine("Permission to contact: " + (draft.OptionalContactConsent ? "YES" : "NO"));
        if (draft.OptionalContactConsent && !string.IsNullOrWhiteSpace(draft.OptionalEmail)) text.AppendLine("Reply email: " + draft.OptionalEmail);
        text.AppendLine("Diagnostics included: " + (draft.IncludeDiagnostics ? "YES" : "NO"));
        text.AppendLine();
        text.AppendLine("EXPORT DIAGNOSTICS");
        text.AppendLine("Error category: " + (draft.IncludeDiagnostics ? (draft.ExportErrorCategory?.ToString() ?? "None") : "None"));
        text.AppendLine("Recovery action: " + (draft.IncludeDiagnostics ? (draft.ExportRecoveryAction?.ToString() ?? "None") : "None"));
        text.AppendLine("Attempts: " + (draft.IncludeDiagnostics ? draft.ExportAttempts.ToString(CultureInfo.InvariantCulture) : "0"));
        text.AppendLine("Rolled back: " + (draft.IncludeDiagnostics && draft.ExportRolledBack ? "YES" : "NO"));
        return text.ToString().TrimEnd();
    }

    private static string BuildEnvironment(FeedbackPackageOptions options, DateTimeOffset created)
    {
        var lines = new List<string>
        {
            "CreatedUtc=" + created.ToString("o"),
            "ApplicationVersion=" + (options.ApplicationVersion ?? "UNKNOWN"),
            "DotNet=" + Environment.Version.ToString(),
            "OS=" + Environment.OSVersion.VersionString
        };
        if (options.EnvironmentLines is not null) lines.AddRange(options.EnvironmentLines);
        return string.Join(Environment.NewLine, lines);
    }

    private static string BuildManifest(FeedbackDraft draft, IEnumerable<FeedbackPackageEntry> files, DateTimeOffset created)
    {
        var text = new StringBuilder();
        text.AppendLine("{");
        text.AppendLine("  \"schema_version\": 1,");
        text.AppendLine("  \"created_utc\": " + JsonString(created.ToString("o")) + ",");
        text.AppendLine("  \"category\": " + JsonString(draft.Category.ToString()) + ",");
        text.AppendLine("  \"severity\": " + JsonString(draft.Severity.ToString()) + ",");
        text.AppendLine("  \"diagnostics_included\": " + (draft.IncludeDiagnostics ? "true" : "false") + ",");
        text.AppendLine("  \"export_error_category\": " + JsonString(draft.IncludeDiagnostics ? (draft.ExportErrorCategory?.ToString() ?? "None") : "None") + ",");
        text.AppendLine("  \"export_recovery_action\": " + JsonString(draft.IncludeDiagnostics ? (draft.ExportRecoveryAction?.ToString() ?? "None") : "None") + ",");
        text.AppendLine("  \"export_attempts\": " + (draft.IncludeDiagnostics ? draft.ExportAttempts.ToString(CultureInfo.InvariantCulture) : "0") + ",");
        text.AppendLine("  \"export_rolled_back\": " + (draft.IncludeDiagnostics && draft.ExportRolledBack ? "true" : "false") + ",");
        text.AppendLine("  \"files\": [");
        var rows = files.ToList();
        for (var i = 0; i < rows.Count; i++)
        {
            var file = rows[i];
            text.Append("    { \"path\": " + JsonString(file.RelativePath) + ", \"kind\": " + JsonString(file.Kind) + ", \"length\": " + file.Length.ToString(CultureInfo.InvariantCulture) + " }");
            text.AppendLine(i == rows.Count - 1 ? string.Empty : ",");
        }
        text.AppendLine("  ]");
        text.AppendLine("}");
        return text.ToString();
    }

    private static string BuildEmail(FeedbackDraft draft, string zipName, string hash, FeedbackPackageOptions options)
    {
        var text = new StringBuilder();
        text.AppendLine("Hello,");
        text.AppendLine();
        text.AppendLine("Expert Export feedback: " + draft.Category + " / " + draft.Severity);
        text.AppendLine("Subject: " + draft.Subject);
        text.AppendLine("Package: " + zipName);
        text.AppendLine("SHA256: " + hash);
        text.AppendLine();
        text.AppendLine("The full report and approved attachments are in the ZIP.");
        text.AppendLine("Support: " + options.SupportEmail);
        return text.ToString().TrimEnd();
    }

    private static string JsonString(string value)
    {
        var text = new StringBuilder("\"");
        foreach (var c in value ?? string.Empty)
        {
            switch (c)
            {
                case '"': text.Append("\\\""); break;
                case '\\': text.Append("\\\\"); break;
                case '\r': text.Append("\\r"); break;
                case '\n': text.Append("\\n"); break;
                case '\t': text.Append("\\t"); break;
                default:
                    if (char.IsControl(c)) text.Append("\\u" + ((int)c).ToString("x4", CultureInfo.InvariantCulture));
                    else text.Append(c);
                    break;
            }
        }
        return text.Append('"').ToString();
    }

    private static string ResolveStagePath(string stage, string relative) =>
        SafePath.ResolveWithinRoot(stage, Path.Combine(stage, relative.Replace('/', Path.DirectorySeparatorChar)));

    private static string ComputeSha256(string path)
    {
        using var stream = FileAccessPolicy.OpenRead(path);
        using var sha = SHA256.Create();
        return BitConverter.ToString(sha.ComputeHash(stream)).Replace("-", string.Empty).ToUpperInvariant();
    }
}
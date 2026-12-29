using System;
using System.Globalization;
using System.IO;
using System.Text;
using InventorExport.Core;
using InventorExport.Core.Diagnostics;
using InventorExport.Core.Platform;
using InventorExport.Engines;
using InventorExport.Engines.Feedback;

namespace InventorExport.UI;

/// <summary>
/// Persists local-only crash/error reports and optional sanitized screenshots.
/// No method in this type performs network or Inventor COM operations.
/// </summary>
internal static class CrashReportLocalStore
{
    public static string? SaveText(CrashReportSnapshot snapshot) =>
        SaveText(CrashReportFormatter.Format(snapshot));

    public static string? SaveText(string reportText)
    {
        if (string.IsNullOrWhiteSpace(reportText))
            return null;

        try
        {
            var root = SafePath.EnsureDirectory(ApplicationPaths.CrashReportsDirectoryPath, create: true);
            var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss_fff", CultureInfo.InvariantCulture);
            var prefix = Path.Combine(
                root,
                LogNames.CrashReportPrefix + "-" + timestamp);
            return WriteUniqueText(root, prefix + ".txt", reportText);
        }
        catch
        {
            return null;
        }
    }

    public static string? SaveScreenshot(byte[] content)
    {
        if (content is null || content.Length == 0 || content.Length > FeedbackAttachmentPolicy.MaxBytesPerFile)
            return null;

        try
        {
            var root = SafePath.EnsureDirectory(ApplicationPaths.CrashReportsDirectoryPath, create: true);
            var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss_fff", CultureInfo.InvariantCulture);
            var prefix = Path.Combine(
                root,
                LogNames.CrashReportPrefix + "-Screenshot-" + timestamp);
            return WriteUniqueBytes(root, prefix + ".png", content);
        }
        catch
        {
            return null;
        }
    }

    private static string? WriteUniqueText(string root, string path, string content)
    {
        for (var attempt = 0; attempt < 100; attempt++)
        {
            var candidate = attempt == 0 ? path : Path.Combine(
                Path.GetDirectoryName(path) ?? string.Empty,
                Path.GetFileNameWithoutExtension(path) + "-" + attempt.ToString(CultureInfo.InvariantCulture) + ".txt");
            var resolved = SafePath.ResolveWithinRoot(root, candidate);
            try
            {
                using var stream = new FileStream(resolved, FileMode.CreateNew, FileAccess.Write, FileShare.Read);
                using var writer = new StreamWriter(stream, new UTF8Encoding(false));
                writer.Write(content);
                writer.Flush();
                return resolved;
            }
            catch (IOException) when (File.Exists(candidate))
            {
                // A same-millisecond report already exists, try the next neutral name.
            }
        }
        return null;
    }

    private static string? WriteUniqueBytes(string root, string path, byte[] content)
    {
        for (var attempt = 0; attempt < 100; attempt++)
        {
            var candidate = attempt == 0 ? path : Path.Combine(
                Path.GetDirectoryName(path) ?? string.Empty,
                Path.GetFileNameWithoutExtension(path) + "-" + attempt.ToString(CultureInfo.InvariantCulture) + ".png");
            var resolved = SafePath.ResolveWithinRoot(root, candidate);
            try
            {
                using var stream = new FileStream(resolved, FileMode.CreateNew, FileAccess.Write, FileShare.Read);
                stream.Write(content, 0, content.Length);
                stream.Flush();
                return resolved;
            }
            catch (IOException) when (File.Exists(candidate))
            {
                // A same-millisecond screenshot already exists, try the next neutral name.
            }
        }
        return null;
    }
}

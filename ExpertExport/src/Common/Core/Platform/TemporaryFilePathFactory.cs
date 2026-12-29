using System;
using System.IO;

namespace InventorExport.Core.Platform;

/// <summary>Creates unpredictable, collision-resistant temporary file paths.</summary>
public static class TemporaryFilePathFactory
{
    private const int MaxCreateAttempts = 5;

    public static string CreatePath(string prefix, string extension, string? directory = null)
    {
        ValidatePrefix(prefix);
        ValidateExtension(extension);

        var root = string.IsNullOrWhiteSpace(directory) ? Path.GetTempPath() : Path.GetFullPath(directory);
        return Path.Combine(root, prefix + Guid.NewGuid().ToString("N") + extension);
    }

    public static string CreateEmptyFile(string prefix, string extension, string? directory = null)
    {
        ValidatePrefix(prefix);
        ValidateExtension(extension);

        var root = string.IsNullOrWhiteSpace(directory) ? Path.GetTempPath() : Path.GetFullPath(directory);
        Directory.CreateDirectory(root);

        for (var attempt = 0; attempt < MaxCreateAttempts; attempt++)
        {
            var path = Path.Combine(root, prefix + Guid.NewGuid().ToString("N") + extension);
            try
            {
                using (new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                {
                    return path;
                }
            }
            catch (IOException)
            {
                // A collision is extraordinarily unlikely; retry without overwriting anything.
            }
        }

        throw new IOException("Could not allocate a unique temporary file.");
    }

    private static void ValidatePrefix(string prefix)
    {
        if (string.IsNullOrWhiteSpace(prefix))
            throw new ArgumentException("Temporary file prefix is required.", nameof(prefix));
        if (prefix.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0 ||
            prefix.IndexOf('/') >= 0 || prefix.IndexOf('\\') >= 0)
            throw new ArgumentException("Temporary file prefix must be a file-name fragment.", nameof(prefix));
    }

    private static void ValidateExtension(string extension)
    {
        if (extension is null)
            throw new ArgumentNullException(nameof(extension));
        if (!extension.StartsWith(".", StringComparison.Ordinal) ||
            extension.Length < 2 ||
            extension.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0 ||
            extension.IndexOf('/') >= 0 || extension.IndexOf('\\') >= 0)
            throw new ArgumentException("Temporary file extension must be a file-name extension.", nameof(extension));
    }
}

using System;
using System.IO;

namespace InventorExport.Core.Platform;

/// <summary>Path helpers that keep Windows document paths meaningful in cross-platform test hosts.</summary>
public static class PortablePath
{
    public static bool LooksWindows(string? path) =>
        path is { Length: > 0 } &&
        ((path.Length >= 3 && char.IsLetter(path[0]) && path[1] == ':' &&
          (path[2] == '\\' || path[2] == '/')) || path.StartsWith(@"\\", StringComparison.Ordinal));

    public static string ForHost(string path) => LooksWindows(path)
        ? path.Replace('\\', Path.DirectorySeparatorChar).Replace('/', Path.DirectorySeparatorChar)
        : path;

    public static string GetFileNameWithoutExtension(string path) =>
        Path.GetFileNameWithoutExtension(ForHost(path)) ?? string.Empty;

    public static string GetDirectoryName(string path)
    {
        if (!LooksWindows(path))
            return Path.GetDirectoryName(path) ?? string.Empty;
        var separator = Math.Max(path.LastIndexOf('\\'), path.LastIndexOf('/'));
        return separator >= 0 ? path.Substring(0, separator) : string.Empty;
    }

    public static string GetRelativePath(string root, string path)
    {
        if (string.IsNullOrWhiteSpace(root)) throw new ArgumentException("Root path is required.", nameof(root));
        if (string.IsNullOrWhiteSpace(path)) throw new ArgumentException("Path is required.", nameof(path));
        var fullRoot = Path.GetFullPath(root).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
        var fullPath = Path.GetFullPath(path);
        var comparison = Path.DirectorySeparatorChar == '\\' ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
        if (string.Equals(fullRoot, fullPath, comparison)) return string.Empty;
        var rootPrefix = fullRoot + Path.DirectorySeparatorChar;
        if (!fullPath.StartsWith(rootPrefix, comparison))
            throw new ArgumentException("The path is not within the root folder.", nameof(path));
        return fullPath.Substring(rootPrefix.Length);
    }
}

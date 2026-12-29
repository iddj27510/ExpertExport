using System;
using System.IO;

namespace InventorExport.Core.Platform;

/// <summary>
/// Central path canonicalization and reparse-point checks for local file access.
/// The checks fail closed: inaccessible path components are not treated as safe.
/// </summary>
public static class SafePath
{
    private static StringComparison PathComparison =>
        Path.DirectorySeparatorChar == '\\' ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;

    public static string GetFullPath(string path)
    {
        if (string.IsNullOrWhiteSpace(path))
            throw new ArgumentException("Path is required.", nameof(path));

        return Path.GetFullPath(path.Trim().Trim('"'));
    }

    public static string GetRootPrefix(string root)
    {
        var fullRoot = GetFullPath(root);
        if (string.Equals(fullRoot, Path.GetPathRoot(fullRoot), PathComparison))
            return fullRoot;

        return fullRoot.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar) +
               Path.DirectorySeparatorChar;
    }

    public static bool IsWithinRoot(string root, string candidate)
    {
        var rootPrefix = GetRootPrefix(root);
        var fullCandidate = GetFullPath(candidate);
        return fullCandidate.StartsWith(rootPrefix, PathComparison);
    }

    public static string ResolveWithinRoot(string root, string candidate)
    {
        var fullRoot = GetFullPath(root);
        var fullCandidate = GetFullPath(candidate);
        if (!IsWithinRoot(fullRoot, fullCandidate))
            throw new InvalidOperationException("The resolved path escapes the allowed root folder.");

        AssertNoReparsePoint(fullRoot);
        AssertNoReparsePoint(fullCandidate);
        return fullCandidate;
    }

    /// <summary>
    /// Canonicalizes a path and enforces root containment without touching the file system.
    /// Use this only for pure path planning; actual file access must use ResolveWithinRoot
    /// or another FileAccessPolicy method that rejects reparse points.
    /// </summary>
    public static string ResolveWithinRootLexically(string root, string candidate)
    {
        var fullRoot = GetFullPath(root);
        var fullCandidate = GetFullPath(candidate);
        if (!IsWithinRoot(fullRoot, fullCandidate))
            throw new InvalidOperationException("The resolved path escapes the allowed root folder.");

        return fullCandidate;
    }

    public static bool IsReparsePoint(string path)
    {
        try
        {
            return (File.GetAttributes(path) & FileAttributes.ReparsePoint) != 0;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or
                                   System.Security.SecurityException or ArgumentException or NotSupportedException)
        {
            return true;
        }
    }

    public static void AssertNoReparsePoint(string path)
    {
        var fullPath = GetFullPath(path);
        var root = Path.GetPathRoot(fullPath);
        if (string.IsNullOrEmpty(root))
            throw new InvalidOperationException("The path does not have a filesystem root.");

        AssertComponentIsNotReparsePoint(root);
        var relative = fullPath.Substring(root.Length);
        if (string.IsNullOrEmpty(relative))
            return;

        var current = root;
        var separators = new[] { Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar };
        foreach (var segment in relative.Split(separators, StringSplitOptions.RemoveEmptyEntries))
        {
            current = Path.Combine(current, segment);
            if (!ComponentExists(current))
                return;

            AssertComponentIsNotReparsePoint(current);
        }
    }

    public static string EnsureDirectory(string path, bool create = false)
    {
        var fullPath = GetFullPath(path);
        AssertNoReparsePoint(fullPath);

        if (ComponentExists(fullPath))
        {
            if ((File.GetAttributes(fullPath) & FileAttributes.Directory) == 0)
                throw new IOException("The path exists but is not a directory: " + fullPath);
            return fullPath;
        }

        if (!create)
            throw new DirectoryNotFoundException(fullPath);

        Directory.CreateDirectory(fullPath);
        AssertNoReparsePoint(fullPath);
        return fullPath;
    }

    private static bool ComponentExists(string path)
    {
        try
        {
            File.GetAttributes(path);
            return true;
        }
        catch (FileNotFoundException)
        {
            return false;
        }
        catch (DirectoryNotFoundException)
        {
            return false;
        }
    }

    private static void AssertComponentIsNotReparsePoint(string path)
    {
        if (IsReparsePoint(path))
            throw new InvalidOperationException("The path contains a reparse point: " + path);
    }
}

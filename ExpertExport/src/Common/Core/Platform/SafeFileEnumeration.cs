using System;
using System.Collections.Generic;
using System.IO;

namespace InventorExport.Core.Platform;

/// <summary>
/// Enumerates local files without following reparse points or failing on inaccessible child directories.
/// </summary>
public static class SafeFileEnumeration
{
    public static IEnumerable<string> EnumerateFiles(string root, string searchPattern, bool recursive)
    {
        if (string.IsNullOrWhiteSpace(root))
            throw new ArgumentException("Root directory is required.", nameof(root));
        if (string.IsNullOrWhiteSpace(searchPattern))
            throw new ArgumentException("Search pattern is required.", nameof(searchPattern));
        if (!Directory.Exists(root))
            throw new DirectoryNotFoundException(root);
        SafePath.AssertNoReparsePoint(root);
        if (IsExcludedDirectory(root))
            yield break;

        var pending = new Stack<string>();
        pending.Push(root);
        while (pending.Count > 0)
        {
            var current = pending.Pop();
            string[] files;
            try
            {
                files = Directory.GetFiles(current, searchPattern, SearchOption.TopDirectoryOnly);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or System.Security.SecurityException)
            {
                continue;
            }

            foreach (var file in files)
            {
                // SEC-04: never yield file reparse points to consumers.
                if (SafePath.IsReparsePoint(file))
                    continue;
                yield return file;
            }

            if (!recursive)
                continue;

            string[] directories;
            try
            {
                directories = Directory.GetDirectories(current, "*", SearchOption.TopDirectoryOnly);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or System.Security.SecurityException)
            {
                continue;
            }

            foreach (var directory in directories)
            {
                if (IsExcludedDirectory(directory) || SafePath.IsReparsePoint(directory))
                    continue;
                pending.Push(directory);
            }
        }
    }

    private static bool IsExcludedDirectory(string path)
    {
        var name = Path.GetFileName(path.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar));
        return string.Equals(name, "OldVersions", StringComparison.OrdinalIgnoreCase);
    }
}

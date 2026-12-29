using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace InventorExport.Engines.ExportScope
{
    /// <summary>Path and file rules shared by Inventor project collection and its tests.</summary>
    public static class ProjectScopePathPolicy
    {
        public static bool IsSupportedDocument(string? path)
        {
            if (string.IsNullOrWhiteSpace(path))
                return false;

            try
            {
                var extension = Path.GetExtension(path);
                return string.Equals(extension, ".ipt", StringComparison.OrdinalIgnoreCase) ||
                       string.Equals(extension, ".iam", StringComparison.OrdinalIgnoreCase) ||
                       string.Equals(extension, ".idw", StringComparison.OrdinalIgnoreCase) ||
                       string.Equals(extension, ".dwg", StringComparison.OrdinalIgnoreCase) ||
                       string.Equals(extension, ".ipn", StringComparison.OrdinalIgnoreCase);
            }
            catch
            {
                return false;
            }
        }

        public static bool IsExcluded(string? path, string? root)
        {
            if (string.IsNullOrWhiteSpace(path))
                return true;
            if (string.IsNullOrWhiteSpace(root))
                return false;

            try
            {
                var fullPath = Path.GetFullPath(path);
                var fullRoot = Path.GetFullPath(root).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
                if (string.Equals(fullPath, fullRoot, StringComparison.OrdinalIgnoreCase))
                    return false;
                if (!fullPath.StartsWith(fullRoot + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
                    return true;

                var relative = fullPath.Substring(fullRoot.Length)
                    .TrimStart(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
                return relative
                    .Split(new[] { Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar }, StringSplitOptions.RemoveEmptyEntries)
                    .Any(IsExcludedSegment);
            }
            catch
            {
                return true;
            }
        }

        public static bool IsWithinRoot(string? path, string? root)
        {
            if (string.IsNullOrWhiteSpace(path) || string.IsNullOrWhiteSpace(root))
                return false;

            try
            {
                var fullPath = Path.GetFullPath(path);
                var fullRoot = Path.GetFullPath(root).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
                return string.Equals(fullPath, fullRoot, StringComparison.OrdinalIgnoreCase) ||
                       fullPath.StartsWith(fullRoot + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase);
            }
            catch
            {
                return false;
            }
        }

        public static IReadOnlyList<string> NormalizeRoots(IEnumerable<string>? roots)
        {
            var result = new List<string>();
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var root in roots ?? Array.Empty<string>())
            {
                if (string.IsNullOrWhiteSpace(root))
                    continue;

                var normalized = root.Trim().Trim('"');
                if (normalized.Length == 0)
                    continue;

                try
                {
                    var fullPath = Path.GetFullPath(normalized);
                    var trimmed = fullPath.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
                    var pathRoot = Path.GetPathRoot(fullPath) ?? string.Empty;
                    normalized = string.Equals(trimmed, pathRoot.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar), StringComparison.OrdinalIgnoreCase)
                        ? fullPath
                        : trimmed;
                }
                catch
                {
                    continue;
                }

                if (seen.Add(normalized))
                    result.Add(normalized);
            }

            return result;
        }

        private static bool IsExcludedSegment(string segment)
        {
            var value = segment.Trim();
            if (value.Length == 0)
                return false;
            if (string.Equals(value, "OldVersions", StringComparison.OrdinalIgnoreCase))
                return true;
            if (string.Equals(value, "backup", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(value, "backups", StringComparison.OrdinalIgnoreCase) ||
                value.StartsWith("backup_", StringComparison.OrdinalIgnoreCase) ||
                value.EndsWith("_backup", StringComparison.OrdinalIgnoreCase) ||
                value.StartsWith(".backup", StringComparison.OrdinalIgnoreCase))
                return true;
            if (string.Equals(value, "temp", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(value, "tmp", StringComparison.OrdinalIgnoreCase) ||
                value.StartsWith("temp_", StringComparison.OrdinalIgnoreCase) ||
                value.StartsWith("tmp_", StringComparison.OrdinalIgnoreCase) ||
                value.StartsWith("~", StringComparison.Ordinal))
                return true;
            return false;
        }
    }
}

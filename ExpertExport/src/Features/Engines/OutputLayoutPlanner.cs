using System;
using System.IO;
using InventorExport.Core.Platform;

namespace InventorExport.Engines;

public static class OutputLayoutPlanner
{
    public static string Resolve(string outputRoot, ExportCandidate candidate, OutputLayoutMode mode)
    {
        if (string.IsNullOrWhiteSpace(outputRoot))
            throw new ArgumentException("Output folder is required.", nameof(outputRoot));
        if (candidate is null)
            throw new ArgumentNullException(nameof(candidate));

        var root = SafePath.GetFullPath(outputRoot.Trim().Trim('"'));
        var relative = string.Empty;
        switch (mode)
        {
            case OutputLayoutMode.MirrorSourceFolders:
                relative = GetRelativeDirectory(candidate.ScopeRoot, candidate.FullPath);
                break;
            case OutputLayoutMode.PerAssemblyFolder:
                relative = string.IsNullOrWhiteSpace(candidate.ParentAssemblyPath)
                    ? string.Empty
                    : Path.GetFileNameWithoutExtension(candidate.ParentAssemblyPath) ?? string.Empty;
                break;
            case OutputLayoutMode.Flat:
            default:
                return root;
        }

        if (string.IsNullOrWhiteSpace(relative))
            return root;
        // Layout resolution is pure path planning. FileAccessPolicy performs the
        // fail-closed reparse-point validation when the path is actually accessed.
        return SafePath.ResolveWithinRootLexically(root, Path.Combine(root, relative));
    }

    private static string GetRelativeDirectory(string? scopeRoot, string? sourcePath)
    {
        if (scopeRoot is null || sourcePath is null || string.IsNullOrWhiteSpace(scopeRoot) || string.IsNullOrWhiteSpace(sourcePath))
            return string.Empty;
        try
        {
            var root = SafePath.GetFullPath(scopeRoot.Trim().Trim('"'));
            var source = SafePath.GetFullPath(sourcePath);
            var rootPrefix = SafePath.GetRootPrefix(root);
            if (!SafePath.IsWithinRoot(root, source))
                return string.Empty;
            var relativeFile = source.Substring(rootPrefix.Length);
            var directory = Path.GetDirectoryName(relativeFile);
            return string.IsNullOrEmpty(directory) ? string.Empty : directory;
        }
        catch (Exception ex) when (ex is ArgumentException or NotSupportedException or PathTooLongException)
        {
            return string.Empty;
        }
    }
}

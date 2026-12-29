using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using InventorExport.Core.Platform;

namespace InventorExport.Engines;

/// <summary>Shared reservation algorithm for preview and export. Reserved paths never collide.</summary>
public sealed class OutputPathPlanner
{
    private readonly FilenameTemplateEngine _templates = new();

    public string? Reserve(DocumentTemplateContext context, string outputFolder, string? template,
        ExportFormat format, CollisionMode collisionMode, ISet<string> reservedPaths,
        bool createOutputDirectory = true)
    {
        if (context is null)
            throw new ArgumentNullException(nameof(context));
        if (reservedPaths is null)
            throw new ArgumentNullException(nameof(reservedPaths));
        if (string.IsNullOrWhiteSpace(outputFolder))
            throw new ArgumentException("Output folder is required.", nameof(outputFolder));

        var root = createOutputDirectory
            ? FileAccessPolicy.PrepareOutputDirectory(outputFolder)
            : SafePath.GetFullPath(outputFolder.Trim().Trim('"'));
        if (!createOutputDirectory)
        {
            SafePath.AssertNoReparsePoint(root);
            if (File.Exists(root))
                throw new IOException("The path exists but is not a directory: " + root);
        }
        var rootPrefix = SafePath.GetRootPrefix(root);
        var baseName = _templates.ResolveWithDiagnostics(template, context).FileName;
        if (string.IsNullOrWhiteSpace(baseName))
            throw new InvalidOperationException("Filename template produced an empty name.");

        var extension = GetExtension(format);
        var candidate = SafePath.ResolveWithinRootLexically(root, Path.Combine(rootPrefix, baseName + extension));

        if (Exists(candidate) || reservedPaths.Contains(candidate))
        {
            if (collisionMode == CollisionMode.Skip)
                return null;

            var usedVersions = GetUsedVersions(rootPrefix, baseName, extension, reservedPaths);
            var found = false;
            for (var version = 1; version <= RuntimeLimits.MaxOutputVersion; version++)
            {
                if (usedVersions.Contains(version))
                    continue;

                candidate = SafePath.ResolveWithinRootLexically(root, Path.Combine(rootPrefix,
                    baseName + "_v" + version.ToString("D4", CultureInfo.InvariantCulture) + extension));
                if (Exists(candidate))
                    continue;
                found = true;
                break;
            }
            if (!found)
                throw new InvalidOperationException("No free versioned filename is available.");
        }

        reservedPaths.Add(candidate);
        return candidate;
    }

    private static HashSet<int> GetUsedVersions(string rootPrefix, string baseName, string extension,
        ISet<string> reservedPaths)
    {
        var comparison = Path.DirectorySeparatorChar == '\\'
            ? StringComparison.OrdinalIgnoreCase
            : StringComparison.Ordinal;
        var filePrefix = baseName + "_v";
        var used = new HashSet<int>();
        foreach (var reserved in reservedPaths)
        {
            if (!reserved.StartsWith(rootPrefix, comparison) ||
                !string.Equals(Path.GetExtension(reserved), extension, comparison))
                continue;

            var name = Path.GetFileNameWithoutExtension(reserved);
            if (string.IsNullOrEmpty(name) || !name.StartsWith(filePrefix, comparison))
                continue;

            var versionText = name.Substring(filePrefix.Length);
            if (int.TryParse(versionText, NumberStyles.None, CultureInfo.InvariantCulture, out var version) &&
                version > 0 && version <= RuntimeLimits.MaxOutputVersion)
                used.Add(version);
        }
        return used;
    }

    private static bool Exists(string path)
    {
        if (File.Exists(path))
            return true;

        // Windows file APIs are already case-insensitive; avoid directory enumeration.
        if (Path.DirectorySeparatorChar == '\\')
            return false;

        var directory = Path.GetDirectoryName(path);
        if (string.IsNullOrEmpty(directory) || !Directory.Exists(directory))
            return false;
        var name = Path.GetFileName(path);
        return Directory.EnumerateFiles(directory).Any(file =>
            string.Equals(Path.GetFileName(file), name, StringComparison.OrdinalIgnoreCase));
    }

    private static string GetExtension(ExportFormat format) => format switch
    {
        ExportFormat.Pdf => ".pdf",
        ExportFormat.Dxf => ".dxf",
        ExportFormat.Step => ".step",
        ExportFormat.Stl => ".stl",
        _ => throw new ArgumentOutOfRangeException(nameof(format))
    };
}

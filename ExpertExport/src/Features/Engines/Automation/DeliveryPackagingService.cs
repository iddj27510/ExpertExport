using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using InventorExport.Core.Platform;

namespace InventorExport.Engines;

/// <summary>Creates deterministic local ZIP delivery packages without deleting source outputs.</summary>
public sealed class DeliveryPackagingService
{
    public string CreateZip(IEnumerable<string> outputPaths, string outputFolder, string packageName, ZipCompressionMode compressionMode = ZipCompressionMode.Optimal)
    {
        if (outputPaths is null) throw new ArgumentNullException(nameof(outputPaths));
        if (string.IsNullOrWhiteSpace(outputFolder)) throw new ArgumentException("Output folder is required.", nameof(outputFolder));
        if (string.IsNullOrWhiteSpace(packageName)) throw new ArgumentException("Package name is required.", nameof(packageName));

        var packageRoot = FileAccessPolicy.PrepareOutputDirectory(outputFolder);
        var files = outputPaths
            .Where(path => !string.IsNullOrWhiteSpace(path))
            .Select(path => FileAccessPolicy.ResolveOutputPath(packageRoot, path))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(path => path, StringComparer.OrdinalIgnoreCase)
            .ToArray();
        if (files.Length == 0) throw new InvalidOperationException("No completed output files are available for packaging.");
        foreach (var file in files)
        {
            using (FileAccessPolicy.OpenRead(file, packageRoot))
            {
            }
        }
        var safeName = string.Concat((packageName ?? "ExpertExport-Package").Select(character =>
            char.IsLetterOrDigit(character) || character is '-' or '_' ? character : '-')).Trim('-');
        if (string.IsNullOrEmpty(safeName)) safeName = "ExpertExport-Package";
        var timestamp = DateTimeOffset.UtcNow.ToString("yyyyMMdd-HHmmss");
        var packagePath = FileAccessPolicy.ResolveOutputPath(packageRoot,
            Path.Combine(packageRoot, safeName + "-" + timestamp + ".zip"));
        using (var archive = ZipFile.Open(packagePath, ZipArchiveMode.Create))
        {
            foreach (var file in files)
                archive.CreateEntryFromFile(file, GetEntryName(packageRoot, file), compressionMode.ToCompressionLevel());
        }
        return packagePath;
    }

    private static string GetEntryName(string packageRoot, string file)
    {
        var rootPrefix = SafePath.GetRootPrefix(packageRoot);
        var comparison = Path.DirectorySeparatorChar == '\\'
            ? StringComparison.OrdinalIgnoreCase
            : StringComparison.Ordinal;
        if (!file.StartsWith(rootPrefix, comparison))
            throw new InvalidOperationException("The output file is outside the allowed root folder.");

        var relative = file.Substring(rootPrefix.Length);
        if (string.IsNullOrWhiteSpace(relative) || Path.IsPathRooted(relative))
            throw new InvalidOperationException("The output file does not have a valid relative path.");

        var entryName = relative
            .Replace(Path.DirectorySeparatorChar, '/')
            .Replace(Path.AltDirectorySeparatorChar, '/');
        if (entryName.StartsWith("/", StringComparison.Ordinal) ||
            entryName.Equals("..", StringComparison.Ordinal) ||
            entryName.StartsWith("../", StringComparison.Ordinal) ||
            entryName.IndexOf("../", StringComparison.Ordinal) >= 0)
            throw new InvalidOperationException("The output file path escapes the allowed root folder.");

        return entryName;
    }
}

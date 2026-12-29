using System;
using System.IO;

namespace InventorExport.Engines;

public enum ExportDiffKind
{
    Unknown,
    New,
    Unchanged,
    SourceNewer
}

public static class ExportDiffService
{
    public static ExportDiffKind Classify(string sourcePath, string outputPath)
    {
        if (string.IsNullOrWhiteSpace(sourcePath) || string.IsNullOrWhiteSpace(outputPath))
            return ExportDiffKind.Unknown;
        try
        {
            if (!File.Exists(outputPath))
                return ExportDiffKind.New;
            if (!File.Exists(sourcePath))
                return ExportDiffKind.Unknown;
            var sourceModified = File.GetLastWriteTimeUtc(sourcePath);
            var outputModified = File.GetLastWriteTimeUtc(outputPath);
            return outputModified >= sourceModified ? ExportDiffKind.Unchanged : ExportDiffKind.SourceNewer;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException)
        {
            return ExportDiffKind.Unknown;
        }
    }

    public static string Describe(ExportDiffKind kind) => kind switch
    {
        ExportDiffKind.New => "NEW",
        ExportDiffKind.Unchanged => "UNCHANGED",
        ExportDiffKind.SourceNewer => "SOURCE_NEWER",
        _ => "UNKNOWN"
    };
}

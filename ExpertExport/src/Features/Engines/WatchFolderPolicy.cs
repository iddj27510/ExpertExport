using System;
using InventorExport.Core;

namespace InventorExport.Engines;

/// <summary>Watch-folder input policy. Drawings are excluded until a drawing exporter exists.</summary>
public static class WatchFolderPolicy
{
    public static bool IsEligible(string? path)
    {
        return DocumentExtensions.IsPartOrAssembly(path);
    }

    public static bool IsOutput(string? path) => ExportFormatExtensions.FromExtension(path) is not null;
}
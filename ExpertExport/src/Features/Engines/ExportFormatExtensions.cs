using System;
using System.IO;

namespace InventorExport.Engines;

public static class ExportFormatExtensions
{
    public static string GetExtension(this ExportFormat format) => format switch
    {
        ExportFormat.Pdf => ".pdf",
        ExportFormat.Dxf => ".dxf",
        ExportFormat.Step => ".step",
        ExportFormat.Stl => ".stl",
        _ => throw new ArgumentOutOfRangeException(nameof(format))
    };

    public static string ToDisplayName(this ExportFormat format) => format switch
    {
        ExportFormat.Dxf => "DXF",
        ExportFormat.Step => "STEP AP214",
        ExportFormat.Stl => "STL",
        _ => format.ToString().ToUpperInvariant()
    };

    public static ExportFormat Parse(string? value)
    {
        var normalized = (value ?? string.Empty).Trim().ToUpperInvariant();
        return normalized switch
        {
            "DXF" => ExportFormat.Dxf,
            "STEP" or "STEP AP214" or "AP214" => ExportFormat.Step,
            "PDF" => ExportFormat.Pdf,
            "STL" => ExportFormat.Stl,
            _ => throw new ArgumentException("Unsupported export format: " + value, nameof(value))
        };
    }

    public static ExportFormat? FromExtension(string? path)
    {
        var extension = Path.GetExtension(path ?? string.Empty).ToLowerInvariant();
        return extension switch
        {
            ".dxf" => ExportFormat.Dxf,
            ".step" or ".stp" => ExportFormat.Step,
            ".pdf" => ExportFormat.Pdf,
            ".stl" => ExportFormat.Stl,
            _ => null
        };
    }
}
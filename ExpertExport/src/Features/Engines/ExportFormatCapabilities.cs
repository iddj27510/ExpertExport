using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace InventorExport.Engines;

public static class ExportFormatCapabilities
{
    public static IReadOnlyList<ExportFormat> V1Formats { get; } =
        new[] { ExportFormat.Pdf, ExportFormat.Dxf, ExportFormat.Step, ExportFormat.Stl };

    public static IReadOnlyList<ExportFormat> ForDocument(string fullName) =>
        ForDocumentKind(InventorDocumentKindExtensions.FromExtension(fullName));

    public static IReadOnlyList<ExportFormat> ForDocumentKind(InventorDocumentKind kind) =>
        kind switch
        {
            InventorDocumentKind.Part => V1Formats,
            InventorDocumentKind.Assembly => new[] { ExportFormat.Pdf, ExportFormat.Step, ExportFormat.Stl },
            InventorDocumentKind.Drawing => new[] { ExportFormat.Pdf },
            InventorDocumentKind.Presentation => new[] { ExportFormat.Pdf },
            _ => Array.Empty<ExportFormat>()
        };

    public static bool IsSupported(string fullName, ExportFormat format) =>
        IsSupported(InventorDocumentKindExtensions.FromExtension(fullName), format);

    public static bool IsSupported(InventorDocumentKind kind, ExportFormat format) =>
        V1Formats.Contains(format) && ForDocumentKind(kind).Contains(format);

    public static string GetUnsupportedReason(string fullName, ExportFormat format)
    {
        if (!V1Formats.Contains(format))
            return format + " export is not available in Expert Export V1.";
        var supported = ForDocument(fullName);
        if (supported.Count == 0)
            return "This document type is not supported by Expert Export V1.";
        return format.ToDisplayName() + " export is not supported for " +
               Path.GetExtension(fullName ?? string.Empty) + " documents.";
    }

    public static string GetUnsupportedReason(InventorDocumentKind kind, ExportFormat format)
    {
        if (!V1Formats.Contains(format))
            return format + " export is not available in Expert Export V1.";
        var supported = ForDocumentKind(kind);
        if (supported.Count == 0)
            return "This document type is not supported by Expert Export V1.";
        return format.ToDisplayName() + " export is not supported for " + kind + " documents.";
    }
}

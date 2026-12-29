using System;
using System.IO;

namespace InventorExport.Core;

/// <summary>Canonical Autodesk Inventor document file extensions.</summary>
public static class DocumentExtensions
{
    public const string Part = ".ipt";
    public const string Assembly = ".iam";
    public const string Drawing = ".idw";
    public const string Dwg = ".dwg";
    public const string Presentation = ".ipn";

    public static bool IsPartOrAssembly(string? path)
    {
        var extension = Path.GetExtension(path ?? string.Empty);
        return string.Equals(extension, Part, StringComparison.OrdinalIgnoreCase)
            || string.Equals(extension, Assembly, StringComparison.OrdinalIgnoreCase);
    }
}

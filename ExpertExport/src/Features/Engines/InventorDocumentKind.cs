using System.IO;

namespace InventorExport.Engines;

public enum InventorDocumentKind
{
    Unknown,
    Part,
    Assembly,
    Drawing,
    Presentation
}

public static class InventorDocumentKindExtensions
{
    public static InventorDocumentKind FromExtension(string? fullName)
    {
        var extension = Path.GetExtension(fullName ?? string.Empty).ToLowerInvariant();
        return extension switch
        {
            ".ipt" => InventorDocumentKind.Part,
            ".iam" => InventorDocumentKind.Assembly,
            ".idw" or ".dwg" => InventorDocumentKind.Drawing,
            ".ipn" => InventorDocumentKind.Presentation,
            _ => InventorDocumentKind.Unknown
        };
    }
}

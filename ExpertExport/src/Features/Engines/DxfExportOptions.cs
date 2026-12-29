using System;

namespace InventorExport.Engines;

/// <summary>Builds Inventor flat-pattern DXF DataIO options with validated layer names.</summary>
public static class DxfExportOptions
{
    public static string Build(string dxfVersion, string? outerProfileLayer, string? interiorProfilesLayer)
    {
        var version = (dxfVersion ?? string.Empty).Trim();
        if (version.Length is < 1 or > 16)
            throw new ArgumentException("DXF version must contain 1 to 16 characters.", nameof(dxfVersion));

        var outer = NormalizeLayerName(outerProfileLayer, nameof(outerProfileLayer));
        var interior = NormalizeLayerName(interiorProfilesLayer, nameof(interiorProfilesLayer));
        return "FLAT PATTERN DXF?AcadVersion=" + version +
               "&SimplifySplines=True&RebaseGeometry=True" +
               "&OuterProfileLayer=" + outer +
               "&InteriorProfilesLayer=" + interior;
    }

    public static string NormalizeLayerName(string? value, string propertyName = "LayerName")
    {
        var trimmed = (value ?? string.Empty).Trim();
        if (trimmed.Length == 0)
            return "0";
        if (trimmed.Length > 64)
            throw new ArgumentException($"{propertyName} must contain at most 64 characters.", propertyName);
        foreach (var character in trimmed)
        {
            if (!char.IsLetterOrDigit(character) && character is not ('_' or '-' or '.' or ' '))
                throw new ArgumentException($"{propertyName} contains unsupported characters.", propertyName);
        }
        return trimmed;
    }
}

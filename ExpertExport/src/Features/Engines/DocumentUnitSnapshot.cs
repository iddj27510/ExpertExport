using System.Globalization;

namespace InventorExport.Engines;

/// <summary>
/// Source-unit metadata read from Inventor. Database lengths are always centimetres; the
/// document length unit is the display/default unit and must not be confused with database units.
/// </summary>
public sealed class DocumentUnitSnapshot
{
    public DocumentLengthUnit LengthUnit { get; set; } = DocumentLengthUnit.Unknown;
    public string LengthUnitName { get; set; } = string.Empty;
    public int? LengthDisplayPrecision { get; set; }
    public double? DrawingViewScale { get; set; }
    public string DrawingViewScaleText { get; set; } = string.Empty;
    public DocumentLengthUnit DatabaseLengthUnit => DocumentLengthUnit.Centimeter;
    public bool IsLengthUnitKnown => LengthUnit != DocumentLengthUnit.Unknown;

    public string ToLogString()
    {
        var scale = DrawingViewScale.HasValue
            ? DrawingViewScale.Value.ToString("0.####", CultureInfo.InvariantCulture)
            : "n/a";
        return "length=" + DocumentUnits.GetSymbol(LengthUnit) +
               " | raw=" + (string.IsNullOrWhiteSpace(LengthUnitName) ? "UNKNOWN" : LengthUnitName) +
               " | precision=" + (LengthDisplayPrecision.HasValue ? LengthDisplayPrecision.Value.ToString(CultureInfo.InvariantCulture) : "n/a") +
               " | database=" + DocumentUnits.GetSymbol(DatabaseLengthUnit) +
               " | drawing_scale=" + scale;
    }
}

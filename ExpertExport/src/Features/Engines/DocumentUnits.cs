using System;
using System.Globalization;

namespace InventorExport.Engines;

public static class DocumentUnits
{
    public static DocumentLengthUnit FromInventorName(string? name)
    {
        var value = (name ?? string.Empty).Trim();
        if (value.Length == 0) return DocumentLengthUnit.Unknown;
        if (value.StartsWith("System.Enum.", StringComparison.Ordinal)) value = value.Substring("System.Enum.".Length);
        if (value.IndexOf('.') >= 0) value = value.Substring(value.LastIndexOf('.') + 1);
        return value.ToLowerInvariant() switch
        {
            "kmillimeterlengthunits" or "millimeter" or "millimetre" or "mm" => DocumentLengthUnit.Millimeter,
            "kcentimeterlengthunits" or "centimeter" or "centimetre" or "cm" => DocumentLengthUnit.Centimeter,
            "kmeterlengthunits" or "meter" or "metre" or "m" => DocumentLengthUnit.Meter,
            "kinchlengthunits" or "inch" or "inches" or "in" => DocumentLengthUnit.Inch,
            "kfootlengthunits" or "foot" or "feet" or "ft" => DocumentLengthUnit.Foot,
            "kyardlengthunits" or "yard" or "yards" or "yd" => DocumentLengthUnit.Yard,
            "kmillengthunits" or "mil" => DocumentLengthUnit.Mil,
            "kmicroinchlengthunits" or "microinch" or "microinches" or "µin" => DocumentLengthUnit.Microinch,
            "kdatabaselengthunits" or "database" => DocumentLengthUnit.Centimeter,
            _ => DocumentLengthUnit.Unknown
        };
    }

    public static double MillimetersPerUnit(DocumentLengthUnit unit) => unit switch
    {
        DocumentLengthUnit.Millimeter => 1.0,
        DocumentLengthUnit.Centimeter => 10.0,
        DocumentLengthUnit.Meter => 1000.0,
        DocumentLengthUnit.Inch => 25.4,
        DocumentLengthUnit.Foot => 304.8,
        DocumentLengthUnit.Yard => 914.4,
        DocumentLengthUnit.Mil => 0.0254,
        DocumentLengthUnit.Microinch => 0.0000254,
        _ => throw new ArgumentOutOfRangeException(nameof(unit), unit, "A known length unit is required.")
    };

    public static double ConversionFactor(DocumentLengthUnit sourceUnit, DocumentLengthUnit targetUnit)
    {
        if (sourceUnit == DocumentLengthUnit.Unknown || targetUnit == DocumentLengthUnit.Unknown)
            throw new ArgumentOutOfRangeException(nameof(sourceUnit), "Both source and target length units must be known.");
        return MillimetersPerUnit(sourceUnit) / MillimetersPerUnit(targetUnit);
    }

    public static int? ToDxfInsUnits(DocumentLengthUnit unit) => unit switch
    {
        DocumentLengthUnit.Inch => 1,
        DocumentLengthUnit.Foot => 2,
        DocumentLengthUnit.Millimeter => 4,
        DocumentLengthUnit.Centimeter => 5,
        DocumentLengthUnit.Meter => 6,
        DocumentLengthUnit.Microinch => 8,
        DocumentLengthUnit.Mil => 9,
        DocumentLengthUnit.Yard => 10,
        _ => null
    };

    public static string GetSymbol(DocumentLengthUnit unit) => unit switch
    {
        DocumentLengthUnit.Millimeter => "mm",
        DocumentLengthUnit.Centimeter => "cm",
        DocumentLengthUnit.Meter => "m",
        DocumentLengthUnit.Inch => "in",
        DocumentLengthUnit.Foot => "ft",
        DocumentLengthUnit.Yard => "yd",
        DocumentLengthUnit.Mil => "mil",
        DocumentLengthUnit.Microinch => "µin",
        _ => "?"
    };

    public static double ToMillimetersFromDatabase(double databaseValue)
    {
        if (!IsFinite(databaseValue)) throw new ArgumentOutOfRangeException(nameof(databaseValue));
        return databaseValue * 10.0;
    }

    public static double FromMillimeters(double millimeters, DocumentLengthUnit unit)
    {
        if (!IsFinite(millimeters)) throw new ArgumentOutOfRangeException(nameof(millimeters));
        if (unit == DocumentLengthUnit.Unknown) return millimeters;
        return millimeters / MillimetersPerUnit(unit);
    }

    public static string Format(double value, DocumentLengthUnit unit)
    {
        if (unit == DocumentLengthUnit.Unknown || !IsFinite(value)) return "—";
        var text = value.ToString("0.####", CultureInfo.InvariantCulture);
        return text + " " + GetSymbol(unit);
    }

    private static bool IsFinite(double value) => !double.IsNaN(value) && !double.IsInfinity(value);
}
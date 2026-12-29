using System;

namespace InventorExport.Engines;

/// <summary>Stable Inventor STL translator option values from the Autodesk translator contract.</summary>
public static class StlExportOptions
{
    public const int BinaryOutput = 0;
    public const int InchUnits = 2;
    public const int FootUnits = 3;
    public const int CentimeterUnits = 4;
    public const int MillimeterUnits = 5;
    public const int MeterUnits = 1;

    public static bool TryGetExportUnits(DocumentLengthUnit unit, out int value)
    {
        value = unit switch
        {
            DocumentLengthUnit.Inch => InchUnits,
            DocumentLengthUnit.Foot => FootUnits,
            DocumentLengthUnit.Centimeter => CentimeterUnits,
            DocumentLengthUnit.Millimeter => MillimeterUnits,
            DocumentLengthUnit.Meter => MeterUnits,
            _ => 0
        };
        return value != 0;
    }

    public static int GetExportUnits(DocumentLengthUnit unit) =>
        TryGetExportUnits(unit, out var value)
            ? value
            : throw new ArgumentOutOfRangeException(nameof(unit), unit, "The STL translator does not support this length unit.");
    public const int OneFile = 0;
    public const int HighResolution = 0;
    public const bool ExportColor = true;
}

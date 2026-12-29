using System;
using System.Globalization;
using Inventor;
using InventorExport.Engines;

namespace InventorExport.AddIn;

/// <summary>Read-only Inventor unit metadata probe. It never changes document units or geometry.</summary>
internal static class InventorUnitReader
{
    public static DocumentUnitSnapshot Read(dynamic document)
    {
        var snapshot = new DocumentUnitSnapshot();
        try
        {
            dynamic units = document.UnitsOfMeasure;
            var lengthUnits = units.LengthUnits;
            snapshot.LengthUnitName = Convert.ToString(units.GetStringFromType(lengthUnits)) ?? string.Empty;
            snapshot.LengthUnit = DocumentUnits.FromInventorName(snapshot.LengthUnitName);
            try { snapshot.LengthDisplayPrecision = Convert.ToInt32(units.LengthDisplayPrecision); }
            catch { }
        }
        catch
        {
            snapshot.LengthUnitName = "UNKNOWN";
            snapshot.LengthUnit = DocumentLengthUnit.Unknown;
        }

        try
        {
            if ((DocumentTypeEnum)document.DocumentType == DocumentTypeEnum.kDrawingDocumentObject)
                ReadDrawingViewScale(document, snapshot);
        }
        catch
        {
            // Scale is informational for PDF; failure must not block export.
        }

        return snapshot;
    }

    private static void ReadDrawingViewScale(dynamic document, DocumentUnitSnapshot snapshot)
    {
        try
        {
            dynamic sheets = document.Sheets;
            if (sheets is null)
                return;
            foreach (dynamic sheet in sheets)
            {
                dynamic views = sheet.DrawingViews;
                if (views is null)
                    continue;
                foreach (dynamic view in views)
                {
                    try
                    {
                        var scale = Convert.ToDouble(view.Scale, CultureInfo.InvariantCulture);
                        if (double.IsNaN(scale) || double.IsInfinity(scale) || scale <= 0)
                            continue;
                        snapshot.DrawingViewScale = scale;
                        snapshot.DrawingViewScaleText = scale.ToString("0.####", CultureInfo.InvariantCulture);
                        return;
                    }
                    catch
                    {
                        // Try the next view when a view does not expose a numeric scale.
                    }
                }
            }
        }
        catch
        {
            // Drawing scale is optional metadata.
        }
    }
}

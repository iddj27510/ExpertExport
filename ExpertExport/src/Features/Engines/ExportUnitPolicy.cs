using System;
using System.Globalization;

namespace InventorExport.Engines;

public enum ExportUnitBehavior
{
    SourceUnits,
    FixedMillimeters,
    UnitlessNumericScale,
    Visual
}

/// <summary>Resolved, explicit unit decision for one export. Factor multiplies source numeric values.</summary>
public sealed class ExportUnitPlan
{
    public ExportFormat Format { get; set; }
    public DocumentLengthUnit SourceUnit { get; set; } = DocumentLengthUnit.Unknown;
    public DocumentLengthUnit RequestedUnit { get; set; } = DocumentLengthUnit.Unknown;
    public DocumentLengthUnit EffectiveUnit { get; set; } = DocumentLengthUnit.Unknown;
    public ExportUnitBehavior Behavior { get; set; }
    public double? Factor { get; set; }
    public bool IsOverrideApplied { get; set; }
    public bool IsUnitlessFormat { get; set; }
    public string Warning { get; set; } = string.Empty;
    public string Error { get; set; } = string.Empty;
    public bool IsValid => string.IsNullOrEmpty(Error);

    public string GetSummary()
    {
        var factor = Factor.HasValue ? Factor.Value.ToString("G17", CultureInfo.InvariantCulture) : "n/a";
        return "source=" + DocumentUnits.GetSymbol(SourceUnit) +
               " | requested=" + (RequestedUnit == DocumentLengthUnit.Unknown ? "document" : DocumentUnits.GetSymbol(RequestedUnit)) +
               " | effective=" + DocumentUnits.GetSymbol(EffectiveUnit) +
               " | factor=" + factor +
               " | behavior=" + Behavior +
               " | override=" + (IsOverrideApplied ? "true" : "false") +
               (string.IsNullOrWhiteSpace(Warning) ? string.Empty : " | warning=" + Warning) +
               (string.IsNullOrWhiteSpace(Error) ? string.Empty : " | error=" + Error);
    }
}

public static class ExportUnitPolicy
{
    public static ExportUnitPlan Resolve(
        ExportFormat format,
        DocumentLengthUnit sourceUnit,
        DocumentLengthUnit? targetUnit = null)
    {
        var plan = new ExportUnitPlan
        {
            Format = format,
            SourceUnit = sourceUnit,
            RequestedUnit = targetUnit ?? DocumentLengthUnit.Unknown,
            EffectiveUnit = sourceUnit
        };

        if (!Enum.IsDefined(typeof(ExportFormat), format))
        {
            plan.Error = "Unsupported export format for unit policy.";
            return plan;
        }
        if (targetUnit == DocumentLengthUnit.Unknown)
        {
            plan.Error = "The target length unit is unknown.";
            return plan;
        }

        switch (format)
        {
            case ExportFormat.Pdf:
                plan.Behavior = ExportUnitBehavior.Visual;
                plan.EffectiveUnit = sourceUnit;
                if (targetUnit.HasValue && targetUnit.Value != sourceUnit)
                {
                    plan.Warning = "PDF is a visual output; the unit override does not rescale geometry.";
                }
                else if (sourceUnit == DocumentLengthUnit.Unknown)
                {
                    plan.Warning = "The source length unit is unknown; PDF remains a visual output.";
                }
                return plan;

            case ExportFormat.Dxf:
            case ExportFormat.Step:
                plan.Behavior = ExportUnitBehavior.SourceUnits;
                plan.EffectiveUnit = sourceUnit;
                if (targetUnit.HasValue && targetUnit.Value != sourceUnit)
                {
                    plan.Error = sourceUnit == DocumentLengthUnit.Unknown
                        ? "Cannot apply a target-unit override because the source length unit is unknown."
                        : "V1 preserves source units for DXF and STEP; a different target-unit override is not runtime-proven.";
                    return plan;
                }
                if (sourceUnit == DocumentLengthUnit.Unknown)
                {
                    plan.Warning = "The source length unit is unknown; output-unit verification is skipped.";
                }
                return plan;

            case ExportFormat.Stl:
                plan.Behavior = ExportUnitBehavior.UnitlessNumericScale;
                plan.IsUnitlessFormat = true;
                plan.EffectiveUnit = targetUnit ?? DocumentLengthUnit.Millimeter;
                if (!StlExportOptions.TryGetExportUnits(plan.EffectiveUnit, out _))
                {
                    plan.Error = "The STL translator unit mapping does not support " +
                                 DocumentUnits.GetSymbol(plan.EffectiveUnit) + ".";
                    return plan;
                }
                if (sourceUnit != DocumentLengthUnit.Unknown)
                {
                    plan.Factor = DocumentUnits.ConversionFactor(sourceUnit, plan.EffectiveUnit);
                    plan.IsOverrideApplied = targetUnit.HasValue && targetUnit.Value != sourceUnit;
                }
                plan.Warning = "STL is unitless; numeric coordinates use " +
                               DocumentUnits.GetSymbol(plan.EffectiveUnit) + ".";
                return plan;

            default:
                plan.Error = "Unsupported export format for unit policy.";
                return plan;
        }
    }

    public static DocumentLengthUnit? ParseTargetUnit(string? value)
    {
        var normalized = (value ?? string.Empty).Trim();
        if (normalized.Length == 0 ||
            string.Equals(normalized, "Document units", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(normalized, "Source unit", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(normalized, "Source", StringComparison.OrdinalIgnoreCase))
            return null;

        return normalized.ToLowerInvariant() switch
        {
            "millimeter" or "millimetre" or "mm" => DocumentLengthUnit.Millimeter,
            "centimeter" or "centimetre" or "cm" => DocumentLengthUnit.Centimeter,
            "meter" or "metre" or "m" => DocumentLengthUnit.Meter,
            "inch" or "inches" or "in" => DocumentLengthUnit.Inch,
            "foot" or "feet" or "ft" => DocumentLengthUnit.Foot,
            _ => DocumentLengthUnit.Unknown
        };
    }
}

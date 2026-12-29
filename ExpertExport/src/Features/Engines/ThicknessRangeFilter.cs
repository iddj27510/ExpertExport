using System;
using System.Globalization;

namespace InventorExport.Engines;

/// <summary>
/// Parses optional user-entered canonical millimetre bounds and applies them to candidate thickness values.
/// Invalid or non-finite bounds are ignored so a partially typed filter never hides data unexpectedly.
/// </summary>
public sealed class ThicknessRangeFilter
{
    public static ThicknessRangeFilter Empty { get; } = new(null, null);

    public ThicknessRangeFilter(double? minimumMm, double? maximumMm)
    {
        MinimumMm = minimumMm;
        MaximumMm = maximumMm;
    }

    public double? MinimumMm { get; }

    public double? MaximumMm { get; }

    public bool IsActive => MinimumMm.HasValue || MaximumMm.HasValue;

    public static ThicknessRangeFilter Parse(string? minimumText, string? maximumText, CultureInfo? culture = null)
    {
        var format = culture ?? CultureInfo.CurrentCulture;
        var minimum = ParseBound(minimumText, format);
        var maximum = ParseBound(maximumText, format);
        if (minimum.HasValue && maximum.HasValue && minimum.Value > maximum.Value)
            (minimum, maximum) = (maximum, minimum);
        return new ThicknessRangeFilter(minimum, maximum);
    }

    public bool Matches(double millimeters)
    {
        if (double.IsNaN(millimeters) || double.IsInfinity(millimeters))
            return false;
        if (MinimumMm.HasValue && millimeters < MinimumMm.Value)
            return false;
        if (MaximumMm.HasValue && millimeters > MaximumMm.Value)
            return false;
        return true;
    }

    private static double? ParseBound(string? text, CultureInfo culture)
    {
        if (string.IsNullOrWhiteSpace(text))
            return null;
        if (!double.TryParse(text!.Trim(), NumberStyles.Float, culture, out var value))
            return null;
        return double.IsNaN(value) || double.IsInfinity(value) ? null : value;
    }
}

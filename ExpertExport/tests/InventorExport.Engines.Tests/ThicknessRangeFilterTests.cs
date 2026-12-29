using System.Globalization;
using InventorExport.Engines;
using Xunit;

namespace InventorExport.Engines.Tests;

public sealed class ThicknessRangeFilterTests
{
    [Fact]
    public void EmptyFilterAcceptsFiniteValues()
    {
        var filter = ThicknessRangeFilter.Empty;

        Assert.True(filter.Matches(0));
        Assert.True(filter.Matches(123.456));
        Assert.False(filter.Matches(double.NaN));
    }

    [Fact]
    public void BoundsAreAppliedToCanonicalMillimetres()
    {
        var filter = ThicknessRangeFilter.Parse("1.5", "3.5", CultureInfo.InvariantCulture);

        Assert.False(filter.Matches(1.49));
        Assert.True(filter.Matches(1.5));
        Assert.True(filter.Matches(3.5));
        Assert.False(filter.Matches(3.51));
    }

    [Fact]
    public void ReversedBoundsAreNormalized()
    {
        var filter = ThicknessRangeFilter.Parse("3.5", "1.5", CultureInfo.InvariantCulture);

        Assert.Equal(1.5, filter.MinimumMm);
        Assert.Equal(3.5, filter.MaximumMm);
        Assert.True(filter.Matches(2));
    }

    [Theory]
    [InlineData("", "2", null, 2.0)]
    [InlineData("2", "", 2.0, null)]
    [InlineData("invalid", "3", null, 3.0)]
    [InlineData("NaN", "Infinity", null, null)]
    public void PartialAndInvalidBoundsAreHandledSafely(string minimum, string maximum, double? expectedMinimum, double? expectedMaximum)
    {
        var filter = ThicknessRangeFilter.Parse(minimum, maximum, CultureInfo.InvariantCulture);

        Assert.Equal(expectedMinimum, filter.MinimumMm);
        Assert.Equal(expectedMaximum, filter.MaximumMm);
    }

    [Fact]
    public void MixedUnitCandidatesFilterByCanonicalValue()
    {
        var filter = ThicknessRangeFilter.Parse("1.9", "2.1", CultureInfo.InvariantCulture);
        var metric = new ExportCandidate { ThicknessMm = 2.0, ThicknessValue = 2.0, LengthUnit = DocumentLengthUnit.Millimeter };
        var imperial = new ExportCandidate { ThicknessMm = 2.0, ThicknessValue = 2.0 / 25.4, LengthUnit = DocumentLengthUnit.Inch };
        var thick = new ExportCandidate { ThicknessMm = 3.0, ThicknessValue = 3.0, LengthUnit = DocumentLengthUnit.Millimeter };

        Assert.True(filter.Matches(metric.ThicknessMm));
        Assert.True(filter.Matches(imperial.ThicknessMm));
        Assert.False(filter.Matches(thick.ThicknessMm));
        Assert.Equal("0.0787 in", imperial.ThicknessDisplay);
    }
}

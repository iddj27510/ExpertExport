using System;
using System.Globalization;
using InventorExport.Engines;
using Xunit;

namespace InventorExport.Engines.Tests;

public sealed class DocumentUnitFixtureTests
{
    private static ExportCandidate Candidate(string path, double databaseCm, DocumentLengthUnit unit)
    {
        var mm = DocumentUnits.ToMillimetersFromDatabase(databaseCm);
        return new ExportCandidate
        {
            FullPath = path,
            DisplayName = path,
            ThicknessMm = mm,
            LengthUnit = unit,
            ThicknessValue = DocumentUnits.FromMillimeters(mm, unit)
        };
    }

    [Fact]
    public void MetricFixtureDisplaysMillimetersAndKeepsCanonicalValue()
    {
        var candidate = Candidate("MetricPart.ipt", 0.2, DocumentLengthUnit.Millimeter);
        Assert.Equal(2.0, candidate.ThicknessMm, 8);
        Assert.Equal(2.0, candidate.ThicknessValue, 8);
        Assert.Equal("2 mm", candidate.ThicknessDisplay);
    }

    [Fact]
    public void ImperialFixtureDisplaysInchesAndKeepsCanonicalMillimeters()
    {
        var candidate = Candidate("ImperialPart.ipt", 0.2, DocumentLengthUnit.Inch);
        Assert.Equal(2.0, candidate.ThicknessMm, 8);
        Assert.Equal(0.07874015748, candidate.ThicknessValue, 8);
        Assert.Equal("0.0787 in", candidate.ThicknessDisplay);
    }

    [Fact]
    public void MixedFixtureKeepsIndependentUnitsPerCandidate()
    {
        var candidates = new[]
        {
            Candidate("MetricPart.ipt", 0.2, DocumentLengthUnit.Millimeter),
            Candidate("ImperialPart.ipt", 0.2, DocumentLengthUnit.Inch),
            Candidate("CentimeterPart.ipt", 0.2, DocumentLengthUnit.Centimeter)
        };
        Assert.Equal(new[] { "2 mm", "0.0787 in", "0.2 cm" }, Array.ConvertAll(candidates, candidate => candidate.ThicknessDisplay));
        Assert.All(candidates, candidate => Assert.Equal(2.0, candidate.ThicknessMm, 8));
    }

    [Theory]
    [InlineData(DocumentLengthUnit.Millimeter)]
    [InlineData(DocumentLengthUnit.Centimeter)]
    [InlineData(DocumentLengthUnit.Meter)]
    [InlineData(DocumentLengthUnit.Inch)]
    [InlineData(DocumentLengthUnit.Foot)]
    [InlineData(DocumentLengthUnit.Yard)]
    [InlineData(DocumentLengthUnit.Mil)]
    [InlineData(DocumentLengthUnit.Microinch)]
    public void EverySupportedUnitRoundTripsCanonicalMillimeters(DocumentLengthUnit unit)
    {
        var displayValue = DocumentUnits.FromMillimeters(2.0, unit);
        var restored = displayValue * DocumentUnits.MillimetersPerUnit(unit);
        Assert.Equal(2.0, restored, 8);
    }

    [Fact]
    public void UnknownUnitDoesNotInventAMetricOrImperialLabel()
    {
        var candidate = Candidate("UnknownPart.ipt", 0.2, DocumentLengthUnit.Unknown);
        Assert.Equal(DocumentLengthUnit.Unknown, candidate.LengthUnit);
        Assert.Equal(DocumentUnits.Format(2.0, DocumentLengthUnit.Unknown), candidate.ThicknessDisplay);
        Assert.DoesNotContain("mm", candidate.ThicknessDisplay);
        Assert.DoesNotContain(" in", candidate.ThicknessDisplay);
    }

    [Theory]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    [InlineData(double.NegativeInfinity)]
    public void NonFiniteDisplayValuesAreRejected(double value)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => DocumentUnits.FromMillimeters(value, DocumentLengthUnit.Inch));
    }

    [Fact]
    public void ZeroAndNegativeValuesAreNotSilentlyChanged()
    {
        Assert.Equal(0.0, DocumentUnits.FromMillimeters(0.0, DocumentLengthUnit.Millimeter));
        Assert.Equal(-1.0, DocumentUnits.FromMillimeters(-1.0, DocumentLengthUnit.Millimeter));
    }

    [Fact]
    public void MixedFormattingRemainsCultureInvariant()
    {
        var previous = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("sr-Latn-RS");
            Assert.Equal("0.0787 in", Candidate("ImperialPart.ipt", 0.2, DocumentLengthUnit.Inch).ThicknessDisplay);
            Assert.Equal("2 mm", Candidate("MetricPart.ipt", 0.2, DocumentLengthUnit.Millimeter).ThicknessDisplay);
        }
        finally { CultureInfo.CurrentCulture = previous; }
    }
}
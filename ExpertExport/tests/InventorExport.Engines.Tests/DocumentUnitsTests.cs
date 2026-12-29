using System;
using System.Globalization;
using InventorExport.Engines;
using Xunit;

namespace InventorExport.Engines.Tests;

public sealed class DocumentUnitsTests
{
    [Theory]
    [InlineData("kMillimeterLengthUnits", DocumentLengthUnit.Millimeter)]
    [InlineData("kCentimeterLengthUnits", DocumentLengthUnit.Centimeter)]
    [InlineData("kMeterLengthUnits", DocumentLengthUnit.Meter)]
    [InlineData("kInchLengthUnits", DocumentLengthUnit.Inch)]
    [InlineData("kFootLengthUnits", DocumentLengthUnit.Foot)]
    [InlineData("kYardLengthUnits", DocumentLengthUnit.Yard)]
    [InlineData("kMilLengthUnits", DocumentLengthUnit.Mil)]
    [InlineData("kMicroinchLengthUnits", DocumentLengthUnit.Microinch)]
    [InlineData("kDatabaseLengthUnits", DocumentLengthUnit.Centimeter)]
    [InlineData("unknown", DocumentLengthUnit.Unknown)]
    public void InventorNamesMapToDocumentUnits(string name, DocumentLengthUnit expected)
    {
        Assert.Equal(expected, DocumentUnits.FromInventorName(name));
    }

    [Theory]
    [InlineData(DocumentLengthUnit.Inch, 1)]
    [InlineData(DocumentLengthUnit.Foot, 2)]
    [InlineData(DocumentLengthUnit.Millimeter, 4)]
    [InlineData(DocumentLengthUnit.Centimeter, 5)]
    [InlineData(DocumentLengthUnit.Meter, 6)]
    [InlineData(DocumentLengthUnit.Microinch, 8)]
    [InlineData(DocumentLengthUnit.Mil, 9)]
    [InlineData(DocumentLengthUnit.Yard, 10)]
    public void DocumentUnitsMapToDxfInsUnits(DocumentLengthUnit unit, int expected)
    {
        Assert.Equal(expected, DocumentUnits.ToDxfInsUnits(unit));
    }

    [Fact]
    public void UnknownDocumentUnitHasNoDxfInsUnitsMapping()
    {
        Assert.Null(DocumentUnits.ToDxfInsUnits(DocumentLengthUnit.Unknown));
    }

    [Fact]
    public void DatabaseCentimetersConvertToCanonicalMillimeters()
    {
        Assert.Equal(2.0, DocumentUnits.ToMillimetersFromDatabase(0.2), 6);
    }

    [Fact]
    public void InchDisplayPreservesCanonicalMillimeters()
    {
        var mm = DocumentUnits.ToMillimetersFromDatabase(0.2);
        var inch = DocumentUnits.FromMillimeters(mm, DocumentLengthUnit.Inch);
        Assert.Equal(0.07874015748, inch, 8);
        Assert.Equal(2.0, DocumentUnits.FromMillimeters(DocumentUnits.MillimetersPerUnit(DocumentLengthUnit.Inch) * inch, DocumentLengthUnit.Millimeter), 8);
    }

    [Fact]
    public void FormattingIsCultureInvariantAndIncludesUnit()
    {
        var previous = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("sr-Latn-RS");
            Assert.Equal("0.0787 in", DocumentUnits.Format(0.07874015748, DocumentLengthUnit.Inch));
            Assert.Equal("2 mm", DocumentUnits.Format(2.0, DocumentLengthUnit.Millimeter));
        }
        finally { CultureInfo.CurrentCulture = previous; }
    }

    [Fact]
    public void UnknownUnitDoesNotInventADisplayUnit()
    {
        Assert.Equal("—", DocumentUnits.Format(2.0, DocumentLengthUnit.Unknown));
    }

    [Theory]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    [InlineData(double.NegativeInfinity)]
    public void NonFiniteDatabaseValuesAreRejected(double value)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => DocumentUnits.ToMillimetersFromDatabase(value));
    }

    [Fact]
    public void MicroinchSymbolAndAliasUseUnicodeMicroSign()
    {
        Assert.Equal(DocumentLengthUnit.Microinch, DocumentUnits.FromInventorName("µin"));
        Assert.Equal("µin", DocumentUnits.GetSymbol(DocumentLengthUnit.Microinch));
    }

    [Fact]
    public void UnknownAndNonFiniteDisplayUseSingleUnicodeEmDash()
    {
        Assert.Equal("—", DocumentUnits.Format(2.0, DocumentLengthUnit.Unknown));
        Assert.Equal("—", DocumentUnits.Format(double.NaN, DocumentLengthUnit.Millimeter));
    }}
using System;
using InventorExport.Engines;
using Xunit;

namespace InventorExport.Engines.Tests;

public sealed class ExportUnitPolicyTests
{
    [Theory]
    [InlineData(DocumentLengthUnit.Millimeter, DocumentLengthUnit.Centimeter, 0.1)]
    [InlineData(DocumentLengthUnit.Centimeter, DocumentLengthUnit.Millimeter, 10.0)]
    [InlineData(DocumentLengthUnit.Millimeter, DocumentLengthUnit.Meter, 0.001)]
    [InlineData(DocumentLengthUnit.Meter, DocumentLengthUnit.Millimeter, 1000.0)]
    [InlineData(DocumentLengthUnit.Millimeter, DocumentLengthUnit.Inch, 0.03937007874015748)]
    [InlineData(DocumentLengthUnit.Inch, DocumentLengthUnit.Millimeter, 25.4)]
    [InlineData(DocumentLengthUnit.Foot, DocumentLengthUnit.Inch, 12.0)]
    public void ConversionFactorPreservesPhysicalLength(
        DocumentLengthUnit source,
        DocumentLengthUnit target,
        double expected)
    {
        var factor = DocumentUnits.ConversionFactor(source, target);

        Assert.Equal(expected, factor, 12);
        Assert.Equal(1.0, DocumentUnits.ConversionFactor(source, source), 12);
    }

    [Fact]
    public void StlDefaultsToMillimetersAndWarnsThatFormatIsUnitless()
    {
        var plan = ExportUnitPolicy.Resolve(ExportFormat.Stl, DocumentLengthUnit.Inch);

        Assert.True(plan.IsValid, plan.Error);
        Assert.Equal(DocumentLengthUnit.Millimeter, plan.EffectiveUnit);
        Assert.Equal(ExportUnitBehavior.UnitlessNumericScale, plan.Behavior);
        Assert.True(plan.IsUnitlessFormat);
        Assert.Equal(25.4, plan.Factor!.Value, 12);
        Assert.Contains("unitless", plan.Warning, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void StlOverrideUsesRequestedNumericUnit()
    {
        var plan = ExportUnitPolicy.Resolve(ExportFormat.Stl, DocumentLengthUnit.Millimeter, DocumentLengthUnit.Inch);

        Assert.True(plan.IsValid, plan.Error);
        Assert.Equal(DocumentLengthUnit.Inch, plan.EffectiveUnit);
        Assert.True(plan.IsOverrideApplied);
        Assert.Equal(1.0 / 25.4, plan.Factor!.Value, 12);
        Assert.Equal(2, StlExportOptions.GetExportUnits(plan.EffectiveUnit));
    }

    [Theory]
    [InlineData(ExportFormat.Dxf)]
    [InlineData(ExportFormat.Step)]
    public void DxfAndStepPreserveSourceUnits(ExportFormat format)
    {
        var plan = ExportUnitPolicy.Resolve(format, DocumentLengthUnit.Centimeter);

        Assert.True(plan.IsValid, plan.Error);
        Assert.Equal(DocumentLengthUnit.Centimeter, plan.EffectiveUnit);
        Assert.Equal(ExportUnitBehavior.SourceUnits, plan.Behavior);
        Assert.False(plan.IsOverrideApplied);
    }

    [Theory]
    [InlineData(ExportFormat.Dxf)]
    [InlineData(ExportFormat.Step)]
    public void DxfAndStepBlockUnprovenTargetOverride(ExportFormat format)
    {
        var plan = ExportUnitPolicy.Resolve(format, DocumentLengthUnit.Millimeter, DocumentLengthUnit.Inch);

        Assert.False(plan.IsValid);
        Assert.Contains("not runtime-proven", plan.Error, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void PdfOverrideIsVisualOnlyAndDoesNotChangeGeometry()
    {
        var plan = ExportUnitPolicy.Resolve(ExportFormat.Pdf, DocumentLengthUnit.Millimeter, DocumentLengthUnit.Inch);

        Assert.True(plan.IsValid, plan.Error);
        Assert.Equal(DocumentLengthUnit.Millimeter, plan.EffectiveUnit);
        Assert.Equal(ExportUnitBehavior.Visual, plan.Behavior);
        Assert.False(plan.IsOverrideApplied);
        Assert.Contains("visual", plan.Warning, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void UnknownSourceUnitIsExplicitForDxfAndStep()
    {
        var plan = ExportUnitPolicy.Resolve(ExportFormat.Step, DocumentLengthUnit.Unknown);

        Assert.True(plan.IsValid, plan.Error);
        Assert.Equal(DocumentLengthUnit.Unknown, plan.EffectiveUnit);
        Assert.Contains("unknown", plan.Warning, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void UnknownTargetUnitIsRejected()
    {
        var plan = ExportUnitPolicy.Resolve(ExportFormat.Stl, DocumentLengthUnit.Millimeter, DocumentLengthUnit.Unknown);

        Assert.False(plan.IsValid);
        Assert.Contains("unknown", plan.Error, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void UnsupportedStlUnitIsRejected()
    {
        var plan = ExportUnitPolicy.Resolve(ExportFormat.Stl, DocumentLengthUnit.Millimeter, DocumentLengthUnit.Yard);

        Assert.False(plan.IsValid);
        Assert.Contains("does not support", plan.Error, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void UnknownConversionThrowsInsteadOfActingLikeCentimeters()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            DocumentUnits.ConversionFactor(DocumentLengthUnit.Unknown, DocumentLengthUnit.Millimeter));
    }

    [Theory]
    [InlineData("Document units", null)]
    [InlineData("Millimeter", DocumentLengthUnit.Millimeter)]
    [InlineData("Centimeter", DocumentLengthUnit.Centimeter)]
    [InlineData("Meter", DocumentLengthUnit.Meter)]
    [InlineData("Inch", DocumentLengthUnit.Inch)]
    [InlineData("Foot", DocumentLengthUnit.Foot)]
    public void TargetUnitTextParsesExplicitly(string text, DocumentLengthUnit? expected)
    {
        Assert.Equal(expected, ExportUnitPolicy.ParseTargetUnit(text));
    }
}

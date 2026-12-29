using System;
using InventorExport.Core.Diagnostics;
using InventorExport.Core.Telemetry;
using InventorExport.UI;
using Xunit;

namespace InventorExport.UI.Tests;

public sealed class TelemetryCrashCategoryMapperTests
{
    [Theory]
    [InlineData(CrashReportOperation.ExportDxf, TelemetryErrorCategory.Export)]
    [InlineData(CrashReportOperation.ExportStep, TelemetryErrorCategory.Export)]
    [InlineData(CrashReportOperation.ExportPdf, TelemetryErrorCategory.Export)]
    [InlineData(CrashReportOperation.ExportStl, TelemetryErrorCategory.Export)]
    [InlineData(CrashReportOperation.VerifyExports, TelemetryErrorCategory.Verification)]
    [InlineData(CrashReportOperation.CollectCandidates, TelemetryErrorCategory.Other)]
    [InlineData(CrashReportOperation.Unknown, TelemetryErrorCategory.Other)]
    [InlineData((CrashReportOperation)999, TelemetryErrorCategory.Other)]
    public void UsesOnlyCoarseOperationCategories(CrashReportOperation operation, TelemetryErrorCategory expected)
    {
        var category = TelemetryCrashCategoryMapper.Create(new InvalidOperationException("failure"), operation);

        Assert.Equal(expected, category);
    }

    [Fact]
    public void CancellationTakesPrecedenceOverOperationCategory()
    {
        var category = TelemetryCrashCategoryMapper.Create(
            new OperationCanceledException("cancelled"),
            CrashReportOperation.ExportDxf);

        Assert.Equal(TelemetryErrorCategory.Cancelled, category);
    }

    [Fact]
    public void NullExceptionMapsToOtherForUnknownOperation()
    {
        var category = TelemetryCrashCategoryMapper.Create(null, CrashReportOperation.Unknown);

        Assert.Equal(TelemetryErrorCategory.Other, category);
    }
}

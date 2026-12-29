using System;
using InventorExport.Core.Diagnostics;
using InventorExport.Core.Telemetry;

namespace InventorExport.UI;

/// <summary>
/// Maps an exception-boundary event to the closed telemetry category set. Only exception type
/// and the already-coarse active operation are used; exception text and stack traces are never read.
/// </summary>
internal static class TelemetryCrashCategoryMapper
{
    public static TelemetryErrorCategory Create(Exception? exception, CrashReportOperation operation)
    {
        if (exception is OperationCanceledException)
            return TelemetryErrorCategory.Cancelled;

        return operation switch
        {
            CrashReportOperation.ExportDxf => TelemetryErrorCategory.Export,
            CrashReportOperation.ExportStep => TelemetryErrorCategory.Export,
            CrashReportOperation.ExportPdf => TelemetryErrorCategory.Export,
            CrashReportOperation.ExportStl => TelemetryErrorCategory.Export,
            CrashReportOperation.VerifyExports => TelemetryErrorCategory.Verification,
            _ => TelemetryErrorCategory.Other
        };
    }
}

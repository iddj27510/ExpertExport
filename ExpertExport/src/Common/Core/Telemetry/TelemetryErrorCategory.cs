namespace InventorExport.Core.Telemetry;

/// <summary>Closed set of broad error categories; raw exception text is never accepted.</summary>
public enum TelemetryErrorCategory
{
    None = 0,
    Export = 1,
    Verification = 2,
    Cancelled = 3,
    Other = 4
}

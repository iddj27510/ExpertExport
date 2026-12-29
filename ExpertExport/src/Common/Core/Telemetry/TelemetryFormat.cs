namespace InventorExport.Core.Telemetry;

/// <summary>Closed set of export formats allowed in telemetry payloads.</summary>
public enum TelemetryFormat
{
    Unknown = 0,
    Dxf = 1,
    Step = 2,
    Pdf = 3,
    Stl = 4
}

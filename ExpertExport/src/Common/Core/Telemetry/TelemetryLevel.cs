namespace InventorExport.Core.Telemetry;

/// <summary>
/// User-selectable telemetry level. Essential anonymous telemetry contains aggregate export, crash,
/// feature-use and option-use counters only; detailed opt-in telemetry adds aggregate error categories.
/// Disabled stops all collection.
/// </summary>
public enum TelemetryLevel
{
    Disabled = 0,
    EssentialAnonymous = 1,
    DetailedOptIn = 2
}

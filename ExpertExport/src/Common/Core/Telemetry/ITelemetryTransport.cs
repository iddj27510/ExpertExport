using System.Threading;
using System.Threading.Tasks;

namespace InventorExport.Core.Telemetry;

/// <summary>Delivery result for an anonymous aggregate batch.</summary>
public enum TelemetryTransportResult
{
    NotConfigured = 0,
    Delivered = 1,
    Failed = 2
}

/// <summary>
/// Transport boundary for anonymous aggregate telemetry. No network implementation is enabled
/// until a lawful, free and privacy-reviewed receiver has been approved.
/// </summary>
public interface ITelemetryTransport
{
    Task<TelemetryTransportResult> SendAsync(TelemetryBatch batch, CancellationToken cancellationToken);
}

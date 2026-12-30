using System.Threading;
using System.Threading.Tasks;

namespace InventorExport.Core.Telemetry;

/// <summary>Delivery result for an anonymous aggregate batch.</summary>
public enum TelemetryTransportResult
{
    NotConfigured = 0,
    Delivered = 1,
    Failed = 2,
    Offline = 3,
    RetryLater = 4,
    Rejected = 5
}

/// <summary>
/// Transport boundary for anonymous aggregate telemetry. The HTTPS implementation exists, but
/// production network delivery remains disabled until a lawful, free and privacy-reviewed receiver
/// has been approved and configured.
/// </summary>
public interface ITelemetryTransport
{
    Task<TelemetryTransportResult> SendAsync(TelemetryBatch batch, CancellationToken cancellationToken);
}

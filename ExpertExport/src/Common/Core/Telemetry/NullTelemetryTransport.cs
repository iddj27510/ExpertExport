using System.Threading;
using System.Threading.Tasks;

namespace InventorExport.Core.Telemetry;

/// <summary>Default transport: deliberately performs no network or disk operation.</summary>
public sealed class NullTelemetryTransport : ITelemetryTransport
{
    public Task<TelemetryTransportResult> SendAsync(TelemetryBatch batch, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(TelemetryTransportResult.NotConfigured);
    }
}

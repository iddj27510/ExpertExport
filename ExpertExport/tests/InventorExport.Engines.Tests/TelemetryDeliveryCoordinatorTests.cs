using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using InventorExport.Core.Telemetry;
using Xunit;

namespace InventorExport.Engines.Tests;

public sealed class TelemetryDeliveryCoordinatorTests
{
    [Fact]
    public async Task AutomaticFlushWaitsForStartupDelayAndMinimumBatch()
    {
        var now = new DateTimeOffset(2026, 12, 30, 8, 0, 0, TimeSpan.Zero);
        var transport = new SequenceTransport(TelemetryTransportResult.Delivered);
        var service = CreateService(transport);
        using var coordinator = new TelemetryDeliveryCoordinator(service, () => now);

        var early = await coordinator.FlushAsync();

        Assert.Equal(TelemetryTransportResult.NotConfigured, early);
        Assert.Equal(0, transport.Calls);

        RecordMinimumBatch(service);
        now = now.AddSeconds(31);
        var result = await coordinator.FlushAsync();

        Assert.Equal(TelemetryTransportResult.Delivered, result);
        Assert.Equal(1, transport.Calls);
        Assert.Equal(0, service.EventCount);
        Assert.Equal(now.Add(TelemetryDeliveryCoordinator.AutomaticFlushInterval), coordinator.NextAttemptUtc);
    }

    [Fact]
    public async Task AutomaticFlushSendsStartupOnlyBatchAfterDelayWithoutMinimum()
    {
        var now = new DateTimeOffset(2026, 12, 30, 8, 0, 0, TimeSpan.Zero);
        var transport = new SequenceTransport(TelemetryTransportResult.Delivered);
        var service = CreateService(transport);
        service.RecordStartup();
        using var coordinator = new TelemetryDeliveryCoordinator(service, () => now);

        var early = await coordinator.FlushAsync();
        Assert.Equal(TelemetryTransportResult.NotConfigured, early);
        Assert.Equal(0, transport.Calls);

        now = now.AddSeconds(31);
        var result = await coordinator.FlushAsync();

        Assert.Equal(TelemetryTransportResult.Delivered, result);
        Assert.Equal(1, transport.Calls);
        Assert.Equal(0, service.EventCount);
        Assert.Equal(0, service.Snapshot().StartCount);
    }

    [Fact]
    public async Task OfflineResultRetainsAggregatesAndUsesBackoff()
    {
        var now = new DateTimeOffset(2026, 12, 30, 8, 0, 0, TimeSpan.Zero);
        var transport = new SequenceTransport(
            TelemetryTransportResult.Offline,
            TelemetryTransportResult.Delivered);
        var service = CreateService(transport);
        RecordMinimumBatch(service);
        using var coordinator = new TelemetryDeliveryCoordinator(service, () => now);
        now = now.AddSeconds(31);

        var first = await coordinator.FlushAsync();

        Assert.Equal(TelemetryTransportResult.Offline, first);
        Assert.Equal(TelemetryService.MinimumTransportEventCount, service.EventCount);
        Assert.Equal(now.Add(TimeSpan.FromMinutes(1)), coordinator.NextAttemptUtc);

        now = now.AddSeconds(59);
        var blocked = await coordinator.FlushAsync();
        Assert.Equal(TelemetryTransportResult.Offline, blocked);
        Assert.Equal(1, transport.Calls);

        now = now.AddSeconds(2);
        var second = await coordinator.FlushAsync();
        Assert.Equal(TelemetryTransportResult.Delivered, second);
        Assert.Equal(2, transport.Calls);
        Assert.Equal(0, service.EventCount);
    }

    [Fact]
    public async Task ManualFlushBypassesBackoff()
    {
        var now = new DateTimeOffset(2026, 12, 30, 8, 0, 0, TimeSpan.Zero);
        var transport = new SequenceTransport(
            TelemetryTransportResult.Offline,
            TelemetryTransportResult.Delivered);
        var service = CreateService(transport);
        RecordMinimumBatch(service);
        using var coordinator = new TelemetryDeliveryCoordinator(service, () => now);
        now = now.AddSeconds(31);

        await coordinator.FlushAsync();
        var manual = await coordinator.FlushAsync(manual: true);

        Assert.Equal(TelemetryTransportResult.Delivered, manual);
        Assert.Equal(2, transport.Calls);
    }

    [Fact]
    public async Task RejectedResultConsumesBatchAndDoesNotRetry()
    {
        var now = new DateTimeOffset(2026, 12, 30, 8, 0, 0, TimeSpan.Zero);
        var transport = new SequenceTransport(TelemetryTransportResult.Rejected);
        var service = CreateService(transport);
        RecordMinimumBatch(service);
        using var coordinator = new TelemetryDeliveryCoordinator(service, () => now);
        now = now.AddSeconds(31);

        var result = await coordinator.FlushAsync();

        Assert.Equal(TelemetryTransportResult.Rejected, result);
        Assert.Equal(0, service.EventCount);
        Assert.Equal(now.Add(TelemetryDeliveryCoordinator.AutomaticFlushInterval), coordinator.NextAttemptUtc);
    }

    [Fact]
    public async Task ConcurrentFlushSendsOnlyOnce()
    {
        var now = new DateTimeOffset(2026, 12, 30, 8, 0, 0, TimeSpan.Zero);
        var entered = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        var release = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        var transport = new CallbackTransport(async () =>
        {
            entered.TrySetResult(true);
            await release.Task;
            return TelemetryTransportResult.Delivered;
        });
        var service = CreateService(transport);
        RecordMinimumBatch(service);
        using var coordinator = new TelemetryDeliveryCoordinator(service, () => now);

        var first = coordinator.FlushAsync(manual: true);
        await entered.Task;
        var second = await coordinator.FlushAsync(manual: true);
        release.SetResult(true);
        var firstResult = await first;

        Assert.Equal(TelemetryTransportResult.Delivered, firstResult);
        Assert.Equal(TelemetryTransportResult.NotConfigured, second);
        Assert.Equal(1, transport.Calls);
    }

    [Fact]
    public async Task BackoffCapsAtMaximumRetryDelay()
    {
        var now = new DateTimeOffset(2026, 12, 30, 8, 0, 0, TimeSpan.Zero);
        var transport = new SequenceTransport(Enumerable.Repeat(TelemetryTransportResult.Offline, 20).ToArray());
        var service = CreateService(transport);
        RecordMinimumBatch(service);
        using var coordinator = new TelemetryDeliveryCoordinator(service, () => now);
        now = now.AddSeconds(31);

        for (var attempt = 0; attempt < 17; attempt++)
        {
            now = coordinator.NextAttemptUtc!.Value;
            await coordinator.FlushAsync();
        }

        Assert.Equal(now.Add(TimeSpan.FromHours(24)), coordinator.NextAttemptUtc);
        Assert.Equal(TelemetryService.MinimumTransportEventCount, service.EventCount);
    }

    [Fact]
    public async Task DisposePreventsFurtherFlush()
    {
        var transport = new SequenceTransport(TelemetryTransportResult.Delivered);
        var service = CreateService(transport);
        RecordMinimumBatch(service);
        var coordinator = new TelemetryDeliveryCoordinator(service);
        coordinator.Dispose();

        var result = await coordinator.FlushAsync(manual: true);

        Assert.Equal(TelemetryTransportResult.NotConfigured, result);
        Assert.Equal(0, transport.Calls);
    }

    [Fact]
    public async Task CallerCancellationIsPropagated()
    {
        var transport = new SequenceTransport(TelemetryTransportResult.Delivered);
        var service = CreateService(transport);
        RecordMinimumBatch(service);
        using var coordinator = new TelemetryDeliveryCoordinator(service);
        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            coordinator.FlushAsync(manual: true, cancellation.Token));
        Assert.Equal(0, transport.Calls);
    }

    private static TelemetryService CreateService(ITelemetryTransport transport)
        => new(
            new TelemetryEnvironment("0.8.16", "2027", "Windows 10-11"),
            TelemetryLevel.EssentialAnonymous,
            transport);

    private static void RecordMinimumBatch(TelemetryService service)
    {
        for (var index = 0; index < TelemetryService.MinimumTransportEventCount; index++)
            service.RecordExport(TelemetryFormat.Dxf, true, 1, TimeSpan.FromSeconds(1));
    }

    private sealed class CallbackTransport : ITelemetryTransport
    {
        private readonly Func<Task<TelemetryTransportResult>> _send;

        public CallbackTransport(Func<Task<TelemetryTransportResult>> send)
        {
            _send = send;
        }

        public int Calls { get; private set; }

        public Task<TelemetryTransportResult> SendAsync(TelemetryBatch batch, CancellationToken cancellationToken)
        {
            Calls++;
            cancellationToken.ThrowIfCancellationRequested();
            return _send();
        }
    }

    private sealed class SequenceTransport : ITelemetryTransport
    {
        private readonly Queue<TelemetryTransportResult> _results;

        public SequenceTransport(params TelemetryTransportResult[] results)
        {
            _results = new Queue<TelemetryTransportResult>(results);
        }

        public int Calls { get; private set; }

        public Task<TelemetryTransportResult> SendAsync(TelemetryBatch batch, CancellationToken cancellationToken)
        {
            Calls++;
            cancellationToken.ThrowIfCancellationRequested();
            return Task.FromResult(_results.Count > 0 ? _results.Dequeue() : TelemetryTransportResult.Delivered);
        }
    }
}

using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
using InventorExport.Core.Telemetry;
using Xunit;

namespace InventorExport.Engines.Tests;

public sealed class HttpTelemetryTransportTests
{
    [Fact]
    public async Task PostsAnonymousJsonOverHttpsAndReturnsDelivered()
    {
        string? body = null;
        Uri? requestUri = null;
        HttpMethod? method = null;
        string? contentType = null;
        bool? noStore = null;
        bool hasCookie = true;
        var handler = new StubHandler(async (request, _) =>
        {
            requestUri = request.RequestUri;
            method = request.Method;
            body = await request.Content!.ReadAsStringAsync();
            contentType = request.Content.Headers.ContentType?.MediaType;
            noStore = request.Headers.CacheControl?.NoStore;
            hasCookie = request.Headers.Contains("Cookie");
            return new HttpResponseMessage(HttpStatusCode.NoContent);
        });
        using var transport = new HttpTelemetryTransport(new Uri("https://telemetry.test/v1/batches"), handler);

        var result = await transport.SendAsync(CreateBatch(), CancellationToken.None);

        Assert.Equal(TelemetryTransportResult.Delivered, result);
        Assert.Equal(new Uri("https://telemetry.test/v1/batches"), requestUri);
        Assert.Equal(HttpMethod.Post, method);
        Assert.Equal("application/json", contentType);
        Assert.True(noStore);
        Assert.False(hasCookie);
        Assert.NotNull(body);
        Assert.Contains("\"schemaVersion\"", body, StringComparison.Ordinal);
        Assert.False(TelemetryPrivacyFilter.ContainsForbiddenPropertyNames(body));
    }

    [Fact]
    public async Task PostsIdempotencyKeyHeaderWithoutAddingItToJson()
    {
        string? idempotencyHeader = null;
        string? body = null;
        var handler = new StubHandler(async (request, _) =>
        {
            idempotencyHeader = request.Headers.TryGetValues("Idempotency-Key", out var values)
                ? string.Join(",", values)
                : null;
            body = await request.Content!.ReadAsStringAsync();
            return new HttpResponseMessage(HttpStatusCode.NoContent);
        });
        using var transport = new HttpTelemetryTransport(new Uri("https://telemetry.test/v1/batches"), handler);
        var key = Guid.NewGuid();

        var result = await transport.SendAsync(CreateBatch(key), CancellationToken.None);

        Assert.Equal(TelemetryTransportResult.Delivered, result);
        Assert.Equal(key.ToString("D"), idempotencyHeader);
        Assert.NotNull(body);
        Assert.DoesNotContain("idempotencyKey", body, StringComparison.OrdinalIgnoreCase);
    }

    [Theory]
    [InlineData(HttpStatusCode.RequestTimeout)]
    [InlineData(HttpStatusCode.TooManyRequests)]
    [InlineData(HttpStatusCode.InternalServerError)]
    [InlineData(HttpStatusCode.ServiceUnavailable)]
    public async Task TransientHttpStatusReturnsRetryLater(HttpStatusCode status)
    {
        var handler = new StubHandler((_, _) => Task.FromResult(new HttpResponseMessage(status)));
        using var transport = new HttpTelemetryTransport(new Uri("https://telemetry.test/v1/batches"), handler);

        var result = await transport.SendAsync(CreateBatch(), CancellationToken.None);

        Assert.Equal(TelemetryTransportResult.RetryLater, result);
    }

    [Theory]
    [InlineData(HttpStatusCode.BadRequest)]
    [InlineData(HttpStatusCode.UnprocessableEntity)]
    [InlineData(HttpStatusCode.NotFound)]
    public async Task PermanentHttpStatusReturnsRejected(HttpStatusCode status)
    {
        var handler = new StubHandler((_, _) => Task.FromResult(new HttpResponseMessage(status)));
        using var transport = new HttpTelemetryTransport(new Uri("https://telemetry.test/v1/batches"), handler);

        var result = await transport.SendAsync(CreateBatch(), CancellationToken.None);

        Assert.Equal(TelemetryTransportResult.Rejected, result);
    }

    [Fact]
    public async Task ConnectionFailureReturnsOffline()
    {
        var handler = new StubHandler((_, _) => throw new HttpRequestException(
            "connect failed",
            new SocketException((int)SocketError.ConnectionRefused)));
        using var transport = new HttpTelemetryTransport(new Uri("https://telemetry.test/v1/batches"), handler);

        var result = await transport.SendAsync(CreateBatch(), CancellationToken.None);

        Assert.Equal(TelemetryTransportResult.Offline, result);
    }

    [Fact]
    public async Task TimeoutReturnsRetryLater()
    {
        var handler = new StubHandler((_, _) => throw new TaskCanceledException("timeout"));
        using var transport = new HttpTelemetryTransport(new Uri("https://telemetry.test/v1/batches"), handler);

        var result = await transport.SendAsync(CreateBatch(), CancellationToken.None);

        Assert.Equal(TelemetryTransportResult.RetryLater, result);
    }

    [Fact]
    public async Task CallerCancellationIsPropagated()
    {
        var handler = new StubHandler((_, _) => throw new OperationCanceledException());
        using var transport = new HttpTelemetryTransport(new Uri("https://telemetry.test/v1/batches"), handler);
        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            transport.SendAsync(CreateBatch(), cancellation.Token));
    }

    [Theory]
    [InlineData("http://telemetry.test/v1/batches")]
    [InlineData("https://telemetry.test/v1/batches?token=secret")]
    [InlineData("https://user:secret@telemetry.test/v1/batches")]
    [InlineData("https://telemetry.test/v1/batches#fragment")]
    public void InvalidEndpointIsRejected(string endpoint)
    {
        Assert.Throws<ArgumentException>(() =>
            new HttpTelemetryTransport(new Uri(endpoint), new StubHandler((_, _) => Task.FromResult(new HttpResponseMessage(HttpStatusCode.NoContent)))));
    }

    private static TelemetryBatch CreateBatch(Guid? idempotencyKey = null)
    {
        var count = TelemetryService.MinimumTransportEventCount;
        return new TelemetryBatch(
            TelemetryLevel.EssentialAnonymous,
            new TelemetryEnvironment("0.8.16", "2027", "Windows 10-11"),
            exportCount: count,
            successCount: count,
            failureCount: 0,
            cancelledCount: 0,
            crashCount: 0,
            startCount: 0,
            documentCountTotal: count,
            durationTotalMilliseconds: count * 1000,
            formatCounts: new Dictionary<TelemetryFormat, long> { [TelemetryFormat.Dxf] = count },
            documentCountBucketCounts: new Dictionary<string, long> { ["1"] = count },
            durationBucketCounts: new Dictionary<string, long> { ["<1s"] = count },
            errorCategoryCounts: new Dictionary<TelemetryErrorCategory, long>(),
            featureCounts: null,
            optionCounts: null,
            idempotencyKey: idempotencyKey);
    }

    private sealed class StubHandler : HttpMessageHandler
    {
        private readonly Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> _send;

        public StubHandler(Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> send)
        {
            _send = send;
        }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            => _send(request, cancellationToken);
    }
}

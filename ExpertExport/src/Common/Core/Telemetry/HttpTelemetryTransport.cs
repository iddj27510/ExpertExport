using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace InventorExport.Core.Telemetry;

/// <summary>
/// HTTPS-only transport for anonymous aggregate batches. It performs no disk writes, accepts no
/// credentials or cookies, disables redirects and never reads or logs response bodies.
/// </summary>
public sealed class HttpTelemetryTransport : ITelemetryTransport, IDisposable
{
    private static readonly TimeSpan DefaultTimeout = TimeSpan.FromSeconds(10);
    private readonly Uri _endpoint;
    private readonly HttpClient _client;
    private readonly bool _ownsClient;

    public HttpTelemetryTransport(Uri endpoint, HttpMessageHandler? handler = null, TimeSpan? timeout = null)
    {
        _endpoint = ValidateEndpoint(endpoint);
        if (timeout is { } value && (value <= TimeSpan.Zero || value > TimeSpan.FromMinutes(1)))
            throw new ArgumentOutOfRangeException(nameof(timeout));

        if (handler is null)
        {
            _client = new HttpClient(new HttpClientHandler
            {
                AllowAutoRedirect = false,
                UseCookies = false
            });
            _ownsClient = true;
        }
        else
        {
            _client = new HttpClient(handler, disposeHandler: false);
            _ownsClient = false;
        }
        _client.Timeout = timeout ?? DefaultTimeout;
    }

    public Uri Endpoint => _endpoint;

    public async Task<TelemetryTransportResult> SendAsync(TelemetryBatch batch, CancellationToken cancellationToken)
    {
        if (batch is null)
            throw new ArgumentNullException(nameof(batch));
        if (batch.Level == TelemetryLevel.Disabled)
            return TelemetryTransportResult.NotConfigured;

        var json = TelemetryPrivacyFilter.Serialize(batch);
        using var request = new HttpRequestMessage(HttpMethod.Post, _endpoint)
        {
            Content = new StringContent(json, Encoding.UTF8, "application/json")
        };
        request.Headers.CacheControl = new CacheControlHeaderValue { NoStore = true };
        request.Headers.Pragma.ParseAdd("no-cache");
        if (batch.IdempotencyKey is Guid key)
            request.Headers.Add("Idempotency-Key", key.ToString("D"));

        try
        {
            using var response = await _client.SendAsync(
                request,
                HttpCompletionOption.ResponseHeadersRead,
                cancellationToken).ConfigureAwait(false);
            var status = (int)response.StatusCode;
            if (status is >= 200 and <= 299)
                return TelemetryTransportResult.Delivered;
            if (status is 408 or 429 || status >= 500)
                return TelemetryTransportResult.RetryLater;
            return TelemetryTransportResult.Rejected;
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (OperationCanceledException)
        {
            return TelemetryTransportResult.RetryLater;
        }
        catch (HttpRequestException exception)
        {
            return IsOffline(exception)
                ? TelemetryTransportResult.Offline
                : TelemetryTransportResult.Failed;
        }
        catch (Exception exception) when (exception is IOException or InvalidOperationException)
        {
            return TelemetryTransportResult.Failed;
        }
    }

    public void Dispose()
    {
        if (_ownsClient)
            _client.Dispose();
    }

    private static Uri ValidateEndpoint(Uri endpoint)
    {
        if (endpoint is null)
            throw new ArgumentNullException(nameof(endpoint));
        if (!endpoint.IsAbsoluteUri || endpoint.Scheme != Uri.UriSchemeHttps)
            throw new ArgumentException("Telemetry endpoint must be an absolute HTTPS URI.", nameof(endpoint));
        if (!string.IsNullOrEmpty(endpoint.UserInfo) || !string.IsNullOrEmpty(endpoint.Query) || !string.IsNullOrEmpty(endpoint.Fragment))
            throw new ArgumentException("Telemetry endpoint must not contain credentials, query strings or fragments.", nameof(endpoint));
        return endpoint;
    }

    private static bool IsOffline(HttpRequestException exception)
    {
        for (var current = exception; current is not null; current = current.InnerException as HttpRequestException)
        {
            if (current.InnerException is WebException webException)
            {
                if (webException.Status is WebExceptionStatus.NameResolutionFailure or
                    WebExceptionStatus.ConnectFailure or
                    WebExceptionStatus.ProxyNameResolutionFailure)
                    return true;
            }
            if (current.InnerException is SocketException)
                return true;
        }
        return false;
    }
}

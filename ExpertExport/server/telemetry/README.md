# Anonymous telemetry delivery design

Status: implemented and locally tested, production network delivery disabled pending legal approval and receiver deployment.

## Destination

Production receiver: `https://telemetry.expert-export.com/v1/batches`.

The receiver is a Cloudflare Worker backed by Cloudflare D1 on the free plan. It stores only daily aggregate counters. It does not store raw batches, IP addresses, cookies, user agents, headers, paths, identifiers, exception text or client timestamps.

If the custom domain is not available, the temporary endpoint may use the assigned `*.workers.dev` hostname. The client must still use HTTPS and the endpoint must be configured explicitly before network delivery is enabled.

No paid service, account in the add-in, API key, licence server or cloud dependency is required for export functionality.

## When the client sends

- Minimum aggregate size: 10 events.
- Automatic attempt: no more than once every 6 hours after the startup delay.
- Startup delay: 30 seconds when a transport is configured.
- Manual attempt: Settings, Privacy & telemetry, Send anonymous summary now.
- Graceful shutdown: one final attempt with a 2 second cancellation budget.
- No send is attempted while the batch is below 10 events.

## Offline and online behavior

- Online and accepted: the delivered snapshot is removed from memory and from the local aggregate state.
- New events arriving during a send are retained and are not cleared or duplicated.
- Offline, timeout, HTTP 408, HTTP 429 or HTTP 5xx: aggregates remain in memory and in the local aggregate state, then retry uses exponential backoff from 1 minute to 24 hours.
- When local persistence is enabled and any network interface is available, the add-in polls once per minute and bypasses backoff so recovery does not wait for the longest retry window.
- Permanent HTTP 4xx rejection: the batch is discarded to avoid an endless retry loop.
- Transport not configured: no network operation occurs and no telemetry state is persisted by the default UI composition.
- Local state is atomic, contains only the fixed aggregate schema, survives app restart and is cleared after delivery, rejection or when telemetry is disabled.
- Telemetry failure never changes export success or interrupts the UI.

## Wire protocol

- `POST` over HTTPS only.
- `Content-Type: application/json`.
- Maximum body size: 16 KiB.
- No cookies, authorization header, query string, fragment, redirect or credentials in the endpoint URI.
- Fixed schema version 1.
- Closed enums and coarse buckets only.
- Receiver rejects unknown properties at every object level.
- Receiver requires at least 10 events and consistent counters.

## Receiver storage and retention

D1 tables:

- `telemetry_totals`
- `telemetry_formats`
- `telemetry_document_buckets`
- `telemetry_duration_buckets`
- `telemetry_error_categories`

Dimensions are limited to server UTC day, coarse application version, Inventor year and Windows family. A daily Cron Trigger deletes aggregate rows older than 90 days.

## Cost guardrails

- Cloudflare Worker free plan.
- Cloudflare D1 free tier only.
- No R2, paid analytics, log shipping or third-party webhook.
- Cloudflare account and D1 database creation are developer operations, not user operations.
- Deployment remains blocked until the user approves the receiver account, domain and legal position.

## Local verification

```powershell
node --test server/telemetry/worker.test.js
```

The .NET tests cover HTTPS request shape, payload privacy, status mapping, offline retry, backoff, manual flush, rejection, concurrent event subtraction and durable restart behavior.

## Release gate

`TELEMETRY_NETWORK_DELIVERY=DISABLED` until all of the following are recorded:

1. Legal approval of the final Level 1 model and receiver terms.
2. Cloudflare account, D1 database and custom domain approved by the user.
3. Receiver deployment and schema migration completed.
4. Production endpoint smoke test passed without storing request metadata.
5. Windows/Inventor offline/online runtime evidence passed.

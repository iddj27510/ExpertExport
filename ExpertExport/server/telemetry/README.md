# Anonymous telemetry delivery design

Status: schema version 4 implemented in the dirty source worktree, tested on Windows, runtime-verified in Inventor 2027 and deployed to the temporary Cloudflare Workers/D1 receiver on 2026-12-31. Schema-v4 HTTP 204, duplicate idempotency and D1 option-value writes are verified. Production client network delivery remains disabled.

Canonical handover record: `documents/Telemetry-SchemaV4-Current-20261231.md`.

## Destination

Temporary verified receiver: `https://expert-export-telemetry.iddj27510.workers.dev/v1/batches`.

Planned production receiver: `https://telemetry.expert-export.com/v1/batches`.

The receiver is a Cloudflare Worker backed by Cloudflare D1 on the free plan. It stores only daily aggregate counters. It does not store raw batches, IP addresses, cookies, user agents, headers, paths, identifiers, exception text or client timestamps.

The custom domain is not configured. The temporary endpoint is not connected to the production client.

No paid service, account in the add-in, API key, licence server or cloud dependency is required for export functionality.

## When the client sends

- Minimum aggregate size: 10 events, including aggregate feature, option and option-value counters.
- Automatic attempt: no more than once every 6 hours after the startup delay.
- Startup delay: 30 seconds when a transport is configured.
- Manual attempt: Settings, Privacy & Telemetry, Send anonymous summary now.
- Graceful shutdown: one final attempt with a 2 second cancellation budget.
- No mixed batch is attempted while it is below 10 events.
- A startup-only schema-v3 or schema-v4 batch may be sent below 10 after the startup delay.

## Offline and online behavior

- Online and accepted: the delivered snapshot is removed from memory and from the local aggregate state.
- New events arriving during a send are retained and are not cleared or duplicated.
- Offline, timeout, HTTP 408, HTTP 429 or HTTP 5xx: aggregates remain in memory and in the local aggregate state, then retry uses exponential backoff from 1 minute to 24 hours.
- When local persistence is enabled and any network interface is available, the add-in polls once per minute and bypasses backoff so recovery does not wait for the longest retry window.
- Permanent HTTP 4xx rejection: the batch is discarded to avoid an endless retry loop.
- Transport not configured: no network operation occurs. The Inventor composition still creates the local state store so offline aggregates and restart recovery work without network delivery.
- Local state is atomic, contains only the fixed aggregate schema, survives app restart and is cleared after delivery, rejection or when telemetry is disabled.
- Telemetry failure never changes export success or interrupts the UI.

## Wire protocol

- `POST` over HTTPS only.
- `Content-Type: application/json`.
- Maximum body size: 16 KiB.
- No cookies, authorization header, query string, fragment, redirect or credentials in the endpoint URI.
- Current client schema version: 4.
- Legacy schema versions 1, 2 and 3 remain accepted.
- Closed enums and coarse buckets only.
- Schema version 2 adds `usage.featureCounts` and `usage.optionCounts`.
- Schema version 3 adds `starts.count`.
- Schema version 4 adds `usage.optionValueCounts`.
- Option-value keys use `Option=Value` and must match the closed client/Worker allowlist.
- Values are aggregate counts only. Free-form values, raw click sequences and per-user option combinations are not accepted.
- Receiver rejects unknown properties at every object level.
- Receiver requires consistent counters and the normal 10-event minimum, except for startup-only batches.

## Receiver storage and retention

D1 tables:

- `telemetry_totals`
- `telemetry_formats`
- `telemetry_document_buckets`
- `telemetry_duration_buckets`
- `telemetry_error_categories`
- `telemetry_features`
- `telemetry_options`
- `telemetry_option_values`
- `telemetry_starts`
- `telemetry_idempotency`

`telemetry_option_values` is keyed by server UTC day, coarse application version, Inventor year, Windows family, option name and allowlisted option value.

Dimensions are limited to server UTC day, coarse application version, Inventor year and Windows family. A daily Cron Trigger deletes aggregate and idempotency rows older than 90 days.

The optional `Idempotency-Key` header is validated by the Worker. Only its SHA-256 hash is stored. A duplicate key returns HTTP 204 without incrementing counters.

## Cost guardrails

- Cloudflare Worker free plan.
- Cloudflare D1 free tier only.
- No R2, paid analytics, log shipping or third-party webhook.
- Cloudflare account and D1 database creation are developer operations, not user operations.
- Cloudflare account, Worker and D1 database are deployed; custom domain approval and activation remain pending.
- `PAID_SERVICES=NONE`.

## Local verification

```powershell
node --test server/telemetry/worker.test.js
```

The .NET tests cover HTTPS request shape, payload privacy, status mapping, offline retry, backoff, manual flush, rejection, concurrent event subtraction, durable restart behavior and allowlisted option-value counts.

## Verified schema-v4 receiver evidence

Evidence timestamp: `2026-12-31T03:55:18Z`.

- D1 migration: PASS.
- `telemetry_option_values` table: PASS.
- Temporary Worker deployment: PASS.
- First schema-v4 write: HTTP 204.
- Duplicate write with the same idempotency key: HTTP 204.
- D1 synthetic totals: `event_count = 10`, `option_value_count = 2`, `start_count = 1`.
- Idempotency: PASS.
- Synthetic data cleanup: PASS.
- Custom domain: NOT_CONFIGURED.
- Production client network delivery: DISABLED.

Do not use the existing `server/telemetry/worker.mjs` for deployment. It is stale. The verified deployment used a temporary copy of `worker.js` as `worker.mjs`.

Do not put Cloudflare API tokens in source, scripts, documentation or chat. D1 commands must use a temporary Wrangler config with the real database ID because the checked-in `wrangler.toml` contains a placeholder.

## Release gate

`TELEMETRY_NETWORK_DELIVERY=DISABLED` until all of the following are recorded:

1. Legal approval of the final Level 1 model and receiver terms.
2. Final privacy notice approved, published and linked from the product and Marketplace listing.
3. Relevant-market legal basis documented.
4. Production endpoint/custom domain decision recorded.
5. Inventor 2022-2026 and Vault Client Basic runtime evidence completed or explicitly waived.
6. Explicit Publisher release approval.

The temporary schema-v4 receiver PASS does not enable production client delivery and does not close the legal, custom-domain or release gates.

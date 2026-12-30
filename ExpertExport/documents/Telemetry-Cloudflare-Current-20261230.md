# Expert Export Telemetry and Cloudflare — Current Engineering Record

**Last updated:** 2026-12-30
**Status:** IMPLEMENTED_AND_VERIFIED_LOCALLY_AND_ON_TEMPORARY_RECEIVER
**Production client network delivery:** DISABLED
**Legal approval for no-consent aggregate model:** PENDING
**Release state:** NOT_PUBLISHED

This is the canonical handover record for Expert Export telemetry and its Cloudflare Worker/D1 receiver. It supersedes the historical telemetry architecture stubs for current engineering state.

## 1. Product and privacy decision

Expert Export uses optional, aggregate-only telemetry. It does not use a raw clickstream.

The accepted model is:

- telemetry is OFF by default;
- the user can select Essential anonymous or Detailed opt-in;
- OFF stops collection and clears local aggregates;
- no “Accept” dialog is currently implemented;
- production activation without an Accept dialog remains blocked until the legal/self-assessment decision is recorded;
- only closed-allowlist aggregate counters are collected;
- no user, machine, installation, device, licence or session identifiers;
- no IP address in the application payload;
- no paths, file names, document names, project names or document content;
- no exception text or stack traces in telemetry;
- no precise per-event timestamps;
- no raw click sequence or action order;
- no selected option values;
- no per-user or per-session option combinations;
- minimum transport batch is 10 aggregate events;
- local aggregation happens before transmission;
- Cloudflare D1 retention is 90 days.

“Anonymous” is an engineering design goal, not a legal guarantee. Pseudonymised or linkable data remains personal data. Professional legal review is still recommended before production activation.

## 2. Current source and commits

Windows operational branch:

`feat/telemetry-delivery-20261230_084900`

Windows commits applied during this work:

- `c51cba6db085112960826dea43b201db54eb76c1` — `feat: add aggregate feature and option usage telemetry`
- `d0223dfb1b3efe56e0fd9e1846e1c643fd847572` — `docs: record aggregate usage telemetry and legal gates`

Linux reference commits used to prepare the patches:

- `c3b50f2` — code implementation
- `5c42952` — documentation

No push, tag, release, installer, signing or publication was performed.

The Windows worktree also contained 21 pre-existing dirty items. They were preserved. The two overlapping documents, `ExpertExport/documents/CHANGELOG.md` and `ExpertExport/documents/CURRENT.md`, were handled with an index/worktree split so that only Expert Export telemetry documentation changes were committed and the user's existing changes remained dirty.

## 3. Telemetry layers — do not confuse them

### 3.1 `TelemetryService` — current network-capable aggregate layer

Namespace: `InventorExport.Core.Telemetry`

Current schema version: **2**

Collected aggregates:

- export count;
- success, failure and cancellation counts;
- crash count;
- format counts: DXF, STEP, PDF, STL and Unknown;
- total represented document count;
- total export duration;
- coarse document-count buckets;
- coarse duration buckets;
- broad error-category counts only at Detailed opt-in;
- feature-use counts;
- discrete option-change/use counts;
- coarse app version, Inventor year and Windows major family.

### 3.2 `AnonymousUsageStats` — separate local-only privacy layer

`AnonymousUsageStats` remains a separate local aggregate counter layer with its own Privacy toggle, summary, copy and clear controls. It is not the schema-v2 network payload and must not be described as the Cloudflare delivery layer.

### 3.3 Local diagnostic logging and crash reports

These are separate troubleshooting features:

- local diagnostic logging is opt-in, OFF by default, retained for seven days and has no network transport;
- local crash/error reports are user-visible, may contain paths or exception text and are not anonymous telemetry;
- screenshots require an explicit user action;
- neither feature is uploaded automatically.

## 4. Schema version 2

Root fields:

- `schemaVersion = 2`
- `level`
- `eventCount`
- `environment`
- `exports`
- `crashes`
- optional `errorCategoryCounts` for Detailed opt-in
- `usage`

Usage object:

- `usage.featureCounts`
- `usage.optionCounts`

Event total:

`eventCount = exports.count + crashes.count + SUM(featureCounts) + SUM(optionCounts)`

The receiver also accepts legacy schema version 1 without `usage`.

### 4.1 Feature allowlist

`TelemetryFeature` contains 60 closed values, including:

- workspace apply and export-scope controls;
- settings import/export;
- document collection and smart document selection;
- folder scan;
- export, retry, skip, cancel and verify;
- output folder and manifest;
- BOM CSV/JSON reports;
- summary generate/copy/save/close;
- naming preview;
- preset save/delete/apply;
- batch rename toggle/apply/undo/reset;
- selection and validation;
- application close and reset;
- queue, watch folder and automation controls;
- history backup/restore/save/export/delete;
- local insights;
- log folder.

The exact closed list is in:

`src/Common/Core/Telemetry/TelemetryFeature.cs`

### 4.2 Option allowlist

`TelemetryOption` contains 24 closed values, including:

- workspace level and source mode;
- subfolders and assemblies;
- auto-collect;
- output layout and collision mode;
- DXF version and export format;
- target length unit;
- ZIP compression;
- flat-pattern retention;
- canonical thickness;
- batch rename flags;
- watch-folder subfolders;
- queue paused;
- history and local insights;
- logging enabled and log level;
- language.

Only the number of changes/uses is counted. The selected value is not transmitted.

The exact closed list is in:

`src/Common/Core/Telemetry/TelemetryOption.cs`

### 4.3 Client/Worker allowlist parity

`server/telemetry/worker.test.js` reads the C# enums and compares them with `FEATURE_KEYS` and `OPTION_KEYS`. This prevents silent drift between client and receiver.

## 5. Client persistence and delivery behavior

### 5.1 Levels

- `Disabled`: no collection; existing local and in-memory aggregates are cleared.
- `EssentialAnonymous`: optional, OFF by default; aggregate export/crash/feature/option data.
- `DetailedOptIn`: explicit opt-in; Essential plus broad error-category counts.

Changing level clears the current aggregate, matching the existing privacy behavior.

### 5.2 Durable local state

When a transport is configured, the fixed aggregate schema is persisted to:

`%LOCALAPPDATA%\ExpertExport\telemetry\aggregate-state.json`

Properties:

- atomic write using temporary file plus replace/move;
- maximum 64 KiB;
- strict parser accepts schema 1 and 2;
- unknown fields and unknown usage keys are rejected;
- restart recovery is supported;
- below-minimum aggregates accumulate;
- successful delivery subtracts only the sent snapshot;
- newer events arriving during a send are retained;
- permanent rejection discards the rejected snapshot;
- disabled state clears the file.

When no transport is configured, the default UI composition keeps telemetry in memory only and does not create the durable state file.

### 5.3 Delivery coordinator

- HTTPS only;
- minimum 10 aggregate events;
- startup delay: 30 seconds when transport is configured;
- automatic interval: 6 hours;
- retry backoff: 1 minute to 24 hours;
- offline, timeout, HTTP 408, HTTP 429 and HTTP 5xx retain aggregates;
- permanent HTTP 4xx rejection discards the batch;
- manual send available from Settings;
- graceful shutdown attempt uses a 2-second cancellation budget;
- telemetry failure never changes export success or interrupts the UI.

### 5.4 Production client state

The production UI still uses `NullTelemetryTransport`. No `HttpTelemetryTransport` is constructed in `MainViewModel`.

Therefore:

`PRODUCTION_TELEMETRY_NETWORK=DISABLED`

The temporary receiver is deployed and verified, but the client does not send to it in production builds.

## 6. Cloudflare deployment

### 6.1 Account and resources

- Cloudflare account ID: `b114f1df2b7877aefb04149f2ef4683f`
- Worker name: `expert-export-telemetry`
- D1 database name: `expert-export-telemetry`
- D1 database ID: `41e3ecea-5969-4658-bc98-78b709359325`
- Temporary Worker URL: `https://expert-export-telemetry.iddj27510.workers.dev`
- Batch path: `/v1/batches`
- Planned production hostname: `telemetry.expert-export.com`
- Planned production endpoint: `https://telemetry.expert-export.com/v1/batches`
- Custom domain/DNS: NOT_CONFIGURED
- Plan: Cloudflare free plan
- Source directory: `ExpertExport/server/telemetry`
- Windows deploy root: `D:\www\ExpertExport-TelemetryReceiver-20261230_091500`

Do not put Cloudflare API tokens in source, scripts, chat or documentation.

### 6.2 Worker behavior

- accepts `POST /v1/batches`;
- JSON only;
- maximum body 16 KiB;
- rejects cookies, authorization headers, query strings and fragments;
- rejects redirects and credentials in the endpoint URI;
- validates schema 1 and 2;
- validates closed allowlists and count consistency;
- stores daily aggregate rows only;
- does not store raw batches, IP addresses, cookies, user agents, headers, paths, identifiers, exception text or client timestamps;
- returns HTTP 204 on success;
- returns HTTP 400 for invalid payloads;
- returns HTTP 503 for storage failures so clients retry;
- scheduled retention deletes rows older than 90 days.

### 6.3 D1 tables

- `telemetry_totals`
- `telemetry_formats`
- `telemetry_document_buckets`
- `telemetry_duration_buckets`
- `telemetry_error_categories`
- `telemetry_features`
- `telemetry_options`

All tables are keyed by day and coarse versions. Feature and option tables store counts only.

### 6.4 Deployment evidence

Schema-v1 deployment:

- Version ID: `1c4fcda9-a30d-4ee0-bdea-1749f3bf4643`
- HTTP 204 smoke test PASS
- D1 `event_count = 10`

Schema-v2 deployment:

- Version ID: `1757e35b-7ba7-4ce9-a9f2-783574739a00`
- Deployed: `2026-12-30T09:18:37Z`
- Worker source SHA256: `18a83fe1a59f2b87e6d4ca07f74d717ac51110608416515ccf1548e87e389fcc`
- Worker source size: 14,504 bytes
- Schema SQL SHA256: `fd1907883a283549d470cae6f66d62f74fd066b1505cdbee81c33a40430414a7`
- Schema SQL size: 2,970 bytes
- Schema-v2 smoke test: HTTP 204
- D1 `event_count = 70`
- D1 `feature_count = 20`
- D1 `option_count = 10`

The D1 values above include synthetic smoke-test data. They are not production user statistics.

A short propagation delay occurred after deploy: the first schema-v2 request returned HTTP 400, then the same valid payload returned HTTP 204 after the new version became active. A separate test-script error used `eventCount = 20` with 10 exports + 10 features + 10 options; the correct total was 30. The receiver validation was correct.

## 7. Verification evidence

Windows full verification on `d0223dfb1b3efe56e0fd9e1846e1c643fd847572`:

- `PRECHECK=PASS`
- `PRODUCTION_TELEMETRY_NETWORK=DISABLED`
- `SOLUTION_BUILD=PASS`
- `ENGINE_TESTS=PASS`
- `UI_TESTS=PASS`
- `RECEIVER_SYNTAX=PASS`
- `RECEIVER_TESTS=PASS`
- `INVENTOR_RUNTIME=NOT_RUN_REQUIRES_EXPLICIT_APPROVAL`
- `OVERALL=PASS`

Focused Linux/reference verification:

- .NET telemetry tests: 76/76 PASS
- Worker tests: 17/17 PASS
- Core `netstandard2.1` build: 0 warnings, 0 errors
- WPF UI `net8.0-windows` build: 0 warnings, 0 errors
- Code and documentation patches applied cleanly

Build/test PASS is not Inventor runtime proof.

## 8. Legal and release gates

Legal self-assessment pack:

`documents/legal/Telemetry-Legal-Self-Assessment-20261230.md`

Privacy analysis:

`documents/legal/Telemetry-Privacy-Analysis.md`

Current status:

- aggregate-only model implemented: PASS
- OFF default and clear: PASS
- strict allowlists and parser: PASS
- durable offline state: PASS
- temporary Cloudflare receiver: PASS
- schema-v2 receiver and D1 write verification: PASS
- custom domain: PENDING
- legal approval of no-consent model: PENDING
- final privacy notice publication: PENDING
- production client endpoint activation: PENDING
- Windows/Inventor offline/online runtime on the real endpoint: PENDING
- release approval: PENDING

Open release gates remain:

`VIRUSTOTAL`, `SMARTSCREEN`, `LEGAL_MARKETPLACE`, `OLD_KEY_REVOCATION`, `REMOTE_HISTORY_REWRITE_APPROVAL`, `RELEASE_APPROVAL`

## 9. Operational commands

All PowerShell scripts must remain timestamped, UTF-8 BOM, non-interactive and wrapped in `try/catch/finally`.

Deploy or redeploy the temporary receiver with the existing D1 database:

```powershell
pwsh -NoProfile -ExecutionPolicy Bypass -File "D:\www\ExpertExport-DeployTelemetryReceiver-20261230_090400.ps1" -DatabaseId "41e3ecea-5969-4658-bc98-78b709359325"
```

Verify schema v2 and D1 tables:

```powershell
pwsh -NoProfile -ExecutionPolicy Bypass -File "D:\www\ExpertExport-VerifyTelemetryReceiverV2-20261230_092300.ps1"
```

Useful D1 queries:

```sql
SELECT COALESCE(SUM(event_count), 0) AS event_count FROM telemetry_totals;
SELECT COALESCE(SUM(count), 0) AS feature_count FROM telemetry_features;
SELECT COALESCE(SUM(count), 0) AS option_count FROM telemetry_options;
```

## 10. Instructions for the next AI

1. Read this file first, then `documents/CURRENT.md`, `documents/CHANGELOG.md`, `documents/legal/Telemetry-Privacy-Analysis.md` and `documents/legal/Telemetry-Legal-Self-Assessment-20261230.md`.
2. Do not enable production client network delivery until legal approval, final endpoint decision, client endpoint change, real-endpoint Inventor runtime evidence and release approval are recorded.
3. Do not describe the temporary `workers.dev` receiver as production approval.
4. Do not store or request Cloudflare tokens in chat.
5. Preserve existing dirty worktree changes. Do not reset, clean or stash them.
6. Keep code and documentation patches separate when the worktree is dirty.
7. Keep `TelemetryFeature` and `TelemetryOption` synchronized with Worker `FEATURE_KEYS` and `OPTION_KEYS`; the parity test must pass.
8. Do not add identifiers, paths, document data, exception text, raw clickstream, selected option values, per-event timestamps or identifying option combinations.
9. Do not claim Windows/Inventor runtime PASS without a concrete report.
10. Do not push, tag, release, install, sign or publish without explicit approval.

## 11. Immediate next decisions

- Choose production endpoint: custom domain `telemetry.expert-export.com` is recommended; `workers.dev` remains the temporary test endpoint.
- Complete and record the legal/self-assessment decision.
- Publish the final privacy notice.
- Prepare the client endpoint patch only after the endpoint is approved.
- Run Inventor 2027 offline/online runtime only after explicit user approval.
- Record release approval before any production activation.

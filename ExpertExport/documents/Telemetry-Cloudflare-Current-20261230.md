## 2027-01-01 - Production transport activation

- Endpoint: https://expert-export-telemetry.iddj27510.workers.dev/v1/batches.
- Custom domain remains not configured; no paid DNS migration was performed.
- D1 runtime evidence: real Inventor startup send PASS; Off no-send and local clear PASS; restart recovery PASS; idempotency PASS; export and option-value transport PASS.
- Client transport is active in the v0.10.1 candidate.

# Expert Export Telemetry and Cloudflare: Historical Engineering Record

> **Current-state pointer (2026-12-31):** This document is historical schema-v2/schema-v3 evidence. Current schema-v4 authority is `documents/Telemetry-SchemaV4-Current-20261231.md`, included in published v0.10.0 at release commit `7f7be1b3a019054bf3c0a8e59497c9560f000975` with source commit `7f09c64c89094c6c93f24245f78d4c0f1ac228da` (https://github.com/iddj27510/Expert-Export/releases/tag/v0.10.0); `RELEASE_COMPLETE`; `INSTALL=NOT_PERFORMED`. The current target is unpublished v0.11.0 Pro subscription licensing. Production telemetry network remains `DISABLED`; custom domain `NOT_CONFIGURED`; Worker route deployment `NONE`.

> **Superseded for current schema-v4 state by `documents/Telemetry-SchemaV4-Current-20261231.md`.** This document remains the historical schema-v2/schema-v3 engineering record and is not current authority for schema, runtime or receiver status.

**Last updated:** 2026-12-30T23:29:53Z
**Status:** SOURCE_UPDATE_IMPLEMENTED | WINDOWS_BUILD_AND_TESTS_PASS | WORKER_SCHEMA3_TESTS_PASS | INVENTOR_RUNTIME_V3_PASS | PRODUCTION_NETWORK_DISABLED
**Production client network delivery:** DISABLED
**Worker route deployment:** NONE
**Release state at that snapshot:** NOT_PUBLISHED
**Legal status:** PUBLISHER_SELF_ASSESSMENT_ACCEPTED_RISK | EXTERNAL_ATTORNEY_REVIEW=NOT_PERFORMED | FINAL_PRIVACY_NOTICE=PENDING | RELEVANT_MARKET_LEGAL_BASIS=PENDING

This was the canonical current engineering record at that snapshot. It superseded the previous schema-v2 OFF-by-default and Inventor-runtime-blocker records, and is now retained as historical evidence only.

## 1. Product decision

The Publisher explicitly instructed that Expert Export must collect the minimum anonymous aggregate telemetry that can be collected without an explicit user click, including after a new installation when the user does not open Settings.

The implemented source decision is:

- new installations default to `EssentialAnonymous`;
- an existing stored `Disabled` value remains `Disabled`;
- `DetailedOptIn` remains explicit opt-in;
- the first-run onboarding window shows a privacy notice and does not require an Accept click;
- the Privacy & Telemetry panel states the default and provides an immediate Off choice;
- Off stops collection and clears local and in-memory aggregates;
- no export, verification, naming, queue, history, support or licensing function depends on telemetry.

Decision record: `documents/legal/Telemetry-EssentialAnonymous-Decision-20261230.md`.

This is a product and engineering decision, not legal advice. Runtime evidence is now PASS. Production activation remains blocked until the relevant-market legal basis, final privacy notice, endpoint decision and release approval are recorded.

## 2. Current source update

The implemented source update contains:

- `TelemetryBatch` schema version 3 and `StartCount`;
- `starts.count` in the fixed network and local-state schema;
- `TelemetryService.RecordStartup()`;
- startup count included in `EventCount`, persistence, restart recovery, summary, partial-send subtraction and Clear;
- startup-only batches allowed below the normal minimum of 10 events;
- mixed batches still require at least 10 events;
- `TelemetryDeliveryCoordinator` and shutdown flush use `TryCreateTransportBatch` so startup-only delivery is not blocked;
- `AddInRuntime` records one startup after telemetry service creation;
- `UserSettings` defaults to `EssentialAnonymous` for new installations while preserving stored Off;
- first-run privacy notice and updated Settings text;
- C# regression tests for default, startup, persistence, batching, Off and UI notice;
- Worker schema-v3 validation, startup-only acceptance, `telemetry_starts` storage and retention;
- Worker tests for schema 1/2 compatibility, schema 3, startup-only batches and inconsistent totals;
- privacy policy, privacy analysis, legal self-assessment, Marketplace listing and release-gate updates.

The production client still passes `transport: null`. No production network delivery is enabled by this update.

## 3. Runtime evidence and current PASS

### 3.1 Compile fixes

The Inventor persistence compile fixes were applied on Windows:

- `telemetryTransport: null` corrected to `transport: null`;
- `telemetryStateStore: telemetryStateStore` corrected to `stateStore: telemetryStateStore`.

The follow-up runtime V2 publish at `2026-12-30T21:41:00Z` reached `R8_ISOLATED=PASS`, `COMPILE_FIX_SOURCE=PASS`, `PUBLISH=PASS`, `STA_COM_START=OK`, `WIN32_WINDOW=PASS` and product window title `Expert Export 0.8.16`. The product activated, but the V2 harness then failed because PowerShell interpreted `$Scenario_PRIVACY` as an unset variable instead of the literal marker `${Scenario}_PRIVACY`. That V2 result is historical and is not a product runtime PASS.

### 3.2 Inventor runtime V3 PASS

The corrected V3 harness completed with `RESULT=PASS` at `2026-12-30T22:41:22Z` on `net10.0-windows`.

Passed markers:

- `NEW_INSTALL_DEFAULT=PASS`
- `AUTO_STARTUP_COLLECTION=PASS`
- `STARTUP_PERSISTENCE_RESTART=PASS`
- `EXISTING_OFF_PRESERVED=PASS`
- `ESSENTIAL_ANONYMOUS=PASS`
- `DURABLE_OFFLINE_STATE=PASS`
- `RESTART_RECOVERY=PASS`
- `DETAILED_OPT_IN=PASS`
- `OFF_CLEARS_STATE=PASS`
- `PRIVACY_NOTICE=PASS`
- `ANONYMOUS_PAYLOAD=PASS`
- `RUNTIME_MATRIX=PASS`
- `RESTORATION=PASS`
- `INVENTOR_CLOSED=PASS`

Evidence: `documents/Telemetry-InventorRuntimeV3-Evidence-20261230.md`.

- Runtime source SHA256: `BA037F69C972C6B0217BACAED906BF4B4E37580D1D5B9C0FE7B5155FCFC23F3A`
- Runtime script SHA256: `522AA157A259932349D97B859C2B90DEF7FE73E6437D2D12A8B30FC5ABAB4988`
- Deployed test MainAddIn SHA256: `CAA99F8368871682ADDCB2735A3C4F1E765CF43D40986B622BC4B084DD3BB6C3`
- Evidence directory: `D:\projects\Autodesk\Add-in\ExpertExport\artifacts\telemetry-runtime\20261230_234122`
- Backup directory: `D:\projects\Autodesk\Add-in\ExpertExport\artifacts\telemetry-runtime-backups\ExpertExport-TelemetryRuntimeV3-Backup-20261230_234122`

Network delivery remained `DISABLED`; Worker route remained `NONE`; release remained `NOT_PUBLISHED`.

### 3.3 Worktree and release boundary

Telemetry code remains on dirty worktree branch `feat/telemetry-essential-anonymous-20261230_230832` with base HEAD `34b68df7917b28ab9851631cde798dc835ea8f1e`. It is not included in UI-only commit `60f3c229cc2667a4d5225799062c44620c3f4ea3`. The R8 UI commit/push and current-commit installer build are separate evidence tracks.

## 4. Telemetry layers

### 4.1 Network-capable aggregate layer

Namespace: `InventorExport.Core.Telemetry`.

Current schema version: 3.

Collected aggregates:

- startup count;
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

### 4.2 Separate local-only layers

`AnonymousUsageStats`, local diagnostic logs, local crash reports, local history and local usage insights are separate features. They must not be described as the Cloudflare telemetry payload.

Local diagnostic logging is opt-in and OFF by default. Crash reports and screenshots are local unless the user chooses to share them.

## 5. Schema version 3

Root fields:

- `schemaVersion = 3`
- `level`
- `eventCount`
- `environment`
- `exports`
- `crashes`
- `starts`
- `usage`
- optional `errorCategoryCounts` for Detailed opt-in

Startup object:

- `starts.count`

Event total:

`eventCount = exports.count + crashes.count + starts.count + SUM(featureCounts) + SUM(optionCounts)`

Legacy schema versions 1 and 2 remain readable and accepted. They load with `startCount = 0`.

### 5.1 Batching rule

The normal minimum transport batch is 10 aggregate events. This is an internal privacy threshold, not an Autodesk requirement.

A schema-v3 batch is allowed below 10 only when it contains startup counts and no other event type:

`startCount > 0 && eventCount == startCount`

A mixed batch containing startup plus export, crash, feature or option events still requires at least 10 events.

### 5.2 Feature and option allowlists

The closed allowlists remain unchanged:

- 60 feature counters;
- 24 option counters.

Only counts are transmitted. Selected option values, raw clickstreams and action order are not transmitted.

Client/Worker allowlist parity remains covered by `server/telemetry/worker.test.js`.

## 6. Client persistence and delivery

### 6.1 Levels

- `Disabled`: no collection; existing local and in-memory aggregates are cleared.
- `EssentialAnonymous`: default for new installations; startup/export/crash/feature/option aggregates.
- `DetailedOptIn`: explicit opt-in; Essential plus broad error-category counts.

Changing level clears the current aggregate.

### 6.2 Durable local state

When persistence is configured, the fixed aggregate schema is persisted to:

`%LOCALAPPDATA%\ExpertExport\telemetry\aggregate-state.json`

Properties:

- atomic write using temporary file plus replace/move;
- maximum 64 KiB;
- strict parser accepts schema 1, 2 and 3;
- unknown fields and unknown usage keys are rejected;
- restart recovery is supported;
- startup-only aggregates persist and remain sendable below the normal minimum;
- successful delivery subtracts only the sent snapshot;
- newer events arriving during a send are retained;
- permanent rejection discards the rejected snapshot;
- disabled state clears the file.

The Inventor runtime composition creates `TelemetryStateStore` even with a null transport, so local collection and restart recovery do not require network delivery.

### 6.3 Delivery coordinator

- HTTPS only when a transport is configured;
- normal minimum 10 aggregate events;
- startup-only exception as defined above;
- startup delay: 30 seconds;
- automatic interval: 6 hours;
- retry backoff: 1 minute to 24 hours;
- offline, timeout, HTTP 408, HTTP 429 and HTTP 5xx retain aggregates;
- permanent HTTP 4xx rejection discards the batch;
- manual send available from Settings;
- graceful shutdown attempt uses a 2-second cancellation budget;
- telemetry failure never changes export success or interrupts the UI.

### 6.4 Production client state

The production UI composition still does not construct `HttpTelemetryTransport`.

Therefore:

`PRODUCTION_TELEMETRY_NETWORK=DISABLED`

`TELEMETRY_WORKER_ROUTE_DEPLOYMENT=NONE`

The temporary receiver is deployed and verified for schema 2. Schema-v3 Worker tests pass in source, but the production Worker route/custom domain is not deployed.

## 7. Cloudflare receiver

### 7.1 Resources

- Worker name: `expert-export-telemetry`
- D1 database name: `expert-export-telemetry`
- Temporary Worker URL: `https://expert-export-telemetry.iddj27510.workers.dev`
- Batch path: `/v1/batches`
- Planned production hostname: `telemetry.expert-export.com`
- Planned production endpoint: `https://telemetry.expert-export.com/v1/batches`
- Custom domain/DNS: NOT_CONFIGURED
- Source directory: `ExpertExport/server/telemetry`

Do not put Cloudflare API tokens in source, scripts, chat or documentation.

### 7.2 Worker behavior

- accepts `POST /v1/batches`;
- JSON only;
- maximum body 16 KiB;
- rejects cookies, authorization headers, query strings and fragments;
- validates schema 1, 2 and 3;
- validates closed allowlists and count consistency;
- accepts startup-only schema-v3 batches below 10;
- stores startup counts in `telemetry_starts`;
- accepts an optional `Idempotency-Key` header and validates its format;
- stores only SHA-256(key) in `telemetry_idempotency`;
- returns HTTP 204 for a duplicate key without incrementing counters;
- stores daily aggregate rows only;
- does not store raw batches, IP addresses, cookies, user agents, headers, paths, identifiers, exception text or client timestamps;
- returns HTTP 204 on success;
- returns HTTP 400 for invalid payloads;
- returns HTTP 503 for storage failures so clients retry;
- scheduled retention deletes aggregate and idempotency rows older than 90 days.

### 7.3 Verification

Previous schema-v2 evidence remains valid for the earlier schema:

- .NET and Worker idempotency tests: PASS at `2026-12-30T21:31:17Z`.
- Local receiver/dashboard/.NET harness E2E: PASS at `2026-12-30T21:22:57Z`.
- Worker/D1 smoke: PASS at `2026-12-30T20:27:49Z`.
- D1 synthetic totals: `event_count = 70`, `feature_count = 20`, `option_count = 10`.
- Cloudflare telemetry data deletion: PASS at `2026-12-30T20:09:52Z`.

Current schema-v3 Worker tests: PASS, 24 tests, 0 failures. Windows .NET build/tests: PASS. Inventor runtime V3: PASS at `2026-12-30T22:41:22Z`.

## 8. Privacy and legal

The payload and local state do not contain:

- user, account, machine, installation, device, licence or session identifiers;
- IP addresses in the application payload;
- email addresses;
- file paths, file names, document names, project names or document content;
- geometry or exported-file contents;
- raw exception messages or stack traces;
- precise per-event timestamps;
- raw click sequences or action order;
- selected option values;
- per-user or per-session option combinations;
- free-form text.

The server technically sees the source IP address for an HTTP request, but the Worker does not store it.

The Publisher does not sell telemetry data, use it for advertising or build per-user profiles.

The Publisher has recorded the product decision and self-assessment/risk acceptance. Qualified legal review has not been performed. The final privacy notice, effective date and relevant-market legal basis remain pending.

Autodesk's Publisher Agreement and EULA place privacy and consent responsibility on the Publisher. Autodesk does not provide a general approval for no-consent telemetry, and the internal minimum of 10 is not an Autodesk rule.

## 9. Release gates

Production client network delivery requires all of the following:

1. Windows build and automated tests PASS for schema 3 and automatic startup collection.
2. Inventor runtime matrix PASS for new-installation default, existing Off preservation, startup without opening Settings, startup persistence/restart, Off clearing and Detailed opt-in.
3. Final privacy notice approved, published and linked from the product and Marketplace listing.
4. Relevant-market legal basis documented.
5. Production endpoint/custom domain decision recorded.
6. Worker/D1 schema-v3 migration and receiver tests PASS.
7. Explicit Publisher release approval.

Current state:

- Windows build: PASS.
- .NET tests: PASS.
- Schema-v3 Worker tests: PASS, 24/24.
- Inventor runtime matrix: PASS_V3 at `2026-12-30T22:41:22Z`.
- Production transport: DISABLED.
- Worker route: NONE.
- Release: NOT_PUBLISHED.
- Telemetry commit/push/tag/signing/Marketplace: NOT_PERFORMED.
- Final privacy notice, relevant-market legal basis and production endpoint decision: PENDING.

## 10. Next actions

1. Preserve the V3 runtime evidence and the separate dirty telemetry worktree; do not describe telemetry code as part of the UI-only commit.
2. Confirm the relevant-market legal basis and publish the approved final privacy notice.
3. Decide the production endpoint/custom domain and record the client endpoint change.
4. Migrate/test the schema-v3 Worker/D1 receiver for the approved production route; keep the route undeployed until explicitly approved.
5. Obtain explicit release approval before enabling any production transport.
6. Keep installer smoke/MSI lifecycle and final release approval as separate release gates; runtime PASS does not close them.

## Inventor runtime V3 evidence (2026-12-30)

The EssentialAnonymous Inventor runtime matrix completed with RESULT=PASS at 2026-12-30T22:41:22Z on net10.0-windows.

Passed: new-install EssentialAnonymous default, automatic startup collection, startup persistence and restart, existing Off preservation, EssentialAnonymous crash/durable state, restart recovery, DetailedOptIn, Off clears state, privacy checks and restoration.

Evidence: documents/Telemetry-InventorRuntimeV3-Evidence-20261230.md
Runtime source SHA256: BA037F69C972C6B0217BACAED906BF4B4E37580D1D5B9C0FE7B5155FCFC23F3A
Runtime script SHA256: 522AA157A259932349D97B859C2B90DEF7FE73E6437D2D12A8B30FC5ABAB4988
Deployed test MainAddIn SHA256: CAA99F8368871682ADDCB2735A3C4F1E765CF43D40986B622BC4B084DD3BB6C3

Production client network delivery remains DISABLED. Worker route remains NONE. At that historical schema-v3 snapshot, release remained NOT_PUBLISHED; the later v0.10.0 MSI release is complete, while v0.11.0 remains NOT_PUBLISHED. Runtime PASS does not replace the pending final privacy notice, endpoint decision, legal approval or explicit release approval.

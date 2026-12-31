# Telemetry EssentialAnonymous Decision Record

**Decision timestamp:** 2026-12-30T21:50:00Z
**Decision owner:** Jugoslav Ilić, Publisher
**Status:** OWNER_DECISION_RECORDED | SCHEMA_V4_REBUILT_CANDIDATE_APPLIED | WINDOWS_BUILD_AND_TESTS_PASS_WITH_ACCEPTED_FORMAT_DEBT | INVENTOR_2027_RUNTIME_PASS | CLOUDFLARE_D1_RECEIVER_PASS | PRODUCTION_NETWORK_DISABLED
**Related records:** `documents/Telemetry-SchemaV4-Current-20261231.md`, `documents/Telemetry-Cloudflare-Current-20261230.md`, `documents/legal/Telemetry-Privacy-Analysis.md`, `documents/legal/Telemetry-Legal-Self-Assessment-20261230.md`, `documents/legal/Privacy-Policy.md`

## 1. Owner instruction

The Publisher explicitly instructed that Expert Export must collect the minimum anonymous aggregate telemetry that can be collected without an explicit user click, including after a new installation when the user does not open Settings or select a telemetry option.

This decision supersedes the previous engineering default that described Essential anonymous telemetry as optional and OFF by default.

## 2. Implemented product decision

- A new installation defaults to `EssentialAnonymous`.
- An existing stored `Disabled` value remains `Disabled`; the new default does not override an explicit Off choice.
- `DetailedOptIn` remains explicit opt-in.
- The first-run onboarding window shows a privacy notice. It does not require an Accept click.
- The main Privacy & Telemetry panel states that Essential anonymous telemetry is ON by default for new installations and provides an immediate Off choice.
- Selecting Off stops collection and clears local and in-memory aggregates.
- No export, verification, naming, queue, history, support or licensing function depends on telemetry being enabled.

## 3. Collected data

The fixed allowlist contains only aggregate counters:

- startup count;
- export count;
- success, failure and cancellation counts;
- crash count;
- DXF, STEP, PDF, STL and Unknown format counts;
- total represented document count;
- total export duration;
- coarse document-count buckets;
- coarse duration buckets;
- coarse application version, Inventor year and Windows major family;
- closed-allowlist feature-use counts;
- closed-allowlist option-change/use counts;
- aggregate counts for closed allowlisted option/value pairs;
- broad error-category counts only when the user explicitly selects Detailed opt-in.

The payload and durable local state do not contain user, account, machine, installation or session identifiers; IP addresses; email addresses; licence data; file paths; file names; document names; project names; document contents; geometry; exported-file contents; raw exception messages; stack traces; precise event timestamps; raw click sequences; free-form or non-allowlisted option values; per-user option combinations; or free-form text.

The server technically sees the source IP address for an HTTP request, but the application payload does not contain it and the Worker does not store it.

## 4. Startup and batching behavior

- `AddInRuntime` records one startup count after the telemetry service is created during add-in activation.
- The startup count is included in `eventCount` and persisted atomically with the other aggregates.
- A batch that contains only startup counts may be sent after the existing 30-second startup delay even when it contains fewer than 10 events.
- A mixed batch that contains startup plus any export, crash, feature or option event still requires the normal minimum of 10 events.
- Offline startup-only aggregates survive restart and are retried.
- Successful delivery subtracts only the sent snapshot; newer events are retained.
- Off, level changes and Clear local data reset the aggregate state.

The minimum of 10 is an internal privacy batching threshold. It is not an Autodesk requirement.

## 5. Schema and receiver

- Client schema version: 4.
- New usage object: `usage.optionValueCounts`.
- Legacy schema versions 1, 2 and 3 remain readable and accepted.
- The Worker validates schema 1, 2, 3 and 4.
- The Worker stores allowlisted option/value counts in `telemetry_option_values`.
- The Worker stores startup counts in `telemetry_starts`.
- D1 retention remains 90 days.
- Raw batches, IP addresses, cookies, headers, identifiers, paths, document data and client timestamps are not stored.

## 6. Notice, storage and deletion

- The first-run notice explains the default, the collected counter categories, the excluded data and the Off choice.
- Durable local state is stored at `%LOCALAPPDATA%\ExpertExport\telemetry\aggregate-state.json` when persistence is configured.
- Off and Clear local data delete the local aggregate state.
- Delivered or permanently rejected snapshots are removed according to the existing delivery rules.
- The Publisher does not sell telemetry data, use it for advertising or build per-user profiles.

## 7. Legal and release status

This record is an engineering and product decision, not legal advice.

- Publisher self-assessment/risk acceptance: recorded.
- External attorney review: not performed.
- Final privacy notice publication and effective date: pending.
- Relevant-market legal basis confirmation: pending.
- Production client network delivery: disabled.
- Temporary Worker route: deployed and verified on `workers.dev`.
- Production custom domain: NOT_CONFIGURED.
- Release state: not published.
- Windows build and automated tests for schema 4: PASS with user-accepted pre-existing format debt.
- Inventor 2027 runtime matrix for schema 4 and option-value restart persistence: PASS.
- Temporary Cloudflare D1/schema-v4 receiver: PASS.
- Inventor 2022-2026 runtime: PENDING_NOT_RUN.
- Vault Client Basic runtime: PENDING_NOT_RUN.

Production activation remains blocked until the privacy notice, legal basis, endpoint, remaining runtime evidence and explicit release approval are recorded.

## Schema-v4 evidence (2026-12-31)

- Artifact set: `REBUILT_CANDIDATE`; the original schema-v4 artifacts were not found.
- Windows build/tests: PASS at `2026-12-31T03:46:07Z`; Engine `1089/1089`; UI `195 passed / 7 skipped / 0 failed`; Worker tests command PASS; format debt accepted by the user.
- Inventor 2027 runtime: PASS at `2026-12-31T03:47:51Z`; six allowlisted option values persisted across restart `6 -> 6`; privacy and allowlist checks PASS; `NullTelemetryTransport`; network delivery DISABLED.
- Cloudflare D1/receiver: PASS at `2026-12-31T03:55:18Z`; D1 migration and option-value table PASS; temporary Worker deployment PASS; first and duplicate HTTP 204; D1 totals `10 / 2 / 1`; idempotency and synthetic cleanup PASS.
- Custom domain remains NOT_CONFIGURED. Production client network delivery remains DISABLED.

Canonical evidence: `documents/Telemetry-SchemaV4-Current-20261231.md`.

## Inventor runtime evidence (2026-12-30)

Runtime V3 matrix: PASS at 2026-12-30T22:41:22Z. The runtime evidence confirms the engineered behavior for new-install EssentialAnonymous, automatic startup collection, restart persistence, existing Off preservation, DetailedOptIn and Off state clearing. Production delivery remained disabled. This engineering evidence is not a legal opinion and does not close the pending privacy notice, legal-basis, endpoint or release approvals.

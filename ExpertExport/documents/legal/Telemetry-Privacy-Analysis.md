# Expert Export Telemetry Privacy Analysis

**Date:** 2026-12-30; schema-v4 revision 2026-12-31

**Status:** Aggregate telemetry, durable offline state and Cloudflare Worker/D1 receiver implemented; schema-v4 allowlisted option-value counts implemented; Windows build/tests and Inventor 2027 runtime PASS; temporary schema-v4 receiver verified; production client delivery and relevant-market legal basis remain PENDING

**Applies to:** Expert Export anonymous aggregate telemetry, including feature-use, option-use and allowlisted option/value counters

## 1. Executive conclusion

The lowest-risk technical design is to collect only irreversible anonymous aggregates. The Publisher has decided that Essential anonymous is ON by default for new installations, with an existing Off choice preserved, a first-run notice and an immediate Off control:

1. no persistent or per-install identifiers;
2. no raw clickstream or action sequence;
3. no paths, names, document content, exception text, precise timestamps or IP addresses in the application payload;
4. only counts for closed allowlisted option/value pairs, with no free-form values and no option combinations tied to a user or session;
5. closed allowlists and coarse buckets only;
6. local aggregation and a minimum transport threshold;
7. durable local state uses the fixed aggregate schema; the current Inventor composition persists locally even without a network transport;
8. production network delivery disabled until legal and receiver approvals are recorded.

Schema version 2 adds anonymous counts of feature use and discrete option changes. Schema version 3 adds startup counts. Schema version 4 adds aggregate counts for closed allowlisted option/value pairs. None of these versions add raw UI events, free-form values, click order, timestamps or identifiers.

A no-“Accept” flow may be considered only for truly anonymous aggregate statistics with clear transparency and an OFF control. It is not automatically lawful in every jurisdiction. Professional legal review remains recommended before production activation.

## 2. Sources reviewed

- GDPR official text: <https://eur-lex.europa.eu/eli/reg/2016/679/oj/eng>
- EDPB Guidelines 01/2025 on Pseudonymisation: <https://www.edpb.europa.eu/public-consultations/guidelines-012025-on-pseudonymisation_ro>
- ICO anonymisation guidance: <https://ico.org.uk/for-organisations/uk-gdpr-guidance-and-resources/data-sharing/anonymisation/introduction-to-anonymisation/>
- ICO PECR guidance: <https://ico.org.uk/for-organisations/direct-marketing-and-privacy-and-electronic-communications/guide-to-pecr/cookies-and-similar-technologies/>
- Serbian Law on Personal Data Protection: <https://www.pravno-informacioni-sistem.rs/SlGlasnikPortal/eli/rep/sgrs/skupstina/zakon/2018/87/13/reg>
- Autodesk Marketplace getting started guide: <https://aps.autodesk.com/marketplace/getting-started>
- Autodesk Marketplace Product Guidelines: <https://apps.autodesk.com/Publisher/ProductGuidelines>
- Cloudflare Data Processing Addendum: <https://www.cloudflare.com/cloudflare-customer-dpa/>
- Full working checklist: `documents/legal/Telemetry-Legal-Self-Assessment-20261230.md`

## 3. Anonymous data and aggregate counters

Data is outside GDPR only when a person is not identified or identifiable by means reasonably likely to be used. Removing names is not enough. IP addresses, precise timestamps, rare option combinations, small cells, unusual version combinations or linkability with other datasets can make data identifiable.

The implementation therefore avoids:

- user, account, machine, installation, device and session identifiers;
- IP addresses, email addresses and licence data;
- file paths, file names, document names and project names;
- document contents, geometry and exported-file contents;
- raw exception messages and stack traces;
- precise event timestamps;
- free-form text fields;
- raw clickstream and action order;
- free-form or non-allowlisted option values and per-user option combinations.

Aggregate counters reduce risk but do not guarantee anonymity. The implementation uses:

- a minimum of 10 events before a transport batch is eligible;
- closed enums for formats, error categories, features and options;
- coarse document-count buckets: `0`, `1`, `2-5`, `6-20`, `21-100`, `101+`;
- coarse duration buckets: `<1s`, `1-10s`, `10-60s`, `1-5m`, `>5m`;
- coarse environment versions only: application version, Inventor year and Windows major family;
- local aggregation before transmission;
- daily aggregate storage with 90-day retention.

## 4. Consent and legitimate interest

Where consent is used, it must be freely given, specific, informed and unambiguous. Silence, continued use or a pre-ticked control is not valid consent.

Legitimate interest is not a shortcut for behavioural tracking. It requires a documented balancing test and a right to object. Ordinary product analytics are not normally strictly necessary to perform an export.

The Publisher has recorded the product decision to enable Essential anonymous by default for new installations. This is not a legal conclusion. The legal basis for automatic no-consent aggregate statistics remains PENDING and must be assessed against the final implementation and target markets before production activation.

## 5. Implemented levels

### Level 1: Essential anonymous

Default level for a new installation is Essential anonymous. An existing stored Off choice remains Off. The first-run window shows a privacy notice and no Accept click is required. Detailed opt-in remains explicit.

Collected as aggregate counters:

- startup count;
- export count;
- success, failure and cancellation counts;
- crash count;
- format counts for DXF, STEP, PDF and STL;
- total document count and total export duration;
- coarse document-count and duration bucket counts;
- application version, Inventor year and Windows major family;
- feature-use counts from a closed allowlist;
- discrete option-change/use counts from a closed allowlist;
- aggregate counts for closed allowlisted option/value pairs.

Feature examples include export, verify, summary, presets, batch rename, queue, automation, history, insights and logging controls. Option examples include workspace level, source mode, subfolders, assemblies, auto-collect, output layout, collision mode, DXF version, export format, unit override, ZIP compression, history, insights, logging and language.

Not collected:

- identifiers of any kind;
- paths, names, document data or content;
- exception text or stack traces;
- timestamps or IP addresses;
- free-form or non-allowlisted option values;
- option combinations tied to a user or session;
- raw clickstream or action order;
- error category counts.

### Level 2: Detailed opt-in

Default OFF. Enabled only by an explicit user action.

Adds:

- broad error-category counts: export, verification, cancelled or other.

It does not add identifiers, paths, document data, free-form text, exception details, click sequences or precise timestamps.

### Disabled

No collection occurs. Existing local and in-memory aggregates are cleared when the user selects Off.

## 6. Storage, retention and delivery

- When persistence is configured, telemetry is saved locally even if no network transport is configured. The current production client has no network transport.
- When an approved transport is configured, the fixed aggregate schema is persisted atomically to `%LOCALAPPDATA%\ExpertExport\telemetry\aggregate-state.json`.
- Offline aggregates survive restart and accumulate below the minimum batch size. A startup-only batch may be sent after the startup delay below the normal minimum; mixed batches still require 10 events.
- Successful delivery or permanent rejection removes only the sent snapshot; newer events remain.
- Offline, timeout, HTTP 408, HTTP 429 and HTTP 5xx retain the aggregate and use bounded backoff.
- The temporary Cloudflare Worker/D1 receiver is deployed at `https://expert-export-telemetry.iddj27510.workers.dev/v1/batches`.
- The planned custom domain `https://telemetry.expert-export.com/v1/batches` is not active.
- D1 stores daily aggregate rows only and deletes rows older than 90 days.
- The receiver does not store raw batches, IP addresses, cookies, user agents, headers, paths, identifiers, exception text or client timestamps.
- Production client delivery remains DISABLED.

Email handoff, public paste services, DNS tunnelling and third-party webhooks are rejected as inappropriate production channels.

## 7. User controls

Settings shows:

- the selected level;
- a plain-language description of collected fields;
- a notice that Essential anonymous is ON by default for new installations and that only aggregate startup, export, crash, feature-use, option-use and allowlisted option/value counters are collected;
- a notice that no click sequence, identifiers, paths, document data, exception text or timestamps are collected;
- the current aggregate summary;
- Copy anonymous summary;
- Clear local data;
- Send anonymous summary now;
- Off, Essential anonymous and Detailed opt-in choices.

The user's choice is persisted in the existing local settings file.

## 7A. Local diagnostic logging is separate from telemetry

Local diagnostic logging is a separate, opt-in troubleshooting feature. It is OFF by default, writes only to `%LOCALAPPDATA%\ExpertExport\logs`, retains daily files for seven days and has no network transport. Log entries can contain local paths, document names and exception text, so they are not anonymous telemetry.

## 7B. Local crash/error reports are separate from telemetry

Local crash/error reports are user-visible troubleshooting artifacts, not anonymous telemetry. They are stored under `%LOCALAPPDATA%\ExpertExport\crash-reports`, are never uploaded automatically and have no network transport.

Screenshots require an explicit Add Screenshot action. Crash reports may contain a screenshot that the user explicitly chose to capture, so they must not be described as anonymous.

## 8. Release decision

| Item | Status |
|---|---|
| Aggregate Level 1 collector | PASS |
| Feature-use and option-use aggregate counters | PASS |
| Allowlisted option/value aggregate counters | PASS |
| Telemetry default Essential anonymous for new installations; existing Off preserved | PASS |
| Startup-only collection, persistence and below-minimum delivery | PASS |
| In-memory Level 2 opt-in collector | PASS |
| Durable offline aggregate state | PASS |
| Restart recovery and partial-send subtraction | PASS |
| Strict local parser and allowlist | PASS |
| No identifiers, paths, content, exception text, click sequence or per-event timestamps | PASS |
| User can disable and clear all collection | PASS |
| Temporary Cloudflare Worker/D1 receiver (schema 4) | PASS |
| Schema-v4 HTTP 204 and duplicate idempotency smoke test | PASS |
| D1 option-value write verification | PASS |
| D1 synthetic verification totals | `event_count = 10`, `option_value_count = 2`, `start_count = 1` |
| Legacy schema versions 1, 2 and 3 compatibility | PASS |
| Inventor 2027 schema-v4 runtime | PASS |
| Inventor 2022-2026 runtime | PENDING_NOT_RUN |
| Vault Client Basic runtime | PENDING_NOT_RUN |
| Production custom domain | PENDING |
| Publisher product decision and self-assessment/risk acceptance | RECORDED |
| Qualified legal approval of no-consent model for relevant markets | PENDING |
| Production client endpoint activation | PENDING |
| Windows/Inventor offline/online evidence on real receiver | PENDING |

**Next step:** complete Inventor 2022-2026 and Vault Client Basic runtime evidence, confirm the relevant-market legal basis, publish the approved privacy policy, decide the final production endpoint and record release approval before enabling production client delivery.

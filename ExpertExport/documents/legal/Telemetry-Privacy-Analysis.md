# Expert Export Telemetry Privacy Analysis

**Date:** 2026-12-24
**Status:** Engineering implementation complete for the in-memory collector and crash event source; publisher/legal approval and network receiver/transport remain PENDING

**Applies to:** Implemented two-level telemetry design for Expert Export

## 1. Executive conclusion

A GDPR “legitimate interest” assessment does not by itself authorize telemetry that accesses or stores information on a user's device when the ePrivacy Directive requires prior consent. The ePrivacy rule is the specific rule (`lex specialis`) for that device-access activity; the GDPR lawful-basis analysis applies separately to any personal-data processing that follows.

The lowest-risk design is therefore, with telemetry OFF by default:

1. collect only irreversible anonymous aggregates in memory;
2. do not create persistent or per-install identifiers;
3. do not collect paths, names, document content, exception text, precise timestamps or IP addresses in the application payload;
4. use coarse buckets and a minimum aggregation threshold;
5. keep network delivery disabled until a lawful receiver and transport have been reviewed;
6. allow the user to disable both levels, including Level 1.

The current implementation follows that conservative design. Network delivery is **PENDING**, not PASS.

## 2. Sources reviewed

- GDPR Article 4(1), definition of personal data: <https://gdpr-info.eu/art-4-gdpr/>
- GDPR Recital 26, anonymous data and identifiability: <https://gdpr-info.eu/recitals/no-26/>
- GDPR Article 6(1)(f), legitimate interests: <https://gdpr-info.eu/art-6-gdpr/>
- ePrivacy Directive Article 5(3), terminal-equipment consent and strictly necessary exception: <https://eur-lex.europa.eu/legal-content/EN/TXT/HTML/?uri=CELEX:32002L0058>
- EDPB Opinion 5/2019 on the interplay between the ePrivacy Directive and the GDPR: <https://www.edpb.europa.eu/sites/default/files/files/file1/201905_edpb_opinion_eprivacydir_gdpr_interplay_en_0.pdf>
- ICO guidance on legitimate interests and PECR consent: <https://ico.org.uk/for-organisations/uk-gdpr-guidance-and-resources/lawful-basis/legitimate-interests/when-can-we-rely-on-legitimate-interests/>
- CNIL guidance on consent-exempt audience measurement: <https://www.cnil.fr/en/sheet-ndeg16-use-analytics-your-websites-and-applications>

## 3. What may be processed without consent

### 3.1 Irreversibly anonymous data

Data that cannot be linked to an identified or identifiable person by any reasonably likely means is not personal data under GDPR. This requires more than removing a name. A stable identifier, precise timestamp, IP address, unusual version combination or small aggregate cell can make a record identifiable.

The implementation therefore avoids all of the following in the payload:

- user, account, machine, installation or session identifiers;
- IP addresses, email addresses and licence data;
- file paths, file names, document names and project names;
- document contents, geometry and exported-file contents;
- raw exception messages and stack traces;
- precise event timestamps;
- free-form text fields.

### 3.2 Aggregate counters

Aggregate counters can be lower risk when the aggregation is real and the cell size is sufficiently large. The implementation uses:

- a minimum of 10 events before a transport batch is eligible;
- closed enums for formats and error categories;
- coarse document-count buckets: `0`, `1`, `2-5`, `6-20`, `21-100`, `101+`;
- coarse duration buckets: `<1s`, `1-10s`, `10-60s`, `1-5m`, `>5m`;
- coarse environment versions only: application version, Inventor year and Windows major family.

These controls reduce risk but do not replace legal review of the final receiver and transport.

## 4. Why legitimate interest is not enough for ePrivacy device access

EDPB Opinion 5/2019 explains that Article 5(3) ePrivacy is the specific rule for storing or accessing information on terminal equipment. Where that rule requires consent, a controller cannot rely on the full range of GDPR Article 6 lawful bases for that specific activity.

The Article 5(3) exception is narrow: processing must be strictly necessary for an information-society service explicitly requested by the user. Ordinary product analytics and crash telemetry are normally not strictly necessary to perform an export.

Consequently, the proposed “Level 1 always active without consent” model is acceptable only if the activity is genuinely outside personal-data scope and does not amount to non-essential device tracking under applicable national law. Because national implementations and regulator positions differ, legal review remains required before automatic transmission.

## 5. Implemented levels

### Level 1: Essential anonymous

Default level for a new installation is Off. Essential anonymous is optional and remains OFF until the user explicitly selects it.

Collected in memory:

- export count;
- success, failure and cancellation counts;
- crash count, now recorded from the process-wide UI/background/fatal exception boundary;
- format counts for DXF, STEP, PDF and STL;
- total document count and total export duration;
- coarse document-count and duration bucket counts;
- application version, Inventor year and Windows major family.

Not collected:

- identifiers of any kind;
- paths, names, document data or content;
- exception text or stack traces;
- timestamps or IP addresses;
- error category counts.

### Level 2: Detailed opt-in

Default OFF. Enabled only by an explicit user action.

Adds:

- broad error-category counts: export, verification, cancelled or other.

It does not add identifiers, paths, document data, free-form text, exception details or precise timestamps.

### Disabled

No collection occurs. Existing in-memory aggregates are cleared when the user selects Off.

## 6. Storage, retention and delivery

- Telemetry is held only in process memory.
- Nothing is written to a telemetry file or database.
- Closing the add-in clears the aggregate.
- The user can clear the in-memory aggregate from Settings.
- The default transport is `NullTelemetryTransport`; it performs no network or disk operation.
- No cloud backend, account, API key or paid service is used.
- A future transport may be connected only after legal approval of the receiver, data-processing terms, retention, security and cross-border transfer position.

Email handoff is not considered anonymous because mail headers identify the sender. Public paste services, DNS tunneling and third-party webhooks are also rejected as inappropriate production channels.

## 7. User controls

Settings shows:

- the selected level;
- a plain-language description of collected fields;
- an explicit notice that network delivery is not configured;
- the current in-memory aggregate summary;
- Copy anonymous summary;
- Clear in-memory data;
- Off, Essential anonymous and Detailed opt-in choices.

The user's choice is persisted in the existing local settings file.

## 7A. Local diagnostic logging is separate from telemetry

Local diagnostic logging is a separate, opt-in troubleshooting feature. It is OFF by default, writes only to `%LOCALAPPDATA%\ExpertExport\logs`, retains daily files for seven days and has no network transport. Log entries can contain local paths, document names and exception text, so they are not anonymous telemetry and must not be described using the telemetry anonymity claims above.

When logging is off, no log file is written. A bounded in-memory pre-buffer exists only for the current process and is cleared when the add-in closes. Enabling logging during a session may flush that pre-buffer to the local daily file.

## 7B. Local crash/error reports are separate from telemetry

Local crash/error reports are user-visible troubleshooting artifacts, not anonymous telemetry. They are stored under `%LOCALAPPDATA%\ExpertExport\crash-reports`, are never uploaded automatically and have no network transport.

The report schema is allowlist-based and limited to application version, Inventor year, Windows major family, broad error source/category, active operation, up to 12 fixed recent-action labels, process-termination state and optional screenshot state. It excludes identifiers, paths, names, document content, exception text, stack traces, precise timestamps, email addresses and IP addresses.

Screenshots require an explicit **Add Screenshot** action. They are re-encoded as PNG, metadata is removed, dimensions are bounded and filenames are neutral and timestamped. The dialog provides Continue, Copy Report and Close Application. Copying affects only the local clipboard.

Crash reports may contain a screenshot that the user explicitly chose to capture, so they must not be described as anonymous. Network delivery remains disabled until a separate concrete design and legal approval exist.

## 8. Release decision

| Item | Status |
|---|---|
| In-memory Level 1 aggregate collector | PASS |
| Telemetry default OFF | PASS |
| In-memory Level 2 opt-in collector | PASS |
| Shared runtime telemetry service | PASS |
| Crash-count event source | PASS |
| Closed-set crash category mapping | PASS |
| Transport failure containment | PASS |
| No identifiers, paths, content, exception text or timestamps | PASS |
| User can disable all collection | PASS |
| No disk persistence | PASS |
| Default network transport disabled | PASS |
| Automatic anonymous delivery channel | PENDING |
| Publisher/legal approval of Level 1 without consent | PENDING |
| Receiver, retention and transfer agreements | PENDING |

**Next step:** keep telemetry OFF by default, obtain legal review of the final Level 1 model and approve a concrete free, anonymous receiver/transport before enabling any network delivery. The crash event source is connected, but network delivery remains disabled and no receiver/account/cloud backend exists.

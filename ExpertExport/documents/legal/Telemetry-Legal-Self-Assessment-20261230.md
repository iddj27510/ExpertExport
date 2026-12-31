# Expert Export Telemetry — Legal Self-Assessment Pack

**Date:** 2026-12-30; schema-v4 evidence revision 2026-12-31
**Status:** Temporary schema-v4 receiver verified; Windows build/tests and Inventor 2027 runtime PASS; automatic Essential anonymous owner decision and self-assessment/risk acceptance recorded; qualified legal review and production approval pending
**Scope:** Anonymous aggregate telemetry including startup, feature/option usage, allowlisted option/value counters, Cloudflare Worker + D1 receiver, Windows desktop add-in

> This document is a technical and organizational self-assessment based on public official guidance. It is not legal advice and does not replace a qualified lawyer. Production activation requires a documented owner decision and, where possible, professional legal review.

---

## 1. Executive summary

The current telemetry design is relatively low risk because it sends aggregate export counters rather than raw user events. The implemented extension, counters showing which features, options and closed allowlisted option/value pairs are used, follows the same strict model:

- local aggregation before transmission;
- no user, device, session or persistent identifiers;
- no IP address storage;
- no document names, paths, content or exception text;
- no per-click or per-event timestamps;
- no raw clickstream or event sequence;
- no rare option combinations;
- minimum aggregation threshold before sending, except for startup-only batches;
- short, documented retention;
- clear privacy notice and an easy OFF control.

A hidden, always-on clickstream is **not** recommended. Truly anonymous data may fall outside GDPR, but anonymisation is a high bar and must be assessed against reasonably likely identification means. Pseudonymised data remains personal data.

An “Accept” dialog is not the only possible compliance mechanism. However, removing consent does not remove the need for transparency, data minimisation, purpose limitation and user control. The owner should not assume that “anonymous” automatically makes always-on collection lawful in every jurisdiction.

## 1A. Owner decision recorded 2026-12-30

The Publisher instructed that Essential anonymous telemetry must be ON by default for new installations, while an existing Off choice remains Off. The first-run window must show a privacy notice, Off must remain easy to reach, and Detailed opt-in must remain explicit. The purpose is to collect anonymous startup and aggregate product-usage counters without requiring a click.

The Publisher accepts the technical/organizational risk assessment in this document. This is not legal advice and is not a qualified legal opinion. The legal basis for the relevant markets, the final privacy notice and production release approval remain pending.

See `documents/legal/Telemetry-EssentialAnonymous-Decision-20261230.md`.

---

## 2. Official sources reviewed

### European Union / GDPR

1. **GDPR official text**
   https://eur-lex.europa.eu/eli/reg/2016/679/oj/eng
   Relevant provisions: Recital 26; Articles 4(1), 4(11), 5, 6, 7, 13, 14, 25, 28, 30 and 35.

2. **EDPB Guidelines 01/2025 on Pseudonymisation**
   https://www.edpb.europa.eu/public-consultations/guidelines-012025-on-pseudonymisation_ro
   Key point: pseudonymised data remains personal data. Pseudonymisation is a safeguard, not anonymisation.

3. **European Data Protection Board — anonymisation and pseudonymisation materials**
   https://www.edpb.europa.eu/

### United Kingdom

4. **ICO — Anonymisation**
   https://ico.org.uk/for-organisations/uk-gdpr-guidance-and-resources/data-sharing/anonymisation/introduction-to-anonymisation/

5. **ICO — Cookies and similar technologies / PECR**
   https://ico.org.uk/for-organisations/direct-marketing-and-privacy-and-electronic-communications/guide-to-pecr/cookies-and-similar-technologies/

### Serbia

6. **Law on Personal Data Protection — official legal portal**
   https://www.pravno-informacioni-sistem.rs/SlGlasnikPortal/eli/rep/sgrs/skupstina/zakon/2018/87/13/reg

7. **Commissioner for Information of Public Importance and Personal Data Protection**
   https://poverenik.rs/

### Autodesk Marketplace

8. **Autodesk Marketplace getting started guide**
   https://aps.autodesk.com/marketplace/getting-started
   Key requirement: every app must link to its privacy policy in the app description and within the app itself.

9. **Design and Make Marketplace Product Guidelines**
   https://apps.autodesk.com/Publisher/ProductGuidelines
   Key point: publishers are responsible for privacy and legal compliance; misuse or undisclosed collection of customer data is prohibited.

10. **Autodesk Marketplace Publisher Agreement**
    https://apps.autodesk.com/en/Publisher/TermsAndConditions

### Cloudflare

11. **Cloudflare Data Processing Addendum**
    https://www.cloudflare.com/cloudflare-customer-dpa/

12. **Cloudflare GDPR FAQs**
    https://www.cloudflare.com/trust-hub/gdpr/

13. **Cloudflare D1 jurisdiction / data localization documentation**
    https://developers.cloudflare.com/changelog/post/2025-11-05-d1-jurisdiction/

---

## 3. Key legal and regulatory findings

### 3.1 Anonymous data is outside GDPR only if it is truly anonymous

GDPR Recital 26 and Article 4(1) focus on whether a person is identified or identifiable by means reasonably likely to be used. Removing names is not enough.

Data may remain identifiable through:

- IP addresses;
- device or session identifiers;
- precise timestamps;
- rare combinations of options;
- document metadata;
- location or organisation-specific patterns;
- linkability with other datasets.

**Implication for Expert Export:** do not describe the system as “anonymous” unless the final schema and transmission path support that claim.

### 3.2 Pseudonymisation is not anonymisation

Replacing a user ID with a random ID, hashing an identifier, or using a session token does not make data anonymous. EDPB guidance treats pseudonymised data as personal data.

**Implication:** do not introduce anonymous-looking IDs, session IDs or hashes to solve offline aggregation.

### 3.3 Aggregation helps but is not automatically anonymous

Aggregate counters reduce risk, but rare values and small groups can still reveal behaviour. A count of one for a highly specific option may be linkable to a single user or organisation.

**Recommended safeguards:**

- minimum batch size, currently 10 events;
- avoid cross-tab combinations;
- avoid per-event timestamps;
- use coarse buckets;
- suppress or delay very small aggregates where practical;
- do not store raw events.

### 3.4 Consent must be real

Where consent is used, GDPR Article 7 requires it to be freely given, specific, informed and unambiguous. A pre-ticked box, continued use, or silence is not valid consent.

**Implication:** if the owner chooses a consent-based model, the control must default to OFF and require an affirmative action.

### 3.5 Legitimate interest is not a shortcut for behavioural tracking

Legitimate interest under Article 6(1)(f) requires a documented balancing test and a right to object. It may be arguable for strictly necessary product security or reliability data, but it is weaker for detailed behavioural analytics.

**Implication:** do not rely on legitimate interest for a hidden clickstream without a formal assessment.

### 3.6 Transparency still matters

Even where consent is not the legal basis, users should receive clear information about:

- what is collected;
- why it is collected;
- whether it leaves the device;
- who processes it;
- how long it is retained;
- how to disable it.

**Implication:** an “Accept” dialog may be avoided, but a privacy notice and OFF control should remain.

### 3.7 Autodesk requires a privacy policy

Autodesk Marketplace guidance requires a privacy policy link in the app description and inside the app. Product guidelines prohibit undisclosed or misleading data practices.

**Implication:** Expert Export must publish and link a privacy policy before production telemetry activation.

### 3.8 Cloudflare is a processor/subprocessor depending on the service

Cloudflare’s DPA and SCCs should be reviewed and retained with the project records. D1 jurisdiction settings should be documented if EU/EEA data localisation is relevant.

**Implication:** record the Cloudflare DPA version, D1 region/jurisdiction, retention settings and deletion procedure.

---

## 4. Risk assessment of possible data models

| Model | Risk | Recommendation |
|---|---|---|
| Aggregate export success/failure counts | Low | Acceptable with notice and OFF |
| Aggregate format counts | Low | Acceptable with notice and OFF |
| Coarse duration/document-count buckets | Low | Acceptable with notice and OFF |
| Aggregate feature-used counters | Low–medium | Acceptable if no identifiers, no sequence, no rare combinations |
| Aggregate option-enabled/used counters | Medium | Acceptable only with strict minimisation and transparency |
| Raw clickstream | High | Do not implement |
| Per-click timestamps | High | Do not implement |
| Session/device/user IDs | High | Do not implement |
| IP address storage | High | Do not implement |
| Document names, paths or content | Very high | Never implement |
| Option combinations per user/session | High | Do not implement |
| Hidden always-on collection with no notice | Very high | Do not implement |

---

## 5. Recommended product model

### 5.1 Data collected

Only aggregate counters such as:

```text
feature.pdf_export.used
feature.step_export.used
feature.dxf_export.used
feature.auto_collect.enabled
feature.dry_run.used
feature.batch_rename.used
feature.project_scope.cancelled
option.zip_compression.selected
option.output_layout.selected
option.unit_override.used
```

Counters must be local and aggregated before transmission.

### 5.2 Data not collected

- click sequence;
- raw UI events;
- user/device/session IDs;
- IP address storage;
- document names, paths or content;
- exception text;
- keystrokes;
- screenshots or screen recordings;
- per-event timestamps;
- option combinations tied to a user or session.

### 5.3 User controls

- main telemetry OFF stops all collection and transmission;
- clear local aggregate data;
- visible privacy notice in About/Privacy;
- privacy policy link in the app and Marketplace description.

### 5.4 Transmission and retention

- HTTPS only;
- minimum 10 events per batch;
- daily or periodic aggregate transmission;
- no raw batch retention in D1;
- D1 daily aggregate retention, currently 90 days;
- documented deletion procedure.

---

## 6. Draft privacy notice

> **Anonymous product statistics**
> Expert Export collects anonymous, aggregate counts of feature and option usage to help improve the product. It does not collect or store document names, file paths, document content, user IDs, device IDs, session IDs, IP addresses, click sequences or per-event timestamps. Counters are aggregated locally and sent periodically over HTTPS to our Cloudflare Worker and stored in Cloudflare D1 as daily totals. Data is retained for up to 90 days. You can disable collection and clear local data at any time in Privacy and telemetry.

This text must be reviewed against the final implementation before publication.

---

## 7. Pre-production checklist

- [ ] Final telemetry schema approved and versioned.
- [ ] No identifiers or linkable fields in schema.
- [ ] No raw clickstream or per-event timestamps.
- [ ] No document names, paths, content or exception text.
- [ ] Local aggregation and minimum threshold verified.
- [ ] OFF clears local data and stops transmission.
- [ ] Privacy notice published in app and Marketplace description.
- [ ] Privacy policy URL published.
- [ ] Cloudflare DPA and SCC records saved.
- [ ] D1 jurisdiction and retention documented.
- [ ] DPIA screening completed.
- [ ] Legitimate interest assessment completed if that basis is used.
- [ ] Autodesk publisher guidelines reviewed.
- [ ] Serbian and EU/UK user implications reviewed.
- [ ] Production endpoint smoke test passed.
- [ ] Windows/Inventor offline/online runtime test passed.
- [ ] Owner approval recorded.
- [ ] Release approval recorded.

---

## 8. Decision record template

**Decision date:**
**Decision owner:**
**Model approved:**
**Legal basis or anonymity rationale:**
**Privacy notice version:**
**Retention:**
**Cloudflare DPA version:**
**D1 jurisdiction:**
**Autodesk compliance checked:**
**Professional legal review:** yes / no
**Production activation approved:** yes / no
**Notes:**

---

## 9. Current conclusion

The safest free path is to keep the current strict aggregate model, add only coarse feature/option counters, publish a clear privacy notice, keep an OFF control, and avoid raw clickstream data entirely.

A no-“Accept” flow may be technically and legally defensible for truly anonymous aggregate statistics in some contexts, but it is not guaranteed across all jurisdictions. The owner should document the assessment and seek professional review before enabling collection for all users.

---

## 10. Engineering and deployment evidence — 2026-12-31

- Schema version 4 implemented as a `REBUILT_CANDIDATE` because the original artifacts were not found.
- Schema version 4 adds 23 closed option/value allowlists and aggregate `usage.optionValueCounts`; 60 feature counters and 24 option counters remain.
- Free-form option values, raw clickstream, identifiers, paths, document data, exception text and per-event timestamps are not collected.
- Durable local aggregate state, restart recovery, partial-send subtraction and OFF clear are implemented.
- Windows build and automated tests passed at `2026-12-31T03:46:07Z`; Engine `1089/1089`; UI `195 passed / 7 skipped / 0 failed`; Worker test command PASS. Full-solution format remains pre-existing debt accepted by the user.
- Inventor 2027 schema-v4 runtime passed at `2026-12-31T03:47:51Z`; six allowlisted option values persisted across restart; privacy, allowlist and restoration checks passed; transport was `NullTelemetryTransport`.
- Temporary Cloudflare Worker/D1 schema-v4 receiver deployed and verified at `2026-12-31T03:55:18Z`.
- D1 migration and `telemetry_option_values` table: PASS.
- First and duplicate schema-v4 writes: HTTP `204 / 204`.
- D1 synthetic totals: `event_count = 10`, `option_value_count = 2`, `start_count = 1`.
- Idempotency and synthetic data cleanup: PASS.
- Production client network delivery remains DISABLED.
- Custom domain `telemetry.expert-export.com` is not configured.
- Inventor 2022-2026 and Vault Client Basic runtime remain PENDING_NOT_RUN.
- Qualified legal approval for the relevant markets, final privacy notice publication, production endpoint decision and release approval remain PENDING.

Canonical engineering record: `documents/Telemetry-SchemaV4-Current-20261231.md`.

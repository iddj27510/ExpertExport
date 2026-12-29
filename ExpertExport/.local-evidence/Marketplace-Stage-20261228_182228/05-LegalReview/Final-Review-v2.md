# Expert Export v0.8.16 — Final Publisher / Legal / Media Review v2

Review date: 2026-12-29  
Scope: Autodesk Design and Make Marketplace / Inventor 2027 AppBundle candidate  
Source HEAD: `bcc24b4dbb12cd35356d93a76a664740bd3ad946`  
Inner bundle SHA256: `6AC40C964D6A4A4C2DE9DDB055BACC008BCAF8861B0C248B413FEA32DA2AF3FD`  
Outer submission SHA256: `9DEEC74A54B48C34CBE7D2EBD998EF3DBF9DEBD969C1FE31D28D8C14D82AD2DC`

## Executive result

```text
PUBLISHER_REVIEW=FAIL_OPEN_GATES
LEGAL_REVIEW=BLOCKED
MEDIA_REVIEW=BLOCKED
TECHNICAL_REVIEW=OPEN_GATES
FINAL_REVIEW=FAIL_OPEN_GATES
MARKETPLACE_SUBMISSION=NOT_APPROVED
PRODUCTION_READINESS=FAIL
```

Ovo više nije samo pitanje nepopunjenih checklista. Dokumenti su sada pročitani i postoje konkretne P0 greške:

1. Javni EULA i Privacy URL su živi, ali prikazuju staru v0.6.0 verziju, ne current draft.
2. EULA ne sadrži sve obavezne klauzule iz Autodesk Publisher Agreement-a za Custom End User Agreement.
3. Privacy Policy tekst/link nije dostupan iz aplikacije na način koji zahteva Publisher Agreement.
4. Third-Party Notices su stale i sadrže samo pointer, ne kompletne notice-e za distribuciju.
5. Listing ima mojibake i zastarelu Apprentice tvrdnju.
6. Help je stale v0.8.15 i nema install/unsigned/EULA/Privacy/support uputstva.
7. Media assets i dalje nisu napravljeni.
8. Pravi Autodesk AppBundle installer i finalni binary vulnerability scan nisu dokazani.

## 1. Evidence reviewed

| Document | SHA256 | Result |
|---|---|---|
| `documents/legal/EULA.md` | `E67012D0F0FFA987C126BF4ABFFB6C4FB3A14EF1333CBC5122B7975153A77CFD` | Reviewed |
| `documents/legal/Privacy-Policy.md` | `8F709C4547734DC6A0F8467CCBF9A8508006CB44FF8E2A645C04AB03C1696D76` | Reviewed |
| `documents/legal/Third-Party-Notices.md` | `117F72CB01840A136EE0A75BBAE3D383A3A4C2357FF844034B10B09669BF8491` | Reviewed |
| `documents/legal/Telemetry-Privacy-Analysis.md` | `6F6ABBCC3BEF15883649FA5ED3E1D584424E9C5839CF26EB18376F985D59BBE6` | Reviewed |
| `documents/marketplace/v1.0.0/Listing-Draft.md` | `420CDA1E29F3EB9562ACBEF79ACB55B490270864622B7007C9375B45FD7540C0` | Reviewed |
| `documents/marketplace/v1.0.0/Media-Checklist.md` | `D514674D00DC8A9D1FEC835C7EB000FC22C4320B91C7A573ACDCE7F2507FCC4C` | Reviewed |
| `documents/marketplace/v1.0.0/Publisher-Corner-Field-Map.md` | `853955CA6DD0297D57E023B849AA8CF4A4BBD03656AD6A79FFB771DAD8DE6FEF` | Superseded |
| `documents/product/help/index.html` | `71F5FCA479FEC993FF0087F8311C9DF42A831C5DCA9E57793A445539193349AF` | Reviewed |
| `documents/releases/v0.3.1/marketplace/ExpertExport-Icon.svg` | `92C390EEE7F0D08C3F3B9FC802FD38B24C118B4C9DE1C212B2A55FFD489BED12` | Archived candidate only |
| `documents/releases/v0.3.1/marketplace/Quick-Start.md` | `35EFA15EF7648E9707524769020EEFB0CA4D99007D17A593E0346DC7992853F0` | Archived/stale |
| `documents/Release-Info.txt` | `DBE4FD42A17556E4C12904D297A92A6059700E7587D45BC32D54106C72F0329A` | Reviewed |
| `documents/testing/Runtime-Test-Status.txt` | `69BF4580E58A8A00AA002113F2CE2D15B52A7579EE0D608FB8B062F11715CAE6` | Reviewed |

Public URL check on 2026-12-29:

| URL | HTTP | SHA256 | Finding |
|---|---:|---|---|
| `https://iddj27510.github.io/ExpertExport-Public/eula.html` | 200 | `81679A72E12EA35D893DB6DA8B4ACAD20016CA88E3DCAAB75593AEF4EAD91E32` | Stale v0.6.0 content; effective 2026-12-16 |
| `https://iddj27510.github.io/ExpertExport-Public/privacy.html` | 200 | `46D81910706CFC03671D4D31CEAEA0AD4A6195E1EE2720F006D252DAD4176A00` | Stale v0.6.0 content; effective 2026-12-16 |

## 2. PASS

- Product identity, purpose and Free/Pro commercial model are clear.
- Inventor 2027 runtime smoke passed for the current bundle payload.
- Registry-free `.addin` mechanism is used.
- Ribbon/UI workflow, Free edition, Project scope select/preview/cancel and rollback passed.
- AppBundle structure and hashes are verified.
- Unsigned status is explicitly disclosed in release evidence.
- EULA and Privacy Policy are substantive drafts, not empty placeholders.
- Telemetry is OFF by default and network delivery is disabled.
- Local logging, crash reports, history and feedback are described in reasonable detail.
- Media checklist correctly marks all assets as NOT PROVIDED.
- Publisher-Corner Field Map is correctly marked SUPERSEDED / NOT CURRENT.

## 3. P0 legal blockers

### 3.1 Public EULA and Privacy Policy do not match current drafts

The public pages are live but stale. They describe version 0.6.0, effective 2026-12-16, while the current drafts are for v0.8.16 and have no effective date.

**Required:** publish the final approved versions at the exact URLs used in the listing and app, then verify HTTP 200 and content hash.

### 3.2 EULA is missing mandatory Autodesk Custom EULA terms

Autodesk Publisher Agreement, last updated 2026-05-03, section 4.3 requires a Custom End User Agreement to include terms no less protective than the Standard End User Agreement, including:

| Required term | Current EULA | Status |
|---|---|---|
| Relationship acknowledgement: agreement only between publisher and end user; publisher solely responsible; use governed only by EULA | Partial Autodesk disclaimer, but not the full required acknowledgement | **MISSING/PARTIAL** |
| Warranty: Autodesk Parties have no warranty obligation; publisher solely responsible for warranties | Only publisher disclaimer; no Autodesk no-warranty statement | **MISSING** |
| Claims: publisher responsible for product liability, legal compliance, privacy/security and third-party IP claims | Not stated as required | **MISSING** |
| Age: app not directed to under-18s; end user represents majority and capacity | Missing | **MISSING** |
| Autodesk Parties are third-party beneficiaries with enforcement rights | Missing | **MISSING** |
| Publisher name, address, email and contact | Present | **PASS** |

**Required:** add the missing clauses and obtain qualified legal review. This is a submission blocker, not a wording preference.

### 3.3 Privacy Policy access inside the app is not compliant yet

Publisher Agreement section 5.1 requires both a link and the text of the privacy policy from a readily accessible location inside the app.

Current help page has a short privacy summary but:

- no link to the Privacy Policy;
- no full Privacy Policy text;
- no EULA link;
- no support contact in the privacy section.

**Required:** add a clearly visible Legal/Privacy section in the app Help or Settings with links and full accessible text.

### 3.4 Machine-bound licence data is not clearly disclosed

Privacy Policy says the runtime “does not collect account or licence data” while also saying Pro uses a signed machine-bound licence file. That is ambiguous.

**Required:** explicitly describe:

- licence file processing and local storage;
- machine identifier derivation and use;
- validation results and status;
- retention and deletion;
- reinstall/device replacement/transfer behaviour;
- that no network activation occurs.

### 3.5 Effective date and legal approval are pending

Both documents state:

- publisher approved 2026-12-28;
- legal review not recorded;
- attorney review not performed;
- effective date pending.

**Required:** qualified legal review, final approval and effective date before publication.

### 3.6 Payment, tax and refund setup is not verified

Publisher Agreement sections 3.1–3.5 require a valid payment account, price compliance, tax handling and publisher-managed refunds.

**Required:** confirm PayPal/payment processor account, 45 USD price, tax settings and refund workflow.

## 4. P0 third-party and security blockers

### 4.1 Third-Party Notices are stale and incomplete for distribution

Current `Third-Party-Notices.md`:

- contains duplicate v0.8.15 release-truth blocks;
- says current release is v0.8.15;
- points to other files instead of including the notices;
- does not prove the shipped AppBundle contains the required licence texts.

**Required:**

- update to v0.8.16/current HEAD;
- remove duplicate/stale blocks;
- include complete third-party notices and licence texts in the download package or quick-start documentation;
- verify all bundled DLLs and native assets against the inventory;
- confirm no copyleft terms contaminate Autodesk assets.

### 4.2 Final binary vulnerability scan is not documented

Publisher Agreement section 5.2(b) requires all binary files to be scanned and deemed free of critical vulnerabilities before delivery.

Current evidence has local security audit and static checks, but no final scan of the exact AppBundle binaries.

**Required:** scan the final bundle payload, save the report and record hashes. VirusTotal may be used as supporting evidence, but the requirement is not satisfied by an unrecorded local assertion.

## 5. Publisher/listing blockers

### 5.1 Listing draft defects

Current `Listing-Draft.md` has:

- mojibake `ÔÇö` in title and headings;
- stale Apprentice install/repair assistant claim;
- no unsigned/SmartScreen warning;
- no EULA, Privacy or support links;
- no version/system requirements section;
- no Autodesk independence/trademark disclaimer;
- no verification-limit statement;
- status “publisher approved” while legal/media/technical gates remain open.

**Required:** replace with the recommended listing draft supplied with this review.

### 5.2 Help page is stale

Current `documents/product/help/index.html`:

- visible baseline is v0.8.15;
- release-truth comments are v0.8.15;
- evidence section cites v0.8.13 runtime;
- no AppBundle install instructions;
- no Pro activation instructions;
- no unsigned warning;
- no EULA/Privacy links or full text;
- no support contact;
- Windows 10 wording conflicts with current `OUT_OF_TARGET` status.

**Required:** update to v0.8.16/current HEAD and add installation, licensing, legal, privacy, support and unsigned-warning sections.

### 5.3 Release truth documents contain internal drift

`Release-Info.txt` and `Runtime-Test-Status.txt` contain multiple historical/current blocks with conflicting HEADs, worktree states, test counts and security statuses.

This does not invalidate the runtime evidence, but it is unsafe as a Marketplace source of truth.

**Required:** produce one clean current submission summary and keep historical blocks clearly separated.

## 6. Media blockers

Current media checklist correctly reports:

- icon NOT PROVIDED;
- main panel screenshot NOT PROVIDED;
- export screenshot NOT PROVIDED;
- verification screenshot NOT PROVIDED;
- Pro queue/CLI screenshot NOT PROVIDED;
- settings/privacy screenshot NOT PROVIDED;
- video OPTIONAL, NOT PROVIDED.

An archived v0.3.1 SVG icon exists, but it is only a candidate. It has not been checked against the current Autodesk icon specification or exported to the required delivery format.

**Required:**

- verify current Autodesk icon specifications;
- produce final icon in the required format;
- capture screenshots from the final Inventor 2027 build;
- remove personal paths/usernames/customer data;
- label Pro-only features clearly;
- do not imply Autodesk endorsement;
- obtain publisher/legal approval for every asset.

## 7. Technical Marketplace blockers

1. **Real AppBundle installer test**
   - Runtime smoke used the guarded harness and manual plugin deployment.
   - The Autodesk AppBundle installer itself has not been proven to install, register and load the add-in without manual steps.
   - Required: clean Windows 11 / Inventor 2027 install → launch → export → verify → uninstall.

2. **Windows support statement**
   - Autodesk Inventor 2027 release notes state Windows 10 and Windows 11 support.
   - Another Autodesk system-requirements page lists Windows 11 only.
   - Marketplace guidance requires all Inventor-supported Windows versions.
   - Required: Windows 10 test or written Autodesk confirmation that Windows 11-only listing is acceptable.

3. **Bundle documentation payload**
   - Current AppBundle evidence does not show EULA, Privacy Policy, full third-party notices or quick-start/help inside the download.
   - Required: include them in the bundle or in the Autodesk-generated quick-start download, and verify the final package.

4. **Installer behaviour**
   - Verify elevation, demand-load settings, clean uninstall and no manual registration.

5. **Final artifact freshness**
   - Any bundle content change requires rebuild, re-normalization, new SHA256 and updated outer submission ZIP.

## 8. Mandatory correction order

### P0 — before any Marketplace submission

1. Add missing Autodesk-required EULA clauses.
2. Complete legal review and set effective dates.
3. Publish matching final EULA and Privacy Policy at the public URLs.
4. Add Privacy Policy link and full text inside the app.
5. Clarify machine-bound licence data processing.
6. Replace stale Third-Party Notices with complete current notices.
7. Scan final binaries and record critical-vulnerability results.
8. Test the real Autodesk AppBundle installer on a clean host.
9. Resolve Windows 10 vs Windows 11 support.
10. Produce final Marketplace icon and screenshots.
11. Replace listing and help with current v0.8.16 content.
12. Rebuild bundle and outer submission ZIP after all content changes.

### P1 — before publisher sign-off

1. Confirm payment/tax/refund setup.
2. Confirm support channel and response policy.
3. Confirm publisher legal identity consistency.
4. Confirm language submissions.
5. Clean current release truth documents.
6. Verify all public links and hashes.
7. Obtain final explicit publisher approval.

## 9. Official references

- Autodesk Publisher Agreement, updated 2026-05-03: https://apps.autodesk.com/Content/pdf/Publisher.pdf
- Inventor publishing guidelines: https://aps.autodesk.com/marketplace/publisher-center/inventor-publisher-guidelines
- Marketplace getting started: https://aps.autodesk.com/marketplace/getting-started
- Marketplace Publisher Center: https://aps.autodesk.com/marketplace/publisher-center
- Marketplace product guidelines: https://apps.autodesk.com/Publisher/ProductGuidelines
- Inventor 2027 installation requirements: https://help.autodesk.com/cloudhelp/2027/ENU/Inventor-ReleaseNotes/files/release_notes/Inventor_ReleaseNotes_release_notes_install_requirements_html.html
- Inventor 2027 system requirements: https://www.autodesk.com/support/technical/article/caas/sfdcarticles/sfdcarticles/System-requirements-for-Autodesk-Inventor-2027.html

## Final disposition

```text
FINAL_REVIEW=FAIL_OPEN_GATES
PUBLISHER_REVIEW=FAIL_OPEN_GATES
LEGAL_REVIEW=BLOCKED
MEDIA_REVIEW=BLOCKED
TECHNICAL_REVIEW=OPEN_GATES
MARKETPLACE_SUBMISSION=NOT_APPROVED
PRODUCTION_READINESS=FAIL
NEXT=Close P0 legal, third-party, binary-scan, installer, Windows and media gates
```

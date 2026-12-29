# Expert Export — Marketplace Readiness Audit

Updated: 2026-12-16
Current release: v0.6.0
Submission state: LOCAL BUNDLE READY; AUTODESK SUBMISSION NOT PERFORMED

## Decision
- Keep v0.6.0 Free-only.
- Do not advertise Pro, paid plans, licence activation or subscription features.
- Do not claim Inventor 2022-2026 or Windows 10 runtime support.
- Retain the unsigned-installer disclosure.

## Gate matrix

| Gate | Status | Evidence |
|---|---|---|
| Product identity and independence | PASS | Listing and public product page |
| Free-only listing | PASS | Publisher decision recorded 2026-12-16 |
| EULA | PASS | Public URL HTTP 200; effective 2026-12-16 |
| Privacy Policy | PASS | Public URL HTTP 200; effective 2026-12-16 |
| In-app Privacy window | PASS | Privacy Settings UI and screenshot |
| Support contact and troubleshooting | PASS | Public support page and listing |
| Release notes | PASS | Public release-notes page |
| Screenshots | PASS | Human visual review closed |
| Icon | PASS | 1024x1024 and 512x512 assets |
| Unsigned installer disclosure | PASS | Listing warning retained |
| Autodesk unsigned acceptance | PASS | APS Support request 36147 |
| Installer and bundle hashes | PASS | Current rebuild and submission bundle |
| Runtime wording | PASS | Inventor 2027 / Windows 11 verified; older targets not verified |
| Publisher Center form | MANUAL PENDING | Requires signed-in browser review |
| Autodesk submission | NOT PERFORMED | Requires final publisher approval |
| v1.0.0 compatibility | NOT VERIFIED | Full VM-01..VM-18 matrix and Windows 10 evidence missing |
| GitHub Actions/CodeQL | NOT RUN | Billing/spending-limit failure |

## Current package hashes
- MSI: `74545EC3FCDE8B866B99DB6913DB5476DFB7190FC74F9E6E5C4130DF7F4E599C`
- EXE: `EC5E690E836DE843842F69AB1A9C083D6E6370DB8ECA6424FEB12105CEBEDE14`
- Release ZIP: `82DB583B46956872D594CAA2649492D5419EC423747A3EE8B5CB7CADE3338DF9`
- Autodesk bundle: `FE3A2EE04CB1FF31A23C2A35B15E79AF668912D2D1D113876D657DB707C43977`
- Submission bundle: `D629CCA44C84E35D5C06042F1D9F9C203707EBB08DA3446D9EA4BBB4A0606725`

## Submission rule
The local bundle is ready for manual Publisher Center review. Do not submit until the publisher reviews the live form and gives final approval.


MARKETPLACE_UPDATE_20261216
Local QA and listing drafts are complete, but the product is not submission-ready.
Open gates: external VM compatibility, manual accessibility, code signing, real App ID, live entitlement tests and legal approval.
See documents/marketplace/v1.0.0/Submission-Checklist.md.

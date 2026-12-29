HISTORICAL PUBLISHED RELEASE REPORT. Current Marketplace and QA status is in documents/ExpertExport-Status.txt and documents/testing/V1.0.0-QA-and-Compatibility-Status.md.

# Expert Export v0.6.0 — Consolidated Release Report

**Report date:** 2026-12-16
**Release:** `v0.6.0`
**Release commit:** `685b0760c5a7d023be3ba1aaa7228bd670424289`
**Post-release docs commit:** `2abd91a6d6ee31a75e34bcad51e3e86078871f0c`
**Release URL:** https://github.com/iddj27510/Expert-Export/releases/tag/v0.6.0
**Marketplace:** NOT SUBMITTED

## 1. Result

`v0.6.0` was built, tested, packaged, lifecycle-tested and published manually from locally verified assets. The published GitHub asset digests match the canonical SHA-256 values. Original Inventor deployment and settings were restored after installer testing.

GitHub Actions and CodeQL did not run because GitHub billing/spending-limit failure prevented jobs from starting. This is recorded as NOT RUN, not PASS.

## 2. Source gates

| Gate | Result |
|---|---|
| Version consistency | PASS — 0.6.0 |
| Release build | PASS — 0 warnings / 0 errors |
| Unit tests | PASS — 266/266 |
| CI static | PASS locally |
| CI security | PASS locally |
| Docs gate | PASS locally |
| Git diff check | PASS |
| GitHub Actions / CodeQL | NOT RUN — billing/spending-limit failure |

## 3. Runtime evidence

| Test | Environment | Result |
|---|---|---|
| DXF Phase 4 | Inventor 2027 / Windows 11 | PASS |
| STEP AP214 | Inventor 2027 / Windows 11 | PASS |
| Batch Queue / Watch Folder | Inventor 2027 / Windows 11 | PASS |
| Deterministic cancel | Inventor 2027 / Windows 11 | PASS |
| Inventor 2022–2026 | Not available | NOT VERIFIED |
| Windows 10 | Not available | NOT VERIFIED |

Build success is not runtime compatibility proof.

## 4. Package evidence

| Asset | Bytes | SHA-256 |
|---|---:|---|
| `ExpertExport-Release-0.6.0.zip` | 38,148,078 | `82DB583B46956872D594CAA2649492D5419EC423747A3EE8B5CB7CADE3338DF9` |
| `ExpertExport-Setup-0.6.0.exe` | 24,556,235 | `EC5E690E836DE843842F69AB1A9C083D6E6370DB8ECA6424FEB12105CEBEDE14` |
| `ExpertExport-Setup-0.6.0.msi` | 19,401,665 | `74545EC3FCDE8B866B99DB6913DB5476DFB7190FC74F9E6E5C4130DF7F4E599C` |

Additional checks:

- ZIP integrity: PASS
- ZIP entries: 285
- EXE product version: 0.6.0
- `SHA256SUMS.txt`: PASS
- `EXPECTED.json`: PASS
- EXE signature: NotSigned
- MSI signature: NotSigned
- GitHub published digests: MATCH

## 5. Installer lifecycle

- MSI `0.5.0 -> 0.6.0` upgrade: PASS
- MSI repair: PASS
- MSI uninstall: PASS
- EXE fresh install: PASS
- EXE reinstall: PASS
- EXE uninstall: PASS
- Settings preservation: PASS
- Clean uninstall: PASS
- Original deployment restore: PASS
- Original settings restore: PASS

## 6. Publication

- Annotated tag: `v0.6.0`
- Branch and tag pushed: PASS
- GitHub Release created manually: PASS
- Published assets: 9
- Published at: 2026-12-15 19:41:03
- Published digests match canonical hashes: PASS
- Existing tags/assets were not modified.

## 7. Marketplace preparation

Prepared locally on 2026-12-16:

- Updated Marketplace readiness audit.
- Free-only listing copy and metadata.
- Release notes, support text and troubleshooting.
- Screenshot/icon plan.
- Submission checklist.
- Final v1.0.0 roadmap.
- Final EULA and Privacy Policy, publisher approval record and effective date 2026-12-16.
- Public legal/support GitHub Pages site with verified anonymous URLs.

Marketplace media, legal approval, effective dates, unsigned-installer acceptance and the local submission bundle are closed. Submission remains blocked only by live Publisher Center review, explicit publisher approval and manual submission.

## 8. Known limitations

- Inventor 2022–2026 and Windows 10 are not runtime-verified.
- Installers are unsigned.
- Structural DXF verification is not geometric verification.
- GitHub Actions/CodeQL were blocked by account billing.
- Attorney review has not been performed.
- Pro licensing is not complete and is not advertised.

## 9. Next actions

1. Complete Publisher Settings.
2. Review the live Publisher Center form without submitting.
3. Obtain explicit publisher approval.
4. Submit manually through Autodesk Publisher Center.
5. Record the Autodesk confirmation ID.
6. Keep v1.0.0 compatibility claims evidence-based.

<!-- SUBMISSION_BUNDLE_RELEASE_V06 -->
## Submission bundle readiness — 2026-12-16

- Status: **READY FOR LIVE PUBLISHER CENTER REVIEW; NOT SUBMITTED**
- Autodesk bundle ZIP SHA256: `FE3A2EE04CB1FF31A23C2A35B15E79AF668912D2D1D113876D657DB707C43977`
- Media ZIP SHA256: `4193F3833B043AF6A10A6A12FC9E30DEE7DEBA13FF7E7D74B14FD117881E9A84`
- Bundle runtime, legal, public legal pages, unsigned acceptance, media, hashes and docs gate: **PASS**
- `SUBMISSION_READY: YES`
- Remaining: Publisher Settings, live form review, explicit approval, manual submission and confirmation ID.
<!-- /SUBMISSION_BUNDLE_RELEASE_V06 -->

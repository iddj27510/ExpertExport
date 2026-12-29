# Expert Export v0.8.14 — Publication

Date: 2026-12-24
Result: **PASS**
Tag: `v0.8.14`
Release commit: `2d2766a55aded9f113857fa27e5d63416dbc6684`
Release URL: https://github.com/iddj27510/Expert-Export/releases/tag/v0.8.14

## Published assets

| Asset | Bytes | SHA256 |
|---|---:|---|
| `ExpertExport-Release-0.8.14.zip` | 40651234 | `166D3C466ADAC47D469DF7C6A5C9F972101192270C7CAED3A66BB6F14EBD771F` |
| `ExpertExport-Setup-0.8.14.exe` | 25033640 | `A93E49EC42A1FB14E5631854EF77FAB17786067C9D0BF7D5F826D5F3EEB4DB64` |
| `ExpertExport-Setup-0.8.14.msi` | 20574208 | `5A86F28655294EF837C50682F6000D77023F8EE4C0E871A896312FD17598273B` |

## Verification

- Commit and push: PASS.
- Annotated tag `v0.8.14`: PASS.
- GitHub prerelease creation: PASS.
- ZIP, EXE and MSI upload: PASS.
- SHA256SUMS, EXPECTED.json and release notes upload: PASS.
- Remote asset hash verification: PASS.
- Security evidence asset upload: PASS.
- Marketplace submission: NOT PERFORMED.

## Evidence

- Local publication report: `D:\www\ExpertExport-V0814-Git-Release-20261224_081001.txt`.
- Installer evidence: `documents/releases/v0.8.14/Installer-Evidence-20261224.md`.
- Security audit: `documents/releases/v0.8.14/Security-Audit-20261224.md`.
- Release evidence: `documents/testing/v0.8.14-Release-Evidence-20261224.md`.

## Limitations

- GitHub Actions did not run because of the account billing/spending-limit blocker; publication was performed manually from locally verified assets.
- Production signing, VirusTotal and SmartScreen reputation remain OPEN.
- Existing tags, releases and published assets remain immutable.

<!-- BEGIN EXPORTEXPORT_RUNTIME_UI_20261224 -->
## Runtime UI smoke update - 2026-12-24

Status: UI_SMOKE=FAIL at test-harness window discovery; product window confirmed visible.

- Version: 0.8.14; deployed MainAddIn SHA256: AB4CF0D2DB57A62C600467E75771A0073B08C647BF6A2212C2214542EFFAA80D.
- Windows/Inventor 2027 activation: PASS; all four Expert Export modules loaded.
- UI tests: PASS; 148 executed, 148 passed, 0 failed.
- Apprentice assistant UI smoke: FAIL at UIA top-level window discovery.
- Win32 window probe: PASS; Expert Export 0.8.14 exists, visible=True, enabled=True, HWND=5638088.
- Root cause: the UIA root enumeration omitted the Inventor-owned WPF window; product window creation succeeded.
- Apprentice V1 boundary: PASS; Apprentice COM remains disabled.
- Next step: add a Win32 top-level window fallback to scripts/lib/InventorUiAutomation.psm1 and rerun the smoke.
- This commit does not push, tag, publish a release, publish an installer or submit to Marketplace.
<!-- END EXPORTEXPORT_RUNTIME_UI_20261224 -->

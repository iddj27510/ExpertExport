# Expert Export v0.8.14 — Installer Evidence

Date: 2026-12-24
Result: PASS
Scope: ZIP, EXE and MSI package build plus installer contract and isolated lifecycle tests.

## Artifacts

| Asset | Bytes | SHA256 |
|---|---:|---|
| `ExpertExport-Release-0.8.14.zip` | 40651234 | `166D3C466ADAC47D469DF7C6A5C9F972101192270C7CAED3A66BB6F14EBD771F` |
| `ExpertExport-Setup-0.8.14.exe` | 25033640 | `A93E49EC42A1FB14E5631854EF77FAB17786067C9D0BF7D5F826D5F3EEB4DB64` |
| `ExpertExport-Setup-0.8.14.msi` | 20574208 | `5A86F28655294EF837C50682F6000D77023F8EE4C0E871A896312FD17598273B` |

Delivery folder: `D:\www\ExpertExport-v0.8.14-Installers-20261224_081304\delivery`

Report: `D:\www\ExpertExport-v0.8.14-Installers-20261224_081304\Installer-Report.txt`

## Verification

- Version consistency: PASS (`0.8.14`).
- Inno Setup build: PASS.
- WiX MSI build: PASS.
- Installer contract tests: 55 PASS, 0 FAIL.
- EXE lifecycle: 15 PASS, 0 FAIL.
- EXE per-user and per-machine install/repair/update/downgrade/uninstall: PASS.
- MSI isolated lifecycle: fresh install, repair, same-version reinstall and uninstall PASS.
- Payload hashes for Inventor 2022-2027: PASS.
- SHA256SUMS and EXPECTED.json hash checks: PASS.
- Production deployment unchanged by MSI lifecycle: PASS.
- Worktree clean after build: PASS.

## Signing

- Signer: `CN=Expert Export Development (Self-Signed)`
- Thumbprint: `67DCDE1885A7EB64420A49D63ACABF3A342C9007`
- Authenticode status: `UnknownError` because the development root certificate is not trusted.
- Production signing remains pending.

## Publication

- GitHub release: https://github.com/iddj27510/Expert-Export/releases/tag/v0.8.14
- GitHub asset upload: PASS for ZIP, EXE, MSI, SHA256SUMS, EXPECTED.json and Release-Notes.md.
- Upload report: `D:\www\ExpertExport-V0814-Installer-Upload-20261224_081619.txt`.
- Marketplace submission: not performed.
- Telemetry network delivery: disabled.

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

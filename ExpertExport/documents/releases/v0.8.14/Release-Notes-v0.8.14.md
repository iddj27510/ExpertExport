# Expert Export v0.8.14 — Release Notes

Date: 2026-12-24
Status: **PUBLISHED PRERELEASE**
Tag: `v0.8.14`
Release commit: `2d2766a55aded9f113857fa27e5d63416dbc6684`
Release: https://github.com/iddj27510/Expert-Export/releases/tag/v0.8.14

## Included

- Task #57 Help and documentation: local HTML help, F1 integration, naming/format reference, troubleshooting, FAQ and shortcuts. F1/Full Help runtime PASS.
- Task #58 preset store safety: transactional preset-store mutation rollback, corrupt-settings backup regression coverage and single-instance preset round-trip runtime PASS.
- Phase 1 Inventor 2027 runtime matrix PASS for DXF, STEP and PDF exports, missing-reference blocking, dependency logs and UI state restore.
- ZIP, Inno Setup EXE and WiX MSI release assets.
- Local security audit `PASS_LOCAL`, including CI static/security validation, SBOM, secret scans, release payload checks, DLL load-path checks and signature matrix.

## Release assets

| Asset | SHA256 |
|---|---|
| `ExpertExport-Release-0.8.14.zip` | `166D3C466ADAC47D469DF7C6A5C9F972101192270C7CAED3A66BB6F14EBD771F` |
| `ExpertExport-Setup-0.8.14.exe` | `A93E49EC42A1FB14E5631854EF77FAB17786067C9D0BF7D5F826D5F3EEB4DB64` |
| `ExpertExport-Setup-0.8.14.msi` | `5A86F28655294EF837C50682F6000D77023F8EE4C0E871A896312FD17598273B` |

## Verification

- Windows Release build and full publish matrix: PASS.
- Engine and UI tests: PASS.
- Task #57 and Task #58 Windows acceptance/runtime: PASS.
- Phase 1 Inventor 2027 runtime matrix: PASS.
- Installer contract: 55/55 PASS.
- EXE lifecycle: 15/15 PASS.
- Isolated MSI lifecycle: PASS.
- Release package and remote asset hash verification: PASS.
- Security audit: `PASS_LOCAL`.

## Boundaries

- Inventor 2027 on Windows 11 is runtime-verified.
- Inventor 2022-2026, Windows 10 and Apprentice installed-branch runtime are NOT RUN.
- Production signing is not claimed; EXE/MSI use a development self-signed certificate.
- VirusTotal and SmartScreen reputation remain OPEN.
- Autodesk Marketplace submission was not performed.
- Telemetry network delivery remains DISABLED.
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

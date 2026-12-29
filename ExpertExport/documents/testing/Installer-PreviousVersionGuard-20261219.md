# Installer Previous-Version Guard — Verification Evidence — 2026-12-19

## Result

`RESULT=PASS`

## Implemented guard

- `installer/ExpertExport.iss` embeds and extracts `ExpertExport-RemovePreviousVersions.ps1`.
- `RemovePreviousVersionsBeforeInstall` runs at `ssPreInstall`.
- Production uses `-Execute -RemoveAll -NoClipboard -NonInteractive`.
- Test builds add `-AppId "{#MyAppId}"`.
- Cleanup failure calls `Abort` before `BackupExistingPlugins`.

## Build fix

- `installer/build_installer.ps1` and `installer/tests/installer_smoke_test.ps1` now forward the development PFX password from `-Password` or `EXPERTEXPORT_SIGNING_PASSWORD`, with `ExpertExport-Dev-Only` as the development fallback.

## Verification

| Check | Result |
|---|---|
| Helper self-test | 10/10 PASS |
| Installer contract tests | 55/55 PASS |
| PowerShell parse errors | 0 |
| Isolated installer lifecycle | 12/12 PASS |
| Fresh install / repair / update | PASS |
| Downgrade guard | PASS |
| Clean uninstall | PASS |
| Production guarded build | PASS |
| Production installation | PASS |

## Production guarded installer

- Path: `D:\Projects\Autodesk\Add-in\ExpertExport\releases\ExpertExport-Setup-0.8.8.exe`
- Size: 2.32 MB
- SHA256: `EC6D86F9410080C9FDEDA63CA51337E7ED3F64292CD8F8E2E2AD00F7708D46C9`

## Evidence

- Guard package: `D:\www\ExpertExport-Installer-PreviousVersionGuard-20261219_070954.zip`
- Lifecycle evidence: `D:\www\ExpertExport-InstallerSmoke-20261219-081029`
- Repository backup: `D:\Projects\Autodesk\Add-in\ExpertExport\installer\backup-previous-version-guard-20261219_081013`

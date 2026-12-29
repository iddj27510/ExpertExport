# Expert Export Previous-Version Cleanup — 2026-12-19

## Purpose

Prevent simultaneous or stale Expert Export installations and ensure the installer starts from a clean Expert Export state.

## Implementation

- Canonical helper: `installer/ExpertExport-RemovePreviousVersions.ps1`.
- Standalone operational copy: `D:\www\ExpertExport-CleanupInstalledVersions-20261219_065214.ps1`.
- Inno Setup extracts the helper to `{tmp}` and runs it at `ssPreInstall`.
- Production mode: `-Execute -RemoveAll -NoClipboard -NonInteractive`.
- Tests isolate the helper with `-AppId "{#MyAppId}"`.
- Any cleanup failure calls `Abort` before `BackupExistingPlugins`.

## Detection and safety

- Registry: HKLM and HKCU, Registry64 and Registry32.
- Sources: uninstall entries and `Software\ExpertExport\<AppId>`.
- Numeric version ordering; dates and paths do not decide the newest version.
- Silent uninstall with a 10-minute timeout.
- Accepted MSI exit codes: 0, 3010 and 1641.
- Missing uninstallers are reported for manual cleanup.
- File cleanup uses the Recycle Bin and only clearly Expert Export-specific paths.
- Shared roots such as `ProgramData` and `ApplicationPlugins` are never deleted.
- Retained-installation paths are protected when locations overlap.
- Unknown versions abort `-Execute`.

## Verification

- Helper self-test: 10/10 PASS.
- Installer contract: 55/55 PASS.
- Isolated installer lifecycle: 12/12 PASS.
- Production guarded installer build: PASS.
- Production installation: PASS.
- Final cleanup execute: 2 found → 1 kept, 0 residuals, 0 errors.
- Final verification: 1 installation, 0 candidates, 0 residuals, 0 errors, `RESULT=PASS`.

## Commands

```powershell
pwsh -NoProfile -ExecutionPolicy Bypass -File `
  'D:\www\ExpertExport-CleanupInstalledVersions-20261219_065214.ps1' -SelfTest

pwsh -NoProfile -ExecutionPolicy Bypass -File `
  'D:\www\ExpertExport-CleanupInstalledVersions-20261219_065214.ps1' -Execute:$true
```

Use explicit `-Execute:$true` to avoid switch-binding ambiguity.

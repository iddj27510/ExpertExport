# Expert Export Installers

Current published release: v0.8.8 unsigned EXE. The v0.8.8 tag and release assets are immutable.
Primary installer policy: WiX MSI.
Current lifecycle-tested installer: Inno Setup 6 EXE with an isolated test AppId.
Published baseline recorded by this snapshot: v0.8.5 (immutable).

## MSI installer - WiX Toolset 3.x

Source: `wix/ExpertExport.wxs`
Build script: `wix/build_msi.ps1`
License: `wix/license.rtf`

```powershell
pwsh -NoProfile -ExecutionPolicy Bypass -File .\scripts\publish.ps1
pwsh -NoProfile -ExecutionPolicy Bypass -File .\installer\wix\build_msi.ps1
```

Outputs:
- `releases/ExpertExport.msi`
- `releases/ExpertExport-Setup-<version>.msi`

The product version is read from `src/MainAddIn/InventorExport.MainAddIn.csproj`. The build verifies all project, manifest, Inno and WiX version markers before creating a temporary version-synchronized WiX source.

## Payload and UI
- Detects Inventor 2022-2027 and installs only into detected standard plugin paths.
- Uses standard `WixUI_Minimal` dialogs: Welcome, License, Progress and Finish.
- Copies publish output recursively, including native SQLite runtime subdirectories.
- Excludes Interop, stdole, PDB and stale source `.addin` files.
- Registers with Windows Installer for Control Panel uninstall.
- MSI is unsigned by design; no signing step is invoked.
- EXE signing uses Windows SDK `signtool.exe` when available and a built-in PowerShell Authenticode fallback otherwise; no paid tooling is required.

## Legacy EXE installer - Inno Setup 6

Source: `ExpertExport.iss`

```powershell
pwsh -NoProfile -ExecutionPolicy Bypass -File .\build_installer.ps1
```

Output: `..\releases/ExpertExport-Setup-<version>.exe`

The EXE remains a secondary development artifact. MSI is the canonical release installer.

## Mandatory previous-version guard

Before every Inno Setup installation, setup runs `ExpertExport-RemovePreviousVersions.ps1` from a temporary directory. The guard:

- enumerates Expert Export uninstall entries in HKLM and HKCU, both Registry64 and Registry32 views;
- also reads `Software\ExpertExport\<AppId>` custom installation records;
- compares versions numerically and retains only the newest version in standalone mode;
- runs each older uninstaller silently and verifies registry and file removal;
- sends only clearly identified Expert Export leftovers to the Recycle Bin;
- aborts setup if cleanup fails, so a second version cannot be installed beside an older one;
- uses `-RemoveAll` in production because setup is about to install a single clean copy;
- uses `-AppId` in `/EXPERTEXPORTTESTMODE` so lifecycle tests never touch real installations.

Standalone usage (dry-run first):

```powershell
pwsh -NoProfile -ExecutionPolicy Bypass -File .\ExpertExport-CleanupInstalledVersions-20261219_065214.ps1
pwsh -NoProfile -ExecutionPolicy Bypass -File .\ExpertExport-CleanupInstalledVersions-20261219_065214.ps1 -Execute
```

The script uses only Windows PowerShell 5.1, .NET Framework APIs and the Microsoft.VisualBasic Recycle Bin API. It does not invoke paid services or require third-party tools.

## Current verification
- Current-source cross-target publish/build: PASS for net48, net8.0-windows and net10.0-windows.
- Current-source Inno Setup EXE build: PASS; 23.56 MB; SHA256 `CE687361ACE0203F81564FBDD2CAD811FA6DC148510DAB68BC49F055BC9E0118`.
- Installer contract tests: PASS, 44/44.
- Isolated Inno lifecycle: PASS, 11/11 — fresh install, same-version repair, older-state update, downgrade guard and clean uninstall.
- Complete Inventor 2022–2027 test-mode payload: PASS.
- User settings preservation: PASS; local and roaming hashes unchanged.
- WiX XML/static contract checks: PASS. A full current-source MSI lifecycle re-run is not claimed.
- Inventor 2022–2026 and Windows 10 runtime: NOT VERIFIED.
- Production code signing: NOT CLAIMED. The tested EXE uses the self-signed development certificate.
- Autodesk acceptance and public release approval: PENDING.
- Evidence: `documents/testing/Installer-Lifecycle-Evidence-20261218.md`.
# Expert Export Installers

Current published release: v0.8.10 development-signed EXE and MSI. The v0.8.10 tag, release and assets are immutable.
Primary installer policy: WiX MSI.
Current lifecycle-tested installers: Inno Setup 6 EXE and isolated WiX MSI test-mode.
Published baseline recorded by this snapshot: v0.8.10.

## MSI installer, WiX Toolset 3.x

Source: `wix/ExpertExport.wxs`
Build script: `wix/build_msi.ps1`
License: `wix/license.rtf`

```powershell
pwsh -NoLogo -NoProfile -File .\scripts\build\publish.ps1
pwsh -NoLogo -NoProfile -File .\installer\wix\build_msi.ps1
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
- Uses an isolated AppId/ProductCode/UpgradeCode, install root and registry key in test mode.
- Uses Registry64 for x64 cleanup markers.
- Mirrors timestamped lifecycle evidence to `artifacts/msi-test/<testId>/lifecycle-<timestamp>` and verifies the mirrored summary hash.

## Signing boundary

- EXE and MSI use the development self-signed certificate `CN=Expert Export Development (Self-Signed)`.
- The certificate is not production-trusted; local signature status may be `UnknownError`.
- Production signing remains an open release gate.
- No paid signing tooling or service is required for development.

## Legacy EXE installer, Inno Setup 6

Source: `ExpertExport.iss`

```powershell
pwsh -NoLogo -NoProfile -File .\installer\build_installer.ps1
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

Standalone usage, dry-run first:

```powershell
pwsh -NoLogo -NoProfile -File .\installer\ExpertExport-RemovePreviousVersions.ps1
pwsh -NoLogo -NoProfile -File .\installer\ExpertExport-RemovePreviousVersions.ps1 -Execute
```

The script uses only Windows PowerShell 5.1, .NET Framework APIs and the Microsoft.VisualBasic Recycle Bin API. It does not invoke paid services or require third-party tools.

## Current verification

- Current-source cross-target publish/build: PASS for net48, net8.0-windows and net10.0-windows.
- Installer contract tests: PASS, 55/55.
- Isolated Inno Setup EXE lifecycle: PASS, 15/15, including per-user and per-machine scopes.
- Isolated WiX MSI lifecycle: PASS, 36/36, including Registry64 and repository evidence mirror.
- Complete Inventor 2022-2027 test-mode payload: PASS.
- User settings preservation: PASS.
- Deployed DLL hash equality with the candidate: enforced by the MSI lifecycle gate.
- Inventor 2022-2026 and Windows 10 runtime: NOT VERIFIED.
- Production MSI lifecycle: NOT CLAIMED; only isolated test-mode lifecycle is proven.
- Production code signing: NOT CLAIMED.
- Evidence: `documents/testing/UiIdentityAndEvidence-0.8.10-20261222.md` and `documents/testing/MsiLifecycle-Registry64-0.8.10-20261222.md`.

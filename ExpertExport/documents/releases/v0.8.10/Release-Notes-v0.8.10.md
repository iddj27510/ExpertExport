# Expert Export v0.8.10 — Release Notes

## Overview

Expert Export v0.8.10 closes the P0B offline licensing and runtime gate. It keeps the local-first FREE workflow and adds a validated offline Paid entitlement layer for advanced automation capabilities.

## Highlights

- FREE edition keeps implemented DXF, STEP AP214, PDF and STL export workflows.
- Paid licence unlocks Watch Folder, scheduling, advanced batch rules, automation profiles, delivery packaging and priority support when the feature is listed in the signed licence.
- Offline ECDSA P-256 licence validation with dual issuer verification, machine binding, a 72-hour clock grace period and atomic local storage.
- Tampered, wrong-machine, malformed and clock-rollback licences fail closed to FREE.
- Licence activation/removal and edition status are available from the About window.
- Licence keys and private issuer keys are never written to logs or support reports.
- Live Inventor translator capability filtering removes unavailable formats and blocks unsupported exports before a job starts.
- Windows `MachineGuid` is used for stable machine binding, with a deterministic fallback only when the registry value cannot be read.
- Deployment includes lock-file dependencies through `CopyLocalLockFileAssemblies`.
- Removed case-variant duplicate resource groups across all supported languages without changing canonical localized values.

## Verification

- Clean Release build: PASS, 0 warnings and 0 errors.
- Engine and UI test suites: PASS.
- Inventor 2027 licence runtime matrix: PASS for FREE, Paid, FREE again, tampered and wrong-machine states.
- Inventor 2027 Free export runtime: PASS for DXF, STEP AP214, PDF and STL; each format reported `1 exported | 0 skipped | 0 failed`.
- Deployment payload: PASS, 57 files verified with matching SHA-256 hashes.
- Publish matrix: PASS for `net48`, `net8.0-windows` and `net10.0-windows`.
- Installer contract: PASS, 55/55 checks.
- Isolated Inno Setup EXE lifecycle: PASS, 15/15 checks, including per-user and per-machine install/uninstall, repair, update and downgrade guard.
- WiX MSI build and Authenticode signature: PASS; MSI lifecycle was not executed.

Canonical evidence: `documents/testing/v0.8.10-P0B-Release-Evidence-20261222.md`.

## Compatibility statement

- **Runtime-verified:** Autodesk Inventor Professional 2027 on Windows 11 x64.
- **Build targets only:** Inventor 2022, 2023, 2024, 2025 and 2026. These versions are included in the package but were **not runtime-verified** in this release cycle.
- Windows 10 and Autodesk Apprentice are not claimed as runtime-verified configurations.

## Distribution and signing

The EXE and MSI installers use a development self-signed certificate. They are **not production-trusted Authenticode binaries**. Windows SmartScreen or enterprise policy may show a warning. Verify every download against `SHA256SUMS.txt` before installation.

## Install

1. Download `ExpertExport-Setup-0.8.10.exe` or `ExpertExport-Setup-0.8.10.msi`.
2. Verify its SHA-256 hash against `SHA256SUMS.txt`.
3. Run the installer and choose the appropriate scope when using the EXE.
4. Start Inventor 2027 and open the **Expert Export** ribbon tab.
5. Use **About → Licence** to activate or remove an offline Paid licence.

The release ZIP contains publish outputs for Inventor 2022-2027, manifests and documentation. SHA256SUMS.txt, EXPECTED.json and release notes are separate release assets.

## Release identity

- Tag: `v0.8.10`
- P0B implementation commit: `09c97eb830a1a4ebb41b9c5ab6a0372e9256204a`
- Release: https://github.com/iddj27510/Expert-Export/releases/tag/v0.8.10

## Support

- Repository: https://github.com/iddj27510/Expert-Export
- Use the repository issue tracker for bug reports and support requests.

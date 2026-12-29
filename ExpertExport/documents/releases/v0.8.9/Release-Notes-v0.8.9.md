# Expert Export v0.8.9 — Release Notes

## Overview

Expert Export v0.8.9 is a FREE, local-first and offline release for Autodesk Inventor. It adds native STL export for parts and assemblies, independent STL verification, manifest UX improvements and portability hardening.

## Highlights

- Native binary STL export in millimetres at high tessellation resolution.
- One-file assembly STL output with color metadata.
- Independent ASCII/binary STL structure and finite-coordinate verification.
- STL support in the main UI, presets, Quick Export, automation workflows and CLI.
- Format-aware Export and Verify labels.
- Visible manifest path and Open Manifest action.
- Atomic manifest replacement and unique temporary files.
- Consistent Windows filename sanitization and preset validation.
- Case-insensitive output collision checks on case-sensitive file systems.

## Compatibility statement

- **Runtime-verified:** Autodesk Inventor Professional 2027 on Windows 11 Home x64.
- **Build targets only:** Inventor 2022, 2023, 2024, 2025 and 2026. These versions are included in the package but were **not runtime-verified** in this release cycle.
- Windows 10 and Autodesk Apprentice are not claimed as runtime-verified configurations.

The release owner explicitly waived the Inventor 2022–2026 clean-VM runtime matrix for this release cycle. See `documents/testing/Inventor-2022-2026-Runtime-Matrix-Waiver-20261219.md`.

## Verification

- Clean Windows build and full publish matrix: PASS, 0 warnings and 0 errors.
- Windows tests: Engine 537/537 PASS; UI 23/23 PASS.
- Inventor 2027 STL Part and Assembly export: PASS.
- Missing-reference STL blocking: PASS, `E_MISSING_REFERENCES`, zero output files.
- Known-scale Part and Assembly STL: PASS, exactly 100×50×25 mm with 0 mm delta.
- Model State activation/restore: PASS.
- Core redeploy and post-redeploy functional smoke: PASS.
- Installer contract: 55/55 PASS.
- Isolated installer lifecycle: 15/15 PASS, including per-user and per-machine scopes.
- Final Inventor 2027 compatibility gate: PASS.
- Production unsigned installer installation and post-install functional smoke: PASS.

Canonical evidence: `documents/testing/v0.8.9-STL-Acceptance-Evidence-20261220.md`.

## Distribution and signing

This is an **unsigned $0 release**. No production-trusted Authenticode certificate is included.

Windows SmartScreen or enterprise policy may show an unsigned-binary warning. Verify the download against `SHA256SUMS.txt` before installation.

The MSI installer is not included in this release. Use the EXE installer.

## Install

1. Download `ExpertExport-Setup-0.8.9.exe`.
2. Verify its SHA256 hash against `SHA256SUMS.txt`.
3. Run the installer and choose per-user or per-machine installation.
4. Start Inventor 2027 and open the **Expert Export** ribbon tab.

The release ZIP contains the publish outputs for Inventor 2022–2027, manifests, documentation and checksums.

## Release identity

- Tag: `v0.8.9`
- Commit: `18b1201577aef8afc37a7625b59e6df97107fe9d`
- Release: https://github.com/iddj27510/Expert-Export/releases/tag/v0.8.9
- Installer SHA256: `A9788D4DB42793D29DE25C77E428938ADE88C57F8DB11908CC6C26969A9BA48E`
- Release ZIP SHA256: `10EB9A2165BA9CC29F06C5DB2D30630C7FCE2A02F57AB62C947A29B4BB9D83A0`

## Support

- Repository: https://github.com/iddj27510/Expert-Export
- Use the repository issue tracker for bug reports and support requests.

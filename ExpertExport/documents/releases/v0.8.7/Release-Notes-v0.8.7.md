# Expert Export v0.8.7 — Release Notes

## Version note

`v0.8.6` already exists on GitHub and remains immutable. `v0.8.7` contains the current Phase 15/16 remediation: standard ribbon runtime fixes, adaptive Inventor API handling, dependency-safe export and installer lifecycle corrections.

## Overview

Expert Export v0.8.7 is a FREE, local-first and offline release for Autodesk Inventor. It includes adaptive Inventor API handling, dependency-safe DXF/STEP/PDF export, the standard Expert Export ribbon and installer lifecycle improvements.

## Compatibility statement

- **Runtime-verified:** Autodesk Inventor Professional 2027 on Windows 11 Home x64.
- **Build targets only:** Inventor 2022, 2023, 2024, 2025 and 2026. These versions are included in the package but were **not runtime-verified** in this release cycle.
- Windows 10 and Autodesk Apprentice are not claimed as runtime-verified configurations.

The release owner explicitly waived the Inventor 2022–2026 clean-VM runtime matrix for this release cycle. See `documents/testing/Inventor-2022-2026-Runtime-Matrix-Waiver-20261219.md`.

## Highlights

- Standard Expert Export ribbon with Export, Help and Feedback panels.
- Contextual Quick Export for Part, Assembly and Drawing.
- Embedded ribbon icons, tooltips, KeyTips and default shortcuts.
- Adaptive capability detection for Inventor 2027 APIs with legacy fallbacks.
- `Update2` / `Update` fallback during Model State activation.
- Recursive dependency inspection with legacy cycle-safe traversal.
- Missing-reference export blocking with `E_MISSING_REFERENCES`.
- Fail-closed behavior when Inventor exposes no trustworthy dependency signal.
- Positive DXF, STEP and PDF exports verified on Inventor 2027.
- Missing-reference PDF and STEP exports verified to create no output.
- Improved Vault Client directory detection.
- Installer contract 44/44 and lifecycle 11/11 PASS.

## Distribution and signing

This is an **unsigned $0 release**. No production-trusted Authenticode certificate is included.

Windows SmartScreen or enterprise policy may show an unsigned-binary warning. Verify the download against `SHA256SUMS.txt` before installation.

The MSI installer is not included in this release because the known same-version DLL replacement issue remains unresolved. Use the EXE installer.

## Install

1. Download `ExpertExport-Setup-0.8.7.exe`.
2. Verify its SHA256 hash against `SHA256SUMS.txt`.
3. Run the installer and choose per-user or per-machine installation.
4. Start Inventor 2027 and open the **Expert Export** ribbon tab.

The release ZIP contains the publish outputs for Inventor 2022–2027, manifests, documentation and checksums.

## Verification evidence

- Inventor 2027 final gate before the version-only bump: `D:\www\ExpertExport-CompatibilityGate-Inventor2027-20261218_202844`
- Inventor 2027 v0.8.7 re-check: recorded separately before release.
- Installer lifecycle: `D:\www\ExpertExport-InstallerGate-20261218_195230`
- Final evidence: `documents/testing/Inventor-2027-Final-Compatibility-Evidence-20261218.md`
- Installer evidence: `documents/testing/Installer-Lifecycle-Evidence-20261218.md`
- Runtime matrix waiver: `documents/testing/Inventor-2022-2026-Runtime-Matrix-Waiver-20261219.md`

## Support

- Repository: https://github.com/iddj27510/Expert-Export
- Use the repository issue tracker for bug reports and support requests.
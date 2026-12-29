# Expert Export v0.8.2 â€” Release Notes

## Stabilization

- Aligned PowerShell automation documentation and examples with approved `Start`, `Stop` and `Test` verbs.
- Added `scripts/automation/test_module_contract.ps1` to prevent unapproved-verb warnings and missing module exports.
- Preserved legacy automation aliases for backward compatibility.
- Expanded STEP regression coverage for repeated assigned units, conversion-based derived units, unassigned conflicts and assigned centimeter mismatch reporting.
- Added crash/restart recovery tests for stale `Processing` and cooperative `CancelRequested` jobs across store reopen.

## Verification

- Unit tests: PASS, 451/451.
- PowerShell module contract: PASS.
- `git diff --check`: PASS.
- Build, packaging, installer lifecycle and Inventor runtime evidence are required before release.

## Compatibility and limitations

- Runtime target remains Inventor 2027 / Windows 11 until external VM evidence is available.
- Inventor 2022â€“2026 and Windows 10 packages are included but are NOT runtime-verified.
- Manual 150%/200% DPI, High Contrast and screen-reader sign-off remain pending.
- The installed Apprentice read-only probe path is not runtime-verified because Apprentice Server is not installed on the verification machine.
- EXE and MSI installers are unsigned. Windows SmartScreen or antivirus may show additional warnings.
- Geometric-sanity verification is not BRep or manufacturing validation.
- v1.0.0 remains a future milestone until all external and manual release gates are closed.

## Assets

- `ExpertExport-Release-0.8.2.zip`
- `ExpertExport-Setup-0.8.2.exe`
- `ExpertExport-Setup-0.8.2.msi`
- `SHA256SUMS.txt`

## Final verification

- Unit tests: PASS, 451/451.
- PowerShell automation module contract: PASS with no unapproved-verb warning.
- STEP regression matrix: PASS.
- Crash/restart recovery: PASS.
- Inventor 2027 runtime regression: PASS.
- Installer lifecycle: PASS for v0.8.1 to v0.8.2 MSI upgrade, repair, uninstall and EXE fresh/reinstall/uninstall.
- User settings preserved throughout the installer lifecycle: PASS.
- Final installed MainAddIn SHA256: `D790B96960BE82E6FE7A27056AEE712D1EDFAABBF0835A59A6E49C861A62CA84`.
- Evidence: `documents/testing/evidence/2026-12-17/v0.8.x-stabilization/`.

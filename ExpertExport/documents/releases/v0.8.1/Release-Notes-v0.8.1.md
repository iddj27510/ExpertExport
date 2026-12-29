# Expert Export v0.8.1 â€” Release Notes

## Fixes

- Fixed a false `E_VERIFY_STEP` failure for valid Inventor AP214 exports.
- STEP length-unit resolution now uses units assigned through `GLOBAL_UNIT_ASSIGNED_CONTEXT`.
- Derived units that reference a second length unit no longer conflict with the geometry unit.
- Added regression tests for derived-length-unit and true assigned-unit conflict scenarios.

## Verification

- Build: PASS, 0 warnings / 0 errors.
- Unit tests: PASS, 445/445.
- DXF positive, idempotency and empty-fixture controls: PASS.
- STEP positive export and geometric sanity: PASS.
- Apprentice `NOT_INSTALLED` fallback and Sys/About/support harness: PASS.
- Installer lifecycle evidence: `documents/releases/v0.8.1/Installer-Lifecycle-v0.8.1.md`.

## Compatibility and limitations

- Runtime-verified: Inventor 2027 / Windows 11.
- Inventor 2022â€“2026 and Windows 10 packages are included but are NOT runtime-verified.
- Manual 150%/200% DPI, High Contrast and screen-reader sign-off remain pending.
- The installed Apprentice read-only probe path is not runtime-verified because Apprentice Server is not installed on the verification machine.
- EXE and MSI installers are unsigned. Windows SmartScreen or antivirus may show additional warnings.
- Geometric-sanity verification is not BRep or manufacturing validation.
- v1.0.0 remains a future milestone until all external and manual release gates are closed.

## Assets

- `ExpertExport-Release-0.8.1.zip`
- `ExpertExport-Setup-0.8.1.exe`
- `ExpertExport-Setup-0.8.1.msi`
- `SHA256SUMS.txt`
## PowerShell automation

- Primary commands now use approved verbs: Start, Stop and Test.
- Legacy Submit, Cancel and Verify command names remain available as aliases.

## Final verification

- Installer lifecycle: PASS for v0.8.0 to v0.8.1 MSI upgrade, repair, uninstall and EXE fresh/reinstall/uninstall.
- User settings preserved throughout the installer lifecycle: PASS.
- Final installed MainAddIn SHA256: `A2BECD0DE01650A9893D082DCE6ACF576FFB288E5EA2073F04C29FF13E918F70`.
- PowerShell automation module import: PASS with no unapproved-verb warning.
- Evidence: `documents/testing/evidence/2026-12-17/v0.8.x-stabilization/`.

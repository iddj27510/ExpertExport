# Expert Export v0.8.3 â€” Release Notes

## Stabilization and support utilities

- Added a footer **Help** menu with Quick Start, Keyboard Shortcuts and Troubleshooting topics.
- Added **Open Output Folder** and **Open Logs Folder** utility actions.
- Added **Diagnostics / Sys** using the existing local `SystemInventoryService`; no automatic upload occurs.
- Added a footer **Support** menu that reuses the existing Support Bundle and Feedback windows.
- Kept Help and Support visually secondary to the primary export actions.
- Did not add Check for Updates; it remains deferred until a signed, verified update mechanism exists.

## Verification

- Build, packaging and regression evidence are required before release.
- Existing v0.8.2 test baseline remains 451/451.
- New UI windows and AutomationIds are checked by the v0.8.3 UI harness.

## Compatibility and limitations

- Runtime target remains Inventor 2027 / Windows 11 until external VM evidence is available.
- Inventor 2022â€“2026 and Windows 10 packages are included but are NOT runtime-verified.
- Manual 150%/200% DPI, High Contrast and screen-reader sign-off remain pending.
- The installed Apprentice read-only probe path is not runtime-verified because Apprentice Server is not installed on the verification machine.
- EXE and MSI installers are unsigned. Windows SmartScreen or antivirus may show additional warnings.
- Geometric-sanity verification is not BRep or manufacturing validation.
- v1.0.0 remains a future milestone until all external and manual release gates are closed.

## Assets

- `ExpertExport-Release-0.8.3.zip`
- `ExpertExport-Setup-0.8.3.exe`
- `ExpertExport-Setup-0.8.3.msi`
- `SHA256SUMS.txt`

## Final verification

- Unit tests: PASS, 451/451.
- PowerShell automation module contract: PASS with no unapproved-verb warning.
- STEP regression matrix and crash/restart recovery: PASS.
- UI harness: PASS for Help, Diagnostics/Sys, Support Bundle and Feedback windows, AutomationIds and handlers.
- Inventor 2027 runtime regression: PASS.
- Installer lifecycle: PASS for v0.8.2 to v0.8.3 MSI upgrade, repair, uninstall and EXE fresh/reinstall/uninstall.
- Focused MSI repair addendum: PASS, exit code 0, correct deploy/version/hash/MSI entry.
- User settings preserved throughout the installer lifecycle: PASS.
- Final installed MainAddIn SHA256: `6CBCDE5C774B918B47BEBADA3EA3653447CBFA5A8BD1592DAFDE68E93ED34C2C`.
- Evidence: `documents/testing/evidence/2026-12-17/v0.8.x-stabilization/`.

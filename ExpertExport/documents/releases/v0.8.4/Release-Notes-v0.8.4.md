# Expert Export v0.8.4 â€” Release Notes

## Startup performance and Inventor Home stability

- Removed synchronous Inventor theme COM inspection from add-in activation.
- Added a local appearance cache; the main window now opens immediately with the cached or safe default theme.
- Added one theme refresh per session on WPF UI idle after the window has rendered.
- Deferred queue, preset, history, local-insights and license initialization until after the main window is shown.
- Disabled automatic Smart/Active Document folder fallback when Inventor has no active document.
- Removed `ScreenUpdating = false` from read-only document collection so the Inventor Home ribbon and Recent Files area no longer turn gray during scans.
- Preserved explicit Folder Scan behavior and manual Collect behavior.

## Verification

- Build, packaging and regression evidence are required before release.
- Existing v0.8.3 test baseline remains 451/451.
- Startup verification must include a fresh Inventor session with no active document and a second open/close cycle.

## Compatibility and limitations

- Runtime target remains Inventor 2027 / Windows 11 until external VM evidence is available.
- Inventor 2022â€“2026 and Windows 10 packages are included but are NOT runtime-verified.
- Manual 150%/200% DPI, High Contrast and screen-reader sign-off remain pending.
- The installed Apprentice read-only probe path is not runtime-verified because Apprentice Server is not installed on the verification machine.
- EXE and MSI installers are unsigned. Windows SmartScreen or antivirus may show additional warnings.
- Geometric-sanity verification is not BRep or manufacturing validation.
- v1.0.0 remains a future milestone until all external and manual release gates are closed.

## Assets

- `ExpertExport-Release-0.8.4.zip`
- `ExpertExport-Setup-0.8.4.exe`
- `ExpertExport-Setup-0.8.4.msi`
- `SHA256SUMS.txt`

## Final verification

- Manual Inventor 2027 Home/startup verification: PASS; fast window open, no gray Home ribbon, no-document guidance visible, reopen stable, active-document auto-collect working.
- Unit tests: PASS, 451/451.
- UI harness: PASS, including startup source-shape checks.
- Inventor 2027 runtime regression: PASS for DXF positive, idempotency, empty fixture, STEP and Apprentice/Sys/About/support harness.
- Installer lifecycle: PASS for v0.8.3 to v0.8.4 MSI upgrade, repair, uninstall and EXE fresh/reinstall/uninstall.
- User settings preserved throughout the installer lifecycle: PASS.
- Final installed MainAddIn SHA256: `DBF5495FAF0EF71377801588B08095BD01AD937A7C797C84F68EBC34D5BED09B`.
- Evidence: `documents/testing/evidence/2026-12-17/v0.8.x-stabilization/`.

# Expert Export v0.8.0 â€” Release Notes

## Highlights

- Completed the 2026-12-17 source refactor with one persistent queue and one automation worker.
- Added Inventor theme, font, language, DPI and High Contrast resource mapping.
- Added asynchronous About/Sys inventory with report, colors, splitter and support diagnostics.
- Added clearer empty sheet-metal handling: `E_DXF_NO_GEOMETRY` before any unfold attempt.
- Added optional Inventor Apprentice Server detection and read-only DXF preflight.
- Added Apprentice status and installation guidance in About/Sys and support bundles.
- Added Support/Feedback owner handling, screenshot sanitization, ZIP compression, units, Smart Source Choices and local-only Usage Insights closure.

## Verification

- Build: PASS, 0 warnings / 0 errors.
- Unit tests: PASS, 443/443.
- Inventor 2027 publish/deploy and DXF runtime controls: PASS.
- Positive DXF control and geometric sanity: PASS.
- Empty Motor Bracket fixture: `E_DXF_NO_GEOMETRY`, no DXF and no unfold attempt.
- Apprentice fallback path on a machine without Apprentice Server: PASS.

## Compatibility and limitations

- Runtime-verified: Inventor 2027 / Windows 11.
- Inventor 2022â€“2026 and Windows 10 packages are included but are NOT runtime-verified.
- Manual 150%/200% DPI, High Contrast and screen-reader sign-off remain pending.
- The installed Apprentice read-only probe path is not runtime-verified because Apprentice Server is not installed on the verification machine.
- EXE and MSI installers are unsigned. Windows SmartScreen or antivirus may show additional warnings.
- Geometric-sanity verification is not BRep or manufacturing validation.
- v1.0.0 remains a future milestone until all external and manual release gates are closed.

## Assets

- `ExpertExport-Release-0.8.0.zip`
- `ExpertExport-Setup-0.8.0.exe`
- `ExpertExport-Setup-0.8.0.msi`
- `SHA256SUMS.txt`

## Installer lifecycle verification

- v0.7.0 MSI baseline install: PASS.
- v0.7.0 to v0.8.0 MSI upgrade: PASS.
- v0.8.0 MSI repair and uninstall: PASS.
- v0.8.0 EXE fresh install, reinstall and uninstall: PASS.
- User settings preserved through upgrade, repair and reinstall: PASS.
- Final v0.8.0 MSI restore: PASS.
- Final MainAddIn SHA256: `121347F75D3E26B17F4B907EA9E119BB7633BF3872D9C368CD2CF3D9E916D8AA`.
- Evidence: `documents/testing/evidence/2026-12-17/Installer-Lifecycle-v0.8.0-20261217/`.

The EXE and MSI are unsigned. Runtime verification is limited to Inventor 2027 on Windows 11. Inventor 2022-2026, Windows 10, manual DPI/High Contrast/screen-reader, Pro licence and production signing gates remain open.

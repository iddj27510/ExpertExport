# Expert Export v0.8.5 — Release Notes

## Reset and keyboard consistency

- Added **Reset to Defaults** to the main window with an explicit confirmation dialog.
- Reset restores factory settings and clears presets, local session history and local usage suggestion data.
- Settings and presets are backed up before reset; history is backed up when present.
- Reset also clears the current candidate list, summary and transient selection state.
- **Escape** now closes the Expert Export window and every other WPF window.
- Added unit coverage for settings reset and preset clearing; total automated tests are 453.

## Verification

- Build with warnings treated as errors: **PASS**.
- Automated tests: **453/453 PASS**.
- Manual Inventor 2027 verification of Reset to Defaults, main-window Escape, Welcome persistence, Local Insights persistence and global Escape: **PASS** (user-confirmed 2026-12-17).

## Compatibility and limitations

- Runtime target remains Inventor 2027 / Windows 11 until external VM evidence is available.
- Inventor 2022–2026 and Windows 10 packages are included but are NOT runtime-verified.
- Manual 150%/200% DPI, High Contrast and screen-reader sign-off remain pending.
- EXE and MSI installers remain unsigned.
- Geometric-sanity verification is not BRep or manufacturing validation.
- v1.0.0 remains a future milestone until all external and manual release gates are closed.

## Assets

- `ExpertExport-Release-0.8.5.zip`
- `ExpertExport-Setup-0.8.5.exe`
- `ExpertExport-Setup-0.8.5.msi`
- `SHA256SUMS.txt`

### P0 follow-up: onboarding persistence and global Escape

- The Welcome guide now saves the startup choice whenever the window is closed, including the X button and Escape.
- The Local Usage Insights notice is acknowledged whenever it is closed, including the X button and Escape, so it no longer repeats on every startup.
- Escape now closes every WPF window, not only the main Expert Export window.
- Validation: build succeeded with 0 warnings and 0 errors; 453/453 tests passed.
- Manual Inventor 2027 runtime verification and the full MSI/EXE installer lifecycle both **passed** on 2026-12-17.

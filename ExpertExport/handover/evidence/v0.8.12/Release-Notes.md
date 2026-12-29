# Expert Export v0.8.12 — Release Notes

## Summary

- Adds Task #52 local-only crash and error reporting for Expert Export.
- Crash reports use a fixed allowlisted schema and contain no exception text, stack trace, user name, free-form paths or network transport fields.
- Reports are stored under `%LOCALAPPDATA%\ExpertExport\crash-reports`.
- Screenshots are captured only after an explicit user action and can be removed before continuing.
- The crash dialog provides Continue, Copy Report and Close Application actions.
- UI and background exceptions are categorized safely; background failures remain non-intrusive.

## Verification

- Windows Release build, Engine tests and UI tests: PASS.
- Inventor 2027 crash-report runtime: PASS for Continue and Close Application.
- Installer contracts and previous-version guard: PASS.
- Inno Setup and WiX MSI isolated lifecycle gates: PASS.
- Publish matrix for net48, net8.0-windows and net10.0-windows: PASS.
- Stable release installers and the production plugin are preserved by isolated tests.

## Compatibility and limitations

- Runtime-verified target remains Inventor 2027 on Windows 11 only.
- Inventor 2022–2026 packages are included but are not runtime-verified.
- Windows 10 and the Autodesk Apprentice installed branch are not runtime-verified.
- EXE and MSI use a development self-signed certificate and are not production-trusted Authenticode binaries.
- Production signing, Marketplace submission and the external clean-VM matrix remain future gates.

## Assets

- `ExpertExport-Release-0.8.12.zip`
- `ExpertExport-Setup-0.8.12.exe`
- `ExpertExport-Setup-0.8.12.msi`
- `SHA256SUMS.txt`
- `ExpertExport-0.8.12-EXPECTED.json`
- `ExpertExport-0.8.12-Release-Notes.md`
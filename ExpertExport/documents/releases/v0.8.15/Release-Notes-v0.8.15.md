# Expert Export v0.8.15 - Release Notes

## Apprentice Server assistant and UI smoke hardening

- Added the Apprentice Server install/repair assistant entry point from About.
- Kept Apprentice COM disabled in Expert Export V1.
- Added Win32 top-level window discovery for Inventor-owned WPF windows.
- Corrected the assistant UI smoke selector.
- Fixed DataGrid column-width thread synchronization and the HelpService URL test.

## Verification

- Release build, Engines tests and UI tests: PASS.
- Fresh Inventor 2027 / Windows 11 deploy and Apprentice assistant UI smoke: PASS.
- Release package, release consistency, Apprentice V1 boundary and documentation gates: required before tagging.

## Compatibility and limitations

- Runtime verified: Inventor 2027 on Windows 11.
- Inventor 2022-2026 and Windows 10 are not runtime-verified.
- Apprentice COM remains disabled in Expert Export V1.
- Development self-signed installers; production signing, VirusTotal and SmartScreen remain OPEN.

## Assets

- ExpertExport-Release-0.8.15.zip
- ExpertExport-Setup-0.8.15.exe
- ExpertExport-Setup-0.8.15.msi
- SHA256SUMS.txt
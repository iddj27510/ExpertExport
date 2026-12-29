# Expert Export v0.0.13

Published: 2026-12-11
Release: https://github.com/iddj27510/Expert-Export/releases/tag/v0.0.13

## Highlights
- Verified Inventor 2027 add-in activation and DXF export.
- Deterministic batch cancellation across 24 rows.
- EXE, MSI and upgrade installation smoke tests passed.
- CI and CodeQL automation completed successfully.
- Installer versioning, output guards and release validation hardened.

## Verification
- CI: PASS
- CodeQL: PASS
- EXE smoke: PASS
- MSI smoke: PASS
- Upgrade v0.0.12 -> v0.0.13: PASS
- DXF export: PASS
- Deterministic cancel: PASS
- Original deployment restored: PASS

## Downloads
- `ExpertExport-Release-0.0.13.zip`
- `ExpertExport-Setup-0.0.13.exe`
- `ExpertExport-Setup-0.0.13.msi`
- `SHA256SUMS.txt`

See `Release-Info.txt` for sizes and SHA256 checksums.

## Compatibility
- Inventor 2027: runtime verified.
- Inventor 2022-2026: build targets exist, but runtime compatibility is not yet verified on the test machine.

## Limitations
- Authenticode signing is not completed.
- MSI icon support is deferred.
- Store submission and market-ready packaging are planned for v1.0.0.

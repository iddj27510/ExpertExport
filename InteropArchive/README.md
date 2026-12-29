# Expert Export Interop Archive

Permanent build references for Autodesk Inventor 2022-2027.

## Folders

- `2022` ... `2027`: one folder per Inventor year.
- `_downloads`: temporary official Autodesk ZIP downloads.
- `_installers`: temporary official Autodesk installer parts.
- `_extracted`: temporary installer extraction folders.
- `scripts`: archive maintenance scripts.
- `manifest.csv`: current archive status and SHA256 hashes.

## Rules

- `net48` uses Inventor 2022.
- `net8.0-windows` uses Inventor 2025.
- `net10.0-windows` uses Inventor 2027.
- Interop DLLs are build references only and must not be deployed with Expert Export.
- Runtime compatibility still requires testing on each installed Inventor version.

## Status

All references for 2022-2027 are present and SHA256 verified.
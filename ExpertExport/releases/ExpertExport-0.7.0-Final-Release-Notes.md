# Expert Export 0.7.0 — Release Notes

Release state: Published.

## Added
- Quick Export ribbon command using the same saved settings.
- Basic, Standard and Advanced workspace organization.
- Optional local-first AI Copilot planning and architecture documentation.

## Changed
- Release version is 0.7.0; assembly version is 0.7.0.0.
- Installer manifests now reference InventorExport.MainAddIn.dll.
- Installer icon and publish output manifest are aligned with the release assembly.

## Verification
- Build: PASS, 0 warnings and 0 errors.
- Tests and security: PASS.
- Inventor 2027 runtime smoke: PASS.
- MSI upgrade, repair and uninstall: PASS.
- EXE fresh install, reinstall and uninstall: PASS.
- Settings preservation and restore: PASS.

## Compatibility
- Inventor 2027 / Windows 11: runtime verified.
- Inventor 2022–2026 and Windows 10: build targets only; not runtime verified.

## Notes
- The EXE and MSI are unsigned local release candidates promoted to the 0.7.0 release.
- No Autodesk Marketplace submission has been created.
- Pro licensing and production signing remain separate release gates.
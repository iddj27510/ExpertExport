# Expert Export v0.6.0

## Highlights
- Added a persistent local export queue with atomic JSON storage and crash recovery.
- Added pause, resume, cancel-current, retry-failed, remove and clear-completed queue actions.
- Added single-worker queue processing through the existing DXF and STEP AP214 engines.
- Added occurrence-aware queue duplicate handling for distinct assembly occurrences.
- Added local watch-folder monitoring for `.ipt` and `.iam` files with stability debounce.
- Added queue/watch UI, AutomationIds and persisted watch settings.
- Added STEP AP214 export and DXF/STEP format selection.
- Queue and watch folder are Free and Implemented.

## Verification
- Unit tests: 266/266 PASS.
- Multi-target Release build: PASS, 0 warnings, 0 errors.
- Inventor 2027 on Windows 11: DXF Phase 4, STEP AP214 and queue/watch runtime PASS.
- Seven queue STEP files and one watched STEP file passed structural verification.
- Inventor 2022-2026 and Windows 10 packages are included but remain NOT runtime-verified.

## Distribution
- Unsigned EXE and MSI installers.
- Release ZIP, SHA256SUMS and expected hash manifest included.
- No network service, account, telemetry, paid dependency or additional Inventor licence is required.
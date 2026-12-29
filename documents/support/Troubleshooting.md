# Troubleshooting guide

## Expert Export does not appear in Inventor

1. Confirm the installed version in **Apps & Features**.
2. Confirm the matching `ExpertExport-<year>` folder exists under `C:\ProgramData\Autodesk\ApplicationPlugins`.
3. Start Inventor with **Run as administrator** once.
4. Review `%TEMP%\ExpertExport_Activate.log`.
5. Repair or reinstall the matching version, then restart Inventor.

## Auto Collect finds no candidates

1. Confirm the source document is a sheet-metal part.
2. Try **Source mode → Folder Scan** and select the folder explicitly.
3. Enable **Subfolders** only when required.
4. Check the **Issues** panel for skipped or unreadable files.

## DXF export fails

1. Confirm the output folder exists and is writable.
2. Confirm the output path is not locked, read-only or on a disconnected network drive.
3. Check free disk space.
4. Review `%TEMP%\ExpertExport_Export.log`.
5. Try a short local output path to rule out Windows path-length limits.

## Verify fails

1. Confirm the DXF file still exists at the recorded output path.
2. Confirm the file is not empty and was not modified by another application.
3. Re-export if the source document changed.
4. Review `%TEMP%\ExpertExport_Verify.log`.

## Long paths

Expert Export stages long outputs through a short system temp path, then copies the verified DXF to the final location. Prefer shorter output folders when possible.

## Collecting diagnostics

Use **Expert Export → Support** and follow the privacy-safe support instructions. Do not attach customer models or drawings unless explicitly requested through a secure channel.

CURRENT DEVELOPMENT STATUS - PHASE 4 EXPORT SCOPE - 2026-12-16

Status: PASS and committed locally.
Commit: 096818a163b1f5862ee000b3ee44ab57c73485c3 (not pushed).
Validation: 245/245 unit tests; Release build 0 warnings/0 errors; Inventor 2027 UI runtime PASS with 7 exported, 0 skipped, 0 failed and 7 unique DXF files; CI static, security, staged-diff and documentation gates PASS.
Delivered: EveryOccurrence scope apply, occurrence-aware filename tokens {occ:Path}, {occ:Name}, {qty}, {scope:Root}, BOM CSV/JSON reports, scope/source-folder/material summary groups, retry-failed validation, pause/resume, deterministic runtime delay, safe visible reopen for invisible Inventor documents, and an accessible SessionSummary UI Automation name binding.
Evidence: D:\www\ExpertExport-ExportScopeUiRuntimePhase4-20261215-175234
Product constraints: v1.0.0 remains free-only, local and offline. No paid service, cloud backend, AI API, additional Inventor license, mandatory account, telemetry or publishing cost is introduced. No signing certificate is purchased and nothing is published.
Next: v1.0 format expansion and the Inventor/Windows compatibility matrix. Older Inventor versions remain unverified for Phase 4 until their runtime gates pass.
RESOLVED IN CURRENT DEVELOPMENT - 2026-12-16

Invisible documents opened by the collector could fail Activate() with 0x80004005. The export engine now closes an unmodified invisible document and reopens it visibly before activation. It does not use the unsupported Document.Visible COM property. Unsaved source documents are not reopened destructively. SessionSummary accessibility naming was also corrected. Both fixes are covered by the passing Inventor 2027 Phase 4 runtime.


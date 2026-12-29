# Expert Export Settings and Presets v1.0.0

Updated: 2026-12-24

## Scope

V1 has one user settings store and one export preset store. Settings use Project > User > Machine precedence. Presets store a validated export configuration and can be saved, replaced, deleted or cleared. Applying a preset updates the existing Expert Export window; it does not open a second instance.

Profiles, team preset sharing, settings search and JSON import/export are Later capabilities. They are not part of V1.

## Storage and recovery

- Settings: `%APPDATA%\ExpertExport\settings.json`
- Presets: `%APPDATA%\ExpertExport\presets.json`
- Logs and licences: `%LOCALAPPDATA%\ExpertExport`
- Settings and presets use a temporary file, flush and atomic replacement.
- A failed preset mutation keeps the previous in-memory list.
- Reset to Defaults creates a timestamped backup before writing defaults.
- A corrupt settings or presets file is preserved as a timestamped `.corrupt.*.bak` file and defaults or an empty preset list become active.

## Settings categories

| Category | V1 settings | Notes |
|---|---|---|
| Output | Output folder, collision mode | Default collision behavior is versioning. |
| Source | Source mode, source folder, subfolders, assemblies, auto collect | V1 source options are Active Document, Selection and Folder. |
| Naming | Filename template, DXF outer and interior profile layers | Preview and export use the same naming engine. |
| Format | DXF version, flat-pattern retention | Supported output formats are PDF, DXF, STEP AP214 and STL. |
| Delivery | ZIP compression | ZIP delivery belongs to the Pro automation flow. |
| Diagnostics | Logging enabled, log level, crash/error reporting | Logging is local and off by default. |
| Privacy | Telemetry level, local insights, session history | Telemetry network delivery remains disabled. |
| Automation | Persistent queue and CLI preferences | Queue, CLI submit/status/cancel and ZIP are Pro V1 capabilities. |

## Preset scenarios

| Scenario | Suggested preset values | Expected use |
|---|---|---|
| PDF current document | `ExportFormat=PDF`, `SourceMode=ACTIVE`, `CollisionMode=VERSION` | Export the active Inventor document to PDF. |
| DXF sheet metal | `ExportFormat=DXF`, `DxfVersion=2018`, `KeepFlatPattern=true`, explicit profile layers | Export sheet-metal drawings with a repeatable flat-pattern setup. |
| STEP assembly | `ExportFormat=STEP`, `SourceMode=FOLDER`, `IncludeAssemblies=true`, `IncludeSubfolders=true` | Export an assembly folder through the STEP AP214 translator. |
| STL prototype | `ExportFormat=STL`, `CollisionMode=VERSION` | Export geometry for prototyping without overwriting earlier files. |
| Fast ZIP delivery | `ExportFormat=PDF` or `DXF`, `ZipCompression=FASTEST` | Submit a Pro queue job and deliver the result as a ZIP archive. |

## Safety rules

- Preset names are case-insensitive and must contain 1 to 64 valid characters.
- Invalid presets are rejected before the store is changed.
- Returned presets are isolated copies.
- SafePath, FileAccessPolicy, reparse-point protection, cancellation and STA ownership remain mandatory.
- A successful build or test run is not Inventor runtime evidence.

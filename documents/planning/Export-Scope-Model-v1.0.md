# Expert Export - Export Scope Model v1.0

## Root sources
- ActiveDocument
- ActiveAssemblyTree
- OpenDocuments
- SelectedDocuments
- Folder
- FolderAssemblyTrees

## Expansion
- None
- DirectComponents
- RecursiveComponents

## Policies
- UniqueDocuments or EveryOccurrence.
- Suppressed components excluded by default.
- SheetMetalOnly enabled by default.
- ValidOnly disabled by default.
- Folder and assembly scopes always require preview.

## Validation
- ActiveDocument cannot expand assemblies or scan folders.
- Folder cannot expand assemblies; use FolderAssemblyTrees.
- FolderAssemblyTrees requires a folder and defaults to recursive expansion.
- SelectedDocuments requires at least one selected path.
- EveryOccurrence and suppressed policies require assembly expansion.
- Subfolder recursion is valid only for folder scopes.

## Implementation phases
1. Pure scope policy and tests.
2. Inventor collector integration and COM assembly traversal.
3. UI scope selector and preview.
4. Occurrence naming, BOM/quantity reports, retry and pause/resume.
## Export Scope Model Phase 2A - Collector Integration - 2026-12-15

Status: deterministic policy and Inventor collector integration implemented; Inventor runtime fixtures remain a separate Phase 2B gate.

Implemented:
- CandidateCollectionOptions carries an optional ExportScopeRequest.
- Collect and CollectSmart route explicit scope requests through CollectScope.
- CollectScope supports ActiveDocument, ActiveAssemblyTree, OpenDocuments, SelectedDocuments, Folder and FolderAssemblyTrees.
- Assembly traversal runs through InventorDocumentCollector on the STA/UI thread and keeps InventorThreadGuard.Assert at every public entry point.
- DirectComponents stops at subassemblies; RecursiveComponents walks nested assemblies.
- UniqueDocuments deduplicates by full path plus model state and aggregates quantity and occurrence paths.
- EveryOccurrence retains separate candidate items with quantity one.
- Suppressed components are excluded by default and can be explicitly included.
- Missing or inaccessible references become recoverable collection issues and do not stop sibling occurrences.
- FolderAssemblyTrees follows referenced components outside the root folder without scanning the whole disk.
- Folder remains a non-expanding part scan; assembly expansion belongs only to FolderAssemblyTrees.
- Thickness, material and ValidOnly filters are applied after candidate construction.
- Opened collector-owned documents are closed in finally; documents already open remain open.

Deterministic coverage added:
- nested and external references;
- direct versus recursive expansion;
- suppressed include/exclude;
- missing references with valid siblings;
- unique-document quantity aggregation;
- every-occurrence behavior;
- reference cycles;
- maximum depth;
- sheet-metal filtering;
- Unicode paths;
- thickness, material and ValidOnly candidate filters.

Runtime limit:
- Phase 2A does not claim real Inventor runtime PASS. Phase 2B must create nested, duplicate, suppressed, missing-reference, read-only and Unicode fixtures against the deployed add-in.

## Export Scope Model Phase 2B - Real Inventor Runtime Fixtures - 2026-12-15

Status: PASS against the deployed add-in in Inventor 2027.

Real fixtures cover nested assemblies, a duplicate part used through multiple paths, suppressed components, an external component outside the root folder, a read-only part, Unicode folder and file names, and a missing referenced part.

Verified behavior:
- Recursive ActiveAssemblyTree returns unique sheet-metal documents and aggregates duplicate quantity.
- External references are marked relative to the active root folder.
- Suppressed occurrences can be resolved through their referenced document descriptor.
- Missing references produce canonical recoverable issues.
- EveryOccurrence preserves separate occurrences and can include suppressed components.
- DirectComponents does not cross the subassembly boundary.
- Missing references produce recoverable collection issues without stopping siblings.
- FolderAssemblyTrees follows external and Unicode references without scanning the whole disk.
- Folder remains a non-expanding part scan.

## Export Scope Model Phase 3 - UI Scope Selector and Preview - 2026-12-15

Status: PASS against the deployed add-in in Inventor 2027.

Added a local WPF export scope selector and preview window. The selector supports ActiveDocument, ActiveAssemblyTree, OpenDocuments, SelectedDocuments, Folder and FolderAssemblyTrees. It exposes assembly expansion, occurrence policy, suppressed policy, folder recursion, sheet-metal filtering, validity filtering and maximum depth.

The preview invokes the existing IDocumentCollector on the Inventor UI thread, displays candidates and recoverable issues, and can apply the result to the main candidate list. No network, account, paid service or additional Inventor license is used.

## Export Scope Model Phase 4 - Occurrence Naming and Batch Controls - 2026-12-16

Status: PASS against the deployed add-in in Inventor 2027.

Added occurrence-aware filename tokens `{occ:Path}`, `{occ:Name}`, `{qty}` and `{scope:Root}`. EveryOccurrence candidates now receive deterministic occurrence metadata and can produce distinct output names. Added a pure BOM/quantity report engine with CSV and JSON output, scope/folder/material summaries, retry-failed validation, pause/resume during export and local-only batch controls. No network, account, paid service or additional Inventor license is used.

## Phase 5 - STEP AP214 additional format (2026-12-16)

- Added a DXF/STEP AP214 format selector; DXF remains the default and existing DXF automation IDs remain stable.
- Added format-aware naming reservations and output extensions (`.dxf`, `.step`).
- Added STEP AP214 export through the Inventor STEP translator add-in using `ApplicationProtocolType=3`.
- Added synchronous STA COM handling, temporary-file staging, no-overwrite final publication and cleanup in `finally`.
- Added STEP structural verification of the ISO-10303-21 header and end marker.
- Added format persistence in user settings and export presets.
- DXF Phase 4 runtime regression and Inventor 2027 STEP AP214 runtime are mandatory gates for this change.
- No push, tag, release or Marketplace action was performed.


<!-- CURRENT BASELINE: v0.6.0; historical v0.5.0 rows are retained as evidence. -->

# Expert Export — Test Catalog and Expansion Plan

**Date:** 2026-12-15
**Current xUnit result:** 172 passed, 0 failed, 0 skipped
**Purpose:** explain what each test proves, what it does not prove, and where the project needs more coverage.

---

## 1. Test layers

| Layer | What it proves | Current state |
|---|---|---|
| xUnit unit tests | Deterministic business rules without Inventor | 144/144 PASS |
| Privacy smoke tests | Telemetry is opt-in and local data can be cleared | 7 checks |
| Telemetry smoke tests | Counters, serialization, queue, uploader and normalization | 12 checks |
| UI Automation scripts | Real WPF controls and user workflows | Implemented for existing workflows |
| Inventor runtime scripts | COM collection, DXF export, verify, summary and cancellation | Inventor 2027 verified; 2022–2026 pending |
| Build/publish | All target frameworks compile and publish | PASS for v0.6.0 |
| MSI build validation | Payload, native SQLite, forbidden files and signature state | PASS for v0.6.0 |
| MSI lifecycle | Install, repair, upgrade, uninstall and user-data behavior | PASS for v0.6.0 on Inventor 2027 |
| Documentation verifier | Canonical files, version/tag/release truth, duplicates and clean worktree | PASS |
| Compatibility matrix | Inventor 2022–2027, Windows 10/11, clean VM | Only Inventor 2027 has strong evidence |

A passing unit test does not prove Inventor COM compatibility. A passing Inventor 2027 runtime test does not prove Inventor 2022–2026 compatibility.

---

## 2. Current xUnit tests

### 2.1 `BatchRenameServiceTests` — 6 tests

| Test | What it verifies |
|---|---|
| `ReplacesEveryNonOverlappingOccurrence` | Find/replace changes every non-overlapping match. |
| `CaseSensitiveOptionIsHonored` | Case-sensitive matching changes only exact-case matches. |
| `SpecialCharactersAreLiteral` | Regex characters are treated as normal text. |
| `EmptyReplacementRemovesMatchedText` | Empty replacement deletes the matched text. |
| `EmptyFindIsANoOp` | Empty find text does not corrupt names. |
| `MissingMatchLeavesTextUnchanged` | No match means no mutation. |

**Gap:** Unicode normalization, very large batches and combined candidate/template transforms need more cases.

### 2.2 `DxfExportOptionsTests` — 5 tests

| Test | What it verifies |
|---|---|
| `BuildIncludesDefaultLayers` | Default DXF option string and layer `0`. |
| `BuildIncludesCustomLayers` | Custom outer/interior layer names are included. |
| `BuildRejectsOptionInjection` | `&`, `?` and newline cannot inject DataIO options. |
| `EmptyLayerUsesDefaultZero` | Empty layer names normalize to `0`. |
| `PresetNormalizesLayerNames` | Preset validation trims and normalizes layer names. |

**Gap:** Real Inventor DataIO acceptance for every DXF version and layer combination.

### 2.3 `ExportFileVerifierTests` — 4 tests

| Test | What it verifies |
|---|---|
| `ValidDxfPassesStructuralVerification` | A valid fixture passes structural checks. |
| `CorruptDxfFailsStructuralVerification` | Corrupt content is rejected. |
| `MissingDxfFailsClearly` | Missing file returns a clear failure. |
| `EmptyDxfFailsClearly` | Empty file returns a clear failure. |

**Gap:** Geometric validity, unit correctness, layer correctness and large-file performance.

### 2.4 `ExportPresetStoreTests` — 6 tests

| Test | What it verifies |
|---|---|
| `SaveAndLoadRoundTripsPresetValues` | Preset values survive save/load. |
| `SavePresetUpsertsCaseInsensitiveName` | Same name with different case updates instead of duplicating. |
| `ReturnedPresetIsAnIsolatedCopy` | Caller mutation cannot corrupt stored state. |
| `DeletePresetRemovesOnlyMatchingName` | Delete affects only the selected preset. |
| `InvalidPresetNamesAreRejected` | Invalid names fail validation. |
| `CorruptFileIsBackedUpAndStoreStartsEmpty` | Corrupt preset JSON is backed up and recovery is safe. |

**Gap:** Concurrent access, read-only files, very large preset sets and schema migration.

### 2.5 `FilenameSanitizationTests` — 4 tests

| Test | What it verifies |
|---|---|
| `ReservedDeviceNamesAreMadeSafe` | Windows device names cannot be used directly. |
| `InvalidFilenameCharactersAreReplaced` | Invalid Windows characters are sanitized. |
| `TraversalLikeDocumentNameCannotEscapeOutputFolder` | `..` and path-like names cannot escape the output root. |
| `VeryLongNamesAreBounded` | Long names are truncated safely. |

**Gap:** Unicode normalization, trailing dots/spaces, UNC paths and mixed path separators.

### 2.6 `FilenameTemplateEngineTests` — 3 tests

| Test | What it verifies |
|---|---|
| `PropertyAliasResolvesInventorDesignTrackingName` | Inventor design-tracking aliases resolve. |
| `CustomTokenResolvesOnlyCustomProperties` | Custom tokens do not leak standard properties. |
| `PropertyLookupIsCaseInsensitiveAndIgnoresSpaces` | Property lookup is tolerant of case/spacing. |

**Gap:** Missing tokens, recursive tokens, token injection and culture-specific property values.

### 2.7 `ModelStatePlanTests` — 2 tests

| Test | What it verifies |
|---|---|
| `TransitionRulesAreDeterministic` | Activate/restore rules are deterministic. |
| `NamesAreTrimmedBeforeComparison` | Whitespace does not cause false model-state changes. |

**Gap:** Real Inventor model-state activation/restore and failure rollback.

### 2.8 `NamingPreviewServiceTests` — 9 tests

| Test | What it verifies |
|---|---|
| `PreviewDoesNotCreateOutputDirectoryAndReservesUniqueVersionedNames` | Preview is side-effect free and reserves unique names. |
| `SkipModeMarksExistingCollisionWithoutTouchingTheFile` | Skip mode does not overwrite. |
| `CounterTokenUsesTheSameOneBasedOrderAsExport` | Preview and export use the same counter order. |
| `PreviewUsesInventorPropertiesAndCustomProperties` | Property tokens resolve in preview. |
| `MissingPropertyFallsBackToDocumentName` | Missing property fallback is safe. |
| `CandidateNameReplaceChangesDocNameTokenAndRecordsOriginalPath` | Candidate rename changes the document token and records the original. |
| `TemplateReplaceChangesLiteralTemplateText` | Literal template replacement works. |
| `EmptyReplacementCanRemoveTextFromCandidateName` | Empty replacement is supported. |
| `RepeatedPreviewBuildsUseTheSameBatchRenamePlan` | Repeated preview is deterministic. |

**Gap:** Multi-document mixed units, concurrent preview/export and filesystem race conditions.

### 2.9 `OutputPathEdgeCaseTests` — 7 tests

| Test | What it verifies |
|---|---|
| `MissingOutputFolderIsCreatedWhenPlannerIsAllowedToCreateIt` | Output folder creation is explicit. |
| `OutputFolderPathThatIsAFileFailsClearly` | A file cannot be used as a folder. |
| `ExistingReadOnlyFileIsVersionedInsteadOfOverwritten` | Read-only output is not overwritten. |
| `ExistingLockedFileIsVersionedInsteadOfOverwritten` | Locked output is not overwritten. |
| `CaseInsensitiveExistingCollisionIsVersioned` | Windows case-insensitive collisions are handled. |
| `UnicodeAndDiacriticsArePreservedInOutputPath` | Unicode names remain readable. |
| `ReservedNamesWithExtensionsAreSanitized` | Reserved names with extensions are safe. |

**Gap:** Network shares, long paths above MAX_PATH, permission loss during export and disk-full behavior.

### 2.10 `RotatingLogWriterTests` — 4 tests

| Test | What it verifies |
|---|---|
| `WriteCreatesLogWithUtf8Content` | UTF-8 log writing works. |
| `WriteRotatesWhenSizeLimitWouldBeExceeded` | Size limit triggers rotation. |
| `RotationKeepsOnlyConfiguredFiles` | Old logs are pruned. |
| `InvalidLogPathDoesNotThrow` | Logging failure does not crash the host. |

**Gap:** Concurrent writers, locked logs and very long lines.

### 2.11 `SupportBundleServiceTests` — 4 tests

| Test | What it verifies |
|---|---|
| `PreviewListsRecentLogsWithoutCreatingZip` | Preview is side-effect free. |
| `CreateBuildsZipWithLogsEnvironmentManifestAndHash` | ZIP structure and hash are created. |
| `SettingsSummaryIncludesOnlySafeKeys` | Settings summary is allow-listed. |
| `OversizedLogIsTruncatedToBundleLimit` | Log size is bounded. |

**Gap:** Machine-name privacy, ZIP-slip validation, corrupt logs and support ZIP extraction safety.

---

## 3. Privacy smoke tests — 7 checks

| Check | What it verifies |
|---|---|
| `TestStoreDefaultsToOff` | Telemetry is OFF by default. |
| `TestStoreRoundTrip` | Enabled/disabled state persists. |
| `TestHostLoadsDisabledByDefault` | Host loads in disabled state. |
| `TestExplicitDisableSurvivesReload` | Explicit OFF survives restart. |
| `TestEnablePersists` | Explicit ON persists. |
| `TestDisableClearsQueueAndMemory` | Disabling clears queued data and old memory counters. |
| `TestDeleteLocalData` | Local telemetry data can be deleted. |

---

## 4. Telemetry smoke tests — 12 checks

| Check | What it verifies |
|---|---|
| `TestCollectorAggregatesAndRollsOver` | Counters aggregate and reset by day. |
| `TestSerializerProducesIdentifierFreeJson` | Payload excludes forbidden identifiers. |
| `TestQueuePersistsAndPrunes` | Queue persistence and retention work. |
| `TestUploaderSuccess` | Successful upload path. |
| `TestUploaderRetryableFailures` | Retryable HTTP failures are classified. |
| `TestUploaderRejectedPayloads` | Rejected payloads are classified. |
| `TestDisabledServiceDoesNotSend` | Disabled service sends nothing. |
| `TestDisableClearsQueue` | Disable clears the queue. |
| `TestFlushUploadsAndDeletesQueue` | Successful flush deletes sent records. |
| `TestTargetFrameworkNormalization` | Framework names normalize correctly. |
| `TestInventorProductNormalization` | Product edition normalizes correctly. |
| `TestInventorVersionNormalization` | Internal Inventor versions map to release years. |
| `TestOsAndArchitectureNormalization` | Windows and architecture normalization. |

Note: the script reports 12 grouped checks; some groups contain multiple assertions.

---

## 5. UI Automation and Inventor runtime scripts

| Script | What it verifies |
|---|---|
| `auto_test_collect.ps1` | Auto Collect produces candidates in the real UI. |
| `auto_test_dxf_20261210_v7.ps1` | Collect → Export DXF → structural verify → cancel behavior. |
| `auto_test_cancel_batch_20261211.ps1` | Deterministic 24-row cancellation, failed=0 and temp cleanup. |
| `auto_test_naming_preview_20261210.ps1` | Naming Preview UI and planned output names. |
| `auto_test_batch_find_replace_20261211.ps1` | Apply/Undo/Reset in the real UI. |
| `auto_test_summary_20261210.ps1` | Summary generation, save, copy, verify and layout behavior. |
| `auto_test_verify_20261210.ps1` | Verify DXF workflow and read-only output hash preservation. |
| `test_preset_roundtrip_20261211.ps1` | Save → mutate → Apply → Delete and original storage restoration. |
| `test_phase5_support_runtime_20261214.ps1` | Support window, preview, ZIP, hash, clipboard and log rotation. |
| `run_dxf_layers_runtime.ps1` | Add-in activation, custom DXF layers, export and structural verification. |
| `run_inventor_telemetry_runtime_suite.ps1` | Privacy toggles, persistence, workflow queue, evidence and deactivation. |
| `runtime_check.ps1` | Recent activation/runtime health. |
| `smoke_test.ps1` | General smoke workflow. |

These scripts prove behavior on the machine and Inventor version where they run. They must not be generalized to uninstalled versions.

---

## 6. Build, package and documentation checks

| Check | What it verifies |
|---|---|
| Version consistency | `.csproj`, manifest, installer and docs agree. |
| Full solution build | net48, net8.0, net8.0-windows and net10.0-windows compile. |
| Publish | Runtime payload is produced for installer packaging. |
| MSI build | WiX compiles, version comes from `.csproj`, payload is complete. |
| MSI payload validation | Native SQLite files exist; forbidden binaries/output are absent. |
| Signature inspection | Installer is intentionally unsigned. |
| Source-only check | No DLL/EXE/MSI/PDB/ZIP/build output is tracked. |
| Documentation verifier | Canonical files, version/tag/release truth, duplicates and clean worktree. |

---

## 7. Missing high-value tests

### P0 — before Marketplace

1. Smart-source state matrix.
2. Unit conversion and mixed-unit display.
3. Feedback attachment validation and sanitization.
4. Feedback ZIP privacy and security.
5. Feedback UI Automation.
6. Privacy Policy coverage for history and feedback.
7. MSI fresh install → repair → upgrade → uninstall.
8. Inventor 2022–2026 runtime matrix.
9. Windows 10 clean-VM runtime.
10. Unsigned installer acceptance/signing decision.

### P1 — before v1.0.0 quality claim

1. Geometric DXF validation, not only structural validation.
2. DXF unit header validation for metric/imperial documents.
3. Full keyboard/screen-reader audit for every dialog.
4. 150%/200% DPI and high-contrast audit for new UI.
5. Long-path, network-share and permission-loss tests.
6. Concurrent export/preview and filesystem race tests.
7. History database corruption, migration and retention tests.
8. Feedback draft expiry and cleanup tests.
9. Localization resource completeness tests.
10. Installer user-data preservation tests.

### P2 — continuous improvement

1. Property-based tests for filename and path logic.
2. Fuzz tests for malformed DXF and image inputs.
3. Performance benchmarks for large folders and assemblies.
4. Automated visual regression tests.
5. Crash-recovery and interrupted-write tests.
6. Telemetry/privacy contract tests in CI.
7. Compatibility smoke tests on every supported Inventor release.

---

## 8. Recommended coverage target

- Pure business rules: 90%+ line/branch coverage.
- Privacy/security boundaries: 100% of explicit requirements tested.
- User-visible workflows: every button and decision path has at least one UI/runtime test.
- Compatibility claims: every advertised Inventor/Windows combination has recorded evidence.
- Installer claims: every advertised lifecycle action has clean-VM evidence.

**Conclusion:** more tests are not only useful, they are necessary. The current suite is a strong foundation, but Marketplace readiness requires the new policy, feedback, installer and compatibility tests listed above.

## v1.0 test expansion baseline - 2026-12-15

- Baseline before this expansion: 172/172 xUnit tests passed.
- Added independent ASCII DXF parser foundation under src/Features/Engines/Verification.
- Added eight regression tests for header units, closed/open polylines, bounding box, entity counts, layers, EOF, binary DXF, invalid group codes and CRLF input.
- P0 release blockers: independent geometry verification, golden fixtures, Inventor edge cases, large batch, long session, SQLite multi-process, file-system fault injection, privacy/network audit, clean-machine v1.0.0 lifecycle, manual accessibility and supply-chain evidence.
- Coverage policy: test every critical journey, security boundary, disk write, parser entry point, migration and release gate; do not chase 100% line coverage.
## Smart source policy matrix expansion - 2026-12-15

- Existing regression matrix rows 01-24 remains valid.
- Added rows 25-45 for configured/recent folder fallback, drawing/presentation-only states, multiple documents with no active document, active presentation states and active-document priority over folder scan.
- Added 21 deterministic unit tests in SmartSourcePolicyMatrixTests.cs.
- No new Inventor runtime claim is made by this unit-level expansion.
## Export scope model phase 1 - 2026-12-15

- Added ExportScopePolicy and 15 deterministic tests.
- Covered root validation, expansion defaults, folder rules, selection requirements, occurrence policy, suppressed policy, thickness range and preview requirements.
- No Inventor runtime claim is made in this phase.
## Export Scope Model Phase 2A deterministic and collector tests - 2026-12-15

Status: PASS after unit, build, CI static, security and documentation gates.

New deterministic test file: `tests/InventorExport.Engines.Tests/ExportScopeTraversalPolicyTests.cs`.

New xUnit total: 233 passed, 0 failed, 0 skipped.

Coverage:
- recursive nested and external references;
- direct-component boundary;
- suppressed include/exclude;
- recoverable missing references;
- unique-document deduplication and quantity;
- every-occurrence retention;
- assembly reference cycles;
- maximum depth;
- sheet-metal-only filtering;
- Unicode paths;
- thickness range;
- material;
- ValidOnly.

Inventor runtime fixtures for Phase 2B remain pending and are not claimed by this result.

## Export Scope Model Phase 2B real Inventor runtime fixtures - 2026-12-15

Status: PASS.

Added `ExpertExport-Export-Scope-Runtime-20261215-070204.ps1`. It creates real Inventor 2027 fixtures and invokes the deployed collector through a directly created Inventor COM application on an STA thread.

Coverage: nested assemblies, duplicate quantity, EveryOccurrence, suppressed include/exclude, DirectComponents boundary, missing references, external references, read-only files, Unicode paths, FolderAssemblyTrees and Folder.

## Export Scope Model Phase 3 UI scope selector and preview - 2026-12-15

Status: PASS.

Added `ExpertExport-Export-Scope-UI-Runtime-20261215-073500.ps1` and `ExportScopePolicyPhase3Tests`. Runtime coverage includes all six root kinds, EveryOccurrence, suppressed include, folder recursion, SelectedDocuments validation and applying preview results to the main candidate list.

## Export Scope Model Phase 4 occurrence naming and batch controls - 2026-12-16

Status: PASS.

Added `OccurrenceNamingTests` and `BomReportServiceTests`. Runtime coverage includes EveryOccurrence apply, occurrence-aware output names, BOM CSV/JSON, pause/resume, retry-failed validation and scope/folder/material summary groups.

CURRENT DEVELOPMENT STATUS - PHASE 4 EXPORT SCOPE - 2026-12-16

Status: PASS and committed locally.
Commit: 096818a163b1f5862ee000b3ee44ab57c73485c3 (not pushed).
Validation: 245/245 unit tests; Release build 0 warnings/0 errors; Inventor 2027 UI runtime PASS with 7 exported, 0 skipped, 0 failed and 7 unique DXF files; CI static, security, staged-diff and documentation gates PASS.
Delivered: EveryOccurrence scope apply, occurrence-aware filename tokens {occ:Path}, {occ:Name}, {qty}, {scope:Root}, BOM CSV/JSON reports, scope/source-folder/material summary groups, retry-failed validation, pause/resume, deterministic runtime delay, safe visible reopen for invisible Inventor documents, and an accessible SessionSummary UI Automation name binding.
Evidence: D:\www\ExpertExport-ExportScopeUiRuntimePhase4-20261215-175234
Product constraints: v1.0.0 remains free-only, local and offline. No paid service, cloud backend, AI API, additional Inventor license, mandatory account, telemetry or publishing cost is introduced. No signing certificate is purchased and nothing is published.
Next: v1.0 format expansion and the Inventor/Windows compatibility matrix. Older Inventor versions remain unverified for Phase 4 until their runtime gates pass.
PHASE 4 FINAL COMMIT AND REGRESSION - 2026-12-16

Final commit: 096818a163b1f5862ee000b3ee44ab57c73485c3.
Final evidence: D:\www\ExpertExport-ExportScopeUiRuntimePhase4-20261215-175234.
Required UI markers all PASS, including UI_SUMMARY_BOM and UI_SUMMARY_GROUPS. The SessionSummary UI Automation Name binding is a required regression check; do not replace it with a static accessible name. Build PASS alone is not runtime PASS.

## Phase 5 - STEP AP214 additional format (2026-12-16)

- Added a DXF/STEP AP214 format selector; DXF remains the default and existing DXF automation IDs remain stable.
- Added format-aware naming reservations and output extensions (`.dxf`, `.step`).
- Added STEP AP214 export through the Inventor STEP translator add-in using `ApplicationProtocolType=3`.
- Added synchronous STA COM handling, temporary-file staging, no-overwrite final publication and cleanup in `finally`.
- Added STEP structural verification of the ISO-10303-21 header and end marker.
- Added format persistence in user settings and export presets.
- DXF Phase 4 runtime regression and Inventor 2027 STEP AP214 runtime are mandatory gates for this change.
- No push, tag, release or Marketplace action was performed.

## v0.6.0 Queue and Watch Folder - 2026-12-16

- Queue persistence, corrupt-file preservation and interrupted-job recovery: unit PASS.
- Occurrence-aware duplicate handling: unit PASS.
- Retry-failed state transition: unit PASS.
- Watch input policy for `.ipt`/`.iam`: unit PASS.
- Inventor 2027 queue pause/resume and seven STEP exports: runtime PASS.
- Inventor 2027 watch detection and watched STEP export: runtime PASS.
- Evidence: D:\www\ExpertExport-QueueWatchRuntime-20261215-190054.


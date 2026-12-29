# Inventor API Capability Matrix ÔÇö 2026-12-19

## Scope

This report defines how Expert Export selects the newest usable Inventor API without making the FREE edition depend on a paid SDK, account, cloud service or a single Inventor release.

Primary development target: Autodesk Inventor Professional 2027 on Windows 11 Home x64.
Supported target range: Inventor 2022 and later. Inventor 2027 is the primary development target.
Vault Client Basic is a supported detection target; Vault integration is not required for DXF, STEP, PDF or STL export.

## Selection rule

A version-derived capability is only a default. At activation, Expert Export probes the live COM object and uses the maximum available API. It disables only an optional capability when the member is absent or inaccessible. Export continues through the compatibility path whenever the basic operation remains safe.

No optional probe may prevent add-in activation. No probe result is presented as runtime proof for a different Inventor version.

## Capability matrix

| Capability | 2022ÔÇô2026 default | 2027 default | Runtime selection | Fallback |
|---|---:|---:|---|---|
| Legacy ribbon button events | Yes | Yes | Available button definition | None required |
| Modern command API | No | Yes | `ApplicationAddInSite.CreateCommand` with three parameters | Legacy `OnExecute` |
| Theme colors | Yes | Yes | `ThemeManager.GetComponentThemeColor` | `ActiveColorScheme`, then Windows colors |
| General options / font | Yes | Yes | `Application.GeneralOptions` | WPF defaults |
| PDF translator | Yes | Yes | Translator add-in requested at export | Explicit `E_PDF_TRANSLATOR` |
| Model States | Yes | Yes | `Document.ModelStateName` and `ComponentDefinition.ModelStates` | Model State request is rejected clearly |
| GenerateOnSaveStatus | No | Yes | `ModelStates.GenerateOnSaveStatus` member probe | Reported unavailable; no mutation attempted |
| Document update | `Update2` | `Update2` | Callable `Update2` with optional/default arguments | `Update` |
| Full rebuild | `Rebuild2` | `Rebuild2` | Member probe for diagnostics | `Rebuild` remains available to Inventor |
| Recursive dependency API | Yes | Yes | `Document.AllReferencedDocuments` | Cycle-safe BFS over `ReferencedDocuments` |
| Missing-reference flag | Yes | Yes | `Document.HasReferencesMissing` | Detect reachable documents without a resolved path |
| Referenced file descriptors | Yes | Yes | `Document.ReferencedFileDescriptors` | Existing occurrence/descriptor traversal |

## Runtime status by Inventor version

| Version | Target status | Runtime status |
|---|---|---|
| Inventor 2022 | Supported target | NOT RUN |
| Inventor 2023 | Supported target | NOT RUN |
| Inventor 2024 | Supported target | NOT RUN |
| Inventor 2025 | Supported target | NOT RUN |
| Inventor 2026 | Supported target | NOT RUN |
| Inventor 2027 | Primary target | Baseline PASS at df80fd5; dirty worktree PENDING |

Build compatibility is not runtime proof. No version may be described as runtime-verified until its own evidence exists.

`GenerateOnSaveStatus` is reported because it is a 2027 API addition. Expert Export does not change this setting during ordinary SaveCopyAs export, because doing so would alter document behavior without a clear export requirement.

## Dependency safety

Before DXF, STEP or PDF translation, the selected source document is inspected:

1. Read `HasReferencesMissing` when available.
2. Inspect `ReferencedFileDescriptors.DocumentFound`, `ReferencedFileDescriptors.DifferentDocument`, `ReferencedFiles.ReferenceMissing` and `ReferencedDocumentDescriptors.ReferenceMissing` when available.
3. Verify descriptor paths exist on disk and that descriptor paths match the resolved referenced-document paths.
4. Prefer `AllReferencedDocuments` for the complete recursive set.
5. If unavailable, traverse `ReferencedDocuments` recursively.
6. Deduplicate by case-insensitive full path and stop cycles.
7. Stop at 10,000 documents.
8. Fail with `E_MISSING_REFERENCES` when a missing reference is known, a reachable reference has no resolved path, or no usable dependency API is exposed.
9. Log warnings when an optional API is unavailable; warnings alone do not block export when another dependency signal is available.

This check is read-only. It does not resolve links, reload documents, modify paths or save the source.

## Model State update

Model State activation calls `Document.Update2` first. The updater falls back to `Document.Update` only when `Update2` is missing, cannot be invoked with optional/default arguments, throws `NotSupportedException`, or returns COM `E_NOTIMPL`. Other exceptions are propagated to the existing engine error handling instead of being hidden.

## Verification performed in the Linux sandbox

- Focused capability, dependency, updater and Vault-detection tests: **23/23 PASS**.
- Complete engine suite: **478/487 PASS**. The 9 failures are the same pre-existing Windows path/case-sensitivity assumptions observed in the untouched baseline; they are not caused by this change.
- MainAddIn Release build, `net48`: **PASS**, 0 warnings, 0 errors.
- MainAddIn Release build, `net8.0-windows`: **PASS**, 0 warnings, 0 errors.
- MainAddIn Release build, `net10.0-windows`: **PASS**, 0 warnings, 0 errors.
- WPF UI and Automation CLI projects built successfully during solution compilation.
- Delivered PowerShell apply script parses successfully with PowerShell 7.7.1.

These are compile and unit-test results, not Autodesk Inventor runtime evidence.

## Windows/Inventor 2027 acceptance

1. Patch applied with scripted backup: **PASS**.
2. Windows Release build for all target frameworks: **PASS**, 0 warnings, 0 errors.
3. Windows engine tests: **483/483 PASS**.
4. Inventor 2027 positive DXF, STEP and PDF exports: **PASS**.
5. Inventor 2027 missing-reference PDF and STEP exports: **PASS**, both blocked with `E_MISSING_REFERENCES` and zero output files.
6. Dependency diagnostics: **PASS**; the missing PDF case exercised the fail-closed path and the missing STEP case exposed the expected recursive/descriptor APIs.
7. Evidence: `documents/testing/Phase16-Inventor-2027-Runtime-Evidence-20261218.md`.

## Installer lifecycle acceptance

1. Installer contract tests: **PASS**, 44/44.
2. Test installer build: **PASS**, 23.56 MB, SHA256 `CE687361ACE0203F81564FBDD2CAD811FA6DC148510DAB68BC49F055BC9E0118`.
3. Fresh install of the complete 2022ÔÇô2027 test-mode payload: **PASS**.
4. Same-version repair, older-state update, guarded downgrade and clean uninstall: **PASS**.
5. Local and roaming settings hashes remained unchanged: **PASS**.
6. Evidence: `documents/testing/Installer-Lifecycle-Evidence-20261218.md`.

The installer used an isolated AppId, test-mode payload and self-signed development certificate. This is lifecycle evidence, not Inventor runtime evidence or production-signing evidence.

## Vault detection robustness

A read-only probe of `WORKSTATION-A1` confirmed that Autodesk Vault Client Basic 2027 is not installed: no Vault Client directories, uninstall entries, Autodesk Vault registry keys or Vault services were found. `ADPClientService` is an Autodesk platform service, not Vault Client. The add-in's `Vault=NOT_INSTALLED` result is correct.

Detection was nevertheless improved to enumerate `Autodesk\Vault Client` and `Autodesk\Vault Client <year>` directories in both Program Files views, confirm the `Explorer` directory or `Connectivity.Vault.exe`, extract the year from the directory name and exclude Vault Server. Registry detection remains the primary source.

Linux build and focused tests pass. The final Inventor 2027 combined gate passed on this workstation with `-ExpectedVaultState NOT_INSTALLED`; evidence: `documents/testing/Inventor-2027-Final-Compatibility-Evidence-20261218.md`.

## Remaining acceptance before release

1. Inventor 2022 through 2026 clean-VM matrix: **NOT RUN**. These versions are supported targets; do not claim runtime-verified support until each version has evidence.
2. Ribbon runtime gates after the final deployment: **PASS**, including ribbon API, icons, ExpertExportTab and Quick Export/Expert Export UIA buttons (`D:\www\ExpertExport-CompatibilityGate-Inventor2027-20261218_202844`).
3. Decide whether public distribution requires a production-trusted code-signing certificate.
4. Vault Client Basic 2027 is not installed on the tested workstation; `Vault=NOT_INSTALLED` is correct. Vault integration runtime remains NOT RUN and is not required for core export.

## Free-tool policy

The implementation uses native C#, .NET, the Inventor interop already present in the repository, PowerShell and free test tooling. It introduces no mandatory account, activation server, cloud backend, paid SDK, paid API or hosted dependency. Basic anonymous telemetry is subject to legal review; advanced telemetry is opt-in; network delivery remains disabled.

## References

- Autodesk Inventor 2027 API overview: https://blog.autodesk.io/whats-new-in-the-autodesk-inventor-2027-api-feature-highlights-and-enhancements/
- GenerateOnSaveStatus: https://blog.autodesk.io/simplifying-model-state-generation-with-generateonsavestatus-in-autodesk-inventor-2027-api/
- Model States history: https://blog.autodesk.io/porting-guide-from-level-of-details-to-model-states/
- Local interop inspected: `lib/Autodesk.Inventor.Interop.dll` from the handover snapshot.

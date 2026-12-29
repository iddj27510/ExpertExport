# Phase 16 — Inventor 2027 runtime evidence

Date: 2026-12-18
Environment: Windows 11 Home x64, Autodesk Inventor Pro 2027, Vault Client Basic 2027 not installed
Result: **PASS**

## Build and deployment

- Windows Release build: **PASS**, 0 warnings, 0 errors.
- Windows engine tests: **483/483 PASS**.
- Runtime verifier SHA256: `40724BA3AD5044668C22453B268B83FF238871D1DFC11A4E991C3CE78AD79767`.
- Built and deployed `InventorExport.MainAddIn.dll` SHA256: `3A7ADFAAD168FDEC6B445FC0DF937FC92185A3D2BD9E4C8293D1277B983AE18C`.
- Deployment hash matched the build hash.
- Inventor was closed before deployment; a stale test process was force-stopped only after the script confirmed that no non-test documents were open.
- `SilentOperation=true` was enabled for the runtime run and the previous UI state was restored in `finally`.

## Positive exports

| Format | Result | Output |
|---|---|---|
| DXF | PASS | 1 non-empty file |
| STEP | PASS | 1 non-empty file |
| PDF | PASS | 1 non-empty file |

## Missing-reference exports

| Format | Result | Error | Output |
|---|---|---|---|
| PDF | PASS | `E_MISSING_REFERENCES` | 0 files |
| STEP | PASS | `E_MISSING_REFERENCES` | 0 files |

The STEP missing-reference document exposed the expected recursive and descriptor APIs and reported `missingKnown=True`, `missing=True`.

The PDF missing-reference document exposed no usable dependency API (`missingKnown=False`, all dependency API flags false). The fail-closed guard blocked the export instead of producing an unverified file.

## Diagnostic evidence

- Positive DXF/STEP/PDF dependency logs reported `missingKnown=True`, `missing=False`.
- Missing STEP dependency log reported `recursiveApi=True`, `descriptorApi=True`, `referencedFilesApi=True`, `documentDescriptorsApi=True`, `descriptorReferences=2`, `missingKnown=True`, `missing=True`.
- Missing PDF dependency log reported no usable dependency API and was blocked by the fail-closed path.
- Evidence directory: `D:\www\ExpertExport-Phase16-Runtime-20261218_191947`.

## Vault detection robustness

A read-only probe of `WORKSTATION-A1` confirmed that Vault Client Basic 2027 is not installed: no Vault Client directories, uninstall entries, Autodesk Vault registry keys or Vault services were found. `ADPClientService` is an Autodesk platform service, not Vault Client. The add-in's `Vault=NOT_INSTALLED` result is correct.

The detector was improved to enumerate year-specific Vault Client directories in both Program Files views, confirm the Explorer payload, extract the year and exclude Vault Server. Four unit tests were added. Linux solution build passes with 0 warnings/0 errors; focused tests pass 23/23; the full engine suite passes 478/487 with the same 9 pre-existing Windows-path-only failures.

The 2027 compatibility gate should use `-ExpectedVaultState NOT_INSTALLED` on this workstation.

## Remaining gates

- Vault Client Basic 2027 is not installed on the workstation; `Vault=NOT_INSTALLED` is correct. Vault integration runtime evidence is not required for DXF, STEP or PDF export.
- Installer lifecycle gate: **PASS** — 44/44 contract checks and 11/11 lifecycle checks, including fresh install, repair, update, downgrade guard, clean uninstall and settings preservation. Evidence: `documents/testing/Installer-Lifecycle-Evidence-20261218.md`.
- Run the Inventor 2022–2026 runtime matrix on external clean VMs or installed versions. The available workstation has only Inventor 2027.
- Re-run ribbon/runtime gates after the final deployment.
- No tag or release should be created until these gates pass.

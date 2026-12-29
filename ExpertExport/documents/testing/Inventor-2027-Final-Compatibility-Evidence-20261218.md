# Inventor 2027 Final Compatibility Evidence — 2026-12-18

## Scope

Final release-gate re-check for Expert Export 0.8.6 on the primary supported runtime.

- **Host:** Windows 11 Home x64 (`WORKSTATION-A1`)
- **Inventor:** Autodesk Inventor Pro 2027
- **Inventor executable:** `C:\Program Files\Autodesk\Inventor 2027\Bin\Inventor.exe`
- **Plugin root:** `C:\ProgramData\Autodesk\ApplicationPlugins\ExpertExport-2027`
- **Framework:** `net10.0-windows`
- **Expected Vault state:** `NOT_INSTALLED`
- **Detected Vault state:** `NOT_INSTALLED`
- **Gate evidence:** `D:\www\ExpertExport-CompatibilityGate-Inventor2027-20261218_202844`
- **Gate result:** **PASS**

The Vault result matches the read-only workstation probe. Autodesk platform services and Vault integration DLLs are not a Vault Client installation.

## Verification sequence

| Gate | Result | Evidence / notes |
|---|---|---|
| Source build | **PASS** | `Source-Build.log` |
| Runtime export and dependency safety | **PASS** | `Runtime-Export-Dependency.log` |
| Ribbon API and icon readback | **PASS** | Included in `Ribbon-Runtime.log` |
| UI Automation ribbon tab and buttons | **PASS** | Expert Export tab plus Quick Export and Expert Export controls |
| Vault detection | **PASS** | Expected and actual state: `NOT_INSTALLED` |
| Final combined result | **PASS** | `RESULT=PASS` at 2026-12-18 20:35:46 |

## Covered runtime behavior

The passing runtime gate confirms:

1. Positive DXF export creates a real, non-empty output file.
2. Positive STEP export creates a real, non-empty output file.
3. Positive PDF export creates a real, non-empty output file.
4. Missing-reference PDF is rejected with `E_MISSING_REFERENCES` and creates no output.
5. Missing-reference STEP is rejected with `E_MISSING_REFERENCES` and creates no output.
6. Dependency inspection uses the available recursive/reference APIs and fails closed when no trustworthy dependency signal is exposed.
7. The add-in activates without an existing Inventor session and does not open a duplicate Inventor instance.
8. Ribbon commands, icons, context activation, and the UI Automation-visible controls work after the final deployment.
9. Inventor silent-operation and screen-updating state are restored after runtime verification.

## Implemented fixes confirmed by this gate

- Adaptive `Update2` / `Update` selection.
- `AllReferencedDocuments` with recursive `ReferencedDocuments` fallback.
- Reference-file and referenced-document descriptor checks.
- `DifferentDocument` handling for stale COM document handles.
- Fail-closed behavior when no dependency signal is available.
- Year-specific Vault Client directory detection.
- All-file deployment hash comparison before reuse.
- Single Inventor session reuse across runtime and ribbon verifiers.
- Ribbon UIA window selection based on the window containing `ExpertExportTab`.
- Drawing → Assembly → Part document sequence with Part active for final UIA checks.

## Release decision

The **Inventor 2027 runtime, ribbon, dependency-safety, and installer lifecycle gates are PASS**. Release remains blocked only by the unexecuted clean-VM runtime matrix for **Inventor 2022–2026**, unless that scope is explicitly waived by the release owner.

This evidence proves runtime behavior on Inventor 2027. It does **not** claim runtime verification on Inventor 2022–2026.

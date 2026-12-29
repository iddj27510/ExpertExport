# Inventor 2022–2026 Runtime Matrix Waiver — 2026-12-19

## Decision

The release owner explicitly waived execution of the clean-VM runtime matrix for Autodesk Inventor 2022, 2023, 2024, 2025 and 2026.

This waiver is a release-scope decision. It does not convert build-target support into runtime-verified support.

## Accepted support claim

- **Inventor 2027:** runtime-verified on Windows 11 Home x64, including DXF/STEP/PDF exports, missing-reference blocking, dependency safety, ribbon API/icons and UIA controls.
- **Inventor 2022–2026:** build targets only. Runtime behavior on those versions remains **NOT RUN** and is **not claimed as verified**.

## Gate status after waiver

| Gate | Status |
|---|---|
| Installer contract | **PASS**, 44/44 |
| Installer lifecycle | **PASS**, 11/11 |
| Inventor 2027 source build | **PASS** |
| Inventor 2027 export/dependency runtime | **PASS** |
| Inventor 2027 ribbon/icon/UIA runtime | **PASS** |
| Inventor 2022–2026 runtime matrix | **NOT RUN — WAIVED** |
| Production-signing decision | Pending |
| Final release approval | Pending |

## Release wording constraint

Any release notes or support documentation must state:

> Runtime-verified on Autodesk Inventor 2027 / Windows 11. Inventor 2022–2026 are build targets and have not been runtime-verified in this release cycle.

Do not state that Inventor 2022–2026 runtime support was tested or passed.

## Future validation

The waiver applies to the current release cycle only. A future claim of runtime-verified Inventor 2022–2026 support requires the clean-VM matrix defined in `Inventor-2022-2027-Runtime-Matrix-Plan-20261219.md`.

## Related evidence

- `Inventor-2027-Final-Compatibility-Evidence-20261218.md`
- `Installer-Lifecycle-Evidence-20261218.md`
- `D:\www\ExpertExport-CompatibilityGate-Inventor2027-20261218_202844`

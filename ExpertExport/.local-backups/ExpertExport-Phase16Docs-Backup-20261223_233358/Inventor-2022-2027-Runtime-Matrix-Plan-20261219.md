# Inventor 2022–2027 runtime matrix plan — 2026-12-19

## Purpose

Verify that the current Expert Export source builds, deploys and runs on each supported Inventor year without claiming that a successful build is runtime proof.

Primary target: Autodesk Inventor Professional 2027 on Windows 11.
Compatibility targets: Inventor 2022–2027.
Cost constraint: local Windows test machines/VMs and existing free tooling only; no paid service or hosted dependency.

## Environment availability

The current workstation has only Windows 11 Home x64 and Autodesk Inventor Professional 2027. Inventor 2022–2026 cannot be verified on this machine. Those rows require external clean VMs or other licensed installations; until then they remain `NOT RUN`.

A read-only probe confirmed that Vault Client Basic 2027 is not installed: no Vault Client directories, uninstall entries, Autodesk Vault registry keys or Vault services were found. `Vault=NOT_INSTALLED` is correct. The 2027 gate should be run with `-ExpectedVaultState NOT_INSTALLED`.

## Target-framework mapping

| Inventor | Target framework | Expected plugin root |
|---|---|---|
| 2022 | `net48` | `C:\ProgramData\Autodesk\ApplicationPlugins\ExpertExport-2022` |
| 2023 | `net48` | `C:\ProgramData\Autodesk\ApplicationPlugins\ExpertExport-2023` |
| 2024 | `net48` | `C:\ProgramData\Autodesk\ApplicationPlugins\ExpertExport-2024` |
| 2025 | `net8.0-windows` | `C:\ProgramData\Autodesk\ApplicationPlugins\ExpertExport-2025` |
| 2026 | `net8.0-windows` | `C:\ProgramData\Autodesk\ApplicationPlugins\ExpertExport-2026` |
| 2027 | `net10.0-windows` | `C:\ProgramData\Autodesk\ApplicationPlugins\ExpertExport-2027` |

The runner enforces this mapping and fails if a different framework is selected.

## Prerequisites on each clean VM

1. Windows 10 or Windows 11 with only the target Inventor version installed.
2. .NET SDK capable of building the selected target framework and PowerShell 7.
3. A clean Expert Export repository restore at the exact candidate commit.
4. Standard Inventor templates under `C:\Users\Public\Documents\Autodesk\Inventor <year>\Templates\en-US`.
5. No unrelated Expert Export plugin deployment in the target plugin root.
6. No unrelated Inventor documents open. The deployment verifier closes only confirmed test documents and refuses to force-stop Inventor when non-test documents are open.

Use a non-empty part fixture when available. If the supplied sample fixture is absent, the gate falls back to the installed `Standard.ipt` template and records that choice in the report.

## Runner

Canonical runner: `scripts/verification/inventor_compatibility_gate.ps1`.

Run once per clean VM. Replace paths only when the local layout differs.

```powershell
pwsh -NoProfile -ExecutionPolicy Bypass -File `
  'D:\Projects\Autodesk\Add-in\ExpertExport\scripts\verification\inventor_compatibility_gate.ps1' `
  -Repo 'D:\Projects\Autodesk\Add-in\ExpertExport' `
  -OutputRoot 'D:\www' `
  -ExpectedYear 2022
```

Repeat with `-ExpectedYear 2023` through `-ExpectedYear 2027` on the corresponding VM.

Final re-check on the available workstation:

```powershell
pwsh -NoProfile -ExecutionPolicy Bypass -File `
  'D:\Projects\Autodesk\Add-in\ExpertExport\scripts\verification\inventor_compatibility_gate.ps1' `
  -Repo 'D:\Projects\Autodesk\Add-in\ExpertExport' `
  -OutputRoot 'D:\www' `
  -ExpectedYear 2027 `
  -ExpectedVaultState NOT_INSTALLED
```

Optional explicit parameters:

```powershell
-ExpectedVaultState NOT_INSTALLED `
-InventorExe 'C:\Program Files\Autodesk\Inventor 2025\Bin\Inventor.exe' `
-PluginRoot 'C:\ProgramData\Autodesk\ApplicationPlugins\ExpertExport-2025' `
-Framework 'net8.0-windows' `
-PositiveFixture 'D:\fixtures\NonEmptyPart.ipt' `
-PartFixture 'C:\Users\Public\Documents\Autodesk\Inventor 2025\Templates\en-US\Standard.ipt' `
-AssemblyFixture 'C:\Users\Public\Documents\Autodesk\Inventor 2025\Templates\en-US\Standard.iam' `
-DrawingFixture 'C:\Users\Public\Documents\Autodesk\Inventor 2025\Templates\en-US\Standard.idw'
```

## Required PASS criteria

For every Inventor year, the gate must report:

1. Correct Inventor year detected from the activation log.
2. Correct target framework selected.
3. Publish and deployment hash match.
4. Positive DXF, STEP and PDF exports succeed with at least one non-empty output file.
5. Missing-reference PDF and STEP exports fail with `E_MISSING_REFERENCES` and create zero output files.
6. Dependency diagnostics show a usable signal or the fail-closed path.
7. Inventor `SilentOperation` and `ScreenUpdating` are restored in `finally`.
8. Standard Expert Export ribbon tab, Export/Help/Feedback panels, command definitions, tooltips, shortcuts and contextual Quick Export visibility pass.
9. UI Automation finds and invokes the Expert Export tab and expected buttons.
10. Activation log contains `Activate: PASS` and no `Activate: FAIL`.

A single FAIL keeps the release gate closed. Record the generated `Summary.json`, report and activation logs as evidence.

## Current evidence status

- Inventor 2027 Phase 16 export/dependency runtime: **PASS**.
- Vault Client Basic 2027: **NOT INSTALLED**; read-only probe confirms `Vault=NOT_INSTALLED` is correct.
- Inventor 2027 export/dependency runtime: **PASS**.
- Inventor 2027 ribbon runtime: **PASS**, including ExpertExportTab and Quick Export/Expert Export UIA buttons.
- Combined final gate: **PASS** with `-ExpectedVaultState NOT_INSTALLED`; evidence `D:\www\ExpertExport-CompatibilityGate-Inventor2027-20261218_202844`.
- Inventor 2022–2026 complete matrix: **NOT RUN — WAIVED** by the release owner for the current release cycle; those versions remain build targets only.
- Installer lifecycle: **PASS**, but installer test-mode payload is not runtime compatibility evidence.

No tag, release or claim of runtime-verified Inventor 2022–2026 support should be created until all six compatibility runs pass.

## Release-owner waiver — 2026-12-19

The release owner explicitly waived execution of the Inventor 2022–2026 clean-VM matrix for the current release cycle. See `Inventor-2022-2026-Runtime-Matrix-Waiver-20261219.md`.

The waiver does not create runtime evidence. Release wording must identify Inventor 2027 as runtime-verified and Inventor 2022–2026 as build targets only.

# Expert Export v0.8.8 — Release Notes

## Version note

`v0.8.8` is published at commit `ee919237efda415f266cdbe4f0f0d567dd165928`. `v0.8.7` and all earlier published tags/releases remain immutable.

Release: https://github.com/iddj27510/Expert-Export/releases/tag/v0.8.8

## Overview

Expert Export v0.8.8 is a FREE, local-first and offline release for Autodesk Inventor. This release focuses on maintainability, regression safety and measurable quality without changing Inventor COM ownership or STA requirements.

## Highlights

- Shared DXF, STEP and PDF export file transaction handling.
- Safer output staging, verification, race protection and cleanup.
- `InventorDocumentCollector` helper extraction.
- `SystemInventoryService` registry-probe extraction.
- `MainWindow` resource and control extraction.
- `MainViewModel` partial decomposition.
- Centralized runtime limits and application paths.
- Centralized repeated UI text while preserving localization behavior.
- Fake Inventor API contract tests that run without Inventor or a COM host.
- WPF UI Automation tests for key MainWindow controls and commands.
- Coverlet coverage baselines for Engine and UI test suites.
- Performance baselines for core runtime operations.

## Verification

Final Windows quality gate:

- `RESTORE=PASS`
- `BUILD=PASS`
- `ANALYZERS=PASS`
- `ENGINE_TESTS=PASS`
- `UI_TESTS=PASS`
- `RESULT=PASS`

Coverage baseline:

- Engine: 86.02% line / 70.45% branch.
- UI: 14.46% line / 10.03% branch.

Performance baseline: PASS across filename template resolution, document unit conversion, export scope planning, output layout resolution and output path reservation.

Release automation:

- Source build, full tests, installer contract, installer lifecycle and CI static checks PASS.
- Publish matrix PASS for `net48`, `net8.0-windows` and `net10.0-windows`.
- Unsigned installer PASS.
- Release package, commit, push, tag, GitHub release and post-release verification PASS.

Evidence:

- Quality: `D:\www\ExpertExport-Quality-Verification-20261219_070827`
- Inventor 2027 runtime: `D:\www\ExpertExport-CompatibilityGate-Inventor2027-20261219_065931`
- Coverage: `D:\www\ExpertExport-Coverage-20261219_070901\Coverage-Summary.txt`
- Performance: `D:\www\ExpertExport-Performance-20261219_070916\Performance-Summary.txt`
- Release automation: `D:\www\ExpertExport-Release-v0.8.8-20261219_070958`

## Compatibility statement

- **Runtime-verified:** Autodesk Inventor Professional 2027 on Windows 11 Home x64.
- **Build targets only:** Inventor 2022, 2023, 2024, 2025 and 2026. These versions are included in the package but are not described as runtime-tested.
- Windows 10 and Autodesk Apprentice are not claimed as runtime-verified configurations.

The release owner explicitly waived the Inventor 2022–2026 clean-VM runtime matrix for this release cycle.

## Distribution and signing

- Release type: unsigned $0 release.
- Production signing: not claimed.
- Installer: `ExpertExport-Setup-0.8.8.exe`
- Installer SHA256: `DC0B894639D91C6421645770D0277F6E6B87CCBAA844A18501B5D3E787918FA7`
- Release ZIP and checksums are included in the GitHub release assets.
- Existing tags, releases and release assets are immutable.

## Known follow-ups

- Optimize `OutputPathReserve` collision/version filesystem checks.
- Increase UI coverage selectively around high-risk view-model and WPF branches.
- Keep the recorded performance baseline for future release comparisons.

## Post-release addendum — 2026-12-19

The published tag and release assets above remain immutable. Post-release installer hardening was applied on `codequality/v0.8.8`:

- Mandatory previous-version cleanup before installation; cleanup failure aborts installation.
- Installer contract tests: 55/55 PASS.
- Isolated installer lifecycle: 12/12 PASS.
- Local guarded production installer SHA256: `EC6D86F9410080C9FDEDA63CA51337E7ED3F64292CD8F8E2E2AD00F7708D46C9`.
- Final installed state: one Expert Export 0.8.8 installation; zero residuals/errors.
- PR #2 remains open because GitHub Actions jobs did not start due to the account billing/spending-limit blocker.

The local guarded rebuild is documented separately and does not replace the published release asset.

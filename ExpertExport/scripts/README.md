# Expert Export Scripts

Updated: 2026-12-24
Owner: ExpertExport maintainers
Last reviewed: 2026-12-24
Status: CURRENT

## Active folders

- `build/`: restore, build, publish, deploy and environment checks.
- `installer/`: interop deployment and installer support scripts.
- `tests/`: runtime, UI and task gate drivers.
- `verification/`: source, runtime, compatibility and release gates.
- `security/`: CI, static and PowerShell policy validation.
- `automation/`: PowerShell module and JSON workflow examples.
- `support/`: local support-log collection.
- `legal/`: SBOM generation.
- `operations/`: inventory and operational helpers.
- `archive/`: superseded timestamped scripts, evidence only.

## Task #53 entry points

- `tests/run_task53_telemetry_tests.ps1`: Windows build, Engine/UI tests and static no-network/no-disk telemetry gate.
- `verification/task53_telemetry_runtime_verify.ps1`: isolated Inventor 2027 telemetry runtime smoke.

## Repository-root installer guard

- `../installer/ExpertExport-RemovePreviousVersions.ps1`
- `../installer/tests/installer_contract_tests.ps1`
- `../installer/tests/installer_smoke_test.ps1`

Run `installer/Test-PreviousVersionGuard.ps1` to execute the helper self-test and installer contract suite.

## Archive policy

Archived files are historical evidence and must not be used as current operational entry points.

## Verification

- `docs/verify_documentation.ps1`: documentation consistency, required files, links and versioning.
- `security/validate_powershell_policy.ps1`: PowerShell parse, non-interactive, append-redirection, try/catch and clipboard policy.

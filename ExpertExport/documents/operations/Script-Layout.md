# Expert Export Script Layout

Updated: 2026-12-24
Owner: ExpertExport maintainers
Last reviewed: 2026-12-24
Status: CURRENT

```text
scripts/
  build/          build, clean, publish, deploy and environment verification
  installer/      interop deployment and installer support scripts
  tests/          runtime, UI and task gate drivers
  docs/           documentation verification
  release/        release signing helpers
  verification/   source, runtime, compatibility and release-consistency gates
  security/       CI, static and PowerShell policy validation
  automation/     PowerShell module and JSON workflow examples
  support/        local support-log collection
  legal/          SBOM generation
  operations/     inventory and operational helpers
  archive/        superseded timestamped scripts, evidence only
```

Repository-root installer files:

- ``installer/ExpertExport.iss``
- ``installer/ExpertExport-RemovePreviousVersions.ps1``
- ``installer/build_installer.ps1``
- ``installer/tests/installer_contract_tests.ps1``
- ``installer/tests/installer_smoke_test.ps1``
- ``installer/wix/``

Archived scripts must not be used as current operational entry points.

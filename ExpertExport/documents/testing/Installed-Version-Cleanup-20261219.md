# Installed Expert Export Version Cleanup — 2026-12-19

## Final result

`RESULT=PASS`

```text
MODE=EXECUTE
INSTALLATIONS_FOUND=1
KEPT=0.8.8
UNINSTALL_CANDIDATES=0
ACTIONS=0
RESIDUALS=0
ERRORS=0
RESULT=PASS
```

## Removal execute

```text
MODE=EXECUTE
INSTALLATIONS_FOUND=2
KEPT=0.8.8
UNINSTALL_CANDIDATES=1
ACTIONS=4
RESIDUALS=0
ERRORS=0
```

The stale per-user Expert Export 0.8.6 smoke registration was removed. Its uninstaller was already missing, so the helper performed manual registry/file cleanup while protecting the retained 0.8.8 installation.

## Retained installation

- Display name: Expert Export
- Version: 0.8.8
- Scope: perMachine
- Hive/view: HKLM / Registry64
- AppId: `8F3C1A24-6B7E-4D19-9C0A-2E5F7B1D4A11`
- Install location: `C:\ProgramData\Autodesk\ApplicationPlugins\`
- Uninstaller: `C:\ProgramData\Autodesk\ApplicationPlugins\unins000.exe`

## Evidence

- Final verification report: `D:\www\ExpertExport-Installation-Cleanup\20261219_081408\Report.txt`
- Removal report: `D:\www\ExpertExport-Installation-Cleanup\20261219_081318\Report.txt`
- Read-only diagnostic: 161 rows, 0 errors.

# Inventor Apprentice Server integration — V1 boundary

Updated: 2026-12-28
Owner: ExpertExport maintainers
Status: CURRENT

## Purpose

Inventor Apprentice Server is an optional Autodesk Inventor COM component for read-only, headless document inspection. Expert Export V1 intentionally does not load or activate Apprentice COM. Full Inventor remains the only authoritative path for sheet-metal unfold and DXF export.

## V1 behavior

- Expert Export detects COM registration for `Inventor.ApprenticeServer` for status reporting only, with legacy ProgID fallbacks for older installations.
- About, Sys and support bundles may show `NOT_INSTALLED` or `REGISTERED_BUT_UNAVAILABLE`.
- The service reports version and probe status as `DISABLED`.
- No Apprentice COM object is created in the Inventor add-in process.
- No Apprentice preflight, feature count or surface-body count is produced by V1.
- Apprentice installation, registration or failure never changes export authority.
- No document content is uploaded.

## Contribution diagram

```text
DXF export request
       |
       v
Full Inventor document open
       |
       v
Sheet-metal unfold
       |
       v
DXF DataIO
       |
       v
Existing verification

Apprentice COM: not loaded by Expert Export V1
```

## Installation assistant boundary

The installation assistant can open official Autodesk download pages, verify an Autodesk-signed installer, start the installer with UAC and run registration/repair. Those actions install or repair the optional operating-system component; they do not enable Apprentice COM inside Expert Export V1.

## Verification

- `ApprenticeServerServiceTests.V1NeverActivatesApprenticeCom` verifies the disabled service contract.
- `scripts/verification/apprentice_v1_boundary_gate.ps1` verifies that V1 reports `DISABLED`, creates no feature/body counts and does not claim installed-branch runtime support.
- Installed-branch install/repair assistant smoke on Apprentice Server 2027: PASS. The assistant reports `REGISTERED_BUT_UNAVAILABLE`, `Version: DISABLED`, `Registered: True`, `Available: False` and no Apprentice COM module is loaded. Evidence: `D:\www\ExpertExport-ApprenticeAssistantInstalledBranchSmokeV4-20261228_025521`.
- The Apprentice COM runtime probe remains `NOT RUN` and `DISABLED` by design; it is not a claimed V1 runtime path.

## Historical evidence

The 2026-12-17 Apprentice evidence predates the V1 disable boundary. It is retained as historical evidence only and must not be used to claim current installed-branch behavior.

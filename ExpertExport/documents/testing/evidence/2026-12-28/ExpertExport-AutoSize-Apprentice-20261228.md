# Expert Export v0.8.16 auto-size and Apprentice verification

Date: 2026-12-28
Scope: local source, tests, quick deploy and Inventor 2027 installed-branch assistant smoke
Commit: NONE
Push: NONE
Tag: NONE
Release: NONE
Marketplace publication: NONE

## Grid auto-size

- CandidateGrid and QueueGrid always auto-size rows and columns.
- Manual row and column resize is disabled.
- DataGridColumnSizer observes item, property, data-context, load, size and scroll changes.
- Targeted UI tests: 8 passed.
- Full UI tests: 185 passed, 7 expected Inventor runtime skips, 0 C# warnings.
- Evidence: `D:\www\ExpertExport-AutoSizeWarningCleanupV2-20261228_024454\UI-Full-Tests.log`

## Apprentice Server 2027

- Standalone installation detected through Autodesk uninstall records and COM registration.
- COM ProgIDs: `Inventor.ApprenticeServer`, `Inventor.ApprenticeServer.1`.
- Source detection corrected to `Inventor.ApprenticeServer` with legacy fallbacks.
- Apprentice service tests: 4 passed.
- Quick build/deploy: PASS to `C:\ProgramData\Autodesk\ApplicationPlugins\ExpertExport-2027`.
- Installed-branch assistant smoke: PASS.
- Assistant report: `Status: REGISTERED_BUT_UNAVAILABLE`, `Version: DISABLED`, `Registered: True`, `Available: False`.
- Registration tool: `C:\Program Files\Autodesk\Inventor Apprentice Server 2027\Bin\ApprenticeRegSvr.exe`.
- Verify action: PASS.
- Apprentice COM module delta: 0.
- Evidence: `D:\www\ExpertExport-ApprenticeAssistantInstalledBranchSmokeV4-20261228_025521`.

## V1 boundary and documentation

- Apprentice V1 disabled-boundary gate: PASS.
- Documentation verifier: PASS.
- Evidence: `D:\www\ExpertExport-ApprenticeV1GatesV2-20261228_025714`.

## Boundary

Expert Export V1 does not activate Apprentice COM. Full Inventor remains authoritative for sheet-metal unfold and DXF export. The installed-branch PASS applies only to the install/repair assistant and registration/status detection.
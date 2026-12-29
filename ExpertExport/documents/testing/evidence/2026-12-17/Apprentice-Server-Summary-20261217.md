# Apprentice Server integration evidence

Date: 2026-12-17

## Implemented

- Optional COM detection for `Inventor.ApprenticeServerAddIn`.
- Read-only source probe for feature and surface-body counts.
- Best-effort DXF preflight logged to `ExpertExport_Activate.log`.
- About and Sys status plus installation guidance.
- Support bundle environment lines.
- Architecture and installation documentation.

## Runtime result on Inventor 2027

- Apprentice status: **NOT_INSTALLED**.
- Positive DXF control: PASS; geometric sanity PASS.
- Empty Motor Bracket control: `E_DXF_NO_GEOMETRY`.
- Apprentice preflight log entries: 2; both recorded `NOT_INSTALLED`.
- Sys section/status/guidance: PASS.
- Support status lines: PASS.
- About text: `Not installed - optional. Open Sys for installation guidance.`
- Harness result: PASS.

## Verification boundary

The not-installed fallback path is verified. The installed Apprentice read-only probe path is implemented and compiled but is **NOT RUNTIME VERIFIED** because Apprentice Server is not installed on the test machine. Apprentice remains optional and never replaces full Inventor unfold/DXF export.

## Build and deploy

- Build: PASS, 0 warnings / 0 errors.
- Tests: PASS, 443/443.
- Inventor 2027 publish/deploy: PASS.
- Deployed MainAddIn SHA256: `B43015EC1E03EC497A3401200EF94D2B7D16E4307F04E4176DFE9A9A3F064AB2`.
# Expert Export — Quick Start

Expert Export helps you collect supported sheet-metal parts, export DXF files, verify the results and generate a local session summary from Autodesk Inventor.

## Verified environment

- Autodesk Inventor 2027 on Windows 11 x64: runtime verified for the recorded tests.
- Inventor 2022–2026 and Windows 10: not runtime verified.
- Build success alone is not runtime compatibility proof.

## Before installation

- Close Inventor.
- Download the installer only from the official listing.
- Verify the published SHA256 hash.
- The current EXE/MSI are unsigned. Windows may show **Unknown publisher** or SmartScreen warnings.
- Do not disable SmartScreen or Windows security features. Scan the installer with trusted security software.

## Install

1. Run the EXE or MSI installer as Administrator.
2. Follow the installer prompts.
3. Open Inventor 2027.
4. Open the **Expert Export** ribbon tab.

## Collect and export

1. Open a supported sheet-metal part.
2. Click **Collect**.
3. Review the candidate list and naming preview.
4. Select the rows to export.
5. Choose the output folder and DXF settings.
6. Click **Export DXF**.
7. Review the exported, skipped and failed counts.

## Verify

1. Click **Verify DXF**.
2. Review the verification result.
3. Verification is structural; it is not a substitute for geometric review in CAD.

## Summary

1. Click **Summary** to display the session summary.
2. Use **Copy** to copy it.
3. Use **Save .txt** to write `ExpertExport-Summary-yyyyMMdd-HHmmss-fff.txt` to the configured output folder.

## Privacy and diagnostics

- Documents are processed locally.
- Telemetry is OFF by default and requires explicit opt-in.
- Version 0.3.1 does not upload telemetry to a production endpoint.
- Diagnostic logs and support bundles may contain local paths. Review them before sharing.

## Troubleshooting

- If the ribbon is missing, confirm the installed Inventor version and reopen Inventor.
- If export is blocked, check folder permissions, file locks and output-name collisions.
- If verification fails, inspect the DXF and the local diagnostic log.
- For help, contact **iddjiddj1@gmail.com** with Inventor version, Windows version and a concise issue description. Do not send confidential drawings unless necessary.
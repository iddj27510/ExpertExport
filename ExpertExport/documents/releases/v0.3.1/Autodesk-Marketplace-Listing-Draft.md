# Expert Export for Autodesk Inventor — Marketplace Listing Draft

## Basic information

- **Product name:** Expert Export for Autodesk Inventor
- **Version:** 0.3.1
- **Publisher:** Jugoslav Ilić
- **Support email:** iddjiddj1@gmail.com
- **Country:** Serbia
- **Category:** Manufacturing / CAD productivity / DXF export
- **Price:** Free for version 0.3.1. Optional monthly or yearly subscription may be offered later under separate terms. Voluntary donations may be accepted through an external publisher link; donations are not required and unlock no features.

## Compatibility

- **Runtime verified:** Autodesk Inventor 2027 on Windows 11 Home.
- **Operating system:** Windows 11 x64 runtime-verified for the recorded tests; Windows 10 not verified.
- **Inventor 2022–2026:** packages are included but not runtime-verified. Do not list them as verified compatibility until testing is complete.

## Short description

Batch collect supported sheet-metal parts, export DXF files, verify exported drawings, and generate local summaries directly from Autodesk Inventor.

## Long description

Expert Export is a desktop add-in for Autodesk Inventor that helps you prepare repeatable DXF exports from supported sheet-metal parts.

### Main features

- Collect supported sheet-metal parts from the active Inventor session.
- Preview planned DXF file names before export.
- Export selected candidates to DXF.
- Configure DXF version, layers, file-name template, and collision behavior.
- Verify exported DXF files.
- Generate a local session summary.
- Keep diagnostic logs and evidence locally on your computer.

### Privacy

Expert Export processes your documents locally. Telemetry is disabled by default. Version 0.3.1 does not upload telemetry to a production endpoint and does not send document contents, geometry, DXF contents, file paths, or document names to a production telemetry service.

### Important unsigned-build notice

This package is not digitally signed with a trusted Authenticode certificate. Windows SmartScreen or User Account Control may display **Unknown publisher** or a similar warning.

Users should:

- download only from the official Autodesk Marketplace listing;
- verify the published SHA256 hash before installation;
- avoid disabling SmartScreen or Windows security features;
- scan the installer with Microsoft Defender or another trusted security product.

## Quick-start guide

1. Install Expert Export as Administrator.
2. Open Autodesk Inventor 2027.
3. Open the Expert Export panel from the Inventor ribbon.
4. Open a supported sheet-metal part.
5. Use **Collect** to find candidates.
6. Select the candidates you want to export.
7. Choose the DXF output folder and file-name settings.
8. Click **Export DXF**.
9. Use **Verify DXF** to check the exported files.
10. Use **Summary** to generate a local report.

## Support

For installation or usage help, contact:

**iddjiddj1@gmail.com**

Include your Inventor version, Windows version, and a description of the issue. Do not send confidential drawings unless necessary.

## Submission assets checklist

- [ ] EXE installer
- [ ] MSI installer
- [ ] SHA256SUMS.txt
- [ ] Release notes
- [ ] Unsigned release notice
- [ ] Privacy Policy
- [x] Product icon
- [x] Screenshots of Collect, Export, Verify, and Summary
- [x] Quick-start text
- [ ] Support email
- [ ] Autodesk confirmation that unsigned packages are accepted

## Notes for submission

- Keep the compatibility statement limited to Inventor 2027 until other versions are runtime-tested.
- Do not claim that the installer is signed or trusted.
- Do not ask users to disable Windows security features.
- Wait for Autodesk confirmation before submitting the unsigned package.
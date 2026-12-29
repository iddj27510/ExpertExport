# Expert Export v0.8.5 release status

Date: 2026-12-17
Status: RELEASED

PASS:
- Version consistency: 0.8.5.
- Build with warnings as errors: 0 warnings, 0 errors.
- Automated tests: 453/453.
- ZIP/EXE/MSI packaging and SHA256 verification.
- Inventor 2027 deployment and deployed MainAddIn hash match.
- Manual Inventor 2027 Reset to Defaults confirmation and reset behavior.
- Manual Inventor 2027 Escape closes the main Expert Export window.
- Welcome guide persists dismissal when closed with X or Escape.
- Local Usage Insights notice persists acknowledgement when closed with X or Escape.
- Escape closes every WPF window.
- MSI upgrade, repair and uninstall lifecycle.
- EXE fresh install, reinstall and uninstall lifecycle.
- Settings preservation across MSI and EXE lifecycle.
- Final installed MainAddIn hash matches the candidate.
- No Reset to Defaults operation occurred during the final lifecycle run.

PENDING BEFORE v0.8.5 TAG/GITHUB RELEASE:
- None.

External v1.0.0 gates remain open:
- Inventor 2022-2026 and Windows 10 clean-VM runtime evidence.
- Manual DPI 150%/200%, High Contrast and screen-reader sign-off.
- Pro automation with a valid licence.
- Apprentice Server installed branch.
- Production signing/legal/Autodesk approval.

RELEASE PUBLICATION:
- Tag: v0.8.5
- Release commit: 8c2192aa245d84578c5f07eaba354cbc6f6b29fe
- Release URL: https://github.com/iddj27510/Expert-Export/releases/tag/v0.8.5
- Published: 2026-12-17 10:03:30 +01:00

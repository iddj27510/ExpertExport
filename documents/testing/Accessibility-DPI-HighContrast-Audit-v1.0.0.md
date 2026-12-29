# Expert Export — Accessibility, DPI and High Contrast Audit

Updated: 2026-12-16
Current release baseline: v0.6.0

## Automated audit
Status: **PASS for the recorded Inventor 2027 / Windows 11 run**

Covered:
- AutomationId presence for main and Feedback controls.
- Accessible names.
- Keyboard focusability.
- Tab navigation.
- Polite live status region.
- DPI reporting.
- High Contrast state detection.
- Dynamic SessionSummary accessible-name binding.

The SessionSummary dynamic UI Automation Name binding is a required regression check and must not be replaced with a static accessible name.

## Manual gates still open
- 150% DPI layout and text clipping.
- 200% DPI layout, minimum window and column sizing.
- High Contrast visual contrast for all states.
- Screen-reader reading order and control names.
- Rendered control metrics and exact state colors.

## Execution
```powershell
pwsh -NoProfile -ExecutionPolicy Bypass -STA -File .\scripts\ExpertExport-Accessibility-Audit-20261215.ps1 `
  -Repo D:\projects\Autodesk\Add-in\ExpertExport
```

The v1.0.0 QA evidence script also runs this audit and stores the complete log.

## Promotion rule
Do not mark v1.0.0 accessibility complete until the manual gates are signed off with screenshots or recorded assistive-technology output.


ACCESSIBILITY_UPDATE_20261216
Automated UI smoke does not replace manual accessibility sign-off.
DPI 150%/200%, High Contrast, keyboard-only and screen-reader checks remain PENDING.
Use the v08 Manual-VM-Signoff script and require evidence for every PASS.

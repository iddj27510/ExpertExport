# Expert Export — Known Issues

Updated: 2026-12-16
Current release: v0.7.0

## Unsigned installers
The EXE and MSI are not digitally signed. Windows SmartScreen or antivirus software may show additional warnings. Autodesk confirmed that unsigned installer packages are accepted for Marketplace submission in APS Support request 36147. Signing remains optional future work.

## Compatibility limits
- Runtime-verified: Inventor 2027 / Windows 11 for the recorded v0.6.0 tests.
- Inventor 2022-2026: build targets exist, but runtime support is NOT VERIFIED.
- Windows 10: runtime support is NOT VERIFIED.
- Do not treat multi-target build success as runtime compatibility proof.

## DXF/STEP verification scope
DXF/STEP Verify checks exchange-file structure and basic geometric sanity such as finite coordinates, positive radii, entity references and non-zero geometry bounds. It does not replace a full CAD-kernel BRep validation and does not prove dimensional accuracy, manufacturing suitability or compliance with a specific shop standard. Review exported files before production use.

## Accessibility
Automated checks cover AutomationId, accessible names, focusability, Tab navigation and live status. Manual 150%/200% DPI, High Contrast and screen-reader sign-off remain pending for v1.0.0.

## Telemetry and privacy
Telemetry is OFF by default. Production telemetry upload is inactive. Support and feedback packages are created locally and shared only by the user. Logs and manifests may contain local paths; review them before sharing.

## GitHub Actions and CodeQL
GitHub Actions and CodeQL are NOT RUN because GitHub billing/spending-limit failure blocked execution. Local static, security, build, test and documentation gates passed.

## Autodesk submission
The local submission bundle is ready. Autodesk Publisher Center submission has NOT been performed and requires manual review plus final publisher approval.


## Current release blockers — 2026-12-16

- Pro Automation runtime requires a valid Pro licence.
- Inventor 2022–2026 and Windows 10 clean-VM evidence is pending.
- Manual VM/DPI/High Contrast/screen-reader checks are deferred to the final phase.
- Production signing, Autodesk App ID/live entitlement and publisher legal approvals are open.
- No v1 tag, release or Autodesk submission is authorized.

## Optional AI availability — 2026-12-16

AI is optional. The absence of an AI provider, API key or network service is not a defect and must not block export or other core features.

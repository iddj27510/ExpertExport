# Expert Export v0.3.1

> **UNSIGNED BUILD:** This package is not digitally signed with a trusted Authenticode certificate. Windows may show an Unknown publisher warning. Verify the SHA256 hash before installation.

## Release scope
- Automatic language detection from Windows UI culture; no language selector or persisted Language setting.
- First-run onboarding, accessibility names, keyboard bindings, high contrast and DPI manifest support.
- Support bundle, diagnostics, log rotation and standalone evidence collector.
- Hardened DXF export/verify, Model State restore, filename tokens and closed-profile validation.
- Fresh unsigned EXE/MSI for Inventor 2022-2027 targets.
- CleanVM kit and expected hash manifest prepared.

## Runtime status
- Inventor 2027 on Windows 11: PASS for recorded Phase 6 tests.
- Fresh v0.3.1 local Inventor 2027 EXE/MSI lifecycle: PASS; original state restored.
- Full runtime/telemetry suite: PASS at cbd252b4; original state restored.
- Inventor 2022-2026: packaged but not runtime-verified.
- Windows 10: not verified.
- Fresh v0.3.1 clean-VM installer lifecycle: not rerun.

## Signing and submission
- Public trusted signing is not currently planned because no certificate purchase is authorized.
- Autodesk must confirm whether unsigned EXE/MSI packages are accepted before submission.
- Self-signed development certificates are test-only and must not be presented as trusted signing.
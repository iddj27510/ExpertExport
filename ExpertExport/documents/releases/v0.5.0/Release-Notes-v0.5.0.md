# Expert Export v0.5.0 - Unreleased

Status: local session history candidate; not tagged, published or submitted.

## Added
- Local-only SQLite session history with default OFF and explicit opt-in.
- Session history UI: Save Current, Refresh, Export JSON, Delete and Delete All.
- Pro-gated recording only; read, export and delete remain available without active Pro.
- History error handling that cannot break DXF export.
- Settings persistence for the history opt-in flag.
- Unit coverage for default OFF and settings round-trip.

## Unchanged
- All existing DXF export, verification, summary, preset and privacy features remain free and ungated.
- Basic/Standard/Advanced remain UI complexity preferences, not licence tiers.
- No billing, network licence activation or recurring payment was added.
- Installer remains unsigned and version-driven by the AddIn .csproj.

## Verification
- Unit tests, full multi-target build, publish and unsigned MSI build are required before release.
- Final results and MSI SHA256 are recorded in documents/testing/v0.5.0-Build-Evidence-20261215.txt.
- Fresh install, repair, upgrade and uninstall lifecycle remains a separate release gate.

## Release status
- No tag, GitHub release, deployment or Autodesk submission is authorized by this change.
- Inventor 2022-2026 and Windows 10 clean-VM runtime validation remain required.
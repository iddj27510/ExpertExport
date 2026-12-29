# Free/Pro licensing - phase 2 (v1.0.0)

## Scope

Phase 2 connects the signed offline license service from phase 1 to the existing
entitlement model and the add-in user interface.

## Product boundary

Free remains the full manual workflow:

- DXF and STEP export without watermark or export cap
- candidate collection and pre-flight validation
- naming preview, layers, model-state restore and deterministic cancel
- basic BOM, filename tokens and local presets
- manual batch queue with crash recovery
- local history, settings, diagnostics and support bundle

Pro adds shipped automation:

- watch-folder automation

The following remain planned Pro capabilities and are not enabled merely by owning
a Pro license:

- scheduled exports
- advanced verification and BOM integrity
- quality scoring
- Vault and team integrations
- delivery and cloud integrations

## Technical integration

- `LicenseService` verifies RSA-signed offline license keys.
- `LicenseEntitlementBridge` maps a verified snapshot to the existing
  `LicenseEntitlement` / `EntitlementService` model.
- The entitlement includes the configured grace period after paid expiry.
- `FeatureCatalog.WatchFolder` is implemented and requires Pro.
- `FeatureCatalog.BatchQueue` remains implemented and Free.
- `MainViewModel` evaluates Watch folder through `EntitlementService`.
- The License window supports activation, deactivation, tier, status and expiry.
- License files are stored per user under `%APPDATA%\ExpertExport`.

## Commercial status

Phase 2 does not implement billing, checkout, subscription renewal, marketplace
paid listing, tax handling or automated license delivery. Those remain phase 3.
No release tag, GitHub release or Autodesk submission is created by this phase.


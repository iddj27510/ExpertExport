# Expert Export v1.0.0 Free/Pro Licensing Plan

Status: foundation implementation in progress
Scope: offline signed licenses, feature flags and tier separation. Billing and marketplace checkout are separate phases.

## Product tiers

### Free

- Unlimited DXF and STEP AP214 export.
- Export scope and occurrence-aware naming.
- Basic BOM CSV/JSON.
- Filename tokens and basic presets.
- Manual queue.
- History, settings, feedback and support bundle.
- No watermark and no export-count limit.

### Pro

- Everything in Free.
- Watch folder automation.
- Scheduled export.
- Advanced preset library.
- Advanced BOM/reporting features when implemented.
- Priority support.

### Team/Business (later)

- Central license management.
- Shared presets and deployment helpers.
- Audit and policy controls.

## Technical foundation

- `LicenseTier`: Free or Pro.
- `LicenseStatus`: Free, ProActive, ProExpired, Invalid or GracePeriod.
- `ProFeature`: WatchFolder, ScheduledExport, AdvancedPresets and AdvancedBom.
- Licenses are RSA-signed offline keys.
- The private key stays outside the repository.
- The add-in embeds only the public key.
- License state is stored under the user application data folder.
- Expired Pro licenses receive a three-day grace period by default.
- Missing, invalid or expired licenses never block basic Free export.

## Licensing rules

1. Free features are never disabled by licensing.
2. Pro features are enabled only for an active Pro license or grace period.
3. License activation is offline and does not require a phone-home call.
4. Invalid licenses fall back to Free without crashing the add-in.
5. License keys contain expiry so monthly and yearly subscriptions can be represented.
6. Private signing keys must never be committed to source control.

## Delivery phases

### Phase 1: foundation

- License models and service.
- RSA-signed activation.
- Feature checks.
- Unit tests.
- Private license-key generator.

### Phase 2: add-in integration

- License status UI.
- Activate/deactivate controls.
- Feature gating for watch, scheduling, advanced presets and advanced BOM.
- Upgrade guidance.

### Phase 3: commerce

- Monthly and yearly product listings.
- Payment and renewal flow.
- License delivery automation.
- Team licensing.

## Release constraints

- v1.0.0 remains not release-ready until the existing VM, accessibility and submission gates are complete.
- The licensing foundation does not change current runtime compatibility evidence.
- No tag, GitHub release or Autodesk submission is created by the licensing toolkit.


LICENSING_UPDATE_20261216
Entitlement client, Inventor user ID provider, offline lease, resolver and UI integration are implemented and tested.
App ID remains unset; no live Autodesk call or subscription purchase has been made.

# Expert Export — Licensing Audit

Updated: 2026-12-18
Repository scanned: D:\Projects\Autodesk\Add-in\ExpertExport

## Result

- No active Stripe, Paddle, Lemon Squeezy, PayPal, billing, checkout, subscription, trial, licence-key or expiry integration exists.
- EntitlementService always returns Edition.Free.
- Implemented features are available to everyone; planned features are unavailable only because they are not implemented.
- The archived Pro licence generator is historical and not active runtime code.
- Canonical documentation previously conflicted with the new FREE + SUBSCRIPTION direction and has been updated.

## Active licensing locations

- src/Common/Core/Licensing/Edition.cs
- src/Common/Core/Licensing/EntitlementService.cs
- src/Common/Core/Licensing/Feature.cs
- src/Common/Core/Licensing/FeatureAvailability.cs
- src/Common/Core/Licensing/FeatureCatalog.cs
- src/Common/Core/Licensing/FeatureDefinition.cs
- src/Common/UI/MainViewModel.cs
- src/Common/Core/History/SessionHistoryService.cs
- src/Features/Engines/Automation/PrioritySupportService.cs
- tests/InventorExport.Engines.Tests/EntitlementServiceTests.cs
- tests/InventorExport.Engines.Tests/AutomationFeatureTests.cs

## Historical remnants

- scripts/archive/security/ExpertExport-New-Pro-License-v07-20261216-100000.ps1
- scripts/operations/closure-20261217/*VersionBump*.ps1 reference the removed HttpWebRequestEntitlementTransport.cs.
- documents/history and documents/releases contain superseded commercial licensing records.

## Payment conclusion

Paddle is the preferred future processor for a Serbian publisher because it has no monthly fee and supports Serbia, but it charges 5% + $0.50 per transaction. GitHub Sponsors has no fee for personal sponsorships and up to 6% for organization sponsorships. Autodesk App Store publishing has no participation fee. No processor is completely $0 per transaction.
# Expert Export — Licensing Test Plan

Updated: 2026-12-18
Status: PLANNED for SUBSCRIPTION; current FREE guards remain active

## Current runtime guards

- No active payment processor SDK or package.
- No Edition.Subscription in active source.
- No ExpiresUtc or licence-key validation in active source.
- EntitlementService still returns Edition.Free.
- No active runtime network markers.
- FREE documentation is consistent across canonical entry points.

## Future SUBSCRIPTION tests

- Valid signed token enables only listed enterprise features.
- Invalid signature is rejected.
- Modified payload is rejected.
- Expired token falls back to FREE.
- Grace period is applied correctly.
- Clock rollback does not extend entitlement.
- Unknown feature is denied.
- FREE export, queue and Verify never depend on subscription state.
- No intrusive upgrade prompt appears for FREE users.
- Private signing keys are absent from Git history and source artifacts.
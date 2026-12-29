# Autodesk Entitlement API - Phase 3b (v1.0.0)

## Implemented

- Inventor signed-in user ID retrieval through documented `AdWebServices` P/Invoke calls.
- Persistent local entitlement lease with atomic file replacement.
- One-day online recheck interval and three-day maximum offline lease.
- One-hour negative cache for invalid subscriptions.
- Corrupt lease files fail closed and are replaced after a successful online check.
- Lease identity is bound to both Autodesk user ID and app ID.
- Offline fallback is explicit in `AutodeskEntitlementStatus.IsOfflineFallback`.
- `GetEntitlement` maps a valid unexpired lease to Pro and everything else to Free.
- Automated tests for online success, cache reuse, offline fallback, expiry, invalid subscription, corrupt lease, user mismatch and serialization.

## Not yet implemented

- MainViewModel / License window integration.
- Real Autodesk app ID and live subscription verification.
- Inventor 2027 runtime proof that `AdWebServices` returns the signed-in user ID on the target machine.
- Renewal, cancellation and refund live tests.

## Truth boundary

No live Autodes request was made and no paid subscription was purchased. The Inventor P/Invoke provider compiles but still requires runtime verification in Inventor 2027. No tag, GitHub release or Autodesk submission is created.


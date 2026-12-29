# Autodesk Entitlement API - Phase 3c UI integration (v1.0.0)

## Implemented

- Testable resolver that combines manual RSA Pro licenses with Autodesk subscription status.
- Active manual Pro license takes precedence over Autodesk status.
- Valid Autodesk subscription or unexpired offline lease enables Pro features.
- MainViewModel refreshes Autodesk status at startup and at most once every five minutes during queue processing.
- License window shows the effective tier, status and lease expiry.
- Watch folder stops if the effective Pro entitlement ends.
- AddInRuntime composes Inventor user ID retrieval, Autodesk API client and persistent lease store.
- Autodesk App ID is intentionally unset until Publisher Center creates the listing.

## Truth boundary

The App ID placeholder is empty, so normal runs report that Autodesk subscription is not configured. No live Autodesk request is made in this phase. No paid subscription, renewal, cancellation, refund, tag, GitHub release or Autodesk submission is claimed.

## Next

1. Create the Autodesk listing and set the real app ID.
2. Run Inventor 2027 runtime verification of `AdWebServices.GetUserId`.
3. Verify License window shows Autodesk Pro after a valid entitlement response.
4. Verify offline lease expiry returns the UI and Watch folder to Free.
5. Perform live subscription renewal/cancellation tests through Autodesk.


# Expert Export — Licensing Architecture

Updated: 2026-12-18
Status: PROPOSED; no active subscription runtime yet

## Separation

- FreeEditionPolicy always enables implemented FREE capabilities.
- SubscriptionEntitlementService is a separate optional layer for enterprise capabilities.
- FREE never depends on network access, a licence file or the subscription service.

## Offline signed entitlement

- The application embeds only the public verification key.
- The private signing key remains outside source control.
- A licence token contains product, edition, customer, seats, features, issuedAtUtc, expiresAtUtc, offlineUntilUtc and renewalGraceDays.
- The complete payload is signed with Ed25519 or RSA using .NET cryptography.
- Invalid, modified or unknown tokens are rejected.
- Clock rollback protection stores the last observed timestamp locally.

## Issuance and payment

- Start with a local PowerShell issuance CLI and manual fulfilment.
- Use Paddle when paid sales begin; it has no monthly fee but charges per transaction.
- Do not use Stripe as the primary Serbian business account without confirmed availability.
- Do not start a new long-term integration on Lemon Squeezy because new sign-ups are closed and shutdown is announced for 2027-03-31.
- GitHub Sponsors is optional funding, not a feature lock.

## Expiry behavior

- Show passive status in About or Settings.
- Apply a short renewal grace period.
- After grace, return to FREE behavior.
- Never block DXF/STEP export, queue, Verify or local data access.
- Never show intrusive upgrade prompts to FREE users.

## Required tests

- FREE works without a licence or network.
- FREE has no expiry and no export-count limit.
- Valid subscription tokens enable only listed features.
- Invalid signatures and modified payloads fail closed for subscription features.
- Expired tokens fall back to FREE.
- Grace period and clock rollback behave as specified.
- Private keys are never committed.
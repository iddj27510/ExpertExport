# Expert Export — FREE + SUBSCRIPTION Strategy

Updated: 2026-12-18
Status: HISTORICAL / SUPERSEDED; current v0.8.15 uses Free 0 USD plus Pro 45 USD one-time. Pro V1 includes only the persistent queue, CLI submit/status/cancel and ZIP delivery; there is no subscription

## Principles

- FREE is generous, offline and unlimited.
- FREE has no time limit, export-count limit, account, activation or intrusive upgrade prompt.
- SUBSCRIPTION is optional and targets enterprise integration, scale, service and support.
- A missing or expired SUBSCRIPTION entitlement must never block core FREE workflows.

## FREE scope

- All currently implemented core export, collect, verify, naming, preset, BOM, history, accessibility and local support features. The persistent queue, CLI automation and ZIP delivery require ProAutomation. Watch Folder, scheduling and automation profiles are Later.
- Unlimited sequential batch size.
- Local CLI and PowerShell automation.
- Future basic export formats remain FREE when implemented.

## SUBSCRIPTION scope

- Vault integration.
- Team and company integrations.
- Shared presets, project overrides and centralized policy.
- Distributed or parallel enterprise batch orchestration.
- Enterprise API, remote jobs and webhooks.
- Email, cloud, FTP/SFTP and webhook delivery.
- Advanced verification, repair, BOM integrity, quality scoring and audit reporting.
- Priority support with a defined SLA.

## Current implementation status

- FREE runtime: implemented.
- SUBSCRIPTION runtime: not implemented.
- Payment processing: not implemented.
- Offline signed entitlement architecture: planned.
## Payment and licensing implementation boundary

- Until first revenue, infrastructure and payment setup must remain $0.
- Preferred future processor: Paddle or another Merchant-of-Record with no monthly fee; transaction fees apply only after real sales.
- Stripe Payment Links is a free-to-start alternative, but tax and billing operations remain the publisher's responsibility.
- Lemon Squeezy is not recommended for a new long-term dependency because new sign-ups are closed and shutdown has been announced.
- GitHub Sponsors is voluntary support only; it is not licensing, entitlement or feature unlocking.
- Autodesk Store publication is free, but the FREE edition must remain usable without an Autodesk account or activation.
- Use built-in .NET RSA/ECDSA for any future signed offline entitlement; no commercial licensing library is required.
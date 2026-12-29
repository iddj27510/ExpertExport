# Expert Export — Autodesk App Store v1.0.0 preparation

Status: **DRAFT — NOT SUBMITTED**
> **Approved commercial model:** v1.0.0 launches with Free + Pro subscription. Free keeps the core local export workflow. Pro includes Watch folder, scheduled export, advanced automation profiles, delivery/packaging and priority support. The approved Pro scope is implemented in source; Pro runtime remains blocked until a valid Pro licence is supplied and final QA is complete.
>
> Canonical product direction: [Professional Product Roadmap v1.0.0 and Beyond](../../../ExpertExport/documents/archive/planning/ExpertExport-Professional-Product-Roadmap-v1.0.0-and-Beyond-20261216.md).

## Contents

- Listing-Draft.md — store copy and feature positioning.
- Public-Pages-V1-Copy-Draft.md — draft product, release-notes, EULA, privacy and support copy; not published.
- Public-Pages-V1-Refresh-Checklist.md — publication checklist and truth boundaries.
- Free-Pro-Pricing-Decisions.md — Free/Pro commercial model and open pricing decisions.
- Open-Decisions-Register-v1.0.0.md — canonical register of unresolved release decisions.
- `Entitlement-API-Runbook.md` — Autodesk entitlement behavior and live test plan.
- `App-ID-Configuration-Runbook.md` — safe App ID insertion after Autodesk assigns it.
- `Media-Checklist.md` — listing media and asset checklist.
- `Submission-Checklist.md` — release and submission gates.
- Publisher-Corner-Field-Map.md — field-by-field Publisher Corner preparation.
- Autodesk-Free-Pro-Listing-Inquiry-v1.0.0-20261216.md — draft support inquiry; not sent.
- Zero-Cost-Signing-Decision-v1.0.0-20261216.md — unsigned/signing decision boundary.

## Truth boundaries

- Autodesk App ID is not configured.
- No live Autodesk entitlement call has been performed.
- No Autodesk subscription has been purchased.
- No Autodesk submission has been made.
- `V1_RELEASE_READY` remains `FALSE`.

## Verified local QA

- Latest documentation HEAD: `a6a4b638b1d6e322b3545f52e51d4ca6cb62170c` before this draft refresh.
- Code QA checkpoint after geometric verification: 339/339 tests PASS.
- Release build at that checkpoint: 0 warnings / 0 errors.
- Inventor 2027 DXF and STEP AP214 geometric runtime: PASS at that checkpoint.
- Inventor 2022-2026, Windows 10 and manual accessibility gates: PENDING.
- Fresh final-source QA after code freeze: PENDING.


V1_RELEASE_READY=FALSE. No tag, GitHub release or Autodesk submission has been created.

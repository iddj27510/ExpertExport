# Production Signing Decision Record
Date UTC: 2026-12-28T15:51:49.8148206Z
Cost constraint: 0 USD
Open source: REJECTED by owner
Azure Artifact Signing: REJECTED - paid subscription required
SignPath Foundation: REJECTED - requires open source
Current path: Microsoft Store MSIX feasibility PENDING
Fallback: production signing BLOCKED at $0

MSIX feasibility questions
- Can the Inventor add-in install and load correctly from an MSIX package?
- Can per-version Inventor registration and cleanup work under MSIX?
- Does Microsoft Store policy allow this type of add-in distribution?
- Does Store package signing satisfy Inventor DLL trust, or is separate DLL Authenticode required?

Decision status
SEC13_PRODUCTION_SIGNING_DECISION=PENDING | open source rejected; MSIX feasibility pending; otherwise BLOCKED
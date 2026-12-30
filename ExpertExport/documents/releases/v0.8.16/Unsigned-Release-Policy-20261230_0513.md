# Expert Export 0.8.16 unsigned release policy

- Timestamp UTC: 2026-12-30T05:13:50Z
- Decision: USER_APPROVED_FREE_UNSIGNED_RELEASE_POLICY
- Cost policy: $0; no paid code-signing certificate purchase
- PRODUCTION_SIGNING_GATE=WAIVED_BY_USER_UNSIGNED_POLICY
- PRODUCTION_SIGNING_READY=NO
- DEVELOPMENT_PFX_PRODUCTION_USE=FORBIDDEN
- EXE_SIGNATURE=NotSigned
- MSI_SIGNATURE=NotSigned
- PAID_SERVICES=NONE
- RELEASE_STATE=NOT_PUBLISHED
- RELEASE_READINESS=BLOCKED_OPEN_GATES

## Remaining gates

- MAIN_HISTORY_REWRITE=PENDING_EXPLICIT_APPROVAL
- OLD_KEY_REVOCATION=PENDING_EXPLICIT_APPROVAL
- TAG_V0816_LOCAL=PENDING_EXPLICIT_APPROVAL
- RELEASE_APPROVAL=PENDING_EXPLICIT_APPROVAL
- VIRUSTOTAL=OPEN
- SMARTSCREEN=OPEN
- LEGAL_MARKETPLACE=OPEN

## Truth boundaries

- This is a policy waiver, not a signing PASS.
- Unsigned artifacts may trigger SmartScreen warnings.
- No development certificate may be used for production signing.
- No push, tag, release, signing, deploy or publish was performed by recording this policy.
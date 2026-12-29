# Solo-Custody Risk Acceptance
Date UTC: 2026-12-28T15:41:35.2712338Z
Custody owner: Jugoslav Ilić
Backup custodian: NONE
Decision: solo-custody risk accepted by owner

Risk
Loss, compromise or unavailability of the only signing administrator account could block signing or enable unauthorized signing.

Compensating controls
- MFA enabled
- Recovery methods stored in a password manager
- Least-privilege Azure RBAC
- Private key remains non-exportable in provider-managed HSM
- Signing logs retained
- Recovery test documented
- Incident procedure documented
- No private keys or passwords stored in evidence

Review triggers
- Signing provider change
- Azure account owner change
- Recovery test failure
- Security incident
- Appointment of independent backup custodian
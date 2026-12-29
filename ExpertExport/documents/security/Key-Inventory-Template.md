# Expert Export Key Inventory Template

Status: PENDING_CUSTODY_EVIDENCE
Updated: 2026-12-28T11:41:57Z

Use one row per key or signing identity. Never record private key material, passwords, PFX contents or token values in this file.

| Key ID | Purpose | Environment | Custody owner | Storage reference | Rotation state | Last verified | Evidence reference |
| --- | --- | --- | --- | --- | --- | --- | --- |
| PENDING | Production Authenticode | Production | PENDING | Approved secret store reference only | PENDING | PENDING | PENDING |

## Observed preflight 2026-12-28T11:39:31Z

- Private-key certificates observed: 14.
- Code-signing certificates observed: 5.
- Classification: self-signed development/test only.
- SignTool: available.
- Signing environment variables: not set.
- Private key export: not performed.
- Custody owner, storage reference, access-control evidence and rotation/recovery evidence: PENDING.
- This preflight does not close the production signing gate.

## Gate

- Production signing remains blocked until a trusted Authenticode identity, custody owner, rotation process and non-secret evidence references are approved.
- Development certificates do not close this gate.
- Existing v0.8.16 public installers remain unsigned under `UNSIGNED_PUBLIC`.

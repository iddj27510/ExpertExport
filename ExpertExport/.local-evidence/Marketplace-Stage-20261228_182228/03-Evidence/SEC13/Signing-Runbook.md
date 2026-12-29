# Production Signing Runbook
Date UTC: 2026-12-28T15:41:03.2052470Z
Owner: Jugoslav Ilić
Model: Azure Artifact Signing - Public Trust

1. Preconditions
- Azure subscription available
- Artifact Signing account created
- Public Trust identity validation completed
- Public Trust certificate profile created
- MFA enabled
- Least-privilege signing role assigned
- Current Microsoft signing and timestamp guidance reviewed

2. Azure setup
- Create or select Artifact Signing account
- Complete Public Trust identity validation
- Create Public Trust Authenticode certificate profile
- Assign only the role required for signing
- Store account recovery methods in a password manager
- Record non-secret account, profile and RBAC evidence

3. Build and sign
- Build unsigned release binaries
- Generate hashes and SBOM/manifest
- Sign first-party DLL files
- Sign final installer EXE or MSI after build
- Apply RFC 3161 timestamp to every signature
- Do not modify files after signing

4. Verify
- Verify every signed file with signtool verify /pa /all or current Microsoft method
- Confirm signer identity and certificate profile
- Confirm valid timestamp
- Confirm hashes match publication manifest
- Scan signed installer and binaries with VirusTotal
- Save verification output and Azure signing logs

5. Incident procedure
- Restrict or disable signing access immediately
- Preserve Azure audit and signing logs
- Identify artifacts signed during incident window
- Rebuild and re-sign clean artifacts
- Notify users if malicious artifacts were distributed
- Record incident timeline and corrective actions

6. Recovery procedure
- Recover Azure account and MFA access
- Confirm subscription, Artifact Signing account and certificate profile
- Confirm least-privilege signing role
- Sign test DLL and test installer
- Verify signatures, timestamps and signing logs
- Record result in Recovery-Test-Checklist.md
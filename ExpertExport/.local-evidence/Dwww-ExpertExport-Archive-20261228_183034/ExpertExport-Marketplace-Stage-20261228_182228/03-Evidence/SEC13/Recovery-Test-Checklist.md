# Recovery Test Checklist
Status: PENDING
Test date UTC: PENDING
Tester: Jugoslav Ilić
Model: Azure Artifact Signing - Public Trust

Objective
Prove that signing access can be recovered and can produce a valid timestamped signature without an exportable private key.

Preconditions
- Azure account and MFA recovery methods documented
- Subscription and Artifact Signing account access confirmed
- Certificate profile and signing role confirmed
- Clean test DLL and installer available

Steps
1. Sign out of the primary Azure session
2. Recover access using documented account/MFA procedure
3. Confirm subscription, account, certificate profile and RBAC
4. Sign test DLL
5. Sign test installer
6. Verify signatures and RFC3161 timestamps
7. Confirm Azure signing logs
8. Save non-secret evidence

Expected result
SEC13_RECOVERY_TEST=PASS | signing access recovered; signatures, timestamp and logs verified
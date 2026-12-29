$ErrorActionPreference='Stop';$dir='D:\www\ExpertExport-SEC13Custody-20261228_160106';$path=Join-Path $dir 'Custody-Attestation-Template.md';$utc=(Get-Date).ToUniversalTime().ToString('yyyy-MM-ddTHH:mm:ssZ');$backup=Join-Path $dir ('Custody-Attestation-Template.before-'+(Get-Date).ToString('yyyyMMdd_HHmmss')+'.md');Copy-Item -LiteralPath $path -Destination $backup -Force;$content=@"
# SEC13 Key and Certificate Custody Attestation

Status: PENDING
Attestation timestamp UTC: $utc
Accepted by: Jugoslav Ilić
Scope: Non-secret custody metadata only. No private keys, passwords, PFX contents, or recovery codes are included.

## 1. Custody owner

- Name: Jugoslav Ilić
- Role: Sole custodian
- Responsibility: key/certificate inventory, access approval, rotation, recovery, and incident response.

## 2. Backup custodian

- Status: NONE
- Note: No independent backup custodian is assigned. Jugoslav Ilić accepted the solo-custodian risk.
- Open action: assign an independent backup custodian or retain formal solo-custodian risk acceptance.

## 3. Approved key storage locations

Approved for development/test:

- D:\projects\Autodesk\Add-in\ExpertExport\.local-secrets
- D:\projects\Autodesk\Add-in\ExpertExport\installer\signing
- C:\Users\iddj2\AppData\Roaming\Microsoft\Crypto\RSA
- C:\Users\iddj2\AppData\Roaming\Microsoft\Crypto\Keys

Pending:

- Production signing key storage: not defined. A CA-issued certificate and protected storage are required before production signing.
- Recovery backup: not implemented. Recommended: encrypted offline USB in a safe, with the password stored separately in a password manager.

## 4. Access control evidence

- ACL hardening: PASS
- Targets: 197
- Broad ACL paths after hardening: 0
- Evidence: D:\www\ExpertExport-SEC13Custody-20261228_160106
- PFX ACL backup: D:\www\ExpertExport-Backup-SEC13AclPfxTest-20261228_160942
- Crypto ACL backup: D:\www\ExpertExport-Backup-SEC13AclCrypto-20261228_161025

## 5. Rotation policy

Accepted policy:

- Development/test certificates: rotate at least every 12 months and immediately after suspected compromise.
- Production certificates: rotate before expiry, ideally 30-60 days in advance.
- License issuer key: rotate only through a planned migration with key versioning and a dual-verification window.
- Last rotation: UNKNOWN
- Baseline inventory date: 2026-12-28
- Open action: establish key/certificate rotation baseline and record last rotation dates.

## 6. Recovery procedure

Accepted procedure:

1. Identify the key/certificate by thumbprint or key ID.
2. Retrieve the encrypted backup from the approved offline location.
3. Unlock it with the password from the password manager.
4. Import it into the approved storage.
5. Verify the thumbprint and key usability.
6. Test signing or encryption.
7. Record the evidence.
8. Return the backup to offline storage.

- Last recovery test: NOT PERFORMED
- Open action: implement the backup and perform a documented recovery test.

## 7. Incident / compromise procedure

Accepted procedure:

1. Isolate the affected system.
2. Revoke the compromised certificate.
3. Block or rotate the compromised key.
4. Generate a new key and certificate.
5. Assess the impact on signatures and licenses.
6. Notify affected parties.
7. Preserve logs and evidence.
8. Document the incident.
9. Review access and root cause.

## 8. Certificate inventory summary

- Private-key certificates: 14
- Classification: SELF_SIGNED_DEV_TEST_ONLY
- Expired: 4
- Expiring within 90 days: 5
- Production signing: BLOCKED

## 9. Open items

- Independent backup custodian not assigned; solo-custodian risk accepted.
- Production signing key storage not defined.
- Encrypted offline recovery backup not implemented.
- Recovery test not performed.
- Last rotation dates unknown; baseline required.

## 10. Attestation

Accepted by: Jugoslav Ilić
Date: 2026-12-28
Status: PENDING - policy accepted, implementation evidence incomplete.
"@;[IO.File]::WriteAllText($path,$content,[Text.UTF8Encoding]::new($false));$o=@("Timestamp: $utc",'Action: SEC13 custody attestation accepted policy write',('Backup: PASS | backup='+$backup),('File: PASS | path='+$path),'SEC13_CUSTODY_OWNER=PASS | Jugoslav Ilić','SEC13_BACKUP_CUSTODIAN=NONE | solo custodian; risk accepted by owner','SEC13_ROTATION_POLICY=PASS | accepted; baseline pending','SEC13_RECOVERY_PROCEDURE=PASS | documented; test pending','SEC13_INCIDENT_PROCEDURE=PASS | documented','SEC13_CUSTODY_EVIDENCE=PENDING | production storage, recovery backup/test and rotation baseline pending','Next: send only clipboard content to AI');$text=$o-join[Environment]::NewLine;Set-Clipboard -Value $text;$rb=(Get-Clipboard -Raw).TrimEnd([char[]]@([char]13,[char]10));if($rb-ne$text.TrimEnd([char[]]@([char]13,[char]10))){Write-Host 'CLIPBOARD_READBACK=FAIL'}else{Write-Host 'CLIPBOARD_READBACK=PASS'}

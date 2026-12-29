$ErrorActionPreference='Stop';$dir='D:\www\ExpertExport-SEC13Custody-20261228_162418';$owner='Jugoslav Ili'+[char]0x0107;$utc=(Get-Date).ToUniversalTime().ToString('o');$date=(Get-Date).ToUniversalTime().ToString('yyyy-MM-dd');$nl=[Environment]::NewLine;$decision=@"
# Production Signing Decision Record

- Date UTC: $utc
- Status: ACCEPTED - implementation PENDING
- Custody owner: $owner
- Decision: Azure Artifact Signing - Public Trust
- Scope: ExpertExport.dll, first-party dependencies, installer EXE/MSI
- Public distribution: yes

## Rationale

Azure Artifact Signing keeps the private key in a provider-managed HSM and does not support private-key export. Certificates are renewed daily and are valid for 72 hours. RFC 3161 timestamping is required so signed artifacts remain verifiable after the short-lived signing certificate expires. This minimizes solo-developer key custody risk and removes the need to store or rotate an exportable PFX.

## Custody model

- Private key storage: provider-managed HSM
- Private key export: not supported
- Private key backup: N/A - no exportable private key
- Certificate rotation: service-managed daily renewal
- Signing authorization: Azure RBAC plus MFA
- Recovery scope: Azure account, MFA, subscription, RBAC and certificate-profile recovery
- Backup custodian: NONE - solo custodian; risk accepted by owner

## Open implementation gates

1. Azure subscription and Artifact Signing account
2. Public Trust identity validation
3. Public Trust certificate profile
4. Least-privilege signing role and MFA
5. Successful test signing of DLL and installer
6. RFC 3161 timestamp verification
7. Recovery access test and signing log evidence

## Decision status

```text
SEC13_PRODUCTION_SIGNING_DECISION=PASS | Azure Artifact Signing Public Trust
SEC13_PRODUCTION_SIGNING_STORAGE=PENDING | account, identity validation and test signing pending
SEC13_PRIVATE_KEY_BACKUP=N/A | managed non-exportable key
SEC13_ROTATION_POLICY=PASS | service-managed daily renewal; 72-hour validity; RFC3161 timestamp required
SEC13_RECOVERY_TEST=PENDING
SEC13_CUSTODY_EVIDENCE=PENDING
```
"@;$fail=$false;$o=@();try{[IO.File]::WriteAllText((Join-Path $dir 'Production-Signing-Decision.md'),$decision,[Text.UTF8Encoding]::new($false));$o+=('Timestamp: '+$utc);$o+='Action: SEC13 production signing decision record';$o+=('Evidence: '+$dir);$o+='SEC13_PRODUCTION_SIGNING_DECISION=PASS | Azure Artifact Signing Public Trust';$o+='SEC13_PRODUCTION_SIGNING_STORAGE=PENDING | account, identity validation and test signing pending';$o+='SEC13_PRIVATE_KEY_BACKUP=N/A | managed non-exportable key';$o+='SEC13_ROTATION_POLICY=PASS | service-managed daily renewal; 72-hour validity; RFC3161 timestamp required';$o+='SEC13_RECOVERY_TEST=PENDING';$o+='SEC13_CUSTODY_EVIDENCE=PENDING';$o+='File: Production-Signing-Decision.md';$o+='Next: send only clipboard content to AI'}catch{$fail=$true;$o+=('ERROR='+$_.Exception.Message)}finally{$text=$o-join$nl;Set-Clipboard -Value $text;$rb=(Get-Clipboard -Raw).TrimEnd([char[]]@([char]13,[char]10));if($rb-ne$text.TrimEnd([char[]]@([char]13,[char]10))){Write-Host 'CLIPBOARD_READBACK=FAIL'}else{Write-Host 'CLIPBOARD_READBACK=PASS'}};if($fail){exit 1}

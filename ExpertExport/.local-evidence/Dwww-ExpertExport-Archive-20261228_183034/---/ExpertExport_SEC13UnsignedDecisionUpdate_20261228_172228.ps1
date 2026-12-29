$ErrorActionPreference='Stop';$root='D:\www\---\ExpertExport-SEC13Custody-20261228_162418';$bk='D:\www\ExpertExport-Backup-SEC13UnsignedDecision-'+(Get-Date -Format 'yyyyMMdd_HHmmss');$utc=(Get-Date).ToUniversalTime().ToString('o');$bundle='D:\www\ExpertExport-0.8.16-Inventor2027.bundle.zip';$bh=(Get-FileHash $bundle -Algorithm SHA256).Hash;$o=@();try{if(!(Test-Path $root)){throw 'SEC13 evidence root missing'};New-Item -ItemType Directory -Path $bk -Force|Out-Null;Copy-Item (Join-Path $root 'Summary.json') (Join-Path $bk 'Summary.json') -Force;Copy-Item (Join-Path $root 'Production-Signing-Decision.md') (Join-Path $bk 'Production-Signing-Decision.md') -Force;$sp=Join-Path $root 'Summary.json';$j=Get-Content $sp -Raw -Encoding UTF8|ConvertFrom-Json;$j.evidenceDirectory=$root;$j.keyStorageLocation='N/A | unsigned Marketplace release; no production signing key';$j.rotationRecoveryEvidence='N/A | unsigned Marketplace release; no production signing key';$j.custodyEvidence='PENDING | historical dev-key original before-backup not found; production signing not used for unsigned Marketplace bundle';$j.result='BLOCKED | production signing at $0; unsigned Marketplace bundle accepted';$j.recoveryTest='N/A | unsigned Marketplace release';$j.productionSigningStorage='N/A | unsigned Marketplace release';$j.privateKeyBackup='N/A | unsigned Marketplace release';$j.rotationPolicy='N/A | unsigned Marketplace release';$j.productionSigningDecision='BLOCKED | public trust unavailable at $0; unsigned Marketplace bundle accepted';$j|Add-Member -NotePropertyName targetChannel -NotePropertyValue 'Autodesk App Store' -Force;$j|Add-Member -NotePropertyName marketplaceSigning -NotePropertyValue 'UNSIGNED_ACCEPTED | Autodesk request 36147; final bundle review pending' -Force;$j|Add-Member -NotePropertyName msixFeasibility -NotePropertyValue 'N/A | Autodesk App Store selected' -Force;$j|Add-Member -NotePropertyName bundlePath -NotePropertyValue $bundle -Force;$j|Add-Member -NotePropertyName bundleSha256 -NotePropertyValue $bh -Force;$j|Add-Member -NotePropertyName updatedUtc -NotePropertyValue $utc -Force;[IO.File]::WriteAllText($sp,($j|ConvertTo-Json -Depth 6),[Text.UTF8Encoding]::new($false));$md=@"
# Production Signing Decision Record
Date UTC: $utc
Cost constraint: 0 USD
Open source: REJECTED by owner
Azure Artifact Signing: REJECTED - paid subscription required
SignPath Foundation: REJECTED - requires open source
Current path: Autodesk App Store unsigned Inventor 2027 bundle
Fallback: production signing BLOCKED at $0
SEC13_TARGET_CHANNEL=Autodesk App Store
SEC13_MARKETPLACE_SIGNING=UNSIGNED_ACCEPTED | Autodesk request 36147; final bundle review pending
SEC13_MICROSOFT_STORE_MSIX=N/A | Autodesk App Store selected
SEC13_PRODUCTION_SIGNING_DECISION=BLOCKED | public trust unavailable at $0; unsigned Marketplace bundle accepted
Bundle: $bundle
Bundle SHA256: $bh

## Boundary
- The Marketplace bundle is unsigned and is not claimed to be production-trusted.
- Historical Autodesk acceptance of an unsigned installer in request 36147 is disclosure evidence, not a guarantee for every future upload.
- Production signing, production key custody, rotation and recovery remain BLOCKED or NOT CLAIMED at $0.
- Historical dev-key custody evidence remains PENDING where the original before-backup artifact was not found.
"@;[IO.File]::WriteAllText((Join-Path $root 'Production-Signing-Decision.md'),$md,[Text.UTF8Encoding]::new($false));$o+=('BACKUP='+$bk);$o+=('SUMMARY='+$sp);$o+=('DECISION='+(Join-Path $root 'Production-Signing-Decision.md'));$o+=('BUNDLE_SHA256='+$bh);$o+=('RESULT=PASS')}catch{$o+=('ERROR='+$_.Exception.Message);$o+=('RESULT=FAIL')}finally{$o+=('TIMESTAMP='+$utc);$o+=('COMMIT=NONE');$o+=('PUSH=NONE');$o+=('TAG=NONE');$o+=('RELEASE=NONE');$o+=('INSTALLER=NONE');$o+=('MARKETPLACE_PUBLICATION=NONE');$o+=('NEXT=Send only clipboard content to AI');$t=$o-join[Environment]::NewLine;Set-Clipboard -Value $t;if((Get-Clipboard -Raw).TrimEnd([char[]]@(13,10))-ne$t.TrimEnd([char[]]@(13,10))){Write-Host 'CLIPBOARD_READBACK=FAIL'}else{Write-Host 'CLIPBOARD_READBACK=PASS'}};if($o-notcontains'RESULT=PASS'){exit 1}

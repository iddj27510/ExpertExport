$ErrorActionPreference='Stop';$r='D:\projects\Autodesk\Add-in\ExpertExport';$b='D:\www\ExpertExport-0.8.16-Inventor2027.bundle.zip';$bh=(Get-FileHash $b -Algorithm SHA256).Hash;$s=Get-Date -Format 'yyyyMMdd_HHmmss';$d="D:\www\ExpertExport-Submission-v0.8.16-$s";$u=(Get-Date).ToUniversalTime().ToString('o');New-Item -ItemType Directory -Path $d -Force|Out-Null;$m=@"
# Submission Bundle v0.8.16
Prepared UTC: $u
Source HEAD: bcc24b4dbb12cd35356d93a76a664740bd3ad946
Worktree: DIRTY (16 reviewed files)
Autodesk submission: NOT SUBMITTED
PRODUCTION_READINESS=FAIL
Target: Inventor 2027 / Windows x64 / net10.0-windows
Signing: UNSIGNED; no Authenticode trust claimed

## Inner AppBundle
- File: ExpertExport-0.8.16-Inventor2027.bundle.zip
- SHA256: $bh
- ProductCode: {1AEAE35B-CF05-43D8-8403-00951D5C644F}
- Main DLL SHA256: 3614045056FF596118ECA43B7325B0DF71ABB9FE786FF45CFC6AC000FCCB13D1

## Gates
- PASS Release build/publish: D:\www\ExpertExport-MarketplaceBuild-20261228_170243\Build-Publish.log
- PASS V1 acceptance: D:\www\ExpertExport-MarketplaceTests-20261228_170739\V1-Acceptance.log
- PASS Phase 6 static/docs: D:\www\ExpertExport-MarketplacePhase6Fix-20261228_171439\Phase6.log
- PASS Installer contract 67/67: D:\www\ExpertExport-MarketplaceStaticFix-20261228_171013\INSTALLER_CONTRACT.log
- PASS CI security: D:\www\ExpertExport-MarketplaceStaticFix-20261228_171013\CI_SECURITY.log

## Runtime boundary
Inventor 2027 runtime NOT RUN in this cycle. Inventor 2022-2026, Windows 10, Vault Client Basic, installer lifecycle and Marketplace review runtime NOT VERIFIED. Build success is not runtime proof.

## Unsigned disclosure
Bundle and DLLs are unsigned. Historical Autodesk acceptance of an unsigned installer is recorded in APS Support request 36147; final bundle acceptance remains subject to Marketplace review. Windows/Inventor trust warnings may appear.

## SEC13
SEC13_TARGET_CHANNEL=Autodesk App Store
SEC13_MARKETPLACE_SIGNING=UNSIGNED_ACCEPTED | request 36147; final review pending
SEC13_PRODUCTION_SIGNING_DECISION=BLOCKED | public trust unavailable at 0 USD
SEC13_MICROSOFT_STORE_MSIX=N/A | Autodesk App Store selected

## Next
Publisher review only. Do not submit, publish, tag, release or deploy without explicit approval. Close runtime, legal, media and listing gates first.
"@;[IO.File]::WriteAllText("$d\Submission-Bundle-v0.8.16.md",$m,[Text.UTF8Encoding]::new($false));$c=@"
STATUS=NOT_SUBMITTED
PRODUCTION_READINESS=FAIL
PASS: Release build/publish; V1 acceptance; Phase 6 static/docs; CI security; installer contract 67/67; AppBundle structure/hash.
NOT RUN: Inventor 2027 runtime and installer lifecycle in this cycle.
NOT VERIFIED: Inventor 2022-2026, Windows 10, Vault Client Basic, Marketplace review runtime.
OPEN: Legal/EULA/Privacy, media, public unsigned warning, final Publisher Center review.
BLOCKED: Production signing at 0 USD; unsigned bundle accepted for preparation only.
"@;[IO.File]::WriteAllText("$d\Submission-Checklist-v0.8.16.md",$c,[Text.UTF8Encoding]::new($false));$q=@"
UNSIGNED DISCLOSURE - EXPERT EXPORT v0.8.16
The AppBundle and DLL payload are unsigned. No production Authenticode trust is claimed.
Historical unsigned installer acceptance: APS Support request 36147.
Final bundle acceptance remains subject to Autodesk Marketplace review.
Windows or Inventor may display trust warnings; disclose this clearly.
"@;[IO.File]::WriteAllText("$d\Unsigned-Disclosure.txt",$q,[Text.UTF8Encoding]::new($false));$p=@"
COMPATIBILITY - EXPERT EXPORT v0.8.16
Build targets: net48; net8.0-windows; net10.0-windows.
AppBundle target: Inventor 2027 / net10.0-windows / Windows x64.
Inventor 2027 runtime: NOT RUN in this cycle.
Inventor 2022-2026, Windows 10, Vault Client Basic: NOT VERIFIED.
Do not claim runtime compatibility from build success alone.
"@;[IO.File]::WriteAllText("$d\Compatibility-Statement.txt",$p,[Text.UTF8Encoding]::new($false));$n="STATUS=NOT_SUBMITTED`r`nPRODUCTION_READINESS=FAIL`r`nCOMMIT=NONE`r`nPUSH=NONE`r`nTAG=NONE`r`nRELEASE=NONE`r`nINSTALLER=NONE`r`nDEPLOY=NONE`r`nMARKETPLACE_PUBLICATION=NONE`r`n";[IO.File]::WriteAllText("$d\NOT-SUBMITTED.txt",$n,[Text.UTF8Encoding]::new($false));Copy-Item "$r\documents\releases\v0.8.16\Release-Notes-v0.8.16.md" "$d\Release-Notes-v0.8.16.md" -Force;$h2=(Get-FileHash "$d\Release-Notes-v0.8.16.md" -Algorithm SHA256).Hash;[IO.File]::WriteAllText("$d\SHA256SUMS-v0.8.16.txt","$bh  ExpertExport-0.8.16-Inventor2027.bundle.zip`r`n$h2  Release-Notes-v0.8.16.md`r`n",[Text.UTF8Encoding]::new($false));$x=@('ACTION=Create Marketplace submission documentation','DOCS='+$d,'INNER_BUNDLE='+$b,'INNER_SHA256='+$bh,'STATUS=NOT_SUBMITTED','PRODUCTION_READINESS=FAIL','NEXT=Send only clipboard content to AI')-join[Environment]::NewLine;Set-Clipboard -Value $x;if((Get-Clipboard -Raw).TrimEnd([char[]]@(13,10))-ne$x.TrimEnd([char[]]@(13,10))){throw 'Clipboard mismatch'};Write-Host 'CLIPBOARD_READBACK=PASS'

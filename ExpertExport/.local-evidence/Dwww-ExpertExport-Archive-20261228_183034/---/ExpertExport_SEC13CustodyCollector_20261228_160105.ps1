#requires -Version 5.1
[CmdletBinding()]
param(
    [string]$Repo = 'D:\projects\Autodesk\Add-in\ExpertExport',
    [string]$OutputRoot = 'D:\www'
)

$ErrorActionPreference = 'Stop'
$lines = [System.Collections.Generic.List[string]]::new()
$failed = $false
$evidenceDir = $null
$reportPath = $null

function Add-Line([string]$Text) {
    $lines.Add($(Get-Date -Format 'yyyy-MM-dd HH:mm:ss') + ' | ' + $Text)
    Write-Host $Text
}

function Get-AclRecord([string]$Path) {
    try {
        $acl = Get-Acl -LiteralPath $Path -ErrorAction Stop
        $rules = @($acl.Access | ForEach-Object {
            [ordered]@{
                identity = [string]$_.IdentityReference
                rights = [string]$_.FileSystemRights
                type = [string]$_.AccessControlType
                inherited = [bool]$_.IsInherited
            }
        })
        return [ordered]@{
            path = $Path
            owner = [string]$acl.Owner
            sddl = [string]$acl.Sddl
            access = $rules
        }
    }
    catch {
        return [ordered]@{
            path = $Path
            error = $_.Exception.Message
        }
    }
}

try {
    $repoItem = Get-Item -LiteralPath $Repo -ErrorAction Stop
    $repoPath = [string]$repoItem.FullName
    New-Item -ItemType Directory -Path $OutputRoot -Force | Out-Null
    $stamp = Get-Date -Format 'yyyyMMdd_HHmmss'
    $evidenceDir = Join-Path $OutputRoot ('ExpertExport-SEC13Custody-' + $stamp)
    [IO.Directory]::CreateDirectory($evidenceDir) | Out-Null
    $reportPath = Join-Path $OutputRoot ('ExpertExport-SEC13Custody-Report-' + $stamp + '.txt')

    Add-Line 'EXPERT EXPORT - SEC13 CUSTODY EVIDENCE COLLECTION'
    Add-Line ('TIMESTAMP_UTC=' + (Get-Date).ToUniversalTime().ToString('o'))
    Add-Line ('REPOSITORY=' + $repoPath)
    Add-Line ('EVIDENCE=' + $evidenceDir)
    Add-Line ('SCRIPT_SHA256=' + (Get-FileHash -LiteralPath $PSCommandPath -Algorithm SHA256).Hash)
    Add-Line 'SCOPE=NON_SECRET_METADATA_ONLY | no private key export, no password collection, no secret file content'

    $identity = [Security.Principal.WindowsIdentity]::GetCurrent()
    $principal = New-Object Security.Principal.WindowsPrincipal($identity)
    $identityRecord = [ordered]@{
        machine = $env:COMPUTERNAME
        user = $identity.Name
        sid = $identity.User.Value
        isAdministrator = $principal.IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)
        groups = @(& whoami /groups 2>&1 | ForEach-Object { [string]$_ })
    }
    [IO.File]::WriteAllText((Join-Path $evidenceDir 'Identity.json'), ($identityRecord | ConvertTo-Json -Depth 5), [Text.UTF8Encoding]::new($false))
    Add-Line ('IDENTITY_COLLECTED=PASS | user=' + $identity.Name + '; administrator=' + $principal.IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator))

    $head = (& git -C $repoPath rev-parse HEAD 2>&1) -join ''
    $branch = (& git -C $repoPath branch --show-current 2>&1) -join ''
    $status = @(& git -C $repoPath status '--porcelain=v1' 2>&1)
    $gitRecord = [ordered]@{
        head = $head
        branch = $branch
        dirtyCount = $status.Count
        status = @($status | ForEach-Object { [string]$_ })
    }
    [IO.File]::WriteAllText((Join-Path $evidenceDir 'Git-State.json'), ($gitRecord | ConvertTo-Json -Depth 4), [Text.UTF8Encoding]::new($false))
    Add-Line ('GIT_STATE_COLLECTED=PASS | head=' + $head + '; branch=' + $branch + '; dirty=' + $status.Count)

    $certificates = [System.Collections.Generic.List[object]]::new()
    foreach ($storePath in @('Cert:\CurrentUser\My', 'Cert:\LocalMachine\My')) {
        $items = @(Get-ChildItem -LiteralPath $storePath -ErrorAction SilentlyContinue)
        foreach ($cert in $items) {
            $keyAlgorithm = ''
            $keySize = $null
            try {
                $keyAlgorithm = [string]$cert.PublicKey.Key.KeyAlgorithm.ToString()
                $keySize = $cert.PublicKey.Key.KeySize
            }
            catch {}
            $certificates.Add([ordered]@{
                store = $storePath
                subject = [string]$cert.Subject
                issuer = [string]$cert.Issuer
                thumbprint = [string]$cert.Thumbprint
                serialNumber = [string]$cert.SerialNumber
                notBefore = $cert.NotBefore.ToUniversalTime().ToString('o')
                notAfter = $cert.NotAfter.ToUniversalTime().ToString('o')
                hasPrivateKey = [bool]$cert.HasPrivateKey
                keyAlgorithm = $keyAlgorithm
                keySize = $keySize
            })
        }
    }
    [IO.File]::WriteAllText((Join-Path $evidenceDir 'Certificates.json'), ($certificates | ConvertTo-Json -Depth 5), [Text.UTF8Encoding]::new($false))
    $privateKeyCerts = @($certificates | Where-Object { $_.hasPrivateKey })
    $selfSigned = @($privateKeyCerts | Where-Object { $_.subject -eq $_.issuer })
    Add-Line ('SEC13_KEY_INVENTORY=PASS | private_key_certificates=' + $privateKeyCerts.Count + '; self_signed=' + $selfSigned.Count)
    Add-Line ('SEC13_CERTIFICATE_CLASSIFICATION=' + $(if ($privateKeyCerts.Count -gt 0 -and $selfSigned.Count -eq $privateKeyCerts.Count) { 'SELF_SIGNED_DEV_TEST_ONLY' } else { 'REVIEW_REQUIRED' }))

    $sid = $identity.User.Value
    $storagePaths = [System.Collections.Generic.List[string]]::new()
    $candidateRoots = @(
        (Join-Path $env:APPDATA ('Microsoft\Crypto\RSA\' + $sid)),
        (Join-Path $env:APPDATA ('Microsoft\Crypto\Keys\' + $sid)),
        'C:\ProgramData\Microsoft\Crypto\RSA\MachineKeys',
        'C:\ProgramData\Microsoft\Crypto\Keys'
    )
    foreach ($root in $candidateRoots) {
        if (Test-Path -LiteralPath $root -PathType Container) {
            $storagePaths.Add($root)
            foreach ($file in @(Get-ChildItem -LiteralPath $root -Recurse -File -ErrorAction SilentlyContinue)) {
                $storagePaths.Add($file.FullName)
            }
        }
    }

    $repoKeyFiles = [System.Collections.Generic.List[string]]::new()
    foreach ($file in @(Get-ChildItem -LiteralPath $repoPath -Recurse -File -ErrorAction SilentlyContinue)) {
        if ($file.Extension -in @('.pfx', '.p12', '.key', '.pem')) {
            $repoKeyFiles.Add($file.FullName)
            $storagePaths.Add($file.FullName)
        }
    }

    $uniquePaths = @($storagePaths | Select-Object -Unique)
    $aclRecords = [System.Collections.Generic.List[object]]::new()
    foreach ($path in $uniquePaths) {
        $aclRecords.Add((Get-AclRecord $path))
    }
    [IO.File]::WriteAllText((Join-Path $evidenceDir 'Key-Storage-ACL.json'), ($aclRecords | ConvertTo-Json -Depth 7), [Text.UTF8Encoding]::new($false))
    [IO.File]::WriteAllText((Join-Path $evidenceDir 'Repo-Key-Files.json'), ($repoKeyFiles | ConvertTo-Json -Depth 3), [Text.UTF8Encoding]::new($false))
    Add-Line ('SEC13_KEY_STORAGE_SNAPSHOT=PASS | paths=' + $uniquePaths.Count + '; repo_key_files=' + $repoKeyFiles.Count)

    $template = @'
# SEC13 Custody Attestation

This file contains non-secret custody metadata only. Do not place private keys, passwords, recovery codes or secret file contents here.

- Custody owner (name / role):
- Backup custodian (name / role):
- Approved key storage location(s):
- Storage protection / encryption:
- Access control policy reference:
- Last access review date:
- Authorized principals / groups:
- Rotation policy reference:
- Last rotation date:
- Recovery procedure reference:
- Last recovery test date:
- Incident / compromise procedure reference:
- Evidence references:
- Attested by:
- Attestation date (UTC):
'@
    [IO.File]::WriteAllText((Join-Path $evidenceDir 'Custody-Attestation-Template.md'), $template, [Text.UTF8Encoding]::new($false))

    $summary = [ordered]@{
        timestampUtc = (Get-Date).ToUniversalTime().ToString('o')
        repository = $repoPath
        head = $head
        branch = $branch
        dirtyCount = $status.Count
        privateKeyCertificateCount = $privateKeyCerts.Count
        selfSignedPrivateKeyCertificateCount = $selfSigned.Count
        certificateClassification = if ($privateKeyCerts.Count -gt 0 -and $selfSigned.Count -eq $privateKeyCerts.Count) { 'SELF_SIGNED_DEV_TEST_ONLY' } else { 'REVIEW_REQUIRED' }
        keyStoragePathCount = $uniquePaths.Count
        repoKeyFileCount = $repoKeyFiles.Count
        custodyOwner = 'PENDING_HUMAN_CONFIRMATION'
        keyStorageLocation = 'PENDING_CUSTODIAN_CONFIRMATION'
        accessControlEvidence = 'PENDING_REVIEW_OF_COLLECTED_ACL'
        rotationRecoveryEvidence = 'PENDING_POLICY_OR_ATTESTATION'
        result = 'PENDING'
        evidenceDirectory = $evidenceDir
    }
    [IO.File]::WriteAllText((Join-Path $evidenceDir 'Summary.json'), ($summary | ConvertTo-Json -Depth 5), [Text.UTF8Encoding]::new($false))

    Add-Line 'SEC13_CUSTODY_OWNER=PENDING | human confirmation required'
    Add-Line 'SEC13_KEY_STORAGE_LOCATION=PENDING | technical paths collected; custodian confirmation required'
    Add-Line 'SEC13_ACCESS_CONTROL_EVIDENCE=PENDING | ACL snapshot collected; custodian review required'
    Add-Line 'SEC13_ROTATION_RECOVERY_EVIDENCE=PENDING | policy or signed attestation required'
    Add-Line 'SEC13_CUSTODY_EVIDENCE=PENDING | technical collection complete; human attestation incomplete'
    Add-Line 'PRIVATE_KEY_MATERIAL_EXPORTED=NONE'
}
catch {
    $failed = $true
    Add-Line ('ERROR=' + $_.Exception.ToString())
}
finally {
    Add-Line ''
    Add-Line ('RESULT=' + $(if ($failed) { 'FAIL' } else { 'PENDING' }))
    if ($evidenceDir) { Add-Line ('EVIDENCE=' + $evidenceDir) }
    Add-Line ('UTC=' + (Get-Date).ToUniversalTime().ToString('o'))
    if ([string]::IsNullOrWhiteSpace($reportPath)) {
        New-Item -ItemType Directory -Path $OutputRoot -Force | Out-Null
        $reportPath = Join-Path $OutputRoot ('ExpertExport-SEC13Custody-Report-' + (Get-Date -Format 'yyyyMMdd_HHmmss') + '.txt')
    }
    $lines | Set-Content -LiteralPath $reportPath -Encoding utf8
    if (Get-Command Set-Clipboard -ErrorAction SilentlyContinue) {
        $initialText = $lines -join [Environment]::NewLine
        Set-Clipboard -Value $initialText
        $readback = (Get-Clipboard -Raw).TrimEnd([char[]]@([char]13, [char]10))
        $expected = $initialText.TrimEnd([char[]]@([char]13, [char]10))
        $clipboardPass = $readback -eq $expected
        Add-Line ('CLIPBOARD_READBACK=' + $(if ($clipboardPass) { 'PASS' } else { 'FAIL' }))
        if (-not $clipboardPass) { $failed = $true }
        $lines | Set-Content -LiteralPath $reportPath -Encoding utf8
        $finalText = $lines -join [Environment]::NewLine
        Set-Clipboard -Value $finalText
        $finalReadback = (Get-Clipboard -Raw).TrimEnd([char[]]@([char]13, [char]10))
        if ($finalReadback -ne $finalText.TrimEnd([char[]]@([char]13, [char]10))) {
            Write-Host 'CLIPBOARD_FINAL_READBACK=FAIL'
            $failed = $true
        }
        else {
            Write-Host 'CLIPBOARD_FINAL_READBACK=PASS'
        }
    }
    Write-Host ('REPORT: ' + $reportPath)
}

if ($failed) { exit 1 }
exit 2

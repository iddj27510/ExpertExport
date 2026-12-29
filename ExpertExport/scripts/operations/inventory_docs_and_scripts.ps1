#requires -Version 7.0
[CmdletBinding()]
param(
    [string]$Repo='D:\projects\Autodesk\Add-in\ExpertExport',
    [string]$OutputRoot='D:\www',
    [string]$DateTag='20261216'
)
$ErrorActionPreference='Stop'
. (Join-Path (Split-Path -Parent $PSScriptRoot) '_common.ps1')
Start-Report "EXPERT EXPORT - DOCUMENTATION AND SCRIPT INVENTORY"
try {
$stamp=Get-Date -Format 'yyyyMMdd-HHmmss'
$docs=@(Get-ChildItem -LiteralPath (Join-Path $Repo 'documents') -Recurse -File)
$scripts=@(Get-ChildItem -LiteralPath (Join-Path $Repo 'scripts') -Recurse -File)
function Save-Inventory($Files,[string]$Name){
    $rows=foreach($f in $Files){[pscustomobject]@{Path=$f.FullName.Substring($Repo.Length+1);Extension=$f.Extension;Bytes=$f.Length;LastWriteTime=$f.LastWriteTime.ToString('o');SHA256=(Get-FileHash -LiteralPath $f.FullName -Algorithm SHA256).Hash}}
    $path=Join-Path $OutputRoot "$Name-$DateTag.csv";$rows|Export-Csv -LiteralPath $path -NoTypeInformation -Encoding utf8;return $path
}
$docCsv=Save-Inventory $docs 'ExpertExport-Documentation-Inventory'
$scriptCsv=Save-Inventory $scripts 'ExpertExport-Script-Inventory'
$duplicates=@($docs+$scripts|Get-FileHash -Algorithm SHA256|Group-Object Hash|Where-Object{$_.Count -gt 1})
$dupPath=Join-Path $OutputRoot "ExpertExport-Documentation-Duplicate-Register-$DateTag.txt"
$lines=@("DUPLICATE_GROUPS=$($duplicates.Count)");foreach($g in $duplicates){$lines+="HASH=$($g.Name)";$lines+=@($g.Group|ForEach-Object{"FILE=$($_.Path)"})}
[IO.File]::WriteAllLines($dupPath,$lines,[Text.UTF8Encoding]::new($false))
$linkLines=[System.Collections.Generic.List[string]]::new()
foreach($f in @($docs|Where-Object{$_.Extension -in @('.md','.markdown')})){
    $text=[IO.File]::ReadAllText($f.FullName)
    foreach($m in [regex]::Matches($text,'\[[^\]]+\]\(([^)]+)\)')){
        $target=$m.Groups[1].Value.Trim();if($target -match '^(https?://|mailto:|#)'){continue};$target=($target -split '#')[0];if(-not $target){continue}
        $resolved=[IO.Path]::GetFullPath((Join-Path $f.DirectoryName $target));if(-not (Test-Path -LiteralPath $resolved)){$linkLines.Add("SOURCE=$($f.FullName.Substring($Repo.Length+1)); MISSING=$target")}
    }
}
$linkPath=Join-Path $OutputRoot "ExpertExport-Documentation-Link-Report-$DateTag.txt";[IO.File]::WriteAllLines($linkPath,$linkLines,[Text.UTF8Encoding]::new($false))
[pscustomobject]@{DocumentationCsv=$docCsv;ScriptCsv=$scriptCsv;DuplicateReport=$dupPath;LinkReport=$linkPath;MissingLinks=$linkLines.Count}|ConvertTo-Json -Compress
if($linkLines.Count){Write-Host "LINK_REPORT=REVIEW; MISSING=$($linkLines.Count)"}else{Write-Host 'LINK_REPORT=PASS'}
    Complete-Report -Success $true -Next 'Review the generated output.'
}
catch {
    Complete-Report -Success $false -Error $_.Exception.Message
}

#requires -Version 7.0
[CmdletBinding()]
param([string]$Repo='D:\projects\Autodesk\Add-in\ExpertExport')
$ErrorActionPreference='Stop'
. (Join-Path (Split-Path -Parent $PSScriptRoot) '_common.ps1')
Start-Report "EXPERT EXPORT - AI OPTIONAL BOUNDARY"
try {
$checks=@(
    @{File='documents/planning/AI-Copilot-Optional-v1.1.0.md';Pattern='AI is an optional helper'},
    @{File='documents/planning/AI-Copilot-Optional-v1.1.0.md';Pattern='No mandatory online account'},
    @{File='documents/planning/AI-Copilot-Optional-v1.1.0.md';Pattern='No background upload'},
    @{File='documents/architecture/AI-Copilot-Architecture.md';Pattern='The core never calls a provider directly'},
    @{File='documents/legal/Privacy-Policy.md';Pattern='No AI provider is contacted during normal startup or export'},
    @{File='documents/product/User-Guide.txt';Pattern='If AI is unavailable, all core features continue to work normally'}
)
foreach($check in $checks){$path=Join-Path $Repo $check.File;if(-not (Test-Path -LiteralPath $path)){throw "Missing AI boundary document: $($check.File)"};$text=[IO.File]::ReadAllText($path);if(-not $text.Contains($check.Pattern)){throw "AI boundary phrase missing in $($check.File): $($check.Pattern)"}}
Write-Host 'RESULT=AI_OPTIONAL_BOUNDARY_PASS'
    Complete-Report -Success $true -Next 'Review the generated output.'
}
catch {
    Complete-Report -Success $false -Error $_.Exception.Message
}

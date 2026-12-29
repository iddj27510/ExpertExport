[CmdletBinding()]
param(
    [string]$ModulePath,
    [switch]$CheckDoctor
)

$ErrorActionPreference = 'Stop'
. (Join-Path (Split-Path -Parent $PSScriptRoot) '_common.ps1')
if (-not $ModulePath) { $ModulePath = Join-Path $PSScriptRoot 'ExpertExport.Automation.psd1' }
Start-Report 'EXPERT EXPORT - AUTOMATION MODULE CONTRACT'
try {
    $failed = $false
    function Check([string]$Name, [bool]$Ok, [string]$Detail = '') {
        $status = if ($Ok) { 'PASS' } else { 'FAIL' }
        $script:failed = $script:failed -or (-not $Ok)
        $line = "$Name=$status"
        if ($Detail) { $line += " | $Detail" }
        Add-Report $line
        Write-Host $line
    }

    $importOutput = & Import-Module $ModulePath -Force -Verbose *>&1
    $importText = (@($importOutput | ForEach-Object { $_.ToString() }) -join [Environment]::NewLine)
    $warnings = @($importText -split [Environment]::NewLine | Where-Object { $_ -match 'unapproved verbs' })
    Check 'UNAPPROVED_VERB_WARNING_ABSENT' ($warnings.Count -eq 0) ($warnings -join ' | ')

    $functions = @(
        'Start-ExpertExportJob', 'Start-ExpertExportWorkflow', 'Stop-ExpertExportJob', 'Test-ExpertExportJob',
        'Get-ExpertExportJob', 'Get-ExpertExportJobList', 'Get-ExpertExportDoctor', 'Reset-ExpertExportInterruptedJobs'
    )
    $aliases = @('Submit-ExpertExportJob', 'Submit-ExpertExportWorkflow', 'Cancel-ExpertExportJob', 'Verify-ExpertExportJob')
    foreach ($name in $functions) {
        Check "FUNCTION_$name" ([bool](Get-Command -Name $name -CommandType Function -Module ExpertExport.Automation -ErrorAction SilentlyContinue))
    }
    foreach ($name in $aliases) {
        Check "ALIAS_$name" ([bool](Get-Command -Name $name -CommandType Alias -Module ExpertExport.Automation -ErrorAction SilentlyContinue))
    }

    if ($CheckDoctor) {
        $repo = Split-Path -Parent (Split-Path -Parent $PSScriptRoot)
        $env:EXPERTEXPORT_AUTOMATION_CLI = Join-Path $repo 'src\Automation\ExpertExport.Automation.Cli\bin\Release\net8.0\ExpertExport.Automation.Cli.dll'
        $doctor = Get-ExpertExportDoctor
        Check 'DOCTOR_READY' ([bool]$doctor.Ready) (($doctor.Warnings) -join '; ')
    }

    if ($failed) { throw 'Automation module contract failed.' }
    Complete-Report -Success $true -Next 'Run the workflow example.'
}
catch {
    Complete-Report -Success $false -Error $_.Exception.Message
    throw
}

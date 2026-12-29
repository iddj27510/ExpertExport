[CmdletBinding()]
param(
    [string]$WorkflowPath = (Join-Path $PSScriptRoot 'sheet-metal-dxf.json'),
    [int]$TimeoutSeconds = 600
)

$ErrorActionPreference = 'Stop'
. (Join-Path (Split-Path -Parent $PSScriptRoot) '_common.ps1')
Start-Report 'EXPERT EXPORT - SHEET METAL DXF WORKFLOW'
try {
    $modulePath = Join-Path (Split-Path -Parent $PSScriptRoot) 'ExpertExport.Automation.psd1'
    Import-Module $modulePath -Force

    $doctor = Get-ExpertExportDoctor
    $doctor | Format-List | Out-String | Write-Host
    if (-not $doctor.Ready) {
        throw 'Expert Export automation is not ready. Resolve the doctor warnings and try again.'
    }

    $result = Start-ExpertExportWorkflow -Path $WorkflowPath -Wait -Verify -TimeoutSeconds $TimeoutSeconds
    $result | ConvertTo-Json -Depth 6 | Write-Host
    Complete-Report -Success $true -Next 'Review the workflow result.'
}
catch {
    Complete-Report -Success $false -Error $_.Exception.Message
}

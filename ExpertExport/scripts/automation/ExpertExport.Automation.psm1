Set-StrictMode -Version Latest

function Invoke-AutomationCli {
    param([string[]]$Arguments)
    $cli = $env:EXPERTEXPORT_AUTOMATION_CLI
    if ([string]::IsNullOrWhiteSpace($cli)) {
        $cli = Join-Path $PSScriptRoot 'cli\ExpertExport.Automation.Cli.dll'
    }
    if (-not (Test-Path -LiteralPath $cli -PathType Leaf)) {
        throw "Automation CLI not found: $cli. Set EXPERTEXPORT_AUTOMATION_CLI or run the installer script."
    }
    $oldPreference = $ErrorActionPreference
    $ErrorActionPreference = 'Continue'
    try {
        $output = @(& dotnet $cli @Arguments 2>&1 | ForEach-Object { $_.ToString() })
        $code = $LASTEXITCODE
    }
    finally {
        $ErrorActionPreference = $oldPreference
    }
    if ($code -ne 0) {
        throw ($output -join [Environment]::NewLine).Trim()
    }
    $text = ($output -join [Environment]::NewLine).Trim()
    if ([string]::IsNullOrWhiteSpace($text)) { return $null }
    return $text | ConvertFrom-Json
}

function Start-ExpertExportJob {
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)][string]$Source,
        [Parameter(Mandatory)][string]$Output,
        [ValidateSet('DXF', 'STEP', 'STEP AP214', 'PDF', 'STL')][string]$Format = 'DXF',
        [string]$FileNameTemplate = '{doc:Name}',
        [ValidateSet('VERSION', 'SKIP')][string]$CollisionMode = 'VERSION',
        [string]$DxfVersion = '2018',
        [ValidateSet('Flat', 'Mirror source folders', 'Per assembly folder')][string]$OutputLayout = 'Flat',
        [string]$DisplayName,
        [string]$OccurrencePath,
        [string]$ScopeRoot,
        [bool]$KeepFlatPattern = $false,
        [string]$OuterProfileLayer = '0',
        [string]$InteriorProfilesLayer = '0',
        [string]$ModelState,
        [string]$IdempotencyKey
    )
    $arguments = @('submit', '--source', $Source, '--output', $Output, '--format', $Format,
        '--template', $FileNameTemplate, '--collision', $CollisionMode, '--dxf-version', $DxfVersion,
        '--output-layout', $OutputLayout, '--keep-flat-pattern', $KeepFlatPattern.ToString().ToLowerInvariant(),
        '--outer-profile-layer', $OuterProfileLayer, '--interior-profiles-layer', $InteriorProfilesLayer)
    if (-not [string]::IsNullOrWhiteSpace($DisplayName)) { $arguments += @('--display-name', $DisplayName) }
    if (-not [string]::IsNullOrWhiteSpace($OccurrencePath)) { $arguments += @('--occurrence-path', $OccurrencePath) }
    if (-not [string]::IsNullOrWhiteSpace($ScopeRoot)) { $arguments += @('--scope-root', $ScopeRoot) }
    if (-not [string]::IsNullOrWhiteSpace($ModelState)) { $arguments += @('--model-state', $ModelState) }
    if (-not [string]::IsNullOrWhiteSpace($IdempotencyKey)) { $arguments += @('--idempotency-key', $IdempotencyKey) }
    Invoke-AutomationCli -Arguments $arguments
}

function Get-ExpertExportJob {
    [CmdletBinding()]
    param([Parameter(Mandatory)][string]$Id)
    Invoke-AutomationCli -Arguments @('status', '--id', $Id)
}

function Stop-ExpertExportJob {
    [CmdletBinding()]
    param([Parameter(Mandatory)][string]$Id)
    Invoke-AutomationCli -Arguments @('cancel', '--id', $Id)
}

Set-Alias -Name Submit-ExpertExportJob -Value Start-ExpertExportJob
Set-Alias -Name Cancel-ExpertExportJob -Value Stop-ExpertExportJob
Export-ModuleMember -Function @('Start-ExpertExportJob', 'Get-ExpertExportJob', 'Stop-ExpertExportJob') -Alias @('Submit-ExpertExportJob', 'Cancel-ExpertExportJob')

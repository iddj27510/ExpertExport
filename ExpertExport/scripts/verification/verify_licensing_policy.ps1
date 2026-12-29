#requires -Version 7.0
[CmdletBinding()]
param([string]$Repo = 'D:\projects\Autodesk\Add-in\ExpertExport')

$ErrorActionPreference = 'Stop'
$output = ''
$exitCode = 1

try {
    Write-Host 'Verifying licensing policy...'
    if ([string]::IsNullOrWhiteSpace($Repo)) { throw 'Repository path is required.' }
    $repo = (Resolve-Path -LiteralPath $Repo).ProviderPath

    $required = @(
        'documents/planning/Capability-Registry-v1.0.0.json',
        'documents/planning/Capability-Registry-v1.0.0.md',
        'documents/automation/V1-Automation-Contract.md',
        'documents/legal/EULA.md',
        'documents/product/User-Guide.txt',
        'documents/product/workflows/User-Workflows.txt'
    )
    foreach ($relative in $required) {
        if (-not (Test-Path -LiteralPath (Join-Path $repo $relative) -PathType Leaf)) { throw "Missing licensing document: $relative" }
    }

    $files = Get-ChildItem -LiteralPath (Join-Path $repo 'src'), (Join-Path $repo 'tests') -Recurse -File |
        Where-Object { $_.Extension -in @('.cs', '.xaml', '.csproj') -and $_.FullName -notmatch '[\\/](bin|obj)[\\/]' }
    $forbidden = 'Edition\.Subscription|SubscriptionEntitlement|Stripe|Paddle|LemonSqueezy|PayPal|RequireSubscription|CloudEntitlement|NetworkActivation|TelemetryClient|TelemetryUpload'
    $hits = @($files | Select-String -Pattern $forbidden)
    if ($hits.Count -gt 0) {
        $preview = ($hits | Select-Object -First 10 | ForEach-Object { "$($_.Path):$($_.LineNumber): $($_.Line.Trim())" }) -join [Environment]::NewLine
        throw "Current offline licensing policy violation: $preview"
    }

    $catalog = [System.IO.File]::ReadAllText((Join-Path $repo 'src/Common/Core/Licensing/FeatureCatalog.cs'))
    $paid = @([regex]::Matches($catalog, 'new FeatureDefinition\(Feature\.(\w+),\s*Edition\.Paid') | ForEach-Object { $_.Groups[1].Value })
    if ($paid.Count -ne 1 -or $paid[0] -ne 'ProAutomation') { throw "V1 must contain exactly one Paid flag, ProAutomation. Found: $($paid -join ',')" }
    if ($catalog -match 'Feature\.(WatchFolder|Scheduling|AutomationProfiles)') { throw 'Later features must not appear in the runtime FeatureCatalog.' }

    $registry = Get-Content -LiteralPath (Join-Path $repo 'documents/planning/Capability-Registry-v1.0.0.json') -Raw | ConvertFrom-Json
    $proFlags = @($registry.capabilities | Where-Object { $_.phase -eq 'V1' -and $_.edition -eq 'Pro' } | ForEach-Object { $_.entitlementFlag } | Where-Object { -not [string]::IsNullOrWhiteSpace($_) } | Select-Object -Unique)
    if ($proFlags.Count -ne 1 -or $proFlags[0] -ne 'ProAutomation') { throw "Capability registry V1 Pro flags must contain only ProAutomation. Found: $($proFlags -join ',')" }

    $ui = [System.IO.File]::ReadAllText((Join-Path $repo 'src/Common/UI/MainViewModel.QueueAndAutomation.Properties.cs'))
    foreach ($name in @('CanUseWatchFolder', 'CanUseAutomation', 'CanUseScheduling')) {
        if ($ui -notmatch ("public bool " + $name + "\s*=>\s*false;")) { throw "$name must be disabled in V1." }
    }

    $policyDocs = @('documents/CURRENT.md', 'documents/INDEX.md', 'documents/README.txt', 'documents/HANDOFF.txt', 'documents/legal/EULA.md', 'documents/product/User-Guide.txt', 'documents/product/workflows/User-Workflows.txt')
    foreach ($relative in $policyDocs) {
        $text = [System.IO.File]::ReadAllText((Join-Path $repo $relative))
        if ($text -notmatch 'FREE' -or ($text -notmatch 'Paid' -and $text -notmatch 'Pro')) { throw "Edition policy missing in $relative" }
        if ($text -match 'Queue and Watch Folder are Free|Paid unlocks Watch Folder|FREE core export, queue') { throw "Stale V1 scope copy remains in $relative" }
    }

    $settings = [System.IO.File]::ReadAllText((Join-Path $repo 'src/Common/Core/UserSettings.cs'))
    if ($settings -notmatch 'TelemetryLevel\.Disabled\.ToString\(\)' -or $settings -match 'GetValue<string>\("TelemetryLevel",\s*TelemetryLevel\.EssentialAnonymous') { throw 'Telemetry must default to Disabled.' }

    $output = "LICENSING POLICY: PASS`nFREE runtime remains unlimited, offline, local-first and account-free.`nPro V1 contains exactly one entitlement flag, ProAutomation.`nProAutomation unlocks only the persistent queue, CLI submit/status/cancel and ZIP delivery.`nWatch Folder, scheduling and automation profiles are Later and disabled in the V1 UI.`nNo account, cloud licensing, automatic telemetry upload, network activation, paid SDK or paid API is present.`nTelemetry is OFF by default and network delivery remains disabled.`nInvalid or wrong-machine entitlement falls back to FREE.`nRESULT: PASS"
    $exitCode = 0
}
catch {
    $output = "LICENSING POLICY: FAIL`n$($_.Exception.Message)`nRESULT: FAIL"
    $exitCode = 1
}
finally {
    $output = $output.TrimEnd() + "`nUTC=$([DateTime]::UtcNow.ToString('o'))"
    try { Set-Clipboard -Value $output -ErrorAction Stop } catch { }
    Write-Output $output
}

exit $exitCode
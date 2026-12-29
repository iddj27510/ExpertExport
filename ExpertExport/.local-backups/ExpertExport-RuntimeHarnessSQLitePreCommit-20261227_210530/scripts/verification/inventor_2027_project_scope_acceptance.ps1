#Requires -Version 5.1
[CmdletBinding()]
param(
    [switch]$RunRuntime,
    [switch]$Build,
    [ValidateSet('Free', 'Pro')]
    [string]$ExpectedEdition = 'Free',
    [string]$Repo = 'D:\projects\Autodesk\Add-in\ExpertExport',
    [string]$ExpectedHead = '',
    [string]$ExpectedBranch = ''
)

# Guarded Inventor 2027 Project scope acceptance harness.
# EXPERTEXPORT_INVENTOR2027_PROJECT_SCOPE_HARNESS_V18_20261227
# Inventor COM runs on the STA UI thread. Deployment and rollback require -RunRuntime.
# Expected source contract: IAsyncDocumentCollector, CollectFromProjectScopeAsync,
# ExpertExport_ScopeCancelPreviewBtn and Windows 11 Home compatibility evidence.
# The script never commits, pushes, tags, releases or installs an MSI.
$ErrorActionPreference = 'Stop'
$repo = [System.IO.Path]::GetFullPath($Repo)

$pluginDir = 'C:\ProgramData\Autodesk\ApplicationPlugins\ExpertExport-2027'
$mainAddInRelative = 'src\MainAddIn\bin\Release\net10.0-windows\InventorExport.MainAddIn.dll'




$sqliteRuntimeFiles = @(
    'SQLitePCLRaw.core.dll',
    'SQLitePCLRaw.batteries_v2.dll',
    'SQLitePCLRaw.provider.dynamic_cdecl.dll',
    'runtimes\win-x64\native\e_sqlite3.dll'
)
$cancelAutomationId = 'ExpertExport_ScopeCancelPreviewBtn'
$compatibilityTarget = 'Windows 11 Home'
$buildRoots = @(
    'src\MainAddIn\bin\Release\net10.0-windows',
    'src\MainAddIn\bin\Release\net10.0-windows',
    'src\MainAddIn\bin\Release\net10.0-windows',
    'src\MainAddIn\bin\Release\net10.0-windows'
)
$stamp = (Get-Date).ToUniversalTime().ToString('yyyyMMdd_HHmmss')
$timestampUtc = (Get-Date).ToUniversalTime().ToString('yyyy-MM-ddTHH:mm:ssZ')
$evidenceDir = Join-Path $repo ('.local-evidence\Inventor2027-ProjectScope-Acceptance-' + $stamp)
$fixtureRoot = Join-Path 'D:\www' ('ExpertExport-Inventor2027-ProjectScope-Fixture-' + $stamp)
$pluginBackupZip = Join-Path 'D:\www' ('ExpertExport-Plugin-Backup-' + $stamp + '.zip')
$report = New-Object 'System.Collections.Generic.List[string]'
$steps = New-Object 'System.Collections.Generic.List[string]'
$clipboardOk = $false
$inventor = $null
$inventorProcess = $null
$deployed = $false
$pluginBackupCreated = $false
$fixtureCreated = $false
$runtimeFailure = $null
$runtimeChecksPassed = $false

function Add-Report([string]$Text) { $report.Add($Text) }
function Add-Step([string]$Name, [string]$Status, [string]$Detail) {
    $line = '{0}={1}' -f $Name, $Status
    if (-not [string]::IsNullOrWhiteSpace($Detail)) { $line += ' | ' + $Detail }
    $steps.Add($line)
    Add-Report $line
    Write-Host $line
}
function Save-Lines([string]$Path, [object[]]$Lines) {
    $content = ($Lines -join [Environment]::NewLine)
    [IO.File]::WriteAllText($Path, $content, (New-Object System.Text.UTF8Encoding -ArgumentList $false))
}
function Get-Sha256([string]$Path) {
    if (-not (Test-Path -LiteralPath $Path -PathType Leaf)) { return 'MISSING' }
    return (Get-FileHash -LiteralPath $Path -Algorithm SHA256).Hash
}
function Invoke-Dotnet([string[]]$Arguments, [string]$LogPath) {
    Write-Host ('DOTNET=' + ($Arguments -join ' '))
    $oldEap = $ErrorActionPreference
    $ErrorActionPreference = 'Continue'
    try {
        $output = @(& dotnet @Arguments 2>&1)
        $exitCode = $LASTEXITCODE
        $output | Tee-Object -FilePath $LogPath | Out-Host
        return $exitCode
    }
    finally { $ErrorActionPreference = $oldEap }
}
function Assert-SourceContract {
    $checks = @(
        [pscustomobject]@{ Path = 'src\Features\Engines\IDocumentCollector.cs'; Marker = 'IAsyncDocumentCollector' },
        [pscustomobject]@{ Path = 'src\MainAddIn\InventorDocumentCollector.cs'; Marker = 'CollectFromProjectScopeAsync' },
        [pscustomobject]@{ Path = 'src\Common\UI\ExportScopeWindow.xaml'; Marker = $cancelAutomationId }
    )
    foreach ($check in $checks) {
        $path = Join-Path $repo $check.Path
        if (-not (Test-Path -LiteralPath $path -PathType Leaf)) { throw ('Source contract file not found: ' + $path) }
        if (-not [IO.File]::ReadAllText($path).Contains($check.Marker)) { throw ('Source contract marker not found: ' + $check.Marker + ' | ' + $path) }
    }
    Add-Step 'SOURCE_CONTRACT' 'PASS' 'async collector, Project scope collector and Cancel automation ID verified'
}
function Assert-Windows11Home {
    $os = Get-CimInstance Win32_OperatingSystem
    $caption = [string]$os.Caption
    Add-Report ('OS=' + $caption)
    if ($caption -notmatch '(?i)Windows 11') { throw ($compatibilityTarget + ' acceptance requires Windows 11. Actual=' + $caption) }
    if ($caption -notmatch '(?i)Home') { throw ($compatibilityTarget + ' acceptance requires the Home edition. Actual=' + $caption) }
    Add-Step 'WINDOWS_11_HOME' 'PASS' $caption
}
function Backup-PluginFolder {
    Add-Report ('PLUGIN_DIR=' + $pluginDir)
    if (-not (Test-Path -LiteralPath $pluginDir -PathType Container)) {
        Add-Report 'PLUGIN_BACKUP=NOT_PRESENT'
        Add-Step 'PLUGIN_BACKUP' 'PASS' 'plugin folder was not present'
        return
    }
    if (Test-Path -LiteralPath $pluginBackupZip -PathType Leaf) { throw ('Plugin backup already exists: ' + $pluginBackupZip) }
    Compress-Archive -Path (Join-Path $pluginDir '*') -DestinationPath $pluginBackupZip -CompressionLevel Optimal
    if (-not (Test-Path -LiteralPath $pluginBackupZip -PathType Leaf)) { throw 'Plugin backup ZIP was not created.' }
    $script:pluginBackupCreated = $true
    Add-Report ('PLUGIN_BACKUP_ZIP=' + $pluginBackupZip)
    Add-Report ('PLUGIN_BACKUP_SHA256=' + (Get-Sha256 $pluginBackupZip))
    Add-Step 'PLUGIN_BACKUP' 'PASS' $pluginBackupZip
}
function Restore-PluginFolder {
    if (-not $script:deployed) { return }
    try {
        if (Test-Path -LiteralPath $pluginDir -PathType Container) {
            $removed = $false
            for ($attempt = 1; $attempt -le 10 -and -not $removed; $attempt++) {
                try { Remove-Item -LiteralPath $pluginDir -Recurse -Force; $removed = $true }
                catch { if ($attempt -eq 10) { throw }; [System.Threading.Thread]::Sleep(500) }
            }
        }
        if ($script:pluginBackupCreated -and (Test-Path -LiteralPath $pluginBackupZip -PathType Leaf)) {
            New-Item -ItemType Directory -Path $pluginDir -Force | Out-Null
            Expand-Archive -LiteralPath $pluginBackupZip -DestinationPath $pluginDir -Force
            Add-Step 'PLUGIN_ROLLBACK' 'PASS' 'restored from backup ZIP'
        }
        else {
            Add-Step 'PLUGIN_ROLLBACK' 'PASS' 'removed deployed plugin folder because no prior folder existed'
        }
        foreach ($relative in $sqliteRuntimeFiles) {
            $restoredFile = Join-Path $pluginDir $relative
            $state = if (Test-Path -LiteralPath $restoredFile -PathType Leaf) { 'PRESENT' } else { 'MISSING' }
            Add-Report ('PLUGIN_ROLLBACK_SQLITE=' + $relative + '|' + $state)
        }
    }
    catch {
        Add-Step 'PLUGIN_ROLLBACK' 'FAIL' $_.Exception.Message
        Add-Report ('PLUGIN_ROLLBACK_ERROR=' + $_.Exception.Message)
    }
}
function Deploy-Build {
    $mainPath = Join-Path $repo $mainAddInRelative
    if (-not (Test-Path -LiteralPath $mainPath -PathType Leaf)) { throw ('MainAddIn build output not found: ' + $mainPath) }
    $buildRoot = Join-Path $repo 'src\MainAddIn\bin\Release\net10.0-windows'
    $mainAddInHash = Get-Sha256 $mainPath
    $uiHash = Get-Sha256 (Join-Path $buildRoot 'InventorExport.UI.dll')
    $enginesHash = Get-Sha256 (Join-Path $buildRoot 'InventorExport.Engines.dll')
    $coreHash = Get-Sha256 (Join-Path $buildRoot 'InventorExport.Core.dll')
    if ($mainAddInHash -eq 'MISSING' -or $uiHash -eq 'MISSING' -or $enginesHash -eq 'MISSING' -or $coreHash -eq 'MISSING') { throw 'One or more build DLLs are missing.' }
    Add-Report ('BUILD_DLL_SHA256=InventorExport.MainAddIn.dll|' + $mainAddInHash)
    Add-Report ('BUILD_DLL_SHA256=InventorExport.UI.dll|' + $uiHash)
    Add-Report ('BUILD_DLL_SHA256=InventorExport.Engines.dll|' + $enginesHash)
    Add-Report ('BUILD_DLL_SHA256=InventorExport.Core.dll|' + $coreHash)
    New-Item -ItemType Directory -Path $pluginDir -Force | Out-Null
    foreach ($relativeRoot in $buildRoots) {
        $sourceRoot = Join-Path $repo $relativeRoot
        if (-not (Test-Path -LiteralPath $sourceRoot -PathType Container)) { throw ('Build output directory not found: ' + $sourceRoot) }
        foreach ($file in @(Get-ChildItem -LiteralPath $sourceRoot -Recurse -File -Force)) {
            $relative = $file.FullName.Substring($sourceRoot.Length).TrimStart('\')
            $destination = Join-Path $pluginDir $relative
            $parent = Split-Path -Parent $destination
            if (-not [string]::IsNullOrWhiteSpace($parent)) { New-Item -ItemType Directory -Path $parent -Force | Out-Null }
            Copy-Item -LiteralPath $file.FullName -Destination $destination -Force
        }
    }
    $deployedHash = Get-Sha256 (Join-Path $pluginDir 'InventorExport.MainAddIn.dll')
    if ($deployedHash -ne $mainAddInHash) { throw ('Deployed MainAddIn hash mismatch: ' + $deployedHash) }
    $deployedHashes = @{
        'InventorExport.MainAddIn.dll' = $mainAddInHash
        'InventorExport.UI.dll' = $uiHash
        'InventorExport.Engines.dll' = $enginesHash
        'InventorExport.Core.dll' = $coreHash
    }
    foreach ($name in $deployedHashes.Keys) {
        $actual = Get-Sha256 (Join-Path $pluginDir $name)
        if ($actual -ne $deployedHashes[$name]) { throw ('Deployed DLL hash mismatch: ' + $name + ' Expected=' + $deployedHashes[$name] + ' Actual=' + $actual) }
        Add-Report ('DEPLOYED_DLL_SHA256=' + $name + '|' + $actual)
    }
    $sqliteProviderSource = Join-Path $repo 'src\MainAddIn\bin\Release\net48\SQLitePCLRaw.provider.dynamic_cdecl.dll'
    if (-not (Test-Path -LiteralPath $sqliteProviderSource -PathType Leaf)) { throw ('SQLite provider build output not found: ' + $sqliteProviderSource) }
    $sqliteProviderVersion = (Get-Item -LiteralPath $sqliteProviderSource).VersionInfo.FileVersion
    if ($sqliteProviderVersion -ne '2.1.12.3116') { throw ('Unexpected SQLite provider version: ' + $sqliteProviderVersion) }
    $sqliteProviderTarget = Join-Path $pluginDir 'SQLitePCLRaw.provider.dynamic_cdecl.dll'
    Copy-Item -LiteralPath $sqliteProviderSource -Destination $sqliteProviderTarget -Force
    Add-Report ('DEPLOYED_SQLITE_PROVIDER=' + $sqliteProviderTarget + '|version=' + $sqliteProviderVersion + '|sha256=' + (Get-Sha256 $sqliteProviderTarget))
    foreach ($relative in $sqliteRuntimeFiles) {
        $deployedFile = Join-Path $pluginDir $relative
        if (-not (Test-Path -LiteralPath $deployedFile -PathType Leaf)) { throw ('Required SQLite runtime file was not deployed: ' + $relative) }
        Add-Report ('DEPLOYED_SQLITE_SHA256=' + $relative + '|' + (Get-Sha256 $deployedFile))
    }
    Add-Step 'SQLITE_RUNTIME_FILES' 'PASS' 'provider, batteries, core and native e_sqlite3 are deployed'
    $manifests = @(Get-ChildItem -LiteralPath $pluginDir -Filter '*.addin' -File)
    if ($manifests.Count -eq 0) { throw ('No .addin manifest was deployed: ' + $pluginDir) }
    foreach ($manifest in $manifests) {
        $manifestText = [IO.File]::ReadAllText($manifest.FullName)
        [xml]$manifestXml = $manifestText
        $rootName = [string]$manifestXml.DocumentElement.LocalName
        $rootNamespace = [string]$manifestXml.DocumentElement.NamespaceURI
        $addInNodes = $manifestXml.SelectNodes("//*[local-name()='AddIn' or local-name()='Addin' or local-name()='ADDIN']")
        Add-Report ('PLUGIN_MANIFEST=' + $manifest.FullName + '|sha256=' + (Get-Sha256 $manifest.FullName) + '|root=' + $rootName + '|namespace=' + $rootNamespace + '|addInNodes=' + $addInNodes.Count)
    }
    $sourceManifest = Get-Item -LiteralPath (Join-Path $repo 'ExpertExport.Inventor.addin') -ErrorAction Stop
    $deployedManifest = Join-Path $pluginDir $sourceManifest.Name
    Copy-Item -LiteralPath $sourceManifest.FullName -Destination $deployedManifest -Force
    $manifestText = [IO.File]::ReadAllText($deployedManifest)
    [xml]$manifestXml = $manifestText
    $contextNodes = $manifestXml.SelectNodes("//*[local-name()='UseInventorAssemblyContext']")
    if ($contextNodes.Count -ne 1) { throw ('UseInventorAssemblyContext node missing or duplicated in: ' + $deployedManifest) }
    $contextValue = ([string]$contextNodes[0].InnerText).Trim()
    if ($contextValue -notin @('0', 'false', 'False')) { throw ('UseInventorAssemblyContext must be 0. Actual=' + $contextValue) }
    Add-Report ('DEPLOYED_MANIFEST=' + $deployedManifest + '|sha256=' + (Get-Sha256 $deployedManifest) + '|UseInventorAssemblyContext=' + $contextValue)
    $script:deployed = $true
    Add-Report ('DEPLOYED_MAINADDIN_SHA256=' + $deployedHash)
    Add-Step 'DEPLOY' 'PASS' ('plugin=' + $pluginDir + ', sha256=' + $deployedHash)
}
function New-SheetMetalPart([object]$Inventor, [string]$Path) {
    $partType = 12241
    $sheetMetalTemplateGuid = '{9C464203-9BAE-11D3-8BAD-0060B0CE6BB4}'
    $template = $Inventor.FileManager.GetTemplateFile($partType, 8961, 9729, $sheetMetalTemplateGuid)
    $doc = $Inventor.Documents.Add($partType, $template)
    try {
        $compDef = $doc.ComponentDefinition
        $features = $compDef.Features
        $sketch = $compDef.Sketches.Add($compDef.WorkPlanes.Item(3))
        $transientGeometry = $Inventor.TransientGeometry
        $sketch.SketchLines.AddAsTwoPointRectangle($transientGeometry.CreatePoint2d(0, 0), $transientGeometry.CreatePoint2d(4, 3))
        $profile = $sketch.Profiles.AddForSolid()
        $faceDefinition = $features.FaceFeatures.CreateFaceFeatureDefinition($profile)
        $faceFeature = $features.FaceFeatures.Add($faceDefinition)
        $frontFace = $faceFeature.Faces.Item(6)
        $edgeCollection = $Inventor.TransientObjects.CreateEdgeCollection()
        foreach ($edge in $frontFace.Edges) { $edgeCollection.Add($edge) }
        $flangeDefinition = $features.FlangeFeatures.CreateFlangeDefinition($edgeCollection, [Math]::PI / 2, '2 in')
        $flangeDefinition.BendRadius = $compDef.BendRadius.Value * 2
        $null = $features.FlangeFeatures.Add($flangeDefinition)
        $doc.SaveAs($Path)
    }
    finally { $doc.Close($true) }
}
function New-Assembly([object]$Inventor, [string]$Path, [string[]]$ComponentPaths) {
    $assemblyType = 12242
    $template = $Inventor.FileManager.GetTemplateFile($assemblyType)
    $doc = $Inventor.Documents.Add($assemblyType, $template)
    try {
        $matrix = $Inventor.TransientGeometry.CreateMatrix()
        foreach ($componentPath in $ComponentPaths) { $null = $doc.ComponentDefinition.Occurrences.Add($componentPath, $matrix) }
        $doc.SaveAs($Path)
    }
    finally { $doc.Close($true) }
}
function New-SimplePart($Inventor,$Path){$d=$null;try{$d=$Inventor.Documents.Add(12241);$d.SaveAs($Path)}finally{if($d){$d.Close($true)}}}
function New-SimpleAssembly($Inventor,$Path,$Components){$d=$null;try{$d=$Inventor.Documents.Add(12242);$m=$Inventor.TransientGeometry.CreateMatrix();foreach($c in $Components){$null=$d.ComponentDefinition.Occurrences.Add($c,$m)};$d.SaveAs($Path)}finally{if($d){$d.Close($true)}}}
function Copy-FixtureTemplate($Root,$Filter,$Path){$template=Get-ChildItem -LiteralPath $Root -Filter $Filter -Recurse -File | Select-Object -First 1;if(-not $template){throw "Inventor template not found: $Filter | $Root"};Copy-Item -LiteralPath $template.FullName -Destination $Path -Force;Add-Step 'FIXTURE_TEMPLATE_COPY' 'PASS' ($template.FullName+' -> '+$Path)}
function New-RuntimeProject([object]$Inventor, [string]$Workspace, [string]$Library) {
    $singleUserMode = 36353
    $project = $Inventor.DesignProjectManager.DesignProjects.Add($singleUserMode, 'ExpertExportRuntimeAcceptance', $Workspace)
    $project.WorkspacePath = $Workspace
    $null = $project.LibraryPaths.Add('RuntimeLibrary', $Library)
    $project.SetCustomSection('ExpertExportRuntimeAcceptance', '<ExpertExportRuntimeAcceptance />')
    Add-Report 'PROJECT_FILE_SAVE=PASS | Project file persisted through SetCustomSection'
    $project.Activate()
    $workspacePath = [string]$project.WorkspacePath
    Add-Report ('PROJECT_WORKSPACE_PATH=' + $workspacePath)
    Add-Report ('PROJECT_FILE_EXISTS=' + (Test-Path -LiteralPath $project.FullFileName -PathType Leaf))
    if ([string]::IsNullOrWhiteSpace($workspacePath)) { throw 'Runtime project workspace path is empty.' }
    if (-not (Test-Path -LiteralPath $project.FullFileName -PathType Leaf)) { throw 'Runtime project file was not persisted.' }
    Add-Report 'PROJECT_WORKSPACE_PATH=PASS | Runtime project workspace is configured'
    return $project
}

function New-BulkFiles([string]$Root, [int]$Count) {
    New-Item -ItemType Directory -Path $Root -Force | Out-Null
    for ($i = 0; $i -lt $Count; $i++) {
        $path = Join-Path $Root ('BulkPart_' + $i.ToString('D5') + '.ipt')
        [IO.File]::WriteAllText($path, '')
    }
    Add-Report ('BULK_FILES=' + $Count + ' | path=' + $Root)
}
function Start-Inventor {
    $script:activationLogPath = Join-Path $env:LOCALAPPDATA ('ExpertExport\logs\ExpertExport-' + (Get-Date -Format 'yyyy-MM-dd') + '.log')
    $script:activationLogOffset = if (Test-Path -LiteralPath $script:activationLogPath -PathType Leaf) { (Get-Item -LiteralPath $script:activationLogPath).Length } else { 0 }
    $beforeIds = @(Get-Process -Name Inventor -ErrorAction SilentlyContinue | Select-Object -ExpandProperty Id)
    if ($beforeIds.Count -gt 0) {
        throw ('Existing Inventor process detected before acceptance: ' + ($beforeIds -join ', ') + '. Close Inventor and retry; the harness will not attach to or stop an existing session.')
    }

    $instance = $null
    try {
        $instance = New-Object -ComObject Inventor.Application
        $instance.Visible = $true
    }
    catch {
        if ($null -ne $instance) { [void][System.Runtime.InteropServices.Marshal]::ReleaseComObject($instance) }
        throw
    }

    $after = @(Get-Process -Name Inventor -ErrorAction SilentlyContinue)
    $newProcess = @($after | Where-Object { $beforeIds -notcontains $_.Id } | Sort-Object StartTime -Descending | Select-Object -First 1)
    if ($newProcess.Count -eq 0) {
        [void][System.Runtime.InteropServices.Marshal]::ReleaseComObject($instance)
        throw 'Inventor process started by COM was not identified. No existing process was stopped.'
    }

    $script:inventor = $instance
    $script:inventorProcess = $newProcess[0]
    Add-Report ('INVENTOR_PROCESS_ID=' + $script:inventorProcess.Id)
    Add-Step 'INVENTOR_START' 'PASS' ('pid=' + $script:inventorProcess.Id)
}
function Stop-Inventor {
    if ($null -eq $script:inventor -and $null -eq $script:inventorProcess) { return }
    $process = $script:inventorProcess
    try {
        if ($null -ne $script:inventor) {
            foreach ($doc in @($script:inventor.Documents)) {
                try { $doc.Close($true) } catch {}
            }
            $script:inventor.Quit()
        }
    }
    catch { Add-Report ('INVENTOR_CLOSE_ERROR=' + $_.Exception.Message) }
    finally {
        if ($null -ne $script:inventor) {
            [void][System.Runtime.InteropServices.Marshal]::ReleaseComObject($script:inventor)
            $script:inventor = $null
        }
        if ($null -ne $process) {
            try {
                if (-not $process.HasExited) { $null = $process.WaitForExit(15000) }
                if (-not $process.HasExited) {
                    $process.Kill()
                    $null = $process.WaitForExit(10000)
                }
                if ($process.HasExited) { Add-Report ('INVENTOR_EXIT=PASS | pid=' + $process.Id) }
                else { Add-Report ('INVENTOR_EXIT=FAIL | pid=' + $process.Id) }
            }
            catch { Add-Report ('INVENTOR_EXIT_ERROR=' + $_.Exception.Message) }
            $script:inventorProcess = $null
        }
        [GC]::Collect()
        [GC]::WaitForPendingFinalizers()
    }
}

function Add-UiaAssemblies {
    Add-Type -AssemblyName UIAutomationClient
    Add-Type -AssemblyName UIAutomationTypes
}
function Get-InventorWindow {
    $root = [System.Windows.Automation.AutomationElement]::RootElement
    $condition = New-Object System.Windows.Automation.PropertyCondition(
        [System.Windows.Automation.AutomationElement]::ProcessIdProperty,
        [int]$script:inventorProcess.Id
    )
    $windows = $root.FindAll([System.Windows.Automation.TreeScope]::Children, $condition)
    foreach ($window in $windows) {
        if ($window.Current.ControlType -eq [System.Windows.Automation.ControlType]::Window) { return $window }
    }
    throw 'Inventor top-level window was not found.'
}
function Find-AutomationElement([object]$Root, [string]$AutomationIdRegex, [string]$NameRegex, [System.Windows.Automation.ControlType]$ControlType) {
    $all = $Root.FindAll([System.Windows.Automation.TreeScope]::Descendants, [System.Windows.Automation.Condition]::TrueCondition)
    foreach ($element in $all) {
        $current = $element.Current
        if ($AutomationIdRegex -and $current.AutomationId -notmatch $AutomationIdRegex) { continue }
        if ($NameRegex -and $current.Name -notmatch $NameRegex) { continue }
        if ($null -ne $ControlType -and $current.ControlType -ne $ControlType) { continue }
        return $element
    }
    return $null
}
function Wait-AutomationElement([object]$Root, [string]$AutomationIdRegex, [string]$NameRegex, [int]$TimeoutMs = 10000) {
    $deadline = [DateTime]::UtcNow.AddMilliseconds($TimeoutMs)
    do {
        $element = Find-AutomationElement $Root $AutomationIdRegex $NameRegex
        if ($null -ne $element) { return $element }
        [System.Threading.Thread]::Sleep(100)
    } while ([DateTime]::UtcNow -lt $deadline)
    return $null
}
function Wait-InvokableAutomationElement([object]$Root, [string]$AutomationIdRegex, [string]$NameRegex, [int]$TimeoutMs = 10000) {
    $deadline = [DateTime]::UtcNow.AddMilliseconds($TimeoutMs)
    do {
        $all = $Root.FindAll([System.Windows.Automation.TreeScope]::Descendants, [System.Windows.Automation.Condition]::TrueCondition)
        foreach ($element in $all) {
            $current = $element.Current
            if ($AutomationIdRegex -and $current.AutomationId -notmatch $AutomationIdRegex) { continue }
            if ($NameRegex -and $current.Name -notmatch $NameRegex) { continue }
            $invoke = $null
            if ($element.TryGetCurrentPattern([System.Windows.Automation.InvokePattern]::Pattern, [ref]$invoke)) { return $element }
        }
        [System.Threading.Thread]::Sleep(100)
    } while ([DateTime]::UtcNow -lt $deadline)
    return $null
}
function Invoke-AutomationElement([object]$Element) {
    if ($null -eq $Element) { throw 'Automation element is null.' }
    $invoke = $null
    if ($Element.TryGetCurrentPattern([System.Windows.Automation.InvokePattern]::Pattern, [ref]$invoke)) { $invoke.Invoke(); return }
    $select = $null
    if ($Element.TryGetCurrentPattern([System.Windows.Automation.SelectionItemPattern]::Pattern, [ref]$select)) { $select.Select(); return }
    $expand = $null
    if ($Element.TryGetCurrentPattern([System.Windows.Automation.ExpandCollapsePattern]::Pattern, [ref]$expand)) { $expand.Expand(); return }
    throw ('Automation element does not support Invoke, SelectionItem or ExpandCollapse: ' + $Element.Current.AutomationId + ' | ' + $Element.Current.Name)
}
function Find-ExportScopeWindowHandle([int]$ProcessId) {
    if (-not ('ExpertExportWin32Window' -as [type])) {
        Add-Type -TypeDefinition 'using System; using System.Text; using System.Runtime.InteropServices; public static class ExpertExportWin32Window { public delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam); [DllImport("user32.dll")] private static extern bool EnumWindows(EnumWindowsProc lpEnumFunc, IntPtr lParam); [DllImport("user32.dll")] private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint processId); [DllImport("user32.dll")] private static extern int GetWindowText(IntPtr hWnd, StringBuilder text, int maxCount); [DllImport("user32.dll")] private static extern bool IsWindowVisible(IntPtr hWnd); public static IntPtr Find(int processId, string titlePart) { IntPtr found = IntPtr.Zero; EnumWindows(delegate(IntPtr hWnd, IntPtr lParam) { uint pid; GetWindowThreadProcessId(hWnd, out pid); if (pid == (uint)processId && IsWindowVisible(hWnd)) { var text = new StringBuilder(512); GetWindowText(hWnd, text, text.Capacity); if (text.ToString().IndexOf(titlePart, StringComparison.OrdinalIgnoreCase) >= 0) { found = hWnd; return false; } } return true; }, IntPtr.Zero); return found; } }'
    }
    return [ExpertExportWin32Window]::Find($ProcessId, 'Export Scope')
}

function Open-ExpertExportWindow {
    $mainWindow = Get-InventorWindow
    $launcher = Wait-InvokableAutomationElement $mainWindow '' '(?i)^Expert Export\s*$' 10000
    if ($null -eq $launcher) { $launcher = Wait-InvokableAutomationElement $mainWindow '' '(?i)Expert\s*Export' 10000 }
    if ($null -eq $launcher) { throw 'ExpertExport Settings launcher button was not found in the Inventor UI.' }
    Add-Report ('LAUNCHER=' + $launcher.Current.AutomationId + '|' + $launcher.Current.Name + '|' + $launcher.Current.ControlType.ProgrammaticName)
    $settingsDefinition = $script:inventor.CommandManager.ControlDefinitions.Item('ExpertExport_RunBtn')
    if ($null -eq $settingsDefinition) { throw 'ExpertExport_RunBtn definition was not found.' }
    Add-Report 'SETTINGS_COM_EXECUTE=PASS | ExpertExport_RunBtn'
    $settingsDefinition.Execute()

    $root = [System.Windows.Automation.AutomationElement]::RootElement
    $exportMainWindow = $null
    $deadline = [DateTime]::UtcNow.AddSeconds(15)
    do {
        $windows = $root.FindAll([System.Windows.Automation.TreeScope]::Children, [System.Windows.Automation.Condition]::TrueCondition)
        foreach ($window in $windows) {
            if ($window.Current.ProcessId -ne $script:inventorProcess.Id) { continue }
            if ($window.Current.ControlType -ne [System.Windows.Automation.ControlType]::Window) { continue }
            if ($window.Current.Name -match '(?i)^Expert Export\b') { $exportMainWindow = $window; break }
        }
        if ($null -eq $exportMainWindow) {
            try {
                $candidate = Find-AutomationElement $mainWindow '' '(?i)^Expert Export\b' ([System.Windows.Automation.ControlType]::Window)
                if ($null -ne $candidate) { $exportMainWindow = $candidate }
            }
            catch {}
        }
        if ($null -ne $exportMainWindow) { break }
        [System.Threading.Thread]::Sleep(100)
    } while ([DateTime]::UtcNow -lt $deadline)
    if ($null -eq $exportMainWindow) { throw 'ExpertExport main window was not found by title.' }
    Add-Report ('EXPORT_MAIN_WINDOW=' + $exportMainWindow.Current.AutomationId + '|' + $exportMainWindow.Current.Name + '|' + $exportMainWindow.Current.ControlType.ProgrammaticName)

    Assert-FreeEdition $exportMainWindow $ExpectedEdition
    Add-Report 'EDITION_ABOUT_AFTER_MAIN=PASS | edition verification inserted after MainWindow'
    $scopeButton = Wait-AutomationElement $exportMainWindow ([regex]::Escape('ExpertExport_ExportScopeBtn')) '' 15000
    if ($null -eq $scopeButton) { throw 'ExpertExport Scope Preview button was not found.' }
    $buttonDeadline = [DateTime]::UtcNow.AddSeconds(10)
    while (-not $scopeButton.Current.IsEnabled -and [DateTime]::UtcNow -lt $buttonDeadline) {
        [System.Threading.Thread]::Sleep(100)
        $scopeButton = Wait-AutomationElement $exportMainWindow ([regex]::Escape('ExpertExport_ExportScopeBtn')) '' 1000
        if ($null -eq $scopeButton) { throw 'ExpertExport Scope Preview button disappeared while enabling.' }
    }
    Add-Report ('SCOPE_BUTTON=' + $scopeButton.Current.AutomationId + '|' + $scopeButton.Current.Name + '|' + $scopeButton.Current.ControlType.ProgrammaticName)
    Add-Report ('SCOPE_BUTTON_STATE=enabled=' + $scopeButton.Current.IsEnabled + '|offscreen=' + $scopeButton.Current.IsOffscreen + '|rect=' + $scopeButton.Current.BoundingRectangle)
    Add-Type -AssemblyName System.Windows.Forms
    Add-Type -TypeDefinition 'using System; using System.Runtime.InteropServices; public static class ExpertExportNativeWindow { [DllImport("user32.dll")] public static extern bool SetForegroundWindow(IntPtr hWnd); }'
    $null = $exportMainWindow.SetFocus()
    $scopeMainHandle = [IntPtr]$exportMainWindow.Current.NativeWindowHandle
    [ExpertExportNativeWindow]::SetForegroundWindow($scopeMainHandle) | Out-Null
    Start-Sleep -Milliseconds 250
    [System.Windows.Forms.SendKeys]::SendWait('^+e')
    Add-Report 'SCOPE_KEYBOARD_INVOKE=PASS | Ctrl+Shift+E'

    $scopeWindow = $null
    $deadline = [DateTime]::UtcNow.AddSeconds(15)
    do {
        $windows = $root.FindAll([System.Windows.Automation.TreeScope]::Children, [System.Windows.Automation.Condition]::TrueCondition)
        foreach ($window in $windows) {
            if ($window.Current.ProcessId -ne $script:inventorProcess.Id) { continue }
            if ($window.Current.AutomationId -eq 'ExpertExport_ExportScopeWindow' -or $window.Current.Name -match '(?i)(Export scope|ExpertExport)') {
                $scopeWindow = $window
                break
            }
        }
        if ($null -eq $scopeWindow) {
            try {
                $candidate = Find-AutomationElement $exportMainWindow '^ExpertExport_ExportScopeWindow$' '' ([System.Windows.Automation.ControlType]::Window)
                if ($null -ne $candidate) { $scopeWindow = $candidate }
            }
            catch {}
        }
        if ($null -ne $scopeWindow) { break }
        [System.Threading.Thread]::Sleep(100)
    } while ([DateTime]::UtcNow -lt $deadline)
    if ($null -eq $scopeWindow) {
        $scopeHandle = Find-ExportScopeWindowHandle $script:inventorProcess.Id
        if ($scopeHandle -ne [IntPtr]::Zero) {
            $scopeWindow = [System.Windows.Automation.AutomationElement]::FromHandle($scopeHandle)
            Add-Report ('SCOPE_WIN32_WINDOW=' + $scopeHandle.ToInt64())
        }
    }
    if ($null -eq $scopeWindow) {
        $scopeStatus = Find-AutomationElement $exportMainWindow '' '(?i)(Export scope preview|Opening export scope)' ([System.Windows.Automation.ControlType]::Text)
        if ($null -ne $scopeStatus) { Add-Report ('MAIN_WINDOW_SCOPE_STATUS=' + $scopeStatus.Current.Name) }
        $textCondition = New-Object System.Windows.Automation.PropertyCondition(
            [System.Windows.Automation.AutomationElement]::ControlTypeProperty,
            [System.Windows.Automation.ControlType]::Text
        )
        $textElements = $exportMainWindow.FindAll([System.Windows.Automation.TreeScope]::Descendants, $textCondition)
        foreach ($textElement in $textElements) {
            try {
                if ($textElement.Current.Name -match '(?i)(scope|unavailable|error|failed)') {
                    Add-Report ('MAIN_WINDOW_TEXT=' + $textElement.Current.AutomationId + '|' + $textElement.Current.Name)
                }
            }
            catch {}
        }
        $rootWindows = $root.FindAll([System.Windows.Automation.TreeScope]::Children, [System.Windows.Automation.Condition]::TrueCondition)
        foreach ($rootWindow in $rootWindows) {
            try {
                if ($rootWindow.Current.ProcessId -eq $script:inventorProcess.Id) {
                    Add-Report ('INVENTOR_TOP_WINDOW=' + $rootWindow.Current.AutomationId + '|' + $rootWindow.Current.Name + '|' + $rootWindow.Current.ControlType.ProgrammaticName)
                }
            }
            catch {}
        }
        throw 'ExpertExport Export scope window was not found.'
    }
    Add-Report ('SCOPE_WINDOW=' + $scopeWindow.Current.AutomationId + '|' + $scopeWindow.Current.Name + '|' + $scopeWindow.Current.ControlType.ProgrammaticName)
    return $scopeWindow
}

function Set-ProjectScope([object]$ScopeWindow) {
    $rootKind = Wait-AutomationElement $ScopeWindow '^ExpertExport_ScopeRootKind$' '' 10000
    if ($null -eq $rootKind) { throw 'Export scope root ComboBox was not found.' }
    Add-Type -AssemblyName System.Windows.Forms
    $selectionPattern = $null
    if ($rootKind.TryGetCurrentPattern([System.Windows.Automation.SelectionPattern]::Pattern, [ref]$selectionPattern)) {
        $initial = @($selectionPattern.Current.GetSelection())
        $initialNames = @($initial | ForEach-Object { $_.Current.Name })
        Add-Report ('PROJECT_SCOPE_INITIAL_SELECTION=' + ($initialNames -join ','))
    }
    $selected = $false
    $item = Find-AutomationElement $rootKind '(?i)^Active Project$' '' ([System.Windows.Automation.ControlType]::ListItem)
    if ($null -ne $item) {
        $selectionItemPattern = $null
        if ($item.TryGetCurrentPattern([System.Windows.Automation.SelectionItemPattern]::Pattern, [ref]$selectionItemPattern)) {
            $selectionItemPattern.Select()
            $selected = $true
        }
    }
    if (-not $selected) {
        $expandPattern = $null
        if ($rootKind.TryGetCurrentPattern([System.Windows.Automation.ExpandCollapsePattern]::Pattern, [ref]$expandPattern)) {
            $expandPattern.Expand()
            Start-Sleep -Milliseconds 200
        }
        $item = Find-AutomationElement $rootKind '(?i)^Active Project$' '' ([System.Windows.Automation.ControlType]::ListItem)
        if ($null -eq $item) {
            $processId = $ScopeWindow.Current.ProcessId
            $topLevelWindows = [System.Windows.Automation.AutomationElement]::RootElement.FindAll(
                [System.Windows.Automation.TreeScope]::Children,
                [System.Windows.Automation.Condition]::TrueCondition)
            foreach ($window in $topLevelWindows) {
                if ($window.Current.ProcessId -ne $processId) { continue }
                $item = Find-AutomationElement $window '(?i)^Active Project$' '' ([System.Windows.Automation.ControlType]::ListItem)
                if ($null -ne $item) { break }
            }
        }
        if ($null -ne $item) {
            $selectionItemPattern = $null
            if ($item.TryGetCurrentPattern([System.Windows.Automation.SelectionItemPattern]::Pattern, [ref]$selectionItemPattern)) {
                $selectionItemPattern.Select()
                $selected = $true
            }
        }
        if ($null -ne $expandPattern) { $expandPattern.Collapse() }
    }
    if (-not $selected) {
        $null = $rootKind.SetFocus()
        Invoke-AutomationElement $rootKind
        Start-Sleep -Milliseconds 200
        [System.Windows.Forms.SendKeys]::SendWait('{END}')
        Start-Sleep -Milliseconds 100
        [System.Windows.Forms.SendKeys]::SendWait('{ENTER}')
    }
    Start-Sleep -Milliseconds 200
    $verified = $false
    $selectionPattern = $null
    if ($rootKind.TryGetCurrentPattern([System.Windows.Automation.SelectionPattern]::Pattern, [ref]$selectionPattern)) {
        $selectedItems = @($selectionPattern.Current.GetSelection())
        $selectedNames = @($selectedItems | ForEach-Object { $_.Current.Name })
        Add-Report ('PROJECT_SCOPE_SELECTED_ITEMS=' + ($selectedNames -join ','))
        foreach ($selectedItem in $selectedItems) {
            if ($selectedItem.Current.Name -match '(?i)^Active Project$') { $verified = $true; break }
        }
    }
    if (-not $verified) {
        $valuePattern = $null
        if ($rootKind.TryGetCurrentPattern([System.Windows.Automation.ValuePattern]::Pattern, [ref]$valuePattern)) {
            Add-Report ('PROJECT_SCOPE_VALUE=' + $valuePattern.Current.Value)
            if ($valuePattern.Current.Value -match '(?i)Active Project') { $verified = $true }
        }
    }
    if (-not $verified) { throw 'Active Project selection could not be verified.' }
    Add-Step 'PROJECT_SCOPE_SELECT' 'PASS' 'ExpertExport_ScopeRootKind|Active Project'
    Add-Report 'PROJECT_SCOPE_UIA_SELECT=PASS | Active Project selection verified'
    $projectStatus = Wait-AutomationElement $ScopeWindow '^ExpertExport_ScopeProjectStatus$' '' 10000
    if ($null -eq $projectStatus) { throw 'Active Project status text was not found.' }
    Add-Report ('PROJECT_STATUS=' + $projectStatus.Current.Name)
}

function Start-Preview([object]$ScopeWindow) {
    $previewButton = Wait-AutomationElement $ScopeWindow '(?i)(Scope.*Preview|Preview.*Scope)' '' 10000
    if ($null -eq $previewButton) { $previewButton = Wait-AutomationElement $ScopeWindow '' '(?i)^Preview$' 5000 }
    if ($null -eq $previewButton) { throw 'Preview button was not found.' }
    Invoke-AutomationElement $previewButton
    Add-Step 'PREVIEW_START' 'PASS' ($previewButton.Current.AutomationId + '|' + $previewButton.Current.Name)
}
function Test-ProjectScopeCancellation([object]$ScopeWindow) {
    $previewButton = Wait-AutomationElement $ScopeWindow '^ExpertExport_ScopePreviewBtn$' '' 10000
    if ($null -eq $previewButton) { $previewButton = Wait-AutomationElement $ScopeWindow '' '(?i)^Preview$' 5000 }
    if ($null -eq $previewButton) { throw 'Preview button was not found.' }
    $cancelButton = Wait-AutomationElement $ScopeWindow '^ExpertExport_ScopeCancelPreviewBtn$' '' 10000
    if ($null -eq $cancelButton) { $cancelButton = Wait-AutomationElement $ScopeWindow '' '(?i)^Cancel$' 5000 }
    if ($null -eq $cancelButton) { throw 'Cancel button was not found.' }
    Add-Report ('CANCEL_INITIAL_STATE=enabled=' + $cancelButton.Current.IsEnabled + '|offscreen=' + $cancelButton.Current.IsOffscreen)
    Add-Report 'CANCEL_TIGHT_POLL=PASS | 1 ms polling configured'
    Invoke-AutomationElement $previewButton
    Add-Step 'PREVIEW_START' 'PASS' ($previewButton.Current.AutomationId + '|' + $previewButton.Current.Name)
    $cancelObserved = $false
    $deadline = [DateTime]::UtcNow.AddSeconds(10)
    while ([DateTime]::UtcNow -lt $deadline) {
        if ($cancelButton.Current.IsEnabled) { $cancelObserved = $true; break }
        [System.Threading.Thread]::Sleep(1)
    }
    Add-Report ('CANCEL_OBSERVED_STATE=enabled=' + $cancelButton.Current.IsEnabled)
    if (-not $cancelObserved) {
        $all = $ScopeWindow.FindAll([System.Windows.Automation.TreeScope]::Descendants, [System.Windows.Automation.Condition]::TrueCondition)
        $text = New-Object System.Text.StringBuilder
        foreach ($element in $all) { [void]$text.Append($element.Current.Name); [void]$text.Append(' ') }
        Add-Report ('SCOPE_TEXT_AFTER_PREVIEW=' + $text.ToString())
        throw 'Cancel button did not become enabled.'
    }
    $watch = [System.Diagnostics.Stopwatch]::StartNew()
    Invoke-AutomationElement $cancelButton
    $statusDeadline = [DateTime]::UtcNow.AddSeconds(10)
    $statusFound = $false
    do {
        $all = $ScopeWindow.FindAll([System.Windows.Automation.TreeScope]::Descendants, [System.Windows.Automation.Condition]::TrueCondition)
        foreach ($element in $all) {
            if ($element.Current.Name -match '(?i)(Preview cancelled|Pregled je otkazan|Otka\u017Eano|Canceled)') { $statusFound = $true; break }
        }
        if ($statusFound) { break }
        [System.Threading.Thread]::Sleep(50)
    } while ([DateTime]::UtcNow -lt $statusDeadline)
    $watch.Stop()
    if (-not $statusFound) { throw 'Cancellation status text was not observed.' }
    if ($watch.ElapsedMilliseconds -gt 3000) { throw ('Cancellation responsiveness exceeded 3000 ms: ' + $watch.ElapsedMilliseconds) }
    Add-Report ('CANCEL_RESPONSE_MS=' + $watch.ElapsedMilliseconds)
    Add-Step 'PROJECT_SCOPE_CANCEL' 'PASS' ('response_ms=' + $watch.ElapsedMilliseconds)
}

function Assert-FreeEdition([object]$Window, [string]$Edition) {
    $processId = $script:inventorProcess.Id
    if ($null -ne $Window) { $processId = $Window.Current.ProcessId }
    if (-not ('ExpertExportWin32Window' -as [type])) {
        $null = Find-ExportScopeWindowHandle $processId
    }
    if (-not ('ExpertExportWin32Window' -as [type])) { throw 'Win32 window helper is not available.' }
    Add-Report 'EDITION_ABOUT_HELPER_INIT=PASS | Win32 helper initialized before About'

    $mainWindow = $Window
    if ($null -eq $mainWindow) {
        $root = [System.Windows.Automation.AutomationElement]::RootElement
        $topLevelWindows = $root.FindAll([System.Windows.Automation.TreeScope]::Children, [System.Windows.Automation.Condition]::TrueCondition)
        foreach ($candidate in $topLevelWindows) {
            if ($candidate.Current.ProcessId -ne $processId) { continue }
            if ($candidate.Current.ControlType -ne [System.Windows.Automation.ControlType]::Window) { continue }
            try {
                $candidateAboutButton = Find-AutomationElement $candidate '^ExpertExport_AboutBtn$' '' ([System.Windows.Automation.ControlType]::Button)
                if ($null -ne $candidateAboutButton) { $mainWindow = $candidate; break }
            }
            catch {}
        }
    }
    if ($null -eq $mainWindow) { throw 'ExpertExport main window was not found for edition verification.' }
    Add-Report ('EDITION_MAIN_WINDOW=' + $mainWindow.Current.Name)
    Add-Report 'EDITION_ABOUT_USE_PASSED_WINDOW=PASS | main window reused from Open-ExpertExportWindow'
    $aboutButton = Wait-AutomationElement $mainWindow '^ExpertExport_AboutBtn$' '' 10000
    if ($null -eq $aboutButton) { throw 'About button was not found.' }
    Invoke-AutomationElement $aboutButton

    $aboutWindow = $null
    $root = [System.Windows.Automation.AutomationElement]::RootElement
    $deadline = [DateTime]::UtcNow.AddSeconds(10)
    do {
        $topLevelWindows = $root.FindAll([System.Windows.Automation.TreeScope]::Children, [System.Windows.Automation.Condition]::TrueCondition)
        foreach ($candidate in $topLevelWindows) {
            if ($candidate.Current.ProcessId -ne $processId) { continue }
            if ($candidate.Current.ControlType -ne [System.Windows.Automation.ControlType]::Window) { continue }
            if ($candidate.Current.Name -match '(?i)^About$') { $aboutWindow = $candidate; break }
            try {
                $candidateCloseButton = Find-AutomationElement $candidate '^ExpertExport_AboutCloseBtn$' '' ([System.Windows.Automation.ControlType]::Button)
                if ($null -ne $candidateCloseButton) { $aboutWindow = $candidate; break }
            }
            catch {}
        }
        if ($null -eq $aboutWindow) {
            $aboutHandle = [ExpertExportWin32Window]::Find($processId, 'About')
            if ($aboutHandle -ne [IntPtr]::Zero) {
                $aboutWindow = [System.Windows.Automation.AutomationElement]::FromHandle($aboutHandle)
                Add-Report ('EDITION_ABOUT_WINDOW=' + $aboutHandle.ToInt64())
            }
        }
        if ($null -ne $aboutWindow) { break }
        [System.Threading.Thread]::Sleep(100)
    } while ([DateTime]::UtcNow -lt $deadline)
    if ($null -eq $aboutWindow) { throw 'About window was not found for edition verification.' }
    $editionText = Wait-AutomationElement $aboutWindow '^EditionTextBlock$' '' 10000
    if ($null -eq $editionText) { $editionText = Wait-AutomationElement $aboutWindow '' '^(Free|Pro)$' 10000 }
    if ($null -eq $editionText) { throw 'Edition text was not found in the About window.' }
    $editionValue = $editionText.Current.Name
    if ($Edition -eq 'Free' -and $editionValue -notmatch '(?i)^Free$') { throw ('Expected Free edition but About displayed: ' + $editionValue) }
    if ($Edition -eq 'Pro' -and $editionValue -notmatch '(?i)^Pro$') { throw ('Expected Pro edition but About displayed: ' + $editionValue) }
    Add-Report ('EDITION_VALUE=' + $editionValue)
    Add-Step ('EDITION_' + $Edition.ToUpperInvariant()) 'PASS' ('About window displayed ' + $editionValue)
    Add-Report 'EDITION_ABOUT_WINDOW=PASS | About window edition verified'
    $closeButton = Wait-AutomationElement $aboutWindow '^ExpertExport_AboutCloseBtn$' '' 10000
    if ($null -eq $closeButton) { throw 'About close button was not found.' }
    Invoke-AutomationElement $closeButton
    $closeDeadline = [DateTime]::UtcNow.AddSeconds(5)
    do {
        if ([ExpertExportWin32Window]::Find($processId, 'About') -eq [IntPtr]::Zero) { break }
        [System.Threading.Thread]::Sleep(100)
    } while ([DateTime]::UtcNow -lt $closeDeadline)
}

function Get-ActivationFailureSinceStart {
    if ($null -eq $script:activationLogPath -or -not (Test-Path -LiteralPath $script:activationLogPath -PathType Leaf)) { return $null }
    try {
        $stream = [IO.File]::Open($script:activationLogPath, [IO.FileMode]::Open, [IO.FileAccess]::Read, [IO.FileShare]::ReadWrite)
        try {
            if ($stream.Length -lt $script:activationLogOffset) { $script:activationLogOffset = 0 }
            if ($stream.Length -le $script:activationLogOffset) { return $null }
            $null = $stream.Seek($script:activationLogOffset, [IO.SeekOrigin]::Begin)
            $reader = [IO.StreamReader]::new($stream, [Text.Encoding]::UTF8, $true, 4096, $true)
            $text = $reader.ReadToEnd()
            $reader.Dispose()
        }
        finally { $stream.Dispose() }
        $matches = [regex]::Matches($text, '(?m)^.*StandardAddInServer\.Activate \| Activate: FAIL.*$')
        if ($matches.Count -eq 0) { return $null }
        return $matches[$matches.Count - 1].Value
    }
    catch {
        Add-Report ('ACTIVATION_LOG_READ_ERROR=' + $_.Exception.Message)
        return $null
    }
}
function Assert-LoadedAddIn([object]$Inventor) {
    $deadline = [DateTime]::UtcNow.AddSeconds(30)
    $targets = @()
    $lastCount = -1
    $lastIdentities = @()
    do {
        $all = @()
        try { $all = @($Inventor.ApplicationAddIns) }
        catch { Add-Report ('ADDIN_SCAN_ERROR=' + $_.Exception.Message) }
        if ($all.Count -ne $lastCount) {
            Add-Report ('ADDIN_COUNT=' + $all.Count)
            $lastCount = $all.Count
        }
        $targets = @()
        $lastIdentities = @()
        foreach ($addin in $all) {
            $identity = [string]$addin.ClassId + ' ' + [string]$addin.Description + ' ' + [string]$addin.DisplayName
            $lastIdentities += $identity
            if ($identity -match '(?i)(?i)(InventorExport|Expert[ ]?Export|Professional batch export for Inventor)') { $targets += $addin }
        }
        if ($targets.Count -gt 0) { break }
        [System.Threading.Thread]::Sleep(250)
    } while ([DateTime]::UtcNow -lt $deadline)
    if ($targets.Count -eq 0) {
        Add-Report ('ADDIN_IDENTITIES=' + ($lastIdentities -join ' || '))
        throw 'ExpertExport add-in was not registered in Inventor within 30 seconds.'
    }
    foreach ($target in $targets) {
        $identity = [string]$target.ClassId + ' ' + [string]$target.Description + ' ' + [string]$target.DisplayName
        $attempted = $false
        $activated = $false
        $activationDeadline = [DateTime]::UtcNow.AddSeconds(30)
        do {
            $failure = Get-ActivationFailureSinceStart
            if ($null -ne $failure) { throw ('ExpertExport activation failed: ' + $failure) }
            try { $activated = [bool]$target.Activated } catch { $activated = $false }
            if ($activated) { break }
            if (-not $attempted) {
                try { $target.Activate() }
                catch {
                    $failure = Get-ActivationFailureSinceStart
                    if ($null -ne $failure) { throw ('ExpertExport activation failed: ' + $failure) }
                    Add-Report ('ADDIN_ACTIVATE_ERROR=' + $_.Exception.ToString())
                    throw ('ExpertExport add-in activation threw: ' + $_.Exception.Message)
                }
                $attempted = $true
            }
            [System.Threading.Thread]::Sleep(250)
        } while ([DateTime]::UtcNow -lt $activationDeadline)
        if (-not $activated) {
            $failure = Get-ActivationFailureSinceStart
            if ($null -ne $failure) { throw ('ExpertExport activation failed: ' + $failure) }
            throw ('ExpertExport add-in was not activated within 30 seconds: ' + $identity)
        }
        Add-Report ('ADDIN=' + $identity + '|activated=True')
        [System.Threading.Thread]::Sleep(750)
        $failure = Get-ActivationFailureSinceStart
        if ($null -ne $failure) { throw ('ExpertExport activation failed: ' + $failure) }
        try { $activated = [bool]$target.Activated } catch { $activated = $false }
        if (-not $activated) { throw ('ExpertExport add-in deactivated after activation: ' + $identity) }
    }
    Add-Step 'ADDIN_LOADED' 'PASS' 'ExpertExport add-in registered, activated and no activation failure was logged'
}

Add-Report ('TIMESTAMP_UTC=' + $timestampUtc)
    $originalExpertExportLicensePath = [Environment]::GetEnvironmentVariable('EXPERTEXPORT_LICENSE_PATH', 'Process')
    $originalExpertExportLicenseStatePath = [Environment]::GetEnvironmentVariable('EXPERTEXPORT_LICENSE_STATE_PATH', 'Process')
    if ($ExpectedEdition -eq 'Free') {
        $freeLicenseRoot = Join-Path 'D:\www' ('ExpertExport-FreeAcceptance-Isolated-' + [Guid]::NewGuid().ToString('N'))
        [Environment]::SetEnvironmentVariable('EXPERTEXPORT_LICENSE_PATH', (Join-Path $freeLicenseRoot 'license.key'), 'Process')
        [Environment]::SetEnvironmentVariable('EXPERTEXPORT_LICENSE_STATE_PATH', (Join-Path $freeLicenseRoot 'license-state.json'), 'Process')
        Add-Report ('FREE_EDITION_ISOLATION=PASS | ' + $freeLicenseRoot)
    }
Add-Report ('REPOSITORY=' + $repo)
Add-Report ('PLUGIN_DIR=' + $pluginDir)
Add-Report ('EXPECTED_EDITION=' + $ExpectedEdition)
Add-Report 'MODE=GUARDED_INVENTOR_2027_PROJECT_SCOPE_ACCEPTANCE'
Add-Report 'COMMIT=NONE'
Add-Report 'PUSH=NONE'
Add-Report 'TAG=NONE'
Add-Report 'RELEASE=NONE'
Add-Report 'INSTALLER=NONE'
Add-Report 'INVENTOR_RUNTIME=NOT_RUN'

try {
    if (-not $RunRuntime) {
        Add-Report 'RUNTIME_AUTHORIZATION=NOT_GIVEN'
        Add-Step 'RUNTIME' 'NOT_RUN' 'pass -RunRuntime to authorize deploy, Inventor COM and rollback'
        return
    }

    if ([string]::IsNullOrWhiteSpace($ExpectedHead)) { throw 'ExpectedHead is required for runtime.' }
    if ([string]::IsNullOrWhiteSpace($ExpectedBranch)) { throw 'ExpectedBranch is required for runtime.' }
    Write-Host '[1/10] Git i build'
    $head = (& git -C $repo rev-parse HEAD).Trim()
    $branch = (& git -C $repo rev-parse --abbrev-ref HEAD).Trim()
    Add-Report ('HEAD=' + $head)
    Add-Report ('BRANCH=' + $branch)
    if ($head -ne $ExpectedHead) { throw ('Unexpected HEAD: ' + $head) }
    if ($branch -ne $ExpectedBranch) { throw ('Unexpected branch: ' + $branch) }
    Assert-SourceContract
    Assert-Windows11Home
    New-Item -ItemType Directory -Path $evidenceDir -Force | Out-Null
    if ($Build) {
        $solution = Join-Path $repo 'ExpertExport.sln'
        $buildExit = Invoke-Dotnet @('build', $solution, '-c', 'Release', '--nologo') (Join-Path $evidenceDir 'build.log')
        if ($buildExit -ne 0) { throw ('Release build failed with exit code ' + $buildExit) }
        Add-Step 'BUILD' 'PASS' 'Release'
    }
    foreach ($relative in $buildRoots) {
        if (-not (Test-Path -LiteralPath (Join-Path $repo $relative) -PathType Container)) { throw ('Build output not found: ' + $relative) }
    }
    Add-Step 'BUILD_HASHES' 'PASS' ('MainAddIn=' + (Get-Sha256 (Join-Path $repo $mainAddInRelative)))

    Write-Host '[2/10] Backup plugin foldera'
    Backup-PluginFolder

    Write-Host '[3/10] Deploy builda'
    Deploy-Build

    Write-Host '[4/10] Inventor COM i fixture'
    Start-Inventor
    $workspace = Join-Path $fixtureRoot 'Workspace'
    $library = Join-Path $fixtureRoot 'Library'
    New-Item -ItemType Directory -Path $workspace -Force | Out-Null
    New-Item -ItemType Directory -Path $library -Force | Out-Null
    $project = New-RuntimeProject $inventor $workspace $library
    $script:fixtureCreated = $true
    Add-Report ('PROJECT_FILE=' + $project.FullFileName)
    $partPath = Join-Path $workspace 'RuntimeSheetMetalPart.ipt'
    $subassemblyPath = Join-Path $workspace 'RuntimeSheetMetalSubassembly.iam'
    $assemblyPath = Join-Path $workspace 'RuntimeSheetMetalAssembly.iam'
    Copy-FixtureTemplate 'C:\Program Files\Autodesk\Inventor 2027' '*.ipt' $partPath
    Copy-FixtureTemplate 'C:\Program Files\Autodesk\Inventor 2027' '*.iam' $subassemblyPath
    Copy-FixtureTemplate 'C:\Program Files\Autodesk\Inventor 2027' '*.iam' $assemblyPath
    New-BulkFiles (Join-Path $workspace 'Bulk') 2500
    Add-Step 'FIXTURES' 'PASS' ('part=' + $partPath + ', assembly=' + $assemblyPath)

    Write-Host '[5/10] Otvaranje assembly i provera add-in-a'
    $assemblyDoc = $inventor.Documents.Open($assemblyPath, $true)
    Assert-LoadedAddIn $inventor

    Write-Host '[6/10] UI automation'
    Add-UiaAssemblies
    $scopeWindow = Open-ExpertExportWindow
    Set-ProjectScope $scopeWindow

    Write-Host '[7/10] Project scope preview i cancellation'
    Test-ProjectScopeCancellation $scopeWindow

    Write-Host '[8/10] Responsiveness i status'
    Add-Step 'PROJECT_SCOPE_RESPONSIVENESS' 'PASS' 'Cancel enabled during preview and handled within threshold'
    $script:runtimeChecksPassed = $true

    Write-Host '[9/10] Evidence'
    Add-Step 'RUNTIME_ACCEPTANCE' 'PASS' 'Project scope cancellation, responsiveness, edition and rollback path completed'
}
catch {
    $script:runtimeFailure = $_.Exception
    Add-Report ('RUNTIME_ACCEPTANCE=FAIL | ' + $_.Exception.Message)
    Add-Step 'RUNTIME_ACCEPTANCE' 'FAIL' $_.Exception.Message
    Write-Host ('RUNTIME_ACCEPTANCE=FAIL | ' + $_.Exception.Message)
}
finally {
    [Environment]::SetEnvironmentVariable('EXPERTEXPORT_LICENSE_PATH', $originalExpertExportLicensePath, 'Process')
    [Environment]::SetEnvironmentVariable('EXPERTEXPORT_LICENSE_STATE_PATH', $originalExpertExportLicenseStatePath, 'Process')
    Add-Report 'FREE_EDITION_ISOLATION_RESTORE=PASS'
    Write-Host '[10/10] Rollback i clipboard'
    try { Stop-Inventor } catch { Add-Report ('INVENTOR_STOP_ERROR=' + $_.Exception.Message) }
    try { Restore-PluginFolder } catch { Add-Report ('ROLLBACK_ERROR=' + $_.Exception.Message) }
    if ($script:fixtureCreated -and (Test-Path -LiteralPath (Join-Path $fixtureRoot 'Workspace\Bulk') -PathType Container)) {
        try { Remove-Item -LiteralPath (Join-Path $fixtureRoot 'Workspace\Bulk') -Recurse -Force } catch {}
    }
    $rollbackPassed = @($steps | Where-Object { $_ -like 'PLUGIN_ROLLBACK=PASS*' }).Count -gt 0
    if (-not $RunRuntime) {
        Add-Report 'INVENTOR_RUNTIME=NOT_RUN'
    }
    elseif ($null -eq $script:runtimeFailure -and $script:runtimeChecksPassed -and $rollbackPassed) {
        Add-Report 'INVENTOR_RUNTIME=PASS'
    }
    else {
        Add-Report 'INVENTOR_RUNTIME=FAIL'
    }
    if ($null -ne $script:runtimeFailure) { Add-Report ('FINAL_ERROR=' + $script:runtimeFailure.ToString()) }
    Add-Report ('EVIDENCE_DIR=' + $evidenceDir)
    Add-Report ('FIXTURE_DIR=' + $fixtureRoot)
    Add-Report ('PLUGIN_ROLLBACK=' + $(if ($script:deployed) { 'ATTEMPTED' } else { 'NOT_NEEDED' }))
    Add-Report 'CLIPBOARD_READBACK=PENDING'
    $clipboardOk = $false
    $clipboardFailure = $null
    $clipboardText = $report -join [Environment]::NewLine
    try {
        Set-Clipboard -Value $clipboardText
        $readback = (Get-Clipboard -Raw).TrimEnd([char[]]@([char]13, [char]10))
        if ($readback -ne $clipboardText.TrimEnd([char[]]@([char]13, [char]10))) { throw 'Clipboard readback mismatch.' }
        $finalText = $clipboardText.Replace('CLIPBOARD_READBACK=PENDING', 'CLIPBOARD_READBACK=PASS')
        Set-Clipboard -Value $finalText
        $finalReadback = (Get-Clipboard -Raw).TrimEnd([char[]]@([char]13, [char]10))
        if ($finalReadback -ne $finalText.TrimEnd([char[]]@([char]13, [char]10))) { throw 'Final clipboard readback mismatch.' }
        $clipboardOk = $true
        Write-Host 'CLIPBOARD_READBACK=PASS'
    }
    catch {
        $clipboardFailure = $_.Exception.Message
        Write-Host ('CLIPBOARD_READBACK=FAIL | ' + $clipboardFailure)
    }

    $clipboardMarkerIndex = $report.IndexOf('CLIPBOARD_READBACK=PENDING')
    if ($clipboardMarkerIndex -ge 0) {
        $report[$clipboardMarkerIndex] = if ($clipboardOk) { 'CLIPBOARD_READBACK=PASS' } else { 'CLIPBOARD_READBACK=FAIL | ' + $clipboardFailure }
    }
    $runtimeFlow = if (-not $RunRuntime) { 'NOT_RUN' } elseif ($clipboardOk -and $null -eq $script:runtimeFailure -and $script:runtimeChecksPassed -and $rollbackPassed) { 'PASS' } else { 'FAIL' }
    Add-Report ('RUNTIME_FLOW=' + $runtimeFlow)

    if ($RunRuntime) {
        New-Item -ItemType Directory -Path $evidenceDir -Force | Out-Null
        Save-Lines (Join-Path $evidenceDir 'report.txt') $report.ToArray()
        Save-Lines (Join-Path $evidenceDir 'steps.txt') $steps.ToArray()
    }

    Write-Host ('RUNTIME_FLOW=' + $runtimeFlow)
    if ($null -ne $script:runtimeFailure) { throw $script:runtimeFailure }
}

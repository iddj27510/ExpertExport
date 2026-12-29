#requires -Version 5.1
[CmdletBinding()]
param(
    [string]$ReportRoot = 'D:\www\ExpertExport-Installation-Cleanup',
    [switch]$Execute,
    [switch]$RemoveAll,
    [string]$AppId = '',
    [switch]$NoClipboard,
    [switch]$NonInteractive,
    [switch]$SelfTest
)

$ErrorActionPreference = 'Stop'
$scriptStamp = '20261219_065214'
$runStamp = Get-Date -Format 'yyyyMMdd_HHmmss'
$reportDir = Join-Path $ReportRoot $runStamp
$script:errors = [System.Collections.Generic.List[object]]::new()
$script:actions = [System.Collections.Generic.List[object]]::new()
$script:residuals = [System.Collections.Generic.List[object]]::new()
$script:tests = [System.Collections.Generic.List[object]]::new()

function Add-Error([string]$Path, [string]$Message) {
    [void]$script:errors.Add([pscustomobject]@{
        Path = $Path
        Message = $Message
        TimestampUtc = [DateTime]::UtcNow.ToString('o')
    })
}

function Add-Action([string]$Action, [string]$Path, [string]$Detail = '') {
    [void]$script:actions.Add([pscustomobject]@{
        Action = $Action
        Path = $Path
        Detail = $Detail
        TimestampUtc = [DateTime]::UtcNow.ToString('o')
    })
}

function Add-Residual([string]$Type, [string]$Path, [string]$Detail = '') {
    [void]$script:residuals.Add([pscustomobject]@{
        Type = $Type
        Path = $Path
        Detail = $Detail
        TimestampUtc = [DateTime]::UtcNow.ToString('o')
    })
}

function Add-Test([string]$Name, [bool]$Passed, [string]$Detail = '') {
    [void]$script:tests.Add([pscustomobject]@{
        Name = $Name
        Result = if ($Passed) { 'PASS' } else { 'FAIL' }
        Detail = $Detail
    })
}

function Convert-ToVersionKey([string]$Text) {
    if ([string]::IsNullOrWhiteSpace($Text)) { return $null }
    $clean = $Text.Trim()
    $clean = $clean -replace '^[vV](?=\d)', ''
    $match = [regex]::Match($clean, '^(?<major>\d+)(?:\.(?<minor>\d+))?(?:\.(?<patch>\d+))?(?:\.(?<revision>\d+))?')
    if (-not $match.Success) { return $null }
    $major = [int]$match.Groups['major'].Value
    $minor = if ($match.Groups['minor'].Success) { [int]$match.Groups['minor'].Value } else { 0 }
    $patch = if ($match.Groups['patch'].Success) { [int]$match.Groups['patch'].Value } else { 0 }
    $revision = if ($match.Groups['revision'].Success) { [int]$match.Groups['revision'].Value } else { 0 }
    try { return [version]::new($major, $minor, $patch, $revision) }
    catch { return $null }
}

function Get-ScopeRank([string]$Scope) {
    if ($Scope -ieq 'perMachine') { return 0 }
    if ($Scope -ieq 'perUser') { return 1 }
    return 2
}

function Get-HiveRank([string]$Hive) {
    if ($Hive -ieq 'HKLM') { return 0 }
    return 1
}

function Get-ViewRank([string]$View) {
    if ($View -ieq 'Registry64') { return 0 }
    return 1
}

function Select-NewestInstallation($Installations) {
    $valid = @($Installations | Where-Object { $null -ne $_.VersionObject })
    if ($valid.Count -eq 0) { return $null }
    $maxVersion = ($valid | Measure-Object -Property VersionObject -Maximum).Maximum
    $newest = @($valid | Where-Object { $_.VersionObject -eq $maxVersion })
    return $newest |
        Sort-Object @{ Expression = { Get-ScopeRank $_.Scope }; Ascending = $true },
                    @{ Expression = { Get-HiveRank $_.RegistryHive }; Ascending = $true },
                    @{ Expression = { Get-ViewRank $_.RegistryView }; Ascending = $true },
                    @{ Expression = { $_.Path }; Ascending = $true } |
        Select-Object -First 1
}

function Split-CommandLine([string]$CommandLine) {
    $result = [System.Collections.Generic.List[string]]::new()
    if ([string]::IsNullOrWhiteSpace($CommandLine)) { return $result.ToArray() }
    if (-not ('ExpertExportCommandLineNative' -as [type])) {
        Add-Type -TypeDefinition @'
using System;
using System.Runtime.InteropServices;
public static class ExpertExportCommandLineNative {
    [DllImport("shell32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    public static extern IntPtr CommandLineToArgvW(string lpCmdLine, out int pNumArgs);
    [DllImport("kernel32.dll")]
    public static extern IntPtr LocalFree(IntPtr hMem);
}
'@
    }
    $argv = [IntPtr]::Zero
    $argc = 0
    try {
        $argv = [ExpertExportCommandLineNative]::CommandLineToArgvW($CommandLine, [ref]$argc)
        if ($argv -eq [IntPtr]::Zero) { throw 'CommandLineToArgvW failed.' }
        for ($index = 0; $index -lt $argc; $index++) {
            $pointer = [Runtime.InteropServices.Marshal]::ReadIntPtr($argv, $index * [IntPtr]::Size)
            [void]$result.Add([Runtime.InteropServices.Marshal]::PtrToStringUni($pointer))
        }
    }
    finally {
        if ($argv -ne [IntPtr]::Zero) { [void][ExpertExportCommandLineNative]::LocalFree($argv) }
    }
    return $result.ToArray()
}

function Test-SafeExpertExportPath([string]$Path) {
    if ([string]::IsNullOrWhiteSpace($Path)) { return $false }
    try { $full = [IO.Path]::GetFullPath($Path).TrimEnd('\') }
    catch { return $false }
    if ($full -ieq 'C:\' -or $full -ieq 'D:\') { return $false }
    $blocked = @(
        $env:ProgramFiles,
        ${env:ProgramFiles(x86)},
        $env:ProgramData,
        $env:LOCALAPPDATA,
        $env:APPDATA,
        $env:SystemRoot,
        $env:windir
    ) | Where-Object { -not [string]::IsNullOrWhiteSpace($_) } | ForEach-Object { [IO.Path]::GetFullPath($_).TrimEnd('\') }
    if ($blocked -contains $full) { return $false }
    $leaf = Split-Path -Leaf $full
    if ($leaf -match '(?i)^Expert[\s_-]*Export') { return $true }
    if ($full -match '(?i)\\Autodesk\\ApplicationPlugins\\Expert[\s_-]*Export') { return $true }
    return $false
}

function Test-PathsOverlap([string]$PathA, [string]$PathB) {
    if ([string]::IsNullOrWhiteSpace($PathA) -or [string]::IsNullOrWhiteSpace($PathB)) { return $false }
    try {
        $a = [IO.Path]::GetFullPath($PathA).TrimEnd('\')
        $b = [IO.Path]::GetFullPath($PathB).TrimEnd('\')
    }
    catch { return $false }
    return ($a -ieq $b) -or $a.StartsWith($b + '\', [StringComparison]::OrdinalIgnoreCase) -or $b.StartsWith($a + '\', [StringComparison]::OrdinalIgnoreCase)
}

function Get-RegistryValueString($Key, [string]$Name) {
    if ($null -eq $Key) { return '' }
    try {
        $value = $Key.GetValue($Name, $null, [Microsoft.Win32.RegistryValueOptions]::DoNotExpandEnvironmentNames)
        if ($null -eq $value) { return '' }
        if ($value -is [byte[]]) { return [Convert]::ToBase64String($value) }
        return [string]$value
    }
    catch { return '' }
}

function Get-RegistryKeyLastWriteTime($Key) {
    if ($null -eq $Key) { return $null }
    try {
        if (-not ('ExpertExportRegistryNative' -as [type])) {
            Add-Type -TypeDefinition @'
using System;
using System.Runtime.InteropServices;
public static class ExpertExportRegistryNative {
    [DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    public static extern int RegQueryInfoKey(
        IntPtr hKey, IntPtr lpClass, IntPtr lpcClass, IntPtr lpReserved,
        IntPtr lpcSubKeys, IntPtr lpcMaxSubKeyLen, IntPtr lpcMaxClassLen,
        IntPtr lpcValues, IntPtr lpcMaxValueNameLen, IntPtr lpcMaxValueLen,
        IntPtr lpcbSecurityDescriptor, out long lpftLastWriteTime);
}
'@
        }
        $fileTime = [long]0
        $handle = $Key.Handle
        $result = [ExpertExportRegistryNative]::RegQueryInfoKey(
            $handle.DangerousGetHandle(), [IntPtr]::Zero, [IntPtr]::Zero, [IntPtr]::Zero,
            [IntPtr]::Zero, [IntPtr]::Zero, [IntPtr]::Zero, [IntPtr]::Zero,
            [IntPtr]::Zero, [IntPtr]::Zero, [IntPtr]::Zero, [ref]$fileTime)
        if ($result -eq 0 -and $fileTime -ne 0) { return [DateTime]::FromFileTimeUtc($fileTime) }
    }
    catch {}
    return $null
}

function Convert-InstallDate([string]$Value) {
    if ([string]::IsNullOrWhiteSpace($Value)) { return $null }
    $text = $Value.Trim()
    if ($text -match '^\d{8}$') {
        try { return [DateTime]::ParseExact($text, 'yyyyMMdd', [Globalization.CultureInfo]::InvariantCulture) }
        catch { return $null }
    }
    try { return [DateTime]::Parse($text, [Globalization.CultureInfo]::InvariantCulture, [Globalization.DateTimeStyles]::AssumeUniversal) }
    catch { return $null }
}

function Get-RegistryHivesAndViews {
    $hives = @(
        [pscustomobject]@{ Name = 'HKLM'; Key = [Microsoft.Win32.RegistryHive]::LocalMachine },
        [pscustomobject]@{ Name = 'HKCU'; Key = [Microsoft.Win32.RegistryHive]::CurrentUser }
    )
    $views = @(
        [pscustomobject]@{ Name = 'Registry64'; Value = [Microsoft.Win32.RegistryView]::Registry64 },
        [pscustomobject]@{ Name = 'Registry32'; Value = [Microsoft.Win32.RegistryView]::Registry32 }
    )
    foreach ($hive in $hives) {
        foreach ($view in $views) {
            try {
                $base = [Microsoft.Win32.RegistryKey]::OpenBaseKey($hive.Key, $view.Value)
                [pscustomobject]@{ Name = $hive.Name; View = $view.Name; BaseKey = $base }
            }
            catch {
                [pscustomobject]@{ Name = $hive.Name; View = $view.Name; BaseKey = $null }
            }
        }
    }
}

function Get-CustomRegistryInstallations {
    $results = [System.Collections.Generic.List[object]]::new()
    $uninstallRelative = 'Software\Microsoft\Windows\CurrentVersion\Uninstall'
    foreach ($hiveView in (Get-RegistryHivesAndViews)) {
        if ($null -eq $hiveView.BaseKey) { continue }
        $customRoot = $null
        try {
            $customRoot = $hiveView.BaseKey.OpenSubKey('Software\ExpertExport', $false)
            if ($null -ne $customRoot) {
                foreach ($subName in $customRoot.GetSubKeyNames()) {
                    if ($subName -ieq 'MSI') { continue }
                    $key = $customRoot.OpenSubKey($subName, $false)
                    if ($null -eq $key) { continue }
                    try {
                        $version = Get-RegistryValueString $key 'InstalledVersion'
                        $location = Get-RegistryValueString $key 'InstallRoot'
                        $scope = Get-RegistryValueString $key 'InstallScope'
                        if ($subName -notmatch '^[0-9A-Fa-f]{8}-[0-9A-Fa-f]{4}-[0-9A-Fa-f]{4}-[0-9A-Fa-f]{4}-[0-9A-Fa-f]{12}$' -and
                            [string]::IsNullOrWhiteSpace($version) -and [string]::IsNullOrWhiteSpace($location)) { continue }
                        $uninstall = ''
                        $displayName = 'Expert Export'
                        $uninstallKeyPath = "$uninstallRelative\$($subName)_is1"
                        $uninstallKey = $hiveView.BaseKey.OpenSubKey($uninstallKeyPath, $false)
                        if ($null -ne $uninstallKey) {
                            try {
                                $displayName = Get-RegistryValueString $uninstallKey 'DisplayName'
                                if ([string]::IsNullOrWhiteSpace($displayName)) { $displayName = 'Expert Export' }
                                $uninstall = Get-RegistryValueString $uninstallKey 'UninstallString'
                                if ([string]::IsNullOrWhiteSpace($version)) { $version = Get-RegistryValueString $uninstallKey 'DisplayVersion' }
                                if ([string]::IsNullOrWhiteSpace($location)) { $location = Get-RegistryValueString $uninstallKey 'InstallLocation' }
                            }
                            finally { $uninstallKey.Dispose() }
                        }
                        [void]$results.Add([pscustomobject]@{
                            DisplayName = $displayName
                            DisplayVersion = $version
                            VersionObject = Convert-ToVersionKey $version
                            InstallLocation = $location
                            UninstallString = $uninstall
                            QuietUninstallString = ''
                            InstallDate = $null
                            KeyLastWriteTimeUtc = Get-RegistryKeyLastWriteTime $key
                            Publisher = Get-RegistryValueString $key 'Publisher'
                            EstimatedSizeKB = $null
                            RegistryHive = $hiveView.Name
                            RegistryView = $hiveView.View
                            RegistryKey = "Software\ExpertExport\$subName"
                            UninstallRegistryKey = $uninstallKeyPath
                            AppId = $subName
                            Scope = $scope
                            Source = 'CustomRegistry'
                            Path = "Registry::$($hiveView.Name)\Software\ExpertExport\$subName"
                        })
                    }
                    finally { $key.Dispose() }
                }
            }
        }
        catch {
            Add-Error "Registry::$($hiveView.Name)\Software\ExpertExport [$($hiveView.View)]" $_.Exception.Message
        }
        finally {
            if ($null -ne $customRoot) { $customRoot.Dispose() }
        }
    }
    return $results.ToArray()
}

function Get-UninstallRegistryInstallations {
    $results = [System.Collections.Generic.List[object]]::new()
    $relative = 'Software\Microsoft\Windows\CurrentVersion\Uninstall'
    foreach ($hiveView in (Get-RegistryHivesAndViews)) {
        if ($null -eq $hiveView.BaseKey) { continue }
        try {
            $root = $hiveView.BaseKey.OpenSubKey($relative, $false)
            if ($null -eq $root) { continue }
            foreach ($subName in $root.GetSubKeyNames()) {
                $key = $root.OpenSubKey($subName, $false)
                if ($null -eq $key) { continue }
                try {
                    $displayName = Get-RegistryValueString $key 'DisplayName'
                    $publisher = Get-RegistryValueString $key 'Publisher'
                    $uninstall = Get-RegistryValueString $key 'UninstallString'
                    $location = Get-RegistryValueString $key 'InstallLocation'
                    $version = Get-RegistryValueString $key 'DisplayVersion'
                    $appId = ''
                    if ($subName -match '^\{?(?<id>[0-9A-Fa-f]{8}-[0-9A-Fa-f]{4}-[0-9A-Fa-f]{4}-[0-9A-Fa-f]{4}-[0-9A-Fa-f]{12})\}?_is1$') {
                        $appId = $Matches['id']
                    }
                    $isExpertExport = ($displayName -match '(?i)Expert[\s_-]*Export') -or
                                      ($publisher -match '(?i)Jugoslav\s+Ilic') -or
                                      ($uninstall -match '(?i)Expert[\s_-]*Export') -or
                                      ($location -match '(?i)Expert[\s_-]*Export')
                    if (-not $isExpertExport) { continue }
                    if (-not [string]::IsNullOrWhiteSpace($AppId) -and $appId -and $appId -ine $AppId) { continue }
                    $customVersion = ''
                    $customLocation = ''
                    $customScope = ''
                    if ($appId) {
                        $custom = $hiveView.BaseKey.OpenSubKey("Software\ExpertExport\$appId", $false)
                        if ($null -ne $custom) {
                            try {
                                $customVersion = Get-RegistryValueString $custom 'InstalledVersion'
                                $customLocation = Get-RegistryValueString $custom 'InstallRoot'
                                $customScope = Get-RegistryValueString $custom 'InstallScope'
                            }
                            finally { $custom.Dispose() }
                        }
                    }
                    if ([string]::IsNullOrWhiteSpace($version)) { $version = $customVersion }
                    if ([string]::IsNullOrWhiteSpace($location)) { $location = $customLocation }
                    $sizeText = Get-RegistryValueString $key 'EstimatedSize'
                    $size = $null
                    if ($sizeText -match '^\d+$') { $size = [int]$sizeText }
                    [void]$results.Add([pscustomobject]@{
                        DisplayName = $displayName
                        DisplayVersion = $version
                        VersionObject = Convert-ToVersionKey $version
                        InstallLocation = $location
                        UninstallString = $uninstall
                        QuietUninstallString = Get-RegistryValueString $key 'QuietUninstallString'
                        InstallDate = Convert-InstallDate (Get-RegistryValueString $key 'InstallDate')
                        KeyLastWriteTimeUtc = Get-RegistryKeyLastWriteTime $key
                        Publisher = $publisher
                        EstimatedSizeKB = $size
                        RegistryHive = $hiveView.Name
                        RegistryView = $hiveView.View
                        RegistryKey = "$relative\$subName"
                        UninstallRegistryKey = "$relative\$subName"
                        AppId = $appId
                        Scope = $customScope
                        Source = 'UninstallRegistry'
                        Path = "Registry::$($hiveView.Name)\$relative\$subName"
                    })
                }
                finally { $key.Dispose() }
            }
        }
        catch {
            Add-Error "Registry::$($hiveView.Name)\$relative [$($hiveView.View)]" $_.Exception.Message
        }
        finally { if ($null -ne $root) { $root.Dispose() } }
    }
    return $results.ToArray()
}

function Get-ExpertExportInstallations {
    $all = @(Get-UninstallRegistryInstallations) + @(Get-CustomRegistryInstallations)
    $dedupe = @{}
    foreach ($item in $all) {
        if (-not [string]::IsNullOrWhiteSpace($item.AppId)) {
            $key = '{0}|APPID|{1}' -f $item.RegistryHive, $item.AppId
        }
        else {
            $key = '{0}|{1}|{2}|{3}|{4}' -f $item.RegistryHive, $item.RegistryKey, $item.UninstallString, $item.InstallLocation, $item.AppId
        }
        if (-not $dedupe.ContainsKey($key)) {
            $dedupe[$key] = $item
        }
        else {
            $existing = $dedupe[$key]
            $preferNew = $false
            if ([string]::IsNullOrWhiteSpace($existing.UninstallString) -and -not [string]::IsNullOrWhiteSpace($item.UninstallString)) { $preferNew = $true }
            elseif ($existing.UninstallString -eq $item.UninstallString -and (Get-ViewRank $item.RegistryView) -lt (Get-ViewRank $existing.RegistryView)) { $preferNew = $true }
            if ($preferNew) { $dedupe[$key] = $item }
        }
    }
    return @($dedupe.Values | Sort-Object @{ Expression = { $_.DisplayVersion }; Descending = $true }, RegistryHive, RegistryView, Path)
}

function Test-Administrator {
    $identity = [Security.Principal.WindowsIdentity]::GetCurrent()
    $principal = [Security.Principal.WindowsPrincipal]::new($identity)
    return $principal.IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)
}

function Send-PathToRecycleBin([string]$Path) {
    Add-Type -AssemblyName Microsoft.VisualBasic
    $item = Get-Item -LiteralPath $Path -Force
    if ($item.PSIsContainer) {
        [Microsoft.VisualBasic.FileIO.FileSystem]::DeleteDirectory(
            $Path,
            [Microsoft.VisualBasic.FileIO.UIOption]::OnlyErrorDialogs,
            [Microsoft.VisualBasic.FileIO.RecycleOption]::SendToRecycleBin)
    }
    else {
        [Microsoft.VisualBasic.FileIO.FileSystem]::DeleteFile(
            $Path,
            [Microsoft.VisualBasic.FileIO.UIOption]::OnlyErrorDialogs,
            [Microsoft.VisualBasic.FileIO.RecycleOption]::SendToRecycleBin)
    }
}

function Remove-RegistryLeftover([string]$Hive, [string]$RelativeKey, $Keep = $null) {
    if ([string]::IsNullOrWhiteSpace($Hive) -or [string]::IsNullOrWhiteSpace($RelativeKey)) { return }
    if ($null -ne $Keep) {
        if ($Keep.RegistryHive -eq $Hive) {
            if ($Keep.UninstallRegistryKey -eq $RelativeKey) { return }
            if ($Keep.AppId -and $RelativeKey -ieq "Software\ExpertExport\$($Keep.AppId)") { return }
        }
    }
    $safe = ($RelativeKey -match '(?i)^Software\\Microsoft\\Windows\\CurrentVersion\\Uninstall\\') -or
            ($RelativeKey -match '(?i)^Software\\ExpertExport\\')
    if (-not $safe) { throw "Refusing to delete non-Expert Export registry key: $Hive\$RelativeKey" }
    $base = if ($Hive -ieq 'HKLM') { [Microsoft.Win32.RegistryHive]::LocalMachine } else { [Microsoft.Win32.RegistryHive]::CurrentUser }
    foreach ($viewName in @('Registry64', 'Registry32')) {
        $view = if ($viewName -eq 'Registry64') { [Microsoft.Win32.RegistryView]::Registry64 } else { [Microsoft.Win32.RegistryView]::Registry32 }
        try {
            $root = [Microsoft.Win32.RegistryKey]::OpenBaseKey($base, $view)
            $deleted = $root.DeleteSubKeyTree($RelativeKey, $false)
            $root.Dispose()
            if ($deleted) { Add-Action 'REGISTRY_DELETE' "$Hive\$viewName\$RelativeKey" 'manual leftover cleanup' }
        }
        catch [System.Security.SecurityException] {
            Add-Error "$Hive\$viewName\$RelativeKey" $_.Exception.Message
        }
        catch [System.UnauthorizedAccessException] {
            Add-Error "$Hive\$viewName\$RelativeKey" $_.Exception.Message
        }
        catch {
            if ($_.Exception.Message -notmatch '(?i)not exist|cannot find') {
                Add-Error "$Hive\$viewName\$RelativeKey" $_.Exception.Message
            }
        }
    }
}

function Remove-FileLeftover([string]$Path, $Keep = $null) {
    if ($null -ne $Keep -and -not [string]::IsNullOrWhiteSpace($Keep.InstallLocation) -and (Test-PathsOverlap $Path $Keep.InstallLocation)) {
        Add-Action 'FILE_SKIP_PROTECT_NEWEST' $Path 'path overlaps the retained newest installation'
        return
    }
    if (-not (Test-SafeExpertExportPath $Path)) {
        Add-Residual 'UNSAFE_PATH_SKIPPED' $Path 'path is not clearly Expert Export-specific'
        return
    }
    if (-not (Test-Path -LiteralPath $Path)) { return }
    try {
        Send-PathToRecycleBin $Path
        Add-Action 'FILE_DELETE' $Path 'manual leftover cleanup to Recycle Bin'
    }
    catch {
        Add-Error $Path $_.Exception.Message
        Add-Residual 'FILE_REMAINS' $Path $_.Exception.Message
    }
}

function Get-KnownPluginRoots {
    $roots = [System.Collections.Generic.List[string]]::new()
    $candidates = @(
        (Join-Path $env:ProgramData 'Autodesk\ApplicationPlugins'),
        (Join-Path $env:APPDATA 'Autodesk\ApplicationPlugins'),
        (Join-Path $env:LOCALAPPDATA 'Autodesk\ApplicationPlugins')
    )
    foreach ($candidate in $candidates) {
        if (-not [string]::IsNullOrWhiteSpace($candidate) -and (Test-Path -LiteralPath $candidate -PathType Container)) {
            [void]$roots.Add($candidate)
        }
    }
    return $roots.ToArray()
}

function Remove-ExpertExportLeftovers([pscustomobject]$Installation, $Keep = $null) {
    if (-not [string]::IsNullOrWhiteSpace($Installation.UninstallRegistryKey)) {
        Remove-RegistryLeftover $Installation.RegistryHive $Installation.UninstallRegistryKey $Keep
    }
    if (-not [string]::IsNullOrWhiteSpace($Installation.AppId)) {
        Remove-RegistryLeftover $Installation.RegistryHive "Software\ExpertExport\$($Installation.AppId)" $Keep
    }

    $location = $Installation.InstallLocation
    if (-not [string]::IsNullOrWhiteSpace($location) -and (Test-Path -LiteralPath $location)) {
        $full = [IO.Path]::GetFullPath($location).TrimEnd('\')
        $leaf = Split-Path -Leaf $full
        if ($leaf -match '(?i)^Expert[\s_-]*Export') {
            Remove-FileLeftover $full $Keep
        }
        elseif ($full -match '(?i)\\Autodesk\\ApplicationPlugins$') {
            foreach ($child in (Get-ChildItem -LiteralPath $full -Directory -Force -ErrorAction SilentlyContinue | Where-Object { $_.Name -match '(?i)^Expert[\s_-]*Export' })) {
                Remove-FileLeftover $child.FullName $Keep
            }
        }
        else {
            Add-Residual 'LOCATION_REVIEW' $full 'location is not a clearly removable Expert Export folder'
        }
    }

    if ([string]::IsNullOrWhiteSpace($AppId) -and ($null -eq $Keep -or -not [string]::IsNullOrWhiteSpace($Keep.InstallLocation))) {
        foreach ($root in (Get-KnownPluginRoots)) {
            foreach ($child in (Get-ChildItem -LiteralPath $root -Directory -Force -ErrorAction SilentlyContinue | Where-Object { $_.Name -match '(?i)^Expert[\s_-]*Export' })) {
                Remove-FileLeftover $child.FullName $Keep
            }
            $installerDir = Join-Path $root 'ExpertExport-installer'
            if (Test-Path -LiteralPath $installerDir) { Remove-FileLeftover $installerDir $Keep }
        }
    }
}

function Invoke-InstallationUninstall([pscustomobject]$Installation) {
    $command = $Installation.QuietUninstallString
    if ([string]::IsNullOrWhiteSpace($command)) { $command = $Installation.UninstallString }
    if ([string]::IsNullOrWhiteSpace($command)) {
        return [pscustomobject]@{ Ran = $false; ExitCode = $null; Detail = 'No uninstall string; manual cleanup required' }
    }
    $parts = @(Split-CommandLine $command)
    if ($parts.Count -eq 0) { return [pscustomobject]@{ Ran = $false; ExitCode = $null; Detail = 'Uninstall string could not be parsed' } }
    $exe = $parts[0]
    $arguments = @($parts | Select-Object -Skip 1)
    $exeLeaf = [IO.Path]::GetFileName($exe)
    if ($exeLeaf -ieq 'msiexec.exe') {
        $arguments = @($arguments | ForEach-Object { if ($_ -match '^/[iI]') { '/x' + $_.Substring(2) } else { $_ } })
        $arguments += @('/qn', '/norestart')
    }
    else {
        $arguments += @('/VERYSILENT', '/SUPPRESSMSGBOXES', '/NORESTART')
    }
    if ($exe -notmatch '^[A-Za-z]:\\' -and $exe -notmatch '^\\\\') {
        $commandInfo = Get-Command $exe -ErrorAction SilentlyContinue | Select-Object -First 1
        if ($null -ne $commandInfo -and $commandInfo.Source) { $exe = $commandInfo.Source }
    }
    if ($exe -match '^[A-Za-z]:\\' -and -not (Test-Path -LiteralPath $exe -PathType Leaf)) {
        return [pscustomobject]@{ Ran = $false; ExitCode = $null; Detail = 'Uninstaller is missing; manual cleanup required' }
    }
    $process = Start-Process -FilePath $exe -ArgumentList $arguments -PassThru
    if (-not $process.WaitForExit(600000)) {
        try { $process.Kill() } catch {}
        throw "Uninstaller timed out after 10 minutes: $exe"
    }
    return [pscustomobject]@{ Ran = $true; ExitCode = $process.ExitCode; Detail = "$exe $($arguments -join ' ')" }
}

function Test-RegistryInstallationGone([pscustomobject]$Installation) {
    foreach ($hiveView in (Get-RegistryHivesAndViews)) {
        if ($hiveView.Name -ne $Installation.RegistryHive -or $hiveView.View -ne $Installation.RegistryView) { continue }
        if ($null -eq $hiveView.BaseKey) { continue }
        try {
            if (-not [string]::IsNullOrWhiteSpace($Installation.UninstallRegistryKey)) {
                if ($null -ne $hiveView.BaseKey.OpenSubKey($Installation.UninstallRegistryKey, $false)) { return $false }
            }
            if (-not [string]::IsNullOrWhiteSpace($Installation.AppId)) {
                if ($null -ne $hiveView.BaseKey.OpenSubKey("Software\ExpertExport\$($Installation.AppId)", $false)) { return $false }
            }
        }
        finally { $hiveView.BaseKey.Dispose() }
    }
    return $true
}

function Test-InstallationFilesGone([pscustomobject]$Installation) {
    $location = $Installation.InstallLocation
    if ([string]::IsNullOrWhiteSpace($location)) { return $true }
    if (-not (Test-Path -LiteralPath $location)) { return $true }
    $full = [IO.Path]::GetFullPath($location).TrimEnd('\')
    $leaf = Split-Path -Leaf $full
    if ($leaf -match '(?i)^Expert[\s_-]*Export') { return $false }
    if ($full -match '(?i)\\Autodesk\\ApplicationPlugins$') {
        return @(Get-ChildItem -LiteralPath $full -Directory -Force -ErrorAction SilentlyContinue | Where-Object { $_.Name -match '(?i)^Expert[\s_-]*Export' }).Count -eq 0
    }
    return $false
}

function Invoke-SelfTest {
    Add-Test 'VERSION_NUMERIC_ORDER' ((Convert-ToVersionKey '0.10.0') -gt (Convert-ToVersionKey '0.9.9')) '0.10.0 > 0.9.9'
    Add-Test 'VERSION_FOUR_PART' ((Convert-ToVersionKey '1.2.3.4') -eq ([version]::new(1, 2, 3, 4))) '1.2.3.4'
    Add-Test 'VERSION_INVALID' ($null -eq (Convert-ToVersionKey 'not-a-version')) 'invalid -> null'
    $items = @(
        [pscustomobject]@{ DisplayVersion = '0.8.8'; VersionObject = Convert-ToVersionKey '0.8.8'; Scope = 'perUser'; RegistryHive = 'HKCU'; RegistryView = 'Registry64'; Path = 'z' },
        [pscustomobject]@{ DisplayVersion = '0.10.0'; VersionObject = Convert-ToVersionKey '0.10.0'; Scope = 'perMachine'; RegistryHive = 'HKLM'; RegistryView = 'Registry64'; Path = 'a' },
        [pscustomobject]@{ DisplayVersion = '0.9.9'; VersionObject = Convert-ToVersionKey '0.9.9'; Scope = 'perMachine'; RegistryHive = 'HKLM'; RegistryView = 'Registry64'; Path = 'b' }
    )
    $newest = Select-NewestInstallation $items
    Add-Test 'NEWEST_BY_VERSION_NOT_PATH' ($newest.DisplayVersion -eq '0.10.0') $newest.DisplayVersion
    $parsed = @(Split-CommandLine '"C:\Program Files\Expert Export\unins000.exe" /VERYSILENT /NORESTART')
    Add-Test 'COMMANDLINE_QUOTES' ($parsed.Count -eq 3 -and $parsed[0] -eq 'C:\Program Files\Expert Export\unins000.exe') ($parsed -join ' | ')
    Add-Test 'SAFE_PATH_ACCEPT' (Test-SafeExpertExportPath 'C:\ProgramData\Autodesk\ApplicationPlugins\ExpertExport-2027') 'plugin folder accepted'
    Add-Test 'SAFE_PATH_REJECT_ROOT' (-not (Test-SafeExpertExportPath 'C:\ProgramData\Autodesk\ApplicationPlugins')) 'shared root rejected'
    Add-Test 'SAFE_PATH_REJECT_PROGRAM_FILES' (-not (Test-SafeExpertExportPath $env:ProgramFiles)) 'Program Files rejected'
    Add-Test 'PATH_OVERLAP' (Test-PathsOverlap 'C:\A\ExpertExport' 'C:\A\ExpertExport') 'same path overlaps'
    $views = @(Get-RegistryHivesAndViews)
    Add-Test 'REGISTRY_VIEWS' ($views.Count -eq 4 -and @($views | Where-Object { $null -ne $_.BaseKey }).Count -eq 4) "$($views.Count) hive/view combinations; open=$(@($views | Where-Object { $null -ne $_.BaseKey }).Count)"
}

try {
    if ($SelfTest) {
        Invoke-SelfTest
        $lines = @('EXPERT EXPORT INSTALLATION CLEANUP - SELF TEST') + @($script:tests | Format-Table -AutoSize | Out-String -Width 4096)
        $failed = @($script:tests | Where-Object { $_.Result -eq 'FAIL' }).Count
        $lines += "RESULT=$(if ($failed -eq 0) { 'PASS' } else { 'FAIL' })"
        $lines += "FAILED=$failed"
        $text = $lines -join [Environment]::NewLine
        Write-Output $text
        if (-not $NoClipboard -and (Get-Command Set-Clipboard -ErrorAction SilentlyContinue)) { Set-Clipboard -Value $text }
        if ($failed -ne 0) { exit 1 }
        exit 0
    }

    [void][IO.Directory]::CreateDirectory($reportDir)
    if ($Execute -and -not (Test-Administrator)) {
        throw 'Administrator privileges are required for -Execute. Run PowerShell as Administrator.'
    }

    $installations = @(Get-ExpertExportInstallations)
    if (-not [string]::IsNullOrWhiteSpace($AppId)) {
        $installations = @($installations | Where-Object { $_.AppId -ieq $AppId })
    }
    $unknownVersions = @($installations | Where-Object { $null -eq $_.VersionObject })
    if ($Execute -and $unknownVersions.Count -gt 0) {
        throw ('Cannot safely remove installations with unreadable versions: ' + (($unknownVersions | ForEach-Object { $_.Path }) -join '; '))
    }

    $keep = if ($RemoveAll) { $null } else { Select-NewestInstallation $installations }
    $toRemove = @($installations | Where-Object { $null -eq $keep -or $_.Path -ne $keep.Path })

    foreach ($installation in $toRemove) {
        if ($Execute) {
            if ($keep -and (Test-PathsOverlap $installation.InstallLocation $keep.InstallLocation)) {
                Add-Action 'REGISTRY_ONLY_SHARED_LOCATION' $installation.Path 'uninstaller skipped to protect the retained newest installation'
                Remove-RegistryLeftover $installation.RegistryHive $installation.UninstallRegistryKey $keep
                if ($installation.AppId) { Remove-RegistryLeftover $installation.RegistryHive "Software\ExpertExport\$($installation.AppId)" $keep }
            }
            else {
                try {
                    $result = Invoke-InstallationUninstall $installation
                    Add-Action 'UNINSTALL' $installation.Path $result.Detail
                    if ($result.Ran -and $result.ExitCode -notin @(0, 3010, 1641)) {
                        Add-Error $installation.Path "Uninstaller exited with code $($result.ExitCode)"
                    }
                }
                catch {
                    Add-Error $installation.Path $_.Exception.Message
                    Add-Action 'UNINSTALL_FAILED' $installation.Path $_.Exception.Message
                }
                Remove-ExpertExportLeftovers $installation $keep
            }
        }
    }

    if ($Execute) {
        $remaining = @(Get-ExpertExportInstallations)
        if (-not [string]::IsNullOrWhiteSpace($AppId)) {
            $remaining = @($remaining | Where-Object { $_.AppId -ieq $AppId })
        }
        foreach ($installation in $remaining) {
            if ($null -eq $keep -or $installation.Path -ne $keep.Path) {
                Add-Residual 'INSTALLATION_REMAINS' $installation.Path $installation.DisplayVersion
            }
        }
    }

    $mode = if ($Execute) { 'EXECUTE' } else { 'DRY_RUN' }
    $runCommand = "pwsh -NoProfile -ExecutionPolicy Bypass -File `"$PSCommandPath`" -Execute"
    $lines = [System.Collections.Generic.List[string]]::new()
    [void]$lines.Add('EXPERT EXPORT - INSTALLED VERSION CLEANUP')
    [void]$lines.Add("MODE=$mode")
    [void]$lines.Add("TIMESTAMP_UTC=$([DateTime]::UtcNow.ToString('o'))")
    [void]$lines.Add("REPORT_DIR=$reportDir")
    [void]$lines.Add("FILTER_APP_ID=$AppId")
    [void]$lines.Add("REMOVE_ALL=$RemoveAll")
    [void]$lines.Add("INSTALLATIONS_FOUND=$($installations.Count)")
    [void]$lines.Add("KEPT=$(if ($keep) { $keep.DisplayVersion + ' | ' + $keep.Path } else { 'NONE' })")
    [void]$lines.Add("UNINSTALL_CANDIDATES=$($toRemove.Count)")
    [void]$lines.Add("ACTIONS=$($script:actions.Count)")
    [void]$lines.Add("RESIDUALS=$($script:residuals.Count)")
    [void]$lines.Add("ERRORS=$($script:errors.Count)")
    [void]$lines.Add('')
    [void]$lines.Add('INSTALLATIONS')
    $installations | Format-Table DisplayName, DisplayVersion, Scope, RegistryHive, RegistryView, InstallDate, KeyLastWriteTimeUtc, InstallLocation, AppId, Source -AutoSize | Out-String -Width 4096 | ForEach-Object { [void]$lines.Add($_) }
    [void]$lines.Add('')
    [void]$lines.Add('ACTIONS')
    $script:actions.ToArray() | Format-Table Action, Path, Detail, TimestampUtc -AutoSize | Out-String -Width 4096 | ForEach-Object { [void]$lines.Add($_) }
    [void]$lines.Add('')
    [void]$lines.Add('RESIDUALS')
    $script:residuals.ToArray() | Format-Table Type, Path, Detail -AutoSize | Out-String -Width 4096 | ForEach-Object { [void]$lines.Add($_) }
    [void]$lines.Add('')
    [void]$lines.Add('ERRORS')
    $script:errors.ToArray() | Format-Table Path, Message, TimestampUtc -AutoSize | Out-String -Width 4096 | ForEach-Object { [void]$lines.Add($_) }

    $reportPath = Join-Path $reportDir 'Report.txt'
    [IO.File]::WriteAllLines($reportPath, $lines, [Text.UTF8Encoding]::new($false))
    $installations | Export-Csv -LiteralPath (Join-Path $reportDir 'Installations.csv') -NoTypeInformation -Encoding UTF8
    $script:actions.ToArray() | Export-Csv -LiteralPath (Join-Path $reportDir 'Actions.csv') -NoTypeInformation -Encoding UTF8
    $script:residuals.ToArray() | Export-Csv -LiteralPath (Join-Path $reportDir 'Residuals.csv') -NoTypeInformation -Encoding UTF8
    $script:errors.ToArray() | Export-Csv -LiteralPath (Join-Path $reportDir 'Errors.csv') -NoTypeInformation -Encoding UTF8
    [IO.File]::WriteAllText((Join-Path $reportDir 'RunCommand.txt'), $runCommand, [Text.UTF8Encoding]::new($false))

    $clipboard = [System.Collections.Generic.List[string]]::new()
    [void]$clipboard.Add($runCommand)
    [void]$clipboard.Add('# ===== REPORT =====')
    foreach ($line in $lines) { [void]$clipboard.Add('# ' + $line) }
    [void]$clipboard.Add('# ===== INSTALLATIONS CSV =====')
    foreach ($line in (Get-Content -LiteralPath (Join-Path $reportDir 'Installations.csv') -Raw)) { [void]$clipboard.Add('# ' + $line) }
    [void]$clipboard.Add('# ===== ACTIONS CSV =====')
    foreach ($line in (Get-Content -LiteralPath (Join-Path $reportDir 'Actions.csv') -Raw)) { [void]$clipboard.Add('# ' + $line) }
    [void]$clipboard.Add('# ===== RESIDUALS CSV =====')
    foreach ($line in (Get-Content -LiteralPath (Join-Path $reportDir 'Residuals.csv') -Raw)) { [void]$clipboard.Add('# ' + $line) }
    [void]$clipboard.Add('# ===== ERRORS CSV =====')
    foreach ($line in (Get-Content -LiteralPath (Join-Path $reportDir 'Errors.csv') -Raw)) { [void]$clipboard.Add('# ' + $line) }
    [void]$clipboard.Add('# ===== SELF TEST COMMAND =====')
    [void]$clipboard.Add("# pwsh -NoProfile -ExecutionPolicy Bypass -File `"$PSCommandPath`" -SelfTest")
    [void]$clipboard.Add('# ===== SCRIPT CODE =====')
    foreach ($line in ((Get-Content -LiteralPath $PSCommandPath -Raw) -split '\r?\n')) { [void]$clipboard.Add('# ' + $line) }
    if (-not $NoClipboard -and (Get-Command Set-Clipboard -ErrorAction SilentlyContinue)) {
        Set-Clipboard -Value (($clipboard -join [Environment]::NewLine))
    }

    Write-Host "MODE=$mode"
    Write-Host "REPORT=$reportPath"
    Write-Host "INSTALLATIONS_FOUND=$($installations.Count)"
    Write-Host "KEPT=$(if ($keep) { $keep.DisplayVersion } else { 'NONE' })"
    Write-Host "UNINSTALL_CANDIDATES=$($toRemove.Count)"
    Write-Host "ACTIONS=$($script:actions.Count)"
    Write-Host "RESIDUALS=$($script:residuals.Count)"
    Write-Host "ERRORS=$($script:errors.Count)"
    if (-not $NoClipboard) { Write-Host 'CLIPBOARD=PASS | command + report + CSV tables + self-test command + script code' }
    if ($script:errors.Count -eq 0 -and $script:residuals.Count -eq 0) {
        Write-Host 'RESULT=PASS'
    }
    else {
        Write-Host 'RESULT=FAIL'
        exit 1
    }
}
catch {
    $message = $_.Exception.Message
    Add-Error 'SCRIPT' $message
    try {
        $failure = "EXPERT EXPORT INSTALLED VERSION CLEANUP FAILURE`r`nERROR=$message`r`n===== SCRIPT CODE =====`r`n" + (Get-Content -LiteralPath $PSCommandPath -Raw)
        if (-not $NoClipboard -and (Get-Command Set-Clipboard -ErrorAction SilentlyContinue)) { Set-Clipboard -Value $failure }
    }
    catch {}
    Write-Host "ERROR=$message"
    Write-Host 'RESULT=FAIL'
    exit 1
}

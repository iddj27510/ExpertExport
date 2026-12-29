Set-StrictMode -Version Latest

Add-Type -AssemblyName UIAutomationClient
Add-Type -AssemblyName UIAutomationTypes

if (-not ('ExpertExportUiAutomationWin32' -as [type])) {
    Add-Type -TypeDefinition @"
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

public static class ExpertExportUiAutomationWin32
{
    private delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);

    [DllImport("user32.dll")]
    private static extern bool EnumWindows(EnumWindowsProc lpEnumFunc, IntPtr lParam);

    [DllImport("user32.dll")]
    private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint processId);

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    private static extern int GetWindowText(IntPtr hWnd, StringBuilder text, int count);

    public static IntPtr[] GetWindowHandles(int targetPid)
    {
        var handles = new List<IntPtr>();
        EnumWindows(delegate(IntPtr hWnd, IntPtr lParam)
        {
            uint pid;
            GetWindowThreadProcessId(hWnd, out pid);
            if ((int)pid == targetPid) handles.Add(hWnd);
            return true;
        }, IntPtr.Zero);
        return handles.ToArray();
    }

    public static string GetTitle(IntPtr hWnd)
    {
        var title = new StringBuilder(1024);
        GetWindowText(hWnd, title, title.Capacity);
        return title.ToString();
    }
}
"@
}

function Get-ProcessWindows {
    param(
        [Parameter(Mandatory = $true)][int]$ProcessId,
        [string]$NameContains
    )

    $result = [System.Collections.Generic.List[object]]::new()
    $seen = [System.Collections.Generic.HashSet[long]]::new()

    try {
        $condition = [System.Windows.Automation.Condition]::TrueCondition
        $windows = [System.Windows.Automation.AutomationElement]::RootElement.FindAll(
            [System.Windows.Automation.TreeScope]::Children,
            $condition
        )
        foreach ($window in $windows) {
            try {
                $current = $window.Current
                if ($current.ProcessId -ne $ProcessId) { continue }
                if ($NameContains -and $current.Name -notlike "*$NameContains*") { continue }
                if ($seen.Add([long]$current.NativeWindowHandle)) { $result.Add($window) }
            }
            catch { }
        }
    }
    catch { }

    # Inventor 2027 can own WPF windows without exposing them as UIA root children.
    # Enumerate Win32 top-level windows and wrap their handles with UIAutomation.
    foreach ($handle in [ExpertExportUiAutomationWin32]::GetWindowHandles($ProcessId)) {
        try {
            if (-not $seen.Add($handle.ToInt64())) { continue }
            $window = [System.Windows.Automation.AutomationElement]::FromHandle($handle)
            if ($null -eq $window) { continue }
            $current = $window.Current
            if ($current.ProcessId -ne $ProcessId) { continue }
            if ($NameContains -and $current.Name -notlike "*$NameContains*") { continue }
            $result.Add($window)
        }
        catch { }
    }

    return $result.ToArray()
}

function Wait-ProcessWindow {
    param(
        [Parameter(Mandatory = $true)][int]$ProcessId,
        [string]$NameContains,
        [int]$TimeoutSeconds = 60
    )

    $deadline = (Get-Date).AddSeconds($TimeoutSeconds)
    $lastError = $null
    do {
        try {
            $window = @(Get-ProcessWindows -ProcessId $ProcessId -NameContains $NameContains | Select-Object -First 1)
            if ($window.Count -gt 0) { return $window[0] }
        }
        catch { $lastError = $_ }
        Start-Sleep -Milliseconds 500
    } while ((Get-Date) -lt $deadline)
    $detail = if ($lastError) { " Last error: $($lastError.Exception.Message)" } else { '' }
    throw "Window not found for process $ProcessId with name containing '$NameContains'.$detail"
}

function Find-UiaElement {
    param(
        [Parameter(Mandatory = $true)]$Root,
        [string]$NameContains,
        [string]$AutomationId,
        [string]$ControlType,
        [int]$TimeoutSeconds = 0
    )

    $deadline = (Get-Date).AddSeconds($TimeoutSeconds)
    $lastError = $null
    do {
        try {
            $condition = [System.Windows.Automation.Condition]::TrueCondition
            $elements = $Root.FindAll([System.Windows.Automation.TreeScope]::Descendants, $condition)
            foreach ($element in $elements) {
                try {
                    $current = $element.Current
                    if ($NameContains -and $current.Name -notlike "*$NameContains*") { continue }
                    if ($AutomationId -and $current.AutomationId -ne $AutomationId) { continue }
                    if ($ControlType -and $current.ControlType.ProgrammaticName -ne "ControlType.$ControlType") { continue }
                    return $element
                }
                catch { $lastError = $_ }
            }
        }
        catch { $lastError = $_ }
        if ($TimeoutSeconds -gt 0) { Start-Sleep -Milliseconds 250 }
    } while ((Get-Date) -lt $deadline)
    if ($lastError) { throw "UI Automation element search failed for Name='$NameContains' AutomationId='$AutomationId' ControlType='$ControlType': $($lastError.Exception.Message)" }
    return $null
}

function Find-AllUiaElements {
    param(
        [Parameter(Mandatory = $true)]$Root,
        [string]$NameContains,
        [string]$AutomationId,
        [string]$ControlType
    )

    $lastError = $null
    for ($attempt = 0; $attempt -lt 3; $attempt++) {
        try {
            $condition = [System.Windows.Automation.Condition]::TrueCondition
            $elements = $Root.FindAll([System.Windows.Automation.TreeScope]::Descendants, $condition)
            $result = @()
            foreach ($element in $elements) {
                try {
                    $current = $element.Current
                    if ($NameContains -and $current.Name -notlike "*$NameContains*") { continue }
                    if ($AutomationId -and $current.AutomationId -ne $AutomationId) { continue }
                    if ($ControlType -and $current.ControlType.ProgrammaticName -ne "ControlType.$ControlType") { continue }
                    $result += $element
                }
                catch { $lastError = $_ }
            }
            return $result
        }
        catch { $lastError = $_; Start-Sleep -Milliseconds 250 }
    }
    throw "UI Automation enumeration failed: $($lastError.Exception.Message)"
}

function Invoke-UiaElement {
    param([Parameter(Mandatory = $true)]$Element)

    if ($null -eq $Element) { throw 'Cannot invoke a null UI Automation element.' }
    $invoke = $null
    if ($Element.TryGetCurrentPattern([System.Windows.Automation.InvokePattern]::Pattern, [ref]$invoke)) {
        $invoke.Invoke()
        return
    }
    $toggle = $null
    if ($Element.TryGetCurrentPattern([System.Windows.Automation.TogglePattern]::Pattern, [ref]$toggle)) {
        $toggle.Toggle()
        return
    }
    $selection = $null
    if ($Element.TryGetCurrentPattern([System.Windows.Automation.SelectionItemPattern]::Pattern, [ref]$selection)) {
        $selection.Select()
        return
    }
    throw "Element '$($Element.Current.Name)' does not support Invoke, Toggle or Select."
}

function Set-UiaValue {
    param(
        [Parameter(Mandatory = $true)]$Element,
        [Parameter(Mandatory = $true)][AllowEmptyString()][string]$Value
    )

    if ($null -eq $Element) { throw 'Cannot set a null UI Automation element.' }
    $pattern = $null
    if (-not $Element.TryGetCurrentPattern([System.Windows.Automation.ValuePattern]::Pattern, [ref]$pattern)) {
        throw "Element '$($Element.Current.Name)' does not support ValuePattern."
    }
    $pattern.SetValue($Value)
}

function Get-UiaText {
    param([Parameter(Mandatory = $true)]$Element)

    if ($null -eq $Element) { return $null }
    if ($Element.Current.Name) { return $Element.Current.Name }
    $pattern = $null
    if ($Element.TryGetCurrentPattern([System.Windows.Automation.TextPattern]::Pattern, [ref]$pattern)) {
        return $pattern.DocumentRange.GetText(-1)
    }
    return $null
}

function Close-UiaWindow {
    param([Parameter(Mandatory = $true)]$Window)

    $pattern = $null
    if ($Window.TryGetCurrentPattern([System.Windows.Automation.WindowPattern]::Pattern, [ref]$pattern)) {
        $pattern.Close()
        return
    }
    Invoke-UiaElement -Element $Window
}

function Wait-UiaElement {
    param(
        [Parameter(Mandatory = $true)]$Root,
        [string]$NameContains,
        [string]$AutomationId,
        [string]$ControlType,
        [int]$TimeoutSeconds = 30
    )

    $element = Find-UiaElement -Root $Root -NameContains $NameContains -AutomationId $AutomationId -ControlType $ControlType -TimeoutSeconds $TimeoutSeconds
    if ($null -eq $element) {
        throw "UI element not found: Name='$NameContains' AutomationId='$AutomationId' ControlType='$ControlType'."
    }
    return $element
}

function Wait-UiaText {
    param(
        [Parameter(Mandatory = $true)]$Root,
        [Parameter(Mandatory = $true)][string]$Text,
        [int]$TimeoutSeconds = 30
    )

    $deadline = (Get-Date).AddSeconds($TimeoutSeconds)
    do {
        $elements = Find-AllUiaElements -Root $Root
        foreach ($element in $elements) {
            $value = Get-UiaText -Element $element
            if ($value -eq $Text -or $value -like "*$Text*") { return $element }
        }
        Start-Sleep -Milliseconds 250
    } while ((Get-Date) -lt $deadline)
    throw "UI text not found: '$Text'."
}

function Get-UiaSnapshot {
    param([Parameter(Mandatory = $true)]$Root)

    $rows = @()
    foreach ($element in (Find-AllUiaElements -Root $Root)) {
        $current = $element.Current
        $rows += [pscustomobject]@{
            name = $current.Name
            automation_id = $current.AutomationId
            control_type = $current.ControlType.ProgrammaticName
            is_enabled = $current.IsEnabled
            is_offscreen = $current.IsOffscreen
        }
    }
    return $rows
}

Export-ModuleMember -Function @(
    'Get-ProcessWindows',
    'Wait-ProcessWindow',
    'Find-UiaElement',
    'Find-AllUiaElements',
    'Invoke-UiaElement',
    'Set-UiaValue',
    'Get-UiaText',
    'Close-UiaWindow',
    'Wait-UiaElement',
    'Wait-UiaText',
    'Get-UiaSnapshot'
)

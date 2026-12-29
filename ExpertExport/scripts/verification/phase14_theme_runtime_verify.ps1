#requires -Version 7.0
[CmdletBinding()]
param(
    [string]$Repo = 'D:\Projects\Autodesk\Add-in\ExpertExport',
    [string]$OutputRoot = 'D:\www',
    [string]$InventorExe = 'C:\Program Files\Autodesk\Inventor 2027\Bin\Inventor.exe',
    [string]$PluginRoot = 'C:\ProgramData\Autodesk\ApplicationPlugins\ExpertExport-2027',
    [string]$PositiveFixture = 'D:\projects\Autodesk\- samples\Autodesk\inventor-sheet-metal-punchtool-new-ide-files\Metric\DimpleSimple_Metric.ipt',
    [string]$ExpectedMainAddInHash = '',
    [int]$TimeoutSeconds = 300
)

$ErrorActionPreference = 'Stop'
$report = [System.Collections.Generic.List[string]]::new()
$failed = $false
$evidenceDir = $null
$settingsPath = Join-Path $env:APPDATA 'ExpertExport\settings.json'
$settingsBackup = $null
$originalTheme = $null
$script:lastCaptureSize = @(0, 0)

function Add-Line([string]$Text) { $report.Add($Text) }
function Check([string]$Name, [bool]$Passed, [string]$Detail = '') {
    $status = if ($Passed) { 'PASS' } else { 'FAIL' }
    $script:failed = $script:failed -or (-not $Passed)
    $line = "$Name=$status"
    if ($Detail) { $line += " | $Detail" }
    Add-Line $line
    Write-Host $line
}
function Wait-Window([int]$ProcessId, [string]$TitlePart, [int]$Timeout = 45) {
    $watch = [Diagnostics.Stopwatch]::StartNew()
    do {
        $root = [System.Windows.Automation.AutomationElement]::RootElement
        $windows = @($root.FindAll([System.Windows.Automation.TreeScope]::Children, [System.Windows.Automation.Condition]::TrueCondition))
        $windowCondition = [System.Windows.Automation.PropertyCondition]::new(
            [System.Windows.Automation.AutomationElement]::ControlTypeProperty,
            [System.Windows.Automation.ControlType]::Window)
        $dialogWindows = $root.FindAll([System.Windows.Automation.TreeScope]::Descendants, $windowCondition)
        $windows += @($dialogWindows)
        foreach ($window in $windows) {
            $current = $window.Current
            if (($ProcessId -le 0 -or $current.ProcessId -eq $ProcessId) -and $current.Name -like "*$TitlePart*" -and $current.NativeWindowHandle -ne 0) {
                return $window
            }
        }
        Start-Sleep -Milliseconds 500
    } while ($watch.Elapsed.TotalSeconds -lt $Timeout)
    return $null
}
function Find-ByAutomationId([System.Windows.Automation.AutomationElement]$Root, [string]$Id) {
    return [ExpertExport.ThemeRuntimeNative]::FindByAutomationId($Root, $Id)
}
function Find-InvokableByName([System.Windows.Automation.AutomationElement]$Root, [string]$Name) {
    return [ExpertExport.ThemeRuntimeNative]::FindInvokableByName($Root, $Name)
}
function Invoke-Element([System.Windows.Automation.AutomationElement]$Element) {
    if ($null -eq $Element) { throw 'Cannot invoke a null UI Automation element.' }
    [ExpertExport.ThemeRuntimeNative]::Invoke($Element)
}
function Invoke-AutomationId([System.Windows.Automation.AutomationElement]$Root, [string]$Id) {
    $element = Find-ByAutomationId $Root $Id
    if ($null -eq $element) { throw "UI Automation element not found: $Id" }
    Invoke-Element $element
}
function Close-Element([System.Windows.Automation.AutomationElement]$Element) {
    if ($null -eq $Element) { return }
    [ExpertExport.ThemeRuntimeNative]::CloseWindow($Element)
    Start-Sleep -Milliseconds 500
}
function Open-MainWindow([System.Windows.Automation.AutomationElement]$InventorRoot, [int]$ProcessId) {
    $existing = Wait-Window $ProcessId 'Expert Export' 2
    if ($existing) { return $existing }
    $desktop = [System.Windows.Automation.AutomationElement]::RootElement
    $tab = Find-InvokableByName $desktop 'Expert Export'
    if ($tab) { Invoke-Element $tab; Start-Sleep -Milliseconds 500 }
    $button = [ExpertExport.ThemeRuntimeNative]::FindButtonByName($desktop, 'Expert Export')
    if ($null -ne $button) {
        Invoke-Element $button
    }
    else {
        Add-Line 'EXPERT_EXPORT_RIBBON_BUTTON_UIA=NOT_FOUND'
    }
    $window = Wait-Window $ProcessId 'Expert Export' 10
    if ($null -eq $window) {
        Add-Line 'MAIN_WINDOW_OPEN_FALLBACK=INVENTOR_API'
        $inventor = [ExpertExport.ThemeRuntimeNative]::GetActiveInventor()
        $control = $inventor.CommandManager.ControlDefinitions['ExpertExport_RunBtn']
        if ($null -eq $control) { throw 'ExpertExport_RunBtn control definition was not found.' }
        $control.Execute()
        $window = Wait-Window $ProcessId 'Expert Export' 30
    }
    if ($null -eq $window) {
        $visible = $desktop.FindAll([System.Windows.Automation.TreeScope]::Children, [System.Windows.Automation.Condition]::TrueCondition) |
            ForEach-Object { "$($_.Current.ProcessId):$($_.Current.Name)" }
        Add-Line ("UIA_WINDOWS_AFTER_MAIN_OPEN=" + (($visible | Select-Object -First 40) -join ' | '))
        throw 'Expert Export main window did not open.'
    }
    return $window
}

function Open-DocumentViaUia([System.Windows.Automation.AutomationElement]$InventorRoot, [string]$Path) {
    Add-Line 'OPEN_DOCUMENT_METHOD=INVENTOR_API'
    try {
        $inventor = [ExpertExport.ThemeRuntimeNative]::GetActiveInventor()
        $document = $inventor.Documents.Open($Path, $true)
        if ($null -eq $document) { throw 'Inventor.Documents.Open returned no document.' }
        Start-Sleep -Seconds 8
        Add-Line "DOCUMENT_OPEN_API=PASS | $Path"
    }
    catch {
        throw "Inventor API document open failed: $($_.Exception.Message)"
    }
}

function Get-ThemeState([string]$ExpectedTheme, [int]$Timeout = 30) {
    $path = Join-Path $env:LOCALAPPDATA 'ExpertExport\theme-state.log'
    $watch = [Diagnostics.Stopwatch]::StartNew()
    do {
        if (Test-Path -LiteralPath $path -PathType Leaf) {
            $text = Get-Content -LiteralPath $path -Raw
            $matches = [regex]::Matches($text, '(?s)THEME_BEGIN(.*?)THEME_END')
            if ($matches.Count -gt 0) {
                $block = $matches[$matches.Count - 1].Groups[1].Value
                $map = @{}
                foreach ($line in ($block -split '\r?\n')) {
                    $parts = $line -split '=', 2
                    if ($parts.Count -eq 2) { $map[$parts[0]] = $parts[1] }
                }
                $actual = [string]$map['ThemeName']
                if ([string]::IsNullOrWhiteSpace($actual)) { $actual = [string]$map['ColorSchemeName'] }
                if ($actual -like "*$ExpectedTheme*" -or $ExpectedTheme -like "*$actual*") { return $map }
            }
        }
        Start-Sleep -Seconds 1
    } while ($watch.Elapsed.TotalSeconds -lt $Timeout)
    $tail = if (Test-Path -LiteralPath $path -PathType Leaf) { (Get-Content -LiteralPath $path -Tail 60) -join [Environment]::NewLine } else { 'theme-state.log not found' }
    throw "Theme state log did not report the expected theme: $ExpectedTheme`n$tail"
}
function Convert-HexColor([string]$Hex) {
    if ($Hex -notmatch '^#([0-9A-Fa-f]{2})([0-9A-Fa-f]{2})([0-9A-Fa-f]{2})([0-9A-Fa-f]{2})$') {
        throw "Invalid ARGB color in theme state: $Hex"
    }
    return [pscustomobject]@{
        A = [Convert]::ToByte($Matches[1], 16)
        R = [Convert]::ToByte($Matches[2], 16)
        G = [Convert]::ToByte($Matches[3], 16)
        B = [Convert]::ToByte($Matches[4], 16)
    }
}
function Capture-Window([System.Windows.Automation.AutomationElement]$Window, [string]$ThemeSlug, [string]$Name) {
    $safeName = ($Name -replace '[^A-Za-z0-9_.-]+', '_')
    $path = Join-Path $evidenceDir ($ThemeSlug + '-' + $safeName + '.png')
    $handle = [IntPtr]$Window.Current.NativeWindowHandle
    $size = [string][ExpertExport.ThemeRuntimeNative]::CaptureWindow($handle, $path)
    $dimensions = $size -split ','
    $script:lastCaptureWidth = [int]($dimensions[0])
    $script:lastCaptureHeight = [int]($dimensions[1])
    $script:lastCaptureSize = @($script:lastCaptureWidth, $script:lastCaptureHeight)
    Check "SCREENSHOT_$($ThemeSlug.Replace('-', '_'))_$safeName" ($script:lastCaptureWidth -gt 0 -and $script:lastCaptureHeight -gt 0) "$path | $($script:lastCaptureWidth)x$($script:lastCaptureHeight)"
    return $path
}
function Wait-WindowHandle([int]$ProcessId, [string]$TitlePart, [int]$Timeout = 30) {
    $watch = [Diagnostics.Stopwatch]::StartNew()
    do {
        $handle = [ExpertExport.ThemeRuntimeNative]::FindWindowByProcessAndTitle([uint32]$ProcessId, $TitlePart)
        if ($handle -ne [IntPtr]::Zero) { return $handle }
        Start-Sleep -Milliseconds 500
    } while ($watch.Elapsed.TotalSeconds -lt $Timeout)
    return [IntPtr]::Zero
}

function Capture-WindowHandle([IntPtr]$Handle, [string]$ThemeSlug, [string]$Name) {
    $safeName = ($Name -replace '[^A-Za-z0-9_.-]+', '_')
    $path = Join-Path $evidenceDir ($ThemeSlug + '-' + $safeName + '.png')
    $size = [string][ExpertExport.ThemeRuntimeNative]::CaptureWindow($Handle, $path)
    $dimensions = $size -split ','
    $script:lastCaptureWidth = [int]($dimensions[0])
    $script:lastCaptureHeight = [int]($dimensions[1])
    $script:lastCaptureSize = @($script:lastCaptureWidth, $script:lastCaptureHeight)
    Check "SCREENSHOT_$($ThemeSlug.Replace('-', '_'))_$safeName" ($script:lastCaptureWidth -gt 0 -and $script:lastCaptureHeight -gt 0) "$path | $($script:lastCaptureWidth)x$($script:lastCaptureHeight)"
    return $path
}

function Close-WindowHandle([IntPtr]$Handle) {
    [ExpertExport.ThemeRuntimeNative]::CloseWindowByHandle($Handle)
}

function Test-ScreenshotPalette([string]$Path, [hashtable]$State, [string]$Label, [bool]$CheckAccent) {
    $backgroundHex = [string]($State['WindowBackground'])
    $backgroundPixels = [ExpertExport.ThemeRuntimeNative]::CountHexColor($Path, $backgroundHex, 18)
    Check "$Label.BACKGROUND_PIXEL" ($backgroundPixels -ge 5) "expected=$backgroundHex pixels=$backgroundPixels"

    if ($CheckAccent) {
        $accentHex = [string]($State['Accent'])
        $accentPixels = [ExpertExport.ThemeRuntimeNative]::CountHexColor($Path, $accentHex, 14)
        Check "$Label.ACCENT_PIXELS" ($accentPixels -ge 5) "expected=$accentHex pixels=$accentPixels"

        $foregroundHex = [string]($State['Foreground'])
        $foregroundPixels = [ExpertExport.ThemeRuntimeNative]::CountHexColor($Path, $foregroundHex, 28)
        Check "$Label.FOREGROUND_PIXELS" ($foregroundPixels -ge 5) "expected=$foregroundHex pixels=$foregroundPixels"
    }
}
function Open-AndCapture([System.Windows.Automation.AutomationElement]$Owner, [string]$AutomationId, [string]$Title, [string]$ThemeSlug, [string]$Name, [int]$ProcessId) {
    Invoke-AutomationId $Owner $AutomationId
    $window = Wait-Window $ProcessId $Title 30
    if ($null -eq $window) {
        Add-Line "UIA_WINDOW_NOT_FOUND=$Title | trying native HWND lookup"
        $handle = Wait-WindowHandle $ProcessId $Title 10
        if ($handle -ne [IntPtr]::Zero) {
            Add-Line "NATIVE_WINDOW_FOUND=$Title | hwnd=$($handle.ToInt64())"
            $path = Capture-WindowHandle $handle $ThemeSlug $Name
            Close-WindowHandle $handle
            return $path
        }
        throw "Window did not open: $Title"
    }
    $path = Capture-Window $window $ThemeSlug $Name
    Close-Element $window
    return $path
}
function Invoke-LocalAutomationCommand([string]$Command) {
    $pipe = [System.IO.Pipes.NamedPipeClientStream]::new(
        '.',
        'ExpertExport.LocalUiAutomation.v1',
        [System.IO.Pipes.PipeDirection]::InOut,
        [System.IO.Pipes.PipeOptions]::Asynchronous)
    try {
        $pipe.Connect(10000)
        $writer = [System.IO.StreamWriter]::new($pipe)
        $writer.AutoFlush = $true
        $writer.WriteLine($Command)
        $reader = [System.IO.StreamReader]::new($pipe)
        $response = $reader.ReadLine()
        Add-Line "LOCAL_AUTOMATION_COMMAND=$Command | response=$response"
        if ($response -ne 'OK') { throw "Local UI automation command failed: $Command response=$response" }
    }
    finally {
        $pipe.Dispose()
    }
}

function Open-AutomationAndCapture([System.Windows.Automation.AutomationElement]$Main, [string]$Command, [string]$Title, [string]$ThemeSlug, [string]$Name, [int]$ProcessId) {
    Invoke-LocalAutomationCommand $Command
    $window = Wait-Window $ProcessId $Title 30
    if ($null -eq $window) {
        Add-Line "UIA_WINDOW_NOT_FOUND=$Title | trying native HWND lookup"
        $handle = Wait-WindowHandle $ProcessId $Title 10
        if ($handle -ne [IntPtr]::Zero) {
            Add-Line "NATIVE_WINDOW_FOUND=$Title | hwnd=$($handle.ToInt64())"
            $path = Capture-WindowHandle $handle $ThemeSlug $Name
            Close-WindowHandle $handle
            return $path
        }

        $automationLog = Join-Path $env:TEMP 'ExpertExport-local-automation.log'
        if (Test-Path -LiteralPath $automationLog -PathType Leaf) {
            Add-Line "LOCAL_AUTOMATION_LOG=$automationLog"
            Get-Content -LiteralPath $automationLog -Tail 40 | ForEach-Object { Add-Line "LOCAL_AUTOMATION_LOG_LINE=$_" }
        }
        $processWindows = [ExpertExport.ThemeRuntimeNative]::GetProcessWindowTitles([uint32]$ProcessId)
        if ($processWindows) { $processWindows.TrimEnd('|') -split '\|' | ForEach-Object { Add-Line "PROCESS_WINDOW=$_" } }
        throw "Window did not open from local automation command: $Title"
    }
    $path = Capture-Window $window $ThemeSlug $Name
    Close-Element $window
    return $path
}

function Open-MenuAndCapture([System.Windows.Automation.AutomationElement]$Main, [string]$MenuId, [string]$ItemId, [string]$Title, [string]$ThemeSlug, [string]$Name, [int]$ProcessId) {
    Invoke-AutomationId $Main $MenuId
    Start-Sleep -Milliseconds 750
    $desktop = [System.Windows.Automation.AutomationElement]::RootElement
    $menuItem = Find-ByAutomationId $desktop $ItemId
    if ($null -eq $menuItem) { throw "Menu item not found: $ItemId" }
    $menuRect = $menuItem.Current.BoundingRectangle
    Add-Line "MENU_ITEM_STATE=$ItemId | enabled=$($menuItem.Current.IsEnabled) offscreen=$($menuItem.Current.IsOffscreen) name=$($menuItem.Current.Name) rect=$([int]$menuRect.Left),$([int]$menuRect.Top),$([int]$menuRect.Width),$([int]$menuRect.Height)"
    Add-Line "MENU_ITEM_INVOKE_FALLBACK=DIRECT_MOUSE | id=$ItemId"
    [ExpertExport.ThemeRuntimeNative]::ClickElement($menuItem) | Out-Null
    $window = Wait-Window $ProcessId $Title 30
    if ($null -eq $window) { throw "Window did not open from menu: $Title" }
    $path = Capture-Window $window $ThemeSlug $Name
    Close-Element $window
    return $path
}

try {
    $desktopRoot = Join-Path $env:ProgramFiles 'dotnet\shared\Microsoft.WindowsDesktop.App'
    $desktopDir = if (Test-Path -LiteralPath $desktopRoot -PathType Container) {
        Get-ChildItem -LiteralPath $desktopRoot -Directory | Sort-Object Name -Descending | Select-Object -First 1
    } else { $null }
    if ($desktopDir) {
        $uiaClient = Join-Path $desktopDir.FullName 'UIAutomationClient.dll'
        $uiaTypes = Join-Path $desktopDir.FullName 'UIAutomationTypes.dll'
        $windowsBase = Join-Path $desktopDir.FullName 'WindowsBase.dll'
        $presentationCore = Join-Path $desktopDir.FullName 'PresentationCore.dll'
        Add-Type -Path $uiaClient
        Add-Type -Path $uiaTypes
        Add-Type -Path $windowsBase
        Add-Type -Path $presentationCore
    }
    else {
        Add-Type -AssemblyName UIAutomationClient
        Add-Type -AssemblyName UIAutomationTypes
        Add-Type -AssemblyName WindowsBase
        Add-Type -AssemblyName PresentationCore
        $uiaClient = 'UIAutomationClient'
        $uiaTypes = 'UIAutomationTypes'
        $windowsBase = 'WindowsBase'
        $presentationCore = 'PresentationCore'
    }
    $nativeSource = @'
using System;
using System.IO;
using System.Text;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Reflection;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace ExpertExport
{
    public static class ThemeRuntimeNative
    {
        [StructLayout(LayoutKind.Sequential)]
        public struct RECT { public int Left; public int Top; public int Right; public int Bottom; }

        [DllImport("user32.dll")]
        private static extern bool GetWindowRect(IntPtr hWnd, out RECT lpRect);
        [DllImport("user32.dll")]
        private static extern bool GetClientRect(IntPtr hWnd, out RECT lpRect);
        [DllImport("user32.dll")]
        private static extern bool ClientToScreen(IntPtr hWnd, ref POINT lpPoint);
        [DllImport("user32.dll")]
        private static extern IntPtr GetDC(IntPtr hWnd);
        [DllImport("user32.dll")]
        private static extern int ReleaseDC(IntPtr hWnd, IntPtr hDC);
        [DllImport("gdi32.dll")]
        private static extern IntPtr CreateCompatibleDC(IntPtr hdc);
        [DllImport("gdi32.dll")]
        private static extern IntPtr CreateCompatibleBitmap(IntPtr hdc, int nWidth, int nHeight);
        [DllImport("gdi32.dll")]
        private static extern IntPtr SelectObject(IntPtr hdc, IntPtr hgdiobj);
        [DllImport("gdi32.dll")]
        private static extern bool DeleteObject(IntPtr hObject);
        [DllImport("gdi32.dll")]
        private static extern bool DeleteDC(IntPtr hdc);
        [DllImport("gdi32.dll")]
        private static extern bool BitBlt(IntPtr hdcDest, int nXDest, int nYDest, int nWidth, int nHeight, IntPtr hdcSrc, int nXSrc, int nYSrc, int dwRop);
        [DllImport("user32.dll")]
        private static extern bool PrintWindow(IntPtr hwnd, IntPtr hdcBlt, uint nFlags);
        [DllImport("user32.dll")]
        public static extern bool SetProcessDPIAware();
        [DllImport("user32.dll")]
        private static extern bool SetForegroundWindow(IntPtr hWnd);
        [DllImport("user32.dll")]
        private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);
        [DllImport("user32.dll")]
        private static extern IntPtr GetForegroundWindow();
        [DllImport("user32.dll")]
        private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint processId);
        [DllImport("user32.dll")]
        private static extern bool SwitchToThisWindow(IntPtr hWnd, bool fAltTab);
        [DllImport("user32.dll")]
private static extern bool SetCursorPos(int X, int Y);

        [DllImport("user32.dll")]
        private static extern void mouse_event(uint dwFlags, uint dx, uint dy, uint dwData, UIntPtr dwExtraInfo);

        private static extern void keybd_event(byte bVk, byte bScan, uint dwFlags, UIntPtr dwExtraInfo);
        [DllImport("kernel32.dll")]
        private static extern uint GetCurrentThreadId();

        [DllImport("user32.dll")]
        private static extern bool AttachThreadInput(uint idAttach, uint idAttachTo, bool fAttach);

        [DllImport("user32.dll")]
        private static extern IntPtr SetFocus(IntPtr hWnd);

        [DllImport("user32.dll")]
        private static extern bool BringWindowToTop(IntPtr hWnd);

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern int GetWindowText(IntPtr hWnd, [Out] char[] lpString, int nMaxCount);

        [DllImport("user32.dll")]
        private static extern bool IsWindowVisible(IntPtr hWnd);

        [DllImport("user32.dll")]
        private static extern bool EnumWindows(EnumWindowsProc lpEnumFunc, IntPtr lParam);

        private delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);

        [DllImport("user32.dll")]
        private static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int X, int Y, int cx, int cy, uint uFlags);

        [DllImport("user32.dll")]
        private static extern bool SystemParametersInfo(uint uiAction, uint uiParam, ref RECT pvParam, uint fWinIni);

        [DllImport("oleacc.dll")]
        private static extern int AccessibleObjectFromPoint(POINT ptScreen, [MarshalAs(UnmanagedType.IUnknown)] out object ppacc, [MarshalAs(UnmanagedType.Struct)] out object pvarChild);

        [DllImport("user32.dll")]
        private static extern IntPtr WindowFromPoint(POINT Point);

        [DllImport("user32.dll")]
        private static extern bool ScreenToClient(IntPtr hWnd, ref POINT lpPoint);

        [DllImport("user32.dll")]
        private static extern bool PostMessage(IntPtr hWnd, uint Msg, IntPtr wParam, IntPtr lParam);

        [DllImport("kernel32.dll")]
        private static extern void Sleep(uint dwMilliseconds);
        [DllImport("oleaut32.dll", PreserveSig = false)]
        private static extern void GetActiveObject(ref Guid classId, IntPtr reserved, [MarshalAs(UnmanagedType.Interface)] out object activeObject);

        [StructLayout(LayoutKind.Sequential)]
        private struct POINT { public int X; public int Y; }

        public static object GetActiveInventor()
        {
            var type = Type.GetTypeFromProgID("Inventor.Application") ?? throw new InvalidOperationException("Inventor.Application is not registered.");
            var classId = type.GUID;
            GetActiveObject(ref classId, IntPtr.Zero, out var inventor);
            return inventor;
        }

        public static AutomationElement FindByAutomationId(AutomationElement root, string automationId)
        {
            if (root == null || string.IsNullOrWhiteSpace(automationId)) return null;
            var condition = new PropertyCondition(AutomationElement.AutomationIdProperty, automationId);
            return root.FindFirst(TreeScope.Descendants, condition);
        }

        public static AutomationElement FindInvokableByName(AutomationElement root, string name)
        {
            if (root == null || string.IsNullOrWhiteSpace(name)) return null;
            var condition = new PropertyCondition(AutomationElement.NameProperty, name);
            var elements = root.FindAll(TreeScope.Descendants, condition);
            foreach (AutomationElement element in elements)
            {
                if (Supports(element, InvokePattern.Pattern) || Supports(element, SelectionItemPattern.Pattern) ||
                    Supports(element, ExpandCollapsePattern.Pattern)) return element;
            }
            return elements.Count > 0 ? elements[0] : null;
        }

        public static AutomationElement FindButtonByName(AutomationElement root, string name)
        {
            if (root == null || string.IsNullOrWhiteSpace(name)) return null;
            var condition = new AndCondition(
                new PropertyCondition(AutomationElement.NameProperty, name),
                new PropertyCondition(AutomationElement.ControlTypeProperty, ControlType.Button));
            return root.FindFirst(TreeScope.Descendants, condition);
        }

        private static bool Supports(AutomationElement element, AutomationPattern pattern)
        {
            try { return element.TryGetCurrentPattern(pattern, out var _); }
            catch { return false; }
        }

        public static void Invoke(AutomationElement element)
        {
            object pattern;
            if (element.TryGetCurrentPattern(InvokePattern.Pattern, out pattern))
            {
                ((InvokePattern)pattern).Invoke();
                return;
            }
            if (element.TryGetCurrentPattern(SelectionItemPattern.Pattern, out pattern))
            {
                ((SelectionItemPattern)pattern).Select();
                return;
            }
            if (element.TryGetCurrentPattern(TogglePattern.Pattern, out pattern))
            {
                ((TogglePattern)pattern).Toggle();
                return;
            }
            if (element.TryGetCurrentPattern(ExpandCollapsePattern.Pattern, out pattern))
            {
                var expandCollapse = (ExpandCollapsePattern)pattern;
                if (expandCollapse.Current.ExpandCollapseState == ExpandCollapseState.Collapsed) expandCollapse.Expand();
                else expandCollapse.Collapse();
                return;
            }
            throw new InvalidOperationException("UI Automation element does not expose a supported action pattern: " + element.Current.Name);
        }

        public static void SetValue(AutomationElement element, string value)
        {
            if (!element.TryGetCurrentPattern(ValuePattern.Pattern, out var pattern))
                throw new InvalidOperationException("UI Automation element does not expose ValuePattern: " + element.Current.AutomationId);
            ((ValuePattern)pattern).SetValue(value);
        }

        public static void ActivateWindow(AutomationElement element)
        {
            BringToForeground((IntPtr)element.Current.NativeWindowHandle);
        }

        public static void CloseWindow(AutomationElement element)
        {
            if (element.TryGetCurrentPattern(WindowPattern.Pattern, out var pattern))
                ((WindowPattern)pattern).Close();
        }

        private static BitmapSource ConvertToBgra(BitmapSource source)
        {
            return new FormatConvertedBitmap(source, PixelFormats.Bgra32, null, 0);
        }

        private static BitmapSource LoadBitmap(string path)
        {
            using var stream = File.OpenRead(path);
            var decoder = PngBitmapDecoder.Create(stream, BitmapCreateOptions.PreservePixelFormat, BitmapCacheOption.OnLoad);
            return ConvertToBgra(decoder.Frames[0]);
        }

        private static void SaveBitmap(BitmapSource source, string path)
        {
            using var stream = File.Create(path);
            var encoder = new PngBitmapEncoder();
            encoder.Frames.Add(BitmapFrame.Create(ConvertToBgra(source)));
            encoder.Save(stream);
        }

        private static void BringToForeground(IntPtr hwnd)
        {
            ShowWindow(hwnd, 9);
            const byte VK_MENU = 0x12;
            const uint KEYEVENTF_KEYUP = 0x0002;
            keybd_event(VK_MENU, 0, 0, UIntPtr.Zero);
            keybd_event(VK_MENU, 0, KEYEVENTF_KEYUP, UIntPtr.Zero);
            SetForegroundWindow(hwnd);
            SwitchToThisWindow(hwnd, true);
            Sleep(750);
            GetWindowThreadProcessId(hwnd, out var expectedProcessId);
            IntPtr foreground = GetForegroundWindow();
            GetWindowThreadProcessId(foreground, out var foregroundProcessId);
            if (foregroundProcessId != expectedProcessId)
                throw new InvalidOperationException("The target window could not be brought to the foreground; refusing to send keyboard input to another application.");
        }

        private static void SendControlKey(IntPtr hwnd, byte key)
        {
            BringToForeground(hwnd);
            const byte VK_CONTROL = 0x11;
            const uint KEYEVENTF_KEYUP = 0x0002;
            keybd_event(VK_CONTROL, 0, 0, UIntPtr.Zero);
            keybd_event(key, 0, 0, UIntPtr.Zero);
            keybd_event(key, 0, KEYEVENTF_KEYUP, UIntPtr.Zero);
            keybd_event(VK_CONTROL, 0, KEYEVENTF_KEYUP, UIntPtr.Zero);
            Sleep(500);
        }

        public static void SendOpenShortcut(IntPtr hwnd)
        {
            SendControlKey(hwnd, 0x4F);
        }

        public static void SendPasteShortcut(IntPtr hwnd)
        {
            SendControlKey(hwnd, 0x56);
        }

        public static void ActivateMenuItem(AutomationElement owner, AutomationElement item)
        {
            BringToForeground((IntPtr)owner.Current.NativeWindowHandle);
            item.SetFocus();
            const byte VK_RETURN = 0x0D;
            const uint KEYEVENTF_KEYUP = 0x0002;
            keybd_event(VK_RETURN, 0, 0, UIntPtr.Zero);
            keybd_event(VK_RETURN, 0, KEYEVENTF_KEYUP, UIntPtr.Zero);
            Sleep(750);
        }

        public static void MoveWindowTo(IntPtr hwnd, int x, int y)
        {
            const uint SWP_NOSIZE = 0x0001;
            const uint SWP_NOZORDER = 0x0004;
            const uint SWP_NOACTIVATE = 0x0010;
            if (!SetWindowPos(hwnd, IntPtr.Zero, x, y, 0, 0, SWP_NOSIZE | SWP_NOZORDER | SWP_NOACTIVATE))
                throw new InvalidOperationException("SetWindowPos failed.");
        }

        public static RECT GetPrimaryWorkArea()
        {
            var rect = new RECT();
            const uint SPI_GETWORKAREA = 0x0030;
            if (!SystemParametersInfo(SPI_GETWORKAREA, 0, ref rect, 0))
                throw new InvalidOperationException("SystemParametersInfo(SPI_GETWORKAREA) failed.");
            return rect;
        }

        public static void ActivateNativeWindow(IntPtr hwnd)
        {
            uint currentThread = GetCurrentThreadId();
            uint foregroundThread = GetWindowThreadProcessId(GetForegroundWindow(), out uint ignoredForegroundProcess);
            uint targetThread = GetWindowThreadProcessId(hwnd, out uint ignoredTargetProcess);

            bool attachedForeground = foregroundThread != currentThread && AttachThreadInput(currentThread, foregroundThread, true);
            bool attachedTarget = targetThread != currentThread && AttachThreadInput(currentThread, targetThread, true);
            try
            {
                ShowWindow(hwnd, 5);
                BringWindowToTop(hwnd);
                SetForegroundWindow(hwnd);
                SetFocus(hwnd);
                Sleep(400);
            }
            finally
            {
                if (attachedTarget) AttachThreadInput(currentThread, targetThread, false);
                if (attachedForeground) AttachThreadInput(currentThread, foregroundThread, false);
            }
        }

        public static bool TryLegacyClickElement(AutomationElement element)
        {
            try
            {
                var rect = element.Current.BoundingRectangle;
                var point = new POINT
                {
                    X = (int)(rect.Left + rect.Width / 2),
                    Y = (int)(rect.Top + rect.Height / 2)
                };

                int hr = AccessibleObjectFromPoint(point, out object accessible, out object child);
                if (hr < 0 || accessible == null) return false;

                accessible.GetType().InvokeMember(
                    "accDoDefaultAction",
                    BindingFlags.InvokeMethod,
                    null,
                    accessible,
                    new object[] { child });
                return true;
            }
            catch
            {
                return false;
            }
        }

        public static IntPtr FindWindowByProcessAndTitle(uint processId, string titlePart)
        {
            IntPtr found = IntPtr.Zero;
            EnumWindowsProc enumerate = delegate(IntPtr hwnd, IntPtr unused)
            {
                if (!IsWindowVisible(hwnd)) return true;
                uint windowProcessId;
                GetWindowThreadProcessId(hwnd, out windowProcessId);
                if (windowProcessId != processId) return true;

                var buffer = new char[512];
                GetWindowText(hwnd, buffer, buffer.Length);
                int length = 0;
                while (length < buffer.Length && buffer[length] != '\0') length++;
                string title = new string(buffer, 0, length);
                if (title.IndexOf(titlePart ?? string.Empty, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    found = hwnd;
                    return false;
                }
                return true;
            };
            EnumWindows(enumerate, IntPtr.Zero);
            return found;
        }

        public static string GetProcessWindowTitles(uint processId)
        {
            string titles = string.Empty;
            EnumWindowsProc enumerate = delegate(IntPtr hwnd, IntPtr unused)
            {
                if (!IsWindowVisible(hwnd)) return true;
                uint windowProcessId;
                GetWindowThreadProcessId(hwnd, out windowProcessId);
                if (windowProcessId != processId) return true;

                var buffer = new char[512];
                GetWindowText(hwnd, buffer, buffer.Length);
                int length = 0;
                while (length < buffer.Length && buffer[length] != '\0') length++;
                string title = new string(buffer, 0, length);
                titles += hwnd.ToInt64() + ":" + title + "|";
                return true;
            };
            EnumWindows(enumerate, IntPtr.Zero);
            return titles;
        }

        public static void CloseWindowByHandle(IntPtr hwnd)
        {
            const uint WM_CLOSE = 0x0010;
            PostMessage(hwnd, WM_CLOSE, IntPtr.Zero, IntPtr.Zero);
            Sleep(750);
        }

        public static void ClickElement(AutomationElement element)
        {
            if (TryLegacyClickElement(element))
            {
                Sleep(1000);
                return;
            }

            var rect = element.Current.BoundingRectangle;
            int x = (int)(rect.Left + rect.Width / 2);
            int y = (int)(rect.Top + rect.Height / 2);
            uint targetProcessId = (uint)element.Current.ProcessId;

            IntPtr popup = IntPtr.Zero;
            long bestArea = long.MaxValue;
            EnumWindowsProc enumerate = delegate(IntPtr hwnd, IntPtr unused)
            {
                if (!IsWindowVisible(hwnd)) return true;
                uint windowProcessId;
                GetWindowThreadProcessId(hwnd, out windowProcessId);
                if (windowProcessId != targetProcessId) return true;

                RECT bounds;
                if (!GetWindowRect(hwnd, out bounds)) return true;
                if (x < bounds.Left || x > bounds.Right || y < bounds.Top || y > bounds.Bottom) return true;

                long width = bounds.Right - bounds.Left;
                long height = bounds.Bottom - bounds.Top;
                long area = width * height;
                if (area > 0 && area < bestArea)
                {
                    bestArea = area;
                    popup = hwnd;
                }
                return true;
            };
            EnumWindows(enumerate, IntPtr.Zero);

            IntPtr hwnd = popup != IntPtr.Zero ? popup : WindowFromPoint(new POINT { X = x, Y = y });
            if (hwnd == IntPtr.Zero)
                throw new InvalidOperationException("Could not find popup window under menu item.");

            const uint SWP_NOSIZE = 0x0001;
            const uint SWP_NOMOVE = 0x0002;
            const uint SWP_NOACTIVATE = 0x0010;
            SetWindowPos(hwnd, new IntPtr(-1), 0, 0, 0, 0, SWP_NOMOVE | SWP_NOSIZE | SWP_NOACTIVATE);
            ActivateNativeWindow(hwnd);

            if (!SetCursorPos(x, y))
                throw new InvalidOperationException("SetCursorPos failed.");
            Sleep(300);

            const uint MOUSEEVENTF_LEFTDOWN = 0x0002;
            const uint MOUSEEVENTF_LEFTUP = 0x0004;
            mouse_event(MOUSEEVENTF_LEFTDOWN, 0, 0, 0, UIntPtr.Zero);
            Sleep(120);
            mouse_event(MOUSEEVENTF_LEFTUP, 0, 0, 0, UIntPtr.Zero);
            Sleep(1000);
        }
        public static void ActivateMenuItemUia(AutomationElement item)
        {
            if (item.TryGetCurrentPattern(SelectionItemPattern.Pattern, out var selection))
                ((SelectionItemPattern)selection).Select();
            if (item.TryGetCurrentPattern(InvokePattern.Pattern, out var invoke))
                ((InvokePattern)invoke).Invoke();
            Sleep(750);
        }

        public static void SendEnter(IntPtr hwnd)
        {
            BringToForeground(hwnd);
            const byte VK_RETURN = 0x0D;
            const uint KEYEVENTF_KEYUP = 0x0002;
            keybd_event(VK_RETURN, 0, 0, UIntPtr.Zero);
            keybd_event(VK_RETURN, 0, KEYEVENTF_KEYUP, UIntPtr.Zero);
            Sleep(500);
        }

        public static string CaptureWindow(IntPtr hwnd, string path)
        {
            if (!GetWindowRect(hwnd, out var rect)) throw new InvalidOperationException("GetWindowRect failed.");
            int width = rect.Right - rect.Left;
            int height = rect.Bottom - rect.Top;
            if (width <= 0 || height <= 0) throw new InvalidOperationException("Window has an empty rectangle.");
            IntPtr screenDc = GetDC(IntPtr.Zero);
            if (screenDc == IntPtr.Zero) throw new InvalidOperationException("GetDC failed.");
            IntPtr memoryDc = IntPtr.Zero;
            IntPtr bitmap = IntPtr.Zero;
            IntPtr oldBitmap = IntPtr.Zero;
            try
            {
                memoryDc = CreateCompatibleDC(screenDc);
                bitmap = CreateCompatibleBitmap(screenDc, width, height);
                if (memoryDc == IntPtr.Zero || bitmap == IntPtr.Zero) throw new InvalidOperationException("GDI bitmap creation failed.");
                oldBitmap = SelectObject(memoryDc, bitmap);
                const uint PW_RENDERFULLCONTENT = 0x00000002;
                bool printed = PrintWindow(hwnd, memoryDc, PW_RENDERFULLCONTENT);
                if (!printed)
                {
                    IntPtr desktopDc = GetDC(IntPtr.Zero);
                    try
                    {
                        const int SRCCOPY = 0x00CC0020;
                        const int CAPTUREBLT = 0x40000000;
                        BitBlt(memoryDc, 0, 0, width, height, desktopDc, rect.Left, rect.Top, SRCCOPY | CAPTUREBLT);
                    }
                    finally { ReleaseDC(IntPtr.Zero, desktopDc); }
                }
                var captured = System.Windows.Interop.Imaging.CreateBitmapSourceFromHBitmap(bitmap, IntPtr.Zero, Int32Rect.Empty, BitmapSizeOptions.FromEmptyOptions());
                SaveBitmap(captured, path);
            }
            finally
            {
                if (oldBitmap != IntPtr.Zero) SelectObject(memoryDc, oldBitmap);
                if (bitmap != IntPtr.Zero) DeleteObject(bitmap);
                if (memoryDc != IntPtr.Zero) DeleteDC(memoryDc);
                ReleaseDC(IntPtr.Zero, screenDc);
            }
            return width + "," + height;
        }

        public static string SampleClientPixel(IntPtr hwnd, string path, int clientX, int clientY)
        {
            var source = LoadBitmap(path);
            if (clientX < 0 || clientY < 0 || clientX >= source.PixelWidth || clientY >= source.PixelHeight)
                throw new InvalidOperationException("Pixel coordinate is outside the captured image.");
            var pixel = new int[1];
            source.CopyPixels(new Int32Rect(clientX, clientY, 1, 1), pixel, 4, 0);
            int value = pixel[0];
            byte a = (byte)(value / 16777216);
            byte r = (byte)((value / 65536) % 256);
            byte g = (byte)((value / 256) % 256);
            byte b = (byte)value;
            return a + "," + r + "," + g + "," + b;
        }

        public static int CountHexColor(string path, string hex, int tolerance)
        {
            if (string.IsNullOrEmpty(hex) || hex[0] != '#' || hex.Length != 9)
                throw new ArgumentException("Expected #AARRGGBB.", nameof(hex));
            int a = Convert.ToInt32(hex.Substring(1, 2), 16);
            int r = Convert.ToInt32(hex.Substring(3, 2), 16);
            int g = Convert.ToInt32(hex.Substring(5, 2), 16);
            int b = Convert.ToInt32(hex.Substring(7, 2), 16);
            return CountColor(path, a, r, g, b, tolerance);
        }

        public static int CountColor(string path, int a, int r, int g, int b, int tolerance)
        {
            var source = LoadBitmap(path);
            int width = source.PixelWidth;
            int height = source.PixelHeight;
            int stride = width * 4;
            var pixels = new byte[stride * height];
            source.CopyPixels(pixels, stride, 0);
            int count = 0;
            for (int i = 0; i < pixels.Length; i += 4)
            {
                byte pixelB = pixels[i];
                byte pixelG = pixels[i + 1];
                byte pixelR = pixels[i + 2];
                byte pixelA = pixels[i + 3];
                if (Math.Abs(pixelA - a) <= tolerance && Math.Abs(pixelR - r) <= tolerance &&
                    Math.Abs(pixelG - g) <= tolerance && Math.Abs(pixelB - b) <= tolerance) count++;
            }
            return count;
        }
    }
}
'@
    $previousWarningPreference = $WarningPreference
    $WarningPreference = 'SilentlyContinue'
    try {
        Add-Type -TypeDefinition $nativeSource -IgnoreWarnings -ReferencedAssemblies @($uiaClient, $uiaTypes, $windowsBase, $presentationCore)
    }
    finally {
        $WarningPreference = $previousWarningPreference
    }
    [ExpertExport.ThemeRuntimeNative]::SetProcessDPIAware() | Out-Null

    $repo = (Resolve-Path -LiteralPath $Repo).ProviderPath
    $stamp = Get-Date -Format 'yyyyMMdd-HHmmss-fff'
    $evidenceDir = Join-Path $OutputRoot "ExpertExport-Phase14-Theme-Runtime-$stamp"
    [IO.Directory]::CreateDirectory($evidenceDir) | Out-Null
    $themeStatePath = Join-Path $env:LOCALAPPDATA 'ExpertExport\theme-state.log'
    $appearanceCachePath = Join-Path $env:APPDATA 'ExpertExport\inventor-appearance.cache'
    foreach ($stateFile in @($themeStatePath, $appearanceCachePath)) {
        if (Test-Path -LiteralPath $stateFile -PathType Leaf) {
            $stateBackup = Join-Path $evidenceDir ([IO.Path]::GetFileName($stateFile) + '.before')
            Copy-Item -LiteralPath $stateFile -Destination $stateBackup -Force
            Remove-Item -LiteralPath $stateFile -Force
            Add-Line "STATE_FILE_RESET=$stateFile | backup=$stateBackup"
        }
    }
    Add-Line 'EXPERT EXPORT - PHASE 14 INVENTOR THEME RUNTIME VERIFICATION'
    Add-Line "Timestamp: $((Get-Date).ToUniversalTime().ToString('o'))"
    Add-Line "Repository: $repo"
    Add-Line "Evidence: $evidenceDir"
    Add-Line 'Mode: UI Automation launch/window invoke; Inventor API document open; ThemeManager API theme selection; PrintWindow with BitBlt fallback; pixel palette validation; no manual intervention.'

    Check 'POSITIVE_FIXTURE' (Test-Path -LiteralPath $PositiveFixture -PathType Leaf) $PositiveFixture
    Check 'INVENTOR_EXECUTABLE' (Test-Path -LiteralPath $InventorExe -PathType Leaf) $InventorExe
    if (-not (Test-Path -LiteralPath $PositiveFixture -PathType Leaf)) { throw "Positive fixture not found: $PositiveFixture" }
    if (-not (Test-Path -LiteralPath $InventorExe -PathType Leaf)) { throw "Inventor executable not found: $InventorExe" }

    $dll = Join-Path $PluginRoot 'InventorExport.MainAddIn.dll'
    Check 'DEPLOYED_MAINADDIN' (Test-Path -LiteralPath $dll -PathType Leaf) $dll
    if (-not (Test-Path -LiteralPath $dll -PathType Leaf)) { throw "Deployed MainAddIn not found: $dll" }
    $deployedHash = (Get-FileHash -LiteralPath $dll -Algorithm SHA256).Hash
    if ($ExpectedMainAddInHash) { Check 'DEPLOYED_HASH' ($deployedHash -eq $ExpectedMainAddInHash) "expected=$ExpectedMainAddInHash actual=$deployedHash" }

    if (Test-Path -LiteralPath $settingsPath -PathType Leaf) {
        $settingsBackup = Join-Path $evidenceDir 'settings-before-phase14.json'
        Copy-Item -LiteralPath $settingsPath -Destination $settingsBackup -Force
        Remove-Item -LiteralPath $settingsPath -Force
        Add-Line "SETTINGS_BACKUP=$settingsBackup"
    }

    Get-Process Inventor -ErrorAction SilentlyContinue | Stop-Process -Force -ErrorAction SilentlyContinue
    Start-Sleep -Seconds 2
    $env:EXPERTEXPORT_ENABLE_LOCAL_AUTOMATION = '1'
    $process = Start-Process -FilePath $InventorExe -PassThru
    $watch = [Diagnostics.Stopwatch]::StartNew()
    while ($process.MainWindowHandle -eq 0 -and $watch.Elapsed.TotalSeconds -lt 120) {
        Start-Sleep -Seconds 2
        $process.Refresh()
    }
    Check 'INVENTOR_PROCESS_READY' (-not $process.HasExited) "pid=$($process.Id)"
    Start-Sleep -Seconds 15
    $inventorRoot = Wait-Window $process.Id 'Autodesk Inventor' 60
    if (-not $inventorRoot) { $inventorRoot = Wait-Window $process.Id 'Inventor' 60 }
    Check 'INVENTOR_LAUNCH_UIA_READY' ([bool]$inventorRoot) "pid=$($process.Id) hwnd=$(if ($inventorRoot) { $inventorRoot.Current.NativeWindowHandle } else { 0 })"
    if (-not $inventorRoot) { throw 'Inventor top-level UI Automation window was not found.' }
    Open-DocumentViaUia $inventorRoot $PositiveFixture
    Capture-Window $inventorRoot 'inventor' 'DocumentOpen' | Out-Null

    $inventor = [ExpertExport.ThemeRuntimeNative]::GetActiveInventor()
    $themes = @($inventor.ThemeManager.Themes | ForEach-Object { [pscustomobject]@{ Name = [string]$_.Name; Object = $_ } })
    Add-Line ("AVAILABLE_THEMES=" + (($themes | ForEach-Object { $_.Name }) -join '; '))
    $originalTheme = $themes | Where-Object { $_.Name -eq [string]$inventor.ThemeManager.ActiveTheme.Name } | Select-Object -First 1
    $light = $themes | Where-Object { $_.Name -match '(?i)light' } | Select-Object -First 1
    $dark = $themes | Where-Object { $_.Name -match '(?i)dark' } | Select-Object -First 1
    $custom = $themes | Where-Object { $_.Name -notmatch '(?i)light|dark|contrast' } | Select-Object -First 1
    Check 'LIGHT_THEME_AVAILABLE' ([bool]$light) $(if ($light) { $light.Name } else { 'missing' })
    Check 'DARK_THEME_AVAILABLE' ([bool]$dark) $(if ($dark) { $dark.Name } else { 'missing' })
    if (-not $light -or -not $dark) { throw 'Both Inventor Light and Dark themes are required for the Phase 14 runtime gate.' }

    $selectedThemes = @()
    if ($light) { $selectedThemes += $light }
    if ($dark -and $dark.Name -ne $light.Name) { $selectedThemes += $dark }
    if ($custom) { $selectedThemes += $custom }
    $themeResults = @()
    $firstTheme = $true
    foreach ($theme in $selectedThemes) {
        $theme.Object.Activate()
        Start-Sleep -Seconds 3
        $activeThemeName = [string]$inventor.ThemeManager.ActiveTheme.Name
        Add-Line "THEME_ACTIVE_API=$activeThemeName | expected=$($theme.Name)"
        if ($activeThemeName -notlike "*$($theme.Name)*" -and $theme.Name -notlike "*$activeThemeName*") {
            $theme.Object.Activate()
            Start-Sleep -Seconds 3
            $activeThemeName = [string]$inventor.ThemeManager.ActiveTheme.Name
            Add-Line "THEME_ACTIVE_API_RETRY=$activeThemeName | expected=$($theme.Name)"
        }
        $slug = ($theme.Name -replace '[^A-Za-z0-9]+', '-').Trim('-').ToLowerInvariant()
        $main = Open-MainWindow $inventorRoot $process.Id
        Start-Sleep -Seconds 3
        $mainWindowPattern = $main.GetCurrentPattern([System.Windows.Automation.WindowPattern]::Pattern)
        if ($mainWindowPattern.Current.WindowVisualState -eq [System.Windows.Automation.WindowVisualState]::Maximized) {
            $mainWindowPattern.SetWindowVisualState([System.Windows.Automation.WindowVisualState]::Normal)
            Start-Sleep -Milliseconds 500
        }
        $mainRectBeforeCenter = $main.Current.BoundingRectangle
        $workArea = [ExpertExport.ThemeRuntimeNative]::GetPrimaryWorkArea()
        $workWidth = $workArea.Right - $workArea.Left
        $workHeight = $workArea.Bottom - $workArea.Top
        $centerX = [int]($workArea.Left + (($workWidth - $mainRectBeforeCenter.Width) / 2))
        $centerY = [int]($workArea.Top + (($workHeight - $mainRectBeforeCenter.Height) / 2))
        [ExpertExport.ThemeRuntimeNative]::MoveWindowTo([IntPtr]$main.Current.NativeWindowHandle, $centerX, $centerY)
        Start-Sleep -Seconds 2
        $mainRectAfterCenter = $main.Current.BoundingRectangle
        Add-Line "MAIN_WINDOW_CENTERED=PASS | rect=$([int]$mainRectAfterCenter.Left),$([int]$mainRectAfterCenter.Top),$([int]$mainRectAfterCenter.Width),$([int]$mainRectAfterCenter.Height) workArea=$($workArea.Left),$($workArea.Top),$workWidth,$workHeight"
        Start-Sleep -Seconds 4
        if (Test-Path -LiteralPath $themeStatePath -PathType Leaf) {
            $themeStateSnapshot = Join-Path $evidenceDir "theme-state-$slug.log"
            Copy-Item -LiteralPath $themeStatePath -Destination $themeStateSnapshot -Force
            Add-Line "THEME_STATE_SNAPSHOT=$themeStateSnapshot"
        }
        if (Test-Path -LiteralPath $appearanceCachePath -PathType Leaf) {
            $appearanceSnapshot = Join-Path $evidenceDir "appearance-$slug.cache"
            Copy-Item -LiteralPath $appearanceCachePath -Destination $appearanceSnapshot -Force
            Add-Line "APPEARANCE_CACHE_SNAPSHOT=$appearanceSnapshot"
        }
        $state = Get-ThemeState $theme.Name 60
        Check "THEME_API_SOURCE_$($theme.Name -replace '[^A-Za-z0-9]+', '_')" ([string]$state['UsesInventorApi'] -eq 'True') ("theme=$($state['ThemeName']) scheme=$($state['ColorSchemeName']) background=$($state['WindowBackground']) accent=$($state['Accent'])")
        if ($firstTheme) {
            $welcome = Wait-Window $process.Id 'Expert Export - Welcome' 10
            if ($welcome) {
                $welcomePath = Capture-Window $welcome $slug 'Onboarding'
                Invoke-AutomationId $welcome 'ExpertExport_OnboardingStartBtn'
                Start-Sleep -Seconds 2
            }
            $notice = Wait-Window $process.Id 'Expert Export - Local usage insights' 10
            if ($notice) {
                $noticePath = Capture-Window $notice $slug 'LocalInsightsNotice'
                Invoke-AutomationId $notice 'ExpertExport_KeepLocalInsightsNoticeBtn'
                Start-Sleep -Seconds 2
            }
            $firstTheme = $false
        }
        $mainPath = Capture-Window $main $slug 'Main'
        $script:lastCaptureHandle = [IntPtr]$main.Current.NativeWindowHandle
        try { Test-ScreenshotPalette $mainPath $state "THEME_$slug" $true }
        catch { Add-Line "PIXEL_VALIDATION_ERROR=$($_.Exception.Message)"; Add-Line "PIXEL_VALIDATION_STACK=$($_.ScriptStackTrace)"; throw }

        Invoke-AutomationId $main 'ExpertExport_OpenQueueBtn'
        $queue = Wait-Window $process.Id 'Expert Export Queue / Watch Folder' 30
        if ($null -eq $queue) { throw 'Queue window did not open.' }
        $queuePath = Capture-Window $queue $slug 'Queue'
        Invoke-AutomationId $queue 'ExpertExport_OpenAutomationBtn'
        $automation = Wait-Window $process.Id 'Expert Export Automation' 30
        if ($null -eq $automation) { throw 'Automation window did not open.' }
        $automationPath = Capture-Window $automation $slug 'Automation'
        Close-Element $automation
        Close-Element $queue

        Open-AutomationAndCapture $main 'OpenDiagnostics' 'Expert Export - Diagnostics / Sys' $slug 'Diagnostics' $process.Id | Out-Null
        Open-AndCapture $main 'ExpertExport_AboutBtn' 'About' $slug 'About' $process.Id | Out-Null
        Open-AutomationAndCapture $main 'OpenHelpQuickStart' 'Expert Export - Help' $slug 'Help' $process.Id | Out-Null
        Open-AutomationAndCapture $main 'OpenSupportBundle' 'Expert Export - Support Bundle' $slug 'SupportBundle' $process.Id | Out-Null

        Invoke-LocalAutomationCommand 'OpenFeedback'
        $feedback = Wait-Window $process.Id 'Expert Export - Feedback' 30
        if ($null -eq $feedback) { throw 'Feedback window did not open.' }
        Capture-Window $feedback $slug 'Feedback' | Out-Null
        Invoke-AutomationId $feedback 'ExpertExport_FeedbackCaptureScreenshot'
        $selector = Wait-Window $process.Id 'Select screenshot area' 20
        if ($selector) {
            Capture-Window $selector $slug 'ScreenRegionSelection' | Out-Null
            Close-Element $selector
        }
        Close-Element $feedback
        Open-AndCapture $main 'ExpertExport_ExportScopeBtn' 'Export Scope Preview' $slug 'ExportScope' $process.Id | Out-Null

        $quick = Find-InvokableByName $inventorRoot 'Quick Export'
        if ($quick) {
            Invoke-Element $quick
            $status = Wait-Window $process.Id 'Expert Export - Quick Export' 20
            if ($status) {
                Capture-Window $status $slug 'QuickExportStatus' | Out-Null
                Close-Element $status
            }
        }
        $themeResults += [pscustomobject]@{
            name = $theme.Name
            themeName = $state['ThemeName']
            colorSchemeName = $state['ColorSchemeName']
            windowBackground = $state['WindowBackground']
            accent = $state['Accent']
            mainScreenshot = $mainPath
        }
        Close-Element $main
    }

    if (-not $custom) { Add-Line 'CUSTOM_THEME_RUNTIME=SKIPPED_NO_CUSTOM_THEME' }
    else { Check 'CUSTOM_THEME_RUNTIME' $true ($custom.Name) }

    if ($originalTheme) {
        $originalTheme.Object.Activate()
        Start-Sleep -Seconds 7
    }
    $summary = [ordered]@{
        timestampUtc = (Get-Date).ToUniversalTime().ToString('o')
        repository = $repo
        deployedMainAddInSha256 = $deployedHash
        result = if ($script:failed) { 'FAIL' } else { 'PASS' }
        evidenceDirectory = $evidenceDir
        themes = $themeResults
        customThemeRuntime = if ($custom) { 'PASS' } else { 'SKIPPED_NO_CUSTOM_THEME' }
        automation = 'UI_AUTOMATION_PLUS_PRINTWINDOW_BITBLT'
        tagOrRelease = 'NO'
    }
    [IO.File]::WriteAllText((Join-Path $evidenceDir 'Summary.json'), ($summary | ConvertTo-Json -Depth 6), [Text.UTF8Encoding]::new($false))
    Add-Line "SUMMARY=$(Join-Path $evidenceDir 'Summary.json')"
}
catch {
    $script:failed = $true
    Add-Line "ERROR: $($_.Exception.Message)"
}
finally {
    if ($originalTheme) {
        try { $originalTheme.Object.Activate(); Start-Sleep -Seconds 3 } catch { }
    }
    Get-Process Inventor -ErrorAction SilentlyContinue | Stop-Process -Force -ErrorAction SilentlyContinue
    if ($settingsBackup -and (Test-Path -LiteralPath $settingsBackup -PathType Leaf)) {
        $settingsDir = [IO.Path]::GetDirectoryName($settingsPath)
        [IO.Directory]::CreateDirectory($settingsDir) | Out-Null
        Copy-Item -LiteralPath $settingsBackup -Destination $settingsPath -Force
        Add-Line "SETTINGS_RESTORED=PASS | $settingsPath"
    }
    Add-Line ''
    Add-Line ("RESULT: " + $(if ($script:failed) { 'FAIL' } else { 'PASS' }))
    if ($evidenceDir) { Add-Line "EVIDENCE: $evidenceDir" }
    Add-Line "UTC: $((Get-Date).ToUniversalTime().ToString('o'))"
    $output = $report -join [Environment]::NewLine
    if ($evidenceDir) { [IO.File]::WriteAllText((Join-Path $evidenceDir 'Report.txt'), $output, [Text.UTF8Encoding]::new($false)) }
    Write-Host $output
    try { Set-Clipboard -Value $output -ErrorAction Stop; Write-Host 'CLIPBOARD: PASS' }
    catch { Write-Host 'CLIPBOARD: UNAVAILABLE' }
}
if ($script:failed) { throw 'Phase 14 Inventor theme runtime verification failed.' }

[CmdletBinding()]
param([string]$Repo='D:\projects\Autodesk\Add-in\ExpertExport',[string]$ReportRoot='D:\www')
$ErrorActionPreference='Stop'
$stamp=Get-Date -Format 'yyyyMMdd-HHmmss-fff'
$report="$ReportRoot\ExpertExport-V084-Startup-Patch-$stamp.txt"
$backup="$Repo\backups\v084-startup-performance-$stamp"
$lines=[Collections.Generic.List[string]]::new()
$failed=$false
function Say([string]$s){$lines.Add($s);Write-Host $s}
function Check([string]$n,[bool]$ok,[string]$d=''){if(!$ok){$script:failed=$true};$l="$n=$(if($ok){'PASS'}else{'FAIL'})";if($d){$l+=" | $d"};Say $l}
function Replace-Exact([string]$text,[string]$old,[string]$new,[int]$expected=1,[string]$label=''){
    $count=[regex]::Matches($text,[regex]::Escape($old)).Count
    if($count -ne $expected){throw "Replacement '$label' expected $expected occurrence(s), found $count."}
    return $text.Replace($old,$new)
}
function Save-Text([string]$rel,[string]$text,[string]$original){
    $nl=if($original.Contains("`r`n")){"`r`n"}else{"`n"}
    $text=$text.Replace("`r`n","`n").Replace("`n",$nl)
    [IO.File]::WriteAllText((Join-Path $Repo $rel),$text,[Text.UTF8Encoding]::new($false))
    Say "WROTE=$rel"
}
$files=@(
 'src/MainAddIn/AddInRuntime.cs',
 'src/MainAddIn/InventorDocumentCollector.cs',
 'src/Features/Engines/IDocumentCollector.cs',
 'src/Common/UI/MainViewModel.cs',
 'src/Common/UI/MainViewModel.Lifecycle.cs',
 'src/Common/UI/InventorThemeService.cs',
 'src/Common/UI/MainWindow.xaml.cs'
)
try{
    foreach($rel in $files){
        $src=Join-Path $Repo $rel
        if(-not(Test-Path -LiteralPath $src)){throw "Missing source: $rel"}
        $dst=Join-Path $backup $rel
        New-Item -ItemType Directory -Path (Split-Path -Parent $dst) -Force|Out-Null
        Copy-Item -LiteralPath $src -Destination $dst -Force
        Say "BACKED_UP=$rel"
    }
    Say "BACKUP=$backup"

    # 1) Do not perform theme COM inspection during Inventor add-in activation.
    $rel='src/MainAddIn/AddInRuntime.cs'; $p=Join-Path $Repo $rel; $orig=[IO.File]::ReadAllText($p); $t=$orig.Replace("`r`n","`n")
    $t=Replace-Exact $t "        InventorThemeService.Refresh();`n" '' 1 'activation theme refresh'
    Save-Text $rel $t $orig

    # 2) Read-only collection must never gray/disable the Inventor Home ribbon.
    $rel='src/MainAddIn/InventorDocumentCollector.cs'; $p=Join-Path $Repo $rel; $orig=[IO.File]::ReadAllText($p); $t=$orig.Replace("`r`n","`n")
    $t=Replace-Exact $t "        var previousUpdating = true;`n" '' 2 'previousUpdating declarations'
    $t=Replace-Exact $t "                previousUpdating = Convert.ToBoolean(_application.ScreenUpdating);`n" '' 2 'ScreenUpdating reads'
    $t=Replace-Exact $t "                _application.ScreenUpdating = false;`n" '' 2 'ScreenUpdating writes'
    $t=Replace-Exact $t "                    _application.ScreenUpdating = previousUpdating;`n" '' 2 'ScreenUpdating restores'
    Save-Text $rel $t $orig

    # 3) Add a non-breaking optional active-document status contract.
    $rel='src/Features/Engines/IDocumentCollector.cs'; $p=Join-Path $Repo $rel; $orig=[IO.File]::ReadAllText($p); $t=$orig.Replace("`r`n","`n")
    $old=@'
    CandidateCollectionResult CollectDocumentByPath(string fullPath, CandidateCollectionOptions options);
}
'@
    $new=@'
    CandidateCollectionResult CollectDocumentByPath(string fullPath, CandidateCollectionOptions options);
}

public interface IActiveDocumentStatusProvider
{
    bool HasActiveDocument { get; }
}
'@
    $t=Replace-Exact $t $old $new 1 'active document contract'
    Save-Text $rel $t $orig

    $rel='src/MainAddIn/InventorDocumentCollector.cs'; $p=Join-Path $Repo $rel; $orig=[IO.File]::ReadAllText($p); $t=$orig.Replace("`r`n","`n")
    $t=Replace-Exact $t 'internal sealed class InventorDocumentCollector : IDocumentCollector' 'internal sealed class InventorDocumentCollector : IDocumentCollector, IActiveDocumentStatusProvider' 1 'collector contract implementation'
    $old=@'
    public InventorDocumentCollector(dynamic application)
    {
        _application = application ?? throw new ArgumentNullException(nameof(application));
    }
'@
    $new=@'
    public InventorDocumentCollector(dynamic application)
    {
        _application = application ?? throw new ArgumentNullException(nameof(application));
    }

    public bool HasActiveDocument
    {
        get
        {
            InventorThreadGuard.Assert();
            try { return _application.ActiveDocument is not null; }
            catch { return false; }
        }
    }
'@
    $t=Replace-Exact $t $old $new 1 'HasActiveDocument implementation'
    Save-Text $rel $t $orig

    # 4) Defer non-critical UI startup IO until after the window has been shown.
    $rel='src/Common/UI/MainViewModel.cs'; $p=Join-Path $Repo $rel; $orig=[IO.File]::ReadAllText($p); $t=$orig.Replace("`r`n","`n")
    $t=Replace-Exact $t "        RefreshQueueItems();`n        if (IsQueuePaused)" "        if (IsQueuePaused)" 1 'constructor queue refresh'
    $t=Replace-Exact $t "        LoadPresets();`n        RefreshHistory();`n        RefreshLocalInsights();`n        _suppressAutoCollect = false;`n        RefreshLicenseState();" "        _suppressAutoCollect = false;" 1 'constructor startup IO'
    Save-Text $rel $t $orig

    $rel='src/Common/UI/MainViewModel.Lifecycle.cs'; $p=Join-Path $Repo $rel; $orig=[IO.File]::ReadAllText($p); $t=$orig.Replace("`r`n","`n")
    $old=@'
    public async Task InitializeAsync()
    {
        RefreshLicenseState();

        await Task.Delay(80);
        if (_autoCollectEnabled)
            await CollectAsync();
    }
'@
    $new=@'
    public async Task InitializeAsync()
    {
        // Let WPF render the window before local stores and optional Inventor work begin.
        await Task.Yield();

        RefreshLicenseState();
        RefreshQueueItems();
        LoadPresets();
        RefreshHistory();
        RefreshLocalInsights();

        await Task.Delay(80);
        if (!_autoCollectEnabled)
            return;

        // Smart/Active Document must not fall back to a folder scan on the Inventor Home screen.
        // Folder Scan remains explicit and can run without an active document.
        if (SelectedSourceMode == "Folder Scan" ||
            _collector is not IActiveDocumentStatusProvider status ||
            status.HasActiveDocument)
        {
            await CollectAsync();
        }
        else
        {
            StatusText = "Ready. Open a document to auto-collect, or choose Collect to scan the configured folder.";
            StatusTone = "Info";
        }
    }
'@
    $t=Replace-Exact $t $old $new 1 'InitializeAsync startup gate'
    Save-Text $rel $t $orig

    # 5) Cache Inventor appearance and refresh once per session after render.
    $rel='src/Common/UI/InventorThemeService.cs'; $p=Join-Path $Repo $rel; $orig=[IO.File]::ReadAllText($p); $t=$orig.Replace("`r`n","`n")
    $t=Replace-Exact $t "using System;`nusing System.Windows;" "using System;`nusing System.Collections.Generic;`nusing System.Globalization;`nusing System.IO;`nusing System.Windows;" 1 'theme usings'
    $old=@'
    private static InventorUiAppearance? _appearance;

    public static InventorUiAppearance Appearance
    {
        get
        {
            if (_appearance is null) Refresh();
            return _appearance!;
        }
    }

    public static void Refresh()
    {
        lock (Sync)
        {
            _appearance = SystemInventoryService.GetUiAppearance();
            ApplyResources();
        }
    }
'@
    $new=@'
    private static InventorUiAppearance? _appearance;
    private static bool _refreshedThisSession;
    private static readonly string CachePath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "ExpertExport",
        "inventor-appearance.cache");

    public static InventorUiAppearance Appearance
    {
        get
        {
            if (_appearance is null)
            {
                lock (Sync)
                {
                    if (_appearance is null)
                    {
                        _appearance = LoadCachedAppearance();
                        ApplyResources();
                    }
                }
            }
            return _appearance!;
        }
    }

    public static void RefreshIfNeeded()
    {
        if (_refreshedThisSession) return;
        _refreshedThisSession = true;
        Refresh();
    }

    public static void Refresh()
    {
        var appearance = SystemInventoryService.GetUiAppearance();
        lock (Sync)
        {
            _appearance = appearance;
            ApplyResources();
        }
        SaveCachedAppearance(appearance);
    }

    private static InventorUiAppearance LoadCachedAppearance()
    {
        try
        {
            if (!File.Exists(CachePath)) return new InventorUiAppearance();
            var values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (var line in File.ReadAllLines(CachePath))
            {
                var split = line.IndexOf('=');
                if (split <= 0) continue;
                values[line.Substring(0, split)] = line.Substring(split + 1);
            }

            var appearance = new InventorUiAppearance();
            if (values.TryGetValue(nameof(InventorUiAppearance.FontFamily), out var font) && !string.IsNullOrWhiteSpace(font))
                appearance.FontFamily = font;
            if (values.TryGetValue(nameof(InventorUiAppearance.FontSizePoints), out var size) &&
                double.TryParse(size, NumberStyles.Float, CultureInfo.InvariantCulture, out var points) && points >= 6 && points <= 24)
                appearance.FontSizePoints = points;
            if (values.TryGetValue(nameof(InventorUiAppearance.LanguageCode), out var language) && !string.IsNullOrWhiteSpace(language))
                appearance.LanguageCode = language;
            if (values.TryGetValue(nameof(InventorUiAppearance.ThemeName), out var theme))
                appearance.ThemeName = theme;
            if (values.TryGetValue(nameof(InventorUiAppearance.ColorSchemeName), out var scheme))
                appearance.ColorSchemeName = scheme;
            appearance.ScreenColor = ReadCachedColor(values, nameof(InventorUiAppearance.ScreenColor), appearance.ScreenColor);
            appearance.TopScreenColor = ReadCachedColor(values, nameof(InventorUiAppearance.TopScreenColor), appearance.TopScreenColor);
            appearance.PrimarySelectColor = ReadCachedColor(values, nameof(InventorUiAppearance.PrimarySelectColor), appearance.PrimarySelectColor);
            return appearance;
        }
        catch
        {
            return new InventorUiAppearance();
        }
    }

    private static void SaveCachedAppearance(InventorUiAppearance appearance)
    {
        try
        {
            var directory = Path.GetDirectoryName(CachePath);
            if (string.IsNullOrEmpty(directory)) return;
            Directory.CreateDirectory(directory);
            File.WriteAllLines(CachePath, new[]
            {
                nameof(InventorUiAppearance.FontFamily) + "=" + appearance.FontFamily,
                nameof(InventorUiAppearance.FontSizePoints) + "=" + appearance.FontSizePoints.ToString(CultureInfo.InvariantCulture),
                nameof(InventorUiAppearance.LanguageCode) + "=" + appearance.LanguageCode,
                nameof(InventorUiAppearance.ThemeName) + "=" + appearance.ThemeName,
                nameof(InventorUiAppearance.ColorSchemeName) + "=" + appearance.ColorSchemeName,
                nameof(InventorUiAppearance.ScreenColor) + "=" + CachedColor(appearance.ScreenColor),
                nameof(InventorUiAppearance.TopScreenColor) + "=" + CachedColor(appearance.TopScreenColor),
                nameof(InventorUiAppearance.PrimarySelectColor) + "=" + CachedColor(appearance.PrimarySelectColor)
            });
        }
        catch
        {
            // Theme caching is optional; the live appearance still works without it.
        }
    }

    private static Color ReadCachedColor(IReadOnlyDictionary<string, string> values, string key, Color fallback)
    {
        if (!values.TryGetValue(key, out var raw)) return fallback;
        var parts = raw.Split(',');
        if (parts.Length == 4 &&
            byte.TryParse(parts[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out var a) &&
            byte.TryParse(parts[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out var r) &&
            byte.TryParse(parts[2], NumberStyles.Integer, CultureInfo.InvariantCulture, out var g) &&
            byte.TryParse(parts[3], NumberStyles.Integer, CultureInfo.InvariantCulture, out var b))
            return Color.FromArgb(a, r, g, b);
        return fallback;
    }

    private static string CachedColor(Color color) =>
        color.A.ToString(CultureInfo.InvariantCulture) + "," +
        color.R.ToString(CultureInfo.InvariantCulture) + "," +
        color.G.ToString(CultureInfo.InvariantCulture) + "," +
        color.B.ToString(CultureInfo.InvariantCulture);
'@
    $t=Replace-Exact $t $old $new 1 'theme cache block'
    Save-Text $rel $t $orig

    # 6) Apply cached theme immediately, then refresh once on UI idle.
    $rel='src/Common/UI/MainWindow.xaml.cs'; $p=Join-Path $Repo $rel; $orig=[IO.File]::ReadAllText($p); $t=$orig.Replace("`r`n","`n")
    $t=Replace-Exact $t "    private DataGridColumnSizer? _columnSizer;`n" "    private DataGridColumnSizer? _columnSizer;`n    private bool _themeRefreshScheduled;`n" 1 'theme refresh field'
    $old=@'
        if (_viewModel is { ShowLocalInsightsNotice: true })
        {
            var notice = new LocalInsightsNoticeWindow(this, _viewModel);
            notice.ShowDialog();
        }

        _columnSizer = new DataGridColumnSizer(CandidateGrid);
'@
    $new=@'
        if (_viewModel is { ShowLocalInsightsNotice: true })
        {
            var notice = new LocalInsightsNoticeWindow(this, _viewModel);
            notice.ShowDialog();
        }

        if (!_themeRefreshScheduled)
        {
            _themeRefreshScheduled = true;
            Dispatcher.BeginInvoke(new Action(() =>
            {
                try
                {
                    InventorThemeService.RefreshIfNeeded();
                    InventorThemeService.Apply(this);
                }
                catch
                {
                    // Cached/default theme remains usable if live COM inspection is unavailable.
                }
            }), System.Windows.Threading.DispatcherPriority.ApplicationIdle);
        }

        _columnSizer = new DataGridColumnSizer(CandidateGrid);
'@
    $t=Replace-Exact $t $old $new 1 'idle theme refresh'
    Save-Text $rel $t $orig

    # Verification of the intended source shape.
    $collector=[IO.File]::ReadAllText((Join-Path $Repo 'src/MainAddIn/InventorDocumentCollector.cs'))
    Check 'SCREEN_UPDATING_WRITES_REMOVED' (-not $collector.Contains('_application.ScreenUpdating = false'))
    Check 'SCREEN_UPDATING_READS_REMOVED' (-not $collector.Contains('_application.ScreenUpdating'))
    $runtime=[IO.File]::ReadAllText((Join-Path $Repo 'src/MainAddIn/AddInRuntime.cs'))
    Check 'THEME_SYNC_ACTIVATION_REMOVED' (-not $runtime.Contains('InventorThemeService.Refresh();'))
    $lifecycle=[IO.File]::ReadAllText((Join-Path $Repo 'src/Common/UI/MainViewModel.Lifecycle.cs'))
    Check 'ACTIVE_DOCUMENT_GATE_PRESENT' ($lifecycle.Contains('status.HasActiveDocument'))
    $vm=[IO.File]::ReadAllText((Join-Path $Repo 'src/Common/UI/MainViewModel.cs'))
    Check 'CONSTRUCTOR_STARTUP_IO_DEFERRED' (-not $vm.Contains('        RefreshQueueItems();' + [Environment]::NewLine + '        if (IsQueuePaused)'))
    $theme=[IO.File]::ReadAllText((Join-Path $Repo 'src/Common/UI/InventorThemeService.cs'))
    Check 'THEME_CACHE_PRESENT' ($theme.Contains('inventor-appearance.cache') -and $theme.Contains('RefreshIfNeeded'))
    Say 'COMMIT=NO';Say 'TAG=NO';Say 'RELEASE=NO'
}catch{Check 'ERROR' $false $_.Exception.Message}
finally{
    Say "RESULT=$(if($failed){'FAIL'}else{'PASS'})"
    Say ('REPORT='+$report)
    [IO.File]::WriteAllText($report,($lines -join [Environment]::NewLine),[Text.UTF8Encoding]::new($false))
    try{Set-Clipboard -Value ($lines -join [Environment]::NewLine)}catch{}
}
if($failed){exit 1}

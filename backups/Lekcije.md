# 📚 LEKCIJE — EXPERT EXPORT DEVELOPMENT

**Jedini izvor istine (SSOT) za sve empirijske lekcije.**
**Lokacija:** `D:\Projects\Autodesk\Add-in\Lekcije.md`
**Ažurirano:** 2026-12-06  
**Online audit:** 2026-12-06 — ključne spoljne tvrdnje proverene; statusi i izvori u DEO 27

> `Add-Ins.md` i `Expert Export.md` **ne sadrže lekcije** — samo referencu na ovaj dokument.
> Numeracija je kanonska i ne sme se menjati; nove lekcije se dodaju na kraj.

---

## DEO 1: Inventor API i Export (lekcije 1–13)

### 1. `Document.SaveAs()` umesto `TranslatorAddIn`

**Problem:** Pokušavali smo da koristimo `TranslatorAddIn` za PDF/STEP/STL/DXF export — komplikovan kod, mnogo GUID-ova, mnogo mesta za grešku.

**Rešenje:** `Document.SaveAs(outPath, true)` je kanonski put za PDF, STEP i STL. Za DXF se koristi Inventor DXF `TranslatorAddIn.SaveCopyAs`, jer je potrebna prava DXF kontrola i odbacivanje DWG sadržaja.

```csharp
doc.SaveAs(outPath, true);   // true = SaveCopyAs, ne menja original
```

**Zašto:** `SaveCopyAs = true` ne menja originalni dokument, a Inventor automatski bira odgovarajući prevodilac po ekstenziji. Ne zahteva poznavanje GUID-a prevodioca — što je ključno kada GUID nije potvrđen.

**Kada NE koristiti:** za napredna podešavanja (mapiranje slojeva, izbor listova, AP242 šema) potreban je `TranslatorAddIn` — vidi master §11.1B. DXF u trenutnom proizvodu ide kroz DXF `TranslatorAddIn.SaveCopyAs`; DWG-signature se odbacuje pre upisa.

---

### 2. Inventor namespace konflikti sa `System.IO`

**Problem:** Inventor namespace definiše `Inventor.Path` i `Inventor.File` tipove koji konfliktuju sa `System.IO` → CS0104.

**Rešenje:** Kada je `using Inventor;` prisutno, koristiti kvalifikovane tipove ili eksplicitne `System.IO` alias-e:

```csharp
// Ne radi — ambiguous reference (CS0104)
Path.Combine(...);
File.AppendAllText(...);
FileInfo fi = new FileInfo(...);

// Radi
System.IO.Path.Combine(...);
System.IO.File.AppendAllText(...);
System.IO.FileInfo fi = new System.IO.FileInfo(...);
```

**Zašto:** običan `using System.IO;` u fajlu sa `using Inventor;` pravi dvoznačnost. Alias-i (`using IoPath = System.IO.Path;`, `using IoFile = System.IO.File;`) su takođe ispravno rešenje.

---

### 3. `IOMechanismEnum` cast

**Problem:** `ctx.Type = kIOMechanismEnum` ne kompajlira.

**Rešenje:** integer cast.

```csharp
ctx.Type = (IOMechanismEnum)13059; // kFileBrowseIOMechanism — verifikovano Reflection 03.12.2026.
```

**Zašto:** enum vrednost mora biti eksplicitno kastovana iz integer literala kada se piše u UI projektu bez Inventor reference.

---

### 4. `HasSaveCopyAsOptions` je indexer, ne metod

**Problem:** `translator.HasSaveCopyAsOptions(doc, ctx, opts)` — greška kompajliranja.

**Rešenje:** koristiti `[]` sintaksu.

```csharp
// Ne radi
if (translator.HasSaveCopyAsOptions(doc, ctx, opts)) { }

// Radi
if (translator.HasSaveCopyAsOptions[doc, ctx, opts]) { }
```

---

### 5. `TranslationContext.Interactive` NE POSTOJI

**Problem:** Pokušavali smo da potisnemo Inventor dijaloge sa `ctx.Interactive = kFalseInteractor`.

**Rešenje:** taj property ne postoji u Inventor API-ju. `Document.SaveAs()` ne otvara dijaloge za poznate formate.

**Zašto:** cela ideja „potisni dijalog" bila je zasnovana na nepostojećem API-ju. Ukloniti pristup, ne tražiti zamenu.

---

### 6. `InteractionTypeEnum` NE POSTOJI

**Problem:** `InteractionTypeEnum.kFalseInteractor` — tip ne postoji.

**Rešenje:** ukloniti ceo pristup. `SaveAs` je dovoljan.

---

### 7. `DocumentTypeEnum.ToString()` vraća integer

**Problem:** `docType.ToString()` vraća `"12289"` umesto `"kPartDocumentObject"`.

**Rešenje:** koristiti ekstenziju fajla za detekciju tipa — pouzdano i nezavisno od verzije Inventora.

```csharp
private string GetTypeFromExtension(string fullFileName)
{
    string ext = System.IO.Path.GetExtension(fullFileName).ToLower();
    return ext switch
    {
        ".ipt" => "Part",
        ".iam" => "Assembly",
        ".idw" => "Drawing",
        ".ipn" => "Presentation",
        ".dwg" => "Drawing",
        _      => "Unknown"
    };
}
```

---

### 8. iProperties nazivi sa razmacima

**Problem:** šablon `{prop:PartNumber}` ne radi jer se svojstvo zove `"Part Number"` (sa razmakom).

**Rešenje:** alias mapping u `FilenameTemplateEngine`.

```csharp
private static readonly Dictionary<string, string> PropertyAliases =
    new(StringComparer.OrdinalIgnoreCase)
{
    { "PartNumber",  "Part Number" },
    { "PartNo",      "Part Number" },
    { "PN",          "Part Number" },
    { "Revision",    "Revision Number" },
    { "Rev",         "Revision Number" },
    { "Desc",        "Description" },
    { "StockNumber", "Stock Number" },
    { "StockNo",     "Stock Number" },
};
```

---

### 9. Tri nivoa rezolucije tokena

1. **Direktno** podudaranje (case-sensitive)
2. **Alias** mapping (`PartNumber` → `Part Number`)
3. **Normalizovano** (bez razmaka, case-insensitive)

**Zašto:** korisnik piše kratka imena, Inventor čuva puna. Tri nivoa pokrivaju oba bez forsiranja jednog formata.

---

### 10. Sanitizacija imena datoteke

**Problem:** iProperties mogu sadržati karaktere nedozvoljene u imenu fajla (`\ / : * ? " < > |`).

**Rešenje:** zamena nedozvoljenih karaktera underscore-om.

```csharp
private string SanitizeFilename(string input)
{
    if (string.IsNullOrEmpty(input)) return "";
    foreach (char c in System.IO.Path.GetInvalidFileNameChars())
        input = input.Replace(c, '_');
    return input.Trim();
}
```

---

### 11. Fallback logika za šablon

- Ceo šablon prazan → koristi `{doc:Name}`
- Svojstvo ne postoji → **prazan string** (NE `_MISSING_` — vidi lekciju #103)
- Višestruki underscore-i se kolapsuju: `Regex.Replace(result, "_{2,}", "_")`
- Vodeći/završni underscore-i se trimuju: `result.Trim('_')`
- Ako je posle sanitizacije ime prazno → base name dokumenta

---

### 12. `SaveAs` za različite tipove dokumenata

| Format | Radi sa |
|---|---|
| PDF | Part, Assembly, Drawing |
| DXF | Drawing (najbolje), Sheet Metal flat pattern |
| STEP | Part / Assembly — **NE** Drawing |
| STL | Part / Assembly — **NE** Drawing |

**Zašto:** Drawing nema solid bodies, pa STEP i STL nemaju šta da izvezu. Ovo je osnova Environment-Aware filtriranja (#106, #107).

---

### 13. Custom dictionary greška u Inventoru

**Problem:** `"Custom dictionary \Design Data\Dictionaries\Custom\Custom.cus doesn't exist."`

**🔴 ISPRAVLJENO (usklađeno sa lekcijom #102):**

**Rešenje:** **NE kreirati fajl ručno.** Pustiti Inventor da sam kreira kroz UI (iProperties → Custom tab → Add property → Save).

**Zašto:**
- `Custom.cus` sadrži **DEFINICIJE** svojstava (za Inventor dropdown listu u UI-u)
- **VREDNOSTI** su embedded u dokumentu (`.ipt` / `.iam`)
- Naš kod čita vrednosti direktno iz dokumenta preko `doc.PropertySets` — **ne treba mu `Custom.cus`**
- Dijalog je kozmetički problem Inventora, pojavljuje se jednom po sesiji
- Ručno kreiranje XML-om **ne radi** — Inventor koristi binarni/COM format

**Kod:** `try/catch` oko `PropertySets` pristupa, graceful degradacija. Nikakav `New-Item` / `WriteAllText`. **Kanonski detalj:** vidi #102.

---

## DEO 2: C# i .NET (lekcije 14–20)

### 14. `WF` alias za `System.Windows.Forms`

**Problem:** `System.Windows.Forms` konfliktuje sa WPF `System.Windows`.

**Rešenje:** alias.

```csharp
using WF = System.Windows.Forms;

var dlg = new WF.FolderBrowserDialog();
if (dlg.ShowDialog() == WF.DialogResult.OK) { }
```

**Napomena:** na .NET 8/10 preferirati `Microsoft.Win32.OpenFolderDialog` (master §2.2).

---

### 15. `MethodInfo` zahteva `using System.Reflection`

**Problem:** `error CS0246: The type or namespace name 'MethodInfo' could not be found`

**Rešenje:** `using System.Reflection;`

---

### 16. `CancellationTokenSource` zahteva `using System.Threading`

**Problem:** `error CS0246: The type or namespace name 'CancellationTokenSource' could not be found`

**Rešenje:** `using System.Threading;`

---

### 17. `Environment` zahteva `using System`

**Problem:** `error CS0103: The name 'Environment' does not exist in the current context`

**Rešenje:** `using System;`

---

### 18. Nullable anotacije za `PropertyChangedEventHandler`

**Problem:** warning CS8612 o nullability mismatch.

**Rešenje:**

```csharp
public event PropertyChangedEventHandler? PropertyChanged;
```

---

### 19. Reflection za pozivanje `ExportHelper` iz UI assembly-ja

**Problem:** UI assembly ne može direktno da referencira AddIn assembly (circular dependency).

**Rešenje:** reflection za pronalaženje i pozivanje metoda.

```csharp
Type helperType = Type.GetType("InventorExport.AddIn.ExportHelper, InventorExport.AddIn");

if (helperType == null)
    foreach (var asm in AppDomain.CurrentDomain.GetAssemblies())
    {
        helperType = asm.GetType("InventorExport.AddIn.ExportHelper");
        if (helperType != null) break;
    }

MethodInfo exportMethod = helperType.GetMethod("ExportFormat");
string result = (string)exportMethod.Invoke(null,
    new object[] { _app, folder, fmt.Ext, template });
```

**Zašto:** drži UI prenosivim i bez Inventor reference. Keširati `MethodInfo` jednom (#83).

---

### 20. Partial success pattern

**Problem:** ako jedan format ne uspe (npr. STL na Drawing-u), ne treba prekinuti ceo export.

**Rešenje:** iteracija sa individualnim `try/catch`, brojanje uspešnih.

```csharp
int successCount = 0;
var failures = new List<string>();

foreach (var fmt in formats)
{
    try
    {
        string result = (string)exportMethod.Invoke(null, args);
        if (result.StartsWith("OK:")) successCount++;
        else failures.Add(fmt.Name);
    }
    catch (Exception ex) { failures.Add($"{fmt.Name}: {ex.Message}"); }
}

// Status: "OK: 4 format(s)" / "PARTIAL: 3/4 succeeded (STL failed)" / "FAILED: ..."
```

---

## DEO 3: WPF i UI (lekcije 21–28)

### 21. `ObservableCollection` + `INotifyPropertyChanged` za osvežavanje UI-a

**Problem:** `DocList.Items.Refresh()` ne postoji u WPF `ListBox`-u.

**Rešenje:** `ObservableCollection<T>` kao `ItemsSource` + `INotifyPropertyChanged` na stavkama.

```csharp
public class DocItem : INotifyPropertyChanged
{
    private string _status = "[ ]";
    private string _statusColor = "#888888";

    public string Name         { get; set; }
    public string OutputFolder { get; set; }
    public string Template     { get; set; }

    public string Status
    {
        get => _status;
        set { _status = value; OnPropertyChanged(nameof(Status)); }
    }

    public string StatusColor
    {
        get => _statusColor;
        set { _statusColor = value; OnPropertyChanged(nameof(StatusColor)); }
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged(string name) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}

private ObservableCollection<DocItem> _docItems = new();
DocList.ItemsSource = _docItems;
```

---

### 22. Status ikone za batch export

| Ikona | Značenje | Boja |
|---|---|---|
| `[ ]` | pending | sivo `#888888` |
| `[~]` | processing | narandžasto `#FFA500` |
| `[OK]` | success | zeleno `#00FF00` |
| `[X]` | failed | crveno `#FF4444` |

---

### 23. Cancel dugme — uvek enabled

**Problem:** `IsEnabled="False"` u XAML-u onemogućava dugme trajno.

**Rešenje:** ukloniti iz XAML-a, kontrolisati iz code-behind.

```xml
<!-- XAML: bez IsEnabled -->
<Button x:Name="CancelBtn" Content="Cancel" Click="Cancel_Click"/>
```

```csharp
private void Cancel_Click(object sender, RoutedEventArgs e)
{
    if (_cts != null && !_cts.IsCancellationRequested)
    {
        _cts.Cancel();
        StatusText.Text = "Cancelling...";
        CancelBtn.Content = "Close";   // drugi klik zatvara prozor
    }
    else
    {
        Close();
    }
}
```

---

### 24. Live preview u Settings prozoru

**Problem:** korisnik ne vidi rezultat šablona dok ne pokrene export.

**Rešenje:** `TextChanged` handler + mock podaci.

**⚠ Dopuna (master §2.6.2):** motor vraća **dijagnostiku odvojeno od imena** — `ResolveWithDiagnostics` daje `(FileName, UnresolvedTokenCount)`. Boja se određuje po brojaču, **ne** traženjem `_MISSING_` u tekstu (ta grana je mrtav kod posle #103).

```csharp
private void UpdatePreview()
{
    _previewEngine.ResetCounter();
    var res = _previewEngine.ResolveWithDiagnostics(
        TemplateText.Text, MockProperties, "Example Part", "Part");
    PreviewText.Text = res.FileName + ".pdf";
    // res.UsedDocumentFallback additionally explains document-name fallback.

    if (res.FileName.StartsWith("ERROR"))       PreviewText.Foreground = Brushes.Red;
    else if (string.IsNullOrEmpty(res.FileName)) PreviewText.Foreground = Brushes.Gray;
    else if (res.UnresolvedTokenCount > 0)       PreviewText.Foreground = Brushes.Orange;
    else                                        PreviewText.Foreground = Brushes.Green;
}
```

---

### 25. Mock podaci za preview

Settings prozor **nema pristup** Inventor Application objektu (`_app`), zato koristi mock podatke.

```csharp
private static readonly Dictionary<string, string> MockProperties =
    new(StringComparer.OrdinalIgnoreCase)
{
    { "Part Number",     "SC-001" },
    { "Revision Number", "A" },
    { "Description",     "SEAT CUSHION" },
    { "Title",           "Example Part" },
    { "Author",          "Inventor" },
    { "Material",        "Steel" },
    { "Designer",        "John Doe" }
};
```

**Zašto:** vidi lekciju #105 — ovo je ispravno ponašanje po dizajnu, ne bug.

---

### 26. Boje za preview

| Boja | Hex | Značenje |
|---|---|---|
| 🟢 Zeleno | `#00FF00` | svi tokeni razrešeni |
| 🟠 Narandžasto | `#FFA500` | `UnresolvedTokenCount > 0` |
| ⚪ Sivo | `#888888` | prazan šablon |
| 🔴 Crveno | `#FF4444` | greška |

---

### 27. Dispatcher pump između dokumenata je obavezan

**Problem:** progress bar se ne ažurira, Cancel klik kasni, a batch se izvrši do kraja iako je korisnik otkazao operaciju.

**Uzrok:** `ExportAll_Click` je sinhroni STA handler. Ako se između dokumenata ne vrati u WPF dispatcher, UI ne obrađuje input ni render poruke.

**Rešenje:** pre obrade svakog dokumenta i posle progress ažuriranja pozvati dispatcher pump na `Background` prioritetu. COM pozivi ostaju na STA UI thread-u.

```csharp
StatusText.Text = "Processing: " + docItem.Name;
Dispatcher.Invoke(() => { }, DispatcherPriority.Background);

// ... COM export ...

ProgressBar.Value = percentage;
ProgressText.Text = completed + "/" + totalDocs;
Dispatcher.Invoke(() => { }, DispatcherPriority.Background);
```

**Zašto:** Runtime test je pokazao da Cancel na `10/117` prestaje batch i da je Inventor responsivan. Prethodno statično pravilo „no-op dispatcher nije potreban" bilo je pogrešno za ovaj tok. **Ne** koristiti `Task.Run` — vidi #82 i #146.

---

### 28. Batch filteri po tipu dokumenta

**Problem:** korisnik želi da izveze samo određene tipove dokumenata.

**Rešenje:** checkbox-ovi + jedan zajednički handler.

```xml
<CheckBox x:Name="FilterPart" Content="Part" IsChecked="True"
          Checked="Filter_Changed" Unchecked="Filter_Changed"/>
<CheckBox x:Name="FilterAssembly" Content="Assembly" IsChecked="True"
          Checked="Filter_Changed" Unchecked="Filter_Changed"/>
<CheckBox x:Name="FilterDrawing" Content="Drawing" IsChecked="True"
          Checked="Filter_Changed" Unchecked="Filter_Changed"/>
<CheckBox x:Name="FilterPresentation" Content="Presentation" IsChecked="True"
          Checked="Filter_Changed" Unchecked="Filter_Changed"/>
<Button Content="Select All" Click="SelectAll_Click"/>
<Button Content="Clear" Click="ClearAll_Click"/>
```

```csharp
private bool ShouldIncludeType(string type) => type switch
{
    "Part"         => FilterPart.IsChecked == true,
    "Assembly"     => FilterAssembly.IsChecked == true,
    "Drawing"      => FilterDrawing.IsChecked == true,
    "Presentation" => FilterPresentation.IsChecked == true,
    _              => true
};

private void Filter_Changed(object sender, RoutedEventArgs e)
{
    if (_app == null) return;   // guard — konstruktor poziva pre init
    LoadDocuments();
}
```

---

## DEO 4: PowerShell i Build (lekcije 29–33)

### 29. PowerShell here-stringovi: single vs double quotes

**Problem:** `@"..."@` interpretira `$` i `{}` kao PowerShell varijable — C# kod biva pokvaren.

**Rešenje:** `@'...'@` (single-quote) za C# kod koji sadrži `$` ili `{}`.

```powershell
# Pogrešno — $value se interpretira
[System.IO.File]::WriteAllText($path, @"
string x = "$value";
"@)

# Ispravno
[System.IO.File]::WriteAllText($path, @'
string x = "$value";
'@, [System.Text.UTF8Encoding]::new($false))
```

---

### 30. UTF-8 bez BOM za C# fajlove

**Problem:** PowerShell podrazumevani encoding dodaje BOM koji može izazvati probleme.

**Rešenje:**

```powershell
[System.IO.File]::WriteAllText($path, $content,
    [System.Text.UTF8Encoding]::new($false))
```

**Pravilo:** `.ps1` → UTF-8 **sa** BOM; `.cs`, `.json`, `.md`, `.xml` → UTF-8 **bez** BOM.

---

### 31. Jedan fajl = jedna klasa (Single Responsibility)

**Problem:** `SettingsManager.cs` sadržao i `UserSettings` i `SettingsManager` → CS0101 duplikat.

**Rešenje:** razdvojiti.

```
Settings/
  UserSettings.cs      → UserSettings klasa + Save() instancni metod
  SettingsManager.cs   → SettingsManager klasa (Load/Save statičke metode)
```

---

### 32. `SettingsWindow` konstruktor — parameterless

**Problem:** `StandardAddInServer` kreirao `new SettingsWindow(app)` ali klasa nema takav konstruktor.

**Rešenje:** `SettingsWindow` učitava podešavanja samostalno.

```csharp
// StandardAddInServer.cs
var win = new SettingsWindow();
new WindowInteropHelper(win).Owner = (IntPtr)_app.MainFrameHWND;
win.ShowDialog();

// SettingsWindow.xaml.cs
public SettingsWindow()
{
    InitializeComponent();
    _settings = SettingsManager.Load();
    LoadUIFromSettings();
}
```

---

### 33. netDxf NuGet warning NU1701 — TFM-conditional paket

**Problem:** `netDxf 3.0.1` nema native `netstandard2.1` asset. Kada se za oba TFM-a koristi isti paket, `netstandard2.1` grana pada na `net48` asset i dobija `NU1701`.

**Online NuGet provera 2026-12-06:** `netDxf 3.0.1` sadrži `net48` i `net6.0`; `netDxf.netstandard 3.0.1` sadrži `net471`, `net48`, `net6.0`, `net8.0` i `netstandard2.0`. Za `netstandard2.1` potrošač koristi se kompatibilan `netstandard2.0` asset iz `netDxf.netstandard` paketa.

**Rešenje:** Umesto ignorisanja ili `NoWarn`, izabrati pravi paket po TFM-u:

```xml
<ItemGroup Condition="'$(TargetFramework)' == 'net48'">
  <PackageReference Include="netDxf" Version="3.0.1" />
</ItemGroup>
<ItemGroup Condition="'$(TargetFramework)' == 'netstandard2.1'">
  <PackageReference Include="netDxf.netstandard" Version="3.0.1" />
</ItemGroup>
```

**Zašto:** ovo uklanja uzrok warning-a, ne samo njegov prikaz. Finalni all-TFM build u ovoj reviziji ima **0 warning-a i 0 grešaka**.

**Istorijska napomena:** Ranije pravilo „NU1701 je prihvatljiv, sakriti ga `NoWarn`" je zastarelo. Vidi i lekciju #136.

---

## DEO 5: Arhitektura i Deploy (lekcije 34–39)

### 34. Struktura projekta

```
Expert Export/
  src/
    MainAddIn/                     # Inventor Add-In entry point
      StandardAddInServer.cs       # IApplicationAddInServer implementacija
      ExportHelper.cs              # Export logika (SaveAs)
      ExpertExport.Inventor.addin  # manifest — MORA biti u Git-u (#108)
      InventorExport.AddIn.csproj
    Common/
      Core/                        # Shared library
        Settings/
          UserSettings.cs
          SettingsManager.cs
        Templates/
          FilenameTemplateEngine.cs
      UI/                          # WPF prozori
        Resources/
          DarkTheme.xaml
          InventorTheme.xaml
        Views/
          MainExportWindow.xaml/.cs
          SettingsWindow.xaml/.cs
    Features/
      ExportEngines/               # net48; netstandard2.1
  installer/
    ExpertExport.iss               # Inno Setup script
    output/                        # Build output (gitignored)
  lib/
    Autodesk.Inventor.Interop.dll  # lokalna Interop kopija za CI runner
  docs/
    README.md
    TOKENS.md
```

---

### 35. Deploy lokacija

`C:\ProgramData\Autodesk\ApplicationPlugins\ExpertExport\`

Sadrži:
- `InventorExport.AddIn.dll` (i sve zavisnosti iz publish foldera)
- `InventorExport.UI.dll` (WPF assembly)
- `InventorExport.Core.dll`
- `InventorExport.Engines.dll`
- **`ExpertExport.Inventor.addin`** — manifest

**🔴 ISPRAVLJENO:** starija verzija ove lekcije navodila je `Manifest.xml`. **Kanonski naziv je `.addin`** — dokazano radi na Inventor 2025/2026/2027. `Manifest.xml` je alternativni naziv koji neki izvori koriste, ali ga ne koristimo.

**Alternativa:** `%APPDATA%\Autodesk\ApplicationPlugins` (po korisniku) — takođe radi, ne zahteva admin prava.

---

### 36. Build komande

```powershell
# Inventor 2027+ (i 2025.5 / 2026.4)
dotnet publish src/MainAddIn/InventorExport.AddIn.csproj -c Release -f net10.0-windows

# Inventor 2025–2026
dotnet publish src/MainAddIn/InventorExport.AddIn.csproj -c Release -f net8.0-windows

# Inventor 2022–2024
dotnet publish src/MainAddIn/InventorExport.AddIn.csproj -c Release -f net48

# UI build (posebno, PRE AddIn publish-a)
dotnet build src/Common/UI/InventorExport.UI.csproj -c Release
```

**Pravila:** quality gate se radi preko solution rebuild-a i testova (`-t:Rebuild -p:NoIncremental=true`). Deploy paket se pravi preko `publish` samo za AddIn projekat, jer solution publish može da da NETSDK1005. Prvo se gradi UI, pa AddIn publish.

---

### 37. Logovanje

Svi logovi idu u `%TEMP%\ExpertExport_Export.log`. Format:

```
[27.11.2026 21:31:18] [UI] === EXPORT START ===
[27.11.2026 21:31:18] [UI] Exporting PDF -> .pdf
[27.11.2026 21:31:18] Exporting: D:\...\SC-001_A_2026-11-27.pdf
[27.11.2026 21:31:19] SUCCESS: OK: SC-001_A_2026-11-27.pdf (1271 KB)
[27.11.2026 21:31:19] [UI] PDF result: OK: SC-001_A_2026-11-27.pdf (1271 KB)
[27.11.2026 21:31:19] [UI] Final status: OK: 1 format(s)
[27.11.2026 21:31:19] [UI] === EXPORT END ===
```

**Dodatno:** `%TEMP%\{AddInName}_Activate.log` je ključni dijagnostički signal — ako ne postoji, Inventor uopšte nije pokušao učitavanje (problem u manifestu/putanji, ne u kodu).

---

### 38. Batch export — aktivacija dokumenata

**Problem:** Inventor exportuje samo **aktivni dokument**. Bez aktivacije izvozi se pogrešan fajl.

**Rešenje:** obavezno `d.Activate()` pre svakog export-a u batch modu.

```csharp
dynamic docs = _app.Documents;
for (int j = 1; j <= docs.Count; j++)   // 1-based indeksiranje! (#94)
{
    dynamic d = docs.Item(j);
    if (string.Equals(d.FullFileName, docItem.FullName, StringComparison.OrdinalIgnoreCase))
    {
        d.Activate();
        break;
    }
}

// Sada tek export
doc.SaveAs(outputPath, true);
```

---

### 39. `CancellationTokenSource` za prekidanje batch-a

```csharp
private CancellationTokenSource? _cts;

public void BatchExport(List<DocItem> documents, string[] formats)
{
    _cts = new CancellationTokenSource();
    try
    {
        foreach (var doc in documents)
        {
            if (_cts.IsCancellationRequested) break;

            doc.Status = "[~]";
            doc.StatusColor = "#FFA500";
            // Ažuriraj prikaz pre sledeće stavke; COM ostaje na STA niti.

            try
            {
                ActivateDocument(doc.FullName);
                string result = ExportMultiple(formats, doc.OutputFolder, doc.Template);
                doc.Status      = result.StartsWith("OK:") ? "[OK]" : "[X]";
                doc.StatusColor = result.StartsWith("OK:") ? "#00FF00" : "#FF4444";
            }
            catch (Exception ex)
            {
                doc.Status = "[X]";
                doc.StatusColor = "#FF4444";
                doc.ErrorMessage = ex.Message;
                Log("Batch item failed: " + ex.Message);
            }
        }
    }
    finally
    {
        ProgressBar.Value = 0;      // #86 — uvek resetovati UI stanje
        CancelBtn.Content = "Close";
    }
}
```

**Napomena:** metod **nije** `async Task` — Inventor COM je STA (#82).

---

## DEO 6: GitHub Actions CI/CD (lekcije 40–56)

### 40. GitHub Actions workflow YAML struktura

**Problem:** pogrešna YAML indentacija uzrokuje da `files:` parametar završi pod pogrešnim step-om.

**Rešenje:** YAML `|` (literal block scalar) za višelinijske vrednosti.

```yaml
- name: Create Release (on tag push)
  if: startsWith(github.ref, 'refs/tags/v')
  uses: softprops/action-gh-release@v3
  with:
    files: |
      src/MainAddIn/bin/Release/net8.0-windows/publish/*
      installer/output/*.exe
    generate_release_notes: true
    fail_on_unmatched_files: false
```

**Ključno:** indentacija konzistentna (2 razmaka). Nikada tabovi (#70). **`@v3`** — vidi #51.

---

### 41. `permissions: contents: write` za kreiranje release-a

**Problem:** `softprops/action-gh-release` vraća 403 Forbidden jer `GITHUB_TOKEN` nema dozvolu za pisanje.

**Rešenje:** na nivou workflow-a:

```yaml
permissions:
  contents: write
```

**Zašto:** podrazumevani `GITHUB_TOKEN` ima samo `read`. Za kreiranje release-a, tag-ova i upload asset-a potreban je `write`.

---

### 42. Tag caching — GitHub ne triggeruje ponovo isti tag

**Problem:** kada obrišeš i ponovo kreiraš tag sa istim imenom, GitHub Actions ga ne triggeruje.

**Rešenje:** uvek **NOVI** tag (`v0.1.0`, `v0.2.0`…), nikada recikliranje.

**Alternativa:** `workflow_dispatch` omogućava ručno pokretanje bez novog tag-a.

```yaml
on:
  workflow_dispatch:
  push:
    branches: [ main ]
    tags: [ 'v*' ]
```

---

### 43. Workflow koristi fajl sa tag commit-a, ne sa main-a

**Problem:** tag pokazuje na commit **bez** permissions ispravke → workflow pada sa 403.

**Rešenje:** tag mora pokazivati na commit koji **sadrži** ispravan workflow fajl.

**Pravilo:** prvo commit i push workflow ispravke, **pa tek onda** tag na HEAD.

```bash
git add .github/workflows/build.yml
git commit -m "fix: add permissions contents write"
git push origin main
git tag -a v0.1.0 -m "CI/CD fix"
git push origin v0.1.0
```

---

### 44. `gh workflow run` za ručno pokretanje

```bash
gh workflow run "Build and Release" --ref v0.1.0
```

**Uslov:** `workflow_dispatch` mora biti u workflow YAML-u.

---

### 45. GitHub Actions runner putanje

**Problem:** hardkodovane putanje (`C:\Users\runneradmin\...`) ne rade jer winget instalira na drugu lokaciju.

**Rešenje:** dinamičko pronalaženje sa output varijablom.

```yaml
- name: Find ISCC.exe
  id: find-iscc
  run: |
    $paths = @(
      "C:\Program Files (x86)\Inno Setup 6\ISCC.exe",
      "C:\Program Files\Inno Setup 6\ISCC.exe",
      "$env:LOCALAPPDATA\Programs\Inno Setup 6\ISCC.exe"
    )
    foreach ($p in $paths) {
      if (Test-Path $p) {
        echo "iscc_path=$p" >> $env:GITHUB_OUTPUT
        exit 0
      }
    }
  shell: pwsh

- name: Build Installer
  run: |
    & "${{ steps.find-iscc.outputs.iscc_path }}" installer\ExpertExport.iss
  shell: pwsh
```

**Ključno:** `echo "key=value" >> $env:GITHUB_OUTPUT` je način komunikacije između step-ova.

---

### 46. winget instalacija na GitHub runner-u

**Problem:** runner nema Inno Setup instaliran.

```yaml
- name: Install Inno Setup
  run: winget install -e --id JRSoftware.InnoSetup --accept-package-agreements --accept-source-agreements
```

**Napomena:** oba `--accept-*` flag-a su obavezna za neinteraktivnu instalaciju.

---

### 47. Inno Setup `.iss` struktura

**🔴 ISPRAVLJENO (online provera 2026-12-01):**

**Problem:** dokument je tvrdio da je `ArchitecturesInstallIn64BitMode` „zastarela i uklonjena u 6.7+". **To je netačno.**

**Istina:**
- **`ArchitecturesInstallIn64BitMode` je PRAVO ime direktive** — i **nije uklonjena**, nego **proširena** u 6.3+ sa šest novih identifikatora arhitekture (`x64compatible` itd.)
- **`ArchitecturesInstallModeIn64Mode` NE POSTOJI** — to je izobličeno ime koje je izazivalo „unknown directive"
- `ArchitecturesAllowed=x64compatible` je korišćena vrednost za 64-bit instalaciju

**Druga ispravka:** add-in ide u `ApplicationPlugins` pod **ProgramData**, ne u Program Files. Ispravan konstant je **`{commonappdata}`**, ne `{autopf}`.

```ini
[Setup]
AppId={{A1B2C3D4-E5F6-7890-ABCD-EF1234567890}
AppName={#MyAppName}
DefaultDirName={commonappdata}\Autodesk\ApplicationPlugins\ExpertExport
PrivilegesRequired=admin
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
WizardStyle=modern
```

**Ključne direktive:**
- `AppId` — GUID, **jedinstven po instalaciji** (#90); placeholder iz tutorijala zameniti pravim
- `DefaultDirName={commonappdata}\...` — ProgramData, gde Inventor čita add-in-e
- `PrivilegesRequired=admin` — za pisanje u ProgramData
- `ArchitecturesAllowed=x64compatible` — dozvoljene kompatibilne 64-bit arhitekture
- `ArchitecturesInstallIn64BitMode=x64compatible` — nameće 64-bit install režim
- `SetupArchitecture=x64` — **nije podržan** u instaliranoj Inno Setup 6.7.3 verziji

**Izvor:** jrsoftware.org Inno Setup 6 Revision History.

---

### 48. Inno Setup `[Files]` sekcija

**Problem:** kako uključiti sve fajlove iz publish foldera.

**Rešenje:** wildcard sa `recursesubdirs` flag-om.

```ini
[Files]
Source: "..\src\MainAddIn\bin\Release\net8.0-windows\publish\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs
```

**⚠ Napomena o generisanju:** putanja **mora biti u jednom redu**. U starijoj verziji dokumenta `\n` iz `Release\net8.0-windows` bio je interpretiran kao prelom reda, pa je primer bio nevalidan. Kada se dokumentacija generiše iz PowerShell-a, koristiti **single-quote** here-string `@'...'@` i posle generisanja proveriti `Select-String 'et8.0-windows'`.

**Flag-ovi:**
- `ignoreversion` — uvek prepisuje fajlove
- `recursesubdirs` — kopira i podfoldere
- `createallsubdirs` — kreira sve potrebne foldere

---

### 49. Inno Setup `[Code]` sekcija za post-install poruku

```pascal
[Code]
procedure CurStepChanged(CurStep: TSetupStep);
begin
  if CurStep = ssPostInstall then
  begin
    MsgBox('Expert Export installed successfully!' + #13#10 +
           'Please restart Autodesk Inventor to use the add-in.',
           mbInformation, MB_OK);
  end;
end;
```

**Ključno:** `ssPostInstall` se triggeruje nakon kopiranja svih fajlova. `#13#10` je newline u Pascal-u.

---

### 50. Artifact vs Release asset

| | Artifact | Release asset |
|---|---|---|
| Akcija | `actions/upload-artifact@v4` | `softprops/action-gh-release@v3` |
| Trajanje | privremeno (30 dana) | trajno, vezano za tag |
| Namena | debug i brzo preuzimanje | distribucija korisnicima |

**Preporuka:** upload-ovati **oboje**.

```yaml
- name: Upload build artifacts
  uses: actions/upload-artifact@v4
  with:
    name: ExpertExport-Release
    path: src/MainAddIn/bin/Release/net8.0-windows/publish/
    retention-days: 30

- name: Create Release (on tag push)
  if: startsWith(github.ref, 'refs/tags/v')
  uses: softprops/action-gh-release@v3
  with:
    files: |
      src/MainAddIn/bin/Release/net8.0-windows/publish/*
      installer/output/*.exe
    generate_release_notes: true
    fail_on_unmatched_files: false
```

---

### 51. `softprops/action-gh-release` — verzija v3

**🔴 ISPRAVLJENO (online provera 2026-12-01):**

**Stara tvrdnja:** „@v2 ima race condition, koristiti @v1 koji je stabilniji."

**Zašto je to danas aktivno štetno:**
- `v2.6.2` je poslednji v2 i **nije održavan**
- **Node 20 je penzionisan** i uklonjen sa GitHub runner-a 2026-09-23
- **v1 i v2 rade na mrtvom Node runtime-u** → release korak ne radi ili ne uploaduje

**Rešenje:** **`softprops/action-gh-release@v3`** — v3 je aktuelni major i radi na Node 24.

```yaml
uses: softprops/action-gh-release@v3
```

**Dodatno:** `fail_on_unmatched_files: false` sprečava pad ako neki fajl ne postoji.

**Lekcija o lekciji:** anegdota iz jedne sesije („v1 je stabilniji") bila je pretvorena u trajno pravilo. Verzije spoljnih akcija **proveriti online** pre nego što se upišu kao pravilo.

---

### 52. PowerShell u YAML-u

```yaml
- name: Verify Interop DLL
  run: |
    if (-not (Test-Path 'lib/Autodesk.Inventor.Interop.dll')) { throw 'Interop DLL not found' }
    Write-Host "Found: $((Get-Item 'lib/Autodesk.Inventor.Interop.dll').Length) bytes"
  shell: pwsh
```

**Ključno:** `$((...))` je PowerShell sub-expression unutar stringa. U YAML `|` bloku **ne treba** escape-ovati `$`.

---

### 53. GitHub Actions `if:` uslovi

```yaml
- name: Create Release (on tag push)
  if: startsWith(github.ref, 'refs/tags/v')
```

**`github.ref` vrednosti:**
- Push na branch: `refs/heads/main`
- Push tag-a: `refs/tags/v0.1.0`
- Pull request: `refs/pull/1/merge`

---

### 54. GitHub Actions `env:` za secrets

```yaml
env:
  GITHUB_TOKEN: ${{ secrets.GITHUB_TOKEN }}
```

**Ključno:** `GITHUB_TOKEN` je automatski dostupan — ne treba ga ručno dodavati u Secrets. Ali `permissions: contents: write` **mora** biti eksplicitno postavljen (#41).

---

### 55. Dinamička verzija instalera iz tag-a

**Problem:** `.iss` fajl ima hardkodovanu verziju.

**Rešenje:** `#ifndef` podrazumevano + proslediti verziju iz tag-a.

```ini
; .iss fajl
#ifndef MyAppVersion
#define MyAppVersion "0.0.0"
#endif
```

```yaml
- name: Build Installer
  run: |
    $tag = $env:GITHUB_REF -replace 'refs/tags/', ''
    & "${{ steps.find-iscc.outputs.iscc_path }}" /DMyAppVersion=$tag installer\ExpertExport.iss
  shell: pwsh
```

**Rezultat:** `ExpertExport-Setup-v0.1.0.exe` umesto hardkodovane verzije.

---

### 56. `.gitignore` za installer output

**Problem:** installer `.exe` fajlovi commitovani u repo (3.4 MB nepotrebno).

```gitignore
installer/output/
*.exe
```

**Važno:** ako su fajlovi već commitovani, mora `git rm --cached`:

```bash
git rm --cached -r installer/output/
git commit -m "chore: remove installer from tracking"
```

---

## DEO 7: Verzionisanje (SemVer)

### 57. SemVer — počinjemo od 0.0.0, ne od 1.0.0

**Pravilo:** proizvod koji još nije na tržištu koristi `0.x.x`. Tek prvi stabilni release za korisnike postaje `1.0.0`.

**Struktura `MAJOR.MINOR.PATCH`:**
- **MAJOR** — breaking changes; proizvod je na tržištu
- **MINOR** — nove funkcionalnosti (backward compatible)
- **PATCH** — bug fix-ovi

**Faze razvoja:**

```
0.0.0   Initial development
0.1.0   Prvi MVP sa osnovnim funkcionalnostima
0.2.0   Nove funkcionalnosti (batch, templates)
0.3.0   CI/CD pipeline, installer
0.4.0   Batch filteri, responsive UI
...
1.0.0   PRVI STABILNI RELEASE ZA TRŽIŠTE
1.1.0   Nove funkcionalnosti nakon launch-a
1.1.1   Bug fix nakon launch-a
2.0.0   Breaking changes (nova verzija proizvoda)
```

**Naš projekat:** sve verzije do sada (v1.0.0 → v1.1.0) su trebale biti `0.x.x` jer proizvod nije na tržištu. Greška je napravljena na početku.

**Za ubuduće:** `0.x.x` dok je proizvod u razvoju · `1.0.0` tek za prve korisnike · tag-ovi su immutable — postojeće ne možemo menjati, ali možemo pravilno verzionisati od sada.

**⚠ Razdvajanje verzija:** SemVer `0.x.x` odnosi se na **proizvod (build)**. Dokument specifikacije ima svoju liniju (npr. 3.6.0). Nikada ih ne mešati.

---

### 58. Tag-ovi su immutable — ne recikliraj ime

**Pravilo:** jednom kreiran tag se nikada ne briše i ne reciklira. Ako treba ispravka, koristi NOVU verziju.

**Zašto:**
- GitHub Actions cache-uje tag-ove
- Drugi developeri mogu već imati pull-ovan tag
- Release-ovi vezani za tag postaju neispravni ako se tag obriše

```
ISPRAVNO:
v0.1.0  MVP
v0.1.1  Bug fix u MVP
v0.2.0  Novi feature
v0.2.1  Bug fix u novom feature-u
v1.0.0  PRVI STABILNI RELEASE

POGREŠNO:
v1.0.0  Kreiran
v1.0.0  Obrisan i ponovo kreiran (NE RADI!)
v1.0.0  Opet obrisan i ponovo kreiran (NE RADI!)
```

---

### 59. Changelog za svaku verziju

**Pravilo:** svaka verzija mora imati jasno definisane promene.

```markdown
## [0.2.0] - 2026-11-28

### Added
- Batch document type filters (Part, Assembly, Drawing, Presentation)
- Select All / Clear buttons
- Auto-refresh document list on filter change

### Fixed
- Progress bar now updates in real-time
- Cancel button responds immediately

### Changed
- Export All respects active filters
```

**Alati:** `git log --oneline` · `gh release view vX.Y.Z` · `generate_release_notes: true` u workflow-u automatski generiše notes.

---

## DEO 8: Rezime CI/CD pipeline-a

**Kompletan životni ciklus:**

```
1. Developer radi lokalno
   ↓
2. git commit + git push origin main
   ↓
3. GitHub Actions automatski pokreće workflow
   ↓
4. Checkout → .NET Setup → Restore → Build → Inno Setup → Upload artifacts
   ↓
5. Ako je tag push (v*): Create Release sa asset-ima
   ↓
6. Release dostupan na GitHub Releases stranici
```

**Komande za svakodnevni rad:**

```bash
# Push koda (trigger-uje build, NE release)
git add .
git commit -m "feat: ..."
git push origin main

# Novi release (trigger-uje build + release)
git tag -a v0.2.0 -m "..."
git push origin v0.2.0

# Ručno pokretanje (bez tag-a)
gh workflow run "Build and Release" --ref main

# Provera statusa
gh run list --limit 5
gh run view <run-id>

# Preuzimanje artifact-a
gh run download <run-id> --name ExpertExport-Release
```

---

## DEO 9: Git workflow i GitHub CLI

### 60. Conventional Commits format

**Problem:** nejasne commit poruke otežavaju čitanje istorije i automatsko generisanje changelog-a.

**Rešenje:** format `type: description`.

```
feat: Add batch document type filters
fix: Correct HintPath for Interop DLL
docs: Update Lekcije.md with CI/CD lessons
refactor: Extract ShouldIncludeType method
chore: Update .gitignore for installer output
```

| Tip | Značenje | SemVer efekat |
|---|---|---|
| `feat` | Nova funkcionalnost | MINOR |
| `fix` | Ispravka greške | PATCH |
| `docs` | Promene u dokumentaciji | — |
| `refactor` | Refaktorisanje bez promene ponašanja | — |
| `chore` | Održavanje, build, dependencies | — |
| `BREAKING CHANGE` u footer-u | Prelomna izmena | MAJOR |

**Zašto:** `generate_release_notes: true` automatski grupiše commit-ove po tipu.

---

### 61. Annotated vs lightweight tag-ovi

**Problem:** `git tag v0.1.0` kreira lightweight tag bez metapodataka.

**Rešenje:** uvek annotated sa `-a`.

```bash
# Loše — lightweight
git tag v0.1.0

# Dobro — annotated
git tag -a v0.1.0 -m "Expert Export v0.1.0 - Initial development release"
```

| | Lightweight | Annotated |
|---|---|---|
| Sadržaj | Samo pointer na commit | Pun Git objekat |
| Poruka / autor / datum | ❌ | ✅ |
| GPG potpis | ❌ | ✅ moguć |
| GitHub Release notes | Ne prikazuje | Prikazuje |

---

### 62. GitHub CLI (`gh`) — autentifikacija i osnovne komande

**Problem:** Git push traži lozinku — GitHub ne podržava password auth od 2021.

**Rešenje:** `gh auth login` ili Personal Access Token.

```bash
# Autentifikacija
gh auth login
# Izaberi: GitHub.com → HTTPS → Login with a web browser

# Provera statusa
gh auth status

# Osnovne komande
gh repo view iddj27510/ExpertExport --json name,visibility,url
gh release list --limit 5
gh release view v0.1.0 --json assets
gh run list --limit 5
gh workflow run "Build and Release" --ref v0.1.0
```

**Zašto `gh`:** brže od web UI-ja, skriptabilno, radi sa privatnim repo-ovima.

---

### 63. Personal Access Token (PAT) — kada `gh` ne radi

**Problem:** `gh` nije dostupan ili je potrebna automatizacija.

**Rešenje:** PAT sa `repo` scope-om.

1. GitHub → Settings → Developer settings → Personal access tokens
2. Generate new token (classic)
3. Scopes: `repo` (Full control of private repositories)
4. Kopirati token — **pokazuje se SAMO JEDNOM**
5. Git traži password → nalepi token

**Alternativa:** GitHub CLI automatski čuva token u Windows Credential Manager.

---

### 64. `git rm --cached` — uklanjanje commitovanog fajla

**Problem:** fajl je commitovan, ali treba da bude ignorisan (npr. installer `.exe`).

**Rešenje:** `git rm --cached` uklanja iz tracking-a, čuva lokalnu kopiju.

```bash
# Pojedinačan fajl
git rm --cached installer/output/ExpertExport-Setup-1.0.4.exe
git commit -m "chore: remove installer from tracking"

# Ceo folder
git rm --cached -r installer/output/
```

| Komanda | Git | Disk |
|---|---|---|
| `git rm` | briše | briše |
| `git rm --cached` | briše | **čuva** |
| `git rm --cached -r` | briše rekurzivno | čuva |

---

### 65. Tagovi su immutable — ne reciklirati ime

**Pravilo:** jednom kreiran tag se nikada ne briše i ne reciklira. Ako treba ispravka, koristi se nova verzija.

**Zašto:** GitHub Actions kešira tagove, drugi developeri mogu da imaju pull-ovan tag, a release vezan za tag postaje neispravan ako se tag obriše ili premesti.

**Istorijska napomena:** rani privatni repo je imao resetovanje tagova zbog pogrešnog verzionisanja. To je bila greška, ne preporučeni postupak. Za budućnost važi #58.

## DEO 10: Markdown i dokumentacija

### 66. PowerShell here-stringovi NE smeju sadržati fenced code blokove

**Problem:** `@'...'@` sa fenced blokovima unutar se renderuje kao zasebni blokovi u chat interfejsu — korisnik ne može da kopira kao celinu.

**Rešenje:** u here-stringovima koristiti **indentirane blokove (4 razmaka)**.

```powershell
# LOŠE — fenced blokovi se lome
[System.IO.File]::WriteAllText($path, @'
## Primer
~~~csharp
doc.SaveAs(outPath, true);
~~~
'@)

# DOBRO — indentirani blokovi
[System.IO.File]::WriteAllText($path, @'
Primer
    doc.SaveAs(outPath, true);
'@)
```

**Pravilo:** kada pišeš dokumentaciju kroz PowerShell, izbegavaj fenced blokove unutar here-stringova.

---

### 67. Markdown fenced code blokovi — jezička anotacija

**Problem:** bez jezičke anotacije syntax highlighting ne radi.

**Rešenje:** uvek dodaj jezik nakon otvarajućih backtick-ova: `csharp`, `powershell`, `yaml`, `xml`, `ini`, `pascal`, `bash`, `json`, `markdown`, `text`.

**Inno Setup:** `ini` za `.iss` fajlove, `pascal` za `[Code]` sekciju.

---

### 68. Specijalni karakteri u here-stringovima

**Problem:** `$`, backtick i `@` mogu izazvati neočekivano ponašanje.

**Rešenje:** single-quote here-string `@'...'@` tretira SVE kao literalni tekst.

```powershell
# Single-quote: sve je literalno
@'
$variable je tekst, ne varijabla
`backtick` je tekst
"@ nije marker
'@

# Double-quote: interpretira $ i backtick
@"
$variable je varijabla
"@
```

**Pravilo:** za kod u dokumentaciji — UVEK single-quote.

**⚠ Dodatak (iz master §12.7):** putanje sa `\n`, `\r`, `\t` (npr. `Release\net8.0-windows`) mogu biti interpretirane kao escape sekvence i prelomiti red. Posle generisanja dokumenta obavezno `Select-String 'et8.0-windows'` kao provera.

---

### 69. Dvostruki navodnici u XML `Condition` atributima

**Problem:** regex zamena u `.csproj` generiše `Condition=""'...'"` umesto `Condition="'...'"`.

**Rešenje:** `[xml]` parser umesto regex-a.

```powershell
# LOŠE — regex sa escape problemima
$content = $content -replace '(</Project>)', "`n<PropertyGroup Condition=""'`$(Configuration)'`">..."

# DOBRO — XML API
$xml = [xml](Get-Content $path)
$group = $xml.CreateElement("PropertyGroup")
$group.SetAttribute("Condition", "'`$(Configuration)|`$(Platform)' == 'Release|AnyCPU'")
$xml.Project.AppendChild($group)
$xml.Save($path)
```

**Zašto:** XML parser automatski escape-uje navodnike ispravno.

**⚠ Napomena:** ovo je izuzetak od zabrane „nikad regex nad `.csproj`" — koristi se XML API, ne regex. Za sve ostale izmene `.csproj` prepisati ceo fajl.

---

### 70. YAML indentacija — razmaci, ne tabovi

**Problem:** YAML ne dozvoljava tabove → `error: found character that cannot start any token`.

**Rešenje:** uvek 2 razmaka.

```yaml
# LOŠE — tabovi (→ označava tab)
jobs:
→→build:
→→→→runs-on: windows-latest

# DOBRO — razmaci
jobs:
  build:
    runs-on: windows-latest
```

**Provera:** `yamllint` ili GitHub Actions validator.

---

## DEO 11: .NET Framework i NuGet

### 71. Ciljni okviri — usklađeno sa master §2.3

**Problem:** WPF zahteva `net8.0-windows`, ali shared library može biti portabilna. Stara verzija ove lekcije preporučivala je `netstandard2.0` za sve shared biblioteke.

**🔴 ISPRAVLJENO — kanonska odluka (master §2.3, potvrđeno online):**

| Projekat | Ciljni okviri |
|---|---|
| Core | `net48; net8.0-windows; net10.0-windows` |
| UI | `net48; net8.0-windows; net10.0-windows` + `<UseWPF>true</UseWPF>` |
| **Engines** | **`net48; netstandard2.1`** |
| AddIn | `net48; net8.0-windows; net10.0-windows` |

```xml
<TargetFrameworks>net48;netstandard2.1</TargetFrameworks>
```

**Ključna činjenica:** **.NET Standard 2.1 NIJE podržan u .NET Framework 4.8** (potvrđeno u Microsoft dokumentaciji). Zato `net48` grana postoji **obavezno** — inače net48 potrošač ne može da referencira biblioteku.

**Pravila:**
- WPF projekti → `netX.0-windows` (Windows-specific)
- AddIn projekti → prate domaćina (Inventor verziju)
- Engines → `net48; netstandard2.1`, bez Inventor reference

**Stara tvrdnja „netstandard2.1 je kompatibilan sa net48 4.8+" je netačna i uklonjena.**

---

### 72. NuGet warning NU1701 — proveriti asset, ne sakrivati poruku

**Problem:** Warning je tumačen kao sopstvena mana netDxf paketa, pa je rešenje bilo `NoWarn`.

**Rešenje:** Pregledati stvarne asset-e paketa i izabrati odgovarajuću NuGet referencu po TFM-u. Za netDxf 3.0.1 kanonski izbor je `netDxf` za `net48` i `netDxf.netstandard` za `netstandard2.1` potrošač. Precizirano online 2026-12-06: `netDxf.netstandard` ne ima `netstandard2.1` folder, već kompatibilan `netstandard2.0` asset.

**Zašto:** ispravan asset daje i čist build i jasniju zavisnost. `NoWarn` ne popravlja neusklađenost između paketa i runtime-a.

**Pravilo:** warning prvo razumeti, zatvoriti uzrok, i tek onda prihvatiti ako postoji dokumentovan izuzetak. Vidi #33 i #136.

---

### 73. Release vs Debug konfiguracija u `.csproj`

**Problem:** Release build ne radi jer konfiguracija nije definisana.

**Rešenje:** `<PropertyGroup>` sa `Condition`.

```xml
<PropertyGroup Condition="'$(Configuration)|$(Platform)' == 'Release|AnyCPU'">
  <Optimize>true</Optimize>
  <OutputPath>bin\Release\</OutputPath>
  <DefineConstants>TRACE</DefineConstants>
  <DebugType>pdbonly</DebugType>
  <DebugSymbols>true</DebugSymbols>
</PropertyGroup>
```

| `DebugType` | Značenje |
|---|---|
| `full` | Debug, sa PDB |
| `pdbonly` | Release, samo PDB (za stack trace) |
| `none` | Bez PDB (najmanji output) |

---

### 74. `AssemblyInfo.cs` — automatsko generisanje

**Problem:** ručno napisan `AssemblyInfo.cs` konfliktuje sa automatski generisanim → CS0579.

**Rešenje:** ukloniti ručni fajl, koristiti `<GenerateAssemblyInfo>true</GenerateAssemblyInfo>`.

```xml
<PropertyGroup>
  <GenerateAssemblyInfo>true</GenerateAssemblyInfo>
  <AssemblyVersion>0.4.0.0</AssemblyVersion>
  <FileVersion>0.4.0.0</FileVersion>
  <Version>0.4.0</Version>
</PropertyGroup>
```

**Pravilo:** jedan fajl = jedna klasa. Default template fajlovi (`Class1.cs`, `AssemblyInfo.cs`) se brišu.

---

### 75. `HintPath` — relativna putanja do lokalne DLL

**Problem:** reference na DLL van NuGet-a zahtevaju ispravnu relativnu putanju.

**Rešenje:** `<HintPath>` je relativan na **`.csproj` fajl**, ne na root projekta.

```xml
<!-- .csproj je u src/MainAddIn/ -->
<!-- DLL je u lib/ -->
<!-- Relativna putanja: ../../lib/ -->
<Reference Include="Autodesk.Inventor.Interop">
  <HintPath>..\..\lib\Autodesk.Inventor.Interop.dll</HintPath>
  <Private>True</Private>
  <SpecificVersion>False</SpecificVersion>
</Reference>
```

- `Private True` — kopira DLL u output folder
- `SpecificVersion False` — ne proverava tačnu verziju

**🔬 Empirijski 2026-12-01: Interop NIJE u GAC-u; postoji u oba `Bin` foldera. `Private=False` bi slomio učitavanje → zadržati `Private=True` za build, isključiti DLL iz installera. Otvoreno pitanje (master §0.4, §29.5):** dokument kaže „Autodesk SDK nikada redistribuirano", ali `Private=True` kopira Interop u publish i installer ga distribuira. To je moguć EULA problem. Master §2.2 navodi `Private=False`. **Sukob nije rešen — traži odluku vlasnika.**

---

## DEO 12: Autodesk Add-In specifičnosti

### 76. `ApplicationPlugins` folder — deployment konvencija

**Problem:** Inventor ne prepoznaje add-in ako nije u pravom folderu.

**Rešenje:** `C:\ProgramData\Autodesk\ApplicationPlugins\<AddInName>\`

```
C:\ProgramData\Autodesk\ApplicationPlugins\ExpertExport\
  ├── InventorExport.AddIn.dll
  ├── InventorExport.UI.dll
  ├── InventorExport.Core.dll
  ├── InventorExport.Engines.dll
  ├── netDxf.dll
  ├── PDFsharp.dll
  ├── ... (sve zavisnosti iz publish-a)
  └── ExpertExport.Inventor.addin        ← manifest
```

- **ProgramData:** zahteva admin prava za pisanje
- **Alternativa:** `%APPDATA%\Autodesk\ApplicationPlugins` (po korisniku) — takođe radi, ne zahteva admin
- **Inno Setup konstant:** `{commonappdata}` — **ne `{autopf}`** (to rešava u Program Files, gde Inventor ne čita)

**Empirijski:** Registry i COM registracija **nisu obavezni** za Inventor 2025+.

---

### 77. Manifest `.addin` fajl format (ISPRAVLJENO)

**Problem:** add-in se ne pojavljuje u ribbon-u.

**🔴 Stara verzija ove lekcije sadržala je netačan primer** sa `<FullClassName>`, `<LoadReasons>` i `<CodeBase>` — što je direktno protivrečilo lekcijama #101 i #108.

**Ispravan legacy format:**

```xml
<?xml version="1.0" encoding="utf-8"?>
<Addin Type="Standard">
  <ClassId>{8F3C1A24-6B7E-4D19-9C0A-2E5F7B1D4A11}</ClassId>
  <ClientId>{8F3C1A24-6B7E-4D19-9C0A-2E5F7B1D4A11}</ClientId>
  <DisplayName Language="1033">Expert Export</DisplayName>
  <Description>Batch export with verification and auto-fix.</Description>
  <Assembly>InventorExport.AddIn.dll</Assembly>
  <SupportedSoftwareVersionGreaterThan>28..</SupportedSoftwareVersionGreaterThan>
  <LoadAutomatically>0</LoadAutomatically>
  <LoadOnStartUp>1</LoadOnStartUp>
  <LoadBehavior>0</LoadBehavior>
  <UserUnloadable>1</UserUnloadable>
  <Hidden>0</Hidden>
</Addin>
```

**Uklonjeno iz starog primera:** `Version="1.0"` atribut · `<LoadReasons>` blok · `<Assembly><CodeBase>` ugnježdenje · `<FullClassName>`.

**GUID:** generisati u Visual Studio ili `New-Guid` u PowerShell-u. Mora biti **sa zagradama**.

**Encoding:** UTF-8 **bez BOM**.

---

### 78. Ribbon kreiranje — tab, panel, button

**Problem:** dugmad se ne pojavljuju u Inventor ribbon-u.

**Rešenje:** kreirati preko `CommandManager` u `Activate()`.

```csharp
CommandManager cm = _app.CommandManager;
ControlDefinitions cds = cm.ControlDefinitions;

// Tab — po okruženju, unikatan GUID i InternalName
Tab tab = cm.RibbonTabPanels.Add("ExpertExportTab_Part", "Expert Export", Guid.NewGuid());

// Panel
Panel panel = tab.RibbonTabPanels.Add("MainPanel", "Export", Guid.NewGuid());

// Button — kreira se JEDNOM, dodaje u svaki panel
ButtonDefinition exportBtn = cds.AddButtonDefinition(
    "Run Export", "ExpertExport_RunBtn",
    CommandTypesEnum.kShapeBasedCommandType, Guid.NewGuid());
```

**Ključno:**
- Tabovi po okruženju: `Ribbons["Part"]`, `["Assembly"]`, `["Drawing"]`, `["Presentation"]`
- `"Unknown"` ribbon **ne postoji**; Home/Start ekran ne prima prilagođene tabove
- Deljenje GUID-a između tabova = odbijanje
- `OnExecute` se prvo testira sa `MessageBox.Show(...)` kao dokazom lanca

---

### 79. Interop DLL — GAC vs lokalna kopija

Problem: `Autodesk.Inventor.Interop.dll` NIJE u GAC-u — empirijski potvrđeno 2026-12-01 (vidi #75). CI runner nema Inventor instaliran, pa referenca na GAC ne radi ni lokalno ni u CI.

**Rešenje:** kopirati DLL u `lib/` i referencirati lokalno.

```powershell
# Kopiraj iz Inventor instalacije
Copy-Item "C:\Program Files\Autodesk\Inventor 2027\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll" "lib\"
```

**⚠ Dve moguće putanje (master §12.6, provera #2):**
- `...\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll` (primarno)
- `...\Bin\Autodesk.Inventor.Interop.dll` (alternativno)

🔬 Empirijski 2026-12-01 (master §12.6, provera #2): za Inventor 2027 postoje OBE putanje. `HintPath` može koristiti bilo koju; primarna je `Bin\Public Assemblies`. Pošto Interop nije u GAC-u, `Private=True` je obavezan za build — ali DLL treba isključiti iz installera (vidi #75).

**Zašto lokalna kopija:** CI runner nema Inventor instaliran, pa ne može da nađe GAC reference.

---

### 80. `Inventor.ActiveDocument` — nullable u `dynamic`

**Problem:** `_app.ActiveDocument` može biti `null` ako nema otvorenog dokumenta.

**Rešenje:** null-check pre korišćenja.

```csharp
dynamic doc = _app.ActiveDocument;
if (doc == null)
{
    StatusText.Text = "No active document";
    return;
}
```

**Zašto:** `dynamic` ne proverava null na compile-time → runtime exception.

---

## DEO 13: Threading i performanse

### 81. UI thread blokacija tokom batch operacija

**Pravilo:** detaljno rešenje je u #27 i #146. Ova lekcija je zadržana samo kao referenca: UI se ažurira između stavki, a COM pozivi ostaju na STA niti.

**⚠ Ne koristiti `Task.Run`** za Inventor COM — vidi #82.

### 82. COM interop — single-threaded apartment (STA)

**Problem:** Inventor COM objekti zahtevaju STA thread.

**Rešenje:** WPF UI thread je već STA — ne koristiti `Task.Run` za COM pozive.

```csharp
// LOŠE — COM na MTA thread-u
await Task.Run(() => doc.SaveAs(path, true));

// DOBRO — COM na STA thread-u (UI thread)
Dispatcher.Invoke(() => doc.SaveAs(path, true));
```

**Zašto:** Inventor COM je `ApartmentState.STA`. Cross-thread COM pozivi failuju.

**Posledica:** batch metod **nije** `async Task`. Responsivnost se postiže dispatcher pozivima, ne thread pool-om.

---

### 83. Reflection performance — keširaj `MethodInfo`

**Problem:** `Type.GetType()` i `GetMethod()` u petlji su spori.

**Rešenje:** keširati jednom, pozivati u petlji.

```csharp
// LOŠE — reflection u petlji
foreach (var fmt in formats)
{
    Type t = Type.GetType("...");        // svaki put
    MethodInfo m = t.GetMethod("...");   // svaki put
    m.Invoke(...);
}

// DOBRO — keširano
Type t = Type.GetType("...");
MethodInfo m = t.GetMethod("...");
foreach (var fmt in formats)
{
    m.Invoke(...);   // samo poziv
}
```

**Mere:** reflection poziv ~100 ns, `Type.GetType` ~1 μs. Za 1000 dokumenata: 1 ms vs 100 ms.

---

## DEO 14: Debug i troubleshooting

### 84. Logovanje u `%TEMP%` — bez debuggera

**Problem:** Inventor add-in se ne može lako debug-ovati (COM host).

**Rešenje:** tekstualni log u `%TEMP%\ExpertExport_Export.log`.

```csharp
private void Log(string message)
{
    try
    {
        string lp = System.IO.Path.Combine(
            System.IO.Path.GetTempPath(), "ExpertExport_Export.log");
        System.IO.File.AppendAllText(lp,
            "[" + DateTime.Now + "] " + message + Environment.NewLine);
    }
    catch (Exception ex)
    {
        System.Diagnostics.Debug.WriteLine("Log write failed: " + ex.Message);
    }
}
```

**⚠ Ispravka:** koristi `Environment.NewLine`, **ne** literal `"\r\n"` — u dokumentaciji generisanoj kroz PowerShell taj literal je bio prelomljen i primer je bio sintaksno nevalidan (master §12.7).

**Pravila:**
- Loguj SVE korake: START, svaki format, svaki dokument, END
- `try/catch` oko logovanja (disk full, permissions)
- Korisnik otvara log u Notepad++ ili VS Code

**Dodatno:** `%TEMP%\{AddInName}_Activate.log` je ključni dijagnostički signal — ako **ne postoji**, Inventor uopšte nije pokušao učitavanje (problem u manifestu/putanji, ne u kodu).

---

### 85. Debug mode za copy-paste poruka

**Problem:** `MessageBox.Show()` blokira i ne može se kopirati.

**Rešenje:** u debug modu `Debug.WriteLine()` ili log fajl.

```csharp
#if DEBUG
    System.Diagnostics.Debug.WriteLine("Export result: " + result);
#endif
    Log("Export result: " + result);
```

**Pravilo:** korisnik preferira debug mode za lakše kopiranje — MsgBox nije pogodan za workflow.

---

### 86. Zombie state — prozor ostaje otvoren posle cancel

**Problem:** Cancel prekida batch, ali prozor ostaje „visi" sa disabled dugmadima.

**Rešenje:** uvek resetovati UI stanje u `finally`.

```csharp
try
{
    // batch rad
}
finally
{
    ExportBtn.IsEnabled    = true;
    ExportAllBtn.IsEnabled = true;
    CancelBtn.Content      = "Close";
    ProgressBar.Value      = 0;
}
```

**Pravilo:** `finally` garantuje cleanup čak i ako exception nastane.

**Proširenje (EE §24.5):** isto važi za `_inventorApp.ScreenUpdating` — ako se ne vrati na `true` u `finally`, Inventor ostaje sa zamrznutim prikazom.

---

### 87. ESC key za zatvaranje prozora

**Problem:** Inventor modalni dijalozi ne reaguju na ESC.

**Rešenje:** override `OnKeyDown`.

```csharp
protected override void OnKeyDown(System.Windows.Input.KeyEventArgs e)
{
    if (e.Key == Key.Escape)
    {
        if (_cts != null && !_cts.IsCancellationRequested) _cts.Cancel();
        else Close();
        e.Handled = true;
        return;
    }
    base.OnKeyDown(e);
}
```

**Zašto:** WPF ne mapira ESC na `Close` po default-u za custom prozore.

---

### 88. `ShowInTaskbar = False` — Inventor dijalozi

**Problem:** add-in prozor stvara zaseban taskbar entry — zbunjuje korisnika.

**Rešenje:** `ShowInTaskbar="False"` i `WindowStartupLocation="CenterOwner"`.

```xml
<Window ShowInTaskbar="False"
        WindowStartupLocation="CenterOwner"
        ResizeMode="NoResize">
```

**Pravilo:** Inventor add-in dijalozi se ponašaju kao child prozori, ne kao nezavisne aplikacije. Vlasnik prozora se postavlja preko `new WindowInteropHelper(win).Owner = (IntPtr)_app.MainFrameHWND;`.

---

## DEO 15: Bezbednost i kvalitet

### 89. `.gitignore` — šta NIKADA ne commitovati

**Pravilo:** build output, secrets, IDE fajlovi, lokalni logovi.

```gitignore
# Build output
bin/
obj/
publish/
installer/output/
*.exe

# IDE
.vs/
*.user
*.suo

# Secrets
*.pfx
*.snk
appsettings.local.json
secrets.json

# Local logs
ExpertExport_Export.log
*.tmp
```

**Provera:** `git status --ignored` pokazuje šta je ignorisano.

**⚠ Izuzetak:** `.addin` manifest **MORA** biti u Git-u (lekcija #108) — ne spada u build output.

---

### 90. `AppId` GUID u Inno Setup — mora biti jedinstven

**Problem:** dva installera sa istim `AppId` — Windows misli da je ista aplikacija.

**Rešenje:** generisati novi GUID za svaki installer.

```powershell
New-Guid   # PowerShell
# ili u Visual Studio: Tools → Create GUID
```

```ini
[Setup]
AppId={{GENERISANI-GUID-OVDE}
```

**Zašto:** Windows koristi `AppId` za Add/Remove Programs i upgrade detection.

**STATUS: OTORENO.** Trenutni `.iss` koristi `A1B2C3D4-E5F6-7890-ABCD-EF1234567890` — to je **očigledan placeholder iz tutorijala**, ne pravi GUID. Rizik kolizije sa drugim installerom koji koristi isti primer. **Treba generisati pravi `New-Guid` i zameniti ga pre sledećeg release-a.**

---

### 91. `PrivilegesRequired=admin` — pisanje u ProgramData

**Problem:** installer ne može da piše u `ProgramData` bez admin prava.

**Rešenje:** `PrivilegesRequired=admin` u `.iss`.

```ini
[Setup]
PrivilegesRequired=admin
DefaultDirName={commonappdata}\Autodesk\ApplicationPlugins\ExpertExport
```

**Alternativa:** instalirati u `%APPDATA%\Autodesk\ApplicationPlugins` sa `PrivilegesRequired=lowest` — Inventor čita i odatle (empirijski potvrđeno).

**⚠ Ispravka:** stara verzija ove lekcije tvrdila je „Inventor ne čita add-in-e iz `%LOCALAPPDATA%`" i pominjala Program Files. Kanonski je **ProgramData** (`{commonappdata}`), a per-user alternativa je **`%APPDATA%`**, ne `%LOCALAPPDATA%`.

---

### 92. Silent install flag-ovi za automatizaciju

**Problem:** installer traži klikove — ne može se koristiti u skriptama.

**Rešenje:** Inno Setup podržava `/SILENT` i `/VERYSILENT`.

```powershell
# Tiha instalacija (progress bar vidljiv)
.\ExpertExport-Setup-v0.4.0.exe /SILENT

# Potpuno tiha (bez UI)
.\ExpertExport-Setup-v0.4.0.exe /VERYSILENT /NORESTART

# Sa logom
.\ExpertExport-Setup-v0.4.0.exe /VERYSILENT /LOG=install.log
```

**Korist:** deployment skripte, SCCM, Intune.

---

### 93. Error handling — nikada ne gutaj exception-e

**Problem:** `catch { }` skriva greške — teško debug-ovati.

**Rešenje:** uvek loguj exception.

```csharp
// LOŠE
catch { }

// DOBRO
catch (Exception ex)
{
    Log("Activate failed: " + ex.Message);
}

// NAJBOLJE (za kritične operacije)
catch (COMException ex) when (ex.ErrorCode == 0x80004005)
{
    Log("Access denied: " + ex.Message);
    StatusText.Text = "Permission error";
}
```

**Jedini izuzetak:** samo logovanje (#84) — tu `catch { }` je OK jer ne sme da ruši app.

---

### 94. Null-check za `dynamic` COM objekte + 1-based indeksiranje

**Problem:** `dynamic` tipovi ne proveravaju null na compile-time.

**Rešenje:** eksplicitni null-check pre svakog poziva.

```csharp
dynamic doc = _app.ActiveDocument;
if (doc == null) { return; }

dynamic docs = _app.Documents;
if (docs == null || docs.Count == 0) { return; }

// Item(i) je 1-BASED u Inventor COM!
for (int j = 1; j <= docs.Count; j++)
{
    dynamic d = docs.Item(j);
    if (d == null) continue;
    // ...
}
```

**Pravilo:** Inventor COM je **1-based** indeksiranje (ne 0-based kao C# array). `docs.Item(0)` baca `IndexOutOfRangeException`.

---

## DEO 16: Profesionalne prakse

### 95. MVP iterativni razvoj — fajl po fajl

**Princip:** ne pisati sve odjednom. Minimalan funkcionalan proizvod, pa dodavati.

| Iteracija | Obim |
|---|---|
| 1 | PDF export (1 dugme, 1 format) |
| 2 | Multi-format (PDF + DXF + STEP + STL) |
| 3 | Filename templates |
| 4 | Batch export |
| 5 | Settings persistence |
| 6 | Dark theme |
| 7 | CI/CD |
| 8 | Installer |
| 9 | Batch filteri |
| 10 | Responsive UI |

**Zašto:** svaka iteracija je testabilna. Greška se nalazi brzo.

---

### 96. Konstante na jednom mestu

**Problem:** magični brojevi i stringovi rasuti po kodu.

**Rešenje:** centralizovane konstante.

```csharp
public static class AppConstants
{
    public const string LogFileName    = "ExpertExport_Export.log";
    public const string DeployFolder   = @"C:\ProgramData\Autodesk\ApplicationPlugins\ExpertExport";
    public const string SettingsFolder = @"%APPDATA%\ExpertExport";

    // UI boje
    public const string ColorBackground = "#1E1E1E";
    public const string ColorText       = "#E0E0E0";
    public const string ColorAccent     = "#007ACC";
    public const string ColorSuccess    = "#00FF00";
    public const string ColorWarning    = "#FFA500";
    public const string ColorError      = "#FF4444";
}
```

**Pravilo:** promena boje = 1 linija, ne 50.

**⚠ Napomena:** `MainExportWindow.xaml` trenutno koristi hardcoded boje. `DarkTheme.xaml` i `InventorTheme.xaml` postoje, ali nisu aktivno učitani kroz `MergedDictionaries`. Ne tvrditi da sve boje idu kroz theme resurse.

---

### 97. Event-driven UI — centralizovani handler-i

**Problem:** duplicirana logika u više event handler-a.

**Rešenje:** jedan handler koji poziva zajedničku metodu.

```csharp
// Umesto 4 odvojena handler-a — jedan zajednički
private void Filter_Changed(object sender, RoutedEventArgs e)
{
    if (_app == null) return;   // guard — konstruktor poziva pre init
    LoadDocuments();
}
```

**XAML:** svi checkbox-ovi koriste `Checked="Filter_Changed" Unchecked="Filter_Changed"`.

---

### 98. Version tracking u fajlovima

**Princip:** svaki output fajl nosi verziju u imenu.

```
ExpertExport-Setup-v0.4.0.exe
ExpertExport-Release-v0.4.0.zip
```

**Zašto:** korisnik vidi koju verziju ima; rollback moguć.

**Implementacija:** dinamička verzija iz tag-a (lekcija **#55**).

**⚠ Napomena:** `settings.json` i manifest **ne nose** verziju u imenu — to bi lomilo perzistenciju i učitavanje. Verzija ide u sadržaj (`schema_version`) i u `Producer` metapodatak izvoza.

---

### 99. State persistence — registry i JSON

**Problem:** podešavanja se gube između sesija.

**Rešenje:** JSON je kanonski izvor konfiguracije. Registry je opciona alternativa za sitno UI stanje, ne obavezani drugi sistem.

```csharp
// Registry — brzi pristup, per-user
using Microsoft.Win32;
var key = Registry.CurrentUser.CreateSubKey(@"Software\ExpertExport");
key.SetValue("LastFolder", folder);

// JSON — pregledno, portabilno
var json = JsonSerializer.Serialize(settings, new JsonSerializerOptions
{
    WriteIndented = true
});
System.IO.File.WriteAllText(settingsPath, json);
```

**Pravilo:** registry za „gde je bio poslednji put", JSON za „šta je konfigurisano".

**Napomena:** hijerarhija podešavanja je Project > User > Machine (EE §8.1). Registry je opciona alternativa za Recent Folders (#109), ne zamena za JSON.

---

### 100. Dokumentacija kao kod — `Lekcije.md` u Git-u

**Princip:** dokumentacija se commituje, verzionira, review-a kao kod.

```
D:\Projects\Autodesk\Add-in\
├── Add-Ins.md          (master, SSOT za pravila)
├── Lekcije.md          (SSOT za lekcije — ovaj dokument)
└── Expert Export\
    ├── documents\Expert Export.md   (specifikacija proizvoda)
    ├── README.md
    └── docs\
        ├── TOKENS.md
        └── CHANGELOG.md
```

**Pravilo:** ako nije u Git-u, ne postoji. Ako nije dokumentovano, nije gotovo.

**Lokacija:** `D:\Projects\Autodesk\Add-in\Lekcije.md` — globalni dokument, **van projekta**, jer se koristi i za druge Autodesk projekte.

---

## DEO 17: Dodatne lekcije (101–110)

### 101. `.addin` manifest — case-sensitive XML format

**Problem:** Expert Export se nije pojavljivao u Add-In Manager-u iako su svi DLL fajlovi bili na mestu.

**Uzrok — 6 grešaka u formatu:**

| # | Pogrešno | Ispravno |
|---|---|---|
| 1 | `<AddIn>` (veliko I) | `<Addin>` (malo n) |
| 2 | `<Name>` | `<DisplayName>` |
| 3 | `./InventorExport.AddIn.dll` | `InventorExport.AddIn.dll` |
| 4 | `<LoadOnStartup>` (malo u) | `<LoadOnStartUp>` (veliko U) |
| 5 | `<FullClassName>` tag | ukloniti iz legacy formata |
| 6 | nedostaje `<UserUnloadable>` | `<UserUnloadable>1</UserUnloadable>` |

**Rešenje:** uskladiti format sa radnim primerima (AttributeHelper, GeneralTools) — vidi #77 za kanonski XML.

**Lekcija:** Inventor koristi **case-sensitive XML parsing** za `.addin` fajlove. Uvek uporediti sa radnim primerom pre kreiranja.

**⚠ Otvoreno pitanje (master §0.4):** šest grešaka je ispravljeno **odjednom**, pa kauzalnost `<FullClassName>` nije izolovano dokazana. Tag je uklonjen jer radi bez njega; tvrdnja „nije podržan" je jača od dokaza. Obavezan test: vratiti samo taj tag i zabeležiti da li se učitavanje lomi.

**Dodatno:** `.addin` fajl mora biti deo source control-a — vidi #108.

---

### 102. `Custom.cus` fajl — definicije vs vrednosti

**Problem:** Inventor prikazuje dijalog „Custom dictionary \Design Data\Dictionaries\Custom\Custom.cus doesn't exist" kada se klikne na iProperties → Custom tab.

**Ključna spoznaja:**
- `Custom.cus` sadrži **DEFINICIJE** custom property-ja (za Inventor dropdown listu u UI-u)
- **VREDNOSTI** su **embedded u dokumentu** (`.iam` / `.ipt`)
- Naš kod čita vrednosti direktno iz dokumenta preko `doc.PropertySets`, **ne** iz `Custom.cus`
- Zato Run Export radi savršeno čak i kada `Custom.cus` ne postoji

**Šta NE radi:** kreiranje `Custom.cus` sa XML formatom — Inventor koristi binarni/COM format. Pokušaji sa `<?xml ...><InventorDictionary>` bili su nevalidni.

**Šta RADI:** pustiti Inventor da sam kreira fajl kroz UI (iProperties → Custom tab → Add property → Save). Naš kod sa `try/catch` oko `PropertySets` pristupa graceful degradira.

**Lekcija:** dijalog je **kozmetički problem Inventora**, ne naš kod. Pojavljuje se jednom po sesiji.

**🔴 Ova lekcija je kanonska.** Lekcija #13 je ranije govorila „kreirati folder i prazan fajl" — to je bilo u konfliktu sa ovom lekcijom i usklađeno je u Delu 7.

---

### 103. Pametni fallback za missing properties

**Problem:** Preview je prikazivao ružna imena kao `110-01_MISSING_Customer__2026-11-30.pdf` sa narandžastom bojom.

**Rešenje:** umesto `_MISSING_PropertyName_`, koristiti **prazan string** + cleanup.

```csharp
// Pre:  return "_MISSING_" + propName + "_";
// Posle:
unresolved++;
return "";
```

**Sanitizacija:**
```csharp
result = Regex.Replace(result, "_{2,}", "_").Trim('_');
if (string.IsNullOrEmpty(result)) result = SanitizeFilename(docName);
```

**Efekat:**
- Pre: `🟠 110-01_MISSING_Customer__2026-11-30.pdf`
- Posle: `🟢 110-01_2026-11-30.pdf`

**Lekcija:** korisnici ne vole `_MISSING_` u finalnim imenima fajlova.

**⚠ Posledica koju treba pratiti (master §2.6.2):** pošto fallback više ne vraća `_MISSING_`, UI grana `result.Contains("_MISSING_")` postaje **mrtav kod**. Dijagnostika se prenosi odvojeno — motor vraća `(string FileName, int UnresolvedTokenCount)`, a boja se određuje po brojaču.

---

### 104. PowerShell here-string problemi u terminalu

**Problem:** kompleksne skripte sa here-stringovima (`@'...'@`) se ne izvršavaju kada se nalepe u PowerShell terminal.

**Uzrok:** interaktivni terminal ne podržava multiline here-stringove. `@'` se parsira kao početak here-stringa koji nikada ne dobija zatvarajući `'@`.

**Rešenje:**
- Jednostavne jedno-linijske komande sa `-replace`
- Nizovi linija + `-join [Environment]::NewLine` za višelinijski sadržaj
- Ili sačuvati skriptu u `.ps1` fajl pa pokrenuti `.\script.ps1`

**Primer koji RADI:**
```powershell
(Get-Content "file.cs" -Raw) -replace 'pattern', 'replacement' | Set-Content "file.cs" -Encoding UTF8
```

**Lekcija:** za iterativni razvoj koristiti jednostavne komande. Kompleksne skripte čuvati u `.ps1` fajlovima.

**⚠ Dodatak iz prakse:** `-replace` nad **prozom u markdownu** je krhak — `**` i backtick markeri lome obrasce, a globalna zamena može napraviti samoprotivrečne zabrane („X je zabranjeno, koristi X"). Za prozu koristiti zamenu celog bloka ili ručnu izmenu; za kod/artefakte `-replace` je bezbedan.

---

### 105. Settings Preview koristi mock podatke po dizajnu

**Problem:** korisnik je očekivao da Settings Preview prikazuje stvarne vrednosti custom property-ja umesto mock vrednosti.

**Objašnjenje:** prema master §2.2, UI projekat **nema pristup Inventor application** (`_app`). Settings prozor se može otvoriti bez aktivnog dokumenta, zato koristi **hardkodirane mock podatke** da pokaže kako šablon izgleda.

**Stvarne vrednosti** se vide **SAMO u Run Export Preview**, jer Run Export ima pristup `_app` i čita svojstva iz otvorenih dokumenata.

**Lekcija:** ovo je **ispravno ponašanje po dizajnu**, ne bug.
- Settings Preview = „kako bi izgledalo"
- Run Export Preview = „kako stvarno izgleda"

---

### 106. Environment-Aware UI — filtriranje formata po tipu dokumenta

**Zahtev:** formati se filtriraju po tipu aktivnog dokumenta da bi se sprečile korisničke greške (npr. izvoz STEP-a iz crteža).

**Napomena:** Tabela ispod je ciljna/istorijska matrica. Trenutni v0.10.0 UI implementira PDF, DXF, STEP i STL; OBJ i DWG nisu deo trenutnog UI-ja.

**Matrica (kanonska, master §2.6.5):**

| Tip dokumenta | Dostupni formati |
|---|---|
| Assembly (`.iam`) | PDF, DXF, STEP, STL, OBJ |
| Part (`.ipt`) | PDF, DXF, STEP, STL, OBJ |
| Drawing (`.idw`/`.dwg`) | PDF, DXF, DWG |
| Presentation (`.ipn`) | PDF, STL |

**Lekcija:** Environment-Aware UI čini add-in profesionalnijim i sprečava korisničke greške.

**⚠ Napomena:** STL iz prezentacije **nije empirijski potvrđen** — u EE §10.1 je označen kao „⚠️ gate" i mora proći capability test pre aktiviranja.

---

### 107. Environment-Aware UI — trenutna implementacija (v0.10.0)

**Problem:** Drawing dokumenti su prikazivali STEP i STL checkbox-ove koji nisu primenjivi za 2D crteže.

**Rešenje:** `UpdateFormatVisibility()` u `MainExportWindow.xaml.cs` čita `ActiveDocument.FullFileName` preko `dynamic` tipa, mapira ekstenziju na tip dokumenta i prikazuje ili skriva dostupne formate.

**Implementirana matrica:**

| Tip | PDF | DXF | STEP | STL |
|---|---|---|---|---|
| Part (`.ipt`) | DA | DA | DA | DA |
| Assembly (`.iam`) | DA | DA | DA | DA |
| Drawing (`.idw`/`.dwg`) | DA | DA | NE | NE |
| Presentation (`.ipn`) | DA | NE | NE | NE |

**Važno:** DXF iz dokumenta koji nije drawing ne pada — on se preskače sa statusom `Skipped` i porukom `DXF export requires a drawing document.`

**Lekcija:** koristiti `dynamic` tip za Inventor COM objekte u UI projektu koji nema Inventor Interop referencu. OBJ i DWG su planirani formati i ne smeju se prikazivati kao implementirani dok ne prođu capability test.

### 108. `.addin` fajl u source control-u (v0.5.0)

**Problem:** `.addin` manifest fajl nikada nije bio deo Git repozitorijuma. Add-in se učitavao samo lokalno jer je fajl ručno kopiran u `ApplicationPlugins`.

**Uzrok:** fajl je generisan ad-hoc tokom razvoja, nikada commitovan.

**Rešenje:**
- Kreiran `src/MainAddIn/ExpertExport.Inventor.addin` u source folderu
- Deploy skripta kopira fajl iz source-a u `ApplicationPlugins`
- Commitovan u Git

**Ključne greške koje smo napravili:** iste kao u #101 (case-sensitive tag-ovi, `FullClassName`, nedostatak `UserUnloadable`).

**Lekcija:** `.addin` fajl **MORA** biti u source control-u. Uvek uporediti format sa radnim primerom.

**🔴 Kanonsko ime manifesta — resolve-ovanje četiri sukoba:**

| Izvor | Ime |
|---|---|
| Lekcija #35 (stara) | `Manifest.xml` |
| Lekcija #76 (stara) | `InventorExport.addin` |
| Lekcija #101 | `ExpertExport.addin` |
| Lekcija #108 + **deployed stanje** | **`ExpertExport.Inventor.addin`** |

**Kanonski je `ExpertExport.Inventor.addin`** — to je ime koje je empirijski potvrđeno na disku (`ApplicationPlugins\ExpertExport\`). Ostala tri su istorijska i ne smeju se koristiti u novom kodu. Ime fajla ne utiče na učitavanje — Inventor čita sve `*.addin` u folderu — ali SSOT zahteva jedno ime.

---

### 109. Recent Folders — pamćenje poslednjih 5 foldera (v0.6.0)

**Problem:** korisnik mora svaki put da bira isti output folder preko Browse dugmeta.

**Rešenje:** `RecentFolders` lista u `UserSettings.cs` koja pamti poslednjih 5 foldera.
- ComboBox se pojavljuje automatski kada lista nije prazna
- `AddToRecentFolders()` se poziva **odmah nakon Browse** (ne čeka Save)
- Promena se prvo primeni na tekući `_settings` objekat, a centralizovani `SettingsManager.Save(...)` snimi stanje
- **Zajednički sistem:** Settings i Run Export dele istu listu
- „Use source folder" checkbox sakriva ComboBox i vraća default ponašanje

**Implementacija:**
- `UserSettings.cs` → `List<string> RecentFolders`
- `SettingsManager.Load()` → null-check za `RecentFolders` (migracija starih šema)
- `SettingsWindow.xaml` → ComboBox iznad Output Folder TextBox-a
- `SettingsWindow.xaml.cs` → `LoadRecentFolders()`, `AddToRecentFolders()`, `UseSourceFolder_Click()`
- `MainExportWindow.xaml.cs` → ista logika, sinhronizovano

**Lekcija:** Recent Folders treba da budu zajednički za sve prozore. Korisnik očekuje da ono što konfiguriše na jednom mestu bude dostupno svuda.

---

### 110. Novi filename tokeni: `{time:*}`, `{user}`, `{machine}` (v0.6.0)

**Problem:** korisnici su želeli više kontrolnih tokena za imenovanje fajlova.

**Rešenje:** dodati tokeni u `FilenameTemplateEngine.cs`.

**🔴 KRITIČNA ISPRAVKA — dvotačka je nedozvoljena u Windows imenu fajla:**

Stara verzija ove lekcije navodila je `{time:iso}` → `HH:mm:ss` i primer `Car Seat_2026-12-01_14:30:00_Jugoslav.pdf`. **Taj fajl se ne može kreirati na Windows-u** — `:` je rezervisan karakter (drive separator / alternate data stream).

**Kanonski formati (usklađeno sa EE §7.3):**

| Token | Format | Primer | Bezbedno za ime fajla |
|---|---|---|---|
| `{time:iso}` | `HH-mm-ss` | `14-30-00` | ✅ |
| `{time:hhmmss}` | `HHmmss` | `143000` | ✅ |
| `{time:short}` | iz `EnvironmentSnapshot.ShortTimeFormat` | `14:30` | ❌ **sanitizovati** |
| `{user}` | `Environment.UserName` | `Jugoslav` | ✅ |
| `{machine}` | `Environment.MachineName` | `WORKSTATION-01` | ✅ |

**Ispravan primer:**

```text
Template: {doc:Name}_{date:iso}_{time:iso}_{user}
Rezultat: Car Seat_2026-12-01_14-30-00_Jugoslav.pdf
```

**Lekcija:** tokeni treba da budu intuitivni, ali **svaki token koji ulazi u ime fajla mora proći sanitizaciju** (`System.IO.Path.GetInvalidFileNameChars()`). Za imena fajlova se strogo preporučuju `{date:iso}` i `{time:iso}`; `{time:short}` je za prikaz u UI-ju, ne za imena.

**Pravilo:** ako token može sadržati `:`, `\`, `/`, `*`, `?`, `"`, `<`, `>`, `|` — motor ga mora zameniti sa `_` pre vraćanja rezultata.

---

## DEO 18: v0.6.1 — Ručni unos, ComboBox tema, Layout (lekcije 111–115)

### 111. FolderText editabilan — ručni unos putanje (v0.6.1)

**Problem:** Korisnik nije mogao ručno da unese putanju u Output Folder — `FolderText` je imao `IsReadOnly="True"`.

**Rešenje:** Uklonjen `IsReadOnly`, dodat `TextChanged="FolderText_TextChanged"` handler koji sinhronizuje `_settings.LastOutputFolder` sa UI.

**Ključno:** handler mora imati `if (_settings == null) return;` kao prvu liniju — vidi #113.

**Lekcija:** TextBox za putanju treba da bude editabilan, ne samo read-only sa Browse dugmetom. Korisnici često imaju putanju u clipboard-u i očekuju paste.

---

### 112. PowerShell 5.1: [System.IO.File]::ReadAllText ignorise Set-Location

**Problem:** `Set-Location` menja `$PWD` (PowerShell kontekst), ali NE menja `[Environment]::CurrentDirectory` koji .NET metode poput `[System.IO.File]::ReadAllText()` koriste.

**Simptom:** Exception `Could not find a part of the path C:\WINDOWS\System32\...` iako je `Set-Location` uspešno promenio radni direktorijum.

**Rešenje:** Uvek koristiti APSOLUTNE putanje u .NET pozivima: `[System.IO.File]::ReadAllText("D:\...\file.cs")`.

**Alternativa:** `[Environment]::CurrentDirectory = (Get-Location).Path` posle `Set-Location`.

**Lekcija:** `Set-Location` menja samo PowerShell kontekst, ne .NET Environment. PowerShell cmdleti (`Get-Content`, `Set-Content`, `Select-String`) poštuju `Set-Location`, ali .NET klase ne.

---

### 113. WPF: TextChanged se okida UNUTAR InitializeComponent()

**Problem:** XAML `Text` + `TextChanged` handler → handler se okida PRE nego što se izvrši kod u konstruktoru POSLE `InitializeComponent()`.

**Simptom:** `NullReferenceException` kada handler pristupi polju `_settings` koje se inicijalizuje posle `InitializeComponent()`. Prozor se ne otvara (tihi pad, nema Event Log zapisa za Inventor AddIn).

**Rešenje:** Prva linija handlera: `if (_settings == null) return;` (null guard).

**Lekcija:** WPF event handleri moraju biti defanzivni prema delimično inicijalizovanom stanju.

---

### 114. WPF ComboBox: Background se ignorise bez eksplicitnog ControlTemplate-a

**Problem:** Postavljanje `Background="#2D2D2D"` na ComboBox NE menja izgled — default WPF template koristi sistemsku Aero2 temu.

**Simptom:** ComboBox ostaje beo (light) u dark theme aplikaciji, dok TextBox ispod pravilno postaje taman.

**Rešenje:** Definisati `ComboBox.Template` sa `ControlTemplate` koji sadrži `ToggleButton` (header) + `Popup` (dropdown) + `ItemContainerStyle` sa triggerima za `IsHighlighted`/`IsSelected`.

**Lekcija:** WPF kontrola `Background` radi samo kod kontrola koje ga koriste u svom `ControlTemplate`-u.

---

### 115. WPF Grid: više dece u istom Grid.Column/Row se preklapaju

**Problem:** Ako dva elementa imaju `Grid.Column="0"` i `Grid.Row="0"`, oni se crtaju jedan preko drugog (z-index redosled).

**Simptom:** ComboBox prekriva TextBox, ili naslov „Output Folder" se seče.

**Rešenje:** Za vertikalno slaganje koristiti `StackPanel` ili `Grid` sa `RowDefinitions`.

**Lekcija:** Za vertikalni layout sa ComboBox + TextBox + Button, `StackPanel` sa `Grid`-om za horizontalni red je čistiji od jednog velikog `Grid`-a.

---

## DEO 19: Integracija forumskih uvida (lekcije 116–117)

### 116. Built-in iProperties za Mark as Ready (WCrihfield forum feedback)

**Problem:** Specifikacija je koristila custom iProperty `EXPORT_READY` (TRUE/FALSE) za praćenje statusa spremnosti za izvoz.

**WCrihfield korekcija (Message 14):** Inventor već ima built-in iProperties za tu svrhu — Design Status (PropID 40) i User Status (PropID 17).

**Rešenje:** Koristiti built-in Design Status kao primarni filter:
- 0 = Not Set (default)
- 1 = Work In Progress
- 2 = Pending / For Review
- 3 = Released

Opciono sekundarni filter: User Status (PropID 17, string).
Custom `EXPORT_READY` samo kao opcioni override za timove koji žele separate export-specific flag.

**Zašto:** Built-in properties su standardni, manje invazivni, i izbegavaju paralelni status sistem koji duplicira ono što Inventor već ima. Batch tool može da filtrira: "Export only files with Design Status = Released", "Export only files with Design Status = Pending or Released", itd.

**Izvor:** WCrihfield, Autodesk Inventor forum, Message 14 (2026-12-01).

### 117. Drawing kao najviši nivo referenciranja (WCrihfield forum feedback)

**Problem:** Structural Batch nije imao strategiju za pronalaženje drawing-a kada se startuje iz assembly ili part dokumenta.

**WCrihfield uvid (Message 14):** Drawing je najviši nivo referenciranja u Inventoru:
- Drawing zna o svim modelima (parts, assemblies)
- Assembly zna o sub-assemblies i parts, ali NE o drawing-u
- Part ne zna o svom drawing-u (osim ako je otvoren istovremeno)

**Rešenje:** Drawing je najprirodniji početni kontekst. Detaljna Reference Resolution Strategy, opcije za pronalaženje drawing-a i implementacija traversal-a su kanonski u **`Expert Export.md` §5.3`**. Lekcija čuva samo empirijski uvid i ne ponavlja produktnu specifikaciju.
**Zašto:** Ovo je ključni arhitektonski uvid koji menja kako Structural Batch treba da se implementira. Drawing kao starting point daje najkompletniji kontekst.

**Izvor:** WCrihfield, Autodesk Inventor forum, Message 14 (2026-12-01).

---

---

## DEO 20: Audit izvoda i integritet podataka (lekcije 118–132)

### 118. Build uspeh nije dokaz da Inventor koristi novi DLL

**Problem:** Posle ispravke preview-a, pokrenuti Inventor je i dalje prikazivao sedam identičnih `2026-12-02.pdf` stavki, iako je novi build prolazio bez grešaka.

**Rešenje:** Ne porediti samo izvorni kod i build. Proveriti i identitet fajlova koje je host proces zaista učitao:

1. Zapisati hash novog `publish` DLL-a.
2. Dok je Inventor aktivan, proveriti putanju i hash učitanih `InventorExport.Core.dll`, `InventorExport.UI.dll` i `InventorExport.AddIn.dll`.
3. Ako se hashovi ne poklapaju, zatvoriti Inventor, ponovo deployovati i ponovo aktivirati add-in.

Komande za dokaz:

```powershell
Get-ChildItem 'C:\ProgramData\Autodesk\ApplicationPlugins' `
    -Recurse -File -Filter '*.addin' |
    Select-Object FullName

Get-Process Inventor |
    ForEach-Object {
        $_.Modules |
            Where-Object { $_.FileName -match 'InventorExport|ExpertExport' } |
            Select-Object ModuleName, FileName
    }
```

Očekivano je tačno jedan `.addin` manifest i DLL putanje iz `C:\ProgramData\Autodesk\ApplicationPlugins\ExpertExport`.

**Zašto:** Build može biti sasvim ispravan, a host proces i dalje drži stari assembly u memoriji ili učitava DLL iz drugog foldera. U takvom slučaju preview bug i „fixed source" mogu biti istovremeno tačni.

**Pravilo:** Kod → build → deploy → loaded module identity → runtime test. Nijedan korak ne zamenjuje prethodni.

---

### 119. Preview i export moraju da dele isti algoritam rezervacije imena

**Problem:** Motor je pravio jedinstvena imena, ali preview je i dalje prikazivao duplikate zato što nije delio istu rezervaciju putanja sa exportom.

**Rešenje:** `OutputPathPlanner` dobija zajednički, case-insensitive `ISet<string>` rezervisanih putanja. Preview resetuje brojač jednom na početku prikaza, a svaka sledeća stavka dobija prvi slobodan naziv sa sufiksom `_2`, `_3` itd.

```csharp
var reserved = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
string first  = OutputPathPlanner.CreateUniquePath(folder, "2026-12-02.pdf", reserved);
string second = OutputPathPlanner.CreateUniquePath(folder, "2026-12-02.pdf", reserved);
// first  -> 2026-12-02.pdf
// second -> 2026-12-02_2.pdf
```

**Zašto:** Ako preview i export koriste različite algoritme, korisnik vidi jedan raspored fajlova, a sistem kreira drugi. Zajednička rezervacija čini preview obećanjem koje export može da ispuni.

---

### 120. Dijagnostika tokena mora biti odvojena od finalnog imena

**Problem:** UI je pokušavao da prepozna nedostajuća svojstva pretragom teksta `_MISSING_`, dok je motor prestao da ubacuje takav marker.

**Rešenje:** `ResolveWithDiagnostics(...)` vraća posebna polja:

- `FileName`
- `UnresolvedTokenCount`
- `UsedDocumentFallback`

UI boju određuje po `UnresolvedTokenCount`, a ne po sadržaju imena.

**Zašto:** Finalno ime je korisnička vrednost koja se sanitizuje i transformiše. Njegov tekst nije pouzdan transport za stanje motora.

---

### 121. Document fallback ne sme da „pokvari" email subject ili body

**Problem:** Isti resolver se koristio i za ime fajla i za email temu/tekst. Za fajl je padao na naziv dokumenta kada nijedan dokument-specificni token nije uspeo, pa se isti fallback pojavio i u email poruci.

**Rešenje:** Dodat `ResolveText(...)` za email subject/body. On rešava tokene, ali ne dodaje automatski naziv dokumenta.

```csharp
string subject = engine.ResolveText(template, context);
string body    = engine.ResolveText(bodyTemplate, context);
```

**Zašto:** Fallback koji je koristan za jedinstveno ime fajla nije smislen u ljudski čitljivoj poruci. Različiti konteksti zahtevaju različita pravila.

---

### 122. Jedinstveno ime nije dovoljno — putanja mora biti i validna

**Problem:** Dovoljno je bilo da se naziv „ne prepisuje", ali iProperties i tokeni mogu doneti nedozvoljene karaktere, rezervisana Windows imena ili naziv koji postaje prazan posle sanitizacije.

**Rešenje:** `OutputPathPlanner` centralizuje:

- zamenu nedozvoljenih karaktera,
- obradu Windows rezervisanih imena (`CON`, `PRN`, `AUX`, `NUL`, `COM1`…),
- trimovanje i osnovnu normalizaciju,
- proveru zauzetosti bez obzira na velika/mala slova,
- numerički sufiks za koliziju.

**Zašto:** Validnost putanje i jedinstvenost su dve različite garancije. Obje moraju da postoje pre nego što `SaveAs` bude pozvan.

---

### 123. Dokument se identifikuje punom putanjom, ne samo imenom

**Problem:** Dva dokumenta sa istim `FileName` iz različitih foldera su se mešala pri aktivaciji za export.

**Rešenje:** `DocItem` čuva `FullName`; deduplikacija i traženje dokumenta koriste punu putanju. Ime ostaje samo prikazna vrednost.

**Zašto:** Ime fajla nije jedinstven identifikator u Inventor sesiji. Puna putanja je ključ koji povezuje UI stavku sa stvarnim dokumentom.

---

### 124. Atomarni settings zapis sprečava oštećen konfiguraciju

**Problem:** Pisanje direktno u `settings.json` može da ostavi prazan ili polovičan fajl ako proces padne tokom upisa.

**Rešenje:** `SettingsManager` piše privremeni fajl, a zatim koristi `File.Replace` ili `File.Move`. Ako je originalni JSON nečitljiv, pravi backup `settings.json.corrupt.*.bak` pre nego što vrati defaults.

**Zašto:** Korisnika ne treba ostaviti bez podešavanja zbog jednog prekinutog upisa. Backup omogućava i kasniju analizu uzroka.

---

### 125. COM lifecycle zahteva i odjavu event handler-a

**Problem:** Add-in je nakon deaktivacije mogao da zadrži referencu na prozor ili da primi događaj iz starije instance.

**Rešenje:** U `Deactivate()` obavezno odjaviti `OnExecute` handler sa event-a. Prozor otvarati jednom i voditi računa o zatvaranju i oslobađanju resursa.

**Zašto:** Deaktivacija nije samo „sakrij ribbon". Ako event ostane priključen, stari objekat i dalje učestvuje u životnom ciklusu aplikacije.

---

### 126. Ne ograničavaj čitanje iProperties na prvih deset

**Problem:** Dokumenti sa više svojstava su mogli da izgube relevantne tokene zato što je čitanje zaustavljeno posle prvih deset svojstava.

**Rešenje:** Učitati sve relevantne property setove za svaki dokument u listi, pa tek onda primeniti template i status filter.

**Zašto:** Proizvoljno ograničenje broja svojstava pravi nejasan redosled prioriteta. Ako token postoji u dokumentu, resolver mora da ga vidi.

---

### 127. Structural batch mora da preskače ne-model i library sadržaj po API-ju

**Problem:** Tekstualna pravila i pogrešno tumačenje reference objekata mogu da uključe virtualne BOM stavke, Content Center ili library sadržaj u export.

**Rešenje:** Koristiti imenovane Inventor konstante i `PartComponentDefinition.IsContentMember`. Virtualni BOM čvor (`VirtualBomStructure = 51204`) se preskače, a `SkipLibrary`, `SkipContentCenter` i `SkipPurchased` prosleđuju kroz traversal.

```csharp
if (occurrence.IsContentMember) return;
```

**Napomena:** Numerička vrednost virtualnog BOM čvora zahteva runtime potvrdu na svim podržanim verzijama. Ne pretvarati je u „online potvrđenu" bez izvora ili testa.

**Zašto:** Putanje i imena nisu pouzdan kriterijum za tip sadržaja. API svojstva daju stabilniju odluku.

---

### 128. Status filter je testabilna čista logika

**Problem:** Uslovi za Design Status i User Status bili su razasuti po UI kodu i zaviseli su od Inventor objekata.

**Rešenje:** `DocumentStatusMatcher` je čista helper klasa:

- `ReleasedOnly`: `Released` ili `3`;
- `PendingOrReleased`: `Pending`, `For Review`, `Pending/For Review`, `Pending / For Review`, `In Review`, `2`, `3`;
- User Status: case-insensitive substring;
- nedostajući status se isključuje kada je filter aktivan.

**Zašto:** Čiste testove može da pokrene i CI bez Inventora. UI samo priprema podatke i prikazuje rezultat.

---

### 129. Sheet-metal dimenzije moraju biti konvertovane u milimetre

**Problem:** Flat-pattern extents iz Inventora su u centimetrima, dok ostatak aplikacije očekuje milimetre.

**Rešenje:** Vrednosti za sheet-metal tokene množiti sa `10` pre dostavljanja motoru.

**Zašto:** Token može biti sintaktički ispravan, a ipak davati pogrešnu vrednost jer jedinice nisu usklađene.

---

### 130. Spline u DXF Expert ne treba linearizovati kroz kontrolne tačke

**Problem:** Prethodna implementacija je spline zamenila polyline-om samo preko kontrolnih tačaka, što menja geometriju.

**Rešenje:** Koristiti netDxf 3.0.1 `Spline.ToPolyline2D(16)`. Ako konverzija padne, sačuvati originalni spline i logovati razlog umesto tihe zamene.

**Zašto:** Kontrolne tačke nisu iste kao uzorci na krivoj. Prava API metoda daje predvidljiviju aproksimaciju.

---

### 131. Entity kolekcije u DXF zahtevaju potpunu enumeraciju

**Problem:** Ručno nabrajani tipovi entiteta su propuštali sadržaj iz drugih netDxf kolekcija.

**Rešenje:** Enumerisati entity kolekcije preko reflection-a, ali tipove i property informacije držati kao `Type` i `PropertyInfo`, ne kao `dynamic`, kako bi se izbegao `CS1974`.

**Zašto:** Ovo pokriva više tipova bez dupliranja koda, a istovremeno zadržava statičku proveru kompajlera.

---

### 132. Privremeni DXF se briše u `finally`

**Problem:** Ako DXF Expert ili `SaveAs` baci exception, privremeni fajl ostaje na disku.

**Rešenje:** Temp putanja se kreira u kontrolisanom folderu, koristi se za Expert export, a brisanje se izvršava u `finally`. Ako Expert padne, koristi se raw Inventor DXF kao fallback.

**Zašto:** Privremeni fajl je implementacijski detalj i ne sme da postane korisnički otpad. Fallback čuva osnovni export upotrebljivim.

---

## DEO 21: ZIP, email, kvalitet i operativni postupci (lekcije 133–153)

### 133. ZIP i email koriste samo fajlove iz tekuće sesije

**Problem:** Ako ZIP obuhvati ceo output folder, u arhivu se mogu naći stari izvozi koji nisu deo te operacije.

**Rešenje:** Voditi `_exportedFiles` listu samo za fajlove **uspešno izvezene i verifikovane** u tekućoj sesiji. ZIP i email koriste tu listu.

**Zašto:** Korisnik očekuje da „Zip exported files" znači tačno ono što je trenutno izveo, ne sve što se ikada nalazilo u folderu.

---

### 134. Email validacija mora da se desi pre Outlook COM objekta

**Problem:** Outlook se otvarao pre nego što je aplikacija proverila primaoce i priloge.

**Rešenje:** Prvo proveriti primaoce i postojanje svih očekivanih priloga. Tek zatim kreirati mail item. Ako nisu svi prilozi dodati, zatvoriti discarded item i prijaviti grešku. COM objekti se oslobađaju u `finally`.

**Zašto:** Ne treba otvarati spoljnu aplikaciju za operaciju koja je unapred nevalidna. Ovo takođe sprečava polužne Outlook prozore nakon greške.

**Napomena:** `Marshal.ReleaseComObject` u Outlook helperu je namerno dozvoljen. Zabrana iz Inventor COM prakse ne prelazi automatski na svaki Outlook interop scenario.

---

### 135. Escape tokom batch-a prvo otkazuje operaciju

**Problem:** Stari `OnKeyDown` je odmah zatvarao prozor dok je export bio aktivan.

**Rešenje:** Ako postoji aktivan `CancellationTokenSource`, `Escape` poziva `Cancel()`. Prozor se zatvara tek kada nema aktivne operacije. UI stanje se vraća u `finally`.

**Zašto:** Zatvaranje prozora tokom COM operacije može da ostavi korisnika bez statusa i bez jasnog rezultata. Otkazivanje je bezbednija prva akcija.

---

### 136. NU1701 se rešava ispravnim paketom, ne prikrivanjem warning-a

**Pravilo:** kanonski XML primer je u #33, a obrazloženje u #72. Ova lekcija je referenca: ne koristiti `NoWarn` kada se neusklađeni NuGet asset može zameniti ispravnim paketom.

### 137. `LangVersion=latest` je neophodan za net48 sa nullable sintaksom

**Problem:** net48 build je padao sa `CS8370` jer je stari C# 7.3 ne prepoznaje nullable reference tipove.

**Rešenje:** Centralno postaviti `<LangVersion>latest</LangVersion>` u `Directory.Build.props`.

**Zašto:** Ciljani framework ne određuje automatski najnoviju dostupnu C# sintaksu. Jezik i runtime su različite dimenzije build-a.

---

### 138. GUID za atribut ne sme da sadrži zagrade

**Problem:** `[Guid("{...}")]` je pravilan u nekim manifest kontekstima, ali nije ispravna vrednost za .NET `Guid` atribut.

**Rešenje:** Čuvati dve konstante: `AddInGuid` bez zagrada za `[Guid]` i `AddInGuidBraced` za manifest/kod koji zahteva zagrade.

**Zašto:** Isti tekstualni GUID ima različita pravila u C# atributu i XML manifestu. Izvor treba da bude jedan, a formatiranje eksplicitno.

---

### 139. CI mora da gradi sve TFM-ove i pokreće testove

**Problem:** Build samo jednog TFM-a je mogao da prođe dok su net48, net10 ili testovi bili pokvareni.

**Rešenje:** Workflow instalira .NET 8 i .NET 10 SDK, gradi AddIn projekat za sve ciljne okvire i pokreće `InventorExport.Core.Tests`.

**Zašto:** Podrška za Inventor 2022–2027 je obećanje za celu matricu, ne samo za najnoviji runtime.

---

### 140. Verzija instalera mora da dolazi iz tag-a ili centralnih props

**Problem:** Hardkodovana verzija u `.iss` fajlu se razilazila sa verzijom proizvoda.

**Rešenje:** CI prosleđuje verziju iz tag-a, a lokalni fallback uzima vrednost iz `Directory.Build.props`. Installer nakon uspešne instalacije otvara destination folder umesto da prikazuje beskorisnu DLL poruku.

**Zašto:** Verzije moraju dolaziti iz jednog izvora. Korisnik treba da vidi instalirani fajlove, ne naziv pojedinačne assembly klase.

---

### 141. Inkrementalni build može da daje lažno zelen rezultat

**Problem:** Patch se zaustavio pre upisa fajla, ali je sledeći inkrementalni build prijavio nula warning-a jer nije ponovio neuspele korake.

**Rešenje:** Za finalnu verifikaciju uvek koristiti `--no-incremental`.

```powershell
dotnet build src\MainAddIn\InventorExport.AddIn.csproj -c Release --no-incremental --nologo
dotnet test tests\InventorExport.Core.Tests\InventorExport.Core.Tests.csproj -c Release --nologo
```

**Zašto:** „Nema novih grešaka" nije isto što i „svi fajlovi su sada kompajlirani uspešno".

---

### 142. Testovi ne smeju da pokrivaju samo filename templating

**Problem:** Broj testova je rastao, ali su svi testovi bili vezani za šablone, pa settings, DXF, email i status logika nisu imale zaštitu.

**Rešenje:** Testirati i:

- `OutputPathPlanner`: kolizije, rezervisana imena, sanitizaciju;
- `SettingsManager`: round-trip, corrupt backup, normalizaciju;
- `DxfExpertEngine`: line/color, spline, missing input;
- `EmailHelper`: prazan recipient i nepostojeći attachment;
- `DocumentStatusMatcher`: released, pending, missing status, user status.

**Rešenje u ovoj reviziji:** Quality gate je **50 passed, 0 failed**, uz build sa **0 warning-a i 0 grešaka**.

**Zašto:** Testovi mere rizik koji je zaista pokriven. Veliki broj istih testova ne dokazuje kvalitet celog proizvoda.

---

### 143. Vulnerability scan se ponavlja posle promene paketa

**Problem:** Raniji scan nije mogao da potvrdi stanje posle izmene netDxf reference-a.

**Rešenje:** Nakon finalne izmene paketa ponovo pokrenuti `dotnet list package --vulnerable --include-transitive` i sačuvati izlaz u evidenciji.

**Zašto:** Rezultat skenera važi samo za stanje dependency grafa u trenutku skeniranja.

---

### 144. Runtime matrica mora da prizna ono što nije testirano

**Problem:** Test samo na Inventor 2027 je mogao da bude pogrešno predstavljen kao potvrda za Inventor 2022–2026 i net48.

**Rešenje:** Izričito odvojiti:

- potvrđeno lokalno,
- potvrđeno online dokumentacijom,
- zahtevo runtime test,
- nije dostupno u okruženju.

**Zašto:** Pouzdan audit ne pretvara pretpostavku u rezultat. Outlook 2016 je prisutan ali bez profila; stari Inventori i net48 ostaju jasno označeni dok se ne testiraju.

---

### 145. Statički audit ne zamenjuje runtime dokaz

**Problem:** Nula `_MISSING_`, praznih catch-ova i `Task.Run` u kodu može da bude ispravna, ali to ne dokazuje da je host učitao taj kod ili da svi UI tokovi rade.

**Rešenje:** Kombinovati:

1. statički scan,
2. clean build,
3. unit testove,
4. vulnerability scan,
5. module hash proveru,
6. runtime logove i ručni testovi,
7. deploy hash proveru.

**Zašto:** Svaki sloj otkriva drugačiju klasu grešaka. Samo zajednički daju odgovor „radi".

### 146. Runtime Cancel test poništava statično „no-op dispatcher" pravilo

**Problem:** Build i testovi su prolazili, ali je batch ignorisao Cancel i progres nije bio vidljiv.

**Rešenje:** Vratiti `Dispatcher.Invoke(() => { }, DispatcherPriority.Background)` između dokumenata i posle progress ažuriranja. Ne koristiti `Task.Run` za Inventor COM.

**Zašto:** Samo runtime dokaz otkriva da WPF ne obrađuje input/render poruke tokom duge sinhrone STA petlje. Cancel test se zaustavio na `10/117`.

---

### 147. Success ugovor mora biti `OK: <putanja>`

**Problem:** Export je bio uspešan, ali UI ga je prikazao kao neuspeh.

**Uzrok:** Interni helperi su vraćali `OK`, a pozivoci su očekivali `OK:`.

**Rešenje:** Svi uspešni povratci koriste `return "OK: " + outputPath;`.

**Zašto:** String protokol je deo javnog ugovora između Engines i UI sloja. Samo `OK:` se tumači kao uspeh i omogućava praćenje izlaznog fajla.

---

### 148. ACI 256 se ne prosleđuje direktno netDxf `AciColor`

**Problem:** DXF Expert je pao sa `Accepted color index values range from 1 to 255` za vrednost `256`.

**Rešenje:** Nevažeći indeks boje se najpre resolvuje kroz boju sloja entiteta, a zatim koristi fallback `7`.

**Zašto:** ACI `256` predstavlja ByLayer stil, ne konkretnu boju koju netDxf konstruktor prihvata. Normalizacija mora da se desi pre kreiranja `AciColor`.

---

### 149. Raster drawing view blokira DXF izvoz

**Problem:** Inventor DXF `Save Copy As` vraća `E_FAIL` iako je API poziv ispravan.

**Rešenje:** U drawing-u izvršiti `Make All Views Precise`, pa ponoviti DXF izvoz.

**Zašto:** Raster view ne može da se pretvori u precizne DXF entitete. Autodesk dokumentacija i runtime test potvrđuju da je problem u tipu view-a, ne u `TranslatorAddIn` putanji.

---

### 150. Structural batch mora biti eksplicitan i uključiti root

**Problem:** Depth i skip opcije nisu imale efekta jer su se uz structural traversal uvek dodavali svi otvoreni dokumenti. Root dokument je nedostajao.

**Rešenje:** Dodati `Export active document as structural batch`, učitati listu isključivo iz traversal-a kada je aktivan, dodati root kao prvu stavku i ponovo učitavati listu pri promeni depth/skip opcija. Režim podržava drawing, assembly i part dokumente.

**Zašto:** Basic Batch i Structural Batch su različiti režimi. Eksplicitan režim sprečava mešanje, a root obezbeđuje redosled „assembly before parts".

---

### 151. UI izbori moraju biti persistovani i konzistentni

**Problem:** Format i document-type checkbox-i se nisu pamtili, Recent Folders nije primenio već selektovanu stavku, a Settings i Run Export su duplirali iste formate.

**Rešenje:** Čuvati sve izbore u `UserSettings`; koristiti `DropDownClosed` za Recent Folders; ostaviti formate samo u Run Export; dodati `Escape` za Settings.

**Zašto:** Ponašanje mora da bude predvidljivo između sesija. Jedan izvor podešavanja sprečava divergenciju, a poseban event rešava WPF slučaj kada `SelectionChanged` ne fire.

---

### 152. Email polja su opciona, a Outlook profil se proverava pre COM-a

**Problem:** Prazni recipients/subject/body blokiraju email, a nevalidna adresa pokreće Outlook. Kod nas je Outlook 2016 bio prisutan bez profila pa se otvara setup čarobnjak.

**Rešenje:** Dozvoliti prazna polja; validirati samo ne-prazne adrese; proveriti `DefaultProfile` pre `Outlook.Application`; vratiti jasnu grešku kada Outlook nije dostupan.

**Zašto:** Korisnik može ručno da unese To/Subject/Body, ali aplikacija ne sme da pokrene nevalidnu operaciju ni Outlook setup.

---

### 153. Engleski UI audit traži inventar stringova

**Problem:** Pretraga samo za `čćžšđ` propušta srpske reči bez diakritike.

**Rešenje:** Izvaditi sve `Content`, `Text`, `ToolTip`, `Header`, status, log i return stringove iz XAML/C# fajlova, sortirati unique vrednosti i pregledati ih ručno.

**Zašto:** Jezik ne može pouzdano da se proverava samo po karakterima. Inventar user-visible stringova daje kompletan pregled i sprečava skrivene srpske poruke.

---

---

---

## DEO 22: Structural drawing export, selekcija i verifikacija (lekcije 154–163)

### 154. `DrawingDocument.Model` ne postoji u native API-ju

**Problem:** Pokušali smo da iz drawinga uzmemo model preko `rootDoc.Model`, ali COM objekat nema to svojstvo.

**Rešenje:** Model se pronalazi kroz drawing view: `DrawingView.ReferencedDocumentDescriptor.ReferencedDocument`.

**Zašto:** Native Inventor API izlaže model preko view-a, ne kao direktno `Model` svojstvo drawing dokumenta.

---

### 155. UI projekat nema Inventor Interop referencu

**Problem:** Eksplicitni cast `(Inventor.DrawingDocument)rootDoc` pravi CS0246 u UI projektu.

**Rešenje:** Koristiti `dynamic` i COM reflection `InvokeMember` za `ReferencedDocuments` i `Sheets`.

**Zašto:** UI sloj ostaje nezavisan od Inventor Interop tipova, dok i dalje može da čita COM svojstva u runtime-u.

---

### 156. MSBuild timestamp keš može da sakrije novi source

**Problem:** Source iz ZIP-a imao je stariji timestamp od DLL-a, pa je build prijavljivao uspeh bez stvarne rekompilacije.

**Rešenje:** Kopirati fajl, postaviti novi `LastWriteTime`, koristiti `-t:Rebuild` i proveriti hash ili stringove u DLL-u pre deploy-a.

**Zašto:** Build status sam po sebi nije dokaz da je najnoviji source ušao u artefakt.

---

### 157. Verifikacija artefakta pre deploy-a

**Problem:** Installed i publish DLL imali su identičan, ali stari hash.

**Rešenje:** Pre deploy-a proveriti da build DLL sadrži nove ključne stringove i da se hash poklapa sa instaliranom kopijom.

**Zašto:** Hash poklapanje između stare dve kopije ne dokazuje da je novi kod uopšte build-ovan.

---

### 158. PDFsharp `ReadOnly` režim je obsolete

**Problem:** `PdfDocumentOpenMode.ReadOnly` daje CS0618 i nije implementiran u korišćenoj PDFsharp verziji.

**Rešenje:** Koristiti `PdfDocumentOpenMode.Import`.

**Zašto:** Import režim je podržan način za čitanje PDF dokumenta u toj verziji biblioteke.

---

### 159. netDxf `DrawingEntities` ne izlaže `Count` direktno

**Problem:** `document.Entities.Count` i `foreach` direktno preko `DrawingEntities` ne kompajliraju se.

**Rešenje:** Koristiti `document.Entities.All` za enumeraciju entiteta.

**Zašto:** `DrawingEntities` je grupisani API, a `All` je stvarni `IEnumerable<EntityObject>` pogled.

---

### 160. Inventor DXF može imati nepoznat `$ACADVER`

**Problem:** netDxf odbija neke Inventor DXF fajlove sa `DXF file version not supported: Unknown`.

**Rešenje:** Ako parser pukne, proveriti osnovnu strukturu: `SECTION` na početku i `EOF` na kraju.

**Zašto:** Verified DXF ne sme da padne samo zato što parser ne poznaje tavlju verzije koju Inventor koristi.

---

### 161. STEP header ne sme da se proverava preko `Contains`

**Problem:** `END-ISO-10303-21` sadrži podstring `ISO-10303-21`, pa kratak neispravan fajl prolazi kao ispravan.

**Rešenje:** Proveriti da fajl **počinje** sa `ISO-10303-21;` nakon trim-a.

**Zašto:** Header i footer imaju različitu ulogu; podstring nije dovoljan dokaz da header postoji.

---

### 162. Selekcija dokumenata mora da bude deo preview logike

**Problem:** Checkbox selekcija je vizuelno radila, ali preview i Export All nisu pratili isti izbor.

**Rešenje:** `DocItem.IsSelected` koristi `INotifyPropertyChanged`; preview i batch koriste `Where(item => item.IsSelected)`.

**Zašto:** Korisnik mora da vidi i izvozi isti skup dokumenata koji je izabrao.

---

### 163. Drawing structural export zahteva view-based model discovery

**Problem:** `ReferencedDocuments` je u testu bio prazan, pa je drawing structural lista sadržala samo drawing.

**Rešenje:** Koristiti `ReferencedDocuments` kao prvi put, a zatim fallback kroz sve sheet-ove i `DrawingViews` do `ReferencedDocumentDescriptor.ReferencedDocument`.

**Zašto:** Drawing view je najpouzdaniji native API ulaz ka modelu koji drawing koristi, posebno kada su dokumenti već u memoriji.

---

## DEO 23: Zaštita, dokumentacija i operativni postupci (lekcije 164–170)

### 164. Višestruki `.addin` manifesti u `ApplicationPlugins` blokiraju novu verziju

**Problem:** Build je prolazio, deploy hash je bio `source==deploy`, a Inventor je i dalje prikazivao staro ponašanje. Uzrok: backup folderi `ExpertExport-backup-*` u `C:\ProgramData\Autodesk\ApplicationPlugins\` su sadržali `ExpertExport.Inventor.addin` sa istim `ClassId` GUID-om. Inventor skenira sve `*.addin` fajlove u scan putanjama i može da učita nedefinisanu verziju.

**Rešenje:** Premestiti backup foldere van `ApplicationPlugins`, npr. u `D:\Projects\Autodesk\Add-in\backups\disabled-manifests\`. Preimenovanje foldera unistar `ApplicationPlugins` ne pomaže jer Inventor skenira po sadržaju `*.addin` fajlova, ne po imenu foldera.

**Dijagnostika:**

```powershell
Get-ChildItem 'C:\ProgramData\Autodesk\ApplicationPlugins' `
    -Recurse -File -Filter '*.addin' |
    Select-Object FullName

Get-Process Inventor |
    ForEach-Object {
        $_.Modules |
            Where-Object { $_.FileName -match 'InventorExport|ExpertExport' } |
            Select-Object ModuleName, FileName
    }
```

**Zašto:** Dupliran `ClassId` GUID daje nedefinisano ponašanje učitavanja. Build i hash poređenje ne mere ono što host proces zaista učita. Runtime dokaz zahteva i module inspection i prebrojavanje manifesta.

---

### 165. String literali u .NET DLL-u su UTF-16 — ASCII search daje lažno negativan

**Problem:** `[System.Text.Encoding]::ASCII.GetBytes/GetString` nad DLL bajtovima je dao `NO` za `RUNTIME PROBE`, iako je string postojao u assembly-ju. Lažno negativan rezultat je doveo do pogrešne dijagnoze da kod nije build-ovan.

**Rešenje:** Koristiti Unicode dekodiranje:

```powershell
[System.Text.Encoding]::Unicode.GetString($bytes) -match "RUNTIME PROBE"
```

**Zašto:** .NET metadata string heap je UTF-16, sa 2 bajta po karakteru. ASCII dekodiranje presvaki drugi bajt kao nul i razbija literal.

---

### 166. ConfuserEx v1.0 nije pouzdan za .NET 8/WPF stack

**Problem:** ConfuserEx v1.0.0 je pri obfuskaciji `InventorExport.Core.dll` i `InventorExport.Engines.dll` učitavao .NET Framework `System.Runtime` iz GAC umesto .NET 8 reference assembly-ja. Padalo je sa `Could not resolve type: System.StringComparer (System.Runtime, Version=8.0.0.0...)`.

**Rešenje:** Ne koristiti ConfuserEx v1.0 za ovaj projekat. Ako se obfuskacija ikada proba, prvo je testirati na izolovanom .NET 8/WPF primeru sa potpunom kontrolom zavisnosti.

**Zašto:** Obfuskator može da prođe build, ali da razbije runtime zbog pogrešne rezolucije assembly-ja. Stabilan add-in je važniji od prividne zaštite.

---

### 167. Dokumentacija mora da odgovara trenutnom release-u

**Problem:** Sačuvani diff je opisivao v0.9.0 i 34/34 testova, dok je proizvod već bio v0.10.0 sa 50/50 testova.

**Rešenje:** Stare dokumentacione izmene čuvati kao patch ili arhivu, ne committovati kao trenutno stanje. Pre release-a proveriti verziju proizvoda, broj testova i status runtime matrice.

**Zašto:** Dokument koji izgleda aktuelan, ali je zastareo, je opasniji od stare arhivirane verzije jer drugi AI može da donese pogrešne odluke.

---

### 168. PowerShell promenljive mogu da se sudaraju u interaktivnoj sesiji

**Problem:** U interaktivnoj PowerShell sesiji promenljiva `$manifest` već je bila `System.Xml.XmlDocument`, pa je dodela stringa pala sa `MetadataError`.

**Rešenje:** U direktnim komandama koristiti specifična imena poput `$addinFile`, `$repoPath`, `$auditPath`, `$archivePath`.

**Zašto:** PowerShell sesija čuva globalne i modulske varijable. Neutralno ime može biti zauzeto, naročito u dugoj sesiji sa više AI agenata.

---

### 169. LF → CRLF upozorenja nisu oštećenje fajla

**Problem:** Git je pri `add`/`commit` prijavljivao `LF will be replaced by CRLF the next time Git touches it`.

**Rešenje:** Ne paničiti i ne prepisivati fajlove ručno. To je normalna Windows normalizacija. Ako se želi stabilan politički stav, dodati `.gitattributes`.

**Zašto:** Upozorenje govori o normalizaciji krajova linija, ne o gubitku sadržaja ili oštećenju dokumenta.

---

### 170. Artifact housekeeping mora biti deo release procesa

**Problem:** `D:\www` i root projektnog foldera su se napunili stariim deploy skriptama, DLL-ovima, paketima i ConfuserEx fajlovima.

**Rešenje:** Nakon release-a uraditi audit i podelu:

- `Distribution` — samo finalni paket i hash;
- `Archive` — istorijski fajlovi;
- `scripts` — reusable skripte;
- `documents` — handoff i dokumentacija.

**Zašto:** Kada su svi fajlovi u jednom root folderu, lako je deploy-ovati pogrešan DLL, izgubiti aktuelnu verziju ili slučajno objaviti zastareo artefakt.


DEO 24: Eksterni forumski dokazi (lekcija 171)
### 171. WinForms UI se rusi pri .NET tranziciji — WPF biblioteka je ispravan izbor
Problem: hollypapp65 (Autodesk forum, 2026-12-03), vlasnik add-in-a od 2012–2017, prijavljuje "Old Windows form doesn't work in IV2026" i "Do need to update it to .NET 10". Njegov ribbon: 5 malih ikonica — Export PDF, Export DWG, Export DXF, Export WEB, Export Folder.
Rešenje: Nasa arhitektura vec primenjuje pravilo — WPF kao Library bez App.xaml (master §0.6 #03), net8/net10 payloadovi po verziji domacina (§11.2). Nema sta da se menja u kodu.
Zašto: Eksterni dokaz iz tuđe produkcije da WinForms u Inventor domaćinu ne preživljava .NET tranziciju. Status: forum testimonial (provera 2026-12-04), NIJE nas empirijski test.
Dodatno: per-format ribbon dugmad sa malim ikonama su nezavisno potvrdjen UX obrazac — ToDoT CA ima iste Export DXF/PDF/DWG/DWF dugmad na App Store-u.
AŽURIRANI KLJUČNI PRINCIPI

### Inventor API i arhitektura

1. **Jednostavnost:** `Document.SaveAs()` umesto komplikovanog `TranslatorAddIn` pristupa (80% slučajeva)
2. **Robusnost:** puni qualified name-ovi za konflikte namespace-ova (`System.IO.Path`, ne `Path`)
3. **Ekstenzija > Enum:** za detekciju tipa dokumenta koristiti ekstenziju fajla
4. **Single Responsibility:** jedan fajl = jedna klasa
5. **Engines izolovan:** `net48; netstandard2.1`, bez Inventor reference — testabilno van Inventora
6. **Reflection:** za komunikaciju između assembly-ja bez circular dependency; keširati `MethodInfo`
7. **1-based COM indeksiranje:** `docs.Item(1)` do `docs.Item(N)`
8. **STA thread za COM:** nikada `Task.Run` za Inventor pozive
9. **Nikada `Marshal.ReleaseComObject`** — samo `doc.Close(true)`
10. **Null-check za `dynamic`** pre svakog poziva

### Šabloni i imena fajlova

11. **Alias mapping:** kratka imena tokena mapirati na stvarna imena svojstava
12. **Tri nivoa rezolucije:** direktno → alias → normalizovano
13. **Sanitizacija:** uvek čistiti ime fajla od nedozvoljenih karaktera — **uključujući `:` iz vremenskih tokena**
14. **Fallback:** prazan string umesto `_MISSING_` + kolaps underscore-a + trim
15. **Dijagnostika odvojeno od imena:** `UnresolvedTokenCount`, ne pretraga teksta imena
16. **`{date:iso}` i `{time:iso}`** za imena fajlova — bezbedni karakteri, hronološko sortiranje

### WPF i UI

17. **ObservableCollection + INotifyPropertyChanged** umesto `Items.Refresh()`
18. **Mock podaci** za preview bez pristupa Inventor objektu — po dizajnu, ne bug
19. **Partial success:** ako jedan format ne uspe, nastavi sa sledećim
20. **Cancel dugme** uvek enabled u XAML-u; code-behind menja tekst u „Close"
21. **UI updates između stavki** — obavezan `Dispatcher.Invoke` pump na `Background` prioritetu (#146)
22. **`finally` cleanup:** reset UI stanja i `ScreenUpdating` čak i na exception
23. **`ShowInTaskbar=False` + `CenterOwner`:** Inventor dijalozi kao child prozori
24. **Environment-Aware UI:** filtriraj formate po tipu aktivnog dokumenta
25. **Event-driven UI:** zajednički handler za slične event-e
26. **Recent Folders:** zajednički za Settings i Run Export, instant persistencija

### Manifest i deploy

27. **`.addin` manifest:** case-sensitive XML; uvek uporediti sa radnim primerom
28. **Kanonsko ime:** `ExpertExport.Inventor.addin`
29. **Bez `FullClassName`** u legacy formatu
30. **Source control:** `.addin` fajl mora biti u Git-u
31. **ProgramData za add-in:** `{commonappdata}` u Inno Setup-u, **ne `{autopf}`**
32. **Registry i COM nisu obavezni** za Inventor 2025+
33. **AppId GUID jedinstven** po installer-u — ne placeholder iz tutorijala
34. **`/SILENT` `/VERYSILENT`** za automatizovani deployment

### Inno Setup (provereno online 2026-12-01)

35. **`ArchitecturesInstallIn64BitMode` je PRAVO ime direktive** — proširena u 6.3+, **nije uklonjena**
36. **`ArchitecturesInstallModeIn64Mode` NE POSTOJI** — izobličeno ime koje izaziva „unknown directive"
37. **`ArchitecturesAllowed=x64` je dovoljno** za 64-bit instalaciju

### CI/CD (provereno online 2026-12-01)

38. **`softprops/action-gh-release@v3`** — v1 i v2 su na penzionisanom Node runtime-u; Node 20 uklonjen sa runner-a 2026-09-23
39. **`permissions: contents: write`** obavezno za release kreiranje
40. **Tag-ovi su immutable** — nikada ne recikliraj ime
41. **Workflow koristi fajl sa tag commit-a** — ne sa latest main-a
42. **Dinamičko pronalaženje alata** — ne hardkoduj putanje na runner-u
43. **`$env:GITHUB_OUTPUT`** — komunikacija između step-ova
44. **Artifact ≠ Release asset** — artifact privremen (30 dana), release asset trajan
45. **`workflow_dispatch`** — sigurnosna mreža kada tag ne trigger-uje
46. **Workflow verziju čita iz tag-a** — ne hardkodovati u kodu

### SemVer i Git

47. **`0.x.x` za razvoj, `1.0.0` za tržište** — nikada ne kreni od 1.0.0 ako proizvod nije spreman
48. **Verzija dokumenta ≠ verzija proizvoda** — spec ima svoju liniju
49. **Changelog je obavezan** za svaku verziju
50. **Minor za feature-e, patch za bug fix-ove** — poštuj SemVer striktno
51. **Conventional Commits:** `feat:`, `fix:`, `docs:`, `refactor:`, `chore:`
52. **Annotated tag-ovi:** uvek `-a` flag
53. **`gh` CLI** — brži od web UI-ja, skriptabilno
54. **`git rm --cached`** — ukloni iz tracking-a, čuvaj lokalno
55. **`.gitignore` za build output** — ali `.addin` NE spada u build output

### PowerShell i dokumentacija

56. **Single-quote here-stringovi** za C# kod u PowerShell-u
57. **UTF-8 bez BOM** za `.cs`, `.json`, `.md`, `.xml`; **sa BOM** za `.ps1`
58. **Multiline here-string ne radi u interaktivnom terminalu** — nizovi linija + `-join`, ili `.ps1` fajl
59. **Fenced blokovi NE u here-stringovima** — lome se u chat-u
60. **YAML razmaci:** uvek 2 razmaka, nikada tabovi
61. **`[xml]` parser umesto regex-a** za XML manipulaciju
62. **`Environment.NewLine`** umesto literala `"\r\n"` u primerima koda
63. **`-replace` nad prozom je krhak** — markdown formatiranje lome obrasce; globalna zamena pravi samoprotivrečne zabrane
64. **Verifikacioni obrazac mora biti tolerantan na formatiranje** — inače daje lažne nule

### Kvalitet i proces

65. **MVP iterativno:** fajl po fajl, testiraj svaku iteraciju
66. **Konstante centralizovane** — promena boje = 1 linija
67. **Logovanje u `%TEMP%`** — bez debuggera, uvek dostupan
68. **`catch` sa logovanjem** — nikada prazan catch osim za samo logovanje
69. **Version tracking** u imenu output fajlova (ne u imenu podešavanja/manifesta)
70. **Dokumentacija kao kod** — commit, verzioniraj, review
71. **Spoljne tvrdnje se proveravaju, ne pamte** — anegdota nije pravilo
72. **`Custom.cus` ne kreirati ručno** — pustiti Inventor kroz UI
73. **WPF null guard:** Svaki event handler koji pristupa poljima posle `InitializeComponent()` mora imati null guard (#113)
74. **WPF ComboBox tema:** `Background` se ignoriše bez eksplicitnog `ControlTemplate`-a (#114)
75. **PowerShell .NET:** Uvek apsolutne putanje u `[System.IO.File]` pozivima (`Set-Location` ne menja `Environment.CurrentDirectory`) (#112)
76. **Runtime identity:** proveriti hash i putanju DLL-a koji je host zaista učitao, broj `.addin` manifesta i module listu procesa (#118, #164)
77. **Preview = export:** deliti algoritam i rezervaciju jedinstvenih putanja (#119)
78. **Dijagnostika odvojeno:** `UnresolvedTokenCount` i `UsedDocumentFallback`, ne `_MISSING_` u tekstu (#120)
79. **Različiti konteksti:** `ResolveText` za email bez document fallback-a (#121)
80. **Validnost + jedinstvenost:** sanitizacija, rezervisana imena i kolizije u `OutputPathPlanner` (#122)
81. **Puna putanja:** identitet dokumenta je `FullName`, ne `FileName` (#123)
82. **Atomični upis:** temp fajl + `File.Replace`/`File.Move`, corrupt backup (#124)
83. **Lifecycle:** deaktivacija odjavljuje event handler-e (#125)
84. **Status filter:** čista, testabilna logika sa PropID 40 i 17 (#128)
85. **ZIP/email:** samo `_exportedFiles` iz tekuće sesije (#133)
86. **Email:** validacija pre Outlook COM kreiranja; cleanup u `finally`; opciona polja i Outlook profile guard (#134, #152)
87. **Escape:** prvo cancel aktivne operacije, pa close (#135)
88. **Ispravan NuGet asset:** ne kriti se `NU1701` kada se uzrok može ukloniti (#136)
89. **`--no-incremental`:** obavezno za finalnu build verifikaciju (#141)
90. **Testovi šireg obima:** settings, DXF, email, status i path planiranje (#142)
91. **Poštena matrica:** razlikovati potvrđeno, dokumentovano i netestirano (#144)
92. **Slojevi dokaza:** static audit + build + tests + scan + module hash + runtime (#145)
93. **Backup manifesti:** backup folderi sa `.addin` fajlovima nikada ne ostaju u `ApplicationPlugins` (#164)
94. **Obfuskacija:** stari obfuskatori se ne koriste bez dokaza da podržavaju tačan .NET/WPF stack (#166)
95. **Dokumentacija:** dokumentacija mora da odgovara trenutnom release-u i broju testova (#167)
96. **PowerShell:** u interaktivnim sesijama koristiti specifična imena promenljivih (#168)
97. **Artifakti:** `Distribution`, `Archive`, `scripts` i `documents` se drže odvojeno (#170)

---

## STATUS DOKUMENTA

Dokument je usklađen sa poslednjim stabilnim release-om. Build, testovi i runtime provere su dokumentovani u odgovarajućim lekcijama.
---

## NAPOMENA O VERZIONISANJU

Ovaj dokument beleži lekcije iz razvoja koji je krenuo sa pogrešnim verzionisanjem (`v1.0.0` umesto `v0.1.0`). Svi stari tag-ovi (v1.0.0 → v1.1.0) su obrisani i zamenjeni sa ispravnim `v0.1.0`.

**Od sada se poštuje SemVer:**
- `0.x.x` = razvoj (proizvod još nije na tržištu)
- `1.0.0` = TEK kada je spreman za prve korisnike
- `2.0.0` = breaking changes nakon launch-a

**Verzija dokumenta ne odgovara verziji proizvoda.** `Lekcije.md` koristi kanonsku numeraciju lekcija i ne nosi posebni semver. Verziju proizvoda određuje centralni build i release proces: pre prvog stabilnog izdanja koristi se `0.x.x`, prvo stabilno izdanje je `1.0.0`, a nakon toga važi SemVer 2.0.0. Vlasnik može eksplicitnom komandom da nadjača verziju.

---

## NAPOMENA O NUMERACIJI

**Numeracija je kanonska i ne sme se menjati.** Nove lekcije se dodaju na kraj (116+).

**Dva sukoba su resolve-ovana u ovoj reviziji:**

1. **Pomak za 2 u starom masteru:** stariji `Add-Ins.md` §4 koristio je `#36/#37` za batch aktivaciju/prekidanje. Kanonska numeracija (iz ovog dokumenta) je **`#38/#39`**. Reference u masteru treba ispraviti.

2. **Kolizija 107–110:** u jednoj reviziji mastera izmišljene su lekcije 107–110 kao „softprops v3, Inno direktiva, Windows 11, .NET 9 EOL". **Ali ovaj dokument već ima 107–110** — i to su prave razvojne lekcije (Environment-Aware UI, `.addin` u Git-u, Recent Folders, novi tokeni). **Zadržana je disk verzija.** Četiri online nalaza nisu nove lekcije nego:
   - ispravka **#47** (Inno direktiva)
   - ispravka **#51** (softprops v3)
   - dve činjenice za master **§0.4** (Windows 11 za 2027, .NET 9 EOL)

---

## LOKACIJA DOKUMENTA

Ovaj fajl se nalazi na: **`D:\Projects\Autodesk\Add-in\Lekcije.md`**

Van projekta (`Expert Export\`) jer je globalni dokument koji se koristi i za druge Autodesk projekte.

**Podela odgovornosti:**
- `Add-Ins.md` → SSOT za pravila, arhitekturu, skripte, cenovnu politiku
- **`Lekcije.md`** → SSOT za sve empirijske lekcije (ovaj dokument)
- `Expert Export.md` → SSOT za motore, verifikaciju, tokene, UI tog proizvoda

Master i specifikacija **ne dupliciraju lekcije** — samo referenciraju ovaj dokument.

---

## ZAHVALNOST

Ova dokumentacija je nastala kroz iterativni razvoj sa AI asistentom. Svaka lekcija predstavlja stvarni problem rešen u produkciji. Format **Problem → Rešenje → Zašto** omogućava brzo pronalaženje odgovora kada se isti problem pojavi ponovo.

**Ključna lekcija:** Dokumentuj sve. Ako nije u `Lekcije.md`, nije naučeno.

**Druga ključna lekcija (iz ove revizije):** Dokument je ulaz za drugog AI-a koji gradi proizvod. Greška u dokumentu postaje greška u kodu. **Samoprotivrečna zabrana je gora od nikakve zabrane.** Zato: spoljne tvrdnje proveriti online, a ne pretvarati anegdotu u pravilo.



DEO 24: v11 Arhitektura (lekcije 172–179)

### 172. ExportSessionState lifecycle

**Problem:** MainExportWindow je držao CancellationTokenSource i HashSet exported fajlova direktno. Single i batch export su imali dupliciranu logiku.

**Rešenje:** Novi fajl `ExportSessionState.cs` centralizuje `IsRunning`, `IsCancellationRequested`, `ExportedFiles`, `TryStart()`, `Cancel()`, `Complete()`, `TrackExportedFile()`. Single i batch export koriste isti session state.

**Zašto:** Jedan izvor istine za lifecycle. Cancel/Escape ne zatvaraju prozor dok je export aktivan. Zip/Email koriste kompletan session file set, ne trenutno selektovane formate.

**Testovi:** 5 lifecycle testova u `ExportSessionStateTests.cs`.

---

### 173. ExportFormatCapabilities centralizacija

**Problem:** Vidljivost formata je bila raspršena po UI kodu. Mixed batch je nudio sve formate bez provere.

**Rešenje:** `ExportFormatCapabilities` helper centralizuje pravila: PDF=sve, DXF=Part/Assembly/Drawing, STEP/STL=Part/Assembly, Presentation nema STL.

**Zašto:** UI računa allowed formats iz selektovanih dokumenata. Drawing-only ne nudi STEP/STL. Presentation-only ne nudi STL. Mixed selection nudi union podržanih formata.

---

### 174. DocumentCollector associated drawing

**Problem:** Associated drawing lookup nije imao eksplicitan dynamic app argument. Path fallback je vraćao string gde se očekivao COM Document.

**Rešenje:** `DocumentCollector` koristi eksplicitan dynamic app argument. Path fallback koristi `app.Documents.Open`. TODO: verify API za Inventor 2022/2026/2027.

**Zašto:** Inventor 2027 zahteva net10.0-windows. API može da se razlikuje između verzija.

---

### 175. DxfExpertEngine: color separation opt-in + layer reuse

**Problem:** Color separation je prepisivala originalne layer-e by default. Postojeći Color_N layer nije bio reuse-ovan; entities su mogle da referenciraju detached layer object.

**Rešenje:** Color separation je opt-in (disabled by default). Spline precision je konfigurabilna i range-checked. Postojeći Color_N layer se reuse-uje umesto kreiranja detached layer objekta.

**Test:** `DxfExpertEngineTests.ExistingColorLayerIsReusedInsteadOfDetached`.

---

### 176. ExportVerifier: fail-closed DWG + DXF fallback dijagnostika

**Problem:** DWG signature read failures su mogle da prođu kroz marker-based success. DXF fallback je gutao exception.

**Rešenje:** DWG signature read je fail-closed. DXF fallback čuva parser i fallback exception u poruci. STEP verification je marker-only.

**Zašto:** Korisnici ne treba da overtrust-uju geometry. DXF fallback mora biti prikazan kao PassedWithFallback.

---

### 177. EmailHelper: COMException cleanup

**Problem:** Outlook-unavailable COMException path nije zatvarao partially created mail item.

**Rešenje:** COMException filter sada zatvara mail item pre logovanja Outlook-unavailable rezultata.

**Zašto:** COM object ne sme da ostane do shutdown-a procesa.

---

### 178. StandardAddInServer: InternalName reuse

**Problem:** Activation failures su bile silent. Ribbon creation nije bio proven idempotent across reloads.

**Rešenje:** Button definitions se reuse-uju po InternalName. Event handler se unsubscribe pa subscribe da ne bi bilo duplih handlera. Ribbon tab/panel reuse je predložen preko InternalName. Dynamic property access se koristi za neizvesne API properties.

**TODO:** Runtime testirati na Inventor 2022/2026/2027: da li InternalName postoji i radi, da li se tab/panel reuse-uju, da li se dugmad ne dupliraju, da li handler ide na aktuelnu add-in instancu.

---

### 179. AddInDefinition: uklonjena netačna tvrdnja

**Problem:** Description je tvrdio "auto-fix" funkcionalnost koja nije implementirana.

**Rešenje:** Uklonjena netačna tvrdnja iz description-a. Product metadata je ograničen na implementirano ponašanje.

**Zašto:** Misleading product metadata može da dovede do pogrešnih očekivanja korisnika.

## DEO 25: Release engineering i signing (lekcije 180–187)

### 180. Signing infrastructure: self-signed dev test, OV deferred
Problem: Production signing zahteva OV sertifikat (~/god).
Rešenje: Self-signed certifikat za dev test (39/39 DLL-ova + installer VALID). OV deferred dok ne krene revenue.
Docs: docs/SIGNING.md. Script: scripts/Sign-ExpertExport.ps1.
Zašto: OV je trošak koji se ne isplati dok nema revenue. Self-signed dokazuje da signing pipeline radi.

### 181. SBOM proširenje: 6→13 komponenti + SHA256 hash-ovi
Problem: SBOM je imao samo 6 direktnih zavisnosti.
Rešenje: Proširen na 13 komponenti (uključujući tranzitivne: System.Text.Json, Microsoft.CSharp, etc.). Dodati SHA256 hash-ovi za svih 19 DLL-ova u publish folderu. CycloneDX 1.5 format.
Zašto: SBOM mora da reflektuje stvarno stanje dependency grafa za security audit.

### 182. Release automation: 10/10 gates implementirano
Problem: Release script je imao 5/10 gates.
Rešenje: Dodati WAE gate, test gate, signature verification, SBOM generation, rollback procedure. Svi gate-ovi: clean tree, WAE, test, publish, interop guard, signature, SBOM, hash manifest, release notes, rollback.
Zašto: Release mora biti reproducibilan i verifikovan pre svakog publish-a.

### 183. Data handling policy: retention, email, compliance
Problem: Nije bilo dokumentovane politike za logove i podatke.
Rešenje: docs/DATA-HANDLING.md — logovi 30 dana retention, email attachment validation pre COM, GDPR/CCPA compliance, license fingerprint SHA256.
Zašto: Korisnici i regulatorni zahtevi zahtevaju jasnu politiku rukovanja podacima.

### 184. Git cleanup: 4691→75 fajlova
Problem: Initial commit je uključivao logs/, models/, SmartVisibility/, artifacts/ (4691 fajlova).
Rešenje: .gitignore ažuriran, soft reset, clean commit sa samo source/test/docs/installer/lib/scripts (75 fajlova).
Zašto: Repo mora da sadrži samo relevantne fajlove — logs i modeli ne pripadaju u source control.

### 185. Feature completeness: 19/19 implementirano
Problem: Nije bilo jasno koje funkcionalnosti su implementirane.
Rešenje: Audit svih 19 planiranih funkcionalnosti (PDF/DXF/STEP/STL export, single/batch, ZIP, email, settings, licensing, localization, document collection, format filtering, verification, templates, status display, cancel/escape, about, feedback). Sve 19/19 PASS.
Zašto: Pre release-a mora biti jasno šta je gotovo, a šta ne.

### 186. Authoritative publisher: lokalni script, CI disabled
Problem: Dva release puta (lokalni script + CI) mogu da kreiraju konfliktne asset-e.
Rešenje: Lokalni script (ExpertExport-Release-Automation-v1.2.ps1) je authoritative. CI release job disabled (if: false). Razlog: Signing DEFERRED, Interop legal OPEN.
Zašto: Jedan izvor istine za release sprečava konfliktne verzije.

### 187. Runtime delivery: multi-target (net48 + net8 + net10)

**Problem:** Jedan payload ne može pouzdano da pokrije Inventor 2022–2027.

**Rešenje:** `net48` za 2022–2024, `net8.0-windows` za 2025–2026, `net10.0-windows` za 2027. Prema handoveru, net8 je stable payload, a net10 je canary.

**Zašto:** Inventor host runtime se menja tokom generacija; jedna izgradnja za sve nije pouzdana.

**Pravilo:** Stabilni payload i canary se testiraju odvojeno, a rezultati se nikada ne mešaju.

**Napomena:** Novija ROLE pravila nameću net10 kao primarni cilj za 2025.5+, 2026.4+ i 2027+, a App Store pakovanje net48 + net10. Ta politika mora biti usklađena sa stvarnim payload-om pre tvrdnje o stable/canary statusu.



---

## DEO 26: Post-audit v0.12.0 (lekcije 188–198)

### 188. Structural child dokumenti se eksportuju direktnim `SaveAs`, bez `Activate()`

**Problem:** Svaki child dokument u structural batch-u je padao na `doc.Activate()` sa `0x80004005` / unexpected HRESULT.

**Rešenje:** Ukloniti `Activate()` iz `ExportHelper.ExportWithInventor` i pozvati direktan `SaveAs` nad child dokumentom.

**Zašto:** Referencirani child dokumenti ne moraju da budu aktivni da bi im se izveo `SaveCopyAs`. Aktivacija je bila nepotrebna i nestabilna.

**Dokaz:** Structural runtime test: 77/77 dokumenata uspešno izvezeno.

**Kada ne koristiti:** Ako budući API zahteva aktivan dokument za konkretan translator, to mora biti posebno testirano i dokumentarano.

---

### 189. Backup folderi ispod `ApplicationPlugins` mogu da učitaju stale DLL-ove

**Problem:** Inventor je učitavao stariju verziju dodatka iako je novi bio deploy-ovan.

**Rešenje:** Sve backup mape pomeriti van `C:\ProgramData\Autodesk\ApplicationPlugins`.

**Zašto:** Inventor može da skenira više manifesta ili zadrži reference na backup DLL-ove.

**Pravilo:** Backupovi idu isključivo u `D:\ExpertExport-Deploy-Backups` ili sličnu mapu van deployment foldera.

---

### 190. Aggressive COM release može da onemogući otvaranje Export prozora

**Problem:** Dodavanje dodatnih `Release` poziva u `DocumentCollector` izazvalo je da se Export prozor više ne otvara.

**Rešenje:** Revertovati aggressive release i zadržati samo count caching za `referencedDocuments`, `sheets` i `views`.

**Zašto:** Inventor RCW vlasništvo nije uvek lokalno; release wrapper-a koji je još u upotrebi može da invalidira kasniji rad.

**Pravilo:** Svaka COM lifetime promena zahteva runtime activation i export smoke test.

---

### 191. Async export: file conversion van UI niti, COM ostaje na STA

**Problem:** Dugi export je blokirao UI.

**Rešenje:** Export pipeline koristi `Task.Run`, cancellation i progress, dok se COM document resolution i dalje izvršava na UI/STA niti.

**Zašto:** Inventor COM objekti su STA-sensitive, ali file conversion ne mora da blokira UI.

**Pravilo:** Nikada premeštati COM pozive u radnu nitu samo da bi se „ubrzalo“.

---

### 192. Deterministic build se dokazuje poređenjem hash-eva

**Problem:** Dve build-e nije bilo moguće pouzdano uporediti.

**Rešenje:** `Directory.Build.props` uključuje deterministic build, CI metadata i embed untracked sources.

**Dokaz:** Dve nezavisne Core build-e imale su 0 hash razlika.

**Pravilo:** „Deterministic“ se ne tvrdi samo po flag-u; dokazuje se poređenjem hash-eva.

---

### 193. Production logovi moraju da imaju rotaciju

**Problem:** Log fajlovi su mogli da rastu bez granice.

**Rešenje:** Rotacija na 5 MB i zadržavanje pet arhiviranih logova.

**Zašto:** Dijagnostika mora da ostane korisna bez da zatvori disk.

---

### 194. Output path i filename sanitization su deo export boundary-a

**Problem:** Nevažeći karakteri i rezervisana Windows imena mogu da sruče export ili da naprave neželjene putanje.

**Rešenje:** `IPathSanitizer`, `PathSanitizer` i `SafeOutputPathResolver`.

**Pravilo:** Validacija se radi pre pokretanja conversion-a.

---

### 195. Localization ključevi se testiraju skeniranjem `Loc.T("...")`

**Problem:** Missing resource ključevi su se otkrivali tek u runtime-u.

**Rešenje:** `LocalizationTests.AllLocKeysResolveToResources` skenira source i proverava svaki ključ.

**Dokaz:** 113 ključeva, 0 missing.

---

### 196. `UseInventorAssemblyContext=1` nije dokaz identiteta ALC-a

**Problem:** Manifest je imao vrednost 1, ali nije bilo eksplicitnog runtime dokaza koji je `AssemblyLoadContext` učitao DLL.

**Rešenje:** Dodati runtime dijagnostiku koja beleži ALC identitet i putanju module-a.

**Status:** Otvoreno; ne tvrditi da je ALC potpuno verifikovan dok se ovo ne izmeri.

---

### 197. Deploy nije uspešan dok se SHA256 ne uporedi sa buildom

**Problem:** Postojanje DLL-a u deployment folderu nije dokaz da je najnoviji build tu.

**Rešenje:** Poređenje SHA256 deployovanog `InventorExport.AddIn.dll` sa `bin\Release\<tfm>` hash-om.

**Pravilo:** Folder inspection sam po sebi nije dovoljan.

---

### 198. Zeleni CI ne dokazuje da je HEAD runtime-testiran

**Problem:** PR #2 CI je bio zelen, ali deployment i dalje nije bio trenutni HEAD.

**Rešenje:** CI status i runtime status se vode odvojeno u dokumentaciji.

**Pravilo:** Nikada ne pisati „runtime PASS“ za HEAD ako je testiran stariji deploy.

---

## DEO 27: Status spoljnih tvrdnji — online audit 2026-12-06

**Opseg provere:** provereni su ključne spoljne tvrdnje iz mastera i specifikacije, ne svih 198 empirijskih lekcija. Lokalni i runtime dokazi ostaju odvojeni sloj dokaza.

| Tvrdnja | Status 2026-12-06 | Izvor / napomena |
|---|---|---|
| Inventor 2027 podržava .NET 10 | ✅ Online potvrđeno | Autodesk Support: „Inventor: Requirements for products affected by the Microsoft .NET 10 transition" |
| .NET 8 i .NET 9 EOL 2026-11-10 | ✅ Online potvrđeno | Microsoft .NET Blog: „.NET 8 and .NET 9 will reach End of Support on November 10, 2026" |
| .NET 10 LTS do 2028-11-14 | ✅ Online potvrđeno | Microsoft Lifecycle i zvanična .NET support policy |
| `softprops/action-gh-release@v3` koristi Node 24 | ✅ Online potvrđeno | Zvanični GitHub README i release 3.0.0 |
| PDFsharp 6.5.0+ je AGPL/komercijalan | ✅ Online potvrđeno | Zvanični PDFsharp license i „READ ME Version 6.5" |
| netDxf 3.0.1 postoji | ✅ Online potvrđeno | NuGet flat-container API |
| netDxf repozitorij arhiviran 2023-10-11 | ✅ Online potvrđeno | Zvanični GitHub repozitorijum haplokuon/netDxf |
| `netDxf 3.0.1` asset-i | ✅ Online potvrđeno | Direktna pregledana .nupkg: `net48`, `net6.0` |
| `netDxf.netstandard 3.0.1` asset-i | ✅ Online potvrđeno | Direktna pregledana .nupkg: `net471`, `net48`, `net6.0`, `net8.0`, `netstandard2.0` |
| ManifoldSharp 0.6.0, Apache-2.0, samo `net10.0` | ✅ Online potvrđeno | NuGet flat-container API i direktno pregledan .nupkg |
| Clipper2 2.0.0 | ✅ Online potvrđeno | Zvanična Clipper2 dokumentacija i NuGet |
| Inventor 2027 zahteva samo 64-bit Windows 11 | ⚠️ Konflikt izvora | Autodesk forum i više sekundarnih izvora tvrde Windows 11; jedan Autodesk product-details snippet još pominje Windows 10 i 11. Zvanična support stranica nije moguća direktno da se pročita zbog HTTP 403. Ne označavati kao bezuslovno potvrđeno. |
| `Document.SaveAs(file, true)` = SaveCopyAs | ✅ Delimično potvrđeno | Autodesk Developer Blog i javni API primeri potvrđuju upotrebu; tačna lokalna verzija API-ja i dalje se proverava u hostu |
| Inventor COM je 1-based | 🔬 Empirijski | Lokalni razvojni dokazi; nije nov online dokaz |
| Registry i COM nisu obavezni za Inventor 2025+ | 🔬 Empirijski | Lokalni deployment dokazi; nije nov online dokaz |
| ALC identitet runtime | ❌ Nije potvrđeno | `UseInventorAssemblyContext=1` je konfigurisan, ali identitet nije eksplicitno izmeren |
| Cene konkurenata | 📋 Istorijski podaci | Nisu ponovo proverene 2026-12-06 |

**Pravilo:** spoljna tvrdnja se sme označiti kao online proverena samo kada postoji stvaran izvor i datum provere. Konflikt izvora ostaje konflikt; empirijski lokalni dokaz se ne lažno preimenuje u online proveru.

### Korišćeni izvori (pristupljeno 2026-12-06)

- Autodesk Inventor .NET 10: https://www.autodesk.com/support/technical/article/caas/sfdcarticles/sfdcarticles/Inventor--Requirements-for-products-affected-by-the-Microsoft--NET-10-transition.html
- Microsoft .NET 8/9 EOL: https://devblogs.microsoft.com/dotnet/dotnet-8-and-dotnet-9-will-reach-end-of-support-on-november-10-2026/
- Microsoft .NET support policy: https://dotnet.microsoft.com/en-us/platform/support/policy/dotnet-core
- Microsoft .NET lifecycle: https://learn.microsoft.com/en-us/lifecycle/products/microsoft-net-and-net-core
- softprops/action-gh-release: https://github.com/softprops/action-gh-release i https://github.com/softprops/action-gh-release/releases
- PDFsharp license: https://pdfsharp.net/License.ashx i https://pdfsharp.net/README.ashx
- NuGet netDxf 3.0.1: https://www.nuget.org/packages/netDxf/3.0.1
- NuGet netDxf.netstandard 3.0.1: https://www.nuget.org/packages/netDxf.netstandard/3.0.1
- netDxf repository: https://github.com/haplokuon/netDxf
- NuGet ManifoldSharp 0.6.0: https://www.nuget.org/packages/ManifoldSharp/0.6.0
- NuGet Clipper2 2.0.0: https://www.nuget.org/packages/Clipper2/2.0.0
- Clipper2 documentation: https://www.angusj.com/clipper2/Docs/Overview.htm
- Autodesk SaveAs/SaveCopyAs primer: https://blog.autodesk.io/translating-files-with-the-api/
- Autodesk Inventor 2027 requirements (konflikt Windows 10/11): https://www.autodesk.com/products/inventor/product-details
- Autodesk Inventor forum (Windows 11-only tvrdnja): https://forums.autodesk.com/t5/inventor-forum/a-couple-easy-questions-i-hope/td-p/14162531

---

**KRAJ DOKUMENTA** · `Lekcije.md` · 2026-12-06 · 198 lekcija · iddj27510 (Jugoslav Ilić) · iddj27510@gmail.com

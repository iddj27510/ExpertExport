# 📘 MASTER PLAYBOOK ZA RAZVOJ AUTODESK INVENTOR DODATAKA

**Verzija:** 10.3.0 · **Revizija:** 85 · **Datum:** 2026-12-06  
**Autor:** iddj27510 (Jugoslav Ilić) · iddj27510@gmail.com  
**Putanja:** `D:\Projects\Autodesk\Add-in\Add-Ins.md`  
**Status:** Production-Ready · jedini izvor istine (SSOT) za sve dodatke  
**Poslednja online provera:** 2026-12-06 — ključne Autodesk, Microsoft, NuGet i licencne tvrdnje; statusi i izvori u §0.4

---

## §0 — KONTROLA DOKUMENTA

### §0.1 Identitet

| Polje | Vrednost |
|---|---|
| Naslov | Master Playbook za razvoj Autodesk Inventor dodataka |
| Verzija / revizija | 10.3.0 / 85 |
| Obim | §0–§17 · zajednička pravila, arhitektura, skripte, cenovna politika, konkurencija i matrica portfelja (78 redova), CI/CD i strategija specijalizovanih alata |
| Namena | Daje se veštačkoj inteligenciji na POČETKU razvoja svakog dodatka. AI ne pretpostavlja ništa van ovog dokumenta i dokumenta konkretnog dodatka. |
| Kanonski par | `Add-Ins.md` (master) + `{AddIn}\documents\{AddIn}.md` (specifikacija) + `Lekcije.md` (sve empirijske lekcije) |
| Podržano | Inventor 2022–2027 · Vault 2022–2027 · `net48` + `net8.0-windows` + `net10.0-windows` |
| Vremenska zona / datum | Europe/London · ISO 8601 (`YYYY-MM-DD`) |
| Broj lekcija | 198 — sve u `Lekcije.md`, ne ovde |
| Broj dodataka u matrici | 78 redova u matrici (§6.8) |

Legenda tabele: Svaki red definiše jedno polje identiteta master dokumenta.

### §0.2 Istorija izmena

| Verzija | Datum | Opis |
|---|---|---|
| 10.0.7 | 2026-11-28 | Uklanjanje doživotnih licenci i Suite; renumeracija (§0–§17) |
| 10.0.8 | 2026-11-30 | Lekcije 101–106; nova §6.10; ažurirana Kategorija 9 |
| 10.0.9 | 2026-12-01 | Online provera spoljnih tvrdnji; ispravke deploy skripte, Inno direktive, softprops@v3, Windows 11 i .NET 9 EOL |
| **10.1.0** | **2026-12-01** | **Lekcije izdvojene u `Lekcije.md`; reference ispravljene; TFM-conditional netDxf; revizija 76.** |
| **10.2.0** | **2026-12-02** | **Expert Export v0.7.0 audit: 0 warninga, 27/27 testova, status filteri, structural batch, DXF Expert, ZIP/email i atomska podešavanja; revizija 77.** |
| **10.2.0 / rev 79** | **2026-12-03** | **Expert Export v0.10.1: version display, runtime potvrda, lekcije #164–#165 i novo pravilo verzionisanja.** |
| **10.2.0 / rev 80** | **2026-12-04** | **SSOT sinhronizacija: 171 lekcija, 53/53 testova, About/Feedback runtime PASS, 23 boje i Advanced Diagnostics sa 408 stavki.** |
| **10.2.0 / rev 81** | **2026-12-04** | **Expert Export v0.11.0: About/Feedback, 23 boje, Advanced Diagnostics i SSOT sinhronizacija.** |
| **10.2.0 / rev 82** | **2026-12-04** | **Workflow pravila: jedinstveni versioni imena, kompletne Clipboard izlaze, tačne run komande i ponovna upotreba lokalnog toolkit-a.** |
| **10.2.0 / rev 83** | **2026-12-04** | **Expert Export v0.11.0-rc.1: installer upgrade/repair/uninstall PASS, 85/85 testova, SSOT sinhronizacija, TFM odluka, SBOM template i tag v0.11.0-rc.1.** |
| **10.2.0 / rev 84** | **2026-12-05** | **Signing infrastruktura, SBOM, release automation, data handling policy, feature completeness, lekcije 180–187 i multi-target runtime odluka.** |
| **10.3.0 / rev 85** | **2026-12-06** | **Post-audit konsolidacija: Expert Export v0.12.0, 198 lekcija, 158/158 testova po TFM, 41/53 nalaza rešeno i 12 preostalih; restitucija jedinstvenih blokova originala i online audit spoljnih tvrdnji. Runtime i CI status vode se odvojeno.** |

Legenda tabele: Svaki red predstavlja jednu objavljenu verziju ili reviziju master dokumenta.

### §0.2B — Expert Export v0.12.0 snapshot (2026-12-06)

**Proizvod:** v0.12.0 · **master:** 10.3.0 / rev 85 · **specifikacija:** 4.5.0 · **lekcije:** 198

**Build i testovi:**

- Build svih TFM: **0 warninga, 0 grešaka**
- xUnit: **158/158 prolazi po TFM** (`net48`, `net8.0-windows`, `net10.0-windows`)
- Ukupan broj u prenetom handover stanju: **472 testa**
- Format provera: **0**
- PR #2 CI: **PASS**

**Post-audit:**

- Rešeno: **41/53**
- Delimično rešeno: **6**
- Potpuno otvoreno: **6**
- Severity preostalih: **6 HIGH / 4 MEDIUM / 2 LOW**

**Runtime status:**

- Trenutni HEAD `6e8379f` **nije deploy-ovan**
- Deployment je stariji known-good build
- Zato se runtime rezultati ne smeju pripisivati trenutnom HEAD-u
- Inventor runtime verify ostaje poslednji release gate

**Nove v12 komponente:**

- async export sa cancellation i progress
- `IExportEngine` / `ExportEngineAdapter`
- `IInventorDocumentSession`
- settings/archive/email injection
- path sanitization
- production logging i rotacija
- accessibility 62/62 kontrola
- DPI rounding i relativno dimenzionisanje prozora
- persistence prozora
- tooltips i empty states
- inline validacija output/scope foldera
- runtime version guard 26–31
- deterministic build
- localization regression test
- structural child export direktnim `SaveAs` bez `Activate()`

**Otvoreno:** A17 MVVM · A19 COM ownership audit · A20 runtime edge-case matrica · A22 cross-version Inventor runtime · A24 Authenticode signing · A25 XML documentation · A32/A33 COM hot-loop i dispose chain · A42 coverage · A47 resource migracija · A51 screenshots · A52 šira modernizacija.

### §0.2C — Expert Export v0.11.0 snapshot (ISTORIJSKI ZAPIS, 2026-12-04)

**Proizvod:** v0.11.0 · **master tada:** 10.2.0 / rev 82 · **specifikacija:** 4.4.0 · **lekcije:** 187

**Build i testovi tada:** 0 warninga, 0 grešaka; xUnit 85/85; TFM `net48`, `net8.0-windows`, `net10.0-windows`.

**Nove v11 komponente (istorijski):**
- `ExportSessionState`: centralizuje IsRunning, IsCancellationRequested, ExportedFiles.
- `ExportFormatCapabilities`: centralizovana pravila vidljivosti formata.
- `DocumentCollector`: associated drawing lookup sa dynamic app argument.
- `DxfExpertEngine`: color separation opt-in, spline precision, reuse `Color_N` layera.
- `ExportVerifier`: DWG signature read fail-closed, DXF fallback poruka, STEP marker-only.
- `EmailHelper`: Outlook-unavailable COMException cleanup.
- `StandardAddInServer`: button reuse, event unsubscribe/subscribe, ribbon reuse.
- `AddInDefinition`: uklonjena netačna „auto-fix“ tvrdnja.

**Infrastruktura v0.11.0-rc.1 (istorijski):**
- Signing: self-signed dev test PASS 39/39; OV production DEFERRED.
- SBOM: CycloneDX 1.5, 13 komponenti, SHA256 za 19 DLL-ova.
- Release automation: 10/10 gates.
- Data handling policy i feature completeness 19/19.
- Runtime delivery: multi-target net48/net8/net10.
- Authoritative publisher: lokalni script; CI release job disabled.
- Git: 75 tracked files, branch `v11/refactor-candidate`, tag `v0.11.0-rc.1`.

**Runtime status tada:** smoke test Inventor 2027 net8 + net10 PASS; full checklist PENDING; signing DEFERRED; Autodesk Interop pravna potvrda OPEN.

> Ovo je istorijski zapis. Trenutno stanje je u §0.2B i §16.2.

### §0.3 Poredak autoriteta i sinhronizacija

1. **`Add-Ins.md`** je jedini izvor istine za zajednička pravila: protokol, zabrane, arhitekturu, TFM, manifest, deploy, build, debug, cenovni okvir, garantije, konkurenciju, CI/CD, backup, saradnje, AI rizik i verzionisanje.
2. **`{AddIn}.md`** je jedini izvor istine za motore, tokove, tokene, UI ekrane, šeme podešavanja, nivoe funkcija i stanje implementacije konkretnog proizvoda.
3. **`Lekcije.md`** je jedini izvor istine za empirijske lekcije 1–198. Master i specifikacija ih samo referenciraju.
4. Ako se tvrdnje poklapaju, master ima prednost za zajedničko pravilo, a dokument dodatka za specifičnost proizvoda.
5. Istorijske vrednosti ostaju u istoriji izmena; trenutni status mora da sadrži samo trenutne vrednosti.
6. Build, testovi, statika, CI i runtime su odvojeni slojevi dokaza. Jedan ne dokazuje drugi.
7. Spoljna tvrdnja bez izvora i datuma je hipoteza, ne činjenica.

### §0.4 Status spoljnih tvrdnji — online audit 2026-12-06

| Tvrdnja | Status 2026-12-06 | Izvor / napomena |
|---|---|---|
| Registry-based Inventor add-ins su ukinuti od Inventor 2022 | ✅ Online potvrđeno | Autodesk Support i Autodesk Developer Network |
| `%APPDATA%\Autodesk\ApplicationPlugins` i `%ProgramData%\Autodesk\ApplicationPlugins` su podržana mesta | ✅ Online potvrđeno | Autodesk kurs/tutorijali i Autodesk Forums; izbor mesta zavisi od opsega instalacije |
| Standardni `.addin` manifest deployment ne zahteva `RegAsm` | ✅ Online potvrđeno sa preciziranjem | Registry-based add-in model je ukinut; COM objekti i njihov ownership i dalje se analiziraju odvojeno |
| Inventor 2027 podržava .NET 10 | ✅ Online potvrđeno | Autodesk Support i Inventor 2027 system requirements |
| .NET 8 i .NET 9 EOL 2026-11-10 | ✅ Online potvrđeno | Microsoft .NET Blog |
| .NET 10 LTS do 2028-11-14 | ✅ Online potvrđeno | Microsoft .NET support policy i Lifecycle |
| `softprops/action-gh-release@v3` koristi Node 24 | ✅ Online potvrđeno | Zvanični GitHub README, `package.json` i release 3.0.0 |
| PDFsharp 6.2.4 je MIT | ✅ Online potvrđeno | Direktno pregledan NuGet `.nuspec` |
| PDFsharp 6.5.0 je AGPL-3.0-only; komercijalna licenca opciona | ✅ Online potvrđeno | Direktno pregledan NuGet `.nuspec` i zvanični PDFsharp license FAQ |
| netDxf 3.0.1 postoji; repo arhiviran 2023-10-11 | ✅ Online potvrđeno | NuGet API i zvanični GitHub repozitorij |
| `netDxf 3.0.1` asset-i | ✅ Online potvrđeno | Direktno pregledan `.nupkg`: `net48`, `net6.0` |
| `netDxf.netstandard 3.0.1` asset-i | ✅ Online potvrđeno | Direktno pregledan `.nupkg`: `net471`, `net48`, `net6.0`, `net8.0`, `netstandard2.0` |
| ManifoldSharp 0.6.0: Apache-2.0, samo `net10.0` | ✅ Online potvrđeno | NuGet API i direktno pregledan `.nupkg` |
| Clipper2 2.0.0: BSL-1.0 | ✅ Online potvrđeno | Zvanična Clipper2 dokumentacija i NuGet |
| geometry3Sharp: BSL-1.0 | ✅ Online potvrđeno | Zvanični GitHub `LICENSE` |
| `UseInventorAssemblyContext` postoji u Inventor 2027 manifestu | ✅ Online potvrđeno | Autodesk Developer Blog; tačan runtime identitet i dalje nije izmeren |
| Inventor 2027 zahteva samo 64-bit Windows 11 | ⚠️ Konflikt izvora | Autodesk forum i više sekundarnih izvora tvrde Windows 11; jedan Autodesk product-details snippet pominje Windows 10 i 11. Zvanična support stranica daje HTTP 403 pri direktnom čitanju |
| `Document.SaveAs(file, true)` = SaveCopyAs | ✅ Delimično potvrđeno | Autodesk API primeri potvrđuju upotrebu; tačna lokalna verzija API-ja i dalje se proverava u hostu |
| Cene konkurenata | 📋 Istorijski podaci | Nisu ponovo proverene 2026-12-06 |
| ALC identitet runtime | ❌ Nije izmeren | `UseInventorAssemblyContext=1` je konfigurisan, ali identitet nije eksplicitno runtime-proveren |

**Pravilo:** spoljna tvrdnja se sme označiti kao online proverena samo kada postoji stvaran izvor i datum provere. Konflikt izvora ostaje konflikt; empirijski lokalni dokaz se ne lažno preimenuje u online proveru.

### §0.4B — Izvori online provere (pristupljeno 2026-12-06)

- Autodesk, registry-based add-ins: https://www.autodesk.com/support/technical/article/caas/sfdcarticles/sfdcarticles/Registry-based-Add-In-doesn-t-load-in-Inventor.html
- Autodesk, Inventor 2025 add-in debug/deployment: https://blog.autodesk.io/debug-new-inventor-2025-add-in/
- Autodesk, Inventor 2027 .NET 10 transition: https://www.autodesk.com/support/technical/article/caas/sfdcarticles/sfdcarticles/Inventor--Requirements-for-products-affected-by-the-Microsoft--NET-10-transition.html
- Autodesk, Inventor 2027 system requirements: https://www.autodesk.com/support/technical/article/caas/sfdcarticles/sfdcarticles/System-requirements-for-Autodesk-Inventor-2027.html
- Autodesk, `UseInventorAssemblyContext`: https://blog.autodesk.io/autodesk-inventor-2027-improved-dependency-isolation-for-net-add-ins/
- Autodesk, SaveAs/SaveCopyAs primer: https://blog.autodesk.io/translating-files-with-the-api/
- Microsoft .NET 8/9 EOL: https://devblogs.microsoft.com/dotnet/dotnet-8-9-end-of-support/
- Microsoft .NET support policy: https://dotnet.microsoft.com/en-us/platform/support/policy/dotnet-core
- Microsoft .NET lifecycle: https://learn.microsoft.com/en-us/lifecycle/products/microsoft-net-and-net-core
- softprops/action-gh-release: https://github.com/softprops/action-gh-release
- PDFsharp license FAQ: https://docs.pdfsharp.net/General/License/License-FAQ.html
- PDFsharp 6.5 README: https://docs.pdfsharp.net/General/History/README-v6.5.html
- NuGet PDFsharp 6.2.4: https://www.nuget.org/packages/PDFsharp/6.2.4
- NuGet PDFsharp 6.5.0: https://www.nuget.org/packages/PDFsharp/6.5.0
- NuGet netDxf 3.0.1: https://www.nuget.org/packages/netDxf/3.0.1
- NuGet netDxf.netstandard 3.0.1: https://www.nuget.org/packages/netDxf.netstandard/3.0.1
- netDxf repository: https://github.com/haplokuon/netDxf
- NuGet ManifoldSharp 0.6.0: https://www.nuget.org/packages/ManifoldSharp/0.6.0
- NuGet Clipper2 2.0.0: https://www.nuget.org/packages/Clipper2/2.0.0
- Clipper2 license: https://www.angusj.com/clipper2/Docs/License.htm
- geometry3Sharp license: https://github.com/gradientspace/geometry3Sharp/blob/master/LICENSE
- Autodesk product-details (konflikt Windows 10/11): https://www.autodesk.com/products/inventor/product-details
- Autodesk forum (Windows 11-only tvrdnja): https://forums.autodesk.com/t5/inventor-forum/a-couple-easy-questions-i-hope/td-p/14162531

### §0.4C — Empirijski i API dokazi (zadržano iz originala)

| Tvrdnja | Status | Izvor / napomena |
|---|---|---|
| `Document.SaveAs(file, true)` odgovara SaveCopyAs semantici | 🔬 Empirijski / API | Autodesk API primeri; lokalna verzija se proverava u hostu |
| .addin XML je case-sensitive; COM je 1-based; `Task.Run` nije bezbedan za COM | 🔬 Empirijski | Lekcije #101, #94, #82 |
| `netDxf.netstandard` 3.0.1 omogućava čist build za `netstandard2.1` potrošač | 🔬 Empirijski + NuGet | Build 0 warninga; paket koristi `netstandard2.0` asset |
| netDxf 3.0.1 izlaže `Spline.ToPolyline2D(int precision)` | 🔬 Empirijski | netDxf 3.0.1 API |
| Content Center detection koristi `PartComponentDefinition.IsContentMember` | 🔬 Empirijski | Autodesk Inventor API Help |
| User Status je iProperty PropID 17 | 🔬 Empirijski | Autodesk Inventor iProperties chart |
| Design Status je iProperty PropID 40 | 🔬 Empirijski | Autodesk Inventor iProperties chart |
| `28..` filter isključuje Inventor 2024 | 🔬 Semantika potvrđena | Autodesk AU handout DV3375; runtime test i dalje obavezan |
| `UseInventorAssemblyContext=0/1` runtime identitet | ⚠️ Nije izmeren | Konfiguracija postoji; ALC identitet se meri testom |
| ManifoldSharp 0.6.0 cilja samo `net10.0` | ✅ Online potvrđeno | NuGet `.nupkg` 2026-12-06 |
| Registry-based add-in model nije aktivan od Inventora 2022 | ✅ Online potvrđeno | Autodesk Support §0.4B |
| WinForms add-in na Inventor 2026 traži .NET 10 migraciju | ⚠️ Forum testimonial | Nije naš test; ne generalizovati |
| ToDoT CA i Invensave postoje na App Store-u | 📋 Istorijski podaci | Zabeleženo 2026-12-04; nije ponovo provereno 2026-12-06 |

**Pravilo:** empirijski lokalni dokaz i online potvrda su različiti slojevi dokaza.

### §0.5 Protokol rada: AI ↔ čovek (STROGO)

1. AI generiše kompletne, samostalne PowerShell komande — „kopiraj-nalepi-enter". Nikada delimične komande.
2. Bez pretpostavki o stanju sistema — komanda prvo verifikuje (`Test-Path`, `Get-Process`, verzije), pa radi.
3. Povratna sprega kroz Clipboard — komanda na kraju gradi `$text`, poziva `Write-Host` pre `Set-Clipboard`, a čovek nalepi ceo izlaz nazad u chat.
4. Jedna skripta = jedna iteracija = jedna povratna sprega. AI ne piše sledeći korak dok ne dobije povratnu spregu.
5. Bez blokiranja prozora: nema `exit`, `Read-Host`, `ReadKey` ni `| Out-Null` nad build-om.
6. Prepisivanje celih fajlova — nikada regex zamena nad C# kodom ili `.csproj`.
7. Kontinuitet sesije: stanje u `AI_SESSION_STATE.md` u `Expert Export\documents\AI Session State.md`.
8. Verziju proizvoda određuje AI automatski: pre prvog izdanja `0.*.*`, prvo izdanje `1.0.0`, nakon toga SemVer 2.0.0. Vlasnik može eksplicitnom komandom da nadjača.
9. A-strana i svaka promena proizvodne geometrije/izvornog dokumenta traže eksplicitnu potvrdu korisnika.
10. Encoding: `.ps1`, `.gs`, `.html`, `.txt` → UTF-8 sa BOM; `.json`, `.yaml`, `.md`, `.xml` → UTF-8 bez BOM.
11. PowerShell terminal ne podržava multiline here-stringove u interactive modu — koristiti jedno-linijske komande ili `.ps1` fajl.
12. Git: Conventional Commits, CI kroz GitHub Actions, annotated tag-ovi.
13. Package manager za web/alatke: pnpm + Node.js LTS; za .NET: `dotnet` CLI.
14. Kada build padne — tačna greška iz Clipboard-a, ne nagađanje.
15. Kada dokumentacija zatai — čitati radni `.addin` postojećeg dodatka i kopirati tačno.
16. YAML indentacija: uvek 2 razmaka, nikada tabovi.
17. Online provera pre javnog poređenja — svaka cena i spoljna tvrdnja mora imati datum i izvor.

### §0.6 Apsolutne zabrane

| # | Zabrana | Posledica | Ispravno |
|---|---|---|---|
| 01 | `Marshal.ReleaseComObject()` / `FinalReleaseComObject()` na Inventor COM objektima | Korumpira Inventor traku, „zombi" stanja | `doc.Close(true)`; prepustiti GC-u. Outlook COM cleanup je odvojen slučaj i mora biti dokumentovan. |
| 02 | `using System.IO;` uz `using Inventor;` | CS0104 | `System.IO.Path.Combine(...)` i `System.IO.File.WriteAllText(...)` eksplicitno |
| 03 | `App.xaml` / `App.xaml.cs` u WPF projektu dodatka | MC1002 | `<OutputType>Library</OutputType>`, obrisati App.xaml |
| 04 | `<AddIn>` (veliko I) u manifestu | Tiho ignorisanje | `<Addin Type="Standard">` |
| 05 | `<Name>` umesto `<DisplayName>` | Tiho ignorisanje | `<DisplayName>` |
| 06 | `./` prefiks u `<Assembly>` | Ne učitava se | Samo ime fajla |
| 07 | `<LoadOnStartup>` (malo „u") | Tag se ignoriše | `<LoadOnStartUp>` |
| 08 | `<FullClassName>` u legacy `.addin` | Suvišan tag | Ukloniti iz legacy formata |
| 09 | Nedostatak `<UserUnloadable>` | Može odbiti učitavanje | `<UserUnloadable>1</UserUnloadable>` |
| 10 | Apsolutna putanja u `<Assembly>` | Ne učitava se | Samo ime fajla |
| 11 | `HKCR:` u PowerShell skriptama | Disk nije mapiran | `HKCU:\Software\Classes\CLSID\{GUID}` |
| 12 | `exit` / `ReadKey` / `Read-Host` na kraju skripte | Blokira sesiju | Tihi završetak posle `Set-Clipboard` |
| 13 | `BinaryFormatter` | Uklonjen u .NET 8+ | `System.Text.Json` |
| 14 | Regex zamena nad `.cs` / `.csproj` | CS1519, NU1504 | Prepisati ceo fajl |
| 15 | `dotnet build`/`publish` cele solution | NETSDK1005 | Publish samo AddIn projekta |
| 16 | Tiha izmena A-strane/geometrije/izvornog dokumenta | Nepovratna šteta | Eksplicitna potvrda; `user_confirmed`, nikad `auto_applied` |
| 17 | AGPL/GPL/LGPL zavisnost | Pravna kontaminacija | PdfSharp `[6.2.4, 6.5.0)`; samo MIT/BSD/BSL-1.0/Apache-2.0 |
| 18 | Vizuelni vodeni žig / blokada fajlova pri isteku licence | Kršenje garancija | Graciozna degradacija; trag samo u PDF metapodacima |
| 19 | Auto-renewal bez dvostepene potvrde | Zamka za korisnika | Nema auto-renewal; obaveštenje 30 dana pre isteka |
| 20 | Slanje geometrije/putanja/PII bez opt-in-a | Kršenje privatnosti/GDPR | SHA-256/HMAC, lokalno po defaultu |
| 21 | `TranslationContext.Interactive` | Ne postoji u API-ju | `Document.SaveAs()` |
| 22 | `InteractionTypeEnum.kFalseInteractor` | Enum ne postoji | Ukloniti pristup |
| 23 | `docType.ToString()` za tip dokumenta | Vraća integer | Ekstenzija fajla |
| 24 | Više klasa u jednom `.cs` | CS0101 | Jedan fajl = jedna klasa |
| 25 | Recikliranje imena tag-a | Tag caching | Uvek NOVI tag |
| 26 | Hardkodovane putanje na runner-u | winget instalira drugde | Dinamičko pronalaženje sa `$env:GITHUB_OUTPUT` |
| 27 | `ArchitecturesInstallModeIn64Mode` | Inno prijavljuje nepoznatu direktivu | `ArchitecturesInstallIn64BitMode`; `ArchitecturesAllowed=x64` dovoljno |
| 28 | `Task.Run` za COM pozive | STA cross-thread exception | `Dispatcher.Invoke` na UI thread-u |
| 29 | Fenced code blokovi u here-stringovima | Lome se u chat-u | Indentirani blokovi |
| 30 | Tabovi u YAML indentaciji | Parser greška | Uvek 2 razmaka |
| 31 | Ručni `AssemblyInfo.cs` | CS0579 duplikat | `<GenerateAssemblyInfo>true</GenerateAssemblyInfo>` |
| 32 | Prazan `catch { }` | Skriva greške | Uvek loguj exception |
| 33 | 0-based indeksiranje COM | `IndexOutOfRangeException` | Inventor COM je 1-based |
| 34 | Verzija `1.0.0` pre tržišta | Pogrešan SemVer signal | `0.x.x` za razvoj |
| 35 | Lightweight tag-ovi | Nema metapodataka | Annotated: `git tag -a v0.1.0 -m "..."` |
| 36 | Commitovanje build output-a | Uvećava repo | `installer/output/` i `*.exe` u `.gitignore` |
| 37 | `_MISSING_` fallback u imenima fajlova | Ružan output | Prazan string + sanitizacija |
| 38 | Kreiranje `Custom.cus` XML-om | Inventor koristi binarni/COM format | Pustiti Inventor da kreira kroz UI |
| 39 | `softprops/action-gh-release@v1` ili `@v2` | Penzionisan Node runtime | `softprops/action-gh-release@v3` |
| 40 | Testiranje Inventora 2027 na Windows 10 | Nije podržana konfiguracija | Inventor 2027 zahteva 64-bit Windows 11 |
| 41 | `-like '\[ERROR\]*'` za brojanje grešaka | Uvek 0 | `$_.StartsWith('[ERROR]')` |
| 42 | Doživotna licenca bilo kome, uključujući Founder | Neopoziva trajna obaveza | Najduži nivo vremenski ograničen i obnovljiv |

---

## §1 — FILOZOFIJA I POVEZIVANJE SA KORISNIKOM

### §1.1 „Maksimalno konzervativno, maksimalno pošteno"

- **Nula troškova razvoja:** razvoj ne sme koštati vlasnika ništa dok ne počne da zarađuje. Hosting, CI, telemetrija i licenciranje koriste besplatne nivoe ili lokalna rešenja.
- **Zaštita pojedinaca:** besplatni nivo je funkcionalno kompletan za studente, hobiste i slobodne dizajnere. Bez vodenog žiga, bez probnog roka, bez kreditne kartice.
- **Targetiranje firmi:** meki signali vode ka poslovnim uslovima. Bez invazivne detekcije, sve lokalno.
- **Graciozna degradacija:** istek licence ili pad provere → besplatni mod. Nikada blokada učitavanja dodatka ni pristupa korisničkim fajlovima.
- **Bez zamki:** nema skrivenih troškova, „naknade za aktivaciju", prisilnih nadogradnji ni automatskog obnavljanja.
- **Cena ispod satnice inženjera:** najskuplji pojedinačni dodatak mora ostati ispod jednog sata rada.
- **Bez neopozivih obećanja:** nema doživotnih licenci ni trajnih obaveza koje jedan čovek ne može da garantuje.

### §1.2 Topao, profesionalan korisnički doživljaj

- **Kontekstualni pozdrav:** pri prvom pokretanju tog dana čita `Environment.UserName` i lokalno vreme; ne-modalna poruka, bez blokiranja i bez mreže.
- **Diskretan brojač izvoza:** lokalni toast koji se gasi posle 5 sekundi na 1, 5, 10, 50, 100 izvoza.
- **Moralna granica:** korisničko ime i brojači se nikada ne šalju u telemetriju.

---

## §2 — ARHITEKTURA

### §2.1 Standardna struktura (4 projekta)

```
Iddj27510.{AddInName}/
├── /src
│   ├── /Common
│   │   ├── /Core                      (net48; net8.0-windows; net10.0-windows)
│   │   │   ├── /Environment           InventorDetector, WindowsDetector, VaultDetector, EnvironmentSnapshot
│   │   │   ├── /Licensing             FairLicenseManager, MachineFingerprint, LicenseFile, FeatureGate, SeatManager
│   │   │   ├── /Security              IntegrityCheck, AntiTamper, AntiDebug
│   │   │   ├── /Telemetry             LocalTelemetryService, ConsentManager, LocalDashboard
│   │   │   ├── /Settings              SettingsManager (Project > User > Machine)
│   │   │   ├── /Templates             FilenameTemplate, TokenResolver
│   │   │   ├── /Models                Job, Result, VerificationReport, FixResult
│   │   │   └── /Utilities             HashUtility, FileUtility, GreetingEngine
│   │   └── /UI                        (net48; net8.0-windows; net10.0-windows · WPF Library)
│   │       ├── /Views
│   │       ├── /ViewModels
│   │       ├── /Converters
│   │       └── /Resources             /Strings, /Icons, /Themes
│   ├── /Features
│   │   └── /Engines                   (net48; netstandard2.1)
│   │       ├── /Export                bez Inventor API reference
│   │       ├── /Verification          bez Inventor API reference
│   │       └── /Fix                   bez Inventor API reference
│   └── /MainAddIn                     (net48; net8.0-windows; net10.0-windows)
│       ├── StandardAddInServer.cs
│       ├── AddInDefinition.cs
│       ├── RibbonBuilder.cs
│       └── {Feature}Orchestrator.cs, BatchProcessor.cs
├── /tests                             Core.Tests · Engines.Tests · AddIn.Tests
├── /lib                               build reference; ne pakovati Interop u installer
├── /installer/{AddInName}.iss
├── /.github/workflows/build.yml
├── /documents/{AddIn}.md
├── .gitignore · CHANGELOG.md · CONTRIBUTING.md
```

**Pravilo:** jedan fajl = jedna klasa. Nikada više klasa u istom `.cs` fajlu.

### §2.2 Ključna pravila arhitekture

- **Engines bez zavisnosti:** ne referencira `Autodesk.Inventor.Interop` ni Vault SDK.
- **UI bez Inventor reference:** AddIn prosleđuje `_app` kao `dynamic`; enum vrednosti u UI se pišu kao integer literali.
- **Vlasnik prozora:** `new WindowInteropHelper(win).Owner = _app.MainFrameHWND;`.
- **Folder picker:** `Microsoft.Win32.OpenFolderDialog` na .NET 8/10.
- **Deljivo jezgro:** Settings, Templates, Licensing, Telemetry, Environment i Themes su agnostični prema proizvodu.
- **Vault izolovan:** `VaultBridge` učitava Vault SDK samo ako je Vault detektovan; nikada u kritičnom putu izvoza.

### §2.2B — Reflection pattern za ExportHelper poziv iz UI-a

UI assembly ne može direktno da referencira AddIn assembly. Koristiti reflection:

```csharp
public class ExportViewModel
{
    private Type _helperType;
    private MethodInfo _exportMethod;

    public void Initialize()
    {
        _helperType = Type.GetType("InventorExport.AddIn.ExportHelper, InventorExport.AddIn");
        if (_helperType == null)
        {
            foreach (var asm in AppDomain.CurrentDomain.GetAssemblies())
            {
                _helperType = asm.GetType("InventorExport.AddIn.ExportHelper");
                if (_helperType != null) break;
            }
        }
        if (_helperType != null)
            _exportMethod = _helperType.GetMethod("ExportFormat");
    }

    public string Export(string format, string folder, string template)
    {
        if (_exportMethod == null) return "ERROR: ExportHelper not found";
        try
        {
            return (string)_exportMethod.Invoke(null, new object[] { _app, folder, format, template });
        }
        catch (Exception ex) { return $"ERROR: {ex.Message}"; }
    }
}
```

**Partial Success Pattern:** ako jedan format ne uspe, ne prekidati ceo export — iteracija sa individualnim `try/catch`, brojanje uspešnih i status `OK:` / `PARTIAL:` / `FAILED:`.

### §2.3 Ciljni okviri — kanonska odluka

| Projekat | Ciljni okviri | Obrazloženje |
|---|---|---|
| Core | `net48; net8.0-windows; net10.0-windows` | Prati domaćina |
| UI | `net48; net8.0-windows; net10.0-windows` + `<UseWPF>true</UseWPF>` | WPF biblioteka, `<OutputType>Library</OutputType>` |
| Engines | `net48; netstandard2.1` | .NET Standard 2.1 nije podržan u .NET Framework 4.8 |
| AddIn | `net48; net8.0-windows; net10.0-windows` | Ulazna tačka po domaćinu |

**Rešavanje netDxf sukoba:** Engines ostaje `net48; netstandard2.1`, ali se koriste TFM-conditional paketi:

- `net48` → `netDxf` 3.0.1 (`net48` asset)
- `netstandard2.1` → `netDxf.netstandard` 3.0.1 (kompatibilan `netstandard2.0` asset)

**Online NuGet provera 2026-12-06:** `netDxf 3.0.1` sadrži `net48` i `net6.0`; `netDxf.netstandard 3.0.1` sadrži `net471`, `net48`, `net6.0`, `net8.0` i `netstandard2.0`. Paket `netDxf.netstandard` nema `netstandard2.1` folder.

**Windows Forms:** ako je potreban, `<UseWindowsForms>true</UseWindowsForms>` u SDK-stil projektu, nikada `PackageReference System.Windows.Forms`.

### §2.4 Izolacija zavisnosti

```csharp
public sealed class AddInAssemblyContext : AssemblyLoadContext
{
    private readonly AssemblyDependencyResolver _resolver;
    public AddInAssemblyContext(string pluginPath)
        : base(name: "Iddj27510.AddIn", isCollectible: false)
        => _resolver = new AssemblyDependencyResolver(pluginPath);

    protected override Assembly? Load(AssemblyName assemblyName)
    {
        string? path = _resolver.ResolveAssemblyToPath(assemblyName);
        return path is null ? null : LoadFromAssemblyPath(path);
    }
}
```

- `net8/net10`: `AssemblyLoadContext`
- `net48`: strong-name + binding redirects
- Inventor 2027+: `<UseInventorAssemblyContext>` — semantiku i identitet potvrditi testom

### §2.5 Niti, COM i događaji

- Inventor API je **STA**. Svi pozivi iz pozadinskih niti kroz `Dispatcher.Invoke` / `SynchronizationContext.Post`.
- Verifikacija, popravka, mreža, licenca i telemetrija na radnim nitima — nikada na STA niti.
- Svaka pretplata na događaj (`+=`) ima odjavu (`-=`) u `Deactivate()`.
- Izuzeci u pozadini ne smeju da propuste do aplikacije; `try/catch` + log + ljubazna poruka.
- Ne držati reference na zatvorene dokumente; posle `doc.Close(true)` postaviti lokalnu referencu na `null`.
- Dokumente koje je grupni rad otvorio zatvarati u `finally`. Već otvorene ne zatvarati bez saglasnosti.

### §2.6 WPF UI pattern-i

#### §2.6.1 ObservableCollection + INotifyPropertyChanged

Koristiti `ObservableCollection<T>` kao `ItemsSource` i `INotifyPropertyChanged` na stavkama. Status ikone: `[ ]` sivo, `[~]` narandžasto, `[OK]` zeleno, `[X]` crveno.

#### §2.6.2 Live Preview

Settings Preview koristi mock podatke po dizajnu jer Settings prozor nema `_app`. Run Export Preview prikazuje stvarno ime. Boja se određuje po `UnresolvedTokenCount`, nikada pretragom `_MISSING_`.

#### §2.6.3 Cancel dugme

Uvek enabled u XAML-u; prvi klik prekida batch, drugi zatvara prozor.

#### §2.6.4 Parameterless konstruktor

`SettingsWindow` učitava podešavanja samostalno preko `SettingsManager.Load()`.

#### §2.6.5 Environment-Aware UI

| Tip dokumenta | Dostupni formati |
|---|---|
| Assembly / Part | PDF, DXF, STEP, STL, OBJ |
| Drawing | PDF, DXF, DWG |
| Presentation | PDF, STL — lokalna capability provera obavezna |

---

## §3 — MANIFEST, RASPOREĐIVANJE, IZGRADNJA, OTKLANJANJE GREŠAKA

### §3.1 Format manifesta (`.addin`)

**KRITIČNO:** Inventor koristi case-sensitive XML parsing za `.addin` fajlove.

```xml
<?xml version="1.0" encoding="utf-8"?>
<Addin Type="Standard">
  <ClassId>{8F3C1A24-6B7E-4D19-9C0A-2E5F7B1D4A11}</ClassId>
  <ClientId>{8F3C1A24-6B7E-4D19-9C0A-2E5F7B1D4A11}</ClientId>
  <DisplayName Language="1033">Expert Export</DisplayName>
  <Description>PDF, DXF, STEP and STL export with templates, status filters, structural batch, ZIP and email preparation.</Description>
  <Assembly>InventorExport.AddIn.dll</Assembly>
  <SupportedSoftwareVersionGreaterThan>25..</SupportedSoftwareVersionGreaterThan>
  <LoadAutomatically>0</LoadAutomatically>
  <LoadOnStartUp>1</LoadOnStartUp>
  <LoadBehavior>0</LoadBehavior>
  <UserUnloadable>1</UserUnloadable>
  <Hidden>0</Hidden>
</Addin>
```

**Obavezno:** `<Addin>` · `Language="1033"` · GUID sa zagradama · `<Assembly>` samo ime fajla · `NN..` raspon · `<UserUnloadable>1</UserUnloadable>` · UTF-8 bez BOM · manifest u Git-u.

**Semantika `28..`:** znači „strogo veće od 28", pa isključuje Inventor 2024. Za 2022+ koristiti `25..`; za eksplicitno 2022–2027 može se koristiti `26..31`. Empirijski test na Inventor 2024 i dalje je obavezan.

**Bundle `PackageContents.xml` odbačen:** legacy `.addin` u folderu sa DLL-ovima je jednostavniji i dokazano radi.

### §3.2 Raspoređivanje; registry-based add-in model je ukinut

```
C:\ProgramData\Autodesk\ApplicationPlugins\{AddInName}\
├── {AddInName}.addin
├── {Prefix}.AddIn.dll · {Prefix}.UI.dll · {Prefix}.Core.dll · {Prefix}.Engines.dll
└── (sve zavisnosti iz publish-a)
```

- Manifest i svi DLL-ovi u ISTOM folderu.
- `ProgramData` i `%APPDATA%\Autodesk\ApplicationPlugins` rade; `ProgramData` je primarno.
- Inventor 2022+ koristi `.addin` manifest model; registry-based add-in registracija je ukinuta. Standardni deployment ne zahteva `RegAsm`.
- Registry verzije: 2022=26.0 · 2023=27.0 · 2024=28.0 · 2025=29.0 · 2026=30.0 · 2027=31.0.
- Pre kopiranja ugasiti Inventor.

### §3.3 Izgradnja

```powershell
dotnet publish "src\MainAddIn\InventorExport.AddIn.csproj" -c Release -f net10.0-windows
dotnet publish "src\MainAddIn\InventorExport.AddIn.csproj" -c Release -f net8.0-windows
dotnet publish "src\MainAddIn\InventorExport.AddIn.csproj" -c Release -f net48
```

Uvek **publish**, ne `build`; uvek **samo AddIn projekat**, nikada solution. Redosled: prvo UI build, pa AddIn publish.

**Cevovod izdanja:** restore → build svih TFM-ova → xUnit → SHA-256 DLL-ova → hash u `IntegrityCheck.cs` → ConfuserEx2 (Core + AddIn) → jako ime → MSI/EXE → potpisivanje → `signtool verify /pa` → build manifest → distribucija.

| Sklop | Zamućivanje | Razlog |
|---|---|---|
| Core.dll | ✓ | Licenciranje, podešavanja |
| AddIn.dll | ✓ | Ulazna tačka, traka |
| Engines.dll | ✕ | Čitljiv za podršku |
| UI.dll | ✕ | XAML problemi pri zamućivanju |
| VaultBridge.dll | ✕ | Autodesk SDK mora ostati netaknut |

### §3.4 Metodologija otklanjanja grešaka

1. Postoji li `%TEMP%\{AddInName}_Activate.log`? Ako ne — problem u putanji/imenu/formatu manifesta.
2. `%TEMP%\InventorRegistrationLog_*.log` → tačna `RegistryVersion`.
3. Event Viewer → Application → „SideBySide" greške.
4. Dijagnostička skripta: `Test-Path` manifesta, DLL-ova, registry-ja, COM-a i loga.
5. Reverse engineering radnog `.addin` fajla — jedini pouzdan izvor istine o formatu.

### §3.5 Traka sa alatima (Ribbon)

- Tabovi po okruženju: `Part`, `Assembly`, `Drawing`, `Presentation`.
- `"Unknown"` ribbon ne postoji; tab se vidi samo kad je dokument otvoren.
- Unikatan GUID i `InternalName` po tabu/panelu.
- Dugme se kreira jednom i dodaje u svaki panel.
- `OnExecute` se prvo testira sa `MessageBox.Show(...)` kao dokazom lanca.

---

## §4 — EMPIRIJSKE LEKCIJE (REFERENCA)

Sve empirijske lekcije **1–198** nalaze se u zasebnom dokumentu **`Lekcije.md`** na putanji `D:\Projects\Autodesk\Add-in\Lekcije.md`. Ovaj dokument ne duplicira lekcije.

---

## §5 — CENOVNA POLITIKA

### §5.1 Okvirni modeli licenciranja

| Model | Cena | Uslovi | Za koga |
|---|---|---|---|
| Zajednica | 0 USD zauvek | Bez ograničenja, bez vodenog žiga | Studenti, hobisti, slobodni dizajneri |
| Profesionalno | 19–99 USD po dodatku | 1 korisnik na 2 računara; sve nadogradnje te linije | Slobodni dizajneri, mali studiji |
| Timski / Poslovno | popust po licenci (4+) ili 149–299 USD do 5 plutajućih | Automatski popust | Mala i srednja preduzeća |
| Sponzor | 99 USD/god | Profesionalno + rani beta + opciono ime u zaslugama | Oni koji žele da podrže razvoj |
| AI / napredno (BYOK) | 199 USD/god | Korisnik donosi svoj ključ | Napredni korisnici |

**Primarni model je jednokratni.** Pretplata samo za sponzora i BYOK AI. **Nema doživotnih licenci — ni za koga, uključujući Founder.**

### §5.2 Kanonske cene po dodatku

| Dodatak | Besplatno | Profesionalno | Napomena |
|---|---|---|---|
| **Expert Export** | ✅ | **59 USD** · Timski (4+) **49 USD/lic** · Sponzor 99 USD/god | Kanonska vrednost |
| DXF Master Pro | ✅ | 69 USD | |
| PDF Publisher Pro | ✅ | 49 USD | |
| Nesting Pro | ✅ | 149 USD | |
| 3D PDF kreator | ✅ | 49 USD | |
| Optimizator sečenja | ✅ | 39 USD | |
| Render Pro | ✅ | 99 USD | |
| CAM post-procesor | ✅ | 99 USD | |
| Upravljač parametrima | ✅ | 79 USD | |
| iLogic Pro | ✅ | 79 USD | |
| Generator etiketa i barkodova | ✅ | 19 USD | |
| PLM most | ✅ | 199 USD | |
| ERP most | ✅ | 249 USD | |
| Analizator konstrukcije | ✅ | 199 USD | |
| Generativni dizajn Lite | ✅ | 149 USD | |
| Uslužni programi | ✅ | 19 USD | |
| Dizajner konstrukcionog čelika | ✅ | 249 USD | §6.10 |
| Dizajner cevovoda | ✅ | 199 USD | §6.10 |
| Dizajner kalupa | ✅ | 299 USD | §6.10 |
| Dizajner alata | ✅ | 199 USD | §6.10 |
| AI / napredni nivoi (BYOK) | — | 199 USD/god | Jedini izuzetak uz sponzora |

### §5.2B — Aktivacija dokumenata pre export-a

**KRITIČNO:** Inventor exportuje samo **aktivni dokument**. U basic batch modu dokument se pronalazi po punoj putanji i aktivira pre `SaveAs`:

```csharp
dynamic docs = _app.Documents;
for (int j = 1; j <= docs.Count; j++)  // 1-based!
{
    dynamic d = docs.Item(j);
    if (string.Equals(d.FullFileName, docItem.FullName, StringComparison.OrdinalIgnoreCase))
    {
        d.Activate();
        break;
    }
}
doc.SaveAs(outputPath, true);
```

**Izuzeak — structural child export:** child dokumenti u structural batch koriste direktan `SaveAs` bez `Document.Activate()`. `Activate()` je padao sa `0x80004005`; direktan `SaveAs` je dao 77/77 uspešnih izvoza. Ne uvoditi `Activate()` u child structural tok bez novog runtime dokaza.

Batch koristi `CancellationTokenSource`; metod nije `async Task` jer je COM STA. UI se ažurira između stavki, a stanje se resetuje u `finally`.

### §5.3 Deset garantovanih poštenih uslova

1. Nema pretplate ni automatskog obnavljanja za osnovni proizvod.
2. Cena zaključana za postojeće kupce.
3. 30 dana — novac nazad, bez pitanja; vraćamo razliku ako se cena snizi.
4. Besplatno nikada ne ističe, nema vodenog žiga, nema probnog roka, nema kreditne kartice.
5. 1 licenca = 1 korisnik na 2 računara; tim od 4+ automatski popust.
6. Studenti, nastavnici, hobisti i nezaposleni dobijaju Profesionalno besplatno — jedan email.
7. Graciozna degradacija: istek/pad provere → besplatni mod, nikada blokada.
8. Cena konačna — PDV uključen, bez skrivenih troškova.
9. Podrška ne zavisi od cene — odgovara isti čovek.
10. Moralni imperativ: nema skrivenog produžavanja; istek sponzora → Besplatno.

### §5.4 Zero-cost infrastruktura

| Stavka | Rešenje |
|---|---|
| Hosting | GitHub Pages |
| CI/CD | GitHub Actions besplatni nivo |
| Telemetrija | Lokalni JSON logovi; server tek uz prihod i opt-in |
| Licenciranje v1.x | Lokalna Ed25519 validacija van mreže |
| Keygen CE | Opciono, kasnije |
| Zaštita koda | ConfuserEx2 |
| Instalater | WiX / Inno Setup |
| Potpisivanje koda | Jedini realan trošak; odlaže se do prihoda ili App Store izdanja |

---

## §6 — KONKURENCIJA I MATRICA PORTFELJA

### §6.1 Metodologija ocenjivanja

**Master skala 0–10** koristi se za ceo portfelj i konkurenciju: prosek pet dimenzija **F** (funkcije i kvalitet izlaza), **C** (cena naspram vrednosti), **P** (podrška, dokumentacija, forum), **T** (tempo razvoja), **I** (integracija).

Interpretacija: ≥8.0 = „kupujemo tržište“; 6.0–7.9 = ravnopravna borba; <6.0 = naša prilika.

**100-bodovna skala:** pokrivenost formata 20 · dubina formata 15 · verifikacija i automatska popravka 15 · grupni rad i radni tok 15 · dokazana upotreba 15 · održavanje 20.

Pravila:
- Samo javno proverljivo.
- Planirane funkcije ne donose poene.
- Neprovereno se ne boduje.
- Održavanje starije od 12 meseci gubi polovinu poena.
- Cena se boduje tek kada proizvod postoji i radi.

**Mapiranje:** 0–10 ≈ /100, ali kolona „Mi“ je cilj, a /100 je trenutno stanje. Nikada ih ne mešati.

### §6.2 Detaljni profili ključnih konkurenata (online provera 2026-12-01)

> **Napomena 2026-12-06:** cene i verzije u ovoj sekciji su istorijski podaci iz ranijih sesija. Nisu ponovo proverene online 2026-12-06 i ne smeju se koristiti u javnom marketingu bez svežeg izvora.

| Konkurent / programer | Poslednja verzija | Cena i model | Šta radi | Šta preuzimamo | Šta im fali (naša prednost) | Ocena | Status cene |
|---|---|---|---|---|---|---|---|
| **AutoDXF** — Basic d.o.o. (SI) | v6.2, Inventor 2018–2027 | **299 EUR + PDV**, vezano za računar; nadogradnja 50% | Grupni ravni obrazac → DXF/DWG/STEP, BOM, tekst i oznake savijanja, detekcija navoja/rupa, Word lista delova, rotacija/flip | Mapiranje slojeva, metapodaci savijanja, izvoz u Word, rotacija/flip | Nema PDF/STL, verifikacije ni automatske popravke | 7.8 | 📋 Istorijski podaci |
| **MGFX DXF Flat Pattern Exporter** — Micrographics (ZA) | v10.0.6 | **$98 (1) · $191 (2) · $284 (3) · $377 (4)** | Brz grupni DXF iz okruženja lima | Brzina i „jedan klik“ tok; model količinskog popusta | Nema PDF/STEP/STL, verifikacije ni popravke | 6.4 | 📋 Istorijski podaci |
| **Publish Tool** — Pepping Mechanical Design | Inventor 2019–2025 | Licence 1/2/3 godine; doživotne ukinute 2025-01-01 | DXF/DWG/STEP, slojevi, imena fajlova, tekst savijanja, auto crteži, dimenzije, BOM, PDF | Pravila razvijanja u 1 klik, auto-generisanje crteža | Nema proveru fontova ni Print-to-PDF rezervu | 6.8 | 📋 Istorijski podaci |
| **Drawing Porter** — Micrographics (ZA) | v3.0.0 (2022) | Besplatan | Grupna štampa/izvoz PDF, DWG, SAT, STEP | Pristup „prvo sklop“ | Zastareo, nema verifikacije | 5.6 | 📋 Istorijski podaci |
| **Easy Batch Publisher** — Free Radical (JP) | v1.26.0410.0, Inventor 2027 | Probni (15 crteža), puna verzija na upit | Grupni PDF/DWG/DXF, lista crteža iz BOM-a | Lista crteža vođena BOM-om | Cena nije javna, nema verifikacije | 6.2 | 📋 Istorijski podaci |
| **Batch Publish** — Bas Automation Services | Aktivno | Besplatan | Grupno objavljivanje 3D PDF, DXF, DWG, STEP, PDF | Besplatan višeformatni grupni tok | Nema verifikacije, popravke ni dubinskog DXF | 6.0 | 📋 Istorijski podaci |
| **ProtoTech 3DPDF Exporter** | v6.0.24190.3534 | ~$99–109 osnovna · floating $399 · automation $499 | U3D/PRC 3D PDF, boje lica, lozinka, kontrola preciznosti, iLogic | Enkripcija i kontrola kvaliteta | Samo 3D PDF | 7.2 | 📋 Istorijski podaci |
| **Blue Mech** (bluemech.de) | TBR v26.0.1 | TBR 4,99 EUR; Single/All Apps × Yearly/Lifetime | Grupna zamena naslovnih blokova i ivica, okidači, izveštaj | Sinhronizacija na okidače, izveštaj grešaka | Nema višeformatni izvoz ni popravku | 7.7 | 📋 Istorijski podaci |
| **KRION Consulting** | Aktivno | 20 USD | PDF, DWG, DXF, DWF, SAT, STEP, IGES | Čist grupni UX | Nema verifikacije ni ekspertski DXF | 6.0 | 📋 Istorijski podaci |
| **CCToolBox** — Lars Sandberg | Freeware | Besplatan | „Project Export“ (PDF/STEP/DXF sa sufiksom revizije) | Kredibilitet zajednice | Javni trag proizvoda nije potvrđen | 5.8 | ⚠️ Nepotvrđeno |
| **MuM Multitool, inventor-tools.de, hjalte.nl, Axcast** | Aktivno | Besplatno–$$ | Multifunkcionalni Inventor alati, grupni izvoz, ERP/BOM most | Ideje za UX | Fragmentirano, bez verifikacije | 6.5 | 📋 Istorijski podaci |
| **Hager & Meisinger** | Aktivno | 500+ USD | Robustni alati za limene radove | Dubina domena lima | Ekstremno skupi, zatvoren ekosistem | 7.0 | 📋 Istorijski podaci |
| **FlatPatternExporter / iLogicXporter / Laser Exporter / Flat Pattern Extractor** | Razno | 0 / 0 / 29 / 75 USD | Jednoformatni ravni obrazac DXF, osnovni batch | Cena kao orijentir | Nema verifikacije, popravke ni javnih recenzija | 4.5–5.5 | 📋 Istorijski podaci |
| **SigmaNEST** (i ProNest, Lantek, TruTops, FastCAM) | Industrijski standard | 8.000–35.000 USD/sedište + održavanje | True-shape gnezdo, zajednička linija, ostaci, troškovi | Sortiranje po materijalu/mašini, logika ostataka | Cena van domašaja malih firmi | 8.4 | ⚠️ Nije javno potvrđeno |
| **KeyShot Studio Professional** | Pretplata | $1.299/god | Fotorealističan render, AI funkcije | Biblioteka materijala, HDRI | Nije integrisan u Inventor tok | 9.0 | 📋 Istorijski podaci |
| **Bluebeam Revu** | Aktivno | Basics $260 · Core $330 · Complete $440 · Max $590 | PDF oznake, grupni rad, poređenje, OCR | Grupna obrada i UX oznaka | Nije CAD-specifičan, pretplata | 7.5 | 📋 Istorijski podaci |
| **Autodesk Vault / PDM** | Basic/Professional/Enterprise | od 195 USD/korisnik/god | Check-in/out, revizije, životni ciklus, BOM, ECO | Direktna integracija, ne konkurencija | Cena i kompleksnost za male firme | 8.6 | 📋 Istorijski podaci |
| **Autodesk PDM & Manufacturing Collection** | Aktivno | 2.585–3.180 USD/korisnik/god | Inventor + Fusion + AutoCAD + Nesting + Simulation | Orijentir za vrednost paketa | Cena, obavezan cloud tok | 9.0 | 📋 Istorijski podaci |
| **ToDoT CA – Batch pdf and print** | App Store | Trial / listing | Assembly-driven batch: STEP, PDF/DXF/DWG/DWF; ribbon Export dugmad | Assembly-driven batch UX | Nema verifikacije ni popravke | 5.5 | 📋 Istorijski podaci |
| **Invensave** | App Store | Node licensing | Bulk konverzija PDF/DWG/DXF/DWF/DWFx/SAT/STEP/IGES van Inventora | Širina formata | Desktop app, ne native ribbon tok | 5.7 | 📋 Istorijski podaci |
| **hollypapp65 privatni add-in** | Forum | N/A | 5 ribbon dugmadi: Export PDF/DWG/DXF/WEB/Folder; WinForms pao na IV2026 | Mali ikonografski ribbon UX | Javni trag nepotvrđen; nije za testiranje | — | ⚠️ Forum testimonial |

**Nova konkurentska činjenica (2026-12-01):** MGFX već ima količinski popust — 4 licence za $377, tj. $94,25 po licenci. Naš timski cenovnik (49 USD/lic) je i dalje jeftiniji, ali tvrdnja „mi smo jedini sa timskim popustom“ **nije tačna** i ne sme se koristiti u marketingu.

### §6.3 „Siva zona“: iLogic skripte, VBA makroi i forumska rešenja

Besplatna rešenja korisnici skupljaju sa foruma (WCrihfield, GosponZ, CADTutor, GrabCAD). Problem: korisnik mora da kopira kod, kreira pravilo i otklanja grešku; VBA je spor i puca na velikim sklopovima.

**Naša strategija:** ne borimo se protiv besplatnog — prodajemo udobnost, brzinu, pouzdanost i podršku. Inženjer koji zarađuje 50 USD/h neće trošiti 2 sata na debug iLogic skripte kada alat košta 49 USD.

### §6.4 Međuplatformska konkurencija

| SolidWorks alat | Cena | Naš ekvivalent | Naša cena | Prednost |
|---|---|---|---|---|
| SolidWorks CAM | 3.000–10.000 USD | CAM post-procesor | 99 USD jednokratno | Lokalno |
| DriveWorks | 5.000+ USD | iLogic Pro + Generator porodica + Upravljač parametrima | 79 USD po dodatku | Jeftinije, integrisano |
| Tolos (DXF Tools) | 300 USD | DXF Master Pro | 69 USD jednokratno | Više funkcija |
| FeatureWorks | U sklopu SolidWorks | Prepoznavanje elemenata | — | Dublje prepoznavanje iz uvezene geometrije |
| Weldments / Routing / Frame | U sklopu SolidWorks | Komplet zavarivanja / cevi / Frame Generator Pro | — | Integrisano u Inventor tok |

| Fusion 360 modul | Cena ekstenzije | Naš ekvivalent | Naša cena | Prednost |
|---|---|---|---|---|
| Manufacturing ekstenzija | 545 USD/god | Nesting Pro + CAM | 149 + 99 USD jednokratno | Lokalno, bez oblaka |
| Generativni dizajn | U Manufacturing | Generativni dizajn Lite | 149 USD jednokratno | Lokalno, bez cloud lock-in-a |
| Simulacija | 545 USD/god | Analizator konstrukcija | 199 USD jednokratno | Jeftinije, u Inventoru |

⚠️ Cene u §6.4 su prenete iz ranije sesija i **nisu ponovo proverene 2026-12-06**. Ne koristiti u javnom poređenju bez svežeg izvora.

### §6.5 Samostalna i ne-tržišna konkurencija

| Softver | Cena | Šta radi | Naša prednost |
|---|---|---|---|
| SigmaNEST | 8.000–35.000+ USD ⚠️ | Industrijsko gnezdo | Nesting Pro (149 USD) pokriva ~80% potreba za ~1% cene |
| KeyShot | 1.299 USD/god ✅ | Fotorealističan render | Render Pro (99 USD) — „dovoljno dobro“ |
| Bluebeam Revu | 260–590 USD/god ✅ | PDF oznake i grupni rad | PDF Publisher Pro (49 USD) — CAD-specifičan |
| Windchill / Teamcenter | 10.000+ USD ⚠️ | Preduzetnički PLM | PLM most (199 USD) — lagani konektor |
| CutList Plus | 199 USD 📋 | 1D/2D optimizacija | Optimizator sečenja (39 USD), integrisan |
| TechSoft 3D PDF / ProtoTech | 299 / ~99 USD ✅ | 3D PDF izvoz | 3D PDF kreator (49 USD) + verifikacija |
| SAP / Oracle ERP | 50.000+ USD ⚠️ | Preduzetnički ERP | ERP most (249 USD) — jednostavan BOM izvoznik |
| MeshLab / PrusaSlicer | Besplatno | Uređivanje mreže i slicanje | STL/OBJ Master — popravka jednim klikom iz Inventora |
| CadExchanger / HOOPS Exchange | Komercijalno 📋 | Cross-CAD konverzija | Univerzalni prevodilac po ceni jedne licence |
| Autodesk ReCap Pro | Pretplata 📋 | LAS/LAZ/E57 | Uvoznik oblaka tačaka direktno u Inventor |
| BarTender / NiceLabel | Skupo 📋 | Etikete i barkodovi | QR/DataMatrix iz iProperties (19 USD) |
| nTopology / optiSlang | Skupo 📋 | Topološka optimizacija | Optimizator dizajna u Inventoru |
| BIMcollab / Solibri / BlenderBIM | Razno / besplatno 📋 | Sudari, BCF, IDS | BIM koordinator i IFC validator iz Inventora |
| SDS/2 / Tekla / Moldflow / Logopress3 | Skupo ⚠️ | Specijalizovana industrija | Partnerstvo/integracija pre konkurencije (§6.10) |

### §6.6 Nezavisni programeri, blogovi i portali

- **Curtis Waguespack** (Autodesk): blog o iLogic-u je referenca → integrisati najbolje prakse u iLogic Pro.
- **Brian Ekins** (Autodesk): API obrasci za stabilnost.
- **Lars Sandberg** (CCToolBox): poštovan u zajednici → partnerski/affiliate program, ne borba.
- **CAD-Blocks.net / GrabCAD:** objavljivati besplatne „lagane“ verzije kao magnet.
- **Autodesk Forums:** glavni izvor povratne sprege; aktivno učestvovati, nuditi besplatne alate, graditi kredibilitet.
- **Autodesk Developer Blog:** zvanični izvor za .NET tranziciju i add-in kompatibilnost.
- **CADTutor:** tutorijali koji koriste naše alate.
- **YouTube:** demonstracije alata u akciji.

### §6.7 Konkurenti van tržišta

| Tip | Primeri | Naša reakcija |
|---|---|---|
| Interni CAD alati | Firme razvijaju sopstvene alate | Jeftinija, održavana alternativa |
| Slobodni programeri | Pojedinci prodaju custom alate | Standardizovan, testiran proizvod |
| Univerzitetski projekti | Studentski GitHub projekti | Produkcioni kvalitet i podrška |
| Otvoreni kod alternative | Besplatni GitHub alati | Gradimo na open-source srcu, dodajemo UI, verifikaciju i podršku |

### §6.8 Matrica portfelja — 78 redova

#### Kategorija 1 — Izvoz i međusobna delotvornost

| # | Dodatak | Ključni konkurent | Šta radi / planira | Šta preuzimamo | Šta nudimo | Mi | Oni |
|---|---|---|---|---|---|---|---|
| 1 | Expert Export | MGFX + AutoDXF | PDF/DXF/STEP/STL batch | Brzina, slojevi | Verifikacija, 59 USD | 9.0 | 6.4 |
| 2 | DXF Master Pro | AutoDXF | Ravni obrazac | Mapiranje slojeva | Spline→polyline, 69 USD | 8.8 | 7.8 |
| 3 | PDF Publisher Pro | Bluebeam | PDF/A, oznake | Grupni PDF | Provera fontova, 49 USD | 8.4 | 7.5 |
| 4 | STEP/IGES/SAT paket | KRION | Grupna konverzija | Brzina | Provera šeme, 39 USD | 8.2 | 6.0 |
| 5 | STL/OBJ Master | MeshLab | Mesh uređivanje | Besplatna alternativa | Popravka u 1 klik, 39 USD | 8.0 | 6.5 |
| 6 | DWG/DWF razmena | AutoCAD | DWG nativno | Format | IDW↔DWG, 49 USD | 7.8 | 6.8 |
| 7 | IFC/BIM izvoznik | Autodesk IFC | IFC2x3/4/4x3 | Provera šeme | COBie, 79 USD | 8.1 | 7.0 |
| 8 | Izvoz slika i rendera | Screen capture | Snimak ekrana | — | Više uglova, 29 USD | 7.6 | 5.5 |
| 9 | 3D PDF kreator | ProtoTech | U3D/PRC | Enkripcija | 49 USD | 8.0 | 7.2 |
| 10 | Uvoznik oblaka tačaka | ReCap | LAS/LAZ/E57 | Formati | Direktno u Inventor, 99 USD | 7.5 | 7.0 |
| 11 | VR/AR izvoznik | Babylon.js | glTF/USDZ | Cevovod | Lokalno, 49 USD | 7.7 | 6.0 |
| 12 | Univerzalni prevodilac | CadExchanger | Cross-CAD | Formati | 149 USD | 7.4 | 7.6 |

#### Kategorija 2 — Proizvodnja i CNC

| # | Dodatak | Konkurent | Šta radi | Šta preuzimamo | Šta nudimo | Mi | Oni |
|---|---|---|---|---|---|---|---|
| 13 | Komplet alata za lim | AutoDXF | Ravni obrazac | Savijanje | Lim + gnezdo, 99 USD | 8.5 | 7.6 |
| 14 | Nesting Pro | SigmaNEST | Gnezdo | Sortiranje | 2D/3D, 149 USD | 8.6 | 8.4 |
| 15 | Optimizator sečenja | CutList Plus | 1D/2D | Algoritam | 39 USD | 8.2 | 6.8 |
| 16 | CAM post-procesor | Fusion Mfg | G-kod | Struktura | Lokalno, 99 USD | 7.9 | 8.2 |
| 17 | Komplet za zavarivanje | CadWeld | Simboli | Standardi | WPS, 79 USD | 7.6 | 6.4 |
| 18 | Dizajner cevovoda | Plant 3D | Rutiranje | Tabele | P&ID, 199 USD | 7.7 | 7.6 |
| 19 | Frame Generator Pro | Inventor FG | Profili | Sečenje | Normativi, 99 USD | 7.8 | 7.4 |
| 20 | Komplet za obradu | HSMWorks | Alati | Tablice | Vreme/cena, 99 USD | 7.5 | 8.0 |
| 21 | Paket za aditivnu prod. | Netfabb | Slicanje | Logika | DfAM, 149 USD | 7.6 | 7.8 |
| 22 | Komplet za kontrolu kvaliteta | GlobalTol | Inspekcija | GD&T | CMM/SPC, 199 USD | 7.8 | 7.2 |

#### Kategorija 3 — Dokumentacija i crtež

| # | Dodatak | Konkurent | Šta radi | Šta preuzimamo | Šta nudimo | Mi | Oni |
|---|---|---|---|---|---|---|---|
| 23 | Automatizator crteža | Blue Mech | Auto crteži | Prikaz | BOM, 149 USD | 8.3 | 7.6 |
| 24 | BOM Master | OpenBOM | BOM | Struktura | Lokalno, 79 USD | 8.4 | 7.5 |
| 25 | Upravljač naslovnim blokom | Blue Mech | Zamena blokova | Okidači | Šabloni, 49 USD | 8.5 | 7.7 |
| 26 | Upravljač revizijama | Vault | Revizije | Šeme | ECO, 99 USD | 8.0 | 7.8 |
| 27 | Proveravač crteža | Blue Mech | Provera | Liste | Standardi, 49 USD | 8.2 | 7.0 |
| 28 | Pisač specifikacija | Ručno | Specifikacije | — | Auto, 39 USD | 7.9 | 4.5 |
| 29 | Generator kataloga | InDesign | Katalozi | — | Iz sklopa, 79 USD | 7.6 | 4.5 |
| 30 | Generator priručnika | Ručno | Servisni vodič | Eksplozije | Auto, 99 USD | 7.7 | 5.5 |
| 31 | Generator etiketa | BarTender | Barkodovi | Formati | QR, 19 USD | 8.1 | 7.4 |

#### Kategorija 4 — Automatizacija dizajna

| # | Dodatak | Konkurent | Šta radi | Šta preuzimamo | Šta nudimo | Mi | Oni |
|---|---|---|---|---|---|---|---|
| 32 | iLogic Pro | LDESIGN | Pravila | Codeblock | Editor, 79 USD | 8.4 | 7.6 |
| 33 | Upravljač parametrima | DriveWorks | Parametri | Formula | Optimizacija, 79 USD | 8.3 | 8.0 |
| 34 | Generator porodica | DriveWorks | Porodice | iPart | Tabele, 99 USD | 8.2 | 8.1 |
| 35 | Optimizator dizajna | nTopology | Optimizacija | Ciljevi | Lokalno, 149 USD | 7.8 | 8.2 |
| 36 | Generativni dizajn Lite | Fusion | Generative | Koncept | Lokalno, 149 USD | 8.0 | 8.3 |
| 37 | Automatizator sklopova | Skripte | Skripte | Ideje | BOM, 99 USD | 7.9 | 5.0 |
| 38 | Automatizator skica | Skripte | Skripte | — | Validacija, 49 USD | 7.8 | 5.0 |
| 39 | Prepoznavanje elemenata | FeatureWorks | Feature recognition | Heuristike | 79/149 USD | 7.8 | 7.5 |

#### Kategorija 5 — BIM i arhitektura

| # | Dodatak | Konkurent | Šta radi | Šta preuzimamo | Šta nudimo | Mi | Oni |
|---|---|---|---|---|---|---|---|
| 40 | BIM koordinator | BIMcollab | Sudari | BCF | Iz Inventora, 199 USD | 8.0 | 8.2 |
| 41 | IFC validator | Solibri | Provera | IDS | Popravka, 99 USD | 8.1 | 7.6 |
| 42 | Revit Link Pro | Revit | Sinhronizacija | Porodice | Mapiranje, 149 USD | 7.8 | 8.4 |
| 43 | Upravljač objektima | Archibus | FM | COBie | 99 USD | 7.5 | 7.8 |
| 44 | Analizator energije | Insight | Energija | Metodologija | LEED, 149 USD | 7.4 | 8.0 |
| 45 | Analizator konstrukcije | Nastran | FEA | Mreža | 199 USD | 7.9 | 8.1 |
| 46 | MEP koordinator | Revit MEP | Rutiranje | Logika | 199 USD | 7.3 | 8.3 |

#### Kategorija 6 — Renderovanje i vizuelizacija

| # | Dodatak | Konkurent | Šta radi | Šta preuzimamo | Šta nudimo | Mi | Oni |
|---|---|---|---|---|---|---|---|
| 47 | Render Pro | KeyShot | Render | Materijali | 99 USD | 8.0 | 9.0 |
| 48 | Animacioni studio | KeyShot | Animacije | Sekvence | 99 USD | 7.9 | 8.2 |
| 49 | Kreator VR iskustva | Sketchfab | Web VR | glTF | 79 USD | 7.6 | 7.4 |
| 50 | Kreator AR iskustva | Vuforia | AR | Markeri | 99 USD | 7.5 | 7.6 |
| 51 | Kreator videa | Camtasia | Snimanje | — | 49 USD | 7.3 | 6.5 |
| 52 | Upravljač materijalima | Inventor | Materijali | — | 39 USD | 7.5 | 6.0 |

#### Kategorija 7 — Podaci i analitika

| # | Dodatak | Konkurent | Šta radi | Šta preuzimamo | Šta nudimo | Mi | Oni |
|---|---|---|---|---|---|---|---|
| 53 | Procenjivač troškova | SigmaNEST | Costing | Struktura | 99 USD | 8.1 | 7.6 |
| 54 | Pratilac zaliha | ERP | Zalihe | Pragovi | 79 USD | 7.5 | 6.0 |
| 55 | PLM most | Windchill | PLM | Most | 199 USD | 8.0 | 8.4 |
| 56 | ERP most | SAP/Oracle | ERP | BOM | 249 USD | 7.9 | 8.5 |
| 57 | Kontrolna tabla | Usage | Statistika | Metrike | 49 USD | 7.8 | 6.5 |
| 58 | Generator izveštaja | Excel/Word | Izveštaji | Šabloni | 39 USD | 7.9 | 5.5 |

#### Kategorija 8 — Uslužni programi

| # | Dodatak | Konkurent | Šta radi | Šta preuzimamo | Šta nudimo | Mi | Oni |
|---|---|---|---|---|---|---|---|
| 59 | Preimenovač fajlova | BRU | Grupno | Pravila | 29 USD | 8.3 | 7.0 |
| 60 | Grupni uređivač svojstava | Blue Mech | iProperties | Formula | 49 USD | 8.4 | 7.2 |
| 61 | Glavni pretraživač | Vault | Pretraga | Indeks | 49 USD | 7.9 | 7.4 |
| 62 | Organizator fajlova | Ručno | Sortiranje | — | 39 USD | 7.8 | 5.5 |
| 63 | Upravljač backupom | Vault | Verzije | Istorija | 49 USD | 7.7 | 7.6 |
| 64 | Analizator performansi | Skripte | Zdravlje | — | 39 USD | 8.0 | 5.0 |
| 65 | Pomoćnik za migraciju | Autodesk | Porting | Provera | 49 USD | 7.8 | 6.0 |
| 66 | Čistač siročadi | Skripte | Vault cleanup | — | 49 USD | 8.1 | 5.0 |

#### Kategorija 9 — Specijalizovana industrija

| # | Dodatak | Konkurent | Šta radi | Šta preuzimamo | Šta nudimo | Mi | Oni |
|---|---|---|---|---|---|---|---|
| 67 | Dizajner snopova | Inventor Electrical | Žice | Konektori | 199 USD | 7.7 | 8.0 |
| 68 | Dizajner čelika | SDS/2, Tekla | Čelik | Normativi | 249 USD | 7.8 | 8.4 |
| 69 | HVAC dizajner | Revit MEP | Kanali | Proračun | 199 USD | 7.4 | 8.2 |
| 70 | Dizajner kalupa | Moldflow | Kalupi | Simulacija | 299 USD | 7.7 | 8.3 |
| 71 | Dizajner alata | Logopress3 | Alati | Trake | 199 USD | 7.6 | 8.2 |
| 72 | Dizajner držača | Ručno | Stezanje | — | 99 USD | 7.9 | 5.5 |
| 73 | CNC za drvo | Woodwork | Nameštaj | Okovi | 149 USD | 7.5 | 7.0 |

#### Kategorija 10 — Budućnost-otporni alati

| # | Dodatak | Šta nudimo | Mi | Oni | Rizik AI |
|---|---|---|---|---|---|
| 74 | Sanitizer CAD podataka | GDPR metadata cleanup | 8.0 | 5.0 | Nizak |
| 75 | AI Asistent za iProperties | Auto popunjavanje | 8.2 | 5.0 | Srednji |
| 76 | Nametač standarda crteža | ISO/ANSI pravila | 7.9 | 5.0 | Nizak |
| 77 | AI prediktivno održavanje | Predikcija kvara | 7.6 | 5.0 | Nizak |
| 78 | Vault Orphan Cleaner Pro | Arhiviranje | 8.1 | 5.0 | Nizak |

### §6.9 Rezime ocena

| Kategorija | Prosek Mi | Prosek Oni | Prednost |
|---|---|---|---|
| 1. Izvoz | 8.2 | 6.7 | +1.5 |
| 2. Proizvodnja | 8.1 | 7.7 | +0.4 |
| 3. Dokumentacija | 8.1 | 6.8 | +1.3 |
| 4. Automatizacija | 8.0 | 7.5 | +0.5 |
| 5. BIM | 7.9 | 7.9 | 0 |
| 6. Render | 7.6 | 7.3 | +0.3 |
| 7. Podaci | 7.9 | 7.6 | +0.3 |
| 8. Uslužni programi | 8.0 | 6.6 | +1.4 |
| 9. Specijalizovano | 7.7 | 7.9 | -0.2 |
| 10. Budućnost | 7.9 | 6.0 | +1.9 |
| **UKUPNO** | **8.0** | **7.2** | **+0.8** |

### §6.10 Strategija konkurencije specijalizovanim alatima

**Kontekst:** Kategorija 9 je jedina gde smo inferiorni (7.7 vs 7.9). Konkurenti: **SDS/2** (čelične konstrukcije), **Tekla Structures** (BIM za čelik/beton), **Moldflow** (simulacija brizganja), **Logopress3** (alati za presovanje).

**Zašto su trenutno bolji:**
1. **Decenije domenskog znanja** — 30–60 godina iskustva vs naših 0.
2. **Duboka integracija sa proizvodnjom** — CNC kod, optimizacija mašina, proračun habanja.
3. **Baza korisnika i feedback loop** — stotine hiljada korisnika dnevno daje povratne informacije.
4. **Certifikacije i standardi** — AISC, BIM Level 2/3, validacija od vodećih proizvođača.
5. **Podrška i obuka** — lokalni partneri u desetinama zemalja.

**Naša strategija: „80/20 pristup“ + partnerstvo umesto direktne konkurencije.**

#### Princip 1: Pokriti 80% potreba za mali deo cene

⚠️ **Sve enterprise cene ispod su procene iz ranije sesija i NISU javno potvrđene 2026-12-06.** Koriste se interno za orijentaciju, **ne smeju se objaviti u marketingu bez svežeg izvora**.

| Alat | Procena cene (⚠️ nepotvrđeno) | Naš dodatak | Naša cena (✅ kanonska) |
|---|---|---|---|
| SDS/2 | ~12.000 USD/god | Dizajner konstrukcionog čelika | 249 USD jednokratno |
| Tekla Structures | ~15.000 USD/god | Dizajner konstrukcionog čelika | 249 USD jednokratno |
| Moldflow | ~8.000 USD/god | Dizajner kalupa | 299 USD jednokratno |
| Logopress3 | ~10.000 USD/god | Dizajner alata | 199 USD jednokratno |

**Target:** male firme (1–10 zaposlenih) u Srbiji i regionu koje ne mogu da priušte enterprise rešenja.

**Ilustracija potencijala (hipoteza, ne prognoza):** ako u Srbiji postoji ~1.800 malih firmi koje rade sa čelikom, i ako osvojimo 10% po 249 USD, to je ~44.800 USD. Broj firmi i stopa konverzije **nisu provereni** — ovo je scenario za planiranje, ne obećanje prihoda. **Nikada ne množiti nepotvrđene brojeve u javnu projekciju.**

#### Princip 2: Šta RADIMO u v1.0 (80% slučajeva)

| Dodatak | Funkcionalnost u v1.0 | Šta NE radimo |
|---|---|---|
| **Dizajner konstrukcionog čelika** | Proračun nosivosti profila (IPE, HEA, UPE, CEA) po Eurocode 3 + osnovne veze + BOM | Detaljne veze, CNC export za mašine |
| **Dizajner cevovoda** | P&ID dijagrami + proračun pada pritiska + 3D routing + izometrijski crteži | Dinamička simulacija fluida, proračun udara vode |
| **Dizajner kalupa** | Geometrija jezgro/šupljina + kanali hlađenja + sistem izbacivanja + BOM | Simulacija toka plastike, optimizacija ciklusa |
| **Dizajner alata** | Osnovni layout alata + proračun sile prese + izbor standardnih komponenti | Detaljna simulacija habanja, optimizacija geometrije |

#### Princip 3: Šta RADIMO u v2.0

| Dodatak | Funkcionalnost u v2.0 |
|---|---|
| Dizajner konstrukcionog čelika | Detaljne veze + auto-generisanje radioničkih crteža |
| Dizajner cevovoda | Proračun udara vode + specifikacija ventila i prirubnica |
| Dizajner kalupa | Osnovna simulacija hlađenja + proračun ciklusa |
| Dizajner alata | Simulacija habanja (prosta) + optimizacija geometrije |

#### Princip 4: Partnerstvo za napredne funkcije

| Naš dodatak | Partner | Tip integracije |
|---|---|---|
| Dizajner konstrukcionog čelika | Tekla Structures | Export .ifc → import u Tekla za detaljne veze i CNC |
| Dizajner cevovoda | AutoCAD Plant 3D | Export P&ID u Plant 3D format |
| Dizajner kalupa | Autodesk Moldflow | Export geometrije kalupa za simulaciju toka |
| Dizajner alata | Logopress3 | Export layout-a alata za simulaciju habanja |

**Benefit:** mi pokrivamo 80% (dizajn, proračun, BOM), partner 20% (simulacija, CNC, optimizacija). **Partnerstvo je namera, ne dogovoren ugovor** — ne predstavljati kao postojeće.

#### Princip 5: Lokalna podrška

Podrška na srpskom, engleskom, nemačkom, francuskom (13 jezika u planu). Cilj odgovora ~2 sata. Video tutorijali na srpskom.

#### Princip 6: Native integracija sa Inventorom

SDS/2 i Tekla su standalone aplikacije — zahtevaju export/import. Mi radimo direktno u Inventoru, bez dodatnih licenci.

#### Konkretni plan po dodatku

**Dizajner konstrukcionog čelika (v1.0 — 3 meseca):** proračun nosivosti po Eurocode 3 · 10 najčešćih tipova veza · BOM u Excel · auto-generisanje osnovnog crteža · **249 USD**.

**Dizajner cevovoda (v1.0 — 4 meseca):** P&ID simboli · Darcy-Weisbach pad pritiska · osnovni 3D routing · izometrijski crteži · BOM · **199 USD**.

**Dizajner kalupa (v1.0 — 5 meseci):** jezgro/šupljina · auto-routing kanala hlađenja · izbor standardnih elemenata izbacivanja · BOM · **299 USD**.

**Dizajner alata (v1.0 — 4 meseca):** layout (traka, matrica, probijač) · sila prese · standardne komponente (vodilice, opruge) · BOM · **199 USD**.

#### Marketing strategija

**Poruka (bez nepotvrđenih cena):** „Pokrijte 80% svakodnevnog posla u Inventoru — bez enterprise pretplate i bez izlaska iz CAD-a.“

**Taktike:** YouTube tutorijali na srpskom · besplatni nivo bez watermark-a · prisustvo na forumu · besplatne licence za studente Mašinskog i Građevinskog fakulteta · case studies sa stvarnim brojevima kad ih budemo imali.

#### Rizici i mitigacija

| Rizik | Verovatnoća | Uticaj | Mitigacija |
|---|---|---|---|
| Korisnici očekuju punu funkcionalnost kao SDS/2 | Visoka | Srednji | Jasno komunicirati 80/20 — šta NE radimo |
| Nedostatak domenskog znanja | Srednja | Visok | Konsultant iz industrije 1–2 dana mesečno |
| Sporo usvajanje | Srednja | Srednji | Fokus na male firme; besplatan nivo |
| Konkurenti snize cene | Niska | Nizak | Naša cena je red veličine niža |
| **Objavljivanje nepotvrđenih enterprise cena** | Srednja | Visok (pravni) | §0.4 status; nijedna ⚠️ cena ne ide u marketing |

#### Zaključak

Ne možemo (još) biti bolji od specijalista u svemu. Možemo biti **dovoljno dobri** za 80% korisnika po deliću cene. Ne jurimo ih u dubini funkcija — igramo našu igru: širina pristupačnosti, lokalna podrška, native integracija, poštena cena.

---

## §7 — ANALIZA RAZMAKA I STRATEGIJA

### §7.1 Šta radimo bolje

Grupni izvoz sa verifikacijom, DXF spline→polyline, PDF provera fontova, Print-to-PDF rezerva.

### §7.2 Šta konkurencija ne radi

Niko od proverenih konkurenata nema isti kombinovani tok verifikacije i automatske popravke. Automatska popravka je i dalje planirana i ne oglašava se kao gotova.

### §7.3 Šta adaptiramo

Fusion: generativni dizajn i nesting. SolidWorks: DriveWorks. CATIA: Knowledge Advisor. NX: Sync Modeling.

### §7.3B — Alias mapping za iProperties (lekcije #8–#11, #103)

Tokeni u šablonima koriste kratka imena bez razmaka, ali Inventor iProperties imaju puna imena sa razmacima. `FilenameTemplateEngine` mora imati tro-nivo rezoluciju:

```csharp
private static readonly Dictionary<string, string> PropertyAliases =
    new(StringComparer.OrdinalIgnoreCase)
{
    { "PartNumber", "Part Number" },
    { "PartNo", "Part Number" },
    { "PN", "Part Number" },
    { "Revision", "Revision Number" },
    { "Rev", "Revision Number" },
    { "Description", "Description" },
    { "Desc", "Description" },
    { "StockNumber", "Stock Number" },
    { "StockNo", "Stock Number" },
    { "Material", "Material" },
    { "Project", "Project" },
    { "Category", "Category" },
    { "Status", "Status" },
    { "Author", "Author" },
    { "Title", "Title" },
    { "Designer", "Designer" },
    { "Engineer", "Engineer" },
    { "Date", "Date" },
    { "CheckedBy", "Checked By" },
    { "ApprovedBy", "Approved By" },
};

// Vraća ime + dijagnostiku; fallback je PRAZAN STRING (lekcija #103)
public (string FileName, int UnresolvedTokenCount) ResolveWithDiagnostics(
    string template, Dictionary<string, string> properties,
    string docName, string docType)
{
    if (string.IsNullOrWhiteSpace(template))
        return (SanitizeFilename(docName), 0);

    int unresolved = 0;
    string result = TokenRegex.Replace(template, m =>
    {
        string token = m.Groups[1].Value;
        if (TryResolveToken(token, properties, out string value))
            return SanitizeFilename(value);
        unresolved++;
        return "";   // prazan string, NE "_MISSING_"
    });

    result = Regex.Replace(result, "_{2,}", "_").Trim('_');
    if (string.IsNullOrEmpty(result)) result = SanitizeFilename(docName);

    return (result, unresolved);
}

private bool TryResolveToken(string tokenName,
    Dictionary<string, string> properties, out string value)
{
    // Nivo 1: direktno
    if (properties.TryGetValue(tokenName, out value)) return true;

    // Nivo 2: alias
    if (PropertyAliases.TryGetValue(tokenName, out string realName) &&
        properties.TryGetValue(realName, out value)) return true;

    // Nivo 3: normalizovano
    string normalized = tokenName.Replace(" ", "").ToLowerInvariant();
    foreach (var kvp in properties)
    {
        if (kvp.Key.Replace(" ", "").ToLowerInvariant() == normalized)
        { value = kvp.Value; return true; }
    }

    value = "";
    return false;
}

private string SanitizeFilename(string input)
{
    if (string.IsNullOrEmpty(input)) return "";
    foreach (char c in System.IO.Path.GetInvalidFileNameChars())
        input = input.Replace(c, '_');
    return input.Trim();
}
```

**Fallback logika:**
- Ceo template prazan → `{doc:Name}`.
- Property ne postoji → **prazan string**, a brojač `UnresolvedTokenCount` raste.
- Višestruki underscore-i se kolapsuju: `Regex.Replace(result, "_{2,}", "_")`.
- Vodeći/završni underscore-i se trimuju: `result.Trim('_')`.
- Ako je posle sanitizacije ime prazno → base name dokumenta.
- Ako nijedan dokument-specifičan token nije uspeo i `{doc:Name}` nije u template-u, document base name se dodaje kao prefiks.
- `OutputPathPlanner` dodaje `_2`, `_3`, ... kada je izlazna putanja već zauzeta ili rezervisana.
- `{counter:000}` daje `001`, `002`, `003`; counter se resetuje po preview/export ciklusu.
- Email subject/body koriste `ResolveText`: document/property tokeni se uklanjaju i ne primenjuje se document fallback.

**Efekat:** `110-01_MISSING_Customer__2026-11-30.pdf` → `110-01_2026-11-30.pdf`. Korisnik i dalje vidi upozorenje u UI (narandžasta boja + brojač), ali ime fajla je čisto.

### §7.4 Šta radimo poštenije

Cena, podrška, transparentnost, privatnost, CI/CD, bez doživotnih obećanja.

---

## §8 — PUTOKAZ I FAZE

| Faza | Period | Cilj | Prekretnica |
|---|---|---|---|
| 1 — Temelj | Meseci 1–6 | Prvih 12 dodataka | Mesec 6: 1.000+ korisnika |
| 2 — Proširenje | Meseci 7–18 | +30 dodataka | Mesec 18: 5.000+ korisnika |
| 3 — Zrelost | Meseci 19–36 | +33 dodatka | Mesec 36: 10.000+ korisnika |

Brojke su interne aspiracije, ne prognoze.

---

## §9 — KONTROLNE LISTE

### Pre build-a
- GUID jedinstven.
- `[ComVisible(true)]` i `[Guid]`.
- UI je library bez App.xaml.
- Nema `System.IO` konflikta.
- Nema aggressive COM release-a.
- Testovi prolaze.
- Build 0 warninga.

### Pre deploy-a
- Build/publish uspešan.
- Svi DLL-ovi prisutni.
- Manifest ispravan.
- Inventor ugašen.
- Backup van ApplicationPlugins.
- SHA256 build i deploy se poklapaju.

### Posle deploy-a
- Inventor pokrenut.
- Add-in Loaded.
- Activate log postoji.
- Ribbon vidljiv.
- Export radi.
- Module path i SHA256 potvrđeni.

### Pre release-a
- Svi planirani motori implementirani.
- Verifikacija radi.
- Licenciranje testirano.
- Telemetrija opt-in.
- Teme, DPI, jezik, visoki kontrast.
- Instaler i deinstaler testirani.
- Signing i SBOM.
- CI/CD zelen.

### Test matrica

| Inventor | Windows 10 | Windows 11 | TFM |
|---|---|---|---|
| 2022–2024 | ✅ | ✅ | net48 |
| 2025–2026 | ✅ | ✅ | net8/net10 |
| 2027 | ⚠️* | ✅ | net10 |

\* Windows 10 za Inventor 2027 nije bezuslovno označen kao nepodržan: izvori se sukobljavaju. Pre release-a obavezno proveriti aktuelnu Autodesk system-requirements stranicu i stvarni host.

---

## §10 — REFERENCE I RESURSI

**Autodesk:**
- System requirements for Autodesk Inventor 2027.
- Requirements for products affected by the Microsoft .NET 10 transition.
- Inventor API Help.
- Autodesk Forums.
- Autodesk Developer Blog.

**Microsoft:**
- .NET support policy.
- .NET lifecycle.
- WPF documentation.
- AssemblyLoadContext documentation.

**Biblioteke:**
- PDFsharp — 6.2.4: MIT; 6.5.0+: AGPL-3.0-only ili komercijalna licenca.
- netDxf — MIT; arhiviran 2023-10-11.
- Clipper2 — BSL-1.0; verzija 2.0.0 online potvrđena 2026-12-06.
- geometry3Sharp — BSL-1.0.

**Alati:**
- WiX, Inno Setup, ConfuserEx2, GitHub Actions, softprops/action-gh-release@v3.

---

## §11 — VERZIJE, .NET I VAULT: MAKSIMUM IZ SVAKE VERZIJE

**Pravilo:** detektuj verziju domaćina, izaberi odgovarajuću izgradnju, iskoristi prednosti platforme i poštuj njena ograničenja. Kontrole se zasnivaju na `InventorMajor`, `InventorUpdate` i `Runtime`.

### §11.1 Inventor matrica

| Verzija | Major / Registry | .NET domaćin | OS | Naš TFM | Prednosti | Ograničenja |
|---|---|---|---|---|---|---|
| 2022 | 26 / 26.0 | .NET Framework 4.8 | Win10/11 64-bit | `net48` | WPF .NET Framework, AppDomain izolacija | Nema `DateOnly`/`TimeOnly`, MarkLayer/IFC/AssemblyContext |
| 2023 | 27 / 27.0 | .NET Framework 4.8 | Win10/11 64-bit | `net48` | `System.Text.Json`, `ValueTuple`, Tangent Arc Conversion | Isto kao 2022 |
| 2024 | 28 / 28.0 | .NET Framework 4.8 | Win10/11 64-bit | `net48` | STEP AP242 | Poslednja čisto `net48` godina; `28..` filter isključuje 2024 |
| 2025 | 29 / 29.0 | .NET 8 → .NET 10 posle update-a | Win10/11 64-bit | `net8.0-windows` / `net10.0-windows` | `DateOnly`/`TimeOnly`, `Span<T>`, ALC, MarkLayer | `BinaryFormatter` uklonjen; Apprentice bundled |
| 2026 | 30 / 30.0 | .NET 8 → .NET 10 posle update-a | Win10/11 64-bit | `net8.0-windows` / `net10.0-windows` | IFC4x3, ALC | Apprentice zaseban installer; tačan update proveriti |
| 2027 | 31 / 31.0 | **.NET 10** | **Win11 64-bit potvrđeno; Win10 ⚠️ konflikt izvora** | `net10.0-windows` primarno | C# 14, `System.Threading.Lock`, `UseInventorAssemblyContext` | `AdWebServicesWrapper` net10-only; Apprentice „not registered“ problem |

### §11.1B Dva pristupa izvozu

**Pristup 1: `Document.SaveAs()` — jednostavan, za osnovni export**

```csharp
doc.SaveAs(outputPath, true); // true = SaveCopyAs, ne menja original
```

- Automatski bira translator po ekstenziji za poznate formate.
- Ne otvara dijaloge za poznate formate.
- Ne podržava napredna podešavanja.

**Pristup 2: `TranslatorAddIn.SaveCopyAs()` — za ekspertske funkcije**

```csharp
TranslatorAddIn translator = (TranslatorAddIn)_app.ApplicationAddIns.ItemById[guid];
TranslationContext ctx = _app.TransientObjects.CreateTranslationContext();
ctx.Type = (IOMechanismEnum)13059;
NameValueMap opts = _app.TransientObjects.CreateNameValueMap();

if (translator.HasSaveCopyAsOptions[doc, ctx, opts])
{
    opts.Value["Vector_Resolution"] = 400;
}

DataMedium medium = _app.TransientObjects.CreateDataMedium();
medium.FileName = outputPath;
translator.SaveCopyAs(doc, ctx, opts, medium);
```

**Pravilo:** `SaveAs()` za osnovni export; `TranslatorAddIn` za mapiranje slojeva, izbor listova, AP242 šemu i slične ekspertske opcije. Konkretni parametri su u dokumentu dodatka.

### §11.2 .NET tranzicija

- Inventor 2027 **podržava .NET 10**; Autodesk navodi da net8 add-ins nastavljaju da rade bez obavezne rekompilacije, ali lokalni runtime test je i dalje obavezan.
- .NET 8 i .NET 9: EOL **2026-11-10**.
- .NET 10: LTS do **2028-11-14**.
- `net48` dodatak se ne učitava na Inventor 2025+; `net8`/`net10` se ne učitavaju na 2022–2024.
- **Entitlement izuzetak:** `AdWebServicesWrapper` je prebašen na .NET 10; plaćeni App Store dodaci koji proveravaju prava moraju na `net10.0-windows`.
- Za `net10` razvoj potreban je .NET 10 SDK.
- **Windows:** Windows 11 je potvrđena platforma za Inventor 2027; tvrdnja da je Windows 10 nije podržana ima konflikt izvora i mora se proveriti pre release-a.

### §11.3 Vault matrica

| Vault | Runtime | Naš TFM | Šta koristimo | Ograničenja |
|---|---|---|---|---|
| 2022–2024 | .NET Framework 4.5+ (WebServices) | `net48` | File iterations, svojstva, Life Cycle, Attach/Unlock | Stari WCF klijent |
| 2025 | .NET Framework klijent | `net48` | Isto | Ne radi iz `net8` projekta → `net48` VaultBridge |
| 2026 | .NET 8 → .NET 10 posle update-a | `net8.0-windows` / `net10.0-windows` | Moderniji klijent | Update Vault-a ide sa Inventor update-om |
| 2027 | .NET 10 | `net10.0-windows` | Novi console template | Poznat `WebServiceManager` pad posle .NET 10 migracije |

**Vault Data API (REST):** Autodesk je uveo REST-based Vault Data API 2026-08-26. To je alternativa SOAP `WebServiceManager` putu i potencijalni fallback.

**Strategija za VaultBridge:**
1. Primarno SOAP preko `WebServiceManager`.
2. Ako SOAP padne → REST Data API fallback.
3. **Nikada u kritičnom putu izvoza** — `try/catch` sa timeout-om.

⚠️ Vault detalji su pretežno preneti iz ranijih sesija; tačan SDK TFM i REST endpoint moraju se proveriti pre produkcije.

### §11.4 API kontrole (capability gates)

| Kontrola | Uslov | Šta otključava |
|---|---|---|
| `SupportsTangentArc` | Major ≥ 27 | Tangent Arc Conversion pre spline→polyline |
| `SupportsStepAp242` | Major ≥ 28 | AP242 šema |
| `SupportsMarkLayerAPI` | Major ≥ 29 | `&MarkLayer=` u DXF format string-u |
| `IsModernDotNet` | Major ≥ 29 | ALC, bez `BinaryFormatter` |
| `HasBundledApprentice` | Major ≤ 29 | Headless otvaranje bez zasebnog instalatera |
| `SupportsIFC4x3` | Major ≥ 30 + Revit Core Engine | IFC4x3 izvoz |
| `SupportsAssemblyContext` | Major ≥ 31 | Grupni rad iz assembly konteksta |
| `PrefersNet10` | Runtime ≥ 10 | `net10`-only API-ji |
| `SupportsEntitlementApi` | Major ≥ 31 i `net10` build | `AdWebServicesWrapper` |
| `SupportsVaultModern` | Vault ≥ 2026 | `net8`/`net10` VaultBridge |
| `SupportsVaultRestApi` | Vault ≥ 2027 | REST fallback |
| `IsWindows11Required` | Major ≥ 31 za naše testiranje | Ne testirati 2027 na Windows 10 kao podržanoj platformi |

**`EnvironmentSnapshot`:** singleton kreiran jednom u `Activate()`, nemutabilan i thread-safe, prikupljen pre primene `CurrentUICulture`.

**Redosled:** `WindowsDetector.Detect()` → `InventorDetector.Detect(_app)` → `VaultDetector.Detect()` → verzija dodatka → snapshot → `LocalizationService.ApplyCulture()` → `LicenseManager.Initialize()` → `TelemetryService.Initialize()`.

**Grupe polja:**
- **Inventor:** DisplayVersion, Major, Build, Edition, ServicePack, LanguageCode, LocaleId, Theme/IsDarkTheme, InstallPath, ActiveProject, TranslatorAvailability, Runtime.
- **.NET:** Description, Major, Release, IsOutOfSupport.
- **Windows:** Version, Build, IsWindows11, ProcessorCount, TotalPhysicalMemoryBytes, MachineName, UserName, IsElevated, IsVirtualMachine.
- **Regionalni:** Culture, UICulture, date/time formati, DecimalSeparator, GroupSeparator, CurrencySymbol, TimeZoneId.
- **Prikaz:** screen, DpiScale, HighContrastEnabled, SystemDefaultFont, WindowsIsDarkMode.
- **Disk:** SystemDriveAvailableBytes.
- **Vault:** ServerDetected, Version, SdkAvailable, Edition, LoginStatus — nikad akreditivi.
- **Dodatak:** Version, Edition, LicenseStatus, SeatIdHash, timestamps.

**Pravilo otpornosti:** pokušaj najviši mogući put, pa rezervna opcija — nikada crash, uvek log. `MissingMethodException` → log + „Check for Update“, ne pad.

---

## §12 — OPERATIVNE SKRIPTE (DVA ALATA)

🔬 **Empirijski 2026-12-01:** na disku su DVA aktivna alata, ne jedan. `Backup-Project.ps1` pokriva Backup/List/Restore/Clean; `Iddj27510-DevTool.ps1` pokriva Dump/Build/Deploy/CreatePolicy. `Dump-Codebase.ps1` je legacy skripta bez `-Action` parametra. `params\` i `deploy.config.json` ne postoje i nijedna skripta ih ne čita — šeme u §12.2 i §12.3 su referentni nacrti, ne opis stvarnog stanja. Akcija za grupni deploy svih dodataka ne postoji u kodu; §12.4 je nacrt.

### §12.1 Struktura radnog prostora

```text
D:\Projects\Autodesk\Add-in\
├── scripts\
│   ├── Backup-Project.ps1       <- Backup/List/Restore/Clean
│   ├── Dump-Codebase.ps1        <- legacy, bez -Action
│   └── Iddj27510-DevTool.ps1    <- Dump/Build/Deploy/CreatePolicy
├── backups\
├── Expert Export\               <- svoj Git repo
├── models\
├── Smart Visibility\
├── .gitignore
├── Add-Ins.md
└── Lekcije.md
```

**Napomena (empirijski 2026-12-01):** `params\`, `deploy.config.json`, `AI_SESSION_STATE.md`, `.github\workflows\` i `installer\` NISU u root-u radnog prostora. `installer\` i `.github\workflows\` nalaze se u projektnom folderu (`Expert Export\`). Stanje sesije je u `Expert Export\documents\AI Session State.md`.

### §12.2 Parametri po dodatku — 🔬 NACRT: fajl ne postoji na disku i nijedna skripta ga ne čita

```json
{
  "addInName": "ExpertExport",
  "projectRoot": "Expert Export",
  "guid": "{8F3C1A24-6B7E-4D19-9C0A-2E5F7B1D4A11}",
  "displayName": "Expert Export",
  "description": "PDF, DXF, STEP and STL export with templates, status filters, structural batch, ZIP and email preparation.",
  "assembly": "InventorExport.AddIn.dll",
  "minInventor": "25..",
  "projects": {
    "addIn": "src\\MainAddIn\\InventorExport.AddIn.csproj",
    "ui": "src\\Common\\UI\\InventorExport.UI.csproj"
  },
  "builds": {
    "net48": "2022-2024",
    "net8.0-windows": "2025-2026",
    "net10.0-windows": "2027+"
  },
  "vault": false,
  "postDeploy": ""
}
```

**Promena u 10.1.0:** polje `entryClass` je **uklonjeno** — legacy `.addin` format ne koristi `FullClassName` (§3.1), pa je polje bilo neiskorišćeno i navodilo je skriptu da generiše neispravan manifest.

### §12.3 Centralna konfiguracija — 🔬 NACRT: fajl ne postoji na disku i nijedna skripta ga ne čita

```json
{
  "schema": 1,
  "workspace": "D:\\Projects\\Autodesk\\Add-in",
  "targets": [
    {
      "name": "ExpertExport",
      "root": "Expert Export",
      "project": "src\\MainAddIn\\InventorExport.AddIn.csproj",
      "guid": "8F3C1A24-6B7E-4D19-9C0A-2E5F7B1D4A11",
      "assembly": "InventorExport.AddIn.dll",
      "displayName": "Expert Export",
      "description": "PDF, DXF, STEP and STL export with templates, status filters, structural batch, ZIP and email preparation.",
      "targetFramework": "net10.0-windows",
      "supportedVersions": "25..",
      "deployRoot": "ProgramData",
      "skipRegistry": true,
      "skipCom": true
    },
    {
      "name": "NestingPro",
      "root": "NestingPro",
      "project": "src\\MainAddIn\\NestingPro.AddIn.csproj",
      "guid": "9A4B5C6D-7E8F-9A0B-1C2D-3E4F5A6B7C8D",
      "assembly": "NestingPro.AddIn.dll",
      "displayName": "Nesting Pro",
      "description": "2D/3D nesting inside Inventor.",
      "targetFramework": "net10.0-windows",
      "supportedVersions": "25..",
      "deployRoot": "ProgramData",
      "skipRegistry": true,
      "skipCom": true
    }
  ]
}
```

`skipRegistry` i `skipCom` su `true` jer standardni manifest deployment ne zahteva `RegAsm` (§3.2). Polje `assembly` je **obavezno**. Polje `namespace` je uklonjeno iz istog razloga kao `entryClass`.

### §12.4 Referentna šema univerzalne skripte (NACRT — ne odgovara kodu na disku)

⚠️ `CreatePolicy` je naveden u listi akcija jer postoji u `Iddj27510-DevTool.ps1`, ali njegovo telo NIJE prikazano u ovoj šemi. `Invoke-CreatePolicy` ispod je placeholder sa istorijskim batch-deploy telom — ne koristiti kao implementaciju. Stvarni kod je u `scripts\`.

```powershell
# =============================================================================
# Backup-Project.ps1 - REFERENTNA SEMA - NIJE KOD SA DISKA
# Lokacija : D:\Projects\Autodesk\Add-in\scripts\Backup-Project.ps1
# Pravila: nema exit, nema ReadKey, uvek Test-Path, uvek Clipboard report.
# Encoding: UTF-8 sa BOM
# =============================================================================
[CmdletBinding()]
param(
    [Parameter(Mandatory = $true)]
    [ValidateSet('Backup','Dump','Deploy','CreatePolicy','Build','List','Restore','Clean')]
    [string] $Action,
    [string] $ProjectName = 'ExpertExport',
    [string] $RootPath = '',
    [string] $BackupRoot = 'D:\Projects\Autodesk\Add-in\backups',
    [string] $BackupName = '',
    [int] $KeepDays = 30,
    [string] $Message = 'manual',
    [int] $MaxKb = 3000,
    [switch] $NoClipboard
)

$ErrorActionPreference = 'Continue'
$workspace = 'D:\Projects\Autodesk\Add-in'
$plugins = 'C:\ProgramData\Autodesk\ApplicationPlugins'
$report = New-Object System.Collections.Generic.List[string]

function Log([string]$Message, [string]$Level = 'INFO') {
    $line = '[' + $Level + '] ' + $Message
    $report.Add($line)
    Write-Host $line
}

function Resolve-ProjectRoot {
    if ($RootPath -ne '') { return $RootPath }
    $paramsPath = Join-Path (Join-Path $workspace 'params') ($ProjectName + '.json')
    $folderName = $ProjectName
    if (Test-Path $paramsPath) {
        $p = Get-Content $paramsPath -Raw | ConvertFrom-Json
        if ($p.projectRoot) { $folderName = $p.projectRoot }
    }
    return (Join-Path $workspace $folderName)
}

function Get-ParamObject([string]$Name) {
    $path = Join-Path (Join-Path $workspace 'params') ($Name + '.json')
    if (Test-Path $path) { return (Get-Content $path -Raw | ConvertFrom-Json) }
    Log ('Params file not found: ' + $path) 'ERROR'
    return $null
}

function Get-TargetFramework([int]$Year) {
    if ($Year -ge 2027) { return 'net10.0-windows' }
    if ($Year -ge 2025) { return 'net8.0-windows' }
    return 'net48'
}

function Get-InventorYear {
    $best = 0
    foreach ($ver in 2022..2027) {
        $n = $ver - 1996
        foreach ($hive in 'HKLM','HKCU') {
            $key = $hive + ':\SOFTWARE\Autodesk\Inventor\RegistryVersion' + $n + '.0'
            if (Test-Path $key) { if ($ver -gt $best) { $best = $ver } }
        }
    }
    return $best
}

function Close-Inventor {
    $proc = Get-Process -Name 'Inventor' -ErrorAction SilentlyContinue
    if ($proc) {
        Log 'Inventor is running - stopping process...' 'WARN'
        Stop-Process -Name 'Inventor' -Force
        Start-Sleep -Seconds 3
    } else { Log 'Inventor is not running.' }
}

function New-AddInXml([string]$Guid, [string]$DisplayName, [string]$Description,
                      [string]$Assembly, [string]$MinVersion) {
    $g = $Guid
    if (-not $g.StartsWith('{')) { $g = '{' + $g + '}' }
    $lines = @(
        '<?xml version="1.0" encoding="utf-8"?>',
        '<Addin Type="Standard">',
        ('  <ClassId>' + $g + '</ClassId>'),
        ('  <ClientId>' + $g + '</ClientId>'),
        ('  <DisplayName Language="1033">' + $DisplayName + '</DisplayName>'),
        ('  <Description>' + $Description + '</Description>'),
        ('  <Assembly>' + $Assembly + '</Assembly>'),
        ('  <SupportedSoftwareVersionGreaterThan>' + $MinVersion + '</SupportedSoftwareVersionGreaterThan>'),
        '  <LoadAutomatically>0</LoadAutomatically>',
        '  <LoadOnStartUp>1</LoadOnStartUp>',
        '  <LoadBehavior>0</LoadBehavior>',
        '  <UserUnloadable>1</UserUnloadable>',
        '  <Hidden>0</Hidden>',
        '</Addin>'
    )
    return ($lines -join [Environment]::NewLine)
}

function Invoke-Backup {
    $root = Resolve-ProjectRoot
    $excludePattern = '\\(bin|obj|\.git|\.vs|packages|node_modules|publish|TestResults)\\'
    $timestamp = Get-Date -Format 'yyyy-MM-dd_HH-mm-ss'
    $safeMessage = ($Message -replace '[^\w\-\.]', '-')
    $projectBackupRoot = Join-Path $BackupRoot $ProjectName
    if (-not (Test-Path $root)) { Log ('Source not found: ' + $root) 'ERROR'; return }
    $folder = Join-Path $projectBackupRoot ($timestamp + '_' + $safeMessage)
    New-Item -ItemType Directory -Force -Path $folder | Out-Null
    $copied = 0
    Get-ChildItem $root -Recurse -File -ErrorAction SilentlyContinue |
        Where-Object { $_.FullName -notmatch $excludePattern } |
        ForEach-Object {
            $rel = $_.FullName.Substring($root.Length).TrimStart('\')
            $dest = Join-Path $folder $rel
            $dir = Split-Path $dest -Parent
            if (-not (Test-Path $dir)) { New-Item -ItemType Directory -Force -Path $dir | Out-Null }
            Copy-Item $_.FullName $dest -Force
            $copied++
        }
    $meta = [ordered]@{
        Date = $timestamp; Message = $Message; ProjectName = $ProjectName
        RootPath = $root; FileCount = $copied
    }
    [System.IO.File]::WriteAllText((Join-Path $folder 'backup-metadata.json'),
        ($meta | ConvertTo-Json -Depth 4), (New-Object System.Text.UTF8Encoding($false)))
    Log ('Backup created: ' + $folder + ' (' + $copied + ' files)')
}

function Invoke-List {
    $projectBackupRoot = Join-Path $BackupRoot $ProjectName
    if (-not (Test-Path $projectBackupRoot)) { Log ('No backups for project: ' + $ProjectName) 'WARN'; return }
    $backups = Get-ChildItem $projectBackupRoot -Directory | Sort-Object CreationTime -Descending
    Log ('Backups for ' + $ProjectName + ' (' + @($backups).Count + '):')
    foreach ($b in $backups) {
        $metaPath = Join-Path $b.FullName 'backup-metadata.json'
        $msg = 'n/a'; $count = '?'
        if (Test-Path $metaPath) {
            $m = Get-Content $metaPath -Raw | ConvertFrom-Json
            $msg = $m.Message; $count = $m.FileCount
        }
        Log ('  ' + $b.Name + ' | ' + $msg + ' | files: ' + $count)
    }
}

function Invoke-Restore {
    if ($BackupName -eq '') { Log '-BackupName is required for Restore.' 'ERROR'; return }
    $projectBackupRoot = Join-Path $BackupRoot $ProjectName
    $source = Join-Path $projectBackupRoot $BackupName
    if (-not (Test-Path $source)) { Log ('Backup not found: ' + $source) 'ERROR'; return }
    $root = Resolve-ProjectRoot
    if (-not (Test-Path $root)) { Log ('Target not found: ' + $root) 'ERROR'; return }
    $prevMessage = $Message
    $Message = 'pre-restore-' + $BackupName
    Invoke-Backup
    $Message = $prevMessage
    $excludePattern = '\\(bin|obj|\.git|\.vs|packages|node_modules|publish|TestResults)\\'
    Get-ChildItem $root -Recurse -File -ErrorAction SilentlyContinue |
        Where-Object { $_.FullName -notmatch $excludePattern } |
        Remove-Item -Force
    $restored = 0
    Get-ChildItem $source -Recurse -File | Where-Object { $_.Name -ne 'backup-metadata.json' } |
        ForEach-Object {
            $rel = $_.FullName.Substring($source.Length).TrimStart('\')
            $dest = Join-Path $root $rel
            $dir = Split-Path $dest -Parent
            if (-not (Test-Path $dir)) { New-Item -ItemType Directory -Force -Path $dir | Out-Null }
            Copy-Item $_.FullName $dest -Force
            $restored++
        }
    Log ('Restored from: ' + $BackupName + ' (' + $restored + ' files)')
}

function Invoke-Clean {
    $projectBackupRoot = Join-Path $BackupRoot $ProjectName
    if (-not (Test-Path $projectBackupRoot)) { Log 'No backups to clean.' 'WARN'; return }
    $cutoff = (Get-Date).AddDays(-$KeepDays)
    $old = @(Get-ChildItem $projectBackupRoot -Directory | Where-Object { $_.CreationTime -lt $cutoff })
    foreach ($o in $old) { Remove-Item $o.FullName -Recurse -Force }
    Log ('Removed ' + $old.Count + ' backups older than ' + $KeepDays + ' days.')
}

function Invoke-Dump {
    $root = Resolve-ProjectRoot
    if (-not (Test-Path $root)) {
        $msg = 'Project not found: ' + $root
        if (-not $NoClipboard) { Set-Clipboard -Value $msg }
        Write-Host $msg
        return
    }
    $skipFolders = @('bin','obj','.git','.vs','packages','node_modules','publish','TestResults')
    $exts = @('.cs','.xaml','.csproj','.sln','.addin','.json','.ps1','.md','.iss','.yml')
    $files = Get-ChildItem $root -Recurse -File -ErrorAction SilentlyContinue | Where-Object {
        $parts = $_.FullName.Substring($root.Length).TrimStart('\') -split '\\'
        $inSkipped = $false
        foreach ($part in $parts) { if ($skipFolders -contains $part) { $inSkipped = $true; break } }
        (-not $inSkipped) -and ($exts -contains $_.Extension.ToLower())
    }
    $lines = New-Object System.Collections.Generic.List[string]
    $lines.Add('# DUMP: ' + $ProjectName + ' | Date: ' + (Get-Date -Format 'yyyy-MM-dd HH:mm'))
    $lines.Add('# Root: ' + $root)
    $lines.Add('# Files: ' + @($files).Count)
    foreach ($f in ($files | Sort-Object FullName)) {
        $rel = $f.FullName.Substring($root.Length).TrimStart('\')
        $lines.Add('')
        $lines.Add('=== FILE: ' + $rel + ' ===')
        $lines.Add([System.IO.File]::ReadAllText($f.FullName))
    }
    $body = $lines -join [Environment]::NewLine
    $kb = [int]([System.Text.Encoding]::UTF8.GetByteCount($body) / 1024)
    $dumpDir = Join-Path $workspace 'dumps'
    $outFile = Join-Path $dumpDir ($ProjectName + '_dump_' + (Get-Date -Format 'yyyyMMdd_HHmm') + '.md')
    New-Item -ItemType Directory -Force -Path $dumpDir | Out-Null
    [System.IO.File]::WriteAllText($outFile, $body, (New-Object System.Text.UTF8Encoding($false)))
    $status = 'DUMP: ' + $ProjectName + ' | ' + @($files).Count + ' files | ' + $kb + ' KB | saved: ' + $outFile
    if ($kb -le $MaxKb -and -not $NoClipboard) {
        Set-Clipboard -Value $body
        $status += ' | clipboard: FULL CODE'
    } else {
        if (-not $NoClipboard) { Set-Clipboard -Value $status }
        $status += ' | clipboard: SUMMARY ONLY (limit ' + $MaxKb + ' KB)'
    }
    Log $status
}

function Get-SelectedTargetFramework {
    $year = Get-InventorYear
    if ($year -eq 0) { $year = 2027; Log 'Inventor not detected - assuming 2027.' 'WARN' }
    $tfm = Get-TargetFramework $year
    Log ('Target framework: ' + $tfm + ' for Inventor ' + $year)
    return $tfm
}

function Invoke-PublishAddIn {
    param([string]$Root, [object]$Config, [string]$Tfm)
    $proj = Join-Path $Root $Config.projects.addIn
    if (-not (Test-Path $proj)) { Log ('csproj not found: ' + $proj) 'ERROR'; return $false }
    Log 'Running dotnet publish (AddIn project only)...'
    $buildOutput = dotnet publish $proj --configuration Release --framework $Tfm 2>&1
    $exit = $LASTEXITCODE
    $buildOutput | ForEach-Object { Log $_.ToString() }
    if ($exit -ne 0) { Log ('BUILD FAILED (exit=' + $exit + ')') 'ERROR'; return $false }
    Log 'Build succeeded.'
    return $true
}

function Invoke-Build {
    $root = Resolve-ProjectRoot
    if (-not (Test-Path $root)) { Log ('Project not found: ' + $root) 'ERROR'; return }
    $cfg = Get-ParamObject $ProjectName
    if (-not $cfg) { return }
    $tfm = Get-SelectedTargetFramework
    if (-not (Invoke-PublishAddIn -Root $root -Config $cfg -Tfm $tfm)) { return }
}

function Invoke-Deploy {
    $root = Resolve-ProjectRoot
    if (-not (Test-Path $root)) { Log ('Project not found: ' + $root) 'ERROR'; return }
    $cfg = Get-ParamObject $ProjectName
    if (-not $cfg) { return }
    $tfm = Get-SelectedTargetFramework
    Close-Inventor
    if (-not (Invoke-PublishAddIn -Root $root -Config $cfg -Tfm $tfm)) { return }
    $publishPath = Join-Path $root ('src\MainAddIn\bin\Release\' + $tfm + '\publish')
    if (-not (Test-Path $publishPath)) { Log ('Publish output not found: ' + $publishPath) 'ERROR'; return }
    $deployFolder = Join-Path $plugins $ProjectName
    if (Test-Path $deployFolder) { Remove-Item $deployFolder -Recurse -Force }
    New-Item -ItemType Directory -Path $deployFolder -Force | Out-Null
    Copy-Item -Path (Join-Path $publishPath '*') -Destination $deployFolder -Recurse -Force
    $xml = New-AddInXml $cfg.guid $cfg.displayName $cfg.description $cfg.assembly $cfg.minInventor
    $manifestPath = Join-Path $deployFolder ($ProjectName + '.addin')
    [System.IO.File]::WriteAllText($manifestPath, $xml, (New-Object System.Text.UTF8Encoding($false)))
    Log 'Manifest created (legacy format, no FullClassName, UTF-8 no BOM).'
    foreach ($f in @($cfg.assembly, ($ProjectName + '.addin'))) {
        $full = Join-Path $deployFolder $f
        if (Test-Path $full) {
            $hash = (Get-FileHash $full -Algorithm SHA256).Hash.Substring(0, 16)
            Log ('OK: ' + $f + ' (SHA256: ' + $hash + ')')
        } else { Log ('FAIL: ' + $f) 'ERROR' }
    }
}

function Invoke-CreatePolicy {
    # NACRT: istorijski batch-deploy dizajn, NE stvarna CreatePolicy logika
    $configPath = Join-Path $workspace 'deploy.config.json'
    if (-not (Test-Path $configPath)) { Log ('Config not found: ' + $configPath) 'ERROR'; return }
    $config = Get-Content $configPath -Raw | ConvertFrom-Json
    $targets = @($config.targets)
    Close-Inventor
    foreach ($target in $targets) {
        Log ('================ ' + $target.name + ' ================')
        $projectDir = Join-Path $workspace $target.root
        if (-not (Test-Path $projectDir)) { Log ('Project not found: ' + $projectDir) 'ERROR'; continue }
        $tfm = $target.targetFramework
        $proj = Join-Path $projectDir $target.project
        if (-not (Test-Path $proj)) { Log ('csproj not found: ' + $proj) 'ERROR'; continue }
        $buildOutput = dotnet publish $proj --configuration Release --framework $tfm 2>&1
        $exit = $LASTEXITCODE
        $buildOutput | ForEach-Object { Log $_.ToString() }
        if ($exit -ne 0) { Log ('BUILD FAILED (exit=' + $exit + ') - skipping.') 'ERROR'; continue }
        $publishPath = Join-Path $projectDir ('src\MainAddIn\bin\Release\' + $tfm + '\publish')
        if (-not (Test-Path $publishPath)) { Log ('Publish output not found: ' + $publishPath) 'ERROR'; continue }
        $deployFolder = Join-Path $plugins $target.name
        if (Test-Path $deployFolder) { Remove-Item $deployFolder -Recurse -Force }
        New-Item -ItemType Directory -Path $deployFolder -Force | Out-Null
        Copy-Item -Path (Join-Path $publishPath '*') -Destination $deployFolder -Recurse -Force
        $xml = New-AddInXml $target.guid $target.displayName $target.description $target.assembly $target.supportedVersions
        [System.IO.File]::WriteAllText((Join-Path $deployFolder ($target.name + '.addin')), $xml,
            (New-Object System.Text.UTF8Encoding($false)))
    }
}

switch ($Action) {
    'Backup' { Invoke-Backup }
    'List' { Invoke-List }
    'Restore' { Invoke-Restore }
    'Clean' { Invoke-Clean }
    'Dump' { Invoke-Dump }
    'Build' { Invoke-Build }
    'Deploy' { Invoke-Deploy }
    'CreatePolicy' { Invoke-CreatePolicy }
}

$errorCount = @($report | Where-Object { $_.StartsWith('[ERROR]') }).Count
$summary = 'ACTION REPORT - ' + $Action + ' | ' + (Get-Date -Format 'yyyy-MM-dd HH:mm') +
           [Environment]::NewLine + ('Project: ' + $ProjectName) +
           [Environment]::NewLine + ('Errors: ' + $errorCount) +
           [Environment]::NewLine + [Environment]::NewLine + ($report -join [Environment]::NewLine)
Write-Host ''
Write-Host $summary
if (-not $NoClipboard) { Set-Clipboard -Value $summary }
```

### §12.5 Napomene o izvršavanju

| Napomena | Detalj |
|---|---|
| Verzija PowerShell-a | Rade na 5.1+; preporuka je **pwsh 7** |
| Execution Policy | `Set-ExecutionPolicy -Scope CurrentUser -ExecutionPolicy RemoteSigned -Force` — jednom, ako zatreba |
| Admin prava | Deploy u `C:\ProgramData\` traži PowerShell kao Administrator |
| Encoding skripti | `.ps1` → UTF-8 sa BOM; izlazni `.addin`, `.json`, `.md` → UTF-8 bez BOM |
| Inventor pre deploy-a | Uvek ugasiti — inače je DLL zaključan |
| Clipboard limit | Praktično ~2–3 MB; za veće projekte koristiti `-MaxKb` |
| Nikada `Out-Null` nad build-om | Gubi se tačna greška |
| PowerShell here-stringovi | Za C# kod sa `$` ili `{}` koristiti `@'...'@` |
| UTF8 bez BOM za C# source | `[System.Text.UTF8Encoding]::new($false)` |
| Fenced code blokovi | NE koristiti unutar here-stringova |
| YAML indentacija | Uvek 2 razmaka, nikada tabovi |
| Multiline here-string u terminalu | Interaktivni terminal ne podržava lepljenje multiline here-stringova; skripta iz §12.4 ih ne koristi za XML |
| Brojanje grešaka | `-like '\[ERROR\]*'` ne radi; koristiti `$_.StartsWith('[ERROR]')` |

### §12.6 Dijagnostika pre deploy-a

Kanonska lista provera pre nego što se tvrdi „deploy je uspešan“. Sve provere su **read-only**.

| # | Provera | Kako | Šta znači rezultat |
|---|---|---|---|
| 1 | Instalirane verzije Inventora | `HKLM:` i `HKCU:\SOFTWARE\Autodesk\Inventor\RegistryVersion{N}.0` za N=26…31 | Koje godine postoje; mapa u §3.2 |
| 2 | Interop DLL — tačna putanja | `Test-Path` na `...\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll` i `...\Bin\Autodesk.Inventor.Interop.dll` | Empirijski 2026-12-01: obe putanje postoje za Inventor 2027; `Private=False` bi slomio učitavanje |
| 3 | Apprentice Server | `Test-Path ...\Bin\Apprentice` + zaseban installer za 2026+ | Od 2026 je zaseban; 2027 može biti neregistrovan |
| 4 | .NET SDK i runtime | `dotnet --list-sdks`, `dotnet --list-runtimes` | Da li postoji net10 SDK za ciljnu izgradnju |
| 5 | Deployed manifest | Pročitati `.addin`; tražiti `<AddIn`, `<Name>`, `FullClassName`, `<LoadOnStartup>`, `./`, `<CodeBase>`, nedostatak `UserUnloadable` | Svaki pogodak = kršenje §3.1 |
| 6 | Manifest u Git-u | `git ls-files '*.addin'` | Prazno = kritičan propust |
| 7 | Build output u Git-u | `git ls-files 'installer/output/*'` | Neprazno = kršenje zabrane #36 |
| 8 | Inno Setup | Naći `ISCC.exe`; proveriti `ArchitecturesInstallIn64BitMode` | Potvrda pravog imena direktive |
| 9 | NuGet keš | `$env:USERPROFILE\.nuget\packages\{pdfsharp,netdxf,clipper2,geometry3sharp}` | Stvarno instalirane verzije, licence i TFM asset-i |
| 10 | Release action verzija | `Select-String` na `action-gh-release@` | `@v1`/`@v2` = kršenje zabrane #39 |
| 11 | Inventor 2027 na Windows 10 | Ne smatrati validnim testom dok se ne reši konflikt izvora | Windows 11 je potvrđena platforma; Windows 10 status je ⚠️ |
| 12 | Batch dokument matching | Dokument se traži po `FullName`, ne po `Name` | Sprečava export pogrešnog dokumenta |
| 13 | ZIP/email obim | Pakuje se samo `_exportedFiles` iz tekuće sesije | Sprečava pakovanje starih fajlova |
| 14 | Settings atomic save | Temp + `File.Replace`/`File.Move` i corrupt backup | Sprečava polovičan settings fajl |
| 15 | Build warning-i | `dotnet build --no-incremental` i pregled svih warning-a | Novi warning nije prihvatljiv bez obrazloženja |

**Pravilo:** rezultati ove dijagnostike idu u Clipboard i nazad u chat pre nego što AI napiše sledeći korak.

### §12.7 Zamke pri generisanju dokumenata i skripti

Ova sekcija dokumentuje **stvarne defekte pronađene u ovom dokumentu** tokom revizije 10.1.0.

| Defekt | Kako je nastao | Posledica | Pravilo |
|---|---|---|---|
| `\n` u Windows putanji postao newline | Pipeline interpretirao escape sekvence | Pokvaren `.iss` primer | Single-quote here-string; proveriti `\n`, `\r`, `\t` |
| `\r\n` u C# log primeru postao prelom | Isto | Sintaksno nevalidan primer | `Environment.NewLine` |
| `-like '\[ERROR\]*'` | Pogrešno pretpostavljen regex escape | `$errorCount` uvek 0 | `.StartsWith('[ERROR]')` |
| Nepostojeće ime Inno direktive | Izobličenje pri prepisivanju | Inno prijavljuje nepoznatu direktivu | Proveriti zvaničnu dokumentaciju |
| `softprops@v1` „stabilniji od v2“ | Anegdota pretvorena u pravilo | Štetno danas | Proveriti verzije online |
| Mrtva `Contains("_MISSING_")` grana | Promenjen fallback bez ažuriranja potrošača | UI feedback nikad | Pretražiti sve potrošače |
| Numeracijski gap §12.6/§12.7 | Dodato §12.8 bez popunjavanja | Neuredna numeracija | Popuniti gap ili renumerisati sve reference |
| Globalni `-replace` nad prozom | Zamena i u koloni „Pogrešno“ | Samoprotivrečna zabrana | Kontekstualna zamena |
| Lažno negativan brojač | Provera osetljiva na razmake | „0 preostalih“ iako defekt postoji | Tolerantan regex ili cela linija |

**Kontrolna lista posle generisanja dokumenta:**
1. `Select-String` na `et8.0-windows`.
2. `Select-String` na `+ "\r` na kraju reda.
3. `Select-String` na `FullClassName` u deploy skripti.
4. `Select-String` na `action-gh-release@v1` i `@v2`.
5. `Select-String` na `ArchitecturesInstallModeIn64Mode`.
6. `Select-String` na `_MISSING_` i `Doživotno`.
7. Provera da numeracija sekcija nema gap.
8. Provera da naslov „N tačaka“ odgovara broju stavki.
9. Provera da zabrane nisu samoprotivrečne.

### §12.8 — GitHub Actions CI/CD (REFERENCA)

Detaljni CI/CD primeri i lekcije nalaze se u **`Lekcije.md`**, **DEO 6–21**. Ovaj dokument ne duplicira lekcije.

**Obavezne tačke za svaki workflow:**
- `permissions: contents: write`
- `uses: softprops/action-gh-release@v3`
- `workflow_dispatch` kao sigurnosna mreža
- Dinamičko pronalaženje alata preko `$env:GITHUB_OUTPUT`
- Artifact (privremen, 30 dana) ≠ Release asset (trajan)
- Annotated tag-ovi, nikad recikliranje imena

---

## §13 — PAMETNA STRATEGIJA REZERVNIH KOPIJA

### §13.1 Principi

Samo izvorni kod (nikada `bin/`, `obj/`, `.vs/`, `.git/`, `packages/`, `node_modules/`, `publish/`) · svaka kopija nosi `backup-metadata.json` (datum, poruka, projekat, broj fajlova) · poruka je **de fakto obavezna** · pre `Restore` se uvek pravi kopija trenutnog stanja · automatsko čišćenje starije od 30 dana (konfigurabilno) · Git je primarna istorija, backup je zaštita od nepoznatog stanja i od AI prepisivanja celih fajlova.

| Kada koristiti ✅ | Kada NE ❌ |
|---|---|
| Pre nove funkcionalnosti (`pre-dxf-engine`) | Posle svake male promene |
| Pre velikog refaktoringa (`pre-architecture-change`) | Posle build-a koji radi |
| Pre izdanja (`pre-release-v0.5.0`) | Automatski na svaki git commit |
| Kada nešto radi (`working-pdf-export`) | — |
| Pre izmene skripti i dokumentacije (`pre-spec-10.2.0`) | — |
| **Uvek pre nego što AI dobije zadatak da prepiše ceo fajl** | — |

```powershell
.\Backup-Project.ps1 -Action Backup -ProjectName ExpertExport -Message "pre-dxf-engine"
.\Backup-Project.ps1 -Action List -ProjectName ExpertExport
.\Backup-Project.ps1 -Action Restore -ProjectName ExpertExport -BackupName "2026-11-28_09-40-28_pre-dxf-engine"
.\Backup-Project.ps1 -Action Clean -ProjectName ExpertExport -KeepDays 30
```

---

## §14 — POLITIKA SARADNIKA

**Pravilo: sve nagrade su vremenski ograničene i obnovljive. Nema doživotnih nagrada — ni za Founder.**

| Nivo | Uslov | Nagrada | Trajanje |
|---|---|---|---|
| L1 — Prihvaćena ideja / bug sa reprodukcijom | Stavka ušla u backlog i implementirana | Pro licenca (1 dodatak) | 3 meseca |
| L1.5 — Tester / prevodilac / dokumentarista | Prihvaćen bug, prevod ili dokumentacija | Pro licenca | 12 meseci |
| L2 — Prihvaćen PR | PR spojen u `main`, prošao pregled | Poslovna licenca (do 5 korisnika) | 12 meseci; 24 za veći doprinos |
| L3 — Značajan doprinos | Dogovor unapred + pregled + 3+ PR-a ili održavanje modula | Poslovna licenca (do 5 korisnika) | 12 meseci + obnova |
| **OSNIVAČ (Founder)** | L3 koji je suštinski promenio portfelj; maksimalno 3 osobe | Poslovna licenca + partnerska provizija dok je aktivan | 36 meseci + obnova po dogovoru |

**Promena u 10.1.0:** Founder nagrada više nije „Poslovna doživotna licenca“. Sada je **36 meseci sa obnovom** — najduži nivo, ali i dalje vremenski ograničen.

**Pravila:** jedna nagrada po osobi, po najvišem dosegnutom nivou — nivoi se **ne sabiraju** · neprenosivo, vezano za nalog + machine binding; deljenje poništava nagradu · istek = besplatni mod, nikada blokada ni brisanje izveštaja · nagrada ne kupuje uticaj na roadmap · ne važi za kupovinu, partnerske besplatne licence ni otkup korisnika.

**Zašto ne doživotno:** trajan gubitak prihoda bez gornje granice · `FeatureGate` bi morao da zna za „∞“ · jednom dato „zauvek“ ne može se povući · obnovljivo = živa zajednica.

**Partnerska provizija:** **20% na svaku preporuku, dok je partner aktivan.** Provizija je isplata, ne obaveza održavanja softvera — prekida se ako partner prestane da preporučuje.

**Pravna zaštita:** saradnik zadržava autorska prava i daje trajnu, besplatnu, neisključivu licencu za korišćenje, modifikaciju i distribuciju · NDA za L3 · javno priznanje u `CONTRIBUTORS.md` i About dijalogu · sve javno u `CONTRIBUTING.md`.

---

## §15 — PROCENA RIZIKA: AI, ASISTENT I BUDUĆE VERZIJE

### §15.1 Matrica po kategoriji dodataka

| Kategorija | Rizik od Autodesk AI Asistenta | Rizik od budućih verzija Inventora | Strategija ublažavanja |
|---|---|---|---|
| Izvoz i međusobna delotvornost | Nizak | Nizak | Fokus na post-izvoz verifikaciju i automatsku popravku |
| Proizvodnja i CNC | Nizak | Srednji | Lokalna obrada, dublja integracija sa mašinama |
| Dokumentacija i crtež | Srednji | Srednji | Nametanje strogih standarda (ISO/ANSI) i grupna obrada |
| Automatizacija dizajna | **Visok** | **Visok** | `dynamic` most i izolovani motori |
| BIM i arhitektura | Nizak | Nizak | Specijalizovani mostovi |
| Renderovanje i vizuelizacija | Srednji | Nizak | „Dovoljno dobro“ za tehničku dokumentaciju |
| Podaci i analitika | Nizak | Nizak | Local-first, GDPR, bez slanja u oblak |
| Uslužni programi | Nizak | Nizak | Dosadni, specifični zadaci |
| Specijalizovana industrija | Nizak | Nizak | Partnerstvo/integracija (§6.10) |
| Budućnost-otporni alati | Nizak | Nizak | Tvrdi inženjerski problemi |
| **Infrastruktura (CI/CD, TFM, OS)** | — | **Visok** | Online provera spoljnih zavisnosti pre svake izgradnje |

### §15.2 Ključni zaključci i mandati

- **Najveći neposredni rizik nije da Asistent zameni naše dodatke**, nego da postane ulazni sloj kroz koji korisnik očekuje da sve radi iz razgovora.
- **Naša odbrana:** stručnost po formatu + verifikacija + automatska popravka + transparentnost + lokalna rezervna opcija + revizijski trag.
- **Mandat „Bez tihe automatske popravke“:** AI i naš algoritam nikada ne smeju tiho promeniti proizvodnu geometriju, A-stranu ni izvorni dokument. Status je `user_confirmed`, nikada `auto_applied`.
- **Local-first:** jezgro radi potpuno van mreže. Oblak/AI su opcioni slojevi (BYOK). Nikada geometrija, putanje, imena fajlova ni svojstva dokumenta bez eksplicitne dozvole.
- **AI u razvoju je poluga, ne izvor istine:** dokument, build i testovi ostaju proverljivi i deterministički.
- **Svakoj AI funkciji treba provera mogućnosti u izvršnom okruženju** i jasan status: Available / Preview / Not in this build.
- **Ne vezujemo ključne funkcije za Autodesk cenovnik AI radnji.**
- **Mandat (10.1.0): infrastruktura zastareva brže nego naš kod.** Node runtime, .NET EOL, OS zahtevi i licence biblioteka moraju se proveravati online.
- **Mandat (10.1.0): dokument je ulaz za drugog AI-a.** Greška u dokumentu postaje greška u kodu. Samoprotivrečna zabrana je gora od nepoznate.

---

## §16 — VERZIONISANJE I SINHRONIZACIJA DOKUMENATA

### §16.1 Pravila verzionisanja

| Pravilo | Primer |
|---|---|
| Proizvod: SemVer | v0.12.0 |
| Dokument proizvoda: svoja linija | 4.5.0 |
| Master: svoja verzija/revizija | 10.3.0 / rev 85 |
| `Lekcije.md`: broj lekcija | 198 |
| Patch: gramatika, ispravka tvrdnje, nova referenca | ispravka licence |
| Minor: nova/izmenjena klauzula, tabela, lekcije | online audit |
| Major: prelomna izmena | cena, arhitektura |
| Svaka izmena ide u istoriju sa datumom i razlogom | 2026-12-06 |
| Pre svake izmene dokumenta → backup | §13 |
| Stara verzija se nikada ne briše iz istorije | §0.2 |
| Spoljna tvrdnja bez datuma provere je hipoteza | §0.4 |
| SemVer `0.x.x` odnosi se na proizvod, ne na specifikaciju | v0.12.0; spec 4.5.0 |

### §16.2 Trenutni SSOT

| Dokument / stanje | Vrednost |
|---|---|
| Add-Ins.md | 10.3.0 / rev 85 |
| Expert Export.md | 4.5.0 |
| Proizvod | v0.12.0 |
| Lekcije.md | 198 |
| Testovi | 158/158 po TFM; 472 ukupno |
| Post-audit | 41 fixed / 12 remaining |
| PR | #2 draft |
| HEAD | `6e8379f` |
| Release tag | `v0.12.0` @ `bb4d516` |
| Deployment | known-good build; nije HEAD |

### §16.3 Šta je revizijom 10.2.0 resolve-ovano (ISTORIJSKI ZAPIS)

| Sukob / defekt | Stara vrednost | Kanonska vrednost |
|---|---|---|
| Release action verzija | `softprops@v1` „stabilniji od v2“ | **`@v3`** |
| Inno direktiva | `ArchitecturesInstallModeIn64Mode` | **`ArchitecturesInstallIn64BitMode`** |
| Inno install path | `{autopf}\Autodesk\ApplicationPlugins` | **`{commonappdata}\Autodesk\ApplicationPlugins`** |
| Test matrica 2027 | Windows 10/11 | Windows 11 potvrđena; Windows 10 ⚠️ konflikt izvora |
| .NET 9 EOL | 2026-05-12 | **2026-11-10** |
| Clipper2 verzija | 2.0.1 | **2.0.0** |
| netDxf asset-i | „net45 i netstandard2.1“ | **`netDxf`: net48/net6.0; `netDxf.netstandard`: net471/net48/net6.0/net8.0/netstandard2.0** |
| MGFX timski popust | „mi smo jedini“ | MGFX ima količinski popust |
| Deploy skripta vs §3.1 | Emitovala `<FullClassName>` | Uklonjeno |
| `$errorCount` | `-like '\[ERROR\]*'` | `.StartsWith('[ERROR]')` |
| `\n` u Inno putanji | Prelomljen red | Reparirano |
| Doživotne licence | Founder „Doživotno“ | Uklonjene; 36 meseci + obnova |
| Mrtav `_MISSING_` kod | `Contains("_MISSING_")` | `UnresolvedTokenCount` |
| Numeracijski gap | §12.5 → §12.8 | Popunjen §12.6 i §12.7 |
| §0.3 stale reference | „protokol (§0.4), zabrane (§0.5)“ | §0.5 i §0.6 |
| §0.6 #18 referenca | „garancije (§5.4)“ | **§5.3** |
| §17 naslov | „Dvanaest tačaka“ sa 13 stavki | **„Trinaest tačaka“** |
| `entryClass` / `namespace` u JSON | Neiskorišćena polja | Uklonjena |
| Cena Expert Export | 79 USD / 99 USD/god | **59 USD · 49 USD/lic za 4+ · 99 USD/god sponzor** |
| Engines TFM | „netstandard2.1 kompatibilan sa net48“ | **`net48; netstandard2.1`** |
| Registry verzija 2027 | 30.0 | **31.0** |
| Obim portfelja | 75 vs 78 redova | **78 redova** |
| Dve skale ocena | mešanje 0–10 i /100 | 0–10 = cilj; /100 = trenutno stanje |
| Licenciranje v1.0 | Keygen CE | lokalna Ed25519; Keygen opciono |
| Fallback missing properties | `_MISSING_` | prazan string + sanitizacija |
| Interop putanja | dve različite | obe navedene + empirijska provera |
| `28..` i net48/2024 | nije problematizovano | strogo veće → 2024 ne prolazi; `25..` za 2022+ |
| Lekcije u masteru | §4 i §12.8 | izdvojene u `Lekcije.md` |
| Samoprotivrečne zabrane | globalni replace | #27 i #39 vraćaju pogrešno ime u „Zabrana“ |
| Expert Export verzija | v0.6.1 / spec 3.7.0 | **v0.12.0 / spec 4.5.0** |
| Expert Export kvalitet | 32/100 | **158/158 testova po TFM; 472 ukupno** |
| Status filteri | planirani | **implementirani** |
| Structural batch | planiran | **implementiran** |
| ZIP/email opseg | mogao skenirati output | **samo tekuća sesija** |
| Settings save | direktan upis | **atomski save + corrupt backup** |
| Batch matching | po imenu | **po punoj putanji** |

### §16.4 Deltas primenjene u `Expert Export.md` (ISTORIJSKI ZAPIS)

**Status: ✅ SVE PRIMENJENO.** Brojevi verzija u stavkama su istorijski; trenutno stanje je spec 4.5.0 / proizvod v0.12.0. Ne primenjivati ponovo.

1. **§0.1:** razdvojiti verziju dokumenta od verzije proizvoda.
2. **§0.2:** dodati red za novu verziju spec dokumenta.
3. **§1.5, §3.2:** ukloniti neodbranjivu ciljnu ocenu; zameniti verzionisanim ciljevima.
4. **§2.4, §4.1, §4.2, §4.4, §31.2:** Engines TFM → `net48; netstandard2.1`.
5. **§2.4:** Clipper2 → 2.0.0; netDxf asset-i → stvarni TFM set; ManifoldSharp 0.6.0 Apache-2.0.
6. **§4.11, §33:** lekcije → referenca na `Lekcije.md`.
7. **§7.1, §7.3B:** fallback → prazan string + `UnresolvedTokenCount`.
8. **§9.8B:** narandžasti feedback po broju nerazrešenih tokena.
9. **§9.9, §34:** reference na skripte → `Add-Ins.md` §12 i §12.8.
10. **§35:** reference na saradnike i verzionisanje → §14 i §16.
11. **§25.6:** Apprentice 2027, Vault 2027, release action v3, Inno, Windows 11, `ScreenUpdating`.
12. **§28.7, §27:** test matrica i instalacija → ProgramData.
13. **§32.4:** `Producer` metapodatak dinamički iz sklopa.
14. **§10.2:** realan status GUID-ova po formatu.
15. **Namespace i putanje:** zadržati `InventorExport.*`; kanonski GUID; folder `Expert Export`; assembly `InventorExport.AddIn.dll`; deploy `ApplicationPlugins\ExpertExport\`.
16. **Ukloniti sve reference na Suite** i doživotne licence.

### §16.5 Mapa sekcija: stara → nova

| Staro (10.0.5 i ranije) | Novo (10.1.0) |
|---|---|
| §0.3 .NET matrica | §11.1 |
| §3.0 zabrane | §0.6 |
| §4 + §18.1 lekcije | **`Lekcije.md`** |
| §18.2 finalna formula | §4 (referenca) |
| §5 cenovna politika | §5 |
| §6.1 + §11.2 konkurenti | §6.2 |
| §11.3 matrica | §6.8 |
| §11 Suite | **UKLONJENO** |
| §12 .NET/Vault | §11 |
| §13 skripte (4 skripte) | §12 (dva alata) |
| §14 backup | §13 |
| §15 saradnici | §14 |
| §16 AI rizik | §15 |
| §17 verzionisanje | §16 |
| §18 konačna rečenica | §17 |
| §12.8 CI/CD lekcije | **`Lekcije.md` DEO 6–21** |
| — | **§12.6** dijagnostika |
| — | **§12.7** zamke pri generisanju |
| — | **§6.10** strategija specijalizovanih alata |

### §16.6 Redosled sinhronizacije

1. `Lekcije.md`
2. `Expert Export.md`
3. `Add-Ins.md`

Razlog: master citira druga dva dokumenta. Istorijske verzije ostaju u tabeli istorije; trenutni status mora da sadrži samo trenutne vrednosti. Runtime i CI status se vode odvojeno.

---

## §17 — KONAČNA REČENICA

Ovaj dokument je živ i ažurira se sa svakom novom empirijskim dokazom. Verziju proizvoda određuje AI automatski: pre prvog izdanja `0.*.*`, prvo izdanje `1.0.0`, nakon toga SemVer 2.0.0; vlasnik može eksplicitnom komandom da nadjača.

**Trinaest tačaka koje odlučuju uspeh:**

1. Format manifesta je tačan (`<Addin>`, `Language="1033"`, GUID sa zagradama, `<Assembly>` samo ime fajla, `NN..`) — case-sensitive XML, bez `FullClassName`.
2. Manifest i svi DLL-ovi u istom folderu u `ApplicationPlugins`; `.addin` fajl u Git-u.
3. Registry-based add-in model je ukinut od Inventor 2022; standardni manifest deployment ne zahteva `RegAsm`.
4. Nema `using System.IO;` uz `using Inventor;`.
5. WPF UI je biblioteka, bez `App.xaml`.
6. Nikada `Marshal.ReleaseComObject` na Inventor COM objektima — samo `doc.Close(true)`. Outlook COM cleanup je odvojen i mora biti dokumentovan.
7. Trostruka izgradnja `net48` + `net8.0-windows` + `net10.0-windows`; `net10` primarni za 2027.
8. Engines je izolovan i multi-targetovan (`net48; netstandard2.1`) — testabilan bez Inventora.
9. Svaki dodatak ima svoju analizu konkurencije pre prve linije koda i svoj dokument koji ne duplira master.
10. Dva alata za sve operacije — `Backup-Project.ps1` i `Iddj27510-DevTool.ps1`, oba sa `-Action` i obaveznim Clipboard izveštajem.
11. **CI/CD:** GitHub Actions sa `permissions: contents: write`, `softprops/action-gh-release@v3`, immutable annotated tagovi, dinamičko pronalaženje alata, artifact ≠ release asset.
12. **SemVer i Git:** `0.x.x` u razvoju, annotated tagovi, Conventional Commits, obavezan changelog; `1.0.0` tek za prve korisnike.
13. **Spoljne tvrdnje se proveravaju, ne pamte.** Cena konkurenta, verzija akcije, ime direktive, OS zahtev i datum EOL-a moraju imati izvor i datum u §0.4.

**Naša filozofija:** kada korisnik vidi da Expert Export — koji radi PDF, DXF, STEP i STL, ima status filtere, structural batch, ZIP/email pripremu i jedinstvena imena fajlova — košta **59 USD jednokratno**, dok MGFX DXF košta **98 USD** bez tih funkcija, odluka je olakšana. Verifikacija je implementirana; automatska popravka je i dalje planirana i ne oglašava se kao gotova. Besplatan Drawing Porter ostaje jači po ceni — zato besplatni nivo mora biti dovoljno dobar da njegovi korisnici uopšte razmišljaju o Profesionalnom.

Mi ne prodajemo softver. Mi prodajemo poštenje, brzinu i miran san.

**KRAJ DOKUMENTA** · `Add-Ins.md` · 10.3.0 / rev 85 · 2026-12-06 · iddj27510 (Jugoslav Ilić) · iddj27510@gmail.com

# Phase 15 — Inventor Ribbon audit — 2026-12-18

Osnovni commit: `c651e01d0928c90960bdb46e00d3e00b7c8ab181`
Verzija: `0.8.6`
Status: implementirano; Windows install/deploy/runtime gateovi još čekaju izvršenje na Inventor mašini.

## Opseg

Pregledani su `RibbonBuilder.cs`, `StandardAddInServer.cs`, `AddInRuntime.cs`, `AddInDefinition.cs`, `InventorExport.MainAddIn.csproj`, `ExpertExport.Inventor.addin`, ribbon resursi i postojeći verification skriptovi.

Phase 14 nije ponavljan. Njegov theme dokaz ostaje referenca za WPF prozore; Phase 15 ne menja boje WPF kontrola.

## Nalazi pre izmene

| Oblast | Nalaz | Rizik |
|---|---|---|
| Struktura | Svih pet komandi je završavalo u istom `ExpertExportPanel` | Nema jasnog razvajanja Export / Help / Feedback |
| Kontekst | Isti panel i isti opis za ZeroDoc, Part, Assembly, Drawing i Presentation | Quick Export se nudiao i bez podržanog dokumenta |
| Ikonice | `StandardIcon` i `LargeIcon` nisu dodeljivani | Ribbon nije imao vizuelni identitet |
| Tooltip | Samo kratki opis, bez shortcut informacije | Slabija otkrivost i pristupačnost |
| Shortcut | `DefaultShortcut` nije korišćen | Nema brzih komandi |
| KeyTip | Nema tab, panel ili button KeyTip vrednosti | Slaba navigacija tastaturom |
| API pozivi | Reflection je pogađao argumente po poziciji | Lomljivo kod Inventor verzija |
| ClientId | `Guid.NewGuid()` pri svom kreiranju taba/panela | Nestabilan identitet |
| Izvršenje | Moderni i legacy event putovi mogu su da pozovu istu akciju | Moguće duplo otvaranje/export |
| Cleanup | Ribbon kontrolи nisu uklanjani pri deaktivaciji | Ostaće definicije i kontrole |
| Testovi | Nema testova kataloga ribbon komandi | Regresije ne bi bile pokrivene |
| Tema | Ribbon boje su bile u Inventor hostu | Nema direktnog hardkodovanja boja u ribbon kodu |

## Implementirano

- Jedan standardni `Expert Export` tab u ZeroDoc, Part, Assembly, Drawing i Presentation ribbonima.
- Tri panela sa stabilnim, kontekstualnim internim nazivima:
  - `ExpertExport_ExportPanel_<Context>`
  - `ExpertExport_HelpPanel_<Context>`
  - `ExpertExport_FeedbackPanel_<Context>`
- Quick Export je vidljiv samo u Part, Assembly i Drawing kontekstima.
- Settings, Help, Support i Feedback su dostupni u svim standardnim ribbonima.
- Pet embedded PNG ikonica, bez eksternih fajlova u runtimeu.
- Tooltip sadrži default shortcut.
- Tab, panel i button KeyTip vrednosti.
- Default shortcut-i:
  - Quick Export: `Ctrl+Alt+Shift+E`
  - Expert Export: `Ctrl+Alt+Shift+O`
  - Help: `Ctrl+Alt+Shift+H`
  - Support: `Ctrl+Alt+Shift+S`
  - Feedback: `Ctrl+Alt+Shift+F`
- Inventor 2027 koristi `ApplicationAddInSite.CreateCommand`; 2022–2026 koriste legacy `OnExecute`.
- Duplo izvršenje moderne i legacy putanje je potisnuto kratkim execution guardom.
- Stari `ExpertExportPanel` se uklanja samo ako sadrži isključivo Expert Export kontrole.
- Svi ribbon API pozivi koriste imena parametara i najdužu dostupnu signaturu, uz fallback na starije rasporede argumenata.
- Ribbon properties se postavljaju direktno preko typed Inventor interop objekata; nema `GetType()` reflectiona nad COM RCW objektima.
- `BitmapPictureDisp` daje lokalni `stdole.IPictureDisp` adapter bez spoljašnje zavisnosti.
- Runtime beleži aktivni Part/Assembly/Drawing/Presentation kontekst.

## Matrica kompatibilnosti

| Inventor | Target | Putanja komande | Ribbon API |
|---|---|---|---|
| 2022–2024 | `net48` | legacy `ButtonDefinition.OnExecute` | reflection po imenu parametara |
| 2025–2026 | `net8.0-windows` | legacy `ButtonDefinition.OnExecute` | reflection po imenu parametara |
| 2027 | `net10.0-windows` | `CreateCommand` + `ExecuteCommand` | najnovija dostupna signatura |

## Window i tema pravila

- Nisu dodate hardkodovane UI boje.
- Ribbon koristi Inventor host raspored i theme rendering.
- Embedded ikonice su brand resursi, ne WPF/Windows brush vrednosti.
- Postojeći WPF CENTER-point + size i Phase 14 theme ponašanje nisu menjani.

## Lokalni gate rezultati

| Gate | Rezultat | Napomena |
|---|---|---|
| Backup | PASS | ZIP + SHA-256 manifest pre izmena |
| Source audit | PASS | XML, resource i color-static provere |
| Build `net48` | PASS | 0 warnings / 0 errors |
| Build `net8.0-windows` | PASS | 0 warnings / 0 errors |
| Build `net10.0-windows` | PASS | 0 warnings / 0 errors |
| Novi ribbon testovi | PASS | 17/17 |
| Kompletan Engines test set na Linuxu | 455 PASS / 9 FAIL | Devet postojećih testova pretpostavljaju Windows path semantiku |
| Publish `net48` | PASS | Obavezni fajlovi provereni |
| Publish `net8.0-windows` | PASS | Obavezni fajlovi provereni |
| Publish `net10.0-windows` | PASS | Obavezni fajlovi provereni |
| Publish Automation CLI | PASS | `net8.0` |
| Install MSI | BLOCKED | Nije dostupan Windows/Inventor runtime u ovom okruženju |
| Deploy | BLOCKED | Nije dostupan Windows/Inventor runtime u ovom okruženju |
| Inventor runtime | BLOCKED | Zahtevano pokretanje `phase15_apply_and_gate.ps1` na Windows mašini |
| Commit/push | NOT RUN | Nije dozvoljen pre svih Windows gateova |
| Tag/release | NOT CREATED | Po uputstvu |

## Sledeći korak

Pokrenuti timestamp `phase15_apply_and_gate.ps1` na Windows mašini. Skripta pravi backup, primenjuje paket, pokreća source/build/test/package/install/deploy/runtime gateove i kopira izveštaj u clipboard. Ne zatvara Inventor i ne traži unos.

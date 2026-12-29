
> Version note (2026-12-19): product-version references in this research snapshot describe the 0.8.6 baseline. Current product version is v0.8.13; release truth is in `../CURRENT.md` and `../Release-Info.txt`.
# EXPERT EXPORT — IZVEŠTAJ O KONKURENCIJI

**Datum:** 2026-12-18
**Verzija izveštaja:** 1.0
**Ispitivanje:** Autodesk Inventor export add-in-i, besplatni i plaćeni
**Cilj:** potvrditi tržišnu poziciju Expert Exporta i odbraniti USP bez lažnih tvrdnji
**Status:** završeno istraživanje javno dostupnih izvora; nepotvrđeni podaci su izričito označeni

---

## 1. Izvršni zaključak

Expert Export nije najšiži ni najšiši po broju formata. Mnogi konkurenti izvoze PDF, DWG, STL, OBJ, IFC, IGES, SAT i druge formate, dok Expert Export 0.8.6 implementira **DXF i STEP AP214**. Zato format sam po sebi nije dobar USP.

Najjača odbranjiva pozicija Expert Exporta je kombinacija:

1. **izdasna FREE verzija** — bez trial limita, vremenskog ili brojačkog limita, aktivacije, računa ili licence; opcioni SUBSCRIPTION je predviđen samo za enterprise funkcije;
2. **local-first i offline** — bez telemetrije, cloud backenda ili obaveznog interneta;
3. **verifikacija izlaza** — read-only DXF/STEP strukturna provera, SHA256 i evidencija trenutne sesije;
4. **otporni batch workflow** — trajni lokalni queue, Watch Folder, pause/resume/cancel/retry, idempotentno upravljanje izlazom i ZIP isporuka;
5. **sheet-metal svest** — prikupljanje kandidata, occurrence/scope model, naming preview, pre-flight, BOM CSV/JSON i vraćanje Model State-a.

Taj skup je relevantniji od pojedinačnih funkcija. Međutim, **nije dokazano da je svaka funkcija jedinstvena globalno**. Batch Publisher je ozbiljna besplatna konkurencija sa više formata i veoma sličnim naming/profile konceptima. FlatPatternExporter je besplatan MIT alat sa naprednim DXF post-processingom. AutoDXF, Publish Tool i Micrographics DXF Exporter su zreli plaćeni specijalistički alati za sheet metal.

**Preporučena USP formulacija:**

> Expert Export je besplatan, offline i proverljiv batch export workflow za Autodesk Inventor: DXF/STEP izlaz sa strukturnom verifikacijom, trajnim queue/watch automatizacijom i bez računa, aktivacije, pretplate ili telemetrije.

Ovu tvrdnju treba podržati dokumentacijom i runtime dokazima. Ne treba tvrditi da je Expert Export „jedini“ ili „najbolji za sve formate“.

---

## 2. Šta već postoji u lokalnim dokumentima

<!-- LOCAL_SCAN_START -->
Pronadjeno relevantnih fajlova: **58**. Spisak ne znaci da su svi aktuelni ili da predstavljaju komparativnu analizu.
- D:\projects\Autodesk\Add-in\documents\Add-Ins +.txt — izmenjeno 2026-12-16 09:54:13; pogodak: sadrzaj.
- D:\projects\Autodesk\Add-in\documents\Add-Ins.txt — izmenjeno 2026-12-16 09:54:13; pogodak: sadrzaj.
- D:\projects\Autodesk\Add-in\documents\CURRENT-STATUS-20261216.md — izmenjeno 2026-12-16 18:49:50; pogodak: sadrzaj.
- D:\projects\Autodesk\Add-in\documents\INDEX.md — izmenjeno 2026-12-16 19:42:37; pogodak: sadrzaj.
- D:\projects\Autodesk\Add-in\documents\documents\planning\v1.0.0-Roadmap.md — izmenjeno 2026-12-16 13:34:51; pogodak: naziv.
- D:\projects\Autodesk\Add-in\documents\marketplace\Marketplace-Readiness-Summary.txt — izmenjeno 2026-12-16 09:54:13; pogodak: naziv.
- D:\projects\Autodesk\Add-in\documents\marketplace\v0.6.0\Listing.md — izmenjeno 2026-12-15 22:16:54; pogodak: naziv.
- D:\projects\Autodesk\Add-in\documents\marketplace\v1.0.0\Autodesk-Free-Pro-Listing-Inquiry-v1.0.0-20261216.md — izmenjeno 2026-12-16 10:40:42; pogodak: naziv.
- D:\projects\Autodesk\Add-in\documents\marketplace\v1.0.0\Entitlement-API-Runbook.md — izmenjeno 2026-12-16 09:54:13; pogodak: sadrzaj.
- D:\projects\Autodesk\Add-in\documents\marketplace\v1.0.0\Free-Pro-Pricing-Decisions.md — izmenjeno 2026-12-16 14:30:42; pogodak: naziv.
- D:\projects\Autodesk\Add-in\documents\marketplace\v1.0.0\Listing-Draft.md — izmenjeno 2026-12-16 14:30:42; pogodak: naziv.
- D:\projects\Autodesk\Add-in\documents\marketplace\v1.0.0\Public-Pages-V1-Copy-Draft.md — izmenjeno 2026-12-16 14:30:42; pogodak: sadrzaj.
- D:\projects\Autodesk\Add-in\documents\marketplace\v1.0.0\README.md — izmenjeno 2026-12-16 14:30:42; pogodak: sadrzaj.
- D:\projects\Autodesk\Add-in\documents\operations\Documentation-And-Script-Reorganization-20261216.md — izmenjeno 2026-12-16 18:42:52; pogodak: sadrzaj.
- D:\projects\Autodesk\Add-in\documents\operations\Release-Readiness-Plan-v0.3.1.md — izmenjeno 2026-12-16 09:54:13; pogodak: naziv.
- D:\projects\Autodesk\Add-in\documents\planning\Autodesk-Entitlement-Phase3a-v1.0.0.md — izmenjeno 2026-12-16 09:54:13; pogodak: sadrzaj.
- D:\projects\Autodesk\Add-in\documents\planning\ExpertExport-Expanded-Roadmap-v1.2.txt — izmenjeno 2026-12-16 09:54:13; pogodak: naziv.
- D:\projects\Autodesk\Add-in\documents\planning\ExpertExport-Professional-Product-Roadmap-v1.0.0-and-Beyond-20261216.md — izmenjeno 2026-12-16 18:42:52; pogodak: naziv.
- D:\projects\Autodesk\Add-in\documents\planning\Free-vs-Pro-Product-Decision.txt — izmenjeno 2026-12-16 11:47:03; pogodak: sadrzaj.
- D:\projects\Autodesk\Add-in\documents\planning\Marketplace-Readiness-Audit-v1.0.0.md — izmenjeno 2026-12-16 09:54:13; pogodak: naziv.
- D:\projects\Autodesk\Add-in\documents\planning\v1.0.0-Market-Readiness.txt — izmenjeno 2026-12-16 09:54:13; pogodak: naziv.
- D:\projects\Autodesk\Add-in\documents\planning\v1.0.0-Roadmap.md — izmenjeno 2026-12-16 18:42:52; pogodak: naziv.
- D:\projects\Autodesk\Add-in\documents\product\Add-Ins.txt — izmenjeno 2026-12-15 19:15:07; pogodak: sadrzaj.
- D:\projects\Autodesk\Add-in\documents\releases\v0.3.1\Autodesk-Marketplace-Listing-Draft.md — izmenjeno 2026-12-14 19:13:29; pogodak: naziv.
- D:\projects\Autodesk\Add-in\documents\releases\v0.6.0\Marketplace-Preparation.txt — izmenjeno 2026-12-15 22:47:31; pogodak: naziv.
- documents\CHANGELOG.md — izmenjeno 2026-12-17 20:27:39; pogodak: sadrzaj.
- documents\CURRENT.md — izmenjeno 2026-12-17 20:27:39; pogodak: sadrzaj.
- documents\HANDOFF.txt — izmenjeno 2026-12-17 20:27:39; pogodak: sadrzaj.
- documents\INDEX.md — izmenjeno 2026-12-17 20:27:39; pogodak: sadrzaj.
- documents\README.txt — izmenjeno 2026-12-17 20:27:39; pogodak: sadrzaj.
- documents\archive\marketplace\v1.0.0\Autodesk-Free-Pro-Listing-Inquiry-v1.0.0-20261216.md — izmenjeno 2026-12-16 10:40:42; pogodak: naziv.
- documents\archive\operations\Documentation-And-Script-Reorganization-20261216.md — izmenjeno 2026-12-16 18:42:52; pogodak: sadrzaj.
- documents\archive\planning\ExpertExport-Professional-Product-Roadmap-v1.0.0-and-Beyond-20261216.md — izmenjeno 2026-12-16 18:42:52; pogodak: naziv.
- documents\history\marketplace\v0.6.0\Listing.md — izmenjeno 2026-12-17 09:22:32; pogodak: naziv.
- documents\history\marketplace\v1.0.0\Entitlement-API-Runbook.md — izmenjeno 2026-12-17 09:22:32; pogodak: sadrzaj.
- documents\history\marketplace\v1.0.0\Free-Pro-Pricing-Decisions.md — izmenjeno 2026-12-17 09:22:32; pogodak: naziv.
- documents\history\marketplace\v1.0.0\Listing-Draft.md — izmenjeno 2026-12-17 09:22:32; pogodak: naziv.
- documents\history\marketplace\v1.0.0\Public-Pages-V1-Copy-Draft.md — izmenjeno 2026-12-17 09:22:32; pogodak: sadrzaj.
- documents\history\marketplace\v1.0.0\README.md — izmenjeno 2026-12-17 09:22:32; pogodak: sadrzaj.
- documents\history\operations\Release-Readiness-Plan-v0.3.1.md — izmenjeno 2026-12-17 09:22:32; pogodak: naziv.
- documents\history\planning\Autodesk-Entitlement-Phase3a-v1.0.0.md — izmenjeno 2026-12-17 09:22:32; pogodak: sadrzaj.
- documents\history\planning\ExpertExport-Expanded-Roadmap-v1.2.txt — izmenjeno 2026-12-17 09:22:32; pogodak: naziv.
- documents\history\planning\Free-vs-Pro-Product-Decision.txt — izmenjeno 2026-12-17 09:22:32; pogodak: sadrzaj.
- documents\history\planning\Marketplace-Readiness-Audit-v1.0.0.md — izmenjeno 2026-12-17 09:22:32; pogodak: naziv.
- documents\history\planning\v1.0.0-Market-Readiness.txt — izmenjeno 2026-12-17 09:22:32; pogodak: naziv.
- documents\history\planning\v1.0.0-Roadmap.md — izmenjeno 2026-12-17 09:22:32; pogodak: naziv.
- documents\marketplace\v0.6.0\Listing.md — izmenjeno 2026-12-17 09:54:44; pogodak: naziv.
- documents\marketplace\v1.0.0\Free-Pro-Pricing-Decisions.md — izmenjeno 2026-12-17 09:54:44; pogodak: naziv.
- documents\marketplace\v1.0.0\Listing-Draft.md — izmenjeno 2026-12-17 09:54:44; pogodak: naziv.
- documents\operations\Release-Readiness-Plan-v0.3.1.md — izmenjeno 2026-12-17 09:54:44; pogodak: naziv.
- documents\planning\ExpertExport-Expanded-Roadmap-v1.2.txt — izmenjeno 2026-12-17 09:54:44; pogodak: naziv.
- documents\planning\Marketplace-Readiness-Audit-v1.0.0.md — izmenjeno 2026-12-17 09:54:44; pogodak: naziv.
- documents\planning\v1.0.0-Market-Readiness.txt — izmenjeno 2026-12-17 09:54:44; pogodak: naziv.
- documents\planning\v1.0.0-Roadmap.md — izmenjeno 2026-12-17 09:54:44; pogodak: naziv.
- documents\product\Add-Ins.txt — izmenjeno 2026-12-15 19:15:07; pogodak: sadrzaj.
- documents\releases\v0.3.1\Autodesk-Marketplace-Listing-Draft.md — izmenjeno 2026-12-14 19:13:29; pogodak: naziv.
- documents\releases\v0.6.0\Marketplace-Preparation.txt — izmenjeno 2026-12-15 22:47:31; pogodak: naziv.
- documents\research\README.md — izmenjeno 2026-12-17 20:27:39; pogodak: sadrzaj.
<!-- LOCAL_SCAN_END -->

<!-- LOCAL_SCAN_SUMMARY_START -->
### Zaključak lokalnog scan-a

- **Nije pronađen poseban, aktuelan i komparativni dokument o konkurenciji** pre integracije ovog izveštaja.
- `ExpertExport-Professional-Product-Roadmap-v1.0.0-and-Beyond-20261216.md` sadrži razređene izvore o Graitec, coolOrange, Autodesk Task Scheduler/iLogic i App Store dokumentaciji, ali nije sistematska analiza konkurenata.
- `Marketplace-Readiness-Audit-v1.0.0.md`, `v1.0.0-Market-Readiness.txt`, `Free-vs-Pro-Product-Decision.txt`, `Free-Pro-Pricing-Decisions.md` i entitlement/telemetry planovi su istorijski, napušteni ili označeni kao **SUPERSEDED / NOT CURRENT**.
- `documents/marketplace/*`, listing draftovi i submission checkliste su materijali za objavljivanje, ne istraživanje konkurencije.
- `Add-Ins.txt`, `Add-Ins +.txt`, `CURRENT-STATUS-*` i slični fajlovi su opšti projektni zapisi; njihov pogodak ne znači da predstavljaju analizu tržišta.
- Ovaj izveštaj je sada kanonski dokument za pozicioniranje i poređenje sa konkurentima. Sirovi spisak iznad je evidence skena, ne tvrdnja da su svi fajlovi aktuelni.
<!-- LOCAL_SCAN_SUMMARY_END -->

---

## 3. Metodologija i granice

Istraživanje je sprovedeno 2026-12-18 kroz javno dostupne izvore:

- Autodesk Design and Make Marketplace / Autodesk App Store;
- zvanični sajtovi proizvođača;
- GitHub repozitorijumi, releases i commit metadata;
- Autodesk forumi;
- Reddit;
- YouTube;
- GrabCAD;
- reseller i vendor blog stranice.

Za svaki proizvod su traženi: naziv, cena, platforma, podržani Inventor godini, izvozni formati, ključne funkcije, ocena, korisnički komentari i datum poslednjeg ažuriranja. Tamo gde izvor ne objavljuje podatak, u izveštaju piše **„nije objavljeno”** ili **„nije potvrđeno”**; podaci nisu nagađani.

**Važne granice:**

- „Svi add-in-i” znači svi javno otkriveni i relevantni export add-in-i pronađeni sistematičnim pretraživanjem, uključujući male open-source alate. Privatne, unutrašnje i nedostupne komercijalne alate nije moguće potvrditi.
- Autodesk Marketplace ocene i komentari su preuzeti iz javnog Marketplace API-ja na dan istraživanja. Broj ocena je mali kod novijih proizvoda.
- GitHub zvezdice nisu ekvivalentne korisničkoj oceni; one su prikazane kao signal popularnosti.
- Datum iz autorskog sajta ili videa nije uvek datum novog release-a; to je izričito označeno.
- Expert Export 0.8.6 je objavljen 2026-12-17. Runtime dokaz postoji za Inventor 2027 / Windows 11; Inventor 2022–2026 i Windows 10 su build target-i, ali nisu runtime-verifikovani.
- Screen-reader test je formalno N/A, ne PASS. Accessibility dokaz je ograničen na UIA role/name, DPI 150%/200% i High Contrast.

---

## 4. Expert Export 0.8.6 — stvarni feature set

Izvor: lokalni `documents/product/User-Guide.txt`, `README.md` i release v0.8.6.

### 4.1 Implementirano

- Smart Auto Collect, Active Document i Folder Scan;
- export scope: aktivni dokument, assembly tree, Every Occurrence, folderi i otvoreni dokumenti;
- Pre-Flight validacija izbora;
- DXF export preko privremenog flat pattern-a;
- STEP AP214 export preko Inventor STEP translator-a, `AUTOMOTIVE_DESIGN` schema;
- konfigurabilni outer/interior DXF layer-i;
- Version ili Skip collision režim;
- naming template sa standardnim, custom i occurrence tokenima;
- Naming Preview bez mutacije izvora;
- literal Batch Find/Replace sa Undo/Reset;
- JSON presets sa validacijom i backup-om korumpiranih fajlova;
- Model State activate/restore, uključujući failure putanje;
- read-only Verify za strukturu DXF/STEP izlaza;
- SHA256 i LastWriteTimeUtc evidencija izlaza;
- Session Summary: candidate/selected/exported/verified/skipped/failed;
- BOM CSV i JSON sa quantity, scope-root, source-folder i material grupisanjem;
- trajni lokalni queue: pause, resume, cancel, retry, remove, clear;
- Watch Folder;
- automation profiles, scheduling i ZIP delivery packaging;
- Quick Export;
- lokalna istorija sesija, OFF po default-u;
- lokalni feedback i support bundle; ništa se ne šalje automatski;
- WPF themes, font, language, DPI i High Contrast integracija;
- bez accounta, aktivacije, pretplate, licence, telemetrije ili cloud synchronization-a.

### 4.2 Nije implementirano

- PDF export;
- STL export;
- DWG/DWF export;
- OBJ, FBX, IFC, IGES, SAT, glTF i drugi dodatni formati;
- cloud ili online AI;
- automatsko slanje feedback/support podataka.

### 4.3 Ograničenja tvrdnji

- Verify je **strukturna i geometric-sanity provera**, ne sertifikat fabričke tačnosti.
- Structural PASS ne dokazuje da je DXF/STEP geometrijski identičan izvoru.
- Inventor 2022–2026 i Windows 10 nisu runtime-potvrđeni.
- Instaleri v0.8.6 nisu production-potpisani.
- Screen-reader N/A.

---

## 5. Kompaktna matrica konkurenata

Legenda za cenu: **0** = besplatan proizvod; **trial** = besplatan trial, komercijalna verzija plaćena; **quote** = komercijalno, cena nije javno objavljena; **freemium** = ograničen free režim.

| Proizvod | Cena | Platforme / Inventor | Formati | Ključne funkcije | Ocena / signal | Korisnički komentari | Poslednji update |
|---|---|---|---|---|---|---|---|
| **Expert Export 0.8.6** | **0** | Windows; build 2022–2027, runtime dokaz 2027 | DXF, STEP AP214 | collect, scope, pre-flight, naming, verify, queue/watch, BOM, local history | N/A, nov release | N/A | **2026-12-17**, v0.8.6 |
| Autodesk Inventor native export + Task Scheduler | uključeno u Inventor | Windows; zavisno od Inventor verzije | DXF, DWG, STEP, IGES, STL, PDF i dr. | ručni export; Task Scheduler batch konverzija | N/A | forumi koriste Task Scheduler, ali se žale na setup i nenamerne fajlove | kontinuirano, po Inventor release-u |
| **AutoDXF** | **299 € + VAT**, trajna licenca; trial ograničen na 4 dela/fajla | Windows; Inventor 2018–2027 | DXF, DWG, STEP | sheet-metal collect, auto-flat, preview, bend/thread/hole oznake, Word lista | **5.0/5 (3)** | „5 h → minuta”, odličan auto-flip; jedna želja za bolje prilagođavanje drawings | **2026-05-21**, v6.3.0 |
| **Publish Tool** | **124–353 €**, zavisno od varijante; trial | Windows; Inventor 2021–2027 | DXF, DWG, STEP, PDF, CSV/XLSX | cut/etch layers, bend info, material/thickness folderi, parts list, Vault drawings | **4.8/5 (48)** | veoma koristan; prijavljeni BOM column bug i problemi sa aktivacijom na novom računaru | **2026-04-27**, v27.0.8 |
| **Sheet Metal DXF Exporter (Micrographics)** | komercijalno + 15-dnevni trial; posle toga ograničen Free Mode; cena nije javna | Windows; Inventor 2022–2027 | DXF; opcioni STEP prema vendor blog-u | assembly scan, part number/material/thickness/qty, edge marks, notch circles, cleanup | **4.5/5 (26)** | „real time saver”, odličan support, koristi se godinama | **2026-07-13**, v11.0.2 |
| **Drawing Porter** | **0** | Windows; Inventor 2021–2026 | PDF, DWG, SAT, STEP; DXF se pojavljuje u Reddit opisu | assembly-centric batch print/export | **4.5/5 (86)** | Reddit: „koristimo puno”; želja za revision u imenu; pritužbe na brzinu i 2027 podršku | **2025-07-11**, v6.0.0 |
| **AutoDRAW** | komercijalno, 15-dnevni trial; cena nije javna | Windows; Inventor 2021–2027 | PDF, DXF, DWG, STEP | automatsko kreiranje drawings, sheet-metal flat-pattern drawing, post-processing | **4.2/5 (20)** | 47 drawings za ~15 min; korisni želje za BOM qty/name; stariji izveštaji o problemima sa workspace-om | **2026-04-30**, v13.0.3 |
| **Batch Publisher** | **0** | Windows; Inventor 2024–2027 | 3D PDF, PDF, STEP, DWG, DXF flat pattern | document browser, reference tree, naming tokens, profiles, material/thickness folderi, overwrite/version/skip | **5.0/5 (2)** | „intuitivno”, brz developer support, tačno ono što Inventoru nedostaje | **2026-11-16**, v1.1.20 |
| **Bas Automation Suite** | **50 USD/mesec** ili **250 USD/godina**; 30-dnevni trial | Windows; Inventor 2024–2027 | PDF, STEP, DWG, DXF, 3D PDF | Batch Publisher + Drawing Maker + property/model/drawing alati | N/A | N/A | **2026-11-16**, v1.2.7 |
| **Zidro Community** | **0** | Windows; Inventor 2025–2027 | STEP, IPT, PDF, DXF, XLSX | configurator, automated drawings, PDF book, DXF generator, Smart BOM, project audit | N/A | N/A | **2026-09-16**, v2.2.0 |
| **ExportAgent** | **0.99 USD/mesec** ili **2.99 USD/godina** | Windows; Inventor 2025–2027 | STEP, IGES, STL, DWF, PDF, DXF, DWG, Flat Pattern | batch/multi-format, selected objects, revision/timestamp | N/A | N/A | **2026-11-06**, v1.0.0 |
| **DesignX** | komercijalno/trial; cena nije javno objavljena | Windows; Inventor 2023–2027 | PDF, STL, IGES | auto drawing/dimension, batch drawing PDF, individual STL, explode, simplification | **5.0/5 (1)** | „hidden gem”, dobra dokumentacija; spor activation code | **2026-12-15**, v5.0.17 |
| **ProtoTech OBJ Exporter** | **59 USD one-time** | Windows; Inventor 2021–2026 | OBJ | OBJ sa materials/textures i podešavanjima | **3.3/5 (3)** | dobar support; „low resolution” čak i sa precision; trial prekratak | **2026-05-14**, v6.0.25237.3547 |
| **Cadsum OBJ Exporter** | trial; komercijalna cena nije objavljena | Windows; Inventor 2020–2025 | OBJ | normals i texture information | N/A | N/A | **2024-09-23**, v1.25.0 |
| **Export Individual STL** | **0.50 USD one-time** | Windows; Inventor 2021–2024 | STL | pojedinačni body/part STL umesto jednog kombinovanog | N/A | N/A | **2024-02-06**, v1.1.0 |
| **SimLab 3D PDF Exporter** | komercijalno/trial; cena zavisi od kanala | Windows; Inventor 2021–2026 | 3D PDF | scenes/cameras, materials/textures, templates, merge, password | N/A | N/A | **2025-06-17**, v15.0.0 |
| **SimLab OBJ/FBX/SKP exporter family** | ~199 USD/godišnje za OBJ prema reseller-u; 14-dnevni trial | Windows; Inventor 2013–2027 prema vendor stranici | OBJ, FBX, SKP | rendering/visualization export, materials/textures | N/A | N/A | nije jasno objavljeno; vendor stranica aktuelna 2026-12-18 |
| **JanTrueno Inventor-Exporter** | **0**, GPL-3.0 | Windows; **Inventor 2025** | STEP, IFC4, 3D DWG, glTF/GLB, OBJ, STL, IGES, SAT, Parasolid, JT, USDZ, DWF, CATIA V5, Granite, Pro/E Neutral, SMT, QIF; drawings: PDF/DWG/DXF/DWF/DWFx | model tree izbor, mass export, iProperties/date naming, IFC assembly tree | **0 GitHub stars**, 0 reviews | N/A | **2026-11-20**, v1.1.1 |
| **FlatPatternExporter (isinicyn)** | **0**, MIT | Windows 10/11; Inventor 2020+, testirano 2026 API | DXF | BOM/traverse scan, filters, conflict analyzer, layer presets, AutoCAD version, spline replacement, previews, thumbnails | **6 GitHub stars**, 0 reviews | N/A | **2026-10-14**, v3.2.0.710 |
| **DXF Export Wizard (JefftownGH)** | **0**, licence nije objavljena | Windows; Inventor verzija nije jasno objavljena | DXF | assembly recursion, flat patterns, layer selection, thickness/folded filename suffix | **2 GitHub stars** | autor kaže da radi, ali nije „highly polished” | **2020-10-21** |
| **InventorBatchExport_DXF_PDF (cklopotic)** | **0**, licence nije objavljena | Windows; VBA, stariji Inventor | PDF, DXF | jednostavan VBA macro za drawings | **0 GitHub stars** | autor upozorava da je crude, slaba error provera i style | **2020-11-11** |
| **dxfAssy (JRForman)** | **0**, licence nije objavljena | Windows; iLogic/.NET Framework | DXF | assembly DXF za nesting; production-specific | **4 GitHub stars** | autor tvrdi 4 h → 2 min, ali alat nije interoperabilan | **2017-02-10** |
| **GRAITEC PowerPack for Inventor** | komercijalno/quote; 15-dnevni trial | Windows; Inventor 2025 listing | PDF 2D/3D, DXF, DWG, IGES, STEP, SAT, RFA | Batch Export, BOM export, drawing automation, model cleanup | N/A | N/A | **2025-11-11**, v25.0.529 |
| **coolOrange powerJobs / powerPack** | annual subscription; powerJobs reseller primer **680 USD/godina**; powerPack quote | Windows + Vault/Inventor ekosistem | PDF, DXF, DWG, STEP i drugi prema job konfiguraciji | Vault/ERP automation, Job Processor, BOM i neutral-file export | N/A | N/A | 2026 product releases objavljeni; tačan datum nije u izvoru |
| **Axcast (BLUE MECH)** | **19,99 €** introductory; sa 2027 **79,99 €/godina** prema vendor snippetu | Windows; Inventor verzija nije potvrđena | sve što Inventor installation može da piše; primer STEP, DXF, PDF | batch export iz jedne akcije | N/A | YouTube demo: 274 pregleda, 3 lajka na 2026-08-25 | video **2026-08-25**; release datum nije objavljen |
| **FBX Export Tools (Autodesk)** | **0** | Windows; Inventor 2018–2022; zahteva 3ds Max | FBX | add-in i standalone batch tool | **1.0/5 (1)** | „ne radi u Inventor 2024” | **2021-09-13**, v2.1 |
| **Mesh Enabler (Autodesk)** | **0** za eligible Autodesk subscription/student | Windows; Inventor 2025–2027 | nije exporter; mesh → B-Rep solid/surface | konverzija imported mesh u base feature | **3.4/5 (121)** | ne radi na >5.000 triangles; crash-evi na 2024; drugi hvale 2025 | **2026-06-16**, v1.0.20 |

---

## 6. Detaljni profili najvažnijih konkurenata

### 6.1 AutoDXF — najbliži sheet-metal specijalista

**Cena:** 299 € + VAT, trajna licenca zaključana za računar; upgrade pola cene; besplatan trial ograničen na 4 sheet-metal dela i 4 izvezena fajla.
**Platforme:** Windows, Inventor 2018–2027; v4 za 2018–2021, v5 za 2022–2024, v6 za 2025–2027.
**Formati:** DXF, DWG, STEP; Word lista.
**Funkcije:** automatsko pronalaženje sheet-metal delova, flat pattern preview/edit, auto-flip, bend angle/direction, thread i hole detekcija, posebni layer-i, crosshair/point oznake, custom iProperties u imenu i DXF tekstu, material lista.
**Ocena:** 5.0/5 iz 3 ocene.
**Komentari:** korisnik 2024-03-26 tvrdi da je veliki assembly umesto 5 sati obrađen u minutama; drugi hvali auto-flip; postoji želja za većom prilagodljivošću drawings.
**Poslednji update:** 2026-05-21, v6.3.0.
**Pretnja Expert Exportu:** visoka za sheet-metal DXF kvalitet i specijalizirane bend/thread/hole oznake.
**Slabost:** plaćeno, activation i email proces; nema queue/watch/verification arhitektura kao kod Expert Exporta.

### 6.2 Publish Tool — zreli CAM/CUT workflow

**Cena:** 124–353 € zavisno od varijante; trial. Vendor je 2025. ukino nove perpetual licence.
**Platforme:** Windows, Inventor 2021–2027.
**Formati:** DXF, DWG, STEP, PDF, CSV/XLSX.
**Funkcije:** cut/etch layers, bend info, material/thickness folderi, part number tekst u DXF, dimensions u iProperty, automatski sheet-metal drawings, parts list, Vault drawing preuzimanje.
**Ocena:** 4.8/5 iz 48 ocena.
**Komentari:** „totally recommend”; prijavljen mismatch u Frame Generated Parts BOM kolonama; korisnik se žali na aktivaciju na novom laptopu i spor support.
**Poslednji update:** 2026-04-27, v27.0.8.
**Pretnja:** visoka kod sheet-metal/CAM korisnika.
**Slabost:** cena, aktivacija i komercijalni licensing model.

### 6.3 Micrographics Sheet Metal DXF Exporter — jaka podrška i zrelost

**Cena:** komercijalno; 15-dnevni full trial, zatim ograničen Free Mode; tačna cena nije javna.
**Platforme:** Windows, Inventor 2022–2027.
**Formati:** DXF; STEP se pominje u vendor blog-u.
**Funkcije:** assembly scan, flat pattern export, Part Number/Material/Thickness/Quantity u DXF ili imenu, edge marks/scribes, notch circle geometry, geometry simplification, pozitivni kvadrant, cut-only opcija.
**Ocena:** 4.5/5 iz 26 ocena.
**Komentari:** „real time saver”, „outstanding customer service”, koristi se godinama; korisnici hvale redovna unapređenja.
**Poslednji update:** 2026-07-13, v11.0.2.
**Pretnja:** visoka kod dugogodišnjih sheet-metal korisnika.
**Slabost:** nije potpuno besplatan; Free Mode je ograničen.

### 6.4 Batch Publisher — najozbiljnija besplatna konkurencija

**Cena:** 0.
**Platforme:** Windows, Inventor 2024–2027.
**Formati:** 3D PDF, PDF, STEP, DWG, DXF flat pattern.
**Funkcije:** document browser, reference tree, BOM-style views, custom iProperty kolone, automatic drawing detection, PDF combine/black/vector resolution, `.ini` export konfiguracije, naming placeholders, JSON profiles, material/thickness/type/format folderi, overwrite/increment/skip.
**Ocena:** 5.0/5 iz 2 ocene.
**Komentari:** „exactly the sort of functionality Inventor lacks”, intuitivan UI, real-time progress, brz developer support.
**Poslednji update:** 2026-11-16, v1.1.20.
**Pretnja:** **veoma visoka**. Ima širi format opseg i sličan naming/profile koncept od Expert Exporta, potpuno besplatno.
**Moguće prednosti Expert Exporta:** trajni queue/watch workflow, Verify + SHA256, BOM CSV/JSON, lokalna istorija, support bundle, izričito offline/no-account pozicioniranje. Ove prednosti moraju biti dokazane uporedivim testovima.

### 6.5 FlatPatternExporter — najjači besplatni open-source DXF izazov

**Cena:** 0, MIT.
**Platforme:** Windows 10/11, .NET 8, Inventor 2020+, testirano sa 2026 API.
**Formati:** DXF.
**Funkcije:** BOM ili occurrence traversal, reference/phantom/purchased/library filteri, conflict analyzer, layer presets, AutoCAD version targeting, polyline merge, spline replacement, geometry rebasing, DXF optimizer, thumbnails i preview, token naming, material/thickness folderi, light/dark i EN/RU.
**Ocena:** 6 GitHub stars; nema korisničkih ocena.
**Komentari:** nema dostupnih review-a.
**Poslednji update:** 2026-10-14, v3.2.0.710.
**Pretnja:** visoka za besplatan DXF segment.
**Moguće prednosti Expert Exporta:** STEP AP214, strukturna verifikacija, queue/watch, BOM CSV/JSON, automation profiles, local history i integrisani support bundle.

### 6.6 Drawing Porter — jednostavan i popularan besplatan batch alat

**Cena:** 0.
**Platforme:** Windows, Inventor 2021–2026.
**Formati:** PDF, DWG, SAT, STEP; DXF se pominje u Reddit-u.
**Funkcije:** assembly-centric odabir relevantnih drawings/parts, batch print/export.
**Ocena:** 4.5/5 iz 86 ocena.
**Komentari:** Reddit korisnik kaže da ga koristi mnogo; traže revision u filename; postoje pritužbe na brzinu i nedostajuću 2027 podršku.
**Poslednji update:** 2025-07-11, v6.0.0.
**Pretnja:** srednja do visoka kod korisnika kojima treba jednostavan PDF/STEP/DWG/SAT batch.
**Slabost:** manji automation/verification feature set; sporija podrška novih Inventor godina.

### 6.7 JanTrueno Inventor-Exporter — najširi besplatni format opseg

**Cena:** 0, GPL-3.0.
**Platforme:** Windows, **samo Inventor 2025**.
**Formati:** STEP, IFC4, 3D DWG, glTF/GLB, OBJ, STL, IGES, SAT, Parasolid, JT, USDZ, DWF, CATIA V5, Granite, Pro/E Neutral, SMT, QIF; drawings u PDF/DWG/DXF/DWF/DWFx.
**Funkcije:** model-tree izbor, jedan fajl po modelu/formatu, iProperties/date naming, IFC assembly tree i property sets, cancellation i progress.
**Ocena:** 0 GitHub stars, 0 reviews.
**Komentari:** nema dostupnih korisničkih ocena.
**Poslednji update:** 2026-11-20, v1.1.1.
**Pretnja:** moguća u format breadth-u, ali je novo, nepotvrđeno i ograničeno na Inventor 2025.
**Slabost:** nema sheet-metal flat-pattern workflow, queue/watch, Verify, BOM CSV/JSON ili accessibility evidenciju.

### 6.8 Bas Automation Suite — enterprise alternativa

**Cena:** 50 USD mesečno ili 250 USD godišnje; 30-dnevni trial.
**Platforme:** Windows, Inventor 2024–2027.
**Formati:** PDF, STEP, DWG, DXF, 3D PDF.
**Funkcije:** Batch Publisher, Drawing Maker, Property Editor Pro, Model Query, Drawing Tools, Frame Stiffener, Reset Representations i drugi.
**Ocena:** N/A.
**Komentari:** N/A.
**Poslednji update:** 2026-11-16, v1.2.7.
**Pretnja:** niska po ceni, visoka po enterprise automation opsegu.
**Slabost:** plaćeno i širi nego što korisnik traži.

### 6.9 coolOrange powerJobs / GRAITEC PowerPack — enterprise ekosistem

**Cena:** annual subscription; powerJobs reseller primer 680 USD/godina; PowerPack quote.
**Platforme:** Windows, Inventor i/ili Vault.
**Formati:** PDF, DXF, DWG, STEP, IGES, SAT, RFA i drugi prema konfiguraciji.
**Funkcije:** Vault/ERP automation, Job Processor, BOM i neutral export, drawing management.
**Ocena:** N/A.
**Komentari:** N/A.
**Poslednji update:** 2026 releases postoje, ali tačan datum nije u korišćenom izvoru.
**Pretnja:** niska za free/local tržište; relevantan samo kao enterprise benchmark.

### 6.10 SimLab exporter family — visualization, ne manufacturing

**Cena:** komercijalno/trial; OBJ reseller primer 199 USD/godišnje.
**Platforme:** Windows, Inventor 2013–2027 prema vendor stranici.
**Formati:** OBJ, FBX, SKP, 3D PDF.
**Funkcije:** materials, textures, cameras, templates, merge, password, rendering-oriented export.
**Ocena:** N/A.
**Komentari:** N/A.
**Poslednji update:** 3D PDF listing 2025-06-17; ostali vendor datum nije jasno objavljen.
**Pretnja:** niska za DXF/STEP manufacturing workflow.

---

## 7. Poređenje funkcija sa Expert Exportom

Legenda: **DA** = implementirano i potvrđeno izvorom; **DELIMIČNO** = postoji, ali u užem obimu; **NE** = nije implementirano; **?** = nije potvrđeno.

| Funkcija | Expert Export | Batch Publisher | FlatPatternExporter | AutoDXF | MGFX DXF | Drawing Porter | JanTrueno |
|---|---:|---:|---:|---:|---:|---:|---:|
| Besplatna FREE edicija | **DA** | **DA** | **DA** | NE | NE | **DA** | **DA** |
| Bez obaveznog account/activation | **DA** | **DA** | **DA** | NE | NE | **DA** | **DA** |
| Offline, bez telemetrije | **DA** | **DA** | **DA** | ? | ? | ? | **DA** |
| Sheet-metal auto collect | **DA** | **DA** | **DA** | **DA** | **DA** | DELIMIČNO | NE |
| Batch DXF flat pattern | **DA** | **DA** | **DA** | **DA** | **DA** | ? | NE |
| STEP AP214 | **DA** | **DA** | NE | **DA** | ? | **DA** | **DA** |
| PDF/DWG/STL/OBJ/IFC breadth | NE | DELIMIČNO | NE | DELIMIČNO | NE | DELIMIČNO | **DA** |
| Naming tokens i presets | **DA** | **DA** | **DA** | **DA** | **DA** | ? | **DA** |
| Pre-flight validacija | **DA** | ? | DELIMIČNO | DELIMIČNO | ? | NE | NE |
| Strukturna verifikacija izlaza | **DA** | NE | NE | NE | NE | NE | NE |
| SHA256 evidencija izlaza | **DA** | NE | NE | NE | NE | NE | NE |
| Trajni queue + Watch Folder | **DA** | NE | NE | NE | NE | NE | NE |
| Pause/resume/cancel/retry | **DA** | NE | NE | NE | NE | NE | DELIMIČNO |
| BOM CSV/JSON | **DA** | DELIMIČNO | NE | DELIMIČNO | DELIMIČNO | NE | DELIMIČNO |
| Lokalna istorija i support bundle | **DA** | NE | NE | NE | NE | NE | NE |
| Accessibility/DPI/HC dokaz | **DA, uz N/A screen reader** | ? | ? | ? | ? | ? | NE |
| Runtime dokaz za Inventor 2027 | **DA** | listing tvrdi 2027 | ? | listing tvrdi 2027 | listing tvrdi 2027 | NE | NE |

### Šta iz poređenja sledi

- **Format breadth:** JanTrueno i Bas Suite su ispred; Expert Export ne treba da se takmiči tvrdnjom „svi formati”.
- **Sheet-metal DXF kvalitet:** AutoDXF, Publish Tool i MGFX su zreli i imaju specijalizovane oznake; Expert Export mora da poboljša dokumentaciju i testove da bi bio verodostojan.
- **Besplatni lokalni DXF alat:** FlatPatternExporter je ozbiljna konkurencija; Expert Export mora da izdvoji STEP, Verify, queue/watch i BOM.
- **Besplatni multi-format batch:** Batch Publisher je najveća pretnja. On već ima dokument browser, naming profile, material/thickness folder i overwrite/version/skip.
- **Verification + resilience:** u ispitivanom skupu nije pronađen drugi besplatan alat koji objedinjuje strukturnu verifikaciju, SHA256, trajni queue/watch i lokalnu evidenciju sesije. To je najbolji USP, ali mora se testovati i dokumentovati.

---

## 8. USP — šta Expert Export može da uradi bolje ili drugačije

### 8.1 Primarni USP: „proverljiv izlaz, ne samo izlaz”

Većina konkurenata je optimizovana da „napravi fajl”. Expert Export može da se pozicionira kao alat koji pomaže da odgovorite:

- da li je očekivani fajl zaista nastao;
- da li je izlaz strukturno čitljiv;
- koji je izlaz nastao iz koje sesije;
- da li se ponovni run ponovo kreira isti fajl ili ga preskače;
- koji je SHA256 izlaza;
- šta se desilo sa svakim kandidatom.

To je posebno korisno za fabricere, male timove i organizacije bez PLM sistema.

**Uslov:** Verify mora jasno da ostane strukturna/geometric-sanity provera. Ne sme se prodavati kao CADIQ, NIST STEP analyzer ili sertifikat geometrijske tačnosti.

### 8.2 Drugi USP: „besplatan i offline, bez računa”

Većina ozbiljnih konkurenata ili traži novac, ili activation, ili Vault/account ekosistem. Expert Export može da bude:

- FREE bez licence i activation koda;
- bez obaveznog Autodesk Account-a za korišćenje add-in-a;
- bez interneta tokom rada;
- bez telemetrije;
- bez cloud sync-a;
- bez ograničenja broja fajlova ili funkcija.

To je jaka vrednost za korisnika koji ne želi da plati svaki mali productivity alat.

**Uslov:** ne uvoditi paid tier, entitlement API, cloud login niti „free trial” ograničenja.

### 8.3 Treći USP: „otporni batch, ne jednokratni klik”

Batch Publisher i FlatPatternExporter su odlični za jedan batch. Expert Export može da se razlikuje kroz:

- trajni queue preko restart-a;
- Watch Folder;
- pause/resume/cancel/retry;
- deterministički cancel;
- Version/Skip collision mode;
- ZIP delivery packaging;
- automation profile i Quick Export.

To je pogodno za ponovljive proizvodne tokove i za korisnika koji ne želi ručno da nadzire svaki export.

### 8.4 Četvrti USP: „sheet-metal governance bez enterprise sistema”

Kombinacija scope-a, occurrence tokena, quantity, material/source-folder grupisanja, BOM CSV/JSON i naming preview daje mali „release governance“ sloj bez Vault/PLM troška.

**Uslov:** dokumentovati tačno šta BOM sadrži i šta ne sadrži; ne tvrditi da je zamena za PDM.

---

## 9. Gde Expert Export zaostaje

1. **Formati:** samo DXF i STEP. PDF, DWG, STL, OBJ, IFC, IGES i SAT su veliki propusti za neke segmente.
2. **Sheet-metal oznake:** AutoDXF/Publish Tool/MGFX imaju bend, thread, hole, edge mark i notch circle opcije.
3. **DXF post-processing:** FlatPatternExporter ima spline replacement, geometry rebasing, polyline merge i DXF optimizer.
4. **Drawing creation:** AutoDRAW, Bas Suite i DesignX mogu da kreiraju drawings, ne samo da izvoze.
5. **Runtime compatibility:** Expert Export ima dokaz samo za Inventor 2027; konkurenti često listiraju 2021–2027.
6. **Signing:** unsigned installers mogu aktivirati SmartScreen upozorenja.
7. **Accessibility:** screen reader je N/A.
8. **Tržišni dokazi:** Expert Export još nema korisničke ocene, review-e, reference case-ove ili benchmark uporedne testove.

---

## 10. Kako ostati apsolutno besplatan

### 10.1 Dozvoljeni bez troška resursi

- C#/.NET/WPF i Inventor API;
- GitHub public repozitorijum i GitHub Releases — download ne zahteva account;
- GitHub Actions besplatni minuti za javni projekat, uz poštovanje limita;
- OSS biblioteke sa permissive licencama (MIT/BSD/Apache-2.0);
- lokalni JSON/CSV/TXT/ZIP fajlovi;
- Windows instalacioni alati koji ne zahtevaju plaćeni sertifikat;
- Autodesk Inventor kao postojeći prerequisite korisnika.

### 10.2 Šta ne uvoditi

- paid tier ili Pro licence;
- trial limit ili brojčano ograničenje exporta;
- account/login/activation;
- Autodesk Entitlement API kao obaveznu zavisnost;
- telemetry ili analytics;
- cloud backend, CDN sa obaveznim računom ili plaćenim API-jem;
- obavezni online AI;
- plaćeni code-signing sertifikat kao release gate;
- placene zavodne servise za osnovnu funkcionalnost.

### 10.3 Distribucija

Preporučena je **GitHub Releases** kanonica:

- izvorni kod;
- EXE/MSI;
- source ZIP;
- SHA256SUMS;
- release notes;
- očekivani fajl manifest.

Autodesk App Store može biti dodatni kanal za FREE distribuciju. SUBSCRIPTION licence iplaćuju se van Marketplace-a i ne smeju narušiti FREE pravilo: bez obaveznog account-a, aktivacije ili ograničenja broja izvoza.

### 10.4 Transparentno objašnjenje troška

„Apsolutno besplatno” znači da **Expert Export nema licencni ili servisni trošak**. To ne može da ukloni cenu samog Autodesk Inventor-a niti hardverske zahteve. To treba jasno napisati u README i installer-u.

---

## 11. Preporuke za sledeću verziju

### Prioritet 1 — odbraniti USP

1. Dodati **Export Manifest** za svaki batch: source identifier, format, output path, SHA256, timestamp, status i verification rezultat.
2. Proširiti Verify dokumentacijom i golden fixture testovima za DXF i STEP.
3. Napraviti javnu **Comparison** stranicu sa tačnim, proverljivim tvrdnjama.
4. Objaviti reproducibilne benchmarkove: 10/50/100/500 fajlova, queue restart, Watch Folder, cancel, idempotency.

### Prioritet 2 — zatvoriti kompatibilnost

1. Runtime testovi za Inventor 2022, 2023, 2024, 2025, 2026 i 2027.
2. Windows 10 i Windows 11 matrica.
3. Screen-reader test ili jasno N/A u svim javnim tvrdnjama.
4. Installer upgrade/uninstall i single-manifest dokaz.

### Prioritet 3 — sheet-metal kvalitet

1. Bend line angle/direction opcije.
2. Thread i hole detekcija sa zasebnim layerima.
3. Edge marks i notch circle opcije.
4. DXF version targeting i cleanup/optimizer.
5. Precizna dokumentacija ograničenja trenutnog DXF izlaza.

### Prioritet 4 — formati samo ako su besplatni i održivi

Redom vrednosti za tržište:

1. PDF — velika potražnja, ali zahteva pažljjivo testiranje;
2. DWG — korisno, ali pravna i interoperabilna zavisnost;
3. STL — korisno za 3D print, ali nije glavni manufacturing DXF/STEP use case;
4. IGES/SAT — enterprise interoperabilnost;
5. OBJ/FBX/IFC — drugačiji segment; ne rapavati glavni proizvod samo radi dužine liste.

Ako se format doda, mora imati isti nivo queue, naming, verify i evidence kao DXF/STEP.

---

## 12. Konačna procena

**Najveći konkurenti po direktnoj preklapajućnosti:**

1. **Batch Publisher** — besplatan, multi-format, naming/profile/document browser;
2. **FlatPatternExporter** — besplatan MIT, napredan DXF;
3. **AutoDXF** — najbolji sheet-metal specijalista u ispitivanom skupu;
4. **Publish Tool** — zreo CAM/CUT workflow;
5. **Micrographics DXF Exporter** — stabilan, dobro ocenjen, odličan support;
6. **Drawing Porter** — jednostavan besplatan batch tool sa veoma visokim brojem ocena;
7. **JanTrueno Inventor-Exporter** — najširi format opseg, ali novo i samo Inventor 2025.

**Najbolja odbrambena strategija za Expert Export:**

Ne tvrditi da ima sve formate. Tvrditi i dokazati da je:

> besplatan, offline, bez računa i aktivacije, sa proverljivim DXF/STEP izlazom, trajnim queue/watch workflow-om i lokalnom evidencijom koja drugi jednostavni export alati nemaju.

To je pozicija koja je **besplatna za developera i korisnika**, tehnološki održiva i teška za kopiranje jednim pluginom.

---

## 13. Izvori

Pristupljeno 2026-12-18.

### Autodesk Marketplace / vendor

- Expert Export release: https://github.com/iddj27510/Expert-Export/releases/tag/v0.8.6
- AutoDXF Marketplace: https://marketplace.autodesk.com/apps/b6c575d3-89ed-402e-b667-87b835f2fec5
- AutoDXF vendor i cena: https://basic.si/apps/autodxf/
- Batch Print & Export Pro: https://marketplace.autodesk.com/apps/6b70363c-02fe-4dc4-9f62-66817e41e31f
- FBX Export Tools: https://marketplace.autodesk.com/apps/1b1d0ef8-adef-4e54-af74-1a44d6376734
- Mesh Enabler: https://marketplace.autodesk.com/apps/1e394b5b-a4a8-493f-b803-568426d898d3
- SimLab 3D PDF Exporter: https://marketplace.autodesk.com/apps/cf7dad79-1bb4-49d6-b65e-57a2d581c472
- SimLab Inventor plugins: https://www.simlab-soft.com/3d-plugins/Inventor_Plugins.aspx
- Micrographics Sheet Metal DXF Exporter: https://marketplace.autodesk.com/apps/5decef79-04ba-4bda-9122-2a61944168da
- PowerPack 2025: https://marketplace.autodesk.com/apps/748987e4-165c-4484-92db-c934582c78b6
- Batch Publisher: https://marketplace.autodesk.com/apps/bdc09a63-a38b-414e-84ff-252f93672b36
- Publish Tool: https://marketplace.autodesk.com/apps/a4f296c8-fed2-4ab7-b653-f18fd79e1d2e
- Publish Tool pricing: https://matprop.com/pricing/
- Zidro Community: https://marketplace.autodesk.com/apps/8fd79a4a-4114-4835-944f-45fe485e0b4e
- Bas Automation Suite: https://marketplace.autodesk.com/apps/e96ccd19-ecb5-408d-8516-bb07ec828be6
- Cadsum OBJ: https://marketplace.autodesk.com/apps/40d3b303-b9dd-4767-a25a-fad59d655278
- ProtoTech OBJ: https://marketplace.autodesk.com/apps/d3fe6ff6-2a10-492b-945f-396bb7136873
- Export Individual STL: https://marketplace.autodesk.com/apps/822daae4-3723-4652-a740-385d808b97a8
- Drawing Porter: https://marketplace.autodesk.com/apps/e2100fb5-503e-450c-94e4-9f30dcdd0c0b
- ExportAgent: https://marketplace.autodesk.com/apps/9c6c25fe-b1ab-40fc-93e4-60dea1e592d0
- DesignX: https://marketplace.autodesk.com/apps/c0c1f62e-b00f-4d42-bdcb-d4a1d90aa4d6
- AutoDRAW: https://marketplace.autodesk.com/apps/73237094-2854-446b-b2c0-fdb9fb3668f6
- GRAITEC Batch Export: https://www.graitec.com/Help/PowerPack_for_Inventor/En/Batch_Export.htm
- coolOrange powerJobs: https://www.coolorange.com/powerjobs
- powerJobs reseller pricing: https://www.hagerman.com/software/powerjobs
- Axcast vendor: https://bluemech.de/product/inventor-axcast/

### GitHub

- JanTrueno Inventor-Exporter: https://github.com/JanTrueno/Inventor-Exporter
- FlatPatternExporter: https://github.com/isinicyn/FlatPatternExporter
- JefftownGH DXF Export Tool: https://github.com/JefftownGH/AutoDesk-Inventor-DXF-Export-Tool
- cklopotic InventorBatchExport_DXF_PDF: https://github.com/cklopotic/InventorBatchExport_DXF_PDF
- JRForman dxfAssy: https://github.com/JRForman/dxfAssy

### Forumi, Reddit, YouTube, GrabCAD

- Autodesk Task Scheduler DWG batch: https://www.autodesk.com/support/technical/article/caas/sfdcarticles/sfdcarticles/Inventor-Batch-Inventor-dwg-to-Autocad-dwg-conversion.html
- Autodesk DXF export documentation: https://www.autodesk.com/support/technical/article/caas/sfdcarticles/sfdcarticles/Inventor-Can-Inventor-export-a-DXF-file-format.html
- Autodesk universal batch export discussion: https://forums.autodesk.com/t5/inventor-programming-forum/update-from-vba-to-native-c-add-in-universal-batch-export-pdf/td-p/14321537
- Reddit mass STEP exporting / Drawing Porter: https://www.reddit.com/r/AutodeskInventor/comments/1ixwmif/mass_step_file_exporting/
- Reddit batch DXF automation: https://www.reddit.com/r/AutodeskInventor/comments/1jc7yt9/is_it_possible_to_automate_batch_dxf_generation/
- Reddit DXF reliability: https://www.reddit.com/r/AutodeskInventor/comments/1iz2njs/saving_dxf_file/
- YouTube Axcast demo: https://www.youtube.com/watch?v=71k2y-gOvFE
- YouTube Batch Publisher demo: https://www.youtube.com/watch?v=4K6WEUtPqMw
- YouTube AutoDXF v6 overview: https://www.youtube.com/watch?v=p3xUS4_VFvs
- YouTube MGFX DXF overview: https://www.youtube.com/watch?v=a_TJBvMMkP4
- GrabCAD Sheet Metal to DXF add-in: https://grabcad.com/library/sheet-metal-to-dxf-autodesk-inventor-add-ins-1

### Lokalni izvori

- `documents/product/User-Guide.txt`
- `documents/CHANGELOG.md`
- `documents/Release-Info.txt`
- `README.md`
- `documents/archive/planning/ExpertExport-Professional-Product-Roadmap-v1.0.0-and-Beyond-20261216.md`
- `documents/history/planning/v1.0.0-Market-Readiness.txt`
- `documents/releases/v0.6.0/Marketplace-Preparation.txt`

---

## 14. Verifikacioni status izveštaja

- Lokalni dokumenti: pregledani u dostupnom snapshot-u; skripta radi ponovni scan obe Windows putanje.
- Marketplace podaci: zvanični listing/API, pristupljeno 2026-12-18.
- GitHub metadata: javni API, pristupljeno 2026-12-18.
- Cene: označene kao javne samo kada postoji izvor; inače „quote” ili „nije objavljeno”.
- Ocene: broj i prosecna ocena naznačeni kada postoje.
- Komentari: parafrazirani i datirani; nisu izmišljeni.
- Nepotvrđeni proizvodi: Universal Batch Export i GrabCAD Sheet Metal to DXF nisu u glavnoj matrici jer nema dovoljno zvaničnih podataka; ostaju izvori za sledeću iteraciju.

**KRAJ IZVEŠTAJA**

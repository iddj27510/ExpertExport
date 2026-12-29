# Expert Export — Feedback Attachments Specification

**Cilj:** feedback za bug, report, pohvalu, napomenu, predlog, zahtev i ostalo, sa bezbednim dodavanjem slika i screenshotova.

> **Implementation status (2026-12-15):** source implementation applied; unit, build, Feedback UI Automation/privacy and Inventor 2027 runtime verification passed. Full compatibility matrix and MSI lifecycle remain pending.

## 1. UI tok

1. Korisnik otvori **Feedback**.
2. Izabere kategoriju.
3. Popuni naslov i opis.
4. Opciono daje korake, očekivani/stvarni rezultat i ozbiljnost.
5. Doda slike klikom, drag & dropom, pasteom ili Capture Screenshot dugmetom.
6. Vidi thumbnail, ime, veličinu i uklanja pojedinačan prilog.
7. Opciono uključi diagnostics.
8. Vidi **Privacy Preview** tačno onoga što će biti u paketu.
9. Potvrdi da sme da kreira lokalni feedback ZIP.
10. ZIP se otvara u Exploreru i korisnik sam prikači email.

Nema automatskog upload-a.

## 2. Kategorije

- Bug
- Crash
- Problem / Report
- Pohvala
- Napomena / Komentar
- Predlog
- Zahtev za funkciju
- Ostalo

## 3. Polja

- Category
- Subject
- Description
- StepsToReproduce
- ExpectedBehavior
- ActualBehavior
- Severity: Low / Medium / High / Critical
- OptionalEmail
- OptionalContactConsent
- IncludeDiagnostics
- PrivacyConsent

## 4. Attachment pravila

- Maksimalno 5 fajlova.
- Dozvoljeni: PNG, JPG, JPEG, BMP.
- Maksimalno 10 MB po fajlu.
- Maksimalno 25 MB ukupno.
- Downscale na maksimalno 2560 px po stranici.
- Re-encode za uklanjanje EXIF/GPS metadata.
- Neutralna imena u ZIP-u: `image-001.png`, `image-002.png`.
- Originalna imena i putanje se ne čuvaju.
- Zabranjeni su modeli, DXF i executables u attachment setu.
- Preview pre kreiranja ZIP-a.
- Jasno upozorenje da screenshot može sadržati poverljive podatke.

## 5. ZIP struktura

```text
feedback.txt
manifest.json
environment.txt
diagnostics/...
images/image-001.png
images/image-002.png
SHA256SUMS.txt
```

`feedback.txt` sadrži sve detalje. Email body je kratak da se izbegne `mailto` URL limit.

## 6. Privacy

- Local-only do kreiranja ZIP-a.
- ZIP se kreira u `%TEMP%\ExpertExport\Feedback\`.
- Korisnik bira da li čuva ili briše draft.
- Draft se čuva najviše 7 dana.
- Nema telemetry upload-a.
- Diagnostics je opcion i prolazi kroz postojeći Support Bundle preview.
- History baza se ne uključuje automatski.
- Ako se history ikada uključi, mora postojati posebna dozvola i preview.

## 7. Bezbednost

- Validacija ekstenzije i magic bytes.
- Odbacivanje path traversal naziva.
- Sprečavanje ZIP slip pri ekstrakciji.
- Hash svakog priloga.
- Bez izvršavanja sadržaja priloga.
- Ograničena dekompresija i veličina ZIP-a.
- Sigurnosno imenovanje privremenih fajlova.
- Cancel i cleanup pri grešci.

## 8. Pristupačnost

- AutomationProperties za sva polja i dugmad.
- Keyboard navigacija.
- Screen reader opisi za attachment listu.
- High contrast.
- 150%/200% DPI.
- Lokalizacija svih stringova.

## 9. Test plan

- [ ] Dozvoljeni tipovi fajlova.
- [ ] Zabranjeni tipovi fajlova.
- [ ] Prekoračenje 5 fajlova.
- [ ] Prekoračenje 10 MB po fajlu.
- [ ] Prekoračenje 25 MB ukupno.
- [ ] Corrupt image.
- [ ] Duplicate imena.
- [ ] Path traversal naziv.
- [ ] ZIP slip zaštita.
- [ ] EXIF/GPS uklanjanje.
- [ ] Paste bez slike.
- [ ] Drag & drop više fajlova.
- [ ] Cancel tokom kreiranja.
- [ ] Neuspeh upisa u temp.
- [ ] Privacy Preview ne sadrži originalne putanje.
- [ ] Diagnostics ne sadrži history bazu.
- [ ] Screen reader i keyboard tok.
- [ ] High contrast i DPI.
- [ ] Lokalizacija.

## 10. Predloženi rezultat

Ova funkcija značajno poboljšava Marketplace spremnost jer omogućava jasnije bug reportove bez automatskog prikupljanja poverljivih podataka.


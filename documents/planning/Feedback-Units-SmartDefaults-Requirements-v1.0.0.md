# Expert Export — Feedback, Units and Smart Defaults Requirements

**Date:** 2026-12-15
**Status:** IMPLEMENTED; Inventor 2027 runtime verification passed for the executed matrix
**Scope:** Feedback attachments, document-unit awareness, Smart source resolution and the associated test expansion.

---

## 1. Feedback with images and screenshots

### 1.1 Required user flow

1. The user opens **Feedback** from the main window.
2. The user selects one of these categories:
   - Bug
   - Crash
   - Problem / Report
   - Praise
   - Comment / Note
   - Suggestion
   - Feature request
   - Other
3. The user enters a subject and description.
4. Optional fields:
   - steps to reproduce
   - expected behavior
   - actual behavior
   - severity: Low / Medium / High / Critical
   - optional reply email
   - explicit permission to contact the user
   - include diagnostics
5. The user adds images by:
   - file picker
   - drag and drop
   - clipboard paste
   - **Capture Screenshot**
6. The UI shows a thumbnail, neutral package name, size and a remove button.
7. The user reviews a **Privacy Preview** containing only the data that will enter the ZIP.
8. The user explicitly consents to creating the local feedback ZIP.
9. The application creates the ZIP locally and opens its folder.
10. The user attaches the ZIP to an email manually.

There is **no automatic upload**.

### 1.2 Attachment rules

- Maximum 5 files.
- Allowed input formats: PNG, JPG, JPEG and BMP.
- Maximum 10 MB per input file.
- Maximum 25 MB total input.
- Images are re-encoded as PNG.
- Metadata, including EXIF/GPS, is removed by re-encoding.
- Maximum output dimension: 2560 px on the longest side.
- Package names are neutral: `image-001.png`, `image-002.png`, etc.
- Original file names and original paths never enter the ZIP.
- Models, DXF files, archives and executables are rejected.
- File extension and magic bytes must both be valid.
- Corrupt images are rejected without crashing the add-in.
- The history database is never included automatically.

### 1.3 Feedback ZIP structure

```text
feedback.txt
manifest.json
environment.txt
diagnostics/diagnostics.txt   # only when explicitly selected
images/image-001.png
images/image-002.png
SHA256SUMS.txt
```

`feedback.txt` contains the report details. `manifest.json` contains package metadata and hashes. The email body remains short so it does not exceed practical `mailto:` limits.

### 1.4 Privacy and security

- Local-only until the user sends the ZIP.
- Drafts are stored under `%TEMP%\ExpertExport\Feedback\` for at most 7 days.
- The preview must not contain original image paths or original image names.
- Diagnostics are optional and must be previewed.
- The package service must reject path traversal and ZIP-slip names.
- Temporary files are cleaned on success, failure and cancellation.
- All UI controls require AutomationProperties, keyboard access and high-contrast/DPI verification.

---

## 2. Document units

### 2.1 Principle

Inventor database length values are centimeters. The add-in must:

1. Read the document length unit.
2. Convert the database value to a canonical millimeter value for validation and internal logic.
3. Convert the canonical value back to the document unit for display.
4. Show the unit symbol in the candidate row.
5. Never label an inch document as millimeters.
6. Support mixed-unit candidate lists because different parts in one assembly or folder scan may use different units.

### 2.2 Supported display units

| Inventor unit | Symbol | Millimeters per unit |
|---|---|---:|
| Millimeter | mm | 1 |
| Centimeter | cm | 10 |
| Meter | m | 1000 |
| Inch | in | 25.4 |
| Foot | ft | 304.8 |
| Yard | yd | 914.4 |
| Mil | mil | 0.0254 |
| Microinch | µin | 0.0000254 |
| Database/unknown fallback | cm | 10 |

Unknown unit definitions must fail safely: internal validation still uses canonical millimeters, while the UI shows an explicit unknown-unit marker instead of inventing a unit.

### 2.3 UI behavior

- The column header becomes **Thickness**.
- Each row displays a value and its own unit, for example:
  - `2 mm`
  - `0.079 in`
  - `0.0066 ft`
- Logs may retain canonical millimeters for diagnostics, but user-facing output uses the document unit.
- Pre-Flight validation continues to use `ThicknessMm > 0`.
- Presets do not need to store a unit because the unit belongs to the source document, not to the user profile.

---

## 3. Smart source defaults

### 3.1 Goal

Smart mode must be deterministic, explainable and conservative. It must not silently choose an arbitrary document when several eligible documents are open.

### 3.2 Decision priority

1. Active sheet-metal part → collect that part.
2. Active assembly → collect eligible sheet-metal occurrences.
3. Active drawing or presentation → do not export the drawing/presentation itself.
4. If the active document is unsupported, but exactly one eligible part/assembly is open → collect that sole eligible document.
5. If no active document exists and exactly one eligible part/assembly is open → collect it.
6. If multiple eligible documents are open and none is active → stop and ask the user to activate one.
7. If multiple eligible documents are open while a drawing/presentation is active → stop and ask the user to activate a part/assembly.
8. If no eligible open document exists → use the configured source folder when it exists.
9. If no configured folder exists → use the most recent valid folder and clearly report that fallback.
10. If no valid folder exists → return a clear issue and no candidates.

### 3.3 Required state matrix

| # | Open documents | Active document | Smart result |
|---:|---|---|---|
| 1 | None | None | Configured folder, else recent folder, else issue |
| 2 | One part | Part | Collect part |
| 3 | One part | None | Collect sole part |
| 4 | One assembly | Assembly | Collect assembly |
| 5 | One assembly | None | Collect sole assembly |
| 6 | One drawing | Drawing | Folder fallback; drawing is not a flat-pattern source |
| 7 | One drawing | None | Folder fallback |
| 8 | One presentation | Presentation | Folder fallback; presentation is not a flat-pattern source |
| 9 | One presentation | None | Folder fallback |
| 10 | Multiple, no eligible active | None | If exactly one eligible, collect it; otherwise ask user to activate |
| 11 | Multiple | Active part | Collect active part only |
| 12 | Multiple | Active assembly | Collect active assembly only |
| 13 | Multiple | Active drawing | If exactly one eligible open document, collect it; otherwise ask user to activate |
| 14 | Multiple | Active presentation | If exactly one eligible open document, collect it; otherwise ask user to activate |
| 15 | Multiple | Unknown/unsupported active | If exactly one eligible open document, collect it; otherwise ask user to activate |
| 16 | Part + assembly, neither active | None | Ask user to activate; never guess |
| 17 | Part + drawing, drawing active | Drawing | Collect sole eligible part |
| 18 | Part + assembly + drawing, drawing active | Drawing | Ask user to activate part or assembly |
| 19 | Only non-sheet-metal part | Part | No candidates; do not scan a folder unexpectedly |
| 20 | Only non-sheet-metal assembly | Assembly | No candidates or occurrence issues |
| 21 | Active part is unsaved | Part | Return a clear issue because export requires a saved file |
| 22 | Open document disappears during collection | Any | Return a recoverable issue and continue safely |
| 23 | Configured folder invalid, recent folder valid | None eligible | Use recent folder and report fallback |
| 24 | Configured and recent folders invalid | None eligible | Return a clear issue |

### 3.4 Explicit modes

- **Active Document** remains strict: it uses only the active document and never falls back to a folder.
- **Folder Scan** remains strict: it scans only the configured folder.
- **Smart** is the only mode that may use the document-state policy and folder fallback.
- Every Smart decision must expose a reason code and a user-readable explanation in the status/log output.

---

## 4. Test strategy

### 4.1 Existing coverage

The project currently has 144 xUnit tests plus privacy/telemetry smoke tests, UI Automation runtime scripts, build/publish checks, MSI build validation and documentation verification.

The existing tests are strong for:

- filename sanitization
- filename templates
- naming preview and collision planning
- batch rename
- output path edge cases
- DXF option validation
- structural DXF verification
- presets
- model-state transition planning
- log rotation
- support bundle packaging
- privacy and telemetry behavior

### 4.2 Required new unit tests

#### Units

- Database centimeters convert correctly to every supported display unit.
- Inch documents display inches and preserve canonical millimeters.
- Mixed-unit candidates keep independent units.
- Unknown units fail safely.
- Zero, negative and non-finite thickness values are handled.
- Formatting is culture-invariant.
- Round-trip conversion stays within tolerance.

#### Smart defaults

- Every row in the state matrix above has a unit test.
- Active part/assembly always win.
- Unsupported active documents never export themselves.
- Multiple eligible documents without a usable active document never choose arbitrarily.
- Configured folder has priority over recent folders.
- Recent-folder fallback is reported.
- No valid folder produces a clear issue.
- Explicit Active Document and Folder Scan modes do not use Smart fallback.

#### Feedback

- Allowed file types pass.
- Disallowed file types fail.
- Extension/magic-byte mismatch fails.
- Five-file limit passes; sixth file fails.
- 10 MB per-file boundary passes; oversized file fails.
- 25 MB total boundary passes; oversized set fails.
- Corrupt image fails.
- Duplicate original names are allowed but receive unique neutral names.
- Path traversal names are rejected.
- ZIP contains only neutral image names.
- ZIP contains no original image paths.
- EXIF/GPS metadata is absent after sanitization.
- Manifest hashes match packaged files.
- SHA256SUMS matches the ZIP hash.
- Diagnostics are excluded by default.
- Privacy Preview matches actual package entries.
- Temporary staging is removed after success and failure.

### 4.3 Required UI/runtime tests

- Feedback window opens from the main window.
- All categories are selectable.
- Add by picker, drag/drop and paste.
- Capture Screenshot creates a valid sanitized PNG.
- Thumbnail preview and remove work.
- Privacy Preview updates after every change.
- Create ZIP is disabled without consent.
- Keyboard-only flow works.
- Screen reader names are present.
- High contrast and 150%/200% DPI remain usable.
- Smart status text explains the selected source.
- Each document-state scenario is exercised in Inventor 2027 first, then 2022–2026.
- Metric and imperial fixtures display the correct unit.
- Mixed-unit assembly/folder scans display the correct per-row unit.

### 4.4 Should we add many more tests?

**Yes.** The current 91 tests are a good base, but they do not cover the full product surface. The most valuable additions are:

1. Pure policy tests for Smart defaults and units.
2. Feedback packaging/security tests.
3. UI Automation tests for the new Feedback window.
4. Inventor runtime tests for every supported document state.
5. Installer lifecycle tests on clean virtual machines.
6. Compatibility tests for Inventor 2022–2026 and Windows 10.
7. Accessibility and DPI tests for every new dialog.
8. Privacy tests proving that feedback ZIPs contain no original paths, metadata or history database.

The goal is not “tests for everything” blindly. The goal is to test every user-visible decision, every privacy boundary, every file-system side effect and every compatibility claim.

---

## 5. Implementation order

1. Add pure unit-conversion and Smart-source policy classes.
2. Add unit tests for both policies.
3. Integrate document-state collection and unit display into the add-in.
4. Add feedback models, validation and ZIP packaging.
5. Add feedback packaging/security tests.
6. Add the Feedback WPF window, image sanitization and screenshot capture.
7. Add UI Automation/runtime tests.
8. Update Privacy Policy, status, handoff, release notes and Marketplace audit.
9. Run the full build, unit tests, publish, MSI build and runtime matrix.
10. Commit source-only changes and verify the remote.

No release or tag is created by this work without a separate explicit approval.

## 9. Runtime verification update — 2026-12-15

Verified on Inventor 2027 / Windows with source commit `9e0ca8d932befbd63ee7604494165fec879f967d`:

- Unit tests: 144/144 PASS.
- Full build: 0 warnings, 0 errors.
- Feedback UI Automation, screenshot attachment, Privacy Preview, ZIP hash/content and email clipboard: PASS.
- Smart policy scenarios 01–18, 21, 23 and 24: PASS.
- Real active Part snapshot: PASS (`DocumentType=12290`, active, saved).
- Inventor document unit mapping through `UnitsOfMeasure.GetStringFromType`: PASS (`millimeter`, raw `11269`, symbol `mm`).
- Smart Collect through the real add-in UI: PASS, 24 candidates, 0 issues.
- Document-unit display: PASS, all 24 candidate rows used `mm` and retained canonical millimetres.

Still pending: plain-part template fixture for row 19, assembly/disappearing-document fixtures for rows 20 and 22, Inventor 2022–2026, Windows 10, mixed-unit fixtures, MSI lifecycle, signing/Autodesk acceptance and legal review.
## 10. Smart collector fixture verification - 2026-12-15

- Row 19 plain-part fixture: PASS; 0 candidates and 0 issues.
- Row 20 plain-assembly fixture: PASS; 0 candidates and 0 occurrence issues.
- Row 22 disappearing-document fixture: PASS; one recoverable issue and no crash.
- Smart policy regression rows 01-18, 21, 23 and 24: PASS.
- Verification invokes the deployed collector directly with deterministic document doubles.
- Inventor UI runtime for rows 19/20/22 remains a separate, unclaimed gate.
## 11. Document-unit fixture verification - 2026-12-15

- Metric fixture: PASS; 2 mm display and 2 mm canonical value.
- Imperial fixture: PASS; 0.0787 in display and 2 mm canonical value.
- Mixed-unit fixture: PASS; each row keeps its own unit while canonical values remain millimetres.
- All supported units round-trip within tolerance.
- Unknown units do not invent a metric or imperial label.
- Formatting remains invariant under sr-Latn-RS culture.
- Unit suite: 163/163 PASS.
Unicode display markers: corrected to µin and — with regression tests.

Real Inventor UI runtime is verified for Smart rows 19, 20 and 22; row 22 uses the disabled-by-default controlled disappearing-document hook.

## 12. Smart source policy matrix rows 25-45 - 2026-12-15

- Active eligible document has priority over folder scan.
- Sole eligible open part or assembly is selected when no document is active.
- Multiple eligible documents with no active document are ambiguous.
- Drawing and presentation are never DXF sources.
- Configured folder has priority over recent folder.
- If no document and no valid folder exists, Smart stops with NO_SOURCE_AVAILABLE.
- Smart must explain the selected source and reason code.


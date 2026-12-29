# Expert Export — Local UX and Automation Recommendations

Updated: 2026-12-16
Status: IMPLEMENTATION PACKAGE — NOT A RUNTIME PASS CLAIM
Scope: local feedback capture, unit explainability, Smart preview, advanced export scope filters, output layout and dry-run diff.

## 1. Feedback capture

Implemented by this package:

- Primary screen capture.
- Active window capture.
- Drag-select region capture.
- Capture from additional monitors.
- Existing file picker, drag & drop and clipboard paste remain available.
- Create ZIP & Open Email action.
- Existing image sanitization, neutral names, Privacy Preview and local-only packaging remain unchanged.

Not implemented by this package:

- Direct cloud upload. A support backend, retention policy, abuse controls, privacy notice and explicit consent design are required first.
- Automatic email attachment. `mailto:` cannot portably attach files; the ZIP is created locally and selected in Explorer.

## 2. Unit explainability

Implemented by this package:

- Candidate rows continue to display the source document unit.
- Thickness tooltip also shows the canonical millimetre value.
- Mixed-unit candidate lists remain supported.

Not implemented by this package:

- DXF/STEP output-unit override. Current exporters continue to use Inventor's document/export behavior. A separate output-unit policy and format-specific tests are required before changing exported geometry units.

## 3. Smart preview

Implemented by this package:

- Visible Smart preview summary with reason code, source mode, candidate count and issue count.
- Explicit scope preview summary.
- Existing deterministic Smart policy and conservative ambiguity handling remain unchanged.

Not implemented by this package:

- A new one-click Remember Smart Choice action. Source mode and folders are already persisted; a separate remembered-source workflow needs product approval.

## 4. Export scope

Implemented by this package:

- Exclude external references filter.
- Changed-after date filter.
- Exact occurrence-path filter.
- Existing ActiveDocument, ActiveAssemblyTree, OpenDocuments, SelectedDocuments, Folder and FolderAssemblyTrees scopes remain available.

Not implemented by this package:

- Vault workspace/project resolution. Requires Vault API design, credentials and separate runtime evidence.
- Reliable library/purchased-part filtering. Requires authoritative Inventor library-path resolution; path guessing is intentionally avoided.
- occurrence selection directly from the graphics view. The exact occurrence-path filter is available now.

## 5. Output layout and dry-run diff

Implemented by this package:

- Flat output layout.
- Mirror source folders layout.
- Per-assembly output folder layout.
- Naming Preview diff labels: NEW, UNCHANGED and SOURCE_NEWER.
- Diff counts in the naming preview summary.

Limits:

- The diff is timestamp-based and does not prove byte-for-byte geometric equivalence.
- Mirror layout falls back to the output root when a referenced file is outside the configured scope root.
- Per-assembly layout uses the direct parent assembly name and falls back to flat output when no parent assembly is available.

## 6. Verification boundary

This package must be run on the Windows/Inventor development machine. It creates a backup, applies source changes, runs unit tests, builds the add-in and runs documentation verification.

A successful script run is not a substitute for:

- Inventor 2022–2026 and Windows 10 runtime evidence;
- manual DPI 150%/200%, High Contrast and screen-reader sign-off;
- final full release-candidate QA;
- production signing, legal approval and Autodesk submission approval.

`V1_RELEASE_READY` remains FALSE until all release gates are closed with evidence. No tag, GitHub release or Autodesk submission is created by this package.

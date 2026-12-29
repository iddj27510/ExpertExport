# Expert Export — Consistency Standard v1.0

**Status:** Proposed engineering standard
**Applies to:** source code, UI, resources, tests, scripts, installers, documentation, release process
**Rule:** One concept, one source of truth, one implementation path, one verification method.

---

## 1. Purpose

Consistency means that the same product concept is represented the same way everywhere:

- same name,
- same value,
- same behavior,
- same visual treatment,
- same error handling,
- same logging,
- same localization,
- same version,
- same release evidence.

Consistency does not mean copying the same value into many files. It means defining it once and referencing it everywhere.

---

## 2. Non-negotiable principles

1. **Single source of truth**
   - Product name, version, URLs, supported Inventor versions, limits, defaults and feature flags must have one authoritative definition.

2. **No magic values**
   - Numbers, strings, Booleans, paths, timeouts, sizes, colors and URLs must not be scattered as literals.

3. **No duplicated logic**
   - If the same rule exists twice, it must be extracted into one tested implementation.

4. **English code and comments**
   - Code, identifiers, comments, log messages, exception messages and documentation are English.
   - User-facing strings live in localization resources.

5. **Native Inventor behavior first**
   - Prefer Inventor/native WPF theme resources and system colors over hardcoded RGB values.
   - Match Inventor interaction patterns, not only screenshots.

6. **Explicit contracts**
   - Public methods, settings schemas, local diagnostic events, error codes and file formats have explicit contracts.

7. **Automated enforcement**
   - A rule that is not checked by build, tests, analyzers or review checklists will drift.

8. **Backward compatibility**
   - Settings, presets, queue files, local diagnostic schemas and public behavior must define migration and compatibility rules.

---

## 3. Product identity and constants

### Must be centralized

- Product name: `Expert Export`
- Product ID and add-in IDs
- Current version and assembly version
- Product URL and support URL
- Publisher identity
- Default settings schema version
- Supported Inventor versions
- Target frameworks
- File extensions
- Default timeout values
- Export limits
- Queue limits
- Retry counts
- Local diagnostic event names
- Error codes
- Log source names

### Recommended locations

- `ProductConstants.cs`
- `ProductInfo.cs`
- `SupportedVersions.json`
- `ErrorCodes.cs`
- `FeatureFlags.cs`
- `installer/_version.ps1`
- `documents/Release-Info.txt` as generated/verified release metadata

### Rule

No project may define its own independent copy of a product-wide constant.

---

## 4. Versions and release identity

The following must always agree:

- `Directory.Build.props` or project version properties
- `AddInDefinition.Version`
- installer version
- assembly/file version
- release notes
- README status
- documentation status
- GitHub tag
- GitHub release assets
- build evidence
- installer evidence

### Required checks

- All release DLLs report the current source version from `installer/_version.ps1`.
- Manifests reference `InventorExport.MainAddIn.dll`.
- Installer icon references the same assembly.
- Release tag points to the expected commit.
- Published asset hashes match local evidence.
- Historical releases remain immutable.

---

## 5. Naming conventions

### Code

- PascalCase: classes, methods, properties, public constants
- camelCase: local variables, parameters
- `_camelCase`: private fields where the project convention uses them
- `I` prefix: interfaces
- `Async` suffix: asynchronous methods
- `On` prefix: event-like methods where appropriate
- Singular names for single objects; plural for collections

### Files and folders

- One primary concept per file.
- Folder names match namespace/layer.
- No abbreviations unless they are domain-standard.
- No dates in active source filenames unless the file is explicitly historical evidence.
- Operational scripts use timestamps.

### UI text keys

- `Section_Control_Action`
- Example: `Settings_QuickExport_ButtonRun`

### Tests

- `MethodName_StateUnderTest_ExpectedBehavior`
- Test names describe behavior, not implementation details.

---

## 6. Project structure and dependency direction

Recommended layers:

```text
MainAddIn
  -> UI / presentation
  -> application services
  -> engines
  -> core contracts
```

Rules:

- MainAddIn orchestrates; it does not contain all business logic.
- UI does not directly access Inventor automation where a service abstraction exists.
- Engines do not depend on WPF.
- Core does not depend on UI, installer or Inventor host.
- Contracts live in a stable core/contracts project.
- No circular project references.
- No business logic duplicated in CLI, add-in and tests.

---

## 7. UI consistency and Inventor fidelity

### Centralize all visual values

Use design tokens/resources for:

- background colors,
- foreground colors,
- border colors,
- accent/selection colors,
- disabled colors,
- error/warning/success colors,
- font family,
- font size,
- font weight,
- line height,
- control height,
- padding,
- margin,
- corner radius,
- border thickness,
- icon size,
- ribbon button size,
- dialog width/height,
- spacing scale.

### Inventor theme strategy

1. Prefer native Inventor/WPF theme resources when available.
2. Use system colors for light/dark/high-contrast behavior.
3. Define Expert Export tokens that map to Inventor-like values.
4. Keep one theme adapter layer.
5. Do not scatter RGB values through XAML or C#.
6. Do not claim pixel-perfect parity with private Inventor internals.
7. Validate visually across Inventor versions, DPI 150%/200%, light/dark and High Contrast.

### Interaction consistency

Match Inventor for:

- ribbon grouping and ordering,
- dialog button order,
- OK/Cancel behavior,
- progress reporting,
- cancellation behavior,
- validation messages,
- tooltip style,
- error presentation,
- selection and focus behavior,
- keyboard navigation,
- default/enter/escape handling.

### Rule

“Exactly like Inventor” means consistent behavior and theme mapping, not hardcoded screenshot colors.

---

## 8. Hardcoding policy

### Forbidden

- Hardcoded user-facing text.
- Hardcoded colors, sizes, margins and fonts in controls.
- Hardcoded paths.
- Hardcoded URLs.
- Hardcoded timeouts and retry counts.
- Hardcoded Booleans that control product behavior.
- Hardcoded Inventor version numbers.
- Hardcoded file extensions.
- Hardcoded local diagnostic event names.
- Hardcoded error codes.
- Hardcoded settings keys.

### Allowed exceptions

- Trivial local implementation constants with no product meaning.
- Test fixtures.
- Numerical math constants where semantically universal.
- Short-lived prototypes, never merged without cleanup.

### Enforcement

- Roslyn analyzers where practical.
- XAML resource checks.
- Static scripts for forbidden literals.
- Code review checklist.
- Automated UI token audit.

---

## 9. Localization and comments

### Code language

- All code, comments, XML documentation, log messages and exception text: English.
- No Serbian/English mixed comments.
- No user-facing strings in C# or XAML literals.

### Localization

- `.resx` or equivalent resource files.
- Stable resource keys.
- No string concatenation that breaks translation.
- Pluralization and culture formatting handled correctly.
- Fallback language defined.
- Pseudo-localization test recommended.

### Translation code

Translation-specific code may contain target-language text. All other code remains English.

---

## 10. Errors, results and logging

### One result model

Use a consistent result/error abstraction:

- success,
- validation failure,
- user cancellation,
- expected business failure,
- unexpected technical failure.

### Required error properties

- stable error code,
- user-safe localized message,
- technical log message,
- inner exception where appropriate,
- remediation hint where useful,
- correlation/session ID where appropriate.

### Logging rules

- Structured logging.
- Stable event names.
- No duplicate logging at multiple layers.
- No PII, full local paths or document content unless explicitly approved.
- English log text.
- Consistent severity levels.
- Consistent cancellation logging.

---

## 11. Settings, presets and data contracts

- One settings schema.
- Explicit schema version.
- Defaults defined once.
- Validation centralized.
- Migration path documented.
- Corrupt-file backup behavior consistent.
- Local and Roaming settings behavior intentional and documented.
- Presets and queue files use versioned contracts.
- Unknown future fields handled safely.
- JSON property naming consistent.
- Date/time and number formats culture-independent on disk.

---

## 12. Async, cancellation and resources

- One cancellation model.
- No `async void` except event boundaries.
- No blocking `.Result`/`.Wait()` on UI thread.
- Deterministic cancellation for batch operations.
- Consistent progress reporting.
- Consistent timeout policy.
- `IDisposable` implemented correctly.
- File streams, database connections and Inventor objects released consistently.
- No swallowed exceptions.
- No fire-and-forget tasks without supervision.

---

## 13. Security, privacy and local-only policy

- No secrets in source.
- Anonymous aggregate telemetry may exist in memory; network delivery is disabled.
- FREE requires no account, activation or licence; Paid uses an offline machine-bound licence.
- Feature flags centralized.
- FREE behavior is unlimited and consistent across UI and engines; Paid premium features use offline entitlement.
- Offline behavior documented.
- No network dependency for core export.
- Third-party notices and SBOM maintained.

---

## 14. File, path and naming behavior

- Path handling uses one utility layer.
- Case sensitivity rules documented.
- Invalid filename characters handled consistently.
- Long-path behavior defined.
- Overwrite behavior consistent.
- Temporary file cleanup consistent.
- Atomic write behavior for settings/queue files.
- Output filename rules centralized.
- Extension mapping centralized.
- No duplicated sanitization logic.

---

## 15. Testing consistency

### Test layers

- unit tests for pure logic,
- contract tests for settings/local diagnostics,
- UI automation for critical workflows,
- runtime smoke for Inventor integration,
- installer lifecycle tests,
- visual/DPI/theme tests,
- accessibility tests.

### Rules

- Same test naming convention.
- Same assertion style.
- No production-only branches without tests.
- No duplicated test fixtures when shared fixtures are clearer.
- Golden files versioned.
- Runtime evidence tied to source commit.
- Tests do not depend on machine-specific paths.
- Test data separated from production data.

---

## 16. Build, installer and release consistency

- Same version source for all projects.
- Same manifest assembly name.
- Same icon and product identity.
- Same installer behavior for MSI and EXE.
- Settings preserved through upgrade/repair/uninstall.
- Silent install flags documented.
- Exit codes verified.
- Unsigned status disclosed.
- Asset hashes recorded.
- Release notes match shipped behavior.
- No release without lifecycle evidence.

---

## 17. Documentation consistency

- README current state matches actual release.
- Status documents match release state.
- Release notes match assets.
- Known issues match verified limitations.
- Compatibility matrix distinguishes build target from runtime proof.
- Handover documents identify exact commit and evidence.
- Historical documents remain immutable.
- Active documentation has one canonical location and generated mirrors.

---

## 18. Automation gates

Recommended CI/static gates:

1. Version consistency.
2. Manifest/assembly consistency.
3. No hardcoded user-facing strings.
4. No hardcoded colors outside token files.
5. No duplicate product constants.
6. No circular dependencies.
7. No `async void`.
8. No swallowed exceptions.
9. No secrets.
10. No PII in local diagnostic contracts.
11. Settings schema validation.
12. Local diagnostic schema validation.
13. Documentation verification.
14. Installer lifecycle verification.
15. Release asset hash verification.
16. UI token audit.
17. Localization key audit.
18. Accessibility smoke.

---

## 19. Definition of Done

A change is done only when:

- the concept has one source of truth;
- no magic value or duplicated logic was introduced;
- code and comments are English;
- user-facing text is localized;
- UI uses tokens/native theme resources;
- error handling and logging follow the standard;
- settings/data migration is considered;
- cancellation and resource disposal are correct;
- tests cover the behavior;
- documentation is updated;
- version/release evidence is updated when relevant;
- no historical release was modified;
- static gates pass.

---

## 20. Consistency scorecard

| Area | Question |
|---|---|
| Identity | Is the product name/version/URL defined once? |
| UI tokens | Are all colors/fonts/sizes centralized? |
| Inventor fidelity | Does behavior match Inventor, not only colors? |
| Localization | Are all user-facing strings resource-based? |
| Code language | Are code/comments/logs English? |
| Magic values | Are numbers/text/Booleans/paths named? |
| Duplication | Is each rule implemented once? |
| Architecture | Are dependencies one-directional? |
| Errors | Is there one result/error model? |
| Settings | Is schema versioned and migrated? |
| Async | Is cancellation deterministic? |
| Resources | Are disposable objects released? |
| Privacy | Is telemetry anonymous, in-memory only and network delivery disabled? |
| Licensing | Is FREE unlimited and licence-free, while Paid uses offline machine-bound entitlement? |
| Tests | Is behavior covered and evidence tied to commit? |
| Installer | Do MSI/EXE behave consistently? |
| Release | Do tag, notes, assets and hashes agree? |
| Docs | Does documentation match reality? |
| Automation | Are rules enforced by gates? |

---

## 21. Recommended new repository artifacts

- `docs/engineering/CONSISTENCY-STANDARD.md`
- `docs/engineering/ARCHITECTURE.md`
- `docs/engineering/NAMING-CONVENTIONS.md`
- `docs/engineering/ERROR-CODES.md`
- `docs/engineering/SETTINGS-SCHEMA.md`
- `documents/engineering/CONSISTENCY-STANDARD.md`
- `docs/engineering/UI-TOKENS.md`
- `docs/engineering/LOCALIZATION.md`
- `docs/engineering/TESTING-STRATEGY.md`
- `src/Common/Core/ProductConstants.cs`
- `src/Common/Core/SupportedVersions.json`
- `src/Common/Core/ErrorCodes.cs`
- `src/Common/Core/FeatureFlags.cs`
- `src/Common/UI/DesignTokens.xaml`
- `src/Common/UI/InventorThemeAdapter.cs`

---

## 22. Final rule

Consistency is not achieved by adding more documentation. It is achieved by:

1. defining each concept once,
2. using it everywhere,
3. testing the contract,
4. automating the check,
5. reviewing every new exception.

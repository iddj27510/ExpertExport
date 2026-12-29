# Architecture Decisions — 2026-12-17

Status: **ACTIVE**

## ADR-001 — One add-in project and assembly

- Canonical project: `src/MainAddIn/InventorExport.MainAddIn.csproj`.
- Canonical assembly: `InventorExport.MainAddIn.dll`.
- Solution, build, publish, deploy, installer and smoke scripts use the same name.
- The legacy `InventorExport.AddIn.csproj` is removed from active source.

## ADR-002 — One persistent queue

- SQLite `AutomationJobStore` is the only persistent job inbox.
- `ExportQueueStore` is a UI facade over SQLite and migrates the legacy JSON queue once.
- Manual queue, Watch folder, schedules, Quick Export and CLI jobs share status, cancellation and recovery semantics.

## ADR-003 — One worker and no idle polling

- `AutomationWorkerService` is the only job processor.
- Same-process submissions raise a work-available event.
- Cross-process database changes wake the worker through `FileSystemWatcher`.
- A short debounce prevents duplicate wakeups.
- The main view model only runs a 30-second schedule check; it does not process jobs.

## ADR-004 — MainViewModel partial files

`MainViewModel` is partial and split by responsibility:

- `MainViewModel.cs` — state, construction and properties.
- `MainViewModel.Lifecycle.cs` — initialization, layout and shutdown.
- `MainViewModel.QueueAndAutomation.cs` — queue, Watch folder and automation.
- `MainViewModel.PresetsAndSettings.cs` — presets, naming and settings.
- `MainViewModel.Export.cs` — collect, export and verify.
- `MainViewModel.HistoryAndInsights.cs` — history and local insights.
- `MainViewModel.SummaryAndUtilities.cs` — summaries, BOM, selection and helpers.

No behaviour change is intended from the split itself.

## ADR-005 — Inventor-native appearance

- Font comes from `Application.GeneralOptions.TextAppearance` and `TextSize`.
- Theme colors come from `Application.ActiveColorScheme`.
- Theme and language names are retained for future automatic switching.
- High Contrast uses Windows system colors instead of Inventor colors.
- Minimum window sizes are DPI-friendly.

## ADR-006 — About and Sys

- About contains classic product, publisher, copyright, host, website and support information.
- Sys is optional and loads asynchronously.
- Report and Colors share one surface with a splitter; there are no tabs or duplicate section titles.
- The report collects colors once per snapshot.
- Sys is local diagnostic data and is not uploaded automatically.

## ADR-007 — Localization

- English is the source and fallback language.
- Translations use `.resx` resources and `ResourceManager`.
- Inventor language selects the resource culture.
- Missing translations fall back to English without changing the current thread culture.

## ADR-008 — Release safety

- Current source version is v0.8.13.
- All existing tags, releases and published assets are immutable.
- Release automation fails if the tag already exists.
- No script may use `--clobber` for published release assets.
- The current runtime is local-first and offline. FREE remains unlimited and licence-free; optional Paid features use a signed machine-bound licence without network activation.

## ADR-017 — Local-only crash/error reporting (#52)

- Crash reports use a fixed allowlist schema with application version, Inventor year, Windows family, broad error category, active operation and at most 12 recent action labels.
- Reports exclude identifiers, paths, names, document content, exception text, stack traces, precise timestamps, email addresses and IP addresses.
- Screenshots are captured only after an explicit user action, re-encoded as PNG, stripped of metadata, dimension-bounded and stored with neutral timestamped names.
- The dialog offers Continue, Copy Report and Close Application. Copying writes only to the local clipboard.
- Reports are stored under `%LOCALAPPDATA%\ExpertExport\crash-reports`.
- No network transport, account or cloud backend is introduced. Send remains disabled until a separate approved $0 design exists.
- Failure containment ensures reporting failures never escape the exception boundary.

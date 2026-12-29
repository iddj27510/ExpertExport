# Task #52 Local Crash/Error Report Evidence

Updated: 2026-12-23T00:16:14Z
Status: COMPLETE; WINDOWS AND INVENTOR 2027 RUNTIME GATES PASS

## Final closure addendum — v0.8.12/v0.8.13

- Task #52 is **COMPLETE**.
- Windows Release build, Engine tests and UI tests: **PASS**.
- Inventor 2027 crash-report runtime: **PASS**.
- Installer contract, previous-version guard, Inno Setup EXE lifecycle and WiX MSI lifecycle: **PASS**.
- Phase 6 source and Inventor 2027 runtime: **PASS**.
- v0.8.12 was published as a GitHub prerelease and remains immutable.
- v0.8.13 retains Task #52 without runtime regression.
- Canonical release evidence: `documents/testing/v0.8.12-Release-Evidence-20261223.md` and `documents/testing/v0.8.13-Release-Evidence-20261223.md`.

The sections below preserve the original implementation audit and intermediate failures. Their historical PENDING statements are superseded by this closure addendum.

Baseline: v0.8.11, commit 38f6da28944dfb1885590c2e5acf3b4f87bc55ac
Baseline backup: /tmp/ExpertExport-baseline
Authoritative edited tree: /workspace/ExpertExport
Disposable Linux build copy: /var/tmp/ExpertExport-build

## Implemented

- Fixed allowlist crash/error schema with strict version validation.
- Bounded tracker with at most 12 recent fixed action labels and one coarse active operation.
- Local-only persistence under `%LOCALAPPDATA%\ExpertExport\crash-reports`.
- UI, background-task and process exception integration with failure containment.
- Localized dialog with Continue, Copy Report, Close Application and optional screenshot actions.
- Screenshot capture is explicit, PNG re-encoded, metadata-stripped, dimension-bounded and saved locally.
- Clipboard receives only sanitized report text and the sanitized optional image.
- No network transport, account, cloud backend or Inventor COM call was added to crash reporting.
- Privacy policy, telemetry privacy analysis, ADR-017, acceptance map and user guide updated.

## Verification

- Linux cross-build, .NET SDK 10.0.405, Release, all solution targets: PASS, 0 warnings, 0 errors.
- CrashReportCoreTests: PASS, 3/3.
- Full Engine suite on Linux: 789 passed, 2 failed, 0 skipped, 791 total.
- The two Engine failures are existing Windows-path assertions running on Linux:
  - `OutputLayoutPlannerTests.PerAssemblyFolderUsesParentAssemblyName`
  - `OutputLayoutPlannerTests.MirrorSourceFoldersPreservesRelativeDirectory`
- UI test assembly compile: PASS.
- UI test execution on Linux: BLOCKED, `Microsoft.WindowsDesktop.App` is unavailable.
- RESX XML parse: PASS.
- Crash-report translation keys in English and Serbian resources: PASS.
- Static crash-report privacy/network scan: PASS, no matches.
- Inventor 2027 runtime exception-dialog flow: PENDING.
- Inventor 2022-2026 runtime compatibility: PENDING, build targets only.
- Installer gates: PENDING.
- Commit, tag, release and installer creation: NOT PERFORMED.

## Windows Apply Correction

- First Windows apply at 20261223_012213 applied all 30 files and created the branch/backup, but the build failed with `MSB1009: Project file does not exist. Switch: ExpertExport.sln`.
- Cause: the apply runner invoked `dotnet build` from its caller working directory instead of the project directory.
- Fix: build and test commands now use absolute solution/project paths. A gate-only runner was added for the already-applied working tree.
- Windows build and test rerun: PENDING.

## Windows UI Test Correction

- Windows gates at 20261223_012345: build PASS, Engine tests PASS, UI tests 101 passed, 2 failed, 4 skipped.
- `BackgroundExceptionWritesPrivacySafeSnapshotToReportSink` expected `BackgroundTask` but received `Ui` because `InvalidOperationException` was always categorized as UI. Categorization is now source-aware.
- `EverySupportedCultureHasCompleteResources` failed because the 20 new crash-report keys existed only in English and Serbian. The keys were added to all 12 other supported cultures.
- Resource parity after correction: 367/367 keys for every supported culture.
- Linux cross-build after corrections: PASS, 0 warnings, 0 errors.
- CrashReportCoreTests after corrections: PASS, 3/3.
- Windows UI test rerun: PENDING.

## Windows Commands

```powershell
dotnet build ExpertExport.sln -c Release -p:EnableWindowsTargeting=true
dotnet test tests/InventorExport.Engines.Tests/InventorExport.Engines.Tests.csproj -c Release --no-build --no-restore
dotnet test tests/InventorExport.UI.Tests/InventorExport.UI.Tests.csproj -c Release --no-build --no-restore
```

## Next Gate

Run the Windows commands, then exercise a controlled UI exception and a background exception in Inventor Pro 2027. Verify the local report contents, screenshot consent and sanitization, Continue, Copy Report and Close Application. Record evidence before any commit, tag, release or installer decision.

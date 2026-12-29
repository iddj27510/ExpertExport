# Group 5 Test Acceptance Map

Updated: 2026-12-23
Status: SUPERSEDED_BY_V1_TEST_ACCEPTANCE_MATRIX
Applies to: historical GRUPA 5 evidence for tasks #49, #51, #52 and #53
Canonical Task 49 gate: `documents/testing/V1-Test-Acceptance-Matrix-v1.0.0.md`

This document is retained as historical evidence. The required V1 gate no longer depends on PowerShell 7 or missing `installer/tests` scripts.

## Purpose

This document maps the #49 acceptance criteria to repository-maintained, development-only tests and to the evidence produced by `scripts/tests/run_group5_tests.ps1`.

Test projects and test drivers are source-only. They must never be included in the installer, published add-in payload or handover runtime.

## Acceptance criteria map

| Acceptance criterion | Implementation | Evidence | Status semantics |
|---|---|---|---|
| Repository-maintained tests | `tests/InventorExport.Engines.Tests`, `tests/InventorExport.UI.Tests`, `installer/tests`, `scripts/tests` | Git-tracked source and runner logs | PASS when present and executable |
| Unit tests | xUnit Engine and UI test projects | `engines/engines.trx`, `ui/ui.trx` | PASS only when failed = 0 and notExecuted = 0 for the requested scope |
| WPF UI tests | UI Automation and WPF tests in `InventorExport.UI.Tests` | `ui/ui.trx` | PASS only when failed = 0 |
| Inventor integration tests | `InventorRuntimeIntegrationTests` with real Inventor COM, document collection and DXF export | UI TRX entries in the `Inventor runtime` collection | PENDING when opt-in is not requested or Inventor/sample prerequisites are unavailable |
| Installer contract tests | `installer/tests/installer_contract_tests.ps1` | `installer-contract.log` | PASS/FAIL |
| Installer lifecycle smoke tests | `installer/tests/installer_smoke_test.ps1` | `installer-smoke.log` and timestamped evidence folder | PASS/FAIL/PENDING |
| MSI lifecycle tests | `installer/tests/msi_lifecycle_test.ps1` | `msi-lifecycle.log`, `Lifecycle.log`, `Summary.json` | PASS/FAIL/PENDING |
| Coverage report | Cobertura output from Engine and UI test runs | `coverage-summary.txt` | PASS when both coverage files are readable |
| PASS/FAIL/PENDING reporting | Unified Group 5 runner | `Group5-Test-Report-*.txt` | PASS only when every requested gate passes; PENDING when no failure exists but a required gate is unavailable |
| No test artifacts in installer/handover runtime | Publish output scan plus installer source scan | `TEST_ARTIFACTS_IN_PUBLISH`, `TEST_ARTIFACTS_IN_INSTALLER_SOURCE` | PASS when no test assemblies, testhost or xUnit artifacts are found |

## Inventor integration opt-in

Real Inventor tests are disabled by default so normal unit-test runs do not launch Autodesk Inventor.

To enable them:

```powershell
$env:EXPERTEXPORT_RUN_INVENTOR_TESTS = '1'
$env:EXPERTEXPORT_INVENTOR_SAMPLE = 'D:\path\to\sheet-metal.ipt'
```

When the environment variable is absent, Inventor is not registered, or the sample file is missing, the tests are skipped and the Group 5 runner reports them as PENDING. A skipped Inventor test is never reported as PASS.

## Unified runner

From the repository root:

```powershell
powershell -NoLogo -NoProfile -ExecutionPolicy Bypass -File scripts/tests/run_group5_tests.ps1 -AllowDirty
```

To request optional gates that exist in the current tree:

```powershell
powershell -NoLogo -NoProfile -ExecutionPolicy Bypass -File scripts/tests/run_group5_tests.ps1 -AllowDirty -RunPerformance -RunLater -RunUiAutomation
```

When installer source scripts are present, request the isolated smoke gate explicitly:

```powershell
powershell -NoLogo -NoProfile -ExecutionPolicy Bypass -File scripts/tests/run_group5_tests.ps1 -AllowDirty -RunInstallerSmoke
```

MSI lifecycle additionally requires elevated Administrator and `-RunMsiLifecycle -MsiMetadataPath <metadata.json>`. Installer gates remain `PENDING_TASK60` when their source scripts are absent.

## Current truth

- The statements below describe historical v0.8.13/Task 50 evidence, not the current Phase 1 Task 49 source.
- Engine and UI unit tests are implemented and have passed on Windows for the v0.8.13 release line.
- Real Inventor integration tests passed 3/3 in the Task 50 full-gate run.
- Installer contract, smoke and MSI lifecycle tests passed in the Task 50 full-gate run.
- Task 49 Phase 1 Windows build/test/coverage are `PASS` (Engine 798/798, UI 123/123); Performance gate is `PASS` (1/1); UIAutomation gate is `PASS` (5/5); Installer contract is `PASS`; Installer Smoke is `PASS`; isolated MSI lifecycle is `PASS`; Inventor/CLI runtime remains `PENDING_PRO_LICENSE`.
- Current Installer Smoke evidence: `D:\www\ExpertExport-Group5Tests-20261223_223246\installer_smoke.log`; isolated test AppId/install root only.
- Current MSI lifecycle evidence: `D:\www\---\ExpertExport-Group5Tests-20261223_224404\msi_lifecycle.log` and `Summary.json`; isolated test ProductCode/install root/registry key only.
- Task 50 startup median is 189.2 ms. The absolute WPF window target remains a documented platform limit; the accepted incremental overhead criterion passed at 49.537 ms.
- Network telemetry delivery remains outside the #49 test scope and remains PENDING.

## Task #51 local logging acceptance

| Acceptance criterion | Implementation | Evidence | Status semantics |
|---|---|---|---|
| Default OFF | `UserSettings.EnableLogging` defaults to false; `LocalLogService` defaults to disabled | `UserSettingsLoggingTests`, `LocalLogServiceTests` | PASS when no file is created while disabled |
| In-memory pre-buffer | Bounded pending and recent queues in `LocalLogService` | `LocalLogServiceTests.DisabledServiceKeepsPrebufferWithoutCreatingFiles`, `PrebufferIsBounded` | PASS when bounded and memory-only while disabled |
| Settings toggle and level | `LoggingControl`, `MainViewModel.Logging`, persisted `EnableLogging` and `LogLevel` | `LoggingControlTests`, `UserSettingsLoggingTests` | PASS when controls exist and settings round-trip |
| Structured entries | Timestamp, level, thread, class, method and message | `LocalLogServiceTests.DailyFileContainsTimestampLevelThreadTypeMethodAndMessage` | PASS when all fields are present |
| Daily local files | `%LOCALAPPDATA%\ExpertExport\logs\ExpertExport-YYYY-MM-DD.log` | `LocalLogServiceTests.EnablingFlushesPrebufferToDailyFile` | PASS when the daily file is created locally |
| Seven-day retention | Date-based pruning restricted to `ExpertExport-*.log` | `LocalLogServiceTests.RetentionKeepsSevenDaysAndDeletesOlderDailyFiles` | PASS when older daily files are deleted and unrelated files remain |
| Failure containment | IO and access failures are swallowed by the logging boundary | `LocalLogServiceTests.InvalidLogDirectoryDoesNotThrow` | PASS when logging failure does not escape |
| No network delivery | No transport or remote endpoint exists in the logging service | Static review and full Group 5 gates | PASS when no network dependency is introduced |

## Task #52 local crash/error reporting acceptance

| Acceptance criterion | Implementation | Evidence | Status semantics |
|---|---|---|---|
| Bounded coarse context | `CrashReportTracker`, `CrashReportSnapshotFactory` | `CrashReportTests` | PASS when only versions, source/category, active operation and at most 12 fixed action labels are captured |
| Privacy filtering | `CrashReportFormatter` strict version allowlist | `CrashReportTests.FormatterSanitizesVersionsAndNeverEmitsSensitiveInput` | PASS when paths, names, exception text and precise timestamps are absent |
| Optional screenshot | `CrashReportWindow`, `FeedbackImageProcessor` | `CrashReportTests.ScreenshotActionCapturesSanitizesAndSavesOnlyAfterExplicitClick` | PASS only after explicit Add Screenshot action |
| Dialog actions | Continue, Copy Report, Close Application | `CrashReportTests` | PASS when each action is present and test-covered |
| Clipboard-local handoff | `CrashReportWindow.WriteClipboard` | `CrashReportTests.CopyActionWritesOnlyTheSanitizedReport` | PASS when only sanitized text and optional image are copied |
| Failure containment | Exception boundary, dialog and local store boundaries | `CrashReportTests`, `GlobalExceptionHandlerTests` | PASS when clipboard, screenshot, save and close failures do not escape |
| Local persistence | `%LOCALAPPDATA%\ExpertExport\crash-reports` | `CrashReportLocalStore` | PASS when reports and screenshots are stored locally with timestamped neutral names |
| No network delivery | No transport or remote endpoint exists | Static review and full Group 5 gates | PASS when no network dependency is introduced |
| Windows/Inventor runtime | Real Inventor 2027 exception dialog flow | Windows Group 5/runtime evidence | PASS for Inventor 2027 |

## Task #53 optional telemetry acceptance

| Acceptance criterion | Implementation | Evidence | Status semantics |
|---|---|---|---|
| Two anonymous in-memory levels | `TelemetryService`, `TelemetryBatch`, `TelemetryLevel` | `TelemetryServiceTests` | PASS when Disabled collects nothing, Essential contains aggregates only and Detailed adds broad categories |
| Privacy allowlist | `TelemetryPrivacyFilter`, `TelemetryEnvironment` | `TelemetryServiceTests` | PASS when only fixed aggregate fields are serialized and forbidden names are rejected |
| Settings controls | `TelemetryControl`, `MainViewModel.Telemetry`, `UserSettings.TelemetryLevel` | `TelemetryControlTests`, `UserSettingsTelemetryTests` | PASS when levels persist and Off clears collection |
| Crash event source | `GlobalExceptionHandler`, `TelemetryCrashCategoryMapper`, shared `AddInRuntime` telemetry service | `GlobalExceptionHandlerTests`, `TelemetryCrashCategoryMapperTests` | PASS when UI/background/fatal events update the same aggregate exactly once |
| Failure containment | Exception boundary and `TelemetryService.FlushAsync` | `GlobalExceptionHandlerTests`, `TelemetryServiceTests` | PASS when sink/transport failures do not escape |
| Minimum aggregate threshold | `MinimumTransportEventCount` | `TelemetryServiceTests` | PASS when exports and crashes both count toward the threshold |
| No network implementation | `NullTelemetryTransport`; no HTTP/socket/file code in telemetry | Static scan and Windows Task 53 runner | PASS when production default remains unconfigured |
| Legal approval of final Level 1 model | Publisher/legal review | `documents/legal/Telemetry-Privacy-Analysis.md` | PENDING until written approval is recorded |
| Concrete free anonymous receiver/transport | Not selected; no account/backend exists | Task 53 remaining-gates record | PENDING until receiver, retention, DPA and transfer position are approved |
| Windows/Inventor runtime | Real Inventor 2027 crash smoke plus telemetry summary | Windows Task 53 runtime evidence | PASS for Inventor 2027; Inventor 2022-2026 remain PENDING |

Task #53 engineering scope and Inventor 2027 runtime smoke are PASS. The task as a whole remains **PARTIAL_PASS** until legal approval and a concrete approved $0 receiver/transport with retention/DPA/transfer approval are recorded. Inventor 2022-2026 runtime remains PENDING. Network delivery stays disabled.

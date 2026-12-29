# Task #53 — Optional Telemetry Evidence

**Date:** 2026-12-23

**Status:** ENGINEERING AND INVENTOR 2027 RUNTIME PASS; TASK PARTIAL_PASS

**Network delivery:** DISABLED

**Release:** v0.8.13 published prerelease; network delivery remains DISABLED

## Final closure addendum — v0.8.13

- Task #53 engineering: **PASS**.
- Real Inventor 2027 crash smoke and telemetry summary: **PASS**.
- Windows build, Engine/UI tests, Phase 6 source/runtime, installer and release-package gates: **PASS**.
- v0.8.13 tag, GitHub prerelease and remote asset hash verification: **PASS**.
- Network delivery: **DISABLED**.
- Task #53 as a whole remains **PARTIAL_PASS** until legal Level 1 approval, an approved $0 anonymous receiver/transport, and receiver retention/security/DPA/cross-border transfer approval are recorded.
- Canonical release evidence: `documents/testing/v0.8.13-Release-Evidence-20261223.md` and `handover/evidence/v0.8.13/Full-Gates-Report.txt`.

The Linux-only sections below preserve the original engineering audit. Their historical statements about Windows gates not yet being executed are superseded by this closure addendum.

## 1. Scope and audit

Task #53 was audited across the Core telemetry model, privacy filter, Settings UI, persisted user setting, export event source, crash/error boundary, tests and privacy/release documentation.

The pre-existing implementation already provided:

- two anonymous in-memory levels;
- Settings UI and persisted level selection;
- allowlist-based privacy serialization;
- coarse environment values and buckets;
- export event recording;
- a minimum aggregate threshold;
- a default `NullTelemetryTransport`;
- focused telemetry/settings/UI tests.

The audit found one unfinished technical acceptance item: `RecordCrash` existed, but the process-wide exception boundary did not call it. It also found two hardening opportunities: the telemetry service was owned by each `MainViewModel` instead of the add-in runtime, and transport/observer failures were not fully contained.

## 2. Implemented changes

### Crash event source

- `GlobalExceptionHandler` now accepts an optional crash-telemetry sink.
- UI dispatcher, unobserved background-task and fatal AppDomain exception events each record one telemetry crash event.
- Telemetry is recorded before notification/report handling, so a notifier failure cannot duplicate or suppress the event.
- Sink failures are contained and logged as `TELEMETRY_FAILED`.
- `TelemetryCrashCategoryMapper` maps only exception type and the existing coarse operation to `Export`, `Verification`, `Cancelled` or `Other`.
- No exception message, stack trace, path, identifier or timestamp is passed to telemetry.

### Shared runtime ownership

- `AddInRuntime` creates one `TelemetryService` from the persisted user setting and coarse environment.
- The same instance is passed to `MainWindow` / `MainViewModel`.
- Crash events are recorded even when the main window is closed.
- Re-activation updates the process-wide exception boundary sinks instead of retaining the previous runtime instance.
- Add-in shutdown clears the in-memory aggregate and the view model unsubscribes from change notifications.

### Live Settings summary

- `TelemetryService` exposes a contained `Changed` notification.
- `MainViewModel` refreshes the anonymous summary on the UI dispatcher after export, crash, level change or clear.
- Observer failures cannot break export or exception handling.

### Hardening

- Undefined telemetry levels are rejected.
- Undefined formats normalize to `Unknown`.
- `None` and undefined crash categories normalize to `Other`.
- Transport exceptions return `Failed` and retain aggregates.
- Requested cancellation still propagates.
- Crash events count toward the minimum transport batch threshold.

### Documentation

- `documents/legal/Telemetry-Privacy-Analysis.md`: crash source and engineering controls marked PASS; legal and receiver gates remain PENDING.
- `documents/legal/Privacy-Policy.md`: crash-count source and coarse category behavior documented.
- `documents/testing/Group5-Test-Acceptance-Map-20261222.md`: Task #53 acceptance map added.
- `scripts/tests/run_task53_telemetry_tests.ps1`: Windows build/test/static gate runner added.

## 3. Verification performed in the Linux sandbox

### Solution build

Command:

```text
dotnet build ExpertExport.sln -c Release -p:EnableWindowsTargeting=true -p:NuGetPackageRoot=<local-package-cache> --no-restore --nologo
```

Result: **PASS**, 0 errors. All target frameworks compiled, including `net48`, `net8.0-windows` and `net10.0-windows` WPF/MainAddIn projects.

### Focused Engine telemetry tests

Command:

```text
dotnet test tests/InventorExport.Engines.Tests/InventorExport.Engines.Tests.csproj -c Release --no-build --filter "FullyQualifiedName~Telemetry"
```

Result: **PASS — 41/41**, 0 failed, 0 skipped.

Covered behavior includes Disabled/Essential/Detailed levels, privacy serialization, settings persistence, closed-set normalization, minimum batch threshold, null transport, transport failure/cancellation, crash category mapping support, change notifications and observer failure containment.

### Full Engine suite

Result: **798/800 PASS**, 2 failed, 0 skipped. The two failures are the known Linux-only Windows-path assumptions in:

- `OutputLayoutPlannerTests.PerAssemblyFolderUsesParentAssemblyName`
- `OutputLayoutPlannerTests.MirrorSourceFoldersPreservesRelativeDirectory`

They are unrelated to telemetry and are expected to pass on Windows.

### Static network check

A regex scan of `src/Common/Core/Telemetry` for HTTP clients, sockets, URLs, file APIs and stream writers returned **no matches**. Production construction still defaults to `NullTelemetryTransport`.

### Windows-only gates

The following were **not executed** in the Linux sandbox:

- WPF UI test execution;
- real Inventor 2027 crash-smoke runtime verification;
- Windows path-sensitive Engine tests.

They remain mandatory before Task #53 can be described as fully verified.

### Delivery package verification

- Patch round-trip check: **PASS** — applying `ExpertExport-Task-53.patch` to the reconstructed pre-Task-53 baseline reproduces every delivered source/test/document file byte-for-byte.
- PowerShell parser check: **PASS** — `APPLY-TASK-53.ps1` and the Windows telemetry gate runner parse with zero errors.

## 4. Acceptance status

| Item | Status |
|---|---|
| In-memory Level 1 collector | PASS |
| In-memory Level 2 opt-in collector | PASS |
| Settings UI and persisted choice | PASS |
| Privacy allowlist and coarse buckets | PASS |
| Export event source | PASS |
| Crash event source | PASS |
| Shared runtime telemetry instance | PASS |
| Live anonymous summary refresh | PASS |
| Failure containment | PASS |
| Default network transport disabled | PASS |
| Windows/Inventor runtime evidence | PENDING |
| Legal approval of final Level 1 model | PENDING |
| Concrete free anonymous receiver/transport | PENDING |
| Receiver retention/DPA/transfer approval | PENDING |

## 5. External blockers

Task #53 is **not complete** until all of the following are recorded:

1. written publisher/legal approval of the final Level 1 model and revised Privacy Policy;
2. a concrete $0 anonymous receiver/transport with no user/account/machine identifier in the application payload;
3. receiver retention, security, data-processing and cross-border transfer approval;
4. Windows/Inventor runtime evidence showing the crash count updates while network delivery remains disabled.

No account, cloud backend, API key, webhook, paste service or network transport was created or enabled.

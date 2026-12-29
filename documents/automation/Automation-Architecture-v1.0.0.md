# Expert Export Automation Architecture — v1.0.0

Status: implementation baseline for local job automation; runtime and external integration gates remain pending.
Release readiness: V1_RELEASE_READY=FALSE.

## Goals

- Let users submit repeatable export jobs without driving the WPF UI.
- Keep all data and execution local by default.
- Reuse the existing export engine, naming, verification and queue concepts.
- Provide a small, testable contract before adding REST or cloud features.

## Non-goals for this slice

- No cloud service.
- No public network listener.
- No arbitrary PowerShell execution inside the add-in.
- No remote triggering.
- No change to existing Free features.
- No claim of Inventor runtime, VM or accessibility sign-off.

## Components

1. AutomationJobStore
   - SQLite inbox at `%LOCALAPPDATA%\ExpertExport\automation-jobs.db`.
   - Cross-process submit, claim, status, cancel and verification updates.
   - Idempotency key prevents accidental duplicate submission.
2. Automation CLI
   - `submit`, `status`, `list`, `cancel`, `verify`.
   - Framework-dependent .NET 8 CLI.
3. JSON workflow parser
   - Validates declarative export actions.
   - Expands file/folder sources into idempotent jobs.
4. PowerShell module
   - `Submit-ExpertExportJob`
   - `Get-ExpertExportJob`
   - `Get-ExpertExportJobList`
   - `Cancel-ExpertExportJob`
   - `Verify-ExpertExportJob`
5. AddInRuntime-hosted automation worker
   - Starts when the add-in activates, even if no Expert Export window is open.
   - Polls the local inbox.
   - Claims one pending job at a time.
   - Reuses the existing Inventor export engine.
   - Reports success, failure, cancellation and verification state.

## Job lifecycle

```text
Pending -> Processing -> Succeeded
                     -> Failed
                     -> CancelRequested -> Cancelled
Pending -> Cancelled
Succeeded -> Verify Passed/Failed
```

Cancellation is cooperative. A running Inventor export is not forcibly killed; cancellation is observed before and after the export operation.

## Free and Pro boundary

- Single-job submit, status, cancel and verify are Free.
- Existing Watch folder, scheduled profiles, advanced automation and delivery packaging keep their existing Pro boundaries.
- The CLI does not activate or simulate Pro licensing.

## Security and privacy

- Local SQLite only; no network upload.
- Paths are explicit and normalized.
- No source document names, geometry or contents are copied into the job metadata beyond the source path required to perform the export.
- No arbitrary commands or scripts are executed by the worker.
- Idempotency keys and job IDs support auditability.
- Future REST support must bind to localhost, require a token and expose explicit allowed roots.

## Testing

- Store tests cover submit/get, idempotency, claim, cancel, result and verification state.
- Existing xUnit, build, documentation and security gates remain mandatory.
- Inventor runtime, UI automation, VM, DPI and accessibility gates remain pending.

## Crash recovery

When the add-in initializes, interrupted local jobs are recovered:

- `Processing` becomes `Failed` with an interruption message.
- `CancelRequested` becomes `Cancelled`.
- The CLI `recover` command and PowerShell `Reset-ExpertExportInterruptedJobs` expose the same recovery manually.

Recovery assumes one active local Inventor instance per user. Multi-instance leasing is not part of v1.
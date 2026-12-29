# Expert Export V1 Automation Contract

**Status:** CURRENT — normative for the V1 automation boundary
**Updated:** 2026-12-23
**Applies to:** Expert Export CLI, PowerShell module, local automation queue and ZIP delivery
**Product truth:** Free = 0 USD; Pro = 45 USD one-time; one `ProAutomation` feature flag

## 1. Purpose

This document is the single acceptance contract for V1 automation. It defines what is public, what is tested, and what must not be presented as a V1 capability.

V1 automation is intentionally small and local:

1. a persistent local queue;
2. CLI `submit`, `status` and `cancel`;
3. PowerShell wrappers for the same three operations;
4. ZIP delivery of completed local exports.

Everything outside this list is Later, experimental, internal, or out of V1 scope.

## 2. Product boundary

| Edition | Price | Automation behavior |
|---|---:|---|
| Free | 0 USD | Queue inspection and cancellation are available locally; new automation submission and ZIP delivery require Pro. |
| Pro | 45 USD one-time | Full V1 automation: submit, inspect, cancel and receive completed exports as ZIP. |

There is exactly one automation entitlement flag: `ProAutomation`.

A missing, invalid, expired or revoked Pro license must never crash the add-in. The product falls back to Free and automation submission/ZIP features remain locked.

## 3. Public CLI contract

### 3.1 Allowed commands

The only public V1 commands are:

```text
submit
status
cancel
```

Help is also public:

```text
--help
-h
/?
```

The following commands are **not V1** and must not be advertised, documented as current, or accepted as public V1 commands:

```text
list
verify
recover
doctor
workflow
```

Their implementations may remain in the tree only as Later/internal code until Task 49 removes or isolates them. They must not satisfy the required V1 gate.

### 3.2 Command shape

```text
ExpertExport.Automation.Cli submit --source <path> --output <path> [--format <extension>] [--queue-directory <path>]
ExpertExport.Automation.Cli status --id <job-id> [--queue-directory <path>]
ExpertExport.Automation.Cli cancel --id <job-id> [--queue-directory <path>]
ExpertExport.Automation.Cli --help
```

- `--source` is an existing local document or folder. A folder is scanned recursively without following reparse points; each Inventor part (`.ipt`) or assembly (`.iam`) produces one queued job.
- `--output` is the local output folder.
- `--format` is optional and defaults to the product default.
- `--queue-directory` overrides the shared local queue directory and uses `automation-jobs.db` inside that directory.
- JSON is written to stdout for successful machine-readable results. A single-document submit returns one job object; a folder submit returns an array of job objects.
- Errors are written as JSON to stderr.

### 3.3 Exit codes

| Code | Meaning |
|---:|---|
| `0` | Success or help displayed |
| `1` | Operational error, invalid arguments or queue operation failure |
| `2` | Unknown or unsupported public command |
| `3` | Pro entitlement required |

`BUILD=PASS` and CLI contract tests do not prove Inventor runtime behavior. Runtime remains `PENDING` until a real running add-in processes a job.

## 4. PowerShell module contract

### 4.1 Exported functions

```powershell
Start-ExpertExportJob
Get-ExpertExportJob
Stop-ExpertExportJob
```

### 4.2 Exported aliases

```powershell
Submit-ExpertExportJob  -> Start-ExpertExportJob
Cancel-ExpertExportJob  -> Stop-ExpertExportJob
```

### 4.3 Removed from the public V1 module

```powershell
Get-ExpertExportJobList
Test-ExpertExportJob
Get-ExpertExportDoctor
Reset-ExpertExportInterruptedJobs
Start-ExpertExportWorkflow
Submit-ExpertExportWorkflow
Verify-ExpertExportJob
```

These names are Later or historical and must fail the module contract test if exported as V1.

### 4.4 Example

```powershell
Import-Module .\scripts\automation\ExpertExport.Automation.psd1 -Force

$job = Start-ExpertExportJob `
    -Source 'D:\Parts\Bracket.ipt' `
    -Output 'D:\Exports\Bracket' `
    -Format 'dxf'

Get-ExpertExportJob -Id $job.Id

Stop-ExpertExportJob -Id $job.Id
```

## 5. Queue behavior

- The queue is local and persistent.
- CLI and UI use the same local queue.
- A submitted job is processed by the running add-in.
- Queue state must survive add-in restart.
- Cancellation is local and best-effort; it never bypasses normal Inventor thread or document-safety rules.
- A job is successful only when the expected output exists and passes the configured file validation.
- A successful queue item is not automatically a verified geometric export. Geometric verification is a separate Later capability.

## 6. ZIP delivery contract

ZIP delivery is a Pro V1 capability.

A delivery ZIP must:

- contain only completed, existing local output files;
- preserve relative paths below the configured output root;
- reject traversal paths and reparse-point escapes;
- fail cleanly when no completed outputs exist;
- remain local unless a separate Later cloud-delivery feature is approved.

Watch folders, scheduling, workflow DAGs, remote/cloud delivery, webhooks, Vault integration and AI-driven automation are not V1.

## 7. Entitlement and privacy contract

- Free requires no account and no activation.
- Pro uses an offline, machine-bound signed license.
- Entitlement failure degrades to Free; it does not crash the add-in.
- Automation metadata stays under the local product data directory.
- No document content is uploaded by the V1 automation feature.
- Telemetry, if enabled separately, follows the two-level telemetry policy and must not include document content or absolute source paths.

## 8. Required V1 acceptance gate

The required V1 gate includes only tests that exercise the boundary above.

A required test group passes only when:

```text
failed = 0
notExecuted = 0
total > 0
```

Skipped required tests fail the gate. Later, out-of-scope, performance, UI Automation and Inventor runtime groups are reported separately and cannot make a failed V1 gate pass.

Minimum contract coverage:

1. CLI allowlist contains only `submit`, `status`, `cancel` and help.
2. Unknown command returns exit code `2`.
3. Missing Pro entitlement returns exit code `3`.
4. `submit`, `status` and `cancel` use the shared local queue.
5. PowerShell exports exactly three functions and two aliases.
6. PowerShell does not export removed Later/historical functions.
7. Queue persistence and cancellation tests pass.
8. ZIP packaging tests pass.
9. Free/Pro UI queue and ZIP boundary tests are added in Task 49.4.
10. Real Inventor runtime evidence remains explicitly `PENDING` until measured on Windows.

Coverage is collected first. A numeric threshold must be based on the measured V1 baseline, not invented before that baseline exists.

## 9. Installation contract

`scripts/automation/Install-ExpertExportAutomation.ps1` installs only:

- the V1 CLI;
- the V1 PowerShell module and manifest;
- the V1 example script;
- this document;
- the module contract test.

The installer must run `test_module_contract.ps1` with both `-ModulePath` and `-CliPath` after publishing. Installation success without this contract check is not V1 automation acceptance.

## 10. Documentation truth

This contract supersedes historical automation documents for the V1 public boundary:

- `documents/automation/Automation-Architecture-v1.0.0.md`
- `documents/automation/JSON-Workflows-v1.0.0.md`
- `documents/automation/PowerShell-Module-v1.0.0.md`

Those documents must be marked historical or updated so they cannot advertise `list`, `verify`, `recover`, `doctor` or `workflow` as current V1 behavior.

The immutable v0.8.13 release evidence remains historical release evidence. It must not be used to claim that the uncommitted Phase 1 source has passed Inventor runtime testing.

## 11. Current verification status

| Gate | Status |
|---|---|
| V1 contract document | CREATED |
| CLI source allowlist | IMPLEMENTED, WINDOWS TEST PENDING |
| PowerShell module allowlist | IMPLEMENTED, WINDOWS TEST PENDING |
| Required V1 build/test | PENDING WINDOWS |
| Coverage baseline | PENDING WINDOWS |
| CLI against running add-in | RUNTIME=PENDING |
| Inventor 2022–2027 runtime | RUNTIME=PENDING |
| Installer lifecycle | PENDING |

## 12. Related sources of truth

- `documents/planning/Capability-Registry-v1.0.0.json`
- `documents/planning/Capability-Registry-v1.0.0.md`
- `documents/planning/Free-vs-Pro-Product-Decision.txt`
- `documents/planning/Pro-Automation-v1.0.0.md`
- `documents/testing/Group5-Test-Acceptance-Map-20261222.md`
- `HANDOVER/NEXT_STEP.md`

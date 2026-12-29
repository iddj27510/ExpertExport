# Expert Export - AI Session Memory

=== EXPERT EXPORT LATEST CONFIRMED STATE 0.8.16 ===
LATEST_TIMESTAMP_UTC=2026-12-27T20:09:00Z
CURRENT_SOURCE_HEAD=0031de63a9954f8fead6f037bfccc01f1963214a
DOCUMENTED_SOURCE_HEAD=0031de63a9954f8fead6f037bfccc01f1963214a
CURRENT_BRANCH=fix/v0.8.16-docs-verifier-20261227_202140
CURRENT_RUNTIME=PASS
INVENTOR_2027_PROJECT_SCOPE_RUNTIME=PASS
EXPERTEXPORT_INVENTOR2027_PROJECT_SCOPE_ACCEPTANCE_PASS_20261227_200543
RUNTIME_EVIDENCE=D:\projects\Autodesk\Add-in\ExpertExport\.local-evidence\Inventor2027-ProjectScope-Acceptance-20261227_200543
RUNTIME_MAINADDIN_SHA256=D0AFE37DFC9E363FCBFF136C77911F1BB7230E59C0EAC28430335607D1704BCA
RUNTIME_CANCEL_RESPONSE_MS=156
INVENTOR_EXIT=PASS
PLUGIN_ROLLBACK=PASS
ROLLBACK_NOTE=dynamic_cdecl missing after rollback is expected; the prior plugin state was restored
REQUIRED_V1=PASS | Engine 957/957; UI 173/173; 0 failed; 0 skipped
REQUIRED_V1_EVIDENCE=D:\www\ExpertExport-V1Acceptance-20261227_210414
LOCAL_COMMITS=557ea1f,7f990da,13039ad,0f87f0e,59fc41a,0031de6
WORKTREE=CLEAN
PUSH=NONE
TAG=NONE
RELEASE=NONE
CLI_CONTRACT_RUNTIME=PENDING
PRODUCTION_READINESS=FAIL
NEXT=CLI Phase 2 runtime after explicit approval
=== END LATEST CONFIRMED STATE ===

Current local commit: 0031de63a9954f8fead6f037bfccc01f1963214a
Tagged source commit: c2f88be94f74e29e0c799701d3cc2c9d86f30a80
Push: NONE
Runtime: PENDING

Updated: 2026-12-27
Status: current for v0.8.16 tagged source and documentation/verifier remediation
Repository: `D:\projects\Autodesk\Add-in\ExpertExport`
Git: https://github.com/iddj27510/Expert-Export/

## Current truth

- v0.8.16 is tagged source at `c2f88be94f74e29e0c799701d3cc2c9d86f30a80`.
- Branch: `fix/v0.8.16-docs-verifier-20261227_202140`.
- Release publication: PENDING verification.
- Runtime state: PENDING for this source revision.
- Strict Release build: PASS, 0 warnings, 0 errors.
- Required V1: Engine 957 passed, UI 173 passed, 0 failed, 0 skipped.
- Full tests: Engine 989 passed; UI 183 passed, 7 expected runtime skips.
- Inventor 2027 runtime: PENDING.
- Inventor 2022-2026, Windows 10 and Apprentice installed branch: NOT RUN.
- Vault Client Basic: NOT_INSTALLED expected on the recorded workstation.
- Existing v0.8.5 through v0.8.15 tags, releases and assets are immutable.
- Production signing, VirusTotal and SmartScreen remain OPEN.

## Review findings

- The two review patch files are obsolete. Their harness and clipboard changes are already present.
- CURRENT.md contained unresolved placeholders, mixed release versions and mojibake.
- README.md, HANDOFF.txt, Runtime-Test-Status.txt and this file were stale.
- verify_documentation.ps1 hardcoded an old HEAD and stale hashes. It now derives the repository path and validates current canonical documents.

## Product policy

- FREE is unlimited, offline, local-first and account-free.
- Paid features use offline machine-bound ECDSA entitlement.
- Pro V1 scope: persistent queue, CLI submit/status/cancel and ZIP delivery.
- No account, cloud licensing, telemetry network delivery, network activation, paid SDK or paid API is required.
- Tampered or wrong-machine licences are rejected and runtime falls back to FREE.
- Telemetry network delivery remains DISABLED.

## Immediate next action

- Review the final documentation/verifier diff.
- Decide on a local commit only after explicit approval.
- Run the Inventor 2027 Project scope runtime gate only after explicit approval.
- Reconcile v0.8.16 release evidence before any publication.
- Do not create a tag, release or new installer publication without a new version, fresh gates and explicit approval.

## Canonical evidence

- `README.md`
- `documents/CURRENT.md`
- `documents/HANDOFF.txt`
- `documents/testing/Runtime-Test-Status.txt`
- `documents/Release-Info.txt`
- `documents/ExpertExport-Status.txt`
- `documents/INDEX.md`
- `documents/README.txt`
- `documents/releases/v0.8.16/Release-Notes-v0.8.16.md`
- `.local-backups/ExpertExport-DocsVerifierFix-20261227_202414`
- `.local-backups/ExpertExport-DocsFinalSyncResume-20261227_203336`
- `.local-backups/ExpertExport-V1RunnerFix-20261227_203435`

## Session rules

- User communication: Serbian Ekavian Latin, concise.
- Code, comments, logs and documentation: English.
- Never claim an unexecuted or failed gate as PASS.
- Build PASS is not runtime PASS.
- Use PowerShell 7 runners with UTF-8 BOM, try/catch/finally, timestamped evidence and clipboard output.
- No Read-Host, pause, .cmd, append redirection or interactive prompts.
- Back up before changes and preserve exact failure evidence.
- Keep private keys, certificates, passwords and local signing configuration out of source and handover packages.

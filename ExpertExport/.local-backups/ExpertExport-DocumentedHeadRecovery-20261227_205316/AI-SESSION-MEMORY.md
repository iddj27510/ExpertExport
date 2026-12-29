# Expert Export - AI Session Memory

Current local commit: 557ea1fc4aa2cc997d79dae5d892d39820ec37be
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

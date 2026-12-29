# Expert Export - AI Session Memory

Updated: 2026-12-23
Status: current for v0.8.13 published prerelease and post-release documentation sync
Repository: `D:\projects\Autodesk\Add-in\ExpertExport`
Git: https://github.com/iddj27510/Expert-Export/

## Current truth

- v0.8.13 is **PUBLISHED PRERELEASE**.
- Tag: `v0.8.13`; release commit: `3b7d80d69a0629c2a5e4a780744a90ce70ab6ec5`.
- Handover source HEAD: `922f88ad181fb6be93fb89d9417590ebef01e58c`.
- Release: https://github.com/iddj27510/Expert-Export/releases/tag/v0.8.13
- Release ZIP SHA256: `B9432BF7D91793A827DACD88C0DF54FF9455398D653884E5E5E2CF31F2BF64E1`.
- EXE SHA256: `38EAF0CB401AFAAC50EBCC077E3FACADBD48FC94BADC6AE4BC0E94ECDD2DB9C7`.
- MSI SHA256: `E1DE9BC0162D2726430642932D946BDBA27D5E29B3E6163823D264D0128810C4`.
- Existing v0.8.5 through v0.8.13 tags, releases and assets are immutable.
- Runtime verified: Inventor 2027 on Windows 11 only.
- Inventor 2022-2026 are build targets only; Windows 10 and Apprentice are not runtime-verified.
- v0.8.13 build, Engine/UI tests, Task #53 runtime, Phase 6 source/runtime, installer and release-package gates: PASS as recorded in `handover/evidence/v0.8.13/Full-Gates-Report.txt`.
- Production signing and production MSI lifecycle are not claimed.

## Task status

- Task #50: **PASS_WITH_DOCUMENTED_PLATFORM_LIMIT**. Startup median 189.2 ms passed the <500 ms target. Approved incremental Expert Export overhead passed at 49.537 ms. The original absolute WPF window target <100 ms was not met on the reference machine and remains documented as a platform limit.
- Task #51: local diagnostic logging PASS; local-only, OFF by default.
- Task #52: local crash/error reporting COMPLETE; Inventor 2027 runtime PASS.
- Task #53: engineering and Inventor 2027 runtime PASS; task as a whole **PARTIAL_PASS** pending legal Level 1 approval, an approved $0 anonymous receiver/transport, and receiver retention/security/DPA/cross-border transfer approval.
- Telemetry network delivery: **DISABLED**.

## Product policy

- FREE is unlimited, offline, local-first and account-free.
- Paid features use offline machine-bound ECDSA entitlement.
- Paid unlocks Watch Folder, scheduling, delivery packaging and automation profiles.
- No account, cloud licensing, telemetry network delivery, network activation, paid SDK or paid API is required.
- Tampered or wrong-machine licences are rejected and runtime falls back to FREE.

## Immediate next action

- Documentation sync to v0.8.13 is complete in this derived handover package.
- Select the next development objective explicitly before changing runtime behavior.
- Do not create a tag, release or new installer publication without a new version, fresh gates and explicit approval.
- Do not enable telemetry network delivery without written legal and receiver approval.

## Canonical evidence

- `README.md`
- `HANDOVER-METADATA.json`
- `documents/CURRENT.md`
- `documents/HANDOFF.txt`
- `documents/testing/Runtime-Test-Status.txt`
- `documents/releases/v0.8.13/Publication-20261223.md`
- `documents/testing/v0.8.13-Release-Evidence-20261223.md`
- `documents/testing/Task-52-Local-Crash-Report-Evidence-20261223.md`
- `documents/testing/Task-53-Telemetry-Evidence-20261223.md`
- `documents/operations/Documentation-Sync-v0.8.13-20261223.md`
- `handover/evidence/v0.8.13/Full-Gates-Report.txt`

## Session rules

- User communication: Serbian Ekavian Latin, concise.
- Code, comments, logs and documentation: English.
- Never claim an unexecuted or failed gate as PASS.
- Build PASS is not runtime PASS.
- Use PowerShell 7 runners with UTF-8 BOM, try/catch/finally, timestamped evidence and clipboard output.
- No Read-Host, pause, .cmd, append redirection or interactive prompts.
- Back up before changes and preserve exact failure evidence.
- Keep private keys, certificates, passwords and local signing configuration out of source and handover packages.

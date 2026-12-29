# Expert Export — Current State

Updated: 2026-12-23

## Source and release truth

- Current source version: **v0.8.13 published prerelease**.
- Release state: **PUBLISHED PRERELEASE**.
- Phase 1 source branch: `phase1/p0-stability-20261223_171327`; changes on this branch are unreleased.
- Release tag: **v0.8.13**.
- Release commit: `3b7d80d69a0629c2a5e4a780744a90ce70ab6ec5`.
- Release URL: https://github.com/iddj27510/Expert-Export/releases/tag/v0.8.13
- Current source HEAD: `63b65ec73f88b06d69f92c76d827a345a53bff88`.
- Task 49 baseline: 34 pre-existing dirty files plus the new V1 automation contract. These files must not be staged, committed or cleaned by Task 49.
- Publication evidence: `documents/releases/v0.8.13/Publication-20261223.md`.
- Release evidence: `documents/testing/v0.8.13-Release-Evidence-20261223.md`.
- Release ZIP SHA256: `B9432BF7D91793A827DACD88C0DF54FF9455398D653884E5E5E2CF31F2BF64E1`.
- EXE SHA256: `38EAF0CB401AFAAC50EBCC077E3FACADBD48FC94BADC6AE4BC0E94ECDD2DB9C7`.
- MSI SHA256: `E1DE9BC0162D2726430642932D946BDBA27D5E29B3E6163823D264D0128810C4`.
- Existing v0.8.5 through v0.8.13 tags, releases and published assets are immutable.
- Phase 1 source changes are unreleased. They do not modify existing tags, releases, installers or published assets.

## Product policy

Expert Export uses a permanent FREE edition plus an optional one-time Pro licence:

- FREE: 0 USD. All implemented core export formats, unlimited exports, no time limit, no account, no activation and no intrusive upgrade messages.
- Pro: 45 USD one-time. Includes only the persistent queue, CLI submit/status/cancel and ZIP delivery.
- There is no monthly or yearly subscription. The Pro licence is perpetual for the current major release; V1.x updates are included and V2 remains an optional future upgrade.
- Licensing is local and offline. Pro activation uses a signed machine-bound licence file; there is no cloud licensing, account or network activation dependency.
- Watch Folder, scheduling, advanced batch rules, automation profiles, Vault, priority support and team/company integrations are Later capabilities and are not sold or exposed as V1 features.
- Tampered licences and licences issued for another machine are rejected and the runtime falls back to FREE.
- Optional anonymous telemetry is held in memory only. Network delivery is disabled.
- Local diagnostic logging and local crash/error reports are separate from telemetry and have no network transport.

## Task and gate status

| Item | Status | Current meaning |
|---|---|---|
| Task #8 Free/Pro model | **COMMITTED_BUILD_TEST_PASS_RUNTIME_PENDING** | Commit 138c12b3aec004e17bee1fa867224fa71c9597cf. Free 0 USD; Pro 45 USD one-time; one Pro automation flag for queue, CLI and ZIP. |
| Task #48 path security and stability | **COMMITTED_BUILD_TEST_PASS_RUNTIME_PENDING** | Commit `af83fad8ab8839f84bd8ad482476066aae1ec9aa`. SafePath/FileAccessPolicy and stability guards are present; Phase 1 runtime is pending. |
| Task #49 V1 test acceptance | **COMMITTED_BUILD_TEST_PASS_RUNTIME_PASS** | Commit `63b65ec73f88b06d69f92c76d827a345a53bff88`. Windows required V1 gate PASS: Engine 798/798, UI 123/123, failed=0, notExecuted=0. Performance 1/1; UIAutomation 5/5; Installer contract PASS; Installer Smoke PASS; isolated MSI lifecycle PASS. Phase 16 Inventor 2027 runtime PASS with valid machine-bound Pro licence. |
| Task #9 capability registry | **PHASE1_SOURCE_ALIGNED** | Canonical JSON registry with 120 capabilities, runtime catalog parity tests and explicit V1/Later boundaries. Build/test evidence remains separate. |
| Task #50 window-opening acceptance | **PASS_WITH_DOCUMENTED_PLATFORM_LIMIT** | Startup <500 ms passed at 189.2 ms median. Approved incremental overhead <100 ms passed at 49.537 ms. Original absolute WPF window target <100 ms was not met on the reference machine and remains a documented platform limit. |
| Task #51 local diagnostic logging | **PASS** | Local-only, OFF by default, daily files with seven-day retention. |
| Task #52 local crash/error reporting | **COMPLETE** | Allowlisted local report, optional explicit screenshot, Continue/Copy Report/Close Application and Inventor 2027 runtime PASS. |
| Task #53 telemetry engineering | **PASS** | Shared in-memory service, privacy allowlist, crash event source, live summary and failure containment. |
| Task #53 Inventor 2027 runtime | **PASS** | Crash smoke and telemetry summary passed with network delivery disabled. |
| Task #53 as a whole | **PARTIAL_PASS** | Legal Level 1 approval, approved $0 anonymous receiver/transport, and receiver retention/security/DPA/cross-border transfer approval remain pending. |
| Telemetry network delivery | **DISABLED** | No receiver/account/cloud backend exists. |
| Production signing | **NOT COMPLETE** | Published EXE/MSI use a development self-signed certificate. |
| Inventor 2022-2026 runtime | **NOT RUN** | Build targets only. |
| Windows 10 runtime | **NOT RUN** | Not claimed. |
| Apprentice installed branch | **NOT RUN** | Not claimed. |
| Autodesk/Marketplace submission | **NOT PERFORMED** | Future release gate. |
| GitHub Actions | **BLOCKED** | Account billing/spending-limit blocker; v0.8.13 was published manually from locally verified assets. |
| NVDA screen-reader transcript | **N/A** | Not completed; user elected to proceed. Accessibility evidence is limited to UIA, DPI 150%/200% and High Contrast. |

## Implemented functionality

- Smart Auto Collect, Active Document, Folder Scan and Pre-Flight.
- DXF export with layers, naming, collision handling and Model State restore.
- STEP AP214 export through the Inventor STEP translator.
- PDF export through the native Inventor PDF translator with header/EOF verification.
- Structural DXF/STEP verification and BOM CSV/JSON reports.
- Native binary STL export for parts and assemblies with independent ASCII/binary verification.
- Naming Preview, Batch Find/Replace, Undo and Reset.
- JSON presets, settings transfer and local session history.
- Pro persistent SQLite queue, CLI submit/status/cancel and ZIP delivery. Quick Export remains free.
- Quick Export, cancellation, recovery and session summaries.
- Local feedback, support bundle, diagnostics and privacy-safe image handling.
- Local diagnostic logging and local crash/error reporting.
- Optional anonymous in-memory telemetry with network delivery disabled.
- Offline machine-bound Pro entitlement with one ProAutomation flag and FREE fallback.
- WPF theme, font, language, DPI and High Contrast integration.
- Standard Expert Export ribbon with Export, Help and Feedback panels.
- Inventor 2027 modern command path and legacy 2022-2026 fallback.
- Dependency-safe export with recursive reference inspection and fail-closed missing-reference behavior.
- Canonical capability registry: `documents/planning/Capability-Registry-v1.0.0.json`.

DWG/DWF, OBJ, FBX and IFC remain planned or out of scope.

## Verification evidence

The v0.8.13 release evidence records PASS for:

- build;
- Engine tests;
- UI tests;
- Task #53 Inventor 2027 runtime;
- Phase 6 source;
- Phase 6 Inventor 2027 runtime;
- installer contract;
- installer smoke;
- MSI lifecycle;
- release package;
- release asset hashes.

Canonical evidence:

- `handover/evidence/v0.8.13/Full-Gates-Report.txt`
- `handover/evidence/v0.8.13/Phase6-Source-Summary.json`
- `handover/evidence/v0.8.13/Phase6-Runtime-Summary.json`
- `documents/testing/v0.8.13-Release-Evidence-20261223.md`
- `documents/releases/v0.8.13/Publication-20261223.md`
- Task 49 Windows V1 acceptance: `D:\projects\Autodesk\Add-in\ExpertExport\.local-evidence\ExpertExport-LicenseKeyRotation-FinalV1-20261223_2330`
- Task 49 Performance gate: `D:\projects\Autodesk\Add-in\ExpertExport\.local-evidence\ExpertExport-Group5Tests-20261223_222454\performance\performance.trx`
- Task 49 UIAutomation gate: `D:\projects\Autodesk\Add-in\ExpertExport\.local-evidence\ExpertExport-Group5Tests-20261223_222732\ui-automation\uiautomation.trx`
- Task 60 Installer contract: `D:\projects\Autodesk\Add-in\ExpertExport\.local-evidence\ExpertExport-Group5Tests-20261223_223246\installer-contract.log`
- Task 60 Installer Smoke: `D:\projects\Autodesk\Add-in\ExpertExport\.local-evidence\ExpertExport-Group5Tests-20261223_223246\installer_smoke.log`
- Task 60 MSI lifecycle: `D:\www\---\ExpertExport-Group5Tests-20261223_224404\msi_lifecycle.log`
- Task 60 MSI lifecycle summary: `D:\www\---\ExpertExport-Group5Tests-20261223_224404\Summary.json`

A build PASS is not runtime proof. No skipped, unavailable or failed gate may be reported as PASS.

## Verification boundary

- Inventor 2027 on Windows 11 is runtime-verified for the immutable v0.8.13 release line.
- Phase 16 Inventor 2027 runtime for Tasks 48 and 49 source is PASS; broader Phase 1 runtime remains pending.
- Inventor 2022-2026 are required build targets and are not runtime-verified.
- Windows 10 and the Apprentice installed branch are not claimed.
- Production signing is not configured. Published EXE/MSI are development self-signed.
- Current-source Installer Smoke and MSI lifecycle passed in isolated test mode. Production MSI lifecycle is not claimed.
- Screen-reader transcript testing is N/A because NVDA testing was not completed.
- GitHub Actions did not run because of the account billing/spending-limit blocker.

## Open gates and next action

Open external or release-readiness gates:

1. Written legal approval of the final Level 1 telemetry model and revised Privacy Policy.
2. A concrete $0 anonymous receiver/transport with no user/account/machine identifier in the application payload.
3. Receiver retention, security, data-processing and cross-border transfer approval.
4. Production signing.
5. Inventor 2022-2026, Windows 10 and Apprentice installed-branch runtime evidence.
6. Autodesk/Marketplace submission.
7. GitHub Actions billing/spending-limit resolution.

**Next action:** review the 34 preserved baseline dirty files, then select the next V1 task. No new tag, release or installer publication is authorized. Keep telemetry network delivery disabled.

## Recent release history

- **v0.8.13** — published prerelease; Task #53 optional telemetry engineering and Inventor 2027 runtime PASS; network delivery disabled.
- **v0.8.12** — published prerelease; Task #52 local crash/error reporting complete and runtime-verified.
- **v0.8.11** — Group 5 remediation #47-#51, including local diagnostic logging.
- **v0.8.10** — offline Paid entitlement and isolated MSI lifecycle evidence.
- **v0.8.9** — native STL export and independent STL verification.

Historical details remain in `documents/CHANGELOG.md`, `documents/releases/` and `documents/testing/`.

## Entry points and precedence

1. `README.md` and `HANDOVER-METADATA.json`.
2. `documents/CURRENT.md`, `documents/HANDOFF.txt` and `documents/Release-Info.txt`.
3. `documents/releases/v0.8.13/Publication-20261223.md`.
4. `documents/testing/v0.8.13-Release-Evidence-20261223.md`.
5. `documents/testing/Task-52-Local-Crash-Report-Evidence-20261223.md`.
6. `documents/testing/Task-53-Telemetry-Evidence-20261223.md`.
7. `documents/operations/Documentation-Sync-v0.8.13-20261223.md`.
8. `documents/planning/Capability-Registry-v1.0.0.json` for capability scope and V1/Later status.
9. `handover/evidence/v0.8.13/`.

Historical files under `documents/history/`, `documents/archive/` and pre-sync snapshots under `documents/history/documentation-sync-20261223/` are retained for auditability and do not override current evidence.

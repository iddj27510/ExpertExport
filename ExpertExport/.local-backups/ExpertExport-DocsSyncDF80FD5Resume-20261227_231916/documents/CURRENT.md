# Expert Export - Current State

=== EXPERT EXPORT LATEST CONFIRMED STATE 0.8.16 ===
LATEST_TIMESTAMP_UTC=2026-12-27T22:07:51Z
CURRENT_SOURCE_HEAD=df80fd587c0cc18191d2f5113f4d668ec411d9cb
DOCUMENTED_SOURCE_HEAD=df80fd587c0cc18191d2f5113f4d668ec411d9cb
CURRENT_BRANCH=fix/v0.8.16-docs-verifier-20261227_202140
CURRENT_RUNTIME=PASS
INVENTOR_2027_CLI_PHASE2_RUNTIME=PASS
EXPERTEXPORT_CLI_PHASE2_ACCEPTANCE_PASS_20261227_230502
RUNTIME_EVIDENCE=D:\www\ExpertExport-CLIPhase2-df80fd5-20261227-230502
RUNTIME_MAINADDIN_SHA256=351C0D931C83FE02C00A90573AC61AB3B950D4B3CB420D8FFC87E5B749A50A22
RUNTIME_CLI_SHA256=D6A049F34C30A0FBCB88A765304DE31B78A88C98B34EEDBCA41B987C5F525919
INVENTOR_EXIT=PASS
PLUGIN_ROLLBACK=PASS
CLI_ROLLBACK=PASS
SOURCE_WORKTREE_CLEANUP=PASS
REQUIRED_V1=PENDING
REQUIRED_V1_EVIDENCE=D:\www\ExpertExport-V1Acceptance-20261227-210414
UNSIGNED_RELEASE_BUILD=PASS
UNSIGNED_RELEASE_EVIDENCE=D:\www\ExpertExport-UnsignedReleaseV5-20261227_225410
UNSIGNED_INSTALLER_LIFECYCLE=PASS
UNSIGNED_INSTALLER_LIFECYCLE_EVIDENCE=D:\www\ExpertExport-UnsignedInstallerLifecycle-20261227-230040
EXE_SHA256=4F355845A9A02B3C0D800E56CA5B06873EE7FF1C25314E9F6B57A90EFAB4167A
MSI_SHA256=9D11B63D23FD995776374D1D190AAF88544F994C8AF19CCB631691811CB21A65
LOCAL_COMMITS=557ea1f,7f990da,13039ad,0f87f0e,59fc41a,0031de6,df80fd5
WORKTREE=CLEAN
PUSH=NONE
TAG=NONE
RELEASE=NONE
RELEASE_PUBLICATION=PENDING
CLI_CONTRACT_RUNTIME=PASS
PRODUCTION_SIGNING_READINESS=BLOCKED
PRODUCTION_READINESS=FAIL
VIRUSTOTAL=OPEN
MARKETPLACE_LEGAL=OPEN
MARKETPLACE_PUBLICATION=PENDING
NEXT=VirusTotal, Marketplace/legal approval and release evidence reconciliation; no push/tag/release without approval
=== END LATEST CONFIRMED STATE ===

Current local commit: df80fd587c0cc18191d2f5113f4d668ec411d9cb
Tagged source commit: c2f88be94f74e29e0c799701d3cc2c9d86f30a80
Push: NONE
Runtime: PASS

<!-- EXPERT_EXPORT_RELEASE_TRUTH_0.8.16 -->
> **Current source truth:** Expert Export 0.8.16 (`v0.8.16`) is tagged at `c2f88be94f74e29e0c799701d3cc2c9d86f30a80`.
> Current source HEAD: `df80fd587c0cc18191d2f5113f4d668ec411d9cb`.
> Release publication: PENDING verification. Existing v0.8.15 and earlier releases remain immutable.
> Current runtime: PASS for Inventor 2027 CLI Phase 2 at `df80fd587c0cc18191d2f5113f4d668ec411d9cb`.
> Unsigned installers: EXE/MSI are `NotSigned`; SHA256 manifest verified; production signing remains BLOCKED and VirusTotal/SmartScreen remain OPEN.
<!-- END_EXPERT_EXPORT_RELEASE_TRUTH_0.8.16 -->
<!-- EXPERT_EXPORT_RELEASE_TRUTH_0.8.15 -->
> **Historical release truth:** Expert Export 0.8.15 (`v0.8.15`) is published as a GitHub prerelease.
> Release: https://github.com/iddj27510/Expert-Export/releases/tag/v0.8.15
> Release commit: `d877aef967152b4b8a4d0ed82141a04e93f71b9b`
> Publication commit: `b786aada68a3380cd4be2ebcafc38b244b930646`
> Historical source HEAD: `b786aada68a3380cd4be2ebcafc38b244b930646`
> Installers: `ExpertExport-Release-0.8.15.zip`, `ExpertExport-Setup-0.8.15.exe`, `ExpertExport-Setup-0.8.15.msi`
> Security audit: PASS_LOCAL; production signing, VirusTotal and SmartScreen remain OPEN.
<!-- END_EXERT_EXPORT_RELEASE_TRUTH_0.8.15 -->
Updated: 2026-12-27

## Source and release truth

- Current source version: **v0.8.16 tagged source**.
- Current HEAD: `c2f88be94f74e29e0c799701d3cc2c9d86f30a80`.
- Branch: `fix/v0.8.16-docs-verifier-20261227_202140`.
- Release state: **TAGGED_SOURCE_RELEASE_STATUS_PENDING**.
- Runtime state: **PASS** for v0.8.16.
- Required V1: Engine 957 passed, UI 173 passed, 0 failed, 0 skipped.
- Full tests: Engine 989 passed; UI 183 passed, 7 expected runtime skips.
- MainAddIn SHA256: `58A3BCBA6FDD81FA94883A5B042532A5FFBCB16D8484C07470659C760A67331E`.
- UI SHA256: `9B6F48A7682950D5873717965810767B7456582FDF912EFA1C18E91257D23094`.
- Engines SHA256: `EC39D94CD715A6E85CA93F9617CB2FDBCCB2A6C22F1A2B36C41F13DF95E97454`.
- Core SHA256: `89A9D2062F9B481E5DFCD47300EBEFB4D8FBC89A97313683A1858891100E0977`.
- Existing v0.8.5 through v0.8.15 tags, releases and assets are immutable.
- Post-release documentation changes are unreleased.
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
| Task #48 path security and stability | **HISTORICAL_COMMITTED_BUILD_TEST_PASS_RUNTIME_PASS** | Commit `af83fad8ab8839f84bd8ad482476066aae1ec9aa`. SafePath/FileAccessPolicy and stability guards are present; Phase 1 Inventor 2027 runtime matrix PASS. |
| Task #49 V1 test acceptance | **HISTORICAL_COMMITTED_BUILD_TEST_PASS_RUNTIME_PASS** | Commit `63b65ec73f88b06d69f92c76d827a345a53bff88`. Windows required V1 gate PASS: Engine 798/798, UI 123/123, failed=0, notExecuted=0. Performance 1/1; UIAutomation 5/5; Installer contract PASS; Installer Smoke PASS; isolated MSI lifecycle PASS. Phase 16 Inventor 2027 runtime PASS with valid machine-bound Pro licence. |
| Task #9 capability registry | **PHASE1_SOURCE_ALIGNED** | Canonical JSON registry with 120 capabilities, runtime catalog parity tests and explicit V1/Later boundaries. Build/test evidence remains separate. |
| Task #50 window-opening acceptance | **PASS_WITH_DOCUMENTED_PLATFORM_LIMIT** | Startup <500 ms passed at 189.2 ms median. Approved incremental overhead <100 ms passed at 49.537 ms. Original absolute WPF window target <100 ms was not met on the reference machine and remains a documented platform limit. |
| Task #51 local diagnostic logging | **PASS** | Local-only, OFF by default, daily files with seven-day retention. |
| Task #52 local crash/error reporting | **COMPLETE** | Allowlisted local report, optional explicit screenshot, Continue/Copy Report/Close Application and historical Inventor 2027 runtime PASS; not v0.8.16 runtime proof. |
| Task #53 telemetry engineering | **PASS** | Shared in-memory service, privacy allowlist, crash event source, live summary and failure containment. |
| Task #53 Inventor 2027 runtime | **HISTORICAL_PASS** | Historical crash smoke and telemetry summary passed with network delivery disabled; not v0.8.16 runtime proof. |
| Task #53 as a whole | **PARTIAL_PASS** | Legal Level 1 approval, approved $0 anonymous receiver/transport, and receiver retention/security/DPA/cross-border transfer approval remain pending. |
| Task #57 help i dokumentacija | **HISTORICAL_COMMITTED_BUILD_TEST_PASS_RUNTIME_PASS** | Commit `17ba1af7b0d359fcafb2161eacea70cebb7f4d4c`. Windows V1 acceptance PASS, documentation verifier PASS, F1/Full Help runtime PASS, Phase 1 Inventor 2027 runtime matrix PASS. |
| Task #58 preset store safety | **HISTORICAL_COMMITTED_BUILD_TEST_PASS_RUNTIME_PASS** | Commit `63b42334462eb705ec2d13d5a7cf56b43dd33bb7`. Windows V1 acceptance PASS, documentation verifier PASS, preset round-trip runtime PASS, single-instance GetActiveObject attach PASS without New-Object fallback, Phase 1 Inventor 2027 runtime matrix PASS, worktree clean. |
| Phase 1 Inventor 2027 runtime matrix | **HISTORICAL_PASS** | Historical release-line evidence only; it does not prove v0.8.16 runtime. |
| v0.8.16 required V1 | **PASS** | Engine 957 passed, UI 173 passed, 0 failed, 0 skipped. |
| v0.8.16 Inventor 2027 runtime | **PASS** | CLI Phase 2 runtime PASS at df80fd5; evidence D:\www\ExpertExport-CLIPhase2-df80fd5-20261227-230502. |
| Telemetry network delivery | **DISABLED** | No receiver/account/cloud backend exists. |
| Production signing | **NOT COMPLETE** | Current unsigned EXE/MSI are NotSigned; production signing remains BLOCKED. |
| Inventor 2022-2026 runtime | **NOT RUN** | Build targets only. |
| Windows 10 runtime | **NOT RUN** | Not claimed. |
| Apprentice installed branch | **NOT RUN** | Not claimed; Apprentice is not installed on the reference Inventor 2027 machine. |
| Apprentice install/repair assistant | **IMPLEMENTED** | About > Apprentice Server > Install / repair assistant; UI tests PASS. V1 still does not load Apprentice COM. |
| VirusTotal | **OPEN** | No valid API key; submission/report review not completed. |
| SmartScreen reputation | **OPEN** | Requires production-signed artifacts and clean Windows 10/11 evidence. |
| Autodesk/Marketplace submission | **NOT PERFORMED** | Future release gate. |
| GitHub Actions | **BLOCKED** | Account billing/spending-limit blocker; v0.8.14 was published manually from locally verified assets. |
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

Current v0.8.16 source evidence from this audit:

- Strict Release build: PASS, 0 warnings, 0 errors.
- Required V1: Engine 957 passed, UI 173 passed, 0 failed, 0 skipped.
- Full tests: Engine 989 passed; UI 183 passed, 7 expected runtime skips.
- Static, licensing, security, format and documentation verifier gates: PASS.
- Inventor 2027 CLI Phase 2 runtime: PASS at df80fd5; evidence D:\www\ExpertExport-CLIPhase2-df80fd5-20261227-230502.

Historical v0.8.14 and v0.8.15 evidence remains under `documents/testing/` and `documents/releases/`. It does not prove v0.8.16 runtime.
## Verification boundary

- v0.8.16 source build and required V1 tests: PASS at `c2f88be94f74e29e0c799701d3cc2c9d86f30a80`.
- v0.8.16 Inventor 2027 CLI Phase 2 runtime: PASS at df80fd5 for this audit.
- Inventor 2027 on Windows 11 runtime claims in older release notes remain historical until their evidence is reconciled.
- Inventor 2022-2026, Windows 10 and Apprentice installed branch: NOT RUN.
- Vault Client Basic: expected NOT_INSTALLED on the recorded workstation.
- Production signing remains BLOCKED; VirusTotal and SmartScreen remain OPEN.
- GitHub Actions remains BLOCKED unless fresh evidence says otherwise.
## Open gates and next action

Open external or release-readiness gates:

1. Written legal approval of the final Level 1 telemetry model and revised Privacy Policy.
2. A concrete $0 anonymous receiver/transport with no user/account/machine identifier in the application payload.
3. Receiver retention, security, data-processing and cross-border transfer approval.
4. Production signing.
5. VirusTotal submission/report review and SmartScreen reputation evidence on clean Windows 10/11.
6. Inventor 2022-2026, Windows 10 and Apprentice installed-branch runtime evidence. Inventor 2022-2026 and Windows 10 environments are not available to the current operator, and Apprentice is NOT_INSTALLED on the current Inventor 2027 machine; these gates remain NOT RUN.
7. Autodesk/Marketplace submission.
8. GitHub Actions billing/spending-limit resolution.

**Next action:** Review the controlled documentation/verifier fix, run the Inventor 2027 Project scope runtime gate only after explicit approval, then reconcile v0.8.16 release evidence. Keep telemetry OFF and network delivery disabled. No new tag, release, installer or Marketplace publication is authorized without explicit approval.

## Recent release history

- **v0.8.16**, tagged source at `c2f88be94f74e29e0c799701d3cc2c9d86f30a80`; queue, CLI and delivery fixes; required V1 tests PASS; Inventor 2027 runtime PENDING evidence reconciliation.

- **v0.8.15**, published GitHub prerelease; release truth reconciled from handover metadata; P0 scope and telemetry remediation prepared; fresh build/test/runtime and remote asset re-verification PENDING.

- **v0.8.14** - published GitHub prerelease with ZIP, EXE and MSI assets; Task 57 Help and Task 58 single-instance preset runtime PASS; Phase 1 Inventor 2027 runtime matrix PASS; installers are development self-signed.
- **v0.8.13** - published prerelease; Task #53 optional telemetry engineering and Inventor 2027 runtime PASS; network delivery disabled.
- **v0.8.12** - published prerelease; Task #52 local crash/error reporting complete and runtime-verified.
- **v0.8.11** - Group 5 remediation #47-#51, including local diagnostic logging.
- **v0.8.10** - offline Paid entitlement and isolated MSI lifecycle evidence.
- **v0.8.9** - native STL export and independent STL verification.

Historical details remain in `documents/CHANGELOG.md`, `documents/releases/` and `documents/testing/`.

## Entry points and precedence

1. `README.md` and this current source truth.
2. `documents/CURRENT.md` and `documents/HANDOFF.txt`.
3. `documents/testing/Runtime-Test-Status.txt`.
4. `documents/Release-Info.txt`, `documents/ExpertExport-Status.txt`, `documents/INDEX.md` and `documents/README.txt`.
5. `documents/releases/v0.8.16/Release-Notes-v0.8.16.md`.
6. `documents/planning/Capability-Registry-v1.0.0.json` for capability scope and V1/Later status.
7. Historical evidence under `documents/releases/v0.8.15/`, `documents/releases/v0.8.14/` and `handover/evidence/v0.8.13/`.
Historical files under `documents/history/`, `documents/archive/` and pre-sync snapshots under `documents/history/documentation-sync-20261223/` are retained for auditability and do not override current evidence.

<!-- BEGIN EXPORTEXPORT_RUNTIME_UI_20261224 -->
## Runtime UI smoke update - 2026-12-24

Status: UI_SMOKE=FAIL at test-harness window discovery; product window confirmed visible.

- Version: 0.8.14; deployed MainAddIn SHA256: AB4CF0D2DB57A62C600467E75771A0073B08C647BF6A2212C2214542EFFAA80D.
- Windows/Inventor 2027 activation: PASS; all four Expert Export modules loaded.
- UI tests: PASS; 148 executed, 148 passed, 0 failed.
- Apprentice assistant UI smoke: FAIL at UIA top-level window discovery.
- Win32 window probe: PASS; Expert Export 0.8.14 exists, visible=True, enabled=True, HWND=5638088.
- Root cause: the UIA root enumeration omitted the Inventor-owned WPF window; product window creation succeeded.
- Apprentice V1 boundary: PASS; Apprentice COM remains disabled.
- Next step: add a Win32 top-level window fallback to scripts/lib/InventorUiAutomation.psm1 and rerun the smoke.
- This commit does not push, tag, publish a release, publish an installer or submit to Marketplace.
<!-- END EXPORTEXPORT_RUNTIME_UI_20261224 -->

<!-- BEGIN EXPORTEXPORT_RELEASE_ASSETS_20261224 -->
## v0.8.14 release assets

- ExpertExport-Release-0.8.14.zip
- ExpertExport-Setup-0.8.14.exe
- ExpertExport-Setup-0.8.14.msi
- Release: https://github.com/iddj27510/Expert-Export/releases/tag/v0.8.14
<!-- END EXPORTEXPORT_RELEASE_ASSETS_20261224 -->

<!-- EXPERT_EXPORT_RELEASE_TRUTH_0.8.15 -->
> **Historical release truth:** Expert Export 0.8.15 (`v0.8.15`) is published as a GitHub prerelease.
> Release: https://github.com/iddj27510/Expert-Export/releases/tag/v0.8.15
> Release commit: `d877aef967152b4b8a4d0ed82141a04e93f71b9b`
> Installers: `ExpertExport-Release-0.8.15.zip`, `ExpertExport-Setup-0.8.15.exe`, `ExpertExport-Setup-0.8.15.msi`
<!-- END_EXPERT_EXPORT_RELEASE_TRUTH_0.8.15 -->

Release commit: d877aef967152b4b8a4d0ed82141a04e93f71b9b
Publication evidence: documents/releases/v0.8.15/Publication-20261224.md

EXPERTEXPORT_ASYNC_SCOPE_PATCH_20261226
Timestamp UTC: 2026-12-26T10:23:14Z
HEAD: a168cd9170eeac4bcf7082393649edb55235e9e9
Branch: feat/quick-status-accessibility-20261226_005000
Build: Release net48, 0 warnings, 0 errors
Engine tests: 982 passed, 0 failed, 0 skipped
UI tests: 182 passed, 0 failed, 7 skipped, 189 total
Localization: 386 keys, 12 supported cultures
Serbian partial: expected, 55 keys, includes Preview cancelled.
Inventor runtime: NOT_RUN
MainAddIn SHA256: B7C8990B0DA4BBD078CC282894EDEAF418C492C0C58CC484269ADEA459DE7C3B
UI SHA256: E69F3E8CDC5A37265E258ACDE8EFA8EDAEA2D4017469CAF39C242C47407E83C0
Engines SHA256: 889732F02F15305A8D8AB415628EDEC728E9AC1F41A424990A8FB06C503E5CB1
Core SHA256: 0A69B0CB5C5AAE49A1A0617FDC3D0AF2662EF6A2CEC8BCEBAB38EC4F110CC184
Project scope preview is asynchronous. Cancel remains responsive during filesystem enumeration. Inventor COM stays on the STA UI thread. Task.Run is used only for filesystem enumeration with UI synchronization.

EXPERTEXPORT_SQLITE_PROVIDER_DEPLOY_FIX_20261226
Runtime acceptance: NOT_RUN
Finding: Release output already contains SQLitePCLRaw.provider.dynamic_cdecl 2.1.12.3116. The current plugin folder is the rolled-back state and lacks the provider.
Fix: deploy-time SQLite file verification, provider assembly version check and activation log guard in the runtime harness.
Build: Release PASS. Engine 982/982. UI 182 passed, 7 skipped.
MainAddIn SHA256: B7C8990B0DA4BBD078CC282894EDEAF418C492C0C58CC484269ADEA459DE7C3B
UI SHA256: E69F3E8CDC5A37265E258ACDE8EFA8EDAEA2D4017469CAF39C242C47407E83C0
Engines SHA256: 889732F02F15305A8D8AB415628EDEC728E9AC1F41A424990A8FB06C503E5CB1
Core SHA256: 0A69B0CB5C5AAE49A1A0617FDC3D0AF2662EF6A2CEC8BCEBAB38EC4F110CC184
Next: pokrenuti guarded Inventor 2027 Project scope acceptance sa -RunRuntime samo nakon eksplicitne potvrde.

EXPERTEXPORT_ADDIN_REGISTRATION_FIX_20261226
Previous runtime: FAIL at 2026-12-26T11:23:16Z.
Failure: ExpertExport add-in was not registered in Inventor.
SQLite deploy: PASS. Provider, batteries, core and native e_sqlite3 were present during deploy.
Fix: poll ApplicationAddIns for 30 seconds during Inventor startup, report ADDIN_COUNT and identities, validate the .addin manifest before Inventor starts.
Runtime acceptance: NOT_RUN for the next attempt.
Next: rerun guarded Inventor 2027 Project scope acceptance only after explicit approval.

EXPERTEXPORT_MANIFEST_VALIDATION_FIX_20261226
Previous runtime: FAIL at 2026-12-26T11:25:52Z.
Failure: harness reported no AddIn node in ExpertExport.Inventor.addin before Inventor started.
SQLite deploy: PASS.
Fix: read the manifest with BOM-aware ReadAllText, report root/namespace/node count, and let Inventor prove registration instead of rejecting on strict XPath.
Runtime acceptance: NOT_RUN for the next attempt.
Next: rerun guarded Inventor 2027 Project scope acceptance only after explicit approval.

EXPERTEXPORT_ADDIN_IDENTITY_FIX_20261226
Previous runtime: FAIL at 2026-12-26T11:27:14Z.
Failure: ADDIN_COUNT=73 and the list contained "Professional batch export for Inventor. Expert Export", but the harness searched for "ExpertExport" without a space.
SQLite deploy: PASS. Manifest root=Addin and addInNodes=1.
Fix: match Expert Export with an optional space and the stable description.
Runtime acceptance: NOT_RUN for the next attempt.
Next: rerun guarded Inventor 2027 Project scope acceptance only after explicit approval.

EXPERTEXPORT_INVENTOR_ASSEMBLY_CONTEXT_FIX_20261226
Previous runtime: FAIL at 2026-12-26T11:31:13Z.
Root cause: ExpertExport.Inventor.addin had UseInventorAssemblyContext=true. Inventor 2027 used the shared Inventor assembly context and did not resolve the add-in-local SQLitePCLRaw provider.
Evidence: one manifest, one MainAddIn DLL, provider next to MainAddIn, provider assembly version 2.1.12.3116, provider load PASS, no Zone.Identifier.
Fix: UseInventorAssemblyContext=0 in the source manifest, explicit manifest copy during deploy, and deploy-time validation of value 0.
Build: Release PASS. Engine tests PASS. UI tests PASS.
Runtime acceptance: NOT_RUN for the next attempt.
Next: rerun guarded Inventor 2027 Project scope acceptance only after explicit approval.

EXPERTEXPORT_MANIFEST_SCOPE_CLEANUP_20261226
Cleanup: historical .local-evidence, artifacts, backups and installer/wix/stage manifests were restored from the pre-change backup.
Kept updated: root ExpertExport.Inventor.addin and installer/manifests/ExpertExport-2022..2027.addin only.
Runtime harness: now deploys only the root ExpertExport.Inventor.addin and validates UseInventorAssemblyContext=0.
Runtime acceptance: NOT_RUN.

EXPERTEXPORT_SQLITE_PRELOAD_FIX_20261226
Previous runtime: FAIL at 2026-12-26T11:35:52Z even with UseInventorAssemblyContext=0.
Root cause: SQLitePCLRaw.provider.dynamic_cdecl is loaded dynamically by name and is not automatically probed by the isolated Inventor load context.
Fix: StandardAddInServer static constructor explicitly loads SQLitePCLRaw.core, SQLitePCLRaw.batteries_v2 and SQLitePCLRaw.provider.dynamic_cdecl from the add-in folder before Microsoft.Data.Sqlite initializes.
Build: Release PASS. Engine tests PASS. UI tests PASS.
MainAddIn SHA256: B7C8990B0DA4BBD078CC282894EDEAF418C492C0C58CC484269ADEA459DE7C3B
Runtime acceptance: NOT_RUN for the next attempt.
Next: rerun guarded Inventor 2027 Project scope acceptance only after explicit approval.

EXPERTEXPORT_INVENTOR2027_NET10_DEPLOY_FIX_20261226
Previous runtime: FAIL at 2026-12-26T11:39:52Z with MissingMethodException in SQLitePCLRaw.provider.dynamic_cdecl.
Root cause: Inventor 2027 runs on .NET 10, but the acceptance harness deployed the net48 build.
Fix: runtime harness now deploys src/MainAddIn/bin/Release/net10.0-windows.
Source: explicit SQLitePCLRaw preload is retained only for the net48 target under #if NET48.
Manifest scope: Inventor 2022-2026 installer manifests restored; Inventor 2027 keeps UseInventorAssemblyContext=0.
Build: Release PASS. Engine tests PASS. UI tests PASS.
MainAddIn SHA256: B7C8990B0DA4BBD078CC282894EDEAF418C492C0C58CC484269ADEA459DE7C3B
Runtime acceptance: NOT_RUN for the next attempt.
Next: rerun guarded Inventor 2027 Project scope acceptance only after explicit approval.

EXPERTEXPORT_INVENTOR2027_SINGLE_OUTPUT_DEPLOY_FIX_20261226
Previous failure: the Engines project has no net10.0-windows output directory.
Fix: the runtime harness now sources MainAddIn, UI, Engines and Core DLLs from MainAddIn/bin/Release/net10.0-windows.
Verification: all four DLLs exist in that directory and match the expected SHA256 values.
Runtime acceptance: NOT_RUN for the next attempt.
Next: rerun guarded Inventor 2027 Project scope acceptance only after explicit approval.

EXPERTEXPORT_RUNTIME_HARNESS_UI_ROLLBACK_FIX_20261226
Previous runtime: add-in activation and SQLite initialization PASS; UI automation selected ExpertExportTab_PanelBarScrollViewer instead of the launcher button.
UI fix: launcher search now requires InvokePattern and logs the selected automation element.
Rollback fix: Stop-Inventor waits for process exit, force-stops only the harness-started process if required, and plugin folder removal retries up to 10 times.
Runtime acceptance: NOT_RUN for the next attempt.
Next: rerun guarded Inventor 2027 Project scope acceptance only after explicit approval.

EXPERTEXPORT_RUNTIME_HARNESS_SCOPE_WINDOW_FIX_20261226
Previous runtime: launcher button was found and invoked; Inventor exit and plugin rollback passed.
Remaining issue: the launcher opens MainWindow, while the harness searched directly for ExportScopeWindow.
UI flow fix: invoke ExpertExport_ExportScopeBtn first, then locate ExpertExport_ExportScopeWindow by AutomationId.
Runtime acceptance: NOT_RUN for the next attempt.
Next: rerun guarded Inventor 2027 Project scope acceptance only after explicit approval.

EXPERTEXPORT_RUNTIME_HARNESS_TOP_LEVEL_WINDOW_FIX_20261226
Previous runtime: launcher invocation passed; Inventor exit and plugin rollback passed.
Remaining issue: searching Descendants from AutomationElement.RootElement raised ElementNotAvailableException.
UI flow fix: enumerate top-level windows for the Inventor process, locate the ExpertExport main window by its Scope Preview button, search only within that window, then locate ExportScopeWindow by AutomationId among top-level windows.
Runtime acceptance: NOT_RUN for the next attempt.
Next: rerun guarded Inventor 2027 Project scope acceptance only after explicit approval.

EXPERTEXPORT_RUNTIME_HARNESS_SETTINGS_LAUNCHER_FIX_20261226
Previous runtime: launcher invocation passed, but the selected button was QuickExport named Expert Export, so MainWindow did not open.
Launcher fix: select the Settings command by accessible name first, with an AutomationId containing Settings as fallback.
Inventor exit and plugin rollback remained PASS.
Runtime acceptance: NOT_RUN for the next attempt.
Next: rerun guarded Inventor 2027 Project scope acceptance only after explicit approval.

EXPERTEXPORT_RUNTIME_HARNESS_MAIN_WINDOW_TITLE_FIX_20261226
Source contract confirmed: Settings display name is Expert Export, Settings internal name is ExpertExport_RunBtn, Quick Export display name is Quick Export, and MainWindow title is Expert Export 0.8.15.
Previous runtime: searching for a Settings text label selected the wrong UI element; MainWindow was not found.
UI flow fix: select the Settings launcher by accessible name Expert Export, locate MainWindow by title, then invoke ExpertExport_ExportScopeBtn and locate ExpertExport_ExportScopeWindow.
Inventor exit and plugin rollback remained PASS.
Runtime acceptance: NOT_RUN for the next attempt.
Next: rerun guarded Inventor 2027 Project scope acceptance only after explicit approval.

EXPERTEXPORT_RUNTIME_HARNESS_COM_SETTINGS_FIX_20261226
Runtime log confirmed activation PASS but no ExecuteCommand entry after UIA InvokePattern on the Settings ribbon button.
Root cause: UIA InvokePattern does not execute Inventor ribbon commands in this host.
Fix: execute ExpertExport_RunBtn through Inventor COM ButtonDefinition.Execute inside the harness, where the Inventor COM session exists.
Inventor exit and plugin rollback remained PASS.
Runtime acceptance: NOT_RUN for the next attempt.
Next: rerun guarded Inventor 2027 Project scope acceptance only after explicit approval.

EXPERTEXPORT_RUNTIME_HARNESS_SCOPE_KEYBOARD_FIX_20261226
Runtime reached MainWindow and found Scope Preview, but UIA InvokePattern did not open ExportScopeWindow.
Source confirms OpenExportScope creates ExportScopeWindow and calls ShowDialog.
Fix: focus MainWindow and invoke its existing Ctrl+Shift+E key binding for OpenExportScopeCommand.
Inventor COM Settings execution remains active.
Inventor exit and plugin rollback remained PASS.
Runtime acceptance: NOT_RUN for the next attempt.
Next: rerun guarded Inventor 2027 Project scope acceptance only after explicit approval.

EXPERTEXPORT_RUNTIME_HARNESS_SCOPE_STATUS_DIAGNOSTIC_20261226
Runtime reached MainWindow and Scope Preview, but neither UIA InvokePattern nor Ctrl+Shift+E opened ExportScopeWindow.
OpenExportScope catches exceptions and writes the message to MainWindow StatusText.
Recovery restored the harness from ExpertExport-RuntimeHarness-ScopeStatus-Backup-20261226_184403.zip after a regex patch damaged a do/while block.
Diagnostic patch records Scope Preview enabled/offscreen state, MainWindow scope/error text and Inventor top-level windows before failure.
No product code or build output changed.
Inventor exit and plugin rollback remained PASS.
Runtime acceptance: NOT_RUN for the next diagnostic attempt.
Next: rerun guarded Inventor 2027 Project scope acceptance only after explicit approval.

EXPERTEXPORT_RUNTIME_HARNESS_SCOPE_WIN32_FIX_20261226
Runtime diagnostics showed Scope Preview enabled and onscreen, Ctrl+Shift+E sent, and MainWindow status remained Opening export scope preview without an error.
This indicates ShowDialog may be open while UIA desktop and MainWindow descendant searches do not expose the modal window.
Fix: add Win32 EnumWindows fallback by Inventor process id and Export Scope title, then create the UIA element with AutomationElement.FromHandle.
No product code or build output changed.
Inventor exit and plugin rollback remained PASS.
Runtime acceptance: NOT_RUN for the next attempt.
Next: rerun guarded Inventor 2027 Project scope acceptance only after explicit approval.

EXPERTEXPORT_RUNTIME_HARNESS_PROJECT_SCOPE_COMBO_FIX_20261226
Runtime found ExpertExport_ExportScopeWindow through the Win32 fallback.
Set-ProjectScope used a broad regex and selected ExpertExport_ScopeProjectStatus text instead of the Project option.
XAML confirms the root selector is ComboBox ExpertExport_ScopeRootKind and the option is ListItem Active Project.
Fix: expand ExpertExport_ScopeRootKind, select Active Project, then read ExpertExport_ScopeProjectStatus.
No product code or build output changed.
Inventor exit and plugin rollback remained PASS.
Runtime acceptance: NOT_RUN for the next attempt.
Next: rerun guarded Inventor 2027 Project scope acceptance only after explicit approval.

EXPERTEXPORT_RUNTIME_HARNESS_PROJECT_SCOPE_LISTITEM_FIX_20261226
Runtime found ExpertExport_ExportScopeWindow through the Win32 fallback.
Set-ProjectScope expanded ExpertExport_ScopeRootKind but matched the Active Project TextBlock instead of its ListItem.
Fix: find ControlType.ListItem named Active Project, select it through SelectionItemPattern, then read ExpertExport_ScopeProjectStatus.
No product code or build output changed.
Inventor exit and plugin rollback remained PASS.
Runtime acceptance: NOT_RUN for the next attempt.
Next: rerun guarded Inventor 2027 Project scope acceptance only after explicit approval.

EXPERTEXPORT_RUNTIME_HARNESS_PROJECT_SCOPE_LISTITEM_FIX_V2_20261226
Runtime found ExpertExport_ExportScopeWindow through the Win32 fallback.
The first ListItem patch skipped because its detection string already existed from the ComboBox patch.
Fix: use a unique ListItem marker and replace Set-ProjectScope with ControlType.ListItem selection, then read ExpertExport_ScopeProjectStatus.
No product code or build output changed.
Inventor exit and plugin rollback remained PASS.
Runtime acceptance: NOT_RUN for the next attempt.
Next: rerun guarded Inventor 2027 Project scope acceptance only after explicit approval.

EXPERTEXPORT_RUNTIME_HARNESS_PROJECT_SCOPE_KEYBOARD_FIX_20261226
Runtime found ExpertExport_ExportScopeWindow through the Win32 fallback.
The Active Project ListItem did not expose SelectionItemPattern in this WPF ComboBox.
Fix: focus ExpertExport_ScopeRootKind, expand it, send End and Enter to select the last option Active Project, then read ExpertExport_ScopeProjectStatus.
No product code or build output changed.
Inventor exit and plugin rollback remained PASS.
Runtime acceptance: NOT_RUN for the next attempt.
Next: rerun guarded Inventor 2027 Project scope acceptance only after explicit approval.

EXPERTEXPORT_RUNTIME_HARNESS_EDITION_WINDOW_FIX_V2_20261226
Runtime selected Active Project and read the Project status successfully.
The Free edition check failed because it searched only ExpertExport_ExportScopeWindow.
The edition summary is displayed in the ExpertExport main window.
Fix: search the scope window and all ExpertExport top-level windows for the same Inventor process.
No product code or build output changed.
Inventor exit and plugin rollback remained PASS.
Runtime acceptance: NOT_RUN for the next attempt.
Next: rerun guarded Inventor 2027 Project scope acceptance only after explicit approval.

EXPERTEXPORT_RUNTIME_HARNESS_EDITION_ABOUT_FIX_V3_20261226
Runtime selected Active Project and read the Project status successfully.
The Free edition check failed because MainWindow and ScopeWindow do not display the edition.
AboutWindow displays EditionTextBlock and LicenseStatusTextBlock.
Fix: open About from ExpertExport_AboutBtn, read EditionTextBlock, verify Free or Pro, close About, then open Scope.
No product code or build output changed.
Inventor exit and plugin rollback remained PASS.
Runtime acceptance: NOT_RUN for the next attempt.
Next: rerun guarded Inventor 2027 Project scope acceptance only after explicit approval.

EXPERTEXPORT_RUNTIME_HARNESS_EDITION_ABOUT_FIX_V4_20261226
Runtime selected Active Project and read the Project status successfully.
The Free edition check failed because MainWindow and ScopeWindow do not display the edition.
AboutWindow displays EditionTextBlock and LicenseStatusTextBlock.
Fix: initialize the existing Win32 helper, open About from ExpertExport_AboutBtn, read EditionTextBlock, verify Free or Pro, close About, then open Scope.
No product code or build output changed.
Inventor exit and plugin rollback remained PASS.
Runtime acceptance: NOT_RUN for the next attempt.
Next: rerun guarded Inventor 2027 Project scope acceptance only after explicit approval.

EXPERTEXPORT_RUNTIME_HARNESS_EDITION_ABOUT_FIX_V5_20261226
Runtime selected Active Project and read the Project status successfully.
The Free edition check failed because MainWindow and ScopeWindow do not display the edition.
AboutWindow displays EditionTextBlock and LicenseStatusTextBlock.
Fix v5: force replacement of Assert-FreeEdition so it initializes the existing Win32 helper before opening About, then reads EditionTextBlock and closes About before Scope.
No product code or build output changed.
Inventor exit and plugin rollback remained PASS.
Runtime acceptance: NOT_RUN for the next attempt.
Next: rerun guarded Inventor 2027 Project scope acceptance only after explicit approval.

EXPERTEXPORT_RUNTIME_HARNESS_EDITION_ABOUT_FIX_V6_20261226
Runtime selected Active Project and read the Project status successfully.
The Free edition check failed because MainWindow and ScopeWindow do not display the edition.
AboutWindow displays EditionTextBlock and LicenseStatusTextBlock.
Fix v6: discover the ExpertExport main window through UIA by ExpertExport_AboutBtn, open About, read EditionTextBlock, close About, then open Scope. Win32 remains the About window fallback.
No product code or build output changed.
Inventor exit and plugin rollback remained PASS.
Runtime acceptance: NOT_RUN for the next attempt.
Next: rerun guarded Inventor 2027 Project scope acceptance only after explicit approval.

EXPERTEXPORT_RUNTIME_HARNESS_EDITION_ABOUT_FIX_V7_20261226
Runtime selected Active Project and read the Project status successfully.
The Free edition check failed because MainWindow and ScopeWindow do not display the edition.
AboutWindow displays EditionTextBlock and LicenseStatusTextBlock.
Fix v7: remove the premature standalone edition call, reuse the MainWindow opened by Open-ExpertExportWindow, verify edition through About, close About, then continue to Scope.
No product code or build output changed.
Inventor exit and plugin rollback remained PASS.
Runtime acceptance: NOT_RUN for the next attempt.
Next: rerun guarded Inventor 2027 Project scope acceptance only after explicit approval.

EXPERTEXPORT_RUNTIME_HARNESS_FREE_EDITION_ISOLATION_V9_20261226
Runtime reached the About window and correctly detected the persisted Pro licence.
EntitlementService supports EXPERTEXPORT_LICENSE_PATH and EXPERTEXPORT_LICENSE_STATE_PATH.
Fix: for ExpectedEdition Free, point both variables to nonexistent per-run paths before Inventor starts.
The real licence file is not modified. Original process environment values are restored in the final finally block.
No product code or build output changed.
Inventor exit and plugin rollback remained PASS.
Runtime acceptance: NOT_RUN for the next attempt.
Next: rerun guarded Inventor 2027 Project scope acceptance only after explicit approval.

EXPERTEXPORT_RUNTIME_HARNESS_SCOPE_CANCEL_DIAGNOSTIC_V10_20261226
Free edition, About, Scope and Active Project selection passed.
Preview started, but the Cancel button was not observed as enabled.
The fixture already contains 2500 supported .ipt paths and the collector yields asynchronously.
Fix: subscribe to the UIA IsEnabled property before Preview, start Preview inside the cancellation test, poll every 5 ms, and dump Scope text if Cancel never enables.
No product code or build output changed.
Inventor exit and plugin rollback remained PASS.
Runtime acceptance: NOT_RUN for the next attempt.
Next: rerun guarded Inventor 2027 Project scope acceptance only after explicit approval.

EXPERTEXPORT_RUNTIME_HARNESS_SCOPE_CANCEL_DIAGNOSTIC_V11_20261226
Free edition, About, Scope and Active Project selection passed.
Preview started, but the Cancel button was not observed as enabled.
The fixture already contains 2500 supported .ipt paths and the collector yields asynchronously.
Fix v11: use a typed AutomationPropertyChangedEventHandler, register it before Preview, start Preview inside the cancellation test, poll every 5 ms, remove the handler correctly, and dump Scope text if Cancel never enables.
No product code or build output changed.
Inventor exit and plugin rollback remained PASS.
Runtime acceptance: NOT_RUN for the next attempt.
Next: rerun guarded Inventor 2027 Project scope acceptance only after explicit approval.

EXPERTEXPORT_RUNTIME_HARNESS_SCOPE_CANCEL_DIAGNOSTIC_V12_20261226
Free edition, About, Scope and Active Project selection passed.
Preview started, but the Cancel button was not observed as enabled.
The fixture already contains 2500 supported .ipt paths and the collector yields asynchronously.
Fix v12: force replacement with a typed AutomationPropertyChangedEventHandler, register it before Preview, start Preview inside the cancellation test, poll every 5 ms, remove the handler correctly, and dump Scope text if Cancel never enables.
No product code or build output changed.
Inventor exit and plugin rollback remained PASS.
Runtime acceptance: NOT_RUN for the next attempt.
Next: rerun guarded Inventor 2027 Project scope acceptance only after explicit approval.

EXPERTEXPORT_RUNTIME_HARNESS_SCOPE_CANCEL_DIAGNOSTIC_V13_20261226
Free edition, About, Scope and Active Project selection passed.
Preview started, but the Cancel button was not observed as enabled.
The fixture already contains 2500 supported .ipt paths and the collector yields asynchronously.
Fix v13: remove the incompatible UIA event API, start Preview inside the cancellation test, poll IsEnabled every 1 ms, and dump Scope text if Cancel never enables.
No product code or build output changed.
Inventor exit and plugin rollback remained PASS.
Runtime acceptance: NOT_RUN for the next attempt.
Next: rerun guarded Inventor 2027 Project scope acceptance only after explicit approval.

EXPERTEXPORT_RUNTIME_HARNESS_PROJECT_WORKSPACE_FIX_V14_20261227
Free edition, About, Scope and Active Project selection passed.
Preview completed immediately with: Active project has no workspace path.
The Cancel button therefore never became enabled.
Fix v14: explicitly set DesignProject.WorkspacePath, activate the project, and verify the path is non-empty before Preview.
No product code or build output changed.
Inventor exit and plugin rollback remained PASS.
Runtime acceptance: NOT_RUN for the next attempt.
Next: rerun guarded Inventor 2027 Project scope acceptance only after explicit approval.

EXPERTEXPORT_RUNTIME_HARNESS_PROJECT_FILE_SAVE_FIX_V15_20261227
Free edition, About, Scope and Active Project selection passed.
The runtime project file was not present after Inventor exit.
Preview still reported: Active project has no workspace path.
Fix v15: call DesignProject.SetCustomSection to persist the .ipj file, then verify the file exists before Preview.
No product code or build output changed.
Inventor exit and plugin rollback remained PASS.
Runtime acceptance: NOT_RUN for the next attempt.
Next: rerun guarded Inventor 2027 Project scope acceptance only after explicit approval.

EXPERTEXPORT_RUNTIME_HARNESS_PROJECT_SCOPE_UIA_SELECT_V16_20261227
Free edition, About, Scope and Active Project selection passed.
The project workspace and project paths are now correct.
Preview still ran for Active Assembly Tree because End+Enter did not change the bound selection.
Fix v16: select Active Project through UIA SelectionItemPattern and verify the selected item before Preview.
No product code or build output changed.
Inventor exit and plugin rollback remained PASS.
Runtime acceptance: NOT_RUN for the next attempt.
Next: rerun guarded Inventor 2027 Project scope acceptance only after explicit approval.

EXPERTEXPORT_INVENTOR2027_PROJECT_SCOPE_ACCEPTANCE_PASS_V18_20261227_060400
Mode: GUARDED_INVENTOR_2027_PROJECT_SCOPE_ACCEPTANCE
Expected edition: Free
EDITION_VALUE=Free
PROJECT_SCOPE_SELECTED_ITEMS=Active Project
PROJECT_SCOPE_UIA_SELECT=PASS
CANCEL_OBSERVED_STATE=enabled=True
CANCEL_RESPONSE_MS=208
PROJECT_SCOPE_CANCEL=PASS
PROJECT_SCOPE_RESPONSIVENESS=PASS
RUNTIME_ACCEPTANCE=PASS
FREE_EDITION_ISOLATION_RESTORE=PASS
INVENTOR_EXIT=PASS
PLUGIN_ROLLBACK=PASS
INVENTOR_RUNTIME=PASS
CLIPBOARD_READBACK=PASS
Evidence: D:\projects\Autodesk\Add-in\ExpertExport\.local-evidence\Inventor2027-ProjectScope-Acceptance-20261227_055935
Fixture: D:\www\ExpertExport-Inventor2027-ProjectScope-Fixture-20261227_055935
No commit, push, tag, release or installer action.

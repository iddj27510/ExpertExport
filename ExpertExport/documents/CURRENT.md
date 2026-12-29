# Expert Export - Current State

=== EXPERT EXPORT LATEST CONFIRMED STATE 0.8.16 / CLEAN HEAD BASELINE / UI R8 BUILD_TEST_PASS / R8 RUNTIME PENDING ===
LATEST_TIMESTAMP_UTC=2026-12-29T06:53:26Z
DOCUMENTATION_REFRESH_TIMESTAMP=2026-12-29T06:53:26Z
CURRENT_SOURCE_HEAD=162135791ea6ce0676ec62bbf26dd3729ed6b174
DOCUMENTED_SOURCE_HEAD=162135791ea6ce0676ec62bbf26dd3729ed6b174
CURRENT_BRANCH=fix/sbom-raw-nupkg-hash-20261228_231125
TAGGED_SOURCE_COMMIT=c2f88be94f74e29e0c799701d3cc2c9d86f30a80
RELEASE_STATE=EXISTING_TAG / CLEAN_HEAD_BASELINE_VERIFIED / UI_R8_BUILD_TEST_PASS_RUNTIME_PENDING / SOURCE_DIRTY_PRESERVED / NOT_PUBLISHED
V0.8.16_PUBLICATION=PENDING
PUBLISHED_RELEASE=v0.8.15 GitHub prerelease (historical)
COMMIT=NONE
PUSH=NONE
TAG=NONE
RELEASE=NONE
RELEASE_DEPLOY=NONE
INSTALLER=NONE
APPBUNDLE=NONE
MARKETPLACE_ACTION=NONE
MARKETPLACE_SUBMISSION=NOT_APPROVED
PRIVATE_KEY_EXPORT=NONE
PAID_SERVICES=NONE

BASELINE_CLEAN_HEAD_BUILD_TEST=PASS | version=0.8.16 | evidence=D:\www\ExpertExport-CleanHeadRebuild-20261229_001300
BASELINE_CLEAN_HEAD_ENGINE_FULL=PASS | total=1017 passed=1017 failed=0 not_executed=0
BASELINE_CLEAN_HEAD_UI_FULL=PASS | total=199 passed=192 failed=0 not_executed=7
BASELINE_CLEAN_HEAD_REQUIRED_V1=PASS | Engine 1016/1016; UI 180/180; 0 failed; 0 notExecuted
BASELINE_INVENTOR_2027_CLEAN_HEAD_RUNTIME=PASS | evidence=D:\www\ExpertExport-Inventor2027CleanHeadRuntime-20261229_001502
BASELINE_RUNTIME_WRAPPER_VALIDATION=FAIL_MARKER_MISMATCH_CONFIRMED | child RESULT=PASS; saved-evidence acceptance PASS
BASELINE_PLUGIN_ROLLBACK=PASS

UI_R7=SUPERSEDED_BY_R8
UI_R8_WORKTREE=D:\www\ExpertExport-UI-Worktree-AutoCollectAlwaysOn-20261229_064809
UI_R8_BRANCH=ui/auto-collect-always-on-20261229_064809
UI_R8_HEAD=fdbb992d5dab4c50b7b5c1f3a23c94770f9321b6
UI_R8_WORKTREE_STATUS=DIRTY_PRESERVED | expected_paths=48
UI_R8_EVIDENCE=D:\www\ExpertExport-WindowsUiRefresh-WCAG-20261229_065125
UI_R8_BUILD=PASS
UI_R8_ENGINE_TESTS=PASS | total=1022 passed=1022 failed=0 not_executed=0
UI_R8_UI_REQUIRED_TESTS=PASS | total=185 passed=185 failed=0 not_executed=0
UI_R8_WCAG_AA_TESTS=PASS | total=9 passed=9 failed=0 not_executed=0
UI_R8_UI_AUTOMATION_TESTS=PASS | total=14 passed=14 failed=0 not_executed=0
UI_R8_PUBLISH=PASS
UI_R8_MESSAGEBOX_COUNT=0
UI_R8_QUICK_SETTINGS_RIBBON=PASS
UI_R8_QUICK_EXPORT_ZERODOC=PASS
UI_R8_AUTO_COLLECT=ALWAYS_ON | checkbox removed | manual Collect retained
UI_R8_DEPLOY=PASS | target=C:\ProgramData\Autodesk\ApplicationPlugins\ExpertExport-2027
UI_R8_DEPLOY_BACKUP=D:\www\ExpertExport-PluginBackup-20261229_065326
UI_R8_DEPLOY_MAINADDIN_SHA256=47628761079dec1c980caa4feb7771e00b124d82ae404c81d64971d1b89f6774
UI_R8_DEPLOY_CORE_SHA256=22f630b9288f51d953b5971acce2b695770fae32db78d94e8e29738b8a665e43
UI_R8_DEPLOY_UI_SHA256=f75429d224d46b04c186af30e0e7581455ff3b944ade407e4c522f51d34bb54c
UI_R8_DEPLOY_ENGINES_SHA256=d45a574de7d1e5f52abd8cbf26ceb4aeceb480a96cfbee9fad8a1a26de50d2c0
UI_R8_DELIVERY_ZIP=D:\www\ExpertExport-UiExperience-QuickSettings-Compact-AutoCollectAlwaysOn-Delivery-20261229_064809.zip
UI_R8_DELIVERY_ZIP_SHA256=df0abcf9b94aac17621be5aea3aed87def01437147dc2fddb3aa6a120dfa2657
UI_R8_PATCH_SHA256=82baee8d28592dd98ab14f3137aba4e5c16033259625a34a03d259763a1e0870
UI_R8_RUNTIME=PENDING_NOT_RUN
INVENTOR_RUNTIME=PENDING_NOT_RUN | scope=R8 UI refresh
INSTALLER_BUILD=PENDING_NOT_RUN

WORKTREE=DIRTY
DIRTY_FILES=41
SOURCE_DIRTY_PRESERVED=true

MANUAL_REVIEW=COMPLETE_FOR_COLLECTED_SCOPE
SECURITY_AUDIT=DRAFT_NOT_PASS
SECRETS_SCAN=PENDING_RELEASE_GATE
SBOM_HASH_EVIDENCE=PENDING_RELEASE_GATE
SEC01_SEC03_REMEDIATION=REMEDIATED_VERIFIED_WORKING_TREE
SEC04_SEC15_REMEDIATION=COMMITTED_VERIFIED_WITH_OPEN_GATES
SEC13_CERTIFICATE_CLASSIFICATION=SELF_SIGNED_DEV_TEST_ONLY
SEC13_RECOVERY_TEST=N/A_UNSIGNED_FREE_RELEASE
SEC13_ROTATION_POLICY=N/A_UNSIGNED_FREE_RELEASE
PRODUCTION_SIGNING=BLOCKED_NOT_REQUIRED_FOR_UNSIGNED_RELEASE
FORMAL_CLOSURE_SEC01_SEC03=OPEN
VAULT_RUNTIME=OPEN
RELEASE_CONSISTENCY=FAIL_OPEN_GATES
PRODUCTION_READINESS=FAIL_OPEN_GATES
VIRUSTOTAL=OPEN
SMARTSCREEN=OPEN
LEGAL_REVIEW=OPEN
MARKETPLACE_LEGAL=OPEN
GITHUB_ACTIONS=BLOCKED | account billing/spending-limit blocker remains
TELEMETRY_NETWORK_DELIVERY=DISABLED
EVIDENCE_COMPLETE=False
RELEASE_READINESS=BLOCKED_OPEN_GATES
NEXT_1=Start Inventor 2027 and verify R8 Quick Settings has no Auto Collect checkbox.
NEXT_2=Verify document, folder, subfolder and assembly changes refresh candidates automatically and manual Collect works.
NEXT_3=Verify Quick Export and Quick Settings in ZeroDoc, folder-only flow and unchanged document flow.
NEXT_4=Verify consistent WPF windows and zero MessageBox usage, then record actual runtime evidence.
NEXT_5=Keep release gates open; do not tag or release.
NEXT=Perform R8 Inventor 2027 visual/runtime verification. Build/test PASS is not runtime proof.
=== END LATEST CONFIRMED STATE ===

## Source and release truth

- Current source version: **v0.8.16 clean HEAD baseline verified; UI R8 build/test PASS and runtime PENDING**.
- Current source and documented HEAD: `162135791ea6ce0676ec62bbf26dd3729ed6b174`.
- Branch: `fix/sbom-raw-nupkg-hash-20261228_231125`.
- Existing v0.8.16 tag: `c2f88be94f74e29e0c799701d3cc2c9d86f30a80`.
- Release state: **EXISTING_TAG / CLEAN_HEAD_BASELINE_VERIFIED / UI_R8_BUILD_TEST_PASS_RUNTIME_PENDING / SOURCE_DIRTY_PRESERVED / NOT_PUBLISHED**.
- Source worktree: **DIRTY; 41 files; preserved**.
- Clean HEAD build/test: **PASS**.
- Inventor 2027 clean HEAD full export runtime: **PASS**.
- Required V1 on clean HEAD: Engine 1016/1016 and UI 180/180; 0 failed; 0 notExecuted.
- Full clean HEAD tests: Engine 1017/1017; UI 192 passed, 7 not executed, 199 total; 0 failed.
- Existing v0.8.5 through v0.8.16 tags, releases and assets remain immutable.

## Product policy

Expert Export uses a permanent FREE edition plus an optional one-time Paid premium edition:

- FREE: 0 USD. All implemented core export functionality, unlimited exports, no time limit, no account, no activation and no intrusive upgrade messages.
- Paid: 45 USD one-time. Includes premium automation: persistent queue, CLI submit/status/cancel and ZIP delivery.
- Paid is the definitive premium edition. Additional premium capabilities require explicit approval and are not implied by V1.
- There is no monthly or yearly subscription. The Paid licence is perpetual for the current major release; V1.x updates are included and V2 remains an optional future upgrade.
- Licensing is local and offline. Paid activation uses a signed machine-bound licence file; there is no cloud licensing, account or network activation dependency.
- Native C#, local-first and offline operation. No mandatory account, activation server, cloud backend, paid SDK or paid API.
- Release-owner constraint for this track: **PAID_SERVICES=NONE**. No Azure Artifact Signing subscription, paid certificate or other paid service is required.
- Basic redacted telemetry is limited to a legally approved allowlist. Advanced telemetry requires explicit opt-in. Network delivery remains disabled.
- Local diagnostic logging and local crash/error reports are separate from telemetry and have no network transport.
- Inventor 2027 is the primary runtime target. Inventor 2022 and later remain supported build targets with runtime evidence tracked per version.
- Vault Client Basic is a supported detection target. Core export does not require Vault and Vault integration remains Later premium scope.
- Tampered licences and licences issued for another machine are rejected and the runtime falls back to FREE.

## Security review and remediation

- `MANUAL_REVIEW=COMPLETE_FOR_COLLECTED_SCOPE`.
- `SECURITY_AUDIT=DRAFT_NOT_PASS`.
- Findings: 15 total; SEC-01 to SEC-12 and SEC-14 to SEC-15 committed and verified with open gates; SEC-13 ACL hardening PASS.
- SEC-01 support-bundle path containment: `REMEDIATED_VERIFIED_WORKING_TREE`.
- SEC-02 MachineGuid fail-closed licence binding: `REMEDIATED_VERIFIED_WORKING_TREE`.
- SEC-03 machine name removed from default support bundle: `REMEDIATED_VERIFIED_WORKING_TREE`.
- `REGRESSION_TESTS_SEC01_SEC03=PASS`; `REMEDIATION_DIFF_CHECK=PASS`.
- `POST_CHANGE_SECURITY_SCAN=PASS_WITH_NUGET_WARNING`; formal closure SEC-01-SEC-03 PENDING.
- SEC-04-SEC-15: `COMMITTED_VERIFIED_WITH_OPEN_GATES`.
- SEC-13 original before-backup audit: PASS; 3 files.
- `SEC13_RECOVERY_TEST=N/A_UNSIGNED_FREE_RELEASE`.
- `SEC13_ROTATION_POLICY=N/A_UNSIGNED_FREE_RELEASE`.
- `SEC13_CUSTODY_EVIDENCE=PENDING`; no production signing key exists.
- `SEC13_PRODUCTION_SIGNING_DECISION=BLOCKED_NOT_REQUIRED_FOR_UNSIGNED_RELEASE`.
- `PAID_SERVICES=NONE`.
- Evidence: `ExpertExport-Manual-Security-Review-20261228.md`, `ExpertExport-Security-Audit-Evidence-Index-v4-20261228.md`, `ExpertExport-Security-Findings-Disposition-Register-20261228.md`.

## Task and gate status

| Item | Status | Current meaning |
|---|---|---|
| Option A scope alignment | **COMMITTED_AND_VERIFIED** | Free has all implemented core export capability; Paid V1 retains only ProAutomation. |
| Clean HEAD build/test | **PASS** | Version 0.8.16; evidence `D:\www\ExpertExport-CleanHeadRebuild-20261229_001300`. |
| v0.8.16 required V1 | **PASS_CLEAN_HEAD** | Engine 1016/1016; UI 180/180; 0 failed; 0 notExecuted. |
| v0.8.16 full Engine tests | **PASS_CLEAN_HEAD** | 1017 passed; 0 failed; 0 not executed. |
| v0.8.16 full UI tests | **PASS_CLEAN_HEAD** | 192 passed; 7 not executed; 199 total; 0 failed. |
| Inventor 2027 full export runtime | **PASS_CLEAN_HEAD** | DXF, STEP, PDF, negative fixture, idempotency and queue checks PASS. |
| Inventor 2027 clean HEAD runtime | **PASS** | Accepted evidence `D:\www\ExpertExport-Inventor2027CleanHeadRuntime-20261229_001502`. |
| Runtime wrapper validation | **FAIL_MARKER_MISMATCH_CONFIRMED** | Wrapper expected absent markers; child `RESULT=PASS`; saved-evidence acceptance PASS. |
| Plugin rollback | **PASS** | Deploy rolled back; current plugin original hash PASS. |
| Source worktree | **DIRTY_PRESERVED** | 41 files; not modified by UI work. |
| UI R8 worktree | **BUILD_TEST_PASS / RUNTIME_PENDING** | Branch `ui/auto-collect-always-on-20261229_064809`; HEAD `fdbb992d5dab4c50b7b5c1f3a23c94770f9321b6`; 48 expected paths preserved. |
| UI visual concept | **UPDATED_R8_DIRECTION** | Standalone HTML concept aligned with Quick Settings, Quick Export and Auto Collect always-on. |
| UI R8 XAML implementation | **APPLIED / BUILD_TEST_PASS** | R8 patch applied in isolated worktree; bindings, commands, automation IDs and export behavior preserved. |
| UI R8 build/runtime | **BUILD_TEST_PASS / RUNTIME_PENDING** | Windows build, tests, WCAG and publish PASS; Inventor visual/runtime not run. |
| Security manual review | **COMPLETE_FOR_COLLECTED_SCOPE** | Collected source scope reviewed; not an audit PASS. |
| Security audit | **DRAFT_NOT_PASS** | Formal closure and remaining evidence are open. |
| SEC-01-SEC-03 | **REMEDIATED_VERIFIED_WORKING_TREE** | Working-tree only; not formally closed. |
| SEC-04-SEC-15 | **COMMITTED_VERIFIED_WITH_OPEN_GATES** | Custody documentation and release gates remain open. |
| SEC-13 recovery test | **N/A_UNSIGNED_FREE_RELEASE** | No production signing key; do not run Azure recovery test. |
| SEC-13 rotation policy | **N/A_UNSIGNED_FREE_RELEASE** | No production signing key. |
| Production signing | **BLOCKED_NOT_REQUIRED_FOR_UNSIGNED_RELEASE** | Unsigned public release accepted. |
| Paid services | **NONE** | No paid certificate, signing subscription or cloud service. |
| Inventor 2022-2026 runtime | **IMPLEMENTED_NOT_RUNTIME_VERIFIED** | Per-version runtime evidence is still required. |
| Windows 10 runtime | **OUT_OF_TARGET** | Windows 11 Home x64 is the primary OS target. |
| Vault Client Basic | **PENDING** | Vault is not required for core export; integration runtime is NOT RUN. |
| Apprentice install/repair assistant installed branch | **PASS** | Apprentice COM remains disabled in V1. |
| Grid auto-size | **PASS** | CandidateGrid and QueueGrid always auto-size rows and columns; manual resize disabled. |
| VirusTotal | **OPEN** | Vendor review pending. |
| SmartScreen reputation | **OPEN** | No production-signed artifact is claimed. |
| Autodesk/Marketplace submission | **NOT_APPROVED** | Future release gate. |
| GitHub Actions | **BLOCKED** | Account billing/spending-limit blocker remains. |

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
- Basic redacted allowlisted telemetry subject to legal review; advanced telemetry is opt-in; network delivery disabled.
- Offline machine-bound Pro entitlement with one ProAutomation flag and FREE fallback.
- WPF theme, font, language, DPI and High Contrast integration.
- Standard Expert Export ribbon with Export, Help and Feedback panels.
- Inventor 2027 primary target and Inventor 2022+ compatibility path with runtime capability detection.
- Dependency-safe export with recursive reference inspection and fail-closed missing-reference behavior.
- Canonical capability registry: `documents/planning/Capability-Registry-v1.0.0.json`.

DWG/DWF, OBJ, FBX and IFC remain planned or out of scope.

## Verification evidence

Latest clean HEAD evidence at `162135791ea6ce0676ec62bbf26dd3729ed6b174`:

- Build: PASS; version 0.8.16; evidence `D:\www\ExpertExport-CleanHeadRebuild-20261229_001300`.
- Engine full: 1017/1017 passed; 0 failed; 0 not executed.
- UI full: 192 passed; 7 not executed; 199 total; 0 failed.
- Required V1: Engine 1016/1016 and UI 180/180 passed; 0 failed; 0 notExecuted.
- Inventor 2027 Project Scope runtime: PASS.
- Inventor 2027 full export runtime: PASS; evidence `D:\www\ExpertExport-Inventor2027CleanHeadRuntime-20261229_001502`.
- DXF/STEP/PDF verification and file checks: PASS.
- Empty fixture error and no-output checks: PASS.
- DXF idempotency, queue cancel and queue persistence: PASS.
- Phase 6 output files: PASS; dxf=1, step=1, pdf=1, negative_dxf=0.
- PDF SHA256: `0F415D0CD885110D472AFD4C76C21941349C5CF9F365EDCA95DAFD85FACF2E1B`.
- Plugin rollback: PASS; deploy rolled back; current plugin original hash PASS.
- Inventor stop: PASS.
- Runtime wrapper: marker-mismatch FAIL confirmed; child report and saved-evidence acceptance PASS.
- Source worktree: 41 dirty files preserved.
- UI R8 worktree: DIRTY_PRESERVED after patch; 48 expected paths; branch `ui/auto-collect-always-on-20261229_064809`; HEAD `fdbb992d5dab4c50b7b5c1f3a23c94770f9321b6`.

Historical dirty-worktree and earlier clean HEAD evidence remains under `documents/testing/`, `documents/releases/` and the historical sections below. It does not override the current clean HEAD evidence.

## Verification boundary

- Clean HEAD build and required V1 tests: PASS at `162135791ea6ce0676ec62bbf26dd3729ed6b174`.
- Inventor 2027 full export runtime: PASS on clean HEAD.
- Inventor 2022 through 2026 runtime: IMPLEMENTED_NOT_RUNTIME_VERIFIED.
- Windows 10: OUT_OF_TARGET.
- Vault Client Basic runtime: PENDING.
- Apprentice install/repair assistant installed branch: PASS; Apprentice COM remains disabled.
- SEC-13 recovery test and rotation policy: N/A_UNSIGNED_FREE_RELEASE.
- SEC-13 custody documentation: PENDING.
- Production signing: BLOCKED_NOT_REQUIRED_FOR_UNSIGNED_RELEASE.
- VirusTotal and SmartScreen remain OPEN.
- GitHub Actions remains BLOCKED unless fresh evidence says otherwise.
- Production readiness remains FAIL_OPEN_GATES; release consistency remains FAIL_OPEN_GATES.
- UI R8 XAML patch is applied; Windows build/test/publish/deploy PASS; Inventor visual/runtime remains PENDING_NOT_RUN.

## Open gates and next action

1. Review the updated documentation set.
2. Review the prepared visual-only XAML patch in the isolated UI worktree.
3. Apply the patch only after detailed visual review, then build the UI project and stop on the first non-PASS result.
4. Keep binding, command, automation ID, export behavior and Inventor theme behavior unchanged.
5. Complete remaining release gates without paid services: SecretsScan, SBOM/hash evidence, security formal closure, VirusTotal, legal and Marketplace approval.
6. Run Inventor 2022 through 2026 runtime evidence on real hosts if those targets remain claimed.
7. Run Vault Client Basic runtime if Vault integration is approved.
8. Do not commit, push, tag, release, deploy, build an installer or AppBundle, sign, export private keys or submit to Marketplace without explicit approval.

**Next action:** Continue visual-only UI work in `D:\www\ExpertExport-UI-Worktree-AutoCollectAlwaysOn-20261229_064809`. Keep `PAID_SERVICES=NONE`.

## Recent release history

- **v0.8.16**, tagged source at `c2f88be94f74e29e0c799701d3cc2c9d86f30a80`; current source and documented HEAD `162135791ea6ce0676ec62bbf26dd3729ed6b174`; clean HEAD build/test and Inventor 2027 full export runtime PASS; publication pending.
- **v0.8.15**, published GitHub prerelease; historical release truth remains immutable.
- **v0.8.14**, published GitHub prerelease with ZIP, EXE and MSI assets; Task 57 Help and Task 58 single-instance preset runtime PASS; Phase 1 Inventor 2027 runtime matrix PASS; installers are development self-signed.
- **v0.8.13**, published prerelease; Task #53 optional telemetry engineering and Inventor 2027 runtime PASS; network delivery disabled.
- **v0.8.12**, published prerelease; Task #52 local crash/error reporting complete and runtime-verified.
- **v0.8.11**, Group 5 remediation #47-#51, including local diagnostic logging.
- **v0.8.10**, offline Paid entitlement and isolated MSI lifecycle evidence.
- **v0.8.9**, native STL export and independent STL verification.

Historical details remain in `documents/CHANGELOG.md`, `documents/releases/` and `documents/testing/`.

## Entry points and precedence

1. `README.md` and this current source truth.
2. `documents/CURRENT.md` and `documents/HANDOFF.txt`.
3. `documents/testing/Runtime-Test-Status.txt`.
4. `documents/Release-Info.txt`, `documents/ExpertExport-Status.txt`, `documents/INDEX.md` and `documents/README.txt`.
5. `documents/releases/v0.8.16/Release-Notes-v0.8.16.md`.
6. `documents/planning/Capability-Registry-v1.0.0.json` for capability scope and V1/Later status.
7. Security evidence index and disposition register for SEC-01-SEC-15.
8. Historical evidence under `documents/releases/`, `documents/history/`, `documents/archive/` and pre-sync snapshots.

Historical files are retained for auditability and do not override current evidence.



HISTORICAL EVIDENCE - NOT CURRENT AUTHORITY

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
Branch: security/harden-sec11-bounds-20261228_123310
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

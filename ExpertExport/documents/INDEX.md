# Expert Export Documentation Index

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

<!-- EXPERT_EXPORT_RELEASE_TRUTH_0.8.16 -->
> **Current source truth:** Expert Export 0.8.16 (`v0.8.16`) is tagged at `c2f88be94f74e29e0c799701d3cc2c9d86f30a80`.
> Current source HEAD: `162135791ea6ce0676ec62bbf26dd3729ed6b174`.
> Documented source HEAD: `162135791ea6ce0676ec62bbf26dd3729ed6b174`.
> Current branch: `fix/sbom-raw-nupkg-hash-20261228_231125`.
> Release publication: PENDING. Existing v0.8.15 and earlier releases remain immutable.
> Current runtime: Inventor 2027 baseline full export runtime PASS_CLEAN_HEAD; R8 UI runtime PENDING_NOT_RUN.
> Security audit: `DRAFT_NOT_PASS`; production readiness `FAIL`.
<!-- END_EXPERT_EXPORT_RELEASE_TRUTH_0.8.16 -->

Updated: 2026-12-29T06:53:26Z

Current source version: **v0.8.16 clean HEAD baseline verified; source worktree preserved; UI R8 build/test PASS, runtime PENDING**
Published tag: **v0.8.15 (historical)**
Product policy: **Free 0 USD with all core export functionality; Paid 45 USD one-time with ProAutomation premium queue, CLI and ZIP; local-first, offline; basic redacted telemetry subject to legal review; advanced opt-in; no mandatory account, cloud backend, paid SDK or paid API**
Release state: **EXISTING_TAG / CLEAN_HEAD_BASELINE_VERIFIED / UI_R8_BUILD_TEST_PASS_RUNTIME_PENDING / SOURCE_DIRTY_PRESERVED / NOT_PUBLISHED**
Current runtime state: **Inventor 2027 baseline PASS_CLEAN_HEAD; R8 UI runtime PENDING_NOT_RUN; Inventor 2022-2026 IMPLEMENTED_NOT_RUNTIME_VERIFIED; Vault OPEN; Windows 10 OUT_OF_TARGET**
Current build/test state: **PASS_CLEAN_HEAD; Engine 1017/1017; UI 192 passed + 7 not executed; required V1 Engine 1016/1016 and UI 180/180**
Security state: **MANUAL_REVIEW=COMPLETE_FOR_COLLECTED_SCOPE; SECURITY_AUDIT=DRAFT_NOT_PASS; SEC-01-SEC-03 REMEDIATED_VERIFIED_WORKING_TREE; POST_CHANGE_SECURITY_SCAN=PASS_WITH_NUGET_WARNING; SEC-13 recovery test and rotation policy N/A_UNSIGNED_FREE_RELEASE; custody documentation PENDING; PAID_SERVICES=NONE**
Handover state: **Historical handover ZIP_VERIFICATION=PASS; SECURITY_SCAN=PASS; EVIDENCE_COMPLETE=True; FILE_COUNT=1606; SIZE_BYTES=14084531; predates latest clean HEAD evidence**
Vault Client Basic: **supported detection target**; Vault integration runtime **OPEN**; core export does not require Vault.

## Current entry points

- [Root README - generated handover snapshot; regenerate before packaging](../README.md)
- [Documentation README](README.txt)
- [CURRENT.md](CURRENT.md)
- [HANDOFF.txt](HANDOFF.txt)
- [ExpertExport-Status.txt](ExpertExport-Status.txt)
- [Release-Info.txt](Release-Info.txt)
- [CHANGELOG.md](CHANGELOG.md)
- [Runtime Test Status](testing/Runtime-Test-Status.txt)
- [V1 Test Acceptance Matrix](testing/V1-Test-Acceptance-Matrix-v1.0.0.md)
- [V1 Test Classification](testing/V1-Test-Classification-v1.0.0.json)
- [Documentation Sync v0.8.14](operations/Documentation-Sync-v0.8.14-20261224.md)

## Isolated UI visual refresh

- UI worktree: `D:\www\ExpertExport-UI-Worktree-AutoCollectAlwaysOn-20261229_064809`.
- UI branch: `ui/auto-collect-always-on-20261229_064809`.
- UI worktree HEAD: `fdbb992d5dab4c50b7b5c1f3a23c94770f9321b6`; DIRTY_PRESERVED after R8 patch; 48 expected paths.
- Visual concept: `ExpertExport-UI-Refresh-Concept-20261229_002100.html`; updated to R8 direction.
- R8 patch: `APPLIED`; build/test/publish/deploy `PASS`; Inventor visual/runtime `PENDING_NOT_RUN`.
- Constraint: visual-only changes must preserve bindings, commands, automation IDs, export behavior and Inventor theme behavior.

## v0.8.16 source and remediation worktree

- Release URL: https://github.com/iddj27510/Expert-Export/releases/tag/v0.8.16
- [v0.8.16 Release Notes](releases/v0.8.16/Release-Notes-v0.8.16.md)
- Current HEAD: `162135791ea6ce0676ec62bbf26dd3729ed6b174`
- Documented HEAD: `162135791ea6ce0676ec62bbf26dd3729ed6b174`
- Branch: `fix/sbom-raw-nupkg-hash-20261228_231125`
- Worktree: `DIRTY`; 41 dirty files; source dirty preserved.
- Build/tests: `PASS_CLEAN_HEAD`; Engine 1017/1017; UI 192 passed + 7 not executed; required V1 Engine 1016/1016 and UI 180/180.
- Runtime: Inventor 2027 full export `PASS_CLEAN_HEAD`; clean HEAD runtime `PASS`; plugin rollback PASS.
- Historical handover ZIP: `D:\www\ExpertExport-Handover-20261228_222238.zip`; verification `PASS`; evidence complete `True`; predates latest clean HEAD evidence.
- Security: `MANUAL_REVIEW=COMPLETE_FOR_COLLECTED_SCOPE`; `SECURITY_AUDIT=DRAFT_NOT_PASS`; production readiness `FAIL_OPEN_GATES`.
- [Manual Security Review](../ExpertExport-Manual-Security-Review-20261228.md)
- [Security Evidence Index](../ExpertExport-Security-Audit-Evidence-Index-v4-20261228.md)
- [Security Findings Disposition Register](../ExpertExport-Security-Findings-Disposition-Register-20261228.md)

## v0.8.15 release (historical)

- [v0.8.15 Release Truth](releases/v0.8.15/Release-Truth.json)
- [v0.8.15 Publication](releases/v0.8.15/Publication-20261224.md)
- [v0.8.15 Installer Evidence](releases/v0.8.15/Installer-Evidence-20261224.md)
- [v0.8.15 Security Audit](releases/v0.8.15/Security-Audit-20261224.md)

## v0.8.14 release (historical)

- [v0.8.14 Release Notes](releases/v0.8.14/Release-Notes-v0.8.14.md)
- [v0.8.14 Publication](releases/v0.8.14/Publication-20261224.md)
- [v0.8.14 Release Evidence](testing/v0.8.14-Release-Evidence-20261224.md)
- [v0.8.14 Installer Evidence](releases/v0.8.14/Installer-Evidence-20261224.md)
- [v0.8.14 Security Audit](releases/v0.8.14/Security-Audit-20261224.md)
- [Task #52 Local Crash Report Evidence](testing/Task-52-Local-Crash-Report-Evidence-20261223.md)
- [Task #53 Optional Telemetry Evidence](testing/Task-53-Telemetry-Evidence-20261223.md)
- [Historical Group 5 Test Acceptance Map](testing/Group5-Test-Acceptance-Map-20261222.md)

## Recent releases

- [v0.8.13 Release Notes](releases/v0.8.13/Release-Notes-v0.8.13.md)
- [v0.8.13 Publication](releases/v0.8.13/Publication-20261223.md)
- [v0.8.13 Release Evidence](testing/v0.8.13-Release-Evidence-20261223.md)
- [v0.8.12 Release Notes](releases/v0.8.12/Release-Notes-v0.8.12.md)
- [v0.8.12 Publication](releases/v0.8.12/Publication-20261223.md)
- [v0.8.12 Release Evidence](testing/v0.8.12-Release-Evidence-20261223.md)
- [v0.8.11 Release Notes](releases/v0.8.11/Release-Notes-v0.8.11.md)
- [v0.8.11 Release Candidate Evidence](testing/v0.8.11-Release-Evidence-20261223.md)
- [v0.8.10 Release Notes](releases/v0.8.10/Release-Notes-v0.8.10.md)
- [v0.8.10 Publication](releases/v0.8.10/Publication-20261222.md)
- [v0.8.10 P0B Release Evidence](testing/v0.8.10-P0B-Release-Evidence-20261222.md)

## Engineering

- [Architecture Decisions](engineering/ARCHITECTURE-DECISIONS-20261217.md)
- [Consistency Standard](engineering/CONSISTENCY-STANDARD.md)
- [Inventor API Capability Matrix](engineering/Inventor-API-Capability-Matrix-20261219.md)
- [Phase 15 Ribbon Audit](engineering/Phase15-Inventor-Ribbon-Audit-20261218.md)
- [Apprentice Server Assistant](engineering/Apprentice-Server-Assistant-20261223.md)

## Legal and support

- [EULA](legal/EULA.md)
- [Privacy Policy](legal/Privacy-Policy.md)
- [Telemetry Privacy Analysis](legal/Telemetry-Privacy-Analysis.md)
- [Third-Party Notices v0.8.13](legal/Third-Party-Notices-v0.8.13.md)
- [CycloneDX SBOM](legal/SBOM-v1.0.0.cdx.json)
- [Known Issues](support/Known-Issues.md)
- [Support Knowledge Base](support/Support-Knowledge-Base.md)
- [Support Instructions](support/Support-Instructions.md)
- [Troubleshooting](support/Troubleshooting.md)
- [Support Email Workflow](support/Support-Email-Workflow.md)

## Product and operations

- [User Guide](product/User-Guide.txt)
- [Local HTML Help](product/help/index.html)
- [Settings and Presets v1.0.0](product/Settings-And-Presets-v1.0.0.md)
- [User Workflows](product/workflows/User-Workflows.txt)
- [Installer Info](operations/Installer-Info.txt)
- [Code Signing](operations/Code-Signing.txt)
- [Interop Matrix](operations/Interop-Matrix.txt)
- [Clipboard Report Policy](operations/Clipboard-Report-Policy.txt)
- [Local Environment and PowerShell Commands](operations/Local-Environment-And-PowerShell-Commands.txt)
- [Script Layout](operations/Script-Layout.md)
- [Previous-Version Cleanup](operations/Previous-Version-Cleanup-20261219.md)

## Testing and evidence

- [V1 Test Acceptance Matrix](testing/V1-Test-Acceptance-Matrix-v1.0.0.md)
- [V1 Test Classification](testing/V1-Test-Classification-v1.0.0.json)
- [V1 Required Acceptance Runner](../scripts/tests/run_v1_acceptance.ps1)
- [Required TRX Assertion](../scripts/tests/assert_required_trx.ps1)
- [QA and Compatibility Status](testing/V1.0.0-QA-and-Compatibility-Status.md)
- [Test Catalog and Expansion Plan](testing/Test-Catalog-and-Expansion-Plan-v1.0.0.md)
- [Accessibility, DPI and High Contrast Audit](testing/Accessibility-DPI-HighContrast-Audit-v1.0.0.md)
- [External VM QA Kit](testing/External-VM-QA-Kit-v1.0.0.md)
- [Inventor 2022-2026 Clean-VM Runtime Plan](testing/Inventor-2022-2026-Clean-VM-Runtime-Plan.txt)
- [Inventor 2022-2026 Runtime Matrix Waiver](testing/Inventor-2022-2026-Runtime-Matrix-Waiver-20261219.md)
- [Phase 6 Manual Checklist](testing/Phase6-Manual-Checklist-20261217.md)
- [Phase 6 Source Verification](../scripts/verification/phase6_source_verify.ps1)
- [Phase 6 Inventor Runtime Verification](../scripts/verification/phase6_runtime_verify.ps1)
- [Phase 7 Release Gate](../scripts/archive/verification/phase7_release_gate.ps1)
- [Inventor Compatibility Gate](../scripts/verification/inventor_compatibility_gate.ps1)

## Automation

- [V1 Automation Contract](automation/V1-Automation-Contract.md)
- [PowerShell Automation Module Pointer](automation/PowerShell-Module-v1.0.0.md)
- [Quick Export](automation/Quick-Export-v1.0.0.md)
- [Historical Automation Architecture](history/automation/Automation-Architecture-v1.0.0.md)
- [Historical JSON Workflows](history/automation/JSON-Workflows-v1.0.0.md)

## Planning and marketplace

- [Marketplace Readiness Audit](planning/Marketplace-Readiness-Audit-v1.0.0.md)
- [Feedback Attachments Specification](planning/Feedback-Attachments-Spec-v1.0.0.md)
- [v1.0.0 Roadmap](planning/v1.0.0-Roadmap.md)
- [Licensing Architecture](planning/Licensing-Architecture-20261218.md)
- [Licensing Test Plan](testing/Licensing-Test-Plan-v1.0.0.md)
- [Capability Registry v1.0.0](planning/Capability-Registry-v1.0.0.md)
- [Scope Policy 2026-12-28](planning/Scope-Policy-20261228.json)

## Research

- [Research README](research/README.md)
- [Competitor Analysis 2026-12-18](research/Competitor-Analysis-20261218.md)
- [Licensing Audit](research/Licensing-Audit-20261218.md)

## Edition and licensing evidence

- [v0.8.10 P0B licensing baseline evidence](testing/v0.8.10-P0B-Release-Evidence-20261222.md)
- [v0.8.10 UI identity and evidence hardening](testing/UiIdentityAndEvidence-0.8.10-20261222.md)
- [Historical FREE + SUBSCRIPTION Strategy](planning/FREE-SUBSCRIPTION-Strategy-20261218.md)

## Historical documents

- [History README](history/README.md)
- [Pre-sync documentation snapshots](history/documentation-sync-20261223/README.md)
- [Superseded commercial, licensing, entitlement, telemetry and cloud documents](history/)
- [v0.8.9 Release Notes](releases/v0.8.9/Release-Notes-v0.8.9.md)
- [v0.8.9 STL Acceptance Evidence](testing/v0.8.9-STL-Acceptance-Evidence-20261220.md)
- [v0.8.9 Release Evidence](testing/v0.8.9-Release-Evidence-20261220.md)

Historical files are retained as evidence and are not current product policy.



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
- [v0.8.14 release](https://github.com/iddj27510/Expert-Export/releases/tag/v0.8.14)

<!-- EXPERT_EXPORT_RELEASE_TRUTH_0.8.15 -->
> **Historical release truth:** Expert Export 0.8.15 (`v0.8.15`) is published as a GitHub prerelease.
> Release: https://github.com/iddj27510/Expert-Export/releases/tag/v0.8.15
> Release commit: `d877aef967152b4b8a4d0ed82141a04e93f71b9b`
> Installers: `ExpertExport-Release-0.8.15.zip`, `ExpertExport-Setup-0.8.15.exe`, `ExpertExport-Setup-0.8.15.msi`
<!-- END_EXPERT_EXPORT_RELEASE_TRUTH_0.8.15 -->
## v0.8.15 prerelease (historical)

- [v0.8.15 Release Notes](releases/v0.8.15/Release-Notes-v0.8.15.md)
- [v0.8.15 Installer Evidence](releases/v0.8.15/Installer-Evidence-20261224.md)
- [v0.8.15 Security Audit](releases/v0.8.15/Security-Audit-20261224.md)
- [v0.8.15 Publication](releases/v0.8.15/Publication-20261224.md)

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

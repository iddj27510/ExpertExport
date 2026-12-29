# Expert Export Documentation Index

=== EXPERT EXPORT LATEST CONFIRMED STATE 0.8.16 / REMEDIATION WORKTREE ===
LATEST_TIMESTAMP_UTC=2026-12-28T15:52:41Z
CURRENT_SOURCE_HEAD=bcc24b4dbb12cd35356d93a76a664740bd3ad946
DOCUMENTED_SOURCE_HEAD=bcc24b4dbb12cd35356d93a76a664740bd3ad946
TEST_SUITE_IMPROVEMENT_COMMIT=ba5a7d6ed4ea6755774acb4020017c4f370a87d3
TEST_SUITE_IMPROVEMENT_STATUS=COMMITTED_VERIFIED_WINDOWS
TEST_SUITE_IMPROVEMENT_APPLY=PASS | files=18
TEST_SUITE_IMPROVEMENT_BUNDLE_SHA256=91E6240CDB4B2209A24F170A8B38A1CAB1123F41BDF71CA2229AF4C252F85CD1
TEST_SUITE_IMPROVEMENT_BACKUP=D:\www\ExpertExport-Backup-TestSuiteImprovementsCommit-20261228_142850
TEST_SUITE_IMPROVEMENT_EVIDENCE=D:\www\ExpertExport-Group5Tests-20261228_142640\v1
TEST_SUITE_ISOLATION_VERIFY=PASS
TEST_SUITE_PUBLISH_ARTIFACT_GUARD=PASS
PRODUCTION_TEST_HOOK_REMOVED=PASS
WINDOWS_FULL_ENGINE_TESTS=PASS | passed=1017 failed=0 skipped=0 total=1017
WINDOWS_REQUIRED_V1=PASS | Engine 1016/1016; UI 180/180; 0 failed; 0 notExecuted
WINDOWS_UI_AUTOMATION=PASS | 11/11
WINDOWS_PERFORMANCE_GATE=PASS | 1/1
WINDOWS_INSTALLER_CONTRACT=PASS | 67/67
WINDOWS_ENGINE_COVERAGE=PASS | line=0.8714 branch=0.7311
WINDOWS_UI_COVERAGE=PASS | line=0.3199 branch=0.2298
GROUP5_RESULT=PENDING_OPTIONAL_GATES_NOT_REQUESTED
TEST_SUITE_COMMIT_PUSH=NONE
TEST_SUITE_COMMIT_TAG=NONE
TEST_SUITE_COMMIT_RELEASE=NONE

CURRENT_BRANCH=security/harden-sec11-bounds-20261228_123310
CURRENT_RUNTIME=PASS
INVENTOR_2027_RUNTIME=PASS
INVENTOR_2027_RUNTIME_EVIDENCE=D:\projects\Autodesk\Add-in\ExpertExport\.local-evidence\Inventor2027-ProjectScope-Acceptance-20261228_041649
INVENTOR_2027_MAINADDIN_SHA256=E0E23F1B793B53A14D914D856ECD0ADCF73FD48E3BF0CD061B38BE26CBA777B7
INVENTOR_2022_2026_RUNTIME=PENDING | no installed 2022-2026 host detected; evidence=D:\www\ExpertExport-RemainingRuntimePreflight-20261228_153914
VAULT_RUNTIME=PENDING | Vault Client Basic not detected; harness=scripts/verification/vault_client_basic_runtime_verify.ps1; sha256=904E48CBDD98833913832555B36836600326EA94B56AD70FA55DAFF8D4494689; evidence=D:\www\ExpertExport-VaultClientBasicRuntime-2027-20261228_155259
WINDOWS_10=OUT_OF_TARGET
REQUIRED_V1=PASS | Engine 1016/1016; UI 180/180; 0 failed; 0 notExecuted
FULL_TESTS=PASS | Engine 1017 passed; UI 180 required passed; UI automation 11 passed; 0 failed
BUILD=PASS | Clean HEAD f4048b7 Release, 0 warnings, 0 errors
DOCUMENTATION_VERIFIER=PASS_ON_CLEAN_HEAD
GIT_DIFF_CHECK=PASS
SCOPE_ALIGNMENT=OPTION_A_COMMITTED_AND_VERIFIED
SCOPE_POLICY=documents/planning/Scope-Policy-20261228.json
WORKTREE=SEC11_AND_VAULT_HARNESS_AND_DOCS_DIRTY
DIRTY_FILES=12
DOCS_DIRTY=9
SOURCE_DIRTY=0
UNTRACKED_FILES=3
DOCS_SYNC=PENDING_COMMIT
LOCAL_COMMITS=bbfb587c024c621d46c0b21317725c9bb9064c53,7eb72bd658d148d25e468f18b867e5782a9821c6,f4048b7904987ba1734e37306c00b859f3828590,f1d9979600d9cb880e4ec8f0a84ac83b7f8448d2,ba5a7d6ed4ea6755774acb4020017c4f370a87d3
REMEDIATION_COMMIT=3c202e3faead80b82c5b159d736c709f2ad94311
FOLLOWUP_COMMIT=714c9612cabd0b035df3fd3c180bc98a45bef786
FOLLOWUP_COMMIT_HASH=714c9612cabd0b035df3fd3c180bc98a45bef786
SEC11_FOLLOWUP=COMMITTED_VERIFIED_WINDOWS
INVENTOR_2027_FOLLOWUP_RUNTIME=PASS
SEC11_AUTOMATION_UI_RUNTIME=PASS | total=3 passed=3 failed=0 notExecuted=0 | evidence=D:\www\ExpertExport-SEC11AutomationUI-20261228_142921
MANUAL_REVIEW=COMPLETE_FOR_COLLECTED_SCOPE
SECURITY_AUDIT=DRAFT_NOT_PASS
SECURITY_FINDINGS=15 | SEC-01 to SEC-12 and SEC-14 to SEC-15 committed and verified; SEC-13 ACL hardening PASS; custody owner/policy confirmed; implementation evidence pending
SEC01_SEC03_REMEDIATION=REMEDIATED_VERIFIED_WORKING_TREE
SEC04_SEC15_REMEDIATION=COMMITTED_VERIFIED_WITH_OPEN_GATES
SEC04_SEC15_DETAIL=documents/security/SEC04-SEC15-Remediation-20261228.md
SEC13_KEY_INVENTORY=PASS | private_key_certificates=14 | code_signing_certificates=5
SEC13_CERTIFICATE_CLASSIFICATION=SELF_SIGNED_DEV_TEST_ONLY
SEC13_CUSTODY_OWNER=PASS | Jugoslav Ilić
SEC13_BACKUP_CUSTODIAN=NONE | solo custodian; risk accepted by owner
SEC13_KEY_STORAGE_LOCATION=PENDING | 0 USD constraint; open source rejected; MSIX feasibility pending; otherwise BLOCKED at $0; evidence=D:\www\ExpertExport-SEC13Custody-20261228_162418
SEC13_ACCESS_CONTROL_EVIDENCE=PASS | broad_acl_paths=0; targets=197; after_snapshot=D:\www\ExpertExport-SEC13Custody-20261228_162418\Key-Storage-ACL.json; original_before_backup=PENDING | artifacts not found
SEC13_ORIGINAL_BEFORE_BACKUP=PENDING | original backup artifacts not found
SEC13_ACL_HARDENING_TIMESTAMP=2026-12-28T16:10:25Z
SEC13_ROTATION_RECOVERY_EVIDENCE=PENDING | $0 signing model not selected; recovery test not performed
SEC13_INCIDENT_PROCEDURE=PASS | documented in custody attestation
SEC13_PRODUCTION_SIGNING_DECISION=PENDING | open source rejected; MSIX feasibility pending; otherwise BLOCKED at $0
SEC13_OPEN_SOURCE=REJECTED
SEC13_SIGNPATH=REJECTED | requires open source
SEC13_MICROSOFT_STORE_MSIX=PENDING | feasibility test required
SEC13_SIGNING_COST_CONSTRAINT=0 USD
SEC13_AZURE_ARTIFACT_SIGNING=REJECTED | paid subscription required
SEC13_PRODUCTION_SIGNING_STORAGE=PENDING | $0 option not selected
SEC13_PRIVATE_KEY_BACKUP=PENDING | depends on selected $0 signing model
SEC13_ROTATION_POLICY=PENDING | depends on selected $0 signing model
SEC13_RECOVERY_TEST=PENDING
SEC13_SIGNING_EVIDENCE=
D:\www\ExpertExport-SEC13Custody-20261228_162418
\Production-Signing-Decision.md; Signing-Runbook.md; Recovery-Test-Checklist.md; Rotation-Register.csv
SEC13_CUSTODY_EVIDENCE=PENDING | owner and policy confirmed; $0 production signing decision, implementation and recovery test pending; original ACL before-backup not found; expired_certificates=4; expiring_within_90_days=5; evidence=D:\www\ExpertExport-SEC13Custody-20261228_162418
SEC13_ATTESTATION_TIMESTAMP=2026-12-28T15:28:01Z
SEC13_PREFLIGHT_TIMESTAMP=2026-12-28T15:01:06Z
SEC13_PREFLIGHT_CLIPBOARD_READBACK=PASS
SIGNTOOL_AVAILABLE=PASS
REGRESSION_TESTS_SEC01_SEC03=PASS
REGRESSION_TESTS_SEC04_SEC15=PASS_TARGETED_173
REMEDIATION_DIFF_CHECK=PASS
REMEDIATION_VERIFICATION_TIMESTAMP=2026-12-28T11:41:57Z
POST_CHANGE_SECURITY_SCAN=PASS_WITH_NUGET_WARNING
FORMAL_CLOSURE_SEC01_SEC03=PENDING
OPEN_SECURITY_DECISIONS=1 | SEC-13 custody evidence; runtime and release gates remain open
FULL_REBUILD_AFTER_REMEDIATION=PASS_WINDOWS_FAIL_LINUX_MISSING_INTEROP
FULL_ENGINE_TESTS_LINUX=1006_PASS_7_KNOWN_LINUX_FAIL
UI_NET8_WINDOWS_BUILD=PASS
CORE_NET48_BUILD=PASS
ENGINES_NET48_BUILD=PASS
WINDOWS_UI_TESTS=PASS
WINDOWS_RELEASE_BUILD=PASS
WINDOWS_ENGINE_TESTS=PASS
WINDOWS_REMEDIATION_VERIFY=PASS
WINDOWS_VERIFY_TIMESTAMP=2026-12-28T11:20:50Z
INVENTOR_2027_REMEDIATION_RUNTIME=PASS
INVENTOR_2027_REMEDIATION_EVIDENCE=D:\projects\Autodesk\Add-in\ExpertExport\.local-evidence\Inventor2027-ProjectScope-Acceptance-20261228_113001
INVENTOR_2027_REMEDIATION_MAINADDIN_SHA256=58A65DF25B1CE914408746C29F2A183FACD9C3B5A32847F6AE2CD5705CA2E454
INVENTOR_2027_REMEDIATION_TIMESTAMP=2026-12-28T11:30:01Z
INVENTOR_2027_REMEDIATION_CLIPBOARD_READBACK=PASS
PLUGIN_ROLLBACK_PROVIDER_BASELINE=MISSING_IN_BACKUP_AND_CURRENT
PLUGIN_ROLLBACK_FIDELITY=PASS
PLUGIN_BASELINE_PROVIDER_GAP=PREEXISTING_UNCHANGED
RELEASE_CONSISTENCY=FAIL_OPEN_GATES
FULL_VERIFICATION=PASS_WITH_OPEN_GATES
PUSH=NONE
TAG_ACTION=NONE
EXISTING_TAG_V0.8.16=c2f88be94f74e29e0c799701d3cc2c9d86f30a80
RELEASE=NONE
RELEASE_PUBLICATION=PENDING
PRODUCTION_SIGNING_READINESS=BLOCKED
SIGNING_POLICY=UNSIGNED_PUBLIC
PRODUCTION_READINESS=FAIL
VIRUSTOTAL=OPEN
SMARTSCREEN=OPEN
MARKETPLACE_LEGAL=OPEN
MARKETPLACE_PUBLICATION=PENDING
TELEMETRY_NETWORK_DELIVERY=DISABLED
NEXT=Run Microsoft Store MSIX feasibility test for Inventor add-in; if not viable, production signing remains BLOCKED at $0; perform recovery test after signing model selection; decide independent backup custodian or retain accepted solo-custody risk; run Vault harness on a Vault Client Basic host; run Inventor 2022-2026 compatibility gates; production gates remain open
=== END LATEST CONFIRMED STATE ===

<!-- EXPERT_EXPORT_RELEASE_TRUTH_0.8.16 -->
> **Current source truth:** Expert Export 0.8.16 (`v0.8.16`) is tagged at `c2f88be94f74e29e0c799701d3cc2c9d86f30a80`.
> Current source HEAD: `ba5a7d6ed4ea6755774acb4020017c4f370a87d3`.
> Release publication: PENDING. Existing v0.8.15 and earlier releases remain immutable.
> Current runtime: committed HEAD Inventor 2027 PASS; remediation worktree runtime PASS at 2026-12-28T11:30:01Z.
> Security audit: `DRAFT_NOT_PASS`; SEC-01-SEC-03 working-tree remediated and verified.
<!-- END_EXPERT_EXPORT_RELEASE_TRUTH_0.8.16 -->

Updated: 2026-12-28T09:36:52Z

Current source version: **v0.8.16 tagged source**
Published tag: **v0.8.15 (historical)**
Product policy: **Free 0 USD with all core export functionality; Paid 45 USD one-time with ProAutomation premium queue, CLI and ZIP; local-first, offline; basic [REDACTED] telemetry subject to legal review; advanced opt-in; no mandatory account, cloud backend, paid SDK or paid API**
Release state: **EXISTING TAG / REMEDIATION WORKTREE NOT COMMITTED / NOT PUBLISHED**
Current runtime state: **Inventor 2027 committed-HEAD PASS; remediation worktree NOT_RUN; Inventor 2022-2026 and Vault runtime NOT_RUN; Windows 10 OUT_OF_TARGET; Apprentice installed-branch assistant PASS**
Security state: **MANUAL_REVIEW=COMPLETE_FOR_COLLECTED_SCOPE; SECURITY_AUDIT=DRAFT_NOT_PASS; SEC-01-SEC-03 REMEDIATED_VERIFIED_WORKING_TREE; POST_CHANGE_SECURITY_SCAN=NOT_RUN; 12 open decisions**
Vault Client Basic: **supported detection target**; Vault integration runtime **NOT RUN**; core export does not require Vault.
Task 57/58 state: **HISTORICAL_COMMITTED_BUILD_TEST_PASS_RUNTIME_PASS**.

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

## v0.8.16 source and remediation worktree

- Release URL: https://github.com/iddj27510/Expert-Export/releases/tag/v0.8.16
- [v0.8.16 Release Notes](releases/v0.8.16/Release-Notes-v0.8.16.md)
- Current HEAD: `f4048b7904987ba1734e37306c00b859f3828590`
- Documented HEAD: `6ae9fe7ab3600ebd46db8f2d7d9da3c8d022a3bd`
- Worktree: `CLEAN`; 0 dirty files; test-suite commit `ba5a7d6`.
- Runtime: Inventor 2027 committed-HEAD PASS; remediation worktree runtime PASS at 2026-12-28T11:30:01Z.
- Security: `MANUAL_REVIEW=COMPLETE_FOR_COLLECTED_SCOPE`; `SECURITY_AUDIT=DRAFT_NOT_PASS`.
- SEC-01-SEC-03: `REMEDIATED_VERIFIED_WORKING_TREE`; post-change scan NOT_RUN.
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

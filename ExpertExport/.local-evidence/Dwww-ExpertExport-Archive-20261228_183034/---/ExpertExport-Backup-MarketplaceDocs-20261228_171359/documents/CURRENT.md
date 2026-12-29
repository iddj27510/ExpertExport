# Expert Export - Current State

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

BASELINE_BUILD_SOURCE_HEAD=df80fd587c0cc18191d2f5113f4d668ec411d9cb
TAGGED_SOURCE_RELEASE_STATUS_PENDING
HISTORICAL_PASS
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
LOCAL_COMMITS=bbfb587c024c621d46c0b21317725c9bb9064c53,7eb72bd658d148d25e468f18b867e5782a9821c6,f4048b7904987ba1734e37306c00b859f3828590,3c202e3faead80b82c5b159d736c709f2ad94311,714c9612cabd0b035df3fd3c180bc98a45bef786,f1d9979600d9cb880e4ec8f0a84ac83b7f8448d2,ba5a7d6ed4ea6755774acb4020017c4f370a87d3
REMEDIATION_COMMIT=3c202e3faead80b82c5b159d736c709f2ad94311
FOLLOWUP_COMMIT=714c9612cabd0b035df3fd3c180bc98a45bef786
FOLLOWUP_COMMIT_HASH=714c9612cabd0b035df3fd3c180bc98a45bef786
SEC11_FOLLOWUP=COMMITTED_VERIFIED_WINDOWS
INVENTOR_2027_FOLLOWUP_RUNTIME=PASS
SEC11_AUTOMATION_UI_RUNTIME=PASS | total=3 passed=3 failed=0 notExecuted=0 | evidence=D:\www\ExpertExport-SEC11AutomationUI-20261228_142921
DOCS_COMMIT=NONE
DOCS_COMMIT_HASH=NONE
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
INVENTOR_2027_FOLLOWUP_RUNTIME=PASS
INVENTOR_2027_FOLLOWUP_EVIDENCE=D:\projects\Autodesk\Add-in\ExpertExport\.local-evidence\Inventor2027-ProjectScope-Acceptance-20261228_124459
INVENTOR_2027_FOLLOWUP_MAINADDIN_SHA256=0B4F4127FC832E98359E8A871E400712A777522F2FAAFC3CFA9A77AB173B0567
INVENTOR_2027_FOLLOWUP_TIMESTAMP=2026-12-28T12:44:54Z
INVENTOR_2027_FOLLOWUP_ROLLBACK=PASS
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

## Test suite improvement - 2026-12-28

- Local commit: `ba5a7d6ed4ea6755774acb4020017c4f370a87d3` - `test: improve suite isolation and regression coverage`.
- Applied and verified 18 files on Windows; backup: `D:\www\ExpertExport-Backup-TestSuiteImprovementsCommit-20261228_142850`.
- Full Engine suite: 1017 passed, 0 failed, 0 skipped.
- Required V1: Engine 1016/1016 and UI 180/180 passed; 0 failed; 0 notExecuted.
- UI automation: 11/11 passed. Performance gate: 1/1 passed. Installer contract: 67/67 passed.
- Coverage baseline PASS: Engine line 0.8714 / branch 0.7311; UI line 0.3199 / branch 0.2298.
- Test isolation and publish-output guards PASS. Test projects are non-packable/non-publishable and test artifacts are rejected from add-in publish output and release ZIPs.
- Group 5 overall `RESULT=PENDING` only because optional gates were not requested; no requested gate failed.
- Evidence: `D:\www\ExpertExport-Group5Tests-20261228_142640\v1`.
- No push, tag, release, installer build or Marketplace publication was performed.


<!-- EXPERT_EXPORT_RELEASE_TRUTH_0.8.16 -->
> **Current source truth:** Expert Export 0.8.16 (`v0.8.16`) is tagged at `c2f88be94f74e29e0c799701d3cc2c9d86f30a80`.
> Current source HEAD: `ba5a7d6ed4ea6755774acb4020017c4f370a87d3`.
> Documented source HEAD: `ba5a7d6ed4ea6755774acb4020017c4f370a87d3`.
> Release publication: PENDING. Existing v0.8.15 and earlier releases remain immutable.
> Current runtime: remediation commit `3c202e3` and SEC-11 follow-up commit `714c961` Inventor 2027 Pro runtime PASS; follow-up evidence at 2026-12-28T12:44:54Z.
> Security audit: `DRAFT_NOT_PASS`; SEC-01-SEC-03 are working-tree remediated and verified.
<!-- END_EXPERT_EXPORT_RELEASE_TRUTH_0.8.16 -->

Updated: 2026-12-28T12:49:17Z

## Source and release truth

- Current source version: **v0.8.16 tagged source**.
- Current source HEAD: `ba5a7d6ed4ea6755774acb4020017c4f370a87d3`.
- Documented source HEAD: `ba5a7d6ed4ea6755774acb4020017c4f370a87d3`.
- Tagged source commit: `c2f88be94f74e29e0c799701d3cc2c9d86f30a80`.
- Branch: `security/harden-sec11-bounds-20261228_123310`.
- Release state: **EXISTING_TAG / REMEDIATION_WORKTREE_NOT_COMMITTED / NOT_PUBLISHED**.
- Runtime state: **Inventor 2027 committed-HEAD PASS**; remediation worktree runtime PASS at 2026-12-28T11:30:01Z.
- Runtime state: **PENDING** for the remediation worktree.
- Required V1 on clean HEAD: Engine 1016 passed, UI 180 passed, 0 failed, 0 notExecuted.
- Full tests on clean HEAD: Engine 1017 passed; UI 180 required passed; UI automation 11 passed; 0 failed.
- Current remediation verification: SEC-01-SEC-03 targeted tests PASS; `git diff --check` PASS.
- Full rebuild/tests after remediation: **NOT_RUN**.
- Existing v0.8.5 through v0.8.16 tags, releases and assets are immutable.

## Product policy

Expert Export uses a permanent FREE edition plus an optional one-time Paid premium edition:

- FREE: 0 USD. All implemented core export functionality, unlimited exports, no time limit, no account, no activation and no intrusive upgrade messages.
- Paid: 45 USD one-time. Includes premium automation: persistent queue, CLI submit/status/cancel and ZIP delivery.
- Paid is the definitive premium edition. Additional premium capabilities require explicit approval and are not implied by V1.
- There is no monthly or yearly subscription. The Paid licence is perpetual for the current major release; V1.x updates are included and V2 remains an optional future upgrade.
- Licensing is local and offline. Paid activation uses a signed machine-bound licence file; there is no cloud licensing, account or network activation dependency.
- Native C#, local-first and offline operation. No mandatory account, activation server, cloud backend, paid SDK or paid API.
- Basic [REDACTED] telemetry is limited to a legally approved allowlist. Advanced telemetry requires explicit opt-in. Network delivery remains disabled.
- Local diagnostic logging and local crash/error reports are separate from telemetry and have no network transport.
- Inventor 2027 is the primary target. Inventor 2022 and later are supported targets with runtime evidence tracked per version.
- Vault Client Basic [REDACTED] a supported detection target. Core export does not require Vault and Vault integration remains Later premium scope.
- Tampered licences and licences issued for another machine are rejected and the runtime falls back to FREE.

## Security review and remediation

- `MANUAL_REVIEW=COMPLETE_FOR_COLLECTED_SCOPE`.
- `SECURITY_AUDIT=DRAFT_NOT_PASS`.
- Findings: 15 total; 3 Medium remediated/verified; 10 Low open; 2 Informational open/review.
- SEC-01 support-bundle path containment: `REMEDIATED_VERIFIED_WORKING_TREE`.
- SEC-02 MachineGuid fail-closed licence binding: `REMEDIATED_VERIFIED_WORKING_TREE`.
- SEC-03 machine name removed from default support bundle: `REMEDIATED_VERIFIED_WORKING_TREE`.
- `REGRESSION_TESTS_SEC01_SEC03=PASS`; `REMEDIATION_DIFF_CHECK=PASS`.
- `POST_CHANGE_SECURITY_SCAN=NOT_RUN`; formal closure SEC-01-SEC-03 PENDING.
- `OPEN_SECURITY_DECISIONS=12`; SEC-04 through SEC-15 remain open.
- Evidence: `ExpertExport-Manual-Security-Review-20261228.md`, `ExpertExport-Security-Audit-Evidence-Index-v4-20261228.md`, `ExpertExport-Security-Findings-Disposition-Register-20261228.md`.

## Task and gate status

| Item | Status | Current meaning |
|---|---|---|
| Option A scope alignment | **COMMITTED_AND_VERIFIED** | Local commits `bbfb587`, `7eb72bd`, `f4048b7`; Free has all implemented core export capability; Paid V1 retains only ProAutomation. |
| v0.8.16 required V1 | **PASS** | Clean HEAD Engine 957 passed, UI 174 passed, 0 failed, 0 skipped. |
| v0.8.16 Inventor 2027 runtime | **PASS** | Committed HEAD `f4048b7`; evidence `D:\projects\Autodesk\Add-in\ExpertExport\.local-evidence\Inventor2027-ProjectScope-Acceptance-20261228_041649`; MainAddIn SHA256 `E0E23F1B793B53A14D914D856ECD0ADCF73FD48E3BF0CD061B38BE26CBA777B7`. |
| Current remediation tests | **PASS** | SEC-01-SEC-03 targeted regression tests and `git diff --check` PASS. |
| Full rebuild after remediation | **NOT_RUN** | Required after remediation before a new clean acceptance claim. |
| Security manual review | **COMPLETE_FOR_COLLECTED_SCOPE** | Collected source scope reviewed; not an audit PASS. |
| Security audit | **DRAFT_NOT_PASS** | Formal closure and remaining findings are open. |
| SEC-01-SEC-03 | **REMEDIATED_VERIFIED_WORKING_TREE** | Working-tree only; not committed or formally closed. |
| SEC-04-SEC-15 | **OPEN** | 12 decisions require remediation or formal acceptance. |
| Basic [REDACTED] telemetry | **LEGAL_REVIEW_REQUIRED** | Closed allowlist only; network delivery disabled. |
| Advanced telemetry | **OPT_IN** | Explicit opt-in; not required for operation. |
| Telemetry network delivery | **DISABLED** | No approved receiver/account/cloud backend exists. |
| Production signing | **BLOCKED** | `UNSIGNED_PUBLIC` EXE/MSI are NotSigned; no trusted Authenticode certificate is available. |
| Inventor 2022-2026 runtime | **SUPPORTED_TARGET_RUNTIME_NOT_RUN** | Per-version runtime evidence is still required. |
| Windows 10 runtime | **OUT_OF_TARGET** | Windows 11 Home x64 is the primary OS target. |
| Vault Client Basic | **SUPPORTED_DETECTION_TARGET** | Vault is not required for core export; integration runtime is NOT RUN. |
| Apprentice install/repair assistant installed branch | **PASS** | Apprentice COM remains disabled in V1. |
| Grid auto-size | **PASS** | CandidateGrid and QueueGrid always auto-size rows and columns; manual resize disabled. |
| VirusTotal | **OPEN** | EXE has 2 malicious detections; MSI has 0 malicious/suspicious; vendor review pending. |
| SmartScreen reputation | **OPEN** | Requires production-signed artifacts and clean Windows evidence. |
| Autodesk/Marketplace submission | **NOT PERFORMED** | Future release gate. |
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
- Basic [REDACTED] allowlisted telemetry subject to legal review; advanced telemetry is opt-in; network delivery disabled.
- Offline machine-bound Pro entitlement with one ProAutomation flag and FREE fallback.
- WPF theme, font, language, DPI and High Contrast integration.
- Standard Expert Export ribbon with Export, Help and Feedback panels.
- Inventor 2027 primary target and Inventor 2022+ compatibility path with runtime capability detection.
- Dependency-safe export with recursive reference inspection and fail-closed missing-reference behavior.
- Canonical capability registry: `documents/planning/Capability-Registry-v1.0.0.json`.

DWG/DWF, OBJ, FBX and IFC remain planned or out of scope.

## Verification evidence

Current clean HEAD `f4048b7` evidence:

- Strict Release build: PASS, 0 warnings, 0 errors.
- Required V1: Engine 1016 passed, UI 180 passed, 0 failed, 0 notExecuted.
- Full tests: Engine 1017 passed; UI 180 required passed; UI automation 11 passed; 0 failed.
- Static, licensing, security, format and documentation verifier gates: PASS.
- Inventor 2027 committed-HEAD runtime: PASS; evidence `D:\projects\Autodesk\Add-in\ExpertExport\.local-evidence\Inventor2027-ProjectScope-Acceptance-20261228_041649`.

Current remediation working-tree evidence:

- SEC-01-SEC-03 targeted regression tests: PASS.
- `git diff --check`: PASS.
- Exact dirty set: 7 files; 0 untracked.
- Full Windows verification after remediation and test-suite improvements: PASS.
- Post-change security scan: NOT_RUN.

Historical v0.8.14 and v0.8.15 evidence remains under `documents/testing/` and `documents/releases/`. It does not prove the current remediation worktree.

## Verification boundary

- Clean HEAD build and required V1 tests: PASS at `f4048b7`.
- Inventor 2027 committed-HEAD runtime: PASS.
- Remediation worktree runtime: NOT_RUN.
- Inventor 2022 through 2026 runtime: NOT RUN.
- Windows 10: OUT_OF_TARGET.
- Vault Client Basic [REDACTED] runtime: NOT RUN.
- Apprentice install/repair assistant installed branch: PASS; Apprentice COM remains disabled.
- Production signing remains BLOCKED; VirusTotal and SmartScreen remain OPEN.
- GitHub Actions remains BLOCKED unless fresh evidence says otherwise.

## Open gates and next action

1. Run post-change read-only security scan on the current remediation working tree.
2. Run full rebuild and full test suites after SEC-01-SEC-03 remediation.
3. Decide on an explicitly approved local remediation commit.
4. Remediate or formally accept SEC-04 through SEC-15 and add remaining regression tests.
5. Run Inventor 2022 through 2026 runtime evidence on real hosts.
6. Run Vault Client Basic [REDACTED] runtime if Vault integration is approved.
7. Complete production signing.
8. Complete VirusTotal vendor review/recheck and SmartScreen evidence.
9. Complete legal effective date/review and Marketplace media/publication approval.
10. Resolve GitHub Actions billing/spending-limit blocker.

**Next action:** Run the post-change read-only security scan, then full rebuild/tests. Keep telemetry network delivery disabled. No commit, push, tag, release, installer or Marketplace publication is authorized without explicit approval.

## Recent release history

- **v0.8.16**, tagged source at `c2f88be94f74e29e0c799701d3cc2c9d86f30a80`; current source HEAD `f4048b7904987ba1734e37306c00b859f3828590`; queue, CLI and delivery fixes; required V1 tests PASS; Inventor 2027 committed-HEAD runtime PASS; security remediation is uncommitted.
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

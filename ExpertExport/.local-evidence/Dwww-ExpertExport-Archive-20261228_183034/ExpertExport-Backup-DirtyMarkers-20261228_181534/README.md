# Expert Export v0.8.16 - AI Handover

=== EXPERT EXPORT LATEST CONFIRMED STATE 0.8.16 ===
LATEST_TIMESTAMP_UTC=2026-12-28T16:13:59Z
CURRENT_SOURCE_HEAD=bcc24b4dbb12cd35356d93a76a664740bd3ad946
DOCUMENTED_SOURCE_HEAD=bcc24b4dbb12cd35356d93a76a664740bd3ad946
TEST_SUITE_IMPROVEMENT_COMMIT=bcc24b4dbb12cd35356d93a76a664740bd3ad946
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
BASELINE_RUNTIME_SOURCE_HEAD=df80fd587c0cc18191d2f5113f4d668ec411d9cb
CURRENT_BRANCH=security/harden-sec11-bounds-20261228_123310
CURRENT_RUNTIME=PASS
INVENTOR_2027_REMEDIATION_RUNTIME=PASS
INVENTOR_2027_REMEDIATION_EVIDENCE=D:\projects\Autodesk\Add-in\ExpertExport\.local-evidence\Inventor2027-ProjectScope-Acceptance-20261228_113001
INVENTOR_2027_REMEDIATION_MAINADDIN_SHA256=58A65DF25B1CE914408746C29F2A183FACD9C3B5A32847F6AE2CD5705CA2E454
PLUGIN_ROLLBACK_PROVIDER_BASELINE=MISSING_IN_BACKUP_AND_CURRENT
PLUGIN_ROLLBACK_FIDELITY=PASS
PLUGIN_BASELINE_PROVIDER_GAP=PREEXISTING_UNCHANGED
INVENTOR_2027_CLI_PHASE2_RUNTIME=PASS_BASELINE_DF80FD5
EXPERTEXPORT_CLI_PHASE2_ACCEPTANCE_PASS_20261227_230502
RUNTIME_EVIDENCE=D:\www\ExpertExport-CLIPhase2-df80fd5-20261227-230502
RUNTIME_MAINADDIN_SHA256=351C0D931C83FE02C00A90573AC61AB3B950D4B3CB420D8FFC87E5B749A50A22
RUNTIME_CLI_SHA256=D6A049F34C30A0FBCB88A765304DE31B78A88C98B34EEDBCA41B987C5F525919
INVENTOR_EXIT=PASS_BASELINE
PLUGIN_ROLLBACK=PASS_BASELINE
CLI_ROLLBACK=PASS_BASELINE
SOURCE_WORKTREE_CLEANUP=NOT_APPLICABLE_DIRTY_SCOPE_BRANCH
REQUIRED_V1=PASS | Engine 1016/1016; UI 180/180; 0 failed; 0 notExecuted
REQUIRED_V1_EVIDENCE=D:\www\ExpertExport-V1Acceptance-20261228_035537
FULL_TESTS=PASS | Engine 989 passed; UI 186 passed; UI 7 expected skips
UNSIGNED_RELEASE_BUILD=PASS_HISTORICAL
UNSIGNED_RELEASE_EVIDENCE=D:\www\---\ExpertExport-UnsignedReleaseV5-20261227_225410
UNSIGNED_INSTALLER_LIFECYCLE=PASS_HISTORICAL
UNSIGNED_INSTALLER_LIFECYCLE_EVIDENCE=D:\www\ExpertExport-UnsignedInstallerLifecycle-20261227-230040
EXE_SHA256=4F355845A9A02B3C0D800E56CA5B06873EE7FF1C25314E9F6B57A90EFAB4167A
MSI_SHA256=9D11B63D23FD995776374D1D190AAF88544F994C8AF19CCB631691811CB21A65
LOCAL_COMMITS=557ea1f,7f990da,13039ad,0f87f0e,59fc41a,0031de6,df80fd5,6ae9fe7,53eaa8e,8b71f9f,28c1cc3,2f445dd,a74c576,3c202e3,714c961,f1d9979,ba5a7d6
WORKTREE=DIRTY
DIRTY_FILES=16
DOCS_SYNC=PASS
PUSH=NONE
TAG=NONE
RELEASE=NONE
RELEASE_PUBLICATION=PENDING
CLI_CONTRACT_RUNTIME=PASS_BASELINE_DF80FD5
PRODUCTION_SIGNING_READINESS=BLOCKED
SIGNING_POLICY=UNSIGNED_PUBLIC
SEC13_TARGET_CHANNEL=Autodesk App Store
SEC13_MARKETPLACE_SIGNING=UNSIGNED_ACCEPTED | Autodesk request 36147
SEC13_PRODUCTION_SIGNING_DECISION=BLOCKED | public trust unavailable at $0; unsigned Marketplace release accepted
SEC13_MICROSOFT_STORE_MSIX=N/A | Autodesk App Store selected
PRODUCTION_READINESS=FAIL
VIRUSTOTAL=OPEN
MARKETPLACE_LEGAL=OPEN
MARKETPLACE_PUBLICATION=PENDING
NEXT=Create Autodesk App Store bundle from fresh publish outputs; close runtime/installer/legal gates; obtain final publisher approval before submission
=== END LATEST CONFIRMED STATE ===

## Test suite improvement - 2026-12-28

- Local commit: `bcc24b4dbb12cd35356d93a76a664740bd3ad946` - `test: improve suite isolation and regression coverage`.
- Applied and verified 18 files on Windows; backup: `D:\www\ExpertExport-Backup-TestSuiteImprovementsCommit-20261228_142850`.
- Full Engine suite: 1017 passed, 0 failed, 0 skipped.
- Required V1: Engine 1016/1016 and UI 180/180 passed; 0 failed; 0 notExecuted.
- UI automation: 11/11 passed. Performance gate: 1/1 passed. Installer contract: 67/67 passed.
- Coverage baseline PASS: Engine line 0.8714 / branch 0.7311; UI line 0.3199 / branch 0.2298.
- Test isolation and publish-output guards PASS. Test projects are non-packable/non-publishable and test artifacts are rejected from add-in publish output and release ZIPs.
- Group 5 overall `RESULT=PENDING` only because optional gates were not requested; no requested gate failed.
- Evidence: `D:\www\ExpertExport-Group5Tests-20261228_142640\v1`.
- No push, tag, release, installer build or Marketplace publication was performed.


Current source HEAD: `bcc24b4dbb12cd35356d93a76a664740bd3ad946`.
Documented source HEAD: bcc24b4dbb12cd35356d93a76a664740bd3ad946
Tagged source commit: c2f88be94f74e29e0c799701d3cc2c9d86f30a80
Push: NONE
Runtime: PASS for Inventor 2027 Pro remediation worktree at 2026-12-28T11:30:01Z; baseline PASS at df80fd5

Documented source HEAD: bcc24b4dbb12cd35356d93a76a664740bd3ad946
Tagged source commit: c2f88be94f74e29e0c799701d3cc2c9d86f30a80
Push: NONE
Runtime: PASS for Inventor 2027 Pro remediation worktree at 2026-12-28T11:30:01Z; baseline PASS at df80fd5

<!-- EXPERT_EXPORT_RELEASE_TRUTH_0.8.16 -->
> **Current source truth:** Expert Export 0.8.16 (`v0.8.16`) is tagged at `c2f88be94f74e29e0c799701d3cc2c9d86f30a80`.
> Release publication: PENDING verification. Existing v0.8.15 and earlier releases remain immutable.
> Current runtime: Inventor 2027 Pro remediation worktree PASS; remediation commit THIS_COMMIT. Inventor 2027 CLI Phase 2 baseline PASS at `df80fd587c0cc18191d2f5113f4d668ec411d9cb`.
> Security audit: DRAFT_NOT_PASS; production signing, VirusTotal and SmartScreen remain OPEN.
<!-- END_EXPERT_EXPORT_RELEASE_TRUTH_0.8.16 -->
<!-- EXPERT_EXPORT_RELEASE_TRUTH_0.8.14 -->
> **Historical release truth:** Expert Export 0.8.14 (`v0.8.14`) is published as a GitHub prerelease.
> Release: https://github.com/iddj27510/Expert-Export/releases/tag/v0.8.14
> Current source HEAD: `54bfe5faee9e0a895a7a078a168a2a38bb39d58c`
> Installers: `ExpertExport-Release-0.8.14.zip`, `ExpertExport-Setup-0.8.14.exe`, `ExpertExport-Setup-0.8.14.msi`
> Security audit: `PASS_LOCAL`; production signing, VirusTotal and SmartScreen remain OPEN.
<!-- END_EXERT_EXPORT_RELEASE_TRUTH_0.8.14 -->

> **Read this file first.** This is the authoritative, self-contained handover for continuing Expert Export development. The ZIP is source-only and intentionally contains no `.git`, build output, installers or release binaries. Do not ask for context: the current truth, active work, constraints, architecture, commands and next action are recorded below.

## 0. Immediate start - no questions required

1. Open **PowerShell 7 as Administrator**.
2. Extract this ZIP to a clean local folder. Treat the extraction root as the repository root.
3. Run the baseline in that order:

```powershell
Set-Location '<zip-root>'
pwsh -NoLogo -NoProfile -ExecutionPolicy Bypass -File .\BOOTSTRAP.ps1
dotnet restore ExpertExport.sln --locked-mode
dotnet build ExpertExport.sln --configuration Release --no-restore
pwsh -NoLogo -NoProfile -ExecutionPolicy Bypass -File .\scripts\tests\run_task53_telemetry_tests.ps1 -Repo .
```

4. Read `documents/CURRENT.md`, `documents/HANDOFF.txt`, `documents/testing/Runtime-Test-Status.txt`, `documents/Release-Info.txt`, `documents/ExpertExport-Status.txt`, `documents/INDEX.md`, `documents/README.txt` and `documents/releases/v0.8.16/Release-Notes-v0.8.16.md`.
5. Continue with **Next step** at the end of this README. Do not re-implement completed Task #52 and do not enable telemetry network delivery.

If Git history is required, clone the immutable tag and overlay this source snapshot:

```powershell
git clone --branch v0.8.16 --single-branch https://github.com/iddj27510/Expert-Export.git C:\src\ExpertExport-git
Copy-Item -Path '<zip-root>\*' -Destination 'C:\src\ExpertExport-git' -Recurse -Force
git -C C:\src\ExpertExport-git status --short
git -C C:\src\ExpertExport-git rev-parse HEAD
```

Do not clean, reset, stash or discard source changes. Commit, push, tag and release each require separate explicit user approval.

## 1. Current release and runtime truth

- Product: **Expert Export** Autodesk Inventor add-in.
- Current source version: **0.8.16 tagged source**.
- Current source HEAD: `bcc24b4dbb12cd35356d93a76a664740bd3ad946`.
- Documented source HEAD: `bcc24b4dbb12cd35356d93a76a664740bd3ad946`.
- Tagged source commit: `c2f88be94f74e29e0c799701d3cc2c9d86f30a80`.
- Branch: `security/harden-sec11-bounds-20261228_123310`.
- Published release: **v0.8.15 GitHub prerelease**, historical.
- v0.8.16 release publication: **PENDING verification**.
- Required V1: Engine 1016 passed, UI 180 passed, 0 failed, 0 notExecuted.
- Full tests: Engine 1017 passed; UI 180 required passed; UI automation 11 passed; 0 failed.
- Inventor 2027 CLI Phase 2 baseline: PASS at df80fd5 on Windows 11.
- Dirty worktree Inventor 2027 runtime: **PENDING**.
- Inventor 2022-2026 runtime: NOT RUN; supported targets.
- Windows 10: OUT_OF_TARGET.
- Apprentice installed branch: PASS for preserved dirty evidence; Apprentice COM disabled.
- Vault Client Basic: NOT_INSTALLED on the recorded workstation; Vault integration runtime NOT RUN.
- Production signing: BLOCKED under UNSIGNED_PUBLIC; VirusTotal and SmartScreen: OPEN.
- Basic anonymous telemetry: legal review required. Advanced telemetry: opt-in. Network delivery: DISABLED.

## 2. Active tasks and exact status

| Item | Status | Meaning / next action |
|---|---|---|
| Task #52 local crash/error reporting | **COMPLETE** | Historical implementation and Inventor 2027 runtime PASS. Do not reimplement; this is not v0.8.16 runtime proof. |
| Task #53 optional telemetry engineering | **PASS** | Two anonymous in-memory levels, privacy allowlist, settings controls, crash event source, failure containment and tests PASS. |
| Task #53 Inventor 2027 runtime | **HISTORICAL_PASS** | Historical crash smoke and telemetry summary PASS. Does not prove v0.8.16 runtime. |
| Task #53 as a whole | **PARTIAL_PASS** | Blocked on legal approval of final Level 1 model, an approved $0 anonymous receiver/transport, and receiver retention/security/DPA/cross-border transfer approval. |
| Telemetry network delivery | **DISABLED** | Must remain disabled until all Task #53 external approvals are recorded. No receiver/account/cloud backend exists. |
| Task #50 window-opening acceptance | **PASS_WITH_DOCUMENTED_PLATFORM_LIMIT** | Startup <500 ms PASS; approved incremental overhead <100 ms PASS at 49.537 ms. The original absolute <100 ms target was not met on the reference machine and remains documented as a platform limit. |
| v0.8.16 Inventor 2027 runtime | **BASELINE_PASS_DIRTY_PENDING** | CLI Phase 2 baseline PASS at df80fd5; remediation worktree PASS; evidence `D:\www\ExpertExport-CLIPhase2-df80fd5-20261227-230502`. |
| Production signing | **BLOCKED** | `UNSIGNED_PUBLIC` EXE/MSI are `NotSigned`; no trusted Authenticode certificate is available. |
| Inventor 2022-2026 runtime matrix | **NOT RUN** | Supported targets. Do not claim runtime support until each version has evidence. |
| Windows 10 runtime | **OUT_OF_TARGET** | Windows 11 Home x64 is the primary OS target. |
| Apprentice installed branch | **PASS** | Install/repair assistant installed branch PASS; Apprentice COM remains disabled. |
| Autodesk/Marketplace submission | **NOT PERFORMED** | Future release gate. |
| GitHub Actions | **BLOCKED** | Jobs did not start because of the account billing/spending-limit blocker; v0.8.14 was published manually from locally verified assets. |
| NVDA screen-reader transcript | **N/A** | Not completed; user elected to proceed. Accessibility evidence is limited to UIA, DPI 150%/200% and High Contrast. |

## 3. Known bugs, limitations and acceptance blockers

No open functional regression is recorded in the historical release evidence. The known issues are:

1. **Task #50 has a documented platform limit.** The original absolute WPF window target of <100 ms was not met: Expert Export measured 186.25 ms median and 198.2613 ms P90, while an empty WPF window measured 136.713 ms median on the same machine. The owner approved the incremental-overhead criterion; Expert Export overhead was 49.537 ms and passed. Do not describe the original absolute target as achieved.
2. **Telemetry cannot be delivered.** This is intentional and policy-bound, not a missing implementation bug. Network delivery is disabled until legal and receiver approvals exist.
3. **Installers are unsigned.** The `UNSIGNED_PUBLIC` EXE/MSI are `NotSigned`; SmartScreen or enterprise policy may warn. Verify `SHA256SUMS-UNSIGNED-0.8.16.txt`; do not describe the binaries as production-signed.
4. **Runtime support is version-specific.** Inventor 2027 CLI Phase 2 baseline is runtime PASS at df80fd5 on Windows 11. Inventor 2022-2026 are supported targets with runtime NOT RUN. Windows 10 is OUT_OF_TARGET.
5. **GitHub Actions is unavailable** because of the account billing/spending-limit blocker. Manual release evidence is valid for v0.8.14; do not claim CI ran.
6. **Vault detection robustness remains a TODO.** Year-specific Vault Client directory detection can be improved; current tested state is Vault=NOT_INSTALLED on the reference machine.

## 4. TODO backlog

### P0 - policy and release safety

- Keep telemetry network delivery disabled.
- Obtain written legal approval of the final Level 1 telemetry model.
- Select and approve a concrete $0 anonymous receiver/transport.
- Record receiver retention, security, DPA and cross-border transfer approval.
- Never overwrite an existing tag, release or published asset; never use `--clobber`.

### P1 - next engineering scope

- Task #50 is closed as `PASS_WITH_DOCUMENTED_PLATFORM_LIMIT`; preserve its evidence and do not reopen it without a new owner decision.
- Apply the approved Option A scope alignment through backup and dry-run. Reconcile v0.8.16 release evidence. Inventor 2027 CLI Phase 2 baseline is PASS at df80fd5; remediation worktree PASS.
- Keep Task #52 and Task #53 regression coverage intact.

### P2 - release readiness

- Procure/configure production signing without committing private keys or certificates.
- Run the Inventor 2022-2026 runtime matrix on real hosts.
- Keep Windows 10 outside the target scope. Preserve the Apprentice installed-branch assistant PASS and keep Apprentice COM disabled.
- Complete Autodesk/Marketplace submission requirements.
- Resolve GitHub Actions billing/spending limits and re-enable CI.

### P3 - robustness and future scope

- Improve year-specific Vault Client directory detection.
- DWG/DWF, OBJ, FBX and IFC remain planned or out of scope; do not present them as implemented.
- Keep evidence retention automatic and timestamped.

## 5. Architecture decisions and reasons

The active decision record is `documents/engineering/ARCHITECTURE-DECISIONS-20261217.md`.

- **ADR-001 - one add-in project/assembly.** `src/MainAddIn/InventorExport.MainAddIn.csproj` and `InventorExport.MainAddIn.dll` are canonical so build, publish, deploy, installer and smoke scripts cannot drift.
- **ADR-002 - one persistent queue.** SQLite `AutomationJobStore` is the only job inbox; `ExportQueueStore` is a UI facade and migrates legacy JSON once. Manual queue, Watch folder, schedules, Quick Export and CLI share semantics.
- **ADR-003 - one worker, no idle polling.** `AutomationWorkerService` is the only processor. Same-process work raises an event; cross-process changes use `FileSystemWatcher` with debounce. The main view model only runs a 30-second schedule check.
- **ADR-004 - partial MainViewModel.** `MainViewModel` is split by responsibility: construction/state, lifecycle, queue/automation, presets/settings, export, history/insights and summary/utilities. The split itself is behavior-neutral.
- **ADR-005 - Inventor-native appearance.** Fonts and colors come from Inventor; High Contrast uses Windows system colors; minimum sizes are DPI-friendly.
- **ADR-006 - About/Sys.** About contains product/support identity; Sys is optional asynchronous local diagnostics. Report and Colors share one surface. Sys is never uploaded automatically.
- **ADR-007 - localization.** English is source/fallback; `.resx` and `ResourceManager` provide translations; Inventor language selects culture; missing translations fall back without changing thread culture.
- **ADR-008 - release safety.** Existing tags/releases/assets are immutable; automation fails if a tag exists; no `--clobber`; no new tag/release without a new version, fresh gates and explicit approval.
- **ADR-017 - local-only crash reporting.** Fixed allowlist schema; no identifiers, paths, names, document content, exception text, stack traces, precise timestamps, email or IP; screenshot only after explicit action, metadata-stripped and dimension-bounded; local storage under `%LOCALAPPDATA%\ExpertExport\crash-reports`; no network transport.
- **Telemetry design.** Two anonymous in-memory levels share `TelemetryService`; `NullTelemetryTransport` is the default; no HTTP/socket/file transport exists; crash events use a closed-set category mapper; failures are contained.
- **Scope policy.** Primary target is Inventor Professional 2027 on Windows 11 Home x64. Inventor 2022+ is the supported target range. Vault Client Basic is a supported detection target and is not required for core export. Basic telemetry uses a legally approved anonymous allowlist; advanced telemetry is opt-in; network delivery remains disabled.
- **Licensing.** FREE includes all implemented core export functionality and is unlimited, offline and account-free. Paid is the definitive premium edition with ProAutomation queue, CLI and ZIP. Paid uses offline machine-bound ECDSA entitlement; invalid/wrong-machine licences fall back to FREE. No cloud licensing or network activation.
- **Dependency safety.** DXF/STEP/PDF block missing references with `E_MISSING_REFERENCES`; recursive reference traversal is preferred with a 10,000-document safety limit; Model State uses `Update2` with `Update` fallback.
- **Ribbon/API compatibility.** Inventor 2027 is the primary target and uses modern command APIs; Inventor 2022 and later retain legacy paths with reflection fallback. Live capability detection uses the maximum available API and degrades gracefully. Build compatibility is not runtime proof.

## 6. Repository path structure

```text
<zip-root>/
  README.md                         # this authoritative handover
  BOOTSTRAP.ps1                     # environment/interop/sample verification
  ExpertExport.sln
  Directory.Build.props
  src/
    Common/Core/                    # domain, licensing, telemetry, diagnostics
    Common/UI/                      # WPF, MVVM, crash UI, localization
    Features/Engines/               # DXF/STEP/PDF/STL and verification engines
    MainAddIn/                      # canonical Inventor add-in entry point
  tests/
    InventorExport.Engines.Tests/
    InventorExport.UI.Tests/
  installer/
    ExpertExport.iss
    _version.ps1
    build_installer.ps1
    tests/
    wix/
  scripts/
    build/                          # clean, build, publish, deploy
    installer/                      # packaging and installer support
    tests/                          # task gate drivers
    verification/                   # Phase 6, Task 53, Phase 7, compatibility
    security/                       # PowerShell/CI/static policy
    docs/                           # documentation verifier
    operations/                     # inventory and operational helpers
    release/                        # signing support
  documents/
    CURRENT.md
    HANDOFF.txt
    INDEX.md
    engineering/
    legal/
    testing/
    releases/v0.8.14/
    operations/
    planning/                       # includes historical/superseded inputs
  handover/evidence/v0.8.14/
  lib/                              # required interop/stdole build references
  FILE-LIST.txt
  SHA256SUMS.txt
  HANDOVER-METADATA.json
```

Generated `bin/`, `obj/`, `.vs/`, `node_modules/`, `OldVersions/`, `artifacts/`, `releases/`, `TestResults/` and `coverage/` are intentionally absent. Release binaries are on GitHub, not in this source ZIP.

## 7. Build instructions

Run from the ZIP root in PowerShell 7:

```powershell
Set-Location '<zip-root>'
pwsh -NoLogo -NoProfile -ExecutionPolicy Bypass -File .\BOOTSTRAP.ps1
dotnet restore ExpertExport.sln --locked-mode
dotnet build ExpertExport.sln --configuration Release --no-restore
pwsh -NoLogo -NoProfile -ExecutionPolicy Bypass -File .\scripts\build\build_all.ps1
pwsh -NoLogo -NoProfile -ExecutionPolicy Bypass -File .\scripts\build\publish.ps1
```

Expected targets include `net48`, `net8.0-windows` and `net10.0-windows`. A successful build is not runtime verification. Preserve `lib/` interop assemblies required by build/publish; never deploy Autodesk interop or `stdole` as application payload.

## 8. Test instructions

Close Inventor before installer/runtime tests. Use an elevated PowerShell 7 session for Inventor and installer gates.

```powershell
Set-Location '<zip-root>'

# Task #53 build, Engine/UI tests and static no-network/no-disk gate
pwsh -NoLogo -NoProfile -ExecutionPolicy Bypass -File .\scripts\tests\run_task53_telemetry_tests.ps1 -Repo .

# Source verification (use -SkipBuild only when fresh build/test evidence already exists)
pwsh -NoLogo -NoProfile -ExecutionPolicy Bypass -File .\scripts\verification\phase6_source_verify.ps1 -Repo . -OutputRoot D:\www\---

# Deploy and real Inventor 2027 runtime
pwsh -NoLogo -NoProfile -ExecutionPolicy Bypass -File .\scripts\build\deploy.ps1
pwsh -NoLogo -NoProfile -ExecutionPolicy Bypass -File .\scripts\verification\task53_telemetry_runtime_verify.ps1 -Repo . -SkipBuild -SkipDeploy
pwsh -NoLogo -NoProfile -ExecutionPolicy Bypass -File .\scripts\verification\phase6_runtime_verify.ps1 -Repo . -OutputRoot D:\www\---

# Installer gates
pwsh -NoLogo -NoProfile -ExecutionPolicy Bypass -File .\installer\tests\installer_contract_tests.ps1
pwsh -NoLogo -NoProfile -ExecutionPolicy Bypass -File .\installer\tests\installer_smoke_test.ps1 -IncludePerMachine
pwsh -NoLogo -NoProfile -ExecutionPolicy Bypass -File .\installer\wix\build_msi.ps1 -TestMode
pwsh -NoLogo -NoProfile -ExecutionPolicy Bypass -File .\installer\tests\msi_lifecycle_test.ps1

# Package and release gate
pwsh -NoLogo -NoProfile -ExecutionPolicy Bypass -File .\scripts\installer\ci_package_release.ps1 -Version 0.8.16 -OutputDirectory artifacts/release/0.8.16
pwsh -NoLogo -NoProfile -ExecutionPolicy Bypass -File .\scripts\verification\phase7_release_gate.ps1 -Repo . -OutputRoot D:\www\--- -AssetsDirectory artifacts/release
```

Do not claim a skipped, unavailable or failed gate as PASS. MSI exit code 0 alone is insufficient: verify the deployed MainAddIn DLL hash against the candidate.

## 9. Git status at packaging

Current source state:

- Remote: https://github.com/iddj27510/Expert-Export.git
- Branch: `fix/v0.8.16-docs-verifier-20261227_202140`
- Current source HEAD: `6ae9fe7ab3600ebd46db8f2d7d9da3c8d022a3bd`
- Tagged source commit: `c2f88be94f74e29e0c799701d3cc2c9d86f30a80`
- Tag: `v0.8.16`
- Worktree: **CLEAN**; documentation/verifier sync committed.
- Commit: `6ae9fe7ab3600ebd46db8f2d7d9da3c8d022a3bd`
- Push: **NONE**
- Release publication: **PENDING verification**

Historical v0.8.14 packaging snapshot:

- Branch: `task53-optional-telemetry-docs_20261223_085540`
- HEAD at packaging: `922f88ad181fb6be93fb89d9417590ebef01e58c`
- Tag: `v0.8.14`
- Tag/release commit: `3b7d80d69a0629c2a5e4a780744a90ce70ab6ec5`
- Worktree at packaging: **CLEAN**
- Release: https://github.com/iddj27510/Expert-Export/releases/tag/v0.8.14

The ZIP intentionally excludes `.git`. Historical status is a snapshot, not a live Git repository.
## 10. Evidence and document precedence

Use this order:

1. This root `README.md` and the v0.8.16 current source truth.
2. `documents/CURRENT.md`, `documents/HANDOFF.txt` and `documents/testing/Runtime-Test-Status.txt`.
3. `documents/Release-Info.txt`, `documents/ExpertExport-Status.txt`, `documents/INDEX.md` and `documents/README.txt`.
4. `documents/releases/v0.8.16/Release-Notes-v0.8.16.md`.
5. `documents/planning/Capability-Registry-v1.0.0.json` for capability scope and V1/Later status.
6. Historical evidence under `documents/releases/v0.8.15/`, `documents/releases/v0.8.14/` and `handover/evidence/v0.8.13/`.

Current compact entry points are `AI-SESSION-MEMORY.md` and `documents/README.txt`. Historical files such as `HANDOVER-FOR-NEXT-AI-v0.8.9.md`, `documents/history/`, archived planning/release snapshots and pre-sync snapshots under `documents/history/documentation-sync-20261223/` are retained for auditability and must not override current evidence.
## 11. #1 SISTEM - complete session rules

1. User communication is **Serbian Ekavian Latin**, concise. Code, comments, logs and documentation are **English**.
2. Current repository evidence overrides historical handovers, prompts and lessons.
3. Never claim an unexecuted, skipped or failed gate as PASS.
4. Build PASS is not runtime PASS.
5. Current v0.8.16 Inventor 2027 CLI Phase 2 runtime is **PASS** at df80fd5. Inventor 2022-2026, Windows 10 and Apprentice remain **NOT RUN**.
6. FREE remains unlimited, offline, local-first and account-free.
7. Paid remains offline and machine-bound; invalid entitlement falls back to FREE.
8. Existing v0.8.5-v0.8.14 tags, releases and published assets are immutable.
9. No new tag/release without a new version, fresh gates and explicit approval.
10. Commit, push, tag and release are four separate operations and require four separate explicit approvals.
11. Use PowerShell 7 runners with UTF-8 BOM, `try/catch/finally`, timestamped evidence and clipboard output.
12. No `Read-Host`, `pause`, `.cmd`, append redirection or interactive prompts.
13. MSI exit code 0 is insufficient; deployed DLL hash must match the candidate.
14. Installer tests must use isolated AppId/ProductCode/UpgradeCode, install root and registry key.
15. Never touch production during isolated tests. Back up, verify hashes and restore when required.
16. Keep private keys, certificates, passwords and local signing configuration out of source and handover packages.
17. If a command fails, stop, preserve evidence and report the exact failure.
18. Back up before changes and preserve exact failure evidence.
19. Keep generated output out of source control and out of lean handover packages.
20. Preserve `lib/` interop assemblies required for build and publish scripts; never deploy them.
21. Test assemblies, testhost and xUnit must never appear in publish, installer source/payload or handover runtime.
22. Do not describe unsigned EXE/MSI as production-signed.
23. Do not enable telemetry network delivery without legal approval and a concrete approved $0 anonymous receiver/transport with retention/DPA/transfer approval.
24. Do not collect identifiers, paths, names, document content, exception text, precise timestamps or IP addresses in telemetry.
25. A skipped or unavailable external gate is PENDING, not PASS.
26. Never overwrite or delete an existing GitHub release; do not use `--clobber`.
27. Build a fresh test MSI from current publish output before MSI lifecycle tests; never reuse stale metadata.
28. Verify handover ZIP exclusions, file list and hashes before delivery.
29. If `D:\www` files move into `D:\www\---`, restore the exact path and continue; do not assume data loss.
30. The next AI reads this README, runs `BOOTSTRAP.ps1`, verifies the baseline, then continues with the recorded next step without asking for context.

## 12. Next step - choose the next development objective

Documentation is synchronized to **v0.8.16 tagged source**. Task #50 is closed as `PASS_WITH_DOCUMENTED_PLATFORM_LIMIT`; Task #52 is complete; Task #53 engineering is PASS and its Inventor 2027 runtime result is historical; v0.8.16 Inventor 2027 CLI Phase 2 baseline is PASS at df80fd5, the remediation worktree runtime is PASS, and external legal/receiver approvals remain pending.

No new tag, release or installer publication is currently authorized.

1. Run the baseline build and Task #53 tests from section 0.
2. Read `documents/CURRENT.md`, `documents/HANDOFF.txt`, `documents/testing/Runtime-Test-Status.txt` and `documents/releases/v0.8.16/Release-Notes-v0.8.16.md`.
3. Reconcile v0.8.16 release evidence after the committed documentation/verifier sync.
4. Keep telemetry network delivery disabled until all external approvals are recorded.
5. Re-run source, Inventor 2027 runtime and affected installer/package gates after any runtime-affecting change.

**First high-value files for the next selected task:**

- `documents/CURRENT.md`
- `documents/testing/Runtime-Test-Status.txt`
- `documents/engineering/ARCHITECTURE-DECISIONS-20261217.md`
- `scripts/verification/phase6_runtime_verify.ps1`
- `scripts/verification/phase7_release_gate.ps1`

## 13. Handover package integrity

- `FILE-LIST.txt` contains every included file.
- `SHA256SUMS.txt` contains SHA-256 hashes for included files except itself.
- `HANDOVER-METADATA.json` records version, timestamp, source Git state and release identity.
- The ZIP excludes `.git`, `bin`, `obj`, `.vs`, `node_modules`, `OldVersions/`, generated `artifacts/`, root `releases/`, `backups/`, `installer/wix/stage/`, `installer/backup-*`, `.wrangler/`, `TestResults/`, `coverage/`, `*.exe`, `*.msi`, `*.zip`, `*.user`, `*.prompt`, `*.pdb`, `*.suo`, `*.bak`, local signing JSON, private-key/certificate material and common secret files.
- The ZIP contains source and text evidence only. Download installers from the immutable v0.8.15 GitHub release if needed.

**Final instruction:** read this README, run `BOOTSTRAP.ps1`, verify the baseline, review the corrected documentation/verifier diff, then decide on the local 12-file commit with explicit owner approval. Inventor 2027 CLI Phase 2 runtime is already PASS at df80fd5. Do not enable telemetry delivery or create a new release without fresh gates and approval.

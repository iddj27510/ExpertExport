# Expert Export v0.8.16 - Current AI Handover

=== EXPERT EXPORT LATEST CONFIRMED STATE 0.8.16 / DIRTY HANDOVER WORKTREE ===
LATEST_TIMESTAMP_UTC=2026-12-28T21:22:38Z
DOCUMENTATION_REFRESH_TIMESTAMP=2026-12-28T21:32:55Z
CURRENT_SOURCE_HEAD=bcc24b4dbb12cd35356d93a76a664740bd3ad946
DOCUMENTED_SOURCE_HEAD=bcc24b4dbb12cd35356d93a76a664740bd3ad946
CURRENT_BRANCH=docs/sync-dirty-markers-20261228_193408
TAGGED_SOURCE_COMMIT=c2f88be94f74e29e0c799701d3cc2c9d86f30a80
WORKTREE=DIRTY
DIRTY_FILES=30
DIRTY_TRACKED_FILES=30
UNTRACKED_FILES=4
DIRTY_TOTAL=34
BUILD=PASS_DIRTY_WORKTREE
TESTS=PASS_DIRTY_WORKTREE
WINDOWS_FULL_ENGINE_TESTS=PASS | passed=1019 failed=0 skipped=0 total=1019
WINDOWS_REQUIRED_V1=PASS | Engine 1016/1016; UI 180/180; 0 failed; 0 notExecuted
WINDOWS_UI_TESTS=PASS | passed=195 failed=0 skipped=7 total=202
WINDOWS_UI_AUTOMATION=PASS | 11/11
CLEAN_HEAD_BUILD_TEST=PENDING_CLEAN_HEAD
SECRETS_SCAN=PENDING
SBOM_HASH_EVIDENCE=PENDING
INVENTOR_2027_FULL_EXPORT_RUNTIME=PASS_DIRTY_WORKTREE
INVENTOR_2027_FULL_EXPORT_EVIDENCE=D:\www\ExpertExport-Phase6-Runtime-20261228-202730-107
CLEAN_HEAD_INVENTOR_RUNTIME=NOT_RUN
INVENTOR_2022_2026_RUNTIME=IMPLEMENTED_NOT_RUNTIME_VERIFIED
WINDOWS_10_RUNTIME=OUT_OF_TARGET
VAULT_RUNTIME=PENDING
PHASE15_RIBBON_RUNTIME=PENDING
SEC13_ORIGINAL_BEFORE_BACKUP=PASS
SEC13_CUSTODY_EVIDENCE=PENDING
SEC13_RECOVERY_TEST=PENDING
SEC13_ROTATION_POLICY=PENDING
SECURITY_AUDIT=DRAFT_NOT_PASS
PRODUCTION_SIGNING=BLOCKED
VIRUSTOTAL=OPEN
SMARTSCREEN=OPEN
MARKETPLACE_LEGAL=OPEN
PRODUCTION_READINESS=FAIL
RELEASE_CONSISTENCY=FAIL_OPEN_GATES
V0.8.16_PUBLICATION=PENDING
PUBLISHED_RELEASE=v0.8.15 GitHub prerelease (historical)
PUBLISHER_LEGAL_PATCH=APPLIED
PUBLISHER_LEGAL_PATCH_TIMESTAMP=2026-12-28T17:13:28.4345554Z
PUBLISHER_LEGAL_PATCH_SCOPE=EULA;Privacy;Listing;Third-Party-Notices;Help
PUBLISHER_LEGAL_PATCH_COMMIT=NONE
PUBLISHER_LEGAL_PATCH_PUSH=NONE
PUBLISHER_LEGAL_PATCH_PUBLICATION=NONE
HANDOVER_ZIP=D:\www\ExpertExport-Handover-20261228_222238.zip
HANDOVER_ZIP_VERIFICATION=PASS
HANDOVER_SECURITY_SCAN=PASS
HANDOVER_EVIDENCE_COMPLETE=True
HANDOVER_FILE_COUNT=1606
HANDOVER_SIZE_BYTES=14084531
HANDOVER_GIT_BUNDLE_BYTES=5955252
HANDOVER_CLIPBOARD_READBACK=PASS
TELEMETRY_NETWORK_DELIVERY=DISABLED
COMMIT=NONE
PUSH=NONE
TAG=NONE
RELEASE=NONE
DEPLOY=NONE
INSTALLER=NONE
APPBUNDLE=NONE
SIGNING=NONE
PRIVATE_KEY_EXPORT=NONE
MARKETPLACE_SUBMISSION=NOT_APPROVED
NEXT=Run Windows Steps 1-3 in order: SecretsScan, SBOM/hash evidence, clean HEAD build/test in a separate temporary clone. Stop on the first non-PASS.
=== END LATEST CONFIRMED STATE ===

## 1. Immediate start

1. Open PowerShell 7 as Administrator.
2. Use the existing repository at `D:\projects\Autodesk\Add-in\ExpertExport`. Do not clean, reset, stash or discard the dirty worktree.
3. Verify the recorded Git state:

```powershell
Set-Location 'D:\projects\Autodesk\Add-in\ExpertExport'
git status --short
git rev-parse HEAD
git branch --show-current
```

4. Read `documents/CURRENT.md`, `documents/HANDOFF.txt`, `documents/testing/Runtime-Test-Status.txt`, `documents/Release-Info.txt`, `documents/ExpertExport-Status.txt`, `documents/INDEX.md`, `documents/README.txt` and `documents/releases/v0.8.16/Release-Notes-v0.8.16.md`.
5. Place the four Steps 1-3 scripts on `D:\www\` under their delivered names and run them in order. Stop on the first non-PASS.
6. Do not enable telemetry network delivery. Do not commit, push, tag, release, deploy, build installers/AppBundle, sign, export private keys or submit to Marketplace without separate explicit approval.

## 2. Current release and runtime truth

- Product: Expert Export Autodesk Inventor add-in.
- Current source version: v0.8.16 tagged source plus the dirty remediation/handover worktree.
- Current source HEAD: `bcc24b4dbb12cd35356d93a76a664740bd3ad946`.
- Documented source HEAD: `bcc24b4dbb12cd35356d93a76a664740bd3ad946`.
- Tagged source commit: `c2f88be94f74e29e0c799701d3cc2c9d86f30a80`.
- Current branch: `docs/sync-dirty-markers-20261228_193408`.
- Worktree: DIRTY; 30 tracked dirty files; 4 untracked files; 34 total.
- Published release: v0.8.15 GitHub prerelease, historical.
- v0.8.16 publication: PENDING.
- Build and tests: PASS_DIRTY_WORKTREE.
- Full Engine tests: 1019 passed, 0 failed, 0 skipped.
- Required V1: Engine 1016/1016 and UI 180/180 passed; 0 failed; 0 notExecuted.
- UI tests: 195 passed, 7 skipped, 202 total. UI automation: 11/11 passed.
- Inventor 2027 full export runtime: PASS_DIRTY_WORKTREE; evidence `D:\www\ExpertExport-Phase6-Runtime-20261228-202730-107`.
- Clean HEAD build/test: PENDING_CLEAN_HEAD. Clean HEAD Inventor runtime: NOT_RUN.
- Inventor 2022-2026: IMPLEMENTED_NOT_RUNTIME_VERIFIED. Windows 10: OUT_OF_TARGET. Vault: PENDING.
- Phase 15 ribbon verifier is already included in HEAD; Phase 15 ribbon runtime is PENDING.
- Production signing: BLOCKED. VirusTotal, SmartScreen and Marketplace legal: OPEN.
- Basic anonymous telemetry: schema-v2 aggregate export, crash, feature-use and option-use counters; legal review required. Advanced telemetry: opt-in. Production client network delivery: DISABLED; temporary Cloudflare receiver schema-v2 verified.

## 3. Active gates and exact status

| Item | Status | Meaning / next action |
|---|---|---|
| Windows SecretsScan | PENDING | Run first. Stop on non-PASS. |
| SBOM regeneration and hash evidence | PENDING | Run only after SecretsScan PASS. |
| Clean HEAD build/test | PENDING_CLEAN_HEAD | Run in a separate temporary clone after Steps 1-2 PASS. |
| Inventor 2027 dirty-worktree full export runtime | PASS_DIRTY_WORKTREE | Evidence `D:\www\ExpertExport-Phase6-Runtime-20261228-202730-107`. |
| Inventor 2027 clean HEAD runtime | NOT_RUN | Requires separate approval after Steps 1-3 PASS. |
| Inventor 2022-2026 runtime | IMPLEMENTED_NOT_RUNTIME_VERIFIED | Real hosts are not available. |
| Windows 10 runtime | OUT_OF_TARGET | Windows 11 Home x64 is the primary OS target. |
| Vault Client Basic runtime | PENDING | Vault is not required for core export. |
| Phase 15 ribbon runtime | PENDING | The verifier change is already in HEAD; no current diff. |
| SEC-13 original before-backup audit | PASS | Evidence `D:\www\ExpertExport-SEC13BackupAudit-20261228_195800`. |
| SEC-13 custody evidence | PENDING | Formal evidence remains open. |
| SEC-13 recovery test | PENDING | Do not run without separate approval. |
| SEC-13 rotation policy | PENDING | Do not claim closure. |
| Publisher legal patch | APPLIED | Timestamp `2026-12-28T17:13:28.4345554Z`; commit/push/publication NONE. |
| Security audit | DRAFT_NOT_PASS | Formal closure is open. |
| Production readiness | FAIL | Open gates remain. |
| Release consistency | FAIL_OPEN_GATES | Do not publish. |
| Autodesk/Marketplace submission | NOT_APPROVED | Future release gate. |

## 4. Known limitations and blockers

1. Clean HEAD build/test and clean HEAD Inventor runtime are not proven.
2. Inventor 2022-2026 runtime is not verified on real hosts.
3. Windows 10 is outside the target scope.
4. Vault Client Basic runtime is pending.
5. Phase 15 ribbon runtime is pending for the current source state.
6. Production signing is blocked; current or future unsigned packages must not be described as production-signed.
7. VirusTotal, SmartScreen and Marketplace legal gates remain open.
8. SEC-13 custody evidence, recovery test and rotation policy remain pending.
9. Telemetry network delivery is disabled by policy.
10. GitHub Actions remains unavailable unless fresh evidence says otherwise.

## 5. Next actions

1. Run SecretsScan on the current repository and preserve the report.
2. Regenerate the SBOM and hash evidence only after SecretsScan PASS.
3. Run clean HEAD build/test in a separate temporary clone only after Steps 1-2 PASS.
4. Return per-step RESULT, OVERALL, exit codes, evidence paths and the first error with line/stack.
5. Request separate approval for Inventor 2027 clean HEAD runtime and SEC-13 recovery/rotation work.
6. Do not perform commit, push, tag, release, deploy, installer, AppBundle, signing, private-key export or Marketplace actions without explicit approval.

## 6. Product policy

- FREE: 0 USD, all implemented core export functionality, unlimited exports, no account, no activation and no intrusive upgrade messages.
- Paid: 45 USD one-time, premium automation including persistent queue, CLI submit/status/cancel and ZIP delivery.
- Paid is the definitive premium edition. Additional premium capabilities require explicit approval.
- No monthly or yearly subscription. The Paid licence is perpetual for the current major release.
- Licensing is local and offline. Paid activation uses a signed machine-bound licence file.
- There is no cloud licensing, account or network activation dependency.
- Basic anonymous telemetry is limited to a legally approved allowlist of aggregate export, crash, feature-use and option-use counters. Raw clickstream and identifiers are forbidden. Advanced telemetry requires explicit opt-in. Production client network delivery remains disabled.
- Local diagnostic logging and local crash/error reports are separate from telemetry and have no network transport.
- Tampered licences and licences issued for another machine are rejected and runtime falls back to FREE.

## 7. Architecture decisions

The active decision record is `documents/engineering/ARCHITECTURE-DECISIONS-20261217.md`.

- ADR-001: one canonical add-in project and assembly.
- ADR-002: SQLite `AutomationJobStore` is the persistent job inbox; `ExportQueueStore` is a UI facade.
- ADR-003: one worker, no idle polling; same-process events and debounced `FileSystemWatcher` for cross-process changes.
- ADR-004: `MainViewModel` is split by responsibility.
- ADR-005: Inventor-native fonts, colors and High Contrast behavior.
- ADR-006: About/Sys identity and local diagnostics; no automatic upload.
- ADR-007: English source/fallback with `.resx` localization and Inventor language selection.
- ADR-008: existing tags, releases and assets are immutable; no `--clobber`.
- ADR-017: local-only crash reporting with a fixed allowlist and no network transport.
- Telemetry: two anonymous aggregate levels with durable offline state; `NullTelemetryTransport` is the default for production clients; the temporary Cloudflare Worker/D1 receiver is schema-v2 deployed and verified; production client network delivery disabled. Canonical record: `documents/Telemetry-Cloudflare-Current-20261230.md`.
- Scope: primary target Inventor Professional 2027 on Windows 11 Home x64; Inventor 2022+ build targets; Vault detection supported; runtime evidence tracked per version.
- Licensing: FREE core export plus offline machine-bound Paid entitlement with FREE fallback.
- Dependency safety: missing references fail closed; recursive traversal has a 10,000-document limit; Model State uses `Update2` with `Update` fallback.
- Ribbon/API compatibility: Inventor 2027 primary target; legacy paths with reflection fallback for Inventor 2022 and later; build compatibility is not runtime proof.

## 8. Repository structure

```text
D:\projects\Autodesk\Add-in\ExpertExport
  README.md
  AI-SESSION-MEMORY.md
  PROJECT-RULES.md
  APPLY-README.txt
  README.txt
  changed-files.json
  BOOTSTRAP.ps1
  ExpertExport.sln
  Directory.Build.props
  src/
    Common/Core/
    Common/UI/
    Features/Engines/
    MainAddIn/
  tests/
    InventorExport.Engines.Tests/
    InventorExport.UI.Tests/
  installer/
  scripts/
    build/
    installer/
    tests/
    verification/
    security/
    docs/
    operations/
    release/
  documents/
    CURRENT.md
    HANDOFF.txt
    INDEX.md
    CHANGELOG.md
    engineering/
    legal/
    marketplace/
    operations/
    planning/
    releases/
    security/
    testing/
  handover/
  lib/
```

Generated `bin/`, `obj/`, `.vs/`, `node_modules/`, `artifacts/`, `releases/`, `TestResults/` and `coverage/` are not source deliverables.

## 9. Build and test commands

Run from the repository root in PowerShell 7:

```powershell
Set-Location 'D:\projects\Autodesk\Add-in\ExpertExport'
dotnet restore ExpertExport.sln --locked-mode
dotnet build ExpertExport.sln -c Release --no-restore -p:TreatWarningsAsErrors=true -p:NuGetAudit=false
dotnet format analyzers ExpertExport.sln --verify-no-changes --no-restore --severity warn
```

Clean HEAD build/test must run in a separate temporary clone. Do not clean or reset the current dirty worktree.

Windows Steps 1-3 must run in this order:

```powershell
pwsh -NoLogo -NoProfile -ExecutionPolicy Bypass -File 'D:\www\ExpertExport-SecretsScan-20261229_000000.ps1' -Repo 'D:\projects\Autodesk\Add-in\ExpertExport'
pwsh -NoLogo -NoProfile -ExecutionPolicy Bypass -File 'D:\www\ExpertExport-SBOM-HashEvidence-20261229_000000.ps1' -Repo 'D:\projects\Autodesk\Add-in\ExpertExport'
pwsh -NoLogo -NoProfile -ExecutionPolicy Bypass -File 'D:\www\ExpertExport-CleanBuild-Test-20261229_000000.ps1' -Repo 'D:\projects\Autodesk\Add-in\ExpertExport'
```

Do not claim a skipped, unavailable or failed gate as PASS. MSI exit code 0 alone is insufficient: verify the deployed MainAddIn DLL hash against the candidate.

## 10. Git and safety state

- Current source HEAD: `bcc24b4dbb12cd35356d93a76a664740bd3ad946`.
- Current branch: `docs/sync-dirty-markers-20261228_193408`.
- Worktree: DIRTY; 30 tracked dirty files; 4 untracked files; 34 total.
- COMMIT=NONE.
- PUSH=NONE.
- TAG=NONE.
- RELEASE=NONE.
- DEPLOY=NONE.
- INSTALLER=NONE.
- APPBUNDLE=NONE.
- SIGNING=NONE.
- PRIVATE_KEY_EXPORT=NONE.
- MARKETPLACE_SUBMISSION=NOT_APPROVED.

Historical v0.8.14 and v0.8.15 release evidence remains immutable. It does not prove the current dirty worktree or a clean HEAD build.

## 11. Changed-file manifest

`changed-files.json` preserves the supplied patch manifest for `scripts/verification/phase15_ribbon_runtime_verify.ps1`. The file is already included in the current HEAD and has no current git diff. Phase 15 ribbon runtime remains PENDING and is not claimed as PASS.

## 12. Evidence precedence

1. This README and the current canonical state block.
2. `documents/CURRENT.md`, `documents/HANDOFF.txt` and `documents/testing/Runtime-Test-Status.txt`.
3. `documents/Release-Info.txt`, `documents/ExpertExport-Status.txt`, `documents/INDEX.md` and `documents/README.txt`.
4. `documents/releases/v0.8.16/Release-Notes-v0.8.16.md`.
5. `documents/planning/Capability-Registry-v1.0.0.json` and `documents/planning/Scope-Policy-20261228.json`.
6. Security evidence and SEC-13 custody/backup evidence.
7. Historical evidence under `documents/releases/`, `documents/history/`, `documents/archive/` and pre-sync snapshots.

Historical files are retained for auditability and do not override current evidence.

## 13. Session rules

1. User communication is Serbian Ekavian Latin, concise. Code, comments, logs and documentation are English.
2. Current repository evidence overrides historical handovers, prompts and lessons.
3. Never claim an unexecuted, skipped or failed gate as PASS.
4. Build PASS is not runtime PASS. Dirty-worktree PASS is not clean-HEAD PASS.
5. FREE remains unlimited, offline, local-first and account-free.
6. Paid remains offline and machine-bound; invalid entitlement falls back to FREE.
7. Existing v0.8.5-v0.8.16 tags, releases and published assets are immutable.
8. Commit, push, tag, release, deploy, installer, AppBundle, signing, private-key export and Marketplace submission each require separate explicit approval.
9. Use PowerShell 7 runners with UTF-8 BOM, `try/catch/finally`, timestamped evidence and clipboard output.
10. No `Read-Host`, `pause`, `.cmd`, append redirection or interactive prompts.
11. MSI exit code 0 is insufficient; deployed DLL hash must match the candidate.
12. Installer tests must use isolated AppId/ProductCode/UpgradeCode, install root and registry key.
13. Never touch production during isolated tests. Back up, verify hashes and restore when required.
14. Keep private keys, certificates, passwords and local signing configuration out of source and handover packages.
15. If a command fails, stop, preserve evidence and report the exact failure.
16. Keep generated output out of source control and out of lean handover packages.
17. Preserve `lib/` interop assemblies required by build and publish scripts; never deploy them as application payload.
18. Test assemblies, testhost and xUnit must never appear in publish, installer source/payload or handover runtime.
19. Do not describe unsigned EXE/MSI as production-signed.
20. Do not enable telemetry network delivery without legal approval and a concrete approved anonymous receiver/transport with retention/DPA/transfer approval.
21. A skipped or unavailable external gate is PENDING, not PASS.
22. Never overwrite or delete an existing GitHub release; do not use `--clobber`.
23. Build fresh test installers from current publish output before lifecycle tests; never reuse stale metadata.
24. Verify handover ZIP exclusions, file list and hashes before delivery.

## 14. Handover package integrity

- Verified ZIP: `D:\www\ExpertExport-Handover-20261228_222238.zip`.
- ZIP_VERIFICATION=PASS.
- SECURITY_SCAN=PASS.
- EVIDENCE_COMPLETE=True.
- FILE_COUNT=1606.
- SIZE_BYTES=14084531.
- GIT_BUNDLE_BYTES=5955252.
- CLIPBOARD_READBACK=PASS.
- Backup: `D:\www\ExpertExport-Handover-Backup-20261228_222238`.

Final instruction: run Windows Steps 1-3 in order and stop on the first non-PASS. Keep telemetry network delivery disabled. Do not perform any release, installer, signing, private-key or Marketplace action without fresh gates and explicit approval.

# Expert Export Parent Documentation Changelog

## Unreleased - 2026-12-29 - Clean HEAD baseline, R8 UI build/test/deploy and pending runtime

- Current source and documented HEAD: `162135791ea6ce0676ec62bbf26dd3729ed6b174`.
- Current branch: `fix/sbom-raw-nupkg-hash-20261228_231125`; existing `v0.8.16` tag commit: `c2f88be94f74e29e0c799701d3cc2c9d86f30a80`; current source not published.
- Main worktree preserved: DIRTY; `DIRTY_TOTAL=41`; `SOURCE_DIRTY_PRESERVED=true`; `git diff --check=PASS`.
- Clean HEAD baseline build/test PASS at `D:\www\ExpertExport-CleanHeadRebuild-20261229_001300`: Engine 1017/1017; UI 192 passed + 7 not executed, 199 total; Required V1 Engine 1016/1016 and UI 180/180.
- Inventor 2027 clean HEAD baseline runtime PASS at `D:\www\ExpertExport-Inventor2027CleanHeadRuntime-20261229_001502`; project scope and full export runtime PASS; DXF/STEP/PDF outputs verified; empty fixture produced no DXF; queue cancel and persistence PASS.
- Runtime wrapper validation remains `FAIL_MARKER_MISMATCH_CONFIRMED`; child `RESULT=PASS` and saved-evidence acceptance PASS.
- Plugin rollback PASS; current plugin original hash PASS; temporary runtime plugin rolled back.
- R8 UI worktree: `D:\www\ExpertExport-UI-Worktree-AutoCollectAlwaysOn-20261229_064809`; branch `ui/auto-collect-always-on-20261229_064809`; HEAD `fdbb992d5dab4c50b7b5c1f3a23c94770f9321b6`; dirty worktree preserved with 48 expected paths.
- R8 evidence: `D:\www\ExpertExport-WindowsUiRefresh-WCAG-20261229_065125`; build PASS; Engine 1022/1022; required UI 185/185; WCAG AA 9/9; UI Automation 14/14; publish PASS.
- R8 UI contract: `MESSAGEBOX_COUNT=0`; Quick Settings ribbon PASS; Quick Export ZeroDoc PASS; Auto Collect always ON with checkbox removed and manual Collect retained.
- R8 deploy PASS to `C:\ProgramData\Autodesk\ApplicationPlugins\ExpertExport-2027`; backup `D:\www\ExpertExport-PluginBackup-20261229_065326`; MainAddIn, Core, UI and Engines hashes verified.
- R8 delivery ZIP SHA256: `df0abcf9b94aac17621be5aea3aed87def01437147dc2fddb3aa6a120dfa2657`; patch SHA256: `82baee8d28592dd98ab14f3137aba4e5c16033259625a34a03d259763a1e0870`.
- `UI_R8_RUNTIME=PENDING_NOT_RUN`; `INVENTOR_RUNTIME=PENDING_NOT_RUN | scope=R8 UI refresh`; `INSTALLER_BUILD=PENDING_NOT_RUN`.
- Free-only policy: `PAID_SERVICES=NONE`; `SIGNING_POLICY=UNSIGNED_PUBLIC`; `PRODUCTION_SIGNING_READINESS=BLOCKED_NOT_REQUIRED_FOR_UNSIGNED_RELEASE`.
- `SEC13_RECOVERY_TEST=N/A_UNSIGNED_FREE_RELEASE`; `SEC13_ROTATION_POLICY=N/A_UNSIGNED_FREE_RELEASE`.
- `SECURITY_AUDIT=DRAFT_NOT_PASS`; `PRODUCTION_READINESS=FAIL_OPEN_GATES`; `RELEASE_CONSISTENCY=FAIL_OPEN_GATES`; SecretsScan, SBOM/hash evidence, VirusTotal, SmartScreen, legal, formal SEC-01-SEC-03 closure, Vault runtime and installer gates remain open.
- No new commit, push, tag, release, installer or Marketplace action was performed.
- COMMIT=NONE; PUSH=NONE; TAG=NONE; RELEASE=NONE; INSTALLER_BUILD=PENDING_NOT_RUN; MARKETPLACE_ACTION=NONE.


## 2026-12-28 - parent documentation truth refresh and final handover

- Updated parent `INDEX.md`, `README.txt`, `Release-Info.txt`, `CURRENT.md` and `CHANGELOG.md` to mirror the canonical Expert Export state.
- Current source and documented HEAD: `bcc24b4dbb12cd35356d93a76a664740bd3ad946`.
- Current branch: `docs/sync-dirty-markers-20261228_193408`.
- Worktree: DIRTY; 30 tracked dirty files; 4 untracked files; 34 total.
- Build and tests: PASS_DIRTY_WORKTREE; clean HEAD build/test PENDING_CLEAN_HEAD.
- Inventor 2027 full export runtime: PASS_DIRTY_WORKTREE; clean HEAD runtime NOT_RUN.
- Inventor 2022-2026 runtime: IMPLEMENTED_NOT_RUNTIME_VERIFIED; Windows 10: OUT_OF_TARGET; Vault: PENDING.
- SEC-13 original before-backup audit PASS; custody evidence, recovery test and rotation policy PENDING.
- Publisher legal patch APPLIED at `2026-12-28T17:13:28.4345554Z`; commit, push and publication NONE.
- Verified handover ZIP: `D:\www\ExpertExport-Handover-20261228_222238.zip`; ZIP_VERIFICATION=PASS; SECURITY_SCAN=PASS; EVIDENCE_COMPLETE=True.
- `SECURITY_AUDIT=DRAFT_NOT_PASS`; `PRODUCTION_READINESS=FAIL`; `RELEASE_CONSISTENCY=FAIL_OPEN_GATES`.
- Windows Steps 1-3 remain pending: SecretsScan, SBOM/hash evidence, clean HEAD build/test in a separate temporary clone.
- No commit, push, tag, release, deploy, installer, AppBundle, signing, private-key export or Marketplace action was performed.
- COMMIT=NONE; PUSH=NONE; TAG=NONE; RELEASE=NONE; PRIVATE_KEY_EXPORT=NONE; MARKETPLACE_SUBMISSION=NOT_APPROVED.

## 2026-12-19 - canonical documentation cleanup

- Replaced duplicated stale parent release truth with pointers to `ExpertExport/documents`.
- Preserved superseded parent entry points under `archive/pre-canonical-20261219/`.
- Removed the repeated `EXPERT_EXPORT_STATUS_20261216` block from active parent documents.
- Removed `legal/EULA-Draft.md` because it was byte-identical to `legal/EULA.md`.
- Added then-current pointers for v0.8.8, installer previous-version cleanup and installed-version evidence.

## Historical release truth

<!-- HISTORICAL_EXPERT_EXPORT_RELEASE_TRUTH_0.8.14 -->
> **Historical release truth:** Expert Export 0.8.14 (`v0.8.14`) was published as a GitHub prerelease.
> Release: https://github.com/iddj27510/Expert-Export/releases/tag/v0.8.14
> Historical source HEAD: `54bfe5faee9e0a895a7a078a168a2a38bb39d58c`
> Installers: `ExpertExport-Release-0.8.14.zip`, `ExpertExport-Setup-0.8.14.exe`, `ExpertExport-Setup-0.8.14.msi`
> Security audit: `PASS_LOCAL`; production signing, VirusTotal and SmartScreen remained OPEN.
<!-- END_HISTORICAL_EXPERT_EXPORT_RELEASE_TRUTH_0.8.14 -->

Canonical product changelog: `../ExpertExport/documents/CHANGELOG.md`.

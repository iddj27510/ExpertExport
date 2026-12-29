# Historical Documents and Scripts

Updated: 2026-12-29T06:53:26Z

Timestamped documents and scripts are historical evidence, not current instructions.

- `documents/archive/` - archived documents, preserving their original relative folders.
- `scripts/archive/` - archived PowerShell utilities and test drivers.
- `documents/releases/` - immutable published-release evidence; never rewritten.
- `documents/history/` - superseded product, licensing, telemetry and documentation snapshots.

Current entry points are listed in `documents/INDEX.md` and `documents/CURRENT.md`.

Current source and documented HEAD: `162135791ea6ce0676ec62bbf26dd3729ed6b174`; branch `fix/sbom-raw-nupkg-hash-20261228_231125`; source worktree DIRTY with 41 files and preserved.

Current security evidence is indexed in `ExpertExport-Security-Audit-Evidence-Index-v4-20261228.md`; historical `PASS_LOCAL` records do not override the current `SECURITY_AUDIT=DRAFT_NOT_PASS` status.

The verified handover `D:\www\ExpertExport-Handover-20261228_222238.zip` is historical and predates the clean HEAD baseline and R8 UI work. Baseline build evidence is `D:\www\ExpertExport-CleanHeadRebuild-20261229_001300`; baseline accepted Inventor 2027 runtime evidence is `D:\www\ExpertExport-Inventor2027CleanHeadRuntime-20261229_001502`.

Latest UI R8 worktree is `D:\www\ExpertExport-UI-Worktree-AutoCollectAlwaysOn-20261229_064809` on `ui/auto-collect-always-on-20261229_064809`, HEAD `fdbb992d5dab4c50b7b5c1f3a23c94770f9321b6`, DIRTY_PRESERVED with 48 expected paths. R8 Windows evidence is `D:\www\ExpertExport-WindowsUiRefresh-WCAG-20261229_065125`: build PASS, Engine 1022/1022, UI required 185/185, WCAG AA 9/9, UI Automation 14/14, publish PASS and MESSAGEBOX_COUNT=0. R8 net10 deploy PASS with backup `D:\www\ExpertExport-PluginBackup-20261229_065326`. R8 Inventor visual/runtime remains PENDING_NOT_RUN.

`CLEAN_HEAD_BUILD_TEST=PASS`, `INVENTOR_2027_CLEAN_HEAD_RUNTIME=PASS`, `PLUGIN_ROLLBACK=PASS` and `CURRENT_PLUGIN_ORIGINAL_HASH=PASS` are verified. `SEC13_RECOVERY_TEST=N/A_UNSIGNED_FREE_RELEASE`, `SEC13_ROTATION_POLICY=N/A_UNSIGNED_FREE_RELEASE`, `PRODUCTION_SIGNING=BLOCKED_NOT_REQUIRED_FOR_UNSIGNED_RELEASE` and `PAID_SERVICES=NONE` are the current free-release decisions.

Open release gates remain: `INVENTOR_RUNTIME=PENDING_NOT_RUN` for R8, `INSTALLER_BUILD=PENDING_NOT_RUN`, `SECURITY_AUDIT=DRAFT_NOT_PASS`, `SECRETS_SCAN=PENDING_RELEASE_GATE`, `SBOM_HASH_EVIDENCE=PENDING_RELEASE_GATE`, `FORMAL_CLOSURE_SEC01_SEC03=OPEN`, `VAULT_RUNTIME=OPEN`, `PRODUCTION_READINESS=FAIL_OPEN_GATES`, `VIRUSTOTAL=OPEN`, `SMARTSCREEN=OPEN`, `LEGAL_REVIEW=OPEN`, `MARKETPLACE_LEGAL=OPEN` and `MARKETPLACE_SUBMISSION=NOT_APPROVED`.

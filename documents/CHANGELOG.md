# Expert Export - Changelog

## v0.10.0 - 2026-12-31 - Published latest release

### Release

- Repository: `iddj27510/Expert-Export`.
- Release: https://github.com/iddj27510/Expert-Export/releases/tag/v0.10.0
- Release commit: `7f7be1b3a019054bf3c0a8e59497c9560f000975`.
- Source commit: `7f09c64c89094c6c93f24245f78d4c0f1ac228da`.
- Branch: `fix/v0.10.0-ui-quick-export`; tag: `v0.10.0`.
- Asset: `ExpertExport-Setup-0.10.0.msi`; bytes: `20890929`; SHA256: `8A50ED08588B0AF7CD899B96B920CCE12C084363798076B594B542B11B67029E`; signature: `NotSigned`.
- Release finalization: **PASS**; commit, push, tag and release creation **PASS**; `RELEASE_READINESS=RELEASE_COMPLETE`.
- Target `main` unchanged at `175197deeeb58d994198b7a4ae93857f1941161e`; main repository unchanged.
- `INSTALL=NOT_PERFORMED`; no MSI installation is claimed.

### Fixed

- UI and Quick Export ZeroDoc fix.
- Quick Export is available in ZeroDoc, Part, Assembly and Drawing; Presentation remains excluded.
- ZeroDoc availability regression test added.
- Main window title and version badge show `0.10.0`.

### Verification

- Inventor 2027 runtime acceptance: **PASS**.
- Window `Expert Export 0.10.0`; `Quick Settings` and `Quick Export` visible.
- All four Expert Export modules report `0.10.0.0`.
- PDF `DimpleSimple_Metric.pdf`, `37704` bytes, valid `%PDF-` and `%%EOF`.
- Published MSI is `NotSigned`; production signing was not performed.

### Historical note

- The earlier source-only `v0.10.0` record in `iddj27510/ExpertExport` at source commit `7f09c64c89094c6c93f24245f78d4c0f1ac228da` is retained below as historical/superseded release truth. It does not describe this published MSI release.

## v0.11.0 release candidate - 2026-12-31 - Pro subscription licensing and Paddle entitlement service

### Added

- New `EE2` subscription entitlement schema with plan, paid-through date, entitlement expiry, grace, offline validity, revocation and machine binding.
- Paddle-ready Cloudflare Worker/D1 licensing service with webhook HMAC verification, idempotency, activation, refresh, revocation and self-service machine transfer.
- Startup and six-hour entitlement refresh in `AddInRuntime`, with timer cleanup in `Dispose()`.
- Licence window activation, refresh, removal, status display and corrupt-stored-key recovery.
- Subscription-aware Engine tests and Worker tests covering grace, expiry, offline use, revocation, transfer, webhook verification and input validation.

### Changed

- Commercial model is now **Free 0 USD** plus **Pro 3 USD/month or 20 USD/year**. There is no lifetime Pro purchase.
- Existing `EE1` V1 perpetual licences remain valid for the features they unlocked; `updatesUntilUtc` does not disable them.
- Expired, revoked, tampered or machine-mismatched entitlements fall back to FREE without deleting user settings, presets, history or queue data.
- About, Licence, Help, EULA, Privacy Policy, Marketplace listing, pricing decisions, capability registry and canonical documentation now describe the subscription model.
- Pro premium scope remains ProAutomation: persistent queue, CLI submit/status/cancel and ZIP delivery.

### Verification

- Core build: **PASS**, 0 warnings, 0 errors.
- UI build: **PASS**, 0 warnings, 0 errors.
- Licensing Engine tests: **91/91 PASS**.
- Licensing Worker tests: **7/7 PASS**.
- Full Engine suite: **1096 passed, 7 failed, 1103 total**; the seven failures are the recorded Linux path/culture baseline failures.
- Windows/WPF licensing tests and Inventor subscription runtime: **NOT_RUN**.
- Implementation bundle: `ExpertExport-Subscription-Implementation-20261231.zip`; 110 entries; SHA256 `c8d84ec8410565d781199f62b993a8fc7c482dbeb8007b0b0b0dc00725d38e01`.

### Release gates

- Paddle sandbox checkout/webhook/entitlement E2E: **PENDING**.
- Production signing-key custody and production Worker/D1 deployment: **PENDING**.
- Legal/privacy/Marketplace approval, installer smoke and MSI lifecycle: **PENDING**.
- v0.11.0 commit, push, tag and latest-release creation: **PENDING** Windows release execution. The published v0.10.0 release is complete and remains immutable.
- Production telemetry network remains **DISABLED**.

## Historical source-only v0.10.0 record - 2026-12-31 - superseded

- Historical release: https://github.com/iddj27510/ExpertExport/releases/tag/v0.10.0
- Historical source commit: `7f09c64c89094c6c93f24245f78d4c0f1ac228da`.
- This source-only record described the R8 UI/schema-v4 release track; production telemetry network remained disabled and the custom domain was not configured.
- This record is historical/superseded for current release truth. The authoritative published v0.10.0 MSI release is in `iddj27510/Expert-Export` at release commit `7f7be1b3a019054bf3c0a8e59497c9560f000975`.
- Existing historical tags and releases remain immutable.

## Unreleased - 2026-12-30T23:29:53Z - R8 UI refresh committed and pushed, EssentialAnonymous V3 runtime PASS, current-commit installer build PASS

- R8 main workspace UI refreshed to match `ExpertExport-UI-Refresh-Concept-20261229_002100.html`: header, Quick Settings, Quick Export, statistics cards, Candidates card and wrapped action toolbar are available in Home/zero-doc mode.
- Final toolbar fix removed the inner horizontal `StackPanel` so individual buttons wrap without clipping; `MainWindow.xaml` SHA256 `BF7F7E6B5AC4F6EBA9AF3751C5859059CBC3B6638C3E07AE0459FD3679E76AE8`.
- R8 UI source/build/tests: **PASS**; .NET restore/build 0 warnings and 0 errors; UI `195 passed / 7 skipped / 0 failed`; Engine `1081 passed / 0 failed`.
- R8 UI local Inventor runtime deploy: **PASS** at `2026-12-30T23:05:17Z`; automatic screenshot capture and original-plugin restore: **PASS** at `2026-12-30T23:22:08Z`.
- R8 visual review: **PASS**; screenshot `D:\www\ExpertExport-R8-Runtime-Auto-20261231_002208.png`; SHA256 `F8463E8E8A3E04CEC9C7C6106B469A278643D29B09AA86BBB32B2BB696237756`.
- Original plugin restored: **PASS**; MainAddIn SHA256 `0BCA3F814F04B5C5185957A0F04487DE0EE8E83D159ED83B5A52FF8B20742A3D`; Inventor closed.
- R8 UI committed and pushed on `feat/r8-ui-refresh-20261231_002414` at `60f3c229cc2667a4d5225799062c44620c3f4ea3`; commit contains only `MainWindow.xaml` and `MainWindowResources.xaml`; remote branch head independently verified.
- Telemetry privacy model updated to `EssentialAnonymous` for new users, preserved `Off` for existing users and manual `DetailedOptIn`; first-run privacy notice, anonymous aggregates, local persistence, Clear/Off and restart recovery implemented.
- Inventor telemetry runtime V3: **PASS** at `2026-12-30T22:41:22Z`; `RESULT=PASS`, `RUNTIME_MATRIX=PASS`, `RESTORATION=PASS`, `INVENTOR_CLOSED=PASS`.
- Telemetry V3 scenarios passed: new-install default, startup persistence, existing Off, privacy notice, anonymous payload, durable state, restart recovery and Detailed opt-in.
- Telemetry code remains on dirty worktree branch `feat/telemetry-essential-anonymous-20261230_230832` with base HEAD `34b68df7917b28ab9851631cde798dc835ea8f1e`; it is not included in the UI-only commit.
- Production telemetry network remains `DISABLED`; Worker route remains `NONE`; final privacy notice, legal approval and production endpoint decision remain `PENDING`.
- Current-commit installer contracts: **PASS**, 67/67 at `2026-12-30T23:27:42Z`.
- Current-commit Inno EXE and WiX MSI builds: **PASS**; EXE SHA256 `02BC9A35D712BD079C26B86B13AA0FDDBB164B301206DDCA9579CAD9AA73A231`; MSI SHA256 `1C00ECE10BB603D2F01AF1CFD84DE3269DAC059A212E7496570EBC7D7916618C`; MSI payload `267` files.
- Current-commit signature state is build-reported development self-signed; independent Authenticode check was not run because of a PowerShell module/type-data conflict; production signing was not performed.
- `INSTALLER_SMOKE=PENDING_EXPLICIT_APPROVAL`; `MSI_LIFECYCLE=PENDING_EXPLICIT_APPROVAL`; `TAG_STATE=PENDING_INSTALLER_SMOKE_AND_LIFECYCLE`; `RELEASE_STATE=NOT_PUBLISHED`.
- No new tag, release, production signing, Marketplace publication, Worker route deployment or production telemetry activation was performed.

## Unreleased - 2026-12-30T21:33:33Z - Telemetry idempotency, local E2E, Worker/D1 smoke and Inventor handoff

- Implemented one random UUID per aggregate batch, persisted locally and reused across retries/restarts; the UUID is sent only as `Idempotency-Key` and excluded from network JSON.
- Worker validates the header, stores only SHA-256(key), returns `204` for duplicates and `400` for malformed keys; deduplication rows are retained for 90 days.
- Additive D1 idempotency migration PASS at `2026-12-30T20:24:05Z`; database `expert-export-telemetry`, ID `41e3ecea-5969-4658-bc98-78b709359325`.
- .NET and Worker idempotency tests PASS at `2026-12-30T21:31:17Z` (`DOTNET_TEST_EXIT=0`, `NODE_TEST_EXIT=0`).
- Local receiver/dashboard/.NET harness E2E PASS at `2026-12-30T21:22:57Z`; JSON and CSV dashboard exports PASS.
- Worker/D1 smoke PASS at `2026-12-30T20:27:49Z` using local `workerd` with remote D1; HTTP statuses `204 / 204 / 204 / 400`; cleanup and zero-row verification PASS. Production Wrangler configuration was not changed.
- Cloudflare telemetry data deletion PASS at `2026-12-30T20:09:52Z`; inserts changed from 6 to 0; Worker and D1 resources preserved.
- Inventor persistence wiring fix applied so `AddInRuntime` always passes `TelemetryStateStore`, including with a null transport; network delivery remains disabled.
- Inventor runtime matrix attempted at `2026-12-30T21:33:33Z` but blocked before deployment by `CS1739`: `telemetryTransport: null` must be `transport: null`. No plugin, settings or telemetry-state changes occurred.
- Compile fix prepared as `ExpertExport-Telemetry-InventorPersistenceCompileFix.ps1`; not yet applied. Next action is to apply it and rerun the runtime matrix with Inventor closed.
- `RELEASE_STATE=NOT_PUBLISHED`; no commit, push, tag publication, release, signing, Marketplace publication, Worker route deployment or production telemetry activation performed.

## Unreleased - 2026-12-30T09:30:29Z - Telemetry/Cloudflare handover verification completed

- Recorded documentation commit `34b68df7917b28ab9851631cde798dc835ea8f1e` on `feat/telemetry-delivery-20261230_084900` after the schema-v2 code commit `c51cba6db085112960826dea43b201db54eb76c1` and earlier documentation commit `d0223dfb1b3efe56e0fd9e1846e1c643fd847572`.
- Final read-only Windows documentation verification PASS: `HEAD_CHECK=PASS`, `REQUIRED_DOCS=PASS`, `CANONICAL_TELEMETRY_DOC=PASS`, `CURRENT_TELEMETRY_STATUS=PASS`, `PRODUCTION_TELEMETRY_NETWORK=DISABLED`, `DIRTY_TOTAL=21`, `STAGED_TOTAL=0`, `OVERALL=PASS`.
- Preserved all 21 pre-existing dirty items; no reset, clean, stash, push, tag publication, release, installer, signing or production telemetry activation performed.
- Production client network delivery remains DISABLED; custom domain, legal approval, final endpoint decision, client endpoint change, real-endpoint Inventor runtime and release approval remain pending.
- Documentation refresh: `2026-12-30T09:34:27Z`; `Add-Ins.txt` refreshed to v3.19 and `Lekcije.txt` received the current schema-v2 telemetry/Cloudflare addendum.

## Unreleased - 2026-12-30 - Schema-v2 Cloudflare receiver verified and telemetry handover documented

- Deployed the schema-v2 Worker/D1 receiver to the temporary `workers.dev` endpoint and verified HTTP 204 plus D1 writes for totals, features and options.
- Synthetic D1 verification totals: `event_count = 70`, `feature_count = 20`, `option_count = 10`; these are test values, not production statistics.
- Recorded Cloudflare account/database IDs, Worker version IDs, source hashes, retention, privacy boundaries, release gates and operational commands in `documents/Telemetry-Cloudflare-Current-20261230.md`.
- `TELEMETRY_SCHEMA=2`; `TELEMETRY_WORKER_VERSION=1757e35b-7ba7-4ce9-a9f2-783574739a00`; `TELEMETRY_D1_DATABASE_ID=41e3ecea-5969-4658-bc98-78b709359325`.
- Production client network delivery remains DISABLED; custom domain, legal approval, final endpoint decision and Inventor runtime on the real endpoint remain PENDING.
- No push, tag, release, installer, signing or publication performed.

## Unreleased - 2026-12-30 - Aggregate feature and option usage telemetry

- Added schema version 2 aggregate `usage.featureCounts` and `usage.optionCounts` with closed allowlists for 60 user-facing features and 24 discrete options.
- `TELEMETRY_STATUS=IMPLEMENTED_AND_VERIFIED_LOCALLY_AND_ON_TEMPORARY_RECEIVER`; `TELEMETRY_SCHEMA=2`; `TELEMETRY_FEATURE_COUNTERS=60`; `TELEMETRY_OPTION_COUNTERS=24`.
- Added durable persistence, restart recovery, partial-send subtraction, strict parser validation and summary output for usage counters.
- Extended the Cloudflare Worker/D1 receiver with `telemetry_features` and `telemetry_options`, 90-day retention and legacy schema version 1 compatibility.
- Validation: focused .NET telemetry tests 76/76 PASS; receiver tests 17/17 PASS including C#/Worker allowlist parity; Core and WPF UI builds PASS with 0 warnings and 0 errors.
- Windows full verification subsequently PASS on `d0223dfb1b3efe56e0fd9e1846e1c643fd847572`; Inventor runtime remains `NOT_RUN_REQUIRES_EXPLICIT_APPROVAL`.
- Production client network delivery remains DISABLED. No push, tag, release, installer or publication performed.

## Unreleased - 2026-12-30T06:46:58Z - Final unsigned release audit PASS_WITH_OPEN_GATES and local v0.8.16 tag

- Final read-only local release audit PASS_WITH_OPEN_GATES on documented HEAD `ba47d1908ecb81c848980ff7eb8514868c5dccf0`; product source HEAD `4b8dbce3649bfd119602c2977c0614eeecb5fb80`; worktree clean; exposed blob absent.
- Final unsigned artifacts verified: ZIP SHA256 `859E460BB9825E3C54AABE3935D2D9890D4044D9CA3E63CAF5862DB49867B4E8`; EXE SHA256 `9D1BCDA807267B5F19C8F8014770C8C81689A419BACD0BEBA2DFD3D5335C3837`; MSI SHA256 `A60D3ED7DBCC805D374248A51C0855EF8BA7541B56AF53DC211537CBD47E9C5C`; SBOM SHA256 `323F7E971628B7D2A4CA32BF4D4426B7E8B12A818171B7DA74A0830F2712C21D`.
- Local annotated tag `v0.8.16` created at `ba47d1908ecb81c848980ff7eb8514868c5dccf0`; not pushed.
- VirusTotal scan BLOCKED_API_KEY_MISSING; no network requests and no scan result claimed.
- Legal/Marketplace audit PASS_WITH_OPEN_GATES; required documents present; media and approvals open; only SVG icon verified.
- Automated Marketplace screenshot capture blocked by Inventor UI automation; partial context screenshot moved to evidence; plugin/license rollback PASS; production deployment unchanged.
- Refreshed `Add-Ins.txt` to v3.18 and `Lekcije.txt` to the final unsigned release, local tag and open external gates truth.
- `OPEN_GATE_COUNT=6`; `OPEN_GATES=VIRUSTOTAL,SMARTSCREEN,LEGAL_MARKETPLACE,OLD_KEY_REVOCATION,REMOTE_HISTORY_REWRITE_APPROVAL,RELEASE_APPROVAL`.
- No push, release, production deploy, signing or publish performed.

## Unreleased - 2026-12-30T04:56:17Z - Local release-state commit and post-commit security audit

- Local product source commit `aa0533c98c2e30085cd5d3f3dd046f36006479df` on branch `chore/release-state-20261230_045214`; 25 files; worktree clean at audit; no push, tag, release, signing, deploy or publish.
- Exposed issuer private-key worktree copy deleted; metadata-only evidence `D:\www\ExpertExport-PrivateKeyDeletion-20261230_055155`; backup contains no private-key material.
- Root `.gitignore` now ignores `ExpertExportReleaseArtifacts/`.
- Post-commit security audit PASS: commit added-line secret scan PASS, backup secret scan PASS, worktree private-key count 0.
- Main history still contains the exposed key; history rewrite and key revocation remain pending.


## Unreleased - 2026-12-30T04:14:11Z - Final rebuilt artifacts, runtime/privacy, Vault waiver and security audit
- Current source HEAD remains `f63d9c990d0ccf47ff2a50d3f25b8c34499985f8` on `main`; 20 tracked dirty items are preserved.

- Final rebuilt release artifacts verified: ZIP SHA256 `A2F6B5EECE123F5CFE8FF75C47CD2F0AA50CB81D0CCFBB492607C3F087F569F4`; EXE SHA256 `749D3CA39F7DAFF85833D6A897B5ED408B57A2529190C55737FB0314873AD2CF`; MSI SHA256 `CC5CA105702513303F81D43B0C2A60C0C404D110C56512B07458C5DDD702C515`; SBOM SHA256 `CF7714D75018705539FA70E7C2244EA34F52EFE8C70FA4ADF23301830F11E56F`.
- Inventor 2027 full export runtime PASS for DXF, STEP and PDF; evidence `D:\projects\Autodesk\Add-in\ExpertExportReleaseArtifacts\ExpertExport-Inventor2027FullExport-20261230_011525\Summary.txt`.
- EXE and MSI upgrade lifecycles `0.8.15 -> 0.8.16` PASS.
- AnonymousUsageStats runtime/privacy gate PASS; local counters, closed schema, allowlist, checkpoint, persistence, Off/Clear/re-enable, reload and production isolation verified. Network delivery remains disabled.
- Vault Client Basic gate closed as `WAIVED_BY_USER_NOT_AVAILABLE`; accepted evidence gap, not runtime PASS.
- Formal local security audit `PASS_LOCAL`; evidence `D:\projects\Autodesk\Add-in\ExpertExportReleaseArtifacts\ExpertExport-FinalSecurityAudit-20261230_051411\Summary.txt`.
- Untracked development signing PFX relocated outside the repository; source absent; hash unchanged; ACL restricted to user and SYSTEM.
- Production signing preflight prepared; EXE and MSI remain `NotSigned`; development PFX is forbidden for production use.
- Original rotated ZIP remains missing and was not recreated; rebuilt ZIP is a new artifact.
- `OPEN_GATE_COUNT=8`; `RELEASE_STATE=NOT_PUBLISHED`; no push, tag, release, production deploy or network-delivery change performed.
- Refreshed `Add-Ins.txt` to v3.17 and `Lekcije.txt` to the same current truth: final rebuilt artifacts, full export runtime, installer upgrade lifecycles, AnonymousUsageStats runtime/privacy, Vault waiver and formal local security audit PASS_LOCAL; production signing and external release gates remain open.
- Gate markers: `ANONYMOUS_USAGE_STATS_RUNTIME_GATE=PASS`; `VAULT_GATE=WAIVED_BY_USER_NOT_AVAILABLE`; `FORMAL_SECURITY_AUDIT=PASS_LOCAL`; `PRODUCTION_SIGNING=PENDING`; `ORIGINAL_ROTATED_ZIP=MISSING`; `OPEN_GATE_COUNT=8`.


## Unreleased - 2026-12-29T21:49:41Z - Issuer key rotation, local licence reissue and rotated release ZIP

- Windows 11 Home x64 preflight and final local security/licence verification: PASS; OS `10.0.26300`; .NET SDK `10.0.405`.
- Rotated issuer key to `ISSUER-KEY-20261229-02`; new public key SHA256 `C46CF2D3678A56D31900EE0E2DC3116BF01051B7137EEE4F353C050E4E3ED8D9`; reissued licence SHA256 `7CCFC3C20018C6A4F4E734A0BCEB99178D3BCE4CB207B61FAA00D3B7A2440B5C`; `LICENSE_REISSUE=PASS_LOCAL`; `KEY_ROTATION_VERIFICATION=PASS`.
- Kept the new private key outside the repository in user-local ACL-restricted storage. The previous backup bundle was intentionally deleted by the user; `BACKUP_BUNDLE_HASH=NOT_APPLICABLE`.
- Sanitized branch `security/remove-tracked-private-key-20261229` is at `cc7c7ed05ed81ec6e11074788022abab4ca88e9e`; local rewritten `v0.9.0` tag is at `7c264b2d164d045fa3325c3a1c3948d4adc1d3a3`; sanitized blob leak count `0`; path leak count `0`.
- Original `main` remains at `f63d9c990d0ccf47ff2a50d3f25b8c34499985f8` with 20 dirty files preserved; its history still contains the exposed key and has not been pushed or force-pushed.
- Rotated Inventor 2027 build/runtime: PASS; evidence `D:\www\ExpertExport-RotatedBranchBuildAndRuntimeValidation-20261229_223013`; production plugin unchanged; rotated plugin leftovers `0`.
- Rebuilt the release ZIP from an isolated source copy with the rotated public key: `D:\www\ExpertExport-ReleaseArtifactRebuild-20261229_224941\ExpertExport-Release-0.8.16-rotated.zip`; SHA256 `A64B5E86D133557C86EA3FFD85ACAA3092621535B502578D4F6F07B35B9B837F`; 19,778,531 bytes; 57 files.
- Release-build validation: old licence rejected; new licence accepted; `KEY_ROTATION_BUILD_VALIDATION=PASS`; publish warnings `0`; ZIP secret entries `0`.
- The previous release ZIP SHA256 `4AC7518A912E8DB4BB87C7E6CC2FC9397B80C5851A62ABC9F6E3D0D53CCB6862` is a stale pre-rotation artifact; `RELEASE_ZIP_REBUILD_REQUIRED=NO` for the new ZIP.
- Inventor 2022-2026: `WAIVED_BY_USER_NOT_AVAILABLE`, not PASS. Vault: `VAULT_RUNTIME=NOT_RUN_NOT_INSTALLED`; `VAULT_GATE=PENDING_USER_DECISION`.
- Installer build: `NOT_RUN`; SBOM regeneration: `PENDING`; old-key revocation: `PENDING_NEW_BUILD_DISTRIBUTION`.
- AnonymousUsageStats remains isolated with runtime window `FAIL_RUNTIME_WINDOW_NOT_OPENED_AFTER_RUN`, Privacy UI/counter runtime validation `NOT_RUN`, and network delivery disabled.
- `RELEASE_READINESS=BLOCKED_OPEN_GATES`; no push, force-push, published tag/release change, production deploy or network-delivery change was performed.

## Unreleased - 2026-12-29T15:13:49Z - R8 runtime PASS and AnonymousUsageStats runtime diagnostics

- R8 baseline Inventor 2027 runtime is PASS at `2026-12-29T14:04:30Z`: ZeroDoc Quick Settings, folder-only Quick Export, unchanged-document Quick Export, WPF theme/WCAG AA and zero MessageBox checks passed. Evidence: `ExpertExport-R8-Runtime-Validation-20261229.md`.
- R8 runtime settings were restored; the main repository and production deployment remained unchanged.
- Added the separate `AnonymousUsageStats` layer in isolated recovery/runtime worktrees: local aggregate counters, Privacy UI toggle/summary/copy/clear, allowlisted payload filtering and a disabled-by-default network transport.
- `AnonymousUsageStats` build/test PASS on recovery and runtime copies; `BUILD_EXIT=0`; UI total 203 per target.
- Runtime assembly isolation PASS; distinct assembly identities; `SIDE_BY_SIDE_SAFE=PASS`; production plugin not loaded.
- Runtime window validation FAIL: `RUNTIME_WINDOW_NOT_OPENED_AFTER_RUN`. The Run control is found and invoked, but the main window does not open.
- Focused source inspection confirmed a duplicate `AnonymousUsageStats` initialization block in `MainViewModel`. Corrective patch and V7 master patch are prepared but not run; causality for the window failure is not proven.
- Diagnostic logging was enabled with a settings backup; the corrected read-only startup-log inspection is still required to expose the swallowed `ShowMainWindow` exception.
- Privacy UI, local counter, Clear, Off and re-enable runtime validation remain NOT_RUN.
- Network delivery remains `DISABLED_UNTIL_APPROVED_HTTPS_ENDPOINT`; legal/Autodesk review, receiver/retention approval and no-IP/no-fingerprint server evidence remain OPEN.
- No commit, push, tag, release, installer, AppBundle, signing, private-key export or Marketplace action was performed.

## Unreleased - 2026-12-29T06:53:26Z - UI R8 Quick Settings, Quick Export ZeroDoc and Auto Collect always-on

- R8 applied in isolated worktree `D:\www\ExpertExport-UI-Worktree-AutoCollectAlwaysOn-20261229_064809`, branch `ui/auto-collect-always-on-20261229_064809`, HEAD `fdbb992d5dab4c50b7b5c1f3a23c94770f9321b6`; 48 expected paths preserved.
- Quick Export and Quick Settings are available in ZeroDoc, Part, Assembly, Drawing and Presentation contexts.
- ZeroDoc Quick Export uses the saved Folder Scan configuration; without a configured folder it opens Quick Settings in Folder Scan mode. Active-document behavior is unchanged.
- Quick Settings is a separate WPF window with a dedicated ribbon and main-window entry point.
- Auto Collect is always ON internally; the checkbox was removed and manual Collect remains available.
- Shared WPF resources, custom dialog windows and central WCAG AA contrast validation remain active; MessageBox count is 0.
- Windows R8 verification PASS: build, Engine 1022/1022, UI required 185/185, WCAG AA 9/9, UI Automation 14/14 and publish. Evidence: `D:\www\ExpertExport-WindowsUiRefresh-WCAG-20261229_065125`.
- R8 net10 Inventor 2027 deploy PASS with backup `D:\www\ExpertExport-PluginBackup-20261229_065326`; source and target DLL hashes match.
- R8 delivery ZIP verification PASS; SHA256 `df0abcf9b94aac17621be5aea3aed87def01437147dc2fddb3aa6a120dfa2657`.
- R8 Inventor visual/runtime remains PENDING_NOT_RUN. Build/test PASS is not runtime proof.
- No commit, push, tag, release, installer, AppBundle, signing, private-key export or Marketplace action was performed.

## Historical snapshot - 2026-12-29T00:21:00Z - Clean HEAD verification and initial UI worktree

> Superseded by the R8 entry above. Retained as historical evidence.

- Current source and documented HEAD: `162135791ea6ce0676ec62bbf26dd3729ed6b174`; branch `fix/sbom-raw-nupkg-hash-20261228_231125`.
- Local verification fixes: `564631bbacd2100ae65ab8f84780df818bf81c72` for `AutomationWorkerService.cs`; `162135791ea6ce0676ec62bbf26dd3729ed6b174` for `AutomationJobStore.cs`.
- Source worktree remains DIRTY with 41 files and is preserved; UI work is isolated in `D:\www\ExpertExport-UI-Worktree-20261229_002000` on `ui/visual-refresh-20261229_002000`.
- Clean HEAD rebuild/tests PASS: version 0.8.16; Engine 1017/1017; UI 192 passed with 7 not executed; required V1 Engine 1016/1016 and UI 180/180. Evidence: `D:\www\ExpertExport-CleanHeadRebuild-20261229_001300`.
- Inventor 2027 clean HEAD full export runtime PASS: DXF, STEP, PDF, empty-fixture rejection, idempotency, queue cancel and queue persistence. Evidence: `D:\www\ExpertExport-Inventor2027CleanHeadRuntime-20261229_001502`.
- The runtime wrapper reported a marker-mismatch FAIL; the child report and read-only saved-evidence acceptance are PASS. The wrapper mismatch is retained as `RUNTIME_WRAPPER_VALIDATION=FAIL_MARKER_MISMATCH_CONFIRMED`.
- Plugin rollback PASS; deploy rolled back; current plugin original hash PASS; Inventor stop PASS.
- `SEC13_RECOVERY_TEST=N/A_UNSIGNED_FREE_RELEASE`; `SEC13_ROTATION_POLICY=N/A_UNSIGNED_FREE_RELEASE`; production signing is `BLOCKED_NOT_REQUIRED_FOR_UNSIGNED_RELEASE`; `PAID_SERVICES=NONE`.
- UI baseline PASS: 97 files; UI worktree clean at the verified HEAD.
- HTML visual concept `ExpertExport-UI-Refresh-Concept-20261229_002100.html` approved for now, pending detailed review. XAML patch prepared but not applied; UI build and UI runtime are NOT_RUN.
- No commit, push, tag, release, deploy, installer, AppBundle, signing, private-key export or Marketplace action was performed by this documentation refresh.

## Unreleased - 2026-12-28 - Final handover and documentation truth refresh

- Created and verified `D:\www\ExpertExport-Handover-20261228_222238.zip`; backup `D:\www\ExpertExport-Handover-Backup-20261228_222238`.
- ZIP verification PASS; security scan PASS; `EVIDENCE_COMPLETE=True`; 1606 files; 14084531 bytes.
- Current source and documented HEAD: `bcc24b4dbb12cd35356d93a76a664740bd3ad946`.
- Current branch: `docs/sync-dirty-markers-20261228_193408`.
- Worktree: DIRTY; 30 tracked dirty files; 4 untracked files; 34 total.
- Build and tests: PASS_DIRTY_WORKTREE; latest full Engine suite 1019 passed, 0 failed, 0 skipped.
- Clean HEAD build/test: PENDING_CLEAN_HEAD; clean HEAD Inventor runtime: NOT_RUN.
- Inventor 2027 full export runtime: PASS_DIRTY_WORKTREE; evidence `D:\www\ExpertExport-Phase6-Runtime-20261228-202730-107`.
- Inventor 2022-2026 runtime: IMPLEMENTED_NOT_RUNTIME_VERIFIED; Windows 10: OUT_OF_TARGET; Vault: PENDING.
- SEC-13 original before-backup audit PASS; custody evidence, recovery test and rotation policy PENDING.
- Publisher legal patch APPLIED at `2026-12-28T17:13:28.4345554Z`; commit, push and publication NONE.
- `SECURITY_AUDIT=DRAFT_NOT_PASS`; `PRODUCTION_READINESS=FAIL`; `RELEASE_CONSISTENCY=FAIL_OPEN_GATES`.
- Windows Steps 1-3 remain pending: SecretsScan, SBOM/hash evidence, clean HEAD build/test in a separate temporary clone.
- No commit, push, tag, release, deploy, installer, AppBundle, signing, private-key export or Marketplace action was performed.

## Unreleased - 2026-12-28 - Test suite isolation and regression coverage committed

- Local test-suite commit: `ba5a7d6ed4ea6755774acb4020017c4f370a87d3` - `test: improve suite isolation and regression coverage`, 18 files, clean tree afterward.
- Removed the production test-only disappear hook and replaced it with a deterministic Inventor API fake.
- Added optional WatchFolderMonitor polling interval and 13 deterministic monitor tests; removed stale Later traits from deterministic automation, scheduling and watch tests.
- Added production-boundary tests, non-packable/non-publishable test projects, isolation verification and publish/ZIP guards against test artifacts.
- Windows apply/verify PASS: 18 files, bundle and per-file SHA256 checks PASS, backup `D:\www\ExpertExport-Backup-TestSuiteImprovementsCommit-20261228_142850`.
- Windows full Engine suite: 1017 passed, 0 failed, 0 skipped.
- Windows required V1: Engine 1016/1016 and UI 180/180 passed; 0 failed; 0 notExecuted.
- Windows UI automation: 11/11 passed. Performance gate: 1/1 passed. Installer contract: 67/67 passed.
- Coverage baseline PASS: Engine line 0.8714 / branch 0.7311; UI line 0.3199 / branch 0.2298.
- Test isolation and post-commit installer contract PASS. Group 5 overall RESULT=PENDING only because optional gates were not requested.
- Evidence: `D:\www\ExpertExport-Group5Tests-20261228_142640\v1`.
- No push, tag, release, installer build or Marketplace publication was performed.

## Unreleased - 2026-12-28 - SEC-11 follow-up committed and Inventor 2027 runtime verified

- Local remediation commit: `3c202e3faead80b82c5b159d736c709f2ad94311`.
- Local SEC-11 follow-up commit: `714c9612cabd0b035df3fd3c180bc98a45bef786`, 16 files, clean tree afterward.
- Windows bounded-submission apply/verify PASS at 2026-12-28T12:34:34Z: security validation, MainAddIn net48 build, CLI net8 build, automation tests and UI tests PASS.
- Post-follow-up security/docs verify PASS at 2026-12-28T12:43:36Z.
- Inventor 2027 Pro SEC-11 follow-up regression runtime PASS at 2026-12-28T12:44:54Z. Evidence: `.local-evidence\Inventor2027-ProjectScope-Acceptance-20261228_124459`.
- Rollback fidelity PASS at 2026-12-28T12:49:17Z. MainAddIn hashes match; SQLite provider is absent in both backup and current plugin folder, so the gap is preexisting and unchanged.
- Direct AutomationWindow WPF runtime PASS at 2026-12-28T14:29:21Z: total=3 passed=3 failed=0 notExecuted=0. Evidence: `D:\www\ExpertExport-SEC11AutomationUI-20261228_142921`. The dedicated STA harness selects the Scheduled export tab; V1 `OpenAutomation` policy remains unchanged.
- Inventor 2022-2026, Vault, SEC-13 custody evidence and production release gates remain PENDING or OPEN.
- No push, tag, release, installer build or Marketplace publication was performed.

## Unreleased - 2026-12-28 - SEC-04 to SEC-15 working-tree remediation

- Hardened reparse-point handling, local package outputs, automation queue paths, release deletion guards, workflow and submission bounds, feedback image handling and licence-key input bounds.
- Added regression tests and a non-secret key inventory template.
- Added PNG IHDR preflight so oversized image dimensions are rejected before WIC decode, with cross-platform policy tests.
- Targeted SEC-04 to SEC-15 Engine tests: 173/173 PASS on Linux. Full Engine suite: 1006 PASS, 7 known Linux path/globalization failures.
- UI `net8.0-windows`, Core `net48` and Engines `net48` builds PASS. The Windows release-build failure was reproduced as `Path.GetRelativePath` missing in .NET Framework 4.8 and fixed through a local `SupportBundleService.GetRelativePath` helper. Full solution build remains blocked in Linux by missing Autodesk Inventor Interop and `stdole`.
- Security scan PASS with one NuGet scan-tool warning. Installer contract tests: 60/60 PASS.
- Windows post-remediation verification PASS at 2026-12-28T11:20:50Z: Release build, Engine tests and UI tests PASS. No commit or release action performed.
- Inventor 2027 Pro remediation-worktree runtime PASS at 2026-12-28T11:30:01Z. Evidence: `.local-evidence\Inventor2027-ProjectScope-Acceptance-20261228_113001`. Plugin rollback restored the backup; SQLite provider is absent in both the pre-deploy backup and the current plugin folder. Rollback fidelity PASS; the baseline provider gap is preexisting and unchanged.
- SEC-13 key inventory preflight PASS at 2026-12-28T11:39:31Z: 14 private-key certificates and 5 code-signing certificates observed, all self-signed development/test identities. Custody evidence and production signing remain PENDING/BLOCKED.
- Windows post-remediation build and tests PASS. Inventor 2027 remediation-worktree runtime PASS. Inventor 2022-2026, Vault, SEC-13 custody evidence and production release gates remain PENDING or OPEN.
- No commit, push, tag, release, deploy, installer build or Marketplace publication was performed.

## Unreleased - 2026-12-28 - v1.94 documentation truth refresh

- Refreshed `ARCHIVE.md`, `CHANGELOG.md`, `CURRENT.md`, `INDEX.md`, `HANDOFF.txt`, `README.txt` and `Release-Info.txt`.
- Current HEAD is `f4048b7904987ba1734e37306c00b859f3828590`; worktree is `REMEDIATION_DIRTY` with 7 files and 0 untracked files.
- Inventor 2027 committed-HEAD runtime is PASS; Inventor 2022-2026 and Vault runtime remain NOT RUN.
- `MANUAL_REVIEW=COMPLETE_FOR_COLLECTED_SCOPE`; `SECURITY_AUDIT=DRAFT_NOT_PASS`.
- SEC-01-SEC-03 are `REMEDIATED_VERIFIED_WORKING_TREE`; targeted regression tests and `git diff --check` PASS.
- `POST_CHANGE_SECURITY_SCAN=NOT_RUN`; 12 security decisions remain open for SEC-04 through SEC-15.
- Full rebuild/tests after remediation are NOT_RUN.
- No commit, push, tag, release, deploy, installer or Marketplace publication was performed.

## Unreleased - 2026-12-28 - SEC-01-SEC-03 remediation

- SEC-01: canonical support-bundle manifest roots, relative path derivation and final destination containment.
- SEC-02: removed weak machine-name/CPU/OS identity fallback; MachineGuid unavailability now fails closed.
- SEC-03: removed machine name from the default support-bundle environment snapshot.
- Added five regression tests; targeted suites PASS at `2026-12-28T09:23:42Z`.
- Existing licence signatures and tests continue to govern licence validation.

## Earlier changelog entries

## Release truth reconciliation - 2026-12-24 - v0.8.15

- Reconciled the v0.8.15 release commit, publication commit and documented ZIP/EXE/MSI SHA256 values from handover metadata.
- Removed stale V1 Watch Folder, scheduling, automation profiles and Free queue copy from current user and licensing documents.
- Limited V1 Pro scope to the single ProAutomation entitlement for persistent queue, CLI submit/status/cancel and ZIP delivery.
- Set telemetry default to OFF and aligned code, tests, Settings, Privacy, EULA and documentation.
- Kept telemetry network delivery disabled.
- No tag, release, installer or Marketplace publication was performed by this remediation.
## Publication , 2026-12-24 , v0.8.15 published prerelease

- Tag: `v0.8.15`
- Release commit: `d877aef967152b4b8a4d0ed82141a04e93f71b9b`
- Release: https://github.com/iddj27510/Expert-Export/releases/tag/v0.8.15
- Assets: ZIP, EXE, MSI, SHA256SUMS, EXPECTED hashes and release notes.
- Existing v0.8.14 and earlier releases remain immutable.
## Release candidate , 2026-12-24 , v0.8.15

- Exposed the Apprentice Server install/repair assistant from About while keeping Apprentice COM disabled in Expert Export V1.
- Added Win32 top-level window discovery to the Inventor UIAutomation test module.
- Corrected the Apprentice assistant UI smoke selector to use the actual UIA window name.
- Fixed DataGrid column-width thread synchronization and corrected the HelpService URL test.
- Fresh Inventor 2027 / Windows 11 deploy and Apprentice assistant UI smoke must pass before tagging.

## Unreleased - 2026-12-28 - grid auto-size and Apprentice detection

- CandidateGrid and QueueGrid now always auto-size rows and columns; manual resize is disabled.
- Corrected Apprentice Server status detection to use Inventor.ApprenticeServer with legacy ProgID fallbacks.
- Apprentice Server 2027 installed-branch assistant smoke PASS; Apprentice COM remains disabled in V1.
- UI tests: 185 passed, 7 expected skips, 0 warnings.
- No push, tag, release or Marketplace publication performed.


## Runtime validation - 2026-12-24 - v0.8.14

- Fixed UI test tracker thread-safety in DataGridColumnSizer and corrected the HelpService network-dependency test.
- Windows/Inventor 2027 UI tests: PASS (148/148).
- Confirmed the Expert Export 0.8.14 WPF window is visible and enabled through a Win32 probe.
- UI smoke remains FAIL at UIA root window discovery; the next change adds a Win32 top-level window fallback to the test module.
- No push, tag, release, installer publication or Marketplace submission is performed by this documentation commit.
## Unreleased , post-v0.8.14 Apprentice assistant and documentation sync

- Added the Apprentice Server install/repair assistant entry point under About without changing the V1 boundary: the add-in still does not load Apprentice COM.
- Apprentice assistant UI tests pass; Apprentice installed-branch runtime remains NOT RUN because Apprentice is not installed on the reference machine.
- Synchronized canonical current documentation to v0.8.14 and removed stale current-state v0.8.13 references while preserving historical evidence.
- No existing tag, release or published asset was moved or replaced.

## Documentation , 2026-12-24 , v0.8.14 truth sync

- Rebuilt `documents/CURRENT.md`, `documents/HANDOFF.txt`, `documents/Release-Info.txt` and `documents/testing/Runtime-Test-Status.txt` around the published v0.8.14 prerelease.
- Updated `documents/INDEX.md`, `documents/README.txt`, `documents/ExpertExport-Status.txt`, `documents/Expert Export.txt`, `documents/product/Lekcije.txt` and `documents/product/Add-Ins.txt` to v0.8.14 current truth.
- Added v0.8.14 release notes, publication evidence, release evidence and documentation sync reports.
- Preserved v0.8.13 and earlier evidence as historical.
- No source code, runtime behavior, installer, tag, release or published asset was changed by this documentation sync.

## Release , 2026-12-24 , v0.8.14 published prerelease

- Published GitHub prerelease with ZIP, EXE and MSI assets.
- Task #57 Help and documentation: F1/Full Help runtime PASS.
- Task #58 preset store safety: transactional safety and single-instance round-trip runtime PASS.
- Phase 1 Inventor 2027 runtime matrix: PASS for DXF, STEP, PDF, missing-reference safety, dependency logs and UI state restore.
- Installer contract 55/55, EXE lifecycle 15/15 and isolated MSI lifecycle PASS.
- Security audit: PASS_LOCAL.
- Release commit: `2d2766a55aded9f113857fa27e5d63416dbc6684`.
- Release: https://github.com/iddj27510/Expert-Export/releases/tag/v0.8.14
- Release ZIP SHA256: `166D3C466ADAC47D469DF7C6A5C9F972101192270C7CAED3A66BB6F14EBD771F`.
- EXE SHA256: `A93E49EC42A1FB14E5631854EF77FAB17786067C9D0BF7D5F826D5F3EEB4DB64`.
- MSI SHA256: `5A86F28655294EF837C50682F6000D77023F8EE4C0E871A896312FD17598273B`.
- EXE/MSI use a development self-signed certificate; production signing, VirusTotal and SmartScreen reputation remain OPEN.
- Autodesk Marketplace submission: NOT PERFORMED.

## Unreleased , Phase 1 Task 8 commercial model alignment

- Aligned the runtime capability catalog with implemented V1 features only.
- Added one ProAutomation flag for the persistent queue, CLI submit/status/cancel and ZIP delivery.
- Kept Quick Export and all implemented core export workflows Free.
- Removed planned and Later capabilities from the runtime sales catalog.
- Removed the Priority Support premium promise from the V1 surface.
- Updated About, Licence, Help, CURRENT, legal drafts and marketplace copy to Free 0 USD and Pro 45 USD one-time with no subscription.
- Added a canonical capability registry with 120 V1/Later entries, owners, editions, complexity and acceptance criteria.
- Added registry schema, uniqueness, V1/Later, runtime catalog parity and single-Pro-flag tests.
- No tag, release, installer or published asset is created by this source change.

## Documentation , 2026-12-23 , v0.8.13 truth sync

- Rebuilt `documents/CURRENT.md` into a single canonical v0.8.13 state document and removed duplicated/corrupted sections.
- Updated root handover, AI session memory, lean handover, operational handoff, documentation index, status, release info and runtime status to v0.8.13.
- Corrected Task #50 status to `PASS_WITH_DOCUMENTED_PLATFORM_LIMIT` and removed the stale claim that it is the next open engineering task.
- Added final closure addenda for Task #52 and Task #53 without deleting their historical engineering evidence.
- Updated current-pointer documents from v0.8.12 to v0.8.13 while preserving historical snapshots.
- Repaired the documentation index and restored the missing `documents/README.txt` entry point.
- Regenerated `FILE-LIST.txt` and `SHA256SUMS.txt` for the synchronized handover.
- No source code, runtime behavior, installer, tag, release or published asset was changed.

## Release , 2026-12-23 , v0.8.13 published prerelease

- Adds Task #53 optional telemetry engineering: shared in-memory TelemetryService, crash event source, privacy allowlist and live summary.
- Telemetry network delivery remains DISABLED pending legal approval, an approved $0 anonymous receiver/transport, and receiver retention/security/DPA/cross-border transfer approval.
- Task #52 local crash/error reporting remains complete and Inventor 2027 runtime-verified.
- Documentation and script consistency cleanup, link repair and duplicate quarantine.
- Inventor 2027 runtime PASS; Inventor 2022-2026 remain build targets only.
- Tag `v0.8.13` and GitHub prerelease were created; release assets remain immutable.
- Release: https://github.com/iddj27510/Expert-Export/releases/tag/v0.8.13

## Release , 2026-12-23 , v0.8.12 published prerelease

- Adds Task #52 local-only crash/error reporting with a fixed allowlisted schema.
- Stores reports under %LOCALAPPDATA%\ExpertExport\crash-reports without network transport.
- Captures screenshots only after explicit user action and supports removing them before continuing.
- Provides Continue, Copy Report and Close Application actions.
- Categorizes UI and background exceptions safely and keeps background failures non-intrusive.
- v0.8.12 was published as a GitHub prerelease; tag, release and assets remain immutable.
- Existing v0.8.5–v0.8.11 tags, releases and assets remain immutable.

## Release candidate , 2026-12-23 , v0.8.11

- Packages Group 5 remediation #47–#51: code quality, security/stability, measured startup optimization and local diagnostic logging.
- Adds local-only diagnostic logging with default OFF, bounded pre-buffer, five levels, daily files and seven-day retention.
- Adds Settings controls, support-bundle inclusion and privacy documentation for diagnostic logging.
- Updates active support/runtime scripts to read `%LOCALAPPDATA%\ExpertExport\logs` while retaining legacy temp-log compatibility.
- Automation worker now binds to the Inventor dispatcher during activation so external CLI jobs are processed without opening the main window.
- v0.8.11 is a release candidate only; tag and GitHub release are not created during preparation.
- Existing v0.8.5–v0.8.10 tags, releases and assets remain immutable.
## Documentation - 2026-12-22 - post-release truth sync

- Aligned current documentation with v0.8.10, implemented offline Paid entitlement and isolated MSI lifecycle 36/36.
- Marked superseded v0.8.9 handover snapshots as historical.
- Updated the licensing policy verifier to enforce the current offline Paid policy without changing runtime licensing behavior.
- No tag, release, published asset, installer or runtime behavior was changed.

## Release , 2026-12-22 , v0.8.10 published

- Closed P0B offline licensing/runtime work with dual-issuer ECDSA validation and legacy public-key continuity.
- Added stable Windows MachineGuid machine identity and machine-bound offline Paid licences.
- Verified Free → Paid → Free-again transitions and Watch Folder lock/unlock/relock in Inventor 2027.
- Verified tampered and wrong-machine licence rejection and confirmed private/licence keys are absent from logs.
- Verified Free DXF, STEP AP214, PDF and STL exports in Inventor 2027.
- Bumped all source, WPF, manifest and installer version markers to 0.8.10.
- Fixed WiX MSI icon path resolution, duplicate ARPNOMODIFY and PowerShell Authenticode signing fallback.
- Added current CI static validation and repaired Phase 6/7 and GitHub workflow references.
- Clean Windows Release build and full publish matrix passed with 0 warnings and 0 errors; Engine and UI tests passed.
- Installer contract passed 55/55; Inno Setup EXE lifecycle passed 15/15.
- WiX MSI build/signature passed at publication; post-release isolated MSI lifecycle later passed 36/36 with Registry64 and a hash-verified repository evidence mirror.
- Phase 7 release gate and GitHub remote asset hash verification passed.
- Published at commit `bf8f845250c42291524df70ddff1829fe56e89a8` with tag `v0.8.10`.
- Release: https://github.com/iddj27510/Expert-Export/releases/tag/v0.8.10
- EXE SHA256: `3D80E89F1680687CE4D7D10681415770388B81643B776EE580696EA8DE7B54BD`.
- MSI SHA256: `29F8223CC25B9E9FF6533181E5C24E0A135AE123347C0031E329CB1616ED6213`.
- Release ZIP SHA256: `61A6D7EEF974ACE099A55AFD3B04F966C696015D3A231CA974601752E250EE23`.
- EXE/MSI use a development self-signed certificate and are not production-trusted.
- GitHub Actions did not start because of the account billing/spending-limit blocker; release was published manually from locally verified assets.
- Evidence: `documents/testing/v0.8.10-P0B-Release-Evidence-20261222.md` and `documents/releases/v0.8.10/Publication-20261222.md`.


## Release , 2026-12-20 , v0.8.9 published

- Bumped active source, WPF title and installer version markers from 0.8.8 to 0.8.9.
- Added native Inventor STL export for parts and assemblies with binary millimetre output, high resolution, one-file structure and color metadata.
- Added independent ASCII/binary STL verification and regression tests.
- Added STL to UI, presets, Quick Export, automation and CLI.
- Added format-aware action labels and direct Open Manifest access.
- Hardened manifest replacement, filename sanitization, preset validation and collision detection.
- Added `scripts/verification/v089_stl_output_gate.ps1`, `v089_stl_known_scale_gate.ps1`, `v089_stl_model_state_restore_gate.ps1`, `v089_post_redeploy_functional_smoke.ps1` and `v089_installer_gate.ps1` for timestamped acceptance evidence and clipboard output.
- Clean Windows build and full publish matrix passed for all target frameworks with 0 warnings and 0 errors.
- Windows tests passed: Engine 537/537 and UI 23/23.
- Inventor 2027 STL Part/Assembly, missing-reference blocking, known-scale and Model State restore gates passed.
- Core redeploy and post-redeploy functional smoke passed.
- Installer contract passed 55/55; isolated lifecycle passed 15/15, including per-user and per-machine scopes.
- Final Inventor 2027 compatibility gate passed.
- Evidence: `documents/testing/v0.8.9-STL-Acceptance-Evidence-20261220.md`.
- Published unsigned v0.8.9 at commit `18b1201577aef8afc37a7625b59e6df97107fe9d` with tag `v0.8.9`.
- Release: https://github.com/iddj27510/Expert-Export/releases/tag/v0.8.9
- Production installer SHA256: `A9788D4DB42793D29DE25C77E428938ADE88C57F8DB11908CC6C26969A9BA48E`.
- Release ZIP SHA256: `10EB9A2165BA9CC29F06C5DB2D30630C7FCE2A02F57AB62C947A29B4BB9D83A0`.
- Release preflight, commit, push, tag, GitHub release and post-release verification: PASS.
- The published EXE is unsigned; MSI is not part of this release.

## Evidence , 2026-12-18 , clean VM runtime and installer gate

- Added timestamped clean-VM installer lifecycle and Inventor 2027 runtime evidence.
- Recorded current installer and deployed MainAddIn SHA256 hashes.
- Listed remaining manual UIA, offline and accessibility checks without claiming them as passed.

## Feature , 2026-12-18 , per-batch export manifest

- Added a local JSON manifest for each export batch.
- Records source, output, format, model state, length, SHA256, timestamp, status and verification result.
- Verification updates the existing batch manifest in place.
- Added manifest writer tests and surfaced the manifest path in the session summary.

## Documentation , 2026-12-18 , audit 7–12 remediation

- Canonicalized active documentation to the generous FREE plus optional enterprise SUBSCRIPTION strategy.
- Kept the current v0.8.6 runtime explicitly FREE-only, offline and without account, activation or feature lock.
- Clarified that Edition and EntitlementService are compatibility shims, not active paid licensing.
- Added the product audit summary and remediation priorities.
- No runtime behavior changed.

## Release , 2026-12-19 , v0.8.8 published

- Published unsigned v0.8.8 at commit `ee919237efda415f266cdbe4f0f0d567dd165928`.
- Release: https://github.com/iddj27510/Expert-Export/releases/tag/v0.8.8
- Final quality, coverage, performance, installer and Inventor 2027 runtime gates PASS.
- Release assets and tag are immutable; post-release documentation sync is committed separately on `codequality/v0.8.8`.

## Release , 2026-12-19 , v0.8.8 candidate

- Completed the incremental code-quality program on `codequality/v0.8.8`.
- Added shared export transaction handling for DXF, STEP and PDF.
- Split collector, inventory, MainWindow and MainViewModel responsibilities.
- Centralized runtime limits, application paths and repeated UI text.
- Added fake Inventor API contract tests, UI Automation tests and coverage baselines.
- Recorded Engine coverage at 86.02% line / 70.45% branch and UI coverage at 14.46% line / 10.03% branch.
- Recorded performance baselines for naming, unit conversion, scope planning, output layout and path reservation.
- Final Windows quality gate: RESTORE, BUILD, ANALYZERS, ENGINE_TESTS and UI_TESTS all PASS.
- Release notes: `documents/releases/v0.8.8/Release-Notes-v0.8.8.md`.
- Fresh Inventor 2027 runtime re-check is required before publication.


## Release , 2026-12-19 , v0.8.7 candidate

- Bumped active source, installer, WiX and package-lock version markers from 0.8.6 to 0.8.7.
- Preserved existing v0.8.5 and v0.8.6 tags/releases as immutable.
- Recorded that v0.8.6 already exists on GitHub at commit `aad3446c5fd151290efc03829c2a6b24436fe513`.
- Approved unsigned $0 release v0.8.7 with Inventor 2027 runtime re-check required before publication.
- Release notes: `documents/releases/v0.8.7/Release-Notes-v0.8.7.md`.

## Release scope , 2026-12-19 , Inventor 2022–2026 runtime waiver

- The release owner explicitly waived the Inventor 2022–2026 clean-VM runtime matrix for the current release cycle.
- Inventor 2027 remains runtime-verified; Inventor 2022–2026 remain build targets only and must not be described as runtime-tested.
- Waiver: `documents/testing/Inventor-2022-2026-Runtime-Matrix-Waiver-20261219.md`.

## Evidence , 2026-12-19 , final Inventor 2027 compatibility gate

- Passed source build, runtime export/dependency safety, Vault `NOT_INSTALLED`, ribbon API/icon readback and UIA tab/button checks in one combined gate.
- Confirmed positive DXF/STEP/PDF exports and missing-reference PDF/STEP rejection after the final deployment.
- Evidence: `documents/testing/Inventor-2027-Final-Compatibility-Evidence-20261218.md` and `D:\www\ExpertExport-CompatibilityGate-Inventor2027-20261218_202844`.
- Inventor 2022–2026 runtime matrix was not run and initially blocked release; the release owner subsequently granted an explicit scope waiver on 2026-12-19.

## Fix , 2026-12-19 , Vault Client 2027 detection

- Added detection for year-specific `Autodesk\Vault Client <year>` directories in Program Files.
- Added explicit Vault Client directory matching and year extraction with 4 unit tests.
- Linux verification: focused system-environment tests 23/23 PASS; full engine suite 478/487 PASS with the same 9 pre-existing Windows-path-only failures; solution build 0 warnings/0 errors.
- Corrected documentation after a read-only probe: Vault Client Basic [REDACTED] is not installed on the workstation; `Vault=NOT_INSTALLED` is correct. `ADPClientService` is not Vault Client.
- Windows focused tests pass 23/23; the 2027 runtime export/dependency and ribbon checks pass. The final combined gate is PASS with `-ExpectedVaultState NOT_INSTALLED`.

## Installer , 2026-12-18 , lifecycle gate PASS

- Passed 44/44 installer contract checks and 11/11 isolated lifecycle checks.
- Verified complete Inventor 2022–2027 test-mode payload, fresh install, same-version repair, older-state update, downgrade guard, clean uninstall and settings preservation.
- Recorded the self-signed development installer hash and signer identity without claiming production signing.
- Evidence: `documents/testing/Installer-Lifecycle-Evidence-20261218.md`.

## Unreleased , adaptive Inventor API and dependency safety

- Added runtime-verified capability flags for Model States, 2027 GenerateOnSaveStatus, Update2/Rebuild2 and dependency APIs.
- Added recursive dependency inspection with legacy cycle-safe fallback and missing-reference export guards for DXF, STEP and PDF.
- Added descriptor-level missing-reference checks for `ReferencedFileDescriptors` and `ReferencedFiles` to cover stale open-document state.
- Added `ReferencedDocumentDescriptors.ReferenceMissing`, descriptor path-existence and referenced-document path mismatch checks.
- Dependency inspection now fails closed when Inventor exposes no usable dependency API, instead of exporting an unverified document.
- Added `ReferencedFileDescriptor.DifferentDocument` detection for references redirected to another open document with the same internal identity.
- Preferred Document.Update2 during Model State activation with safe Update fallback.
- Corrected ThemeManager capability probing.
- Added 19 focused tests; net48, net8.0-windows and net10.0-windows cross-target builds pass.
- Windows/Inventor 2027 runtime PASS: positive DXF/STEP/PDF exports and missing-reference PDF/STEP blocking; Windows engine tests 483/483 PASS.


## Phase 15 , 2026-12-18 , standard Inventor Ribbon

- Added a standard Expert Export tab with Export, Help and Feedback panels.
- Added embedded ribbon icons, contextual Quick Export visibility, tooltips, KeyTips and default shortcuts.
- Added Inventor 2027 modern-command support with legacy 2022–2026 fallback.
- Added stable ClientId usage, named-parameter API invocation, duplicate-execution protection and ribbon control cleanup.
- Added ribbon catalog tests and a Windows runtime verifier.
- Current-source installer lifecycle gate: PASS; the Inventor 2022–2026 ribbon runtime matrix was subsequently waived by the release owner.
- No new tag or release was created.

## Phase 13 , 2026-12-18 , lifecycle system detection

- Added a startup snapshot for Inventor version, Vault Client, Windows, .NET, memory and optional Apprentice Server.
- Added explicit Inventor capability flags and version-aware Ribbon command selection.
- Kept every probe local, read-only and failure-isolated.
- Added lifecycle diagnostics, unit tests and runtime log verification.

## Unreleased , native PDF export

- Added PDF export through the native Inventor PDF translator with atomic output handling.
- Added PDF to the main selector, presets, Quick Export, automation profiles, CLI, PowerShell module and JSON workflows.
- Added PDF header/EOF verification and automated Inventor 2027 runtime checks.
- No tag or release was created.

## Documentation , 2026-12-18 , FREE + SUBSCRIPTION strategy

- Approved a generous, unlimited FREE edition and an optional enterprise SUBSCRIPTION edition.
- Kept the current v0.8.6 runtime explicitly FREE-only until subscription code is implemented.
- Added the licensing audit, edition strategy, offline signed-token architecture and licensing test plan.
- Updated canonical documentation, EULA, Privacy Policy, User Guide, research positioning and CI policy guards.
- No runtime behavior changed in this documentation sync.

## Documentation , 2026-12-18 , competitor research

- Added the current Inventor export add-in competitor analysis.
- Documented pricing, platforms, formats, features, ratings, user comments and update dates where publicly available.
- Recorded the defensible Expert Export USP and the limits of current claims.
- Added research entry points to the documentation index, current state, handoff and documentation README.
- No runtime behavior changed.

## v0.8.6 , release candidate , free-only/offline remediation

- Removed Pro feature locks, licence activation and Autodesk entitlement from the active runtime.
- Removed telemetry, Privacy telemetry UI, HTTP clients and cloud endpoints from the active runtime.
- Archived superseded licensing, entitlement, telemetry and cloud infrastructure.
- Fixed release workflow YAML and immutable-release publishing.
- Restored CI static validation and added workflow YAML validation.
- Made documentation verification version-driven.
- Enforced PowerShell `try/catch`, clipboard finalization and no `Read-Host`/`pause`/`>>` policy.
- Updated active documentation to the free-only, local-first product policy.

No build, test, installer or Inventor runtime result is claimed for these remediation changes until timestamped Windows evidence is recorded.

## v0.8.5 , 2026-12-17 , snapshot release evidence

The source snapshot records v0.8.5 as released with:

- Welcome and Local Usage Insights dismissal persistence on X/Escape.
- Escape closing WPF windows.
- Reset to Defaults with confirmation and backups.
- 453/453 automated tests in the recorded evidence.
- ZIP/EXE/MSI package and SHA256 verification in the recorded evidence.
- Inventor 2027 deployment, Reset/Escape and installer lifecycle evidence.

These are historical snapshot claims, not a re-verification of the remediated source. See `documents/testing/evidence/2026-12-17/v0.8.5/`.

## Earlier history

Earlier changelog entries contained duplicated text and encoding damage in the snapshot. The original file is preserved by the remediation apply archive and in version-control history. Current release truth is owned by `documents/CURRENT.md` and `documents/Release-Info.txt`.

## Phase 14 , 2026-12-18 , Inventor theme / pixel perfect

- Added Inventor ThemeManager component colors and expanded ActiveColorScheme capture.
- Removed hardcoded UI RGB values and mapped every add-in window to API-derived WPF resources.
- Added automatic refresh of open windows, font mapping, High Contrast handling and layout rounding.
- Added UI Automation + PrintWindow/BitBlt runtime screenshots and pixel palette checks.
- Added Windows-targeted UI tests for light, dark and custom API color mapping.

EXPERTEXPORT_ASYNC_SCOPE_PATCH_20261226
## 2026-12-26 Async Project scope preview i cancellation
- Project scope preview je prebačen na asinhrono kolektovanje dokumenata.
- Cancel je dostupan tokom preview-a i status prikazuje Preview cancelled.
- Filesystem enumeration koristi Task.Run, a Inventor COM ostaje na STA UI thread-u.
- Build: 0 warnings, 0 errors. Engine: 982 passed. UI: 182 passed, 7 skipped.
- Inventor runtime acceptance: NOT_RUN.
Historical facts at 2026-12-26: HEAD=a168cd9170eeac4bcf7082393649edb55235e9e9; Branch=feat/quick-status-accessibility-20261226_005000; Engine=982; UI=182; Localization=386; Runtime=NOT_RUN
MainAddIn SHA256: B7C8990B0DA4BBD078CC282894EDEAF418C492C0C58CC484269ADEA459DE7C3B
UI SHA256: E69F3E8CDC5A37265E258ACDE8EFA8EDAEA2D4017469CAF39C242C47407E83C0
Engines SHA256: 889732F02F15305A8D8AB415628EDEC728E9AC1F41A424990A8FB06C503E5CB1
Core SHA256: 0A69B0CB5C5AAE49A1A0617FDC3D0AF2662EF6A2CEC8BCEBAB38EC4F110CC184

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

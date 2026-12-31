# Expert Export - Current State

=== EXPERT EXPORT LATEST CONFIRMED STATE 0.10.0 PUBLISHED / 0.11.0 PRO SUBSCRIPTION TARGET NOT_PUBLISHED / V0.10.0 RELEASE COMPLETE ===
LATEST_TIMESTAMP_UTC=2026-12-31
DOCUMENTATION_REFRESH_TIMESTAMP=2026-12-31
LATEST_PUBLISHED_RELEASE=v0.10.0
LATEST_PUBLISHED_RELEASE_COMMIT=7f7be1b3a019054bf3c0a8e59497c9560f000975
LATEST_PUBLISHED_SOURCE_COMMIT=7f09c64c89094c6c93f24245f78d4c0f1ac228da
LATEST_PUBLISHED_RELEASE_URL=https://github.com/iddj27510/Expert-Export/releases/tag/v0.10.0
LATEST_PUBLISHED_BRANCH=fix/v0.10.0-ui-quick-export
LATEST_PUBLISHED_TAG=v0.10.0
LATEST_PUBLISHED_ASSET=ExpertExport-Setup-0.10.0.msi
LATEST_PUBLISHED_ASSET_BYTES=20890929
LATEST_PUBLISHED_ASSET_SHA256=8A50ED08588B0AF7CD899B96B920CCE12C084363798076B594B542B11B67029E
LATEST_PUBLISHED_ASSET_SIGNATURE=NotSigned
LATEST_PUBLISHED_RELEASE_STATE=RELEASE_COMPLETE
LATEST_PUBLISHED_INSTALL=NOT_PERFORMED
LATEST_PUBLISHED_RUNTIME=INVENTOR_2027_UI_AND_PDF_PASS
LATEST_PUBLISHED_TARGET_MAIN=175197deeeb58d994198b7a4ae93857f1941161e
LATEST_PUBLISHED_MAIN_REPO_UNCHANGED=PASS
SOURCE_ONLY_PREVIOUS_RECORD=v0.10.0 | REPO=iddj27510/ExpertExport | COMMIT=7f09c64c89094c6c93f24245f78d4c0f1ac228da | STATUS=HISTORICAL_SUPERSEDED
TARGET_VERSION=v0.11.0
TARGET_RELEASE=NEXT_STABLE_SOURCE_RELEASE
TARGET_STATE=NOT_PUBLISHED / RELEASE_EXECUTION_PENDING
TARGET_SOURCE_HEAD=PENDING_RELEASE_COMMIT
DOCUMENTED_TARGET_HEAD=PENDING_RELEASE_COMMIT
TARGET_BRANCH=PENDING_RELEASE_BRANCH
TARGET_COMMIT=PENDING
TARGET_PUSH=PENDING
TARGET_TAG=PENDING
TARGET_RELEASE=PENDING
LATEST_PUBLISHED_COMMIT=PASS | 7f7be1b3a019054bf3c0a8e59497c9560f000975
LATEST_PUBLISHED_PUSH=PASS | fix/v0.10.0-ui-quick-export
LATEST_PUBLISHED_TAG=PASS | v0.10.0
LATEST_PUBLISHED_RELEASE=PASS | https://github.com/iddj27510/Expert-Export/releases/tag/v0.10.0
RELEASE_APPROVAL=V0.10.0_USER_REQUESTED_EXECUTED / V0.11.0_USER_REQUESTED_EXECUTION_PENDING
RELEASE_STATE=V0.10.0_RELEASE_COMPLETE / V0.11.0_SUBSCRIPTION_IMPLEMENTATION_READY / LINUX_BUILD_AND_LICENSING_TESTS_PASS / WINDOWS_RUNTIME_PENDING / PRODUCTION_GATES_OPEN / NOT_PUBLISHED
COMMERCIAL_MODEL=Free 0 USD; Pro 3 USD/month or 20 USD/year; no lifetime Pro purchase; legacy V1 perpetual licences remain valid
PRO_PREMIUM_SCOPE=ProAutomation persistent queue, CLI submit/status/cancel and ZIP delivery
BILLING_PROVIDER=PADDLE_MERCHANT_OF_RECORD
LICENSING_BACKEND=CLOUDFLARE_WORKER_D1
ENTITLEMENT_SCHEMA=EE2 | paid-through, expiry, grace, offline validity, revocation, plan and machine binding
LEGACY_LICENSE_SCHEMA=EE1 | perpetual V1 licences remain valid for unlocked features
FREE_FALLBACK=VALID | user settings, presets, history and queue are preserved
CORE_BUILD=PASS | WARNINGS=0 | ERRORS=0
UI_BUILD=PASS | WARNINGS=0 | ERRORS=0
LICENSING_ENGINE_TESTS=PASS | PASSED=91 | FAILED=0 | SKIPPED=0
LICENSING_WORKER_TESTS=PASS | PASSED=7 | FAILED=0
FULL_ENGINE_TESTS=FAIL_KNOWN_LINUX_BASELINE | PASSED=1096 | FAILED=7 | TOTAL=1103 | KNOWN_PATH_CULTURE_FAILURES=7
WINDOWS_WPF_LICENSING_TESTS=NOT_RUN_LINUX
INVENTOR_SUBSCRIPTION_RUNTIME=NOT_RUN
PADDLE_SANDBOX_E2E=PENDING
PRODUCTION_SIGNING_KEY=PENDING_SECURE_CUSTODY | PRIVATE_KEY_COMMIT_FORBIDDEN
PRODUCTION_LICENSING_DEPLOYMENT=PENDING
LEGAL_PRIVACY_MARKETPLACE_REVIEW=PENDING
INSTALLER_SMOKE=PENDING
MSI_LIFECYCLE=PENDING
PRODUCTION_TELEMETRY_NETWORK=DISABLED
SCHEMA_V4_TELEMETRY=V0.10.0_BASELINE_WINDOWS_BUILD_TESTS_AND_INVENTOR_RUNTIME_PASS | PRODUCTION_NETWORK_DISABLED
IMPLEMENTATION_BUNDLE=ExpertExport-Subscription-Implementation-20261231.zip
IMPLEMENTATION_BUNDLE_SHA256=c8d84ec8410565d781199f62b993a8fc7c482dbeb8007b0b0b0dc00725d38e01
IMPLEMENTATION_BUNDLE_ENTRIES=110
PRODUCTION_READINESS=FAIL_OPEN_GATES | TARGET=v0.11.0
OPEN_GATES=WINDOWS_WPF_LICENSING_TESTS,INVENTOR_SUBSCRIPTION_RUNTIME,PADDLE_SANDBOX_E2E,PRODUCTION_SIGNING_KEY,PRODUCTION_LICENSING_DEPLOYMENT,LEGAL_PRIVACY_MARKETPLACE_REVIEW,INSTALLER_SMOKE,MSI_LIFECYCLE,RELEASE_EXECUTION
NEXT=Apply the v0.11.0 subscription bundle to the Windows repository, run Windows/WPF and Inventor licensing runtime gates plus Paddle sandbox E2E, then execute the approved v0.11.0 commit/push/tag/latest-release allowlist. Do not alter the published v0.10.0 tag or release.
=== END LATEST CONFIRMED STATE ===

## Published v0.10.0 release truth - 2026-12-31

- Repository: `iddj27510/Expert-Export`.
- Release: https://github.com/iddj27510/Expert-Export/releases/tag/v0.10.0
- Release commit: `7f7be1b3a019054bf3c0a8e59497c9560f000975`.
- Source commit: `7f09c64c89094c6c93f24245f78d4c0f1ac228da`.
- Branch: `fix/v0.10.0-ui-quick-export`; tag: `v0.10.0`.
- Asset: `ExpertExport-Setup-0.10.0.msi`; bytes: `20890929`; SHA256: `8A50ED08588B0AF7CD899B96B920CCE12C084363798076B594B542B11B67029E`; signature: `NotSigned`.
- Release finalization: **PASS**; commit, push, tag and release creation **PASS**; `RELEASE_READINESS=RELEASE_COMPLETE`.
- Target `main` unchanged at `175197deeeb58d994198b7a4ae93857f1941161e`; main repository unchanged.
- `INSTALL=NOT_PERFORMED`; no MSI installation is claimed.
- Inventor 2027 runtime acceptance: **PASS**; window `Expert Export 0.10.0`, `Quick Settings` and `Quick Export` visible; all four modules `0.10.0.0`; PDF `DimpleSimple_Metric.pdf`, `37704` bytes, valid `%PDF-` and `%%EOF`.
- Scope: UI and Quick Export ZeroDoc fix; Quick Export available in ZeroDoc, Part, Assembly and Drawing; Presentation excluded; title/badge `0.10.0`.
- Production signing: **NOT_PERFORMED**; the published MSI is `NotSigned`.
- The earlier source-only `v0.10.0` record in `iddj27510/ExpertExport` at source commit `7f09c64c89094c6c93f24245f78d4c0f1ac228da` is retained as historical/superseded release truth and does not describe this published MSI release.

## Subscription licensing handoff - 2026-12-31

- Target release: **v0.11.0**, intended to become the latest stable GitHub release after the Windows release gates pass.
- Latest published baseline: **v0.10.0** in `iddj27510/Expert-Export`; release commit `7f7be1b3a019054bf3c0a8e59497c9560f000975`; source commit `7f09c64c89094c6c93f24245f78d4c0f1ac228da`; https://github.com/iddj27510/Expert-Export/releases/tag/v0.10.0. The older source-only `v0.10.0` record in `iddj27510/ExpertExport` is historical and superseded for current release truth.
- Commercial model: **Free 0 USD**; **Pro 3 USD/month or 20 USD/year**; no lifetime Pro purchase. Existing V1 perpetual licences remain valid for the features they unlocked.
- Pro scope remains ProAutomation: persistent queue, CLI submit/status/cancel and ZIP delivery. Free keeps all implemented core export capability without account, activation, export-count or time limits.
- New `EE2` entitlements include plan, paid-through date, entitlement expiry, grace, offline validity, revocation and machine binding. Legacy `EE1` perpetual licences remain supported.
- Entitlement refresh runs at startup and every six hours when an HTTPS client is configured. Offline validation, grace, clock-rollback protection and safe FREE fallback are implemented; FREE fallback does not delete user settings, presets, history or queue data.
- Paddle-ready Cloudflare Worker/D1 service implements signed webhook verification, idempotency, activation, refresh, revocation and self-service transfer.
- Linux verification: Core build **PASS** with 0 warnings/errors; UI build **PASS** with 0 warnings/errors; licensing Engine tests **91/91 PASS**; licensing Worker tests **7/7 PASS**.
- Full Engine suite: **1096 passed, 7 failed, 1103 total**. The seven failures are the recorded Linux path/culture baseline failures and are not hidden or converted to PASS.
- Windows/WPF licensing tests and Inventor subscription runtime are **NOT_RUN**. Paddle sandbox checkout/webhook/entitlement E2E, production signing-key custody, production Worker/D1 deployment, legal/privacy/Marketplace approval, installer smoke and MSI lifecycle remain **PENDING**.
- Implementation bundle: `ExpertExport-Subscription-Implementation-20261231.zip`; 110 ZIP entries; SHA256 `c8d84ec8410565d781199f62b993a8fc7c482dbeb8007b0b0b0dc00725d38e01`.
- Production telemetry network remains **DISABLED**. No private signing key, Paddle secret or Cloudflare secret may be committed.
- Commit, push, tag and latest-release creation are **PENDING** until the Windows repository is updated and the approved release allowlist is executed.

## Previous telemetry and R8 runtime handoff - 2026-12-30T23:29:53Z

Canonical telemetry handover remains `documents/Telemetry-Cloudflare-Current-20261230.md`; this snapshot records the later EssentialAnonymous V3 runtime, R8 UI refresh commit/push, visual runtime and current-commit installer build evidence.

- `RELEASE_STATE=NOT_PUBLISHED`; no new tag, release, production signing, Marketplace publication, Worker route deployment or production telemetry activation was performed.
- Telemetry model: new users receive `EssentialAnonymous`; an existing `Off` choice remains `Off`; `DetailedOptIn` requires manual selection. First-run privacy notice, anonymous aggregates, local persistence, Clear/Off and restart recovery are implemented.
- `TELEMETRY_SCHEMA=2`; 60 feature counters; 24 option counters; production network delivery remains `DISABLED`.
- Inventor telemetry runtime V3: **PASS** at `2026-12-30T22:41:22Z`; `RESULT=PASS`, `RUNTIME_MATRIX=PASS`, `RESTORATION=PASS`, `INVENTOR_CLOSED=PASS`. The matrix covered new-install default, startup persistence, existing Off, privacy notice, anonymous payload, durable state, restart recovery and Detailed opt-in.
- Telemetry runtime evidence was written at `2026-12-30T22:46:23Z`; the original plugin was restored at `2026-12-30T23:10:21Z` with MainAddIn SHA256 `0BCA3F814F04B5C5185957A0F04487DE0EE8E83D159ED83B5A52FF8B20742A3D`.
- Telemetry code remains on dirty worktree branch `feat/telemetry-essential-anonymous-20261230_230832` with base HEAD `34b68df7917b28ab9851631cde798dc835ea8f1e`; it is not part of UI-only commit `60f3c229cc2667a4d5225799062c44620c3f4ea3`.
- R8 UI refresh: source patch, build and tests **PASS**; UI `195 passed / 7 skipped / 0 failed`; Engine `1081 passed / 0 failed`.
- R8 UI runtime and visual review: **PASS** at `2026-12-30T23:22:08Z`; Home/zero-doc header, Quick Settings, Quick Export, statistics cards, Candidates card and wrapped toolbar are visible and complete.
- R8 screenshot: `D:\www\ExpertExport-R8-Runtime-Auto-20261231_002208.png`; SHA256 `F8463E8E8A3E04CEC9C7C6106B469A278643D29B09AA86BBB32B2BB696237756`.
- R8 UI commit/push: **PASS**; branch `feat/r8-ui-refresh-20261231_002414`; commit `60f3c229cc2667a4d5225799062c44620c3f4ea3`; remote branch head independently verified.
- Current-commit installer contracts: **PASS**, 67/67 at `2026-12-30T23:27:42Z`.
- Current-commit Inno EXE and WiX MSI builds: **PASS**; artifact hashes **PASS**. Development self-signed signature is build-reported only; independent Authenticode check was not run because of a PowerShell module/type-data conflict. Production signing was not performed.
- `INSTALLER_SMOKE=PENDING_EXPLICIT_APPROVAL`; `MSI_LIFECYCLE=PENDING_EXPLICIT_APPROVAL`; `TAG_STATE=PENDING_INSTALLER_SMOKE_AND_LIFECYCLE`.
- Next: obtain explicit approval for installer smoke and MSI lifecycle. Keep production telemetry disabled and release `NOT_PUBLISHED` until all gates and final approval are complete.

Evidence roots:
- `D:\projects\Autodesk\Add-in\ExpertExportReleaseArtifacts\ExpertExport-TelemetryInventorRuntimeV3-20261230_224122`
- `D:\projects\Autodesk\Add-in\ExpertExport\artifacts\r8-runtime-backups\ExpertExport-R8Runtime-Backup-20261231_000716`
- `D:\www\ExpertExport-R8-Runtime-Auto-20261231_002208.png`
- `D:\projects\Autodesk\Add-in\ExpertExport\artifacts\r8-ui-commit\20261231_002414\r8-ui.diff`
- `D:\projects\Autodesk\Add-in\ExpertExport\artifacts\installer-current\20261231_002742`

## Previous release and security truth - superseded 2026-12-30T23:29:53Z

- Final read-only local release audit: **PASS_WITH_OPEN_GATES** on documented HEAD `ba47d1908ecb81c848980ff7eb8514868c5dccf0`; product source HEAD `4b8dbce3649bfd119602c2977c0614eeecb5fb80`; branch `chore/release-state-20261230_045214`; worktree clean; exposed blob absent.
- Final unsigned release artifacts: **PASS**. ZIP SHA256 `859E460BB9825E3C54AABE3935D2D9890D4044D9CA3E63CAF5862DB49867B4E8`; EXE SHA256 `9D1BCDA807267B5F19C8F8014770C8C81689A419BACD0BEBA2DFD3D5335C3837`; MSI SHA256 `A60D3ED7DBCC805D374248A51C0855EF8BA7541B56AF53DC211537CBD47E9C5C`; SBOM SHA256 `323F7E971628B7D2A4CA32BF4D4426B7E8B12A818171B7DA74A0830F2712C21D`. Output: `D:\projects\Autodesk\Add-in\ExpertExportReleaseArtifacts\ExpertExport-FinalUnsignedRelease-20261230_071025`.
- Local annotated tag `v0.8.16` exists at `ba47d1908ecb81c848980ff7eb8514868c5dccf0` and is not pushed.
- Issuer-key runtime: **PASS**; old license rejected, reissued license accepted, plugin and license rollback PASS. Evidence: `D:\projects\Autodesk\Add-in\ExpertExportReleaseArtifacts\ExpertExport-IssuerKeyRuntime-20261230_070546`.
- Inventor 2027 full export runtime: **PASS** for DXF, STEP and PDF; evidence `D:\projects\Autodesk\Add-in\ExpertExportReleaseArtifacts\ExpertExport-Inventor2027FullExport-20261230_011525\Summary.txt`.
- V1 acceptance, installer contracts (67/67) and MSI lifecycle: **PASS**.
- AnonymousUsageStats runtime/privacy: **PASS**; network delivery remains disabled pending the legal/server gate.
- Vault Client Basic: **WAIVED_BY_USER_NOT_AVAILABLE**; accepted evidence gap, not a Vault runtime PASS.
- Formal local security audit: **PASS_LOCAL**; evidence `D:\projects\Autodesk\Add-in\ExpertExportReleaseArtifacts\ExpertExport-FinalSecurityAudit-20261230_051411\Summary.txt`.
- Development signing PFX relocated outside the repository to `C:\Users\iddj2\AppData\Local\ExpertExport\Signing\ExpertExport-Signing.pfx`; SHA256 `587602C5D99FFFD8AE4CA639F7D35E5A925D39DEF099B3C621DB6A5BA1AC2A23`; production use remains forbidden.
- Original rotated ZIP remains **MISSING** and was not recreated. The rebuilt ZIP is a new artifact; this is a historical evidence gap only, not an open release gate.
- Production signing: **NOT PERFORMED**. Unsigned policy is approved; EXE/MSI are `NotSigned`; SmartScreen risk acceptance is still required. Development PFX production use remains forbidden.
- VirusTotal: **BLOCKED_API_KEY_MISSING**; no scan result is claimed.
- Legal/Marketplace audit: **PASS_WITH_OPEN_GATES**. Required legal/privacy/SBOM/Marketplace documents are present; media and approvals remain open. Only the SVG icon was verified; screenshots and video were not provided.
- Automated Marketplace screenshot capture was blocked by Inventor UI automation. The partial context screenshot was moved to evidence; plugin and license rollback passed; production deployment remained unchanged.
- Old-key revocation remains pending new-build distribution; `NEW_BUILD_DISTRIBUTION=NOT_PROVEN`.
- Remote history rewrite/push approval and final release approval remain pending.
- `OPEN_GATE_COUNT=6`; `OPEN_GATES=VIRUSTOTAL,SMARTSCREEN,LEGAL_MARKETPLACE,OLD_KEY_REVOCATION,REMOTE_HISTORY_REWRITE_APPROVAL,RELEASE_APPROVAL`.
- At this previous snapshot, `RELEASE_STATE=NOT_PUBLISHED`; no push, release, production deploy, signing or network-delivery change had been performed.

## Previous source and release truth - superseded 2026-12-29T21:49:41Z

- Current source version: **v0.8.16 clean HEAD baseline verified; UI R8 build/test/runtime PASS; AnonymousUsageStats build/test/runtime/privacy PASS**.
- Current source and documented HEAD: `162135791ea6ce0676ec62bbf26dd3729ed6b174`.
- Branch: `fix/sbom-raw-nupkg-hash-20261228_231125`.
- Existing v0.8.16 tag: `c2f88be94f74e29e0c799701d3cc2c9d86f30a80`.
- Release state: **EXISTING_TAG / CLEAN_HEAD_BASELINE_VERIFIED / UI_R8_BUILD_TEST_RUNTIME_PASS / ANONYMOUS_USAGE_STATS_BUILD_TEST_PASS_RUNTIME_FAIL / SOURCE_DIRTY_PRESERVED / NOT_PUBLISHED**.
- Source worktree: **DIRTY; 41 files; preserved**.
- Clean HEAD build/test: **PASS**.
- Inventor 2027 clean HEAD full export runtime: **PASS**.
- Required V1 on clean HEAD: Engine 1016/1016 and UI 180/180; 0 failed; 0 notExecuted.
- Full clean HEAD tests: Engine 1017/1017; UI 192 passed, 7 not executed, 199 total; 0 failed.
- Existing v0.8.5 through v0.8.16 tags, releases and assets remain immutable.

## Previous AnonymousUsageStats runtime/privacy gate - superseded 2026-12-30T23:29:53Z

- Scope: isolated R8 runtime/privacy gate; separate from the final release ZIP and production deployment.
- Runtime/privacy result: **PASS**; evidence `D:\projects\Autodesk\Add-in\ExpertExportReleaseArtifacts\ExpertExport-AnonymousUsageStatsRuntimePrivacy-20261230_050559\Summary.txt`.
- Runtime initialization count is `1`; recovery count is `2`. Duplicate initialization is not confirmed in the runtime branch.
- Local counters, closed local schema, serializer allowlist, forbidden-key rejection, Null transport, threshold checkpoint, Dispose persistence, Off/Clear/re-enable and reload all passed.
- Production plugin, real stats file and settings remained hash-unchanged.
- Network delivery remains `DISABLED_UNTIL_APPROVED_HTTPS_ENDPOINT`; legal/Autodesk review, approved receiver/retention and no-IP/no-fingerprint server evidence remain OPEN.
## Target v0.11.0 subscription licensing release candidate - NOT_PUBLISHED

- Target version: **v0.11.0**; intended to become the next stable GitHub release after the Windows and production gates pass.
- Target state: `SUBSCRIPTION_IMPLEMENTATION_READY / LINUX_BUILD_AND_LICENSING_TESTS_PASS / WINDOWS_RUNTIME_PENDING / PRODUCTION_GATES_OPEN / NOT_PUBLISHED`.
- Commercial model: **Free 0 USD**; **Pro 3 USD/month or 20 USD/year**; no lifetime Pro purchase. Existing V1 perpetual licences remain valid for the features they unlocked.
- Pro scope remains ProAutomation: persistent queue, CLI submit/status/cancel and ZIP delivery. Free keeps all implemented core export capability without account, activation, export-count or time limits.
- New `EE2` entitlements include plan, paid-through date, entitlement expiry, grace, offline validity, revocation and machine binding. Legacy `EE1` perpetual licences remain supported.
- Entitlement refresh runs at startup and every six hours when an HTTPS client is configured. Offline validation, grace, clock-rollback protection and safe FREE fallback are implemented; FREE fallback does not delete user settings, presets, history or queue data.
- Paddle-ready Cloudflare Worker/D1 service implements signed webhook verification, idempotency, activation, refresh, revocation and self-service transfer.
- Linux verification: Core build **PASS** with 0 warnings/errors; UI build **PASS** with 0 warnings/errors; licensing Engine tests **91/91 PASS**; licensing Worker tests **7/7 PASS**.
- Full Engine suite: **1096 passed, 7 failed, 1103 total**. The seven failures are the recorded Linux path/culture baseline failures and are not hidden or converted to PASS.
- Windows/WPF licensing tests and Inventor subscription runtime are **NOT_RUN**. Paddle sandbox checkout/webhook/entitlement E2E, production signing-key custody, production Worker/D1 deployment, legal/privacy/Marketplace approval, installer smoke and MSI lifecycle remain **PENDING**.
- Implementation bundle: `ExpertExport-Subscription-Implementation-20261231.zip`; 110 ZIP entries; SHA256 `c8d84ec8410565d781199f62b993a8fc7c482dbeb8007b0b0b0dc00725d38e01`.
- Production telemetry network remains **DISABLED**. No private signing key, Paddle secret or Cloudflare secret may be committed.
- v0.11.0 commit, push, tag and latest-release creation are **PENDING**. The published v0.10.0 tag and release are complete and must remain unchanged.

## Product policy

Target product policy for v0.11.0, not yet published:

- **FREE: 0 USD.** All implemented core export functionality, unlimited exports, no time limit, no account, no activation and no intrusive upgrade messages.
- **Pro monthly: 3 USD/month.** Includes ProAutomation: persistent queue, CLI submit/status/cancel and ZIP delivery.
- **Pro yearly: 20 USD/year.** Same Pro capability; saves 16 USD versus twelve monthly payments.
- **No lifetime Pro purchase.** New Pro licences are monthly or yearly subscriptions only.
- **Legacy V1 perpetual licences remain valid.** Existing `EE1` licences keep the features they unlocked; `updatesUntilUtc` does not disable them.
- **New subscription entitlements use `EE2`.** Validation covers schema, signature, machine binding, plan, paid-through date, entitlement expiry, grace, offline validity, revocation and clock rollback.
- **Billing provider:** Paddle as merchant of record. Checkout, renewal, cancellation, refund and tax handling follow the published Paddle and legal terms.
- **Licensing backend:** Cloudflare Worker + D1. Webhook HMAC verification, idempotency, activation, refresh, revocation and self-service machine transfer are implemented.
- **Offline behavior:** Free and legacy `EE1` licensing remain local/offline. `EE2` refresh uses an optional HTTPS endpoint; offline validity and grace prevent sudden loss of paid functionality during temporary connectivity loss.
- **Safe fallback:** expired, revoked, tampered or machine-mismatched entitlements fall back to FREE without deleting user settings, presets, history or queue data.
- **Local-first product:** native C#, local documents and presets, no mandatory account for Free, no paid SDK and no paid API required for core export.
- **Production secrets:** private signing keys, Paddle secrets and Cloudflare secrets stay outside source control.
- **Telemetry:** schema-v4 aggregate telemetry uses closed allowlists; production client network delivery remains `DISABLED` pending legal approval and a final production endpoint decision.
- **Runtime targets:** Inventor Professional 2027 is primary. Inventor 2022-2026 remain build targets without per-version runtime PASS. Windows 10 remains out of target.
- **Vault:** Client Basic detection is supported; core export does not require Vault. Vault integration remains later scope and is not runtime-passed.

## Implemented functionality

Published v0.10.0 baseline:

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
- Privacy-first aggregate telemetry with EssentialAnonymous for new users, preserved Off for existing users and manual DetailedOptIn; first-run notice, local persistence and Clear/Off are implemented; network delivery disabled.
- R8 main workspace header, Quick Settings, Quick Export, statistics cards, Candidates card and wrapped action toolbar are implemented and runtime-verified in Home/zero-doc mode.
- Quick Export ZeroDoc fix is included in v0.10.0 for ZeroDoc, Part, Assembly and Drawing; Presentation remains excluded.
- WPF theme, font, language, DPI and High Contrast integration.
- Standard Expert Export ribbon with Export, Help and Feedback panels.
- Inventor 2027 primary target and Inventor 2022+ compatibility path with runtime capability detection.
- Dependency-safe export with recursive reference inspection and fail-closed missing-reference behavior.
- Canonical capability registry: `documents/planning/Capability-Registry-v1.0.0.json`.

v0.11.0 candidate additions, not published:

- Subscription-aware machine-bound Pro entitlement (`EE2`) with paid-through, expiry, grace, offline validity, revocation and FREE fallback; legacy `EE1` perpetual licences remain supported.
- Paddle-ready Cloudflare Worker/D1 entitlement service and subscription licensing UI/tests.

DWG/DWF, OBJ, FBX and IFC remain planned or out of scope.

## Verification evidence

Published v0.10.0:

- Release finalization **PASS** at release commit `7f7be1b3a019054bf3c0a8e59497c9560f000975`; remote branch, tag and release independently verified.
- MSI asset **PASS**; bytes `20890929`; SHA256 `8A50ED08588B0AF7CD899B96B920CCE12C084363798076B594B542B11B67029E`; signature `NotSigned`.
- Inventor 2027 UI/PDF runtime acceptance **PASS**; all four modules `0.10.0.0`; valid PDF `DimpleSimple_Metric.pdf`, `37704` bytes.
- `INSTALL=NOT_PERFORMED`; release completion does not claim an MSI install.
- Target `main` unchanged at `175197deeeb58d994198b7a4ae93857f1941161e`; main repository unchanged.

v0.11.0 candidate:

- Core build **PASS**, 0 warnings and 0 errors.
- UI build **PASS**, 0 warnings and 0 errors.
- Licensing Engine tests **91/91 PASS**; licensing Worker tests **7/7 PASS**.
- Full Engine suite **1096 passed, 7 failed, 1103 total**; seven known Linux path/culture baseline failures remain visible.
- Windows/WPF licensing tests and Inventor subscription runtime **NOT_RUN**; Paddle sandbox E2E and production gates **PENDING**.

Previous R8 UI, telemetry and v0.8.16 evidence remains historical and does not override the published v0.10.0 release truth or close v0.11.0 gates.

## Verification boundary

- v0.10.0 release execution: **COMPLETE**; published tag/release are immutable.
- v0.10.0 runtime acceptance: **PASS** for Inventor 2027 UI and PDF only; no MSI installation is claimed.
- v0.10.0 production signing: **NOT_PERFORMED**; MSI is `NotSigned`.
- v0.11.0 release state: **NOT_PUBLISHED**; Windows/WPF licensing tests, Inventor subscription runtime, Paddle sandbox E2E, production signing/deployment, legal/privacy/Marketplace approval, installer smoke and MSI lifecycle remain open.
- Production telemetry network: **DISABLED**; Worker route: **NONE**.
- Inventor 2022 through 2026 runtime: **WAIVED_BY_USER_NOT_AVAILABLE**, not a per-version runtime PASS.
- Vault Client Basic runtime: **WAIVED_BY_USER_NOT_AVAILABLE**, not a runtime PASS.
- Windows 10: **OUT_OF_TARGET**.
- A v0.10.0 release PASS does not close any v0.11.0 subscription or production gate.

## Open gates and next action

1. Apply the v0.11.0 subscription bundle to the Windows repository.
2. Run Windows/WPF licensing tests and Inventor subscription runtime; require explicit PASS evidence.
3. Run Paddle sandbox checkout/webhook/entitlement E2E.
4. Complete production signing-key custody, production Worker/D1 deployment and legal/privacy/Marketplace approval.
5. Obtain explicit approval for installer smoke and MSI lifecycle; require PASS before v0.11.0 publication.
6. Keep v0.11.0 `NOT_PUBLISHED` and `TAG_STATE=PENDING` until all target gates pass and final release approval is explicit.
7. Keep production telemetry network delivery `DISABLED` and Worker route `NONE` until the final privacy notice, legal approval and production endpoint decision are complete.
8. Do not alter the published v0.10.0 tag, release or MSI asset.

**Next action:** Apply the v0.11.0 subscription bundle on Windows and run the licensing runtime and Paddle sandbox gates. v0.10.0 is already published; v0.11.0 remains `NOT_PUBLISHED`.

## Recent release history

- **v0.10.0**, published latest release in `iddj27510/Expert-Export`; release commit `7f7be1b3a019054bf3c0a8e59497c9560f000975`; source commit `7f09c64c89094c6c93f24245f78d4c0f1ac228da`; MSI `ExpertExport-Setup-0.10.0.msi`; SHA256 `8A50ED08588B0AF7CD899B96B920CCE12C084363798076B594B542B11B67029E`; `RELEASE_READINESS=RELEASE_COMPLETE`.
- **v0.11.0**, Pro subscription licensing release candidate; `NOT_PUBLISHED`; release execution pending.
- **v0.8.16**, existing local tag at `ba47d1908ecb81c848980ff7eb8514868c5dccf0` remains historical.
- **v0.8.15**, published GitHub prerelease; historical release truth remains immutable.
- **v0.8.14**, published GitHub prerelease with ZIP, EXE and MSI assets; historical release truth remains immutable.
- **v0.8.13**, published prerelease; historical release truth remains immutable.
- **v0.8.12**, published prerelease; historical release truth remains immutable.
- **v0.8.11**, Group 5 remediation #47-#51, including local diagnostic logging.
- **v0.8.10**, offline Paid entitlement and isolated MSI lifecycle evidence.
- **v0.8.9**, native STL export and independent STL verification.

Historical details remain in `documents/CHANGELOG.md`, `documents/releases/` and `documents/testing/`.

## Entry points and precedence

1. `README.txt`, `Release-Info.txt` and this current source truth.
2. `documents/CURRENT.md` and `documents/HANDOFF.txt`.
3. `documents/testing/Runtime-Test-Status.txt`.
4. `documents/ExpertExport-Status.txt`, `documents/INDEX.md` and `documents/README.txt`.
5. `documents/releases/v0.8.16/Release-Notes-v0.8.16.md` and earlier release records as historical evidence.
6. `documents/planning/Capability-Registry-v1.0.0.json` for capability scope and V1/Later status.
7. Security evidence index and disposition register for SEC-01-SEC-15.
8. Historical evidence under `documents/releases/`, `documents/history/`, `documents/archive/` and pre-sync snapshots.

Historical files are retained for auditability and do not override current evidence. The published v0.10.0 release and the unpublished v0.11.0 target are separate truths and must not be conflated.

## Previous security review and remediation - superseded 2026-12-29T21:49:41Z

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

## Previous task and gate status - superseded 2026-12-29T21:49:41Z

| Item | Status | Current meaning |
|---|---|---|
| Option A scope alignment | **COMMITTED_AND_VERIFIED** | Free has all implemented core export capability; Pro subscription retains only ProAutomation; legacy V1 licences remain valid. |
| Clean HEAD build/test | **PASS** | Version 0.8.16; evidence `D:\www\ExpertExport-CleanHeadRebuild-20261229_001300`. |
| v0.8.16 required V1 | **PASS_CLEAN_HEAD** | Engine 1016/1016; UI 180/180; 0 failed; 0 notExecuted. |
| v0.8.16 full Engine tests | **PASS_CLEAN_HEAD** | 1017 passed; 0 failed; 0 not executed. |
| v0.8.16 full UI tests | **PASS_CLEAN_HEAD** | 192 passed; 7 not executed; 199 total; 0 failed. |
| Inventor 2027 full export runtime | **PASS_CLEAN_HEAD** | DXF, STEP, PDF, negative fixture, idempotency and queue checks PASS. |
| Inventor 2027 clean HEAD runtime | **PASS** | Accepted evidence `D:\www\ExpertExport-Inventor2027CleanHeadRuntime-20261229_001502`. |
| Runtime wrapper validation | **FAIL_MARKER_MISMATCH_CONFIRMED** | Wrapper expected absent markers; child `RESULT=PASS`; saved-evidence acceptance PASS. |
| Plugin rollback | **PASS** | Deploy rolled back; current plugin original hash PASS. |
| Source worktree | **DIRTY_PRESERVED** | 41 files; not modified by UI work. |
| UI R8 worktree | **BUILD_TEST_RUNTIME_PASS** | Branch `ui/auto-collect-always-on-20261229_064809`; HEAD `fdbb992d5dab4c50b7b5c1f3a23c94770f9321b6`; 48 expected paths preserved. |
| UI visual concept | **UPDATED_R8_DIRECTION** | Standalone HTML concept aligned with Quick Settings, Quick Export and Auto Collect always-on. |
| UI R8 XAML implementation | **APPLIED / BUILD_TEST_PASS** | R8 patch applied in isolated worktree; bindings, commands, automation IDs and export behavior preserved. |
| UI R8 build/runtime | **BUILD_TEST_RUNTIME_PASS** | Windows build, tests, WCAG, publish and Inventor 2027 baseline runtime PASS. |
| AnonymousUsageStats build/test | **PASS** | Recovery and runtime copies; BUILD_EXIT=0; UI total 203 per target. |
| AnonymousUsageStats runtime isolation | **PASS** | Distinct assemblies; SIDE_BY_SIDE_SAFE=PASS; production plugin not loaded. |
| AnonymousUsageStats runtime window | **FAIL_RUNTIME_WINDOW_NOT_OPENED_AFTER_RUN** | Run control invoked; main window not opened; startup exception pending log inspection. |
| AnonymousUsageStats Privacy UI/counters | **NOT_VALIDATED** | Clear, Off and re-enable runtime checks remain NOT_RUN. |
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
Branch: chore/release-state-20261230_045214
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

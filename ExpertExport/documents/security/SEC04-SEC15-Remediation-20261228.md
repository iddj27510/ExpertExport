# SEC-04 to SEC-15 Remediation

Timestamp: 2026-12-28T12:49:17Z
Status: COMMITTED_VERIFIED_WITH_OPEN_GATES
Remediation commit: 3c202e3faead80b82c5b159d736c709f2ad94311
SEC-11 follow-up commit: 714c9612cabd0b035df3fd3c180bc98a45bef786

## Implemented

| Finding | Change | Regression evidence |
| --- | --- | --- |
| SEC-04 | `SafeFileEnumeration` skips file reparse points before yielding. | `SafeFileEnumerationTests.RecursiveEnumerationSkipsReparsePointFiles` |
| SEC-05 | Crash, feedback and support outputs use `SafePath`, contained destinations and unique ZIP names. Existing packages are not deleted. | `FeedbackPackageServiceTests`, `SupportBundleServiceTests`, `CrashReportTests` PASS on Windows |
| SEC-06 | Automation queue database, source and output paths are canonicalized and reparse-point checked at open, submit and claim time. Invalid claimed jobs fail before processing. | `AutomationJobStoreTests.ReparsePointSourceIsRejectedAtSubmitAndClaimTime` |
| SEC-07 | Release packaging requires an explicit contained output path, refuses root/existing output, uses fresh staging and atomic move. | `installer_contract_tests.ps1`: 60/60 PASS |
| SEC-08 | Signing document matches unsigned v0.8.16 release truth and preserves v0.8.15 history. | Document review |
| SEC-09 | Queue claim revalidates paths and fails closed before worker processing. | `AutomationJobStoreTests` |
| SEC-10 | Workflow JSON byte limit and action-count limit added. | `AutomationWorkflowParserTests` |
| SEC-11 | CLI, Quick Export, manual queue and scheduled folder submissions are bounded before sorting or full assembly traversal. | Bounded evaluator tests, Windows automation tests and Inventor 2027 regression runtime PASS |
| SEC-12 | Existing environment-value precedence tests retained. | `AutomationQueueEnvironmentTests` |
| SEC-13 | Non-secret key inventory template added. Custody evidence remains pending. | `Key-Inventory-Template.md` |
| SEC-14 | Feedback validation and decoding use one open stream. Dimension and pixel limits are checked before full pixel load where the codec permits. | `FeedbackAttachmentPolicyTests`, `FeedbackImageProcessorTests` PASS on Windows |
| SEC-15 | Licence key encoded length, payload segment, signature segment and P-256 signature size are bounded before decode. | `LicenseKeyParserTests` |

## SEC-11 follow-up

- Added `AutomationRuleEngine.EvaluateFolder(AutomationProfile profile, int maxMatches)`. Filtering happens before `Take`, sorting is limited to the bounded set, and a truncated result returns `maxMatches + 1`.
- `AutomationWindow` rejects profiles above 1000 jobs before queueing.
- Scheduled folder processing no longer builds a full list before applying the limit.
- CLI and workflow folder submissions apply `Take` before `OrderBy`.
- Quick Export automation collection uses a 1001 occurrence/candidate budget and stops traversal before unbounded allocation.
- Added bounded evaluator regression tests.
- Windows bounded-submission apply/verify: PASS at 2026-12-28T12:34:34Z. Security validation, MainAddIn net48 build, CLI net8 build, automation tests and UI tests PASS.
- Local follow-up commit: `714c9612cabd0b035df3fd3c180bc98a45bef786`, 16 files, clean tree afterward. No push, tag or release.

## Verification

- Targeted SEC-04 to SEC-15 Engine tests: 173/173 PASS on Linux.
- SEC-01 to SEC-03 targeted tests after nullable follow-up: 48/48 PASS on Linux.
- Full Engine suite on Linux: 1006 PASS, 7 FAIL, 0 skipped. The seven failures are known Linux path/globalization limitations.
- UI `net8.0-windows` build: PASS, 0 warnings, 0 errors.
- Windows UI follow-up: 186 passed, 7 expected skips after the PNG IHDR preflight fix.
- Windows post-remediation verification: PASS at 2026-12-28T11:20:50Z. Release build, Engine tests and UI tests PASS. Clipboard readback PASS.
- Inventor 2027 Pro remediation runtime: PASS at 2026-12-28T11:30:01Z. Project scope cancellation, responsiveness, edition and rollback path completed. MainAddIn SHA256 `58A65DF25B1CE914408746C29F2A183FACD9C3B5A32847F6AE2CD5705CA2E454`.
- SEC-13 key inventory preflight: PASS at 2026-12-28T11:39:31Z. 14 private-key certificates and 5 code-signing certificates observed, all self-signed development/test identities. Custody owner, storage, access-control and rotation/recovery evidence remain PENDING. Production signing remains BLOCKED.
- Core `net48` build: PASS, 0 warnings, 0 errors after a local NuGet path normalization in the build copy.
- Engines `net48` build: PASS, 0 warnings, 0 errors. The Windows release-build failure was reproduced as `Path.GetRelativePath` missing in .NET Framework 4.8 and fixed through a local `SupportBundleService.GetRelativePath` helper.
- Full solution build: FAIL in the Linux sandbox because Autodesk Inventor Interop and `stdole` are unavailable.
- Security scan: PASS with one warning for the .NET NuGet vulnerability scan tool.
- Installer contract tests: 60/60 PASS.
- Post-follow-up security/docs verify: PASS at 2026-12-28T12:43:36Z on commit `714c961`. Clean tree before and after verification.
- Inventor 2027 Pro SEC-11 follow-up regression runtime: PASS at 2026-12-28T12:44:54Z. Evidence: `.local-evidence\Inventor2027-ProjectScope-Acceptance-20261228_124459`. MainAddIn SHA256 `0B4F4127FC832E98359E8A871E400712A777522F2FAAFC3CFA9A77AB173B0567`.
- Follow-up rollback fidelity: PASS at 2026-12-28T12:49:17Z. Current and backup MainAddIn hashes match. SQLite provider is absent in both backup and current plugin folder, so the provider gap is preexisting and unchanged.
- Direct AutomationWindow runtime: PASS at 2026-12-28T14:29:21Z on HEAD `bcc24b4dbb12cd35356d93a76a664740bd3ad946`, total=3 passed=3 failed=0 notExecuted=0. Evidence: `D:\www\ExpertExport-SEC11AutomationUI-20261228_142921`. The dedicated STA harness selects the Scheduled export tab; V1 entitlement policy remains unchanged. Bounded evaluator and automation regression tests PASS.
- Documentation verifier: PASS. Full `git diff --check`: PASS.

## Open gates

- Inventor 2022 to 2026 and Vault runtime: PENDING because the required hosts are not installed on the reference workstation.
- SEC-13 custody owner, storage, access-control and rotation/recovery evidence: PENDING.
- Production signing, VirusTotal, SmartScreen, legal and Marketplace approval: OPEN.
- Local remediation and follow-up commits exist. No push, tag, release, installer build or Marketplace publication was performed.
- Inventor runtime deployment was explicitly approved, executed inside the guarded acceptance harness and rolled back.

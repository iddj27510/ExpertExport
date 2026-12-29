# Expert Export v0.8.16 - Release Notes

## Queue, CLI and delivery fixes

- Refresh the queue summary after an external submit while the queue is paused.
- Add recursive folder submit and shared queue directory support to the automation CLI.
- Preserve relative output paths in delivery ZIP files and reject files outside the output root.

## UI and Apprentice updates

- CandidateGrid and QueueGrid now always auto-size rows and columns; manual resize is disabled.
- Corrected Apprentice Server status detection to use Inventor.ApprenticeServer with legacy ProgID fallbacks.
- Apprentice Server 2027 install/repair assistant installed-branch smoke: PASS. Apprentice COM runtime remains DISABLED and out of scope.

## Verification

- Clean Release build: 0 warnings, 0 errors.
- UI tests: 185 passed, 7 expected skips, 0 warnings.
- Engine tests: 989 passed.
- Inventor 2027 final runtime and repeatability: PASS.
- Apprentice Server 2027 install/repair assistant installed-branch smoke: PASS; no Apprentice COM module loaded.
- Queue-summary refresh while paused, nested outputs, cancellation and restart persistence: PASS.
- Inventor 2022-2026: NOT_INSTALLED on the validation host.

## Compatibility and limitations

- Runtime verified: Inventor 2027 on Windows 11.
- Inventor 2022-2026 and Windows 10 are not runtime-verified.
- Unsigned public installers (EXE/MSI NotSigned) under the zero-cost UNSIGNED_PUBLIC policy; production signing, VirusTotal and SmartScreen remain OPEN.
- Marketplace and legal approval remain OPEN.

## Assets

- ExpertExport-Release-0.8.16.zip
- ExpertExport-Setup-0.8.16.exe
- ExpertExport-Setup-0.8.16.msi
- SHA256SUMS-UNSIGNED-0.8.16.txt

<!-- BEGIN EXPERTEXPORT_UNSIGNED_PUBLIC_0.8.16 -->
## Unsigned public installer notice

The v0.8.16 EXE and MSI are unsigned (`NotSigned`) under the zero-cost `UNSIGNED_PUBLIC` policy. They are not signed with a trusted Authenticode certificate. Windows SmartScreen or User Account Control may show "Unknown publisher" or a similar warning. Verify the SHA-256 hashes before installing.

- EXE SHA256: `4F355845A9A02B3C0D800E56CA5B06873EE7FF1C25314E9F6B57A90EFAB4167A`
- MSI SHA256: `9D11B63D23FD995776374D1D190AAF88544F994C8AF19CCB631691811CB21A65`
- Build evidence: `D:\www\---\ExpertExport-UnsignedReleaseV5-20261227_225410`
- Installer lifecycle evidence: `D:\www\ExpertExport-UnsignedInstallerLifecycle-20261227-230040`
- Runtime evidence: `D:\www\ExpertExport-CLIPhase2-df80fd5-20261227-230502`
- Production signing: BLOCKED. VirusTotal and SmartScreen: OPEN.
<!-- END EXPERTEXPORT_UNSIGNED_PUBLIC_0.8.16 -->

## Scope clarification added 2026-12-28

- Inventor 2027 remains the primary runtime target.
- Inventor 2022 and later are supported targets. Inventor 2022 through 2026 runtime remains NOT RUN.
- Windows 11 Home x64 is the primary OS target. Windows 10 remains outside the current target scope.
- Free includes all implemented core export functionality. Paid V1 adds ProAutomation premium persistent queue, CLI submit/status/cancel and ZIP delivery.
- Basic anonymous telemetry is subject to legal review; advanced telemetry is opt-in; network delivery remains disabled.
- Vault Client Basic is a supported detection target; core export does not require Vault.

## Dirty worktree verification addendum 2026-12-28

- HEAD a74c57602a095083e9cae79197653836f2cb4efa with 16 preserved changes.
- Clean Release build: PASS, 0 warnings, 0 errors.
- Engine tests: 989 passed, 0 failed, 0 skipped.
- UI tests: 186 passed, 0 failed, 7 expected runtime skips.
- Required V1: Engine 957/957, UI 174/174, 0 failed, 0 notExecuted.
- Inventor 2027 dirty worktree runtime: PENDING.
- Apprentice install/repair assistant installed branch: PASS. Apprentice COM remains disabled.
- Commit, push, tag, release, deploy, installer and Marketplace publication: NONE.

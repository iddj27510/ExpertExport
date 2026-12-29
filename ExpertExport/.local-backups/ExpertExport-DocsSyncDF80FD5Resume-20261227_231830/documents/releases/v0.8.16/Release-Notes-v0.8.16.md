# Expert Export v0.8.16 - Release Notes

## Queue, CLI and delivery fixes

- Refresh the queue summary after an external submit while the queue is paused.
- Add recursive folder submit and shared queue directory support to the automation CLI.
- Preserve relative output paths in delivery ZIP files and reject files outside the output root.

## Verification

- Clean Release build: 0 warnings, 0 errors.
- UI tests: 183 passed, 7 expected skips.
- Engine tests: 989 passed.
- Inventor 2027 final runtime and repeatability: PASS.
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
- SHA256SUMS.txt

<!-- BEGIN EXPERTEXPORT_UNSIGNED_PUBLIC_0.8.16 -->
## Unsigned public installer notice

The v0.8.16 EXE and MSI are unsigned (`NotSigned`) under the zero-cost `UNSIGNED_PUBLIC` policy. They are not signed with a trusted Authenticode certificate. Windows SmartScreen or User Account Control may show "Unknown publisher" or a similar warning. Verify the SHA-256 hashes before installing.

- EXE SHA256: `4F355845A9A02B3C0D800E56CA5B06873EE7FF1C25314E9F6B57A90EFAB4167A`
- MSI SHA256: `9D11B63D23FD995776374D1D190AAF88544F994C8AF19CCB631691811CB21A65`
- Build evidence: `D:\www\ExpertExport-UnsignedReleaseV5-20261227_225410`
- Installer lifecycle evidence: `D:\www\ExpertExport-UnsignedInstallerLifecycle-20261227-230040`
- Runtime evidence: `D:\www\ExpertExport-CLIPhase2-df80fd5-20261227-230502`
- Production signing: BLOCKED. VirusTotal and SmartScreen: OPEN.
<!-- END EXPERTEXPORT_UNSIGNED_PUBLIC_0.8.16 -->

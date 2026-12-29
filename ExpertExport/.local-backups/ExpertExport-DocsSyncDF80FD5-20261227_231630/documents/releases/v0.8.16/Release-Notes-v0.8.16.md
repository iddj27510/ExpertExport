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
- Development self-signed installers; production signing, VirusTotal and SmartScreen remain OPEN.
- Marketplace and legal approval remain OPEN.

## Assets

- ExpertExport-Release-0.8.16.zip
- ExpertExport-Setup-0.8.16.exe
- ExpertExport-Setup-0.8.16.msi
- SHA256SUMS.txt
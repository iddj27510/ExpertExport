# Expert Export v0.8.11 — Release Notes

## Summary

- v0.8.11 packages the Group 5 remediation work: code quality, security/stability, measurable startup optimization and local diagnostic logging.
- This is a release candidate. The v0.8.11 tag and GitHub release are not created by release preparation.

## Changes

- **#47 Code quality:** centralized safe file handling, clearer runtime limits and deterministic filename/path behavior.
- **#48 Security and stability:** bounded file/registry access, safe enumeration, watch-folder stabilization and UTF-8 log handling.
- **#50 Performance:** startup median reduced to 189.2 ms on the verification machine; lazy engine/collector initialization and deferred translator enumeration.
- **#51 Logging:** local-only diagnostic logging, default OFF, `%LOCALAPPDATA%\ExpertExport\logs`, bounded pre-buffer, five levels, daily files and seven-day retention.
- Settings UI, support-bundle inclusion, privacy documentation and automated logging tests are included.
- Automation worker now binds to the Inventor dispatcher during activation so external CLI jobs are processed without opening the main window.

## Verification

| Gate | Result |
|---|---:|
| Engine tests | 788/788 PASS |
| UI tests | 91/91 PASS |
| Inventor runtime tests | 3/3 PASS |
| Engine coverage | 89.77% line / 74.51% branch |
| UI coverage | 26.75% line / 20.66% branch |
| Installer contract | PASS |
| Installer smoke | PASS |
| MSI lifecycle | PASS |
| Publish all TFMs | PASS |
| Phase 6 source | PASS |
| Phase 6 Inventor runtime | PASS |

## Compatibility and limitations

- Runtime-verified target remains Inventor 2027 on Windows 11 only.
- Inventor 2022–2026 packages are included but are not runtime-verified.
- Windows 10 and the Autodesk Apprentice installed branch are not runtime-verified.
- EXE and MSI use a development self-signed certificate and are not production-trusted Authenticode binaries.
- Production signing, Marketplace submission and the external clean-VM matrix remain future gates.
- Structural verification does not prove geometric or manufacturing correctness.

## Assets

- `ExpertExport-Release-0.8.11.zip`
- `ExpertExport-Setup-0.8.11.exe`
- `ExpertExport-Setup-0.8.11.msi`
- `SHA256SUMS.txt`
- `ExpertExport-0.8.11-EXPECTED.json`

# Expert Export v0.8.10 - Isolated MSI Lifecycle Test

- **Date**: 2026-12-22
- **Evidence root**: `D:\www\ExpertExport-MsiLifecycle-0.8.10-20261222_154242`
- **Test MSI**: `D:\projects\Autodesk\Add-in\ExpertExport\artifacts\msi-test\2a910c29a0b944f793d3bac7e676bdef\ExpertExport-Setup-0.8.10-MsiTest.msi`
- **ProductCode**: `{937EB167-3830-434B-BAD0-F402FCAC716E}`
- **UpgradeCode**: `{3B7C12AB-D52F-4231-9017-50E840C273D1}`
- **Install root**: `C:\ProgramData\ExpertExport-MsiTest-2a910c29a0b944f793d3bac7e676bdef`
- **Registry key**: `HKLM\Software\ExpertExport\MSI-Test\2a910c29a0b944f793d3bac7e676bdef` (Registry32)
- **MSI SHA256**: `0E0039F0B625B46B58E693880ADE1C1E0ACE702B1E71F82B08E7DC2C8BB5B31A`
- **Payload files**: 267
- **Result**: PASS (35/35 checks)
- **Checks**: MSI hash/signer, fresh install, six payload folders and DLL hashes, Registry32 markers, product registration, repair, same-version reinstall, uninstall, directory/registry cleanup, no test-root residuals, production deployment unchanged.
- **Boundary**: Isolated test-mode MSI only. Production MSI/EXE assets and the `v0.8.10` tag/release are unchanged. Runtime claims remain limited to Inventor 2027 / Windows 11.

## Post-release Registry64 source fix

A later source fix added `Win64="yes"` to WiX cleanup components `Cleanup2022` through `Cleanup2027`. The new isolated test-mode MSI passed 35/35 checks with Registry64 verification. See `MsiLifecycle-Registry64-0.8.10-20261222.md`.

The test documented above remains historical evidence for the earlier Registry32 test-mode MSI. Published `v0.8.10` assets are unchanged.
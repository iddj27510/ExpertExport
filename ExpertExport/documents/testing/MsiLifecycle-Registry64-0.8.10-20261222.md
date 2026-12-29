# Expert Export v0.8.10 - MSI Registry64 Source Fix

- **Date**: 2026-12-22
- **Change**: Added `Win64="yes"` to WiX cleanup components `Cleanup2022` through `Cleanup2027`.
- **Reason**: The previous test-mode MSI wrote cleanup markers to Registry32; the x64 package now writes and removes them from Registry64.
- **Evidence root**: `D:\www\ExpertExport-MsiLifecycle-0.8.10-20261222_155744`
- **Test MSI**: `D:\projects\Autodesk\Add-in\ExpertExport\artifacts\msi-test\109fc461625f40ab9020e8dfc51b0d3f\ExpertExport-Setup-0.8.10-MsiTest.msi`
- **ProductCode**: `{6DE53158-A6AF-489D-9B03-E5E025488C95}`
- **UpgradeCode**: `{2B9BB752-24F7-4AE0-9FB1-176B558F556F}`
- **Install root**: `C:\ProgramData\ExpertExport-MsiTest-109fc461625f40ab9020e8dfc51b0d3f`
- **Registry key**: `HKLM\Software\ExpertExport\MSI-Test\109fc461625f40ab9020e8dfc51b0d3f` (Registry64)
- **MSI SHA256**: `534A05D3D572C1A33B31FF445941BFF7C10435AABC12E091D5F11E7ABC1EEF42`
- **Payload files**: 267
- **Result**: PASS (35/35 checks)
- **Registry verification**: FRESH_INSTALL, REPAIR, SAME_VERSION_REINSTALL and UNINSTALL all reported `view=Registry64`.
- **Production deployment**: unchanged; before/after DLL SHA256 `8B563FFE2F7442DEC74BA7FE08FAD946F134F248E40024B21FB7D8A6F7F5E1DB`.
- **Release boundary**: This is a post-release source fix for future MSI builds. The published `v0.8.10` tag, release and assets remain unchanged.
- **Historical evidence**: `documents/testing/MsiLifecycle-0.8.10-20261222.md` records the earlier Registry32 test-mode MSI.

## Final commit build and repository evidence mirror

- Commit: `184f4f81e2440b97a1e48cd47f5720ec56d05746`
- Test ID: `1e5c6aa464354d1fb966408334f54054`
- ProductCode: `{1D707670-3773-4D47-B329-EA866CFBAD35}`
- UpgradeCode: `{DA8470E5-EEF5-45CF-9F7A-08DBF590CFEB}`
- MSI SHA256: `D00648ACDE78BCA6C4B1815F3494FF9D15507A23D092F9CB50139FCA10755F6B`
- Result: **PASS, 36/36** including `REPO_EVIDENCE_COPY`.
- Temporary evidence: `D:\www\ExpertExport-MsiLifecycle-0.8.10-20261222_162151`
- Stable repository evidence: `artifacts/msi-test/1e5c6aa464354d1fb966408334f54054/lifecycle-20261222_162151`
- The repository and temporary `Summary.json` hashes matched.
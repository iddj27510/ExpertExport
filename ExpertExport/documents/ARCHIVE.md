# Historical Documents and Scripts

Updated: 2026-12-30T04:14:11Z

Timestamped documents and scripts are historical evidence, not current instructions.

- `documents/archive/` - archived documents, preserving their original relative folders.
- `scripts/archive/` - archived PowerShell utilities and test drivers.
- `documents/releases/` - immutable published-release evidence; never rewritten.
- `documents/history/` - superseded product, licensing, telemetry and documentation snapshots.

Current entry points are listed in `documents/INDEX.md` and `documents/CURRENT.md`.

Current source and documented HEAD: `f63d9c990d0ccf47ff2a50d3f25b8c34499985f8`; branch `main`; 20 tracked dirty items preserved. The original `main` history still contains the exposed key; no push or force-push has been performed.

Current security status: `FORMAL_SECURITY_AUDIT=PASS_LOCAL`; evidence `D:\projects\Autodesk\Add-in\ExpertExportReleaseArtifacts\ExpertExport-FinalSecurityAudit-20261230_051411\Summary.txt`. Historical `DRAFT_NOT_PASS` records do not override this result.

Final rebuilt release artifacts are verified at `D:\projects\Autodesk\Add-in\ExpertExportReleaseArtifacts\ExpertExport-FinalReleaseArtifacts-20261230_002706`. ZIP SHA256 `A2F6B5EECE123F5CFE8FF75C47CD2F0AA50CB81D0CCFBB492607C3F087F569F4`; EXE SHA256 `749D3CA39F7DAFF85833D6A897B5ED408B57A2529190C55737FB0314873AD2CF`; MSI SHA256 `CC5CA105702513303F81D43B0C2A60C0C404D110C56512B07458C5DDD702C515`; SBOM SHA256 `CF7714D75018705539FA70E7C2244EA34F52EFE8C70FA4ADF23301830F11E56F`.

Inventor 2027 full export runtime, EXE upgrade lifecycle and MSI upgrade lifecycle are PASS. AnonymousUsageStats runtime/privacy is PASS as a separate R8 gate. Vault is `WAIVED_BY_USER_NOT_AVAILABLE`, not a runtime PASS.

The original rotated ZIP remains missing and was not recreated. The rebuilt ZIP is a new artifact. Production signing, VirusTotal, SmartScreen, legal/Marketplace approval, old-key revocation, local `v0.8.16` tag and final release approval remain open. `RELEASE_STATE=NOT_PUBLISHED`; `OPEN_GATE_COUNT=8`.

The untracked development signing PFX was relocated to `C:\Users\iddj2\AppData\Local\ExpertExport\Signing\ExpertExport-Signing.pfx`; source absent; hash `587602C5D99FFFD8AE4CA639F7D35E5A925D39DEF099B3C621DB6A5BA1AC2A23`; ACL restricted to user and SYSTEM.

No push, tag, release, production deploy or network-delivery change has been performed.
# Expert Export v0.8.10 - UI Identity and Evidence Hardening

- **Date**: 2026-12-22
- **Commit**: `184f4f81e2440b97a1e48cd47f5720ec56d05746`
- **Release boundary**: post-release source changes only; the published `v0.8.10` tag, release and assets remain unchanged.

## Implemented

1. **Help/About identity**
   - About shows the exact assembly version and a runtime support boundary.
   - Help shows `Version 0.8.10` and the same runtime support boundary.
   - Copy Info includes the runtime support summary.
   - Boundary text: runtime verified only for Inventor 2027 on Windows 11; Inventor 2022-2026 are build targets only; Windows 10 and Apprentice are not runtime-verified.

2. **Activation build identity**
   - `IncludeSourceRevisionInInformationalVersion` is enabled.
   - Activation log writes `SourceCommit` and `DeployedMainAddInSha256`.
   - Hash computation is exception-safe and never prevents activation.

3. **Stable MSI evidence**
   - Lifecycle evidence remains in `D:\www` and is mirrored to `artifacts/msi-test/<testId>/lifecycle-<timestamp>`.
   - The mirrored `Summary.json` is hash-verified.
   - Lifecycle now includes `REPO_EVIDENCE_COPY`, for 36 total checks.

## Verification

- Clean Release build, all TFMs: **PASS, 0 warnings / 0 errors**.
- Publish matrix net48/net8.0-windows/net10.0-windows: **PASS**.
- Engine tests: **548/548 PASS**.
- UI tests: **61/61 PASS**.
- STA UI smoke: **PASS**; About and Help displayed the expected version/support text.
- Inventor 2027 activation smoke: **PASS**.
- MSI lifecycle: **PASS, 36/36**.
- CI static and PowerShell policy validation: **PASS**.

## Inventor 2027 activation evidence

- Evidence: `D:\www\ExpertExport-ActivationIdentity-20261222_162300`
- Source commit: `184f4f81e2440b97a1e48cd47f5720ec56d05746`
- Deployed MainAddIn DLL SHA256: `2AD2FDCBE4CEEAB84756B22D749299AF59982DE5917E3B7921DC821F201C6D95`
- Log line: `BuildIdentity: SourceCommit=184f4f81e2440b97a1e48cd47f5720ec56d05746; DeployedMainAddInSha256=2AD2FDCBE4CEEAB84756B22D749299AF59982DE5917E3B7921DC821F201C6D95`
- Production deployment was restored after the smoke to SHA256 `8B563FFE2F7442DEC74BA7FE08FAD946F134F248E40024B21FB7D8A6F7F5E1DB`.

## Final MSI lifecycle evidence

- Test ID: `1e5c6aa464354d1fb966408334f54054`
- ProductCode: `{1D707670-3773-4D47-B329-EA866CFBAD35}`
- UpgradeCode: `{DA8470E5-EEF5-45CF-9F7A-08DBF590CFEB}`
- MSI SHA256: `D00648ACDE78BCA6C4B1815F3494FF9D15507A23D092F9CB50139FCA10755F6B`
- Result: **PASS, 36/36**
- Registry view: **Registry64**
- Temporary evidence: `D:\www\ExpertExport-MsiLifecycle-0.8.10-20261222_162151`
- Stable repository evidence: `artifacts/msi-test/1e5c6aa464354d1fb966408334f54054/lifecycle-20261222_162151`
- Summary hash matched between temporary and repository copies.

## Boundaries

- Runtime claims remain limited to Inventor 2027 / Windows 11.
- Inventor 2022-2026, Windows 10 and Apprentice are not runtime-verified.
- Production signing is not claimed; installer tests use the development self-signed certificate.
- No new tag or GitHub release was created.

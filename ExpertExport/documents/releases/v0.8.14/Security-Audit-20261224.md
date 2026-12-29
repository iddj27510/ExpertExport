# Expert Export v0.8.14 — Security Audit

Date: 2026-12-24
Result: **PASS_LOCAL**
HEAD: `54bfe5faee9e0a895a7a078a168a2a38bb39d58c`
Evidence: `D:\www\ExpertExport-v0.8.14-SecurityAudit-20261224_082537`

## Completed checks

- CI static validation: PASS.
- CI security validation: PASS, 0 warnings.
- CycloneDX 1.5 SBOM: PASS, 36 components.
- Secret filename scan: PASS.
- High-confidence tracked-file secret scan: PASS, 0 hits.
- Generic secret assignment scan: PASS, 0 hits.
- High-confidence 500-commit history scan: PASS, 0 hits after excluding scanner regex definitions.
- Release ZIP forbidden DLL/PDB check: PASS, 0 entries.
- Inno Setup interop/PDB exclusion: PASS.
- MSI interop/PDB exclusion: PASS.
- No EXE in payload: PASS.
- Dynamic DLL load API check: PASS, 0 hits.
- System DLL P/Invoke allowlist: PASS, 25 expected imports, 0 unexpected.
- No hardcoded user paths in installer: PASS.
- Artifact inventory and SHA256: PASS.
- EXE/MSI signature matrix: signer present.

## Signing

- Signer: `CN=Expert Export Development (Self-Signed)`
- Thumbprint: `67DCDE1885A7EB64420A49D63ACABF3A342C9007`
- Status: `UnknownError` because the development root is not trusted.
- Production signing remains open.

## Open gates

- Production signing.
- VirusTotal submission and report review.
- SmartScreen reputation evidence on clean Windows 10/11.
- Gitleaks was not installed; built-in tracked and 500-commit history scans were used.

## Publication

- GitHub release: https://github.com/iddj27510/Expert-Export/releases/tag/v0.8.14
- Security asset upload: PASS for SBOM, Security-Audit-Report, Artifact-Inventory, Dll-Hijack-Inventory, Signature-Matrix and SmartScreen-Plan.
- Upload report: `D:\www\ExpertExport-V0814-Security-Upload-20261224_082625.txt`.

## Important limitation

`PASS_LOCAL` is not a production security approval. It records successful local checks only and does not close production signing, VirusTotal or SmartScreen reputation gates.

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

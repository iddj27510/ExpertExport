# Expert Export v0.7.0 Release Candidate

Updated: 2026-12-16
Candidate tag: `v0.7.0-rc.1` (not created yet)
Source version: `0.7.0`
Previous published release: `v0.6.0` (immutable)

## Scope

- Quick Export ribbon command using saved Expert Export settings.
- Basic / Standard / Advanced workspace organization.
- Quick Export settings summary card.
- Documentation and operational script reorganization.
- Optional AI Copilot design baseline only; no AI runtime dependency is included.

## Runtime evidence required before final tag

- Inventor 2027 / Windows 11 DXF and STEP export.
- Quick Export with saved settings.
- Basic / Standard / Advanced visibility.
- Settings restore after runtime testing.
- Installer build and lifecycle smoke.
- Documentation, security and version consistency gates.

## Known release boundaries

- Inventor 2022–2026 and Windows 10 are not runtime-verified for this candidate.
- Pro runtime requires a valid Pro licence and is not simulated.
- Installers are unsigned unless production signing is separately approved.
- AI is not included in the runtime; only the optional design documentation is added.
- No Autodesk Marketplace submission is authorized by this candidate.

## Status

```text
V1_RELEASE_READY=FALSE
```

## Release project version correction

The release/deploy project `InventorExport.MainAddIn.csproj` is now versioned explicitly as 0.7.0 and included in `Assert-ExpertExportVersionConsistency`. This prevents the release DLL from silently falling back to the SDK default 1.0.0.

## Manifest assembly correction

All root and per-year Inventor manifests now reference `InventorExport.MainAddIn.dll`, matching the release assembly. The version consistency gate validates all seven manifests, and the release project copies the root manifest into publish output.

## Installer lifecycle and GitHub RC release

- Installer lifecycle: PASS (MSI upgrade/repair/uninstall, EXE fresh install/reinstall/uninstall).
- Settings preservation and original-state restore: PASS.
- EXE SHA256: 338C9D8F8D5361C16BA71138B4AB28D832BD7A0BD2FA777CAC6801824C599CF0
- MSI SHA256: 00BF61B00CADC120FB84CE2C9BAB9F06B2573346D9D17376947510475FA0C7E5
- GitHub pre-release tag: v0.7.0-rc.1
- Final v0.7.0 tag remains pending.

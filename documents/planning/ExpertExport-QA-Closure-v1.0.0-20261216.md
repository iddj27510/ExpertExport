# Expert Export — v1.0.0 QA Closure Evidence

Date: 2026-12-16
Source HEAD: `7a46c7f0d067eecac2b2eac8957dfb73b8d8b39b`
Product version under test: `0.7.0-rc.1` (source version 0.7.0)
Release readiness: **FALSE**

## Verified

- Build: **0 warnings / 0 errors**
- Automated tests: **297/297 PASS**
- CI static/security: **PASS**
- Documentation gate: executed after commit by the closure script; see final script result
- Inventor 2027 License UI smoke: **10/10 PASS**
- Autodesk bundle runtime: **PASS**
- MSI upgrade/repair/uninstall: **PASS**
- EXE fresh install/reinstall/uninstall: **PASS**
- Settings and deployment restore: **PASS**
- Worktree after verification: **clean**

## Verified artifact hashes

- Historical bundle ZIP (pre-licensing-change): `0166823459E464AC0045BC70C667600D7287C7CEE70DCFEB962D20CEAC657F0C`
- MSI: `021AC5B9DF1063B047D148106FF20F9F07A75DB2162924114573C4EA9C8E0F17`
- EXE: `C8949224D86B829047951F70B350F9B97584F08D4275624D4475C54B6299C965`
- Release ZIP: `C4D8D1316FFE7588A76C7ED4A1A9C8AF74E5694676E5E2685C3D7BF68D9CF09A`

## Truth boundaries

- Autodesk App ID is **not configured**.
- No live Autodesk entitlement call was performed.
- No Pro subscription was purchased through Autodesk.
- MSI and EXE are **not signed**.
- No tag, GitHub release or Autodesk submission was created.

## Remaining release blockers

- Clean VM runtime verification for Inventor 2022–2026 and Windows 10.
- Manual VM-01..VM-18 sign-off.
- DPI 150%/200%, High Contrast and screen-reader sign-off.
- Real Autodesk App ID and live entitlement verification with a valid subscription.
- Production code-signing decision/certificate.
- Legal approval and explicit authorization before Autodesk submission.

## Evidence folders

- `ExpertExport-LocalBundle-v08-20261216-093104`
- `ExpertExport-BundleRuntime-v08-20261216-093120`
- `ExpertExport-LocalInstaller-v08-20261216-093344`
- `ExpertExport-InstallerLifecycle-v08-20261216-093452`
- `ExpertExport-License-UI-Runtime-v08-20261216-092603`


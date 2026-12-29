## v0.8.13 closure addendum — 2026-12-23

- v0.8.13 was published as a GitHub prerelease after the final build, test, Inventor 2027 runtime, installer and package gates passed.
- Release tag and published assets remain immutable.
- Telemetry network delivery remains disabled pending legal and receiver approvals.
- No new tag, release or installer publication is currently authorized.

## v0.8.8 closure addendum — 2026-12-19

- Unsigned v0.8.8 was published after the final quality, installer and Inventor 2027 runtime gates passed.
- Installer previous-version cleanup guard: 55/55 contract and 12/12 lifecycle PASS.
- Inventor 2022-2026 runtime matrix: NOT RUN — explicitly waived for this release cycle.
- Production signing and Autodesk submission remain open for V1.
- The original 2026-12-17 checklist below is preserved as historical process evidence.

# Expert Export — Phase 7 Release Checklist

Updated: 2026-12-23
Current source version: v0.8.13 published prerelease
Release state: v0.8.13 published; any next release requires a new version, fresh gates and explicit approval.

## Mandatory gates

- [ ] Phase 6 source verification `Summary.json` result is PASS.
- [ ] Phase 6 Inventor runtime verification `Summary.json` result is PASS.
- [ ] Manual sign-off file result is PASS, every required check is true, and any `notApplicable` entry has a documented reason.
- [ ] Offline export is verified with the network disabled.
- [ ] Installer fresh install, upgrade, repair, reinstall, uninstall and settings preservation are verified.
- [ ] DPI 150%/200%, High Contrast and screen-reader sign-off are complete.
- [ ] Inventor 2022–2026 and Windows 10 evidence exists if those targets remain claimed.
- [ ] Production signing is complete or explicitly marked not applicable because the free release is unsigned and no paid certificate is purchased; publisher/legal approval is complete.
- [ ] Source version is bumped to a version that does not already have a tag or release.
- [ ] Git worktree is clean and the release commit is recorded.
- [ ] ZIP, EXE, MSI, SHA256SUMS, EXPECTED.json and Release-Notes assets exist.
- [ ] Every SHA256 entry matches the actual asset.
- [ ] CI static, security, workflow YAML and documentation checks pass.
- [ ] No existing tag, release or asset will be modified.
- [ ] User explicitly approves tag creation and release publication.

## Release gate command

```powershell
D:\Projects\Autodesk\Add-in\ExpertExport\scripts\archive\verification\phase7_release_gate.ps1
```

The gate is read-only with respect to Git and GitHub. It does not commit, tag, push or publish. It writes a timestamped report under `D:\www` and copies the result to the clipboard.

## Manual sign-off

Copy `documents/testing/Phase6-Manual-Signoff-Template-20261217.json` to `documents/testing/Phase6-Manual-Signoff-20261217.json`, complete every required check with real evidence, set `result` to `PASS`, and record the exact source commit and version. Unsupported compatibility targets and unpaid signing may be listed in `notApplicable` with a non-empty reason in `notApplicableReasons`.

Do not set PASS for a check that was skipped, blocked or not executed.

## Publication rule

Create a new tag and release only after the gate returns `RELEASE_GATE: PASS` and the user gives explicit approval. Never use `--clobber`, never move an existing tag, and never replace published assets.

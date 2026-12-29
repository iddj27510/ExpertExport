# Expert Export User Level Behavior Matrix


<!-- EXPERT_EXPORT_RELEASE_TRUTH_0.8.14 -->
> **Current release truth:** Expert Export 0.8.14 (`v0.8.14`) is published as a GitHub prerelease.
> Release: https://github.com/iddj27510/Expert-Export/releases/tag/v0.8.14
> Current source HEAD: `54bfe5faee9e0a895a7a078a168a2a38bb39d58c`
> Installers: `ExpertExport-Release-0.8.14.zip`, `ExpertExport-Setup-0.8.14.exe`, `ExpertExport-Setup-0.8.14.msi`
> Security audit: `PASS_LOCAL`; production signing, VirusTotal and SmartScreen remain OPEN.
<!-- END_EXERT_EXPORT_RELEASE_TRUTH_0.8.14 -->

Updated: 2026-12-23
Canonical replacement for `User-Level-Behavior-Matrix.txt`

| Area | Basic | Standard | Advanced |
|---|---|---|---|
| Mode selector | Visible | Visible | Visible |
| Quick Export settings card | Visible | Visible | Visible |
| Output folder / format / filename / collision | Visible | Visible | Visible |
| Source folder / source mode | Hidden | Visible | Visible |
| Subfolders / assemblies / Auto Collect | Hidden | Visible | Visible |
| DXF version / keep flat pattern | Hidden | Visible | Visible |
| Presets | Hidden | Visible | Visible |
| DXF layers | Hidden | Hidden | Visible |
| Output layout | Hidden | Hidden | Visible |
| Batch rename | Hidden | Hidden | Visible |
| Selection / validation / naming preview | Hidden | Visible | Visible |
| Settings import/export / scope preview | Hidden | Visible | Visible |
| Retry / pause / resume | Hidden | Visible | Visible |
| BOM CSV / JSON | Hidden | Hidden | Visible |
| Queue / Watch / Add to Queue | Hidden | Hidden | Visible |
| Local session history | Hidden | Hidden | Visible |
| Local usage suggestions | Hidden | Hidden | Visible |
| Refresh / Export / Cancel / Verify | Visible | Visible | Visible |
| Candidate grid | Visible | Visible | Visible |

## Quick Export relationship

Quick Export is not a fourth workspace level. It is a ribbon shortcut that uses the same saved Expert Export settings shown in the Quick Export settings card.

## Entitlement boundary

User level controls visibility only. It does not grant Paid entitlement. The current v0.8.14 runtime uses offline machine-bound ECDSA entitlement for Paid features; invalid, tampered or wrong-machine entitlement falls back to FREE.

## Runtime evidence

The smoke below is historical v0.8.8 evidence. Current v0.8.14 runtime evidence is recorded in `documents/releases/v0.8.14/Installer-Evidence-20261224.md` and `documents/testing/Runtime-Test-Status.txt`.

Historical Inventor 2027 smoke:

```text
BASIC VISIBLE=PASS; COUNT=10
BASIC HIDDEN=PASS; COUNT=19
STANDARD VISIBLE=PASS; COUNT=26
STANDARD HIDDEN=PASS; COUNT=10
ADVANCED VISIBLE=PASS; COUNT=24
QUICK_EXPORT_SETTINGS_SUMMARY=PASS
QUICK_EXPORT_OUTPUT=PASS; BYTES=263493
RESULT=MODE_ORGANIZATION_RUNTIME_SMOKE_PASS
```

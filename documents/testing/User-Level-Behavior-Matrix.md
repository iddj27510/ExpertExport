# Expert Export User Level Behavior Matrix

Updated: 2026-12-16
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

User level controls visibility only. It does not grant Pro entitlement. Pro commands remain protected by the existing entitlement service.

## Runtime evidence

Final Inventor 2027 smoke:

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

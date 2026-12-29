# Phase 13 System Detection Evidence — 2026-12-18

- Timestamp UTC: 2026-12-17T23:00:14.2561931Z
- Source HEAD before commit: 02617f2dc1fb11ea2a475d5450fcf5b2b1070fab
- Version: 0.8.6
- Source verification: PASS
- Unit tests: 447/447 passed; 0 failed
- Package: PASS
- MSI install: PASS
- Runtime deployment: PASS (clean manual copy of current net10.0-windows publish output)
- Inventor 2027 runtime including PDF regression: PASS
- MSI SHA256: DDB07C5EC4548F6450D8342B7A5154BC8CB74DE587B124457001CA60292C574F
- Expected/deployed MainAddIn SHA256: 0D934BCDAEFEE60C28540101D3D3EBDCB3B723041E2A9AF143A7A54347F426AC
- Runtime evidence root: D:\www\ExpertExport-Phase13-SystemDetection-20261217_235821\runtime

## Runtime detection line

```text
17.12.2026 23:59:09 +01:00 | SystemDetection: Inventor=2027; Supported=True; Vault=NOT_INSTALLED; OS=Microsoft Windows 10.0.26300; DotNet=.NET 10.0.16; MemoryAvailableGiB=3.5; Apprentice=NOT_INSTALLED
```

## Capability matrix

| Inventor | Command path | Theme/color probe | PDF translator | Optional components |
|---|---|---|---|---|
| 2022–2026 | Legacy ButtonDefinition.OnExecute | Reflection probe with safe fallback | Available when translator GUID is registered | Failure-isolated |
| 2027 | ApplicationAddInSite.CreateCommand when exposed | Reflection probe with safe fallback | Available when translator GUID is registered | Failure-isolated |

## Degradation behavior

| Missing or failing component | Behavior |
|---|---|
| Inventor SoftwareVersion metadata | Parse caption/process version; report UNKNOWN if unavailable |
| Vault Client | Report NOT_INSTALLED; no Vault SDK or network call |
| .NET registry metadata | Keep RuntimeInformation and installed-runtime directory results |
| Memory API | Report UNKNOWN; activation continues |
| Apprentice Server | Report NOT_INSTALLED or REGISTERED_BUT_UNAVAILABLE; export continues |
| Modern command API | Use legacy button events |

## Test coverage

- Inventor year parsing from display name, major version and raw version.
- Supported-version boundary at Inventor 2022.
- Modern command capability boundary at Inventor 2027.
- Vault product matching and false-positive rejection.
- .NET Framework release mapping.
- Memory GiB conversion and stable UNKNOWN log output.

## Analysis and follow-up

- Detection is local-only and adds no account, licence, telemetry or network dependency.
- The snapshot is captured once at activation and remains available through Diagnostics for the whole session.
- Inventor 2022–2026 still require separate clean-VM runtime evidence; this phase proves the adaptation logic and Inventor 2027 runtime only.
- Manual UIA, offline, DPI, High Contrast, keyboard and screen-reader checks remain separate and are not claimed here.

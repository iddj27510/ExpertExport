# Expert Export v1.0.0 External VM QA Kit

Status: **PREPARED — NOT RUN**

The v08 external VM kit packages the trusted repo subset, all target TFM payloads, fixtures, installers, the Inventor 2027 bundle and local QA evidence.

## Kit identity

- Source HEAD: `497f01f6174b24418e92fb58fd863bf5fa829d5c`
- Kit ZIP SHA256: `6365DBD0F27940F0BFB254DE780AB71A1C711164CD68313F2A4C58F23A5E83CB`
- Inventor versions targeted: 2022–2027
- Operating systems targeted: Windows 10 and Windows 11
- Current runtime evidence: Inventor 2027 only

## Required external runs

- Inventor 2022 / Windows 10
- Inventor 2023 / Windows 10
- Inventor 2024 / Windows 10
- Inventor 2025 / Windows 10 or Windows 11
- Inventor 2026 / Windows 11
- Repeat manual VM-01..VM-18 on each required configuration
- DPI 150% and 200%
- High Contrast
- Screen-reader smoke test

## Truth boundary

The kit does not invent compatibility results. `V1_RELEASE_READY` remains `FALSE` until the external evidence is collected, reviewed and aggregated.


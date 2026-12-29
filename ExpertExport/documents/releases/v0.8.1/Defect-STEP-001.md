# Expert Export v0.8.x Defect Record - STEP-001

Detected: 2026-12-17
Status: FIXED AND VERIFIED
Severity: High - STEP export was blocked for a valid Inventor part
Affected baseline: v0.8.0
Fix release: v0.8.1

## Summary

A valid `DimpleSimple_Metric.ipt` STEP export failed with `E_VERIFY_STEP` because the parser reported conflicting length-unit declarations.

## Root cause

Inventor AP214 output contained two `LENGTH_UNIT` entities:

- `#313` millimetre unit assigned to geometric representation contexts;
- `#314` centimetre unit referenced only by a derived-unit element.

The parser treated both as geometry units.

## Fix

Length-unit resolution now uses `GLOBAL_UNIT_ASSIGNED_CONTEXT` references and falls back to all `LENGTH_UNIT` declarations only when no assigned length unit exists. True conflicts between assigned geometry units still fail.

## Verification

- Build PASS.
- Unit tests 445/445 PASS.
- DXF positive, idempotency and empty-fixture controls PASS.
- STEP positive export and verification PASS.
- Apprentice fallback and Sys/About/support harness PASS.
- Installer lifecycle PASS.
- Final regression PASS.

Final MainAddIn SHA256: `A2BECD0DE01650A9893D082DCE6ACF576FFB288E5EA2073F04C29FF13E918F70`

## Additional stabilization

PowerShell automation primary commands now use approved verbs `Start`, `Stop` and `Test`. Legacy `Submit`, `Cancel` and `Verify` names remain as aliases. Module import produces no unapproved-verb warning.

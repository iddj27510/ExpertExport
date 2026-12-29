# Motor Bracket empty-fixture closure

Date: 2026-12-17

## Classification

`Motor Bracket_001.ipt` is an empty/invalid sheet-metal fixture for this test. Strongly typed Inventor 2027 diagnostics reported 0 features, 0 surface bodies and no flat pattern. The positive control reported 4 features, 1 surface body and 10 faces.

## Product change

The DXF engine now checks `SurfaceBodies.Count` before `HasFlatPattern` or `Unfold()`. Zero bodies returns `E_DXF_NO_GEOMETRY` with an actionable message and creates no DXF.

## Runtime result

- Positive control `DimpleSimple_Metric.ipt`: Succeeded; geometric sanity PASS.
- Motor Bracket: Failed as expected with `E_DXF_NO_GEOMETRY`.
- Motor Bracket DXF files: none.
- Motor Bracket `Unfold()` attempts: none.
- Add-in log: `DXF GEOMETRY PROBE | surface_bodies=0`.

## Build and deploy

- Build: 0 warnings / 0 errors.
- Tests: 443/443 PASS.
- Inventor 2027 publish/deploy: PASS.
- Deployed MainAddIn SHA256: `EF57BEBB64A252193C82EDF91E58A39C4C84449C28B83B8611B8D744E7892631`.

## Boundary

This closes the empty-fixture classification/error-handling issue only. It does not provide BRep/manufacturing validation or close external Inventor/Windows/manual accessibility release gates.
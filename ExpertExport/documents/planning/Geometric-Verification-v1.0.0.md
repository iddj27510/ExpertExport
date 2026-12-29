# Independent DXF/STEP Geometric Sanity Verification v1.0.0

Updated: 2026-12-16

## Objective

Add a local, read-only verification layer that catches malformed or degenerate geometry before an export is reported as successful. The verifier is independent of Inventor's exporter and remains part of the Free edition.

## Implemented scope

### DXF

- ASCII DXF group-code/value and section validation.
- Header `$INSUNITS` and `$MEASUREMENT` extraction.
- Entity counts for LINE, CIRCLE, ARC and LWPOLYLINE.
- Finite-coordinate checks for all supported geometry.
- Missing-coordinate and non-finite-number rejection.
- Positive CIRCLE/ARC radius checks.
- Zero-length LINE rejection.
- Minimum LWPOLYLINE vertex count and finite vertex checks.
- Bounding-box calculation from independent geometry parsing.
- Binary DXF rejection with a clear error.

### STEP AP214

- ISO 10303-21 envelope and exactly one end marker.
- AP214 `AUTOMOTIVE_DESIGN` schema validation.
- DATA/ENDSEC section validation.
- Entity statement syntax and duplicate entity-id validation.
- Forward entity-reference validation.
- Finite CARTESIAN_POINT and DIRECTION coordinate checks.
- Non-zero DIRECTION and non-zero overall bounding-box checks.
- Presence of a supported solid/surface representation.
- CLOSED_SHELL requirement for solid representations.

## Important limitations

This is geometric-sanity verification, not a full CAD-kernel BRep validator. It does not prove:

- complete topology or watertightness;
- dimensional accuracy against the Inventor source model;
- manufacturing suitability;
- compliance with a shop, regional or industry standard;
- that every DXF entity type is semantically valid;
- that every STEP application-level constraint is satisfied.

Review exported files in the target CAD/CAM workflow before production use.

## Verification gates

- Unit tests for valid, malformed, non-finite, missing-reference and degenerate inputs.
- All-target-framework release build.
- Inventor 2027 DXF runtime regression with real output.
- Inventor 2027 STEP AP214 runtime with real output.
- Re-run the full release gate set before `V1_RELEASE_READY` can become true.

## Status

Implementation, 339 unit tests, all-target release build and Inventor 2027 DXF/STEP runtime smoke are PASS. The runtime evidence includes real DXF and STEP AP214 outputs with verified sizes and SHA256 hashes. This is geometric-sanity verification, not a full CAD-kernel BRep validator. `V1_RELEASE_READY` remains FALSE until all remaining release gates are closed.

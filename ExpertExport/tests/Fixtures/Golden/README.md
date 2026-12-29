# M1.3 golden fixtures

These small deterministic outputs exercise the independent DXF, STEP, STL and PDF verifiers with a
known 10 mm dimension. They are structural/geometric fixtures, not byte-for-byte translator snapshots.

Real Inventor source fixtures for Part, Assembly, Drawing and Presentation are generated only by the
opt-in Inventor runtime tests. The repository manifest is marked `PASS_RUNTIME` only after the
runtime test passes on a supported Inventor installation and its evidence is finalized.

## Opt-in runtime golden coverage

`SupportedDocumentKindsProduceVerifiedGoldenOutputs` exports and independently verifies at least one
real Inventor fixture for every supported document kind. It uses `EXPERTEXPORT_INVENTOR_SAMPLE` for
Part and auto-discovers or accepts explicit `EXPERTEXPORT_INVENTOR_ASSEMBLY_SAMPLE`,
`EXPERTEXPORT_INVENTOR_DRAWING_SAMPLE` and `EXPERTEXPORT_INVENTOR_PRESENTATION_SAMPLE` paths.
Set `EXPERTEXPORT_GOLDEN_OUTPUT_ROOT` to retain the verified outputs and `runtime-manifest.txt` as
evidence. The finalized per-kind source fixture status is `PASS_RUNTIME`.

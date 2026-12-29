# Documentation ownership and history

Updated: 2026-12-24
Owner: ExpertExport maintainers
Status: CURRENT GOVERNANCE

## Current authority

The current release and runtime truth is maintained in:

- `documents/CURRENT.md`
- `documents/Release-Info.txt`
- `documents/ExpertExport-Status.txt`
- `documents/HANDOFF.txt`
- `documents/testing/Runtime-Test-Status.txt`
- `documents/testing/V1-Test-Acceptance-Matrix-v1.0.0.md`

Versioned release evidence under `documents/releases/` is immutable historical evidence for that release. It does not override the current documents.

## Historical areas

The following areas are non-current and are excluded from current-document scans:

- `documents/history/`
- `documents/archive/`
- `documents/testing/archive/`
- `scripts/archive/`
- `scripts/verification/archive/`

Files in those areas are retained for audit and regression evidence only. They must not be used as current operational entry points or current product claims.

## Ownership and review

- Owner: ExpertExport maintainers.
- Current operational documents carry `Owner` and `Last reviewed` metadata.
- `Current source HEAD` records the source snapshot used for the evidence. Documentation-only commits may advance HEAD; the release consistency verifier accepts the documented HEAD when it is an ancestor of current HEAD.
- Review current documents whenever version, release, installer, security, runtime or support claims change.
- Historical evidence is not rewritten to match current behavior; add a new current document or evidence record instead.

## Apprentice V1 boundary

Expert Export V1 intentionally does not load Inventor Apprentice COM. Registry/status reporting remains available, but the installed read-only probe branch is not a supported V1 runtime path. The current gate is `scripts/verification/apprentice_v1_boundary_gate.ps1`; it verifies the disabled boundary and must not be reported as installed-branch runtime PASS.

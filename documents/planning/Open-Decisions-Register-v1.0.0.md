# Expert Export v1.0.0 Open Decisions Register

Updated: 2026-12-16
Status: OPEN — this register records missing decisions without inventing answers.

| Decision | Current state | Owner / evidence needed |
|---|---|---|
| Commercial model | DECIDED — Free + Pro subscription from v1.0.0; Pro scope approved | Publisher approval 2026-12-16; implement and test before submission |
| Scheduled export | IMPLEMENTED in source | Pro runtime and final QA pending valid licence |
| Advanced batch rules and automation profiles | IMPLEMENTED in source | Pro runtime and final QA pending valid licence |
| Delivery and packaging automation | IMPLEMENTED in source | Pro runtime and final QA pending valid licence |
| Priority support workflow | IMPLEMENTED in source | Pro runtime and final support terms pending |
| Geometric DXF/STEP verification | IMPLEMENTED — independent DXF/STEP geometric-sanity verification; Inventor 2027 runtime PASS | 339/339 tests; release build 0 warnings/0 errors; evidence commit 06ae5f60b494493f38ed9d773c5d790d496b3324; not a CAD-kernel BRep or manufacturing validator |
| v1.0.0 export package | DXF/STEP exist; PDF/SVG/PNG/CSV/JSON/TXT/ZIP package incomplete | Confirm format scope and per-format validation contract |
| CLI and machine-readable automation | Not implemented | Scope, JSON schema, exit codes and security review |
| SBOM and third-party notices | Source SBOM and v1 notices PASS | Final artifact inventory/hash refresh and legal review pending |
| Support knowledge base | COMPLETE — canonical KB PASS | Keep current with final release behavior |
| Full final-source QA after licensing change | 339/339 at geometric checkpoint | Fresh full suite on final release candidate |
| Autodesk Free + Pro listing structure | Draft inquiry prepared; not sent | Publisher approval, then Autodesk written confirmation |
| Pro monthly price | TBD | Publisher decision after Autodesk confirms supported price points |
| Pro yearly price | TBD | Publisher decision after Autodesk confirms supported price points |
| Trial period | TBD | Autodesk capability confirmation, then publisher decision |
| Promotion/coupon strategy | TBD | Publisher decision |
| Tax and payout setup | TBD in Publisher Corner | Publisher account and Autodesk payout setup |
| Publisher legal identity | TBD | Publisher must provide legally correct identity before submission |
| Production Autodesk App ID | Not configured | Autodesk assignment after approved submission |
| Live entitlement verification | Not performed | Valid Autodesk store subscription and assigned App ID |
| Production code signing | No certificate purchased | Budget approval or documented unsigned acceptance decision |
| Production telemetry Worker | Client uses reserved `.invalid` placeholder | Deployment decision and isolated HTTPS test evidence |
| Inventor 2022–2026 clean VM runtime | Deferred / not verified | Clean VM access and runtime evidence |
| Windows 10 clean VM runtime | Deferred / not verified | Windows 10 VM access and runtime evidence |
| Manual VM-01..VM-18 | Deferred / not signed off | Manual execution and sign-off |
| DPI 150%/200%, High Contrast, screen-reader | Deferred / not signed off | Accessibility test evidence |
| Fresh handoff bundle | Current source-only handoff PASS | Regenerate again after final code freeze |

## Truth boundary

No item in this register is closed by documenting it. `V1_RELEASE_READY` remains FALSE until each release-blocking item has evidence.

## Handoff packaging decision — 2026-12-16

- **Decided:** the next-AI handoff is source, documentation, scripts and evidence only.
- **Excluded:** EXE, MSI, generated binaries, build folders, private keys and test licences.
- **Reason:** the next AI must continue from reproducible source and must not mistake historical installers for current release artifacts.
- **Release impact:** this does not close signing, installer or submission gates.

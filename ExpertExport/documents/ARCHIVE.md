# Historical Documents and Scripts

Updated: 2026-12-31

Timestamped documents and scripts are historical evidence, not current instructions.

- `documents/archive/` - archived documents, preserving their original relative folders.
- `scripts/archive/` - archived PowerShell utilities and test drivers.
- `documents/releases/` - immutable published-release evidence; never rewritten.
- `documents/history/` - superseded product, licensing, telemetry and documentation snapshots.

Current entry points are listed in `documents/INDEX.md` and `documents/CURRENT.md`.

## Current release and product state

- Latest published release: **v0.10.0** in `iddj27510/Expert-Export`; release commit `7f7be1b3a019054bf3c0a8e59497c9560f000975`; source commit `7f09c64c89094c6c93f24245f78d4c0f1ac228da`; branch `fix/v0.10.0-ui-quick-export`; tag `v0.10.0`.
- Release URL: https://github.com/iddj27510/Expert-Export/releases/tag/v0.10.0
- Published MSI: `ExpertExport-Setup-0.10.0.msi`; `20890929` bytes; SHA256 `8A50ED08588B0AF7CD899B96B920CCE12C084363798076B594B542B11B67029E`; signature `NotSigned`.
- Release readiness: `RELEASE_COMPLETE`; `INSTALL=NOT_PERFORMED`; Inventor 2027 UI/PDF runtime **PASS**.
- The earlier source-only v0.10.0 record in `iddj27510/ExpertExport` at source commit `7f09c64c89094c6c93f24245f78d4c0f1ac228da` remains historical evidence and is superseded for latest-release identity by the published MSI release.
- Current target: **v0.11.0 Pro subscription licensing release candidate**, `NOT_PUBLISHED`.
- Commercial model: **Free 0 USD**; **Pro 3 USD/month or 20 USD/year**; no lifetime Pro purchase; legacy V1 perpetual licences remain valid.
- Licensing: `EE2` subscription entitlements with Paddle merchant-of-record billing and Cloudflare Worker/D1 backend; production deployment PENDING.
- Verification: Linux Core/UI builds PASS; licensing Engine 91/91 PASS; licensing Worker 7/7 PASS; full Engine 1096 passed + 7 known Linux path/culture failures.
- Open release gates: Windows/WPF licensing tests, Inventor subscription runtime, Paddle sandbox E2E, production signing-key custody, production licensing deployment, legal/privacy/Marketplace review, installer smoke, MSI lifecycle and release execution.
- `PRODUCTION_READINESS=FAIL_OPEN_GATES`.

## Current telemetry state

- Canonical record: `documents/Telemetry-SchemaV4-Current-20261231.md`.
- Schema **4**; 60 feature counters; 24 option counters; 23 closed option/value allowlists.
- Windows build/tests, Inventor 2027 runtime and temporary Cloudflare D1 receiver PASS; schema-v4 is included in published v0.10.0.
- `PRODUCTION_TELEMETRY_NETWORK=DISABLED`; `TELEMETRY_CUSTOM_DOMAIN=NOT_CONFIGURED`; `TELEMETRY_WORKER_ROUTE_DEPLOYMENT=NONE`.
- Final privacy notice, relevant-market legal basis and production endpoint decision remain PENDING.

## Historical telemetry pointers

- `documents/Telemetry-Cloudflare-Current-20261230.md` is a historical schema-v2/schema-v3 engineering record, superseded for current schema state by the schema-v4 record.
- `documents/Telemetry-InventorRuntimeV3-Evidence-20261230.md` is historical V3 runtime evidence, not current schema-v4 authority.
- Earlier R8 UI, v0.8.16 and pre-v0.10.0 release records remain immutable historical evidence.

No archived or published-release evidence is rewritten by this pointer.

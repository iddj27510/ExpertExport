# Historical Telemetry Inventor runtime V3 evidence

> **Historical evidence only.** This V3 runtime record is superseded for current schema state by `documents/Telemetry-SchemaV4-Current-20261231.md`. Schema-v4 is included in published v0.10.0 at release commit `7f7be1b3a019054bf3c0a8e59497c9560f000975` with source commit `7f09c64c89094c6c93f24245f78d4c0f1ac228da` (https://github.com/iddj27510/Expert-Export/releases/tag/v0.10.0); `RELEASE_COMPLETE`; `INSTALL=NOT_PERFORMED`; the current target is unpublished v0.11.0 Pro subscription licensing. Production telemetry network remains `DISABLED`; custom domain `NOT_CONFIGURED`; Worker route deployment `NONE`.

- Timestamp: 2026-12-30T22:41:22Z
- Evidence written: 2026-12-30T22:46:23Z
- Result: PASS
- Schema version: 3
- Model: EssentialAnonymous default for new users; existing Off preserved; DetailedOptIn manual
- Branch: feat/telemetry-essential-anonymous-20261230_230832
- HEAD: 34b68df7917b28ab9851631cde798dc835ea8f1e
- Target framework: net10.0-windows
- Runtime source SHA256: BA037F69C972C6B0217BACAED906BF4B4E37580D1D5B9C0FE7B5155FCFC23F3A
- Runtime script SHA256: 522AA157A259932349D97B859C2B90DEF7FE73E6437D2D12A8B30FC5ABAB4988
- Deployed test MainAddIn SHA256: CAA99F8368871682ADDCB2735A3C4F1E765CF43D40986B622BC4B084DD3BB6C3
- Evidence directory: D:\projects\Autodesk\Add-in\ExpertExport\artifacts\telemetry-runtime\20261230_234122
- Backup directory: D:\projects\Autodesk\Add-in\ExpertExport\artifacts\telemetry-runtime-backups\ExpertExport-TelemetryRuntimeV3-Backup-20261230_234122
- Final log SHA256: 56C377B47957A0EBD174A084DB9FA04038FA791992E92F0A67818E321F499AF8

## Passed markers

- NEW_INSTALL_DEFAULT=PASS
- AUTO_STARTUP_COLLECTION=PASS
- STARTUP_PERSISTENCE_RESTART=PASS
- EXISTING_OFF_PRESERVED=PASS
- ESSENTIAL_ANONYMOUS=PASS
- DURABLE_OFFLINE_STATE=PASS
- RESTART_RECOVERY=PASS
- DETAILED_OPT_IN=PASS
- OFF_CLEARS_STATE=PASS
- PRIVACY_NOTICE=PASS
- ANONYMOUS_PAYLOAD=PASS
- RUNTIME_MATRIX=PASS
- RESTORATION=PASS
- INVENTOR_CLOSED=PASS

## Safety and release state

- NETWORK_DELIVERY=DISABLED
- WORKER_ROUTE=NONE
- PRODUCTION_ENDPOINT=NOT_CONFIGURED
- Release state at that snapshot: NOT_PUBLISHED
- TELEMETRY_CODE_IN_CURRENT_UI_COMMIT=NO
- No production endpoint was configured.
- No Worker route was deployed.
- No telemetry commit, push, tag, signing or Marketplace publication was performed.
- The runtime harness used controlled force stop between scenarios only after CloseMainWindow left the Inventor process alive. Force stop was explicitly approved and limited to Inventor processes started by the test after a preflight confirming no Inventor was already running.
- Original plugin restoration completed with MainAddIn SHA256 `0BCA3F814F04B5C5185957A0F04487DE0EE8E83D159ED83B5A52FF8B20742A3D`.

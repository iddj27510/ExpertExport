## v0.10.1 - 2027-01-01 - Unreleased candidate

### Added
- Production anonymous aggregate telemetry transport to the free Cloudflare Worker/D1 endpoint https://expert-export-telemetry.iddj27510.workers.dev/v1/batches.
- Startup delivery, durable local aggregation, restart recovery, idempotency keys, Off-state clearing and allowlisted option-value counts are active.

### Fixed
- Quick Export is now available in Inventor ZeroDoc and Presentation contexts.
- Quick Export and Settings were verified together in the Expert Export ribbon while no document is open.
- Renamed the ZeroDoc settings command to Quick Settings, added a dedicated icon and updated the main window version display to 0.10.1.
- Restored the Expert Export ribbon button and added Quick Settings as a separate command with its own icon.
- Renamed the ZeroDoc settings command to Quick Settings and added a dedicated icon.

### Verified
- Inventor 2027 ZeroDoc UI: Quick Export and Settings found, enabled and onscreen.
- Real Inventor startup telemetry reached D1: events +1, starts +1.
- Disabled telemetry sent nothing and cleared local aggregate state.
- Restart recovery delivered nine persisted feature events plus startup.
- Duplicate idempotency key returned HTTP 204 twice and produced exactly one D1 write.
- Export plus option-value transport reached D1 with option-value delta +9.

### Release gates
- Commit, push, tag, GitHub release and MSI installer remain pending explicit approval.

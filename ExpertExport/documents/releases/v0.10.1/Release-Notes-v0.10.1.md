# Expert Export v0.10.1 - Release candidate

Status: **PREPARED / NOT_PUBLISHED**

## Changes
- Activated production anonymous aggregate telemetry transport to Cloudflare Worker/D1 on the free workers.dev endpoint.
- Fixed Quick Export visibility in Inventor ZeroDoc and Presentation contexts.
- Verified Quick Export and Settings together in ZeroDoc mode.

## Runtime evidence
- Real Inventor startup send to D1: PASS.
- Disabled telemetry no-send and local-state clear: PASS.
- Restart recovery: PASS.
- Idempotency duplicate suppression: PASS.
- Export and allowlisted option-value transport: PASS.

## Pending gates
- Explicit approval for commit, push, tag, GitHub release and MSI installer.
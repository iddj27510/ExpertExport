# Expert Export v0.10.0

## Highlights

- Schema-v4 aggregate telemetry with 60 feature counters, 24 option counters and 23 closed option/value allowlists.
- Inventor 2027 runtime verification: six allowlisted option values persist across restart (6 -> 6).
- Temporary Cloudflare D1 receiver verification: HTTP 204 / 204, D1 totals 10 / 2 / 1, idempotency and synthetic cleanup PASS.
- Documentation consistency: canonical schema-v4 evidence recorded; previous schema-v2/schema-v3 current blocks retained as historical.

## Privacy and release boundaries

- Production telemetry network remains DISABLED.
- Custom domain remains NOT_CONFIGURED.
- This is a source-only release; no installer assets are attached.
- Inventor 2022-2026 and Vault Client Basic runtime remain PENDING_NOT_RUN.

## Verification

- Windows build/tests: Engine 1089/1089; UI 195 passed / 7 skipped / 0 failed; Worker tests 28/28.
- Inventor 2027 schema-v4 runtime: PASS at 2026-12-31T03:47:51Z.
- Temporary Cloudflare D1 receiver: PASS at 2026-12-31T03:55:18Z.
- Documentation verification: PASS at 2026-12-31T04:17:16Z.
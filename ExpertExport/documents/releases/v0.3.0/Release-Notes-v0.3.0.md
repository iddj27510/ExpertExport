# Expert Export v0.3.0

## Highlights
- Telemetry is now OFF by default and requires explicit opt-in.
- Optional usage counters record Collect, Export, Verify and Summary workflows without paths or document content.
- Production telemetry upload remains disabled.
- Runtime automation now deploys the current build and verifies SHA256 hashes before testing.

## Verification
- Inventor 2027 runtime: PASS 20/20.
- Inventor 2022-2026 runtime: NOT VERIFIED.
- Installer signing: NOT DONE.

## Privacy
- Local telemetry is created only after opt-in.
- No file names, document names, model content, user identifiers or machine identifiers are collected.
- Support logs remain local and are shared only by the user.
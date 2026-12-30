# Expert Export - Project Rules

Updated: 2026-12-28T21:32:55Z

## Current baseline

- Current source and documented HEAD: `bcc24b4dbb12cd35356d93a76a664740bd3ad946`.
- Current branch: `docs/sync-dirty-markers-20261228_193408`.
- Worktree: DIRTY; 30 tracked dirty files; 4 untracked files; 34 total.
- Build/tests: PASS_DIRTY_WORKTREE. Clean HEAD build/test: PENDING_CLEAN_HEAD.
- Inventor 2027 full export runtime: PASS_DIRTY_WORKTREE. Clean HEAD Inventor runtime: NOT_RUN.
- Inventor 2022-2026: IMPLEMENTED_NOT_RUNTIME_VERIFIED. Windows 10: OUT_OF_TARGET. Vault: PENDING.
- `SECURITY_AUDIT=DRAFT_NOT_PASS`; `PRODUCTION_READINESS=FAIL`; `RELEASE_CONSISTENCY=FAIL_OPEN_GATES`.
- v0.8.16 publication: PENDING. Latest published release: v0.8.15 GitHub prerelease, historical.

## Rules

1. FREE runtime is unlimited, offline, local-first and account-free.
2. No mandatory telemetry, cloud backend, paid SDK or paid API. Offline machine-bound licence activation is allowed for Paid features.
3. Paid capabilities are offline-entitlement gated and must not introduce a cloud licensing dependency.
4. Existing v0.8.5 through v0.8.16 tags, releases and published assets are immutable. New publication requires a new version, explicit approval and fresh gates.
5. Inventor 2027 full export runtime is PASS on the dirty worktree only. Clean HEAD runtime is NOT_RUN.
6. Inventor 2022-2026 are implemented build targets, not runtime-verified hosts. Do not claim runtime support without per-version evidence.
7. Windows 10 is OUT_OF_TARGET. Windows 11 Home x64 is the primary OS target.
8. Vault Client Basic is a supported detection target. Vault integration runtime remains PENDING and core export does not require Vault.
9. Production signing remains BLOCKED. Never describe current EXE/MSI or future unsigned packages as production-signed.
10. Evidence truth is mandatory: never invent, infer or promote a skipped, unavailable or failed gate to PASS.
11. Build PASS is not runtime PASS. Dirty-worktree PASS is not clean-HEAD PASS.
12. User-facing PowerShell runners must be UTF-8 with BOM, use pwsh, avoid Read-Host/pause/.cmd/append redirection, use try/catch/finally, write timestamped evidence and copy final reports to the clipboard.
13. Source and documentation are English; user-facing communication is Serbian Ekavian Latin.
14. Keep generated output out of source control and out of lean handover packages.
15. Preserve `lib/` interop assemblies required by build and publish scripts; never deploy Autodesk interop or `stdole` as application payload.
16. Do not clean, reset, stash or discard the current dirty worktree. Use a separate temporary clone for clean HEAD build/test.
17. Run Windows Steps 1-3 in order: SecretsScan, SBOM/hash evidence, clean HEAD build/test. Stop on the first non-PASS.
18. SEC-13 original before-backup audit is PASS; custody evidence, recovery test and rotation policy remain PENDING.
19. Publisher legal patch is APPLIED but not committed, pushed or published.
20. Commit, push, tag, release, deploy, installer, AppBundle, signing, private-key export and Marketplace submission are separate operations and require separate explicit approval.
21. Do not commit, push, tag or publish a new release before fresh gates pass and the final Inventor 2027 clean HEAD gate is approved and PASS.
22. Post-release documentation sync must not move an existing tag or replace release assets.
23. Telemetry network delivery remains DISABLED until legal and receiver approvals are recorded. Telemetry is aggregate-only; raw clickstream, identifiers, paths, document data, per-event timestamps and option combinations are forbidden.
24. The Phase 15 ribbon verifier listed in `changed-files.json` is already included in HEAD; Phase 15 ribbon runtime is PENDING.

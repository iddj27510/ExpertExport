# Expert Export Telemetry Schema v4: Current Engineering and Evidence Record

**Last updated:** 2026-12-31T03:57:50Z
**Latest product evidence:** 2026-12-31T03:55:18Z
**Status:** REBUILT_CANDIDATE_APPLIED | WINDOWS_BUILD_AND_TESTS_PASS_WITH_ACCEPTED_FORMAT_DEBT | INVENTOR_2027_RUNTIME_PASS | CLOUDFLARE_D1_RECEIVER_PASS | PRODUCTION_NETWORK_DISABLED
**Production client network delivery:** DISABLED
**Custom domain:** NOT_CONFIGURED
**Release state:** NOT_PUBLISHED
**Legal status:** PUBLISHER_SELF_ASSESSMENT_ACCEPTED_RISK | EXTERNAL_ATTORNEY_REVIEW=NOT_PERFORMED | FINAL_PRIVACY_NOTICE=PENDING | RELEVANT_MARKET_LEGAL_BASIS=PENDING

This is the canonical current record for the schema-v4 telemetry worktree and the temporary Cloudflare Worker/D1 receiver. It supersedes the schema-v2/schema-v3 current-state claims in `documents/Telemetry-Cloudflare-Current-20261230.md`, which remains a historical engineering record.

## 1. Scope and provenance

The original schema-v4 artifacts were not found in the repository, handover bundle or local artifact search. A replacement candidate was reconstructed, reviewed, applied and tested. It is explicitly identified as:

`SCHEMA_V4_ARTIFACT_SET=REBUILT_CANDIDATE`

The candidate is not an original recovered artifact. It is a new implementation with new hashes and must not be described as a byte-identical recovery.

Current source boundary:

- Git root: `D:\projects\Autodesk\Add-in`
- Project root: `D:\projects\Autodesk\Add-in\ExpertExport`
- Branch: `feat/r8-ui-refresh-20261231_002414`
- Base HEAD: `60f3c229cc2667a4d5225799062c44620c3f4ea3`
- Schema-v4 source state: `APPLIED_DIRTY_WORKTREE_ONLY`
- Schema-v4 commit: `NOT_PERFORMED`
- Schema-v4 push: `NOT_PERFORMED`
- Existing dirty worktree content: preserved

The UI-only commit at `60f3c229cc2667a4d5225799062c44620c3f4ea3` does not contain the schema-v4 changes.

## 2. Applied artifacts

### 2.1 Rebuilt schema-v4 candidate

- Patch: `ExpertExport-Telemetry-SchemaV4-OptionValues-Rebuilt-20261231_003356.patch`
- Patch SHA256: `C0A19A0A8FDF4C8A742AADC9924E2A3ACAFEE20EA56216823E644CC74D814095`
- Files ZIP SHA256: `43966B49E8235323DD6458D6DAE6C4A581188E4E818FB93BD99912AE3E4B3A17`
- Apply result: `PASS`
- Apply stat: `20 files changed, 464 insertions(+), 58 deletions(-)`
- Apply backup: `D:\www\ExpertExport-SchemaV4-ApplyBackup-20261231_013804`

### 2.2 net48 compatibility fix

The first Windows build exposed a `System.Runtime.CompilerServices.IsExternalInit` dependency caused by a C# `record`. The value object was changed to a sealed class with explicit constructor, read-only properties, ordinal equality, hash code and equality operators.

- Patch: `ExpertExport-Telemetry-SchemaV4-Net48-Compat-20261231_004253.patch`
- Patch SHA256: `2320256E4B7E9534E586D4A5F4C75E8E15FEE8A256549295A54B399CB817CE46`
- Apply result: `PASS`
- `TelemetryOptionValue.cs` SHA256: `B6F3BA3C95504B86E692026A043D11C14215D4CAB06D4A97765C45F1300FC15A`
- Apply backup: `D:\www\ExpertExport-SchemaV4-Net48Fix-ApplyBackup-20261231_004628`

### 2.3 Restart persistence fix

The first Inventor 2027 runtime matrix found that `AddInRuntime.Dispose()` called `_telemetry.Clear()`, so option-value counts did not survive restart. The call was removed.

- Patch: `ExpertExport-Telemetry-SchemaV4-RestartPersistence-20261231_034141.patch`
- Patch SHA256: `E44D8C5B306D871459A1C5E8027C26429CC5C872E5311BA74DFF5A960D5A8D7C`
- Apply result: `PASS`
- `AddInRuntime.cs` SHA256: `E5BFFD4CDD4ED89762C78C50C14BA3D24A7611C6F807A73EECE4B311401011D9`
- Apply backup: `D:\www\ExpertExport-SchemaV4-RestartPersistenceFix-ApplyBackup-20261231_034359`

## 3. Schema-v4 behavior

Schema version 4 extends the existing aggregate model with `usage.optionValueCounts`.

Root fields:

- `schemaVersion = 4`
- `level`
- `eventCount`
- `environment`
- `exports`
- `crashes`
- `starts`
- `usage`
- optional `errorCategoryCounts` for Detailed opt-in

Schema-v4 usage fields:

- `usage.featureCounts`
- `usage.optionCounts`
- `usage.optionValueCounts`

Event total:

`eventCount = exports.count + crashes.count + starts.count + SUM(featureCounts) + SUM(optionCounts) + SUM(optionValueCounts)`

The closed allowlists remain:

- 60 feature counters;
- 24 option counters;
- 23 options with allowlisted value sets;
- no free-form option values;
- no raw clickstream or action order;
- no per-user or per-session option combinations.

The option/value key format is `Option=Value`. Both client and Worker validate the key against the same closed allowlist. Only aggregate counts are stored.

Legacy schema versions 1, 2 and 3 remain readable and accepted. They load without option-value counts.

The normal minimum transport batch remains 10 aggregate events. A startup-only schema-v3 or schema-v4 batch may be sent below 10 when it contains only startup counts.

## 4. Windows build and test evidence

Evidence timestamp: `2026-12-31T03:46:07Z`
Script: `ExpertExport-SchemaV4-Windows-Gates-20261231_003818.ps1`
Script SHA256: `F97684527DBD011995E00668AE8AA1E86D8FC7B79FBC543630C929E52A764247`

Results:

- `DOTNET_VERSION=10.0.405`
- `NODE_VERSION=v26.15.1`
- `RESTORE=PASS`
- `BUILD=PASS`
- `ENGINE_TESTS=PASS`
- `ENGINE_TEST_SUMMARY=PASSED=1089 FAILED=0 SKIPPED=0 TOTAL=1089`
- `UI_TESTS=PASS`
- `UI_TEST_SUMMARY=PASSED=195 FAILED=0 SKIPPED=7 TOTAL=202`
- `WORKER_TESTS=PASS`
- `WORKER_TEST_SUMMARY=NONE` because the Windows output parser did not produce a summary; the test command itself passed.
- `FORMAT=FAIL`

Format detail:

`FULL_SOLUTION_FORMAT=FAIL_PREEXISTING_ACCEPTED_BY_USER`

The format gate reported `IMPORTS` errors in 21 files. The user explicitly accepted this pre-existing format debt for the schema-v4 runtime gate. Unrelated dirty files were not reformatted.

Additional source-local verification before the Windows gates:

- Worker tests: `28/28 PASS`
- Focused .NET telemetry tests: `106/106 PASS`
- Fresh-baseline patch apply and byte comparison: `PASS`

Build and test PASS is not a substitute for Inventor runtime evidence.

## 5. Inventor 2027 runtime evidence

Evidence timestamp: `2026-12-31T03:47:51Z`
Script: `ExpertExport-SchemaV4-Inventor2027-Runtime-20261231_034259.ps1`
Script SHA256: `B626E3E944A920BC0E16CA66B15C18C04CC6A618240D70FD88D6C39DD4F6BF76`
Payload SHA256: `9BCB8E71ED59BBEF0773A57879EDD5C2331AD0354229387E32EC1E2D06B7D969`
Backup: `D:\www\ExpertExport-SchemaV4-RuntimeBackup-20261231_044751`

Passed markers:

- `INVENTOR_2027_RUNTIME=PASS`
- `STATE_SCHEMA_VERSION=PASS | schemaVersion=4`
- `STATE_OPTION_VALUE_COUNTS=PASS`
- `STATE_OPTION_COUNTS_COMPAT=PASS`
- `STATE_LEVEL=PASS | level=essential-anonymous`
- `STATE_PRIVACY=PASS`
- `STATE_OPTION_VALUE_KEYS_ALLOWLISTED=PASS`
- `NETWORK_DELIVERY=PASS | DISABLED`
- `RESTART_OPTION_VALUES_PERSISTED=PASS | before=6 after=6`
- `RESTART_STATE_SCHEMA_VERSION=PASS | schemaVersion=4`
- `SETTINGS_RESTORED=PASS`
- `STATE_RESTORED=PASS | created test state removed`
- `PLUGIN_RESTORED=PASS`

Runtime option-value changes:

1. `WorkspaceLevel=Advanced`
2. `CollisionMode=Skip`
3. `ExportFormat=STL`
4. `TargetLengthUnit=Foot`
5. `OutputLayout=Per assembly folder`
6. `ZipCompression=No compression`

Runtime transport: `NullTelemetryTransport`
Production telemetry network: `DISABLED`

This is an Inventor 2027 runtime PASS only. It does not prove Inventor 2022-2026 or Vault Client Basic runtime behavior.

## 6. Cloudflare D1 and receiver evidence

Evidence timestamp: `2026-12-31T03:55:18Z`
Script: `ExpertExport-SchemaV4-Cloudflare-D1-Receiver-20261231_035330.ps1`
Script SHA256: `7EC72B48B5F18CDDAC6E4A4D5E9FCE4FC63E4905A8305E45297F42B0B5E34356`

Resources:

- Worker: `expert-export-telemetry`
- D1 database: `expert-export-telemetry`
- D1 database ID: `41e3ecea-5969-4658-bc98-78b709359325`
- Temporary endpoint: `https://expert-export-telemetry.iddj27510.workers.dev/v1/batches`
- Custom domain: `NOT_CONFIGURED`

Source hashes:

- `schema.sql` SHA256: `9A802EB1B094E4DDAEA995ABEB1A71D93912DB5378C565B0C0BE56D1C69366DC`
- `worker.js` SHA256: `CD7D5F8E4E5EA81115374369FCC95110C04B252C960FB8ADA27DB9626FAF0178`

Passed markers:

- `CLOUDFLARE_AUTH=PASS`
- `D1_MIGRATION=PASS`
- `OPTION_VALUE_TABLE=PASS`
- `WORKER_DEPLOYMENT=PASS`
- `FIRST_HTTP=204`
- `DUPLICATE_HTTP=204`
- `D1_EVENT_COUNT=10`
- `D1_OPTION_VALUE_COUNT=2`
- `D1_START_COUNT=1`
- `IDEMPOTENCY=PASS`
- `SYNTHETIC_DATA_CLEANUP=PASS`
- `CUSTOM_DOMAIN=NOT_CONFIGURED`
- `CLIENT_NETWORK_DELIVERY=DISABLED`
- `PRODUCTION_TELEMETRY_NETWORK=DISABLED`
- `RESULT=PASS`

The first and duplicate schema-v4 writes both returned HTTP 204. D1 contained the expected synthetic totals after the first write, and the duplicate did not increment them. Synthetic rows were removed after verification.

Operational notes:

- The migration is additive and uses `CREATE TABLE IF NOT EXISTS`.
- `telemetry_option_values` is keyed by day, coarse versions, option name and option value.
- The existing `server/telemetry/worker.mjs` is stale and must not be used for deployment. The verified deployment used a temporary copy of `worker.js` as `worker.mjs`.
- `wrangler.toml` still contains a placeholder database ID. D1 commands must use a temporary Wrangler config containing the real database ID.
- No Cloudflare API token was written to source, scripts, documentation or chat.

## 7. Privacy boundary

Schema-v4 records counts for closed allowlisted option/value pairs. It does not record free-form or non-allowlisted option values.

The payload and local state do not contain:

- user, account, machine, installation, device, licence or session identifiers;
- IP addresses in the application payload;
- email addresses;
- file paths, file names, document names, project names or document content;
- geometry or exported-file contents;
- raw exception messages or stack traces;
- precise per-event timestamps;
- raw click sequences or action order;
- free-form text;
- per-user or per-session option combinations.

The server technically sees the source IP address for an HTTP request, but the Worker does not store it.

The Publisher does not sell telemetry data, use it for advertising or build per-user profiles.

Qualified legal review has not been performed. The final privacy notice, effective date and relevant-market legal basis remain pending. The privacy drafts were updated to describe allowlisted option-value counts accurately; they are not approved for publication.

## 8. Current release gates

Production client network delivery still requires:

1. Final privacy notice approved, published and linked from the product and Marketplace listing.
2. Relevant-market legal basis documented.
3. Production endpoint/custom domain decision recorded.
4. Inventor 2022-2026 runtime matrix completed or explicitly waived with evidence.
5. Vault Client Basic runtime completed or explicitly waived with evidence.
6. Explicit Publisher release approval.

Current state:

- `INVENTOR_2027_RUNTIME=PASS`
- `INVENTOR_2022_2026_RUNTIME=PENDING_NOT_RUN`
- `VAULT_CLIENT_BASIC_RUNTIME=PENDING_NOT_RUN`
- `CLOUDFLARE_D1_RECEIVER=PASS`
- `CUSTOM_DOMAIN=NOT_CONFIGURED`
- `PRODUCTION_TELEMETRY_NETWORK=DISABLED`
- `CLIENT_NETWORK_DELIVERY=DISABLED`
- `RELEASE_STATE=NOT_PUBLISHED`
- `SCHEMA_V4_COMMIT=NOT_PERFORMED`
- `SCHEMA_V4_PUSH=NOT_PERFORMED`
- `TAG=NOT_PERFORMED`
- `SIGNING=NOT_PERFORMED`
- `MARKETPLACE=NOT_SUBMITTED`

## 9. Evidence roots

- `D:\www\ExpertExport-SchemaV4-ApplyBackup-20261231_013804`
- `D:\www\ExpertExport-SchemaV4-Net48Fix-ApplyBackup-20261231_004628`
- `D:\www\ExpertExport-SchemaV4-RestartPersistenceFix-ApplyBackup-20261231_034359`
- `D:\www\ExpertExport-SchemaV4-RuntimeBackup-20261231_044751`
- `D:\www\ExpertExport-SchemaV4-Cloudflare-D1-Receiver-20261231_035330.ps1`
- `D:\www\ExpertExport-Telemetry-SchemaV4-OptionValues-Rebuilt-20261231_003356.patch`
- `D:\www\ExpertExport-Telemetry-SchemaV4-Net48-Compat-20261231_004253.patch`
- `D:\www\ExpertExport-Telemetry-SchemaV4-RestartPersistence-20261231_034141.patch`

## 10. Next actions

1. Review and approve this documentation update separately from any source commit.
2. Run the Inventor 2022-2026 runtime matrix when the required Inventor versions are available.
3. Run the Vault Client Basic runtime matrix when Vault Client Basic is available.
4. Keep the temporary `workers.dev` receiver isolated from the production client.
5. Keep custom domain activation and production client network delivery disabled until the legal, endpoint and release gates are explicitly approved.
6. Do not commit, push, tag, release, sign, deploy a custom domain or submit to Marketplace without separate explicit approval.

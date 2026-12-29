# Expert Export v0.8.3 - Installer Lifecycle

Date: 2026-12-17
Result: PASS

| Step | Result |
|---|---|
| Clean existing v0.8.2/v0.8.3 entries and plugin | PASS |
| v0.8.2 MSI baseline install/deploy | PASS |
| v0.8.2 to v0.8.3 MSI upgrade/deploy | PASS |
| v0.8.2 uninstall entry removed | PASS |
| Settings preserved after upgrade | PASS |
| v0.8.3 MSI repair/deploy | PASS |
| Focused MSI repair addendum, exit code 0 | PASS |
| v0.8.3 MSI uninstall and clean plugin removal | PASS |
| Settings preserved after MSI uninstall | PASS |
| v0.8.3 EXE fresh install/deploy/register | PASS |
| v0.8.3 EXE reinstall/deploy/register | PASS |
| Settings preserved after EXE reinstall | PASS |
| v0.8.3 EXE uninstall and clean plugin removal | PASS |
| Settings preserved after EXE uninstall | PASS |
| Final v0.8.3 MSI restore/deploy | PASS |
| Final Inno entry absent | PASS |
| Final MainAddIn SHA256 | PASS |

The initial lifecycle run recorded a non-zero MSI repair exit while deploy verification passed. A focused repair rerun returned exit code 0 and re-verified deploy files, version, SHA256 and MSI entry. Both reports are retained as evidence.

Final MainAddIn SHA256: `6CBCDE5C774B918B47BEBADA3EA3653447CBFA5A8BD1592DAFDE68E93ED34C2C`

Authoritative evidence is under `documents/testing/evidence/2026-12-17/v0.8.x-stabilization/`.

# Expert Export Marketplace Submission Checklist

Status: **CURRENT DRAFT - publisher approval required before submission**

## Scope

- Product: Expert Export for Autodesk Inventor
- Release: v0.8.16
- Publisher: iddj, individual/natural person, Serbia
- Commercial model: FREE 0 USD plus Pro 45 USD one-time
- Pro scope: persistent queue, CLI submit/status/cancel and ZIP delivery
- Licence: offline machine-bound, perpetual for V1 with V1.x updates included

## Current gate status

| Gate | Status | Evidence or note |
|---|---|---|
| Clean Release build and required tests | PASS | Final unsigned rebuild at df80fd5 |
| Unsigned EXE and MSI build | PASS | Both artifacts are NotSigned |
| Installer lifecycle | PASS | Install, repair, reinstall and uninstall |
| Inventor 2027 runtime | PASS | CLI Phase 2 runtime acceptance |
| Inventor 2022-2026 runtime | OUT OF SCOPE | Not available; no compatibility claim |
| Windows 10 runtime | OUT OF SCOPE | Not available; no compatibility claim |
| Apprentice install/repair assistant | IN SCOPE | Implemented in V1; installed-branch runtime test required |
| Apprentice COM/headless export | OUT OF SCOPE | Disabled in V1 |
| Isolated Windows VM installer smoke | NOT RUN | No VM available; host installer lifecycle PASS |
| Production signing | BLOCKED | No trusted Authenticate certificate with private key |
| VirusTotal MSI | PASS | 0 malicious, 0 suspicious |
| VirusTotal EXE | OPEN | DeepInstinct and Trapmine review submitted; response pending |
| EULA and Privacy Policy | DRAFT | Publisher identity committed; legal approval and effective date pending |
| Listing copy | PUBLISHER APPROVED | Approved on 2026-12-28; Marketplace submission approval pending |
| Language policy | CONFIRMED | English source; translations only for 12 official Marketplace languages |
| Media assets | OPEN | See Media-Checklist.md |
| Download page unsigned warning | OPEN | Required if distributing unsigned artifacts |
| Marketplace submission | NOT APPROVED | No publication without explicit approval |

## Supported runtime scope

- Windows 11
- Autodesk Inventor Professional 2027
- Apprentice Server 2027 install/repair assistant is included in V1 and must pass installed-branch verification.
- Apprentice COM and headless export are outside V1 and remain disabled.
- Windows 10 and Inventor 2022-2026 are outside the verified scope.
- Do not claim compatibility for out-of-scope environments.
## Required before submission

1. Obtain publisher and legal approval for EULA and Privacy Policy.
2. Set the effective date.
3. Resolve the EXE detections or record a documented vendor decision.
4. Decide whether release remains unsigned or production signing is obtained.
5. Complete the isolated VM installer smoke test.
6. Supported scope is Windows 11 with Autodesk Inventor Professional 2027, including the Apprentice Server 2027 install/repair assistant. Apprentice COM/headless export remains out of scope.
7. Approve final listing copy and media assets.
8. Verify the current official Inventor publisher guidelines in the Autodesk Marketplace Publisher Center.
9. Obtain explicit approval for Marketplace submission.

## Official reference

- https://aps.autodesk.com/marketplace/publisher-center/inventor-publisher-guidelines
- https://aps.autodesk.com/marketplace/publisher-center

## Do not do without explicit approval

- Do not push, tag, create a release or publish to Marketplace.
- Do not claim that an unexecuted runtime or installer test passed.
- Do not describe the EXE as clean while vendor review is pending.

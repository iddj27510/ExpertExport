# Expert Export v0.8.16 — Final Publisher / Legal / Media Review

Review date: 2026-12-29  
Scope: Autodesk Design and Make Marketplace / Inventor 2027 AppBundle candidate  
Source HEAD: `bcc24b4dbb12cd35356d93a76a664740bd3ad946`  
Inner bundle SHA256: `6AC40C964D6A4A4C2DE9DDB055BACC008BCAF8861B0C248B413FEA32DA2AF3FD`  
Outer submission SHA256: `9DEEC74A54B48C34CBE7D2EBD998EF3DBF9DEBD969C1FE31D28D8C14D82AD2DC`

## Executive result

```text
PUBLISHER_REVIEW=CONDITIONAL
LEGAL_REVIEW=BLOCKED
MEDIA_REVIEW=BLOCKED
TECHNICAL_REVIEW=OPEN_GATES
FINAL_REVIEW=FAIL_OPEN_GATES
MARKETPLACE_SUBMISSION=NOT_APPROVED
PRODUCTION_READINESS=FAIL
```

The product is technically credible for an Inventor 2027 candidate, but it is **not ready for Marketplace submission**. Legal documents, media assets, listing cleanup, third-party notices, real AppBundle installer verification and the Windows support statement must be closed first.

## 1. Publisher review

### PASS

- Product name and purpose are clear: local-first export tools for Autodesk Inventor.
- Commercial direction is documented: Free 0 USD plus Pro 45 USD one-time; no subscription.
- Inventor 2027 runtime smoke passed: add-in load, Free edition, Project scope select/preview/cancel, responsiveness and plugin rollback.
- Registry-free `.addin` mechanism is used, matching the Inventor publishing guideline.
- Ribbon/UI workflow was exercised during runtime acceptance.
- AppBundle structure, entry paths, required files and hashes are verified.
- Unsigned status is explicitly disclosed; no production Authenticode trust is claimed.
- Updated submission documentation no longer claims Inventor 2027 runtime is `NOT RUN`.

### OPEN / required before submission

1. **Listing draft cleanup**
   - Remove mojibake such as `ÔÇö`.
   - Replace installer-era claims with AppBundle-era facts.
   - Do not claim Inventor 2022–2026, Windows 10, Vault or Apprentice COM runtime.
   - Do not claim VirusTotal clean, SmartScreen clean or production signing.
   - State clearly: Inventor 2027 / Windows 11 runtime verified; unsigned AppBundle; final Autodesk review pending.

2. **Apprentice claim**
   - Older listing/checklist text says the Apprentice Server 2027 install/repair assistant is included and requires verification.
   - The current submission is an Inventor 2027 AppBundle. Do not mention Apprentice unless the submitted package actually contains and verifies that assistant.

3. **Quick-start / help page**
   - Autodesk requires clear, actionable instructions with the download.
   - No verified quick-start/help artifact is present in the current AppBundle evidence.
   - Add install, first export, Pro activation/licence, support and unsigned-warning instructions.

4. **Support and contact consistency**
   - Confirm public support URL, response expectations and publisher contact.
   - Confirm the legal publisher name. Current records use `iddj`, while custody records use `Jugoslav Ilić`; the Marketplace identity must be consistent.

5. **Payment and tax setup**
   - PayPal/merchant account, 45 USD price, tax handling and payout identity are not verified by the available evidence.

6. **Language policy**
   - Confirm which of the 12 official Marketplace languages will be submitted.
   - Do not add unsupported community translations to the release package.

## 2. Legal review

### BLOCKED

The actual EULA and Privacy Policy files were not available for line-by-line review. Available records state they are drafts and that legal approval/effective date are open. Therefore legal review cannot be marked PASS.

### Required legal package

1. **EULA**
   - Correct legal publisher identity and jurisdiction.
   - Licence grant for Free and Pro.
   - Machine-bound licence terms, device transfer/reinstall policy and revocation.
   - Update policy for V1.x.
   - Refund/cancellation terms consistent with Marketplace rules.
   - Warranty disclaimer and limitation of liability.
   - Termination, export controls and misuse restrictions.
   - Third-party/open-source licence incorporation.

2. **Privacy Policy**
   - Describe machine binding/MachineGuid usage.
   - Describe local history, logs, crash reports and support bundles.
   - Describe telemetry precisely: basic anonymous allowlist only after legal approval; advanced opt-in; network delivery disabled.
   - Describe data retention, user rights and deletion process.
   - Describe third-party components and any data they process.
   - Provide a valid contact method and effective date.
   - Link the Privacy Policy in the listing and inside the app.

3. **Third-party notices**
   - The bundle contains third-party DLLs including CommunityToolkit.Mvvm, Newtonsoft.Json, Microsoft.Data.Sqlite and SQLitePCLRaw.
   - No verified third-party notice file is present inside the AppBundle.
   - Add complete third-party notices and confirm no copyleft licence makes Autodesk products subject to incompatible terms.

4. **Publisher Agreement**
   - Confirm acceptance of the current Autodesk Publisher Agreement and product guidelines.

## 3. Media review

### BLOCKED

No verified Marketplace icon, screenshots or optional video were provided.

### Required media

- Marketplace icon compliant with the official Autodesk icon guidelines.
- At least one clear screenshot showing the Inventor 2027 ribbon and main export workflow.
- Screenshots showing scope preview and export results.
- Optional short video showing install → first export → verification.
- No personal customer data, credentials or unsupported claims in media.
- Publisher must own or have licence rights to every asset.
- Media must match the submitted version and unsigned status.

## 4. Technical Marketplace gates still open

1. **Real AppBundle installer test**
   - Runtime smoke used the existing guarded harness and manual plugin deployment.
   - The standard Autodesk AppBundle installer itself has not been proven to install, register and load the add-in without manual steps.
   - Required: install via the actual bundle installer on a clean Windows 11 / Inventor 2027 host, launch Inventor, verify add-in load and one export, then uninstall/cleanup.

2. **Windows support statement**
   - Autodesk Inventor 2027 release notes state Windows 10 64-bit and Windows 11 64-bit support.
   - Another Autodesk system-requirements page lists Windows 11 only.
   - Marketplace guidance requires the app to run on any Windows OS supported by Inventor 2027.
   - Resolve by testing Windows 10 or obtaining written Autodesk confirmation that a Windows 11-only listing is acceptable.

3. **Unsigned trust**
   - Historical unsigned installer acceptance exists in APS Support request 36147.
   - That is not a guarantee for this AppBundle.
   - Keep the unsigned warning visible on the download page and listing; final acceptance remains Autodesk’s decision.

4. **Delay-load and install behaviour**
   - Verify `.addin` demand-load settings and that installation requires no manual copying or registration.
   - Verify elevated installer behaviour and clean uninstall.

## 5. Claims that must not appear in the final listing

- “Inventor 2022–2026 runtime verified”
- “Windows 10 runtime verified”
- “Vault runtime verified”
- “Apprentice COM/headless export supported”
- “Production signed”
- “VirusTotal clean” or “SmartScreen clean”
- “Autodesk approved” before actual approval
- “Installer lifecycle passed in this cycle” unless rerun on the submitted package
- “All Windows versions supported” without evidence

## 6. Required next actions

1. Provide the actual EULA, Privacy Policy, Listing-Draft, Media-Checklist, quick-start/help page and media assets.
2. Revise listing and checklist to the AppBundle / Inventor 2027 scope.
3. Add third-party notices to the bundle or required download documentation.
4. Test the real Autodesk AppBundle installer on a clean host.
5. Resolve Windows 10 vs Windows 11 support wording with evidence or Autodesk confirmation.
6. Obtain legal approval and set the effective date.
7. Complete publisher identity, payment, support and language setup.
8. Obtain final explicit publisher approval before Marketplace submission.

## 7. Official references

- Inventor publishing guidelines: https://aps.autodesk.com/marketplace/publisher-center/inventor-publisher-guidelines
- Marketplace getting started: https://aps.autodesk.com/marketplace/getting-started
- Marketplace Publisher Center: https://aps.autodesk.com/marketplace/publisher-center
- Marketplace product guidelines: https://apps.autodesk.com/Publisher/ProductGuidelines
- Inventor 2027 installation requirements: https://help.autodesk.com/cloudhelp/2027/ENU/Inventor-ReleaseNotes/files/release_notes/Inventor_ReleaseNotes_release_notes_install_requirements_html.html
- Inventor 2027 system requirements: https://www.autodesk.com/support/technical/article/caas/sfdcarticles/sfdcarticles/System-requirements-for-Autodesk-Inventor-2027.html

## Final disposition

```text
FINAL_REVIEW=FAIL_OPEN_GATES
PUBLISHER_REVIEW=CONDITIONAL
LEGAL_REVIEW=BLOCKED
MEDIA_REVIEW=BLOCKED
MARKETPLACE_SUBMISSION=NOT_APPROVED
NEXT=Provide legal/media/listing artifacts and close technical installer/Windows gates
```

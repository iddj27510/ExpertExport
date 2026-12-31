# Expert Export , Marketplace Listing Draft v0.8.16

**Status:** DRAFT , pending legal, media, binary-scan, installer and Windows-support gates. Not approved for submission.

> **Publisher notes , remove before submission**
> - Replace the EULA and Privacy URLs only after the final approved documents are published at those URLs.
> - Add the final icon and screenshots.
> - Confirm the real Autodesk AppBundle installer test.
> - Resolve Windows 10 vs Windows 11 support with Autodesk.
> - Remove this note block before copying the listing into Publisher Center.


## Short description

Local-first export tools for Autodesk Inventor: collect sheet-metal candidates, preview names, export PDF/DXF/STEP AP214/STL, verify outputs and keep your data on your PC.

## Free , 0 USD

- All implemented core export formats: DXF, STEP AP214, PDF and STL.
- Active document, selection, assembly, project and folder workflows as implemented.
- Naming templates, iProperties, preview, presets and optional local history.
- Quick Export, structural verification, local logging, crash reports, feedback and support bundle.
- No account, activation, time limit, export-count limit or subscription.

## Pro , 45 USD one-time

- Persistent local export queue.
- CLI submit, status and cancel against the same local queue.
- ZIP delivery of completed outputs.
- Offline machine-bound licence; no account or network activation.
- Perpetual for V1; V1.x updates included.

## Compatibility

- Verified target: Windows 11 x64 with Autodesk Inventor Professional 2027.
- Package type: Autodesk AppBundle for Inventor 2027.
- Inventor 2022–2026 and Windows 10 are not runtime-verified for this release.
- Vault integration and Apprentice COM/headless export are not included.

## System requirements

- 64-bit Windows 11.
- Autodesk Inventor Professional 2027.
- Autodesk Marketplace/AppBundle installation support for Inventor 2027.
- Sufficient local disk space for exported files and optional local history/logs.

## Important release notice

This release is **not digitally signed**. Windows may show an **Unknown publisher** or SmartScreen warning. Verify the SHA256 hash published with the official listing and scan the download with trusted security software. Do not disable Windows security features.

## Privacy and offline use

- Documents and exports are processed locally.
- No account, cloud backend or network licence activation is required.
- Essential anonymous telemetry is ON by default for new installations; an existing Off choice is preserved.
- It collects anonymous startup, export, crash, feature-use and option-use counters only. No identifiers, paths, document data, click sequences, exception text or event timestamps are collected.
- Off is available in Privacy & Telemetry and clears local aggregates without reducing product functionality.
- Aggregate state is saved locally for offline recovery. Network delivery is disabled in the current build.
- Local diagnostic logs, crash reports, history and feedback packages are user-controlled and are not uploaded automatically.

Privacy Policy: https://iddj27510.github.io/ExpertExport-Public/privacy.html

## Verification limits

Expert Export Verify checks file structure and basic file sanity. It is not a manufacturing validation certificate and does not prove geometric correctness. Review exported dimensions, layers and manufacturing suitability before production use.

## Not included in V1

Watch Folder, scheduling, advanced batch rules, automation profiles, Vault integration, priority support, cloud delivery, team/company integrations and Apprentice COM/headless export are not included in the Pro V1 purchase.

## What’s new in 0.8.16

- Inventor 2027 AppBundle candidate.
- Asynchronous project-scope preview with responsive cancellation.
- Security remediation and expanded regression coverage.
- Improved test isolation and publish-output guards.
- Updated local help, privacy and licence documentation.

## Support

Community support is available on a best-effort basis. No response time or support outcome is guaranteed.

Email: iddjiddj1@gmail.com

Do not send confidential drawings or documents unless necessary and unless you have the right to share them.

## Licence

End User License Agreement: https://iddj27510.github.io/ExpertExport-Public/eula.html

FREE remains fully usable without a licence. Pro is optional and unlocks only the persistent queue, CLI submit/status/cancel and ZIP delivery.

## Autodesk relationship

Expert Export is an independent add-in for Autodesk Inventor. It is not developed, endorsed, certified or supported by Autodesk, Inc.

Autodesk, Inventor and related names and logos are trademarks or registered trademarks of Autodesk, Inc. in the United States and other countries.

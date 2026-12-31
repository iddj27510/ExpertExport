# Expert Export Privacy Policy

**Status:** DRAFT , publisher revision prepared 2026-12-29; automatic Essential anonymous model updated 2026-12-30; schema-v4 allowlisted option-value counts updated 2026-12-31; qualified legal review and effective date pending; not approved for publication
**Product:** Expert Export for Autodesk Inventor
**Publisher:** Jugoslav Ilić
**Effective date:** TBD , must be set after legal approval
**Contact:** iddjiddj1@gmail.com
**Public URL:** https://iddj27510.github.io/ExpertExport-Public/privacy.html

> **Legal and technical review note:** This draft must be checked against the final licensing, telemetry, logging, crash-report and feedback implementation before publication. The machine-bound licence section must be confirmed against the exact identifier fields and storage paths used by the shipping build.

## 1. Scope

This Privacy Policy explains how Expert Export handles information when you install or use the add-in for Autodesk Inventor.

Expert Export is a desktop add-in. It helps you collect supported sheet-metal parts, export DXF, STEP and PDF files, verify exported drawings, generate local summaries, keep optional local session history and create user-approved feedback packages.

## 2. Local processing

Expert Export processes selected Inventor documents locally on your device. File paths, document names, geometry, document contents, units, material properties and sheet-metal thickness are used only to provide the requested functions.

The active runtime does not send document contents, geometry, DXF, STEP or PDF contents, file paths, document names, raw settings files, history or diagnostics to a remote service automatically.

## 3. Anonymous telemetry and account requirement

Expert Export collects anonymous aggregate telemetry. For a new installation, **Essential anonymous is ON by default**. An existing Off choice is preserved. Three choices are available:

- **Off** collects nothing and clears existing local and in-memory aggregates.
- **Essential anonymous** is the default for new installations. It records anonymous startup counts, aggregate export counts, success/failure/cancellation counts, crash count, export-format counts, total document count, total export duration, coarse timing and document-count buckets, application version, Inventor year, Windows major family, anonymous feature-use counts, discrete option-change/use counts and aggregate counts for closed allowlisted option/value pairs. It is designed only for legally permitted anonymous aggregate data and contains no identifiers.
- **Detailed opt-in** is OFF by default and requires explicit opt-in. If you explicitly enable it, Expert Export additionally records broad error-category counts.

The first-run welcome window shows a privacy notice. No Accept click is required for Essential anonymous telemetry. You can switch to Off at any time in Privacy & Telemetry. Off does not reduce export or other product functionality.

Feature, option and option/value data is stored as counts from closed allowlists. Schema version 4 may count an allowlisted option/value pair such as `ExportFormat=STL`, but it does not transmit free-form or non-allowlisted values. No raw clickstream, action sequence, per-user option combination or per-event timestamp is collected.

The payload schema does not contain user, account, machine, installation or session identifiers; IP addresses; email addresses; licence data; file paths; file names; document names; project names; document contents; geometry; exported-file contents; raw exception messages; stack traces; precise timestamps; or free-form text.

When persistence is configured, the fixed aggregate schema is saved locally at `%LOCALAPPDATA%\ExpertExport\telemetry\aggregate-state.json` so offline aggregates can survive restart and be retried. The file is cleared after successful delivery or permanent rejection, when you select Off, or when you use Clear local data. A startup-only aggregate may be delivered after the normal startup delay even when it contains fewer than 10 events; mixed batches still require at least 10 events.

Crash counts are recorded from the process-wide UI, background-task and fatal exception boundary. Only a closed broad category is added at Detailed opt-in, never exception text or a stack trace.

**Network delivery is not configured in the current production runtime.** No telemetry is uploaded automatically by the production build. The implemented optional delivery path uses HTTPS and a Cloudflare Worker backed by Cloudflare D1. The temporary schema-v4 receiver is `https://expert-export-telemetry.iddj27510.workers.dev/v1/batches`; the planned custom domain `https://telemetry.expert-export.com/v1/batches` is not active. The temporary receiver passed D1 migration, HTTP 204, duplicate idempotency and D1 option-value write verification on 2026-12-31. D1 stores daily aggregate rows for up to 90 days and does not store raw batches, IP addresses, cookies, headers, identifiers, paths, document data or client timestamps.

No cloud backend, account registration, activation, API key or online account is required for export, validation, naming, queue, verification, history or support. Production activation of telemetry delivery requires an approved Privacy Policy, documented legal basis for the relevant market, publisher approval, runtime evidence, endpoint approval and release approval.

## 4. Local diagnostic logs

Local diagnostic logging is optional and **OFF by default**. It can be enabled in Expert Export Settings under Local Logging. When enabled, Expert Export writes daily UTF-8 log files under `%LOCALAPPDATA%\ExpertExport\logs` and keeps files for seven days.

Each entry contains a local timestamp, severity (`DEBUG`, `INFO`, `WARN`, `ERROR` or `FATAL`), thread information, source class/method and the diagnostic message. Messages can include file paths, document names, export results, document units and technical error details needed to troubleshoot the add-in.

When logging is off, no log file is written. A bounded in-memory pre-buffer keeps recent messages only for the current process so they can be written if logging is enabled during that session. The pre-buffer is cleared when the add-in closes.

Local logs remain on your device unless you choose to share them with support. No log is uploaded automatically. You can disable logging, open the log folder or delete log files using Windows file management tools.

## 5. Local crash/error reports

When Expert Export encounters an unexpected UI, background-task or process error, it can create a local crash/error report under `%LOCALAPPDATA%\ExpertExport\crash-reports`. The report is intentionally coarse and contains only:

- application version;
- Inventor year;
- Windows major family;
- error source and broad error category;
- active operation;
- up to 12 recent actions represented by fixed labels;
- whether the process was terminating;
- whether an optional screenshot was included.

The report does not contain user, machine, installation or session identifiers, file paths, file names, document names, document content, raw exception messages, stack traces, precise timestamps, email addresses or IP addresses. Network delivery is disabled. No account or cloud backend is used.

A screenshot is never captured automatically. It is captured only after you press **Add Screenshot** in the crash/error dialog. The image is re-encoded as PNG, metadata is removed, the image is resized when needed and a neutral timestamped filename is used. The dialog offers **Continue**, **Copy Report** and **Close Application**. Copying places the sanitized report and optional screenshot on the local clipboard only.

Crash/error reports and screenshots remain on the device unless you choose to share them. You can delete them with Windows file management tools.

## 6. Local session history

Local session history is optional and disabled by default.

When you explicitly enable history and save a session, Expert Export stores a local SQLite database under `%APPDATA%\ExpertExport`. The database can contain session date and time, application and Inventor version, counts, summary text, source and output paths, and export/verification status.

History data remains on your device and is not uploaded automatically. You can refresh, export, delete one session or delete all sessions from the History panel.

## 7. Local usage insights

Local usage insights may store aggregate local export patterns on the device. They do not include source document paths, document names, model names, geometry, document contents, usernames or machine identifiers.

The data remains local, is never uploaded automatically and can be deleted from the Local Usage Suggestions panel.

## 8. Pro licence and machine-bound data

FREE does not require an account, licence key or automatic network call.

If you choose to activate Pro, Expert Export processes:

- a signed licence file;
- a local machine-bound identifier used to check that the licence is valid for the current device;
- local licence-validation state and status.

The exact identifier fields, derivation method and storage paths must be confirmed against the final shipping implementation before this policy is approved.

Licence data is stored and processed locally. No network activation is used. Licence data is retained while the Pro licence is active or until you remove the licence, uninstall the application or delete the relevant local application data, subject to any retention required by applicable law.

Reinstall, device replacement and licence-recovery requests are handled through the Publisher’s support contact. Do not send licence files or machine identifiers to public channels.

Pro is a one-time 45 USD licence for the persistent queue, CLI submit/status/cancel and ZIP delivery. No subscription or account is used.

Any future change to this behaviour requires an updated Privacy Policy before release.

## 9. Feedback reports and attachments

The Feedback feature creates a local ZIP package only after you enter a subject and description, optionally add images or screenshots, review the Privacy Preview and explicitly consent to creating the package.

A feedback package can contain the category, severity, subject, description, reproduction details, optional reply email, application and Inventor version information, operating system and .NET version information, selected diagnostics, and up to five approved images or screenshots.

Feedback image rules:

- allowed input formats are PNG, JPG, JPEG and BMP;
- maximum 10 MB per input image and 25 MB total input;
- images are re-encoded as PNG;
- metadata, including EXIF/GPS metadata, is removed by re-encoding;
- images are resized when a side exceeds 2560 pixels;
- package names are neutral, such as `image-001.png`;
- original image names and original image paths are not included in the ZIP;
- source models, DXF files, archives and executables are not allowed as feedback attachments;
- the session history database is never included automatically.

Nothing is uploaded automatically. You decide whether to keep, delete or email the ZIP. If you email the ZIP, you are responsible for reviewing its contents before sharing.

## 10. Storage and retention

Expert Export data is stored locally on your device. If optional telemetry delivery is enabled in a future approved build, aggregate telemetry may also be sent to the Cloudflare receiver described in section 3.

- Local diagnostic logs are OFF by default. When enabled, daily files under `%LOCALAPPDATA%\ExpertExport\logs` are retained for seven days and can be deleted at any time.
- Local crash/error reports and optional screenshots are stored under `%LOCALAPPDATA%\ExpertExport\crash-reports` and can be deleted at any time.
- When a telemetry transport is configured, the aggregate state file under `%LOCALAPPDATA%\ExpertExport\telemetry` is retained until successful delivery, permanent rejection, Off or Clear local data.
- Cloudflare D1 aggregate rows, if delivery is enabled, are retained for up to 90 days.
- Local settings remain until you change or delete them.
- Local history is retained according to the configured local retention policy and can be deleted at any time.
- Local usage insights can be deleted at any time.
- Feedback ZIP drafts are cleaned up according to the local feedback policy and can be deleted at any time.
- Pro licence data is retained as described in section 8.

## 11. Sharing and disclosure

The Publisher does not sell personal information.

You may choose to share diagnostic logs, a crash/error report or a feedback ZIP with support. Diagnostic logs and feedback ZIPs may contain local file paths, document names, screenshots, technical information or contact details that you approved. Crash/error reports do not contain paths or names, but may contain the optional screenshot you explicitly captured. Review the files before sharing.

No third-party analytics or advertising SDK receives Expert Export data. The implemented telemetry destination is the Cloudflare Worker/D1 receiver described in section 3, and production client delivery is currently disabled.

Expert Export does not automatically transfer document data, settings, history or diagnostics to the Publisher, Autodesk or another third party. If optional telemetry delivery is enabled in an approved build, only the aggregate counters described in section 3 are sent to Cloudflare. If you choose to share a support package by email or another service, that transfer is initiated by you and is subject to the receiving service’s terms and privacy practices.

## 12. Your choices and rights

You can:

- keep local history disabled;
- enable or disable local history;
- export or delete local history;
- enable or disable local usage insights;
- delete local usage insight data;
- enable or disable local diagnostic logging;
- choose the minimum local log level;
- open the local log folder;
- copy a local crash/error report to the clipboard;
- add or remove an optional crash-report screenshot;
- delete local crash/error reports and screenshots;
- choose Off, Essential anonymous or Detailed opt-in telemetry;
- clear local telemetry aggregates;
- copy the anonymous telemetry summary without sending it;
- delete local settings, logs and evidence files;
- create feedback without images or diagnostics;
- remove images before creating a feedback ZIP;
- decline permission to be contacted;
- delete feedback ZIP drafts;
- remove a Pro licence from the device using the application’s licence controls or by deleting the relevant local application data;
- request information about data handling by contacting the Publisher.

Where applicable data-protection law grants you rights to access, rectification, erasure, restriction, portability, objection or complaint to a supervisory authority, you may exercise those rights by contacting the Publisher. Because processing is primarily local, you may also delete the relevant local files directly.

## 13. Security

The Publisher uses reasonable technical and organizational measures appropriate for a desktop add-in. Feedback images are validated, re-encoded and given neutral package names. Feedback packages include SHA-256 hashes.

No method of electronic storage or transmission is completely secure. You are responsible for protecting your device, Windows account, licence file and any files you choose to share.

## 14. Children

Expert Export is a professional engineering tool and is not directed to children under 18. The Publisher does not knowingly collect personal information from children under 18.

## 15. International use

Expert Export is published by an individual based in Serbia. Local diagnostic, history, licence and evidence files remain on your device unless you choose to share them.

## 16. Changes to this Privacy Policy

The Publisher may update this Privacy Policy when product behaviour changes. Material changes will be published with release notes or on the official product page before the changed behaviour becomes active.

## 17. Contact

**Publisher:** Jugoslav Ilić
**Email:** iddjiddj1@gmail.com
**Postal address:** Mihaila Milovanovića 78a, 11400 Mladenovac, Srbija

## Approval record

- Draft revision prepared on 2026-12-29; telemetry/Cloudflare engineering update on 2026-12-30; automatic Essential anonymous owner decision recorded on 2026-12-30.
- This draft reflects FREE 0 USD plus Pro 45 USD one-time and Essential anonymous telemetry ON by default for new installations, with existing Off choices preserved, a first-run privacy notice, durable local startup/export/crash/usage aggregates and a schema-v4 receiver update including counts for closed allowlisted option/value pairs. Production client network delivery remains disabled.
- Machine-bound licence identifier fields and storage paths require final technical confirmation.
- Publisher identity, jurisdiction and content require final publisher approval.
- The Publisher recorded the product decision and self-assessment/risk acceptance; this is not legal advice.
- Qualified legal review has not been recorded for this revision.
- Attorney review has not been performed.
- The legal basis for automatic Essential anonymous collection without an Accept click must be confirmed for the relevant market before production activation.
- Effective date remains pending and must be set before publication.
- Public URL content must be replaced with the final approved version before Marketplace submission.

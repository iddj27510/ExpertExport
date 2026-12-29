# Expert Export Privacy Policy

**Status:** Publisher approved on 2026-12-28; legal review and effective date pending; not yet approved for publication
**Product:** Expert Export for Autodesk Inventor
**Publisher:** Jugoslav Ilić
**Effective date:** to be approved
**Contact:** iddjiddj1@gmail.com

**Public URL:** https://iddj27510.github.io/ExpertExport-Public/privacy.html

## 1. Scope

This Privacy Policy explains how Expert Export handles information when you install or use the add-in for Autodesk Inventor.

Expert Export is a desktop add-in. It helps you collect supported sheet-metal parts, export DXF, STEP and PDF files, verify exported drawings, generate local summaries, keep optional local session history, and create user-approved feedback packages.

## 2. Local processing

Expert Export processes selected Inventor documents locally on your device. File paths, document names, geometry, document contents, units, material properties and sheet-metal thickness are used only to provide the requested functions.

The active runtime does not send document contents, geometry, DXF, STEP or PDF contents, file paths, document names, settings, history or diagnostics to a remote service automatically.

## 3. Anonymous telemetry and account requirement

Expert Export can collect anonymous aggregate telemetry in memory. Telemetry is **OFF by default**. Three choices are available:

- **Off** collects nothing and clears existing in-memory aggregates.
- **Essential anonymous** is optional and OFF by default. It records aggregate export counts, success/failure/cancellation counts, crash count only, export-format counts, total document count, total export duration, coarse timing and document-count buckets, application version, Inventor year and Windows major family. It is designed only for legally permitted anonymous aggregate data and contains no identifiers.
- **Detailed opt-in** is OFF by default and requires explicit opt-in. If the user explicitly enables it, Expert Export additionally records broad error-category counts.

The payload schema does not contain user, account, machine, installation or session identifiers; IP addresses; email addresses; licence data; file paths; file names; document names; project names; document contents; geometry; exported-file contents; raw exception messages; stack traces; precise timestamps; or free-form text.

Telemetry is held only in memory, is not written to a telemetry file or database, and is cleared when the add-in closes or when the user selects Off or Clear in-memory data. The user can disable both levels, including Essential anonymous. Crash counts are recorded from the process-wide UI, background-task and fatal exception boundary; only a closed broad category is added at Detailed opt-in, never exception text or a stack trace.

**Network delivery is not configured in the current runtime.** No telemetry is uploaded automatically. No cloud backend, account registration, activation, API key or online account is required for export, validation, naming, queue, verification, history or support.

A future delivery channel requires an updated Privacy Policy, publisher approval and legal review before activation.

## 4. Local diagnostic logs

Local diagnostic logging is optional and **OFF by default**. It can be enabled in Expert Export Settings under Local Logging. When enabled, Expert Export writes daily UTF-8 log files under `%LOCALAPPDATA%\ExpertExport\logs` and keeps files for seven days.

Each entry contains a local timestamp, severity (`DEBUG`, `INFO`, `WARN`, `ERROR` or `FATAL`), thread information, source class/method and the diagnostic message. Messages can include file paths, document names, export results, document units and technical error details needed to troubleshoot the add-in.

When logging is off, no log file is written. A bounded in-memory pre-buffer keeps recent messages only for the current process so they can be written if logging is enabled during that session. The pre-buffer is cleared when the add-in closes.

Local logs remain on your device unless you choose to share them with support. No log is uploaded automatically. You can disable logging, open the log folder, or delete log files using Windows file management tools.

## 4A. Local crash/error reports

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

A screenshot is never captured automatically. It is captured only after the user presses **Add Screenshot** in the crash/error dialog. The image is re-encoded as PNG, metadata is removed, the image is resized when needed and a neutral timestamped filename is used. The dialog offers **Continue**, **Copy Report** and **Close Application**. Copying places the sanitized report and optional screenshot on the local clipboard only.

Crash/error reports and screenshots remain on the device unless the user chooses to share them. Users can delete them with Windows file management tools.

## 5. Local session history

Local session history is optional and disabled by default.

When you explicitly enable history and save a session, Expert Export stores a local SQLite database under `%APPDATA%\ExpertExport`. The database can contain session date and time, application and Inventor version, counts, summary text, source and output paths, and export/verification status.

History data remains on your device and is not uploaded automatically. You can refresh, export, delete one session or delete all sessions from the History panel.

## 6. Local usage insights

Local usage insights may store aggregate local export patterns on the device. They do not include source document paths, document names, model names, geometry, document contents, usernames or machine identifiers.

The data remains local, is never uploaded automatically, and can be deleted from the Local Usage Suggestions panel.

## Edition and licence data

The current runtime does not collect account or licence data. Optional Pro entitlement is validated locally as a signed machine-bound licence file. Pro is a one-time 45 USD licence for the persistent queue, CLI submit/status/cancel and ZIP delivery; no subscription or account is used. FREE does not require an account, licence key or automatic network call. Any future change to this behavior requires an updated Privacy Policy before release.

## 7. Feedback reports and attachments

The Feedback feature creates a local ZIP package only after you enter a subject and description, optionally add images or screenshots, review the Privacy Preview, and explicitly consent to creating the package.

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

## 8. Storage and retention

Expert Export data is stored locally on your device.

- Local diagnostic logs are OFF by default. When enabled, daily files under `%LOCALAPPDATA%\ExpertExport\logs` are retained for seven days and can be deleted at any time.
- Local crash/error reports and optional screenshots are stored under `%LOCALAPPDATA%\ExpertExport\crash-reports` and can be deleted at any time.
- Local settings remain until you change or delete them.
- Local history is retained according to the configured local retention policy and can be deleted at any time.
- Local usage insights can be deleted at any time.
- Feedback ZIP drafts are cleaned up according to the local feedback policy and can be deleted at any time.

## 9. Sharing and disclosure

The publisher does not sell personal information.

You may choose to share diagnostic logs, a crash/error report or a feedback ZIP with support. Diagnostic logs and feedback ZIPs may contain local file paths, document names, screenshots, technical information or contact details that you approved. Crash/error reports do not contain paths or names, but may contain the optional screenshot you explicitly captured. Review the files before sharing.

No third-party analytics or advertising SDK receives Expert Export data.

## 10. Your choices and rights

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
- clear in-memory telemetry aggregates;
- copy the anonymous telemetry summary without sending it;
- delete local settings, logs and evidence files;
- create feedback without images or diagnostics;
- remove images before creating a feedback ZIP;
- decline permission to be contacted;
- delete feedback ZIP drafts;
- request information about data handling by contacting the publisher.

## 11. Security

The publisher uses reasonable technical and organizational measures appropriate for a desktop add-in. Feedback images are validated, re-encoded and given neutral package names. Feedback packages include SHA-256 hashes.

No method of electronic storage or transmission is completely secure. You are responsible for protecting your device, Windows account and any files you choose to share.

## 12. Children

Expert Export is a professional engineering tool and is not directed to children.

## 13. International use

Expert Export is published by an individual based in Serbia. Local diagnostic, history and evidence files remain on your device unless you choose to share them.

## 14. Changes to this Privacy Policy

The publisher may update this Privacy Policy when product behavior changes. Material changes will be published with release notes or on the official product page before the changed behavior becomes active.

## 15. Contact

**Publisher:** Jugoslav Ilić
**Email:** iddjiddj1@gmail.com
**Postal address:** Mihaila Milovanovića 78a, 11400 Mladenovac, Srbija

## Approval record

- This draft reflects the Phase 1 FREE 0 USD plus Pro 45 USD one-time implementation and optional anonymous in-memory telemetry that is OFF by default.
- Publisher identity, jurisdiction and content were approved by the publisher on 2026-12-28. Legal review has not been recorded for this revision.
- Attorney review has not been performed.
- Effective date remains pending and must be set before publication.

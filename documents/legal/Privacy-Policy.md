# Expert Export Privacy Policy

**Status:** v0.6.0 publisher-approved text plus v1.0.0 local-insights draft addendum; new addendum approval and attorney review pending
**Product:** Expert Export for Autodesk Inventor
**Publisher:** Jugoslav Ilić
**Effective date:** 2026-12-16
**Publisher approval:** 2026-12-16 — Jugoslav Ilić approved this Privacy Policy for Expert Export v0.6.0 Marketplace submission.
**Contact:** iddjiddj1@gmail.com

**Public URL:** https://iddj27510.github.io/ExpertExport-Public/privacy.html
**Publisher factual review:** 2026-12-16

## 1. Scope

This Privacy Policy explains how Expert Export handles information when you install or use the add-in for Autodesk Inventor.

Expert Export is a desktop add-in. It helps you collect supported sheet-metal parts, export DXF and STEP files, verify exported drawings, generate local summaries, keep optional local session history, and create user-approved feedback packages.

## 2. Information Expert Export handles

### 2.1 Local files and documents

Expert Export may access local Inventor files that you explicitly select or choose to collect. File paths, document names, geometry, document contents, document units, material properties and sheet-metal thickness are processed locally on your device to provide the requested functions.

Expert Export does not send document contents, geometry, DXF or STEP contents, file paths or document names to a production telemetry service in version 0.6.0.

### 2.2 Local diagnostic logs

Expert Export may create local diagnostic logs. These logs can include file paths, document names, export results, document units and technical error details needed to troubleshoot the add-in.

Local logs remain on your device unless you choose to share them with support. You can delete them using Windows file management tools or the support cleanup instructions provided by the publisher.

### 2.3 Optional telemetry counters

Telemetry is **disabled by default**.

If you explicitly enable telemetry, Expert Export can prepare local usage counters for these actions:

- starting a collect operation;
- starting an export operation;
- starting a verification operation;
- generating a summary.

These counters do not include file paths, document names, document contents, geometry, DXF contents or the text of your documents.

Version 0.6.0 does not upload telemetry to a production endpoint. Any future production upload must be disclosed in an updated Privacy Policy before it is activated.

### 2.4 Local session history

Local session history is **disabled by default**.

When you explicitly enable history and save a session, Expert Export stores a local SQLite database at:

```text
%APPDATA%\ExpertExport\history\sessions.db
```

The database can contain:

- session date and time;
- application version;
- Inventor version;
- candidate, selected, exported, verified, skipped and failed counts;
- session summary text;
- source file paths;
- output file paths;
- export and verification status.

History data remains on your device. It is not uploaded automatically.

History retention is limited to 90 days and 500 sessions. You can refresh, export, delete one session or delete all sessions from the History panel. Export creates a JSON file that you control.

### 2.5 Local usage insights (v1.0.0 draft addendum)

Local usage insights are **enabled by default for new installations**, with a first-run local-only notice. Existing explicit opt-outs are preserved. When enabled, Expert Export stores aggregate local export patterns at `%APPDATA%\ExpertExport\local-insights.json`: export format, output folder path, filename template, source mode, success/failure counts and last-used UTC time. It does not store source document paths, document names, model names, geometry, document contents, usernames or machine identifiers. Data remains on the device, is never uploaded automatically, is limited to 90 days and 50 patterns, and can be deleted from the Local Usage Suggestions panel. Suggestions never change settings automatically.

### 2.6 Feedback reports and attachments

The Feedback feature creates a local ZIP package only after you:

1. enter a subject and description;
2. optionally add images or screenshots;
3. review the Privacy Preview;
4. explicitly consent to creating the package.

Feedback categories include Bug, Crash, Problem / Report, Praise, Comment / Note, Suggestion, Feature request and Other.

A feedback package can contain:

- the category, severity, subject and description you enter;
- optional steps to reproduce, expected behavior and actual behavior;
- an optional reply email, but only when you also grant permission to be contacted;
- application and Inventor version information;
- operating system and .NET version information;
- optional diagnostics that you explicitly select;
- up to five approved images or screenshots.

Feedback image rules:

- allowed input formats are PNG, JPG, JPEG and BMP;
- maximum 10 MB per input image;
- maximum 25 MB total input;
- images are re-encoded as PNG;
- metadata, including EXIF/GPS metadata, is removed by re-encoding;
- images are resized when a side exceeds 2560 pixels;
- package names are neutral, such as `image-001.png`;
- original image names and original image paths are not included in the ZIP;
- source models, DXF files, archives and executables are not allowed as feedback attachments;
- the session history database is never included automatically.

Feedback packages are created under:

```text
%TEMP%\ExpertExport\Feedback\
```

Draft ZIP files older than 7 days are deleted when the Feedback window is opened.

Nothing is uploaded automatically. You decide whether to keep, delete or email the ZIP. If you email the ZIP, you are responsible for reviewing its contents and confirming that it does not contain information you do not want to share.

## 3. Legal basis

Where applicable, local processing is performed to provide the functions you request. Optional telemetry, optional history and feedback packaging require your explicit action or consent. You may withdraw consent by disabling the feature or deleting the local data.

## 4. Storage and retention

Expert Export data is stored locally on your device.

- Local settings remain until you change or delete them.
- Local logs and evidence files remain until you delete them.
- Local history is retained for up to 90 days and 500 sessions, and can be deleted at any time.
- Optional local usage insights are retained for up to 90 days and 50 patterns, and can be deleted at any time.
- Feedback ZIP drafts are retained for up to 7 days and can be deleted at any time.
- No production telemetry server is active in version 0.6.0, so there is no production telemetry retention period for this version.

## 5. Sharing and disclosure

The publisher does not sell personal information.

Version 0.6.0 does not use production analytics services, advertising trackers or a production telemetry upload endpoint.

You may choose to share diagnostic logs or a feedback ZIP with support. If you do, those files may contain local file paths, document names, screenshots, technical information or contact details that you approved. Review the Privacy Preview and the ZIP contents before sharing.

No third-party analytics or advertising SDK receives Expert Export data in version 0.6.0.

## 6. Your choices and rights

You can:

- keep telemetry disabled;
- enable or disable telemetry in the add-in settings;
- keep local history disabled;
- enable or disable local history;
- export or delete local history;
- keep local usage insights disabled;
- enable or disable local usage insights;
- delete local usage insight data;
- delete local settings, logs and evidence files;
- create feedback without images or diagnostics;
- remove images before creating a feedback ZIP;
- decline permission to be contacted;
- delete feedback ZIP drafts;
- request information about data handling by contacting the publisher;
- request correction or deletion of personal information you have voluntarily provided to support.

Because the current version does not upload telemetry to a production service, there is no production telemetry account or server-side profile to delete.

## 7. Security

The publisher uses reasonable technical and organizational measures appropriate for a desktop add-in. Feedback images are validated, re-encoded and given neutral package names. Feedback packages include SHA-256 hashes.

However, no method of electronic storage or transmission is completely secure. You are responsible for protecting your device, Windows account and any files you choose to share.

## 8. Children

Expert Export is a professional engineering tool and is not directed to children.

## 9. International use

Expert Export is published by an individual based in Serbia. Local diagnostic, history and evidence files remain on your device unless you choose to share them.

## 10. Changes to this Privacy Policy

The publisher may update this Privacy Policy when product behavior changes. Material changes will be published with release notes or on the official product page before the changed behavior becomes active.

## 11. Contact

For privacy questions, requests or support:

**Publisher:** Jugoslav Ilić
**Email:** iddjiddj1@gmail.com
**Postal address:** Mihaila Milovanovića 78a, 11400 Mladenovac, Srbija

## Publisher approval record

- Approved by Jugoslav Ilić on 2026-12-16 for Expert Export v0.6.0 Marketplace submission.
- Effective date: 2026-12-16.
- Production telemetry remains inactive.
- Local history remains OFF by default.
- v1.0.0 local usage insights are ON by default for new installations with a first-run notice; existing explicit opt-outs are preserved. The addendum remains a draft pending publisher approval.
- Feedback remains local-only until the user sends the ZIP.
- Feedback image sanitization and draft cleanup are implemented and tested.
- This text is accessible inside the app.
- Attorney review has not been performed.

## Optional AI assistance

Expert Export may offer optional AI assistance after v1.0.0. AI is not required for export, validation, naming, queue, verification, history or support.

- No AI provider is contacted during normal startup or export.
- No CAD geometry or full document content is uploaded by default.
- Online AI requires explicit user consent and shows the payload before sending.
- Users may use a local model, a free online provider or their own paid provider API key.
- Provider API keys are stored through Windows Credential Manager/DPAPI and are not exported with settings or support logs.
- Prompts and document metadata are not included in telemetry.
- Users can disable AI and delete local AI data.
- AI suggestions are advisory and never bypass validation, verification or licence checks.

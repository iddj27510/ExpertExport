# Local Usage Insights — v1.0.0 Privacy Note

Status: DRAFT — implementation prepared for v1.0.0; publisher approval of this addendum is pending.
Feature cost: Free.
Feature default: ON for new installations, with a first-run local-only notice. Existing explicit opt-outs are preserved.

## Purpose

Local Usage Insights learns aggregate export patterns on the user's PC and offers optional suggestions for output folder, filename template, export format and source mode. It can also warn when the current output folder has a recent failure rate at or above 40% after at least three recorded exports.

The feature is local-only. It does not use a cloud service, production analytics, advertising SDK or network upload.

## First-run notice

On first launch, Expert Export shows a local-only notice with two choices: Keep enabled or Disable. The notice is shown until the user chooses Keep enabled or Disable. Either choice records that the notice was acknowledged.

## Stored data

When enabled, Expert Export stores the following in:

```text
%APPDATA%\ExpertExport\local-insights.json
```

- export format;
- output folder path;
- filename template;
- source mode;
- successful and failed export counts;
- last-used UTC timestamp.

The feature does not store source document paths, document names, model names, geometry, document contents, DXF/STEP/PDF contents, usernames, machine identifiers or feedback text.

## Retention and limits

- Records older than 90 days are ignored and removed on the next write.
- At most 50 aggregate patterns are retained.
- A suggestion requires at least three recorded exports for a pattern.
- A risk warning requires at least three exports for the current output folder and a failure rate of 40% or higher.

## User controls

- The feature is ON by default for new installations.
- A first-run notice explains the local-only data handling before the first use.
- Existing explicit opt-outs are preserved.
- The user can enable or disable it in the Local Usage Suggestions panel.
- Suggestions never change settings automatically.
- Apply suggestion is an explicit user action.
- Delete local data removes the local insights JSON file and any corrupt-file backups.
- Disabling the feature stops new recording but keeps existing local data until Delete local data is used.

## Release boundary

This note does not claim that the feature has passed Inventor runtime, VM, accessibility or release gates. V1_RELEASE_READY remains FALSE until all required gates are proven.
# Expert Export 0.7.0 — Release Notes

## Highlights

- Added **Quick Export** for one-click export of the active Inventor document using saved Expert Export settings.
- Organized the main workspace into **Basic**, **Standard** and **Advanced** modes.
- Added a **Quick Export settings** card so the relationship between Expert Export and Quick Export is explicit.
- Improved documentation, release tooling and operational scripts.
- Added the design baseline for an optional, local-first AI Copilot. AI is not required and is not a runtime dependency in 0.7.0.

## Quick Export

Quick Export uses the same output folder, format, filename template, collision policy and DXF options as Expert Export. It uses the existing automation, export, naming and verification path.

If the active document or output configuration is not clear, Quick Export opens the main Expert Export window for review.

## Workspace modes

- **Basic:** essential output settings plus refresh, export, cancel and verify.
- **Standard:** source selection, presets, naming, validation, retry and pause.
- **Advanced:** DXF layers, output layout, batch rename, BOM, queue/watch, history, insights and Pro automation.

## Compatibility

Runtime-verified for this candidate on Autodesk Inventor Professional 2027 and Windows 11. Inventor 2022–2026 and Windows 10 are not runtime-verified by the publisher for this candidate.

## Upgrade

Install over v0.6.0. User settings and local history are preserved. Review the output folder and filename template after upgrade.

## Release state

This is a release candidate. No final `v0.7.0` tag, GitHub release or Autodesk submission is created until the remaining release gates are approved.

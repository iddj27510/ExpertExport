# Task 57 Patch Plan

Updated: 2026-12-24

## Objective

Add a standalone offline HTML help reference and an F1 HelpService without changing export behavior or release artifacts.

## Allowlist

- `handover/TASK57-PATCH-PLAN.md`
- `documents/product/help/index.html`
- `documents/INDEX.md`
- `README.md`
- `src/Common/UI/InventorExport.UI.csproj`
- `src/Common/UI/HelpService.cs`
- `src/Common/UI/HelpWindow.xaml`
- `src/Common/UI/HelpWindow.xaml.cs`
- `src/Common/UI/WindowKeyboardService.cs`
- `tests/InventorExport.UI.Tests/HelpServiceTests.cs`
- `tests/InventorExport.UI.Tests/HelpWindowTests.cs`

## Implementation

1. Add one self-contained HTML page with inline CSS and JavaScript, no network dependencies and stable topic anchors.
2. Embed the same HTML file in `InventorExport.UI` so installed builds do not depend on repository paths.
3. Add `HelpService` to materialize the embedded page under `%LOCALAPPDATA%\ExpertExport\help\v1.0.0` and open it in the default browser.
4. Map F1 to the local help page and add a full-help button to the existing Help window.
5. Cover quick start, naming tokens, formats, settings and presets, shortcuts, troubleshooting, FAQ, privacy and evidence limits.
6. Add unit tests for resource materialization, topic mapping, required anchors and offline-only content.

## Acceptance

- Windows UI build PASS.
- Windows UI tests PASS, including new HelpService tests.
- V1 acceptance PASS.
- Documentation verifier PASS.
- Manual Windows check: F1 opens the local HTML page and the Help window full-help button opens the selected topic.
- Worktree clean after the allowlist commit.
- `documents/CURRENT.md` is updated only after Windows PASS evidence exists.

## Out of scope

- Screenshots and recorded walkthroughs.
- Publishing the online copy.
- Installer changes, tags, releases, push or Marketplace submission.
- Inventor runtime claims for unverified versions.

## Current status

`IMPLEMENTED_LINUX_SUPPLEMENTAL_PASS_WINDOWS_PENDING`

Linux supplemental checks: UI `net8.0-windows` build PASS, focused HelpService tests PASS, documentation verifier PASS with pending-tag and dirty-worktree allowances. Windows UI build, UI tests, V1 acceptance, F1 manual check and Inventor runtime remain PENDING.

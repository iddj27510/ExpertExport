# Expert Export Lessons Addendum — Phase 4

Date: 2026-12-16

## L-20261216-01 — Invisible Inventor documents and Activate()

### Context

The export scope collector opens candidate documents invisibly to inspect model state, flat pattern and metadata. During Phase 4 runtime, six DXF exports failed with:

```text
E_DXF_EXPORT
Unexpected HRESULT has been returned from a call to a COM component.
```

Only the final candidate exported successfully.

### Root cause

Inventor 2027 rejected `Document.Activate()` with HRESULT `0x80004005` for documents that were already open but invisible. The existing retry repeated the same failing call.

### Failed first resolution

The first fix attempted:

```csharp
document.Visible = true;
document.Activate();
```

This compiled but failed at runtime with:

```text
stage=MAKE_DOCUMENT_VISIBLE | hresult=0x80131500
Microsoft.CSharp.RuntimeBinder.RuntimeBinderException: 'System.__ComObject' does not contain a definition for 'Visible'
```

### Correct resolution

Close the unmodified invisible document and reopen it visibly before activation:

```csharp
stage = "REOPEN_DOCUMENT_VISIBLE";
AddInDiagnostics.Write($"DXF VISIBLE REOPEN | {request.FullName}");

var modified = false;
try { modified = (bool)document.Modified; }
catch { }
if (modified)
    throw new InvalidOperationException("The source document has unsaved changes and cannot be reopened visibly.");

document.Close(false);
document = _application.Documents.Open(request.FullName, true);
openedByEngine = true;
document.Activate();
```

### Rule

When a collector opens Inventor documents invisibly, the export engine must not assume `Activate()` will succeed. Handle `0x80004005` explicitly, do not retry the identical failing operation, and do not assume `Document.Visible` exists on the runtime COM object.

---

## L-20261216-02 — PowerShell Test-Path with -and

### Context

Phase 4 runtime failed twice before reaching the intended assertion:

```text
ERROR: A parameter cannot be found that matches parameter name 'and'.
```

### Invalid form

```powershell
Test-Path -LiteralPath $path -and $text -match 'value'
```

### Valid form

```powershell
((Test-Path -LiteralPath $path) -and ($text -match 'value'))
```

### Rule

Parenthesize command calls before using PowerShell binary operators. This applies to `Test-Path`, `Get-Content`, casts and other expressions inside `-and` / `-or` chains.

---

## L-20261216-03 — Runtime evidence must include the export log

### Context

The first export failure was initially misdiagnosed as a timing problem because the UI status had already reached the final result.

### Resolution

Every export runtime must copy:

```text
%TEMP%\ExpertExport_Export.log
```

into its evidence directory.

### Rule

A runtime failure report is incomplete without the detailed export log. Copy it in `finally` so it is preserved even when the runtime fails.

---

## L-20261216-04 — Deterministic pause/resume testing

### Context

The pause/resume runtime originally waited for a transient status string. A fast export could finish before the assertion observed the expected state.

### Resolution

- Use a deterministic environment-controlled delay.
- Wait until the Pause button is enabled before invoking it.
- Poll UI state every 100 ms.
- Do not rely on a fixed sleep alone.

### Rule

UI runtime tests should wait for control state, not only text. Timing-dependent tests must use a deterministic delay and preserve diagnostics on failure.

---

## L-20261216-05 — Build PASS is not runtime PASS

### Context

Phase 4A/4B and the activation fix compiled successfully with 245/245 tests and zero warnings, while Inventor runtime still failed.

### Rule

Never commit based only on unit tests and build. Inventor UI runtime, CI static, security, documentation and staged-diff checks are mandatory.

---

## L-20261216-06 — Corrected scripts require new identity

### Context

The user repeatedly ran stale local copies of earlier resume scripts.

### Rule

Every corrected PowerShell script must have:

- a new filename,
- a new `SCRIPT_VERSION`,
- a clearly communicated SHA256,
- no dependency on the user noticing an overwritten file.

---

## L-20261216-07 — RelayCommand CanExecute must be notified when its backing state changes

### Context

Phase 4 runtime reached BOM CSV/JSON successfully, but the Pause button never became enabled.

### Root cause

`PauseExportCommand.CanExecute` depends on `_exportCts`, but `_exportCts` was assigned after the busy-state notification. No notification was sent when `_exportCts` changed.

### Resolution

Notify pause/resume commands immediately when `_exportCts` is assigned and again when it is cleared:

```csharp
_exportCts = cts;
PauseExportCommand.NotifyCanExecuteChanged();
ResumeExportCommand.NotifyCanExecuteChanged();
CancelExportCommand.NotifyCanExecuteChanged();
```

### Rule

Every state field used by `RelayCommand.CanExecute` must trigger `NotifyCanExecuteChanged()` at the exact point where it changes. Busy-state notification alone is insufficient when the command depends on another field.

---

## L-20261216-08 — Do not weaken assertions to hide production defects

### Context

The first export failure was visible as a status mismatch, but the export log proved a real COM activation defect.

### Rule

Runtime assertion changes are allowed only when they remove genuine timing fragility. They must not hide production failures or convert failed exports into skipped success.

---

## L-20261216-09 — Verify the runtime COM type before using a property

### Context

`document.Visible = true` looked reasonable in source and compiled, but the actual object was `System.__ComObject` and did not expose `Visible`. The failure changed from `0x80004005` to `0x80131500` and affected every non-suppressed candidate.

### Rule

Before using an Inventor COM property in a recovery path, verify that the property exists in the targeted Inventor API and on the actual runtime object. If visibility must change, use a supported lifecycle operation such as close-and-reopen visibly instead of guessing a property.
---

## L-20261216-10 - Dynamic UI Automation Name must follow dynamic content

The SessionSummary TextBox displayed the correct bound text but exposed the static UI Automation Name "Session summary text". Runtime failed even though production summary generation was correct. Bind AutomationProperties.Name to SessionSummary and keep this as an accessibility regression assertion.

---

## L-20261216-11 - Git automation needs explicit executable resolution and timeouts

A PowerShell automation run stalled at its first Git call, while the same operations completed quickly in a diagnostic process. Resolve git.exe explicitly, disable core.fsmonitor and automatic maintenance, capture stdout/stderr asynchronously and enforce a timeout. Print GIT_START/GIT_END markers so a stall is locatable.

## Automated Inventor launch — confirmed COM-only fix (2026-12-16)

Passing a document path directly to `Inventor.exe` reproduced `Design Data` / `Backgrounds` warnings on Inventor 2027. Manual open of the same document did not. Changing the working directory and temporarily changing `SymbolLibPath` did not resolve the issue; the original Inventor configuration was restored.

The verified automated pattern is COM-only creation followed by `Documents.Open(path, true)`. One Inventor instance opened `Standard.iam` without the warnings. Active runtime/UI scripts were updated accordingly. Historical backups and release snapshots were not rewritten.


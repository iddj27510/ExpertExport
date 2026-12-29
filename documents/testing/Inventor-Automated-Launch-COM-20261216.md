# Inventor Automated Launch — COM-Only (2026-12-16)

## Status

Verified on **Inventor 2027 / Windows 11**. This note does not claim Inventor 2022–2026 or Windows 10 compatibility.

## Root cause

Automated tests that passed a document path directly to `Inventor.exe` reproduced `Design Data` / `Backgrounds` warnings. Manually opening the same document did not. The same warnings remained when only the process working directory was changed and when `SymbolLibPath` was temporarily converted from a root-relative path to a full path. The temporary Inventor configuration change was restored.

## Verified fix

Create exactly one Inventor instance through COM, wait for initialization, set it visible, and open the document through `Documents.Open(path, true)`:

```powershell
$app = New-Object -ComObject Inventor.Application
Start-Sleep -Seconds 15
$app.Visible = $true
$doc = $app.Documents.Open($FixturePath, $true)
```

Runtime result: one Inventor instance opened `Standard.iam` without the `Design Data` / `Backgrounds` warnings.

## Required pattern

- Do not pass a document path as an argument to `Inventor.exe` in automated tests.
- Do not rely on `Start-Process -WorkingDirectory` as a fix.
- Do not change `SymbolLibPath` to address this launch issue.
- Use `scripts/runtime/Inventor-Com-Launcher.ps1` for new scripts.
- Close the document and quit only the COM-created Inventor instance in `finally` cleanup.

## Scripts updated

Active runtime/UI scripts under `scripts/` that launched a fixture directly through `Inventor.exe` were changed to COM-only creation plus `Documents.Open`. Historical backups under `backups/` and release snapshots under `artifacts/` were intentionally not rewritten.

## Marketplace state

The UI contrast source fix is committed at `f0c1683dd1b1d48a76d2d1376c59c8355361a478`. Installer/bundle regeneration and Autodesk submission remain blocked until explicitly approved.


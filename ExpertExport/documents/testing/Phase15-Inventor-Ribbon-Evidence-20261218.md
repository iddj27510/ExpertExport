# Phase 15 Inventor Ribbon Evidence — 2026-12-18

- Base commit: `c651e01d0928c90960bdb46e00d3e00b7c8ab181`
- Version: `0.8.6`
- Phase 14: untouched; previous PASS evidence remains authoritative.
- Phase 15 status: `IMPLEMENTED_WINDOWS_GATES_PENDING`
- Tag/release: not created.
- Commit/push: not run.

## Source verification

| Check | Result |
|---|---|
| Backup before changes | PASS |
| `net48` Release build | PASS, 0 warnings / 0 errors |
| `net8.0-windows` Release build | PASS, 0 warnings / 0 errors |
| `net10.0-windows` Release build | PASS, 0 warnings / 0 errors |
| Ribbon catalog tests | PASS, 17/17 |
| Full Engines tests on Linux | 455 passed, 9 failed |
| Full-suite failure classification | Existing Windows-path assumptions; not Phase 15 regressions |
| XML/resource reference check | PASS |
| Hardcoded UI color check | PASS |
| PowerShell interactive/append policy static check | PASS, 73 scripts parsed |

The complete Windows test suite must still be run by `phase15_apply_and_gate.ps1`. The Linux full-suite result is not represented as a Windows PASS.

## Package verification

| Output | Result |
|---|---|
| `artifacts/publish/net48` | PASS |
| `artifacts/publish/net8.0-windows` | PASS |
| `artifacts/publish/net10.0-windows` | PASS |
| `artifacts/automation` | PASS |
| Embedded ribbon icons | 5/5 present in MainAddIn assembly resources |
| Required add-in files | PASS for every publish target |

## Ribbon contract

- Tab: `ExpertExportTab`, display name `Expert Export`, KeyTip `X`, non-contextual standard tab.
- Panels: Export, Help, Feedback.
- Quick Export visibility: Part, Assembly, Drawing only.
- Other commands: ZeroDoc, Part, Assembly, Drawing, Presentation.
- Shortcuts: `Ctrl+Alt+Shift+E`, `Ctrl+Alt+Shift+O`, `Ctrl+Alt+Shift+H`, `Ctrl+Alt+Shift+S`, `Ctrl+Alt+Shift+F`.
- Icons: embedded `Settings.png`, `QuickExport.png`, `Help.png`, `Support.png`, `Feedback.png`.
- Theme: Inventor ribbon host; no hardcoded UI colors in Phase 15 source.

## Runtime verification pending on Windows

The following checks are implemented in `scripts/verification/phase15_ribbon_runtime_verify.ps1` but were not executed in this Linux sandbox:

1. Standard tab exists in ZeroDoc, Part, Assembly and Drawing ribbons.
2. Tab is non-contextual and uses KeyTip `X`.
3. Context-specific Export, Help and Feedback panels exist.
4. Quick Export is hidden in ZeroDoc and visible in Part/Assembly/Drawing.
5. Every command has standard/large icons, tooltip and default shortcut.
6. UI Automation can find the tab and all five buttons.
7. The tab can be invoked from UI Automation.

Install, deploy and runtime gates remain `BLOCKED` until the Windows apply-and-gate script is run.

## Windows gate run — 2026-12-18 14:19 local

The timestamped apply-and-gate runner was executed on Inventor Pro 2027.

| Gate | Result |
|---|---|
| Backup | PASS |
| PowerShell policy | PASS, 73 scripts |
| CI static | PASS |
| Documentation | PASS |
| Restore/build | PASS, 0 warnings / 0 errors |
| Unit tests | PASS, 464/464 |
| Build all TFMs | PASS |
| Publish and smoke | PASS |
| Inno Setup EXE | PASS |
| WiX MSI | PASS |
| MSI install | PASS, exit 0 |
| Deploy 2027 | FAIL, installed DLL hash differed from publish DLL |
| Ribbon runtime | FAIL |
| No hardcoded UI colors | PASS |

The installed DLL was the previous 0.8.6 binary because Windows Installer did not replace an already installed same-version product. The install command now uses `REINSTALL=ALL REINSTALLMODE=vomus`.

The runtime report showed that the standard tab and command definitions existed, but panels, icons, KeyTips and shortcuts were missing. Root cause: `GetType()`-based COM property reflection did not access Inventor COM properties. All ribbon property access was changed to direct typed Inventor interop calls. The corrected source builds cleanly for `net48`, `net8.0-windows` and `net10.0-windows`.

A second full Windows gate run is required before commit/push.

## Operational hotfix — 2026-12-18 12:54 UTC

The first Windows apply-and-gate run failed before source application while creating the repository backup. `Add-FileToZip` passed the root path to `Substring` instead of the prefix length. The repository was not modified.

After that fix, backup passed, but the apply loop exposed the same mistake in its relative-path calculation. The repository was still not modified because the failure occurred before the first copy. The apply loop now uses an explicit package-prefix length.

Focused regression checks passed for both Windows-style paths and for the complete backup/extract/apply sequence (`BACKUP_FUNCTION=PASS`, `WINDOWS_PATH_REGRESSION=PASS`, `APPLY_COPY_REGRESSION=PASS`). The corrected operational script passed the PowerShell parser. The corrected package uses timestamp `20261218_125540`.


## Runtime activation hotfix — 2026-12-18 14:42 local

Inventor Pro 2027 reached the Phase 15 ribbon builder but activation failed with `COMException 0x80004005` while assigning `ButtonDefinition.DefaultShortcut`. The previous `Ctrl+Alt+...` combinations conflicted with existing Inventor accelerator assignments.

The ribbon now uses four-key shortcuts (`Ctrl+Alt+Shift+E/O/H/S/F`). Optional ribbon property writes (shortcut, icons, KeyTips and visibility) are isolated and logged instead of aborting add-in activation. Existing ribbon controls are also refreshed on reactivation instead of being returned early.

Local verification after the hotfix: `net48`, `net8.0-windows` and `net10.0-windows` Release builds PASS with 0 warnings/0 errors; ribbon catalog tests PASS 17/17; all three publish targets and Automation CLI publish PASS. Windows runtime verification is still required.


## Runtime icon COM hotfix — 2026-12-18 15:03 local

The shortcut hotfix deployed successfully (`CABCB01A...`). Activation then reached icon assignment and failed with `InvalidCastException` in `ButtonDefinitionObject.set_StandardIcon`. The managed `IPictureDisp` adapter used `ClassInterfaceType.None`, so Inventor could not obtain an `IDispatch` pointer.

`BitmapPictureDisp` is now public and uses `ClassInterfaceType.AutoDual`. Ribbon property handling also catches `InvalidCastException` and logs it instead of aborting activation.

Local verification after the icon hotfix: all three Release builds PASS with 0 warnings/0 errors; ribbon catalog tests PASS 17/17; all three publish targets PASS. New `net10.0-windows` MainAddIn SHA-256: `77D366E4708BF5CBA0BCCB5330656F1669C31E3C6A085A866774B76C0CDF86B5`. Windows runtime verification is still required.

## Operational evidence

- Audit: `documents/engineering/Phase15-Inventor-Ribbon-Audit-20261218.md`.
- Runtime verifier: `scripts/verification/phase15_ribbon_runtime_verify.ps1`.
- Apply and gate runner: `scripts/operations/phase15_apply_and_gate.ps1`.
- The runner creates timestamped evidence under `D:\www`, writes `Report.txt` and `Summary.json`, and copies the final report to the clipboard.
## Native OLE icon hotfix — 2026-12-18 15:19 local
The AutoDual managed `IPictureDisp` adapter was accepted by the property setter but rejected by `ControlDefinitions.AddButtonDefinition` with `E_INVALIDARG`. The adapter was replaced with a native OLE picture created by `oleaut32!OleCreatePictureIndirect`. Icons are no longer passed to `AddButtonDefinition`; they are assigned after the button definition exists, so optional icon failures cannot abort activation.

Build verification: net48, net8.0-windows and net10.0-windows MainAddIn builds passed with 0 warnings and 0 errors. The net10.0-windows publish hash for this hotfix is `0887C291DD9475F170A9DEB5ED4EB137CFBE57B5BD6CC9787CBA08D4A9094763`. Windows runtime verification remains required.

## AxHost OLE picture hotfix — 2026-12-18 16:23 local

The native `OleCreatePictureIndirect` P/Invoke returned a COM object that .NET could not cast to the referenced `stdole.IPictureDisp` type (`InvalidCastException` inside the P/Invoke). Diagnostic evidence confirmed the deployed DLL hash was correct and that activation failed before any tab or panel was created.

`BitmapPictureDisp` now calls the Windows Forms `AxHost.GetIPictureDispFromPicture` factory through reflection because the helper is internal. The returned native OLE picture is passed to Inventor as `object` through the COM property setter, avoiding a dependent cast to a specific `stdole` interop assembly identity. Icon assignment remains optional and logged.

The runtime verifier now waits up to 60 seconds for the standard tab, records the fresh activation log in timestamped evidence, and fails if the new activation segment contains `Activate: FAIL` or no `Activate: PASS`.

Local verification: `net48`, `net8.0-windows` and `net10.0-windows` MainAddIn builds passed with 0 warnings and 0 errors. The new `net10.0-windows` MainAddIn SHA-256 is `E4D3CA190E48099F451CB67748E06B5087C28A5D931AC054E6E0F769A0B57C2C`. Package integrity, embedded ZIP hash, required references and PowerShell parser checks passed. Windows runtime verification remains required.

## Native pointer picture and override shortcut hotfix — 2026-12-18 16:36 local

The first clean MSI install passed source/build/test/package/install gates: 464/464 unit tests, all publishes, Inno Setup EXE, WiX MSI, clean MSI exit 0, and installed DLL hash equal to the Windows publish hash `6242FD2647FF81CBC4DF3BC44EAA0B2CDD8A28471FCB3C5D74CFDF4018C1E78D`.

Runtime then created the standard tab and Export/Help panels, but icon assignment through the internal `AxHost` factory failed, shortcut assignment through `DefaultShortcut` returned `E_FAIL`, and activation stopped before the Feedback command was created.

`BitmapPictureDisp` now calls `OleCreatePictureIndirect` with an `IntPtr` out parameter and wraps the returned native picture with `Marshal.GetObjectForIUnknown`. This avoids the failing cast to a specific `stdole.IPictureDisp` interop identity while still passing the native OLE picture to Inventor as a COM object. Shortcut assignment now uses `ControlDefinition.OverrideShortcut`, the add-in override mechanism, instead of `DefaultShortcut`. Runtime verification checks `OverrideShortcut`.

Local verification: all three MainAddIn Release builds passed with 0 warnings and 0 errors. The new Linux `net10.0-windows` publish hash is `C1CFB570C947898804AF12E19C6D9E73BF286BAA66E58EB93DB7C3DE54FDA00F`. Windows runtime verification is required.

## COM collection enumeration and typed OLE picture hotfix — 2026-12-18 16:42 local

The native-pointer hotfix proved that `OverrideShortcut` works: runtime reported `Alt+Ctrl+Shift+O` and `Alt+Ctrl+Shift+H`. The fresh activation log identified the remaining activation blocker:

- `RibbonBuilder.FindPanel` cast `Inventor.RibbonPanels` to `System.Collections.IEnumerable`; Inventor 2027 returned `0x80070057 (E_INVALIDARG)` for `DISPID_NEWENUM`.
- Native `OleCreatePictureIndirect` still produced `InvalidCastException` while converting the picture to a managed COM object.

Changes:

- All ribbon/control definition collections are enumerated with COM `Count` and `Item(index)` instead of `IEnumerable`.
- `OleCreatePictureIndirect` uses `PreserveSig=true`, explicit HRESULT validation, and `Marshal.GetTypedObjectForIUnknown(..., typeof(stdole.IPictureDisp))`.
- `StandardIcon` and `LargeIcon` receive the typed `stdole.IPictureDisp` directly.
- Runtime runner copies both the fresh and full activation logs into the clipboard bundle.

Verification: net48, net8.0-windows and net10.0-windows builds each passed with 0 warnings and 0 errors. Linux net10.0-windows publish DLL SHA-256: `71AD50046D8A9B5F0CFEFEF639869E037AF83289774DF4B96CAF5E3324407D40`. Windows runtime verification remains pending for this candidate.

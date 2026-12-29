# Phase 14 Inventor Theme Evidence — 2026-12-18

- Timestamp UTC: 2026-12-18T11:15:07.9465175Z
- Source HEAD before commit: f377a4dae695aff6504d98d39bc158ad6d532103
- Version: 0.8.6
- Source verification: PASS
- Unit tests: 452/452 passed; 0 failed
- Release build: 0 warnings / 0 errors
- Package: PASS
- MSI install: PASS
- Runtime deployment: PASS (clean manual copy of current net10.0-windows publish output)
- Inventor 2027 export regression runtime: PASS
- Automated local UI automation bridge + UI Automation/native HWND fallback + PrintWindow/BitBlt theme runtime: PASS
- Screenshots captured: 25
- Custom theme runtime: SKIPPED_NO_CUSTOM_THEME
- MSI SHA256: EE7686B7B0CDFF0223089EA06B5E040C1747954FA6DEF47B54B3998A442CC96E
- Expected/deployed MainAddIn SHA256: 48CCE3E7D6E757EA205DE47548A17355BB3C27D8A953E95049FD249FB270D928
- Theme runtime evidence root: D:\www\ExpertExport-Phase14-Final-20261218_120803\theme-runtime\ExpertExport-Phase14-Theme-Runtime-20261218-120930-463

## Theme source and mapping

| UI resource | Inventor source |
|---|---|
| Window background | `ThemeManager.GetComponentThemeColor("ApplicationFrame.BackgroundColor")`, then `ActiveColorScheme.ScreenColor` |
| Control background | `ThemeManager.GetComponentThemeColor("BrowserPane.BackgroundColor")`, then derived from Inventor screen colors |
| Foreground | `ThemeManager.GetComponentThemeColor("BrowserPane._TextColor")`, then contrast derived from Inventor background |
| Accent / selection | `ActiveColorScheme.PrimarySelectColor`, then `HighlightColor` |
| Border / secondary / header | Derived only from Inventor ThemeManager and ActiveColorScheme values |
| Success / warning / error | Inventor preview/selection colors when exposed; otherwise API-color-derived variants |
| Font family / size | `Application.GeneralOptions.TextAppearance` and `TextSize` |
| High Contrast | Windows system colors; no hardcoded RGB |

## Runtime theme matrix

| Theme | API theme name | Color scheme | Window background | Accent | Result |
|---|---|---|---|---|---|
| LightTheme | LightTheme | Dark | #FF191F25 | #FF0094FF | PASS |
| DarkTheme | DarkTheme | Dark | #FF191F25 | #FF0094FF | PASS |

## Automated window coverage

- Inventor launch and test-document open through UI Automation and Inventor API.
- Main, Onboarding, Local Insights Notice, Queue, Automation, Diagnostics, About, Help, Support Bundle, Feedback, Screen Region Selection, Export Scope and Quick Export Status windows.
- Menu-owned dialogs are opened through the environment-gated local UI automation bridge; native HWND lookup is the fallback when UIA does not expose a WPF dialog.
- PrintWindow capture with BitBlt fallback and client-area background pixel comparison.
- Accent and foreground pixel presence checks on the main window.
- Light and Dark are mandatory runtime themes; an installed custom theme is captured when available.

## Test coverage

- ThemeManager colors are applied without replacement.
- Custom selection colors produce matching overlay RGB and deterministic alpha.
- Missing Inventor colors use the system palette and do not claim an API source.
- Foreground contrast follows dark and light Inventor backgrounds.
- Existing 452 unit tests remain part of the Phase 14 source gate.

## Analysis and follow-up

- No RGB palette is hardcoded in UI XAML or runtime UI code; all normal theme colors originate in Inventor APIs or are derived from those values.
- The five-second refresh and system-preference notifications update already open windows after a theme change.
- The local UI automation bridge is disabled unless `EXPERTEXPORT_ENABLE_LOCAL_AUTOMATION=1` is inherited by Inventor.
- High Contrast, DPI, Narrator, Magnifier and screen-reader runtime sign-off remain Phase 22 work; Phase 14 preserves system-color and layout-rounding support.
- Inventor 2022–2026 still require separate clean-VM evidence; this phase proves Inventor 2027 runtime only.
- No tag or release was created.

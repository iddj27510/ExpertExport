# Expert Export — Phase 6 Manual Verification Checklist

Updated: 2026-12-17
Current source version: v0.8.6
Rule: PASS is recorded only after the check was executed on the modified source. N/A requires a formal reason in the sign-off.

## Automated evidence

| Check | Status | Evidence |
|---|---|---|
| Phase 6 source verification | PASS | D:\www\ExpertExport-Phase6-Source-20261217-113442-008 |
| Inventor 2027 runtime verification | PASS | D:\www\ExpertExport-Phase6-Runtime-20261217-113644-587 |

## Inventor 2027 functional checks

| Check | Expected result | Status | Evidence |
|---|---|---|---|
| DXF positive export | Succeeded and verified | PASS | D:\www\ExpertExport-Phase6-Runtime-20261217-113644-587 |
| STEP AP214 positive export | Succeeded and verified | PASS | D:\www\ExpertExport-Phase6-Runtime-20261217-113644-587 |
| Empty fixture | `E_DXF_NO_GEOMETRY`, no DXF | PASS | D:\www\ExpertExport-Phase6-Runtime-20261217-113644-587 |
| Queue persistence | Jobs visible after restart | PASS | D:\www\ExpertExport-Phase6-Runtime-20261217-113644-587 |
| Queue cancel | Terminal canceled state | PASS | D:\www\ExpertExport-Phase6-Runtime-20261217-113644-587 |
| Quick Export | Active document exported with saved settings | PASS | D:\www\ExpertExport-Manual-0.8.6-20261217-114435\QuickExport-UIA-20261217-115302-204 |
| Watch Folder | New supported file detected and exported | PASS | D:\www\ExpertExport-Manual-0.8.6-20261217-114435\WatchProjectContext-20261217-163725-554 |
| Scheduling | Configured schedule triggers export | PASS | D:\www\ExpertExport-Manual-0.8.6-20261217-114435\Scheduling-Delivery-20261217-164958-460 |
| Delivery packaging | ZIP contains expected outputs | PASS | D:\www\ExpertExport-Manual-0.8.6-20261217-114435\Scheduling-Delivery-20261217-164958-460 |
| Reset to Defaults | Confirmation, backup, defaults restored | PASS | D:\www\ExpertExport-Smart-Reset-Onboarding-0.8.6-20261217-173855-107 |
| Escape | Main Expert Export window closes | PASS | D:\www\ExpertExport-Smart-Reset-Onboarding-0.8.6-20261217-173855-107 |
| Onboarding | Dismissal persists after X and Escape | PASS | D:\www\ExpertExport-Smart-Reset-Onboarding-0.8.6-20261217-173855-107 |

## Offline check

Status: PASS.

Evidence: D:\www\ExpertExport-Manual-0.8.6-20261217-114435\OfflineExport-20261217-174155-785

The check confirms export, queue processing and verification without account, activation, telemetry or cloud errors.

## Accessibility checks

| Check | Expected result | Status | Evidence |
|---|---|---|---|
| DPI 150% | No clipped controls; usable layout | PASS | D:\www\ExpertExport-Manual-0.8.6-20261217-182324-394\DPI150-20261217-182324-394 |
| DPI 200% | No clipped controls; usable layout | PASS | D:\www\ExpertExport-Manual-0.8.6-20261217-190440-684\DPI200-20261217-190440-684 |
| High Contrast | System colors applied; readable focus | PASS | D:\www\ExpertExport-Manual-0.8.6-20261217-185719-066\HighContrast-20261217-185719-066 |
| Keyboard only | Tab order and shortcuts usable | PASS | UIA control/role evidence in the accessibility evidence directories |
| Screen reader | Automation names and live status announced | N/A | Screen reader transcript testing with NVDA was not completed. The user elected to proceed without NVDA. Accessibility evidence is limited to UIA control/role checks, DPI 150%/200% and High Contrast. |

## Installer lifecycle

| Check | Status | Evidence |
|---|---|---|
| Fresh install | PASS | D:\www\ExpertExport-InstallerLifecycle-v086-20261217-114136-941 |
| Upgrade | PASS | D:\www\ExpertExport-InstallerLifecycle-v086-20261217-114136-941 |
| Repair | PASS | D:\www\ExpertExport-InstallerLifecycle-v086-20261217-114136-941 |
| Reinstall | PASS | D:\www\ExpertExport-InstallerLifecycle-v086-20261217-114136-941 |
| Uninstall | PASS | D:\www\ExpertExport-InstallerLifecycle-v086-20261217-114136-941 |
| Settings preservation | PASS | D:\www\ExpertExport-InstallerLifecycle-v086-20261217-114136-941 |

## Compatibility matrix

| Target | Status | Reason |
|---|---|---|
| Inventor 2027 / Windows 11 | PASS | D:\www\ExpertExport-Phase6-Runtime-20261217-113644-587 |
| Inventor 2022–2026 | N/A | Release 0.8.6 claims Inventor 2027 only. |
| Windows 10 | N/A | Release 0.8.6 claims Windows 11 only. |
| Apprentice Server installed branch | N/A | Not a claimed runtime target. |
| Production signing | N/A | Free unsigned distribution; no paid certificate. |

## Publisher approval

Status: PASS.

The user explicitly approved publisher release 0.8.6.

## Release rule

Do not create a new tag or release until every required check has timestamped evidence from the modified source, the Phase 6 sign-off is PASS, the Phase 7 release gate is PASS and the user explicitly approves publication.
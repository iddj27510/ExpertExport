# Apprentice Server installation assistant — V1 boundary

Updated: 2026-12-28
Owner: ExpertExport maintainers
Status: CURRENT_INSTALLED_BRANCH_SMOKE_PASS

## Purpose

Inventor Apprentice Server is an optional Autodesk Inventor COM component for read-only, headless document inspection. Expert Export V1 does not activate Apprentice COM. The assistant exists only to help the user install, register or repair Apprentice Server when they choose to use it with other tools.

The normal Expert Export add-in already runs inside Inventor and does not require Apprentice Server. Installing Apprentice Server does not enable a runtime Apprentice branch in Expert Export V1.
## Entry points

- About > Apprentice Server > Install / repair assistant.

The Help and Sys entry points documented in earlier revisions are not implemented in V1.
## Assisted flow

1. Select the Inventor year, 2022 through 2027.
2. Open the matching official Autodesk support article.
3. Download the official Autodesk installer. For 2022 and 2023 this may be the Inventor View package that includes Apprentice Server.
4. Select the downloaded executable.
5. Verify its Authenticode signature. Installation is enabled only for a valid Autodesk publisher and trusted certificate chain.
6. Run the installer. The user must accept the Autodesk EULA and approve UAC.
7. If COM registration is still missing, run `ApprenticeRegSvr.exe /install` with administrator rights.
8. Verify COM registration for `Inventor.ApprenticeServer` and installation status. Expert Export V1 still reports the runtime Apprentice probe as `DISABLED`; this is expected and must not be reported as an installed-branch runtime PASS.
9. Copy the local report if support is needed.

## Requirements and disk space

For Inventor Apprentice Server 2027, Autodesk requires Windows 11 64-bit, current updates and administrator rights. Autodesk lists 2.2 GB installed, including 1.0 GB on the system drive. Allow 4-5 GB free for the download and temporary files. A restart may be required.

Requirements for 2022-2026 vary by release and must be checked on the matching Autodesk page.

## Safety boundaries

- No Autodesk installer is embedded in Expert Export.
- No EULA acceptance or UAC prompt is bypassed or hidden.
- No installer runs before a valid Autodesk Authenticode signature is detected.
- Apprentice remains optional and never affects add-in activation or export authority.
- Expert Export V1 does not instantiate Apprentice COM.
- No document content is uploaded.

## Verification status

Service and WPF window tests cover official Autodesk page mapping, 2027 requirements, unsigned/missing installer rejection, UAC start information, window state and the V1 disabled COM boundary.

Installed-branch install/repair assistant smoke is PASS on Apprentice Server 2027. The assistant detects `Inventor.ApprenticeServer`, finds `ApprenticeRegSvr.exe`, verifies registration and keeps the runtime Apprentice probe `DISABLED`. Apprentice COM runtime probing remains outside the V1 claim.

## Manual Windows/Inventor UI smoke
## Manual Windows/Inventor UI smoke

Status: PASS

Reason: Windows/Inventor 2027 UI smoke passed after adding Win32 top-level window discovery to the UIAutomation test module and correcting the assistant UIA name selector.

Evidence: D:\projects\Autodesk\Add-in\ExpertExport\.local-evidence\ExpertExport-FinalSmoke-20261224_180938\ExpertExport-ApprenticeAssistantUiSmoke-20261224_180946

Next step: commit the verified source, test and documentation changes after review; request explicit approval before push, tag, release, installer publication or Marketplace submission.
## V1 runtime boundary

Expert Export V1 intentionally does not load Apprentice COM. Installing Apprentice Server does not enable a runtime Apprentice branch in Expert Export V1.

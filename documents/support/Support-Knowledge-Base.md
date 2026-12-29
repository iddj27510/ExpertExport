# Expert Export — Support Knowledge Base

Updated: 2026-12-16
Product version under test: **0.7.0-rc.1**
QA target: **v1.0.0**
Release readiness: **V1_RELEASE_READY = FALSE**

This is the canonical support entry point for Expert Export. It explains the current Free and Pro scope, safe diagnostics, troubleshooting and escalation. It is not a release approval, a compatibility guarantee or a manufacturing validation certificate.

## 1. Quick start

1. Install the build that matches the Inventor release year.
2. Start Inventor and open a part, drawing or assembly.
3. Open **Expert Export** from the Inventor ribbon.
4. Select the source and output folder.
5. Choose **DXF** or **STEP AP214**.
6. Review the naming and export options.
7. Run the export and open **Verify**.
8. Review the session summary and output files before production use.

For a first diagnostics run, use a short local output path such as `C:\EE-Test` and a non-customer test model.

## 2. Free and Pro scope

### Free

Existing Free functionality remains Free:

- DXF and STEP AP214 export.
- Manual export queue and cancellation.
- Verify and session summary.
- Filename templates, naming preview and presets.
- BOM reports and local session history.
- Feedback and privacy-safe support bundles.
- Privacy controls, accessibility support and security updates.

No paid account or external service is required for these local Free features.

### Pro

The approved v1.0.0 Pro scope is:

- Watch folder automation.
- Scheduled export.
- Advanced batch rules and automation profiles.
- Delivery and ZIP packaging.
- Priority support.

Pro runtime remains blocked until a valid Pro licence is available. Do not force, simulate or report Pro activation without valid entitlement evidence. A missing licence is expected behavior, not an export failure.

## 3. Installation and updates

1. Close Inventor before installing, repairing or uninstalling.
2. Use the installer for the correct Inventor release year.
3. Keep the matching `ExpertExport-<year>` folder under `C:\ProgramData\Autodesk\ApplicationPlugins`.
4. Restart Inventor after installation or repair.
5. Confirm the loaded version in **Apps & features** and the Expert Export UI.

The current EXE and MSI are not digitally signed. Windows SmartScreen or antivirus software may show additional warnings. Only install packages obtained from a trusted publisher source. Production signing remains an open release gate.

Inventor 2027 on Windows 11 has recorded runtime evidence. Inventor 2022-2026 and Windows 10 are **NOT VERIFIED** for v1.0.0. Successful multi-target builds do not prove runtime compatibility.

## 4. Export and Verify

### DXF

- Confirm that the output folder exists and is writable.
- Confirm that the output filename is unique and not locked.
- Use a short local path when diagnosing path-length problems.
- Review units, layers and selected geometry before production use.

### STEP AP214

- Confirm that **STEP AP214** is selected.
- Confirm that the source document is saved and active.
- Review the exported schema and geometry in the target CAD system.

### Verify scope

Verify checks exchange-file structure and basic geometric sanity, including finite coordinates, positive radii, entity references and non-zero geometry bounds.

Verify is **geometric-sanity validation only**. It is not a full CAD-kernel BRep or manufacturing validator. It does not prove dimensional accuracy, topology, watertightness, tolerances, material behavior or shop-standard compliance. Always review exported files in the target CAD/CAM workflow.

## 5. Automation and licensing

- Watch folder, schedules, advanced automation profiles, delivery packaging and priority support are Pro capabilities.
- If the UI shows that Pro is unavailable, confirm that a valid Pro licence has been issued and imported.
- Do not edit licence files or activation state to bypass the gate.
- Autodesk App ID and live entitlement are not configured for the current development baseline.
- Free exports must continue to work without Pro activation.

For a licensing issue, record the visible status message, product version, Inventor version and time of the failure. Do not send private keys, licence files or account credentials.

## 6. Troubleshooting

| Symptom | Safe checks |
|---|---|
| Expert Export is missing from the ribbon | Confirm the installed version and matching ApplicationPlugins folder. Run Inventor as administrator once. Review `%TEMP%\ExpertExport_Activate.log`. Repair or reinstall, then restart Inventor. |
| Inventor crashes at startup | Disable the add-in, capture the activation log, update only from a trusted package and report the exact Inventor build. Do not send customer documents. |
| Auto Collect finds no candidates | Confirm the source type. Use **Folder Scan** with an explicit folder. Enable subfolders only when needed. Review the **Issues** panel. |
| DXF export fails | Check output permissions, free disk space, locked files and disconnected network drives. Try `C:\EE-Test`. Review `%TEMP%\ExpertExport_Export.log`. |
| STEP export fails | Confirm the source is saved, the document is active and STEP AP214 is selected. Try a local output folder and review `%TEMP%\ExpertExport_Export.log`. |
| Verify fails | Confirm the output still exists, is non-empty and was not modified after export. Re-export after source changes. Review `%TEMP%\ExpertExport_Verify.log`. |
| Output name collision | Use unique filename tokens or a separate output folder. Review the naming preview before exporting. |
| Long-path failure | Prefer shorter output folders. Expert Export stages some long outputs through temp, but the final path must still be valid. |
| Queue item remains queued | Confirm Inventor is responsive, the source document is available and the output folder is writable. Cancel and retry one item to isolate the failure. |
| Pro controls are unavailable | Confirm valid Pro entitlement. Do not simulate activation. Continue to use the Free export path and report the visible status. |
| Support ZIP creation fails | Check temp-disk space and permissions. Close the Support window and retry. Do not copy logs into a public issue. |
| UI text is clipped | Record Windows scaling, display resolution and a screenshot without customer data. Manual DPI sign-off is still pending. |
| Keyboard or screen-reader issue | Record the control name, focus order, expected result and actual result. Manual screen-reader sign-off is still pending. |

## 7. Diagnostics and support bundle

1. Reproduce the problem once and record the exact steps.
2. Open **Expert Export → Support**.
3. Review the preview and privacy warning.
4. Enable the safe settings summary only if comfortable sharing the listed options.
5. Choose **Create ZIP**.
6. Review the contents and remove anything sensitive.
7. Choose **Copy email draft** and attach the reviewed ZIP privately.

The bundle can include recent logs, installed `.addin` manifests, basic environment information, an optional safe settings summary, a SHA256 manifest and support instructions. Logs may contain local paths and document names.

The bundle does not automatically include Inventor models, drawings, exported DXF/STEP files, presets, raw settings, clipboard content, screenshots or telemetry uploads. Never publish support bundles or customer data.

Telemetry is OFF by default and production telemetry upload is inactive in the current baseline.

## 8. What to include in a support request

- Expert Export version and installer filename.
- Inventor release and build.
- Windows edition and build.
- Exact reproduction steps.
- Expected result and actual result.
- Whether the issue occurs with a new empty test project.
- Support ZIP filename and SHA256.
- Relevant log excerpt with private paths removed.
- For UI issues: scaling, DPI, High Contrast state and assistive technology.

Send support requests to **iddjiddj1@gmail.com**.

Suggested subject: `Expert Export support - YYYY-MM-DD - short problem summary`

No response-time or priority-support guarantee is made until the commercial support terms are approved.

## 9. Privacy and security

- Review support bundles before sending.
- Do not send customer models, drawings, private keys, licence files, credentials or raw settings unless explicitly requested through a secure channel.
- Treat log paths and document names as confidential.
- Telemetry is OFF by default.
- Report suspected security issues privately to the support address; do not publish exploit details or customer data.

## 10. Accessibility

Automated checks cover AutomationId, accessible names, focusability, Tab navigation and live status. Manual 150%/200% DPI, High Contrast and screen-reader sign-off remain pending for v1.0.0. Automated checks are not a substitute for those manual gates.

## 11. Release and compatibility truth boundary

- `V1_RELEASE_READY = FALSE`.
- Pro automation runtime is blocked until a valid Pro licence is supplied.
- Inventor 2022-2026 and Windows 10 clean-VM evidence is pending.
- Manual VM-01..VM-18, DPI, High Contrast and screen-reader checks are deferred to the final phase.
- Production signing, Autodesk App ID/live entitlement and publisher legal approvals remain open.
- No tag, GitHub release or Autodesk submission is authorized by this document.

## 12. Related documents

- [Support instructions](Support-Instructions.md)
- [Troubleshooting guide](Troubleshooting.md)
- [Support email workflow](Support-Email-Workflow.md)
- [Known issues](Known-Issues.md)
- [Privacy policy](../legal/Privacy-Policy.md)
- [EULA](../../ExpertExport/documents/legal/EULA.md)
- [Release gate matrix](../../ExpertExport/documents/archive/testing/Release-Gate-Matrix-v1.0.0-20261216.md)
- [Current status](../CURRENT-STATUS-20261216.md)

HISTORICAL V0.3.1 RELEASE PLAN. Current release evidence is under documents/releases/v0.6.0/.

# Expert Export v0.3.1 — Release Readiness Plan

Updated: 2026-12-14
Current status: release candidate, unsigned, private repository

## Ordered execution plan

### Phase 0 — External confirmation
- [ ] Autodesk confirms whether unsigned EXE/MSI packages are accepted.
- [ ] Autodesk confirms whether it signs or repackages installers.
- [ ] Record the official answer.

Status: PENDING AUTODESK RESPONSE

### Phase 1 — Legal and publisher documentation
- [x] Privacy Policy factual/technical review.
- [x] Privacy Policy publisher identity and contact.
- [x] Unsigned release notice.
- [x] Autodesk submission question.
- [x] Marketplace listing draft.
- [x] EULA draft.
- [x] Autodesk trademark disclaimer.
- [x] Third-party notices draft.
- [ ] Complete third-party component inventory.
- [ ] Confirm EULA license model and governing law.
- [ ] Obtain legal review or document publisher self-review.
- [ ] Set effective dates.

Status: IN PROGRESS

### Phase 2 — Installer and upgrade verification

**Phase 2 result: PASS (2026-12-13).** EXE and MSI upgrade v0.3.0 → v0.3.1, repair/reinstall, uninstall, settings preservation, stale-file cleanup, and original-state restore all passed.
Evidence: documents/releases/v0.3.1/Installer-Lifecycle-20261213-205954.txt and .json.
Clean application-state rerun: not required because installer sources and release installer binaries were unchanged after the earlier EXE/MSI 20/20 PASS runs.
- [x] Upgrade v0.3.0 to v0.3.1.
- [x] Uninstall v0.3.1.
- [x] Repair or reinstall v0.3.1.
- [x] Verify no stale files remain.
- [x] Verify settings migration behavior.
- [x] Repeat EXE and MSI clean application-state tests if installer changes.

Fresh v0.3.1 local Inventor 2027 lifecycle rerun: PASS (2026-12-14), including clean application-state install, reinstall/repair, upgrade, uninstall and exact original-state restore. Evidence: documents/releases/v0.3.1/Local-Lifecycle-And-Runtime-20261214.txt.

Status: LOCAL PASS; clean-VM lifecycle remains NOT RUN

### Phase 3 — Edge-case and negative testing
- [x] Missing output folder.
- [x] Unwritable output folder.
- [x] Read-only output file.
- [x] Locked output file.
- [x] Disk full simulation where practical.
- [x] Long paths.
- [x] Unicode and diacritics.
- [x] UNC and network paths.
- [x] OneDrive-synced folders.
- [x] Reserved Windows filenames.
- [x] Case-insensitive collisions.
- [x] Cancel during export.
- [x] Inventor closes during export.

Status: COMPLETE — PASS (2026-12-13)

Evidence: documents/releases/v0.3.1/Phase3-Summary-20261213-220031.txt

### Phase 4 — Data integrity and DXF validation
- [x] Hash source documents before and after workflow.
- [x] Prove source documents are unchanged.
- [x] Validate DXF in AutoCAD or another independent reader.
- [x] Verify units, layers, colors, linetypes, orientation, and closed profiles.
- [x] Test Verify against valid, corrupt, missing, and empty DXF files.

Status: COMPLETE — PASS (2026-12-13)

Evidence: documents/releases/v0.3.1/Phase4-Summary-20261213-221550.txt

### Phase 5 — Support and diagnostics
- [x] Support bundle with user preview.
- [x] Log rotation and size limits.
- [x] Privacy-safe support instructions.
- [x] Troubleshooting guide.
- [x] Known issues page.
- [x] Support email workflow.

Status: COMPLETE — PASS (2026-12-14)

Evidence: documents/releases/v0.3.1/Phase5-Summary-20261214-074453.txt

### Phase 6 — UX and localization
- [x] Automatic UI language matching Inventor's 13 language packs via Windows UI culture; English fallback.
- [x] Keyboard navigation.
- [x] Screen reader review.
- [x] High contrast and DPI scaling.
- [x] Clearer status and error messages.
- [x] First-run onboarding.

Status: COMPLETE — PASS (2026-12-14)

Evidence: documents/releases/v0.3.1/Phase6-Summary-20261214-082415.txt

### Phase 7 — Compatibility and clean environment
- [ ] Inventor 2022–2026 runtime tests.
- [ ] Windows 10 test.
- [ ] Clean VM test.
- [ ] Large batch and long-session tests.
- [ ] Antivirus and SmartScreen behavior documented.

Status: PARTIAL - fresh EXE/MSI and CleanVM kit ready; Inventor 2022-2026, Windows 10 and clean-VM runtime BLOCKED BY AVAILABLE ENVIRONMENT

### Phase 8 — Distribution
- [ ] Trusted signing when financially possible.
- [ ] Marketplace assets: icon, screenshots, help page.
- [ ] Final EULA and Privacy Policy.
- [ ] Final package verification.
- [ ] Submit to Autodesk.
- [ ] Publish only after approval.

Status: PENDING

## Principles

- Do not claim untested compatibility.
- Do not present self-signed signatures as trusted.
- Do not silently overwrite user files.
- Do not upload telemetry or support logs without clear disclosure and consent.
- Prefer reliable, testable features over a long untested feature list.


Phase 7 package evidence: documents/releases/v0.3.1/Phase7-Package-20261214-084057.txt


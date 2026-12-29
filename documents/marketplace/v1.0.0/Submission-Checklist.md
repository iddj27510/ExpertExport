# Autodesk submission checklist

## Product and QA gates

- [ ] Build 0 warnings / 0 errors.
- [ ] All automated tests pass.
- [ ] CI static/security/docs pass.
- [ ] Inventor 2027 bundle runtime passes.
- [ ] MSI/EXE lifecycle passes.
- [ ] Inventor 2022–2026 clean VM runtime passes.
- [ ] Windows 10 clean VM runtime passes.
- [ ] Manual VM-01..VM-18 sign-off passes.
- [ ] DPI 150%/200% sign-off passes.
- [ ] High Contrast sign-off passes.
- [ ] Screen-reader sign-off passes.

## Commercial and legal gates

- [x] Free/Pro feature split and Pro scope approved.
- [ ] Autodesk confirms the supported Free + subscription listing structure, or a separate Free distribution channel is approved.
- [ ] Pro monthly and yearly prices approved.
- [ ] Autodesk payout/tax setup complete.
- [ ] EULA approved.
- [ ] Privacy notice approved.
- [ ] Third-party notices approved.
- [ ] Support URL live.
- [ ] Privacy URL live.

## Technical publication gates

- [ ] Production code-signing certificate obtained.
- [ ] MSI and EXE signed.
- [ ] Final bundle hash recorded.
- [ ] Final installer hashes recorded.
- [ ] Autodesk App ID assigned.
- [ ] App ID configured in source.
- [ ] Live entitlement positive/negative tests pass.
- [ ] Offline lease and expiry tests pass.
- [ ] Store-downloaded package tested on a clean machine.

## Approval gates

- [ ] Publisher explicitly approves Autodesk submission.
- [ ] Publisher explicitly approves any tag or GitHub release.
- [ ] Final store copy and media approved.
- [ ] `V1_RELEASE_READY` set to `TRUE` only after all required gates pass.

Current status: **NOT READY — remaining gates are open.**


## Handoff boundary — 2026-12-16

The source-only AI handoff is not a submission package. It contains no EXE or MSI and does not authorize tagging, release or Autodesk submission.

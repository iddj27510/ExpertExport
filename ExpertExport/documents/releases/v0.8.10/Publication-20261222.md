# Expert Export v0.8.10 — Publication Evidence

Published: 2026-12-22

## Release identity

- Release: https://github.com/iddj27510/Expert-Export/releases/tag/v0.8.10
- Tag: `v0.8.10`
- Tag commit: `bf8f845250c42291524df70ddff1829fe56e89a8`
- Release-preparation commit: `ab2e2632a8c8da1167e2e7ae15d5f65adb6ff5d7`
- P0B implementation commit: `09c97eb830a1a4ebb41b9c5ab6a0372e9256204a`
- Branch: `p0b-closure-20261222_012234`
- Publication mode: manual `gh release create` from locally verified release assets.

## Publication gate

- Phase 7 release gate: **PASS** at `D:\www\ExpertExport-Phase7-ReleaseGate-20261222-143327-925`.
- Version consistency: **PASS**, `0.8.10`.
- Worktree clean at gate: **PASS**.
- Phase 6 source and runtime summaries: **PASS**.
- Manual sign-off: **PASS**, with explicit N/A reasons for unrun checks.
- CI static validation: **PASS**.
- GitHub release asset download and hash comparison: **PASS**.
- Remote verification directory: `D:\www\ExpertExport-v0.8.10-ReleaseVerify-20261222_143605`.

#  Published assets

| Asset | SHA256 |
|---|---|
| `ExpertExport-Release-0.8.10.zip` | `61A6D7EEF974ACE099A55AFD3B04F966C696015D3A231CA974601752E250EE23` |
| `ExpertExport-Setup-0.8.10.exe` | `3D80E89F1680687CE4D7D10681415770388B81643B776EE580696EA8DE7B54BD` |
| `ExpertExport-Setup-0.8.10.msi` | `29F8223CC25B9E9FF6533181E5C24E0A135AE123347C0031E329CB1616ED6213` |
| `SHA256SUMS.txt` | `10D36BF26100FE546E3A16CB9D55BB7D9B573BA19CEC92548A5ED04CD7BFB502` |
| `ExpertExport-0.8.10-EXPECTED.json` | `791C7B8C8FD5F75202C7B3D2FB5CE6B7BB7B463980A82756D0A96AA925156F1E` |
| `ExpertExport-0.8.10-Release-Notes.md` | `F3D91B47348AE9C6CBD9089FEF07315D96B0F8DB8D4615505C1E0D6E44630A7D` |

All six remote assets matched the locally verified files byte-for-byte by SHA256.

#  GitHub Actions note

The tag push created Actions run `51070695872`, but the job did not start because the GitHub account billing/spending limit blocked runner allocation. No workflow step executed and no release was created by Actions. The release was therefore published manually from the local assets that had already passed package, hash and Phase 7 verification.

#  Signing boundary

- EXE and MSI are Authenticode signed with the development self-signed certificate.
- Certificate subject: `CN=Expert Export Development (Self-Signed)`.
- Thumbprint: `67DCDE1885A7EB64420A49D63ACABF3A342C9007`.
- Local signature status: `UnknownError`, because the self-signed root is not trusted by the machine trust provider.
- These binaries are **not production-trusted Authenticode binaries**.
- Production signing remains an open release gate.

## Runtime boundary

- Inventor 2027 on Windows 11: runtime-verified for licence state transitions, Watch lock/unlock/relock and DXF/STEP AP214/PDF/STL export.
- Inventor 2022–2026: build targets only; not runtime-verified.
- Windows 10: not runtime-verified.
- Autodesk Apprentice installed branch: not runtime-verified.
- Inno Setup EXE lifecycle: **PASS, 15/15**.
- WiX MSI build and signature: **PASS**.
- Isolated WiX MSI lifecycle (test-mode): **PASS, 35/35** - install, repair, same-version reinstall, uninstall, payload hashes, cleanup, and production deployment unchanged.
- Post-release MSI source fix: cleanup components now use `Win64="yes"`; new test-mode MSI lifecycle **PASS, 35/35** with Registry64 verification. Published v0.8.10 assets remain unchanged. Evidence: `documents/testing/MsiLifecycle-Registry64-0.8.10-20261222.md`.
- Post-release UI/identity/evidence hardening at commit `184f4f81e2440b97a1e48cd47f5720ec56d05746`: About/Help version and runtime boundary, activation log source commit/deployed DLL hash, and MSI lifecycle **PASS, 36/36** with a hash-verified repository evidence mirror. Published v0.8.10 assets remain unchanged. Evidence: `documents/testing/UiIdentityAndEvidence-0.8.10-20261222.md`.

#  Immutability

`v0.8.10`, its release and all published assets are immutable. Existing v0.8.5–v0.8.9 tags, releases and assets remain unchanged.

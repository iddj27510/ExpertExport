# Installer lifecycle evidence — 2026-12-18

Date: 2026-12-18
Source: Expert Export v0.8.6 remediation snapshot
Environment: Windows 11 Home x64, isolated Inno Setup test mode
Result: **PASS**

## Evidence location

- Gate evidence: `D:\www\ExpertExport-InstallerGate-20261218_195230`.
- Smoke evidence: `D:\www\ExpertExport-InstallerGate-20261218_195230\ExpertExport-InstallerSmoke-20261218-195231`.
- Test AppId: `502814A8-B88D-421C-B6C5-4505401CC429`.
- The test used an isolated AppId and an evidence-directory installation root. It did not replace the user's normal Expert Export installation or settings.

## Contract gate

- Result: **PASS**.
- Passed: **44**.
- Failed: **0**.
- Coverage includes per-user/per-machine scope, previous scope/directory reuse, registry/file/version detection, update, repair, downgrade guard, silent installation, signing, test-mode payload, raw AppId uninstall-key handling, WiX XML contracts and PowerShell parsing.

## Installer build

- Build: **PASS**.
- Installer: `D:\projects\Autodesk\Add-in\ExpertExport\releases\ExpertExport-Setup-0.8.6-Smoke-20261218-195231.exe`.
- Size: **23.56 MB**.
- SHA256: `CE687361ACE0203F81564FBDD2CAD811FA6DC148510DAB68BC49F055BC9E0118`.
- Authenticode status reported by `Get-AuthenticodeSignature`: `UnknownError`.
- Signer: `CN=Expert Export Development (Self-Signed)`.
- Signer thumbprint: `67DCDE1885A7EB64420A49D63ACABF3A342C9007`.
- Timestamp: requested from `http://timestamp.digicert.com`.

`UnknownError` is expected for this isolated development certificate because its root is not trusted by the Windows trust provider. The build accepted it only after verifying the exact development signer subject and thumbprint. This is not production code-signing evidence.

## Lifecycle results

| Check | Result | Evidence |
|---|---|---|
| Test installer build | PASS | exit 0 |
| Test installer exists | PASS | 23.56 MB |
| Fresh install | PASS | exit 0; 6 Inventor payload folders |
| Installed MainAddIn DLL | PASS | `ApplicationPlugins\ExpertExport-2022\InventorExport.MainAddIn.dll` |
| Version marker | PASS | `ApplicationPlugins\ExpertExport-2022\ExpertExport.version` |
| Same-version repair | PASS | exit 0; payload hash `F9F12F86FADB9B642FD9C9613951437A2CB2C174E2FFD56D2C7CA940F9566996` |
| Update from older registry state | PASS | exit 0; 6 folders |
| Silent downgrade blocked | PASS | exit 1 |
| Explicit downgrade allowed | PASS | exit 0 |
| Uninstaller registered | PASS | `ApplicationPlugins\unins000.exe` |
| Clean uninstall | PASS | exit 0; 0 folders |
| Lifecycle summary | PASS | 11 passed, 0 failed |

Test mode installed the complete Inventor 2022–2027 payload matrix so the lifecycle test remains valid on a machine without every Inventor version installed. This proves installer payload and lifecycle behavior; it does not prove Inventor runtime compatibility for those versions.

## Settings preservation

| Settings root | Before SHA256 | After SHA256 | Result |
|---|---|---|---|
| `C:\Users\iddj2\AppData\Local\ExpertExport` | `89B54D65FC45BAA767EAC6E7833041E298BDC368914A9108CF56E68D709CB2D0` | `89B54D65FC45BAA767EAC6E7833041E298BDC368914A9108CF56E68D709CB2D0` | PASS |
| `C:\Users\iddj2\AppData\Roaming\ExpertExport` | `162D4A9B8386DFA9B95C4B7C9E94CA05D8B114A77A57941EF5D966C67EBFB8A3` | `162D4A9B8386DFA9B95C4B7C9E94CA05D8B114A77A57941EF5D966C67EBFB8A3` | PASS |

## Release interpretation

The current source has passed the isolated installer contract and lifecycle gate. The following gates remain before a new commit/push/release decision:

1. Inventor 2022–2026 clean-VM runtime matrix.
2. Final ribbon/runtime re-check after the final deployment.
3. Production signing decision for public distribution.
4. Backup, final source commit/push and explicit release approval.

No tag or release was created by this test.

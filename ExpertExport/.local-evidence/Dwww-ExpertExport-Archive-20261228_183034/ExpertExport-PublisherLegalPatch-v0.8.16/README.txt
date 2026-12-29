EXPERT EXPORT — PUBLISHER / LEGAL DOCUMENTATION PATCH v0.8.16
Prepared: 2026-12-29

CONTENTS
- Apply-ExpertExportPublisherLegalPatch.ps1
- EULA.md
- Privacy-Policy.md
- Listing-Draft.md
- README.txt

PURPOSE
This controlled local patch:
1. Verifies the repository HEAD.
2. Creates a timestamped backup under D:\www.
3. Replaces documents\legal\EULA.md.
4. Replaces documents\legal\Privacy-Policy.md.
5. Replaces documents\marketplace\v1.0.0\Listing-Draft.md.
6. Rebuilds documents\legal\Third-Party-Notices.md from the existing canonical notice and licence files.
7. Updates documents\product\help\index.html with installation, Pro activation, unsigned warning, support, EULA/Privacy links and full EULA/Privacy text.
8. Updates Release-Info and Runtime-Test-Status patch markers and dirty-file counts.
9. Runs git diff --check and Phase 6 with -SkipBuild.
10. Writes a log and copies the summary to the clipboard.

REQUIREMENTS
- Windows PowerShell 5.1 or pwsh.
- Git available in PATH.
- Repository: D:\projects\Autodesk\Add-in\ExpertExport
- Expected HEAD: bcc24b4dbb12cd35356d93a76a664740bd3ad946
- Existing files:
  - documents\legal\Third-Party-Notices-v1.0.0.md
  - documents\legal\Third-Party-Licenses-v1.0.0.txt
  - documents\product\help\index.html
  - documents\Release-Info.txt
  - documents\testing\Runtime-Test-Status.txt

RUN
Extract the ZIP to a folder, open PowerShell, then run:

powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'D:\www\ExpertExport-PublisherLegalPatch-v0.8.16\Apply-ExpertExportPublisherLegalPatch.ps1'

If the extracted folder is elsewhere, replace the path above.

RESULT
- RESULT=PASS means git diff --check and Phase 6 -SkipBuild passed.
- RESULT=FAIL means inspect the log printed by the script.
- The script stops without changes if HEAD does not match.

IMPORTANT
- This patch does NOT commit, push, tag, release, build an installer, deploy or publish.
- EULA and Privacy Policy remain DRAFT until qualified legal review and effective date approval.
- Public EULA/Privacy pages must be updated after legal approval.
- Marketplace media assets are still missing.
- Real AppBundle installer test, final binary vulnerability scan and Windows support decision remain open.
- Do not submit to Marketplace until all P0 gates are closed.

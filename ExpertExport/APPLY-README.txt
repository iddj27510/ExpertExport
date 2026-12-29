EXPERT EXPORT - CURRENT APPLY NOTE
Updated: 2026-12-28T21:32:55Z
Repository: D:\projects\Autodesk\Add-in\ExpertExport
Current source HEAD: bcc24b4dbb12cd35356d93a76a664740bd3ad946
Current branch: docs/sync-dirty-markers-20261228_193408
Worktree: DIRTY | tracked=30 | untracked=4 | total=34

Do not apply a new patch on a released tag. Do not switch, reset, clean, stash or discard the current dirty worktree.

The old codequality/v0.8.8 and InventorDocumentCollector split instructions are historical. The Phase 15 ribbon verifier listed in changed-files.json is already included in the current HEAD. Phase 15 ribbon runtime: PENDING. Clean HEAD build/test: PENDING_CLEAN_HEAD.

Safe apply sequence for a new approved patch:

1. Create a timestamped backup of the exact affected files.
2. Record git status, HEAD and branch before applying.
3. Apply only the approved file set. Do not overwrite unrelated dirty changes.
4. Run dotnet restore and build from the repository root.
5. Run format verification, Engine tests and UI tests on Windows.
6. Run Windows Steps 1-3 in order and stop on the first non-PASS.
7. Preserve Report.txt, Summary.json, logs, exit codes and clipboard readback.
8. Do not commit, push, tag, release, deploy, build installers/AppBundle, sign, export private keys or submit to Marketplace without separate explicit approval.

Commands:

Set-Location 'D:\projects\Autodesk\Add-in\ExpertExport'
git status --short
git rev-parse HEAD
git branch --show-current
dotnet restore ExpertExport.sln --locked-mode
dotnet build ExpertExport.sln -c Release --no-restore -p:TreatWarningsAsErrors=true -p:NuGetAudit=false
dotnet format analyzers ExpertExport.sln --verify-no-changes --no-restore --severity warn

Clean HEAD build/test must run in a separate temporary clone. The current dirty worktree must not be cleaned or reset.

param(
    [Parameter(Mandatory)][string]$Message,
    [ValidateSet("feat", "fix", "docs", "refactor", "chore", "test", "build", "ci")]
    [string]$Type = "feat",
    [Parameter(Mandatory)][string[]]$Path,
    [switch]$Push
)

. (Join-Path (Split-Path -Parent $PSScriptRoot) "_common.ps1")

# ACTION: Pravi Conventional Commit samo za eksplicitno navedene putanje.
# VERIFY: Nema git add -A; push se izvrsava samo uz eksplicitan -Push switch.
# FEEDBACK: Rezultat se kopira u clipboard.

Start-Report "EXPERT EXPORT - GIT COMMIT"
try {
    $root = Get-ProjectRoot
    Push-Location $root
    try {
        $branch = (& git branch --show-current).Trim()
        if ($LASTEXITCODE -ne 0 -or -not $branch) { throw "Trenutna Git grana nije pronadjena." }

        $safePaths = @()
        foreach ($relative in $Path) {
            $fullPath = Join-Path $root $relative
            if (-not (Test-Path -LiteralPath $fullPath)) { throw "Putanja ne postoji: $relative" }
            if ($relative -match '(?i)\.(dll|exe|msi|pdb|zip|nupkg|7z)$') { throw "Binarni artefakt nije dozvoljen: $relative" }
            $safePaths += $relative
        }

        & git add -- $safePaths
        if ($LASTEXITCODE -ne 0) { throw "git add failed: $LASTEXITCODE" }

        $staged = @(& git diff --cached --name-only)
        if ($LASTEXITCODE -ne 0) { throw "git diff --cached failed: $LASTEXITCODE" }
        if ($staged.Count -eq 0) { throw 'Nema staged izmena.' }
        $outside = @($staged | Where-Object { $_ -notmatch '^(src|scripts|documents|installer)/' -and $_ -notmatch '^(README\.md|ExpertExport\.sln|ExpertExport\.Inventor\.addin|\.gitignore|\.github/)' })
        if ($outside.Count -gt 0) { throw "Staged putanje izvan očekovanog source-only scopa: $($outside -join ', ')" }

        $commitMessage = "$Type`: $Message"
        & git commit -m $commitMessage
        if ($LASTEXITCODE -ne 0) { throw "git commit failed: $LASTEXITCODE" }

        if ($Push) {
            & git push origin $branch
            if ($LASTEXITCODE -ne 0) { throw "git push failed: $LASTEXITCODE" }
        }

        Add-Report "BRANCH: $branch"
        Add-Report "COMMIT: $commitMessage"
        Add-Report "PUSH: $(if ($Push) { 'YES' } else { 'NO' })"
        Complete-Report -Success $true -Next "Proveri git status i log."
    }
    finally {
        Pop-Location
    }
}
catch {
    Complete-Report -Success $false -Error $_.Exception.Message
}

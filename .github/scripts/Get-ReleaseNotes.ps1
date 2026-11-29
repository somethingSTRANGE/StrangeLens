<#
.SYNOPSIS
    Extracts one version's release notes from CHANGELOG.md and validates them.

.DESCRIPTION
    Finds the "## [<Version>] - YYYY-MM-DD" section in the changelog and writes its
    body, plus "Full Changelog" and "Code signing policy" links, to OutputPath. Fails (exit code 1)
    when the section is missing, has no release date, is empty, or contains an
    @mention, so a release can't go out without hand-written notes.

.EXAMPLE
    ./.github/scripts/Get-ReleaseNotes.ps1 -Version 1.4.0 -OutputPath notes.md `
        -RepositoryUrl https://github.com/somethingSTRANGE/StrangeLens
#>
param(
    [Parameter(Mandatory)] [string] $Version,
    [Parameter(Mandatory)] [string] $OutputPath,
    [Parameter(Mandatory)] [string] $RepositoryUrl,
    [string] $ChangelogPath = 'CHANGELOG.md'
)

$ErrorActionPreference = 'Stop'

function Write-Failure([string] $message) {
    # The ::error:: prefix shows the message as an annotation on the workflow run.
    Write-Output "::error file=$ChangelogPath::$message"
    exit 1
}

if (-not (Test-Path $ChangelogPath)) {
    Write-Failure "$ChangelogPath not found."
}

$lines = [IO.File]::ReadAllLines((Resolve-Path $ChangelogPath), [Text.Encoding]::UTF8)
$escaped = [regex]::Escape($Version)

$start = -1
for ($i = 0; $i -lt $lines.Count; $i++) {
    if ($lines[$i] -match "^## \[$escaped\]") {
        $start = $i
        break
    }
}

if ($start -lt 0) {
    Write-Failure "No '## [$Version] - YYYY-MM-DD' section in $ChangelogPath. Add release notes before tagging."
}

if ($lines[$start] -notmatch "^## \[$escaped\] - (\d{4}-\d{2}-\d{2})\s*$") {
    Write-Failure "The $Version heading needs a release date: '## [$Version] - YYYY-MM-DD'."
}

$date = $Matches[1]
$parsed = [datetime]::MinValue
if (-not [datetime]::TryParseExact($date, 'yyyy-MM-dd', [Globalization.CultureInfo]::InvariantCulture,
        [Globalization.DateTimeStyles]::None, [ref] $parsed)) {
    Write-Failure "The $Version release date '$date' isn't a valid date."
}

# The section ends at the next version heading or the link reference definitions.
$body = New-Object System.Collections.Generic.List[string]
for ($i = $start + 1; $i -lt $lines.Count; $i++) {
    if ($lines[$i] -match '^## ' -or $lines[$i] -match '^\[[^\]]+\]:\s') {
        break
    }
    $body.Add($lines[$i])
}

$notes = ($body -join "`n").Trim()
if ($notes.Length -eq 0) {
    Write-Failure "The $Version section in $ChangelogPath is empty."
}

# An @ preceded by a letter, digit, dot or backtick is an email address or code, not a mention.
$mention = [regex]::Match($notes, '(?<![\w.`])@[A-Za-z0-9][A-Za-z0-9-]*')
if ($mention.Success) {
    Write-Failure "The $Version notes contain the @mention '$($mention.Value)'. Release notes must not mention GitHub users."
}

# The compare link starts from the previous tag; the first release links to its commits instead.
# git describe fails when no earlier tag exists. Windows PowerShell 5.1 turns that stderr into a
# terminating error under 'Stop', so relax the preference for this one call.
$ErrorActionPreference = 'Continue'
$previousTag = git describe --tags --abbrev=0 "v$Version^" 2>$null
$describeExitCode = $LASTEXITCODE
$ErrorActionPreference = 'Stop'

if ($describeExitCode -eq 0 -and $previousTag) {
    $changelogLink = "$RepositoryUrl/compare/$previousTag...v$Version"
}
else {
    $changelogLink = "$RepositoryUrl/commits/v$Version"
}

# SignPath Foundation requires every download page to link to the project's code signing policy.
$policyLink = "$RepositoryUrl#code-signing-policy"

$output = "$notes`n`n**Full Changelog**: $changelogLink`n`n**Code signing policy**: $policyLink`n"
[IO.File]::WriteAllText([IO.Path]::Combine((Get-Location).Path, $OutputPath),$output, (New-Object Text.UTF8Encoding($false)))

Write-Output "Release notes for $Version ($date) written to $OutputPath."

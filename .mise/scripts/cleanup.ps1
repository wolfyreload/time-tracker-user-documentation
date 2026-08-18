$ErrorActionPreference = "Stop"
$Root = Resolve-Path (Join-Path $PSScriptRoot "../..")
Set-Location $Root
$Exclude = "mise.local.toml"
Write-Host "This will:"
Write-Host "  - discard all local modifications to tracked files (git reset --hard)"
Write-Host "  - delete all untracked and ignored files/directories (git clean -fdx)"
Write-Host "  - except $Exclude"
Write-Host ""
Write-Host "Local modifications:"
$modifications = git status --short
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }
if (-not $modifications) {
  Write-Host "  (none)"
} else {
  $modifications | ForEach-Object { Write-Host $_ }
}
Write-Host ""
Write-Host "Files/directories that will be deleted:"
$toDelete = git clean -fdxn -e $Exclude
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }
if (-not $toDelete) {
  Write-Host "  (none)"
} else {
  $toDelete | ForEach-Object { Write-Host $_ }
}
Write-Host ""
if (-not $modifications -and -not $toDelete) {
  Write-Host "Working tree is already clean."
  exit 0
}
$confirm = Read-Host "Type 'yes' to continue"
if ($confirm -ne "yes") {
  Write-Host "Aborted."
  exit 1
}
git reset --hard
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }
git clean -fdx -e $Exclude
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }
Write-Host "Working tree cleaned."

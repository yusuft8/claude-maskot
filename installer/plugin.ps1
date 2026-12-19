# Adds or removes Perch's two Claude Code plugins: perch-limits, which feeds the two
# limit bars, and perch-theme, which gives Claude Code sessions the theme picked in the settings.
# Run by the installer; by hand: powershell -ExecutionPolicy Bypass -File plugin.ps1 install
param(
    [Parameter(Mandatory = $true)][ValidateSet('install', 'uninstall')][string]$Action,
    [string]$ModPath
)
# Not a parameter default: Windows PowerShell 5.1 has no $PSScriptRoot there.
if (-not $ModPath) { $ModPath = Join-Path (Split-Path $PSScriptRoot) 'mod' }

# The terminal install first, then the copy the Claude desktop app carries.
$claude = (Get-Command claude.exe -ErrorAction SilentlyContinue | Select-Object -First 1).Source
if (-not $claude) {
    $claude = @(
        "$env:USERPROFILE\.local\bin\claude.exe"
        "$env:LOCALAPPDATA\Claude-Data\*\claude-code\*\*\claude.exe"
        "$env:APPDATA\Claude\claude-code\*\claude.exe"
    ) | ForEach-Object { Get-Item $_ -ErrorAction SilentlyContinue | Sort-Object LastWriteTime -Descending } |
        Select-Object -First 1 -ExpandProperty FullName
}
if (-not $claude) { Write-Output 'Claude Code was not found.'; exit 2 }

# Before the rename to Perch the plugins were maskot-kopru and maskot-tema in the
# claude-maskot marketplace. Take them out so the old and new ones never both run.
function Remove-OldPlugins {
    & $claude plugin uninstall 'maskot-tema@claude-maskot' --scope user 2>$null | Out-Null
    & $claude plugin uninstall 'maskot-kopru@claude-maskot' --scope user 2>$null | Out-Null
    & $claude plugin marketplace remove claude-maskot 2>$null | Out-Null
}

if ($Action -eq 'install') {
    Remove-OldPlugins
    & $claude plugin marketplace add $ModPath
    if ($LASTEXITCODE -ne 0) { exit 1 }
    # The marketplace may already be there from an earlier version: read it again.
    & $claude plugin marketplace update perch
    & $claude plugin install 'perch-limits@perch' --scope user
    if ($LASTEXITCODE -ne 0) { exit 1 }
    & $claude plugin install 'perch-theme@perch' --scope user
    if ($LASTEXITCODE -ne 0) { exit 1 }
} else {
    & $claude plugin uninstall 'perch-theme@perch' --scope user
    & $claude plugin uninstall 'perch-limits@perch' --scope user
    & $claude plugin marketplace remove perch
    Remove-OldPlugins
}
exit 0

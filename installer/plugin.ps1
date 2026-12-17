# Adds or removes the maskot-kopru plugin, which feeds the two limit bars.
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

if ($Action -eq 'install') {
    & $claude plugin marketplace add $ModPath
    if ($LASTEXITCODE -ne 0) { exit 1 }
    & $claude plugin install 'maskot-kopru@claude-maskot' --scope user
    if ($LASTEXITCODE -ne 0) { exit 1 }
} else {
    & $claude plugin uninstall 'maskot-kopru@claude-maskot' --scope user
    & $claude plugin marketplace remove claude-maskot
}
exit 0

param([string]$Project)
$ErrorActionPreference = 'Stop'
$names = @(& docker ps -a --filter 'label=com.docker.compose.project' --format '{{.Label "com.docker.compose.project"}}')
if ($LASTEXITCODE -ne 0) { throw 'Docker is not available. Start Docker Desktop.' }
$projects = @($names | Where-Object { $_ -match '^mehraccept-[a-z0-9-]+-(local|cloud)$' } | Sort-Object -Unique)
if (-not $Project) {
    if ($projects.Count -eq 0) { Write-Host 'No previous acceptance projects found.' }
    else { $projects | ForEach-Object { Write-Host $_ }; Write-Host 'To stop one: .\Stop-OldAcceptance.ps1 -Project <exact project name>' }
    exit 0
}
if ($Project -cnotin $projects) { throw 'Choose an exact project name from the list. No other projects will be stopped.' }
$ids = @(& docker ps --filter "label=com.docker.compose.project=$Project" --format '{{.ID}}')
if ($LASTEXITCODE -ne 0) { throw 'Failed to inspect project containers.' }
if ($ids.Count -gt 0) {
    & docker stop @ids
    if ($LASTEXITCODE -ne 0) { throw 'Failed to stop all selected containers.' }
}
Write-Host "Stopped $Project. All containers, volumes, images and data are retained."

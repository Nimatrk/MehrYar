# Windows PowerShell 5.1-compatible real HTTP acceptance. Called by Accept-MehrYar.ps1.
# Only for the new, isolated acceptance databases. No mock APIs.
param([Parameter(Mandatory=$true)][string]$BaseUrl,
      [Parameter(Mandatory=$true)][string]$ContainerId,
      [Parameter(Mandatory=$true)][string]$Password,
      [ValidateSet('local','cloud')][string]$Mode='local')
$ErrorActionPreference='Stop'
$root=Split-Path -Parent $PSScriptRoot
$script:sessionCookie=$null
function Assert-Ok([bool]$ok,[string]$message) { if (!$ok) { throw $message } }
function Request-Api {
    param([string]$Path,[string]$Method='GET',$Body=$null,[int[]]$Expected=@(200),[switch]$Anonymous,[switch]$NoRequestHeader,[string]$Origin='')
    $req=[Net.HttpWebRequest][Net.WebRequest]::Create($BaseUrl+$Path)
    $req.Method=$Method; $req.Proxy=$null; $req.AllowAutoRedirect=$false; $req.Timeout=30000; $req.ReadWriteTimeout=30000
    $req.Accept='application/json, text/html, */*'
    if ($Mode -eq 'cloud') { $req.Host='mehryar.test' }
    if (!$Anonymous -and $script:sessionCookie) { $req.Headers['Cookie']=$script:sessionCookie }
    if (!$NoRequestHeader) { $req.Headers['X-MehrYar-Request']='1' }
    if ($Method -notin @('GET','HEAD','OPTIONS')) {
        if (!$Origin) { if ($Mode -eq 'cloud') {$Origin='https://mehryar.test'} else {$Origin=$BaseUrl} }
        $req.Headers['Origin']=$Origin
    }
    if ($null -ne $Body) {
        $bytes=[Text.Encoding]::UTF8.GetBytes((ConvertTo-Json -InputObject $Body -Depth 12 -Compress))
        $req.ContentType='application/json'; $req.ContentLength=$bytes.Length
        $stream=$req.GetRequestStream(); try { $stream.Write($bytes,0,$bytes.Length) } finally { $stream.Dispose() }
    } elseif ($Method -eq 'POST' -or $Method -eq 'PUT') { $req.ContentLength=0 }
    try { $resp=$req.GetResponse() } catch [Net.WebException] { if (!$_.Exception.Response) {throw}; $resp=$_.Exception.Response }
    try {
        $code=[int]$resp.StatusCode; $contentType=$resp.ContentType; $setCookie=$resp.Headers['Set-Cookie']
        $reader=[IO.StreamReader]::new($resp.GetResponseStream(),[Text.Encoding]::UTF8)
        try { $raw=$reader.ReadToEnd() } finally { $reader.Dispose() }
    } finally { $resp.Dispose() }
    Assert-Ok ($Expected -contains $code) "$Method $Path expected $($Expected -join '/') but received HTTP $code"
    if ($Path -eq '/api/v1/session/login' -and $code -eq 200) {
        Assert-Ok (![string]::IsNullOrWhiteSpace($setCookie)) 'Login response did not contain a session cookie.'
        if ($Mode -eq 'cloud') { Assert-Ok ($setCookie -match '^__Host-MehrYar\.Crud=' -and $setCookie -match '(?i);\s*secure' -and $setCookie -match '(?i);\s*httponly' -and $setCookie -match '(?i)samesite=strict') 'Missing hosted session cookie protections.' }
        $script:sessionCookie=($setCookie -split ';',2)[0]
    }
    $json=$null
    if ($raw -and $contentType -match 'json') { $json=ConvertFrom-Json -InputObject $raw }
    return [pscustomobject]@{Status=$code;Raw=$raw;Json=$json}
}
function Wait-Ready {
    for ($i=0;$i -lt 90;$i++) {
        try { $r=Request-Api '/health/ready' -Anonymous; if ($r.Json.status -eq 'Ready' -and $r.Json.tables -eq 91) {return} } catch { }
        Start-Sleep -Seconds 2
    }
    throw 'API/database readiness did not reach Ready with 91 tables.'
}
function Login {
    $null=Request-Api '/api/v1/session/login' -Method POST -Body @{password=$Password} -Anonymous
    $null=Request-Api '/api/v1/session'
}
Wait-Ready
$null=Request-Api '/health/live' -Anonymous
$html=Request-Api '/' -Anonymous
Assert-Ok ($html.Raw -match 'id="root"') 'Compiled frontend missing.'
foreach ($line in Get-Content (Join-Path $root 'deployment/frontend.sha256')) {
    $name=($line -split '  ',2)[1] -replace '^\./',''
    if ($name.StartsWith('assets/')) { $null=Request-Api "/$name" -Anonymous }
}
$null=Request-Api '/api/v1/records/people.persons' -Expected 401 -Anonymous
$null=Request-Api '/api/v1/session/login' -Method POST -Body @{password=$Password} -Expected 403 -Anonymous -NoRequestHeader
if ($Mode -eq 'cloud') { $null=Request-Api '/api/v1/session/login' -Method POST -Body @{password=$Password} -Expected 403 -Anonymous -Origin 'https://not-mehryar.invalid' }
Login
$coverage=Get-Content (Join-Path $root 'database/crud-coverage.json') -Raw -Encoding UTF8 | ConvertFrom-Json
$tables=@($coverage.tables.PSObject.Properties)
Assert-Ok ($tables.Count -eq 91) 'Expected 91 table contracts.'
foreach ($table in $tables) {
    $r=Request-Api ("/api/v1/records/"+$table.Name)
    Assert-Ok ($r.Raw -match '"rows"\s*:\s*\[') ("Invalid read response for "+$table.Name)
}
Write-Host "PASS [$Mode]: all 91 database read endpoints"
$menuText=Get-Content (Join-Path $root 'src/frontend/mehr-yar-web/src/phase1.ts') -Raw -Encoding UTF8
$menu=ConvertFrom-Json -InputObject $menuText.Substring($menuText.IndexOf(' = ')+3)
$pages=@($menu.pages.PSObject.Properties)
Assert-Ok ($pages.Count -eq 39) 'Expected 39 page contracts.'
$real=@{units='organizational-units';centers='centers';buildings='buildings';classrooms='classrooms'}
foreach ($page in $pages) {
    $id=$page.Name
    switch ($page.Value.mode) {
        'service' { $path="/api/v1/phase1/pages/$id" }
        'catalog' { $path="/api/v1/catalog/$id" }
        'real' { $path='/api/v1/'+$real[$id] }
        default { throw "Unsupported page mode: $id" }
    }
    $r=Request-Api $path
    Assert-Ok ($r.Raw.TrimStart().StartsWith('[')) "Invalid page response: $id"
}
Write-Host "PASS [$Mode]: all 39 page data endpoints"
$route='/api/v1/records/people.persons'; $child='/api/v1/records/people.instructor_profiles'; $row=$null; $dependent=$null
$values=@{FullName=('Acceptance '+[guid]::NewGuid().ToString('N'));FatherName=$null;Gender=$null;MaritalStatus=$null;IsActive=$true}
try {
    $row=(Request-Api $route -Method POST -Body @{values=$values} -Expected 201).Json
    $id=$row.id; $old=$row.version
    Assert-Ok ((Request-Api "$route/$id").Json.values.FullName -eq $values.FullName) 'Create/read failed.'
    $values.FullName='Acceptance update '+[guid]::NewGuid().ToString('N')
    $row=(Request-Api "$route/$id" -Method PUT -Body @{values=$values;version=$old}).Json
    Assert-Ok ($row.values.FullName -eq $values.FullName -and $row.version -ne $old) 'Update failed.'
    $null=Request-Api "$route/$id" -Method PUT -Body @{values=$values;version=$old} -Expected 409
    $childValues=@{}
    foreach ($field in $coverage.tables.'people.instructor_profiles'.fields) { if ($field.write) { $childValues[$field.name]=$null } }
    $childValues.PersonId=[guid]::NewGuid().ToString()
    $null=Request-Api $child -Method POST -Body @{values=$childValues} -Expected 409
    $childValues.PersonId=$id
    $dependent=(Request-Api $child -Method POST -Body @{values=$childValues} -Expected 201).Json
    $null=Request-Api "$route/${id}?version=$($row.version)" -Method DELETE -Expected 409
    $null=Request-Api "$child/$($dependent.id)?version=$($dependent.version)" -Method DELETE -Expected 204
    $dependent=$null
    & docker restart $ContainerId | Out-Null
    Assert-Ok ($LASTEXITCODE -eq 0) 'Application restart failed.'
    $script:sessionCookie=$null; Wait-Ready; Login
    Assert-Ok ((Request-Api "$route/$id").Json.values.FullName -eq $values.FullName) 'Record lost after application restart.'
    Write-Host "PASS [$Mode]: persistence after application restart"
    $null=Request-Api "$route/${id}?version=$($row.version)" -Method DELETE -Expected 204
    $row=$null
    $null=Request-Api "$route/$id" -Expected 404
    $null=Request-Api '/api/v1/records/audit.events' -Method POST -Body @{values=@{}} -Expected @(404,405)
    Write-Host "PASS [$Mode]: real create/read/update/delete, stale update, FK and protected-write rejection"
    $saved=$script:sessionCookie
    $null=Request-Api '/api/v1/session/logout' -Method POST -Expected 204
    if ($Mode -eq 'cloud') { $script:sessionCookie=$saved; $null=Request-Api '/api/v1/session' -Expected 401; Write-Host 'PASS [cloud]: logout revokes database-backed session' }
    $script:sessionCookie=$null
} finally {
    if ($dependent) { try { $null=Request-Api "$child/$($dependent.id)?version=$($dependent.version)" -Method DELETE -Expected 204 } catch { Write-Warning 'Synthetic child cleanup failed.' } }
    if ($row) { try { $null=Request-Api "$route/$($row.id)?version=$($row.version)" -Method DELETE -Expected 204 } catch { Write-Warning 'Synthetic record cleanup failed.' } }
}
Write-Host "PASS [$Mode]: HTTP acceptance complete"

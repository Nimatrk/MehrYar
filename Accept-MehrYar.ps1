# One-click acceptance on Windows 11 / Windows PowerShell 5.1. No deployment.
# Builds one image, tests two isolated PostgreSQL stacks, retains local UI for review.
$ErrorActionPreference='Stop'
Set-Location $PSScriptRoot
function Docker-Step { param([string[]]$Arguments) & docker @Arguments; if ($LASTEXITCODE -ne 0) { throw "Docker command failed: $($Arguments[0])" } }
function Free-Port([int]$preferred) {
    $listener=$null
    try { $listener=[Net.Sockets.TcpListener]::new([Net.IPAddress]::Loopback,$preferred); $listener.Start(); return $preferred }
    catch { if($listener){$listener.Stop()}; $listener=[Net.Sockets.TcpListener]::new([Net.IPAddress]::Loopback,0); $listener.Start(); return ([Net.IPEndPoint]$listener.LocalEndpoint).Port }
    finally { if($listener){$listener.Stop()} }
}
$runId=(Get-Date -Format 'yyyyMMdd-HHmmss')+'-'+[guid]::NewGuid().ToString('N').Substring(0,6)
$runDir=Join-Path $PSScriptRoot "artifacts/acceptance/$runId"
New-Item -ItemType Directory -Path $runDir -Force | Out-Null
$envFile=Join-Path $runDir '.env.acceptance'
$report=Join-Path $runDir 'RESULT.txt'
$image="mehryar-crud:acceptance-$runId"
$localProject="mehraccept-$runId-local"; $cloudProject="mehraccept-$runId-cloud"
$localPort=Free-Port 5086; $cloudPort=Free-Port 5087
if($cloudPort -eq $localPort){$cloudPort=Free-Port 5088}
$localArgs=@('compose','-p',$localProject,'--env-file',$envFile,'-f','compose.crud.yaml')
$cloudArgs=@('compose','-p',$cloudProject,'--env-file',$envFile,'-f','compose.cloud-test.yaml')
$stage='Preflight'; $localPassed=$false; $cloudStarted=$false; $password=$null; $secure=$null
function Record([string]$line) { Add-Content -Path $report -Value $line -Encoding UTF8; Write-Host $line }
try {
    Record "Run: $runId (isolated; no Liara deployment)"
    Record "Image: $image"
    Record "Local URL: http://127.0.0.1:$localPort/"
    Record "Local Compose project: $localProject; cloud test project: $cloudProject"
    $osType=& docker info --format '{{.OSType}}'; if($LASTEXITCODE -ne 0 -or $osType -ne 'linux'){throw 'Start Docker Desktop in Linux container mode.'}
    Docker-Step @('compose','version')
    foreach ($line in Get-Content 'deployment/frontend.sha256') {
        $parts=$line -split '  ',2; $path=Join-Path 'deployment/frontend' $parts[1]
        if (!(Test-Path -LiteralPath $path -PathType Leaf) -or (Get-FileHash -LiteralPath $path -Algorithm SHA256).Hash -ne $parts[0]) { throw "Missing or corrupted frontend asset: $path. Extract the complete ZIP again." }
    }
    Record 'PASS: frontend asset integrity and Docker preflight'
    $stage='Image build'
    Docker-Step @('build','-t',$image,'.')
    $imageId=& docker image inspect --format '{{.Id}}' $image; if($LASTEXITCODE -ne 0){throw 'Image identity unavailable.'}
    Record "PASS: actual application image build; $imageId"
    $stage='Private test configuration'
    $secure=Read-Host 'Choose a test administrator password (20-128 printable ASCII characters)' -AsSecureString
    $ptr=[Runtime.InteropServices.Marshal]::SecureStringToBSTR($secure)
    try { $password=[Runtime.InteropServices.Marshal]::PtrToStringBSTR($ptr) } finally { [Runtime.InteropServices.Marshal]::ZeroFreeBSTR($ptr) }
    if($password.Length -lt 20 -or $password.Length -gt 128 -or $password -match '[^\x20-\x7E]'){throw 'Use 20-128 printable ASCII characters.'}
    $rng=[Security.Cryptography.RandomNumberGenerator]::Create()
    try { $salt=New-Object byte[] 16; $a=New-Object byte[] 32; $b=New-Object byte[] 32; $rng.GetBytes($salt);$rng.GetBytes($a);$rng.GetBytes($b) } finally { $rng.Dispose() }
    # ASP.NET Identity V3: marker=1, PRF=HMACSHA512 (2), 600000 iterations, salt length=16.
    $derive=[Security.Cryptography.Rfc2898DeriveBytes]::new($password,$salt,600000,[Security.Cryptography.HashAlgorithmName]::SHA512)
    try { $subkey=$derive.GetBytes(32) } finally { $derive.Dispose() }
    $hash=[Convert]::ToBase64String([byte[]](@(1,0,0,0,2,0,9,39,192,0,0,0,16)+$salt+$subkey))
    $db=([BitConverter]::ToString($a)).Replace('-','').ToLowerInvariant(); $key=[Convert]::ToBase64String($b)
    $appDbPassword=[Guid]::NewGuid().ToString('N')+[Guid]::NewGuid().ToString('N')
    New-Item -ItemType File -Path $envFile -ErrorAction Stop | Out-Null
    $acl=Get-Acl $envFile; $acl.SetAccessRuleProtection($true,$false)
    $sid=[Security.Principal.WindowsIdentity]::GetCurrent().User
    $acl.SetAccessRule([Security.AccessControl.FileSystemAccessRule]::new($sid,'FullControl','Allow')); Set-Acl $envFile $acl
    [IO.File]::WriteAllLines($envFile,@("POSTGRES_PASSWORD=$db","MEHRYAR_DB_APP_PASSWORD=$appDbPassword","BOOTSTRAP_HASH=$hash","BANKING_KEY=$key","MEHRYAR_IMAGE=$image","MEHRYAR_LOCAL_PORT=$localPort","MEHRYAR_CLOUD_PORT=$cloudPort"),[Text.UTF8Encoding]::new($false))
    Remove-Variable hash,db,appDbPassword,key,subkey,salt,a,b -ErrorAction SilentlyContinue
    # Keep a reusable stop command next to the private configuration; no secret values in it.
    $rootLiteral=$PSScriptRoot.Replace("'","''")
    $stopScript=@"
Set-Location '$rootLiteral'
& docker compose -p '$localProject' --env-file (Join-Path `$PSScriptRoot '.env.acceptance') -f compose.crud.yaml stop
if (`$LASTEXITCODE -ne 0) { throw 'Stop failed.' }
"@
    [IO.File]::WriteAllText((Join-Path $runDir 'STOP-LOCAL.ps1'),$stopScript,[Text.UTF8Encoding]::new($false))
    $stage='Local PostgreSQL and application startup'
    Docker-Step ($localArgs+@('up','--no-build','-d'))
    $stage='Local physical schema verification'
    Get-Content 'database/verify-crud-schema.sql' -Raw | & docker @localArgs exec -T postgres psql -U mehryar -d mehryar_crud_release -v ON_ERROR_STOP=1
    if($LASTEXITCODE -ne 0){throw 'Local database schema verification failed.'}
    Record 'PASS: local PostgreSQL physical schema verification'
    $id=& docker @localArgs ps -q app; if($LASTEXITCODE -ne 0 -or !$id){throw 'Local app container not found.'}
    $stage='Local real HTTP acceptance'
    & "$PSScriptRoot/scripts/Test-WindowsAcceptance.ps1" -BaseUrl "http://127.0.0.1:$localPort" -ContainerId $id -Password $password -Mode local
    Record 'PASS: local 91 table reads, 39 page reads, representative CRUD, constraints, auth and restart persistence'
    $stage='Local migration replay'
    Docker-Step ($localArgs+@('run','--rm','migrate'))
    Record 'PASS: local migration replay'
    $localPassed=$true
    $stage='Portable hosted-profile startup'
    $cloudStarted=$true
    Docker-Step ($cloudArgs+@('up','--no-build','-d'))
    $stage='Portable hosted-profile schema'
    Get-Content 'deployment/liara/verify-schema.sql' -Raw | & docker @cloudArgs exec -T postgres psql -U mehryar -d mehryar_crud_cloud -v ON_ERROR_STOP=1
    if($LASTEXITCODE -ne 0){throw 'Hosted-profile database schema verification failed.'}
    Record 'PASS: portable profile physical schema verification'
    $id=& docker @cloudArgs ps -q app; if($LASTEXITCODE -ne 0 -or !$id){throw 'Hosted profile app container not found.'}
    $stage='Portable hosted-profile real HTTP acceptance'
    & "$PSScriptRoot/scripts/Test-WindowsAcceptance.ps1" -BaseUrl "http://127.0.0.1:$cloudPort" -ContainerId $id -Password $password -Mode cloud
    Record 'PASS: hosted profile 91 table reads, 39 page reads, representative CRUD, constraints, restart persistence and session revocation'
    $stage='Hosted profile migration replay'
    Docker-Step ($cloudArgs+@('run','--rm','migrate'))
    Record 'PASS: hosted profile migration replay'
    Docker-Step ($cloudArgs+@('stop'))
    Record 'AUTOMATED SMOKE ACCEPTANCE PASSED. Manual UI acceptance and live HTTPS/hosting still pending. No release approval or deployment.'
    Record 'The exact image ID above is the candidate for subsequent release. Do not rebuild it under the same release tag.'
} catch {
    Record "FAIL at stage: $stage. $($_.Exception.Message)"
    if(Test-Path $envFile) {
        if($cloudStarted) { & docker @cloudArgs logs --tail 80 app migrate }
        if(!$localPassed) { & docker @localArgs logs --tail 80 app migrate }
    }
    Record 'No release approved. Inspect console output locally; redact credentials and sensitive data before sharing.'
    if($localPassed) { Start-Process "http://127.0.0.1:$localPort/" }
    exit 1
} finally { Remove-Variable password,secure -ErrorAction SilentlyContinue }
Record "Manual review: http://127.0.0.1:$localPort/"
Record "Evidence file: $report"
Record 'Local stack retained for review; do not delete its volume. Hosted test stack stopped; test volume retained.'
Start-Process "http://127.0.0.1:$localPort/"

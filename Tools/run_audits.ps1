[CmdletBinding()]
param(
    [string]$UnityExe,
    [string]$ProjectRoot,
    [string]$LogPrefix = 'S1',
    [switch]$SkipCompile,
    [switch]$SkipTests
)

$ErrorActionPreference = 'Stop'
$scriptDir = if ($PSScriptRoot) { $PSScriptRoot } else { Split-Path -Parent $MyInvocation.MyCommand.Path }
if ([string]::IsNullOrWhiteSpace($ProjectRoot)) {
    $ProjectRoot = (Resolve-Path (Join-Path $scriptDir '..')).Path
}
if ([string]::IsNullOrWhiteSpace($UnityExe)) {
    $versionText = Get-Content (Join-Path $ProjectRoot 'ProjectSettings/ProjectVersion.txt') -Raw
    $version = [regex]::Match($versionText, 'm_EditorVersion:\s*([^\s]+)').Groups[1].Value
    $UnityExe = Join-Path $env:ProgramFiles "Unity/Hub/Editor/$version/Editor/Unity.exe"
}
if (-not (Test-Path -LiteralPath $UnityExe)) { throw "No se encontró Unity.exe: $UnityExe" }
if (Test-Path (Join-Path $ProjectRoot 'Temp/UnityLockfile')) {
    throw 'Unity parece abierto con este proyecto (Temp/UnityLockfile existe). Cierra el Editor antes de ejecutar el runner.'
}

$logsDir = Join-Path $ProjectRoot 'Logs'
New-Item -ItemType Directory -Path $logsDir -Force | Out-Null
function Invoke-UnityStep([string[]]$Arguments, [string]$Label) {
    if (Test-Path (Join-Path $ProjectRoot 'Temp/UnityLockfile')) {
        throw "Se detectó Unity abierto antes del paso $Label; se detiene para evitar abrir el mismo proyecto dos veces."
    }
    Write-Host "== $Label ==" -ForegroundColor Cyan
    $process = Start-Process -FilePath $UnityExe -ArgumentList $Arguments -Wait -PassThru -WindowStyle Hidden
    if ($process.ExitCode -ne 0) { throw "$Label terminó con código $($process.ExitCode). Revisa el log." }
}

if (-not $SkipCompile) {
    $compileLog = Join-Path $logsDir ($LogPrefix + '_Compile.log')
    & (Join-Path $scriptDir 'verify_compile.ps1') *> $compileLog
    if ($LASTEXITCODE -ne 0) { throw "Falló la compilación de assemblies. Revisa $compileLog." }
}

$base = @('-batchmode','-nographics','-quit','-projectPath',$ProjectRoot)
Invoke-UnityStep ($base + @('-executeMethod','MUUKIA.Build.BuildAllBatch','-logFile',(Join-Path $logsDir ($LogPrefix + '_Build.log')))) 'BuildAll + Validator + auditoría del Prólogo'
Invoke-UnityStep ($base + @('-executeMethod','MUUKIA.BuildTools.MapAuditor.RunAuditBatch','-logFile',(Join-Path $logsDir ($LogPrefix + '_MapAudit.log')))) 'Auditoría espacial CH01'

if (-not $SkipTests) {
    foreach ($platform in @('EditMode','PlayMode')) {
        $results = Join-Path $logsDir ('{0}_{1}_results.xml' -f $LogPrefix, $platform)
        $log = Join-Path $logsDir ('{0}_{1}.log' -f $LogPrefix, $platform)
        Invoke-UnityStep (@('-batchmode','-nographics','-runTests','-testPlatform',$platform,'-testResults',$results,'-projectPath',$ProjectRoot,'-logFile',$log)) "$platform Test Runner"
    }
}
Write-Host "Runner terminado ($LogPrefix). Inspecciona Logs/${LogPrefix}_*.log, reportes de auditoría y resultados XML." -ForegroundColor Green

[CmdletBinding()]
param(
    [string]$UnityExe,
    [string]$ProjectRoot,
    [string]$Tag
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
    throw 'Unity parece abierto con este proyecto (Temp/UnityLockfile existe). Cierra el Editor antes de capturar.'
}
if ([string]::IsNullOrWhiteSpace($Tag)) {
    $Tag = (Get-Date -Format 'yyyy-MM-dd') + '_antes'
}

$logsDir = Join-Path $ProjectRoot 'Logs'
New-Item -ItemType Directory -Path $logsDir -Force | Out-Null
$logFile = Join-Path $logsDir "CaptureTimeline_${Tag}.log"
$env:MUUKIA_TIMELINE_TAG = $Tag

Write-Host "== Captura Timeline MONTAGE_01 (2 fps, sin -nographics) Tag=$Tag ==" -ForegroundColor Cyan
$argsList = @(
    '-batchmode',
    '-quit',
    '-projectPath', $ProjectRoot,
    '-executeMethod', 'MUUKIA.BuildTools.TimelineCaptureTool.RunBatch',
    '-logFile', $logFile
)
$process = Start-Process -FilePath $UnityExe -ArgumentList $argsList -Wait -PassThru -WindowStyle Hidden
if ($process.ExitCode -ne 0) {
    throw "TimelineCaptureTool terminó con código $($process.ExitCode). Revisa $logFile"
}
Write-Host "Capturas y hojas de contacto guardadas en Assets/_Project/Docs/captures/montage/$Tag/" -ForegroundColor Green

[CmdletBinding()]
param(
    [string]$ProjectRoot
)

$ErrorActionPreference = 'Stop'
if ([string]::IsNullOrWhiteSpace($ProjectRoot)) {
    $scriptDir = if ($PSScriptRoot) { $PSScriptRoot } else { Split-Path -Parent $MyInvocation.MyCommand.Path }
    $ProjectRoot = (Resolve-Path (Join-Path $scriptDir '..')).Path
}
$assemblies = @(
    'MUUKIA.Art.Runtime',
    'MUUKIA.Game.Runtime',
    'MUUKIA.Art.Editor',
    'MUUKIA.Editor.Build',
    'MUUKIA.Tests.EditMode',
    'MUUKIA.Tests.PlayMode'
)
$assemblyFiles = @{}

$dotnet = (Get-Command dotnet -ErrorAction Stop).Source
$sdkRoot = Join-Path (Split-Path $dotnet -Parent) 'sdk'
$sdk = Get-ChildItem $sdkRoot -Directory |
    Where-Object { $_.Name -match '^\d+\.\d+\.\d+$' } |
    Sort-Object { [version]$_.Name } -Descending |
    Select-Object -First 1
if (-not $sdk) { throw "No se encontró un SDK .NET para ejecutar Roslyn en $sdkRoot." }
$csc = Join-Path $sdk.FullName 'Roslyn/bincore/csc.dll'
if (-not (Test-Path $csc)) { throw "No se encontró csc.dll: $csc" }

$asmdefs = Get-ChildItem (Join-Path $ProjectRoot 'Assets/_Project/Scripts') -Recurse -Filter '*.asmdef'
New-Item -ItemType Directory -Path (Join-Path $ProjectRoot 'Temp/VerifyCompile') -Force | Out-Null
$env:DOTNET_CLI_TELEMETRY_OPTOUT = '1'

foreach ($assembly in $assemblies) {
    $asmdefFile = $asmdefs | Where-Object {
        (Get-Content -Raw $_.FullName | ConvertFrom-Json).name -eq $assembly
    } | Select-Object -First 1
    if (-not $asmdefFile) { throw "No existe asmdef para $assembly." }
    $asmdef = Get-Content -Raw $asmdefFile.FullName | ConvertFrom-Json
    if (@($asmdef.references) -match 'Assembly-CSharp') {
        throw "$assembly referencia Assembly-CSharp en su asmdef."
    }

    $projectPath = Join-Path $ProjectRoot "$assembly.csproj"
    if (-not (Test-Path $projectPath)) {
        throw "No existe el proyecto generado $projectPath. Abre Unity para regenerar los .csproj."
    }
    [xml]$project = Get-Content -Raw $projectPath
    $references = @()
    foreach ($node in $project.SelectNodes("//*[local-name()='Reference']")) {
        $include = $node.GetAttribute('Include')
        if ($include -match '(^|[.])Assembly-CSharp(-Editor)?([,]|$)') {
            throw "$assembly incluye $include en sus referencias compiladas."
        }
        $hint = $node.SelectSingleNode("*[local-name()='HintPath']")
        if (-not $hint) { throw ('Referencia sin HintPath en ' + $assembly + ': ' + $include) }
        $path = $hint.InnerText
        if (-not [IO.Path]::IsPathRooted($path)) { $path = Join-Path $ProjectRoot $path }
        if (-not (Test-Path $path)) { throw ('Referencia faltante para ' + $assembly + ': ' + $path) }
        $references += (Resolve-Path $path).Path
    }

    foreach ($projectRef in $project.SelectNodes("//*[local-name()='ProjectReference']")) {
        $refName = [IO.Path]::GetFileNameWithoutExtension($projectRef.GetAttribute('Include'))
        if ($refName -match 'Assembly-CSharp') { throw "$assembly referencia $refName." }
        if (-not $assemblyFiles.ContainsKey($refName)) {
            throw "$assembly requiere $refName, que no se compiló antes. Verifica el orden de assemblies."
        }
        $references += $assemblyFiles[$refName]
    }

    $defines = ($project.SelectNodes("//*[local-name()='DefineConstants']") |
        ForEach-Object { $_.InnerText } | Select-Object -First 1) -replace '\$\([^)]*\)', ''
    $langVersion = ($project.SelectNodes("//*[local-name()='LangVersion']") |
        ForEach-Object { $_.InnerText } | Select-Object -First 1)
    if (-not $langVersion) { $langVersion = '9.0' }
    $output = Join-Path $ProjectRoot "Temp/VerifyCompile/$assembly.dll"
    $response = Join-Path $ProjectRoot "Temp/VerifyCompile/$assembly.rsp"
    $sourceFiles = @($project.SelectNodes("//*[local-name()='Compile']") |
        ForEach-Object { $_.GetAttribute('Include') } |
        Where-Object { $_ -and -not $_.Contains('$(') } |
        ForEach-Object { if ([IO.Path]::IsPathRooted($_)) { $_ } else { Join-Path $ProjectRoot $_ } })
    foreach ($source in $sourceFiles) {
        if (-not (Test-Path $source)) { throw ('Fuente faltante en ' + $assembly + ': ' + $source) }
    }

    $arguments = @(
        '/nostdlib+',
        '/target:library',
        ('/langversion:{0}' -f $langVersion),
        ('/out:"{0}"' -f $output)
    )
    if ($defines) { $arguments += ('/define:{0}' -f ($defines -replace ';',',')) }
    $arguments += $references | Sort-Object -Unique | ForEach-Object { '/reference:"{0}"' -f $_ }
    $arguments += $sourceFiles | ForEach-Object { '"{0}"' -f $_ }
    [IO.File]::WriteAllLines($response, $arguments, [Text.UTF8Encoding]::new($false))

    Write-Host "Compilando $assembly solo con referencias explícitas del asmdef/proyecto..." -ForegroundColor Cyan
    & $dotnet $csc /noconfig "@$response"
    if ($LASTEXITCODE -ne 0) { throw "Falló la compilación de $assembly (exit $LASTEXITCODE)." }
    $assemblyFiles[$assembly] = $output
}

Write-Host 'Compilaron los seis assemblies con referencias explícitas y sin Assembly-CSharp.' -ForegroundColor Green

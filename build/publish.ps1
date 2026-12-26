<#
    FaultTracePC — publication autonome (aucun prérequis sur la machine cible)

    Les trois exécutables (application, service de surveillance, CLI) sont publiés
    dans UN SEUL dossier : ils partagent alors les fichiers du runtime .NET au lieu
    de les dupliquer trois fois (~120 Mo au total au lieu de ~250 Mo).

    Utilisation :
        cd $env:USERPROFILE\Documents\FaultTracePC
        powershell -ExecutionPolicy Bypass -File build\publish.ps1
        # puis, pour l'archive portable :
        powershell -ExecutionPolicy Bypass -File build\publish.ps1 -Zip
#>
[CmdletBinding()]
param(
    [string]$Configuration = 'Release',
    [string]$Runtime = 'win-x64',
    [switch]$Zip,
    # Le nom de l'archive porte la version : sans elle, deux téléchargements
    # successifs deviennent indiscernables dans un dossier Téléchargements.
    [string]$Version = '1.14.0',
    [switch]$FrameworkDependent   # nécessite le runtime .NET Desktop sur la cible, mais ~15 Mo
)

$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$out = Join-Path $root 'dist\FaultTracePC'

Write-Host "FaultTracePC — publication ($Configuration / $Runtime)" -ForegroundColor Cyan
if (Test-Path $out) { Remove-Item $out -Recurse -Force }
New-Item -ItemType Directory -Force -Path $out | Out-Null

$selfContained = (-not $FrameworkDependent).ToString().ToLower()

foreach ($proj in @('FaultTracePC.App', 'FaultTracePC.Monitor', 'FaultTracePC.Cli')) {
    Write-Host "  → $proj" -ForegroundColor Gray
    $log = dotnet publish (Join-Path $root "src\$proj") `
        -c $Configuration -r $Runtime `
        --self-contained $selfContained `
        -p:PublishSingleFile=false `
        -o $out 2>&1
    if ($LASTEXITCODE -ne 0) {
        $log | Write-Host        # sans cela, l'erreur de compilation resterait invisible
        throw "Échec de la publication de $proj"
    }
}

# LICENCES (26/12/2026) — toute bibliothèque livrée doit être citée, avec sa version, dans
# THIRD-PARTY-NOTICES.txt : ajouter ou mettre à jour un composant sans y penser arrête la
# publication ici. Les paquets System.* et Microsoft.Extensions.* font partie de .NET, cité
# en bloc. La liste vient des fichiers .deps.json, écrits par .NET à la publication.
$avis = Get-Content (Join-Path $out 'THIRD-PARTY-NOTICES.txt') -Raw
$manquants = @()
foreach ($deps in Get-ChildItem $out -Filter 'FaultTracePC*.deps.json') {
    $contenu = Get-Content $deps.FullName -Raw -Encoding UTF8 | ConvertFrom-Json
    foreach ($lib in $contenu.libraries.PSObject.Properties.Name) {
        if ($lib -match '^(FaultTracePC|runtimepack\.|System\.|Microsoft\.Extensions\.)') { continue }
        if (-not $avis.Contains($lib.Replace('/', ' '))) { $manquants += $lib }
    }
}
if ($manquants) {
    throw "Composants livrés mais absents de THIRD-PARTY-NOTICES.txt : $(($manquants | Sort-Object -Unique) -join ', ')"
}
foreach ($texte in 'MPL-2.0.txt', 'LibreHardwareMonitor-NOTICES.txt', 'DiskInfoToolkit-NOTICES.txt',
                   'HidSharp-LICENSE.txt', 'Mono-LICENSE.txt', 'winget-NOTICE.txt', 'dotnet-THIRD-PARTY-NOTICES.txt', 'dotnet-LICENSE.txt') {
    # Sans moteur .NET embarqué, ses deux textes n'ont pas à être livrés.
    if ($FrameworkDependent -and $texte -like 'dotnet-*') { continue }
    if (-not (Test-Path (Join-Path $out "licences\$texte"))) { throw "Texte de licence absent de la publication : licences\$texte" }
}
Write-Host 'Licences : tous les composants livrés sont cités, textes présents.' -ForegroundColor Green

$size = [math]::Round((Get-ChildItem $out -Recurse | Measure-Object Length -Sum).Sum / 1MB, 1)
Write-Host "Publication terminée : $out ($size Mo)" -ForegroundColor Green
Write-Host "  FaultTracePC.exe          — application (interface graphique)"
Write-Host "  FaultTracePC.Cli.exe      — diagnostic en ligne de commande"
Write-Host "  FaultTracePC.Monitor.exe  — service de surveillance (installé par l'application ou le MSI)"

if ($Zip) {
    $zipPath = Join-Path $root "dist\FaultTracePC-$Version-portable.zip"
    if (Test-Path $zipPath) { Remove-Item $zipPath -Force }
    Compress-Archive -Path "$out\*" -DestinationPath $zipPath
    Write-Host "Archive portable : $zipPath" -ForegroundColor Green
}

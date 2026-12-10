<#
    FaultTracePC — vérifier le .NET EMBARQUÉ dans la publication (point 117)

    POURQUOI CE SCRIPT EXISTE
    La 1.13.0, publiée le 09/12/2026 exprès pour la mise à jour de sécurité de
    .NET du 08/12/2026 (10.0.16), embarquait en réalité le .NET 10.0.15 : la CI
    installe « le SDK 10.0 le plus récent » d'après les métadonnées de Microsoft,
    et la construction a pris l'ancien sans rien signaler. Constaté le 10/12/2026
    sur le MSI publié (coreclr.dll en 10,0,1526,…), empreinte vérifiée.

    Ce script fait échouer la construction quand le .NET embarqué est plus ancien
    que la version écrite dans build\dotnet-embarque-minimum.txt. Ce fichier se
    met à jour chaque mois, avec les quatre bibliothèques Microsoft (règle
    mensuelle du point 117, docs/FEUILLE_DE_ROUTE.md).

    COMMENT LA VERSION EST LUE
    Le numéro de fichier de coreclr.dll s'écrit 10.0.BBBB.x : les deux premiers
    chiffres de BBBB donnent le correctif (1426 → 10.0.14, 1526 → 10.0.15),
    relevé sur des fichiers réels (feuille de route, 11/11/2026). D'où :
    correctif = partie entière de BBBB / 100.

    Utilisation (après build\publish.ps1) :
        powershell -ExecutionPolicy Bypass -File build\Verifier-DotNetEmbarque.ps1
#>
[CmdletBinding()]
param(
    [string]$Dossier,
    [string]$Fichier
)

$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
if (-not $Dossier) { $Dossier = Join-Path $root 'dist\FaultTracePC' }
if (-not $Fichier) { $Fichier = Join-Path $PSScriptRoot 'dotnet-embarque-minimum.txt' }

$texte = (Get-Content -Path $Fichier -Raw).Trim()
if ($texte -notmatch '^\d+\.\d+\.\d+$') {
    throw "Version minimale illisible dans ${Fichier} : « $texte » (attendu : par exemple 10.0.16)."
}
$minimum = [version]$texte

$coreclr = Join-Path $Dossier 'coreclr.dll'
if (-not (Test-Path $coreclr)) {
    # Une publication « framework-dependent » n'embarque pas .NET : rien à vérifier
    # ici, mais ce n'est jamais le cas des paquets publiés. Mieux vaut s'arrêter.
    throw "coreclr.dll introuvable dans $Dossier : la publication n'embarque pas .NET, ou elle n'a pas eu lieu."
}

$info = (Get-Item $coreclr).VersionInfo
$embarque = [version]::new($info.FileMajorPart, $info.FileMinorPart, [int][math]::Floor($info.FileBuildPart / 100))
Write-Host ".NET embarqué : $embarque (coreclr.dll $($info.FileVersion)) — minimum attendu : $minimum"

if ($embarque -lt $minimum) {
    throw ("Le .NET embarqué ($embarque) est plus ancien que le minimum attendu ($minimum). " +
           "La construction a pris un SDK trop ancien : les correctifs de sécurité de $minimum ne seraient PAS livrés. " +
           "Relancer plus tard (les métadonnées de Microsoft ont pu tarder), ou vérifier la version installée par setup-dotnet.")
}
Write-Host '.NET embarqué conforme.' -ForegroundColor Green

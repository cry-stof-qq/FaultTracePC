<#
    FaultTracePC — lister ou mettre à jour les logiciels d'UN poste distant.
    Point 15, étape 2-c. Licence MIT, sans garantie.

    Embarqué dans FaultTracePC, qui l'extrait et le lance. Il n'affiche rien : la console lit
    le fichier -Sortie au fur et à mesure.

    CE QU'IL FAIT
      1. ouvre une session de gestion à distance (WinRM), avec le compte qui a lancé la console :
         le même chemin que le déploiement ;
      2. dépose la demande sur le poste, dans un dossier neuf réservé au système et aux
         administrateurs : elle peut contenir des paramètres d'installation ;
      3. la fait exécuter sous le compte système par une tâche planifiée temporaire, avec
         FaultTracePC.Cli.exe déjà installé sur le poste. Pourquoi une tâche : une session à
         distance ne sait pas toujours installer un logiciel, et la tâche continue si la liaison
         tombe en plein travail ;
      4. recopie la réponse, puis retire la tâche et le dossier.

    Il n'ouvre aucun port, ne change aucun réglage durable et n'écrit aucun secret.

    CODES D'ERREUR écrits dans -Sortie (la console en fait des phrases) :
      connexion  la gestion à distance ne répond pas, ou refuse ce compte
      adresse    la connexion échoue, et le nom du poste mène aussi à CE PC ; Detail : les adresses
      absent     FaultTracePC n'est pas installé sur le poste
      muet       il est installé, mais n'a rien répondu : version trop ancienne, le plus souvent
      perdu      la liaison est tombée ; la mise à jour continue peut-être sur le poste
      script     tout le reste, avec le message de Windows
#>

[CmdletBinding()]
param(
    [string]$Poste,
    # Fichiers de la console, sur CE poste.
    [Parameter(Mandatory = $true)][string]$Demande,
    [Parameter(Mandatory = $true)][string]$Sortie,
    # Fichier que la console crée pour arrêter la liste après le logiciel en cours.
    [string]$Arret,
    # Programme à lancer sur le poste ; vide : l'emplacement normal de l'installation.
    [string]$Programme,
    # Session déjà ouverte (essais dans une machine virtuelle). Elle n'est pas fermée ici.
    [System.Management.Automation.Runspaces.PSSession]$SessionOuverte
)

$ErrorActionPreference = 'Stop'
$ProgressPreference = 'SilentlyContinue'
$utf8 = New-Object System.Text.UTF8Encoding($false)

function Write-Erreur([string]$code, [string]$detail) {
    $ligne = [pscustomobject]@{ Type = 'Erreur'; Code = $code; Detail = $detail } | ConvertTo-Json -Compress
    [IO.File]::AppendAllText($Sortie, $ligne + "`n", $utf8)
}

function Open-Session {
    # OperationTimeout : une liaison coupée se découvre en une minute, pas en trois.
    New-PSSession -ComputerName $Poste -ErrorAction Stop `
        -SessionOption (New-PSSessionOption -OpenTimeout 20000 -OperationTimeout 60000)
}

# ---------------------------------------------------------------- ce qui s'exécute SUR LE POSTE

$deposer = {
    param([string]$contenu, [string]$programme)
    $ErrorActionPreference = 'Stop'

    if (-not $programme) { $programme = "$env:ProgramFiles\FaultTracePC\FaultTracePC.Cli.exe" }
    if (-not (Test-Path -LiteralPath $programme)) {
        return [pscustomobject]@{ Erreur = 'absent'; Detail = $programme }
    }

    # Nom imprévisible et droits posés À LA CRÉATION : personne ne peut préparer ce dossier
    # d'avance ni y glisser une autre demande.
    $droits = New-Object System.Security.AccessControl.DirectorySecurity
    $droits.SetAccessRuleProtection($true, $false)
    foreach ($sid in 'S-1-5-18', 'S-1-5-32-544') {
        $qui = New-Object System.Security.Principal.SecurityIdentifier($sid)
        $droits.AddAccessRule((New-Object System.Security.AccessControl.FileSystemAccessRule(
            $qui, 'FullControl', 'ContainerInherit, ObjectInherit', 'None', 'Allow')))
    }
    $nom = 'FaultTracePC-Logiciels-' + [guid]::NewGuid().ToString('N')
    $dossier = Join-Path (Join-Path $env:SystemRoot 'Temp') $nom
    [void][IO.Directory]::CreateDirectory($dossier, $droits)
    $demande = Join-Path $dossier 'demande.json'
    [IO.File]::WriteAllText($demande, $contenu, (New-Object System.Text.UTF8Encoding($false)))

    # L'heure de départ est déjà passée : la tâche ne part que par Start-ScheduledTask. Sa date de
    # fin la fait disparaître toute seule si la console n'a pas pu la retirer.
    $declencheur = New-ScheduledTaskTrigger -Once -At (Get-Date).AddMinutes(-5)
    $declencheur.EndBoundary = (Get-Date).AddHours(13).ToString('s')
    $reglages = New-ScheduledTaskSettingsSet -AllowStartIfOnBatteries -DontStopIfGoingOnBatteries -Priority 4 `
        -ExecutionTimeLimit (New-TimeSpan -Hours 12) -DeleteExpiredTaskAfter (New-TimeSpan -Hours 1)
    $action = New-ScheduledTaskAction -Execute $programme -Argument "--software-request `"$demande`""
    $compte = New-ScheduledTaskPrincipal -UserId 'S-1-5-18' -RunLevel Highest
    [void](Register-ScheduledTask -TaskName $nom -Force -Trigger $declencheur -Settings $reglages -Action $action -Principal $compte)
    Start-ScheduledTask -TaskName $nom

    [pscustomobject]@{
        Erreur  = ''
        Nom     = $nom
        Dossier = $dossier
        Version = [string](Get-Item -LiteralPath $programme).VersionInfo.FileVersion
    }
}

$suivre = {
    param([string]$nom, [string]$dossier, [long]$depuis, [bool]$arret)
    $ErrorActionPreference = 'Stop'

    if ($arret) { [void](New-Item -Path (Join-Path $dossier 'arret') -ItemType File -Force) }

    # L'état AVANT le fichier : dans l'autre ordre, les dernières lignes pourraient manquer.
    $etat = [string](Get-ScheduledTask -TaskName $nom).State
    $code = (Get-ScheduledTaskInfo -TaskName $nom).LastTaskResult

    $texte = ''
    $fichier = Join-Path $dossier 'resultat.jsonl'
    if (Test-Path -LiteralPath $fichier) {
        $flux = [IO.File]::Open($fichier, 'Open', 'Read', 'ReadWrite, Delete')
        try {
            $reste = [int]($flux.Length - $depuis)
            if ($reste -gt 0) {
                [void]$flux.Seek($depuis, 'Begin')
                $octets = New-Object byte[] $reste
                $lus = $flux.Read($octets, 0, $reste)
                # Lignes entières seulement : la dernière est peut-être en train de s'écrire.
                $fin = -1
                for ($i = $lus - 1; $i -ge 0; $i--) { if ($octets[$i] -eq 10) { $fin = $i; break } }
                if ($fin -ge 0) {
                    $texte = [Text.Encoding]::UTF8.GetString($octets, 0, $fin + 1)
                    $depuis += $fin + 1
                }
            }
        }
        finally { $flux.Dispose() }
    }
    [pscustomobject]@{ Etat = $etat; Code = $code; Texte = $texte; Depuis = $depuis }
}

$ranger = {
    param([string]$nom, [string]$dossier)
    # Encore en route (liaison perdue puis retrouvée trop tard) : ne rien couper.
    $tache = Get-ScheduledTask -TaskName $nom -ErrorAction SilentlyContinue
    if ($tache -and [string]$tache.State -in 'Running', 'Queued') { return }
    if ($tache) { Unregister-ScheduledTask -TaskName $nom -Confirm:$false -ErrorAction SilentlyContinue }
    Remove-Item -LiteralPath $dossier -Recurse -Force -ErrorAction SilentlyContinue
}

# ---------------------------------------------------------------- ce qui s'exécute ICI

$session = $SessionOuverte
$depart = $null
try {
    $contenu = [IO.File]::ReadAllText($Demande)

    if (-not $session) {
        try { $session = Open-Session }
        catch {
            # La première ligne suffit : Windows y joint une page de conseils généraux.
            $message = ($_.Exception.Message -split '\r?\n')[0].Trim()
            # CONSTATÉ le 01/01/2027 : avec un VPN, le nom du poste menait à l'adresse de sa carte
            # VirtualBox, qui était aussi celle de la console. Elle se répondait à elle-même.
            $adresses = @(); $ici = @()
            try { $adresses = @([Net.Dns]::GetHostAddresses($Poste) | ForEach-Object { $_.IPAddressToString }) } catch { }
            try {
                $ici = @([Net.NetworkInformation.NetworkInterface]::GetAllNetworkInterfaces() |
                    ForEach-Object { $_.GetIPProperties().UnicastAddresses } | ForEach-Object { $_.Address.IPAddressToString })
            } catch { }
            $communes = @($adresses | Where-Object { $ici -contains $_ })
            if ($communes.Count -gt 0 -and $Poste.Split('.')[0] -ne $env:COMPUTERNAME) {
                Write-Erreur 'adresse' ($adresses -join ', ')
                exit 3
            }
            if ($adresses.Count -gt 0) { $message += ' [' + ($adresses -join ', ') + ']' }
            Write-Erreur 'connexion' $message
            exit 3
        }
    }

    $depart = Invoke-Command -Session $session -ScriptBlock $deposer -ArgumentList $contenu, $Programme
    if ($depart.Erreur) {
        Write-Erreur $depart.Erreur $depart.Detail
        $depart = $null
        exit 3
    }

    $debut = Get-Date
    [long]$depuis = 0
    $essais = 0
    while ($true) {
        Start-Sleep -Milliseconds 1500
        $arreter = [bool]($Arret -and (Test-Path -LiteralPath $Arret))
        try {
            $r = Invoke-Command -Session $session -ScriptBlock $suivre -ArgumentList $depart.Nom, $depart.Dossier, $depuis, $arreter
            $essais = 0
        }
        catch {
            # Une mise à jour peut couper le réseau un instant : on rouvre la session avant de renoncer.
            $essais++
            if ($SessionOuverte -or $essais -gt 10) { Write-Erreur 'perdu' $_.Exception.Message; $depart = $null; exit 3 }
            Start-Sleep -Seconds 5
            if ($session.State -ne 'Opened') {
                Remove-PSSession $session -ErrorAction SilentlyContinue
                try { $session = Open-Session } catch { }
            }
            continue
        }

        if ($r.Texte) { [IO.File]::AppendAllText($Sortie, $r.Texte, $utf8) }
        $depuis = $r.Depuis
        if ($r.Etat -in 'Running', 'Queued') { continue }
        # 267011 : « n'a pas encore été exécutée ». Au tout début, ce n'est pas une fin.
        if ($r.Code -eq 267011 -and ((Get-Date) - $debut).TotalSeconds -lt 30) { continue }
        break
    }

    if ($depuis -eq 0) { Write-Erreur 'muet' $depart.Version; exit 3 }
    exit 0
}
catch {
    Write-Erreur 'script' $_.Exception.Message
    exit 3
}
finally {
    if ($session) {
        if ($depart) {
            try { Invoke-Command -Session $session -ScriptBlock $ranger -ArgumentList $depart.Nom, $depart.Dossier } catch { }
        }
        if (-not $SessionOuverte) { Remove-PSSession $session -ErrorAction SilentlyContinue }
    }
}

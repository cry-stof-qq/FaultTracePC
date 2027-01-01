# Déployer FaultTracePC sur un parc

État au 18/09/2026, valable à partir de la **1.5.1**. Ce document décrit ce que
le logiciel fait réellement — pas ce qu'il devrait faire. Les limites connues
sont à la fin, et elles sont nommées.

---

## Ce que ce document couvre

Installer FaultTracePC sur plusieurs postes Windows 10/11 par stratégie de
groupe, les rendre visibles depuis une console d'administration, et vérifier que
ça marche **le jour du déploiement** plutôt que le lendemain.

Il ne couvre pas l'usage du logiciel sur un poste isolé : pour ça, le
[pas à pas](https://palisser.fr/spip.php?article32) suffit.

---

## Le principe, en trois phrases

Un **secret maître** est produit une seule fois pour tout le parc et rangé dans
un gestionnaire de mots de passe. Chaque poste en déduit **son** jeton, à partir
du secret et de son nom Windows ; il ne garde que ce jeton et n'apprend jamais le
secret. La console refait le même calcul quand elle interroge un poste, ce qui
supprime toute liste de jetons à conserver.

---

## 1. Ce qui se prépare une seule fois

### Le secret maître

Sur n'importe quelle machine où le logiciel est installé :

```
FaultTracePC.Cli.exe --generate-master-secret
```

Le secret sort sur la **sortie standard**, l'avertissement sur la sortie
d'erreur : `... --generate-master-secret > secret.txt` ne capture donc que le
secret. Ranger la valeur dans un gestionnaire de mots de passe, puis effacer le
fichier.

**Ce secret ne peut pas être retrouvé.** Le perdre oblige à reconfigurer tous les
postes. Le divulguer donne accès à tout le parc.

### Le paquet

Le paquet porte son numéro de version dans son nom — `FaultTracePC-1.6.2.msi`
pour la version publiée le 18/09/2026. Il est à déposer sur un partage lisible
par les ordinateurs du domaine (droit *Lecture* pour `Ordinateurs du domaine`,
pas seulement pour les utilisateurs — l'installation se fait sous le compte
machine).

**Les commandes de ce document ne portent pas ce numéro.** Elles emploient
`$msi`, que le bloc ci-dessous résout à partir du fichier réellement présent sur
le partage. Une commande recopiée avec un numéro périmé donne « fichier
introuvable » — et sous `/qn`, sans journal, cette erreur ne s'affiche nulle
part.

```powershell
# Une fois par session. Seule la première ligne est à adapter.
$partage = '\\serveur\partage'

$paquets = @(Get-ChildItem (Join-Path $partage 'FaultTracePC-*.msi') -ErrorAction SilentlyContinue |
             Where-Object { $_.BaseName -match '^FaultTracePC-\d+\.\d+\.\d+$' })
if ($paquets.Count -eq 0) { throw "Aucun paquet FaultTracePC dans $partage" }

$msi = ($paquets | Sort-Object { [version]($_.BaseName -replace '^FaultTracePC-','') } -Descending)[0].FullName
Write-Host "Paquet retenu : $msi"
```

Le tri porte sur le **numéro de version**, pas sur le nom du fichier : trié comme
du texte, `FaultTracePC-1.10.0.msi` passerait avant `FaultTracePC-1.9.0.msi`.

---

## 2. Sur chaque poste

### Installer

Le paquet s'installe **par machine**, dans `%ProgramFiles%\FaultTracePC`. Il se
déploie donc en **« Attribué à l'ordinateur »**.

```powershell
msiexec /i $msi /qn
```

Variantes utiles :

| Besoin | Commande |
|---|---|
| Sans raccourci sur le Bureau | `msiexec /i $msi /qn ADDLOCAL=Main` |
| Avec raccourci | `msiexec /i $msi /qn ADDLOCAL=Main,DesktopShortcutFeature` |
| Avec la console de parc, sans raccourci (1.9.0 et après) | `msiexec /i $msi /qn ADDLOCAL=Main,ParkFeature` |
| Tout installer (1.9.0 et après) | `msiexec /i $msi /qn ADDLOCAL=ALL` |
| Imposer l'anglais au parc | `msiexec /i $msi FTPCLANG=en /qn` |

#### Le mode parc, à partir de la 1.9.0

Le « mode parc » de l'installation est une **case à cocher**, « Mode parc
(administration d'un parc) », **non cochée par défaut**. Elle n'affiche ou ne
cache que deux boutons de la fenêtre principale : **« Parc »** (la console) et
**« Réseau »**. Elle ne change **rien** à la surveillance d'un poste : un poste
déjà configuré en mode Client (fichier `C:\ProgramData\FaultTracePC\remote.json`,
que l'installateur ne crée ni ne supprime) reste joignable par la console, que
la case soit cochée ou non.

- **Installation neuve** : sans la case, sauf à la cocher ou à passer
  `ADDLOCAL=…,ParkFeature` (ou `ADDLOCAL=ALL`).
- **Mise à jour depuis une 1.8.x ou plus ancienne** : la case est cochée
  d'office — rien ne disparaît chez qui avait la console.
- **Mise à jour depuis une 1.9.0 ou plus récente** : le choix précédent est
  conservé, case cochée ou non.
- **Attention à `ADDLOCAL`** : une liste explicite remplace ces règles.
  `ADDLOCAL=Main` installe **sans** la case, même en venant d'une 1.8.x ;
  ajouter `ParkFeature` à la liste pour la garder.
- Un poste en mode Client montre toujours « Réseau », même sans la case : qui
  s'assoit devant doit pouvoir voir que le poste est exposé.
- La version portable (ZIP) affiche toujours la console.

Le déploiement depuis la console installe sans `ADDLOCAL` : un poste de salle
installé neuf n'a pas les boutons d'administration (il n'en a pas besoin pour
être supervisé), un poste mis à jour depuis une 1.8.x les garde.

#### Retirer un poste de la console

« Retirer la sélection » (onglet Supervision) agit **uniquement sur la console**
où l'on clique : le poste sort de la liste supervisée de cette console
(`parc.json`). **Rien n'est fait sur le poste distant** : FaultTracePC y reste
installé, son service de surveillance continue de tourner, et son mode Client
(`remote.json`, règle de pare-feu) reste en place — une autre console munie du
même secret maître le verrait toujours. L'historique d'alertes déjà archivé par
la console (`Alertes\<poste>.jsonl`) n'est pas effacé. Le poste se rajoute en
saisissant son nom et son adresse : le jeton se déduit du secret maître.

Pour **sortir réellement un poste du mode parc**, il faut agir sur le poste
lui-même : bouton « Réseau » de FaultTracePC, mode « Local ». Pour **retirer le
logiciel**, le désinstaller (`msiexec /x … /qn`, ou « Applications »
de Windows) — `remote.json` est alors conservé, comme pour toute
désinstallation.

`FTPCLANG` accepte `fr`, `en` ou `auto`, et écrit
`C:\ProgramData\FaultTracePC\langue.txt`. C'est un **défaut**, pas une
contrainte : l'utilisateur qui choisit une autre langue dans l'application garde
son choix. Sur une machine déjà installée, `FaultTracePC.Cli.exe
--set-machine-lang en` produit le même résultat.

En mode silencieux, rien n'est lancé à la fin de l'installation.

**Ne jamais faire confiance à `/qn` sans lire son code de sortie.** L'option
supprime toute interface, **y compris les messages d'erreur** : une installation
qui échoue ne dit rien du tout. Constaté le 30/08/2026 sur un poste où le paquet
n'a rien installé sans que rien ne le signale.

```powershell
# Les guillemets autour de $msi sont nécessaires ICI et nulle part ailleurs :
# Start-Process ne les ajoute pas lui-même, et un chemin de partage contenant une
# espace serait coupé en deux arguments.
$p = Start-Process msiexec -ArgumentList '/i',"`"$msi`"",'/qn','/l*v','C:\Windows\Temp\ftpc-install.log' -Wait -PassThru
if ($p.ExitCode -notin 0,3010) { throw "FaultTracePC : installation echouee ($($p.ExitCode))" }
```

| Code | Sens | Quoi faire |
|---|---|---|
| `0` | installé | — |
| `3010` | installé, redémarrage demandé | rien d'urgent, le service démarrera au redémarrage |
| `1638` | **une autre version est déjà installée** | voir ci-dessous |
| `1603` | échec général | lire le journal `/l*v` |

**Le cas `1638`.** Le `ProductCode` est régénéré à chaque compilation, et une
mise à jour n'est reconnue que pour une version **strictement inférieure** :
réinstaller le MÊME numéro de version par-dessus lui-même est donc refusé. Il
faut désinstaller d'abord, avec la commande du point 7 — *Retirer un poste,
désinstaller*. Elle lit le code d'installation **sur le poste**, au lieu de le
déduire d'un nom de fichier.

Une version **supérieure** remplace proprement l'ancienne, sans désinstallation
préalable : mettre le parc à jour consiste bien à remplacer le paquet dans la
stratégie.

L'installation enregistre et démarre le service **`FaultTracePCMonitor`**, sous le
compte système, en démarrage automatique. La désinstallation l'arrête et le
supprime.

### Configurer le mode parc

```
FaultTracePC.Cli.exe --configure-remote --master-secret - --port 58620
```

La valeur `-` lit le secret sur l'**entrée standard**. Passé en argument, il
serait visible dans la liste des processus le temps de l'exécution : acceptable
pour une commande tapée à la main, à éviter dans un script partagé.

Exemple de script d'ordinateur au démarrage :

```powershell
$secret = Get-Content '\\serveur\Deploiement$\secret.txt' -Raw
$secret | & "$env:ProgramFiles\FaultTracePC\FaultTracePC.Cli.exe" --configure-remote --master-secret - --port 58620
if ($LASTEXITCODE -ne 0) { Write-EventLog -LogName Application -Source 'Application' -EventId 1000 -Message "FaultTracePC : configuration echouee ($LASTEXITCODE)" }
```

Le fichier du secret doit être lisible par les **ordinateurs** du domaine et par
personne d'autre. C'est le point le plus sensible de la procédure.

**L'ordre n'a pas d'importance.** Depuis la 1.5.1, le service relit sa
configuration toutes les 30 secondes : installer puis configurer, ou l'inverse,
aboutit au même résultat en moins d'une minute, sans redémarrage. *(Avant la
1.5.1, un poste configuré après l'installation restait injoignable jusqu'au
redémarrage suivant, sans qu'aucun message ne le signale.)*

### Ouvrir le pare-feu

Depuis la 1.5.1, `--configure-remote` **pose la règle lui-même** et dit ce qu'il a
fait :

```
Règle de pare-feu posée sur le port 58620, limitée aux adresses privées.
```

S'il n'y parvient pas, il l'écrit sur la sortie d'erreur sans faire échouer la
configuration — un poste dont le pare-feu est géré ailleurs fonctionne très bien
— mais il le dit : *« le poste écoutera sans être joignable tant que le port ne
sera pas ouvert »*.

**En domaine, cette règle locale peut être ignorée** selon la configuration du
profil de domaine (« appliquer les règles de pare-feu locales »). La règle doit
alors être poussée par stratégie de groupe, et l'option `--no-firewall` évite
d'en poser une inutile. C'est le cas d'un établissement ; la création locale est
un **secours** pour les parcs hors domaine.

La règle à créer, en entrée :

| Champ | Valeur |
|---|---|
| Protocole | TCP |
| Port local | 58620 (ou celui choisi) |
| Adresses distantes | 127.0.0.1, 10.0.0.0/8, 172.16.0.0/12, 192.168.0.0/16 |
| Action | Autoriser |

La même chose à la main, pour un essai immédiat :

```
netsh advfirewall firewall add rule name="FaultTracePC" dir=in action=allow protocol=TCP localport=58620 remoteip=127.0.0.1,10.0.0.0/8,172.16.0.0/12,192.168.0.0/16
```

Restreindre les adresses distantes n'est pas décoratif : c'est le premier des
deux verrous du mode réseau. Le second est la signature de chaque requête.

---

## 3. Sur la console

La console est une installation ordinaire de FaultTracePC, sur le poste de
l'administrateur. Aucun mode particulier à activer.

1. bouton **🖥 Parc** ;
2. coller le secret maître dans « 🔑 Secret maître », **Enregistrer**. Il est
   chiffré par Windows pour ce compte seulement, dans `%LOCALAPPDATA%` — que les
   profils itinérants ne déplacent pas ;
3. ajouter chaque poste : **Nom** = son *nom Windows* (celui que renvoie
   `hostname`), **Hôte** = son nom réseau ou son IP, **Port** = 58620, **jeton
   laissé vide**.

**Le nom Windows entre dans le calcul du jeton.** Un libellé de fantaisie —
« Salle 3 poste 1 » — produit un jeton faux et un refus sans autre explication.
C'est l'erreur la plus facile à commettre.

Les postes configurés avant la 1.5.1, qui portent un jeton tiré au hasard,
continuent de fonctionner : un jeton inscrit à la main l'emporte sur le calcul.
La migration se fait poste par poste.

---

## 4. Vérifier — le jour même

### Sur le poste

| Quoi | Comment | Attendu |
|---|---|---|
| Le service tourne | `Get-Service FaultTracePCMonitor` | `Running` |
| La configuration est écrite | `Get-Content C:\ProgramData\FaultTracePC\remote.json` | `"Mode": "Client"`, le port choisi, un jeton |
| Le fichier est protégé | `Get-Acl C:\ProgramData\FaultTracePC\remote.json \| Format-List` | SYSTEM et Administrateurs uniquement, héritage désactivé |
| Le port écoute | `netsh http show servicestate \| Select-String 58620` | le préfixe `http://+:58620/` |

**`Get-NetTCPConnection` n'est pas le bon outil ici** : le service passe par
`HttpListener`, donc la réservation appartient à HTTP.SYS au niveau du noyau et
non à un socket ordinaire du processus. Et il faut laisser passer les trente
secondes de relecture avant de conclure quoi que ce soit. **La console qui
répond reste la seule preuve qui compte.**

### Depuis la console

Le poste doit apparaître **joignable** avec son état. Sinon, le message dit
laquelle des trois causes il faut regarder :

| Message | Cause la plus fréquente |
|---|---|
| `refusé (jeton, nom Windows ou horloge décalée ?)` | le nom saisi n'est pas le nom Windows du poste ; ou les horloges diffèrent de plus de 5 minutes |
| `injoignable` | pare-feu, ou le poste est éteint |
| `délai dépassé` | réseau lent, ou le service est occupé par une analyse |
| `secret maître absent` | la console n'a pas de secret enregistré et le poste n'a pas de jeton inscrit |

Les horloges comptent : chaque requête est horodatée, et un écart de plus de
**5 minutes** la fait refuser. Sur un domaine, `w32tm /resync` sur le poste
suffit.

---

## 5. Ce que la console peut faire ensuite

- **Actualiser tout** : état temps réel de chaque poste (charge, températures,
  mémoire, dernier relevé, version installée) ;
- **Rapport du parc** : synthèse consolidée, plus la comparaison entre postes —
  même pilote ancien sur six machines, même code d'arrêt, même modèle de disque
  qui se dégrade. En dessous de deux postes analysés, elle ne produit rien
  plutôt qu'un verdict bâti sur un échantillon ;
- **Diagnostic à distance** : lance une analyse complète sur un poste et rapatrie
  son rapport. Une seule analyse à la fois par poste ;
- **Ouvrir le dernier rapport** d'un poste ;
- **Logiciels du poste** (à partir de la 1.15.0) : lister et mettre à jour les
  logiciels d'un poste. Voir ci-dessous.

L'API exposée est en **lecture seule**, sauf `/api/scan` qui déclenche une
analyse — une action prédéfinie, sans effet sur le système.

### Mettre à jour les logiciels d'un poste

**Ce chemin n'est pas celui de l'API.** Il passe par la gestion à distance de
Windows (WinRM, port 5985), avec le compte administrateur qui a lancé la console,
exactement comme le déploiement. Le secret maître n'y sert pas, et le service du
poste n'intervient pas.

Conditions : le poste est allumé, WinRM y répond, et FaultTracePC **1.15.0 ou
plus récent** y est installé. Le poste est joint par son **nom Windows**.

1. Onglet *Supervision*, sélectionner **un** poste, bouton *📦 Logiciels du
   poste…*, puis *Rechercher*.
2. Cocher les logiciels voulus, ou *Tout cocher*. Rien n'est coché d'avance.
3. *Mettre à jour la sélection…* : la confirmation nomme les logiciels et dit si
   quelqu'un a une session ouverte sur le poste. **Cette personne ne verra aucun
   message**, et un logiciel peut se fermer pendant sa mise à jour : la prévenir.

*⚙ Réglages du logiciel…* permet de marquer un logiciel « Ne jamais mettre à
jour », ou de donner des paramètres à son installateur, pour garder l'adresse d'un
serveur par exemple. À savoir :

- ces réglages valent pour **tous** les postes mis à jour depuis cette console, et
  pour le PC de la console. Ils sont dans
  `C:\ProgramData\FaultTracePC\logiciels.json` ;
- ceux posés sur un poste lui-même s'y ajoutent : « Ne jamais mettre à jour » d'un
  côté **ou** de l'autre suffit. Pour les paramètres, ceux de la console
  l'emportent ;
- **pas de mot de passe** dans les paramètres : ils sont gardés en clair, dans ce
  fichier et dans le journal de l'installateur ;
- essayer les paramètres sur un seul poste d'abord : c'est l'installateur du
  logiciel qui décide s'il garde la configuration.

Sur le poste, une tâche planifiée temporaire fait le travail sous le compte
système, puis disparaît. Si la liaison tombe, la mise à jour en cours continue.
Chaque mise à jour est notée dans `C:\ProgramData\FaultTracePC\MisesAJour`, sur
le poste et sur la console.

**Un installateur peut rester bloqué**, par exemple parce qu'il ouvre une fenêtre
que personne ne voit sous le compte système. À partir de la 1.15.1, FaultTracePC
l'abandonne après 15 minutes d'installation et arrête la liste : lancer un second
installateur par-dessus le premier serait risqué. **Redémarrer alors le poste**,
puis relancer. Ce logiciel, comme ceux dont la mise à jour a échoué, est ensuite
signalé, et « Tout cocher » passe son tour jusqu'à une version plus récente. Il
reste possible de le cocher à la main.

Limite : sous le compte système, winget ne voit que les logiciels installés pour
tout le poste, et pas tous. Les épingles de winget, propres à chaque utilisateur,
n'y sont pas visibles non plus : utiliser « Ne jamais mettre à jour ».

**Les applications du Microsoft Store** (à partir de la 1.15.2, sur la console et sur
le poste) ont leur propre bouton, *🛍 Applications du Store* : Windows interdit au
compte système de les mettre à jour avec winget. FaultTracePC demande au Store du
poste de le faire lui-même, observe pendant 5 minutes, puis dit ce qui a changé. À
savoir :

- le Store les traite **toutes** : on ne peut pas choisir lesquelles, et « Ne jamais
  mettre à jour » n'y change rien ;
- si aucune session n'est ouverte sur le poste, certaines ne seront pas mises à jour ;
- « Rien n'a changé » veut dire que tout est à jour, ou que le Store n'a pas fini.

**« Ce nom mène à une mauvaise adresse »** : le nom du poste mène aussi à une adresse
du PC de la console. Cause fréquente : un VPN, ou une carte virtuelle (VirtualBox,
Hyper-V) qui s'inscrit dans le DNS, souvent avec la même adresse d'un poste à
l'autre. Sur le même réseau que le poste, couper le VPN et réessayer.

---

## 6. Analyse programmée, sans console

La ligne de commande produit un rapport sans ouvrir de fenêtre. Convient à une
tâche planifiée :

```
FaultTracePC.Cli.exe --quiet --json --days 90 --output \\serveur\Diagnostics$
```

Le dossier accepte un chemin UNC. Les noms de fichier portent le nom de la
machine — `Diagnostic_<MACHINE>_<date>.html` — ce qui permet à tout un parc
d'écrire au même endroit sans collision.

Codes de sortie : **0** machine saine, **1** avertissements, **2** critique,
**3** erreur d'exécution. Une option inconnue rend **3** et refuse de continuer.

---

## 6 bis. Perdre ou changer le secret maître

C'est le seul scénario catastrophique de cette architecture. Il mérite d'être lu
**avant** d'en avoir besoin.

### Où il se trouve

| Quoi | Où | Survit à la désinstallation |
|---|---|---|
| Le secret maître (console) | `%LOCALAPPDATA%\FaultTracePC\parc.secret`, chiffré par Windows pour ce compte | oui — c'est une donnée utilisateur |
| Le jeton d'un poste | `C:\ProgramData\FaultTracePC\remote.json` | oui — c'est une donnée machine |

Désinstaller puis réinstaller ne remet donc **rien** à zéro : un installateur
n'efface pas les données de l'utilisateur.

### Le récupérer, s'il est encore sur la console

Le fichier est chiffré pour **ce compte, sur cette machine** : son propriétaire
peut donc le relire. Dans **Windows PowerShell 5.1** (`powershell.exe`) :

```powershell
Add-Type -AssemblyName System.Security
$blob  = [IO.File]::ReadAllBytes("$env:LOCALAPPDATA\FaultTracePC\parc.secret")
$ent   = [Text.Encoding]::UTF8.GetBytes('FaultTracePC.parc.v1')
$clair = [Security.Cryptography.ProtectedData]::Unprotect($blob, $ent, 'CurrentUser')
[Text.Encoding]::UTF8.GetString($clair)
```

Le ranger aussitôt dans un gestionnaire de mots de passe, puis fermer la console
— il reste sinon dans son historique. Aucun poste n'est à reconfigurer.

### Le changer, dans l'ordre

1. **Console** : fenêtre 🖥 Parc, bouton **Oublier**.
2. `FaultTracePC.Cli.exe --generate-master-secret`, rangé cette fois.
3. **Chaque poste déjà configuré** : `--configure-remote --master-secret -` avec
   le nouveau secret. Un poste oublié devient injoignable et la console dira
   `refusé` — rien n'est cassé sur lui, il attend un jeton qu'on ne calcule plus.
4. **Console** : coller le nouveau secret, Enregistrer.

### Ce qu'on ne peut pas faire aujourd'hui

**Changer le jeton d'un seul poste.** La dérivation est déterministe : recalculer
redonne le même jeton. Pour invalider celui d'une machine — jeton divulgué,
poste sorti du parc — il faut soit changer le secret de tout le parc, soit
inscrire à la main un jeton aléatoire pour cette machine dans la console. Une
révocation par poste reste à concevoir.

---

## 7. Retirer un poste, désinstaller

- **Retirer de la supervision** : bouton *Retirer la sélection* dans la console.
  Rien n'est désinstallé sur le poste, son historique n'est pas touché.
- **Repasser un poste en local** : fenêtre 🌐 *Mode réseau*, cocher **Local**,
  Appliquer. Le service cesse d'écouter dans les 30 secondes.
- **Désinstaller** : **pas avec le fichier `.msi`.** Le `ProductCode` étant
  régénéré à chaque compilation, `msiexec /x <paquet>.msi` ne désinstalle que le
  poste installé avec **ce fichier exact**. Sur un parc où les postes n'ont pas
  tous la même version, ce fichier n'est pas connu — et l'échec est silencieux
  sous `/qn`. Le code d'installation se lit sur le poste :

  ```powershell
  $installe = @(Get-ItemProperty HKLM:\SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall\*,
                                 HKLM:\SOFTWARE\WOW6432Node\Microsoft\Windows\CurrentVersion\Uninstall\* |
                Where-Object DisplayName -like 'FaultTracePC*')

  if ($installe.Count -eq 0) { throw 'FaultTracePC n''est pas installe sur ce poste.' }
  if ($installe.Count -gt 1) { throw "Plusieurs installations : $($installe.DisplayVersion -join ', '). A traiter une par une." }

  $code = $installe[0].PSChildName
  $p = Start-Process msiexec -ArgumentList '/x',$code,'/qn' -Wait -PassThru
  if ($p.ExitCode -notin 0,3010) { throw "FaultTracePC : desinstallation echouee ($($p.ExitCode))" }
  ```

  `@()` n'est pas décoratif : sans lui, un résultat unique n'est pas un tableau,
  et `$installe[0]` rendrait autre chose que ce qu'on croit. Les deux `throw`
  couvrent les deux cas où continuer serait une erreur : rien d'installé, ou
  plusieurs installations dont on ne sait pas laquelle viser.

  Ne pas employer `Get-CimInstance Win32_Product` pour cette recherche : cette
  classe déclenche une reconfiguration de **chaque** produit installé sur la
  machine.

  Le service est arrêté et supprimé. Les rapports et l'historique restent dans
  les Documents de l'utilisateur — le logiciel n'efface aucune donnée qu'il n'a
  pas créée pour lui-même.

---

## 8. Limites connues, au 05/09/2026

Elles sont écrites ici parce qu'un déploiement se prépare avec la vérité.

- **La règle de pare-feu locale peut être ignorée en domaine** (§ 2). Sur un
  parc d'établissement, c'est la stratégie de groupe qui doit ouvrir le port ;
  la règle posée par `--configure-remote` est un secours pour les parcs hors
  domaine. C'est l'oubli qui fait qu'un parc entier paraît injoignable.
- **Les alertes préventives n'ont pas de destinataire sur une machine sans
  session ouverte.** La notification est une bulle Windows, qui vit dans une
  session utilisateur. Une machine réveillée à distance, ou en attente devant
  l'écran de connexion, produit ses alertes sans que personne les voie. Le
  journal d'événements Windows est la réponse ; il n'est pas encore écrit.
- **Le logiciel n'est pas signé numériquement.** En déploiement par GPO ce n'est
  pas un obstacle — l'installation se fait sous le compte système — mais une
  installation manuelle affichera « Éditeur inconnu ». Une demande est en cours
  auprès de la SignPath Foundation.
- **Certains antivirus réagissent** à un outil qui lit les fichiers d'incident et
  interroge le matériel à bas niveau. Prévoir l'exclusion du dossier
  d'installation plutôt que la désactivation de l'antivirus.
- ~~**Le lanceur `.bat`** du script de réparation garde une fenêtre ouverte
  indéfiniment.~~ **Corrigé en 1.5.2** : il emploie le même enrobage que les
  trois boutons de l'application, et ne retient la fenêtre que lorsque le
  script n'est pas allé au bout.

---

## 9. Si quelque chose se passe mal

Le logiciel écrit ses propres pannes dans `C:\ProgramData\FaultTracePC\erreurs.log`
— version du logiciel, version de Windows, trace complète. Ce fichier est le
premier endroit à regarder, et il est fait pour être transmis tel quel.

Les autres fichiers utiles, tous sous `C:\ProgramData\FaultTracePC\` :

| Fichier | Contenu |
|---|---|
| `remote.json` | mode réseau, port, jeton de la machine |
| `langue.txt` | langue imposée au poste (`fr`, `en`, `auto`) |
| `alerts.json` | seuils de déclenchement des alertes |
| `Flight\alerts.jsonl` | journal des alertes émises |
| `Reports\` | rapports partagés, servis à la console |

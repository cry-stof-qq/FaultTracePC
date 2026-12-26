## In English

**This release lets the fleet console ask a remote computer which of its programs are out of date, tells you every time something will contact the Internet, and dates crashes and long power-offs more accurately.**

- **Out-of-date programs, remotely.** A new "Software updates (winget)" box next to "Run a remote diagnosis", unticked by default. When ticked, the remote report lists the programs installed for the whole computer that have a newer version. **Nothing is installed: this is a read-only check.** The remote computer needs version 1.14.0 too: an older one ignores the box.
- **Pinned programs and unknown versions are no longer silent.** winget leaves pinned programs out of its list without saying so. The report of a local diagnosis now names them, and says how many programs winget skipped because it cannot tell their version.
- **The Internet, announced everywhere.** The two boxes that make the software contact the Internet later (winget, update check at startup) show an orange notice while ticked. The buttons that contact it say so in their tooltip. "Install WinDbg" now asks for confirmation.
- **Better dates.** After an unexpected shutdown, a long power-off now starts at the computer's last sign of life, not at its previous startup. A blue screen known only from the restart that followed says so, with both dates.
- **Fewer false alarms.** Old blue screens shared by several computers are no longer a "critical common cause" in the fleet report. A crash dump that could not be written is no longer counted as a new disk error.
- **Third-party licences.** The full list of embedded components, with their licences and where to find their source code, now ships with the software.

The notes below are in French. The full English description of the software is here: **[FaultTracePC — diagnose, monitor and repair a Windows PC](https://palisser.fr/spip.php?article31)**

| File | For whom |
|---|---|
| `FaultTracePC-1.14.0.msi` | Classic installation, or Group Policy deployment |
| `FaultTracePC-1.14.0-portable.zip` | No installation: unzip and run |

The `Source code` archives are generated automatically by GitHub: they contain the code, not the compiled software.

Set the language at install time: `msiexec /i FaultTracePC-1.14.0.msi FTPCLANG=en /qn`

Fleet console at install time: `msiexec /i FaultTracePC-1.14.0.msi /qn ADDLOCAL=Main,ParkFeature` (or `ADDLOCAL=ALL`).

**These files are not digitally signed.** Windows will show "Unknown publisher" — click *More info* then *Run anyway*. Checking the SHA-256 fingerprint at the bottom of this page is the only way to be sure the file you downloaded is the one published here.

---

La console de parc sait maintenant **demander à un poste distant quels logiciels sont en retard**, sans rien installer. Tout ce qui contacte **Internet** le dit. Les plantages et les longues périodes éteintes sont **mieux datés**. Et deux fausses alertes disparaissent. L'installation est la même qu'en 1.13.1.

## Les logiciels en retard d'un poste distant — point 15

**Pourquoi.** Un logiciel jamais mis à jour finit par planter, ou par garder des failles corrigées depuis longtemps. Jusqu'ici, il fallait être devant le poste pour le savoir : winget, l'outil de Microsoft qui connaît ces versions, ne s'utilise pas en ligne de commande depuis le compte système, celui d'un diagnostic à distance.

- **Une case « Mises à jour des logiciels (winget) »** à côté de « Lancer un diagnostic à distance ». Décochée par défaut, à chaque ouverture de la console.
- **Le rapport du poste** liste les logiciels installés pour tout le poste qui ont une version plus récente : version installée, version disponible, identifiant.
- **Rien n'est installé** : c'est une lecture. Installer les mises à jour depuis la console est prévu pour une version suivante.
- **FaultTracePC embarque pour cela les bibliothèques winget de Microsoft** : environ 10 Mo de plus une fois installé. Il n'y a rien à installer sur les postes, ni PowerShell 7 ni module.

**Essai réel les 21 et 22/12/2026** : diagnostic lancé depuis la console sur une machine virtuelle Windows 11, avec Internet puis Internet bloqué ; le rapport est revenu dans les deux cas.

## Le rapport ne tait plus les logiciels épinglés — point 137

**Constaté.** Un logiciel « épinglé » dans winget (gardé exprès dans sa version) disparaît de la liste des mises à jour, sans un mot. Le rapport laissait croire qu'il était à jour.

- **Les logiciels épinglés sont listés**, avec leur version, et cités dans la conclusion. FaultTracePC ne retire jamais une épingle.
- **Le nombre de logiciels dont winget ne connaît pas la version** est dit aussi : winget ne les liste pas, même en retard.

Les épingles ne se lisent que dans un diagnostic fait sur le poste, pas à distance.

## Internet : annoncé partout

Une seule règle : tout ce qui contacte Internet le dit.

- **Les cases** (winget sur le poste, winget à distance, vérification « au démarrage ») affichent une mention orange tant qu'elles sont cochées.
- **Les boutons** « Vérifier les mises à jour », « Rechercher et installer les mises à jour », « Réparation sur place » et « Installer WinDbg » le disent dans leur bulle d'aide.
- **« Installer WinDbg » demande maintenant confirmation**, comme les autres actions qui modifient le système.

## Plantages et longues absences mieux datés — point 136

**Constaté** sur un portable resté éteint 38 jours : l'écran bleu était daté du redémarrage, et la période éteinte commençait au démarrage précédent.

- **Une période éteinte après un arrêt inattendu commence au dernier signe de vie du poste** : le dernier événement que Windows a écrit avant.
- **Un écran bleu connu seulement par le redémarrage qui a suivi le dit**, avec les deux dates : le dernier signe de vie, et le démarrage où Windows l'a signalé.

## Deux fausses alertes en moins — points 134 et 135

- **Rapport du parc** : un même écran bleu, ou un même pilote mis en cause, n'est une « cause commune » critique que si au moins deux postes l'ont eu **pendant leur période analysée**. Sinon, c'est une information, avec les dates.
- **« Évolution depuis le dernier scan »** : un fichier de vidage que Windows n'a pas pu écrire n'est plus compté comme une nouvelle erreur de disque.

## Licences des composants tiers

La liste complète des composants embarqués (.NET, bibliothèques de capteurs, winget), leurs licences et l'adresse de leur code source sont maintenant livrées avec le logiciel : `THIRD-PARTY-NOTICES.txt` et le dossier `licences`. **Ces mentions manquaient dans les versions précédentes.** La construction s'arrête désormais si un composant livré n'y est pas cité.

## Limites, dites franchement

- **À distance, winget ne voit pas tout.** Les logiciels installés pour un seul utilisateur ne se lisent que dans sa session. Et ceux que winget ne relie à aucun catalogue n'apparaissent pas. Pour être sûr de tout mettre à jour, un contrôle manuel reste nécessaire : le rapport le dit.
- **Un poste resté en 1.13.1 ou avant ignore la case** : son rapport revient sans la partie winget, et sans message. Mettre les postes à jour d'abord.

## Ce qu'il faut mettre à jour, et où

Tous les postes : c'est le service de chaque poste qui interroge winget, et l'analyse faite sur le poste qui date les plantages. La console de parc, sur le poste d'administration, pour la nouvelle case et le rapport du parc.

## Ce qui ne change pas

- L'installation est la même qu'en 1.13.1. La case « Mode parc » garde le choix fait à l'installation précédente.
- Rappel : une liste `ADDLOCAL` installe exactement ce qu'elle nomme. `ADDLOCAL=Main` installe **sans** la console, même en mise à jour ; pour la garder, `ADDLOCAL=Main,ParkFeature`.
- Construite sur .NET 10.0.16, comme la 1.13.1.
- FaultTracePC demande un Windows 10 ou 11 à jour.
- Les analyses enregistrées par les versions précédentes restent lisibles.

## In English

**This release fixes three things found while reading the first remote report made by 1.14.1. Update every computer.**

- **Remote diagnosis: files in the right place.** A remote diagnosis wrote its repair scripts and its scan history to `C:\Windows\System32\FaultTracePC`, where any user of the computer could read them. They now go to `C:\ProgramData\FaultTracePC`, for administrators only. Existing files are moved there when the monitoring service starts. The report no longer tells you to look for the script in your own Documents folder.
- **Crashes from an older version say so.** When a program has been updated since its crashes, the report names the version that crashed instead of saying "problem still current". The warning stays: this does not prove the new version is healthy.
- **"Checked" only when it was checked.** The report could say that the program of a failing service still exists, although nobody had looked for it: drivers started on demand were left out. They are now checked too.

The notes below are in French. The full English description of the software is here: **[FaultTracePC — diagnose, monitor and repair a Windows PC](https://palisser.fr/spip.php?article31)**

| File | For whom |
|---|---|
| `FaultTracePC-1.14.2.msi` | Classic installation, or Group Policy deployment |
| `FaultTracePC-1.14.2-portable.zip` | No installation: unzip and run |

The `Source code` archives are generated automatically by GitHub: they contain the code, not the compiled software.

Set the language at install time: `msiexec /i FaultTracePC-1.14.2.msi FTPCLANG=en /qn`

Fleet console at install time: `msiexec /i FaultTracePC-1.14.2.msi /qn ADDLOCAL=Main,ParkFeature` (or `ADDLOCAL=ALL`).

**These files are not digitally signed.** Windows will show "Unknown publisher" — click *More info* then *Run anyway*. Checking the SHA-256 fingerprint at the bottom of this page is the only way to be sure the file you downloaded is the one published here.

---

Cette version corrige **trois défauts trouvés en relisant le premier rapport à distance de la 1.14.1**. Mettez à jour tous les postes. L'installation est la même qu'en 1.14.1.

## Diagnostic à distance : les fichiers au bon endroit — point 142

**Constaté** le 26/12/2026 : un diagnostic à distance écrivait ses scripts de réparation et l'historique des analyses dans `C:\Windows\System32\FaultTracePC`. Tout utilisateur du poste pouvait les lire. Et le rapport envoyait le lecteur chercher le script dans ses propres Documents, où il n'était pas.

- **Ces fichiers vont maintenant dans `C:\ProgramData\FaultTracePC`**, réservé aux administrateurs depuis la 1.14.1.
- **Les anciens sont repris** au démarrage du service de surveillance, historique compris. Seuls les fichiers qui portent exactement un nom donné par FaultTracePC sont déplacés ; les autres restent en place.
- **Le rapport dit sur quel poste lancer la réparation**, et comment.

La même correction vaut pour l'outil en ligne de commande lancé par une tâche ou une stratégie de groupe sous le compte système, sans `--output`.

## Un logiciel mis à jour depuis ses plantages — point 143

**Constaté** : huit plantages d'une ancienne version d'un logiciel, une version plus récente installée, et le rapport écrivait « problème toujours d'actualité ».

- **Le rapport nomme la version qui a planté** quand elle est plus ancienne que celle installée.
- **L'avertissement reste** : cela ne prouve pas que la nouvelle version est saine.

## « Vérifié » seulement si c'est vérifié — point 144

**Constaté** : le rapport affirmait que le programme d'un service en échec existait encore, sans l'avoir cherché. Les pilotes chargés à la demande étaient laissés de côté.

- **Leur fichier est maintenant cherché lui aussi.** S'il manque et que Windows a noté l'échec, le rapport le dit.
- **Sinon, le rapport ne prétend plus avoir vérifié.**

## Ce qu'il faut mettre à jour, et où

Tous les postes : c'est le poste analysé qui écrit ces fichiers et ce rapport.

## Ce qui ne change pas

- L'installation est la même qu'en 1.14.1. La case « Mode parc » garde le choix fait à l'installation précédente.
- Rappel : une liste `ADDLOCAL` installe exactement ce qu'elle nomme. `ADDLOCAL=Main` installe **sans** la console, même en mise à jour ; pour la garder, `ADDLOCAL=Main,ParkFeature`.
- Construite sur .NET 10.0.16, comme la 1.14.1.
- FaultTracePC demande un Windows 10 ou 11 à jour.
- Les analyses enregistrées par les versions précédentes restent lisibles.

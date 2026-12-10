## In English

**Security maintenance release: no new feature, no behaviour change.** Version 1.13.0 was meant to ship the .NET security update of 8 December 2026 (10.0.16), but it was in fact built with .NET 10.0.15: the build server had a newer .NET 11 development kit installed, and it was used instead of the .NET 10 one. This release is rebuilt on .NET 10.0.16, and the build now stops by itself if the embedded .NET is older than expected. If you installed 1.13.0, install 1.13.1.

The notes below are in French. The full English description of the software is here: **[FaultTracePC — diagnose, monitor and repair a Windows PC](https://palisser.fr/spip.php?article31)**

| File | For whom |
|---|---|
| `FaultTracePC-1.13.1.msi` | Classic installation, or Group Policy deployment |
| `FaultTracePC-1.13.1-portable.zip` | No installation: unzip and run |

The `Source code` archives are generated automatically by GitHub: they contain the code, not the compiled software.

Set the language at install time: `msiexec /i FaultTracePC-1.13.1.msi FTPCLANG=en /qn`

Fleet console at install time: `msiexec /i FaultTracePC-1.13.1.msi /qn ADDLOCAL=Main,ParkFeature` (or `ADDLOCAL=ALL`).

**These files are not digitally signed.** Windows will show "Unknown publisher" — click *More info* then *Run anyway*. Checking the SHA-256 fingerprint at the bottom of this page is the only way to be sure the file you downloaded is the one published here.

---

Version de maintenance de sécurité : aucune fonction nouvelle, aucun changement de comportement. **Si vous avez installé la 1.13.0, installez la 1.13.1.**

## Ce qui s'est passé avec la 1.13.0

La 1.13.0, publiée le 9 décembre 2026, devait apporter la mise à jour de sécurité de .NET du 8 décembre (10.0.16). **Elle ne l'apportait pas** : elle embarquait .NET 10.0.15, celui de novembre. Seules les quatre bibliothèques Microsoft étaient bien passées en 10.0.16.

**Constaté le 10 décembre**, sur un poste installé avec le MSI publié (empreinte identique à celle de la release) : le fichier `coreclr.dll` portait la version 10.0.15. C'est la vérification prévue après chaque publication qui l'a trouvé.

**La cause.** La machine de GitHub qui construit FaultTracePC avait, en plus du kit de développement .NET 10 demandé, un kit .NET 11 déjà installé. Sans consigne contraire, .NET prend le kit le plus récent : c'est le kit 11 qui a construit FaultTracePC, avec le .NET 10.0.15 qu'il connaissait. Rien ne l'a signalé.

## Ce qui change

- Construite sur **.NET 10.0.16**, la mise à jour de sécurité de Microsoft du 8 décembre 2026. Elle corrige 23 failles qui concernent .NET 10, dont 8 dans le cœur de .NET — l'une permet l'exécution de code à distance (CVE-2026-133293). Elles n'ont pas été analysées une par une pour FaultTracePC : la console de parc et la vérification des mises à jour passent par le réseau, c'est la raison de ne pas attendre.
- Bibliothèques Microsoft en 10.0.16, comme en 1.13.0.

## Pour que cela ne se reproduise pas

- La construction **impose désormais le kit .NET 10** le plus récent installé, jamais un kit d'une version supérieure (fichier `global.json`).
- Elle **s'arrête d'elle-même** si le .NET embarqué est plus ancien que la version attendue : rien n'est publié. Ce contrôle a arrêté une construction en .NET 10.0.15 le 10 décembre, avant la correction.
- La vérification après publication reste faite à chaque version.

## Ce qu'il faut mettre à jour, et où

Tous les postes où FaultTracePC est installé : chacun embarque sa copie de .NET. Sur un parc, la console le fait par la sélection.

## Ce qui ne change pas

- Tout ce qu'apporte la 1.13.0 (verdict sans « cause » quand rien n'est tombé en panne, alertes de température jamais critiques, réveil des postes depuis la console, rapport du parc limité aux pilotes chargés) est inchangé : voir ses notes.
- L'installation est la même qu'en 1.13.0. La case « Mode parc » garde le choix fait à l'installation précédente.
- Rappel : une liste `ADDLOCAL` installe exactement ce qu'elle nomme. `ADDLOCAL=Main` installe **sans** la console, même en mise à jour ; pour la garder, `ADDLOCAL=Main,ParkFeature`.
- FaultTracePC demande un Windows 10 ou 11 à jour.
- Les analyses enregistrées par les versions précédentes restent lisibles.

## In English

**This release improves program updates, after the first use on a real computer: one stuck installer no longer keeps the others waiting for 45 minutes, nor every time.**

- **A stuck installer is given up after 15 minutes.** Downloads keep their longer limit. The list still stops there, because starting another installer on top would be risky: restart the computer, then start again.
- **Failures are remembered.** A program whose update got stuck or failed on a computer is flagged, and "Tick everything" skips it until a newer version comes out. You can still tick it yourself.
- **Programs delivered as archives, remotely.** winget opened them through Windows Explorer, which the system account does not have. They now go through `tar`, which ships with Windows.
- **Clearer reasons.** winget's error codes are explained. An archive that winget could not open was reported as a failed installer. When a computer does not answer, the console now mentions the three minutes a freshly started Windows may need, and shows the addresses it found.
- **Known limit: Microsoft Store format apps, remotely.** Windows does not let the system account register them (Teams, .NET Native Runtime, for example). Update them from a session on the computer.

Update the console and every computer. The notes below are in French. The full English description of the software is here: **[FaultTracePC — diagnose, monitor and repair a Windows PC](https://palisser.fr/spip.php?article31)**

| File | For whom |
|---|---|
| `FaultTracePC-1.15.1.msi` | Classic installation, or Group Policy deployment |
| `FaultTracePC-1.15.1-portable.zip` | No installation: unzip and run |

The `Source code` archives are generated automatically by GitHub: they contain the code, not the compiled software.

Set the language at install time: `msiexec /i FaultTracePC-1.15.1.msi FTPCLANG=en /qn`

Fleet console at install time: `msiexec /i FaultTracePC-1.15.1.msi /qn ADDLOCAL=Main,ParkFeature` (or `ADDLOCAL=ALL`).

**These files are not digitally signed.** Windows will show "Unknown publisher" — click *More info* then *Run anyway*. Checking the SHA-256 fingerprint at the bottom of this page is the only way to be sure the file you downloaded is the one published here.

---

Cette version améliore la **mise à jour des logiciels**, après une première utilisation sur un vrai poste. L'installation est la même qu'en 1.15.0.

## Un installateur bloqué ne retient plus les autres

**Constaté** le 31/12/2026, à distance : l'installateur d'un logiciel est resté bloqué, très probablement devant une fenêtre que personne ne pouvait voir. FaultTracePC a attendu 45 minutes, puis arrêté la liste. Les logiciels suivants n'ont pas eu leur tour.

- **Un installateur est abandonné après 15 minutes.** Le téléchargement, lui, garde un délai long.
- **La liste s'arrête toujours à cet endroit** : l'installateur bloqué tourne encore, et en lancer un autre par-dessus serait risqué. Redémarrez le poste, puis relancez.
- **La fois suivante, il ne gêne plus** : voir ci-dessous.

## Les échecs sont retenus

- **Un logiciel dont la mise à jour a bloqué ou échoué est signalé**, avec la date. « Tout cocher » passe son tour, et `--update-software all` aussi.
- **Ce n'est pas une exclusion** : vous pouvez toujours le cocher. Une version plus récente, ou une réussite, efface le souvenir.
- **Chaque poste retient les siens** : le même logiciel peut très bien passer ailleurs.
- **Un problème passager n'est pas retenu** : réseau coupé, logiciel ouvert, redémarrage en attente.

## Les logiciels livrés en archive, à distance

**Constaté** le même jour : MobaXterm échouait à distance, alors qu'il se mettait à jour depuis une session ouverte sur un poste. Winget ouvre les archives avec l'Explorateur de Windows, fait pour une session avec un bureau ; à distance, il n'y en a pas.

- **À distance, FaultTracePC demande maintenant à winget d'utiliser `tar`**, un outil livré avec Windows.
- **Dans une session**, rien ne change : les réglages de winget choisis par l'utilisateur sont respectés.

## Des raisons plus claires

Les codes d'erreur de winget les plus utiles sont expliqués, et écrits une seule fois. Une archive que winget n'avait pas pu ouvrir était présentée, à tort, comme un échec de l'installateur.

Quand un poste ne répond pas, la console précise qu'un Windows qui vient de démarrer peut mettre trois minutes, et donne les adresses trouvées pour ce nom. Un nom qui mène aussi à une carte virtuelle (VirtualBox par exemple) peut envoyer la console vers la mauvaise machine.

## Limites, dites franchement

- **Certains logiciels ne se mettent pas à jour avec winget**, ou seulement depuis une session ouverte sur le poste. FaultTracePC le dit. Dans le second cas, utilisez la boîte à outils sur le poste.
- **Les applications au format du Microsoft Store** (Teams ou Microsoft .NET Native Runtime, par exemple) échouent à distance : Windows interdit au compte système de les enregistrer. Mettez-les à jour depuis une session ouverte sur le poste.
- **Un très gros logiciel** qui télécharge pendant son installation peut dépasser les 15 minutes. Mettez-le à jour à la main.

## Ce qu'il faut mettre à jour, et où

La console de parc et tous les postes : c'est le poste qui abandonne un installateur bloqué, et qui retient les échecs.

## Ce qui ne change pas

- L'installation est la même qu'en 1.15.0. La case « Mode parc » garde le choix fait à l'installation précédente.
- Rappel : une liste `ADDLOCAL` installe exactement ce qu'elle nomme. `ADDLOCAL=Main` installe **sans** la console, même en mise à jour ; pour la garder, `ADDLOCAL=Main,ParkFeature`.
- Construite sur .NET 10.0.16, comme la 1.15.0.
- FaultTracePC demande un Windows 10 ou 11 à jour.
- Les réglages des logiciels et les analyses enregistrées par les versions précédentes restent lisibles.

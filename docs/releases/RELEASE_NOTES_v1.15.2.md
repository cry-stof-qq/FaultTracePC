## In English

**This release updates Microsoft Store apps on a remote computer, and says clearly when a computer's name leads to the wrong machine.**

- **Microsoft Store apps, remotely.** A new button, "Store apps", in the window of a remote computer. FaultTracePC asks the computer's own Store to update its apps, watches for 5 minutes, then lists what changed. The Store updates all of them: you cannot choose which ones, and apps marked "Never update" are not protected from it. If nobody is signed in, some apps will not be updated.
- **Wrong address.** With a VPN or a virtual network card (VirtualBox, Hyper-V), a computer's name can lead to the console itself. The console now says so, with the addresses, instead of a page of general advice from Windows.
- **Confirmed:** programs delivered as archives (fixed in 1.15.1) do update remotely. Checked with MobaXterm.

Update the console and every computer: a computer still on 1.15.1 refuses the Store request, and the console says why. The notes below are in French. The full English description of the software is here: **[FaultTracePC — diagnose, monitor and repair a Windows PC](https://palisser.fr/spip.php?article31)**

| File | For whom |
|---|---|
| `FaultTracePC-1.15.2.msi` | Classic installation, or Group Policy deployment |
| `FaultTracePC-1.15.2-portable.zip` | No installation: unzip and run |

The `Source code` archives are generated automatically by GitHub: they contain the code, not the compiled software.

Set the language at install time: `msiexec /i FaultTracePC-1.15.2.msi FTPCLANG=en /qn`

Fleet console at install time: `msiexec /i FaultTracePC-1.15.2.msi /qn ADDLOCAL=Main,ParkFeature` (or `ADDLOCAL=ALL`).

**These files are not digitally signed.** Windows will show "Unknown publisher" — click *More info* then *Run anyway*. Checking the SHA-256 fingerprint at the bottom of this page is the only way to be sure the file you downloaded is the one published here.

---

Cette version met à jour les **applications du Microsoft Store d'un poste distant**, et dit clairement quand le nom d'un poste mène à la mauvaise machine. L'installation est la même qu'en 1.15.1.

## Les applications du Microsoft Store, à distance

**Constaté** en 1.15.1 : ces applications échouaient à distance. Windows interdit au compte système de les enregistrer, et winget ne sait le contourner qu'en les installant pour tous les comptes du poste.

- **Un bouton « Applications du Store »**, dans la fenêtre des logiciels d'un poste distant. FaultTracePC demande au Store du poste de faire lui-même ses mises à jour, avec la commande de Windows prévue pour la gestion des postes.
- **Il observe pendant 5 minutes**, puis liste ce qui a changé de version. Le résultat est aussi noté dans le journal, sur le poste et sur la console.
- **FaultTracePC ne demande pas de les installer pour tous les comptes** : il demande seulement leur mise à jour.

## Un nom de poste qui mène à la mauvaise machine

**Constaté** le 01/01/2027 : avec un VPN, le nom d'un poste menait à l'adresse de sa carte VirtualBox, qui était aussi celle du PC de la console. La console se répondait à elle-même, et affichait une page de conseils généraux de Windows.

- **La console le dit maintenant en deux phrases**, avec les adresses trouvées et quoi faire.
- **Dans les autres cas**, elle ne garde que la première ligne du message de Windows.

Rien n'a jamais été lancé au mauvais endroit : Windows refuse une machine qui n'est pas celle qu'on a nommée.

## Confirmé depuis la 1.15.1

Les logiciels livrés en archive se mettent bien à jour à distance : vérifié avec MobaXterm, de la 26.4 à la 26.7.

## Limites, dites franchement

- **Le Store met à jour toutes ses applications** : on ne peut pas choisir lesquelles, et « Ne jamais mettre à jour » n'y change rien.
- **Si aucune session n'est ouverte** sur le poste, certaines applications ne seront pas mises à jour.
- **« Rien n'a changé »** veut dire que tout est à jour, ou que le Store n'a pas fini. Windows ne permet pas de les distinguer.
- **Teams** : rien ne garantit qu'il se mette à jour de cette façon. Microsoft fournit son propre outil pour l'installer sur tout un poste.

## Ce qu'il faut mettre à jour, et où

La console de parc et tous les postes. Un poste resté en 1.15.1 refuse la demande au Store, et la console dit pourquoi ; le reste fonctionne.

## Ce qui ne change pas

- L'installation est la même qu'en 1.15.1. La case « Mode parc » garde le choix fait à l'installation précédente.
- Rappel : une liste `ADDLOCAL` installe exactement ce qu'elle nomme. `ADDLOCAL=Main` installe **sans** la console, même en mise à jour ; pour la garder, `ADDLOCAL=Main,ParkFeature`.
- Construite sur .NET 10.0.16, comme la 1.15.1.
- FaultTracePC demande un Windows 10 ou 11 à jour.
- Les réglages des logiciels et les analyses enregistrées par les versions précédentes restent lisibles.

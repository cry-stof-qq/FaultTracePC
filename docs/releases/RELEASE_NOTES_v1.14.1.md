## In English

**This release restricts the data folder to administrators, and announces one Internet contact that 1.14.0 had left out. Update every computer.**

- **Your reports are now for administrators only.** FaultTracePC keeps a copy of each report in `C:\ProgramData\FaultTracePC`. Anyone with a session on the computer could read it. Only the system account and administrators now have access, including on computers where FaultTracePC is already installed.
- **Portable version: please update.** Monitoring installed from the ZIP archive runs from that same folder, with full rights. A user of the computer could drop a file there that the service might have loaded. **After updating, uninstall then reinstall monitoring with the 📡 button.** Monitoring installed by the MSI does not run from that folder.
- **The WinDbg analysis now says it contacts the Internet.** It downloads files from Microsoft (symbols) to name the faulting driver. The 1.14.0 notes said everything was announced: this one had been left out.
- **Readable buttons.** Coloured buttons stay readable under the mouse and when disabled. The buttons at the bottom of the fleet console are no longer cut off.

The notes below are in French. The full English description of the software is here: **[FaultTracePC — diagnose, monitor and repair a Windows PC](https://palisser.fr/spip.php?article31)**

| File | For whom |
|---|---|
| `FaultTracePC-1.14.1.msi` | Classic installation, or Group Policy deployment |
| `FaultTracePC-1.14.1-portable.zip` | No installation: unzip and run |

The `Source code` archives are generated automatically by GitHub: they contain the code, not the compiled software.

Set the language at install time: `msiexec /i FaultTracePC-1.14.1.msi FTPCLANG=en /qn`

Fleet console at install time: `msiexec /i FaultTracePC-1.14.1.msi /qn ADDLOCAL=Main,ParkFeature` (or `ADDLOCAL=ALL`).

**These files are not digitally signed.** Windows will show "Unknown publisher" — click *More info* then *Run anyway*. Checking the SHA-256 fingerprint at the bottom of this page is the only way to be sure the file you downloaded is the one published here.

---

Cette version **réserve le dossier de données aux administrateurs** et annonce un contact avec **Internet** que la 1.14.0 avait oublié. Mettez à jour tous les postes. L'installation est la même qu'en 1.14.0.

## Vos rapports, réservés aux administrateurs — point 141

**Constaté** le 26/12/2026 sur un poste installé : toute personne ouvrant une session sur le poste pouvait lire la copie des rapports, dans `C:\ProgramData\FaultTracePC\Reports`. Un rapport contient le nom du poste, la liste des logiciels et des messages de Windows.

- **Seuls le compte système et les administrateurs ont accès au dossier** `C:\ProgramData\FaultTracePC` et à tout ce qu'il contient.
- **Un poste déjà installé est corrigé dès sa mise à jour**, rapports déjà présents compris.
- **Garde-fou** : si ce dossier, ou un de ses sous-dossiers, est un lien vers un autre endroit du disque, FaultTracePC ne change aucun droit et le note dans `erreurs.log`.

## Version portable : mettez à jour — point 141

La surveillance installée depuis l'archive ZIP s'exécute depuis ce même dossier, avec tous les droits. Un utilisateur du poste pouvait y déposer un fichier que le service aurait pu charger.

- **Le dossier est protégé avant d'y copier le service** ; sinon, le service n'est pas installé.
- **L'ancien contenu est vidé** avant la copie.
- **À faire après la mise à jour** : désinstaller puis réinstaller la surveillance avec le bouton 📡.

La surveillance posée par le programme d'installation (MSI) ne s'exécute pas depuis ce dossier.

## L'analyse WinDbg annonce Internet — point 140

Pour nommer le pilote fautif, l'analyse d'un écran bleu par WinDbg télécharge des fichiers de Microsoft, les symboles. **Les notes de la 1.14.0 disaient que tout était annoncé : c'était faux pour cette analyse.**

- **Une mention orange** à côté de la case « Analyse profonde (WinDbg) », tant qu'elle est cochée.
- **Les bulles d'aide** de cette case, de l'assistant « Je ne sais pas ce que j'ai », de la réparation DISM et du diagnostic à distance le disent aussi, comme la confirmation du diagnostic à distance.

## Boutons lisibles — point 138

- **Les boutons de couleur** restent lisibles sous la souris et quand ils sont désactivés.
- **Les boutons du bas de la console** ne sont plus coupés quand la case winget est cochée.

## Limite, dite franchement

Ouvrir `C:\ProgramData\FaultTracePC` à la main, par exemple pour lire `erreurs.log`, demande maintenant les droits d'administrateur.

## Ce qu'il faut mettre à jour, et où

Tous les postes : c'est le service de chaque poste qui protège son dossier. La console de parc, sur le poste d'administration, pour les boutons.

## Ce qui ne change pas

- L'installation est la même qu'en 1.14.0. La case « Mode parc » garde le choix fait à l'installation précédente.
- Rappel : une liste `ADDLOCAL` installe exactement ce qu'elle nomme. `ADDLOCAL=Main` installe **sans** la console, même en mise à jour ; pour la garder, `ADDLOCAL=Main,ParkFeature`.
- Construite sur .NET 10.0.16, comme la 1.14.0.
- FaultTracePC demande un Windows 10 ou 11 à jour.
- Les analyses enregistrées par les versions précédentes restent lisibles.

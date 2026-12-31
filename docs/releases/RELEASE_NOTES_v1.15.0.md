## In English

**This release updates your programs: on the computer in front of you, or on a remote one from the fleet console. You choose which ones, and nothing is ticked beforehand.**

- **Updating programs.** In the toolbox, "Update the programs…" lists those with a newer version according to winget, Microsoft's tool, and updates the ones you tick, one after the other. After each one, FaultTracePC reads the version again instead of taking winget's word for it.
- **On a remote computer too.** In the fleet console, "Machine's programs…" opens the same window. Before starting, it says whether someone has an open session on that computer. It goes through Windows remote management with your administrator account, like the deployment: the monitoring service stays read-only.
- **"Never update", and installer arguments.** Set per program, kept from one time to the next, and respected by "Tick everything". No exclusion ships with the software.
- **Command line.** `--list-software-updates` and `--update-software`.
- **Windows Update window in English.** A few words and the file sizes were still in French.

Both the console and the remote computer need version 1.15.0. The notes below are in French. The full English description of the software is here: **[FaultTracePC — diagnose, monitor and repair a Windows PC](https://palisser.fr/spip.php?article31)**

| File | For whom |
|---|---|
| `FaultTracePC-1.15.0.msi` | Classic installation, or Group Policy deployment |
| `FaultTracePC-1.15.0-portable.zip` | No installation: unzip and run |

The `Source code` archives are generated automatically by GitHub: they contain the code, not the compiled software.

Set the language at install time: `msiexec /i FaultTracePC-1.15.0.msi FTPCLANG=en /qn`

Fleet console at install time: `msiexec /i FaultTracePC-1.15.0.msi /qn ADDLOCAL=Main,ParkFeature` (or `ADDLOCAL=ALL`).

**These files are not digitally signed.** Windows will show "Unknown publisher" — click *More info* then *Run anyway*. Checking the SHA-256 fingerprint at the bottom of this page is the only way to be sure the file you downloaded is the one published here.

---

Jusqu'ici, FaultTracePC disait quels logiciels étaient en retard. Il sait maintenant **les mettre à jour**, sur le poste ou à distance. L'installation est la même qu'en 1.14.2.

## Mettre à jour les logiciels du poste — point 15

**Pourquoi.** Un logiciel jamais mis à jour finit par planter, ou par garder des failles corrigées depuis longtemps.

- **Une fenêtre dans la boîte à outils** : « 📦 Mettre à jour les logiciels… ». Elle liste les logiciels qui ont une version plus récente d'après winget, l'outil de Microsoft.
- **Rien n'est coché d'avance.** « Tout cocher » prend tout ce qui est proposé, ou vous cochez seulement ce que vous voulez.
- **Une confirmation avant de lancer** : elle nomme les logiciels et les versions, et rappelle que les conditions de licence des éditeurs sont acceptées en votre nom.
- **Un logiciel après l'autre.** FaultTracePC relit la version après chacun, sans croire winget sur parole. Un échec n'arrête pas les suivants.
- **« Arrêter après ce logiciel »** : jamais au milieu d'une installation, qui pourrait laisser un logiciel abîmé.

## Garder une version, ou une configuration

- **« Ne jamais mettre à jour »** : logiciel par logiciel, retenu d'une fois à l'autre, et respecté par « Tout cocher ». Aucune exclusion n'est livrée d'avance.
- **Des paramètres pour l'installateur**, afin de garder l'adresse d'un serveur par exemple. C'est l'installateur du logiciel qui décide s'il les suit : essayez sur un seul poste d'abord. N'y mettez pas de mot de passe, ils sont gardés en clair.
- **Les logiciels épinglés dans winget** sont laissés de côté aussi, avec la raison.

## À distance, depuis la console de parc

- **« 📦 Logiciels du poste… »**, dans l'onglet Supervision, ouvre la même fenêtre pour le poste sélectionné. Un poste à la fois.
- **La personne qui travaille sur ce poste ne verra aucun message**, et un logiciel peut se fermer pendant sa mise à jour. La confirmation dit donc si quelqu'un y a une session ouverte à ce moment-là : prévenez-la avant.
- **Le chemin est celui du déploiement** : la gestion à distance de Windows, avec votre compte administrateur. Le service de surveillance reste en lecture seule, et le secret du parc ne permet pas d'installer.
- **Les réglages faits depuis la console** valent pour tous les postes mis à jour depuis elle, et pour le PC de la console. Ceux d'un poste s'y ajoutent.

## En ligne de commande

`--list-software-updates` liste sans rien installer. `--update-software all --accept-package-agreements` met à jour. À la place de « all », des identifiants winget séparés par des virgules.

## Corrigé aussi

La fenêtre Windows Update affichait encore quelques mots et les tailles en français quand le logiciel était en anglais.

## Essais réels, le 31/12/2026

Machine virtuelle Windows, sur le poste puis à distance : GitHub CLI, 7-Zip, PuTTY, Notepad++, WinMerge, KeePassXC, App Installer, Teams et Outlook mis à jour. « Windows App Runtime 1.6 » est resté dans la même version alors que winget annonçait une réussite : FaultTracePC l'a signalé.

## Limites, dites franchement

- **Winget ne connaît pas tous les logiciels.** À distance, il ne voit que ceux installés pour tout le poste, et pas tous.
- **Pas encore essayé** : un logiciel ouvert pendant sa mise à jour, une mise à jour qui demande un redémarrage, et un poste d'un vrai domaine. Commencez par un seul poste.
- **Un poste éteint n'est pas réveillé** par cette fenêtre : l'onglet Inventaire sait le faire.

## Ce qu'il faut mettre à jour, et où

La console de parc, et tous les postes : c'est FaultTracePC, sur le poste, qui fait la mise à jour. Sur un poste resté en 1.14.2, rien n'est mis à jour, et la console le dit.

## Ce qui ne change pas

- L'installation est la même qu'en 1.14.2. La case « Mode parc » garde le choix fait à l'installation précédente.
- Rappel : une liste `ADDLOCAL` installe exactement ce qu'elle nomme. `ADDLOCAL=Main` installe **sans** la console, même en mise à jour ; pour la garder, `ADDLOCAL=Main,ParkFeature`.
- Construite sur .NET 10.0.16, comme la 1.14.2.
- FaultTracePC demande un Windows 10 ou 11 à jour.
- Les analyses enregistrées par les versions précédentes restent lisibles.

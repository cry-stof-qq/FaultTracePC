## In English

**This release stops the report from naming a "cause" when nothing failed, wakes fleet computers from the console, and is built on the December 2026 .NET security update.**

- **No failure, no cause.** When the only critical findings are real-time threshold alerts, and the period had no blue screen and no abnormal shutdown, the verdict now says "No failure over the period", then names the point to watch. Before, a single memory alert could make the report write "Most likely cause: MEMORY EXHAUSTION" on a computer that never crashed.
- **Temperature alerts are no longer critical.** The real-time "processor temperature high" and "graphics card temperature high" alerts are still raised at the same threshold, but as warnings: depending on the model, 95 °C or even 100 °C can be normal. Whether the processor actually slowed down is judged by the report, on its measured frequency. Critical temperature alerts recorded by earlier versions are read the same way.
- **Wake computers from the fleet console.** "⏰ Wake the selection" in the Inventory tab (ticked computers), "⏰ Wake the selected machine(s)" in the Monitoring tab's right-click menu. Nothing is installed or changed. The result says, computer by computer, where the network (MAC) address came from, or which sources were missing.
- **Fleet report: only loaded drivers are compared.** Drivers that Windows registers for hardware that is not there (for example AMD chipset drivers on Intel computers) are no longer reported as "to be updated".
- **Security.** Built on .NET 10.0.16, the security update of 8 December 2026. A known high or critical vulnerability in a component now stops the build.

The notes below are in French. The full English description of the software is here: **[FaultTracePC — diagnose, monitor and repair a Windows PC](https://palisser.fr/spip.php?article31)**

| File | For whom |
|---|---|
| `FaultTracePC-1.13.0.msi` | Classic installation, or Group Policy deployment |
| `FaultTracePC-1.13.0-portable.zip` | No installation: unzip and run |

The `Source code` archives are generated automatically by GitHub: they contain the code, not the compiled software.

Set the language at install time: `msiexec /i FaultTracePC-1.13.0.msi FTPCLANG=en /qn`

Fleet console at install time: `msiexec /i FaultTracePC-1.13.0.msi /qn ADDLOCAL=Main,ParkFeature` (or `ADDLOCAL=ALL`).

**These files are not digitally signed.** Windows will show "Unknown publisher" — click *More info* then *Run anyway*. Checking the SHA-256 fingerprint at the bottom of this page is the only way to be sure the file you downloaded is the one published here.

---

Quatre changements : le verdict **ne nomme plus de « cause » quand rien n'est tombé en panne** ; les alertes de **température** ne sont plus critiques ; la console de parc **réveille les postes** ; le rapport du parc **ne compare plus que les pilotes réellement chargés**. Et la version est construite sur la **mise à jour de sécurité de .NET du 08/12/2026**. L'installation est la même qu'en 1.12.0.

## Pas de panne, pas de « cause » — point 120

**Pourquoi.** Deux cas réels en novembre 2026. Sur un poste de salle de cours, la seule alerte « Mémoire virtuelle presque saturée : 97 % » faisait écrire au rapport « Cause la plus probable : SATURATION DE LA MÉMOIRE » — sans aucun plantage. Sur un portable, des alertes de température faisaient pencher le verdict vers « MATÉRIELLE », sans aucun écran bleu.

**Ce que dit maintenant le verdict.** Quand les seules conclusions critiques viennent d'alertes de la surveillance en temps réel, et qu'il n'y a eu sur la période **ni écran bleu ni arrêt anormal** : « Pas de panne sur la période : aucun plantage, aucun arrêt anormal. Mais la surveillance en temps réel a relevé un point à surveiller — … ». Les cartes d'alerte restent affichées, en tête. Dès qu'il y a un écran bleu, un arrêt anormal ou une autre conclusion critique, le verdict reste celui d'avant (« Cause la plus probable : … »).

## Les alertes de température ne sont plus critiques — point 120

**Pourquoi.** Mesuré sur un portable réel : 100 °C **sans ralentir**. Selon les modèles, 95 °C est une limite, ou une température de travail normale. Une alerte qui ne connaît que la température ne peut pas savoir si le processeur souffre.

- **« Température du processeur élevée »** et **« Température de la carte graphique élevée »** : toujours émises dès le même seuil, mais au niveau **à surveiller**, jamais critique.
- **Nouveau texte de l'alerte du processeur** : « Le processeur dépasse N °C de façon soutenue. Selon les modèles, il peut alors ralentir pour se protéger : le rapport de diagnostic dit, en mesurant sa fréquence, s'il a réellement ralenti. » Les alertes déjà archivées prennent ce texte à la lecture.
- **Les alertes critiques écrites par les versions précédentes** sont relues de la même façon dans le rapport. La boîte noire, elle, garde ce qui a été écrit.
- **Quand le rapport a conclu sur la fréquence** (« bridé par la chaleur » ou « sans ralentir »), la carte de l'alerte de température n'est plus montrée en double : la conclusion sur la fréquence rappelle combien d'alertes la boîte noire contient.

**La limite écrite dans les notes de la 1.12.0** — « l'alerte en temps réel peut encore faire pencher le verdict vers MATÉRIELLE » — **ne vaut plus**.

## Réveiller des postes depuis la console — point 88

**Pourquoi.** Un rapport du parc ne compare que les postes allumés : salle éteinte, il en comparait 6 sur 12. Réveiller un poste où le logiciel est déjà installé ne doit pas demander de lancer un déploiement.

- **Onglet Inventaire** : bouton « ⏰ Réveiller la sélection », pour les postes **cochés**.
- **Onglet Supervision** : « ⏰ Réveiller le(s) poste(s) sélectionné(s) » au clic droit, pour les postes **sélectionnés** (Ctrl+clic, Maj+clic).
- **Au-delà d'un poste, une confirmation annonce le nombre avant.** 100 postes au plus par réveil.
- **Rien n'est installé ni modifié** : un poste déjà allumé est seulement constaté allumé.
- **L'adresse réseau (MAC)** est cherchée, dans l'ordre, sur le serveur DHCP, dans le fichier d'adresses MAC (tous deux réglés dans l'onglet Inventaire), puis dans la mémoire réseau de la console (cache ARP).
- **Le compte rendu dit, poste par poste,** d'où vient l'adresse, ou quelles sources ont manqué ; et s'il a été réveillé, s'il était déjà allumé, ou si le signal est parti sans réponse.

**Essai réel le 23/11/2026** : neuf postes éteints réveillés d'un coup, huit ont répondu ; le rapport du parc a ensuite comparé 10 postes sur 12.

**Le fichier d'adresses MAC garde toutes ses colonnes.** Quand le script de déploiement y notait l'adresse d'un poste arrivant en tête de l'ordre alphabétique, le fichier pouvait ressortir avec les seules colonnes Nom et MAC : les autres colonnes (IP, date…) de toutes les lignes étaient perdues. Il garde maintenant toutes ses colonnes.

## Rapport du parc : seulement les pilotes chargés — point 130

**Constaté.** Le rapport du parc disait « à mettre à jour » des pilotes de puce AMD sur des postes à processeur Intel, d'après la version installée sur le seul portable AMD du parc. Ces pilotes sont inscrits par Windows sur tous les postes, mais jamais chargés là où le matériel est absent.

**Maintenant**, chaque diagnostic note les pilotes réellement **chargés**, et seuls ceux-là sont comparés d'un poste à l'autre. Un poste qui n'a pas encore la 1.13.0 garde l'ancienne comparaison : les cartes disparaissent à mesure que les postes sont mis à jour et diagnostiqués.

## Sécurité — points 117 et 131

- **Construite sur .NET 10.0.16**, la mise à jour de sécurité de Microsoft du 08/12/2026. .NET est embarqué dans le logiciel : seule une nouvelle construction de FaultTracePC l'apporte. Les quatre bibliothèques Microsoft utilisées passent aussi en 10.0.16.
- **Une faille connue de gravité élevée ou critique dans un composant arrête désormais la construction.** Avant, elle ne faisait qu'un avertissement, et une version pouvait sortir avec.

## Limites, dites franchement

- **Le réveil ne traverse pas les routeurs** : un poste sur un autre réseau (VLAN) que la console ne se réveillera pas. Un portable en Wi-Fi non plus. Et le réveil par le réseau doit être autorisé dans le BIOS du poste.
- **Sans serveur DHCP ni fichier d'adresses MAC**, seule la mémoire réseau de la console peut donner l'adresse d'un poste éteint, et elle est souvent vide : la confirmation le dit, quand plusieurs postes sont choisis.
- **L'alerte en temps réel « Erreur disque signalée par Windows »** conseille encore de sauvegarder sans attendre, même pour un support débranché depuis (une clé USB), alors que le rapport conclut « rien à réparer ».
- **Les cartes « pilote » du rapport du parc** comparent encore des modèles de postes différents entre eux : une version de pilote de fabricant propre à un modèle peut y paraître « ancienne ».

## Ce qu'il faut mettre à jour, et où

Tous les postes : c'est le service de chaque poste qui émet les alertes de température, et l'analyse faite sur le poste qui écrit son verdict et la liste de ses pilotes chargés. La console de parc, sur le poste d'administration, pour le réveil et le rapport du parc.

## Ce qui ne change pas

- L'installation est la même qu'en 1.12.0. La case « Mode parc » garde le choix fait à l'installation précédente.
- Rappel : une liste `ADDLOCAL` installe exactement ce qu'elle nomme. `ADDLOCAL=Main` installe **sans** la console, même en mise à jour ; pour la garder, `ADDLOCAL=Main,ParkFeature`.
- FaultTracePC demande un Windows 10 ou 11 à jour.
- Les analyses enregistrées par les versions précédentes restent lisibles.

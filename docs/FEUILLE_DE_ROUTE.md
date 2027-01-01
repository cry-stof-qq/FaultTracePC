# FaultTracePC — feuille de route

État au 05/09/2026. Document de travail, pas un engagement.

## Où on en est

| Version | État |
|---|---|
| 1.2.2 | **publiée** — MSI + ZIP + sommes de contrôle |
| 1.2.3 | **publiée** — release GitHub, 4 fichiers, sommes de contrôle |
| 1.3.0 | **publiée** — release GitHub, MSI + ZIP, 250 tests verts |
| 1.3.1 | **publiée** — journal des pannes, stratégie d'exécution, 262 tests verts |
| 1.4.0 | **publiée** — ce que l'utilisateur lit : fraîcheur, déduplication, repli, tampon de format |
| 1.4.1 | **publiée** — apostrophe typographique dans le script de réparation (point 37) |
| 1.5.0 | **publiée** — thème unique **le parc** — secret maître et jeton dérivé (13, 14, 27), plus le point 36 et le refus des options inconnues |
| 1.5.1 | correctif de déploiement — le paquet sait se remplacer lui-même, pare-feu posé par la ligne de commande, procédure écrite |
| 1.5.2 | **publiée** — deux défauts constatés, sans nouvelle surface : la langue d'un rapport distant (point 45) et le lanceur `.bat` du script de réparation (point 36, moitié restante). 428 tests verts |
| 1.6.0 | **publiée** le 18/09/2026 — thème **un rapport doit nommer la panne qu'il a sous les yeux** — seize points, 48 à 63, livrés les 17 et 18/09/2026 |
| 1.6.1 | **publiée** le 18/09/2026 — correctifs constatés sur deux rapports 1.6.0 réels, plus deux ajouts demandés dans la foulée — points 65 à 71, 513 tests verts |
| 1.6.2 | **publiée** le 18/09/2026 — sept correctifs constatés sur un rapport 1.6.1 réel, dont **deux créés par la 1.6.1 elle-même** — points 72 à 78, 616 tests verts |
| 1.7.0 | **jamais publiée** — construite et éprouvée sur un parc réel les 19, 20 et 21/09/2026. Cinq défauts en sont sortis, dont trois qu'aucune relecture de code n'aurait trouvés. Publier 1.7.0 puis 1.7.1 à trois jours d'intervalle n'aurait rien appris à personne |
| 1.7.1 | **publiée** le 21/09/2026 — thème **le parc entre dans le logiciel** — points 64 (déploiement, quatre lots) ✔, 43 (archivage des alertes) ✔ et 46 (boîte noire distante) ✔. C'est la 1.7.0 corrigée : voir « La matinée du 21/09/2026 », défauts A à E |
| 1.8.0 | **publiée le 10/10/2026** — release créée par le travail « Publication » sur le tag `v1.8.0` (commit `32e924d`) ; empreintes publiées : MSI `1eb0a293…5ade09`, ZIP `dbfd4caf…62d60b8`. Articles palisser.fr mis à jour le même jour : article 30 (français) et 31 (anglais) — section « Nouveau en 1.8.0 », version actuelle, commandes `msiexec` ; articles 32, 33 et 34 vérifiés, sans mention de version à changer. — publication décidée le 10/10/2026 — par le tag `v1.8.0` : c'est le travail « Publication » de GitHub qui construit le MSI et le ZIP à partir du commit tagué, et qui ajoute lui-même les sommes SHA-256 au corps de la release. Les fichiers essayés sur les deux postes ont été construits localement à partir des mêmes sources ; ce ne sont pas, octet pour octet, ceux qui sont publiés. (Erreur corrigée le même jour : une section SHA-256 calculée sur les fichiers locaux avait été ajoutée aux notes — elle aurait donné des empreintes fausses pour les fichiers publiés, et a été retirée avant le tag.) — **en préparation de publication depuis le 10/10/2026** (numéro de version passé à 1.8.0, notes de version écrites ; MSI construit et **installé par-dessus la 1.7.1 sur le poste de l'auteur le 10/10/2026** — version affichée 1.8.0, service redémarré, rapport complet avec toutes les nouvelles cartes et conclusions ; un défaut trouvé et corrigé à cette occasion, voir point 86. **Essai sur un poste en mode parc réussi le 10/10/2026** : poste hors domaine en 1.7.1, mis à jour en 1.8.0 par installation locale du MSI — réglage du mode parc présent avant et après, service redémarré, console : version 1.8.0, « surveillance active », boîte noire ouverte à distance. **Confirmation faite le 12/10/2026** depuis la console, sur les postes du domaine : les 8 postes joignables sur 10 affichent la version 1.8.0 et « surveillance active » ; les deux autres étaient éteints (« délai dépassé »), dont un poste hors de l'établissement. Constaté en préparant la construction : `build\publish.ps1` portait encore `1.6.2` comme version par défaut de l'archive portable — passé à 1.8.0) — en cours depuis le 09/10/2026 — thème **le rapport rapproche ce qu'il sait** — points 80 à 87, ce qu'un rapport sur une machine inconnue a montré. Décidé le 09/10/2026 : passe AVANT winget, parce qu'il touche à la promesse même du logiciel — trouver la cause d'une panne — et sert tous les utilisateurs, pas seulement un parc |
| 1.8.1 | **publiée le 12/10/2026** — release créée par le travail « Publication » sur le tag `v1.8.1` (commit `eacbd0d`). Point 90 vérifié le même jour après publication de l'essai : sur le poste du parc mis à jour, relevés à 16:54:57, :47, :37, :27… — 10 secondes exactement. Point 98 **vérifié le 17/10/2026** sur le poste de l'auteur : une erreur WHEA réelle (09:32:25) a été archivée par la console avec le niveau « warn » (« à surveiller ») et le numéro d'événement 17 (`va`), là où les précédentes, écrites par la 1.8.0, étaient toutes « crit ». Articles palisser.fr mis à jour le même jour : article 30 (français) et 31 (anglais) — section « Nouveau en 1.8.1 » / « New in 1.8.1 » au-dessus de celle de la 1.8.0, version actuelle 1.8.1, quatre commandes `msiexec` passées à 1.8.1 ; vérifié sur les pages publiques. — en cours depuis le 12/10/2026 — thème **un rapport de parc qui ne se trompe pas** — correctifs constatés sur le rapport du parc du 12/10/2026, dans cet ordre : 95 (conseil de divergence) → 98 (gravité des erreurs WHEA) → 97 (postes comparés nommés) → 92 (barre d'état coupée) → 90 (horloge fixe de 10 s). Ordre et répartition choisis le 12/10/2026, l'auteur ayant donné son accord sur tous les points et laissé l'ordre au choix : d'abord ce qui donne un conseil faux ou une alarme exagérée, puis ce qui manque au rapport, puis le confort. **Les cinq lots livrés le 12/10/2026** (95, 98, 97, 92, 90). **En préparation de publication depuis le 12/10/2026** : numéro de version passé à 1.8.1 (projets App, Cli et Monitor, `build\publish.ps1`, `installer\build-msi.ps1`), notes de version écrites (`docs/releases/RELEASE_NOTES_v1.8.1.md`, sans section SHA-256 : c'est le travail « Publication » qui l'ajoute sur ses propres fichiers). **Essai du 12/10/2026** : MSI 1.8.1 installé sur le poste de l'auteur (version 1.8.1 affichée, service en cours d'exécution) et déployé sur un poste du parc (celui des erreurs WHEA). Vérifiés sur pièce : point 92 (barre d'état lisible en entier), point 95 (le poste le plus à jour n'est plus désigné en retard ; ce sont les deux autres qui sont nommés), point 97 (« Comparaison faite sur 3 poste(s) sur 10 », sept postes nommés avec leur raison, dont trois « jamais analysé »). Non vérifiables sur le moment : point 98 (aucune nouvelle erreur WHEA depuis la mise à jour — la dernière alerte archivée date d'avant), point 90 (la boîte noire montrée était celle d'un poste resté en 1.8.0, où les relevés tombaient déjà toutes les 10 secondes ; l'écart de 12 secondes du 10/10/2026 avait été vu sur un autre poste). Relevé au passage : dans la Supervision, la colonne « Version » coupe « 1.8.0 — à mettre à jour » (point 100) |
| 1.9.0 | **publiée le 19/10/2026** (21:34, heure de Paris) — release créée par le travail « Publication » sur le tag `v1.9.0` (commit `277ee58`), vérifiée le même soir : deux fichiers, notes complètes dans l'ordre prévu, empreintes publiées : MSI `8b0cc2c214cc0e75b9e712c1a79bf99154b945cb73e41a945d8005720eba4583`, ZIP `c43056ed7adeb9765b5e174e97e515e6eef3ed08130b4acb15b80508f60c8473`. MSI publié téléchargé par l'auteur le 19/10/2026 et vérifié : empreinte identique à celle de la release. Articles palisser.fr mis à jour le 19/10/2026 : article 30 (français) et 31 (anglais) — section « Nouveau en 1.9.0 » / « New in 1.9.0 » au-dessus de celle de la 1.8.1, version actuelle 1.9.0, cinq commandes `msiexec` passées à 1.9.0, passage « raccourci du Bureau » réécrit pour la console de parc (une liste `ADDLOCAL` installe exactement ce qu'elle nomme ; trois formes : `Main,DesktopShortcutFeature`, `Main`, `Main,ParkFeature`), phrase sur la case « Mode parc » après « cochés par défaut », exigence d'un Windows 10 ou 11 à jour en tête de « À savoir avant d'installer » ; vérifié sur les deux pages publiques. Correction utile au passage : la page publiait `ADDLOCAL=Main` sans mise en garde, forme qui, en 1.9.0, retire la console d'un poste d'administration à la mise à jour. L'article 30 a été enregistré par Claude ; pour le 31, l'enregistrement a été refusé par l'outil de contrôle du navigateur, le texte a été rempli par Claude et l'auteur a cliqué « Enregistrer ». Parc déployé le 20/10/2026 avec le MSI PUBLIÉ : paquet copié sur le partage, chemin du paquet changé dans les réglages de la console (il désignait encore le MSI 1.8.1), postes mis à jour depuis la console — tous sauf un poste, dont le nom n'est pas écrit ici (dépôt public). Vérifié juste avant le tag, avec le MSI reconstruit : diagnostic 1.9.0 du poste de l'auteur, la carte des services dit « Les 1 autre(s) échec(s) sont trop peu nombreux pour désigner un coupable » et recommande de terminer la désinstallation — **en préparation de publication depuis le 19/10/2026** (go de l'auteur le même jour) — lot 1 : numéro de version passé à 1.9.0 (projets App, Cli et Monitor, `build\publish.ps1`, `installer\build-msi.ps1` et ses exemples) ; lot 2 : notes de version relues et complétées (en-tête « brouillon » retiré, résumé anglais étendu, section ajoutée pour les points 93, 94 et 100, correctifs regroupés sous « Le rapport d'un poste : des conseils alignés sur ce qui est mesuré ») ; lot 3 : MSI (63,4 Mo) et archive portable construits sur le poste de l'auteur pour les essais — empreintes SHA-256 de ces fichiers d'essai : MSI `E679AAE3…E1F18D`, ZIP `F16D41AC…0BD3DF` (les fichiers publiés seront reconstruits par le travail « Publication » à partir du tag, avec d'autres empreintes) ; lot 4 **réussi le 19/10/2026** dans la VM propre (Windows 11 26H2) : installation neuve du MSI 1.9.0 sans la case — boutons « Parc » et « Réseau » absents ; pilote de test créé par `sc.exe create`, puis diagnostic 1.9.0 : la carte des inscriptions orphelines cite « pilote « FaultTracePC test orphelin » (FTPCTestOrphelin), démarrage Auto » (point 103 vérifié en vrai) ; ajout de la case par « Modifier » — les deux boutons apparaissent ; rapport signé « v1.9.0 ». Relevé dans ce rapport, sans rapport avec la publication : la fiche « Cartes réseau » liste comme cartes distinctes les couches de filtrage d'une même carte (« …-WFP Native MAC Layer LightWeight Filter-0000 », « …-QoS Packet Scheduler-0000 »…), sans adresse — du bruit, à examiner après la publication ; devenu le point 111, corrigé le 20/10/2026 ; lot 5 **réussi le 19/10/2026 au soir** : console de l'auteur mise à jour par-dessus la 1.8.1, case « Mode parc » cochée d'office, tout visible ; deux postes du parc mis à jour en 1.9.0 par le clic droit « Mettre à jour ce poste… » (les autres s'éteignent à 21:00) ; diagnostic à distance en 1.9.0 sur l'un d'eux : verdict « MATÉRIELLE » avec la mention des plantages antérieurs (point 105), 34 arrêts de l'agent d'inventaire mis de côté à l'arrêt de Windows (point 109), service sans programme mis à part (point 104) ; rapport du parc : 8 cartes de divergence au lieu de 175 (point 96), carte WHEA sur deux postes (point 99). Trois incohérences relevées dans ce rapport et corrigées le même soir avant le tag : la carte WHEA disait « transmis que par les postes en 1.9.0 » pour un poste DÉJÀ en 1.9.0 dont le dernier diagnostic était antérieur — elle nomme désormais les postes sans modèle et dit de relancer leur diagnostic ; le résumé d'un poste comptait comme « problèmes critiques » les conclusions antérieures à la période — la carte « poste isolé » désignait un poste pour 4 problèmes dont 3 vieux de plusieurs mois ; `KslD.sys`, pilote de Defender, restait seul sur sa carte. Quatrième, relevée sur le diagnostic 1.9.0 du poste de l'auteur le même soir et corrigée aussi : après la mise à part d'un service sans programme (8 échecs), il restait UN échec d'un autre service, que la carte disait « à traiter en premier » — le reste doit désormais atteindre le seuil de la carte (5) pour désigner un coupable, sinon la carte dit qu'il est trop peu nombreux. Relevé, non corrigé (après la publication) : la section « Évolution depuis le dernier scan » range sous « Pilotes mis à jour » un fichier passé à une version plus ANCIENNE (10.0.26100.9549 → 10.0.26100.8875) — devenu le point 110, corrigé le 20/10/2026 ; à suivre : construction du MSI et de l'archive, essai en VM propre (installation neuve, case « Mode parc », pilote de test du point 103), essai de mise à jour sur un poste du parc, puis tag. Contenu terminé le 19/10/2026 : points 79, 93, 94, 96, 99, 100, et correctifs 101 à 109 — prévue — thème **deux publics, un seul paquet** — point 79 : le mode parc devient une case à cocher de l'installation, absente par défaut, **sans qu'un poste déjà en mode parc le perde**. Décidé le 10/10/2026 : juste après la 1.8.0 et **avant winget**, pour que les particuliers qui installeront par winget n'aient déjà plus le mode parc. **Avec les points 93 et 94** (console : actualiser seulement la sélection, mettre à jour un seul poste par clic droit), placés le 12/10/2026 : la 1.9.0 touche déjà au déploiement par la console (le paquet devra y demander le mode parc), le même chemin n'est donc éprouvé qu'une fois. **Avec aussi les points 96 et 99** (comparateur : regrouper les pilotes de Windows et de Defender, rapprocher une même alerte sur plusieurs postes), placés le 12/10/2026 : ce sont des ajouts au comparateur, pas des correctifs |
| 1.9.1 | **publiée le 21/10/2026** — release créée par le travail « Publication » sur le tag `v1.9.1` (commit `366a727`), vérifiée le même jour sur la page de la release : marquée « Latest », quatre fichiers (MSI, archive portable, deux archives de sources), notes complètes, empreintes publiées : MSI `ecb34e2ac6440a1c4cf86f24cb820cc7df2bf85f6c2bb255719b6d75831913cb`, ZIP `1bf1a3728f5caa18524e00a04bcfd824672e9a081462a3e120146429d9bcd7fe`. Les notes ne donnent pas de nombre de tests : le tag a été posé avant qu'il soit relevé. Articles palisser.fr mis à jour le 21/10/2026 par Claude, les deux enregistrés sans blocage : article 30 (français) et 31 (anglais) — section « Nouveau en 1.9.1 » / « New in 1.9.1 » au-dessus de celle de la 1.9.0 (cinq corrections en liste, et le rappel qu'il faut mettre à jour les postes), version actuelle 1.9.1, cinq commandes `msiexec` passées à 1.9.1 ; vérifié sur les deux pages publiques. Parc déployé le 21/10/2026 avec le MSI PUBLIÉ : paquet copié sur le partage, chemin changé dans la console, postes mis à jour par la sélection. Vérifié le même jour sur trois diagnostics 1.9.1 : sur un poste B760 (celui des 121 erreurs WHEA), la carte WHEA est en avertissement et le verdict ne dit plus « MATÉRIELLE » ; sur le portable, une seule carte pour les trois coupures, avec la phrase sur l'événement 6008 et le bouton maintenu (point 114 vérifié en vrai). Mais le verdict de ce poste B760 est devenu « LOGICIELLE (corruption système ou application) », à cause d'une alerte de saturation de la mémoire virtuelle : voir le point 115. — en préparation de publication depuis le 21/10/2026 (go de l'auteur le même jour) — thème **ce que neuf diagnostics réels ont montré** — correctifs seulement, points 110 à 114, aucune fonction nouvelle, installation identique à la 1.9.0. Décidé le 21/10/2026 de ne pas attendre d'autres correctifs, à cause du point 112 : le verdict était faux sur cinq postes sur neuf (« MATÉRIELLE » pour des erreurs WHEA toutes corrigées), et le défaut ne se serait éteint seul qu'à la mi-novembre. Lot 1 : numéro de version passé à 1.9.1 (projets App, Cli et Monitor, `build\publish.ps1`, `installer\build-msi.ps1` et ses exemples ; la mention historique « MODE PARC (1.9.0 et après) » est gardée). Lot 2 : notes de version écrites (`docs/releases/RELEASE_NOTES_v1.9.1.md`, sans section SHA-256 : c'est le travail « Publication » qui l'ajoute). Lot 3 **réussi le 21/10/2026** : MSI 1.9.1 construit et installé sur le poste de l'auteur par-dessus la 1.9.0, diagnostic de contrôle à 11:51 — rapport signé « v1.9.1 » ; carte « 6 erreur(s) matérielle(s) CORRIGÉE(S) — lien PCI Express » en **avertissement** (critique la veille, en 1.9.0, avec les mêmes données) ; verdict « Pas de panne critique, mais des points de vigilance » au lieu de « MATÉRIELLE » (point 112 vérifié en vrai) ; fiche « Cartes réseau » : 19 interfaces puis « et 64 couche(s) de filtrage posée(s) sur ces cartes… » (point 111 vérifié en vrai). Relevé en relisant ce rapport : 10 des 19 interfaces sont des interfaces cachées de Windows (WAN Miniport, RAS, débogueur du noyau…) que PowerShell 5.1 ne montre pas — elles ne sont pas des couches de filtrage et restent listées ; les replier aussi serait un changement de comportement, à proposer après la publication. Tag `v1.9.1` posé le 21/10/2026 sur `366a727`, CI verte (compilation et tests, construction de l'installateur, publication). Pas d'essai en VM : rien ne change à l'installation |
| 1.9.2 | **publiée le 23/10/2026** — release créée par le travail « Publication » sur le tag `v1.9.2` (commit `a907ad8`), vérifiée le même jour sur la page de la release : marquée « Latest », quatre fichiers, notes complètes dans l'ordre prévu, empreintes publiées : MSI `7dea6055a03e1b0fd6a50dc05978ec88d9c6aca79bfa7a9d4b12cd96ef27dfec`, ZIP `3612fb3bf057abc491a89c54ae60966f18b7238f304d37ec7fa518c465a61cf4`. MSI publié téléchargé et vérifié par l'auteur le 23/10/2026 : empreinte identique. Articles palisser.fr mis à jour par Claude le même jour (texte validé par l'auteur), les deux enregistrés sans blocage : article 30 et 31 — section « Nouveau en 1.9.2 » / « New in 1.9.2 » au-dessus de celle de la 1.9.1 (deux points en liste : verdict de mémoire saturée, option d'export des journaux), version actuelle 1.9.2, cinq commandes `msiexec` passées à 1.9.2 ; vérifié sur les deux pages publiques. Déploiement : paquet 1.9.2 copié sur le partage et chemin changé dans la console le 23/10/2026 ; un seul poste mis à jour ce jour-là (celui que l'auteur a chez lui, « surveillance active », version 1.9.2) — les postes de l'établissement, « délai dépassé » depuis le domicile, seront mis à jour par la sélection au retour de l'auteur. — en préparation de publication depuis le 23/10/2026 (placement validé par l'auteur le même jour) — points **115** (catégorie « Ressources » : une mémoire saturée n'est plus une corruption système) et **116** (exporter les journaux Windows en `.evtx`, en option), plus la lisibilité d'un bouton désactivé. Lot 1 : numéro de version passé à 1.9.2 (projets App, Cli et Monitor, `build\publish.ps1`, `installer\build-msi.ps1` et ses exemples). Lot 2 : notes de version écrites (`docs/releases/RELEASE_NOTES_v1.9.2.md`, sans section SHA-256). Lot 3 **réussi le 23/10/2026** : MSI 1.9.2 construit et installé sur le poste de l'auteur ; diagnostic de contrôle à 11:32, signé « v1.9.2 », verdict « Pas de panne critique, mais des points de vigilance » (même lecture qu'en 1.9.1 — ce poste n'a pas de saturation mémoire, la catégorie « Ressources » n'y apparaît donc pas) ; bouton « 📤 Exporter les journaux Windows (.evtx) » présent dans la boîte à outils. Tag `v1.9.2` posé le 23/10/2026 sur `a907ad8`, construction de l'installateur et publication vertes |
| 1.9.3 | **publiée le 26/10/2026** — release créée par le travail « Publication » sur le tag `v1.9.3` (commit `b4ee260`), vérifiée le même jour : marquée « Latest », quatre fichiers, notes complètes, empreintes publiées : MSI `98775904ae31babba1ae828457cb925425e8ef73c46cca001eef1bfb9eeff741`, ZIP `6111f68442832aa6ce2f44e36dd59d95ef494e091329172cd794b37fe2110be1`. **Vérifié par l'auteur sur le MSI publié, installé sur son poste du domicile** : `coreclr.dll` en version de fichier `10,0,1426,52326` — le « 1426 » se lit 10.0.**14** (la construction locale du 23/10 donnait « 1326 », soit 10.0.13) : le .NET embarqué est bien le 10.0.14. Articles palisser.fr mis à jour par Claude le 26/10/2026 (texte laissé à son choix par l'auteur), les deux enregistrés sans blocage : section « Nouveau en 1.9.3 : une mise à jour de sécurité » / « New in 1.9.3: a security update » au-dessus de celle de la 1.9.2 — pourquoi Windows Update ne met pas à jour le .NET embarqué, .NET 10.0.14 et correctifs du 25/10, reconstruction après chaque mise à jour mensuelle — ; version actuelle 1.9.3, cinq commandes `msiexec` passées à 1.9.3 ; vérifié sur les deux pages publiques. Reste : déploiement du parc au retour de l'auteur (02/11/2026), à la place de la 1.9.2. — en préparation de publication depuis le 26/10/2026 (go de l'auteur le même jour) — maintenance de sécurité, point 117 : reconstruction sur .NET 10.0.14 (correctifs hors calendrier du 25/10/2026), quatre bibliothèques Microsoft passées de 10.0.10 à 10.0.14, aucun changement de comportement. Lot 1 : numéros de version (1.9.3) et des bibliothèques. Lot 2 : notes de version (`docs/releases/RELEASE_NOTES_v1.9.3.md`). À suivre : CI verte, essai (`coreclr.dll` en 10.0.14 sur le fichier construit par la CI), tag `v1.9.3` |
| 1.10.0 | **publiée le 26/10/2026** — release créée par le travail « Publication » sur le tag `v1.10.0` (commit `0845e74`), vérifiée le même jour sur la page de la release : marquée « Latest », quatre fichiers (MSI 63,4 Mo, archive portable 76,8 Mo, deux archives de sources), notes complètes dans l'ordre prévu, y compris la retouche du lot 1f (« deux cas mesurés… », « mesuré une fois, dans une machine virtuelle »), empreintes publiées : MSI `c8f60e255c5d15215fda8ec1462bc8a4adf9957f03b956c1844e1818d99d4b81`, ZIP `57e21290e3828780c9cbc676eb285887d6867a8d726ed484cd84e6876cac199d`. Articles palisser.fr mis à jour par Claude le même jour (texte validé par l'auteur), les deux enregistrés sans blocage : article 30 et 31 — section « Nouveau en 1.10.0 : les mises à jour des logiciels, dans le rapport » / « New in 1.10.0: software updates, in the report » au-dessus de celle de la 1.9.3 (trois points : la case décochée par défaut, jamais « à jour » sans preuve, pas pour le diagnostic à distance), version actuelle 1.10.0, cinq commandes `msiexec` passées à 1.10.0 ; vérifié sur les deux pages publiques. Le paragraphe « Aucune donnée ne quitte votre machine » des deux articles disait « sans cocher la case, FaultTracePC ne contacte jamais Internet de lui-même » — au singulier, alors qu'il y a désormais deux cases qui contactent Internet. **Corrigé le même jour sur go de l'auteur** : « La vérification des mises à jour du logiciel et la recherche des mises à jour des logiciels installés (winget) sont elles aussi désactivées par défaut : sans cocher l'une de ces cases… » / « The update check for the software itself and the search for updates to installed programs (winget) are off by default too: without ticking one of these boxes… » ; vérifié sur les deux pages publiques. **Parc déployé le 02/11/2026** avec le MSI PUBLIÉ (empreinte vérifiée par l'auteur avec `Get-FileHash` : identique à celle de la release) : console — les 9 postes joignables affichent 1.10.0 et « surveillance active », dont le portable qui n'affichait pas de version au déploiement précédent ; un poste hors établissement en « délai dépassé ». **Point 115 vérifié en vrai** le même jour : diagnostic à distance en 1.10.0 du poste à la mémoire saturée, verdict « SATURATION DE LA MÉMOIRE (un programme qui consomme trop, ou un fichier d'échange trop petit — ni une panne de Windows, ni une barrette de RAM) », carte critique « Ressources ». Défaut relevé dans le diagnostic du portable, voir point 118. Rappel du 02/11 (08:45) mis à jour le même jour, à la demande de l'auteur : déployer directement la **1.10.0** (qui contient la maintenance de la 1.9.3), empreinte du MSI à vérifier, et essayer `Microsoft.WinGet.Client` sous SYSTEM sur un poste de l'établissement. — **en préparation de publication depuis le 26/10/2026** (go de l'auteur le même jour, après le lot 1 du point 15 terminé et essayé sur son poste) — contenu : **la lecture seule** du bloc winget (lots 1a à 1e : case décochée par défaut, deux interrogations réunies, conclusion « Information », section technique, mention sur les cartes de plantage, raisons d'échec dont 0x8A15004B). L'installation des mises à jour (boutons) est **reportée à une version suivante**, après les essais sur le parc du 02/11. Lot 1 de publication : numéro passé à 1.10.0 (projets App, Cli et Monitor, `build\publish.ps1`, `installer\build-msi.ps1` et ses cinq exemples `msiexec`) ; lot 2 : notes de version `docs/releases/RELEASE_NOTES_v1.10.0.md` écrites ; lot 3 **réussi le 26/10/2026** : MSI 1.10.0 construit et installé sur le poste de l'auteur, diagnostic case cochée à 18:23 — rapport signé « v1.10.0 », conclusion « 9 logiciel(s) avec une mise à jour disponible » (MuseScore Studio 4, 4.7.5 → 4.7.6, apparu depuis l'essai de 17:35 : l'étendue machine en donne maintenant 3), huit nommés puis « et 1 autre(s) » — la limite de la conclusion vérifiée en vrai ; section technique complète ; boîte noire alimentée moins d'une heure avant le diagnostic (le service tourne) ; verdict inchangé (« Pas de panne critique, mais des points de vigilance »). lot 4 **fait le 26/10/2026** dans la VM propre (installation neuve du MSI 1.10.0, trois diagnostics case cochée) : 18:33 carte réseau désactivée, 18:34 réactivée, 18:35 désactivée — **les trois donnent la même chose** : « tout le poste : aucune mise à jour signalée (« No installed package found matching input criteria. ») » et « ce compte : 2 mise(s) à jour lue(s) » (App Installer 1.26.509.0 → 1.29.380, Terminal Windows 1.24.11911.0 → 1.25.2733.0). Deux enseignements : (1) **la réponse « rien à mettre à jour » est mesurée** : code 0, phrase en anglais sur une VM en français — le rapport la cite, comme prévu ; (2) **hors ligne, winget a répondu avec une liste, sans erreur**, alors que la capture hors ligne de l'après-midi donnait 0x8A15004B. Explication probable, **non démontrée** : winget ne revérifie sa source qu'au-delà d'un délai (15 minutes par défaut, `autoUpdateIntervalInMinutes`, documentation des réglages de winget) ; en deçà, il répond depuis la copie de son index qu'il garde sur le disque, sans contacter Internet. L'après-midi, la VM n'avait encore jamais rempli cette copie. Question ouverte avant le tag : **au-delà du délai et hors ligne, winget échoue-t-il (0x8A15004B) ou répond-il depuis sa copie en avertissant ?** Dans le second cas, l'avertissement est écrit AVANT le tableau, que le lecteur ignore aujourd'hui : le rapport présenterait une liste peut-être ancienne sans le dire. Mesure demandée à l'auteur. **Mesurée le même jour** (VM, réseau coupé, plus de 15 minutes après le dernier diagnostic en ligne, `winget upgrade --scope user …` redirigé) : code **`-2147012889` = `0x80072EE7`**, soit l'erreur Windows 12007 `ERROR_INTERNET_NAME_NOT_RESOLVED`, « The server name could not be resolved » (documentation Microsoft des erreurs WinINet) ; sortie, lue par `Get-Content` (octets non relevés) : « Failed in attempting to update the source: winget », « An unexpected error occurred while executing the command: », « InternetOpenUrl() failed. », « 0x80072ee7 : unknown error ». **winget échoue, il ne présente pas une vieille liste** : le lot 1b le range en échec, avec ce code et la première phrase. La question bloquante est levée. L'auteur précise que la VM avait été restaurée à son état propre : l'origine de la copie qui a permis les réponses hors ligne de 18:33 et 18:35 reste donc **non établie** (piste : l'instantané lui-même, pris après les mises à jour du 17/10, ou un passage en ligne à 18:28 — le journal montre une installation par Windows Update à cette heure-là). Proposé à l'auteur : étendre la phrase validée (« winget n'a pas pu joindre sa source… ») au code 0x80072EE7, et ajouter cette sortie aux tests. **Go le même jour — lot 1f** : `MisesAJourLogiciels.cs` (`CodeNomNonResolu`, l'explication vaut pour les deux codes), `WingetCollectorTests.cs` (la sortie mesurée — lignes exactes, octets non relevés — donne échec, `0x80072EE7`, la première phrase, et aucune liste), `MisesAJourLogicielsTests.cs` (la raison complète, explication comprise), notes de version (« deux cas mesurés », et ce que la VM a montré du catalogue gardé sur le disque, présenté comme mesuré une fois). Vérifié : 92 cas sur 92 dans l'environnement de Claude ; empreintes comparées sur le poste après écriture : les trois fichiers de code étaient identiques, mais les notes de version étaient **la version d'avant la dernière retouche** — même défaut d'envoi qu'au lot 1e, cette fois parce que le fichier avait été retouché à son emplacement d'envoi après y avoir été copié. Renvoyé par un emplacement neuf, empreinte vérifiée. Règle désormais : ne jamais retoucher un fichier déjà déposé pour l'envoi. À suivre : tag `v1.10.0`, puis palisser.fr. Plan initial, entièrement fait : essai en VM propre (case cochée, réseau coupé puis rétabli), mise à jour par-dessus la 1.9.3, puis tag `v1.10.0` — thème **mettre à jour sans surprise** — point 15, le bloc winget : voir le plan arrêté le 19/09/2026. Décalé d'une version le 09/10/2026, puis d'une autre le 10/10/2026 (point 79 placé avant) |
| 1.11.0 | **publiée le 11/11/2026** — release créée par le travail « Publication » sur le tag `v1.11.0` (commit `76fb5d8`, « released this 11 Nov 08:39 »), travail vert d'après l'auteur ; page de la release lue par Claude le même jour : marquée « Latest », quatre fichiers annoncés (la liste ne s'est pas affichée à la lecture), notes complètes — résumé anglais avec PawnIO et .NET 10.0.15, puis point 120, PawnIO, point 119, .NET 10.0.15, limites, quoi mettre à jour, ce qui ne change pas. Empreintes publiées, telles que lues sur la page (**à confirmer par `Get-FileHash` sur le fichier téléchargé**) : MSI `b126def93e4fb9c0b39d958aad3c9fdf664e88412c74dd38692e62d70c2d5a15`, ZIP `e811f8939fcc38f21d1c96d8e51b793464ad13ffa3513825ad244b13664efb24`. **Vérifié par l'auteur le 11/11/2026 sur le MSI publié** (téléchargé depuis la release, installé sur son poste) : `Get-FileHash` donne `B126DEF9…2D5A15`, **identique** à l'empreinte publiée ; `coreclr.dll` en version `10,0,1526,53008` — le « 1526 » se lit 10.0.**15** : le .NET embarqué est bien le 10.0.15. **palisser.fr mis à jour par Claude le 11/11/2026** (texte validé par l'auteur ; l'auteur s'est connecté lui-même au site) : articles 30 et 31, section « Nouveau en 1.11.0 : la fréquence et la consommation du processeur, et le pilote PawnIO » / « New in 1.11.0: processor frequency and power, and the PawnIO driver » au-dessus de celle de la 1.10.0 (quatre points : fréquence et consommation dans la boîte noire ; PawnIO nécessaire, température comprise, commande winget ; disque externe ; .NET 10.0.15), version actuelle 1.11.0, cinq commandes `msiexec` passées à 1.11.0 ; vérifié sur les deux pages publiques. **Relevé, non modifié** (retouche proposée à l'auteur) : la présentation de la boîte noire dit, dans les deux articles, « Un service léger enregistre températures… C'est ce qui permet de dire « le processeur était à 97 °C juste avant l'arrêt » » — vrai seulement avec PawnIO. **Ajout validé par l'auteur et fait le même jour**, sans rien changer au reste, juste après cette phrase : « La température du processeur demande le pilote PawnIO, que FaultTracePC n'installe pas lui-même ; sans lui, elle n'est pas mesurée, et le rapport le dit. » / « The processor temperature needs the PawnIO driver, which FaultTracePC does not install itself; without it, it is not measured, and the report says so. » ; vérifié sur les deux pages publiques. À suivre : déploiement du parc ; décision 2 (PawnIO sur le parc) d'après les rapports. — **en préparation de publication depuis le 07/11/2026** (go de l'auteur le même jour, après la CI verte du lot B du point 120) — contenu : **point 119** (script de réparation limité au disque système, santé « non mesurable à travers l'USB », conseil des alertes disque) et **point 120, lots A et B** (fréquence et consommation du processeur enregistrées par la boîte noire et montrées dans le rapport ; aucune conclusion encore). Seuls ces deux points ont changé le code depuis la 1.10.0 (vérifié par les dates des fichiers de `src`, `tests`, `installer` et `build`). Lot 1 **écrit le 07/11/2026** : numéro passé à 1.11.0 (projets App, Cli et Monitor, `build\publish.ps1`, `installer\build-msi.ps1` et ses cinq exemples `msiexec`) ; notes de version `docs/releases/RELEASE_NOTES_v1.11.0.md` écrites, **à valider par l'auteur**. À suivre : CI verte ; essai sur le poste de l'auteur avant le tag — MSI construit localement, puis dans `C:\ProgramData\FaultTracePC\Flight\flight_AAAAMMJJ.jsonl` : la ligne de début de session (`"diag"`, avec `freq=` et `puiss=`) et des relevés portant `"cf"` et `"cw"` (champs absents quand la mesure manque : les valeurs nulles ne sont pas écrites) — car `SensorReader.cs` n'a été compilé chez Claude que contre une imitation de la bibliothèque de capteurs, et la lecture réelle n'a encore jamais tourné ; tag `v1.11.0` ; palisser.fr. Question posée à l'auteur le 07/11/2026 : publier avant ou après la mise à jour de sécurité mensuelle de .NET (deuxième mardi : 10/11/2026), puisque le .NET embarqué n'est mis à jour que par une reconstruction (point 117). **Lot 1 : CI verte le 08/11/2026. Décision de l'auteur le même jour** (avis de Claude suivi) : essai sur son poste maintenant, **publication après le 10/11/2026**, reconstruite sur le .NET du jour — une seule version à déployer sur le parc **Essai du 08/11/2026 : fréquence, consommation et température du processeur vides** (cause **démontrée** le même jour : pilote PawnIO absent ; une fois installé, les trois mesures sont lues) — **publication suspendue**, notes non validées ; détail dans la section du point 120. **Décision 1 écrite et essayée le 08/11/2026** (le rapport dit si PawnIO manque ; `pawnio=Running` relevé sur le poste de l'auteur ; CI verte) ; **notes réécrites et validées le 08/11/2026**. Reste : publier après le 10/11/2026 — **rappel créé le 08/11/2026 à la demande de l'auteur** pour le mercredi 11/11/2026 à 09:47 (heure de Paris), dans la conversation Claude et dans son Google Agenda (notifications 30 et 10 min avant) : vérifier la mise à jour de .NET du 10/11, puis publier sur go. **11/11/2026 — règle mensuelle du point 117 appliquée** : Microsoft a publié .NET **10.0.15** le 10/11/2026 (page de support « .NET 10.0 Update - November 10, 2026 » ; blog .NET « .NET and .NET Framework November 2026 servicing updates » : 17 failles touchant .NET 10, dont 4 sur .NET lui-même — CVE-2026-109475 déni de service, CVE-2026-105544 et CVE-2026-114155 élévation de privilèges, CVE-2026-118747 déni de service par le paquet `System.Formats.Cbor`, que FaultTracePC n'utilise pas ; les autres touchent ASP.NET Core et Visual Studio, non utilisés ; exposition de FaultTracePC non établie, l'annonce ne donnant que les titres ; notes de version GitHub de la 10.0.15 non lisibles depuis l'environnement de Claude). Vérifié sur nuget.org : les quatre bibliothèques existent en 10.0.15 (mises à jour le 10/11/2026) — passées de 10.0.14 à 10.0.15 dans `FaultTracePC.Core.csproj` (3) et `FaultTracePC.Monitor.csproj` (3). La CI et le travail « Publication » prennent le dernier SDK du canal 10.0 (`10.0.x`) : le MSI publié embarquera la 10.0.15 ; une construction locale embarque le runtime du SDK installé sur le poste. Notes de version : partie « Construite sur .NET 10.0.15 » ajoutée, et une phrase dans le résumé anglais. Relevé au passage : .NET 11.0.0 est sorti le même jour (les quatre bibliothèques y sont aussi) ; FaultTracePC reste sur .NET 10, version à support long. **CI verte et go de publication de l'auteur le 11/11/2026** (ajouts aux notes validés avec ce go). À suivre : tag `v1.11.0` poussé par l'auteur → travail « Publication » ; vérification de la release ; `coreclr.dll` (10.0.15) sur le MSI publié installé ; palisser.fr ; déploiement du parc |
| 1.12.0 | **publiée le 12/11/2026** — release créée par le travail « Publication » sur le tag `v1.12.0` (commit `0bdd14d`, « released this 12 Nov 21:00 »), page lue par Claude le même jour : marquée « Latest », quatre fichiers annoncés (liste non dépliée à la lecture), notes complètes avec la retouche « Avertissement » et la limite ajoutée. Empreintes publiées : MSI `cadb6f76fb381024079a168be3cb04647073ab2d40827801f37db860ca53f867`, ZIP `df260e52cf5df0d39bb95cd94107b21edd32492a3a7395420e10efb62d109b3d`. **Vérifié par l'auteur le 12/11/2026 sur le MSI publié** (téléchargé, installé sur son poste) : `Get-FileHash` donne `CADB6F76…53F867`, **identique** ; `coreclr.dll` en version `10,0,1526,53008` — .NET embarqué 10.0.**15**. Le MSI publié diffère du MSI de l'essai pilote (construction locale, empreinte plus bas) : même numéro de version, mais l'installeur accepte la mise à jour à version égale (`AllowSameVersionUpgrades`, `installer/FaultTracePC.wxs`) — les postes de l'essai peuvent donc recevoir le MSI publié par la console. **palisser.fr mis à jour par Claude le 12/11/2026** (texte validé par l'auteur ; l'auteur s'est connecté lui-même au site), les deux enregistrés sans blocage : articles 30 et 31, section « Nouveau en 1.12.0 : un processeur bridé par la chaleur, et les postes qui ne se rallument plus » / « New in 1.12.0: a processor slowed down by heat, and computers that won't power on again » au-dessus de celle de la 1.11.0 (quatre points : bridage mesuré par la fréquence, avec PawnIO, l'alerte en temps réel restant sur la température ; section des arrêts et démarrages ; tri des colonnes et postes restés éteints dans la console ; corrections), puis « mettre à jour tous les postes, et la console » ; version actuelle 1.12.0, cinq commandes `msiexec` passées à 1.12.0 ; vérifié sur les deux pages publiques (plus aucune commande en 1.11.0, aucune balise SPIP visible). **Relevé le 16/11/2026** : console de l'auteur, 11 machines en 1.12.0, « surveillance active » (le poste injoignable du 12/11 répond de nouveau). La console affiche le même numéro, 1.12.0, pour le MSI de l'essai et le MSI publié : elle ne peut pas les distinguer. Première lecture de Claude, **fausse et corrigée le même jour** : « `InstallDate` = 20261112 sur le poste A, donc encore le MSI de l'essai ». Or `InstallDate` ne donne qu'une date, sans heure, et les journaux de déploiement de la console (`Deploiement\Journal`) montrent **deux** déploiements le 12/11 : 21:06 (MSI de l'essai) puis **22:10**, après la publication (21:00) et la vérification de l'empreinte du MSI publié — neuf postes « installé parc OK ». Le 16/11, le MSI du partage a l'empreinte du MSI publié (`CADB6F76…`, relevé par l'auteur) ; trois déploiements le même matin (08:32, 08:37, 09:04) ont tous fini en « Installé » sans changer `InstallDate` : réinstaller un paquet déjà installé (même code de produit) ne réinstalle rien. **Confirmé par l'auteur le 16/11/2026** : le code de produit installé sur le poste A et celui du MSI du partage (empreinte du MSI publié) sont identiques, `{A1C5A20C-339C-49D3-B4CD-C22F0D127492}` — **le parc a le MSI publié depuis le 12/11 à 22:10**. Leçon : `InstallDate` ne suffit pas à distinguer deux MSI installés le même jour ; le code de produit, régénéré à chaque construction, les distingue. Le déploiement de la 1.12.0 est terminé. — **préparée le 12/11/2026, essai pilote à faire plus tard** (décision de l'auteur, après la CI verte du point 126) — contenu : point 120 (a : noms des sondes de température et sonde du maximum ; C1/C2 : bridage mesuré, température haute sans ralentissement en simple information, pâte thermique seulement sur une mesure), 121 (tri des colonnes), 122 (alertes du rapport du parc dans la langue de la console), 123 (« programme introuvable » nuancé), 124 (événements WHEA d'information ignorés), 125 (arrêts et démarrages), 126 (postes restés éteints pendant que les autres démarraient). Écrit : numéro passé à 1.12.0 (projets App, Cli et Monitor, `build\publish.ps1`, `installer\build-msi.ps1` et ses cinq exemples `msiexec`) ; notes `docs/releases/RELEASE_NOTES_v1.12.0.md` (**à valider par l'auteur**) ; marche à suivre et liste de vérification `docs/ESSAI_PILOTE_v1.12.0.md` (MSI construit localement, déposé sur le partage, déployé par l'onglet Inventaire sur les six postes de la salle et le poste de l'auteur, diagnostics à distance, rapport du parc, résultat attendu point par point). **Date relevée** : la conclusion du point 125 sur le cas réel (arrêt du 21/10/2026 21:00) ne peut être vérifiée que si le diagnostic de ce poste est lancé au plus tard le 19/11/2026 (30 jours de journal). Non inclus : alerte en temps réel A + C (point 120, à faire plus tard). Mise à jour de sécurité .NET suivante : mardi 08/12/2026. **MSI de l'essai pilote construit par l'auteur le 12/11/2026** sur son poste (`dist\FaultTracePC-1.12.0.msi`, 66 526 157 octets) : SHA-256 `26872E2E5F750F3D914C448E6B71FD653581AB260D82FEDE8AF64F79C32D67C0` (relevé par l'auteur, recalculé par Claude sur le fichier : identique) — à comparer avec la copie déposée sur le partage. Construction locale : le .NET embarqué est celui du SDK du poste. **Essai pilote fait par l'auteur le 12/11/2026 au soir** : points 120 à 126 tous confirmés en vrai — voir la section « Essai pilote de la 1.12.0 ». **Notes validées par l'auteur le 12/11/2026** (« notes validées ») ; corrigé ensuite, défaut constaté : « Niveau Attention » → « Niveau Avertissement », le mot affiché par le rapport. Ajout dans « Limites », sur demande de l'auteur (« ajoute la limite », 12/11/2026) : l'alerte en temps réel « peut encore faire pencher le verdict du rapport vers « MATÉRIELLE » » (constaté à l'essai sur le poste de l'auteur). **Go de publication de l'auteur le 12/11/2026** : publication par le tag `v1.12.0`, à poser après la CI verte du commit des notes ; résultat à relever (release, empreintes publiées, vérification du MSI téléchargé). |
| 1.13.0 | **publiée le 09/12/2026** (19:33, heure de Paris) — release créée par le travail « Publication » sur le tag `v1.13.0` (commit `073eab1`, travail vert d'après la capture de l'auteur) ; release lue par Claude le même soir par l'API de GitHub (la page web était limitée en lecture) : marquée « Latest », ni brouillon ni préversion, deux fichiers — MSI 66 026 472 octets, ZIP portable 80 010 113 octets —, notes complètes (résumé anglais, sections françaises, « Limites, dites franchement ») ; empreintes publiées : MSI `19eb78d23da822b89733c6e4f8772bde63b1a2a59d2035f1986ecda0a7836b11`, ZIP `1ea313dda2c4ad3e9752038260b1dd97547d38f396419c48a2a522cbc355d539`, identiques aux empreintes que GitHub calcule sur les fichiers. **palisser.fr mis à jour par Claude le 09/12/2026** (texte validé par l'auteur ; l'auteur s'est connecté lui-même au site, dans le navigateur intégré de l'application Claude — l'extension Chrome ne répondait pas, l'auteur étant sous Edge) : articles 30 et 31, section « Nouveau en 1.13.0 : pas de « cause » sans panne, et le réveil des postes depuis la console » / « New in 1.13.0: no “cause” without a failure, and waking computers from the console » au-dessus de celle de la 1.12.0 (cinq points : verdict sans panne ; alertes de température jamais critiques ; réveil depuis la console ; pilotes chargés seulement ; .NET 10.0.16 et faille grave qui arrête la construction), puis « mettre à jour tous les postes et la console » ; version actuelle 1.13.0, cinq commandes `msiexec` passées à 1.13.0 ; relu en entier avant enregistrement : aucune phrase rendue fausse par cette version. **Piège noté** : juste après l'enregistrement, les pages publiques montraient encore l'ancien texte (cache de SPIP) ; recalculées par `spip.php?article30&var_mode=calcul` (idem 31), puis vérifiées sans session : 1.13.0 présent, plus aucune commande en 1.12.0, aucune balise SPIP visible. **Parc déployé le 10/12/2026** (capture de la console de l'auteur, actualisée à 18:04) : « 10/12 machine(s) joignable(s). Tous les postes joignables sont en 1.13.0 » ; les deux postes injoignables (« délai dépassé ») sont le PC du domicile de l'auteur et un portable — comme d'habitude, rien d'anormal. Température du processeur lue sur le seul poste qui a le pilote PawnIO (celui de l'auteur) ; température de la carte graphique vide sur les deux postes sans carte graphique : attendu. Lu sur la même capture : la colonne « Alertes 90 j » compte encore des alertes critiques (jusqu'à 37 sur un poste) — ce sont des alertes écrites AVANT la 1.13.0, que la boîte noire garde telles quelles ; seul le rapport les relit « à surveiller » (point 120, lot C). Ces nombres doivent baisser à mesure que la fenêtre de 90 jours avance ; une NOUVELLE alerte critique de température après le 10/12/2026 serait un défaut. **Premier rapport du parc en 1.13.0, 10/12/2026 à 18:06** (fichier envoyé par l'auteur ; noms de postes remplacés ici par leur rôle), 10 postes comparés sur 12 : (1) les cartes « divergence de version » des pilotes de puce AMD (`amdi2c.sys`, `amdgpio2.sys`) **sont encore là** — attendu : le comparateur lit le résumé du **dernier diagnostic** de chaque poste, et aucun diagnostic n'a été relancé depuis le déploiement (18:04) ; tant qu'un poste n'a pas de résumé écrit par la 1.13.0, il garde l'ancienne comparaison (point 130). À revérifier après des diagnostics frais sur tous les postes. (2) **À vérifier** : le poste de l'auteur est classé « alerte critique » (3 critiques / 9 à surveiller), dernière alerte « 10/12 09:55 — Température du processeur élevée : 99 °C ». Si cette alerte est « critique » ET postérieure à l'installation de la 1.13.0 sur ce poste, c'est un défaut (point 120, lot C) ; si elle est antérieure, c'est l'ancienne règle. Vérification demandée à l'auteur : niveau des dernières alertes `cpu_temp` dans `Flight\alerts.jsonl` et heure d'installation du MSI (journal MsiInstaller). (3) Constat réel, pas un défaut du logiciel : carte critique « le même écran bleu frappe 2 postes : VIDEO_SCHEDULER_INTERNAL_ERROR (0x119) » sur deux postes de la même salle — à regarder dans leurs rapports. **Vérifications du 10/12/2026 au soir** (sorties envoyées par l'auteur, poste de l'auteur ; neuf diagnostics frais, puis rapport du parc de 18:13) : (a) **Point 130 confirmé** : après les diagnostics frais, les cartes `amdi2c.sys` et `amdgpio2.sys` ont disparu du rapport du parc, ainsi que d'autres pilotes inscrits mais non chargés (cartes « pilote ancien partagé » de 18 à 3 ; carte des pilotes de Windows de 205 à 59 fichiers). (b) **Point 120, lot C confirmé** : dans `Flight\alerts.jsonl`, les alertes `cpu_temp` du 10/12 (97 °C à 07:03, 91 °C à 08:39, 99 °C à 09:55) sont au niveau `warn`, avec le nouveau texte (« Depending on the model, it may then slow down… ») — avec l'ancienne règle, 97 et 99 °C auraient été `crit`. Les alertes du 09/12 (avant l'installation) portent l'ancien texte. Les « 3 crit. » du poste de l'auteur dans le rapport du parc ne viennent donc PAS de la température : règle en cause **non identifiée**, lignes `"lv":"crit"` demandées à l'auteur. (c) **DÉFAUT CONSTATÉ — le .NET embarqué n'est pas le 10.0.16** : sur le poste de l'auteur, la 1.13.0 a été installée le 09/12/2026 à 19:57:32 depuis `Downloads\FaultTracePC-1.13.0.msi` (journal MsiInstaller, événements 1040, 1042, 1033 « Version du produit: 1.13.0.0 », 11707) ; `coreclr.dll` y porte `10,0,1526,53008` — **10.0.15**, alors que la mise à jour de sécurité du 08/12/2026 est la 10.0.16. Si ce MSI est bien celui de la release (empreinte `19eb78d2…7836b11` à vérifier par `Get-FileHash` sur ce fichier), **la 1.13.0 publiée n'apporte pas les correctifs de sécurité de .NET** — seulement les quatre bibliothèques en 10.0.16. Cause probable, **non démontrée** : la CI installe « le SDK 10.0 le plus récent » (`dotnet-version: '10.0.x'`) d'après les métadonnées de Microsoft ; si, au moment du tag (09/12 vers 18:28 UTC), elles annonçaient encore le SDK de novembre, la construction a embarqué le .NET 10.0.15 sans rien signaler. Une copie de ces métadonnées lue le 09/12 à 22:49 UTC annonce bien 10.0.16 (SDK 10.0.405 et 10.0.116) : l'heure exacte de leur mise à jour n'est pas connue. Le journal du travail « Publication » (étape setup-dotnet) dirait quel SDK a été installé. **Leçon : c'est la vérification de `coreclr.dll` APRÈS publication, prévue par la règle mensuelle, qui l'a trouvé.** (d) **Incohérence constatée, rapport du parc** : carte **critique** « le même écran bleu frappe 2 postes : VIDEO_SCHEDULER_INTERNAL_ERROR » ; or les rapports des deux postes datent ces écrans bleus du 06/02/2026 et du 04/05/2026, et les disent « antérieurs à la période analysée (30 jours) : rappelé ici, il ne décide pas du verdict » ; le pilote graphique de ces postes a été changé depuis (06/08/2026). Le comparateur de parc compte donc des écrans bleus anciens comme une cause commune critique, contrairement au rapport de chaque poste. (e) **Lu, conforme à ce qui est prévu** : verdicts « Pas de panne critique, mais des points de vigilance » sur cinq postes (erreurs PCI Express corrigées) ; « ALIMENTATION ou surchauffe » sur deux postes, portés par des coupures Kernel-Power 41 dans la période (dont une le 10/12 à 13:13) ; « SATURATION DE LA MÉMOIRE » sur un poste, portée par un événement Windows Resource-Exhaustion-Detector 2004 du 20/11 et non par une alerte en temps réel — le lot A élargi ne vise que les alertes en temps réel. Même famille que le constat du 17/11 (« cause » sans plantage), noté sans décision. **Confirmé le 10/12/2026 au soir** : `Get-FileHash` sur `Downloads\FaultTracePC-1.13.0.msi` donne `19EB78D2…7836B11`, l'empreinte publiée — **c'est bien le MSI de la release qui embarque .NET 10.0.15** ; défaut (c) démontré. Les « 3 crit. » du poste de l'auteur sont expliqués : ses dernières alertes `"lv":"crit"` sont toutes des `cpu_temp` du 25/11 au 07/12/2026 (96 à 101 °C), écrites par la 1.12.0 AVANT l'installation de la 1.13.0 ; la console et le rapport du parc les comptent telles qu'écrites, alors que le rapport de diagnostic les relit « à surveiller » (`RelireTemperature`, point 120 lot C) — même famille d'incohérence que (d), sans gravité : elles sortiront de la fenêtre de la console. Plan proposé à l'auteur le même soir, **go donné le même soir** (voir point 117, « 1.13.1 ») : garde-fou dans la CI (échec si `coreclr.dll` est plus ancien que la version attendue, écrite dans un fichier du dépôt mis à jour chaque mois), puis 1.13.1 de maintenance reconstruite sur .NET 10.0.16, puis correction de la phrase « .NET 10.0.16 » de la release 1.13.0 et de palisser.fr ; en option, (d) et la relecture des anciennes alertes de température dans la console. Restent : vérification du .NET embarqué sur un poste installé (`coreclr.dll`, troisième nombre en 16xx), rapport du parc avec des diagnostics frais (cartes AMD disparues). Historique : go de l'auteur le 09/12/2026 au soir, après la mise à jour de sécurité de .NET du 08/12/2026 (10.0.16, voir point 117). Contenu : points 130 (pilotes chargés seulement), 131 (une faille connue grave arrête la construction), 120 lot A élargi et lot C (pas de « cause » sans panne ; alertes de température du processeur et de la carte graphique jamais critiques ; nouveau texte de l'alerte), 88 (bouton « Réveiller », fichier d'adresses MAC qui garde ses colonnes), bibliothèques Microsoft en 10.0.16. Lot 1 (bibliothèques) : CI verte le 09/12/2026 (commit `469a92e`). Lot 2 (numéro 1.13.0 dans les trois projets, notes `docs/releases/RELEASE_NOTES_v1.13.0.md`) : écrit le 09/12/2026, **CI verte le même soir** (commit `99c40b6` : « Compilation et tests » et « Construction de l'installeur », capture de l'auteur) — **notes validées par l'auteur le 09/12/2026** (« Les notes de version validé »), y compris les deux limites ajoutées par Claude ; **publication directe décidée le même soir, sans essai pilote** (« on publie directement ») : chaque partie avait déjà été essayée séparément, et le réveil en réel le 23/11/2026. Publication : tag `v1.13.0`, poussé par l'auteur. Notes : la limite de la 1.12.0 sur l'alerte en temps réel et le verdict « MATÉRIELLE » est retirée ; deux limites constatées le 17/11/2026 et non traitées y sont dites (alerte « Erreur disque » pour un support débranché, cartes « pilote » entre modèles différents). Numéro aussi passé dans `installer/build-msi.ps1` (valeur par défaut et exemples) et `build/publish.ps1` (valeur par défaut), comme pour la 1.12.0. Suite prévue : essai (facultatif, au choix de l'auteur) avec un MSI construit sur son poste — attention, une construction locale embarque le .NET du SDK du poste, pas forcément 10.0.16 ; le .NET embarqué se vérifie donc sur le MSI **publié** (`coreclr.dll` : troisième nombre en 16xx) — puis tag `v1.13.0`. |
| 1.13.1 | **publiée le 10/12/2026** (18:59, heure de Paris) — release créée par le travail « Publication » n° 28 sur le tag `v1.13.1` (commit `82d2eee`), **vert, donc garde-fou du .NET embarqué passé** ; « Construction de l'installeur » n° 55 vert aussi (capture de l'auteur). Release lue par Claude le même soir par l'API de GitHub (depuis le navigateur intégré) : « FaultTracePC v1.13.1 », marquée « Latest », ni brouillon ni préversion, deux fichiers — MSI 66 497 497 octets, ZIP portable 80 564 549 octets —, notes complètes (résumé anglais ; « Ce qui s'est passé avec la 1.13.0 », « Pour que cela ne se reproduise pas », « Ce qui ne change pas ») ; empreintes publiées : MSI `1e169261c10d93890354152ed1d672dd7155fb9e0cdc983a217ab6f3fe0ae9d5`, ZIP `3bfe291c0d939a0fe417df91cd5335869cdf3ba509a68b8dbd396cf3f0fbdc5b`, identiques à celles que GitHub calcule sur les fichiers. **Preuve finale, 10/12/2026 au soir, poste de l'auteur** : MSI téléchargé, `Get-FileHash` = `1E169261…AE9D5` (l'empreinte publiée) ; installé à 19:09:52 (MsiInstaller 1040, 1042, 1033 « Version du produit: 1.13.1.0 », 11707) ; `FaultTracePC.exe` en `1.13.1+82d2eee…` ; **`coreclr.dll` en `10,0,1626,57010` (@Commit 70751fc…) — .NET 10.0.16**. Contenu du MSI vérifié en plus par une extraction administrative (`msiexec /a … TARGETDIR=…`, rien d'installé) : son `coreclr.dll` porte la même version 1626. *Fausse alerte notée* : une première lecture de `coreclr.dll` avait encore donné `10,0,1526` avec l'identifiant de construction de la 1.13.0 — lecture faite, d'après tout ce qui précède, avant l'installation ; la seconde lecture, après, donne 1626. Les remplacements de fichiers en attente de redémarrage relevés au même moment (`PendingFileRenameOperations`) ne concernent pas FaultTracePC (fichiers temporaires d'un autre installateur, de Visual Studio, et un fichier de retour arrière de Windows Installer). **palisser.fr corrigé par Claude le 10/12/2026** (accord de l'auteur le même soir ; l'auteur connecté au site dans le navigateur intégré de l'application Claude) : articles 30 et 31, nouvelle section « Nouveau en 1.13.1 : la mise à jour de sécurité de .NET, réellement livrée » / « New in 1.13.1: the .NET security update, actually delivered » au-dessus de celle de la 1.13.0 (ce qui s'est passé ; construite sur .NET 10.0.16, vérifié sur un poste installé ; la construction impose le kit .NET 10 et s'arrête d'elle-même ; « si vous avez installé la 1.13.0, installez la 1.13.1 sur tous les postes ») ; dans la section 1.13.0, le point « Sécurité » est **gardé tel quel** et suivi de « Correction du 10/12/2026 : en réalité, la 1.13.0 embarquait .NET 10.0.15 — voir la 1.13.1. » / « Correction of 10 December 2026: 1.13.0 actually shipped .NET 10.0.15 — see 1.13.1. » ; version actuelle 1.13.1, cinq commandes `msiexec` en 1.13.1 ; pages publiques recalculées (`var_mode=calcul`) puis vérifiées sans session : section 1.13.1 et correction présentes, plus aucune commande en 1.13.0, aucune balise SPIP visible. **Page de la release 1.13.0 sur GitHub : pas encore corrigée** — le navigateur intégré n'est pas connecté à GitHub ; avertissement validé par l'auteur, à ajouter en tête sans rien effacer. **Parc déployé le 10/12/2026 au soir** (capture de la console, actualisée à 19:19:45) : 10/12 postes joignables, **9 en 1.13.1** ; un poste de salle affiche encore « 1.13.0 → 1.13.1 » (« 1 poste(s) à mettre à jour vers la 1.13.1 ») — cause donnée par l'auteur : il avait oublié de le cocher ; **déployé à son tour, capture de 19:21 : les 10 postes joignables en 1.13.1** ; les deux injoignables habituels (PC du domicile de l'auteur, un portable). **Avertissement ajouté par l'auteur en tête de la release 1.13.0** le 10/12/2026 au soir (texte validé, bilingue : « cette version embarque .NET 10.0.15, et non 10.0.16 … installez la 1.13.1 ») ; vérifié par Claude par l'API de GitHub : il ouvre le corps de la release, le reste (notes d'origine, empreintes) est intact. **1.13.1 terminée.** Historique : version de maintenance de sécurité, go de l'auteur le 10/12/2026 (« je tiens à la sécurité et avoir un logiciel fiable où les utilisateurs peuvent avoir confiance ») : la 1.13.0 publiée embarquait .NET 10.0.15 au lieu du 10.0.16 (voir sa ligne et le point 117, « 1.13.1 »). Contenu : reconstruction sur .NET 10.0.16 et rien d'autre côté logiciel ; côté construction, garde-fou du .NET embarqué (commit `48ea72f`) et `global.json` qui impose le SDK 10.0 (commit `f21dd13`). **Vérifié le 10/12/2026** : travail « Construction de l'installeur » n° 53, lancé à la main sur `f21dd13`, **vert** — donc l'étape « Vérifier le .NET embarqué » a trouvé au moins 10.0.16 (le script échoue sinon) ; la machine portait toujours le SDK 11.0.100, c'est bien `global.json` qui a fait la différence ; « Compilation et tests » vert sur le même commit (n° 364). Lot 2, écrit le 10/12/2026 : numéro 1.13.1 dans les trois projets, `installer/build-msi.ps1` (valeur par défaut et exemples) et `build/publish.ps1` ; notes `docs/releases/RELEASE_NOTES_v1.13.1.md` — elles disent ce qui s'est passé avec la 1.13.0, la cause, et ce qui empêche que cela se reproduise. **CI verte le 10/12/2026** sur le commit `784a16a` (« Compilation et tests » n° 365 et « Construction de l'installeur » n° 54, donc garde-fou passé ; capture de l'auteur) ; **notes validées par l'auteur le même soir** (« les notes te conviennent oui »). Publication : tag `v1.13.1`, poussé par l'auteur, dans le cadre du go du 10/12/2026. Suite : CI verte, notes validées, tag `v1.13.1`, vérification de la release, puis `coreclr.dll` sur un poste installé (troisième nombre en 16xx), parc, correction de la page de la release 1.13.0 et de palisser.fr. |
| 1.14.0 | **publiée le 26/12/2026** — release créée par le travail « Publication » sur le tag `v1.14.0` (commit `e3cc905`), vert, donc garde-fou du .NET embarqué passé ; marquée « Latest » (capture de l'auteur). Installée sur un poste de l'auteur, et premier diagnostic à distance avec winget sur un vrai poste réussi le même jour (voir plus bas). **Vérifié sur le poste de l'auteur** : `coreclr.dll` en 10,0,1626,57010, donc **.NET 10.0.16** ; MSI téléchargé 70 549 840 octets (66 497 497 en 1.13.1, soit + 4,05 Mo compressés), SHA-256 `5af2615784d3afd0e949bdde1cdb792ce136266eb8d80d68410ff818a63a8f23`. **palisser.fr mis à jour par Claude le 26/12/2026** (textes montrés à l'auteur avant ; l'auteur s'est connecté lui-même, navigateur intégré) : articles 30 et 31, section « Nouveau en 1.14.0 : les logiciels en retard d'un poste distant » / « New in 1.14.0: out-of-date programs on a remote computer », paragraphe Internet passé à trois cases, « Possible depuis la 1.14.0 » dans la section 1.10.0, phrase sur les licences des composants tiers, version actuelle et cinq commandes `msiexec` en 1.14.0 ; pages recalculées puis vérifiées sans session : aucune commande en 1.13.1, aucune balise SPIP visible. Empreinte identique à celle de la page de la release, lue par Claude le 26/12/2026 dans le navigateur intégré. Préparation : go de l'auteur le 26/12/2026 (« ok pour ta proposition » : licences, puis publication). Contenu : point 15 étape 1 (logiciels en retard d'un poste distant, lecture seule), avertissement Internet partout et confirmation avant « Installer WinDbg », points 134, 135, 136, 137, licences des composants tiers. .NET 10.0.16, toujours la dernière version de .NET 10 d'après le blog de Microsoft relu le 26/12/2026. Numéros de version changés (3 projets, `publish.ps1`, `build-msi.ps1`) ; notes `docs/releases/RELEASE_NOTES_v1.14.0.md` validées par l'auteur. Après publication : vérifier la release et le .NET embarqué, relever la taille du MSI, corriger le paragraphe « Internet » des articles 30 et 31 de palisser.fr (une case de plus, dans la console), déployer les postes avant de se servir de la case winget à distance |
| 1.14.1 | **publiée le 26/12/2026** — release créée par le travail « Publication » sur le tag `v1.14.1` (commit `7565ce6`), page lue par Claude le même jour : marquée « Latest ». SHA-256 affichés : MSI `1784333f3e390730f16472bd70bb39b0d555f3469e48eef8ea6a4e098a1f0ed8`, ZIP `e1a45f0c80c471a70f4ab3b41b6b989068921ab0f45a6b3771611bb38de5b33b`. **Essai (1) réussi sur trois postes installés par le MSI** (poste principal, machine virtuelle, poste de test en anglais) : service en marche, dossier limité au système et aux administrateurs. **Essai (2) réussi** : rapport d'un poste distant reçu, écrit par la 1.14.1 ; sa relecture a donné les points 142 à 144. **Essai (3) réussi après la publication, pour une première installation** : machine virtuelle remise à neuf, surveillance installée depuis l'archive ZIP, service en marche depuis `ProgramData`, dossier protégé. Désinstallation puis réinstallation de la surveillance par le bouton (c'est là que l'ancien dossier du service est vidé) : **faites par l'auteur le même jour**, sans erreur signalée ; résultat affiché pas transmis. **palisser.fr mis à jour le même jour** (articles 30 et 31, textes validés ; pages vérifiées sans session). Une retouche : « bouton 📡 » écrit « bouton « Surveillance » », par prudence, une base de données ancienne pouvant couper le texte après un tel symbole. Préparation (go de l'auteur : « oui tout en une fois ») — contenu : points 138, 140 et 141. Numéros de version changés (3 projets, `publish.ps1`, `build-msi.ps1`, les deux README) ; notes `docs/releases/RELEASE_NOTES_v1.14.1.md`. .NET 10.0.16, inchangé. **Essais prévus avant le tag** : (1) paquet construit sur place, installé sur un poste de l'auteur SANS y ouvrir FaultTracePC, puis `icacls` : c'est le service seul qui doit protéger le dossier ; (2) diagnostic à distance vers ce poste ; (3) sur la machine virtuelle, surveillance installée depuis l'archive ZIP. **Après publication** : articles 30 et 31 de palisser.fr (textes proposés à l'auteur le même jour), puis déploiement sur le parc, une seule fois. **Le 26/12/2026** : notes et textes des articles validés par l'auteur (« oui je valide tout »), commit `aa770c2`, CI vert, 1 244 tests sur 1 244, paquets MSI et ZIP construits sur place. Sur le poste principal de l'auteur, application 1.14.1 ouverte, service en marche, sous-dossier `Service` protégé. **Ce résultat ne remplace pas les essais (1) à (3)** : ce poste a déjà ouvert l'application, et `Service` y date d'une ancienne installation |
| 1.14.2 | **publiée le 26/12/2026** — release créée par le travail « Publication », vert, sur le tag `v1.14.2` (commit `f88c2c0`), page lue par Claude le même jour : marquée « Latest ». SHA-256 affichés : MSI `a2c54f244b176cced35f739b6c14703510bdf8e6ff0eb0546dabcc046fcdb218`, ZIP `42974f43982eca24b6c56f8c57e0211b9c2f472706817ac49f7815bea3c85d2e`. **palisser.fr mis à jour le même jour** : articles 30 et 31, pages vérifiées sans session. **Reste** : déployer sur le parc quand les postes seront allumés, directement en 1.14.2. Contenu : points 142, 143 et 144, défauts constatés sur un rapport distant de la 1.14.1. Numéros de version changés (3 projets, `publish.ps1`, `build-msi.ps1`, les deux README) ; notes `docs/releases/RELEASE_NOTES_v1.14.2.md` et textes des articles 30 et 31 **validés par l'auteur le 26/12/2026** (« texte validé »). .NET 10.0.16, inchangé. Commit `8787cfa`, 1 255 tests sur 1 255. **Essai réussi le même jour**, paquet construit sur place, sur le poste où les anciens fichiers avaient été vus : `System32\FaultTracePC` a disparu, les dix fichiers sont dans `ProgramData\FaultTracePC` avec leurs dates, droits limités au système et aux administrateurs ; un nouveau diagnostic à distance montre les trois corrections (points 142 à 144). |
| 1.15.0 | **publiée le 31/12/2026** — release créée par le travail « Publication » n° 32, vert, sur le tag `v1.15.0` (commit `3cbaf53`), page lue par Claude le même jour : marquée « Latest », notes complètes. SHA-256 affichés : MSI `316fc8908d84f8cdb9db41d6b0148fb8d8c18ba712d85d3d41eb2b6b1285d5fe`, ZIP `f1ba6178fbfb66192cc36c6740fee81c8d4bd06367c80713d22f0c18902096ab`. Contenu : point 15, étape 2 (mettre à jour les logiciels, sur le poste et à distance), et textes anglais de la fenêtre Windows Update. **palisser.fr mis à jour le même jour** : articles 30 à 33, relus sans session. **Reste** : installer la 1.15.0 sur la console et un premier poste du domaine, puis essayer « Logiciels du poste… » sur ce seul poste avant le reste du parc |
| 1.15.1 | **publiée le 01/01/2027** sur le tag `v1.15.1` (commit `3f109b2`), page lue par Claude le même jour : marquée « Latest », notes complètes. SHA-256 affichés : MSI `efb5cf6a04bca862907992aef68c1b1c5767c31c22451a639c5863ec77e5be15`, ZIP `24f3f6fb196afadff259a93c127759fb3fc027286897b6060dcf3a45a4aaf9b8`. Contenu : installateur bloqué abandonné après 15 minutes, échecs retenus, codes de winget expliqués, archives ouvertes avec `tar` à distance, message de connexion plus clair. **palisser.fr mis à jour le même jour** : articles 30 et 31, relus sans session. **Reste** : l'installer sur la console et les postes ; les applications au format du Store échouent toujours à distance |
| 1.15.2 | **publiée le 01/01/2027** — travail « Publication » n° 34, vert, sur le tag `v1.15.2` (commit `fbf2d5a`), page lue par Claude le même jour : marquée « Latest », notes complètes. SHA-256 affichés : MSI `2d67848761eeebf3717e47381f4dc1752daade5715236f9a426ba5c982589c66`, ZIP `34487f9a7e39d478a3a5037eb53009a851d415cf4f79382d2adbb144bfba3429`. Contenu : applications du Store d'un poste distant, message quand le nom d'un poste mène à la console elle-même. **palisser.fr mis à jour le même jour** : articles 30 et 31, relus sans session ; la phrase de la partie 1.15.1 sur Teams, devenue fausse, est retirée. **Reste** : l'installer sur la console et les postes, un seul d'abord |

**Fait en 1.3.0 :** réglage de langue de portée machine (`ProgramData\FaultTracePC\langue.txt`, propriété MSI `FTPCLANG`, `--set-machine-lang`) ; alertes préventives refabriquées à la lecture à partir de la règle et de la valeur.

**Reporté de la 1.3.0 en 1.4.0**, décidé le 17/08/2026 : donner un identifiant stable aux 32 conclusions du moteur de règles, pour que `Historique\*.json` cesse de stocker des titres en clair — la console de parc les réaffiche, et une console anglaise lit donc des titres français. C'est un contrat entre versions, pas un rangement.

**Reporté de la 1.3.0 en 1.4.0**, décidé le 17/08/2026 : persister le rapport complet (JSON à côté du HTML) pour pouvoir le régénérer dans une autre langue — ou avec un générateur plus récent. Écarté de la 1.3 parce que le déclencheur n'existe pas : `Lang.Apply` n'est appelé nulle part à l'exécution, la langue est fixée au démarrage et le sélecteur redémarre l'application. Une régénération « si la langue a changé » serait du code mort.

---

## Règle d'écriture — aucune donnée réelle dans ce dépôt

Ce dépôt est **public**. Rien de ce qui identifie l'établissement, son réseau ou ses machines ne doit y entrer — et la règle, posée le 20/09/2026, est qu'on **écrit directement anonymisé** plutôt que de nettoyer après coup : une donnée réelle poussée une fois reste dans l'historique, et l'effacer coûte une réécriture d'historique disproportionnée.

| Ce qui ne s'écrit jamais | Ce qu'on écrit à la place |
|---|---|
| un secret, un jeton, un mot de passe | des `*`, jamais la valeur ni un extrait |
| une adresse IP **publique** réelle | `203.0.113.x` (RFC 5737) — c'est la ligne à ne jamais franchir |
| une adresse IP privée réelle | `192.0.2.x` ou `198.51.100.x`, ou une valeur d'exemple sans rapport |
| un nom de poste réel | un pseudonyme stable : `POSTE-01`, `POSTE-ELEVE-01`, `ATELIER-07` |
| un nom de serveur réel | `SRV-FICHIERS`, `SRV-DHCP`, `SRV-AD` |
| le domaine Active Directory | `exemple.local`, ou `<domaine>` |
| un chemin de partage réel | `\\serveur\partage` |
| une adresse MAC réelle | `AA-BB-CC-DD-EE-FF` |

**Les adresses PUBLIQUES d'abord**, précision de l'auteur le 20/09/2026. Une adresse privée qui fuit ne dit presque rien : `10.x` et `192.168.x` sont les mêmes chez tout le monde, et rien ne permet d'y rattacher un établissement. Une adresse **publique**, elle, désigne un site, un abonnement, un pare-feu — c'est elle qui transforme un dépôt de code en carte d'identité. Les deux se masquent, mais on ne se trompe pas sur la hiérarchie : une adresse privée oubliée se corrige au prochain passage, une adresse publique poussée est une fuite.

**Pourquoi pas `127.0.0.1` pour remplacer une adresse**, alors que c'est le réflexe habituel : dans CE logiciel, `127.0.0.1` a un sens précis et fonctionnel — c'est la boucle locale, le seul cas que le premier verrou du service accepte sans contrôle de plage, et c'est une valeur réellement utilisée dans la console pour superviser la machine locale. L'employer comme bouche-trou ferait lire « la machine distante est la machine locale », ce qui est faux et trompeur. Les plages RFC 5737 existent exactement pour cet usage et ne peuvent être confondues avec rien.

**Deux pseudonymes sont posés une fois pour toutes** dans le code, les tests et ce document. Ils désignent deux machines réelles dont les rapports ont fourni la matière des points 48 à 71 :

- **`POSTE-TEMOIN`** — le poste à l'origine du projet, celui des rapports des 14 et 17/09/2026 ;
- **`POSTE-ELEVE-01`** — le poste élève du 14/09/2026, à l'origine des points 50 à 53.
- **`POSTE-SALLE-02`** — le premier poste installé à distance par le script de déploiement, le 06/09/2026, à l'origine des points 48 et 49.

Les garder stables importe autant que les anonymiser : c'est ce qui permet de relier entre eux, six mois plus tard, un commentaire de code, un test et une ligne de cette feuille de route.

**Vérification du 15/11/2026** (question de l'auteur, qui hésitait à ajouter un détecteur de secrets : « on avait fait du ménage en septembre »). Faite par Claude sur une copie du dépôt public (361 commits), en lecture seule ; les valeurs réelles ne sont pas recopiées ici.
- **Écart dans la version actuelle, CONSTATÉ et CORRIGÉ le même jour** (défaut constaté, sans demande) : en écrivant le point 121 le 12/11/2026, Claude avait mis trois adresses IP réelles du parc dans `tests/…/TriColonnesTests.cs` et un nom de poste réel dans un commentaire de `Core/TriColonnes.cs`. Remplacés par des adresses de documentation (`192.0.2.9`, `192.0.2.28`, `192.0.2.232` : le test vérifie toujours que 9 passe avant 28 et 232, ce qu'un tri de texte inverserait) et par `POSTE-10`. Vérifié : 213 cas sur 213 chez Claude. Plus aucune occurrence du domaine, de la plage d'adresses ou des noms de postes du parc dans la version actuelle (les `192.168.1.10` restants sont des valeurs de test génériques, voulues : ils testent la reconnaissance des plages privées).
- **L'historique, lui, garde des données réelles** : le domaine de l'établissement (deux commits des 18 et 19/09/2026 — le ménage du 19/09 a nettoyé les fichiers, pas l'historique), la plage d'adresses du parc et des noms de postes (commits de septembre et octobre, dont la copie de `parc.json` du 19/10, et celui du 12/11), le nom du poste de l'auteur (18 commits). La seule réécriture d'historique (`git filter-repo`) date du 13/08/2026, avant tout cela. Toutes ces données sont des adresses **privées** et des noms, pas des secrets ; aucune adresse publique ni aucun secret n'a été trouvé par ces recherches ciblées (recherche par motifs connus, pas un examen complet).
- **Ce qu'un détecteur de secrets comme Gitleaks aurait vu** : rien de tout cela — il cherche des mots de passe, clés et jetons, pas des noms ni des adresses privées. Il reste un filet utile contre la fuite la plus grave (un secret), mais il ne remplace pas cette règle. Pour les noms et adresses réels, l'outil adapté serait une vérification sur le poste de l'auteur, hors du dépôt (sinon la liste des motifs à interdire publierait elle-même ce qu'elle protège). Proposé à l'auteur, rien de décidé.

**Ce qui n'est pas concerné** : les plages `10.0.0.0/8`, `172.16.0.0/12` et `192.168.0.0/16` écrites dans la règle de pare-feu et dans le contrôle du service, ainsi que `127.0.0.1` au même endroit. Ce ne sont pas des exemples, ce sont les **valeurs de fonctionnement** du logiciel ; les remplacer casserait le produit.

---

## 1. Défauts connus, non corrigés

Trouvés en testant la 1.2.3 aujourd'hui.

| # | Défaut | Cause | Difficulté |
|---|---|---|---|
| 1 | ~~« Disque 0 (aucune lettre) » alors que C: est dessus~~ | **fait en 1.2.3** : le code lit `__RELPATH` au lieu de reconstruire le chemin WMI à la main (`SystemInfoCollector.cs:292`) | — |
| 2 | ~~« (aucune lettre) » affiché comme un défaut~~ | **fait en 1.2.3** : sans lettre on n'écrit rien (`HtmlReportGenerator.cs:570`) | — |
| 3 | ~~Ponctuation doublée dans les conclusions sur les périphériques disparus~~ | **fait en 1.2.3** | — |

## 2. Dette technique repérée en conversation

| # | Sujet | Pourquoi ça compte | Difficulté |
|---|---|---|---|
| 4 | ~~`DateTime.TryParse` sans culture explicite~~ | **fait en 1.2.3** : `InvariantCulture` explicite dans `ParkComparator.cs:247` et `TelemetryService.cs:291`. Reste un cas sans conséquence, `RepairToolboxWindow.xaml.cs:54`, qui ne sert qu'à trier un affichage | — |
| 5 | ~~Analyse de la sortie de `sfc`~~ | **fait en 1.3.0** : les deux langues sont reconnues, et l'échec d'analyse est distingué du « rien trouvé » | — |
| 6 | ~~`DISM /English`~~ | **fait en 1.3.0**, uniquement là où c'est le programme qui lit — pas dans la console visible de la boîte à outils | — |
| 7 | ~~Canal d'alerte inadapté au parc~~ | **fermé le 30/08/2026** — la justification était fausse (voir point 42) et l'auteur ne veut pas d'un canal de plus | — |
| 8 | ~~`Historique\` ne purge jamais~~ | **fait en 1.2.3** : purge au-delà de 90 jours **et** des 10 analyses les plus récentes — les deux conditions, pour qu'une machine analysée une fois par an ne perde rien (`ScanHistory.cs:85`) | — |
| 9 | ~~`DiskBrief.Health`~~ | **tranché en 1.3.0** : c'était bien une valeur française. Devenu une énumération ; les résumés écrits par la 1.2.x restent relus | — |
| **30** | **Fraîcheur des données non signalée** | Remonté par un test sur une machine éteinte depuis des mois (1.1.0). Trois manques distincts : l'âge du fait le plus récent n'est jamais indiqué ; la couverture réelle non plus (« 30 jours analysés, dont 2 jours machine allumée ») ; et la comparaison n'avait **aucun plancher de durée** — ce dernier volet est **fait en 1.2.3** : trois paliers, refus de conclure en dessous de deux heures. Les deux premiers restent ouverts. Les données existent déjà (dernier démarrage, durée d'allumage, horodatage des événements), elles ne sont pas exploitées | moyenne |

## 3. Tes propositions validées, non faites

| # | Sujet | Statut |
|---|---|---|
| 10 | **Triage RAW** — disque mourant / sain / jamais `chkdsk /f` | validé « ok à 100 % » |
| 11 | **Pente SMART sur N scans** plutôt que le seul écart avec le précédent | validé |
| 12 | **Localisation FR/EN**, détection par session utilisateur, sélecteur dans l'application | **fait en 1.3.0** |
| 13 | ~~`--configure-remote --generate-token` en ligne de commande~~ | **fait** — `--generate-master-secret` et `--configure-remote --master-secret <valeur\|->`, secret lisible sur l'entrée standard, fichier relu après écriture, ni secret ni jeton affichés (constaté dans `Cli/Program.cs` le 29/08/2026) |
| 14 | ~~**ACL sur `remote.json`**~~ | **fait** — `FileProtection` : héritage coupé, accès réduit à SYSTEM et Administrateurs par SID, échec journalisé dans `erreurs.log` ; 4 tests posent et relisent l'ACL réelle |
| 15 | **Bloc winget** : section du rapport + boutons « tout mettre à jour » / choix par logiciel | lecture seule publiée en 1.10.0 ; **étape 1 (lecture à distance, sous le compte système) écrite et essayée les 21 et 22/12/2026**, publiée en 1.14.0 ; **étape 2 (mettre à jour, sur le poste et à distance) écrite et essayée le 31/12/2026**, publiée en 1.15.0 ; plan du 19/09/2026 et suites plus bas |
| 16 | **Hiérarchie du rapport pour un débutant** | ton observation, pas encore un plan |
| 79 | **Le mode parc devient une fonctionnalité facultative du paquet** | décidé le 21/09/2026 ; **placé en 1.9.0 le 10/10/2026**, avant winget — voir « Deux publics, un seul paquet » plus bas |
| 80 | **Lancer WinDbg quand il vient du Microsoft Store** | constaté le 24/09/2026 — **✔ terminé le 09/10/2026** : lot A (le rapport dit pourquoi le pilote n'est pas nommé), lot B (la fenêtre après analyse), lot C (mesuré : le WinDbg du Store se lance sur un autre poste, le bouton d'installation reste tel quel) — voir « Ce qu'un rapport sur une machine inconnue a montré » |
| 81 | **Dire quel antivirus protège réellement la machine** | reformulé le 24/09/2026 après vérification sur la machine : la liste des processus ne suffit pas — **✔ terminé le 09/10/2026** : lecture, carte « Protection antivirus », trois conclusions, voir la section |
| 82 | **Confronter le verdict aux mesures qui le contredisent** | constaté le 24/09/2026, donnée déjà collectée — **✔ terminé le 10/10/2026** : stockage contre SMART, mémoire contre diagnostic mémoire |
| 83 | **Regrouper les plantages dans le temps et nommer les amas** | constaté le 24/09/2026, donnée déjà collectée — **en cours** : lot 1 (séries) livré le 10/10/2026 |
| 84 | **Exploiter les dates de pose des pilotes** | constaté le 24/09/2026, donnée déjà collectée — **lot 1 livré le 10/10/2026** (pilotes datés du début d'une série) |
| 85 | **Lister les logiciels installés dans le rapport** | constaté le 24/09/2026 — un antivirus désinstallé de la veille était invisible — **✔ terminé le 10/10/2026** : logiciels au début d'une série, liste repliée, services et pilotes sans programme, pilotes-filtres |
| 86 | **Charge processeur absente de la boîte noire sur une machine** | constaté le 24/09/2026, cause non établie — **lot 1 (instrumenter) livré le 10/10/2026** ; la suite attend une machine concernée |
| 87 | **Lire le réglage de vidage mémoire avant de recommander de le changer** | constaté le 24/09/2026 — le réglage était celui d'origine — **✔ terminé le 10/10/2026** |
| 88 | **Réveiller un poste par le réseau depuis la console, sans rien déployer** | demandé le 05/10/2026, choix arrêtés le même jour (bouton dans les deux onglets, confirmation), à faire plus tard ; redemandé le 19/10/2026 pour un poste **ou une sélection**, depuis le clic droit de la 1.9.0 — voir « Point 88 » plus bas |
| 89 | **Voir qu'un pilote a disparu, et lequel** | demandé le 09/10/2026 — **noté pour plus tard, rien n'est commencé** ; quatre angles morts vérifiés dans le code ; cas réel (carte graphique sans pilote) et mesure sur machine saine notés, voir « Point 89 » plus bas |
| 90 | **Le relevé « toutes les 10 secondes » a lieu toutes les 12 secondes environ** | constaté le 10/10/2026 sur la boîte noire distante d'un poste — **décidé** : caler le service sur une horloge fixe, après la publication de la 1.8.0 ; voir « Point 90 » plus bas |
| 91 | **Colonne « T° CPU » vide sur tous les postes de la console** | constaté le 12/10/2026 : vide sur les 8 postes joignables, alors que la colonne « T° GPU » est remplie sur 5 d'entre eux. **Cause non établie** : processeurs qui n'exposent pas leur sonde (fréquent sur les portables, voir point 86), ou lecture impossible par la bibliothèque de capteurs — aucune n'est vérifiée. À établir avant toute correction : la colonne était-elle remplie avant la 1.8.0 ? puis, comme au point 86, faire dire au service pourquoi la mesure manque |
| 92 | **Texte de la barre d'état de la console coupé** | constaté le 12/10/2026 sur la console en 1.8.0 : « Tous les postes joignables son… » — défaut d'affichage, à corriger avec le prochain lot |
| 93 | **Actualiser seulement les postes sélectionnés dans la Supervision** | demandé le 12/10/2026 — **placé en 1.9.0** ; voir « Points 93 et 94 » plus bas |
| 94 | **Mettre à jour un seul poste par un clic droit dans la Supervision** | demandé le 12/10/2026 — **placé en 1.9.0** ; le menu reprend aussi boîte noire, historique des alertes, diagnostic à distance et « Actualiser ce poste » (validé le même jour) ; voir « Points 93 et 94 » plus bas |
| 95 | **Divergence de version : le conseil peut dire de revenir en arrière** | constaté le 12/10/2026 — **défaut** : le poste le plus à jour est désigné « en retard » ; voir « Rapport du parc du 12/10/2026 » plus bas |
| 96 | **Divergence de version : 88 cartes, dont 80 pour un seul poste** | constaté le 12/10/2026 — bruit : pilotes de Windows et de Defender comptés un par un ; voir « Rapport du parc du 12/10/2026 » plus bas |
| 97 | **Le rapport du parc ne dit pas quels postes il a comparés** | constaté le 12/10/2026 — comparaison faite sur 3 postes sur 10 sans le nommer ; voir « Rapport du parc du 12/10/2026 » plus bas |
| 98 | **Toute erreur WHEA est une « alerte critique », corrigée ou fatale** | constaté le 12/10/2026 dans le code ; numéro d'événement non conservé ; voir « Rapport du parc du 12/10/2026 » plus bas |
| 99 | **Même alerte sur plusieurs postes : le comparateur ne la rapproche pas** | constaté le 12/10/2026 — trois postes d'une même série en alerte WHEA ; voir « Rapport du parc du 12/10/2026 » plus bas |
| 100 | **Colonne « Version » de la Supervision trop étroite** | constaté le 12/10/2026 sur la console 1.8.1 : « 1.8.0 — à mettre à jou… » — défaut d'affichage, sans conséquence sur la donnée ; à corriger avec la 1.9.0 (points 93 et 94 touchent déjà cette liste) |
| 101 | **Échecs répétés d'un service tiers : la boîte à outils renvoie vers sfc et DISM** | constaté le 19/10/2026 sur le rapport d'un poste du parc — **défaut, corrigé le même jour** ; voir « Déploiement du 19/10/2026 » plus bas |
| 102 | **Un même plantage compté deux fois (variante « _M » d'un code d'arrêt)** | constaté le 19/10/2026 — **défaut, corrigé le même jour** ; voir « Trois diagnostics du 19/10/2026 » plus bas |
| 103 | **Un pilote de Trend Micro en échec « fichier introuvable » n'est pas reconnu comme orphelin** | constaté le 19/10/2026 — **cause établie le même jour en VM** : WMI ne liste pas un pilote dont le fichier manque ; **corrigé le même jour** (lecture du registre) ; voir « Trois diagnostics du 19/10/2026 » |
| 104 | **Échecs dispersés : des services déjà expliqués comptent comme « le système »** | validé le 19/10/2026 — **livré le 19/10/2026** ; voir « Trois diagnostics du 19/10/2026 » |
| 105 | **Un plantage ancien, hors période, décide du verdict** | **validé et livré le 19/10/2026** — la carte reste, elle ne porte plus le verdict ; voir « Trois diagnostics du 19/10/2026 » |
| 106 | **Textes périmés « Phase 2 » / « Phase 3 » et code 0x23 absent du catalogue** | **validé et livré le 19/10/2026** ; voir « Trois diagnostics du 19/10/2026 » |
| 107 | **Plantages d'un logiciel tiers : la boîte à outils renvoie vers sfc et DISM** | constaté le 19/10/2026 — **défaut, corrigé le même jour** ; voir « Trois diagnostics du 19/10/2026 » |
| 108 | **« Le problème principal vient d'un pilote » sous un verdict matériel** | constaté le 19/10/2026 — **défaut, corrigé le même jour** ; voir « Trois diagnostics du 19/10/2026 » |
| 109 | **Un service arrêté pendant l'arrêt de Windows compté comme un échec (cas de GLPI Agent)** | relevé le 19/10/2026 — **confirmé le même jour par mesure, corrigé le même jour** ; voir « Trois diagnostics du 19/10/2026 » |
| 110 | **Un pilote revenu à une version plus ancienne rangé sous « Pilotes mis à jour »** | relevé le 19/10/2026 sur le diagnostic 1.9.0 du poste de l'auteur — **corrigé le 20/10/2026** ; voir « Point 110 » plus bas |
| 111 | **Des couches de filtrage listées comme des cartes réseau** | relevé le 19/10/2026 dans un rapport de la VM d'essai, mesuré le 20/10/2026 sur le poste de l'auteur — **corrigé le 20/10/2026** ; voir « Point 111 » plus bas |
| 112 | **Des erreurs WHEA toutes corrigées remontées en critique par d'anciennes alertes — verdict « MATÉRIELLE » sur cinq postes** | constaté le 21/10/2026 sur neuf diagnostics du parc — **corrigé le 21/10/2026** ; voir « Diagnostics du parc du 21/10/2026 » plus bas |
| 113 | **Un plantage d'application .NET compté deux fois, la seconde sous « (inconnue) » et comme « anciennement instable »** | constaté le 21/10/2026 — **corrigé le 21/10/2026** ; même section |
| 114 | **Une même coupure dans deux cartes : Kernel-Power 41 (critique) et événement 6008 (avertissement)** | constaté le 21/10/2026 — **corrigé le 21/10/2026** ; même section |
| 115 | **Une saturation de la mémoire virtuelle donne le verdict « LOGICIELLE (corruption système) » et fait proposer sfc et DISM** | constaté le 21/10/2026 — catégorie « Ressources » **validée par l'auteur le même jour, corrigé le 21/10/2026** ; voir « Point 115 » dans « Diagnostics du parc du 21/10/2026 » |
| 116 | **Exporter les journaux de Windows (.evtx) pour les confier à la personne de son choix** | demandé le 23/10/2026 — principe et détails arrêtés par l'auteur le même jour ; placé en **1.9.2** avec le point 115 ; lot 1 (cœur, sans interface) et lot 2 (fenêtre et bouton) livrés le 23/10/2026, CI du lot 1 verte — voir « Point 116 » plus bas |
| 117 | **Mises à jour de sécurité des composants : runtime .NET embarqué, paquets NuGet** | relevé le 26/10/2026 à la demande de l'auteur — **1.9.3 et règle mensuelle validées par l'auteur le même jour** ; voir « Point 117 » plus bas |
| 118 | **La comparaison avec le scan précédent ignore les coupures brutales** (« Aucun nouveau crash… La réparation semble efficace » malgré une coupure le jour même) | constaté le 02/11/2026 sur un diagnostic à distance 1.10.0 — à corriger, voir la section du point 118 |
| 119 | **Le script de réparation examinait tous les disques, y compris un disque externe en panne** ; « santé : Sain » affiché pour ce disque ; conseil « firmware du SSD » pour un disque dur externe | constaté le 03/11/2026 sur le poste de l'auteur — **corrigé le même jour** (script : défaut constaté ; textes : go de l'auteur), voir la section du point 119 |
| 120 | **Fréquence et consommation du processeur dans la boîte noire**, pour pouvoir un jour nommer un processeur bridé par la chaleur | idée validée par l'auteur le 07/11/2026 (inspirée de TMOG) — plan en trois lots ; **lots A et B écrits le 07/11/2026, CI verte**, publication 1.11.0 puis pause de mesure puis lot C ; **essai réel du 08/11/2026 : valeurs vides sans le pilote PawnIO, lues une fois PawnIO installé** (démontré), publication suspendue en attente de décisions, voir la section du point 120 ; **alerte en temps réel, lot A élargi écrit le 22/11/2026** (voir « Point 120, lot A élargi ») ; **lot C écrit le 22/11/2026** (même section) |
| 121 | **Console de parc : trier les colonnes en cliquant sur leur en-tête** | demandé par l'auteur le 12/11/2026 (le parc grandit : 13 machines) — proposition **validée en entier le même jour**, onglet Inventaire compris ; écrit le même jour ; **confirmé à l'essai pilote du 12/11/2026** (« le tri fonctionne très bien ») ; voir la section du point 121 |
| 122 | **Rapport du parc : titre d'alerte en anglais dans un rapport en français** | CONSTATÉ le 12/11/2026 dans le rapport du parc, CORRIGÉ le même jour (défaut constaté : sans demande) ; **confirmé à l'essai pilote du 12/11/2026** — voir la section du point 122 |
| 123 | **« Désinstallation incomplète » affirmé pour un logiciel toujours installé** | CONSTATÉ le 12/11/2026 (LibreOffice, poste du parc), texte CORRIGÉ le même jour (défaut constaté) ; fichier vérifié absent par l'auteur ; **texte nuancé confirmé à l'essai pilote du 12/11/2026** — voir la section du point 123 |
| 124 | **Carte WHEA : un seul événement non « corrigé » fait passer des erreurs de lien PCIe en critique, avec des conseils de processeur et d'alimentation** | CONSTATÉ le 12/11/2026 sur un poste du parc ; l'événement n° 3 est une simple Information — CORRIGÉ le même jour (les événements WHEA d'information ne sont plus comptés) ; **confirmé à l'essai pilote du 12/11/2026** ; voir la section du point 124 |
| 125 | **Dire comment le poste s'est arrêté et comment il a redémarré** (arrêt normal, veille, veille prolongée, démarrage rapide, démarrage à froid) | proposé à l'auteur le 12/11/2026 après deux postes qui ne se rallumaient plus — **go le même jour ; lots A (lecture) et B (rapport) écrits** ; **confirmé à l'essai pilote du 12/11/2026, sur le cas réel du poste A** ; voir la section du point 125 |
| 126 | **Comparaison de parc : quels postes n'ont pas repris leur cycle programmé, et qu'ont-ils en commun que les autres n'ont pas ?** | proposé à l'auteur le 12/11/2026 (deux postes identiques sur 32 ne se rallumaient plus) — **validé le même jour, écrit le même jour** (après la CI verte du lot B du point 125) ; **confirmé à l'essai pilote du 12/11/2026** (carte sur les postes A et B) ; voir la section du point 126 |
| 127 | **Campagne de vol de secrets GitHub (novembre 2026) : le dépôt a-t-il été touché ?** | question de l'auteur le 12/11/2026 — exposition lue dans les workflows, vérifications transmises à l'auteur ; durcissement proposé, go attendu ; voir la section du point 127 |
| 128 | **Protection antivirus : présence, état et mise à jour, quel que soit l'antivirus — carte « antivirus pas à jour »** | discuté le 17/11/2026, **retenu par l'auteur sur le principe** (« on tombe d'accord ») ; écriture sur go, en petit lot ; voir la section du point 128 |
| 129 | **Ce qui démarre avec Windows : nouveautés depuis le dernier diagnostic, restes de désinstallation, points de démarrage détournés, réglages msconfig oubliés après un dépannage** (idées tirées de l'outil Autoruns, sans le copier ni en dépendre ; lot D tiré de msconfig) | discuté le 17/11/2026, **retenu par l'auteur pour plus tard**, trois lots dans l'ordre A, B, C ; **lot D (msconfig) retenu le 06/12/2026** ; écriture sur go, en petits lots ; voir la section du point 129 |
| 130 | **Rapport du parc : ne comparer que les pilotes réellement chargés** (des pilotes inscrits par Windows pour du matériel absent étaient dits « à mettre à jour ») | constaté au rapport du parc du 17/11/2026, confirmé le même jour sur un poste ; **écrit le 17/11/2026** (défaut constaté) — voir la section du point 130 |
| 131 | **Surveiller les composants de FaultTracePC : une faille connue arrête la construction, alertes GitHub, contrôle mensuel élargi** | proposé le 22/11/2026 après le contrôle des composants, **go de l'auteur le même jour** ; écrit le même jour — voir la section du point 131 |
| 132 | **Remises à zéro du réseau (Winsock, cache DNS) proposées seulement quand le diagnostic les justifie** (idée tirée de FixWin 11, sans le copier) | discuté le 02/12/2026, **retenu par l'auteur pour plus tard le 06/12/2026** ; stratégies de groupe, pare-feu et base WMI exclus ; écriture sur go ; voir la section du point 132 |
| 133 | **Un poste déployé par la console reste en français même quand Windows est en anglais** (le déploiement écrit la langue de la console comme langue du poste) | constaté le 10/12/2026 sur un poste de l'auteur ; cause lue dans le code ; changement de décision proposé, **décision attendue** ; voir la section du point 133 |
| 134 | **Rapport du parc : des écrans bleus anciens présentés comme « cause commune critique »** | constaté au rapport du parc du 10/12/2026 (incohérence (d) de la ligne 1.13.0) ; go de l'auteur le 12/12/2026 ; **écrit le 12/12/2026, CI verte le même soir** ; part dans la prochaine version ; voir la section du point 134 |
| 135 | **« Évolution » : un échec d'écriture du vidage de plantage (volmgr 161) compté comme « nouvelle erreur disque »** | constaté le 14/12/2026 sur un portable du parc, relevé par Claude Team ; défaut constaté, **écrit le 15/12/2026** ; voir la section du point 135 |
| 136 | **Un plantage daté du redémarrage au lieu du moment où il s'est produit** (écran bleu connu seulement par l'événement Kernel-Power 41 ; début d'une longue période éteinte pris au démarrage précédent) | constaté le 14/12/2026 sur un portable du parc, relevé par Claude Team, vérifié par Claude ; proposé, **go attendu** ; voir la section du point 136 |
| 137 | **Le rapport tait les logiciels épinglés dans winget** | constaté et **écrit le 20/12/2026**, publié en 1.14.0 ; voir la section du point 137 |
| 138 | **Boutons de la console coupés quand la case winget est cochée ; boutons désactivés illisibles** | constaté le 26/12/2026 sur une capture de l'auteur (1.14.0) ; défauts constatés, **écrit le 26/12/2026** ; publié en 1.14.1 ; voir la section du point 138 |
| 139 | **palisser.fr dit que FaultTracePC ne relève aucun nom d'utilisateur ; c'est faux depuis la 1.12.0** | constaté le 26/12/2026 en relisant les articles 30 et 31 ; **corrigé en ligne le 26/12/2026** (go de l'auteur) ; relecture complète des articles 30 à 33 faite le même jour : **toutes les corrections publiées le 26/12/2026**, README compris (go de l'auteur) ; voir la section du point 139 |
| 140 | **L'analyse profonde (WinDbg) contacte Internet sans le dire** | constaté dans le code le 26/12/2026 ; case cochée par défaut ; **écrit le 26/12/2026** (go de l'auteur), publié en 1.14.1 ; voir la section du point 140 |
| 141 | **Les rapports copiés dans ProgramData sont lisibles par tous les utilisateurs du poste** | mesuré le 26/12/2026 (`icacls`) ; **écrit le 26/12/2026** (go de l'auteur) ; **droits mesurés corrects le jour même** sur un poste déjà installé ; publié en 1.14.1 ; voir la section du point 141 |
| 142 | **Diagnostic à distance : le script de réparation et l'historique partent dans `System32`, et le rapport dit de les chercher dans « ton dossier Documents »** | constaté le 26/12/2026 sur un rapport distant (chemin relatif) ; emplacement **mesuré le même jour** ; **écrit le 26/12/2026**, publié en 1.14.2 ; voir la section du point 142 |
| 143 | **« Problème toujours d'actualité » alors que le logiciel a changé de version depuis ses plantages** | constaté le 26/12/2026 (Veyon) ; **écrit le 26/12/2026**, publié en 1.14.2 ; voir la section du point 143 |
| 144 | **« Le programme des services existe encore », alors que Windows écrit « fichier introuvable »** | constaté le 26/12/2026 (service PRI-Driver) ; cause trouvée, **écrit le 26/12/2026**, publié en 1.14.2 ; voir la section du point 144 |

## 4. Repris — et une dépendance découverte

| # | Sujet | Statut au 15/08 |
|---|---|---|
| 17 | Choix de langue à l'installation | **remplacé**, pas reporté : détection automatique par session + sélecteur dans l'application — **fait en 1.3.0**. L'installateur lui-même reste français |
| 18 | **Signature de code** | **validé pour les futures versions.** Voie retenue : SignPath Foundation (gratuit, open source) |
| 19 | **Construction par GitHub Actions** | **passe de « confort » à prérequis** — voir ci-dessous |
| 20 | Segoe Fluent Icons | **à exclure** — voir §5, point 31 |

**La dépendance :** les conditions de la SignPath Foundation exigent que *« les binaires soient issus de constructions automatisées et vérifiables à partir du code source »*, en plus d'une licence approuvée OSI (MIT ✓), d'un projet activement maintenu (✓), de l'authentification multifacteur pour tous les intervenants, et d'une **politique de signature publiée** décrivant les rôles Auteurs / Relecteurs / Approbateurs.

Autrement dit : **la signature de code que tu viens de valider impose la construction automatisée.** Les points 18 et 19 ne sont pas deux sujets, c'en est un seul, dans cet ordre.

Une réserve honnête : les conditions mentionnent aussi qu'un programme exécutable doit présenter *« une certaine réputation vérifiable »*. Avec zéro téléchargement, ce critère peut encore bloquer. Les prérequis techniques se préparent dès maintenant — ils sont utiles indépendamment ; la candidature attend d'avoir quelque chose à montrer.

**Ce que la construction automatisée apporte, signature ou pas :** les quatre erreurs WiX consécutives seraient apparues sans que tu recompiles à chaque tentative ; les deux tests périmés d'aujourd'hui auraient échoué avant que tu récupères les fichiers ; et les binaires publiés seraient rattachés à un commit précis. Les dépôts publics disposent de minutes gratuites sur les exécuteurs standard — à confirmer sur ton compte, mais c'est la règle générale.

## 5. À exclure — et pourquoi

| # | Idée | Raison du refus |
|---|---|---|
| 21 | ACL refusant l'exécution aux non-administrateurs | Le manifeste `requireAdministrator` fait déjà le travail, avec un message d'erreur compréhensible. Une ACL le remplacerait par « accès refusé ». Vérifié : l'application, la CLI **et** la version portable embarquent le même manifeste — pas de porte dérobée |
| 22 | Bloquer l'installation selon la langue détectée | `SystemLanguageID` mesure la machine, `UserLanguageID` mesure l'installateur ; ni l'un ni l'autre ne mesure les utilisateurs à venir. Faux positifs **et** faux négatifs sur ton parc, et échec silencieux en GPO |
| 23 | `winget export` comme source de données | Exporte les logiciels **installés**, jamais les versions **disponibles**. Et omet ceux qu'il ne sait pas rattacher à une source |
| 24 | Découper la sortie winget sur « 2 espaces ou plus » | **Prouvé faux sur tes données** : quand une valeur remplit sa colonne, il ne reste qu'un espace. 3 paquets sur 7. Découper aux positions de l'en-tête : 7 sur 7 |
| 25 | `--include-unknown` sur la commande de **mise à jour** | Ne le passer qu'au **listage**. Le défaut de winget exclut déjà les versions inconnues — il suffit de ne pas le contredire |
| **31** | **Segoe Fluent Icons à la place des émojis** | **Cette police n'existe pas sur Windows 10** — elle n'est livrée qu'avec Windows 11 et doit être téléchargée ailleurs. Et ses icônes vivent dans la zone à usage privé d'Unicode : quand la police manque, on n'obtient pas une icône approchante mais des **carrés vides**. Les émojis, eux, s'affichent partout, avec au pire un rendu différent. Passer aux icônes vectorielles casserait donc l'affichage sur la moitié des machines visées, pour un gain esthétique. Si un jour le besoin se confirme, la seule police présente sur Windows 10 **et** 11 est `Segoe MDL2 Assets` — pas Fluent |

## 6. Idées non encore proposées

Mon avis, à discuter.

**26 — ~~Un bouton « installer WinDbg » dans la boîte à outils~~. FAIT EN 1.2.3**, constaté le 19/08/2026. Le bouton existe (`L.ToolWinDbg`, `RepairToolboxWindow.xaml:132`), son action aussi (`case "windbg"`, installation par `winget install --id Microsoft.WinDbg`), et `MainWindow.ProposerWinDbg` le propose après une analyse ayant trouvé des fichiers d'incident sans pouvoir les exploiter. La ligne est restée ouverte trois versions, et je l'ai recommandée deux fois comme « le meilleur rapport valeur/effort de la liste » alors qu'elle était faite.

**27 — ~~`parc.json` vit dans `Documents`, donc par utilisateur, et contient les tokens de tout le parc~~. FAIT.** Deux conséquences : aucun export/import, donc un profil Windows reconstruit efface la configuration du parc ; et sur un réseau d'établissement, un dossier Documents redirigé met ces tokens sur un partage. Le **token dérivé** (secret maître + nom de machine) supprime le problème à la racine : plus de liste à sauvegarder, la console recalcule. *Difficulté : moyenne.*

**28 — Réconcilier les comptes, partout.** L'épisode winget a montré la valeur d'une ligne qui compare ce qu'on a analysé à ce que l'outil annonce. Le principe vaut au-delà : chaque fois que le logiciel résume une source, il devrait pouvoir dire « j'en ai lu 7 sur 7 ». C'est ce qui distingue une liste vérifiée d'une liste plausible. *Difficulté : faible, à faire au cas par cas.*

**32 — Espace disque : répondre à une autre question que WinDirStat.** Les fondations existent — un bouton listant WinSxS, Windows.old, les temporaires et le cache Windows Update, plus une conclusion sous 8 % d'espace libre. Ce qui manque est ce qui distingue un diagnostic d'une cartographie : dire pour chaque poste **s'il est récupérable et comment**. WinSxS ne se supprime pas, il se nettoie par DISM ; `pagefile.sys` et `hiberfil.sys` ne se touchent jamais à la main ; les clichés instantanés pèsent plusieurs gigaoctets et **n'apparaissent dans aucun scan de fichiers**. Et un point que seul ce logiciel peut traiter : un `MEMORY.DMP` de plusieurs dizaines de gigaoctets **dont il sait s'il l'a déjà analysé**, donc s'il est devenu inutile. Enfin, un disque système saturé empêche l'écriture des dumps — le prochain plantage ne laisserait aucune trace, ce qui en fait une conclusion de diagnostic et pas une remarque de ménage. *Difficulté : moyenne.*

  **Précisé le 07/11/2026, validé par l'auteur** (après examen de TMOG, nouveau gestionnaire des tâches de Dave Plummer, dont la version Pro a un onglet « Espace disque » à la manière de WinDirStat) : ne montrer ce qui remplit le disque **que si C: est presque plein**, et **seulement les gros postes connus** — pas d'explorateur complet du disque. Rien de plus à ajouter au point 32. Toujours non planifié.

**33 — `actions/checkout@v5` et `actions/upload-artifact@v6`.** Calendrier GitHub vérifié le 17/08/2026 : Node 20 en fin de vie en avril 2026, runners passés à Node 24 par défaut le 16 juin 2026, retrait de Node 20 à l'automne 2026. Les actions en v4 tournent donc **déjà** sur Node 24 et les workflows sont verts : ce n'est pas une panne annoncée, c'est de l'hygiène. La raison de le faire tôt est `publication.yml`, lancé une fois par version — une casse s'y découvrirait au pire moment. Trois `checkout@v4` et deux `upload-artifact@v4` à passer en v5 et v6 (pas plus haut : v6 de checkout et v7 d'upload-artifact changent des comportements inutiles ici). `setup-dotnet@v5` est déjà en Node 24. Vérifier ensuite par un essai à blanc de la publication. *Difficulté : triviale.*

**34 — La réparation ne démarrait pas sous stratégie de groupe. CAUSE TROUVÉE, CORRIGÉ EN 1.3.1.** Retour d'usager du 17/08/2026, Windows 11 23H2 : une console s'ouvrait et se refermait aussitôt, sans message. Ce n'était pas l'assistant guidé mais le bouton **« Lancer la réparation »** de la fenêtre principale — une capture d'écran l'a établi.

`BtnRepair_Click` lançait `powershell.exe -NoProfile -ExecutionPolicy Bypass -File <script.ps1>` avec `UseShellExecute = true`. Or `-ExecutionPolicy Bypass` ne fixe que la portée **Process**, la plus faible : une stratégie de groupe (`MachinePolicy`, `UserPolicy`) prime sur elle. Sur un poste où l'administration a fixé `Restricted` ou `AllSigned`, PowerShell refuse le fichier avant sa première ligne, la console se referme, et — `Process.Start` ayant réussi — aucun `catch` ne se déclenche. Preuve interne : le script généré se termine par « Appuyer sur Entrée pour fermer » ; s'il ne s'affiche pas, la première ligne n'a jamais été lue.

Corrigé en 1.3.1 : contrôle préalable de la stratégie (`PowerShellPolicy`, qui ne regarde que les deux portées de groupe — `LocalMachine=Restricted` est le cas par défaut d'une machine saine et ne doit rien bloquer), message nommant la portée et la valeur, `-NoExit` sur le lancement et dans le `.bat` généré. **La stratégie n'est pas contournée**, décision validée : un outil qui désobéit à la stratégie du parc perd le droit d'y être déployé.

Trois manques comblés au passage, qui valaient indépendamment de cette cause : gestionnaire d'exception global dans les trois exécutables, journal `%ProgramData%\FaultTracePC\erreurs.log`, et message d'échec qui laisse la fenêtre ouverte.

**34 bis — Ce qui reste.** Dans l'assistant guidé, `RunHiddenAsync` récupère `p.ExitCode` mais presque tous les appelants l'ignorent (`var (_, output) = …`) : une commande qui échoue passe inaperçue. À ajouter : journaliser le code de sortie non nul sans crier au loup (`sfc` et `DISM` en renvoient légitimement), et nommer le cas « sortie vide **et** code non nul », signature d'un interpréteur bloqué. Priorité retombée : l'assistant lance ses commandes en `-Command` en ligne, qui **n'est pas** soumis à la stratégie d'exécution — c'est pourquoi lui fonctionnait. *Difficulté : faible.*

**35 — Moitié anglaise écrasée dans `GuidedRepairWindow`. CORRIGÉ EN 1.3.1.** `Lang.T($"Une réparation est déjà en cours :\n\n    {busy}\n\n", $"A repair is already running:")` — la version anglaise perd le nom de l'outil bloquant et les sauts de ligne. Le test de ratio ne l'attrape pas : 24 caractères contre 40 passent son seuil. À corriger, et à faire suivre d'une réflexion sur le seuil. *Difficulté : triviale.*

**36 — ~~Les fenêtres PowerShell ne se ferment plus jamais toutes seules~~. FAIT EN ENTIER — les trois boutons en 1.5.0, le lanceur `.bat` en 1.5.2.**
*(05/09/2026)* Le `.bat` posé à côté du rapport gardait `-NoExit` et restait ouvert pour toujours, alors que le script se termine par sa propre invite : le même mensonge que le logiciel corrigeait ailleurs, à seize jours d'intervalle. Il passe au motif de `PowerShellLauncher` — `-Command` démarre même si la stratégie refuse le `.ps1`, le `catch` montre le refus, le `finally` ne retient la fenêtre que s'il y a quelque chose à lire. Le contenu est garanti ASCII par un test, dans les deux langues : le fichier s'écrit en ASCII et un seul accent y deviendrait un « ? », invite comprise. **Limite laissée en place et écrite dans le code :** le chemin arrive par `%~dp0`, connu seulement à l'exécution — un dossier utilisateur contenant une apostrophe couperait le littéral PowerShell. C'est le défaut de la 1.4.1, au seul endroit où on ne peut pas l'échapper d'avance. Remonté par l'auteur le 19/08/2026 en testant l'application, et c'est un effet de bord de la 1.3.1.

`-NoExit` a été ajouté pour qu'une fenêtre ne s'évapore plus quand une stratégie de groupe refuse le script avant sa première ligne. Effet non voulu : **la fenêtre ne se referme plus jamais d'elle-même**, alors que le script généré se termine par « Appuyer sur Entrée pour fermer ». Appuyer sur Entrée dépose l'utilisateur sur une invite PowerShell. **Le logiciel écrit une phrase qui n'est plus vraie** — exactement la classe de défaut qu'il corrige ailleurs.

**Correctif retenu : l'enrobage.** Remplacer `-NoExit -File <script.ps1>` par

    -Command "& { try { & '<script.ps1>' } catch { Write-Host $_ } finally { Read-Host '<pause>' } }"

Trois propriétés, et c'est leur combinaison qui règle le problème :

- `-Command` en ligne **n'est pas soumis à la stratégie d'exécution** : l'enrobage démarre donc toujours, même quand le `.ps1` est refusé ;
- le `finally` **garantit la pause dans tous les cas** — refus, plantage, erreur de syntaxe, interruption par un antivirus. C'est ce que `-NoExit` apportait, sans son défaut ;
- plus de `-NoExit`, donc **Entrée ferme vraiment**, et la phrase redevient vraie.

La stratégie n'est toujours pas contournée : elle refuse le `.ps1`, on affiche son refus au lieu de le laisser passer en un clin d'œil.

**À traiter en même temps :** la boîte à outils lance `-NoExit -Command` et a donc le même comportement. Les corriger séparément laisserait deux comportements différents à deux boutons qui se ressemblent.

**Fait le 29/08/2026 : `Core/PowerShellLauncher`,** appelé par les trois boutons — « Lancer la réparation », la boîte à outils et l'assistant guidé. Six tests vérifient la ligne d'arguments produite, dont un chemin contenant `O'Brien` et sa variante à apostrophe typographique : le lanceur retombait sinon exactement dans le défaut de la 1.4.1, dans l'autre sens.

**Une chose que le plan écrit ci-dessus n'avait pas vue :** le script engendré porte DÉJÀ sa propre invite « Appuyer sur Entrée pour fermer ». Un `finally` qui met en pause sans condition aurait donc obligé à appuyer **deux fois** sur Entrée. La pause du lanceur est conditionnée à un drapeau `$fini` posé seulement si l'exécution va au bout : la fenêtre ne retient l'utilisateur que lorsqu'il y a quelque chose à lire. Les commandes de la boîte à outils, elles, n'ont pas d'invite à elles et gardent une pause inconditionnelle.

**Ce qui reste : le lanceur `.bat`** engendré à côté du `.ps1` porte encore `-NoExit`, à l'intérieur d'un `Start-Process -Verb RunAs -ArgumentList`. Le convertir demande trois niveaux de citation imbriqués (cmd, puis PowerShell, puis la liste d'arguments) que je ne peux pas éprouver depuis une machine sans Windows : à faire avec un double-clic réel pour vérifier.

**Minuteur de fermeture automatique : écarté, et pas par paresse.** Il résout un problème douteux — une fenêtre terminée et laissée ouverte ne coûte rien — et en crée un vrai : fermer pendant que quelqu'un lit le résultat, ou pendant qu'une réparation tourne encore. Un `chkdsk` sur un disque abîmé dépasse largement l'heure. Si l'idée revenait, la seule forme acceptable serait un décompte visible déclenché **après** la fin du script et annulable à la moindre touche — ce que l'enrobage rend inutile. *Difficulté : faible.*

**37 — L'apostrophe typographique cassait le script de réparation. CORRIGÉ EN 1.4.1.** Constaté le 19/08/2026 sur le PC d'un ami, à partir des trois fichiers produits par la 1.4.0. Le script généré contenait la ligne `Write-Host '  - iaLPSS2_I2C.sys — Pilote v2 I2C d'E/S série Intel(R)'` : le `’` du nom de pilote, recopié tel quel depuis la base des pilotes, **fermait la chaîne** au milieu de la phrase et tout ce qui suivait devenait de la syntaxe invalide.

Ce n'est pas une régression de la 1.4.0 : `PsEscape` n'a jamais traité que l'apostrophe droite `'`, depuis sa première ligne. Ce que la 1.4.0 a changé, c'est la **visibilité** — `-NoExit` a laissé la fenêtre ouverte assez longtemps pour que l'erreur se lise au lieu de disparaître.

Pourquoi rien ne l'a vu : le C# est parfaitement valide, le compilateur n'a rien à dire, les tests de traduction ne regardent pas les chaînes produites à l'exécution, et l'apostrophe typographique est **correcte** dans un nom de pilote français. Le défaut n'existe que pour le second interprète, celui qui relit le texte. Documentation Microsoft, vérifiée : « PowerShell treats smart quotation marks, also called typographic or curly quotes, as normal quotation marks for strings. »

Corrigé en 1.4.1 : `PsEscape` ramène U+2018, U+2019, U+201B et U+2032 sur l'apostrophe droite **avant** de la doubler. Deux tests verrouillent le résultat — un jeu de cas sur les quatre caractères, et un test qui relit chaque ligne d'un script réellement engendré comme le ferait PowerShell — délimiteur ouvrant, doublage, accent grave, commentaires — pour qu'une ligne laissant une chaîne ouverte échoue même si le caractère fautif est un autre. La boîte à outils n'était pas touchée : elle lance ses commandes en `-Command` en ligne, sans passer par le script.

**La leçon, la même que le point 36 :** un texte que le logiciel écrit pour qu'un autre programme le relise n'est pas du texte, c'est du code — et il faut le tester en le relisant, pas en relisant celui qui l'écrit.

**38 — Deux conventions de nom de rapport. CORRIGÉ.** Trouvé le 30/08/2026 en relisant un rapport réel — pas le contenu du rapport, son **nom de fichier** : `Diagnostic_PC_2026-08-30_0907.html` sur une machine appelée `POSTE-01`.

La ligne de commande écrivait `Diagnostic_<MACHINE>_<date>.html`, avec ce commentaire : « nom incluant la machine, indispensable quand tout un parc écrit dans le même partage réseau ». L'application et le service, eux, étaient restés à `Diagnostic_PC_<date>.html`, reliquat d'avant que le nom de machine existe. Deux familles de noms dans le même dossier — et, sur un partage où plusieurs postes déposent leurs rapports, deux machines analysant à la même minute s'écrasent l'une l'autre.

Corrigé en alignant les trois écrivains sur une formule unique, `HtmlReportGenerator.NomDuRapport`. Le contrôle de nom du service — un garde-fou anti-traversée de répertoire — a été élargi **en même temps** et accepte les deux formes : rendre invisibles les rapports déjà déposés aurait effacé l'historique d'un parc du jour au lendemain. L'invariant est testé : *ce que le logiciel produit doit passer le contrôle qu'il applique lui-même*, y compris pour une machine nommée `SALLE-3/POSTE-1`.

**39 — Une carte critique en anglais dans un rapport français. FAUSSE ALERTE, mais instructive.** Le rapport du 29/08 affichait sa conclusion la plus grave — l'alerte WHEA — intégralement en anglais, titre, détail et recommandation, dans un rapport par ailleurs français. Cause supposée : le service tourne sous SYSTEM, dont la langue n'est pas celle de l'utilisateur, et il avait écrit l'alerte en anglais dans `alerts.json`.

Deux tests écrits pour reproduire — l'un sur `AlertCatalog.Localize`, l'autre sur la carte complète fabriquée par le moteur de règles — sont **verts du premier coup** : le code actuel refabrique bien le texte. Un rapport régénéré avec la 1.5.0 sur la même machine, avec les mêmes alertes, est intégralement français.

**Conclusion corrigée le 30/08/2026.** J'avais attribué l'anglais à un exécutable antérieur (`dist\` figé au 17/08). Le point 45 donne une explication plus vraisemblable, et qui ne dépend d'aucune supposition : le service tourne sous SYSTEM, dont la langue est celle du système et non celle de l'utilisateur — c'est **lui** qui avait écrit cette alerte en anglais dans `alerts.jsonl`. Les deux observations restent cohérentes : le fichier contenait de l'anglais, la relecture par une session française l'a refabriqué. La leçon d'origine tient toujours, mais elle s'accompagne d'une seconde : *une explication qui ferme un dossier n'est pas forcément la bonne — celle-ci a tenu vingt-quatre heures.*

*Ce que ça laisse : deux tests de non-régression qui n'existaient pas, et une leçon — avant de chercher un défaut dans le code, vérifier avec quel binaire le fichier a été produit.*

**40 — Le service renonçait au démarrage, ce qui condamnait le déploiement par GPO. CORRIGÉ.** Trouvé le 30/08/2026 en déroulant la séquence réelle d'un déploiement, pas en lisant une liste.

`TelemetryService.ExecuteAsync` lisait `remote.json` **une seule fois** et faisait `return` si le mode n'était pas « Client » : la tâche se terminait et ne relisait plus jamais rien. Or l'ordre d'un déploiement par stratégie de groupe est précisément celui qui déclenche ce cas :

1. le MSI installe et démarre le service — `remote.json` n'existe pas encore, donc mode Local, donc la télémétrie s'arrête définitivement ;
2. le script d'ouverture lance `--configure-remote --master-secret -`, qui écrit la configuration ;
3. rien ne redémarre le service.

Le poste était configuré, la commande rendait 0, **et rien ne répondait** — jusqu'au redémarrage suivant. Autrement dit : rien ne marche le jour où l'on déploie et où l'on teste, tout marche le lendemain, quand on a déjà conclu que c'était cassé. La fenêtre « Mode réseau » ne connaissait pas ce défaut parce qu'elle redéploie le service juste après avoir enregistré ; `MonitorServiceManager` vit dans le projet WPF, et la ligne de commande — celle qui est faite pour la GPO — n'y a pas accès.

Corrigé en faisant **boucler** le service : il relit la configuration toutes les 30 secondes, écoute quand il doit écouter, et repart sur de nouvelles bases dès que le mode, le port ou le jeton change. Un port occupé n'est plus définitif non plus : il est retenté. La comparaison porte sur le SENS — mode effectif, port, jeton — et non sur la date du fichier, pour qu'un script qui réécrit le même contenu ne coupe pas les connexions en cours. La ligne de commande annonce désormais le délai à l'administrateur, au lieu de le laisser deviner.

**Ce que ça change pour la rentrée :** l'ordre des opérations n'a plus d'importance. Installer puis configurer, ou l'inverse, aboutit au même résultat en moins d'une minute.

**41 — Perdre le secret maître : aucune procédure, et aucune révocation par poste.** Rencontré le 30/08/2026 par l'auteur, la veille d'une rentrée, avec deux machines — le meilleur moment possible.

Deux manques distincts, et seul le premier est comblé.

**La procédure de perte** n'existait nulle part : ni message du logiciel disant où le secret est rangé, ni commande de réinitialisation, ni mention dans la documentation. Le secret était pourtant récupérable — chiffré par DPAPI pour le compte de l'administrateur, sur sa machine, donc déchiffrable par lui. Écrit depuis dans `DEPLOIEMENT.md` § 6 bis : où il vit, comment le relire, comment le changer dans le bon ordre.

**La révocation par poste, elle, n'existe pas.** La dérivation est déterministe : recalculer le jeton d'une machine redonne exactement le même. Invalider le jeton d'un seul poste — divulgué, ou machine sortie du parc — oblige donc à changer le secret de TOUT le parc, ou à inscrire un jeton aléatoire à la main pour cette machine. C'est le prix de « plus de liste à conserver », et il n'avait pas été nommé au moment de la décision. Pistes : un compteur de version par machine entrant dans la dérivation (`HMAC(secret, NOM|génération)`), ou une liste de révocation côté console. *Difficulté : moyenne. À traiter avant qu'un vrai parc soit déployé, pas après.*

**42 — Le point 7 était fondé sur un fait faux. FERMÉ le 30/08/2026, après discussion.** Sa justification disait : « une machine réveillée sans session ouverte n'a aucun destinataire pour ses alertes ». C'est inexact, et l'inexactitude a survécu trois versions parce que personne n'était allé lire le code.

Ce qui se passe réellement : le service **écrit** chaque alerte dans `Flight\alerts.jsonl`, avec écriture forcée sur le disque, comme la boîte noire. Elle est donc durable et survit au redémarrage. Trois chemins la ramènent ensuite à un humain — la bulle de la barre des tâches (si l'application est ouverte), la console de parc à chaque actualisation (`/api/alerts?days=7`), et le rapport de parc. **Rien n'est perdu. Rien n'est poussé.** Ce qui manquait n'était pas la conservation mais le fait de venir chercher l'administrateur.

Or les alertes concernées — température soutenue, disque qui se dégrade, WHEA répétées, coupures brutales — ont une constante de temps de plusieurs jours ou semaines. Le scénario qui fait mal n'est pas « l'alerte est arrivée trop tard », c'est « personne n'a ouvert la console pendant trois semaines ». C'est une question d'habitude, pas de canal.

**Décision de l'auteur, le 30/08/2026 :** « rien de plus, j'ouvre la console. » Le point est donc fermé plutôt que reporté — un point ouvert qu'on ne veut pas faire pollue une liste et se fait re-proposer indéfiniment.

**Écarté au passage :** écrire dans le journal d'événements Windows n'aurait rien changé. L'établissement dispose de GLPI, qui est un outil d'inventaire et de tickets — **son agent ne collecte pas les journaux d'événements**. Les alertes y seraient tombées dans un journal que rien ne ramasse.

**43 — Les alertes disparaissent avec le poste. FAIT le 19/09/2026.** Trouvé en fermant le point 7, et plus sérieux que lui.

Les alertes vivent **sur la machine**, dans `ProgramData\FaultTracePC\Flight\alerts.jsonl`. Un poste réimagé — opération routinière en établissement, souvent pendant les vacances — repart avec un journal vide. La console les collecte à chaque actualisation mais **ne les conserve pas** : elle les affiche et les oublie.

Conséquence concrète : on peut perdre la preuve qu'une machine chauffait depuis six mois, précisément au moment où elle servirait à justifier son remplacement. C'est aussi ce qui empêche toute vue dans la durée — « ce poste alerte trois fois plus que les autres » est une phrase que la console ne peut pas dire aujourd'hui.

Piste : la console archive ce qu'elle collecte, dans son dossier à elle, par machine et par règle. Rien à changer sur les postes. *Difficulté : faible à moyenne.*

**Livré le 19/09/2026, en deux gestes.** La console archive ce qu'elle collecte, dans `Documents\FaultTracePC\Alertes`, **un fichier par poste**. Rien n'a changé sur les postes.

- **Rien n'est jamais effacé, et c'est une décision.** Une alerte pèse quelques centaines d'octets ; même un poste bavard produira moins d'un mégaoctet par an. Effacer au bout de N jours, ce serait risquer de supprimer exactement la preuve qu'on cherchait — et la supprimer sans que personne l'ait demandé. Les périodes proposées (7, 30, 90, 365 jours, tout) filtrent **l'affichage**, jamais le fichier. Un bouton ouvre le dossier : c'est là qu'on supprime à la main l'historique d'un poste sorti du parc.
- **Le dédoublonnage est la règle, pas l'exception.** La console relit sept jours d'alertes à CHAQUE actualisation : sans lui, une alerte du lundi serait archivée une fois par actualisation jusqu'au lundi suivant. Deux alertes sont la même quand elles portent le même **instant** et la même **règle** — les ticks plutôt que le texte de la date, pour qu'un aller-retour de sérialisation ne fabrique pas un faux nouveau.
- **L'archivage est branché sur l'actualisation, et nulle part ailleurs.** C'est le seul moment où la console a les alertes sous la main. Archiver à la fermeture ou une fois par jour reviendrait à parier que la console est ouverte au bon moment. L'écriture se fait hors du fil d'affichage ; un échec d'archivage n'interrompt pas la supervision mais **est dit** dans la barre d'état — une archive qui cesse de s'écrire en silence est pire que pas d'archive du tout, puisqu'on croirait avoir la preuve.
- **Le nom du poste est contrôlé AVANT de devenir un chemin.** Lettres, chiffres et traits d'union, comme pour la liste de déploiement. Neuf cas de test, dont `../../ailleurs` et `C:\Windows\System32`.
- **Une colonne « Alertes 90 j » dans l'onglet Supervision**, avec le nombre de critiques entre parenthèses. Quatre-vingt-dix jours, c'est la durée qui sépare deux vacances scolaires : sept jours ne diraient rien d'un poste qui chauffe une fois par mois, un an mélangerait la machine d'aujourd'hui avec celle d'avant sa réparation. Zéro s'écrit « — » et non « 0 » : une colonne pleine de zéros attire l'œil sur ce qui ne s'est pas produit.
- **Le texte des alertes est refabriqué, pas recopié.** Une archive de six mois a été écrite dans la langue de l'époque ; le fichier conserve le **fait** — la règle et la valeur mesurée — et `AlertCatalog` réécrit la phrase dans la langue d'aujourd'hui. Sans cela, l'historique serait un mélange de deux langues, et aucun autre test ne l'aurait vu.
- **Une archive vide n'est pas une preuve de bonne santé.** Un poste jamais interrogé par cette console a exactement le même fichier vide qu'un poste sain. La fenêtre le dit en toutes lettres plutôt que de laisser lire « ce poste va bien ».
- **Quatrième dossier écrit par le logiciel à côté du code** — après `parametres.json`, `Journal/` et `Deploiement/`. Cette fois la ligne du `.gitignore` a été écrite **dans le même geste** que le code qui écrit le dossier, comme la leçon du 19/09 le demandait.

**44 — Publier l'état du parc dans GLPI. Choix de stratégie, pas correction.** L'établissement utilise déjà GLPI pour son inventaire et ses tickets. Y déposer l'état de santé de chaque poste — ou ouvrir un ticket quand un disque commence à lâcher — mettrait l'information là où l'administrateur regarde déjà, au lieu de lui demander d'ouvrir un outil de plus.

**La décision de conception à ne pas rater** : l'intégration doit vivre **sur la console, pas sur les postes**. Vingt machines portant chacune un jeton d'API GLPI, ce sont vingt secrets à protéger, à renouveler et à corriger le jour où l'API change. La console collecte déjà l'état de tout le parc, elle est unique, et elle sait déjà chiffrer un secret pour son seul propriétaire.

GLPI expose une API REST : la v1 historique (`apirest.php`) et, depuis GLPI 11, une API « haut niveau » v2. **À vérifier sur la version réellement installée avant d'écrire quoi que ce soit** — c'est le genre de détail qui change d'une version à l'autre. *Difficulté : moyenne. Aucune urgence.*

**45 — ~~Un rapport distant sort dans la langue de la machine cible, pas dans celle de l'administrateur~~. FAIT EN 1.5.2.**
*(05/09/2026)* Corrigé exactement comme prévu ci-dessous, et le correctif tient en trois endroits : `Lang.FromCode` (« fr »/« en » → la langue ; `auto`, vide ou inconnu → **null**, c'est-à-dire « rien demandé » et non « français » — sans quoi une console ancienne imposerait le français à un parc anglophone), `ParkProtocol.ScanQuery` qui met la chaîne de requête en un seul endroit testable, et le service qui applique la langue **dans `ScanLock`** puis la rend au poste dans le `finally`. Deux vérifications faites avant d'écrire : la signature HMAC couvre la requête, donc ajouter `lang=` des deux côtés reste cohérent — l'oublier aurait fait refuser tous les scans distants ; et `Lang` n'est employé qu'à un seul autre endroit du service, donc le basculement temporaire n'a presque aucun rayon d'action. Constaté par l'auteur le 30/08/2026 : diagnostic lancé depuis la console vers sa propre machine, dont la session est française — rapport en anglais.

`/api/scan` ne rapatrie pas des données : il déclenche l'analyse sur la machine cible, et **c'est le service qui écrit le HTML**. Or ce service tourne sous SYSTEM, et la langue se résout ainsi : option de ligne de commande, puis préférence utilisateur (`Documents\...\langue.txt`, que SYSTEM n'a pas), puis réglage machine (`ProgramData\FaultTracePC\langue.txt`, absent par défaut), puis langue d'affichage de la session — celle du système, pas celle de l'administrateur. Un Windows installé en anglais auquel un utilisateur a ajouté le français **pour son compte** produit donc des rapports anglais.

**C'est une incohérence avec un principe que le projet applique déjà ailleurs :** dans `ParkProtocol.Sentence`, la phrase est construite « chez celui qui lit, donc dans SA langue ». Le rapport distant, lui, est écrit dans la langue de celui qui l'exécute.

**Correctif retenu :** la console joint sa langue à la requête (`/api/scan?days=30&lang=fr`) et le service génère dans cette langue. Purement additif — un poste resté en 1.5.1 ignore le paramètre et se comporte comme aujourd'hui.

**Le piège à ne pas manquer en l'écrivant :** `Lang.Apply` est global au processus et le service traite ses requêtes en parallèle. Deux consoles de langues différentes se marcheraient dessus. Ce n'est sûr que parce que `/api/scan` est **déjà sérialisé par `ScanLock`** : la langue doit être appliquée **à l'intérieur** de ce verrou et restaurée ensuite. Écrit naïvement, c'est une bombe à retardement qu'aucun test existant ne verrait.

**Contournement en attendant**, à faire sur chaque poste : `FaultTracePC.Cli.exe --set-machine-lang fr` **puis `Restart-Service FaultTracePCMonitor`** — contrairement à `remote.json`, la langue n'est lue qu'au démarrage du service. Au déploiement, `FTPCLANG=fr` fait la même chose d'emblée.

**46 — « Voir en temps réel pourquoi ça coupe » : le besoin est bon, la réponse n'est pas l'actualisation automatique. FAIT le 19/09/2026 — la vue boîte noire distante. L'actualisation automatique reste à faire, comme confort.** Demandé par l'auteur le 31/08/2026 en découvrant que la console n'actualise que sur clic.

**Pourquoi le direct ne répondrait pas à la question.** Au moment de la coupure, la machine s'arrête et le réseau avec elle : la console ne verrait rien de plus. Une actualisation toutes les deux secondes afficherait une valeur vieille de deux secondes, puis « injoignable ». Elle donnerait l'**illusion** d'une réponse — exactement le genre de fonctionnalité qui rassure sans informer.

**Ce qui répond déjà à la question**, et c'est la raison d'être de la boîte noire : le service relève un échantillon toutes les 10 s et l'écrit **avec écriture forcée sur le disque**. Les dernières secondes avant la coupure survivent donc à la coupure. Le moteur de règles les exploite (`AnalyzeFlightRecorder`) et le rapport écrit la phrase — « le processeur était à 97 °C juste avant l'arrêt ». La réponse existe : elle arrive après, parce que c'est le seul moment où elle peut arriver.

**Ce qui manque vraiment, et qui est à moitié construit :** le point d'accès **`/api/flight?minutes=60` existe dans le service et n'est appelé par personne**. La console ne sait donc pas montrer la boîte noire d'une machine distante. C'est ça, la fonctionnalité à écrire : après une coupure, sélectionner le poste et voir ce qu'il a enregistré dans ses dernières minutes — températures, charge, mémoire — sans avoir à s'y rendre ni à relancer une analyse complète.

**Limite à énoncer dans l'interface** : 10 secondes entre deux relevés. Pour une surchauffe, qui monte en minutes, c'est largement suffisant. Pour un pic de charge instantané, on peut passer à côté. Le dire vaut mieux que laisser croire à un enregistrement continu.

**L'actualisation automatique reste souhaitable** — mais comme confort, pas comme réponse : une case « actualiser toutes les N secondes », désactivée par défaut, en sachant qu'interroger vingt postes en boucle a un coût réseau. *Difficulté : faible pour l'actualisation, moyenne pour la vue boîte noire distante.*

**Livré le 19/09/2026.** Un bouton « Boîte noire du poste » dans l'onglet Supervision ouvre les relevés du poste sélectionné : 15 minutes, 1 heure, 4 heures ou 24 heures.

- **Le plus récent en haut.** Ce qu'on vient chercher après une coupure, ce sont les DERNIÈRES lignes ; les faire défiler depuis le début cacherait la réponse au bas du tableau.
- **Trois sortes de lignes sautent aux yeux** : les événements Windows, les démarrages et les arrêts de la surveillance. Et parmi elles, la plus précieuse — *« Démarrage de la surveillance — LA SESSION PRÉCÉDENTE S'EST TERMINÉE BRUTALEMENT »* : c'est la preuve, écrite par la machine elle-même, qu'elle n'a pas été éteinte proprement. Sans elle, « le poste a redémarré » et « le poste a planté » se ressemblent.
- **La limite de dix secondes est écrite en grand**, pas en note de bas de page. Laisser croire à un enregistrement continu ferait chercher une trace qui n'a jamais pu être écrite.
- **Une période sans relevé se dit comme telle** — poste éteint, ou surveillance arrêtée — et pas comme une panne.
- **Un délai d'attente propre à cette lecture.** Le client de la console abandonne au bout de quatre secondes, ce qui est voulu pour interroger vingt postes d'affilée ; vingt-quatre heures de relevés font près de neuf mille lignes, et le même délai aurait coupé la lecture en plein milieu, avec une erreur qui aurait ressemblé à un poste injoignable.

**Ce que ce lot a coûté, et pourquoi si peu :** le point d'accès `/api/flight` existait depuis la 1.5.0 et n'était appelé par personne ; la fonction qui signe les requêtes acceptait déjà une chaîne de requête. *Une fonctionnalité à moitié construite et jamais branchée ne se voit pas dans le code : elle se voit dans la feuille de route, et c'est à ça qu'elle sert.*

**Et une inconsistance de vocabulaire corrigée dans la foulée :** la colonne de mémoire virtuelle s'appelait « Engagée » alors que le logiciel dit « Mém. virt. » dans la console et « Mémoire virtuelle » dans ses conclusions. Deux mots pour la même chose obligent le lecteur à deviner que c'est la même chose.

**47 — Colonne « Top processus » vide deux fois sur trois. CORRIGÉ.** Constaté dans la console le 31/08/2026. La boîte noire ne relève les processus qu'un échantillon sur trois — toutes les 30 s, pour ne pas grossir le journal — et `/api/status` renvoie le **dernier** échantillon, qui n'en porte donc généralement pas. La colonne se remplissait au hasard, ce qui est pire qu'une colonne toujours vide : on ne sait pas si l'information manque ou si la machine n'a rien à signaler. `BuildStatus` complète désormais avec le relevé le plus récent qui en contienne un — au pire 30 secondes d'âge, sans conséquence pour la question posée.

**48 — Une erreur WHEA de port PCIe est attribuée au processeur, et la recommandation envoie au mauvais endroit. FAIT le 18/09/2026, 1.6.0.** Constaté le 06/09/2026 sur `POSTE-SALLE-02`, premier poste installé à distance par le script de déploiement.

Le rapport écrit : « Le processeur a signalé 27 erreur(s) matérielle(s) », et recommande températures, alimentation, retrait de l'overclocking/XMP, mise à jour du BIOS. Les 27 événements sont pourtant tous identiques et disent autre chose : `WHEA-Logger` **ID 17**, *erreur matérielle **corrigée***, `Composant : PCI Express Root Port`, `Source de l'erreur : Advanced Error Reporting (PCI Express)`. Le triplet `0x0:0x1:0x0` désigne le port racine du processeur, et derrière lui la carte graphique.

Deux erreurs de lecture se cumulent :

- **la source est confondue avec le rapporteur.** Sur Intel, les ports racines PCIe sont bien dans le paquet du processeur, donc « le processeur a signalé » n'est pas faux au sens strict. Mais pour celui qui lit, c'est trompeur : le fautif est un lien PCIe et son périphérique, pas un cœur ;
- **la gravité est perdue.** L'ID 17 signale une erreur *corrigée* — le lien a récupéré, rien n'a été perdu. Le rapport la classe critique au même titre qu'une erreur fatale.

Résultat concret : la recommandation fait retirer l'XMP et suspecter l'alimentation, quand la piste utile est le lien PCIe — génération négociée, gestion d'énergie du lien, pilote, contact du connecteur. C'est exactement le défaut que ce logiciel existe pour combattre : « le pilote fautif est `nvlddmkm.sys` », exact et inutile.

**Correctif envisagé :** distinguer les sources WHEA (`Processor Core`, `Cache Hierarchy`, `Memory Controller`, `PCI Express Root Port`) et donner une recommandation par source, ainsi que distinguer corrigé (ID 17) de fatal. Le champ existe déjà dans le message de l'événement : il est lu, puis ignoré.

**49 — Le message WHEA est tronqué juste avant l'information décisive. FAIT le 18/09/2026, 1.6.0.** Même rapport, même jour.

Le tableau des événements affiche : `Bus principal :Appareil :Fonctio…`. Le triplet bus/appareil/fonction est coupé — et c'est la **seule** donnée qui permet d'agir, puisqu'elle nomme le lien fautif. Il a fallu retourner au journal d'événements de la machine pour l'obtenir, ce qui est précisément le travail que le logiciel prétend éviter.

**Correctif envisagé :** pour les événements WHEA, extraire le triplet et le porter dans la conclusion — voire le traduire en nom d'appareil, `Get-PnpDevice` donnant l'emplacement sous la forme « Bus PCI 0, périphérique 1, fonction 0 ». La troncature à 600 caractères reste bonne pour le reste ; ici, ce qui compte est en fin de message.

**50 — Les codes d'arrêt sont dans le journal, le logiciel ne les lit pas. FAIT le 18/09/2026, 1.6.0.** Constaté le 14/09/2026 sur `POSTE-ELEVE-01`, un poste élève.

Le rapport annonce « Aucun BSOD détecté sur la période » et « Pas de panne critique ». La machine avait planté **quinze fois**. Les événements `Kernel-Power 41` portent un champ `BugcheckCode` renseigné à chaque fois : 0xEF, 0xC000021A, 0x1E, 0x7E, 0x7A. Le logiciel conclut à l'absence de plantage parce qu'il ne trouve **aucun fichier de vidage** — or aucun vidage n'avait pu être écrit. Il confond « je n'ai pas de trace » avec « il ne s'est rien passé ».

Le `BugCheckCatalog` existe déjà et sait traduire ces codes. Il n'est alimenté que par les vidages ; il suffit de le nourrir aussi depuis l'événement 41.

**Ce que ça apporte, et qui n'est pas qu'une correction d'affichage :** un `BugcheckCode` à **0** signifie qu'il n'y a PAS eu de plantage — la machine a perdu son alimentation, ou quelqu'un a tenu le bouton. Sur ce poste, cinq des vingt événements étaient de ce type. Dans un établissement, c'est la distinction qui compte : elle sépare « un élève a forcé l'extinction » de « Windows s'est planté », et les deux ne se réparent pas pareil. Aucun autre signal ne fait cette séparation. Mieux : l'ordre des dates la tranche dans l'autre sens. Sur cette machine, les coupures arrivent toujours APRÈS les plantages du même jour — les élèves subissaient la panne, ils ne la causaient pas.

**51 — `volmgr` 161 et 46 ne sont pas des erreurs disque. FAIT le 18/09/2026, 1.6.0.** Même machine, même jour.

Ces événements disent « la création du fichier de vidage a échoué ». Le logiciel les compte en « Erreurs disque répétées » et en fait le point le plus notable du rapport. C'est la **conséquence** du plantage prise pour sa cause — et sur ce poste, la vraie explication était ailleurs : un fichier d'échange de 2,4 Go pour 15,8 Go de mémoire, trop petit pour un vidage noyau.

C'est une panne en soi, et c'est celle qui empêche de diagnostiquer toutes les autres. Elle mérite sa conclusion propre, avec les quatre vérifications qui la règlent : type de vidage, taille du fichier d'échange, espace libre, pilotes filtres.

**52 — Un verdict ne peut pas dire « pas de panne critique » après avoir compté cinq arrêts inattendus. FAIT le 18/09/2026, 1.6.0.** Même rapport.

Les catégories « Arrêt inattendu » et « Coupure (Kernel-Power 41) » existent dans le tableau des événements. Elles n'alimentent aucune conclusion et ne pèsent pas sur le verdict. Le rapport a donc rassuré sur une machine qui plantait toutes les semaines depuis quatre mois. **C'est le pire mode de défaillance possible pour cet outil** : se tromper est réparable, rassurer à tort ne l'est pas.

**53 — Aucune section réseau. FAIT le 18/09/2026, 1.6.0.** Constaté le même jour, sur la même machine, pour une panne dont le rapport ne dit pas un mot : plus aucun réseau Wi-Fi visible.

Trois faits, tous lisibles sans le moindre outil externe, donnaient le diagnostic en une ligne :

- carte Wi-Fi présente, radio active, pilote chargé — mais **zéro profil enregistré**, ni par stratégie de groupe ni par l'utilisateur ;
- Ethernet jamais connecté depuis la réinstallation du 13/05 : aucune stratégie de groupe reçue, donc aucun profil, donc pas de Wi-Fi — une boucle que seul un câble casse ;
- consentement de localisation refusé pour la session (`HKCU\...\ConsentStore\location` à `Deny`). Depuis l'automne 2024, Windows exige ce consentement pour toute API qui énumère les réseaux ; sans lui, la liste est vide et `netsh` rend « accès refusé ».

Le rapport, lui, a parlé de la batterie et de sept erreurs disque. Le tableau des pilotes signalait bien le pilote Wi-Fi comme « ancien (4 ans) » — sans que ça devienne jamais une conclusion.

Une section réseau devrait porter : cartes présentes et leur état, pilote et son âge, profils Wi-Fi, dernière connexion au domaine, services `WlanSvc`/`Dhcp`/`Dnscache`, filtres NDIS tiers liés aux cartes. Dans un parc, « plus de réseau » est l'une des pannes les plus fréquentes, et c'est aujourd'hui le seul domaine dont le logiciel ne dit **rien**.

**54 — « Ce logiciel n'est plus installé, problème sans objet » écrit à propos d'un composant de Windows. FAIT le 17/09/2026, 1.6.0.** Constaté le 14/09/2026 sur `POSTE-TEMOIN`, le poste qui est à l'origine de ce projet.

Le rapport écrit : *« Application anciennement instable : **dwm.exe** (9 crashs) — ce logiciel ne figure plus parmi les programmes installés — problème probablement sans objet. »*

`dwm.exe` est le gestionnaire de fenêtres de Windows. Il ne figure pas dans la liste des programmes installés parce qu'il n'est pas une application : c'est un composant du système. Il n'a jamais été désinstallé.

Et le classement est doublement faux, parce que ces neuf plantages — module fautif `dwmcore.dll` — sont **la meilleure corroboration de la conclusion principale du même rapport** : le compositeur graphique meurt quand le pilote d'affichage meurt. Le logiciel a écarté sa pièce à conviction la plus solide.

**Correctif :** une liste blanche de binaires système (`dwm.exe`, `explorer.exe`, `csrss.exe`, `svchost.exe`, `lsass.exe`, `winlogon.exe`, `services.exe`, `RuntimeBroker.exe`, `SearchHost.exe`…) pour lesquels l'absence dans les programmes installés ne signifie rien. Plus largement : **l'absence d'une entrée de désinstallation ne doit jamais, à elle seule, disqualifier un plantage constaté.** Un programme portable ou du Microsoft Store est dans le même cas.

**55 — La version du pilote fautif n'est pas comparée d'une analyse à l'autre. FAIT le 18/09/2026, 1.6.0.** Même machine, trois rapports : 24/08 07 h 38, 24/08 12 h 41, 14/09.

Le pilote mis en cause, `nvlddmkm.sys`, apparaît en `32.0.15.8216` dans le premier rapport et en `32.0.15.8278` dans le second, cinq heures plus tard. L'auteur avait mis le pilote à jour entre les deux. Quatre nouveaux écrans bleus portant **la même signature** sont survenus ensuite, après huit semaines de calme.

Le logiciel dit bien « le problème PERSISTE : un nouveau crash avec la même signature ». Il ne dit pas la seule chose qui conclut le dossier : **le pilote accusé a été remplacé entre les deux analyses, et les plantages ont continué — ce n'est donc pas le pilote.**

Les données sont déjà là : la version du pilote est enregistrée à chaque analyse, et la section « Pilotes mis à jour » les compare déjà. Il manque le rapprochement entre ce tableau et le pilote nommé par la conclusion.

**Ce que ça change concrètement :** sans ce rapprochement, la recommandation reste « réinstaller le pilote proprement avec DDU » — c'est-à-dire refaire ce qui vient d'échouer. Avec, elle devient « le logiciel est hors de cause, regardez le matériel ». C'est la différence entre une boucle et un diagnostic.

**56 — Les vidages « en direct » de Windows étaient listés, jamais exploités. FAIT le 17/09/2026.** Constaté sur `POSTE-TEMOIN`, rapport du 17/09 17 h 38.

Le rapport affichait **178 fichiers de `C:\Windows\LiveKernelReports`** — nom, date, taille, code d'arrêt — dont **155 portant le code `0x141`**, le plus ancien du 16/06/2022. Il ne les comptait pas, n'en tirait aucune conclusion, et les nommait `BUGCODE_0x141`, un repli fabriqué qui ressemblait à s'y méprendre à un identifiant Microsoft.

`0x141` est `VIDEO_ENGINE_TIMEOUT_DETECTED` : un moteur de la carte graphique n'a pas répondu, Windows l'a réinitialisé, aucun écran bleu n'est apparu. **C'est le journal de bord d'une carte qui se dégrade, et il ne passe jamais par le journal d'événements** — ces incidents n'existent que sous forme de fichier.

**Correctif livré :** `AnalyzeGpu` compte désormais les gels (`0x141`, `0x117`, `0x119`, `0x193`) ; le catalogue nomme `0x141` et `0x144` ; le repli pour un code inconnu affiche le code brut plutôt qu'un nom d'allure officielle.

**57 — « 0 réinitialisation » était écrit en présence de 155 réinitialisations. FAIT le 17/09/2026.** Même rapport, conséquence directe du 56.

La carte de verdict annonçait *« Instabilité du pilote graphique (0 réinitialisation, 7 BSOD) »*. Le compteur ne regardait que les événements `Display 4101` du journal Windows. **Le logiciel imprimait la preuve du contraire quatre cents lignes plus bas dans le même document.**

**Correctif livré :** le titre porte les trois comptages — gels du moteur, réinitialisations journalisées, écrans bleus — et la conclusion croise désormais les deux sources.

**58 — Un gel suivi d'un écran bleu est une réinitialisation qui a ÉCHOUÉ : ce rapprochement n'était pas fait. FAIT le 17/09/2026.**

Les deux séries existaient séparément. Les apparier donne la seule mesure qui distingue un pilote instable d'un matériel qui lâche : **la proportion de gels qui se terminent mal, et la date à laquelle elle bascule.** Sur `POSTE-TEMOIN` : environ 145 gels récupérés sans incident de 2022 à juin 2026, puis 10 gels sur 10 soldés par un écran bleu à partir du 1er juillet 2026.

**Correctif livré :** appariement dans une fenêtre de dix minutes, datation de la bascule, disculpation du pilote quand le premier gel lui est antérieur, et mise hors de cause de la surchauffe **par la mesure de la boîte noire** au lieu de demander à l'utilisateur d'aller la prendre lui-même. La recommandation devient le test décisif et gratuit : retirer la carte, brancher l'écran sur la sortie de la carte mère, ou permuter avec un autre poste.

**59 — Les plantages de `dwm.exe` sont une corroboration de la panne graphique, pas un problème logiciel séparé. FAIT le 17/09/2026, 1.6.0.** Même rapport.

Onze plantages de `dwm.exe` via `dwmcore.dll`, classés « Application anciennement instable » et écartés au titre du point 54. Or le gestionnaire de fenêtres de Windows meurt **parce que** l'affichage meurt : c'est la meilleure confirmation de la panne, rangée dans la mauvaise colonne. Le point 54 corrige le « sans objet » ; celui-ci demande davantage — **rattacher le plantage d'un composant graphique de Windows à la conclusion graphique** au lieu d'en faire une ligne isolée.

**60 — Une clé USB et un port de contrôleur comptés ensemble sous « erreurs disque ». FAIT le 18/09/2026, 1.6.0.** Même rapport.

Douze événements agrégés en un seul chiffre : `volmgr` 162, `Ntfs` 55, `disk` 51, `storahci` 129, répartis entre une clé USB (`Generic Flash Disk`, E:), un volume F: et `\Device\RaidPort0`. La recommandation commence par la gestion d'alimentation des liens PCI Express et les câbles SATA — **deux conseils sans aucun sens pour une clé USB.** Il faut séparer par périphérique avant de conseiller quoi que ce soit.

**61 — Deux dates différentes pour le même pilote, dans le même rapport. FAIT le 17/09/2026, 1.6.0.** Même rapport.

`32.0.15.8278 du 08/07/2026` dans une carte, `32.0.15.8278 du 25/06/2026` dans une autre. L'une est la date du fichier `.sys`, l'autre celle du paquet INF ; les deux sont annoncées comme « le pilote du… ». Il faut nommer laquelle on affiche, ou n'en afficher qu'une.

**62 — La boîte noire répète le même incident et masque le gel. FAIT le 17/09/2026, 1.6.0.** Même rapport.

Trois tableaux identiques pour l'incident du 15/09 09 h 53, deux pour celui du 17/09 12 h 28. Et le tableau intitulé « dernières secondes avant l'incident de 12 h 29 » s'arrête à **12 h 27 min 26 s** — quatre-vingt-quatorze secondes avant. Ce trou n'est pas un défaut d'affichage : **c'est le gel lui-même**, l'échantillonneur ayant cessé de répondre en même temps que la machine. Il faut dédoublonner les incidents proches et **nommer le trou au lieu de le laisser passer pour une fin de tableau.**

**63 — Le script de réparation raisonne par familles de problèmes, pas par mesures. FAIT le 18/09/2026, 1.6.0.** Script `Reparation_PC_2026-09-17_1738.ps1`.

Le script est bien construit — point de restauration, confirmation O/N, rien d'irréversible sans accord. Mais il ignore ce que le rapport a mesuré : il désigne comme premiers suspects dix pilotes Trend Micro et AMD de 2021 alors que l'analyse WinDbg nomme `nvlddmkm.sys` dans cinq dumps sur cinq ; il demande de surveiller la température GPU au seuil de 85 °C alors que la boîte noire l'a mesurée pendant 94 h 32 à 67,7 °C maximum ; il propose `chkdsk C: /f` quand les erreurs portent sur une clé USB ; il lance `wsl --update` sur le poste d'une secrétaire.

**Le principe à corriger tient en une phrase : le script doit être écrit à partir des mesures du rapport, pas à partir des catégories de panne détectées.**

**64 — Déploiement de parc intégré au logiciel. À FAIRE, 1.7.0.** Demandé le 17/09/2026.

Le déploiement se fait aujourd'hui par un script PowerShell distribué à part, publié sur palisser.fr. Il fonctionne, il a été éprouvé sur un parc réel, mais il vit en dehors du logiciel alors que celui-ci porte déjà `ParkWindow`, `ParkSecret`, `ParkProtocol`, `PowerShellPolicy` et `parc.json`.

**Décisions arrêtées le 17/09/2026 :**

- **Le logiciel pilote le script, il ne le remplace pas.** Le `.ps1` gagne un commutateur `-SortieJson` : sans lui, comportement inchangé pour qui le lance à la main ; avec lui, une ligne JSON par poste et par étape, écrite **dans un fichier en UTF-8** — pas sur la sortie standard, que PowerShell 5.1 décode avec la page de code de la console et transforme en charabia.
- **La liste des postes se construit en C#**, en fusionnant trois sources dédoublonnées par nom de machine : `postes.csv`, une OU de l'Active Directory (via `DirectorySearcher` natif, pour ne pas exiger RSAT), et `parc.json`.
- **Périmètre complet** : réveil réseau, installation, bascule en mode parc.
- **Aucun mot de passe nulle part.** L'exécution se fait avec le ticket Kerberos du compte qui a lancé le logiciel.
- **Garde-fous** : mode « vérifier seulement » qui ne modifie rien, aucune case cochée par défaut, confirmation par saisie du nombre de postes, plafond par exécution, journal horodaté, secret ni affiché ni journalisé, et **aucune action de désinstallation dans cet onglet**.

**Découpage en quatre lots**, le risque à la fin sur une plomberie déjà éprouvée : **A** la liste seule, en lecture pure — **B** le mode « vérifier seulement », qui construit et prouve le canal JSON sur des opérations inoffensives — **C** le déploiement réel avec ses garde-fous — **D** le journal et la reprise des seuls postes en échec.

**Avancement au 18/09/2026 — le lot A est découpé en trois, et deux sont livrés :**

- **A-1 ✔** la fusion des sources (`ParkInventory`). Décision prise ce jour-là, contre celle du 17/09 : **`postes.csv` ne crée aucun poste.** Son en-tête le disait déjà en majuscules — c'est un annuaire d'adresses MAC, qui contient les téléphones et les tablettes rendus par le DHCP. Il ne fait qu'ajouter une adresse MAC à un poste déjà listé par l'Active Directory ou par `parc.json`. Dédoublonnage par nom Windows normalisé, les trois écritures de l'annuaire et la forme longue du DHCP se rejoignant sur la même clé.
- **A-2 ✔** l'interrogation de l'annuaire (`ParkDirectory`) et les réglages (`ParametresParc`). `PageSize = 1000` est la ligne qui compte : sans elle un contrôleur de domaine s'arrête à mille résultats **en silence**. Le contrôle de la saisie nomme la faute et sa correction — une virgule non échappée ne produit pas « virgule non échappée » côté LDAP, mais « syntaxe non valide », voire une liste vide sans erreur. Et `ListerUnites` rend les noms distinctifs tels que l'annuaire les stocke, donc déjà échappés : choisir plutôt que saisir supprime le problème à la source.
- **A-3 ✔** l'onglet qui affiche tout ça, livré le 19/09/2026. La console passe à deux onglets ; le contenu de la supervision est déplacé tel quel et `ParkWindow.xaml.cs` n'est pas modifié — la logique du nouvel onglet tient dans une classe partielle à part, branchée par l'événement `Loaded`. Quatre décisions validées ce jour-là : **deux champs plutôt qu'une liste modifiable** (c'est le nom distinctif qui part dans le réglage, pas le libellé lisible) ; **rien ne part au démarrage**, le réglage est relu mais l'annuaire n'est pas interrogé ; **l'adresse MAC ne s'affiche pas**, la colonne dit seulement si elle est connue ; **« hors annuaire » plutôt qu'une valeur par défaut**, un poste saisi à la main n'ayant pas de compte d'ordinateur connu du logiciel.

**Ce que le premier contact avec un annuaire réel a révélé, le 19/09/2026 :**

- **`LDAP://` tout court n'est pas un chemin valide** — ADSI le refuse avec `0x80005000`, `E_ADS_BAD_PATHNAME`. C'était pourtant ce que `CheminLdap` rendait pour une saisie vide, c'est-à-dire **pour le cas par défaut** : le seul où l'utilisateur n'a rien à saisir était le seul qui ne pouvait pas marcher. La racine se demande désormais à l'annuaire lui-même, par `LDAP://RootDSE` et son attribut `defaultNamingContext`. **Et le test était vert** : il affirmait `CheminLdap("") == "LDAP://"`, la mauvaise valeur, gravée. Deuxième leçon de la même famille que le point 77 — *un test qui grave l'erreur attendue ne protège de rien, il empêche seulement de s'en apercevoir.*
- **Deux `postes.csv` qui ne se voyaient pas.** Le script de déploiement écrit le sien à côté de lui — il est fait pour tourner depuis une clé USB ; la console cherchait le sien dans `Documents\FaultTracePC`. La colonne des adresses MAC restait vide sans que rien ne l'explique. Le chemin est devenu réglable, un dossier est accepté autant qu'un fichier, les guillemets d'un « Copier en tant que chemin d'accès » sont retirés, et le message distingue désormais **fichier absent** de **fichier lu, zéro adresse**.
- **Une liste vide après une erreur ne se dit plus comme une liste vide après une lecture réussie.** La barre affichait « aucune unité d'organisation, ce qui convient dans la plupart des cas » pendant que l'annuaire refusait le chemin : rassurant, et faux.

**Lot B ✔ — le mode « vérifier seulement », livré le 19/09/2026.** Le logiciel pilote le script, il ne le remplace pas — la décision du 17/09 tient jusqu'au bout.

- **Le script entre dans le dépôt et voyage avec le logiciel.** Distribué à part, il existait en deux exemplaires qui ont fini par diverger. Surtout, le contrat JSON lie le script à la console : deux fichiers livrés séparément se désynchronisent sans que rien ne le signale, et le symptôme serait un journal illisible. Embarqué en ressource au nom logique fixé, extrait par **copie des octets bruts** — la marque d'ordre des octets n'est pas décorative, PowerShell 5.1 lit sinon le fichier en ANSI et abîme tous ses accents.

  **Décision du 19/09/2026, et correction d'un défaut constaté le jour même :** les deux copies portaient encore **le même numéro de version**, « 1.1 », alors qu'elles avaient cessé d'être le même fichier — c'est très exactement la manière dont deux copies divergent en silence. La copie publiée devient la **1.2** (une seule correction : un exemple de nom de paquet resté en 1.5.1) ; celle du dépôt porte désormais **« 1.3 — NON PUBLIÉE »** et dit en en-tête ce qu'elle ajoute et ce qu'elle deviendra. **À terme il n'y en aura qu'une** : la copie du dépôt remplacera la 1.2 sur palisser.fr après le premier déploiement réel, ses trois paramètres supplémentaires étant optionnels et sans effet pour qui lance le script à la main.
- **Le canal : une ligne JSON par poste et par étape, dans un fichier, en ASCII pur.** Pas sur la sortie standard, que PowerShell 5.1 décode avec la page de code de la console. Et tout accent part en `\uXXXX` : le premier essai réel a affiché « vÃ©rifier » à la relecture parce que `Get-Content` sans `-Encoding` lit en ANSI. Le fichier était correct, sa lecture ne l'était pas — mais **un journal qu'on ne peut lire qu'en connaissant son encodage est un journal à moitié utile.** Les codes `etape` et `etat` sont invariants, la console fabrique la phrase.
- **Une ligne illisible est comptée, jamais effacée**, et un JSON *incomplet* en dernière position ne se dit pas comme un JSON *complet mais incohérent* : le premier peut être une écriture en cours, le second est un défaut où qu'il se trouve. La première version confondait les deux, et le test l'a montré avant tout usage réel.
- **Le réveil réseau n'est pas une étape inoffensive.** Il n'écrit rien sur la machine, mais il l'allume : trente postes qui démarrent parce qu'on a cliqué sur « vérifier » est un effet que personne n'a demandé. Un test tombe si `copie`, `installation` ou `parc` rejoignaient la liste des étapes autorisées.
- **La liste des postes passe par un fichier, pas par la ligne de commande** — une ligne de commande Windows a une longueur maximale que quelques centaines de noms dépassent, et l'échec serait arrivé le jour où le parc a grossi, pas le jour où on l'aurait compris. Un nom de poste ne contient que lettres, chiffres et traits d'union, et **ce qui est écarté est nommé** : une liste silencieusement raccourcie ferait croire à un déploiement complet.
- **Le bouton et ses garde-fous** : aucune case cochée au départ, plafond de cent postes par vérification, contrôle de la stratégie d'exécution avant de lancer quoi que ce soit, et une question qui dit aussi ce qui ne sera **pas** fait. Un journal horodaté par exécution, jamais effacé. « Aucune trace » ne se dit pas comme « prêt ».

**Trois leçons du 19/09/2026, toutes trouvées par l'essai et non par la relecture :**

- **Des accolades orphelines ne sont pas un bloc de code.** En retirant le `if` devant `{ Read-Host … }` sans retirer les accolades, on obtient `finally { { Read-Host } }` : PowerShell y crée un OBJET représentant du code, le jette, et la fenêtre se referme. Aucune erreur n'est levée, rien ne se voit à la relecture. *Assembler une commande par morceaux fabrique ce genre de faute ; écrire chaque forme en entier ne le fabrique pas.*
- **Une adresse qui ne peut pas servir ne doit pas être proposée** — lien-local, index de zone, boucle locale, et surtout la machine locale elle-même, qui répond par l'une de ses propres cartes, virtuelle aussi bien que physique. Mieux vaut rien qu'une valeur fausse : sans adresse, on saisit le nom, ce que le script recommande de toute façon.
- **Troisième dossier en deux jours écrit par le logiciel à côté du code sans être ignoré** — après `parametres.json` et `Journal/`, c'est `Deploiement/`. Le dossier de données du logiciel et le dossier de développement sont le même. *Tout nouveau chemin d'écriture ajouté au logiciel doit être ajouté au `.gitignore` dans le même geste.*

**Lot C ✔ — le déploiement réel, livré le 19/09/2026.** C'est la première fois que ce logiciel modifie autre chose que le poste sur lequel il tourne.

- **Le bouton et sa confirmation chiffrée.** Il faut RECOPIER le nombre de postes pour que « Lancer » s'active. Un « Oui / Non » se clique par réflexe — c'est même le geste le plus rapide quand on est pressé, donc exactement au mauvais moment. Recopier un nombre oblige à le lire, et lire « 47 » quand on croyait en avoir coché trois est la seule chose qui arrête la main à temps. La touche Entrée **annule**.
- **La fenêtre dit ce qui va se passer, avant.** Copie puis installation silencieuse, réveil réseau des machines éteintes, démarrage **durable** du service de gestion à distance, remplacement d'une version plus ancienne — et, selon la case, ce que le poste deviendra ou ne deviendra pas. *Une confirmation qui ne dit pas ce qu'elle confirme ne protège de rien.*
- **Plafond de cinquante postes**, contre cent en vérification : ici on modifie des machines, et cinquante est encore une liste qu'on peut relire avant de valider.
- **Le paquet est contrôlé dans la console, pas sur le poste distant.** Un chemin fautif découvert au milieu d'un lot laisserait la moitié du parc installée et l'autre moitié non. « Introuvable » et « illisible » ne se disent pas pareil : un partage injoignable lève au lieu de rendre faux, et le traduire en « introuvable » enverrait chercher au mauvais endroit. La version affichée est lue **dans le nom du fichier**, donc annoncée comme une indication et jamais comme un fait.
- **Le déploiement démarre WinRM quand il le trouve muet.** `sc.exe \\poste` pilote les services par le canal des partages Windows (445), pas par WinRM : c'est ce qui permet de démarrer le service quand le service ne répond pas. Jamais en vérification — la vérification ne modifie rien, c'est sa définition.
- **Les décomptes se font sur des codes, jamais sur les phrases affichées.** Compter des textes traduits ferait dépendre un bilan de la langue de l'interface.
- **« Aucune trace » ne se dit pas comme « en échec ».** Un poste que le script n'a pas atteint n'est ni installé ni en panne : on ne sait rien de lui, et c'est écrit tel quel.

**Deux décisions de fond, prises après discussion le 19/09/2026 :**

- **La vérification préalable prévient, elle n'interdit pas.** Exiger l'état « prêt » aurait bloqué les postes ÉTEINTS — précisément ceux que le déploiement sait réveiller. L'aperçu (« 9 prêts · 1 en échec · 2 non vérifiés ») sert à savoir avant de lancer, pas à empêcher. Et *« non vérifié » ne veut pas dire « en panne » : cela veut dire qu'on ne sait rien de ce poste.*
- **Le secret maître ne passe pas par la console.** Le script sait le lire dans un fichier ; ce serait l'écrire en clair sur le disque, même brièvement, et la règle « aucun mot de passe nulle part » tient depuis le début. Il est donc demandé UNE FOIS dans la fenêtre PowerShell, sans rien afficher, pour tout le lot. Corollaire : le script se sait « piloté » dès qu'on lui donne un journal JSON et ne pose plus aucune question de confort — **sauf celle-là**, qui n'en est pas une.

**Lot D ✔ — la reprise des seuls postes en échec, livrée le 19/09/2026.**

- **Le bouton PRÉPARE une sélection, il ne lance rien.** Reprendre un déploiement reste une décision, et elle se prend en cliquant sur « Déployer », avec sa confirmation chiffrée, comme la première fois.
- **Le tri des journaux se fait sur le NOM du fichier, pas sur sa date.** Le nom porte `aaaa-mm-jj_hhmmss`, des chiffres à largeur fixe : trié comme du texte, il est trié comme du temps. La date du fichier, elle, est réécrite par une copie, une restauration ou une sauvegarde — le « dernier » journal ne serait alors plus le dernier. Un test écrit l'ancien journal APRÈS le récent pour vérifier que c'est bien le bon qui gagne.
- **Le résultat n'est remis que sur les postes que le journal connaît.** L'appliquer aux autres les marquerait « aucune trace », ce qui serait faux : ils n'étaient simplement pas du lot.
- **Les échecs absents de la liste affichée sont comptés ET nommés**, avec la raison probable au survol. Sans ça, on croirait tout reprendre.
- **La vraie cause passe avant le symptôme.** Sans inventaire chargé, le bouton le dit au lieu d'annoncer « douze postes absents de la liste », ce qui aurait fait chercher du côté de l'unité d'organisation alors qu'il suffisait d'actualiser. Constaté au premier essai, le jour même.

**PREMIER DÉPLOIEMENT RÉEL — 19/09/2026, 16 h 35, SUR UN POSTE DE SALLE, ET PAR VPN.** Le point 64 cesse d'être « écrit mais pas éprouvé ». Une machine réelle du domaine, à distance, depuis un poste qui n'était pas sur le réseau de l'établissement, a reçu le logiciel et est passée en mode parc. Les sept lignes du journal JSON sont `ok`.

Le déroulé mesuré, bout en bout **75 secondes** :

| Étape | Durée | Ce qu'elle prouve |
|---|---|---|
| compte | — | l'annuaire répond à travers le VPN |
| réponse | 7 s | le poste répond (ping ou 445) |
| partage | 0,5 s | le partage administratif `C$` accessible à distance |
| winrm | 0,06 s | la gestion à distance répond sur 5985 |
| **copie** | **6,3 s** | **63 Mo à travers le tunnel** |
| installation | 18 s | msiexec silencieux, **code 0** |
| parc | 43 s | dont 35 s d'attente de relecture par le service, puis le port 58620 répond |

**Ce qui est prouvé** : les quatre contrôles en lecture ; la copie d'un paquet de 63 Mo par VPN ; l'installation silencieuse et son code de sortie ; l'effacement du paquet après coup ; la pose de la règle de pare-feu et la bascule en mode parc ; le secret maître demandé **une seule fois** et jamais affiché ; le journal JSON en ASCII pur sur des données réelles — l'apostrophe de « pas d'adresse distante » est bien sortie en `\u0027`.

**Ce qui n'est toujours pas prouvé**, et qu'il ne faut pas confondre avec le reste :

- **Le réveil réseau.** Le poste a été allumé autrement, depuis un serveur de l'établissement. Et il ne pouvait pas en être autrement : un paquet de réveil est une **diffusion**, et une diffusion ne franchit pas un routeur — le VPN en est un. L'essai de 16 h 29, poste éteint, l'a d'ailleurs montré proprement : `reponse` → `echec` (« ni ping, ni port 445 »), puis `reveil` → `echec` (« adresse MAC inconnue »). **Le chemin d'échec est donc éprouvé lui aussi**, et il a nommé la vraie cause. Le réveil reste à essayer **sur place**, avec l'adresse MAC connue.
- **Un lot de plusieurs postes.** Un seul poste ne met à l'épreuve ni le plafond de cinquante, ni la confirmation chiffrée sur un nombre supérieur à un, ni l'enchaînement.
- **La reprise des seuls postes en échec.** Il n'y a pas eu d'échec à reprendre — et quand un échec réel s'est produit le lendemain (copie du paquet refusée, « signature non valide », depuis un partage `NETLOGON` atteint par VPN), la relance du même déploiement est passée sans rien changer d'autre. Un partage de fichiers ordinaire remplacera `NETLOGON`, qui est répliqué sur tous les contrôleurs de domaine et n'est pas fait pour des fichiers de soixante mégaoctets.

**Coût d'un poste éteint : 31 secondes** avant le verdict — deux pings puis le contrôle du port 445. Sur un lot où la moitié des machines dorment, c'est le poste éteint qui fixe la durée, pas le poste installé.

**20/09/2026 — la mise à jour par-dessus une version installée est éprouvée.** Le numéro du code passe à **1.7.0** dans les trois projets et dans le script de construction : sans ça, le paquet d'essai se serait appelé `1.6.2` tout en contenant la 1.7.0, la colonne « Version » de la console aurait affiché `1.6.2` sur tous les postes — traités comme oubliés — et la barre d'état aurait annoncé « tous les postes joignables sont en 1.6.2 », une fausse bonne nouvelle au moment précis où l'on cherche à voir avancer un lot. Le MSI 1.7.0, construit localement et installé **par-dessus une 1.6.2 en place**, remplace bien les trois exécutables : `FaultTracePC.exe`, `FaultTracePC.Cli.exe` et `FaultTracePC.Monitor.exe` portent tous `1.7.0.0` sur le disque. *C'est exactement ce que feront les postes lundi ; ça ne se découvrira plus devant trente machines.*

**Numéroter n'est pas publier**, et la distinction est écrite ici parce qu'elle s'oublie : le numéro vit dans le code et suffit à fabriquer un paquet local ; la publication se déclenche en poussant l'étiquette `v1.7.0`, ce qui construit le paquet en intégration continue et crée la *release* GitHub. Deux conséquences pratiques : le workflow **s'arrête net** si `docs/releases/RELEASE_NOTES_v1.7.0.md` n'existe pas, et les exemples qui citent `1.6.2` dans `DEPLOIEMENT.md` et dans le script de déploiement sont **vrais aujourd'hui** — ils deviendront faux le jour du tag, c'est donc ce jour-là qu'ils doivent changer.

**Fausse alerte du 20/09, consignée parce qu'elle a failli faire modifier l'installeur.** Le journal `/l*v` d'une installation montrait zéro fichier copié, la fenêtre de maintenance de Windows et le même code produit déjà installé — de quoi conclure que la mise à jour ne remplaçait rien et que le code produit n'était pas régénéré, contrairement à ce qu'affirme le commentaire de `FaultTracePC.wxs`. **Tout s'expliquait par une information absente du journal : le paquet avait déjà été installé en double-clic juste avant.** Le journal ne racontait donc pas une mise à jour mais une réinstallation du même paquet par-dessus lui-même, dont le comportement observé est parfaitement normal — et au passage souhaitable, puisque c'est ce qui permet de relancer un déploiement sur un lot déjà à moitié traité sans rien casser.

**La règle qui en sort, et c'est la troisième erreur du même genre en deux jours** — le proxy, puis le secret maître, puis le paquet. Chaque fois un raisonnement solide posé sur une prémisse non mesurée ; chaque fois c'est une mesure, et non un meilleur raisonnement, qui a tranché. *Avant d'interpréter une trace, établir ce qui l'a produite.* Et devant une affirmation, une question suffit à séparer le bon grain de l'ivraie : **« comment le sais-tu ? »** — « je l'ai lu » et « je l'ai mesuré » se vérifient, « parce que sinon » est une déduction.

**Constaté le 20/09/2026, VPN coupé — « délai dépassé » et « injoignable » ne sont pas la même panne.** Dans la même liste, les postes enregistrés avec une ADRESSE affichaient « délai dépassé », ceux enregistrés avec leur NOM affichaient « injoignable ». C'est exact et c'est voulu : le premier message signifie *on a trouvé où frapper, personne n'a répondu dans les quatre secondes* ; le second, *on n'a même pas su où frapper* — sans VPN, le nom ne se résout pas. **Mais rien dans l'interface ne l'explique**, et les deux mots se lisent tous les deux comme « ça ne répond pas ». L'information de diagnostic existait donc et n'atteignait personne.

**Décision du 20/09/2026 : le survol l'explique, les deux mots ne changent pas.** La colonne fait 150 pixels, des libellés plus longs n'y tiendraient pas ; la bulle d'aide, elle, a la place de dire ce que chaque mot signifie ET quoi vérifier. **Les deux listes de vérifications sont volontairement disjointes**, parce que les deux pannes n'ont aucun recouvrement : chercher le pare-feu d'un poste dont on n'a pas su résoudre le nom, c'est chercher au mauvais endroit. Chacune commence d'ailleurs par dire ce qui est **hors de cause** — pour « délai dépassé », ni le nom ni le jeton ni le secret ; pour « injoignable », ni le jeton ni le secret ni le pare-feu du poste. *Éliminer explicitement les fausses pistes vaut autant que nommer la bonne : c'est la leçon des trois heures du 19/09.*

**La 1.7.0 peut donc se préparer.** Reste à faire avant de la publier : un lot de plusieurs postes, et un réveil réseau depuis le réseau de l'établissement. **Les deux demandent d'être sur place.**

### La soirée du 19/09/2026 — trois heures pour un refus, et ce qu'elles ont appris

Le déploiement réussi, la console refusait le poste avec « refusé (jeton, nom Windows ou horloge décalée ?) ». Depuis le réseau de l'établissement tout fonctionnait ; par VPN, jamais. **La cause est le premier verrou du service, qui n'accepte que la boucle locale et les plages privées : le pare-feu TRADUISAIT l'adresse source entre le réseau du VPN et celui des postes, et le poste voyait donc une adresse PUBLIQUE là où la console mesurait chez elle une adresse de tunnel privée.** Le verrou faisait exactement ce qu'on lui avait demandé.

**Ce que ça a coûté, et pourquoi.** Le service répondait `403` sans écrire nulle part pourquoi. Quatre causes possibles, aucune mesurable depuis la console — et l'adresse source, la seule qui comptait, n'était **connaissable que du poste**, puisque c'est précisément elle que le chemin altérait. Trois heures, deux hypothèses fausses successives (un proxy web, puis un secret maître différent), chacune plausible et chacune démentie par la mesure suivante.

**Le correctif, livré le soir même : le service écrit ses refus dans `erreurs.log` — le motif ET l'adresse qu'il a réellement vue.** La toute première ligne produite a donné la réponse en dix secondes. Une minute de silence entre deux refus identiques, pour qu'un scanner de ports ne noie pas le journal. La réponse réseau, elle, ne change pas : les deux verrous rendent toujours le même `403`, en dire plus à un appelant non authentifié serait le renseigner. **Ne rien écrire du tout ne protégeait personne — ça rendait seulement le diagnostic impossible.**

Quatre leçons, et la première vaut pour tout ce projet :

- **Un refus qui ne dit pas pourquoi coûte des heures, et le coût est invisible tant qu'on ne l'a pas payé.** Le raisonnement remplace alors la mesure, et le raisonnement se trompe. *Tout point du logiciel qui refuse quelque chose doit pouvoir dire lequel de ses contrôles a refusé.*
- **Une mesure prise à un bout ne vaut pas pour l'autre bout.** La console a mesuré son adresse source et l'a trouvée privée ; le poste en voyait une autre. *Quand une décision se prend sur une donnée, c'est là où elle se prend qu'il faut aller la lire.*
- **La boucle locale n'éprouve pas le contrôle d'adresse**, elle le court-circuite par une ligne explicite. Le seul poste qui répondait était la console elle-même en `127.0.0.1` : **aucun essai n'avait jamais franchi ce verrou**, et personne ne s'en était aperçu. *Un cas particulier qui passe toujours n'est pas un test.*
- **L'utilisateur avait raison dès la première phrase.** Il a dit « c'est peut-être ma sécurité qui bloque » ; deux démonstrations contraires ont suivi, l'une reposant sur une hypothèse non vérifiée (que la règle de pare-feu était seule à ouvrir le port), l'autre sur une déduction. *Une démonstration dont une prémisse n'est pas mesurée n'est pas une démonstration.*

**Ce qui reste ouvert, et ce n'est pas un défaut du logiciel :** la traduction d'adresse entre le réseau du VPN et celui des postes se règle sur le pare-feu, pas ici. Élargir les plages acceptées serait le mauvais correctif — l'adresse vue étant publique, l'autoriser reviendrait à ouvrir le service à tout ce qui se cache derrière cette traduction. Si un besoin de plages réglables apparaît un jour, il devra être posé comme une décision, poste par poste, et non comme un contournement.

**Deux outils de diagnostic entrent dans `scripts/` à cette occasion** — `Test-JetonDirect.ps1` (refait la requête de la console à la main) et `Test-SecretMaitre.ps1` (dit lequel de plusieurs secrets maîtres correspond à un poste, sans jamais afficher ni le jeton ni le secret). Écrits dans l'urgence dans un dossier ignoré par git, ils auraient disparu avant le prochain incident.

**Deux enseignements de mise en page, tirés de captures d'écran réelles :**

- **La colonne qu'on vient lire doit tenir dans la fenêtre.** La colonne « Vérification » était hors de l'écran : 1 150 pixels de colonnes pour une fenêtre de 960. Une fonctionnalité qu'il faut aller chercher en faisant défiler est une fonctionnalité à moitié absente.
- **Un message ne doit pas écraser ce qu'on regarde.** La barre d'état s'étalait sur cinq lignes. Deux lignes au maximum, et le texte complet au survol — le tableau est ce qu'on regarde.

---

### La matinée du 21/09/2026 — le premier lot réel, et un réveil réseau qui ne pouvait pas marcher

Premier déploiement en lot depuis le réseau de l'établissement, sur six postes
d'une unité d'organisation. Deux postes allumés installés et passés en mode parc
sans incident. Quatre postes éteints n'ont pas pu être réveillés. Trois défauts en sont sortis, tous constatés, aucun supposé.

#### Défaut A — « hors annuaire » affirmait ce que le logiciel ne sait pas

L'onglet Inventaire annonçait « hors annuaire » pour des postes bien présents
dans l'annuaire, mais rangés dans une autre unité d'organisation.

La recherche part de l'unité saisie et descend (`SearchScope.Subtree`,
`ParkDirectory.cs`). Elle ne voit donc rien de ce qui vit ailleurs dans le
domaine. Le fait constaté était juste — cette unité ne contient pas ce poste —
mais la phrase affichée disait autre chose.

**Corrigé le 21/09/2026** : le libellé devient « pas dans cette unité »
(`not in this OU`). Il dit ce qu'on a cherché, pas ce qui existe.

C'est le même défaut de forme que le 403 muet du 19/09 : un logiciel qui conclut
au-delà de ce qu'il a mesuré coûte du temps à celui qui le lit.

#### Défaut B — le réveil réseau ne pouvait aboutir, quelle que soit la machine

Message affiché sur les quatre postes éteints : « Adresse MAC inconnue : réveil
réseau impossible ». Or un outil tiers réveille sans difficulté deux de ces
postes — la carte et le BIOS ne sont donc pas en cause.

`Get-MacDuPoste` cherche l'adresse dans trois sources, dans cet ordre :

| # | Source | État constaté le 21/09/2026 |
|---|---|---|
| 1 | serveur DHCP | **jamais interrogé** — la variable est vide |
| 2 | `postes.csv` à côté du script | **fichier absent** du dossier `Deploiement` |
| 3 | cache ARP local | vide : un poste éteint n'a pas parlé récemment |

Les trois échouent, et la première pour une raison structurelle : la console
lance toujours le script avec `-SortieJson`, ce qui met `$muet` à vrai
(`Initialize-Parametres`) et supprime la question « serveur DHCP ? ». Comme
`parametres.json` n'existe pas à côté du script, la valeur ne peut jamais être
renseignée **par ce chemin-là**. Le réveil réseau lancé depuis la console ne
pouvait donc aboutir pour aucun poste.

La preuve est dans la sortie elle-même : aucune ligne « DHCP injoignable » ni
« ne connaît pas de bail » n'apparaît. Le bloc DHCP n'a pas échoué — il n'a pas
été exécuté.

#### Défaut C — le champ « Annuaire d'adresses MAC » ne sert qu'à l'affichage

L'onglet Inventaire propose un champ « Annuaire d'adresses MAC ». Il est lu
(`ParkInventory.CheminAdressesMac`) pour remplir la colonne « MAC connue », et
**il s'arrête là** : il ne figure pas dans les paramètres passés au script de
déploiement, qui cherche son `postes.csv` à côté de lui-même.

Le champ promet donc de configurer le réveil réseau alors qu'il ne configure
qu'une colonne. Deux notions d'« annuaire MAC » cohabitent sans se parler.

#### Défaut D — le poste déployé devait être recopié à la main

Après un déploiement réussi, la console lisait le journal et mettait à jour
l'état de la ligne, mais n'inscrivait pas le poste dans l'onglet Supervision. Le
script affichait « À saisir dans la console de parc » et l'administrateur
recopiait un nom, un hôte et un port que le logiciel venait d'établir lui-même.

Sur un poste c'est agaçant ; sur trente c'est une source de fautes de frappe. Et
une faute de frappe dans un nom de machine donne un jeton faux, donc un refus
403 — le piège du 19/09/2026, retrouvé par un autre chemin.

#### Ce qui a été corrigé le 21/09/2026

| Défaut | Correction |
|---|---|
| A | libellé « pas dans cette unité » au lieu de « hors annuaire » |
| B | champ **Serveur DHCP** dans l'onglet Inventaire (`ParametresParc.ServeurDhcp`), transmis au script ; et le script dit désormais laquelle des trois sources a manqué, au lieu d'un « MAC inconnue » sans motif |
| C | nouveau paramètre `-FichierMac` du script ; le champ « Annuaire d'adresses MAC » de la console y est transmis — **uniquement s'il est renseigné**, pour que le script gardé sur une clé USB continue de lire le `postes.csv` posé à côté de lui |
| D | les postes passés en **mode parc** sont inscrits automatiquement dans l'onglet Supervision. Seuls ceux-là : un poste simplement installé n'écoute pas, et une ligne qui échoue toujours vaut moins que pas de ligne. L'hôte inscrit est le **nom**, jamais l'adresse ; aucun jeton n'est écrit ; un poste déjà présent n'est pas touché |

Le réglage du serveur DHCP vit maintenant des deux côtés, et c'est voulu : le
script interrogé à la main demande le nom et le range dans son `parametres.json`,
la console le range dans le sien. Deux fichiers de même nom, deux schémas
différents, deux dossiers différents — à ne pas confondre.

**Ce que ce lot apprend, et qui vaut au-delà de lui :** un réglage qu'un outil
sait demander n'est pas un réglage disponible. Il ne l'est que par les chemins
qui peuvent effectivement poser la question. Ici la console fermait le seul
chemin qui l'aurait posée, et rien ne le disait.

#### Vérification sur le parc réel, 21/09/2026, quatre passes

Le serveur DHCP renseigné, le réveil réseau fonctionne. Constaté sur trois
postes éteints : adresse MAC obtenue du bail, paquet magique envoyé, poste
réveillé, installé et mis en parc dans la foulée. La première passe, faite sans
avoir renseigné le serveur, a servi de témoin : elle affiche les trois sources
et la raison de chacune, exactement comme prévu.

Un poste résiste au réveil (`POSTE-ELEVE-01`) : adresse MAC trouvée, paquet
envoyé, pas de réponse après 90 secondes. Le BIOS est le suspect, pas le
logiciel — le message le dit désormais sans ambiguïté.

**Une limite du réveil, visible dans la sortie et à retenir :** le paquet magique
part de la carte qui mène au poste, et ne traverse pas les routeurs. Un poste sur
un autre VLAN que celui de la console ne sera pas réveillé, quelle que soit la
configuration de son BIOS. Le script l'écrit à chaque envoi.

#### Défaut E — un échec rattrapé était compté comme un échec

L'inscription automatique du défaut D n'a rien inscrit. La cause n'est pas dans
le code écrit ce jour-là, mais dans une règle plus ancienne qu'il a rendue
visible.

`VerdictDuPoste` s'arrêtait à la PREMIÈRE ligne en échec du journal. Or le script
consigne ce qu'il observe **au moment où il l'observe, y compris quand il
s'apprête à le réparer** :

| Étape | Ce que le script écrit | Ce qui se passe ensuite |
|---|---|---|
| `reponse` | `echec` — le poste éteint ne répond pas | il est réveillé, puis `reveil ok` |
| `winrm` | `echec` — la gestion à distance est muette | le service est démarré, puis `winrm ok` |

Ces deux lignes sont le déroulement **normal** d'un déploiement réussi sur
machine éteinte. Un poste réveillé, installé, mis en parc et joignable ressortait
donc « échec : pas de réponse réseau ». Conséquences : la colonne Vérification
mentait, la reprise du lot D (`PostesEnEchec`) recochait des postes qui n'avaient
rien à reprendre, et le défaut D ne trouvait plus aucun poste à inscrire.

**Corrigé le 21/09/2026**, dans le noyau et non dans la console, parce que la
reprise du lot D applique la même règle — `LectureDuJournal.EchecsDecisifs` :

1. pour une même étape écrite plusieurs fois, seule la **dernière** ligne compte ;
2. un échec de `reponse` est annulé par un `reveil` réussi.

Ce qui n'est **pas** annulé : un réveil qui échoue, une copie qui échoue, une
installation refusée, une mise en parc refusée. Quatre tests fixent ces limites,
dont un qui vérifie qu'une installation refusée après un réveil réussi reste un
échec.

**Vérifié le 21/09/2026 à midi**, après correction : un poste éteint, jamais
installé et absent de la console, a été réveillé, installé, mis en parc **et
inscrit tout seul dans l'onglet Supervision**. La console passe de 7 à 9 postes
suivis, toutes versions 1.7.0, tous joignables. Le point 64 est complet de bout
en bout — de « ce poste existe dans l'annuaire » à « ce poste est supervisé » —
sans une seule saisie manuelle.

#### Les trois fonctions restantes, éprouvées le 21/09/2026 après-midi

- **« Reprendre les échecs »** — relecture d'un journal de vérification : un seul
  poste recoché, celui qui avait réellement échoué. Les postes réveillés avec
  succès le matin ne sont pas recochés. La règle du défaut E tient dans les deux
  sens : en mode *vérification seule* le script ne réveille pas, l'échec de
  `reponse` n'est donc rattrapé par rien et reste décisif — ce qui est juste.
- **Historique des alertes** (point 43) — relecture de l'archive locale sur un
  poste de salle : 18 alertes sur 90 jours, 18 critiques, toutes de la même règle
  (erreur matérielle signalée par le processeur, WHEA), du 14 au 21/09. C'est
  exactement le cas d'usage qui a motivé le point : la preuve écrite qu'une
  machine signale des erreurs matérielles depuis des semaines.
- **Boîte noire distante** (point 46) — 360 relevés sur la dernière heure, lus
  depuis la console sans se rendre sur le poste, avec les événements Windows
  marquants signalés au passage.

**La 1.7.0 est complète.** Elle sera publiée sous le numéro **1.7.1**, décision
du 21/09/2026 : les postes du parc portent déjà un paquet numéroté 1.7.0 qui
n'est plus le binaire d'aujourd'hui, et msiexec n'installe rien par-dessus une
version identique. Deux binaires différents sous un même numéro est une
affirmation fausse ; le numéro doit dire la vérité.

**La leçon, et c'est la troisième fois en trois jours :** ce logiciel se trompe
quand il conclut plus vite qu'il ne mesure. Le 403 muet concluait « refusé » sans
dire par quel verrou ; « hors annuaire » concluait « n'existe pas » à partir de
« pas ici » ; et ici « une ligne echec » concluait « poste en échec » alors que
la ligne suivante disait le contraire. Le même défaut de raisonnement, trois
habits différents.

#### Le ZIP de palisser.fr — ce qu'il contient vraiment

Vérifié le 21/09/2026 en ouvrant le fichier mis en ligne, plutôt qu'en le
supposant : l'article 34 publie la **1.1 du 5 septembre 2026**. La **1.2 n'a
jamais été publiée**, alors que l'entête du script du dépôt affirmait le
contraire depuis deux jours. Une affirmation sur l'état d'un site, écrite de
mémoire dans un commentaire de code, s'était périmée sans que rien ne le
signale. L'entête est corrigé.

Le contenu du ZIP est propre : aucune donnée réelle, `postes.csv` ne porte que
les adresses d'exemple `AA-BB-CC-DD-EE-01` et `-02`. L'article et le ZIP sont
cohérents entre eux — tous deux annoncent 1.1.

Écart réel entre la 1.1 en ligne et la copie embarquée : quatre paramètres, tous
**facultatifs** — journal JSON, mode « vérifier seulement », liste de postes lue
dans un fichier, annuaire d'adresses MAC désigné par un chemin. Qui lance le
script à la main retrouve exactement le comportement de la 1.1. La 1.1 sait déjà
interroger le DHCP, réveiller, installer et mettre en parc.

**Décision à prendre, pas urgente :** republier un ZIP à jour, ou cesser de
distribuer le ZIP maintenant que le script voyage dans le logiciel. Rien ne
presse : ce qui est en ligne est exact et fonctionne.

---

## Points 80 à 87 — ce qu'un rapport sur une machine inconnue a montré

24/09/2026. Premier rapport 1.7.1 produit sur une machine **qui n'est pas celle
de l'auteur** : un portable grand public sous Windows 10 22H2, 8 Go, confié pour
lenteur et plantages, dont on ne connaît ni l'historique ni l'usage. C'est une
situation nouvelle pour ce logiciel — jusqu'ici il était relu sur des machines
dont on savait tout.

**Le contexte réel, appris APRÈS la lecture du rapport :** l'antivirus
Bitdefender venait d'être désinstallé la veille — incomplètement, on le saura
après coup —, Avast avait été installé pour le remplacer, et l'utilisateur dit que la machine est devenue lente « avant »
sans savoir avant quoi. Rien de tout cela n'était déductible du rapport — et
c'est précisément ce que les points ci-dessous cherchent à corriger.

### Ce que le rapport a bien fait

- Les trois événements `volmgr 161` sont correctement interprétés : ce n'est pas
  le disque, c'est la destination du vidage mémoire. Deux écrans bleus sans
  fichier d'analyse, et le rapport dit que la cause restera indéterminée tant
  que le réglage n'est pas corrigé. C'est juste, utile, et actionnable.
- La section « Limitations » nomme les cinq échecs d'analyse CDB au lieu de les
  taire.
- Les niveaux de confiance sont donnés, et la corrélation Windows Update est
  bien étiquetée « confiance faible, corrélation temporelle uniquement ».

### Point 80 — WinDbg installé, et déclaré absent

Cinq fois dans les limitations : `Analyse CDB de […].dmp : […] cdb.exe […]
Accès refusé.` **WinDbg était installé**, en version Microsoft Store, sous
`C:\Program Files\WindowsApps\…` — un dossier dont les permissions
interdisent le lancement direct, et une application empaquetée ne se démarre
pas par son chemin.

Conséquence : les sept écrans bleus portent tous « non identifié (**installer
WinDbg** pour l'analyse symbolique) ». **Le logiciel demande d'installer ce qui
est déjà là.**

C'est le point le plus coûteux des six, parce que l'analyse symbolique est la
seule chose qui aurait tranché entre les deux hypothèses restées ouvertes.

Deux corrections, pas une : employer l'alias d'exécution
(`%LOCALAPPDATA%\Microsoft\WindowsApps\`) plutôt que le chemin `WindowsApps`,
**et** distinguer dans le message « WinDbg absent » de « WinDbg présent mais
inaccessible ». Les deux ne demandent pas le même geste à celui qui lit.

**La première correction était une fausse piste — constaté le 09/10/2026 en
lisant le code.** L'alias d'exécution était DÉJÀ cherché, et avant le chemin
protégé : s'il avait existé sur cette machine, c'est lui qui aurait été lancé.
Il n'existait pas. Rien de vérifiable ne dit que le WinDbg du Store publie un
alias pour `cdb.exe` ; l'affirmation figurait dans un commentaire du code, sans
source, et a été retirée. Une question du Microsoft Q&A de mai 2025 (réponse
d'un conseiller indépendant, pas de Microsoft) va dans le même sens : la version
du Store ne se lance pas par son exécutable, et les « Debugging Tools for
Windows » du Windows SDK sont la voie qui fonctionne.

#### Lot A — livré le 09/10/2026 : dire la vérité

- Nouvel état `EtatAnalyseProfonde` sur le rapport : **sans objet, non
  demandée, absente, inaccessible, faite**. Cinq raisons de ne pas nommer un
  pilote, qui n'appellent pas le même geste.
- Un débogueur qui ne se lance pas est dit **une fois**, dans les limitations,
  avec le chemin, le motif donné par Windows, la mention du Microsoft Store
  **seulement si le chemin le désigne**, et ce qui fonctionne à la place. Les
  dumps suivants ne sont plus tentés : la cause est la même pour tous.
- Dans le tableau des écrans bleus, la cellule « pilote suspect » dit
  désormais **laquelle** des raisons s'applique. « Installer WinDbg » ne s'écrit
  plus que si WinDbg est réellement absent.
- Un plantage **sans fichier d'incident** dit « aucun fichier d'incident pour ce
  plantage » — il ne demande plus jamais d'installer quoi que ce soit.
- Une machine qui n'a que des dumps d'applications ne reçoit plus « WinDbg
  introuvable » pour une analyse qui n'avait rien à faire.
- En passant : une phrase française hors `Lang.T` dans `CdbAnalyzer`
  (« CDB n'a pas produit de verdict »), fuite de traduction corrigée.
- Neuf cas de test (six tests, dont un décliné en trois), parmi lesquels deux
  qui provoquent le refus de lancement avec un fichier portant l'extension `.exe`
  sans en être un.

#### Lot B ✔ — la fenêtre qui suit l'analyse, livré le 09/10/2026

Après un scan, la fenêtre principale affichait « les outils de débogage de
Microsoft ne sont pas installés sur cette machine » et proposait d'ouvrir la boîte
à outils pour les installer. Sur la machine du 24/09/2026, c'était faux, et le
bouton aurait réinstallé le même paquet. Elle doit lire le nouvel état et dire
« installé mais impossible à lancer » le cas échéant.

**Ce qui a été fait :**

- la décision est sortie de la fenêtre vers `Core/Analysis/ConseilWinDbg.cs`,
  pour pouvoir être testée (le projet de tests ne charge pas l'interface) ;
- elle lit `DiagnosticReport.AnalyseProfonde`, le même état que le rapport —
  la fenêtre et le rapport ne peuvent plus se contredire ;
- **WinDbg absent** : message et bouton inchangés (« pas installés », ouvrir la
  boîte à outils ?) ;
- **WinDbg présent mais refusé par Windows** : nouveau message, sans bouton
  d'installation — « sont bien installés, mais Windows a refusé de les lancer »,
  renvoi vers les limitations du rapport, et rappel que le bouton de la boîte à
  outils réinstallerait la même version ;
- **analyse faite, non demandée, ou aucun dump noyau** : rien ne s'affiche.
  Second défaut corrigé au passage : l'ancienne règle proposait d'installer
  WinDbg dès qu'aucun dump n'avait été analysé, y compris quand WinDbg s'était
  bien lancé mais avait dépassé le délai sur chaque dump (symboles trop longs à
  télécharger, par exemple) — vérifié dans `CdbAnalyzer` : un dépassement de
  délai laisse le dump marqué « non analysé » ;
- six cas de test (`ConseilWinDbgTests`).

#### Lot C — à mesurer AVANT de décider : ce que le bouton installe

Le bouton « 🐞 Installer WinDbg » de la boîte à outils lance
`winget install Microsoft.WinDbg` — c'est-à-dire **la version du Microsoft Store,
celle-là même qui n'a pas pu être lancée**. Avant de le changer, il faut savoir
si c'est vrai partout ou seulement sur cette machine : vérifier sur le poste de
l'auteur quelle version de WinDbg est présente, si l'alias existe, et si
l'analyse profonde y a déjà fonctionné. On ne change pas un installateur sur la
foi d'une seule machine.

**Mesuré le 09/10/2026 sur le poste de l'auteur** : WinDbg du Microsoft Store
présent, **même version** que sur la machine du 24/09/2026 (1.2606.22001.0) ;
**pas** d'alias `cdb.exe` ; **pas** de Debugging Tools du SDK. Même
configuration, donc. Mais le rapport du jour ne contient aucun dump noyau —
seulement deux « Live Kernel Reports », que l'analyse profonde ne traite pas —
si bien que le logiciel n'a rien tenté et que le refus de lancement n'y est
**ni confirmé ni infirmé**. Reste un essai direct de lancement par le chemin,
en administrateur, avant de toucher au bouton.

**Essai direct fait le même jour, sur le même poste** : lancé par son chemin
complet, le cdb.exe du Microsoft Store **a démarré**. Le refus du 24/09/2026
n'est donc **pas** propre à la version du Store : la même version se lance sur
une machine et pas sur l'autre. La cause du refus n'est pas établie (une piste,
**non vérifiée** : le paquet du Store est inscrit pour un compte utilisateur
précis, et l'analyse aurait été lancée sous un autre compte). Deux conséquences :

- **le bouton de la boîte à outils n'est pas changé** — rien ne prouve que
  l'installateur est en cause ;
- **la phrase du lot A était trop générale** : elle affirmait que la version du
  Store « ne se lance pas par son chemin ». Corrigée en « sur certaines
  machines Windows refuse de le lancer directement », dans `CdbAnalyzer` (texte
  du rapport et commentaire d'en-tête). Le test qui vérifie que le Store n'est
  nommé que si le chemin le désigne reste valable tel quel.

**Fait le même jour** : l'avertissement xUnit1051 apparu à la compilation du
lot A (un appel sans jeton d'annulation dans les tests) est corrigé — les trois
appels de `AnalyseProfondeTests` passent `TestContext.Current.CancellationToken`.

### Point 81 — quel antivirus protège réellement la machine ?

**Une fausse piste d'abord, gardée ici parce qu'elle est instructive.** À la
lecture du rapport, les deux plus gros processus étaient `MsMpEng` (Windows
Defender, 266 Mo) et `AvastSvc` (148 Mo). La conclusion tirée en conversation
fut : « deux moteurs antivirus actifs en même temps, et le logiciel n'en dit
rien ». Avec, pour la proposition d'amélioration : « la liste des processus
suffit ».

**C'était faux, et vérifié faux le jour même** sur la machine :

| Commande | Résultat |
|---|---|
| `Get-MpComputerStatus` | `AMRunningMode` = **SxS Passive Mode**, `RealTimeProtectionEnabled` = **False** |
| `root/SecurityCenter2 → AntiVirusProduct` | Defender `393472`, Avast `266240` |

« SxS Passive Mode » est le mode où Defender tourne **à côté** d'un antivirus
tiers, en analyse périodique limitée, sans protection temps réel. Le processus
`MsMpEng` existe **dans ce mode aussi** — il continue de recevoir ses mises à
jour et de faire ses analyses planifiées. Sa présence, et même sa taille, ne
disent donc rien de son rôle. Les deux valeurs `productState` vont dans le même
sens selon leur décodage usuel (Defender inactif, Avast actif et à jour) — un
décodage que Microsoft ne documente pas officiellement, et qui ne vaut ici que
parce qu'il concorde avec `AMRunningMode`.

C'est **exactement** le défaut que cette section reproche au logiciel —
conclure plus loin que ce qui a été mesuré — commis cette fois par celui qui
relisait le rapport. Il vaut d'être écrit pour cette raison.

**Ce qu'il faut, réellement :** que le rapport **lise et affiche** l'état de la
protection, au lieu de le laisser deviner :

- le mode de Defender (`AMRunningMode`, `RealTimeProtectionEnabled`) ;
- la liste des antivirus enregistrés auprès du Centre de sécurité, et lequel
  est actif ;
- et, seulement si **deux** protections temps réel sont réellement actives, une
  conclusion à part entière.

Ce n'est plus « une donnée déjà collectée » : c'est une lecture nouvelle, peu
coûteuse, qui ne demande aucun droit particulier.

**Commencé le 09/10/2026, en deux lots.**

**Lot 1 ✔ — la lecture, livré le 09/10/2026.** Rien ne change encore dans le
rapport : la donnée est collectée, pas encore affichée.

- `Models.cs` : `EtatProtection` (Defender : mode brut `AMRunningMode`,
  protection temps réel ; Centre de sécurité : liste des antivirus inscrits) et
  `AntivirusInscrit` (nom, chemin, `productState` brut et son décodage) ;
  rangé dans `SystemSnapshot.Protection` ;
- `Collectors/ProtectionCollector.cs` : deux lectures indépendantes — si l'une
  échoue, l'autre est faite quand même, et l'échec est dit une fois dans les
  limitations (avec la mention que le Centre de sécurité n'existe pas sur les
  éditions Serveur) ;
- **la différence entre « rien trouvé » et « rien pu lire » est gardée** :
  `CentreSecuriteLu` et `DefenderLu` restent faux tant que la lecture n'a pas
  réussi, pour que le rapport ne dise jamais « aucun antivirus » faute d'avoir
  pu regarder ;
- le décodage de `productState` est marqué **non documenté** dans le code, et
  testé avec les deux valeurs réellement mesurées le 24/09/2026 ;
- quatre tests (`ProtectionTests`).

**Lot 2 — à faire : l'affichage**, et la conclusion « deux protections temps
réel actives » seulement quand elle est mesurée.

**Mesuré le 09/10/2026 sur le poste de l'auteur, avant d'écrire le lot 2 :**

| Source | Résultat |
|---|---|
| `Get-MpComputerStatus` | `AMRunningMode` = **Normal**, `RealTimeProtectionEnabled` = **True** |
| Centre de sécurité | `Windows Defender`, `397568` (0x061100), chemin `windowsdefender://` |
| Centre de sécurité | `Trend Micro Apex One Antivirus`, `266240` (0x041000), chemin `C:\Program Files (x86)\Trend Micro\Security Agent\Pccntmon.exe` |

Ce que cette mesure établit :

- **Defender se reconnaît par son chemin** `windowsdefender://` — ce n'est pas
  un fichier mais un nom réservé ; et son nom affiché est « Windows Defender ».
  C'est la mesure qui manquait pour ne pas le deviner ;
- **deuxième concordance du décodage** de `productState` : 0x061100 se décode
  « actif, à jour », et Defender dit lui-même « Normal », temps réel actif ;
- **et un cas qui met la future règle à l'épreuve** : sur ce poste, les deux
  sources réunies donnent **deux** antivirus actifs — Defender (mesuré chez
  lui) et Apex One (décodé). Si la règle « deux protections temps réel » était
  écrite telle quelle, elle se déclencherait ici. Avant de conclure, il faut
  savoir ce qu'est réellement Apex One sur ce poste : installé et actif, ou
  inscription restée derrière un logiciel retiré. ~~Non établi à ce jour~~ —
  **établi le même jour** (ci-dessous).

**Mesure complémentaire, même jour.** L'auteur confirme qu'Apex One a été mal
désinstallé de ce poste. Le programme déclaré au Centre de sécurité
(`Pccntmon.exe`) **n'existe plus** (`Test-Path` → False). Un seul service
reste : « Apex One NT WSC Service » (`TmWSCSvc`), **arrêté** — c'est celui qui
inscrit le produit auprès du Centre de sécurité. L'inscription est donc
**orpheline** : le Centre de sécurité déclare actif un antivirus qui n'existe
plus. Conséquence pour le logiciel : **un antivirus tiers ne compte comme
protection que si son programme existe encore**, et une inscription orpheline
est signalée pour ce qu'elle est.

**Lot 2 découpé en deux, pour rester petit :**

**Lot 2a ✔ — l'affichage, livré le 09/10/2026.** Carte « Protection antivirus »
dans les informations système du rapport :

- Defender décrit d'après **sa propre lecture** (temps réel actif ou non, mode ;
  « en retrait » quand le mode contient *Passive*), jamais d'après le code non
  documenté du Centre de sécurité ;
- autres antivirus : actif / inactif, signatures à jour ou périmées, avec la
  mention qu'il s'agit de ce qu'ils déclarent au Centre de sécurité ;
- **inscription orpheline** nommée comme telle, avec le chemin disparu, et la
  phrase « ce logiciel ne protège pas la machine » ;
- rien lu → « état non lu », « inconnus » — jamais « aucun antivirus » ;
- `ProtectionCollector.ProgrammePresent` vérifie que le programme déclaré
  existe ; `AntivirusInscrit.EstDefender` reconnaît Defender à son chemin
  `windowsdefender://` ;
- six tests de plus dans `ProtectionTests`, dont les deux configurations
  réellement mesurées (24/09 et 09/10).

**Vérifié en réel le 09/10/2026** sur le poste de l'auteur, avec la version
compilée : la carte affiche « Windows Defender : protection en temps réel
active (mode Normal) » puis « Trend Micro Apex One Antivirus : inscription
orpheline », avec le chemin disparu. Aucune ligne d'échec de lecture dans les
limitations : les deux sources ont été lues.

**Lot 2b ✔ — les conclusions, livré le 09/10/2026.** `RulesEngine.AnalyzeProtection` :

| Conclusion | Gravité | Quand |
|---|---|---|
| `protection.orpheline` — « Antivirus mal désinstallé : … » | information | un antivirus tiers est déclaré au Centre de sécurité mais son programme n'existe plus |
| `protection.deux` — « N antivirus surveillent la machine en même temps » | avertissement, confiance moyenne | Defender en temps réel **et** un tiers actif dont le programme est **vérifié présent** (ou deux tiers ainsi) |
| `protection.aucune` — « Aucune protection antivirus en temps réel » | avertissement, confiance moyenne | Defender sans temps réel **et** aucun tiers actif qui ne soit pas prouvé absent |

- **Deux seuils volontairement différents** : pour dire « deux antivirus », le
  programme du tiers doit être prouvé présent ; pour dire « aucune protection »,
  il suffit qu'il ne soit pas prouvé absent. Quand le chemin n'est pas
  vérifiable, rien n'est dit dans un sens comme dans l'autre ;
- **confiance moyenne** pour les deux avertissements : l'état des antivirus
  tiers vient du code non documenté du Centre de sécurité ;
- rien n'est conclu sur l'ensemble si une des deux lectures a échoué ;
- l'inscription orpheline est une **information** : elle ne change pas le
  verdict. Sur le poste de l'auteur, c'est la seule conclusion qui apparaît ;
- huit tests (`ConclusionsProtectionTests`, dont un ajouté après l'essai réel), dont les deux configurations
  réellement mesurées : la machine du 24/09/2026 ne déclenche **rien** — ce qui
  aurait été la bonne réponse à la fausse piste de ce jour-là.

**Vérifié en réel le 09/10/2026, et un défaut trouvé.** Sur le poste de
l'auteur, la conclusion « Antivirus mal désinstallé : Trend Micro Apex One
Antivirus » apparaît bien, seule, en information ; le verdict n'en est pas
changé. Mais elle était suivie de « 🧰 Dans FaultTracePC bouton Outils, puis :
sfc /scannow, puis DISM » — l'indication attachée à la catégorie « Logiciel ».
Ces outils réparent les fichiers de Windows, ils ne retirent pas un antivirus.
**Corrigé le même jour** : les trois conclusions passent en catégorie neutre
(« Général »), qui n'annonce aucun outil et n'ajoute rien au script de
réparation — sans quoi un avertissement « deux antivirus » y aurait ajouté les
sections prévues pour une corruption système. Un test de plus.
**Correction vérifiée en réel le même soir** : la conclusion porte le badge
« Général » et plus aucune indication de boîte à outils. (Premier essai faussé :
la fenêtre de l'essai précédent était restée ouverte, `dotnet build` n'avait pas
pu remplacer `FaultTracePC.Core.dll` — erreur MSB3027 — et c'est l'ancienne
version qui avait été relancée. Fermer FaultTracePC avant de recompiler.)

**Le point 81 est terminé.**

### Point 82 — un verdict que ses propres mesures contredisent

Verdict rendu : « Cause la plus probable : **STOCKAGE** (disque/SSD, câblage ou
firmware) », confiance **élevée**.

Deux sections plus bas, le même rapport mesure le disque : **0** secteur
réalloué, **0** erreur CRC, **0 %** d'usure, 250 heures de fonctionnement,
40 °C, et un volume rempli à **7 %**. Un SSD quasi neuf, sans un seul défaut.

Le verdict vient des seuls codes d'arrêt (`0x154`, `0x7A`), sans jamais être
confronté à la mesure. C'est la quatrième occurrence en une semaine du même pli
d'écriture : **conclure plus loin que ce qui a été mesuré.**

**Ce qu'il faut :** quand une famille de codes d'arrêt désigne un organe et que
la mesure de cet organe ne montre rien, la confiance baisse et le rapport le
dit — « les codes pointent vers le stockage, mais le disque ne montre aucun
défaut mesurable ; chercher au-dessus du disque ». Ne pas se taire, ne pas
affirmer : nommer la contradiction.

**Une correction d'abord, à la relecture du rapport du 24/09/2026 le
10/10/2026.** La phrase « le verdict vient des seuls codes d'arrêt » était
**trop forte**. Le même rapport contenait une autre conclusion critique de
stockage : « Erreurs signalées par le contrôleur de stockage (10) », dix
événements `storahci 129` — des réinitialisations du disque demandées par le
contrôleur. La piste du stockage n'était donc pas sans appui mesuré. Ce qui
manquait, c'est de dire que le **disque lui-même** — ses secteurs, son usure —
ne montrait rien, et que la question restait ouverte entre le disque, sa
liaison et son contrôleur. C'est ce que fait le lot 1.

**Lot 1 ✔ — livré le 10/10/2026.**

- les conclusions tirées des seuls codes d'arrêt portent désormais un code
  stable (`bsod.0x…`), un par code d'arrêt — pour les reconnaître sans lire
  leur titre, qui est traduit ;
- `RulesEngine.ConfronterStockageALaMesure` : pour un code d'arrêt « stockage »,
  si le disque système est **mesuré et sain** (au moins un compteur de défauts
  réellement lu ; aucun secteur défectueux, aucune erreur de transfert, aucune
  alerte du disque, aucune réserve épuisée, état Windows ni « avertissement »
  ni « défaillant ») :
  - **aucune autre alerte de stockage** → confiance « faible », et le rapport dit
    « la mesure ne le confirme pas… ne pas remplacer le disque sur la seule foi
    de ces codes » ;
  - **d'autres alertes de stockage** (le cas du 24/09) → la confiance est
    gardée, le rapport dit que le disque ne montre rien dans ses compteurs et
    renvoie vers ces alertes pour départager disque, liaison et contrôleur ;
- **le verdict** reçoit la même nuance quand il conclut « STOCKAGE » ;
- rien n'est dit si le disque système n'est pas identifié ou si ses compteurs
  n'ont pas été lus : une mesure absente n'est pas une mesure saine ;
- le disque système est celui qui porte la lettre de `SystemDrive` ;
- six tests (`StockageContreMesureTests`).

**Lot 2 ✔ — la mémoire contre le diagnostic mémoire Windows, livré le 10/10/2026.**

**Un défaut trouvé d'abord, en vérifiant où Windows range ce résultat.** Le
diagnostic mémoire (mdsched) écrit dans le journal Système, source
`Microsoft-Windows-MemoryDiagnostics-Results` : **1101 et 1201** = aucune
erreur, **1102 et 1202** = erreurs matérielles, chaque passage écrivant les
deux événements de sa paire. Le logiciel collectait bien ces événements, mais
ne comptait que **1202** comme erreur : un **1102 était lu « aucune erreur »**.
Sur un passage en échec, il voyait donc à la fois une erreur et un résultat
sain. Corrigé (`EventLogCollector.DiagnosticMemoireEnErreur`) ; un identifiant
inconnu n'est plus interprété du tout. Sources consultées — aucune page
Microsoft trouvée, deux sources concordantes : tenforums.com (tutoriel 91178)
et flamingo.run (« windows-memory-diagnostic-results »).

**Ce que fait le lot**, pour un code d'arrêt « mémoire » (`RulesEngine.ConfronterMemoireAuDiagnostic`) :

- **diagnostic sans erreur sur la période** → confiance « faible », et le
  rapport dit que rien ne confirme une mémoire défectueuse, en rappelant que ce
  test ne voit pas tout (MemTest86, plusieurs passes, est plus sensible) ;
- **aucun diagnostic sur la période** → le rapport dit que la mémoire n'a pas
  été testée, sans toucher à la confiance — rien n'a été mesuré ;
- **diagnostic en erreur** → rien à ajouter : la conclusion « RAM défectueuse
  confirmée » le dit déjà ;
- la conclusion existante « Suspicion de RAM défectueuse » passe aussi en
  confiance « faible » quand le diagnostic n'a rien trouvé (elle le disait déjà
  dans son texte, sans en tirer la conséquence) ;
- **le verdict « MÉMOIRE RAM »** reçoit la nuance correspondante : diagnostic
  sans erreur et sa date, ou « la mémoire n'a pas été testée sur la période ».
- onze cas de test (`MemoireContreDiagnosticTests`).

Sur la machine du 24/09/2026, aucun diagnostic mémoire n'avait été lancé : le
rapport y aurait ajouté « la mémoire n'a pas été testée ».

**Le point 82 est terminé le 10/10/2026** : stockage et mémoire, les deux
familles de codes rencontrées le 24/09/2026. D'autres familles (pilote
graphique, matériel) pourront suivre le même principe si un cas réel le
demande.

### Point 83 — sept plantages, deux amas, aucun regroupement

Les plantages n'étaient pas répartis dans le temps :

| Amas | Plantages | Écart |
|---|---|---|
| juillet | 3 (deux `0x1A`, un `0x154`) | — |
| — | — | **74 jours sans rien** |
| septembre | 4 (trois `0x154`, un `0x7A`) | — |

Et les **10 réinitialisations du contrôleur de stockage** tiennent toutes dans
la même fenêtre de 48 heures que le second amas. Pas une seule avant.

Le rapport liste les sept plantages dans un tableau chronologique et s'arrête
là. « Sept plantages en deux amas séparés de 74 jours » est une phrase qu'il a
de quoi écrire et qu'il n'écrit pas — et c'est la première question qu'un
technicien pose : **qu'est-ce qui a changé ce jour-là ?**

**Lot 1 ✔ — les séries, livré le 10/10/2026** (`RulesEngine.AnalyzeSeriesDePlantages`).

- les plantages sont triés par date et coupés en **séries** là où deux
  plantages successifs sont séparés de **14 jours ou plus** — un **choix**, pas
  une mesure, à revoir sur des cas réels ;
- à partir de **trois plantages et deux séries**, une conclusion en
  **information** (elle ne change pas le verdict) : « 7 plantages en 2 séries,
  jusqu'à 74 jours sans rien entre deux », le détail série par série (dates,
  codes d'arrêt et leur nombre, écart entre séries), et la question à poser
  avec sa date : « ils reprennent le 21/09/2026 — chercher ce qui a changé juste
  avant » ;
- cinq tests (`SeriesDePlantagesTests`), dont le profil du 24/09/2026.

**Erreur corrigée le même jour.** La première version de ce test disait les
jours de juillet « reconstitués, seul le 09/07 figurant dans le rapport ». C'était
faux : le tableau des écrans bleus du rapport donne les sept plantages, date,
heure et code — mal relu. La série de septembre y était aussi placée à partir du
21/09 au lieu du **22/09** ; l'exemple donné en conversation (« ils reprennent le
21/09/2026 ») était donc faux d'un jour. Le test reprend désormais les valeurs
réelles : 06/07 18:49 (`0x154`), 06/07 22:45 (`0x1A`), 09/07 22:07 (`0x1A`) ;
22/09 20:35 (`0x7A`), 22/09 20:57, 23/09 10:34, 24/09 07:49 (`0x154`). L'écart
de 74 jours, lui, était juste.

**Lot 2 — à décider** : rapprocher des séries les autres événements de la même
fenêtre (les 10 réinitialisations du contrôleur, toutes dans les 48 heures du
second amas), et ce qui a changé juste avant — c'est le point 84 (dates de pose
des pilotes) et le point 85 (logiciels installés).

### Point 84 — les dates de pose des pilotes ne servent à rien

Le rapport donne la date de chaque pilote tiers et marque « ancien » au-delà de
quatre ans. C'est tout ce qu'il en fait.

Or **quatorze pilotes du même éditeur portaient la date du premier jour de
l'amas de septembre** — un jeu de pilotes posé, et la machine qui plante le soir
même. Un seul pilote du même éditeur gardait une date ancienne, ce qui écarte
une réécriture de masse par Windows.

**Ce qu'il faut :** rapprocher la date de pose des pilotes du début d'un amas de
plantages. À énoncer comme une **piste**, jamais comme une preuve : une date de
fichier est une date de pose, pas une causalité.

**Précision du 10/10/2026 sur cette dernière phrase.** « Une date de fichier est
une date de pose » est trop affirmatif : la date relevée est celle de la
dernière modification du fichier `.sys`. Elle correspond le plus souvent à
l'installation ou à la mise à jour, mais peut aussi être celle de sa
fabrication. Le rapport le dit.

**Lot 1 ✔ — livré le 10/10/2026** (`RulesEngine.AnalyzePilotesAuDebutDesSeries`).

- pour chaque série d'**au moins deux** plantages (point 83), les pilotes
  **tiers** dont le fichier est daté du jour du premier plantage ou des **deux
  jours précédents** — fenêtre choisie, pas mesurée ; on compare des dates, pas
  des heures, l'inventaire ne gardant que le jour ;
- regroupés par éditeur, avec la liste des fichiers (six au plus, puis « et N
  autre(s) ») et les pilotes du même éditeur qui gardent une date différente ;
- **avertissement en confiance « faible »** et **catégorie neutre** : c'est une
  piste, aucun outil de réparation n'est proposé sur cette base. La
  recommandation dit « piste à vérifier, pas une preuve » et donne le moyen de
  la confirmer : désinstaller ou revenir à la version précédente, et voir si
  les plantages cessent ;
- cinq tests (`PilotesDebutSerieTests`), avec les données réelles du 24/09/2026 :
  la conclusion y donne « Pilotes posés juste avant le début des plantages :
  Gen Digital Inc. (14) », série commencée le 22/09/2026 à 20:35, et signale
  `aswElam.sys` resté au 07/10/2025.

### Point 85 — les logiciels installés n'apparaissent pas

Question posée par celui qui tenait la machine : « ai-je bien fini de
désinstaller l'ancien antivirus ? » **Le rapport ne peut pas y répondre.** Il
n'a pas de section « logiciels installés ».

Ce qu'il permet de dire — aucun pilote chargé, aucun processus, aucun événement
au nom de cet éditeur — est déjà utile, et c'est la réponse qui a été donnée.
Ce qu'il ne permet pas de voir : des fichiers restés sur le disque, des services
orphelins, des pilotes-filtres désenregistrés mais présents.

**Vérifié après coup sur la machine** : trois dossiers de l'ancien antivirus
restaient sur le disque — dans `Program Files` et deux dans `ProgramData`, dont
celui de son agent de gestion. La désinstallation n'était donc pas terminée, et
rien dans le rapport ne permettait de le voir.

**Ce qui a réellement répondu à la question**, vérifié ensuite en administrateur :

| Contrôle | Résultat |
|---|---|
| `fltmc filters` — les pilotes qui s'intercalent entre Windows et le disque | quatorze filtres, **tous Microsoft ou du nouvel antivirus** ; aucun de l'ancien |
| services dont le nom affiché cite l'ancien éditeur | **aucun** |
| fichiers `.sys` dans les dossiers restants | aucun trouvé |
| contenu des trois dossiers restants | deux **vides**, un contenant **un seul élément**, lui-même un sous-dossier vide — mesuré au second essai : la première commande, qui masquait les erreurs, n'avait rien affiché du tout, ce qui ne distinguait pas « vide » de « accès refusé » |

Rien de l'ancien antivirus ne tournait plus : il ne restait que des dossiers sur
le disque. La désinstallation était **fonctionnellement** terminée, pas
proprement terminée.

**`fltmc filters` mérite une place dans le rapport.** C'est une lecture
unique, rapide, et le logiciel tourne déjà en administrateur. Un pilote-filtre
orphelin d'un antivirus mal désinstallé est une cause classique de lenteur et
d'écrans bleus liés au stockage — et c'est exactement ce qu'il fallait pouvoir
écarter ici. La pile des filtres, avec leur altitude et leur éditeur, répond à
la question « qu'est-ce qui se glisse entre Windows et le disque ? » mieux que
n'importe quelle liste de programmes.

La liste des programmes installés est **déjà collectée** — elle sert au contrôle
« ce logiciel est-il toujours installé ? » de la 1.6.0. Elle n'est simplement
pas affichée.

**Décidé le 10/10/2026** (choix de l'auteur entre deux options) : le rapport
n'affiche **dans ses conclusions que ce qui sert au diagnostic**, et la **liste
complète, repliée**, en bas du rapport pour qui veut la consulter. L'option
écartée — toute la liste dans les détails techniques — noyait une centaine de
lignes sans rapport avec la panne.

**Lot 1 ✔ — livré le 10/10/2026.**

- `RulesEngine.AnalyzeLogicielsAuDebutDesSeries` : les logiciels dont la date
  d'installation déclarée tombe le jour du premier plantage d'une série ou dans
  les deux jours précédents — même principe et même fenêtre que les pilotes
  (point 84). Avertissement en confiance faible, catégorie neutre, « piste à
  vérifier, pas une preuve » ;
- la date est celle que le logiciel déclare dans le registre (`InstallDate`) :
  certains n'en déclarent aucune, et une mise à jour ne la change pas toujours —
  le rapport le dit ;
- section « Logiciels installés », **repliée**, plus récents d'abord
  (`HtmlReportGenerator.SectionLogicielsInstalles`) ;
- quatre tests (`LogicielsInstallesTests`) ; les logiciels y sont des données de
  test, la liste de la machine du 24/09/2026 n'apparaissant pas dans son rapport.

**Vérifié en réel le 10/10/2026** sur le poste de l'auteur : section repliée
« Afficher les 71 logiciels installés », plus récents d'abord. Aucun plantage
sur ce poste, donc aucune conclusion « installé juste avant » : attendu.

**Lot 2 — les restes d'un logiciel désinstallé, limité le 10/10/2026 à ce qui se
mesure.** Décidé avec l'auteur : les **dossiers restés sur le disque** sont
écartés — les rattacher à un logiciel disparu demanderait de deviner d'après
leur nom, avec trop de fausses alertes possibles. Restent deux mesures, livrées
en deux petits lots.

**Lot 2a ✔ — services et pilotes inscrits sans programme, livré le 10/10/2026.**

- `ServiceCollector` lit tous les services (`Win32_Service`), isole le chemin du
  programme dans leur ligne de commande (entre guillemets, sinon jusqu'à
  `.exe` / `.sys` — un chemin sans guillemets peut contenir des espaces) et
  vérifie que le fichier existe ; un chemin illisible n'est pas conclu ;
- `DriverCollector` note désormais si le fichier `.sys` inscrit existe
  (`DriverInfo.FichierPresent`) — c'est l'**angle mort A du point 89** : un
  pilote dont le fichier a disparu était collecté puis jeté sans un mot ;
- conclusion en **information**, catégorie neutre : « N service(s) ou pilote(s)
  inscrit(s) dont le programme n'existe plus », avec nom, mode de démarrage,
  état et chemin ; recommandation de passer par l'outil de l'éditeur, et
  **garde-fou** : ne pas effacer une inscription à la main sans savoir à quoi
  elle sert — retirer un pilote de démarrage peut empêcher Windows de démarrer ;
- huit cas de test (`InscriptionsOrphelinesTests`).

Mesure de référence déjà faite le 09/10/2026 sur le poste de l'auteur (point 89) :
**zéro** pilote inscrit dont le fichier manque. Pour les services, pas encore de
référence : le premier rapport le dira — on y attend au moins le service
d'Apex One si son programme a disparu.

**Vérifié en réel le 10/10/2026** sur le poste de l'auteur : **une seule**
inscription signalée, « Apex One NT WSC Service » (TmWSCSvc), démarrage
**automatique**, arrêté, programme `C:\Program Files (x86)\Trend Micro\Security
Agent\TmWSCSvc.exe` disparu. Aucun autre service ni pilote signalé : pas de fausse
alerte sur ce poste.

**Et une incohérence trouvée dans le même rapport, corrigée le même jour.** La
carte « Échecs de services Windows répétés » citait TmWSCSvc (7 échecs de
démarrage) et concluait : « le point à vérifier est donc l'existence du
fichier » — alors que la nouvelle carte, trois lignes plus haut, venait de
l'établir. Elle dit désormais ce qui a été **mesuré** : « Vérifié : le programme
de TmWSCSvc n'existe plus », ou, si le programme est là, « ce n'est pas une
inscription restée derrière une désinstallation » ; l'ancienne phrase ne reste
que si les services n'ont pas pu être lus. Deux tests de plus.

**Lot 2b ✔ — la pile des pilotes-filtres, livré le 10/10/2026.**

- `FiltreCollector` lance `fltmc filters` (droits administrateur, déjà acquis)
  et lit les lignes qui suivent le **trait de tirets** — jamais un mot d'en-tête,
  ces en-têtes étant traduits selon la langue de Windows. Sans trait (droits
  insuffisants, message d'erreur), la pile est « non lue », jamais « vide » ;
- carte « Pilotes-filtres (entre Windows et les fichiers) » dans les
  informations système : nom, altitude, éditeur (pris dans l'inventaire des
  pilotes). **En gras** : les filtres d'un autre éditeur que Microsoft, ou dont
  l'éditeur n'a pas pu être lu — on ne présume pas sain ce qu'on n'a pas lu ;
- quatre tests (`FiltresDisqueTests`).

**Vérifié en réel le 10/10/2026** sur le poste de l'auteur : sa sortie de
`fltmc filters` (Windows en français) et la carte de son rapport donnent la
**même liste** — quatorze filtres, mêmes altitudes, tous Microsoft, aucun en
gras. Cette sortie réelle remplace dans les tests celle, reconstituée, de la
première version. Deux détails qu'elle a appris : l'en-tête français
« Nom. d’instn. » porte une apostrophe typographique, et une altitude peut avoir
une décimale (`385250.5`) — tous deux sans effet sur la lecture.

**Le point 85 est terminé** (lot 1, lots 2a et 2b).

### Point 86 — la boîte noire sans charge processeur

Sur cette machine, **tous** les relevés de la boîte noire portent « — » dans la
colonne CPU %, alors que la température du GPU, la mémoire et la mémoire
virtuelle sont bien enregistrées. La température du processeur manque aussi —
ce qui est fréquent et documenté, beaucoup de processeurs portables ne
l'exposent pas. **La charge processeur, elle, ne devrait jamais manquer.**

> **Ajout du 08/11/2026** : l'explication « beaucoup de processeurs portables ne
> l'exposent pas » est **démentie sur le poste de l'auteur** : la température du
> processeur y manquait parce que le pilote PawnIO n'était pas installé ; une fois
> installé, elle est lue. Voir le point 120 (essai du 08/11/2026).

Or le motif de la visite était « le PC est très lent ». C'est précisément la
mesure qui aurait servi, et c'est la seule absente.

**Cause non établie.** Ce n'est pas la langue du système : sur les postes du
parc, en français aussi, la colonne est remplie. À instrumenter avant toute
hypothèse : journaliser la raison pour laquelle la mesure échoue, plutôt que
d'afficher un tiret qui ressemble à « rien à signaler ».

**Ce qui est lu, vérifié dans le code le 10/10/2026.** Le service prend la
charge processeur dans la bibliothèque de capteurs LibreHardwareMonitor, sur
la sonde de charge dont le nom contient « Total ». Si la bibliothèque ne
s'ouvre pas, ne voit pas le processeur, ou si le processeur n'a pas cette
sonde, la valeur reste vide — sans que rien ne dise laquelle de ces trois
situations s'est produite. Sur la machine du 24/09/2026, la température du GPU
était lue : la bibliothèque s'était donc ouverte. Les deux autres causes
restent possibles ; aucune n'est établie.

**Lot 1 ✔ — instrumenter, livré le 10/10/2026.** Aucune hypothèse n'est
corrigée « au cas où » :

- `SensorReader` (service) note à l'ouverture ce que la bibliothèque a vu —
  erreur d'ouverture, ou chaque processeur avec ses sondes de charge, ou, si
  aucun processeur n'est vu, les autres matériels — et le service l'écrit dans
  la ligne de **début de session** du journal (`diag`) ; les capteurs sont donc
  ouverts juste avant cette ligne, et non plus juste après ;
- le texte est construit par `Analysis.DiagnosticCapteurs` (dans Core, pour être
  testé) ;
- `FlightJournalCollector` garde le diagnostic du dernier démarrage ;
- le rapport, sous chaque tableau « Dernières secondes avant l'incident » où
  **aucun** relevé n'a de charge : « Charge processeur non mesurée : un tiret
  n'est pas un zéro », suivi de ce que le service a vu — ou, pour un journal
  écrit avant la 1.8.0, « la raison n'a pas été enregistrée » ;
- sept tests (`DiagnosticCapteursTests`).

**CI rouge à la première livraison, corrigé le même jour.** Un test sur 812 en
échec : le garde-fou de traduction (`Aucun_texte_francais_hors_de_Lang_T`). Le
séparateur `" ; "` — espace avant le point-virgule, typographie française —
était écrit en dur dans `DiagnosticCapteurs`, hors de `Lang.T`. Il passe par
`Lang.T(" ; ", "; ")`. Cause déduite du code (le journal de la CI ne nommait
pas le test) : la règle du garde-fou désigne exactement ce littéral, et c'est
le seul de la livraison qui y tombe.

**Première installation réelle, 10/10/2026** (MSI 1.8.0 par-dessus la 1.7.1, poste
de l'auteur) : le service a redémarré et a bien écrit la ligne de début de
session avec son diagnostic — processeur AMD Ryzen 7 7735U, seize sondes « CPU
Core #n », **« CPU Total »** et « CPU Core Max ». Sur ce poste la sonde lue existe :
c'est cohérent avec une charge mesurée. **Mais le diagnostic était écrit en
anglais**, sur un Windows en français : le service tourne sous le compte SYSTEM,
dont la langue n'est pas celle de l'utilisateur (même cause qu'au point sur la
langue du service, voir plus haut). Un rapport en français l'aurait cité tel quel.
**Corrigé le même jour** : le service écrit des faits bruts, sans langue
(`v1|cpu=…|charge=…`, `DiagnosticCapteurs.Encoder`), et le rapport les met en
phrases dans sa propre langue (`DiagnosticCapteurs.Lire`) ; un texte qui n'a pas
cette forme est rendu tel quel. Trois tests de plus. Le MSI est à reconstruire.

**Vérifié après reconstruction et réinstallation, même jour** : la ligne de début
de session porte désormais `"diag":"v1|cpu=AMD Ryzen 7 7735U with Radeon
Graphics|charge=CPU Core #1,…,CPU Core #16,CPU Total,CPU Core Max"` — des faits
bruts, plus aucune phrase anglaise.

**Lot 2 — à décider sur pièce** : la prochaine machine concernée, avec un
service 1.8.0, dira laquelle des trois situations est en cause. Une piste
indépendante de la bibliothèque existe — Windows calcule lui-même la charge
processeur — mais elle ne sera retenue qu'une fois la cause connue.

### Point 87 — une recommandation sur un réglage jamais lu

La carte `volmgr 161` du rapport recommandait : « activer les petits vidages
mémoire […] et laisser le fichier d'échange géré automatiquement par Windows ».
La recommandation a été reprise telle quelle en conversation — « corriger les
réglages de vidage ».

**Vérifié sur la machine** : le réglage était **« Vidage mémoire automatique »**,
fichier `%SystemRoot%\MEMORY.DMP`, remplacement des fichiers existants coché.
C'est **la configuration d'origine de Windows** depuis Windows 8, et personne
n'y avait touché. Ce mode écrit l'équivalent d'un vidage noyau **et** des
petits vidages : le rapport en avait d'ailleurs trouvé les deux sortes sur le
disque.

Le logiciel a donc déduit un réglage défaillant d'un **événement**, sans jamais
**lire le réglage**. Et « activer les petits vidages » laissait entendre qu'ils
ne l'étaient pas, alors qu'ils l'étaient.

Ce que disaient réellement les faits : cinq plantages sur sept ont laissé un
fichier ; les deux qui n'en ont pas laissé sont tous deux dans l'amas de
septembre, pendant les réinitialisations du contrôleur de stockage. Une
explication plausible — non démontrée — est que l'écriture du vidage a échoué
parce que le chemin vers le disque était lui-même perturbé au moment du
plantage. Ce n'est pas un réglage à corriger.

**Ce qu'il faut :**

- lire `HKLM\SYSTEM\CurrentControlSet\Control\CrashControl` (`CrashDumpEnabled`)
  et l'état « géré par le système » du fichier d'échange, et les **afficher** ;
- ne recommander un changement que si le réglage lu s'écarte de celui d'origine ;
- quand des vidages manquent alors que le réglage est bon, le dire comme tel :
  « le réglage est correct ; les plantages sans fichier sont à rapprocher de ce
  qui se passait sur le stockage à ce moment-là ».

Cinquième occurrence en une semaine du même pli : **conclure plus loin que ce
qui a été mesuré** — et la troisième fois qu'il est commis aussi par celui qui
relit, en reprenant la conclusion du logiciel sans la vérifier.

**Livré le 10/10/2026.**

- **lecture** (`SystemInfoCollector`) : `CrashDumpEnabled` et `FilterPages` dans
  `HKLM\SYSTEM\CurrentControlSet\Control\CrashControl`, et
  `AutomaticManagedPagefile` (`Win32_ComputerSystem`). Valeurs selon la
  documentation Microsoft « Overview of memory dump file options for Windows » :
  0 aucun, 1 complet (actif avec `FilterPages` = 1), 2 noyau, 3 petit, 7
  automatique. Non lu = null, jamais confondu avec « absent » ;
- **affichage** : carte « Fichiers de plantage » dans les informations système
  (réglage lu, et gestion du fichier d'échange) — `ReglageVidage.Nom` ;
- **la carte `volmgr` ne recommande plus rien sans avoir lu** :
  - réglage sur « aucun » → c'est la cause, remettre « Vidage mémoire automatique » ;
  - fichier d'échange réglé à la main → le laisser gérer par Windows ;
  - **réglages d'origine** (le cas du 24/09) → « ce n'est pas un réglage à
    corriger », l'échec est à rapprocher de ce qui se passait au moment du
    plantage, en particulier sur le stockage ; recommandation « ne pas modifier
    ces réglages » ;
  - réglages non lus → rien n'est affirmé, on dit de vérifier ;
  - la phrase « la destination du vidage manque ou est trop petite », affirmée
    sans mesure, est retirée ;
- **catégorie neutre** : en « Logiciel », la carte recevait l'indication
  « sfc /scannow, puis DISM » et ajoutait au script de réparation des sections
  sans rapport — le même défaut qu'au point 81 ;
- onze cas de test (`ReglageVidageTests`), dont la configuration du 24/09/2026.

**Vérifié en réel le 10/10/2026** sur le poste de l'auteur : la carte affiche
« Réglage : vidage mémoire automatique (réglage d'origine de Windows) » et
« Fichier d'échange : géré par Windows ». Pas d'événement `volmgr` sur ce poste :
la carte d'échec d'écriture n'y apparaît pas, ce qui est attendu.

### L'issue, pour la machine

Le jour même, après la fin de la désinstallation de l'ancien antivirus et sans
autre intervention, **la machine est redevenue sensiblement plus rapide** —
constat de celui qui la tenait. Cela conforte l'hypothèse que les plantages de
septembre et la lenteur venaient de la cohabitation des deux antivirus pendant
deux jours ; cela ne la prouve pas. La confirmation sera l'absence de nouvel
écran bleu dans les jours qui suivent.

L'amas de juillet, lui, **reste inexpliqué** : il est antérieur à l'arrivée du
nouvel antivirus, et hors de la fenêtre de 30 jours qu'avait lue le rapport.

À retenir pour le logiciel : **le rapport a désigné le stockage, la cause était
au-dessus du disque**, et rien de ce qu'il avait collecté ne l'en aurait empêché
s'il avait rapproché ses propres sections. C'est tout l'objet des points 80 à 87.

### Ce que ce rapport apprend au projet

**Quatre des huit points ne demandent aucune collecte nouvelle** (82 à 85). Tout
est déjà lu, rangé, disponible. Le 80 est une correction de lancement, le 81 et
le 87 des lectures nouvelles mais légères, et le 86 demande d'abord de comprendre
pourquoi une mesure échoue en silence. Ce qui manque est du **raisonnement**, pas de la donnée —
rapprocher deux sections qui ne se parlent pas. C'est une bonne nouvelle : le
coût est faible et le gain immédiat.

**Et une leçon de méthode.** Jusqu'ici les rapports étaient relus sur des
machines dont l'auteur savait tout : il complétait mentalement ce que le rapport
ne disait pas, sans s'en apercevoir. Sur une machine inconnue, confiée par
quelqu'un qui ne sait pas raconter ce qui s'est passé, **le rapport est tout ce
qu'on a** — et c'est là que ses silences se voient.

C'est le meilleur banc d'essai que ce logiciel ait rencontré. Il faudrait en
chercher d'autres.

---

## Rapport du parc du 12/10/2026 — ce qu'il a montré (points 95 à 99)

Rapport du parc généré par la console 1.8.0, 10 postes, 9 joignables. Relu à
la demande de l'auteur pour voir ce qui pourrait être amélioré en mode parc.
Noms de postes remplacés ici par leur rôle.

**Point 95 — défaut : le conseil peut dire de revenir en arrière.** Vérifié
dans `ParkComparator.Analyze` : la version « majoritaire » est simplement la
plus fréquente, et tous les autres postes sont dits « en retard ». Sur ce
rapport, le poste de l'auteur porte les pilotes de Windows les **plus récents**
(`10.0.26100.9549` contre `10.0.26100.9278` sur les deux autres) : il est
pourtant désigné « en retard », et le conseil revient à lui faire installer une
version plus ancienne. Quand chaque version n'existe que sur un poste (trois
versions, trois postes), la « majoritaire » est tirée au hasard de l'ordre, et
la phrase « une version majoritaire et quelques retardataires » est fausse.
À corriger : comparer les numéros de version, désigner les postes en retard
**par rapport à la plus récente**, et ne pas parler de majorité quand il n'y
en a pas.

**Point 96 — bruit : 88 cartes « divergence de version », dont 80 pour un seul
poste.** Ce sont des pilotes livrés avec Windows (signature `WinBuild`) : ils
changent tous ensemble à chaque mise à jour cumulative. Un poste qui a un mois
de mises à jour d'avance produit donc une carte par fichier. Même chose pour
les pilotes de Microsoft Defender (`WdFilter`, `WdBoot`, `WdNisDrv`, `KslD`),
mis à jour avec sa plateforme. Le fait utile tient en une carte : « tel poste
n'a pas le même niveau de mise à jour de Windows que les autres ». Proposé :
regrouper les pilotes de Windows en une carte « niveau de mise à jour », ceux
de Defender en une carte « plateforme Defender », et ne garder une carte par
fichier que pour les pilotes de constructeurs.

**Point 97 — le rapport ne dit pas quels postes il a comparés.** La
comparaison ne porte que sur les postes qui ont déjà un diagnostic complet
(résumé `/api/summary`) : ici **3 postes sur 10**. Les 6 autres postes
joignables, jamais analysés, sortent de la comparaison sans être nommés ; les
postes écartés parce que leur résumé vient d'une version plus ancienne ne sont
signalés que dans la barre d'état de la console, pas dans le rapport. « 2
poste(s) sur 3 » se lit alors comme « 2 postes sur 3 du parc ». À ajouter dans
le rapport : la liste des postes comparés, celle des postes non comparés avec
la raison, et le conseil de lancer un diagnostic à distance sur ces derniers.

**Point 98 — toute erreur WHEA est une « alerte critique ».** Vérifié dans
`AlertEngine.EvaluateEvent` : tout événement du fournisseur `WHEA-Logger`
donne une alerte `crit`, que l'erreur ait été **corrigée** par le matériel ou
qu'elle soit **fatale**. Le texte de l'alerte le reconnaît lui-même (« une
erreur corrigée ou fatale »). Et l'alerte archivée ne garde **ni le numéro
d'événement ni son niveau** (`ex` vide) : on ne peut plus savoir après coup ce
qui s'est passé. Sur ce rapport, trois postes sont en « alerte critique » pour
cette seule raison (35, 18 et 1 alertes archivées). Proposé : garder le numéro
et le niveau de l'événement dans l'alerte, et graduer par le **niveau** que
Windows donne lui-même à l'événement (avertissement → « à surveiller »,
erreur ou critique → « critique ») plutôt que par une table de numéros.
**À vérifier d'abord sur un des postes concernés** : quels numéros et quels
niveaux d'événements WHEA il porte réellement.

**Point 96 — livré le 19/10/2026** (go de l'auteur le même jour), à partir du
rapport du parc du 19/10/2026 10:15 : 175 cartes « divergence », dont 145 de
pilotes livrés avec Windows, 4 de Defender, 3 de composants de sécurité Microsoft
aux versions mêlées, 23 de constructeurs. `ParkComparator.Famille` classe chaque
fichier d'après ce que ses versions disent : mention `(WinBuild.` → Windows ; nom
en `Wd` et versions toutes en `4.18.` → Defender ; le reste → constructeur. Les
familles Windows et Defender donnent UNE carte chacune (à partir de deux fichiers ;
un fichier seul garde sa carte), qui nomme les postes en retard avec, pour chacun,
le nombre de fichiers en retard, et cite cinq fichiers en exemple. Les pilotes de
constructeurs gardent une carte par fichier. Effet attendu sur le cas réel : de
175 cartes à environ 25. Tests : `ParcRegroupementTests` (7 cas).

**Point 99 — plan validé le 19/10/2026 (« go pour 99a et 99b »).** 99a : une
carte de parc à partir du nombre d'événements WHEA déjà présent dans le résumé
(vérifié dans le code de la 1.8.1 : `WheaEvents` y est), donc valable tout de
suite pour tout le parc. 99b : ajouter au résumé le modèle du poste et le
composant WHEA désigné (lien PCI Express et adresse), champs AJOUTÉS sans changer
le numéro de format — une console plus ancienne les ignore, un poste plus ancien
ne les envoie pas ; visibles une fois les postes en 1.9.0.

**Lot 99a — livré le 19/10/2026.** `ParkComparator.Analyze`, section « 5 bis » :
dès que deux postes comparés ont au moins un événement WHEA sur leur période,
une carte « Erreurs matérielles (WHEA) sur N postes sur M » (« à surveiller »),
qui les nomme du plus touché au moins touché avec leur nombre, et conseille de
comparer modèle et version du BIOS, puis de tester une mise à jour sur UN poste en
mesurant les erreurs par jour avant et après. Limite connue : le résumé compte
tous les événements du fournisseur WHEA-Logger, sans distinguer corrigé et fatal
— d'où la gravité « à surveiller » ; 99b permettra de la préciser. Tests :
`ParcMemeAlerteTests` (2).

**Lot 99b — livré le 19/10/2026.** Quatre champs AJOUTÉS au résumé
(`ScanSummary`), `FormatActuel` inchangé (2) : `Modele` (fabricant et modèle
déclarés par le BIOS), `VersionBios`, `WheaFatales` (événements WHEA-Logger 18),
`WheaComposants` (composant et adresse des événements WHEA, cinq au plus, du
plus fréquent au moins fréquent). La carte « Erreurs matérielles (WHEA) » devient
critique dès qu'une erreur est fatale, indique « dont N fatale(s) » par poste, et
dit ce que les postes ont en commun (`PointsCommunsWhea`) : même modèle ou non,
même version de BIOS ou combien, et le composant mis en cause sur TOUS. Elle ne
conclut que sur les postes qui transmettent ces informations, et le dit quand une
partie du parc ne les envoie pas encore (postes antérieurs à la 1.9.0). Tests :
`ParcMemeAlerteTests` (4 de plus, 6 au total).

**Point 99 — même alerte sur plusieurs postes : le comparateur ne la rapproche
pas.** Le comparateur croise les pilotes et les codes d'arrêt, pas les alertes
de la surveillance. Les trois postes en alerte WHEA appartiennent à la même
série de machines (même convention de nom, même année) : c'est exactement le
genre de fait qu'un diagnostic individuel ne voit pas. Le rapport du parc
n'affiche pas non plus le modèle des machines, ce qui empêche de dire si elles
sont identiques. Proposé : une carte « même alerte sur N postes », avec le
modèle de chaque poste quand il est connu.

**Également relevé, déjà noté** : colonne « T° CPU » vide partout (point 91).

**Mesure sur un des trois postes, 12/10/2026** (commande lancée par l'auteur,
50 derniers événements WHEA du journal Système) : **50 événements, tous
d'identifiant 17, tous de niveau « Avertissement »** — des erreurs que le
matériel a corrigées lui-même, aucune fatale. L'« alerte critique » de ce poste
était donc exagérée. C'est aussi une **incohérence interne** : les points 48 et
49 (1.6.0) ont déjà appris au **rapport** de diagnostic à ne pas classer en
critique des erreurs WHEA corrigées ; la **surveillance temps réel** du service,
elle, n'en a pas tenu compte. Point 98 placé en 1.8.1 pour cette raison.

**Répartition décidée le 12/10/2026** (accord de l'auteur sur tous les points,
ordre laissé au choix) :

- **1.8.1** — 95, puis 98, puis 97, puis 92 et 90. Ce sont des correctifs : un
  conseil faux, une alarme exagérée, une information qui manque.
- **1.9.0** — 96 et 99, avec 79, 93 et 94. Ce sont des ajouts au comparateur.

**Lot 1 — point 95, livré le 12/10/2026.** `ParkComparator.Divergence` remplace
le calcul en ligne : si tous les numéros de version se comparent
(`ParkComparator.NumeroDeVersion`, qui lit le numéro en tête de chaîne, de deux
à quatre parties), les postes nommés sont ceux qui n'ont pas la **plus
récente**, et le conseil est de les mettre à jour vers elle ; la comparaison est
numérique (`6.0.10016.1` est plus récente que `6.0.9496.1`). Si un numéro ne se
lit pas, personne n'est désigné en retard : la carte donne la répartition et
conseille de vérifier chez l'éditeur. La phrase « une version majoritaire et
quelques retardataires » disparaît. Dix tests (`ParcDivergenceTests`, dont le
cas réel du 12/10/2026).

**Lot 2 — point 98, livré le 12/10/2026.**

- `AlertCatalog.NiveauWhea` (Core, pour être testé) : la gravité d'une alerte
  WHEA suit le niveau que Windows a donné à l'événement — avertissement ou
  information → « à surveiller » ; erreur, critique ou niveau inconnu →
  « critique », comme avant.
- `AlertEngine.EvaluateEvent` (service) reçoit le numéro et le niveau de
  l'événement (`FlightRecorderService` les lui passe) ; le numéro est gardé
  dans la valeur de l'alerte (`va`). L'anti-répétition est tenue **par niveau** :
  une erreur corrigée ne fait plus taire une erreur grave qui la suivrait dans
  le délai.
- `AlertCatalog.Localize` : une erreur corrigée s'intitule « Erreur matérielle
  corrigée (WHEA, événement 17) », sans « défaillance » ni « par le processeur »,
  et conseille de lancer un diagnostic du poste, qui nomme le lien en cause
  (points 48 et 49). Une erreur grave s'intitule « Erreur matérielle grave
  signalée (WHEA, événement N) » et garde l'ancien conseil. Une alerte écrite
  avant la 1.8.1 (sans numéro) garde son texte d'origine.
- `RulesEngine` : la carte « Alerte préventive répétée » prend son texte dans
  l'alerte la plus grave, et non plus dans la plus récente — sans quoi une
  carte critique pourrait s'intituler « erreur corrigée ».
- Neuf tests (`AlerteWheaTests`).

**Limite connue** : les alertes déjà archivées par la console avant la 1.8.1
restent « critiques » — elles ne portent ni numéro ni niveau, rien ne permet de
les reclasser après coup. Elles sortent du compte des 90 jours en vieillissant.

**Lot 3 — point 97, livré le 12/10/2026.**

**Défaut trouvé en préparant ce lot, vérifié dans le code.** Un poste jamais
analysé répond à `/api/summary` par `{"available":false,…}`. La console lisait
cette réponse comme un résumé : format 0, donc refusé, donc compté parmi les
postes « écartés : résumé produit par une version antérieure ». Sur le parc du
12/10/2026, c'est probablement le cas des six postes joignables non comparés —
la barre d'état leur aurait alors attribué une raison fausse.

- `ParkComparator.LireReponse` (Core) classe la réponse : résumé lisible, poste
  **jamais analysé**, format incompatible, ou réponse illisible.
- `ParkComparator.MotifAbsence` : jamais analysé, format incompatible,
  illisible, demande refusée, injoignable, secret maître absent ;
  `TexteMotif` le dit avec ce qu'il faut faire (« jamais analysé — lancer un
  diagnostic à distance »).
- `ParkAnalysis.Compares` (rempli par `Analyze`) et `ParkAnalysis.NonCompares`
  (rempli par la console, `ParkWindow.BtnParkReport_Click`, qui note la raison
  de chaque poste resté dehors au lieu de l'ignorer).
- `ParkComparator.Perimetre` : la phrase affichée dans le rapport du parc, juste
  sous le verdict de la comparaison — « Comparaison faite sur 3 poste(s) sur
  10 : … Non comparés (7) : … », et le rappel que les chiffres « N poste(s) sur
  M » ne comptent que les postes comparés.
- Le compteur de la barre d'état « version antérieure » ne compte plus que les
  vrais formats incompatibles ; sa phrase n'a pas été retouchée.
- Huit tests (`PerimetreComparaisonTests`).

**Lot 4 — point 92, livré le 12/10/2026.** Vérifié dans `ParkWindow.xaml` : la
barre du bas de la Supervision partageait une ligne en deux colonnes, le texte
d'état à gauche, les cinq boutons à droite. Ce choix datait de l'arrivée d'un
cinquième bouton, pour qu'un texte long ne passe jamais sous les boutons. Mais à
la taille d'ouverture de la fenêtre, il ne restait au texte qu'environ 250
pixels : le message courant (« … Tous les postes joignables sont en 1.8.0. »)
était coupé. Le texte passe sur **sa propre ligne, au-dessus des boutons**, sur
toute la largeur ; deux lignes au plus, la bulle d'aide garde le texte entier
au survol. Il ne peut toujours pas chevaucher les boutons. Aucun test : c'est
de la mise en page, à vérifier à l'œil dans la console.

## Points 93 et 94 — agir sur un seul poste depuis la Supervision

**Demande de l'auteur, 12/10/2026**, après la mise à jour du parc en 1.8.0 :
pouvoir actualiser seulement la sélection, et pas tout le parc ; pouvoir faire
un clic droit sur un poste pour mettre à jour ce poste-là seulement. Version
laissée au choix : **placée en 1.9.0**. **Précisé par l'auteur le même jour :
la demande porte sur l'onglet Supervision** ; l'onglet Inventaire n'est pas
concerné et garde ses cases à cocher et son bouton « Déployer ».

**Pourquoi la 1.9.0.** Le point 79 oblige déjà à reprendre le déploiement par
la console : le paquet devra y demander explicitement le mode parc. Mettre à
jour un poste par clic droit emprunte ce même chemin. Les faire ensemble évite
d'éprouver le déploiement deux fois, sur deux versions. La 1.10.0 (winget) a un
autre thème.

**Ce qui existe déjà, vérifié dans le code le 12/10/2026.**

- La liste de la Supervision (`LvMachines`) n'accepte qu'**un** poste
  sélectionné à la fois (`SelectedItem`) ; « Actualiser tout »
  (`BtnRefresh_Click` → `RefreshAllAsync`) interroge tout le parc.
- Mettre à jour un seul poste est **déjà possible**, mais depuis l'onglet
  Inventaire : cocher ce seul poste, puis « Déployer » (`BtnInvDeployer_Click`,
  50 postes au plus par déploiement, paquet vérifié, confirmation).

**Ce qui est à faire.**

- Point 93 : sélection multiple dans la Supervision (Ctrl / Maj) et un bouton
  « Actualiser la sélection » à côté de « Actualiser tout ».
  **Garde-fou** : « Retirer la sélection » agit aujourd'hui sur un seul poste ;
  avec la sélection multiple, retirer plusieurs postes demandera une
  confirmation qui annonce leur nombre.
- Point 94 : menu du clic droit sur un poste, avec « Mettre à jour ce poste ».
  Même chemin et mêmes contrôles que le déploiement de l'Inventaire (paquet
  vérifié, confirmation qui annonce la version actuelle du poste et celle du
  paquet), pas un second mécanisme.
  **À vérifier avant d'écrire** : le déploiement vise le nom d'ordinateur du
  domaine ; la Supervision connaît le poste par son adresse et par le nom qu'il
  annonce. Il faut s'assurer que c'est le bon poste qui est visé.
- **Validé par l'auteur le 12/10/2026** : le même menu reprend aussi les
  actions déjà présentes en bas de la fenêtre — boîte noire du poste,
  historique des alertes, diagnostic à distance — ainsi qu'« Actualiser ce
  poste ». Les boutons du bas restent en place : le menu est un raccourci de
  plus, pas un remplacement (confirmé par l'auteur le même jour).

**Décisions de l'auteur du 17/10/2026 sur la 1.9.0** (à la fin du point 79) :
la section « Windows à jour » des notes est validée — `CETCompat` reste actif ;
les articles de palisser.fr seront mis à jour à la publication.

**Point 94, lot 1 — livré le 17/10/2026.** Menu du clic droit sur un poste de
la Supervision (`ParkWindow.xaml`, `ListView.ContextMenu`) : « Actualiser ce
poste », puis « Boîte noire du poste », « Historique des alertes », « Lancer un
diagnostic à distance » — ces trois-là appellent les **mêmes gestionnaires**
que les boutons du bas, qui restent. Le menu ne s'ouvre que sur une ligne
(`LvMachines_ContextMenuOpening` remonte l'arbre visuel jusqu'à un
`ListViewItem`) : un clic droit dans une zone vide, un autre poste restant
sélectionné, aurait sinon agi sur ce poste sans qu'on le vise. « Actualiser ce
poste » (`RefreshOneAsync`) interroge ce seul poste, archive ses alertes comme
l'actualisation complète (point 43) et ne touche pas à l'état connu des autres.
« Mettre à jour ce poste » : lot 2. Aucun test automatique — interface WPF, à
vérifier à l'écran. **Vérifié à l'écran le 17/10/2026** par l'auteur, dans la console compilée : menu présent sur un poste, entrées fonctionnelles.

**Point 94, lot 2 — livré le 17/10/2026. Choix de l'auteur : option A.**
Deux façons étaient possibles : (A) « Mettre à jour ce poste » ouvre l'onglet
Inventaire avec ce seul poste coché, et le déploiement reste celui du bouton
« Déployer la sélection » ; (B) déployer directement depuis le clic droit, avec
sa propre confirmation. **B écartée** : elle aurait dupliqué la vérification du
paquet, le choix du mode parc, la liste des conséquences et la confirmation par
saisie du nombre — deux chemins pour une opération qui installe un logiciel sur
une machine distante.

- Menu : « ⬆ Mettre à jour ce poste… » en tête (les points de suspension disent
  qu'une étape suit). `MnuMettreAJourPoste_Click` **ne déploie rien** : il
  bascule sur l'onglet Inventaire, décoche tout, coche la ou les lignes du même
  poste, fait défiler jusqu'à elle et dit quoi faire ensuite.
- Correspondance des noms : `ListeDePostes.MemePoste` (Core, testée) compare les
  noms normalisés (`ParkInventory.NomWindows` : casse, forme longue, « $ ») ;
  **une adresse IP n'est jamais un nom** (« 10.0.0.5 » aurait donné « 10 »), et
  un nom invalide ne correspond jamais. Le nom affiché est essayé d'abord, puis
  l'hôte.
- Inventaire pas encore affiché, ou poste absent : **rien n'est coché**, et la
  barre d'état dit pourquoi et quoi faire.
- Onze tests (`MemePosteTests`).

**Essai à l'écran par l'auteur, 17/10/2026** : sans inventaire affiché, la barre
d'état demandait de l'actualiser d'abord ; après actualisation (et la connexion
VPN, sans laquelle l'annuaire n'est pas lu — seule la liste de la console
l'est), « Mettre à jour ce poste » coche bien **ce seul poste**, aussi bien pour
un poste du domaine que pour un poste hors domaine.

**Demande de l'auteur, même jour, traitée aussitôt** : actualiser l'inventaire
d'abord n'était pas intuitif. Le corps du bouton « Actualiser l'inventaire »
devient `ActualiserInventaireAsync()` ; « Mettre à jour ce poste » l'appelle lui-
même **si l'inventaire n'est pas encore affiché** (lecture sans risque : aucune
machine n'est contactée). S'il est déjà affiché, il n'est **pas** relu — une
relecture effacerait les vérifications faites entre-temps. Si la lecture échoue,
rien n'est coché et le message de la lecture est gardé à la suite du sien.

**Point 94 terminé le 17/10/2026** — validé par l'auteur à l'écran, CI verte.

**Point 93 — livré le 17/10/2026 (un seul lot).**

- `LvMachines` en `SelectionMode="Extended"` : Ctrl+clic, Maj+clic.
- Bouton **« 🔄 Actualiser la sélection »** à côté de « Actualiser tout »
  (`BtnRefreshSelection_Click`) : n'interroge que les postes choisis, archive
  leurs alertes (point 43), puis **resélectionne** les mêmes postes après le
  réaffichage de la liste (`Reselectionner`) — sans quoi la sélection
  disparaîtrait à chaque actualisation. « Actualiser ce poste » (point 94)
  garde aussi la ligne sélectionnée.
- **« Retirer la sélection » avec plusieurs postes** : confirmation chiffrée
  (`ConfirmationChiffreeWindow`, saisie du nombre), avec la liste des noms et ce
  que le retrait fait et ne fait pas — garde-fou prévu au plan du 12/10/2026.
  Avec un seul poste, la confirmation d'origine est inchangée.
- **Les actions qui visent UN poste** (boîte noire, historique des alertes,
  diagnostic à distance, dernier rapport, menu du clic droit) passent par
  `UnSeulPoste()` : avec plusieurs postes sélectionnés, elles le disent au lieu
  d'agir sur le premier de la sélection — que `SelectedItem` aurait rendu sans
  prévenir.
- Aucun test automatique (interface WPF). **Vérifié à l'écran par l'auteur le
  17/10/2026** (actualisation de la sélection, message « un seul poste »,
  confirmation chiffrée du retrait multiple), CI verte. **Point 93 terminé.**

**Point 100 — livré le 17/10/2026.** La colonne « Version » coupait
« ⬆ 1.8.0 — à mettre à jour ». Plutôt que d'élargir la colonne (le total des
largeurs est déjà calé sous la largeur utile de la fenêtre, voir le commentaire
de `ParkWindow.xaml`), le texte est raccourci et dit **plus** : « ⬆ 1.8.0 →
1.9.0 » (le poste, et la version vers laquelle le mettre à jour) ;
« ⚠ 1.9.1, console 1.9.0 » quand c'est la console qui est en retard. Le sens
des flèches est expliqué dans une bulle d'aide sur l'en-tête de la colonne.
La logique sort de `ParkWindow` vers `Core/VersionDuPoste.cs`, pour être testée :
six tests (`VersionDuPosteTests`), dont un sur la longueur.

## Déploiement du 19/10/2026 — et ce qu'un rapport de poste a montré (point 101)

**Déploiement de la 1.8.1 par la console, 19/10/2026.** Sept postes cochés dans
l'onglet Inventaire, tous « installé et visible de la console », service en cours
d'exécution sur chacun. Supervision : 8 postes joignables sur 10, tous en 1.8.1.
Un portable non retrouvé n'a pas été mis à jour — choix de l'auteur, pas un échec.

**Point 98 vu sur le parc.** Les alertes apparues depuis la 1.8.1 sur les postes
en alerte WHEA sont en majorité non critiques, là où celles de la 1.8.0 étaient
toutes « crit » : même constat que sur le poste de l'auteur le 17/10/2026.

**Rapport d'un poste du parc (diagnostic à distance, 19/10/2026).** Verdict
« système sain ». Une carte « Échecs de services Windows répétés (27) » portait
sur un seul service, GLPI Agent — un service **tiers**. Le texte disait bien
« c'est lui qu'il faut traiter », mais la ligne « Dans FaultTracePC », tirée de la
catégorie Logiciel, renvoyait vers sfc /scannow et DISM : la réparation de Windows
pour la panne d'un autre éditeur. C'est le défaut corrigé en 1.8.0 sur d'autres
cartes (catégorie « aucune »).

**Point 101 — corrigé le 19/10/2026.** Dans `AnalyzeServiceFailures`, la
catégorie ne vaut plus Logiciel que lorsque les échecs sont **dispersés** (trois
services ou plus pour couvrir les quatre cinquièmes) : c'est le seul cas où la
recommandation désigne elle-même les fichiers système. Un ou deux services en
cause, ou aucun nom lisible : catégorie « aucune », donc ni sfc ni DISM dans la
boîte à outils ni dans le script de réparation. Quatre tests ajoutés dans
`ServicesEnEchecTests`.

**Relevé, non conclu.** Deux événements disque 51 (« erreur lors d'une opération
de pagination ») sur un deuxième disque le 01/10, sans carte de conclusion qui les
reprenne — à vérifier avant d'en faire un point : la nature de ce disque n'est pas
établie. Un agent antivirus tiers figure dans la liste des processus alors que la
carte Protection dit « aucun autre antivirus inscrit » — ce n'est pas forcément
faux (un agent peut ne pas s'inscrire auprès du Centre de sécurité), à ne pas
corriger sans preuve.

Précision du même jour : le disque cité (`Harddisk1`) n'apparaît pas dans
l'inventaire du poste au moment du scan — un seul disque, le SSD système. C'est
compatible avec un support amovible (l'auteur signale un usage courant des clés
USB par les enseignants), sans le prouver. L'absence de carte est voulue : la
conclusion disque ne se déclenche qu'à partir de 3 événements, ou avec un écran
bleu lié au stockage — ici, 2 événements et aucun écran bleu.

**Rapport du parc du 19/10/2026, 08:59** (avant le diagnostic d'un poste encore
jamais analysé). Comparaison faite sur 4 postes sur 10. Ce qu'il confirme :

- **Point 96** : 113 cartes « divergence de version », presque toutes des pilotes
  livrés avec Windows ou avec Defender (`tpm.sys`, `stornvme.sys`, `WdFilter.sys`,
  `WdNisDrv.sys`…) — pire que les 88 du 12/10/2026.
- **Point 99** : quatre postes ont une alerte WHEA (événement 17) dans la
  Supervision, et le rapport ne les rapproche pas. Trois d'entre eux n'ont jamais
  été analysés, donc ne sont pas comparés : il faut leur diagnostic pour que le
  comparateur les voie.
- **Relevé, puis expliqué le même jour — pas un défaut** : sur un poste, le texte
  de la dernière alerte est en anglais (« Corrected hardware error (WHEA, event
  17) ») dans un rapport français. L'auteur avait passé ce poste en anglais pour
  des essais. Le texte d'une alerte est écrit par le service du poste, dans la
  langue du poste, au moment de l'alerte ; la console le rend tel quel — le
  retraduire serait inventer.

**Fichier publié par erreur, constaté le 19/10/2026.** Une copie de sauvegarde de
`parc.json`, nommée `parc.json.avant-inscription-auto` (21/09/2026), était suivie
par git depuis le commit `50260ee` et donc publiée : noms de postes et adresses IP
réels du parc. **Aucun secret** : les jetons y sont vides (vérifié sur le fichier,
champ `Token` de longueur 0 pour chaque poste). Cause : le motif `parc.json` du
`.gitignore` ne vaut que pour ce nom exact. Corrigé : motifs `parc.json.*` et
`parc*.json` ajoutés, ainsi que `*_Diagnostic_*.html` (rapports récupérés par la
console, dont le nom commence par celui du poste) ; le fichier est retiré du suivi
par `git rm --cached` (il reste sur le disque). Vérifié le même jour : plus aucun
fichier du dossier n'est à la fois non suivi et non ignoré. L'historique, lui,
garde le fichier : le réécrire (`git filter-repo`, puis envoi forcé) est une
décision de l'auteur.

## Trois diagnostics du 19/10/2026 — points 102 à 106

Diagnostics à distance de trois postes du parc encore jamais analysés, faits par
des services en 1.8.1 (le correctif du point 101 n'y est donc pas encore : la
ligne sfc/DISM sur les échecs d'un service tiers y figure toujours, c'est attendu).

**Point 102 — corrigé le 19/10/2026.** Sur un poste, le même plantage du
10/03/2026 14:52 figurait deux fois : le minidump portait `0x1000007E`,
`MEMORY.DMP` portait `0x7E` — même heure, mêmes quatre paramètres. Le
dédoublonnage comparait les codes bruts. Conséquences : deux cartes critiques,
« 3 plantages en 2 séries » et « 3 crash(s) antérieurs » au lieu de 2, et la
carte du `0x1000007E` sans description (code absent du catalogue). Microsoft
documente `0x1000007E` comme la variante « _M » de `0x7E`
(learn.microsoft.com, « Bug Check 0x1000007E SYSTEM_THREAD_EXCEPTION_NOT_HANDLED_M »).
Correctif : `BugCheckCatalog.Canonique` ramène la plage `0x10000001`–`0x10000FFF`
à son code de base, appliqué aux trois sources d'incident (vidages, Kernel-Power
41, BugCheck 1001). Volontairement limité à cette plage : `0xDEADDEAD` (plantage
provoqué à la main) a aussi ce bit levé et ne doit pas changer. Le tableau des
fichiers de vidage montre toujours le code tel qu'il est écrit dans le fichier.
Tests : `VarianteMTests` (11 cas).

**Point 103 — constaté, cause non établie.** Sur le même poste, `TmPreFilter`
(pilote de filtrage de Trend Micro) échoue à chaque démarrage avec « Le fichier
spécifié est introuvable », mais la carte « service(s) ou pilote(s) inscrit(s)
dont le programme n'existe plus » ne le cite pas.

**Premier diagnostic FAUX, à ne pas reprendre** : il disait que seuls les services
étaient vérifiés. C'est inexact — `DriverCollector` lit `Win32_SystemDriver` et
note `FichierPresent` pour chaque pilote, et `AnalyzeInscriptionsOrphelines` cite
les pilotes dont le fichier manque (test `InscriptionsOrphelinesTests`). L'erreur
venait d'une lecture du seul `ServiceCollector`. Mesure faite par l'auteur le
19/10/2026 sur SON poste avec une commande reprenant la même logique : aucune
ligne — donc pas de fausse alerte des pilotes de Windows, mais rien non plus sur
le cas en cause, qui est sur un autre poste. Hypothèses, non vérifiées :
inscription sans chemin (`ImagePath` absent — Windows prend alors un chemin par
défaut que `Win32_SystemDriver` ne rend pas), ou pilote absent de
`Win32_SystemDriver`. Mesure en lecture seule demandée sur le poste concerné.

**Mesure du 19/10/2026** (poste non encore confirmé : l'invite ne le dit pas).
Registre : `ImagePath = \??\C:\Program Files (x86)\Trend Micro\Security Agent\TmPreFlt.sys`,
`Type = 1` (pilote noyau), `Start = 2` (automatique), groupe `FSFilter Anti-Virus`.
`Win32_SystemDriver` filtré sur ce nom : **aucun résultat**. Donc l'inscription
existe dans le registre, mais WMI ne la rend pas — et `DriverCollector`, qui lit
WMI, ne peut pas la voir. Piste de correction, à décider après confirmation du
poste et de l'existence du fichier : lire les clés `Services` du registre
(`Type` 1 ou 2) en plus de WMI.

**Seconde mesure du 19/10/2026, sur les DEUX postes concernés** (nom du poste
affiché cette fois) : fichier absent, `sc.exe qc TmPreFilter` → erreur 1060
(« le service spécifié n'existe pas »), et plus aucune clé de registre. Le pilote
a donc disparu entièrement entre les deux mesures — l'auteur avait prévu de
traiter les restes de Trend Micro ce jour-là. Le cas n'est plus mesurable, et le
poste de la première mesure reste incertain. **Point 103 laissé ouvert, sans
correction** : la piste « lire le registre en plus de WMI » ne repose que sur une
mesure dont le poste n'est pas sûr. À reprendre si un autre cas apparaît. Leçon
retenue : toujours faire afficher `hostname` dans une commande de mesure.

**Pour reprendre le point 103 (proposé le 19/10/2026).** L'auteur a encore des
postes avec Trend Micro. Le cas à mesurer n'est pas un poste où Trend est installé,
mais l'état intermédiaire : Trend désinstallé, restes PAS encore nettoyés. Sur un
tel poste, une commande en lecture seule liste les inscriptions de Trend (nom en
`Tm*` ou chemin contenant « Trend Micro ») avec, pour chacune : fichier présent ou
non, et vue ou non par WMI (`Win32_SystemDriver` / `Win32_Service`). Si une
inscription dont le fichier manque n'est pas vue par WMI, la correction est
établie : lire les clés `Services` du registre en plus de WMI.

**Mesure du 19/10/2026 sur deux postes encore équipés de l'agent Trend
(Endpoint Basecamp), nom du poste affiché.** Résultat identique sur les deux :
une clé `tmWfp` **sans chemin de programme** (`ImagePath` absent), ni fichier, ni
vue par WMI ; les deux services de Basecamp, présents et vus par WMI. Ce n'est PAS
le cas du point 103 (TmPreFilter avait un chemin, un démarrage automatique et des
échecs « fichier introuvable » à chaque démarrage). Une clé sans chemin n'est
vraisemblablement pas chargée comme service par Windows — d'où son absence dans
WMI —, mais ce n'est pas vérifié : reste à savoir si elle produit des échecs de
démarrage dans le journal. Mesure complémentaire demandée (contenu de la clé et
événements du Gestionnaire de services qui la citent). Point 103 toujours ouvert.

**Mesure complémentaire du 19/10/2026, sur les deux postes** : la clé `tmWfp` ne
contient **aucune valeur** (ni chemin, ni type, ni mode de démarrage) et une seule
sous-clé ; aucun événement du journal Système (5 000 derniers) ne la cite. C'est
une coquille vide que Windows ignore : elle ne produit aucun échec, et
FaultTracePC a raison de ne pas en parler. **Conclusion : ce n'est pas le cas du
point 103**, qui reste ouvert faute d'un poste dans l'état de TmPreFilter (chemin
présent, fichier absent, échec à chaque démarrage). Relevé au passage par
l'auteur : Trend n'apparaît plus dans « Ajout/suppression de programmes » sur ces
deux postes, alors que l'agent Endpoint Basecamp y est toujours installé comme
service.

**Comment fermer le point 103 (proposé le 19/10/2026 au soir).** Il faut un
poste où un pilote est inscrit AVEC un chemin, en démarrage automatique, alors
que son fichier n'existe pas — l'état de TmPreFilter. Deux voies :
1. **Reproduire, en machine virtuelle** (préférée : déterministe, sans risque
   avec un point de contrôle). Créer une inscription de test qui pointe vers un
   fichier absent (`sc.exe create` d'un pilote noyau en démarrage automatique,
   même groupe que TmPreFilter), redémarrer, puis vérifier trois choses : le
   journal Système porte bien l'échec 7000 « fichier introuvable » ; WMI
   (`Win32_SystemDriver`) liste ou non l'inscription ; la carte des inscriptions
   orphelines de FaultTracePC la cite ou non. Retour au point de contrôle ensuite.
2. **Attendre un cas réel** : un poste qui a encore l'agent Apex One complet
   (pilotes `Tm*` présents), désinstallé sans le script de nettoyage des restes.
Lecture du résultat : si WMI ne liste pas l'inscription, la correction (lire le
registre en plus de WMI) est justifiée ; si WMI la liste et que FaultTracePC la
cite, le logiciel est juste et le cas du 19/10/2026 avait une autre cause — le
point se ferme comme non reproduit.

**REPRODUIT le 19/10/2026 au soir, dans la machine virtuelle de test.** Un pilote
noyau de test, en démarrage automatique, groupe « FSFilter Anti-Virus », pointant
vers un fichier absent, créé par `sc.exe create`. Après redémarrage : le journal
Système porte bien l'échec 7000 « Le fichier spécifié est introuvable », et
`Win32_SystemDriver` filtré sur son nom ne renvoie **RIEN**. **Cause établie** :
WMI ne liste pas un pilote dont le fichier manque ; `DriverCollector` lit WMI,
donc `FichierPresent == false` n'arrive pratiquement jamais pour ce cas, et la
carte des inscriptions orphelines ne peut pas le citer. Correction proposée,
**en attente de l'accord de l'auteur** (changement de comportement) : lire aussi
les clés `Services` du registre — pilotes (`Type` 1 ou 2) en démarrage au boot,
système ou automatique (`Start` 0 à 2), chemin absent → inscription orpheline.
Avant d'écrire le code : mesure du bruit possible (pilotes de Windows inscrits
sans fichier) avec la même règle en PowerShell, sur la VM (doit trouver le pilote
de test), sur le poste de l'auteur et sur un poste du parc.

**Mesure du bruit faite le 19/10/2026 au soir** (règle : `Type` 1 ou 2,
`Start` 0 à 2, fichier du chemin absent — chemin par défaut
`\SystemRoot\System32\drivers\<nom>.sys` quand `ImagePath` manque) : la VM
de test affiche le pilote de test, et **seulement lui** ; le poste de l'auteur et
un poste du parc n'affichent **aucune ligne**. Pas de fausse alerte des pilotes de
Windows sur ces trois machines. Il n'est donc plus utile d'allumer les portables
qui ont encore Trend pour ce point. **Reste : l'accord de l'auteur pour écrire la
correction.**

**Correction validée le 19/10/2026 (« écrire la correction validé point 103 »),
livrée le même jour.** `ServiceCollector.PilotesOrphelinsDuRegistre` lit
`HKLM\SYSTEM\CurrentControlSet\Services` (vue 64 bits) et retient les pilotes
`Type` 1 ou 2, `Start` 0 à 2, dont le fichier n'existe pas (chemin par défaut
quand `ImagePath` manque). Ils rejoignent `ServicesOrphelins` avec
`EstPilote = true`, après les collectes WMI et sans doublon. La carte des
inscriptions orphelines les cite comme « pilote », sans état ; le point 104 les
reconnaît comme cause établie. Tests : `PilotesOrphelinsTests` (14 cas).

**CI rouge sur ce lot (commit `066e185`), corrigé le même jour.** Erreur de
compilation dans un commentaire : la séquence `\n` de « drivers\nom.sys », écrite
par un script d'édition, avait été transformée en vrai retour à la ligne, coupant
le commentaire en deux. Leçon : relire tout texte contenant une barre oblique
inverse après une modification faite par script.

**Point 104 — livré le 19/10/2026.** `AnalyzeServiceFailures` met à part, avant
de compter la dispersion, les services et pilotes dont le programme est MESURÉ
comme disparu (`ProgrammeDisparu` : liste des services orphelins, ou pilote avec
`FichierPresent == false`, comparé au nom court et au nom d'affichage). La carte
le dit (« N de ces échecs viennent d'une inscription dont le programme n'existe
plus… ils sont mis à part ») et compte le reste (« des 62 autres échecs »). Si
tout est expliqué : « rien ne désigne le système », recommandation de terminer
les désinstallations. Sur le cas réel, la carte aurait conclu « deux services
concentrent 61 des 62 autres échecs » au lieu de « aucun ne domine ». Trois tests
dans `ServicesEnEchecTests`.

**Point 104 — dépend du 103.** Sur ce poste, 93 échecs se répartissent sur
quatre services (31, 31, 30, 1) : la règle des quatre cinquièmes conclut
« aucun ne domine, ce qui désigne plutôt le système » et propose sfc et DISM.
Or deux des trois premiers sont des inscriptions sans fichier (un service déjà
établi comme tel, et `TmPreFilter`), le troisième est GLPI Agent. Aucun ne
désigne Windows. Piste : retirer du calcul de dispersion les services dont la
cause est déjà établie (programme disparu), avant de compter.

**Point 105 — proposition.** Deux postes reçoivent le verdict « PILOTE
défectueux » à partir de plantages tous antérieurs à la période analysée : un
seul plantage vieux de dix mois sur l'un, des plantages de février et mars 2026
sur l'autre — dont le problème actuel, mesuré, est une série d'erreurs WHEA
corrigées sur un lien PCI Express. Le rapport le dit lui-même (« crash(s)
antérieurs à la période analysée », « le diagnostic de ces crashs est
incomplet »), mais la carte reste « Critique » et décide du verdict. À discuter :
garder la carte, mais ne plus la laisser porter le verdict quand le dernier
plantage est hors période.

**Point 105 — livré le 19/10/2026.** Nouvelle propriété `Finding.DerniereTrace`
(trace la plus récente d'une conclusion), renseignée par la carte d'écran bleu et
par la carte « Instabilité graphique ». `ComputeVerdict` écarte du calcul les
conclusions critiques dont la dernière trace précède la période
(`HorsPeriode`), et ajoute au verdict une phrase qui les signale avec la date du
dernier plantage. Les cartes restent affichées, en « Critique », avec la mention
« Antérieur à la période analysée : rappelé ici, il ne décide pas du verdict ».
Le compte des « arrêts anormaux sur la période » ne prend plus que les écrans
bleus de la période. Effet sur le cas réel : verdict sain au lieu de « PILOTE
défectueux », et plus de phrase « le problème principal vient d'un pilote ».
Tests : `PlantagesAnciensTests` (4).

**Point 106 — proposition (textes existants).** La recommandation de repli
d'un code d'arrêt inconnu dit encore « automatisé en Phase 2 », et la section
des processus « le futur mode surveillance (Phase 3) » : l'analyse WinDbg et la
surveillance existent, ce sont des mots de la feuille de route, sans sens pour
le lecteur. Par ailleurs `0x23` (FAT_FILE_SYSTEM, un plantage d'un poste du
parc) n'est pas au catalogue.

**Point 106 — livré le 19/10/2026.** Repli d'un code d'arrêt inconnu : « ce code
n'est pas encore décrit par FaultTracePC ; pour nommer le module fautif, installer
s'ils manquent les Debugging Tools for Windows ou WinDbg : FaultTracePC analysera
lui-même le fichier de vidage au prochain scan » (c'est ce que fait `CdbAnalyzer`).
Section des processus : « la boîte noire (surveillance temps réel) » au lieu du
« futur mode surveillance (Phase 3) ». Catalogue : `0x23 FAT_FILE_SYSTEM`,
catégorie Stockage, texte tiré de la page Microsoft (learn.microsoft.com, « Bug
Check 0x23 FAT_FILE_SYSTEM ») ; le conseil sur la clé USB est une déduction (FAT
est le format des clés et cartes en FAT32), écrite comme telle. Confirmation de
l'auteur le même jour : le nettoyage des restes de Trend Micro avait bien été fait
entre les deux mesures du point 103. Tests : `TextesPerimesTests` (2).

**Point 107 — corrigé le 19/10/2026.** Sur le quatrième poste diagnostiqué ce
jour, 10 plantages d'un logiciel tiers de prise en main de classe (module fautif :
une DLL de ce logiciel) : la carte « Application instable » était de catégorie
Logiciel, donc la boîte à outils proposait sfc et DISM. Même défaut que le point
101, sur une autre carte. Désormais : catégorie Logiciel seulement si le programme
qui plante est un composant de Windows (liste `BinairesSysteme`), Pilote graphique
s'il touche l'affichage (inchangé), aucune sinon.

**Point 108 — corrigé le 19/10/2026.** Même poste : verdict « MATÉRIELLE »
(erreurs WHEA sur un lien PCI Express) et, deux lignes plus bas, « Dans ton cas,
le problème principal vient d'un pilote » — parce qu'une carte critique Pilote
existait (un écran bleu de juin 2026). La phrase dépend désormais du verdict
(`HtmlReportGenerator.PiloteEnCause`). Tests : `ConseilSelonLeVerdictTests`
(4 tests, avec le point 107).

**Rapport du parc du 19/10/2026, 10:15** — 8 postes comparés sur 10 (les deux
injoignables sont le portable laissé de côté et le poste de l'auteur à son
domicile). Confirme à nouveau : point 96 (175 cartes « divergence de version »)
et point 99 (quatre postes d'une même série avec des erreurs WHEA corrigées sur
un lien PCI Express — 12, 3, 34 erreurs et l'alerte du quatrième —, sans carte qui
les rapproche). Un point commun utile est en revanche bien trouvé : un même pilote
réseau ancien sur cinq postes.

**Point 109 — relevé le 19/10/2026, cause à confirmer.** Les échecs « GLPI Agent
s'est terminé de manière inattendue » (7031) figurent sur TOUS les postes
analysés, quelle que soit la version de l'agent (trois versions différentes sur
le parc). Sur deux postes, ils tombent presque chaque jour à 20:31 et 21:00 ; sur
les autres, à des heures de cours dispersées, plus 20:31 et 21:00 certains jours
communs à tout le parc. Hypothèse : l'agent est arrêté brutalement pendant un
redémarrage ou un arrêt de Windows (tâches planifiées du soir, extinctions par
les utilisateurs) — ce qui ne serait pas une panne. **Non vérifiée** : mesure
demandée (événements 7031 rapprochés des 1074/6006 d'un même poste). Si elle se
confirme, proposition : FaultTracePC reconnaît un 7031 survenu dans la minute qui
précède un arrêt de Windows et ne le compte plus comme un échec.

**Hypothèse CONFIRMÉE le 19/10/2026** sur un poste du parc (journal Système, 7
jours) : les 9 événements 7031 de GLPI Agent tombent tous **dans la même seconde
qu'un 6006** (« le service d'Enregistrement d'événement a été arrêté », c'est-à-dire
l'arrêt de Windows). Déclencheurs relevés : les deux tâches planifiées de l'auteur
(redémarrage vers 20:30, extinction à 21:00, toutes deux par `shutdown.exe`), et un
redémarrage de mise à jour Windows (`TrustedInstaller.exe`). L'auteur confirme que
ces tâches sont les siennes, mises en place pour les postes que les utilisateurs
oublient d'éteindre. Ce n'est donc pas une panne de l'agent : FaultTracePC compte à
tort comme « échec de service » un service coupé pendant l'arrêt de Windows, et en
fait une conclusion sur chaque poste. La signature mesurable à retenir : 7031 à
quelques secondes d'un 6006 du même journal. Précision de l'auteur : 19:30 et
20:00 sont les horaires de l'ancien master (anciens postes), 20:30 et 21:00 ceux
du nouveau, repoussés à la demande — d'où les deux séries d'heures relevées.

**Point 109 — corrigé le 19/10/2026.** `EventLogCollector.ArretsDeWindows` relève
les heures des 6006 de la période (`DiagnosticReport.ArretsDeWindows`, simple
repère, non affiché). `AnalyzeServiceFailures` met de côté les arrêts inattendus
(7031, 7034) survenus entre 10 secondes avant et 1 seconde après un 6006
(`CoupePendantUnArret`) ; les échecs de DÉMARRAGE (7000, 7001) restent comptés.
La carte dit combien d'arrêts ont été mis de côté et pourquoi. Si les échecs
restants passent sous le seuil de 5, pas de carte. Effet attendu sur le parc :
plus de conclusion « GLPI Agent » sur les postes où il n'est coupé que par les
arrêts du soir. Quatre tests dans `ServicesEnEchecTests`. Ne prend effet sur un
poste qu'une fois la 1.9.0 installée (c'est le service du poste qui fait
l'analyse à distance).

**CI rouge du 19/10/2026 (commit `16479fc`), corrigé le même jour.** Le lot
104/107/108 ne compilait pas : la variable `reste` ajoutée au point 104 existait
déjà dans la même méthode (texte « et N autre(s) service(s) »). Renommée
`aCompterTotal`. Erreur de livraison : le code n'avait pas été compilé avant
d'être remis — rappel qu'un lot non compilé doit le dire, et rester petit.

**Au passage, pour le retrait de Trend Micro** (non lié au code) : l'agent Trend
(`EndpointBasecamp`) tourne sur les quatre postes analysés ce jour ; le service
de l'antivirus de remplacement, qui pèse une centaine de Mo ailleurs, n'apparaît
dans la liste des processus que sur un seul d'entre eux.

## Diagnostics du parc du 21/10/2026 — points 112 à 114

Neuf diagnostics faits le 21/10/2026 avec la 1.9.0 : sept postes du parc, le poste de l'auteur et un portable. Relus carte par carte. Trois défauts en sont sortis ; les noms des postes ne sont pas écrits ici (dépôt public).

### Point 112 — d'anciennes alertes rendaient critiques des erreurs toutes corrigées

**Constat.** Cinq verdicts sur neuf disaient « MATÉRIELLE (CPU/carte mère/alimentation ou surchauffe) ». Chaque fois, la seule carte matérielle critique était « N erreur(s) matérielle(s) CORRIGÉE(S) — lien PCI Express » (3, 6, 15, 34 et 121 erreurs, toutes d'identifiant 17), avec deux phrases qui se contredisaient dans la même carte : « Le matériel vient de signaler une erreur corrigée ou fatale. Répétées, ces erreurs annoncent une défaillance CPU, mémoire, carte mère ou alimentation », puis « Ce sont des erreurs de LIEN, pas de processeur ».

**Cause, lue dans le code.** La règle du journal (`AnalyzeWhea`) classait bien ces erreurs « à surveiller » — c'est le travail des points 48 et 49. Mais `FusionnerLesDoublons` réunit cette carte avec celle des alertes de la surveillance et garde la gravité **la plus forte des deux**. Or, sur les cinq postes, la dernière alerte WHEA de la surveillance datait d'avant le déploiement de la 1.8.1 (du 28/09 au 12/10) : des alertes sans numéro d'événement, donc « crit » par défaut — le point 98 n'a changé que les alertes écrites **après** lui. Elles restent dans la fenêtre de 30 jours jusqu'à mi-novembre : le défaut se serait éteint seul, mais en attendant le verdict, première ligne lue, était faux sur la moitié du parc.

**Correction.** `RulesEngine.RelireWheaAncienne` : quand le journal Système de la période ne contient **que** des erreurs corrigées (17), une alerte WHEA ancienne de cette période ne peut venir que de l'une d'elles — la surveillance se déclenche sur ces mêmes événements. Elle est relue comme une erreur corrigée, événement 17, avec le texte d'une erreur corrigée. Rien ne change si le journal contient une seule erreur fatale (18) ou un identifiant inconnu, ni si l'alerte est plus ancienne que le plus ancien événement WHEA lu (le journal ne peut plus répondre pour elle). C'est une copie : la boîte noire garde ses alertes telles qu'elles ont été écrites. Quatre tests de plus dans `AlerteWheaTests` (le cas réel, une fatale dans le journal, une alerte plus ancienne que le journal, une alerte récente qui garde son niveau).

**Ce que ces cinq postes ont réellement en commun** (une observation, pas une conclusion) : quatre d'entre eux ont la même carte mère (ASUS PRIME B760M-A WIFI) et la même carte graphique (RTX 5060 Ti), et leurs erreurs viennent du même port racine `0x0:0x1:0x0`. La carte du parc du point 99 doit les rapprocher. Le poste qui en compte le plus (121) est aussi le seul à porter un pilote graphique plus récent ; cela ne prouve rien à lui seul.

### Point 113 — un plantage .NET compté deux fois

**Constat.** Sur un poste : « Application instable : MicrosoftSearchInBing.exe (33 crashs) », puis « Application anciennement instable : (inconnue) (33 crashs) », dernier plantage le jour même. Le tableau des événements montre, pour chaque plantage, deux événements à la même minute : `Application Error 1000` (qui nomme l'application) et `.NET Runtime 1026`.

**Cause, lue dans le code.** `EventLogCollector` collecte les 1026 dans la catégorie « plantage d'application » mais n'en extrait pas le nom de l'application ; `AnalyzeAppCrashes` les range donc sous « (inconnue) ». Et comme aucun programme installé ne s'appelle « (inconnue) », la carte se dit « anciennement instable » pour un plantage du matin. **Corrigé le 21/10/2026.**

- `EventLogCollector.NomApplicationDotNet` lit le nom dans la première ligne du 1026 (« Application: X.exe », ou « Application : X.exe » quand le message est rendu en français).
- `RulesEngine.SansDoublonsDotNet` écarte un 1026 quand un 1000 de la même application — ou, si son nom n'a pas pu être lu, un 1000 quelconque — est enregistré dans les deux minutes. Un 1026 **seul** reste compté : c'est alors la seule trace du plantage.
- Le même tri sert au nombre de plantages d'applications gardé dans l'historique (`ScanSummary.AppCrashEvents`), pour que les deux chiffres ne divergent pas.
- Relevé en corrigeant : « (inconnue) » était écrit en dur et passait tel quel dans le rapport anglais. Il passe par la traduction (« (unknown) »).
- Tests : `PlantageDotNetTests` (lecture du nom, trois textes sans nom, un 1026 qui accompagne un 1000, un 1026 seul, deux applications différentes, un 1026 sans nom, et le cas réel — 33 paires, une seule carte).

### Point 114 — une même coupure dans deux cartes

**Constat.** Sur deux postes : « 3 coupure(s) brutale(s) sans écran bleu » (Kernel-Power 41, critique) et « 3 arrêt(s) inattendu(s) sans écran bleu associé » (événement 6008, avertissement), avec les mêmes dates (« Dernière occurrence : 12/10/2026 11:20 » dans les deux).

**Cause, lue dans le code.** Le commentaire d'`ArretsInexpliques` annonce des arrêts « restés SANS explication : ni écran bleu, ni coupure franche déjà signalée », mais le code n'écarte que les arrêts proches d'un écran bleu. **Corrigé le 21/10/2026.**

- `CoupuresFranches` : la définition d'une coupure franche (Kernel-Power 41 de code 0, sans écran bleu à moins de 5 minutes) est désormais partagée par les deux règles, au lieu d'être écrite dans l'une seulement.
- `ArretsInexpliques` écarte un 6008 journalisé à 15 minutes ou moins d'une coupure franche — la même fenêtre que pour l'événement 41 et l'écran bleu : les deux événements sont écrits au même redémarrage. Un 6008 sans coupure garde sa carte.
- **Rien de ce que la carte 6008 disait n'est perdu.** Quand des 6008 accompagnent les coupures, la carte des coupures le dit (« c'est la même coupure vue par deux journaux, comptée une seule fois ») et reprend la piste qu'elle seule portait : quelqu'un a maintenu le bouton d'alimentation — demander d'abord aux utilisateurs d'un poste partagé.
- Le verdict ne change pas de nature : ces arrêts restent comptés, par la carte des coupures, et un poste qui en a ne peut toujours pas être dit sain.
- Tests : deux de plus dans `PlantagesSansVidageTests` (le cas réel — trois paires, une seule carte, la phrase sur le bouton présente — et un 6008 sans coupure, qui garde sa carte).

### Point 115 — une mémoire saturée n'est pas une corruption du système

**Constat**, sur le diagnostic 1.9.1 d'un poste B760, le 21/10/2026 : une fois la carte WHEA ramenée à « avertissement » (point 112), le verdict est devenu « Cause la plus probable : LOGICIELLE (corruption système ou application) ». La seule carte critique est « Alerte préventive répétée (2×) : Mémoire virtuelle presque saturée : 99 % » (08/10 et 13/10), et la boîte à outils y propose « sfc /scannow », puis « DISM ». Même chose le 21/10 sur un autre poste, en 1.9.0 : verdict « LOGICIELLE » tiré de « Mémoire saturée : Windows a détecté l'épuisement de la mémoire virtuelle (2×) ».

**Cause, lue dans le code.** Les alertes `commit` et `exhaustion`, et la conclusion tirée de l'événement 2004, sont rangées dans la catégorie `Software`. Or cette catégorie porte deux choses fausses ici : le verdict « corruption système ou application », et l'indication de la boîte à outils « sfc /scannow puis DISM » — qui réparent des fichiers de Windows, pas un programme qui consomme toute la mémoire. C'est le même défaut que les points 101 et 107.

**Pourquoi ce n'est pas corrigé d'office.** La catégorie `Memory` existe, mais elle veut dire « la RAM physique » : elle ferait conseiller un diagnostic mémoire qui redémarre la machine, tout aussi faux. `None` retirerait le conseil faux, mais le verdict deviendrait « Pannes détectées — voir le détail ». La correction propre est une **catégorie de plus**, par exemple « Ressources » : verdict « SATURATION DE LA MÉMOIRE (un programme ou le fichier d'échange) », aucune réparation de Windows proposée, et la recommandation de la carte, qui est juste (fermer ce qui consomme, nommer les processus), mise en avant. Une catégorie touche aussi les libellés du rapport, le script de réparation et les résumés envoyés à la console : c'est un changement de comportement, à décider avec l'auteur.

**Décidé le 21/10/2026** (« go catégorie Ressources »). **Contexte donné par l'auteur** (corrigé par lui le même jour : une première version de cette ligne disait, à tort, que le poste servait à des élèves) : le poste concerné est celui d'une enseignante, fermé aux élèves. Elle y travaille avec beaucoup de logiciels, dont des logiciels de programmation, et en installe parfois pour les essayer. Un logiciel installé à l'essai, ou un programme en cours d'écriture qui consomme la mémoire sans la rendre, sont des causes plausibles. Le rapport n'a pas à trancher : il doit dire « saturation de la mémoire » et nommer les processus quand Windows les donne.

**Corrigé le 21/10/2026.**

- `FaultCategory.Resources`, ajoutée **en fin** d'énumération pour ne décaler aucune valeur existante. Aucun résumé envoyé à la console ne transporte la catégorie : rien à adapter côté console.
- Passent dans cette catégorie : les alertes `commit` et `exhaustion` de la surveillance, la conclusion tirée de l'événement 2004 (« Mémoire saturée : Windows a détecté l'épuisement de la mémoire virtuelle »), « Pression mémoire ÉLEVÉE en ce moment », « La virtualisation réserve N de RAM » et « Mémoire virtuelle SATURÉE juste avant le crash ».
- Verdict : « Cause la plus probable : SATURATION DE LA MÉMOIRE (un programme qui consomme trop, ou un fichier d'échange trop petit — ni une panne de Windows, ni une barrette de RAM) ». Libellé de carte : « Ressources ».
- Boîte à outils : aucune indication — elle n'a pas d'outil pour ce cas, et n'en proposer aucun vaut mieux que sfc. La recommandation de la carte (fermer ce qui consomme, limiter la virtualisation) reste la marche à suivre.
- Script de réparation : la section « Mémoire » (configuration du fichier d'échange, cas de la virtualisation WSL/Docker) est déclenchée par `Resources` au lieu de `Software` ; la section « Intégrité des fichiers système » (sfc, DISM) ne l'est plus par une saturation.
- Tests : `RessourcesTests` (le cas réel : verdict et catégorie ; le script parle de mémoire, sans sfc ni diagnostic mémoire ; le verdict en anglais) ; deux tests existants de `DiagnosticRulesTests` réécrits — ils attendaient `Software`, c'est-à-dire l'ancien comportement.

### Relevé, sans être un défaut

- **Deux cartes batterie sur un portable** : « usée — 79 % » (25 110 sur 31 920 mWh, 105 cycles) et « en bon état — 100 % » (72 150 sur 72 150 mWh, 60 cycles). **Réponse de l'auteur, 21/10/2026 : ce portable a bien deux batteries.** Ce n'est pas un défaut.
- **Le service de surveillance de FaultTracePC s'est arrêté une fois de manière inattendue** sur un poste (30/09/2026, 23:48). Une seule fois ; à regarder si cela se répète.
- **Plantages de Veyon** (`veyon-server.exe`, `veyon-worker.exe`) sur trois postes : un logiciel tiers, rien à corriger ici.
- **Restes de Trend Micro** sur un poste : `TmPreFilter` n'a pas pu démarrer 31 fois. Cohérent avec le retrait d'Apex One en cours.

---

## Point 111 — des couches de filtrage listées comme des cartes réseau

Relevé le 19/10/2026 dans le rapport de la VM d'essai (lot 4 de la 1.9.0) : la fiche « Cartes réseau » listait, comme des cartes à part, des lignes du type « …-WFP Native MAC Layer LightWeight Filter-0000 » et « …-QoS Packet Scheduler-0000 ». Elles ne faussaient aucune conclusion — elles n'étaient pas comptées comme physiques — mais elles noyaient les vraies cartes.

### Ce que les mesures du 20/10/2026 ont montré

- **Dans PowerShell 5.1, la liste est propre.** Sur le poste de l'auteur, `[System.Net.NetworkInformation.NetworkInterface]::GetAllNetworkInterfaces()` rend 9 cartes et la boucle locale, aucune couche de filtrage. Dans la VM, deux interfaces seulement, avec ou sans droits d'administrateur.
- **Fausse piste écartée : les droits d'administrateur.** Même résultat dans la VM avec et sans élévation.
- **Mesure impossible à refaire dans la VM** : elle avait été restaurée à son état « propre » juste après les mises à jour de Windows. PowerShell 7 n'y est pas installé.
- **La mesure qui a tranché : le rapport FaultTracePC du poste de l'auteur (20/10/2026, 14:35).** La fiche « Cartes réseau » y compte **84 lignes** : 19 interfaces — les 9 cartes que montre PowerShell 5.1, plus 10 interfaces cachées (cinq « WAN Miniport », « RAS Async Adapter », l'adaptateur du débogueur du noyau, « vSwitch (Default Switch) », un « Remote NDIS », une carte Realtek USB débranchée) — **puis 65 couches de filtrage** : WFP (deux sortes), QoS, Npcap, filtres de VirtualBox et de Fortinet, extension de commutateur Hyper-V. Le même appel, sur le même poste, rend donc sous **.NET 10** (FaultTracePC) les interfaces cachées et les couches de filtrage, et sous **.NET Framework** (PowerShell 5.1) ni les unes ni les autres. *(Correction du 21/10/2026 : ce paragraphe disait d'abord « les 9 mêmes cartes, puis une trentaine de couches ». C'était une lecture faite par Claude sur un extrait tronqué de la fiche ; le décompte complet est celui-ci, vérifié sur le même rapport.)* La cause précise, dans le code de .NET, n'a pas été cherchée.

### La correction

- **La forme, pas une liste de noms.** Windows nomme une couche « [nom de la carte]-[nom du filtre]-0000 » et la décrit « [nom du pilote]-[nom du filtre]-0000 ». Le nom et la description finissent donc par **le même morceau** « -[filtre]-0000 ». Une vraie carte n'a jamais cette fin commune. La règle (`NetworkCollector.EstCoucheDeFiltrage`) cherche cette fin commune ; elle ne dépend d'aucun nom de filtre, donc d'aucune liste à tenir à jour.
- **La carte de base n'a pas besoin d'être listée.** La règle ne regarde que la couche elle-même. *(Correction du 21/10/2026 : ce point disait d'abord que « Connexion au réseau local* 8 » et « vSwitch (Default Switch) » n'étaient pas rendues par .NET, et qu'une règle fondée sur le nom de la carte de base aurait donc échoué. C'est faux : ces deux interfaces figurent dans la fiche, plus bas que l'extrait lu ce jour-là. La règle retenue reste la bonne — elle ne dépend pas de l'ordre ni de la présence de la carte de base — mais pas pour la raison donnée.)*
- **Comptées, pas jetées.** `NetworkInfo.FilterLayerCount` garde leur nombre, et la fiche finit par « et N couche(s) de filtrage posée(s) sur ces cartes (pare-feu de Windows, QoS, capture réseau…) : ce ne sont pas des cartes, elles ne sont pas listées ».

**Fichiers touchés** : `Models.cs` (`NetworkInfo.FilterLayerCount`), `Collectors/NetworkCollector.cs` (`EstCoucheDeFiltrage`, appelée avant de créer une carte), `Report/HtmlReportGenerator.cs` (fiche « Cartes réseau »), `ReseauFauxPositifsTests.cs` — sept couches et neuf des vraies interfaces relevées dans le rapport réel, plus trois cas limites (fin numérotée d'un seul côté, fin numérotée sans nom de filtre, chaînes vides).

---

## Point 110 — un retour en arrière présenté comme une mise à jour

Relevé le 19/10/2026 dans le diagnostic 1.9.0 du poste de l'auteur, section « Évolution depuis le dernier scan » : « Pilotes mis à jour » listait un fichier passé de `10.0.26100.9549` à `10.0.26100.8875`. La version a **baissé** : ce n'est pas une mise à jour.

**Pourquoi c'est un défaut et pas un détail.** La comparaison ne regardait que si la version avait *changé*, jamais dans quel sens. Or un retour en arrière dit autre chose qu'une mise à jour : une mise à jour désinstallée, une restauration du système, ou un pilote remplacé par un plus ancien. Le ranger parmi les mises à jour cache cette information à qui lit le rapport.

**Corrigé le 20/10/2026.**

- Les deux numéros sont lus comme des **versions**, pas comme du texte, avec la fonction déjà utilisée par le comparateur de parc (`ParkComparator.NumeroDeVersion`). En texte, « 10.0.26100.10001 » passerait avant « 10.0.26100.9549 » ; en version, il passe après. Un suffixe comme « (WinBuild.160101.0800) » est ignoré.
- Une version qui baisse va dans une liste à part, `DriverDowngrades`, affichée sous « ↩️ Pilotes revenus à une version plus ancienne » (« Drivers back to an older version »), plafonnée à 12 lignes comme l'autre.
- Quand l'un des deux numéros ne se lit pas, le sens est inconnu : la ligne reste parmi les mises à jour, comme avant. Rien n'est conclu sans mesure.
- **Le point 55 ne change pas.** Un retour en arrière reste un *remplacement* : si deux versions différentes du pilote accusé ont planté avec la même signature, la version n'est pas en cause. Seul l'affichage sépare les deux listes.

**Fichiers touchés** : `Models.cs` (`ScanComparison.DriverDowngrades`), `Report/ScanHistory.cs` (`Compare`), `Report/HtmlReportGenerator.cs` (une ligne de plus dans « Évolution depuis le dernier scan »), `PlafondEtVersionsTests.cs` (quatre tests : retour en arrière, comparaison numérique et non textuelle, suffixe de construction, version illisible).

**Non traité, relevé en écrivant ce point** : deux chaînes différentes portant le même numéro (même version, suffixe différent) restent comptées comme une mise à jour. Jamais constaté ; à ne corriger que si un rapport le montre.

**La cause du retour en arrière sur le poste de l'auteur n'est pas établie.** Le correctif ne la cherche pas : il dit ce qui a été mesuré, dans le bon sens.

---

## Point 90 — un relevé annoncé toutes les 10 secondes, fait toutes les 12

Constaté le 10/10/2026 en ouvrant à distance la boîte noire d'un poste mis à
jour en 1.8.0 : les relevés tombent à 12:24:40, 12:24:51, 12:25:04, 12:25:16,
12:25:28… — un écart de **12 secondes environ**, alors que la fenêtre annonce en
tête « UN RELEVÉ TOUTES LES 10 SECONDES », et que les notes de la 1.7.1 le
disaient aussi.

**Cause, lue dans le code** : le service attend 10 secondes **après** chaque
relevé (`Task.Delay(SampleInterval)` en fin de boucle), et un relevé lui-même
prend du temps — lecture des capteurs, mémoire, et toutes les quelques fois la
liste des processus. L'intervalle réel est donc 10 secondes **plus** la durée du
relevé. Ce n'est pas une panne ; c'est une affirmation inexacte.

**Deux corrections possibles** : caler la boucle sur une horloge à 10 secondes
fixes (le texte redevient vrai), ou corriger le texte (« un relevé toutes les
10 à 15 secondes environ »).

**Décidé le 10/10/2026 par l'auteur : la première** — caler le service sur une
horloge fixe. **Après** la publication de la 1.8.0, pour ne pas toucher au
service d'un MSI déjà éprouvé. **Version fixée le 12/10/2026 : 1.8.1**, dernier lot.

**Lot 5 de la 1.8.1 — livré le 12/10/2026.** Dans `FlightRecorderService`, la
boucle `while … await Task.Delay(SampleInterval)` devient une boucle
`do … while (await horloge.WaitForNextTickAsync(…))` sur un `PeriodicTimer` de
10 secondes : le premier relevé part tout de suite, les suivants tombent sur
une horloge fixe, quelle que soit la durée du relevé. Si un relevé dépasse
10 secondes, `PeriodicTimer` ne rattrape qu'un seul battement, jamais une
rafale. L'arrêt du service passe toujours par l'annulation du jeton (même
`OperationCanceledException`, déjà interceptée). **Aucun test automatique** :
le service n'est pas référencé par le projet de tests. **À vérifier sur pièce**
après installation : dans la boîte noire, les heures des relevés doivent
avancer de 10 secondes (à une seconde près), et non plus de 12.

---

## Point 89 — voir qu'un pilote a disparu, et lequel

Question posée le 09/10/2026 : « sur un PC le pilote avait disparu — est-ce que
la correction permet de voir qu'un pilote est manquant et lequel ? »

**Demande notée le 09/10/2026, pour plus tard — rien n'est commencé** :
pouvoir **voir le matériel** de la machine, afin de savoir **si un pilote
manque** et **quel pilote est attendu**, c'est-à-dire au minimum **la marque**
du matériel concerné (NVIDIA, Intel, AMD…). C'est l'angle mort C ci-dessous,
complété par la lecture du code fabricant décrite dans « Le cas réel ».

**Réponse : non.** Le lot A du point 80 dit pourquoi le pilote fautif d'un écran
bleu n'est pas nommé ; il ne cherche pas de pilote manquant. Et en vérifiant le
code, le logiciel ne sait aujourd'hui voir un pilote disparu **par aucun
chemin**. Quatre angles morts, chacun constaté dans le code le 09/10/2026 :

| # | Angle mort | Où | Donnée déjà là ? |
|---|---|---|---|
| A | **Un pilote inscrit dont le fichier `.sys` a disparu est collecté… puis jeté sans un mot.** Le collecteur lit tous les pilotes inscrits (`Win32_SystemDriver`, quel que soit leur état), constate que le fichier n'existe pas (`File.Exists` faux), n'en lit donc pas la version — et le résumé d'historique écarte ensuite toute ligne sans version. | `DriverCollector`, `ScanHistory.Summarize` | **oui** |
| B | **La comparaison entre deux analyses ignore les pilotes apparus ou disparus.** Elle ne parcourt que les pilotes présents aujourd'hui, et saute ceux qu'elle ne retrouve pas hier (`continue`). Un pilote présent hier et absent aujourd'hui n'est jamais parcouru. | `ScanHistory`, comparaison des versions | **oui** |
| C | **Les périphériques sans pilote ou en erreur** — le point d'exclamation jaune du Gestionnaire de périphériques — ne sont pas lus du tout. | aucun collecteur | non |
| D | **L'événement 7026** (« les pilotes de démarrage suivants n'ont pas pu être chargés ») n'est pas collecté ; seuls 7000, 7001, 7031 et 7034 le sont. | `EventLogCollector` | non |

**A et B relèvent exactement du thème de la 1.8.0** : la donnée est collectée,
il manque de la dire. C et D demandent une lecture nouvelle.

**Angle mort A traité le 10/10/2026** par le lot 2a du point 85 : un pilote inscrit
dont le fichier manque est désormais signalé. B, C et D restent à faire.

**Le risque à ne pas courir : les faux positifs.** Sur une machine saine, des
pilotes inscrits sans fichier peuvent exister — restes d'un logiciel désinstallé,
composants optionnels jamais posés. Leur nombre sur un Windows sain n'est **pas
connu** à ce jour. Les signaler tous ferait crier le rapport sur une machine en
bonne santé, ce que la 1.6.1 a appris à ne plus faire. Avant d'écrire la règle,
il faut **mesurer** sur au moins une machine saine combien il y en a, et avec
quel mode de démarrage. L'intuition à vérifier : un pilote en démarrage
`Boot`, `System` ou `Auto` sans fichier est grave — Windows essaie de le
charger à chaque démarrage — tandis qu'un pilote `Manual` ou `Disabled` sans
fichier n'est qu'une inscription orpheline.

### Le cas réel qui motive ce point — angle mort C

Raconté par l'auteur le 09/10/2026, sur un poste qu'il connaissait : affichage
bloqué en basse résolution, impossible de la changer. Dans le Gestionnaire de
périphériques : un **matériel sans pilote** et **aucune carte graphique**. À
première vue on aurait pu croire à du matériel Intel ; l'auteur savait que
c'était du NVIDIA, a réinstallé le pilote depuis sa sauvegarde réseau, et tout
est revenu. FaultTracePC n'était pas installé sur ce poste.

**Ce que FaultTracePC aurait dit aujourd'hui sur ce poste — vérifié dans le
code, pas sur la machine** : **aucune conclusion**. Les cartes graphiques sont
lues (`Win32_VideoController` : nom, version et date du pilote, état) et
affichées telles quelles dans la carte « Cartes graphiques » des détails
techniques. Sur ce poste, on y aurait sans doute lu le nom de l'adaptateur
d'affichage de base de Microsoft — mais aucune règle ne le relève, et rien ne
dit de quel fabricant est la vraie carte.

**Ce qu'il faudrait pour répondre « il manque un pilote, et c'est du NVIDIA »** :

1. lire les périphériques en erreur avec leur **code de problème** (le code 28
   est « pilote non installé ») ;
2. lire l'**identifiant matériel** de chacun : il contient le code du
   fabricant, que Windows connaît même sans pilote — `VEN_10DE` NVIDIA,
   `VEN_8086` Intel, `VEN_1002` AMD. C'est ce qui aurait levé le doute
   Intel / NVIDIA ;
3. relever comme anomalie une carte graphique servie par l'adaptateur
   d'affichage de base de Microsoft.

**Mesure de référence sur une machine saine** (poste de l'auteur, 09/10/2026) :

- angle mort A : **zéro** pilote inscrit dont le fichier manque ;
- angle mort C : **un** périphérique en erreur, l'adaptateur réseau virtuel
  d'un client VPN, dont l'identifiant commence par `ROOT\` — un périphérique
  créé par un logiciel, pas une pièce de la machine. C'est exactement le faux
  positif à écarter : la règle ne devra retenir que les vrais bus matériels
  (`PCI\`, `USB\`, `HDAUDIO\`…), ou au moins classer à part les `ROOT\`.

Une seule machine saine ne suffit pas à fixer une règle ; elle suffit à montrer
que le filtre `ROOT\` est nécessaire.

**Une retombée qui vaut d'être notée.** L'angle mort A est celui qui aurait
répondu, le 24/09/2026, à la question « ai-je bien fini de désinstaller l'ancien
antivirus ? » si une inscription de pilote était restée derrière lui. Il
rejoint le point 85.

---

## Point 117 — mises à jour de sécurité des composants

Question de l'auteur, le 26/10/2026 : parmi les failles publiées ces derniers temps, qu'est-ce qui, dans ce que FaultTracePC utilise, devrait être mis à jour ?

### Inventaire, lu dans le dépôt ce jour-là

| Composant | Version utilisée | Livré avec le logiciel ? |
|---|---|---|
| Runtime .NET 10 | celui du SDK de la CI (`10.0.x`) au moment de la construction | **oui** : publication autonome (`--self-contained`), le runtime est DANS le MSI et le ZIP |
| `System.Management`, `System.Diagnostics.EventLog`, `System.DirectoryServices`, `Microsoft.Extensions.Hosting.WindowsServices` | 10.0.10 | oui |
| `LibreHardwareMonitorLib` | 0.9.6 | oui |
| WiX (outil de construction du MSI) | 6.0.2, extension UI seulement | non (outil de construction) |
| xUnit, `Microsoft.NET.Test.Sdk` | 3.2.2 / 18.8.1 | non (tests) |
| Actions GitHub | `checkout@v5`, `setup-dotnet@v5`, `upload-artifact@v6` | non (CI) |

### Ce qui a été trouvé

- **.NET : mises à jour de sécurité du 13/10/2026 (10.0.13), puis hors calendrier le 25/10/2026 (10.0.14).** Celle du 25/10 corrige CVE-2026-111497 (décompression Brotli) et re-publie deux correctifs que le 13/10 n'avait pas complètement réglés, dont CVE-2026-70197 (mémoire corrompue dans `SocketAsyncEventArgs`). Microsoft le dit explicitement : une application autonome doit être **reconstruite et republiée** — installer un runtime plus récent sur la machine ne met pas à jour celui qui est embarqué. **Windows Update ne corrige donc jamais le runtime de FaultTracePC.** La 1.9.2 a été construite le 23/10 : elle embarque au mieux la 10.0.13.
- **Exposition réelle, lue dans le code** : FaultTracePC n'utilise aucune API Brotli et n'active nulle part la décompression automatique de `HttpClient` — la faille Brotli ne le touche pas, d'après la description de Microsoft. Pour `SocketAsyncEventArgs`, la description publiée ne permet pas de conclure : le service de surveillance écoute avec `HttpListener` (http.sys, hors des sockets gérés), mais la console de parc et la vérification des mises à jour passent par `HttpClient`, qui s'appuie sur les sockets de .NET. **Non confirmé dans un sens ni dans l'autre.**
- **Paquets NuGet en 10.0.10** : en retard de quatre correctifs sur le runtime. Aucune faille propre à ces paquets n'a été trouvée ; les aligner sur 10.0.14 est de l'hygiène.
- **LibreHardwareMonitorLib 0.9.6** : dernière version publiée, et elle passe par PawnIO, pas par l'ancien pilote WinRing0 (vulnérable). Rien à faire.
- **WiX 6.0.2** : les failles connues (CVE-2024-29187, CVE-2024-29188) sont corrigées depuis 3.14.1 / 4.0.5, et la seconde ne concerne que l'extension Util, non utilisée. Rien à faire.

### Proposé par Claude, à décider avec l'auteur

- Une **1.9.3 de maintenance** : paquets passés à 10.0.14, reconstruction sur le runtime 10.0.14, aucune autre modification.
- Une **règle** : reconstruire après chaque mise à jour de sécurité mensuelle de .NET (deuxième mardi du mois), puisque rien d'autre ne mettra à jour le runtime embarqué.

**Décidé le 26/10/2026** (« go 1.9.3 et je valide la règle mensuelle »).

### La règle mensuelle, telle qu'elle s'applique

Chaque mois, après la mise à jour de sécurité de .NET (deuxième mardi ; Microsoft publie parfois aussi hors calendrier, comme le 25/10/2026) :

1. lire l'annonce de Microsoft (`dotnet/announcements`, ou le blog .NET) et noter ici les failles et la nouvelle version 10.0.x ;
2. passer les quatre bibliothèques Microsoft à cette version **après avoir vérifié qu'elle existe sur nuget.org** pour chacune — une bibliothèque n'est pas toujours republiée, et une version absente fait échouer la restauration ;
   - **et** écrire cette version dans `build/dotnet-embarque-minimum.txt` (ajouté le 10/12/2026, voir plus bas « 1.13.1 ») : la construction échoue si le .NET embarqué est plus ancien ;
3. reconstruire et publier une version de maintenance (numéro du dernier chiffre), sans rien d'autre dedans ;
4. vérifier sur le fichier installé que `coreclr.dll` porte bien la nouvelle version de .NET (voir plus bas).

**Rappel automatique créé le 26/10/2026** (tâche planifiée « FaultTracePC : contrôle mensuel des mises à jour de sécurité .NET », le 15 de chaque mois à 8 h 50, heure de Paris — le 15 tombe toujours après le deuxième mardi). Elle cherche les annonces .NET du mois, compare avec la dernière release et les `.csproj` du dépôt public, vérifie les versions sur nuget.org, et dit s'il faut préparer une version de maintenance. Elle ne modifie rien. Première exécution : 15/11/2026. **Première exécution, le 15/11/2026** : alerte reçue par l'auteur (contenu exact non lu par Claude) ; contrôle refait par Claude le même jour — seule mise à jour de novembre : .NET 10.0.15 (Patch Tuesday du 10/11/2026), **déjà embarquée dans la 1.12.0** (vérifié par l'auteur le 12/11 sur le MSI publié : `coreclr.dll` 10,0,1526,…), et les quatre bibliothèques Microsoft déjà en 10.0.15 dans les `.csproj` : **rien à faire ce mois-ci**. *Piège relevé* : la page `releases.md` du dépôt dotnet/core affichait encore 10.0.12, en retard sur l'annonce officielle du blog .NET — se fier au blog .NET et aux notes de version, pas à ce tableau. Prochaine mise à jour .NET prévue le mardi 08/12/2026, contrôle automatique le 15/12/2026.

### 1.9.3 — préparation, 26/10/2026

- **Ce qui a été vérifié sur nuget.org avant de changer les versions** : `System.Management`, `System.Diagnostics.EventLog`, `System.DirectoryServices` et `Microsoft.Extensions.Hosting.WindowsServices` existent toutes en 10.0.14 (publiées le 25/10/2026). *Fausse piste notée* : une première lecture des pages de `System.Diagnostics.EventLog` et `System.DirectoryServices` les donnait arrêtées à 10.0.13 ; la page de chaque version 10.0.14 existe pourtant, et `Microsoft.Extensions.Logging.EventLog` 10.0.14 exige `System.Diagnostics.EventLog` ≥ 10.0.14. Les avoir laissées en 10.0.13 aurait déclenché une erreur de « rétrogradation de paquet » (NU1605) à la restauration.
- **Comment vérifier le .NET embarqué** : la construction locale du 23/10/2026 (`dist\FaultTracePC`) porte un `coreclr.dll` en **10.0.13** — c'est le SDK installé sur le poste de l'auteur qui décide de la version embarquée dans une construction locale, et la CI prend le SDK le plus récent (`dotnet-version: '10.0.x'`). Sur un poste installé : `(Get-Item "C:\Program Files\FaultTracePC\coreclr.dll").VersionInfo.ProductVersion` doit commencer par 10.0.14. **Corrigé le 11/11/2026** : c'est faux tel quel — `ProductVersion` ne s'écrit pas « 10.0.x » mais comme la version de fichier, par exemple `10,0,1526,53008 @Commit: …` pour la 10.0.15 (relevé sur le MSI 1.11.0 publié). Lire le **troisième nombre** : ses deux premiers chiffres donnent le correctif (`1426` → 10.0.14, `1526` → 10.0.15).

### 1.13.0 — mise à jour de sécurité de .NET du 08/12/2026

- **Annonce lue le 09/12/2026** (rappel du 22/11, déclenché le 09/12 à 18:40) : [blog .NET, « .NET and .NET Framework December 2026 servicing updates », 08/12/2026](https://devblogs.microsoft.com/dotnet/dotnet-and-dotnet-framework-december-2026-servicing-updates/) — nouvelle version **10.0.16** (et 11.0.1). 23 failles visent .NET 10 : 8 le cœur de .NET (dont CVE-2026-133293, exécution de code à distance), 2 Microsoft QUIC, 1 l'outil NuGet du kit de développement seulement (CVE-2026-136567), 12 ASP.NET Core seulement. Aucune ne nomme WPF ni WinForms. Trois paquets hors du cœur sont à mettre à jour d'après l'annonce (`Microsoft.AspNetCore.Grpc.JsonTranscoding`, `System.Security.Cryptography.Cose`, `System.Net.Http.WinHttpHandler`) : **aucun n'est utilisé par FaultTracePC**. Le cœur de .NET étant embarqué dans le MSI et le ZIP, la reconstruction est nécessaire (règle mensuelle ci-dessus).
- **Vérifié sur nuget.org le 09/12/2026, avant de changer les versions** : les quatre bibliothèques existent en **10.0.16**, publiées le 08/12/2026. *Piège noté* : la page principale de `Microsoft.Extensions.Hosting.WindowsServices` n'affichait pas la 10.0.16 dans sa liste des versions (liste tronquée, « Loading failed ») ; sa page directe `…/Microsoft.Extensions.Hosting.WindowsServices/10.0.16` existe bien. Toujours ouvrir la page directe de la version avant de conclure qu'elle manque.
- **Écrit le 09/12/2026 (go de l’auteur le même soir)** : `FaultTracePC.Core.csproj` et `FaultTracePC.Monitor.csproj`, les six références passent de 10.0.15 à 10.0.16. Rien d'autre dans ce lot. Cette mise à jour part dans la 1.13.0 avec les points 130, 131, 120 et 88 — pas de version de maintenance séparée, la 1.13.0 étant prête.


### 1.13.1 — le .NET de la 1.13.0 n'était pas le bon (10/12/2026)

- **Constat** : la 1.13.0, publiée le 09/12/2026 pour la mise à jour de sécurité du 08/12/2026, embarque **.NET 10.0.15** (`coreclr.dll` en `10,0,1526,53008` sur le poste de l'auteur, installé depuis le MSI publié — empreinte identique à celle de la release). Détail : ligne 1.13.0 du tableau des versions.
- **Go de l'auteur le 10/12/2026** (« je tiens à la sécurité et avoir un logiciel fiable où les utilisateurs peuvent avoir confiance ») pour : lot 1, un garde-fou dans la CI ; lot 2, une 1.13.1 qui ne contient QUE la reconstruction sur .NET 10.0.16 ; puis correction de la page de la release 1.13.0 et de palisser.fr. Les deux incohérences relevées le même soir (écrans bleus anciens comptés par le rapport du parc ; anciennes alertes de température comptées « critiques » par la console) restent pour plus tard, sur avis de Claude.
- **Lot 1, écrit le 10/12/2026** :
  - `build/dotnet-embarque-minimum.txt` (nouveau) : `10.0.16` ;
  - `build/Verifier-DotNetEmbarque.ps1` (nouveau) : lit `coreclr.dll` dans `dist\FaultTracePC`, en tire la version de .NET (troisième nombre divisé par 100 : 1526 → 15) et **échoue** si elle est plus ancienne que le minimum ; il échoue aussi si `coreclr.dll` manque ou si le fichier du minimum est illisible ;
  - `.github/workflows/publication.yml` : étape « Afficher le .NET installé » (`dotnet --list-sdks`, `dotnet --list-runtimes`) juste après setup-dotnet — pour qu'on sache, la prochaine fois, quel SDK a été pris — et étape « Vérifier le .NET embarqué » juste après la publication des exécutables, AVANT le MSI et la release ;
  - `.github/workflows/installeur.yml` : les deux mêmes étapes, pour voir le garde-fou échouer avant de poser un tag plutôt qu'après.
  - **Non exécuté chez Claude** (pas de PowerShell dans son environnement) : le premier passage du travail « Construction de l'installeur », déclenché par ce commit (dossier `build/`), est le vrai essai — il doit afficher « .NET embarqué : 10.0.16 » et réussir.
  - Une construction **locale** (`installer\build-msi.ps1` sur le poste de l'auteur) n'appelle pas ce contrôle : elle embarque le .NET du SDK du poste, et sert aux essais, jamais à la publication.
- **Contrôle mensuel du 15/12/2026** (première exécution avec les consignes complétées ; compte rendu dans le Projet, document `claude/controle-mensuel-2026-12.md`, collé par l'auteur) : **rien à faire** — la 1.13.1 est déjà sur .NET 10.0.16, aucune 10.0.17 ni mise à jour hors calendrier depuis le 08/12 ; `build/dotnet-embarque-minimum.txt` = 10.0.16 et `global.json` justes ; bibliothèques Microsoft à jour ; LibreHardwareMonitorLib 0.9.6 reste la dernière stable. Nouvelles versions **sans urgence** (aucune faille signalée) : xunit.v3 4.0.4 et xunit.runner.visualstudio 4.0.2 (versions majeures, tests seulement), Microsoft.NET.Test.Sdk 18.13.0, actions setup-dotnet v6 et upload-artifact v7 (écartée au point 33), checkout v7 ; WiX 7.0.1 toujours en attente de la lecture de sa licence. Limites dites par la tâche : page des releases GitHub non relue en direct, pages des actions lues en copies du 27/10 au 24/11. Hors FaultTracePC, pour le parc : mise à jour .NET Framework du 08/12 (faille déjà exploitée, CVE-2026-142748) et mise à jour Windows d'urgence du 10/12 (IIS, CVE-2026-105519), à installer toutes les deux.
- **Tâche planifiée mensuelle complétée le 12/12/2026** (go de l'auteur le même soir ; même identifiant, même horaire : le 15 à 8 h 50, heure de Paris, prochaine exécution le 15/12/2026) : elle lit aussi `build/dotnet-embarque-minimum.txt` et `global.json` ; quand une nouvelle version de sécurité de .NET 10 est sortie, elle compte `build/dotnet-embarque-minimum.txt` parmi les fichiers à changer (sinon le garde-fou continue de n'exiger que l'ancienne version) ; elle rappelle les deux vérifications qui ont attrapé l'erreur de décembre (étape « Vérifier le .NET embarqué » de la CI, puis `coreclr.dll` sur un poste installé : 1626 = 10.0.16, 1726 = 10.0.17) ; elle demande d'ouvrir la page de la version EXACTE de chaque bibliothèque sur nuget.org (liste de la page principale parfois incomplète, constaté le 09/12/2026). Elle ne modifie toujours rien.
- **Premier passage réel, 10/12/2026 au soir** (commit `48ea72f`, travail « Construction de l'installeur » n° 52, journal relevé par l'auteur) : **rouge, et c'est le garde-fou qui l'arrête** — « .NET embarqué : 10.0.15 (coreclr.dll 10,0,1526,53008 …) — minimum attendu : 10.0.16 ». Le script fonctionne (lecture de la version, comparaison, message). **Conséquence importante** : plus d'un jour après la mise à jour du 08/12, et alors que les métadonnées de Microsoft annonçaient le 10.0.16 dès le 09/12 au soir (copie lue à 22:49 UTC), la CI construit TOUJOURS avec .NET 10.0.15. L'hypothèse « métadonnées en retard au moment du tag » ne suffit donc pas à expliquer le défaut de la 1.13.0 ; cause à établir avec la sortie de l'étape « Afficher le .NET installé » (SDK et runtimes présents sur la machine de GitHub), demandée à l'auteur. Tant que ce n'est pas réglé, aucune 1.13.1 ne peut être publiée — le garde-fou l'empêche.
- **CAUSE ÉTABLIE le 10/12/2026** (sortie de l'étape « Afficher le .NET installé » du travail n° 52, copiée par l'auteur) : la machine de GitHub porte, outre le SDK 10.0.405 installé par setup-dotnet (celui du .NET 10.0.16), **un SDK 11.0.100 préinstallé** dans l'image Windows — avec, entre autres, les runtimes 10.0.15 et 10.0.16. Or, sans fichier `global.json`, « le SDK le plus élevé installé est utilisé », y compris d'une version majeure plus récente (documentation Microsoft, page global.json) : c'est donc le SDK **11**.0.100 qui a construit FaultTracePC, et pour une application .NET 10 publiée en autonome il a embarqué le .NET 10.0.15 — celui qu'il connaissait. Le dernier maillon (« le SDK 11.0.100 associe .NET 10.0.15 à une application .NET 10 ») est **déduit du résultat** (`coreclr.dll` en 10.0.15), non lu dans une documentation. Le réglage `dotnet-version: '10.0.x'` de setup-dotnet était donc respecté : il installait bien le bon SDK, qui n'était simplement pas celui utilisé. **Fausse piste notée** : l'hypothèse « métadonnées de Microsoft en retard au moment du tag », avancée le même jour, était fausse.
- **Correction, écrite le 10/12/2026** (défaut constaté, dans le cadre du go du même jour) : `global.json` (nouveau, à la racine du dépôt) — `"version": "10.0.100"`, `"rollForward": "latestFeature"`, `"allowPrerelease": false`. D'après la documentation Microsoft, `latestFeature` « utilise la bande de fonctionnalités et le correctif les plus élevés installés » **pour la même version majeure et mineure** (10.0), et échoue s'il n'en trouve aucun : le SDK 10.0 le plus récent installé est pris, jamais un SDK 11. Rien à mettre à jour chaque mois dans ce fichier : setup-dotnet installe le SDK 10.0 le plus récent, et `global.json` oblige à s'en servir ; le garde-fou vérifie le résultat. Valable aussi sur le poste de l'auteur (tout SDK 10.0 convient). Les fichiers de la CI ne changent pas.
- **Vérification prévue** : `global.json` ne déclenche pas « Construction de l'installeur » (filtré sur `installer/`, `build/` et son propre fichier) : l'auteur le lance à la main (bouton « Run workflow ») ; l'étape « Vérifier le .NET embarqué » doit afficher 10.0.16.
- Sources : [global.json overview — Microsoft Learn](https://learn.microsoft.com/en-us/dotnet/core/tools/global-json) ; [Self-contained deployment runtime roll forward — Microsoft Learn](https://learn.microsoft.com/dotnet/core/deploying/runtime-patch-selection) (« selects the latest version installed as part of the SDK on the publishing machine »).

---

## Point 116 — exporter les journaux de Windows (.evtx)

### D'où vient l'idée

Le 23/10/2026, l'auteur a demandé la différence entre FaultTracePC et **Pulse** (Regncreative, licence MIT, sorti en octobre 2026) : un lecteur moderne du journal d'événements de Windows, en lecture seule, qui sait ouvrir un fichier `.evtx` exporté depuis un autre PC. Comparaison faite ce jour-là : Pulse répond à « qu'est-ce que Windows raconte ? », FaultTracePC à « pourquoi ce PC plante, et que faire ? » — les deux se complètent.

Question suivante de l'auteur : le rapport HTML ou le `.evtx`, lequel vaut mieux ? Réponse donnée : **le rapport HTML**, sans hésiter, sur un parc — il contient l'analyse et tout ce que le journal n'a pas (écrans bleus, santé des disques, températures, boîte noire, pilotes, réseau). Le `.evtx` n'est que la matière première : complet et non tronqué, mais sans aucune conclusion. Il garde deux usages — une personne qui ne peut ou ne veut rien lancer d'autre, et un événement plus ancien que 90 jours ou un message que le rapport a coupé à 600 caractères.

### Ce que l'auteur a arrêté, le 23/10/2026

- **Une option.** Un bouton ; si personne ne clique, rien ne se passe.
- **Le clic exporte** les journaux en `.evtx`, pour qu'on les analyse avec **la personne de son choix**.
- **Des avertissements, avant l'export** :
  - ce fichier n'est **pas un diagnostic** : il ne contient ni les écrans bleus, ni la santé des disques, ni les températures, ni la boîte noire — le rapport de FaultTracePC reste ce qu'il faut envoyer en premier ;
  - **bien choisir la personne** : le fichier contient beaucoup d'informations sur la machine et ceux qui s'en servent.

### Proposé par Claude, à valider avant d'écrire une ligne

- **Où** : dans la boîte à outils (🧰 Outils), « 📤 Exporter les journaux Windows (.evtx) ». Pas dans la fenêtre principale : c'est un geste rare.
- **Quels journaux** : **Système** et **Application**. Pas **Sécurité** : il contient les ouvertures de session de chacun — trop personnel, et inutile au diagnostic.
- **Quelle période** : la même que l'analyse (30 jours par défaut, 90 au plus), par une requête de temps passée à `wevtutil epl` — moins de données confiées, et la même fenêtre que le rapport.
- **Lisible sur un autre PC** : chaque fichier est ensuite archivé avec `wevtutil archive-log` (`al`), qui joint les textes des messages. Sans cela, un `.evtx` ouvert ailleurs affiche souvent « la description de l'événement est introuvable » pour les logiciels qui ne sont pas installés sur l'autre PC.
- **Où il est écrit** : un dossier daté dans `Documents\FaultTracePC`, ouvert dans l'Explorateur à la fin. **Rien n'est envoyé** : c'est l'utilisateur qui transmet, à qui il veut.
- **Ce que l'avertissement nomme concrètement** (et non « des informations personnelles » en général) : le nom de la machine, des noms de comptes et des chemins du type `C:\Users\prénom.nom`, les logiciels installés et désinstallés, les périphériques USB branchés, des noms de réseaux, des dates et heures d'utilisation.
- **Confirmation** : une fenêtre qui dit tout cela, avec « Exporter » et « Annuler », Annuler par défaut.

### Validé par l'auteur, le 23/10/2026

| Proposition | Décision |
|---|---|
| Emplacement : boîte à outils, « 📤 Exporter les journaux Windows (.evtx) » | **validé** |
| Journaux : Système et Application, jamais Sécurité | **modifié** : deux choix proposés à l'utilisateur — ① Système et Application ; ② journal Sécurité, **avec un garde-fou** : l'utilisateur valide en connaissance de cause |
| Période : 30 ou 90 jours | **complété** : 30 jours, 90 jours, **ou le journal complet**, avec un avertissement — fichier gros, donc compliqué à envoyer, et peut-être inutile parce que les données sont trop anciennes |
| Lisible sur un autre PC (`wevtutil archive-log`) | **validé** |
| Rien n'est envoyé, dossier daté ouvert dans l'Explorateur | **validé** |
| L'avertissement nomme concrètement le contenu | **validé** |
| Confirmation « Exporter » / « Annuler », Annuler par défaut | **validé** |
| Version | **1.9.2**, avec le point 115 (la 1.10.0 reste entièrement à winget) |

**Proposé pour le garde-fou du journal Sécurité** (à confirmer au lot 2) : une case à cocher, non cochée, dont le texte dit ce que l'utilisateur accepte — « Je sais que ce fichier contient les ouvertures de session de toutes les personnes qui utilisent ce PC, et je le confie à quelqu'un de confiance » ; tant qu'elle n'est pas cochée, « Exporter » reste grisé. Sur un poste partagé, ce journal contient les connexions d'autres personnes que celle qui exporte. Pour le journal complet : la taille actuelle de chaque journal est lue sur le disque et affichée **avant** l'export (`ExportJournaux.TailleDuJournal`), plutôt que « le fichier peut être gros ».

### Lot 1 — le cœur, sans interface, livré le 23/10/2026

- `src/FaultTracePC.Core/ExportJournaux.cs` : le choix des journaux (`JournauxAExporter` : `SystemeEtApplication`, `Securite`) ; la requête de période passée à `wevtutil export-log /q` (30 jours = 2 592 000 000 ms ; aucune requête pour le journal complet) ; l'archivage `wevtutil archive-log` pour la langue de la session et l'anglais ; le dossier `Documents\FaultTracePC\Journaux_<machine>_<date>` ; la taille actuelle d'un journal ; l'export lui-même, qui ne lève pas et rend chaque échec pour que la fenêtre le dise. Un échec de l'archivage garde le fichier exporté et dit qu'il sera moins lisible ailleurs.
- `tests/FaultTracePC.Tests/ExportJournauxTests.cs` : les fonctions pures seulement — aucun test ne lance wevtutil.

**Validé par l'auteur le 23/10/2026** : le garde-fou du journal Sécurité (case à cocher, « Exporter » grisé tant qu'elle ne l'est pas) et l'affichage de la taille réelle avant un export complet. L'auteur a aussi laissé Claude améliorer le texte des avertissements s'il le jugeait utile.

### Lot 2 — la fenêtre et le bouton, livrés le 23/10/2026

- `src/FaultTracePC.App/ExportJournauxWindow.xaml` et `.xaml.cs` (nouveaux) ; tous les textes sont posés par le code, dans les deux langues — aucun texte en dur dans le XAML.
- Bouton « 📤 Exporter les journaux Windows (.evtx) » dans le groupe « Consoles Windows utiles » de la boîte à outils, à côté de l'Observateur d'événements, avec une bulle d'aide (`L.ToolExportLogs`, `L.ToolExportLogsTip`). Après un export, la barre d'état de la boîte à outils dit où les fichiers ont été écrits.
- Ordre de la fenêtre : ce qu'elle fait (rien n'est envoyé) ; **« Ce n'est pas un diagnostic »**, avant tout choix ; le choix des journaux (Système et Application par défaut) ; la période (30 jours par défaut) ; pour le journal complet, la taille réelle de chaque journal lue sur le disque ; **à qui confier ces fichiers** ; la case du journal Sécurité ; « Annuler » (par défaut) et « Exporter ».
- **Ce qui a été ajouté aux avertissements validés**, comme l'auteur l'avait permis :
  - **ne pas les déposer sur un forum ou un site public** — c'est là qu'on demande souvent « postez vos journaux », et n'importe qui pourrait les lire ; **un fichier envoyé ne se reprend pas** ;
  - pour le journal Sécurité : chaque ouverture et fermeture de session, avec le nom du compte et l'heure — **et, sur un PC partagé, celles des autres personnes**, pas seulement celles de qui exporte ;
  - pour le journal complet : beaucoup de messageries refusent les pièces jointes au-delà de 20 à 25 Mo ; et « si tu n'as pas de raison précise, préfère 30 ou 90 jours » ;
  - l'option Sécurité dit elle-même qu'elle est « rarement utile à un diagnostic ».
- Pendant l'export, la fenêtre est figée et le dit (« un journal complet peut demander plusieurs minutes ») ; l'export tourne hors de l'interface. À la fin, le dossier s'ouvre dans l'Explorateur. Un export partiel l'annonce avec ses réserves ; un échec complet laisse la fenêtre ouverte pour réessayer.
- Deuxième verrou dans le code : même si le bouton était actif par erreur, le journal Sécurité ne s'exporte pas sans la case cochée.

**Essai du 23/10/2026 sur le poste de l'auteur** (version portable construite après le lot 2, CI verte) — six captures d'écran :

- le bouton apparaît dans « Consoles Windows utiles », à côté de l'Observateur d'événements ;
- par défaut : « Système et Application » et « 30 derniers jours », « Exporter » actif ;
- « Sécurité » choisi : la case apparaît, la phrase sur les sessions des autres personnes s'ajoute à l'avertissement, « Exporter » est grisé ; case cochée : « Exporter » redevient actif ;
- « journal complet » : l'encadré affiche la taille réelle — « Sécurité : 20 Mo » ;
- export « Système et Application, 30 jours » : dossier `Journaux_<poste>_2026-10-23_1105` ouvert dans l'Explorateur, avec `System.evtx` (7,06 Mo), `Application.evtx` et le sous-dossier `LocaleMetaData` ; `System.evtx` ouvert dans l'Observateur d'événements (« Journaux enregistrés ») : 11 246 événements, messages lisibles. L'ouverture sur **un autre PC** reste à faire.

**Défaut constaté sur ces captures, corrigé le même jour** : grisé par le garde-fou, le bouton « Exporter » devenait presque illisible — texte blanc sur le fond clair d'un bouton désactivé. Cause : couleur de fond et texte blanc posés en valeurs **locales** sur le bouton ; une valeur locale l'emporte sur l'apparence « désactivé ». Correction : un style partagé `BoutonPrincipal` dans `App.xaml` — texte blanc posé par le style, gabarit qui passe à un fond gris-bleu (#D5DCE5) et un texte foncé (#4A5868) quand le bouton est désactivé ; le fond reste réglable bouton par bouton (le survol l'assombrit par l'opacité au lieu de le remplacer). Appliqué au bouton « Exporter » et au bouton rouge de `ConfirmationChiffreeWindow` (« taper le nombre pour confirmer »), qui commence lui aussi désactivé : même construction, donc même défaut, même s'il n'a pas été photographié. **D'autres boutons blancs sur fond de couleur existent** (console de parc, boîte noire, réparation guidée…), désactivés seulement quelques instants pendant une opération : non constaté, non touché.

**Relevé par l'auteur le même jour, dans `git status`** : `Journaux_<poste>_2026-10-23_1105/` apparaissait comme fichier non suivi. Le dossier d'export est `Documents\FaultTracePC` — qui, sur le poste de l'auteur, **est** le dépôt (c'est déjà pour cela que `.gitignore` écarte les rapports et `parc.json`). Un `git add .` aurait publié des journaux pleins de noms de comptes et d'heures d'utilisation. Corrigé : `.gitignore` écarte `Journaux_*/` et `*.evtx`, avec la raison.

**Essais du 23/10/2026, suite** : version portable reconstruite — « Exporter », grisé par le garde-fou, est désormais lisible (fond gris-bleu, texte foncé). `System.evtx` exporté, copié sur une autre machine (une VM Windows 10) et ouvert dans son Observateur d'événements : 11 246 événements, messages lisibles. *Limite de cet essai* : l'événement affiché vient d'un composant de Windows, présent aussi sur la VM ; il ne prouve pas à lui seul que les textes joints (`LocaleMetaData`) servent pour un logiciel absent de l'autre machine (VirtualBox, Fortinet…). À regarder si un destinataire signale des descriptions introuvables.

**Point 116 terminé le 23/10/2026.**

---

## Point 88 — réveiller un poste depuis la console

Demandé le 05/10/2026. **Noté pour plus tard, rien n'est commencé.** Les choix d'interface sont arrêtés et le code de l'autre outil a été comparé le même jour : le jour où ce point sera ouvert, il n'y aura plus qu'à écrire.

### Ce qui est demandé

Pouvoir démarrer un poste éteint par le réseau (Wake-on-LAN) depuis la console,
**sans passer par un déploiement**. L'adresse MAC vient :

- du **serveur DHCP du domaine**, interrogé pour le poste visé ;
- ou d'un **fichier CSV**, comme le fait déjà l'autre outil d'administration de
  l'auteur.

### Ce qui existe déjà — et c'est presque tout

Le réveil n'est pas à écrire : il est **dans le script de déploiement depuis sa
première version**, et il a été éprouvé sur le parc réel le 21/09/2026.

| Brique | État |
|---|---|
| Envoi du paquet de réveil, choix de la carte réseau, attente de la réponse | **fait** — `Send-Reveil` |
| Recherche de l'adresse MAC : DHCP, puis CSV, puis cache ARP | **fait** — `Get-MacDuPoste` |
| Mode « ne fait QUE réveiller », sans copie ni installation | **fait** — paramètre `-ReveilSeulement` du script (choix 4 du menu quand on le lance à la main) |
| Réglage du serveur DHCP dans la console | **fait** — point B du 21/09/2026 |
| Réglage de l'annuaire d'adresses MAC, transmis au script | **fait** — point C du 21/09/2026 |
| **Un bouton dans la console pour s'en servir** | **manque** |

La console sait « Vérifier » et « Déployer ». Elle ne sait pas « Réveiller » :
aujourd'hui, pour allumer un poste sans rien y installer, il faut lancer le
script à la main. **Ce point est donc un travail d'interface, pas de moteur.**

### Décidé le 05/10/2026

| Question | Réponse |
|---|---|
| Où mettre le bouton | **dans les deux onglets** : Inventaire, sur les postes cochés, à côté de « Vérifier » et « Déployer » ; Supervision, sur le poste sélectionné |
| Confirmation avant d'allumer plusieurs postes | **oui** — même principe que le déploiement : on annonce le nombre avant, pas après |
| De l'autre outil, que reprendre | **uniquement le réveil**, rien d'autre |

### Redemandé le 19/10/2026 — un poste ou une sélection

L'auteur a redemandé ce point le soir de la publication de la 1.9.0 : « réveiller un pc ou une sélection de pc en mode WoL ». La décision du 05/10/2026 disait « Supervision, sur le poste sélectionné » : à cette date, la Supervision ne savait sélectionner qu'un poste. Depuis la 1.9.0 (points 93 et 94), elle sait sélectionner plusieurs postes (Ctrl+clic, Maj+clic) et elle a un menu au clic droit. La demande se lit donc ainsi, à confirmer le jour où le point est ouvert :

- une entrée « Réveiller » dans le menu du clic droit de la Supervision, qui agit sur **tous les postes sélectionnés** ;
- dans l'Inventaire, sur les postes cochés, comme décidé le 05/10/2026 ;
- au-delà d'un poste, une confirmation qui annonce le nombre avant d'allumer, comme le déploiement ;
- le compte rendu dit, poste par poste, d'où vient l'adresse MAC ou laquelle des trois sources a manqué ;
- le défaut de `Update-LigneCsv` décrit plus bas est corrigé **avant**, puisqu'un réveil de plusieurs postes réécrit le fichier plusieurs fois.

Placement proposé le 19/10/2026, non décidé : après le bloc winget (1.10.0), qui a déjà été décalé deux fois. Raison : le réveil n'est pas bloquant aujourd'hui — l'autre outil d'administration de l'auteur réveille déjà les postes, et le script de déploiement sait le faire seul (`-ReveilSeulement`).

### Redemandé le 17/11/2026 — une raison concrète

En lisant le rapport du parc du 17/11/2026 (08:15), qui ne comparait que 6 postes sur 12 parce que la salle était éteinte, l'auteur rappelle que c'est pour cela qu'il voulait le réveil dans FaultTracePC : **générer le rapport du parc quand la salle est allumée**, condition pour que la carte du point 126 puisse apparaître.

**Le moteur est éprouvé de nouveau sur le parc réel** (journal de déploiement du 16/11/2026, 08:37, lancé par la console) : six postes de la salle, éteints, réveillés par le script — adresse MAC obtenue du serveur DHCP, paquet envoyé depuis le portable de l'auteur **en Wi-Fi** (même plage d'adresses que la salle, paquet diffusé à toute la plage), « Le poste a répondu après le réveil » pour les six. Ce qui manque est toujours le bouton de la console, et la correction préalable de `Update-LigneCsv` (ci-dessous).

### Lot 1 — `Update-LigneCsv` garde les colonnes qu'il ne connaît pas — ÉCRIT le 22/11/2026

Troisième dans l'ordre de travail du 17/11/2026, après le point 130 et le lot A élargi du point 120 (CI verte des deux). Correction préalable décidée le 19/10/2026 (« corrigé AVANT » le bouton).

**Écrit** (`scripts/Deployer-FaultTracePC.ps1`, fonction `Update-LigneCsv`, avec un commentaire qui en donne la raison) : les colonnes sont lues dans l'en-tête du fichier d'adresses MAC (Nom et MAC ajoutées si elles manquent) ; toutes les lignes sont réécrites avec toutes les colonnes ; la ligne du poste garde ses autres valeurs (IP, Date… restent telles qu'elles étaient — rien n'est inventé), et un poste nouveau les a vides. Le fichier garde son encodage (UTF-8 avec marque d'ordre des octets), ses fins de ligne Windows, et le reste du script est inchangé.

**Vérification** : PowerShell n'est pas disponible dans l'environnement de Claude (et les postes ont PowerShell 5.1) ; le script n'a donc pas pu y être exécuté. Essai transmis à l'auteur : extraire la fonction du script et la faire tourner sur un fichier d'essai **temporaire** à quatre colonnes, en vérifiant que les colonnes IP et Date restent sur toutes les lignes quand le poste mis à jour arrive en tête après le tri. **Fait par l'auteur le 22/11/2026, réussi** : après l'ajout d'un poste nouveau arrivant en tête et la mise à jour d'un poste existant, le fichier d'essai garde ses quatre colonnes sur toutes les lignes ; le poste nouveau a IP et Date vides, le poste mis à jour garde les siennes ; fichier d'essai effacé ensuite. **CI verte le 22/11/2026** (commit `90d0536`).

### Lot 2 — le journal dit d'où vient l'adresse MAC ; la console sait lire un réveil — ÉCRIT le 22/11/2026

**Écrit** :
- `scripts/Deployer-FaultTracePC.ps1`, fonction `Get-MacDuPoste` : une ligne de journal « mac » — « ok » avec la source (`dhcp`, `fichier`, `arp`), ou « info » avec les sources consultées sans résultat (`dhcp:non-renseigne`, `dhcp:sans-bail`, `dhcp:injoignable`, `fichier:absent`, `fichier:sans-ligne`, `arp:rien`). Des jetons invariants : la console les met en phrases dans sa langue. Jamais « echec », pour ne pas devenir l'échec décisif d'un déploiement (c'est l'étape du réveil qui échoue juste après). Aucune autre ligne du script changée ; la fonction ne renvoie toujours que l'adresse (les ajouts n'écrivent rien sur la sortie).
- `ParkDeployment.cs` : `EtapeAdresseMac` (« mac »), `PrefixeReveil` (« reveil_ », pour le nom du journal d'un réveil) et `VerdictDuReveil` — pour chaque poste : déjà allumé ; réveillé, avec la source de l'adresse ; pas réveillé, adresse MAC introuvable, avec les sources qui ont manqué ; pas réveillé, signal envoyé sans réponse (réveil réseau désactivé dans le BIOS, ou autre réseau : le signal ne traverse pas les routeurs) ; inconnu de l'annuaire ; aucune trace. Lit aussi les journaux d'un script plus ancien, sans ligne « mac ».
- `tests/…/ReveilTests.cs` (nouveau, 9 tests, séquences de lignes réelles).
- Vérifié chez Claude : 974 cas réussis, mêmes 21 échecs d'environnement qu'avant ; un séparateur « ; » d'abord écrit hors de `Lang.T` a été relevé par le test de traduction et corrigé avant livraison. Le script n'a pas pu être exécuté (pas de PowerShell chez Claude) : vérifié à la lecture ; il sera éprouvé au premier réveil.

**CI verte le 22/11/2026** (commit `9327d1b`).

### Lot 3 — le bouton « Réveiller » — ÉCRIT le 22/11/2026

**Écrit** :
- `App/ParkWindow.Reveil.cs` (nouveau) : `BtnInvReveiller_Click` (Inventaire, postes **cochés**) et `MnuReveiller_Click` (Supervision, clic droit, postes **sélectionnés** — Ctrl+clic, Maj+clic) ; le travail commun `ReveillerAsync` : au plus 100 postes ; stratégie d'exécution des scripts constatée, jamais contournée ; **au-delà d'un poste, confirmation qui annonce le nombre** et rappelle que rien n'est installé ni modifié, que le signal ne traverse pas les routeurs, et — si ni serveur DHCP ni fichier d'adresses n'est renseigné — que le réveil risque d'échouer ; script lancé en mode `-ReveilSeulement` avec le serveur DHCP et le fichier d'adresses pris dans l'onglet Inventaire, la langue de la console, un journal `reveil_aaaa-mm-jj_hhmmss.jsonl` jamais écrasé, et une fenêtre PowerShell qui attend une touche ; compte rendu par `VerdictDuReveil` : dans l'Inventaire, colonne d'état poste par poste ; dans la Supervision, bilan dans la barre d'état et détail poste par poste au survol. Le code de vérification d'une ligne d'Inventaire (`Verdict`, qui sert à l'aperçu du déploiement) n'est pas touché par un réveil.
- `App/ParkWindow.xaml` : bouton « ⏰ Réveiller la sélection » après « Vérifier la sélection » ; entrée « ⏰ Réveiller le(s) poste(s) sélectionné(s) » au clic droit, après « Actualiser ce poste ».
- `App/L.cs` : `ParkInvWake`, `ParkInvWakeTip`, `ParkMenuWake` (français et anglais) ; `App/ParkWindow.Inventaire.cs` : le bouton est grisé pendant un travail de l'Inventaire, comme les autres.
- **Vérifié chez Claude** : l'interface WPF ne se compile pas dans son environnement (Linux) ; le nouveau fichier a été compilé contre le vrai noyau, avec de simples substituts pour les éléments de la fenêtre — aucune erreur ; tests de traduction (code et XAML) réussis ; 974 cas, mêmes 21 échecs d'environnement. C'est la CI qui compile l'application entière.
- **Essai réel à faire par l'auteur, au travail** (le signal ne traverse pas les routeurs : pas depuis le domicile) : un poste éteint, clic droit → Réveiller (sans confirmation) ; puis plusieurs postes (confirmation avec le nombre) ; puis l'Inventaire. Attendu : « réveillé (adresse MAC : serveur DHCP) » ou « déjà allumé » poste par poste, et le rapport du parc généré ensuite, salle allumée.
- **CI verte le 22/11/2026** (commit `0046b4b`) : l'application entière compile.
- **Essai réel le 23/11/2026, au travail** (console lancée depuis le code, la console installée étant la 1.12.0) : 1) **un poste** éteint, réveillé — journal : adresse MAC obtenue du serveur DHCP, ligne « mac / ok / dhcp » écrite, « réveillé puis joignable » ; 2) **neuf postes** d'un coup : **huit réveillés** (sources : serveur DHCP pour tous), **un pas réveillé** — signal envoyé, « pas de réponse après 90 s » ; ce même poste n'avait déjà pas répondu au réveil du 12/11/2026 au soir : cause à chercher sur le poste lui-même (réveil réseau désactivé dans son micrologiciel — BIOS —, ou poste sur un autre réseau virtuel — VLAN — que celui de la console ; non vérifié). Les lignes « mac » du lot 2 sont bien écrites ; la phrase que donne la console pour ce poste (« signal envoyé, pas de réponse — réveil réseau désactivé dans le BIOS, ou poste sur un autre réseau ») correspond à ce que dit le journal. 3) **Rapport du parc** généré ensuite (07:35), salle allumée : **10 postes comparés sur 12** (contre 6 le 17/11 salle éteinte) — les deux absents : le poste qui ne s'est pas réveillé et le PC du domicile de l'auteur ; la carte du point 126 réapparaît. But du point 88 atteint.
- **Suite le 06/12/2026** : le poste qui ne s'est pas réveillé le 12/11 ni le 23/11 **va être remplacé** — devenu trop capricieux, selon l'auteur. La cause du non-réveil (BIOS ou réseau virtuel) ne sera donc pas cherchée : rien à corriger dans FaultTracePC, la phrase de la console pour ce cas reste juste.
- Les cartes « divergence de version » de pilotes AMD figurent encore dans ce rapport : attendu — les postes ont toujours la 1.12.0, qui ne transmet pas la liste des pilotes chargés (point 130) ; elles disparaîtront après le déploiement de la 1.13.0 et un diagnostic de chaque poste.

**En attendant le bouton** : le script peut être lancé seul en mode réveil (`-ReveilSeulement`, avec le fichier des postes et le serveur DHCP réglés dans la console). **Refusé par l'auteur le 17/11/2026** : « je ne vais pas utiliser un script de déploiement […] pour démarrer un PC où le logiciel est déjà installé, pour faire un scan » — c'est le bouton de la console qui est voulu. Placement du point 88 : décision attendue.

### Ce que la lecture de l'autre outil a appris

Son code de réveil a été lu le 05/10/2026 pour le comparer à celui-ci. Les deux
sont cousins : la recherche dans le DHCP de l'autre outil est **reprise de ce
script-ci**, son commentaire le dit.

| | Ce logiciel | L'autre outil |
|---|---|---|
| Recherche de l'adresse MAC | DHCP, puis CSV, puis cache ARP | DHCP, puis son CSV, puis un `postes.csv` trouvé dans ses dossiers, puis **saisie à la main** |
| Colonnes du CSV | `Nom;MAC` | `Nom;MAC;IP;Date` |
| Séparateur | point-virgule | point-virgule |
| D'où vient le CSV | écrit après une réponse du DHCP | écrit **aussi** chaque fois qu'un poste ALLUMÉ est examiné |
| Envoi du paquet | par la carte qui mène au poste, à défaut toutes | par toutes les cartes |
| Cibles et ports | diffusion du sous-réseau puis `255.255.255.255`, ports 9 et 7 | les mêmes |

**En lecture, les deux fichiers sont compatibles tels quels.** Même séparateur,
mêmes noms de colonnes `Nom` et `MAC` ; les colonnes en plus sont ignorées, la
casse du nom ne compte pas, et l'adresse est acceptée sous n'importe quelle
écriture puisque seuls ses chiffres hexadécimaux sont gardés. Il n'y a donc
**aucun format à apprendre** : le champ « Annuaire d'adresses MAC » peut déjà
désigner le fichier de l'autre outil.

**En écriture, non — et c'est un défaut à corriger AVANT de les brancher
ensemble.** `Update-LigneCsv` réécrit le fichier entier avec une ligne neuve qui
n'a que deux colonnes. Or PowerShell 5.1 décide des colonnes d'un CSV d'après
**la première ligne qu'il écrit** : si le poste réveillé est le premier dans
l'ordre alphabétique, le fichier ressort avec `Nom;MAC` seulement, et les
colonnes `IP` et `Date` de **toutes** les autres lignes sont perdues. Si un
autre poste est premier, rien n'est perdu. Un défaut qui ne se produit qu'une
fois sur plusieurs est le pire à retrouver après coup.

À faire en même temps que le bouton : `Update-LigneCsv` doit **conserver les
colonnes qu'il ne connaît pas** — relire l'entête existant, et écrire la ligne
neuve avec les mêmes colonnes, vides là où il n'a rien à mettre.

**Deux idées de l'autre outil qui valent d'être reprises**, à décider le moment
venu :

- **Apprendre l'adresse d'un poste quand il est allumé.** C'est ce qui rend
  l'autre outil indépendant du DHCP. Ici ce serait encore plus simple : la
  console interroge déjà chaque poste supervisé à chaque relève, et le service
  qui lui répond connaît sa propre carte réseau. Un poste supervisé une fois
  serait réveillable ensuite **sans serveur DHCP du tout** — ce qui compte pour
  qui n'a pas de DHCP Windows, puisque la recherche actuelle ne sait interroger
  que celui-là. C'est un ajout au protocole entre le poste et la console : une
  décision à part, pas un détail du bouton. À concilier avec le choix du
  19/09/2026 de ne jamais **afficher** l'adresse MAC.
- **La saisie à la main en dernier recours**, avec contrôle de la forme. Quand
  les trois sources n'ont rien, la console pourrait demander l'adresse au lieu
  de renvoyer vers un fichier à modifier.

### Les limites connues, à ne pas redécouvrir

- **Le paquet de réveil ne traverse pas les routeurs.** Un poste sur un autre
  sous-réseau que la console ne sera pas réveillé. Constaté et écrit le
  21/09/2026 ; le script le rappelle à chaque envoi.
- **Un portable en Wi-Fi ne se réveille pas** par ce moyen.
- **Le BIOS et la carte réseau doivent l'autoriser** : un poste a résisté le
  21/09/2026 alors que son adresse était trouvée et le paquet envoyé.
- **Interroger le DHCP demande d'y avoir accès** : gestion à distance ouverte
  sur le serveur, et droit de lire les baux. Sans cela, le CSV est la seule
  source — d'où l'intérêt de garder les deux.

### Sa place dans le découpage

C'est une fonction de **parc**. Elle relève donc du point 79 : le jour où le
mode parc deviendra une fonctionnalité facultative du paquet, ce bouton en fera
partie et n'apparaîtra pas chez un particulier.

---

## Deux publics, un seul paquet — décision du 21/09/2026

**Le constat qui ouvre la question.** Depuis la 1.7.1, le logiciel ne s'adresse
plus à un seul public. Un particulier veut diagnostiquer sa machine ; un
administrateur veut piloter un parc. Ce sont deux besoins, deux niveaux de
risque et deux craintes différentes — et aujourd'hui ils reçoivent le même
paquet, avec la console de parc, ses ports, son secret maître et
`System.DirectoryServices.dll` que le particulier n'emploiera jamais.

### Ce qui a été décidé

**Le mode parc devient une fonctionnalité facultative du paquet**, posée à
l'installation par le même mécanisme que le raccourci du Bureau — celui qui
existe déjà (`ADDLOCAL=Main,DesktopShortcutFeature`).

- un particulier installe et ne voit **jamais** l'onglet de parc ;
- un administrateur ajoute la fonctionnalité par une option de ligne de commande,
  ce qui convient aussi à un déploiement par stratégie de groupe ;
- **un seul paquet, un seul numéro de version, une seule construction, une seule
  série de tests.**

Le reste du problème — des notes de version qui parlent de parc à quelqu'un qui
n'en a pas — se règle dans le texte et non dans le paquet : deux sections
distinctes dans les notes et dans l'article, l'une pour la machine seule, l'autre
pour le parc.

**Quand :** pas tout de suite. La 1.7.1 a trois jours d'usage réel. Cette
décision attend une version ultérieure, sans date.

**Question de l'auteur le 10/10/2026** : « la 1.8.0 demandera-t-elle à
l'installation d'activer le mode parc ? ». **Réponse : non, pas en l'état.** Le
contenu de la 1.8.0 est arrêté aux points 80 à 87 ; ce point (79) reste « version
ultérieure, sans date ». La 1.8.0 garde donc le mode parc **inclus comme en
1.7.1**. Précision au passage : la décision ne prévoit pas une **question** posée
pendant l'installation, mais une **fonctionnalité absente par défaut**, ajoutée
par une option de ligne de commande (déploiement, stratégie de groupe). Décision
de l'auteur attendue : l'ajouter à la 1.8.0, ou la laisser à plus tard.

**Réponse de l'auteur, même jour** : d'accord sur le fond — un particulier n'a
pas besoin du mode parc ; la version n'avait simplement pas été fixée. Deux
exigences : **le mode parc déjà en place sur les postes ne doit pas être
perdu** ; et il trouverait pratique de pouvoir **l'activer à l'installation**.

**Ce que dit l'installateur actuel, vérifié dans `installer/FaultTracePC.wxs`** :
l'installation interactive affiche **déjà** la liste des fonctionnalités avec
des cases à cocher (`WixUI_FeatureTree` — c'est là qu'apparaît le raccourci du
Bureau). Une fonctionnalité « Mode parc » y apparaîtrait donc comme **une case
à cocher pendant l'installation**, non cochée par défaut — ce que l'auteur
souhaite — **et** resterait pilotable en silencieux par `ADDLOCAL` pour un
déploiement. Les deux formes ne s'opposent pas : c'est le même mécanisme.

**Le piège à traiter le jour venu, noté pour ne pas l'oublier.** À une mise à
jour, Windows Installer reporte l'état des fonctionnalités qui existaient dans
l'ancienne version. Or en 1.7.1 le parc fait partie de « Main » : une nouvelle
fonctionnalité « Mode parc », absente par défaut, **ne serait pas posée** sur un
poste mis à jour — il sortirait de la supervision sans prévenir. Il faudra que
l'installateur détecte un poste déjà en mode parc et coche la fonctionnalité
d'office, puis l'éprouver sur un vrai poste du parc avant toute publication.
Comportement exact de la migration à **vérifier** dans la documentation de WiX
et à l'essai, pas à supposer.

**Version décidée le 10/10/2026 par l'auteur : la 1.9.0**, juste après la 1.8.0
et avant winget (qui passe en 1.10.0). Motif : winget ouvre le logiciel au
grand public ; il vaut mieux que le mode parc y soit déjà facultatif.

### Plan du point 79 — lot 0 (lecture seule), 17/10/2026

Rien n'est codé à ce stade. Ce qui suit vient de la lecture du code et de
l'installateur actuels ; les décisions marquées « à valider » attendent l'auteur.

**Ce qu'est le « mode parc » aujourd'hui, vérifié dans le code.** Ce ne sont pas
une, mais deux choses distinctes, qui ne vivent pas au même endroit :

1. **Le côté poste client** — le service de surveillance ouvre son API en
   lecture seule **si et seulement si** `C:\ProgramData\FaultTracePC\remote.json`
   dit `"Mode": "Client"` (`RemoteConfig`, `TelemetryService`). Ce fichier est
   écrit par `FaultTracePC.Cli.exe --configure-remote` (étape « mise en mode
   parc » du script de déploiement, qui pose aussi la règle de pare-feu) ou par
   la fenêtre « Réseau ». **L'installateur ne le crée ni ne le supprime** : il
   survit déjà aux mises à jour.
2. **Le côté administrateur** — les boutons « Parc » (console) et « Réseau »
   (`RemoteConfigWindow`) de la fenêtre principale, toujours visibles.

L'installateur (`installer/FaultTracePC.wxs`) n'a que deux fonctionnalités :
`Main` (obligatoire : fichiers, service, raccourcis) et `DesktopShortcutFeature`.
L'interface `WixUI_FeatureTree` affiche déjà l'arbre avec des cases. Le script de
déploiement installe par `msiexec /i … /qn FTPCLANG=…`, **sans `ADDLOCAL`**.
`MajorUpgrade` est en place, avec `AllowSameVersionUpgrades="yes"`.

**Proposition (à valider) — D1 : la fonctionnalité ne gouverne que l'interface
d'administration.** Une fonctionnalité « Mode parc » (absente par défaut) pose
une valeur de registre sous `HKLM\SOFTWARE\FaultTracePC` ; l'application lit
cette valeur pour afficher ou non les boutons « Parc » et « Réseau ». **Le
service, lui, continue de n'obéir qu'à `remote.json`.** Conséquence voulue : un
poste client déjà en mode parc **ne peut pas** sortir de la supervision à cause
de cette fonctionnalité, quelle que soit la façon dont il est mis à jour — le
piège noté plus haut disparaît par construction au lieu d'être rattrapé par
une migration. Option écartée : faire dépendre l'API du service de la
fonctionnalité — c'est exactement ce qui ferait perdre la supervision à un
poste mis à jour sans la case.

**D2 — mise à jour depuis une 1.8.x ou plus ancienne (à valider).** Proposé :
toute mise à jour depuis une version qui ne connaissait pas la fonctionnalité
la **coche d'office** (condition de niveau sur la détection d'une mise à
jour). Rien ne disparaît chez personne ; seule une **installation neuve** l'a
absente par défaut. Variante plus fine, non retenue d'emblée : ne la cocher que
si `remote.json` existe — mais un administrateur qui n'utilise que la console
n'a pas forcément ce fichier, et le perdrait.

**D3 — affichage de « Réseau » sur un poste client sans la fonctionnalité (à
valider).** Proposé : si `remote.json` dit « Client », le bouton « Réseau » reste
visible même sans la fonctionnalité — un poste exposé sur le réseau doit pouvoir
le montrer à qui s'assoit devant.

**D4 — la version portable (ZIP), qui n'a ni installateur ni registre (à
valider).** Proposé : elle garde la console visible, comme aujourd'hui — c'est
l'outil de l'administrateur sur clé USB. Il faut donc que `Main` pose aussi une
valeur « installé par le MSI », pour distinguer « portable » de « installé sans
la case ».

**D5 — hors de ce point, noté pour plus tard.** `System.DirectoryServices.dll`
reste dans `Main` : déplacer des fichiers d'une fonctionnalité à l'autre ajoute
un risque de mise à jour pour un gain de quelques centaines de kilo-octets.

**À vérifier dans la documentation et à l'essai, pas à supposer.**

- `MigrateFeatureStates` reporte l'état des fonctionnalités **de même nom** que
  dans la version installée, et **ne s'exécute pas si la propriété `Preselected`
  est posée** (documentation Microsoft, page « MigrateFeatureStates Action »).
  Ce que Windows Installer fait d'une fonctionnalité **nouvelle** lors d'une
  mise à jour n'y est pas écrit : c'est la condition de niveau (D2) qui doit en
  décider, et c'est à éprouver.
- Si une ligne de commande passe `ADDLOCAL=Main` (forme publiée sur palisser.fr
  pour se passer du raccourci du Bureau), la fonctionnalité « Mode parc »
  **ne sera pas posée**. Avec D1, le poste reste supervisé ; seuls les boutons
  d'administration disparaissent. La documentation devra donner la forme
  `ADDLOCAL=Main,ParkFeature`.

**Essais à faire avant toute publication de la 1.9.0.**

| Cas | Attendu |
|---|---|
| Installation neuve interactive, case laissée vide | ni « Parc » ni « Réseau » |
| Installation neuve interactive, case cochée | « Parc » et « Réseau » présents |
| Installation neuve silencieuse `/qn` | sans mode parc |
| Installation neuve silencieuse `ADDLOCAL=ALL` | avec mode parc |
| Mise à jour 1.8.1 → 1.9.0 interactive, poste de l'auteur | console toujours là |
| Mise à jour 1.8.1 → 1.9.0 par le déploiement de la console, poste client | toujours « surveillance active », boîte noire distante ouverte, `remote.json` inchangé |
| Mise à jour 1.8.1 → 1.9.0 silencieuse `ADDLOCAL=Main`, poste client | toujours supervisé (D1) ; boutons d'administration absents |
| Mise à jour 1.9.0 → version suivante | l'état choisi (avec ou sans) est conservé |
| Désinstallation | `remote.json` laissé en place, comme aujourd'hui |
| Version portable | console visible (D4) |

**Décisions de l'auteur, 17/10/2026** : D1, D2, D3 et D4 **validées** ; la
forme `ADDLOCAL=Main,ParkFeature` à publier partout où `ADDLOCAL=Main` l'est
aujourd'hui **validée**. D5 n'appelait pas de décision : c'est un report
(`System.DirectoryServices.dll` reste dans `Main`), noté pour qu'il ne soit pas
pris pour un oubli.

**Découpage proposé une fois les décisions prises** — lot 1 : la lecture de
l'état (Core, testée) et l'affichage conditionnel des boutons ; lot 2 :
l'installateur (fonctionnalité, valeurs de registre, condition de mise à jour) ;
lot 3 : notes, article, et la forme `ADDLOCAL` corrigée partout où elle est
publiée ; puis les essais du tableau sur de vrais postes.

**Lot 1 — livré le 17/10/2026.**

- **Trouvé en préparant ce lot, vérifié dans `installer/FaultTracePC.wxs`** :
  la fonctionnalité `Main` pose **déjà** une valeur
  `HKLM\Software\Cry-stof\FaultTracePC\Installed = 1` (composant des
  raccourcis). Le plan du lot 0 prévoyait une valeur « installé par le MSI »
  pour distinguer la version portable (D4) : la réutiliser aurait **caché la
  console à tous les postes en 1.8.x** dès l'arrivée de ce code, puisqu'ils ont
  `Installed` sans avoir la case. D'où deux valeurs **nouvelles**, sous la même
  clé : `ParkFeatureManaged` (posée par `Main` d'un installateur qui connaît la
  case — lot 2) et `ParkFeature` (posée par la fonctionnalité « Mode parc » —
  lot 2).
- `Core/ModeParc.cs` : la décision, testable — console visible si la case n'est
  pas gérée (portable, ou installateur antérieur) ou si elle est cochée ;
  « Réseau » visible avec la console ou si le poste est en mode Client (D3) ;
  lecture du registre dans la vue 64 bits, registre illisible traité comme une
  version portable.
- `MainWindow` : `AppliquerModeParc()` au démarrage et après la fenêtre
  « Réseau ».
- **Aucun changement visible tant que le lot 2 n'est pas fait** : aucun
  installateur ne pose encore `ParkFeatureManaged`, donc tout reste affiché.
- Quatorze tests (`ModeParcTests`).

**Lot 2 — livré le 17/10/2026 (installateur, `installer/FaultTracePC.wxs`).**

- Nouvelle fonctionnalité `ParkFeature`, « Mode parc (administration d'un
  parc) », `Level="1000"` : non cochée en installation interactive, non
  installée en silencieux ; installée par la case, `ADDLOCAL=Main,ParkFeature`
  ou `ADDLOCAL=ALL`. Elle pose `ParkFeature = 1`.
- `Main` pose désormais `ParkFeatureManaged = 1` (composant
  `ParkFeatureManagedRegistry`).
- **D2** : `<Level Value="1" Condition="WIX_UPGRADE_DETECTED AND NOT
  PARKFEATUREMANAGED" />`. `PARKFEATUREMANAGED` est lue dans le registre par
  `AppSearch`, **avant** le retrait de l'ancienne version : absente sur une
  1.8.x ou plus ancienne, la case est cochée d'office ; présente (mise à jour
  depuis une 1.9.0 ou plus récente), la condition ne joue pas et c'est le report
  d'état de Windows Installer qui décide. **Pourquoi ne pas s'en tenir à
  `WIX_UPGRADE_DETECTED`** : une mise à jour 1.9.0 → 1.9.x aurait recoché la
  case chez qui l'avait décochée, si le report d'état ne s'appliquait pas.
- Le script de déploiement de la console n'est **pas** modifié : un poste de
  salle installé neuf en 1.9.0 n'a pas besoin des boutons d'administration (D1),
  et un poste mis à jour depuis la 1.8.x les garde (D2).
- Cinq tests (`InstallateurModeParcTests`) lisent le `.wxs` et vérifient qu'il
  pose exactement les valeurs que lit `ModeParc`, que la fonctionnalité est
  absente par défaut et que la condition de mise à jour est en place.
- **Rien de tout cela n'est encore éprouvé** : la construction du MSI et le
  tableau d'essais restent à faire.

**Premier essai, 17/10/2026, bac à sable Windows** (MSI construit à partir du lot
2, numéro encore 1.8.1) : installation neuve interactive — l'arbre des
fonctionnalités montre « Mode parc (administration d'un parc) » **non cochée** ;
après installation, la fenêtre principale n'a **ni « Parc » ni « Réseau »**,
le reste est intact (analyse, surveillance active, boîte noire, outils, « Je ne
sais pas ce que j'ai »). Premier cas du tableau : **conforme**. L'auteur a
trouvé long l'affichage du premier écran de l'assistant d'installation ; cause
non établie — la recherche de registre ajoutée est une lecture unique, peu
probable comme cause. À départager en lançant, dans le bac à sable, le MSI
1.8.1 publié : s'il est aussi lent, ce n'est pas ce lot. **Précision de l'auteur, même jour** : sur une vraie machine, l'installation n'est pas lente — la lenteur tient au bac à sable. Confirmé le même jour : le MSI **1.8.1 publié**, lancé dans le bac à sable, y est tout aussi lent — et le bac à sable s'est ensuite **arrêté de lui-même** (« L'environnement Bac à sable Windows s'est arrêté de manière inattendue », code `0x80370106`). Ce MSI s'installe sans problème sur les postes réels : ni la lenteur ni l'arrêt ne sont imputables à FaultTracePC. Piste non vérifiée : un fil du forum ElevenForum relie des arrêts identiques du bac à sable, après installation de logiciels, à la mise à jour Windows KB5124010 ; un seul témoignage, sans confirmation de Microsoft. **Écartée pour le poste de l'auteur le même jour** : `Get-HotFix -Id KB5124010` ne trouve pas cette mise à jour ; la cause de l'arrêt reste inconnue. **Conséquence pour les essais du point 79** : le bac à sable n'est pas fiable pour une séance longue (installer la 1.8.1 puis la mettre à jour) ; une machine virtuelle Hyper-V avec points de contrôle (retour à l'état d'avant en un clic) convient mieux pour les mises à jour. **Mise en place le même jour par l'auteur** : machine virtuelle Hyper-V sous Windows 10 (environnement d'évaluation proposé par Microsoft), avec points de contrôle.

**Premier essai dans cette machine virtuelle, 17/10/2026 — échec, cause établie le même jour (voir le paragraphe suivant).** Installation de la **1.8.1 publiée** (téléchargée depuis GitHub dans la machine) : message de Windows Installer « Échec du démarrage du service FaultTracePC — Surveillance temps réel (FaultTracePCMonitor) ». La machine est un **Windows 10 Entreprise d'évaluation, build 19041 d'origine (version 2004, décembre 2019), sans mises à jour**. Fait vérifié, sans être encore la cause démontrée : la liste officielle des systèmes pris en charge par .NET 10 (`dotnet/core`, `release-notes/10.0/supported-os.md`) ne cite, pour Windows 10, que les éditions **21H2 (E), 21H2 (IoT), 1809 (E) et 1607 (E)** — pas la 2004, et pas non plus la 22H2 grand public. **Question ouverte pour plus tard** : palisser.fr annonce « Windows 10 et 11 » ; officiellement, .NET 10 ne couvre Windows 10 qu'en éditions longue durée. À décider : le dire sur la page, ou vérifier par l'essai qu'un Windows 10 22H2 à jour fait tourner le logiciel. Les avertissements au téléchargement et au lancement viennent de l'absence de signature numérique (déjà connue, écrite dans les notes de version), pas de la machine.

**Cause établie, 17/10/2026.** Le service lancé à la main dans la machine
virtuelle s'arrête aussitôt sur : « Fatal error. Your Windows doesn't fully
support CET. Please install all available Windows updates. » Le journal
Application montre le même arrêt toutes les six secondes environ (redémarrages
du service), `.NET Runtime`, code `0x80131506`, `KERNELBASE.dll` 10.0.19041.1202.
**CET** (Control-flow Enforcement Technology) est une protection du processeur
contre le détournement de l'exécution ; depuis .NET 9, les exécutables produits
par .NET sont déclarés compatibles CET (documentation Microsoft, « CET supported
by default »), et un Windows 10 2004 sans mises à jour ne la prend pas
entièrement en charge. **Ce n'est pas un défaut de FaultTracePC, et la 1.8.1
n'est pas en cause** : c'est la combinaison .NET 10 + Windows très ancien non mis
à jour. Le message de Windows Installer (« vérifiez que vous disposez de
privilèges suffisants ») est trompeur : il le dit pour tout service qui ne
démarre pas.

**Option notée, NON retenue** : `<CETCompat>false</CETCompat>` dans les projets
ferait tourner le logiciel sur ces Windows-là, au prix d'une protection de
sécurité retirée sur toutes les machines. Un poste à ce point en retard de
mises à jour a un problème plus urgent que FaultTracePC. Préférable : dire
« Windows 10 ou 11 à jour » sur palisser.fr. À trancher par l'auteur.

**Suite décidée par l'auteur** : nouvelle machine virtuelle sur le dernier
Windows 11, pour reprendre les essais du point 79.

**Essais sur la machine virtuelle Windows 11 (dernière version, à jour), 17/10/2026.**
L'auteur confirme que l'installation y est bien plus fluide que dans le bac à
sable. Points de contrôle « Windows propre » et « 1.8.1 ».

| Cas | Résultat |
|---|---|
| 1.8.1 publiée installée | « Parc » et « Réseau » présents — conforme |
| Mise à jour 1.8.1 → MSI du lot 2 (interactive) | rien ne change à l'écran : console et « Réseau » toujours là — **D2 conforme** |
| Installation de maintenance « Modifier », fonctionnalité « Mode parc » retirée | l'arbre la montrait installée ; une fois retirée, « Parc » et « Réseau » disparaissent — **conforme** |
| Nouvelle construction du MSI (nouvel identifiant de produit), installée par-dessus le poste sans mode parc | traitée comme une mise à jour, pas comme une réparation ; « Mode parc » **non coché** dans l'arbre, ni « Parc » ni « Réseau » après installation ; registre : `Installed = 1`, `ParkFeatureManaged = 1`, **pas** de `ParkFeature` — **conforme** (la case décochée survit à la mise à jour) |
| Poste 1.8.1 passé en mode Client (`--configure-remote`), puis mis à jour en silencieux avec `ADDLOCAL=Main` (forme publiée aujourd'hui) | `remote.json` intact (« Client », même jeton) ; port 58620 en écoute après la mise à jour ; registre sans `ParkFeature` — **D1 conforme** : le poste reste supervisé sans la case. Comme prévu au plan, `ADDLOCAL=Main` **ne pose pas** la case même en venant d'une 1.8.x : la condition de D2 ne joue que sans liste explicite. **D3 conforme** (capture du 17/10/2026) : « Réseau » visible, « Parc » absent |

Note sur cet essai : juste après `--configure-remote`, le port 58620 n'était
**pas encore** en écoute. Ce n'est pas un défaut : la commande l'annonce
elle-même (« le service prend cette configuration en compte dans les
30 secondes »), et la vérification a été faite aussitôt.

| Désinstallation silencieuse (`/x … /qn`) du poste en mode Client | `remote.json` **conservé** ; service `FaultTracePCMonitor` supprimé ; clé `HKLM\Software\Cry-stof\FaultTracePC` **supprimée** — conforme |
| Installation neuve silencieuse (`/qn`) | registre : `Installed = 1`, `ParkFeatureManaged = 1`, pas de `ParkFeature` — conforme (la commande elle-même n'a pas été recopiée, mais la clé, absente juste avant, est réapparue sans la case) |
| Ajout silencieux par `ADDLOCAL=ALL` | `ParkFeature = 1` — conforme |

| Version portable construite à partir du code actuel (`build\publish.ps1 -Zip`), dézippée et lancée sur un Windows propre, sans MSI | « Parc » et « Réseau » présents — **D4 conforme**. (La version portable du 10/10/2026, antérieure au lot 1, n'aurait rien prouvé : elle affiche tout dans tous les cas.) |

**Bilan du tableau d'essais, 17/10/2026** : **tous les cas sont conformes** sur
Windows 11, D1 à D4 compris.

**Lot 3 — documentation, livré le 17/10/2026.**

- `docs/DEPLOIEMENT.md` : deux lignes au tableau des variantes
  (`ADDLOCAL=Main,ParkFeature`, `ADDLOCAL=ALL`) et un paragraphe « Le mode parc,
  à partir de la 1.9.0 » — ce que la case gouverne, les règles de mise à jour,
  le piège d'`ADDLOCAL=Main`, le comportement du déploiement par la console.
- `installer/FaultTracePC.wxs` : les exemples `ADDLOCAL` du commentaire de
  l'interface d'installation complétés.
- `installer/build-msi.ps1` : un bloc « MODE PARC » dans l'en-tête.
- `docs/releases/RELEASE_NOTES_v1.9.0.md` : **brouillon** commencé, avec le
  point 79, le correctif du mode de Defender et la mention « Windows à jour ».
  Un commentaire en tête rappelle qu'il reste à compléter avec les autres
  points de la 1.9.0 avant le tag.
- **Pas encore fait, volontairement** : les articles 30 et 31 de palisser.fr
  (au moment de la publication) ; la décision sur `CETCompat` reste à l'auteur
  — le brouillon des notes suit la recommandation « Windows à jour », à
  retirer si l'auteur en décide autrement. Cas limite noté : une version portable lancée sur une machine où
le MSI est installé **sans** la case lira le registre de cette machine et cachera
la console — c'est le choix fait sur cette machine, il paraît cohérent de le
respecter.

**Défaut constaté au même essai, corrigé directement** : la carte « Aucune
protection antivirus en temps réel » du rapport **français** affichait
« (mode Not running) » — la valeur brute `AMRunningMode` de Windows, en
anglais. `Analysis/ModeDefender.cs` traduit les valeurs connues (Normal,
Passive, SxS Passive Mode, EDR Block Mode, Not running) et rend une valeur
inconnue telle quelle ; employé par la conclusion (`RulesEngine`) et par la
carte « Protection antivirus » (`HtmlReportGenerator`). Neuf tests
(`ModeDefenderTests`). La conclusion elle-même est juste : dans le bac à
sable, Defender ne tourne pas.

**Bac à sable Windows, proposé par l'auteur le 17/10/2026 pour les essais** :
Windows Sandbox donne un Windows propre à chaque ouverture — idéal pour les
installations neuves du tableau, et pour une mise à jour 1.8.1 → 1.9.0 faite
dans la même séance (installer la 1.8.1, la passer en mode Client, puis
installer la 1.9.0). Il ne remplace pas l'essai sur un vrai poste du parc,
déployé par la console.

### Les deux options écartées, et pourquoi

Elles sont écrites ici parce qu'une piste abandonnée sans motif se represente.

**Option A — deux paquets distincts, « perso » et « parc ».** Écartée. Le coût
n'est pas dans le code, il est autour : deux constructions, deux jeux de notes de
version, quatre articles qui en deviennent huit, deux chemins de mise à jour à
éprouver, et une question de plus à laquelle répondre — « lequel je prends ? ».
Ce coût se paie à chaque version, pour toujours, et le projet tient sur une seule
personne.

S'y ajoute un piège d'installateur : deux MSI installant dans le même dossier
avec des `ProductCode` différents se marchent dessus. Qui installerait les deux
obtiendrait deux entrées dans « Programmes et fonctionnalités », ou un dossier à
moitié écrasé. Cela se gère — `UpgradeCode`, détection mutuelle — mais
l'installateur est justement la partie la moins éprouvée et celle qui casse le
plus silencieusement.

Enfin, deux binaires différents porteraient le même numéro. C'est exactement ce
qui a été refusé la veille en passant de 1.7.0 à 1.7.1.

**Option B — faire repartir le paquet « perso » de la 1.6.2.** Écartée, et plus
fermement. Cela veut dire maintenir deux lignées : toute correction du moteur de
diagnostic — là où vivent la grande majorité des corrections — devrait être
portée deux fois, éprouvée deux fois, décrite deux fois. C'est l'option la plus
coûteuse de toutes celles examinées.

### La découpe qui, elle, resterait défendable — plus tard

Si un découpage en paquets devait avoir lieu un jour, ce n'est pas
**perso / parc** mais **console / agent**. Il y a trois rôles et non deux :

| Rôle | Ce dont il a besoin |
|---|---|
| poste personnel | l'application, le service de surveillance, les réparations |
| poste supervisé | le service de surveillance et `FaultTracePC.Cli.exe` — **pas la console** |
| poste d'administration | tout, plus la console de parc |

Un poste de salle de classe reçoit aujourd'hui 63 Mo dont il n'emploiera jamais
l'onglet Inventaire. Ce découpage-là a un bénéfice **chiffrable** — taille copiée,
durée de copie, surface installée sur les machines les plus exposées — là où
perso / parc n'aurait été qu'un habillage.

**À ne pas trancher avant d'avoir mesuré.** La question se posera avec des
chiffres quand le parc aura grossi ; à neuf postes elle n'a pas d'objet.

---

## Points 65 à 71 — ce que deux rapports 1.6.0 ont montré

Le 18/09/2026, l'auteur envoie deux rapports produits par la 1.6.0 tout juste publiée, l'un en français sur `POSTE-01`, l'autre en anglais sur `POSTE-01-EN`, pour vérifier le texte des deux langues. Les deux machines sont saines. **C'est justement ce qui rend ces rapports utiles : sur une machine saine, tout ce que le logiciel signale est un faux positif.**

**65 — Un service à démarrage « à la demande » et arrêté est signalé comme devant tourner. FAIT le 18/09/2026, 1.6.1.**

`NlaSvc` — le service qui détermine si le réseau est un domaine, un réseau privé ou public — apparaît `Stopped` avec un mode de démarrage `Manual` sur **les deux** machines. Le rapport écrit « Il devrait tourner » et propose `sc.exe start NlaSvc`. C'est l'état normal d'un service à la demande : Windows le démarre quand un composant en a besoin et l'arrête ensuite.

La règle ne comparait qu'à une liste de services attendus, sans regarder leur mode de démarrage. Corrigé par `ServiceStateInfo.DoitTourner`, vrai seulement pour `Auto`/`Automatic`. Un service **automatique** arrêté reste signalé — c'est, lui, une anomalie.

**66 — Une carte Wi-Fi Direct virtuelle compte comme une carte sans fil. FAIT le 18/09/2026, 1.6.1.**

`Microsoft Wi-Fi Direct Virtual Adapter` positionne `IsWireless`. Sur un poste fixe sans radio, la conclusion « aucun réseau Wi-Fi enregistré » se serait déclenchée sur une carte qui n'existe pas physiquement. Défaut **latent** : il n'apparaît sur aucun des deux rapports, tous deux sur des machines qui ont une vraie carte sans fil.

Corrigé par deux conditions cumulées : `Win32_NetworkAdapter WHERE PhysicalAdapter = TRUE`, **et** des marqueurs de description (Wi-Fi Direct, VPN, hyperviseurs). Une seule des deux ne suffit pas — certaines cartes virtuelles se déclarent physiques.

**67 — Les états de service ne sont pas traduits. FAIT le 18/09/2026, 1.6.1.**

Le rapport français affichait `Running · Auto`. Deux libellés de plus, `StateLabel` et `StartModeLabel`, tous deux dans `Lang.T`.

**68 — Une date de fichier réécrite passe pour une mise à jour de pilote. FAIT le 18/09/2026, 1.6.1.**

Le rapport annonce « Pilotes mis à jour : … `afd.sys` : 10.0.26100.8875 → 10.0.26100.8875 … ». Une flèche entre deux fois le même numéro. `ScanHistory` stocke `« version|date de fichier »` et comparait la valeur **entière** ; Windows réécrit ces fichiers sans changer le pilote (réparation de l'image, restauration de composants).

**Ce n'est pas qu'un défaut d'affichage.** Cette liste alimente le point 55, qui conclut « le pilote accusé a été remplacé et les plantages ont continué, ce n'est donc pas lui ». Sur une fausse mise à jour, cette phrase **disculpe un pilote qui n'a jamais été remplacé** — l'inverse exact de ce que le point 55 existe pour faire.

**69 — Un plafond de collecte présenté comme un comptage. FAIT le 18/09/2026, 1.6.1.**

Le rapport titre « Erreurs disque répétées (500) ». 500 n'est pas un décompte : c'est la limite en dur d'`EventLogCollector`, atteinte. Le vrai total pouvait être 501 comme 40 000.

Un chiffre rond présenté comme une mesure fausse l'appréciation de la gravité, et **dans les deux sens** — c'est exactement ce que ce logiciel existe pour éviter. La limite porte désormais un nom (`MaxEvenementsParRequete`), le collecteur retient les catégories où la coupe a eu lieu, et le rapport écrit « au moins 500 » en nommant la limite. Appliqué aussi aux comparaisons entre deux scans, disque et WHEA.

**70 — Une seule carte pour des périphériques de natures différentes. FAIT le 18/09/2026, 1.6.1.** Demandé par l'auteur le 18/09/2026, en réponse à sa question « c'est des erreurs de clé USB ? ».

Les 500 erreurs de `POSTE-01` étaient trois choses sans rapport : 479 blocs défectueux sur un support **débranché depuis**, 20 réinitialisations d'un **port de contrôleur SATA**, une erreur de **système de fichiers** sur un volume. Un seul titre, une seule gravité, une seule recommandation — qui commençait par la gestion d'alimentation PCI Express et le firmware du SSD, inutile pour les trois.

Le point 60 avait séparé les *conseils* dans un texte commun. Il fallait séparer les *cartes*. Six natures de périphérique, lues sur le chemin `\Device\…` que Windows ne traduit jamais : disque monté, port de contrôleur, volume nommé, aucun périphérique nommé, support amovible, support absent. Une nature = une carte, sa gravité, son conseil.

Deux pièges rencontrés en chemin, tous deux verrouillés par un test :

- `HarddiskVolume3` commence par `Harddisk` : le motif historique `Harddisk(\d+)`, non ancré, l'aurait lu comme le disque numéro 3 — absent de l'inventaire, donc classé « support débranché ». Un volume monté aurait disparu du rapport.
- `FusionnerLesDoublons` recolle tout ce qui partage un identifiant de fait. Deux cartes sous `disk_event` auraient été refusionnées en une, défaisant la séparation. La première nature de l'ordre de priorité garde `disk_event`, les autres reçoivent le leur.

**71 — Un support débranché n'a pas de nom. FAIT le 18/09/2026, 1.6.1.** Demandé par l'auteur le 18/09/2026, même échange.

Le journal Windows n'écrit qu'un numéro de disque, et ce numéro est réattribué à chaque branchement : sur un support débranché depuis, le rapport ne pouvait dire que « un disque qui portait le numéro 1 ». Windows retient pourtant, dans `SYSTEM\MountedDevices`, quelle lettre a été montée par quel matériel, et dans `Enum\USBSTOR` le nom lisible des supports USB déjà vus.

Nouveau collecteur `StorageHistoryCollector`, en lecture seule, qui recoupe les deux. Trois décisions qui comptent plus que le code :

- **Le numéro de série n'est pas retenu.** Identifiant matériel unique, sans valeur diagnostique — même traitement que l'adresse MAC, déjà masquée.
- **Le rapport écrit « PISTE », jamais « identification ».** Rien ne relie une lettre de lecteur au numéro de disque qu'elle portait ce jour-là. Annoncer autrement ferait accuser un support au hasard.
- **« Pas pu regarder » ne se lit pas « rien trouvé ».** Lire `MountedDevices` demande des droits d'administrateur ; sans eux, la phrase dit pourquoi. Même principe que le `-1` des profils Wi-Fi.

---

**29 — Limiter ce que le mode simple affiche.** Ton rapport porte 8 conclusions, toutes visibles d'emblée. Un technicien lit une liste ; un débutant ne sait pas par où commencer. Piste : n'afficher que les critiques et le premier avertissement, le reste replié derrière « voir les 6 autres ». *Difficulté : faible ; la décision de ce qu'on masque est plus délicate que le code.*

---

## Découpage proposé

### Hors versions — la chaîne de construction

Point **19** (GitHub Actions), prérequis du point **18** (signature). À faire quand tu veux : ça ne modifie pas le logiciel, seulement la façon de le fabriquer. Plus tôt c'est en place, plus tôt les erreurs d'installeur et les tests périmés se signalent tout seuls.

### 1.2.4 — correctifs (petite, rapide)

Points **1, 2, 3, 4**. Éventuellement **26** (bouton WinDbg) et **8** (purge de l'historique, rétention 90 jours minimum — la pente SMART en dépend).

*Pourquoi séparé :* ce sont des corrections de ce qui est déjà publié ou prêt à l'être, sans aucune surface nouvelle. Les fondre dans la 1.3 les rendrait indisponibles pendant des semaines pour rien.

### 1.3.0 — un seul thème : le texte

Points **12** et tout ce que la localisation **impose** : codes plutôt que phrases dans le protocole de parc, données persistées en codes, rendu HTML à la demande, stockage de la langue par utilisateur, propriété MSI pour la GPO. Plus **5, 6, 9** — la lecture des sorties d'outils est le même sujet.

*Pourquoi rien d'autre :* c'est la seule version du projet qui touche **chaque chaîne** du logiciel, et elle casse la compatibilité du protocole de parc. Si une régression apparaît, il faut pouvoir l'attribuer. Y ajouter de nouveaux diagnostics, c'est renoncer à savoir ce qui a cassé.

### 1.4.0 — décidée le 18/08/2026

**Thème unique : ce que l'utilisateur lit.** Points **16, 29, 30, 26**.

Le critère qui a tranché n'est pas la valeur des points mais **l'interruptibilité**. Un déploiement dans l'établissement est possible à la rentrée et la date n'appartient pas à l'auteur : le thème devait pouvoir s'arrêter net sans rien laisser à moitié construit. Ces quatre points sont indépendants les uns des autres — on s'arrête où on en est.

Ordre proposé, du moins cher au plus délicat :

1. ~~**26 — bouton « installer WinDbg »**~~ — **déjà fait en 1.2.3**, constaté le 19/08/2026 en ouvrant le fichier. Retiré de la 1.4.
2. ~~**30 — fraîcheur des données**~~ — **fait**. `Analysis/DataFreshness` relève l'âge du fait le plus récent, toutes sources confondues, et la couverture réelle de la période. Sans surveillance temps réel, la durée d'allumage est déclarée inconnue plutôt que déduite. Le plancher de comparaison, troisième volet, était déjà fait en 1.2.3.
3. ~~**29 — limiter ce que le mode simple affiche**~~ — **fait**. `Analysis/FindingDisplay` : tout le critique visible sans exception, plus le premier avertissement ; le reste replié à partir de deux éléments, avec son compte annoncé. Les blocs repliés se rouvrent à l'impression, ce qui corrige au passage deux `<details>` préexistants absents des PDF.
4. ~~**16 — hiérarchie du rapport pour un débutant**~~ — **fait, après recadrage**. Deux rapports réels du 19/08/2026 ont montré que le problème n'était pas la hiérarchie mais **la duplication** : la même erreur WHEA apparaissait deux fois, en avertissement depuis le journal de Windows et en critique depuis la surveillance — même matériel, même dernière occurrence, deux gravités contradictoires. `RulesEngine.FusionnerLesDoublons` tourne après toutes les règles et avant le tri ; trois identifiants de fait sont partagés entre les deux chemins (`whea`, `disk_event`, `exhaustion`). Le doublon devient un argument : le fait est confirmé par deux sources indépendantes.

**Ce que la 1.4 a aussi corrigé, trouvé en chemin et jamais dans cette liste :**

- **« 💡 Recommandation »** écrit en dur dans chaque conclusion du rapport anglais ;
- **le libellé du bouton de bascule** réécrit en français par le script au clic, l'exemption `pas-de-traduction` du littéral l'ayant rendu invisible ;
- **147 tailles en français** dans le rapport anglais (`Ko`, `Mo`, `Go`), plus le séparateur décimal — « 4,2 Go » se lit comme un séparateur de milliers pour un lecteur américain ;
- **cinq lignes de cette feuille de route** données comme ouvertes alors qu'elles étaient faites en 1.2.3, plus le point 26 fait depuis quatre versions.

Aucun de ces défauts n'a été trouvé en lisant une liste. Tous l'ont été en ouvrant un fichier ou un rapport réel.

**Fuites de traduction trouvées pendant la 1.4**, hors périmètre mais corrigées : « 💡 Recommandation » écrit en dur dans chaque conclusion, et le libellé du bouton de bascule réécrit en français par le script au clic. Les deux échappaient aux trois signaux — mot isolé sans accent pour la première, littéral exempté en bloc pour la seconde. Une liste nominative de faux amis a été ajoutée au test de rendu anglais.

**Ce qu'on s'interdit d'y ajouter :** de nouveaux diagnostics. Le triage RAW (10), la pente SMART (11), le bloc winget (15) et l'espace disque (32) restent pour plus tard. Un logiciel qui vient de découvrir qu'il ne savait pas signaler ses propres pannes n'a pas besoin de surface supplémentaire.

### Lot 0 de la 1.4 — la rupture de format, pendant qu'elle est gratuite

**Décidé le 18/08/2026, sur proposition de l'auteur.** Le parc installé se compte aujourd'hui en quelques machines, toutes connues. C'est le seul moment où une rupture de compatibilité ne coûte rien, et cette fenêtre se referme le jour du premier déploiement réel.

Code de compatibilité à retirer, recensé — puis **révisé à l'examen du code le 19/08/2026** : sur les trois candidats, **un seul en était vraiment**.

**Retiré : `DiskHealth.Parse`.** La lecture tolérante des mots français de la 1.2.x (`sain`, `dégradé`, `défaillant`) est devenue du code mort dès que les résumés ont porté un tampon de format — le fichier qui les contient est refusé en amont. Les garder aurait été pire qu'inutile : deux mécanismes pour le même problème, et le plus faible (la reconnaissance à l'allure, qui laisse passer en silence) masquant le plus sûr (le tampon, qui refuse franchement).

**Gardé : le renoncement d'`AlertCatalog`.** Ce n'était pas du code de compatibilité, contrairement à ce que son commentaire laissait croire. Il refuse de refabriquer la phrase d'une alerte quand l'extrait du message de Windows manque — or cet extrait peut manquer **aujourd'hui encore**, si Windows n'a rien écrit d'exploitable. Le retirer ferait écrire une phrase amputée du fait qu'elle rapporte. C'est une garde permanente, pas une dette.

**Gardé : le double format de `ParkProtocol`.** L'argument écrit dans son propre commentaire tient toujours, et il tient même davantage maintenant : « un parc ne se met pas à jour en un jour, et une console qui refuse de parler aux postes d'hier est inutilisable le jour du déploiement ». Un poste sans code envoie sa phrase, la console l'affiche telle quelle — c'est une dégradation gracieuse qui coûte un test de nullité, pas une compatibilité coûteuse.

*Leçon à retenir de cet écart : « supprimer ce qui ne sert plus » se décide fichier par fichier, dans le code, pas depuis une liste écrite de mémoire.*

**Ce que ce lot ne fait PAS, et c'est une limite ferme : il n'efface aucune donnée de l'utilisateur.** Refuser de relire un fichier est un choix technique ; le supprimer en silence contredirait un logiciel qui a ajouté une section « Entretien effectué » en 1.2.3 précisément pour ne jamais effacer sans le dire. Les fichiers restent sur le disque, et le rapport annonce ce qu'il n'a pas relu, avec le nombre — « 3 analyses antérieures à la 1.4 ne sont pas relues, format différent ; elles restent dans le dossier Historique ».

**Et l'ajout qui donne son sens au lot : estampiller les formats.** Si la compatibilité coûte cher aujourd'hui, c'est que les fichiers persistés — résumés d'historique, `alerts.json`, réponses du protocole de parc — **ne portent aucun numéro de version de format**. Chaque fichier écrit par la 1.4 en portera un, et toute lecture commencera par le vérifier. Sans cela, on refera ce débat à la 1.6, avec un parc déployé et plus aucune fenêtre pour le trancher.

### Bloc parc — TERMINÉ le 30/08/2026

Points **13, 14, 27, 7**. Armé en août « à déclencher sur un mot », déclenché le 29, livré en 1.5.0 et 1.5.1, et **éprouvé sur deux vraies machines la veille de la rentrée** : paquet réinstallable, service qui prend sa configuration sans redémarrage, règle de pare-feu posée par la ligne de commande, console qui trouve un poste par son seul nom Windows.

Trois des quatre points ont été faits ; le quatrième a été **fermé** parce qu'il reposait sur un fait faux (point 42). Ce qui reste du sujet « parc » n'est pas dans ce bloc : c'est l'archivage des alertes (43) et la question GLPI (44).

1. ~~**27 — token dérivé**~~ — **fait**. `RemoteConfig.TokenFor` : jeton inscrit prioritaire (dérogation pour les postes déployés avant), sinon dérivé, null quand aucun calcul n'est possible — et la console le DIT au lieu de signer avec une chaîne vide. Le secret maître vit chiffré par DPAPI dans `%LOCALAPPDATA%`, que les profils itinérants ne déplacent pas. La fenêtre « Mode réseau » du poste client dérive elle aussi, et n'affiche plus de jeton à recopier.

    **Ce qui reste à surveiller :** le jeton se calcule à partir du **nom Windows**. Le champ « Nom » de la console servait de libellé libre — un libellé de fantaisie produit un `403` muet. D'où : nom obligatoire quand le jeton est déduit, infobulle renvoyant à `hostname`, et message de refus nommant les trois causes (jeton, nom, horloge).
2. ~~**14 — ACL sur `remote.json`**~~ — **fait**. Aucune contrepartie à peser : les trois lecteurs du fichier sont le service (LocalSystem) et les deux exécutables, dont le manifeste porte `requireAdministrator`.
3. ~~**13 — `--configure-remote --generate-token`** en ligne de commande~~ — **fait**, et sous une meilleure forme : le poste dérive son jeton du secret maître au lieu d'en tirer un au sort.
4. ~~**7 — canal d'alerte adapté au parc**~~ — **fermé**, voir point 42. Le bloc parc est donc terminé.

---

### 1.6.0 — points 48 à 63, TERMINÉE le 18/09/2026

Thème : **un rapport doit nommer la panne qu'il a sous les yeux.**

Seize points, trois machines, deux semaines. Ils disent tous la même chose : *le logiciel collecte beaucoup plus qu'il ne conclut.* Le code d'arrêt était dans le journal de Windows. Le triplet PCIe était dans la boîte noire. L'âge du pilote Wi-Fi était dans le tableau des pilotes. Rien de tout cela n'est remonté jusqu'au verdict.

| # | Ce qui manque | Constaté sur |
|---|---|---|
| 48 ✔ | une erreur WHEA de port PCIe est attribuée au processeur, et « corrigée » est classé critique | POSTE-SALLE-02, 06/09 |
| 49 ✔ | le triplet bus/appareil/fonction est tronqué à l'écriture comme à l'affichage | POSTE-SALLE-02, 06/09 |
| 50 ✔ | le `BugcheckCode` de l'événement 41 n'est pas lu — quinze plantages invisibles | POSTE-ELEVE-01, 14/09 |
| 51 ✔ | l'échec d'écriture du vidage est compté comme une erreur disque | POSTE-ELEVE-01, 14/09 |
| 52 ✔ | les arrêts inattendus ne pèsent pas sur le verdict | POSTE-ELEVE-01, 14/09 |
| 53 ✔ | aucune section réseau | POSTE-ELEVE-01, 14/09 |
| 54 ✔ | un composant de Windows déclaré « désinstallé, sans objet » | POSTE-TEMOIN, 14/09 |
| 55 ✔ | la version du pilote fautif n'est pas comparée entre deux analyses | POSTE-TEMOIN, 14/09 |
| 56 ✔ | 178 vidages « en direct » listés, jamais exploités — dont 155 gels du moteur graphique | POSTE-TEMOIN, 17/09 |
| 57 ✔ | « 0 réinitialisation » écrit en présence de 155 réinitialisations | POSTE-TEMOIN, 17/09 |
| 58 ✔ | un gel suivi d'un écran bleu est une récupération ratée : rapprochement jamais fait | POSTE-TEMOIN, 17/09 |
| 59 ✔ | les plantages de `dwm.exe` écartés au lieu d'être rattachés à la panne graphique | POSTE-TEMOIN, 17/09 |
| 60 ✔ | une clé USB et un port de contrôleur comptés ensemble sous « erreurs disque » | POSTE-TEMOIN, 17/09 |
| 61 ✔ | deux dates différentes pour le même pilote, dans le même rapport | POSTE-TEMOIN, 17/09 |
| 62 ✔ | la boîte noire répète le même incident et laisse le gel passer pour une fin de tableau | POSTE-TEMOIN, 17/09 |
| 63 ✔ | le script de réparation raisonne par familles de panne, pas par mesures | POSTE-TEMOIN, 17/09 |

**Les seize points sont livrés**, en dix lots des 17 et 18/09/2026, chacun compilé et testé avant le suivant. Le projet est passé de 428 à 468 tests.

Les points 48 à 52 et 54 à 63 étaient des **corrections**, sur des données déjà collectées : rien à instrumenter, tout à relier. Le 53 était le seul ajout — et il en a demandé deux lots, un pour collecter les faits réseau, un pour en tirer la conclusion.

Ce que la version change, en une phrase : **le logiciel ne rend plus de verdict rassurant sur une machine qui s'arrête anormalement**, il nomme le composant au lieu de son rapporteur, et il écrit son script de réparation à partir de ce qu'il a mesuré.

Tranché le 18/09/2026 : les points **43** et **46** ne rejoignent PAS cette version. Ils vivent sur la console, pas sur le rapport d'une machine — les greffer ici aurait brouillé un thème qui tient tout seul. Ils passent en 1.7.0, dont c'est précisément le sujet.

---

## Point 120, lot A élargi — le verdict ne nomme plus de « cause » sans panne — ÉCRIT le 22/11/2026

**Décidé** : lot A le 11/11/2026 (« A + C, variante niveau, plus tard ») ; élargissement proposé le 17/11/2026 après le diagnostic d'un poste de salle de cours, compris comme accepté par « on continue avec ton avis d'expert » (17/11/2026), annoncé à l'auteur avant écriture sans objection ; placé deuxième dans l'ordre de travail du 17/11/2026, après le point 130.

**Constats réels** : poste de l'auteur (12/11/2026) — carte critique « Alerte préventive répétée (17×) : Température du processeur élevée : 100 °C » à côté de la carte « Processeur à sa limite de température sous charge, sans ralentir », et verdict « MATÉRIELLE … Les erreurs WHEA et/ou codes STOP matériels dominent » sans écran bleu ; poste de salle de cours (17/11/2026) — « Cause la plus probable : SATURATION DE LA MÉMOIRE » portée par la seule alerte « Mémoire virtuelle presque saturée : 97 % », sans plantage.

**Écrit** :
- `Models.cs` : `Finding.AlerteTempsReel` — la conclusion vient UNIQUEMENT d'une alerte de seuil émise en temps réel ;
- `Analysis/RulesEngine.cs` :
  - `AnalyzePreventiveAlerts` marque ses cartes ; `FusionnerLesDoublons` : un fait aussi rapporté par un autre chemin (journal de Windows…) n'est plus une simple alerte (marque gardée seulement si toutes les cartes fusionnées l'ont) ;
  - **lot A** — `NePasDoublerLAlerteDeTemperature`, appelée après la fusion : quand la fréquence a permis de conclure (cartes « bridé » ou « sans ralentir », qui reçoivent les codes `cpu.bride` et `cpu.sans_ralentir`), la carte d'alerte « Température du processeur élevée » n'est plus montrée en plus ; la carte de fréquence le dit : « Les alertes en temps réel « Température du processeur élevée » (N) restent listées dans la boîte noire : elles reposent sur la seule température, cette conclusion sur la fréquence mesurée. » Les alertes elles-mêmes ne sont pas touchées ;
  - **élargissement** — `ComputeVerdictSur` : si toutes les conclusions critiques ne sont que des alertes de seuil ET qu'il n'y a eu ni écran bleu ni arrêt anormal sur la période, le verdict devient « Pas de panne sur la période : aucun plantage, aucun arrêt anormal. Mais la surveillance en temps réel a relevé un point à surveiller — {titre de l'alerte}. (N alerte(s) critique(s)) » ; la catégorie du verdict reste celle de l'alerte (le script de réparation regarde toujours la mémoire, par exemple) ; les cartes restent critiques et en tête. Avec un écran bleu ou un arrêt anormal dans la période, ou une autre conclusion critique, le verdict d'avant (« Cause la plus probable : … ») est inchangé. Calcul des arrêts anormaux mis en commun (`ArretsAnormaux`, points 52 et 105) ;
- `tests/…/VerdictSansPanneTests.cs` (nouveau, 6 tests, cas réels) ; `tests/…/RessourcesTests.cs` : deux tests du point 115 **mis à jour** — ils attendaient « SATURATION DE LA MÉMOIRE » / « MEMORY EXHAUSTION » dans le verdict d'un poste sans panne ; ils vérifient maintenant « Pas de panne sur la période » / « No failure over the period », toujours sans « LOGICIELLE » ni « corruption » (but du point 115 conservé). Conséquence : les libellés « SATURATION DE LA MÉMOIRE » du verdict ne sont plus vérifiés en anglais par un test sans panne ; le test avec écran bleu les couvre en français.
- Vérifié chez Claude : 965 cas réussis ; 21 échecs identiques avant et après la modification, tous dus à l'environnement de Claude (Linux : chemins Windows, chiffrement Windows, droits de fichiers, fichiers d'installation absents) — la CI, sous Windows, les exécute. Les tests de traduction passent. Environnement de test recréé dans le dépôt cloné (pour que ces tests trouvent les sources).
- **CI verte le 22/11/2026** (commit `f00b82b`, relevé par l'auteur).

**Lot C — ÉCRIT le 22/11/2026** (quatrième dans l'ordre de travail du 17/11/2026, après le point 88) — variante « niveau » décidée le 11/11/2026 :
- `Monitor/AlertEngine.cs` : l'alerte « Température du processeur élevée » reste émise dès le seuil d'alerte (`CpuTempWarn`, 85 °C par défaut), mais n'est plus jamais « critique », quelle que soit la température (le seuil critique `CpuTempCrit` sert encore aux durées « au-dessus du seuil critique » du rapport). Les seuils ne sont pas relevés : 95 °C est la limite des uns, 100 °C celle des autres. La température de la carte graphique n'était pas concernée au départ — **étendue le 22/11/2026 sur décision de l'auteur** (voir plus bas).
- `Analysis/RulesEngine.cs`, `RelireTemperatureProcesseur` : côté rapport, les alertes « critiques » de température du processeur écrites AVANT (jusqu'à la 1.12.0) sont relues « à surveiller », pour que tout l'historique suive la même règle ; une copie est relue, la boîte noire garde ce qui a été écrit. Effet : sans panne et sans conclusion sur la fréquence, la carte d'alerte passe en Avertissement et le verdict dit « Pas de panne critique, mais des points de vigilance ».
- Tests : `AlerteTemperatureNiveauTests.cs` (nouveau, 2 tests, cas réel du poste de l'auteur) ; `DiagnosticRulesTests.Les_alertes_preventives_deviennent_des_conclusions` **mis à jour** — il prenait une alerte critique de température du processeur comme exemple d'alerte critique ; il prend désormais celle de la carte graphique, qui le reste (même but : une alerte critique devient une conclusion critique, catégorie matériel).
- Vérifié chez Claude : 976 cas réussis, mêmes 21 échecs d'environnement ; le service (`Monitor`) ne se compile pas chez Claude (bibliothèque Windows) — un seul argument changé, la CI le compile.
- **Proposé à l'auteur, puis validé (voir plus bas)** : le texte de l'alerte disait « Au-delà de ~95 °C, le processeur se bride puis la machine peut s'éteindre brutalement pour se protéger » — contredit par la mesure sur le portable AMD (100 °C sans ralentir). Proposition de nuance à valider (texte français existant).
- **CI verte le 22/11/2026** (commit `43a0146`, relevé par l'auteur) ; et pour le texte et la carte graphique, **CI verte le 22/11/2026** (commit `11b8023`).
- **Validé par l'auteur le 22/11/2026** (« validé », en réponse à la proposition de texte et à la question de la carte graphique) — compris ainsi par Claude, à corriger si ce n'est pas le cas : 1) **texte de l'alerte** (`AlertCatalog.cs`) : « Le processeur dépasse N °C de façon soutenue. Selon les modèles, il peut alors ralentir pour se protéger : le rapport de diagnostic dit, en mesurant sa fréquence, s'il a réellement ralenti. » (anglais : « The processor is sustaining more than N °C. Depending on the model, it may then slow down to protect itself: the diagnostic report says, by measuring its frequency, whether it actually slowed down. ») — les alertes archivées prennent le nouveau texte à la lecture ; 2) **même règle pour la carte graphique** : `AlertEngine.cs` (alerte « Température de la carte graphique élevée » jamais critique, toujours émise dès `GpuTempWarn`) et `RulesEngine.RelireTemperature` (renommée, relit aussi les anciennes alertes critiques de la carte graphique « à surveiller »). Tests : `AlerteTemperatureNiveauTests` (+1 : la carte graphique suit la même règle ; un arrêt brutal critique n'est pas touché) ; `DiagnosticRulesTests.Les_alertes_preventives_deviennent_des_conclusions` **de nouveau adapté** — son exemple d'alerte critique devient un arrêt brutal (`power41`), qui le reste. Vérifié chez Claude : 977 cas réussis, mêmes 21 échecs d'environnement.
- **Point 120 terminé** côté alerte en temps réel (A + C) ; B (un service qui reconnaît lui-même le bridage) reste « un autre jour ». Notes de version 1.13.0 : la limite « l'alerte en temps réel peut encore faire pencher le verdict vers MATÉRIELLE » écrite dans les notes de la 1.12.0 ne vaudra plus.

---

## Point 135 — « Évolution » : un échec d'écriture du vidage compté comme erreur de disque — ÉCRIT le 15/12/2026

**Constaté** sur deux rapports d'un portable du parc, le 14/12/2026 à 17:01 (diagnostic à distance, 30 jours) et à 17:10 (sur le poste, 90 jours), FaultTracePC 1.13.1 ; relevé d'abord par Claude Team (remarque transmise par l'auteur le 15/12/2026), vérifié par Claude dans les deux rapports : la partie « Évolution depuis le dernier scan » dit « 1 nouvelle(s) erreur(s) disque dans le journal Windows depuis le scan précédent » ; le seul événement en cause est `volmgr 161` du 14/12 à 16:38 (« La création du fichier de vidage a échoué… »), et la carte juste en dessous dit « CE NE SONT PAS DES ERREURS DE DISQUE ».

**Cause, lue dans le code** : les conclusions excluent déjà ces messages de volmgr (`RulesEngine.EstEcritureVidage` : 45, 46, 49, 161, 162 — constat du 14/09/2026) ; mais `ScanHistory` comptait toutes les erreurs de la catégorie « disque » — dans le résumé d'analyse (`DiskErrorEvents`) comme dans la comparaison avec le scan précédent (`NewDiskErrorEvents`).

**Écrit** (défaut constaté, sans demande) : `RulesEngine.EstEcritureVidage` passe de privé à interne ; `ScanHistory.Summarize` et `ScanHistory.Compare` l'excluent, avec un commentaire qui donne la raison. `tests/…/VidageEvolutionTests.cs` (nouveau, 3 tests, texte de l'événement réel) : un volmgr 161 seul n'est pas une nouvelle erreur disque ; une vraie erreur disque reste comptée ; le résumé ne le compte pas non plus. Vérifié chez Claude : 985 cas réussis (982 + 3), les 21 mêmes échecs d'environnement. **Non traité ici** : dans le tableau des événements du rapport, la ligne volmgr 161 garde l'étiquette « Erreur disque » (classement fait à la lecture du journal) — même famille, à décider.

## Point 136 — un plantage daté du redémarrage plutôt que du moment où il s'est produit — PROPOSÉ le 15/12/2026, go le 20/12/2026, ÉCRIT le 20/12/2026 (lots A et B)

**Constaté** sur les mêmes rapports (relevé par Claude Team, vérifié par Claude) : la carte « BSOD : UNEXPECTED_STORE_EXCEPTION (0x00000154), dernière le 14/12/2026 16:38 » — sans fichier de vidage, connue seulement par le code d'arrêt que Windows écrit dans l'événement Kernel-Power 41 **au démarrage suivant**. Ce démarrage a eu lieu le 14/12 à 16:38, après 38 jours éteint ; le plantage, lui, s'est produit à la fin de la session du 06/11. De même, la section « Derniers arrêts et démarrages » et la conclusion « Poste resté éteint 38 j 6 h (du 06/11 à 09:59 au 14/12 à 16:38) » prennent pour début de la période **le démarrage précédent** (06/11 09:59, `ArretsEtDemarrages` : `Debut = inattendu ? avant.LastOrDefault()?.Heure`, le dernier événement d'alimentation) — alors que la session a vécu au moins jusqu'à 10:16 (mises à jour Windows à 10:10, 10:12, 10:15 ; alerte « Mémoire virtuelle presque saturée : 98 % » à 10:16).

**Nuance apportée par Claude à la remarque de Claude Team** (« le vrai moment se trouve dans l'événement 6008, 06/11 à 10:08 ») : l'heure que donne 6008 (« L'arrêt système précédant à 10:08:30 le 06/11/2026 n'était pas prévu ») n'est qu'approchée — le journal contient des événements postérieurs (10:15, 10:16). Le meilleur repère est donc le **dernier signe de vie** : le plus tardif entre l'heure de 6008 et le dernier événement écrit avant le redémarrage.

**Proposé** : (1) pour un écran bleu connu seulement par Kernel-Power 41, dire « survenu après le dernier signe de vie du 06/11 à 10:16, signalé au démarrage du 14/12 à 16:38 », et dater la carte du dernier signe de vie ; (2) dans « Derniers arrêts et démarrages » et la conclusion « Poste resté éteint », faire commencer la période au dernier signe de vie, pas au démarrage précédent. Écriture sur go, en petits lots ; à mesurer d'abord l'effet sur les règles qui utilisent ces dates (période analysée, « hors période », séries de plantages).

**Lu au passage, avis de Claude, sans décision** : le verdict « STOCKAGE » repose ici sur le code 0x154 (« souvent disque/SSD défaillant ») ; or la mémoire virtuelle était à 98 % juste avant la fin de la session, et 0x154 concerne la mémoire compressée de Windows — une saturation de la mémoire est une piste au moins aussi plausible. Je ne peux pas confirmer laquelle sans la santé SMART du disque de ce portable. **Relevé par l'auteur le 15/12/2026** (`Get-PhysicalDisk` et `Get-StorageReliabilityCounter` sur ce portable) : SSD Samsung NVMe « Healthy », état « OK », 28 °C, usure 0 ; erreurs de lecture et d'écriture et heures de fonctionnement non renseignées par ce disque. Rien n'accuse le disque : la piste de la mémoire saturée reste au moins aussi plausible, sans être démontrée. Rapport du même poste du 15/12/2026 à 09:03 : aucun nouveau plantage depuis la veille ; le verdict reste « STOCKAGE », porté par le seul code 0x154 — à revoir avec le point 136.

**Go de l'auteur le 20/12/2026** (« dans l'ordre proposé », après l'étape 0 du point 15). **Lot A écrit le même jour** — le début d'une période éteinte qui finit par un redémarrage inattendu :
- `src/FaultTracePC.Core/Analysis/ArretsEtDemarrages.cs` : nouvelle fonction `AvecSignesDeVie(événements, dernierEvenementAvant)`. Pour chaque démarrage suivi dans les 5 minutes d'un Kernel-Power 41 ou d'un 6008, elle demande l'heure du dernier événement écrit avant (démarrage − 2 minutes, `MargeAvantDemarrage`) et l'ajoute à la liste sous la source `FaultTracePC.SigneDeVie` s'il est plus récent que tout ce que la liste sait de cette session. `Periodes` le prend alors tout seul comme début (il prenait déjà le dernier événement de la session). Fonction pure : la lecture du journal est passée en paramètre ; une erreur de lecture laisse la période comme avant.
- `src/FaultTracePC.Core/Collectors/EventLogCollector.cs` : `ArretsEtDemarrages(jours)` passe sa liste par `AvecSignesDeVie` ; la lecture (`DernierEvenementAvant`) prend le plus récent des derniers événements des journaux **System** et **Application** avant la limite, sans remonter avant la période analysée, en sautant les événements Kernel-Boot (écrits au démarrage suivant, même datés un peu avant). Une requête par redémarrage inattendu, quelques événements lus.
- **Pourquoi pas l'heure du 6008** : elle n'est qu'approchée (le journal du portable avait des événements plus tardifs) et Windows l'écrit en texte, au format de la langue du poste — fragile à relire.
- **Pourquoi 2 minutes** : au démarrage, Windows écrit des événements datés de quelques secondes avant « le système a démarré ». Si le dernier signe de vie tombe dans ces 2 minutes (plantage suivi d'un redémarrage immédiat), la période garde son début d'avant, plus ancien : jamais un début trop tardif.
- **Ce qui change dans le rapport** : la colonne « Arrêt » de « Derniers arrêts et démarrages », la durée « Éteint pendant », et la conclusion « Poste resté éteint » partent du dernier signe de vie. Aucun texte existant n'est modifié. Les autres usages des périodes (historique des scans, comparaison du parc) en profitent sans changement de code.
- `tests/FaultTracePC.Tests/SigneDeVieTests.cs` (nouveau, 6 tests) : le cas du portable (début 10:16 au lieu de 09:59 ; conclusion « Poste resté éteint 38 j 6 h (du 06/11 à 10:16 au 14/12 à 16:38) ») ; lecture vide ou en erreur → rien ne change ; arrêt propre → aucune lecture ; signe de vie plus ancien que la session → ignoré ; événement collé au démarrage → ignoré.
- **Vérifié comment** : SDK .NET 10.0.116 dans l'environnement de Claude, sans NuGet (refusé) : le cœur compilé avec des remplaçants pour les lectures Windows et un remplaçant minimal de xUnit ; ont tourné `SigneDeVieTests`, `ArretsEtDemarragesTests`, `ParcEteintsTests`, `RenduAnglaisTests` et `TraductionTests` : **37 sur 37 réussis**. La lecture réelle du journal (`DernierEvenementAvant`) n'est vérifiable que sur Windows : au prochain diagnostic du portable concerné, la période du 06/11 devrait commencer vers 10:16.
- **Reste pour le lot B** : la carte de l'écran bleu connu seulement par Kernel-Power 41 (« dernière le 14/12/2026 16:38 ») — la dater du dernier signe de vie et dire « signalé au démarrage du … ».
- **Lot B écrit le 20/12/2026** — la carte d'un écran bleu connu seulement par le Kernel-Power 41 :
  - `src/FaultTracePC.Core/Models.cs` : `BsodIncident.DernierSigneDeVie`, rempli seulement pour un écran bleu venu du **seul** Kernel-Power 41, quand le dernier signe de vie précède le redémarrage d'au moins **15 minutes** (`RulesEngine.EcartSigneDeVie`) ; remis à vide si un fichier de vidage (Minidump, MEMORY.DMP) date le plantage lui-même. L'événement 1001 ne l'efface pas : il est écrit au redémarrage, comme le 41.
  - `src/FaultTracePC.Core/Analysis/RulesEngine.cs` : `SigneDeVieAvant(périodes, heure du 41)` prend le début de la période éteinte qui finit par ce redémarrage inattendu (donc le dernier signe de vie du lot A) ; la carte ajoute une phrase **nouvelle**, sans toucher aux textes existants : « Cet écran bleu n'est connu que par le redémarrage qui a suivi : il s'est produit après le dernier signe de vie du poste, le 06/11/2026 10:16, et Windows ne l'a signalé qu'au démarrage du 14/12/2026 16:38. » (et sa traduction anglaise, dates par `Lang.DateMinute`).
  - **Choix de Claude, signalé à l'auteur — écart avec la proposition du 15/12** (« dater la carte du dernier signe de vie ») : l'heure de l'écran bleu qui sert aux **règles** (période analysée, « antérieur à la période », séries, verdict) reste celle du **redémarrage** ; la carte cite les deux. Raison : sur le portable, dater l'écran bleu du 06/11 l'aurait fait sortir des 30 jours analysés au 15/12 et retirer du verdict — alors que le poste était éteint entre les deux et que ce plantage est la dernière chose qui lui soit arrivée en fonctionnement. L'autre choix reste possible sur demande de l'auteur.
  - `tests/FaultTracePC.Tests/SigneDeVieTests.cs` : nouvelle classe `SigneDeVieEcranBleuTests` (3 tests) — la phrase sur le portable (0x154, signe de vie 06/11 10:16, redémarrage 14/12 16:38, « dernière le 14/12/2026 16:38 » inchangé) ; un redémarrage 5 minutes après le dernier signe de vie → rien d'ajouté ; rien de plus récent que le démarrage de la session → c'est lui qui est cité.
  - **Vérifié** dans l'environnement de Claude (même méthode que le lot A, plus `PlantagesSansVidageTests`) : **47 sur 47 réussis**. **Point 136 terminé** ; il partira dans la prochaine version avec les points 134 et 135.

---

## Point 137 — le rapport tait les logiciels épinglés — CONSTATÉ le 20/12/2026, ÉCRIT le 20/12/2026 (lots A, B1, B2)

Constaté sur le poste de l'auteur : GLPI-Agent (1.21 → 1.22 disponible) et Veyon sont épinglés dans winget ; `winget upgrade` les laisse de côté, et la section « Mises à jour des logiciels (winget) » du rapport **n'en dit rien**. Un lecteur peut croire que GLPI-Agent est à jour. C'est contraire au plan du 19/09/2026 (point 15 : « `--include-pinned` : jamais forcé […] Le paquet s'affiche « épinglé » plutôt que de laisser croire qu'il est à jour »). Défaut constaté : se corrige sans attendre de go, après l'étape 0a du point 15. Avant d'écrire : une capture de `winget upgrade --scope machine` sur ce poste (sortie redirigée), pour savoir si winget écrit une ligne sur les paquets épinglés et laquelle — sans cette ligne, il faudra interroger `winget pin list`, qui est en lecture seule.

**Capture du 20/12/2026** (`winget upgrade --scope machine`, sortie redirigée, poste de l'auteur, GLPI-Agent et Veyon épinglés) : le tableau des 11 mises à jour, puis « 11 mises à niveau disponibles. » et « 2 package(s) a(ont) des numéros de version qui ne peuvent pas être déterminés. Utilisez --include-unknown pour afficher tous les résultats. » **Aucune ligne sur les paquets épinglés** : winget les tait. La correction devra donc interroger `winget pin list` (lecture seule) et les montrer dans la section, marqués « épinglé — non mis à jour par winget », avec leur version installée. La phrase sur les 2 versions indéterminées n'est pas reprise non plus par le rapport : à ajouter dans le même lot. Vaut pour le diagnostic local (session de l'utilisateur) ; sous SYSTEM, la ligne de commande n'existe pas.

**Plan de correction, 20/12/2026** (défaut constaté : se corrige sans go, en petits lots, après le point 136 — terminé le même jour) :
- **Lot A — lire `winget pin list`** (lecture seule ; n'est lancé que dans la session de l'utilisateur, jamais sous SYSTEM où la ligne de commande n'existe pas). Le lecteur du tableau des mises à jour (`LecteurWinget`) ne convient pas tel quel : il exige un en-tête de 5 mots, et la dernière colonne de `winget pin list` a un titre en deux mots (« Type d’épingle », « Pin type » en anglais). Lecteur dédié prévu : les quatre premières colonnes (nom, identifiant, version, source) prises au début de leur mot d'en-tête, et tout le reste de la ligne gardé tel quel comme type d'épingle. Fonction pure, testée sur une capture réelle **redirigée** (demandée à l'auteur le 20/12/2026, avec le code de sortie) : la sortie affichée à l'écran n'est pas forcément celle que FaultTracePC recevra.
- **Lot B — le rapport** : dans la section « Mises à jour des logiciels (winget) », la liste des logiciels épinglés, marqués « épinglé — winget ne le met pas à jour », avec leur version et le type d'épingle ; une mention dans la conclusion « N logiciel(s) avec une mise à jour disponible » ; et la phrase de winget sur les versions indéterminées (« N package(s) a(ont) des numéros de version qui ne peuvent pas être déterminés »), aujourd'hui ignorée, reprise dans la section. Rien n'est ajouté quand la case winget n'est pas cochée.
- **Capture faite le 20/12/2026** (`cmd /c "winget pin list --disable-interactivity > _to_delete\winget_pin_list.txt 2>&1"`, code de sortie **0**) : 277 octets, UTF-8 sans BOM, CRLF, aucune animation, aucune phrase sous le tableau. En-tête « Nom ID Version Source Type d’épingle » (apostrophe typographique) ; deux lignes : GLPI Agent 1.22 (`GLPI-Project.GLPI-Agent`, 1.22, Pinning) et Veyon (`VeyonSolutions.Veyon`, 4.11.7.0, Pinning). « GLPI Agent 1.22 » remplit sa colonne et ne laisse qu'un espace — le cas du point 24. À noter : la version de l'épingle de GLPI-Agent a suivi la mise à jour involontaire du même jour (1.21 → 1.22).
- **Lot A écrit le 20/12/2026** : `src/FaultTracePC.Core/Collectors/LecteurEpinglesWinget.cs` (nouveau ; `LecteurEpinglesWinget.Lire`, fonction pure, réutilise les règles de `LecteurWinget` : lignes rejouées comme un terminal, ligne de tirets, débuts de mots de l'en-tête) et `tests/FaultTracePC.Tests/LecteurEpinglesWingetTests.cs` (nouveau, 8 tests : la capture recopiée octet pour octet et lue 2 sur 2 ; un en-tête anglais ; ce qui suit le type gardé tel quel ; sans tableau → « aucun tableau », jamais « aucune épingle » ; en-tête trop court refusé ; ligne décalée comptée illisible ; identifiant coupé jamais deviné ; phrase sous le tableau). Appelé par rien pour l'instant : c'est le lot B qui le branchera. **Vérifié** dans l'environnement de Claude : 74 sur 74 (ces tests, ceux de `LecteurWinget`, et les suites du point 136, `RenduAnglaisTests`, `TraductionTests`). Non mesuré, signalé dans le code : la sortie quand aucune épingle n'existe, et la ligne d'une épingle « Gating ».
- **Lot B découpé en deux le 20/12/2026** (petits lots) : **B1** la collecte, **B2** le rapport.
- **Lot B1 écrit le 20/12/2026** — la collecte, rien d'affiché encore :
  - `src/FaultTracePC.Core/Collectors/WingetCollector.cs` : `Collecter()` lance, après les deux interrogations, `winget pin list --disable-interactivity` (`ArgumentsEpingles`, lecture seule : ni `add`, ni `remove`) et range le résultat dans `BilanWinget.Epingles` (`InterrogationEpingles` : état, code, phrase de winget, lecture). Sous SYSTEM : « non vérifié », rien de lancé ; winget absent : « winget absent », sans nouvel essai. `InterpreterEpingles` donne l'état (code ≠ 0 → échec ; tableau lu → lu ; pas de tableau → « rien de signalé », phrase de winget gardée pour être citée). Le lancement de winget est mis en commun (`Lancer`) pour les deux usages, sans changement de comportement pour les mises à jour. `Epingles` ne change pas `BilanWinget.Complet`.
  - **Délai** : la liste des épingles a 30 secondes au plus, **prises sur ce qui reste des deux minutes** annoncées par l'info-bulle de la case (« Ajoute jusqu'à deux minutes à l'analyse ») ; s'il reste moins de 5 secondes, elle n'est pas demandée (état « délai dépassé »). L'info-bulle reste donc vraie sans être modifiée.
  - `src/FaultTracePC.Core/Collectors/LecteurWinget.cs` : `LectureWinget.VersionsIndeterminees` — le nombre qui commence la phrase de winget sur les versions indéterminées, reconnue à l'option `--include-unknown` qu'elle cite (non traduite par winget), cherchée dans toute la sortie ; `null` si winget n'en dit rien.
  - `tests/FaultTracePC.Tests/WingetEpinglesTests.cs` (nouveau, 10 tests) : la capture « tout le poste » du 20/12/2026 recopiée octet pour octet (1765 octets) — 11 lues sur 11 annoncées, **2** versions indéterminées ; la capture du 26/10 en donne **1** ; sans la phrase → `null` ; arguments en lecture seule ; capture des épingles → « lu », 2 épingles ; code d'erreur hors ligne → échec `0x8A15004B` ; code 0 sans tableau → phrase gardée ; les épingles ne changent pas le bilan ; le délai tient dans les deux minutes.
  - **Vérifié** dans l'environnement de Claude : **116 sur 116** (ces tests, ceux de `LecteurWinget`, `WingetCollector`, `MisesAJourLogiciels`, `LecteurEpinglesWinget`, du point 136, `RenduAnglaisTests`, `TraductionTests`). Le vrai lancement de `winget pin list` par FaultTracePC se vérifiera au premier diagnostic avec la case cochée, après le lot B2.
- **Lot B2 écrit le 20/12/2026** — le rapport :
  - `src/FaultTracePC.Core/Analysis/MisesAJourLogiciels.cs` : `Epingles(bilan)`, `RaisonEpingles(...)` (pourquoi la liste des épingles n'a pas été lue : échec avec son code, délai, winget absent, non vérifié sous SYSTEM, réponse illisible) et `PhraseVersionsIndeterminees(...)`. La conclusion « N logiciel(s) avec une mise à jour disponible » (ou « winget ne signale aucune mise à jour ») ajoute, sans changer son titre ni son niveau de confiance : « Épinglé(s) dans winget, donc absent(s) de cette liste même s'ils sont en retard : GLPI Agent 1.22 (1.22), Veyon (4.11.7.0). » et « 2 logiciel(s) pour tout le poste dont winget ne peut pas déterminer la version installée : il ne les liste pas, même s'ils sont en retard. »
  - `src/FaultTracePC.Core/Report/HtmlReportGenerator.cs` : dans la section « Mises à jour des logiciels (winget) », la ligne de chaque recherche dit aussi les versions indéterminées ; sous le tableau des mises à jour, « Logiciels épinglés » : un tableau (nom, identifiant, version, type d'épingle, source) précédé de « winget ne les met pas à jour, et ne les montre pas dans la liste ci-dessus, même s'ils sont en retard. Une épingle se pose exprès, pour garder une version : FaultTracePC ne la retire pas. » ; une liste non lue est dite avec sa raison ; une réponse sans tableau est **citée** (« winget n'en signale aucun (« … ») »), jamais traduite en « aucune épingle » ; rien quand la liste n'a pas été demandée. Textes nouveaux uniquement, en français et en anglais ; aucun texte existant modifié.
  - `tests/FaultTracePC.Tests/WingetEpinglesRapportTests.cs` (nouveau, 6 tests, sur les captures réelles) et `RenduAnglaisTests.cs` (le rapport de démonstration porte maintenant des épingles et des versions indéterminées, pour que le garde-fou « aucune phrase française dans le rapport anglais » couvre ces textes).
  - **Vérifié** dans l'environnement de Claude : **122 sur 122**. **Point 137 terminé** ; il partira dans la prochaine version avec les points 134, 135 et 136. Premier essai réel : un diagnostic local avec la case winget cochée, sur le poste de l'auteur (GLPI-Agent et Veyon épinglés).

## Points 142 à 144 — relecture du premier rapport distant de la 1.14.1 — CONSTATÉS, ÉCRITS et ESSAYÉS le 26/12/2026

### Point 142 — ce qu'un diagnostic à distance écrit au mauvais endroit

Le rapport affiche « Script PowerShell : `FaultTracePC\Reparation_PC_….ps1` » : un chemin **relatif**, sans disque ni dossier. Le service tourne sous le compte système, qui n'a pas toujours de dossier Documents ; Windows rend alors un nom vide, et le programme écrit par rapport au dossier courant d'un service, `C:\Windows\System32`. Sont concernés dans le code : le script de réparation et son lanceur (`RepairScriptGenerator`), et l'historique des analyses (`ScanHistory`), qui sert à « Évolution depuis le dernier scan ». Les rapports, eux, vont bien dans `ProgramData\FaultTracePC\Reports`.

**Deux conséquences** : le rapport envoie le lecteur vers un fichier qui n'est pas dans ses Documents ; et ces fichiers échappent à la protection du point 141. **Mesuré le 26/12/2026** sur le poste concerné : dix fichiers dans `C:\Windows\System32\FaultTracePC`, le plus ancien du 30/08/2026 ; le groupe Utilisateurs peut les lire. Le défaut est donc bien plus ancien que la 1.14.1.

**Proposé** : sous le compte système, écrire dans `C:\ProgramData\FaultTracePC`, qui est protégé ; dans un rapport distant, dire de se servir du bouton qui enregistre le script, déjà présent dans le rapport. Pour les anciens fichiers : reprendre l'historique, puis n'effacer que les fichiers dont le nom est exactement celui que FaultTracePC donne.

**Écrit** : `DossierDonnees.cs`, employé par le script de réparation, l'historique et la ligne de commande. Au démarrage du service, les anciens fichiers sont **copiés puis effacés**, et non déplacés : un fichier déplacé garde ses anciens droits. Rien n'est effacé sans une copie de même taille ; un fichier différent déjà présent n'est jamais écrasé ; un lien n'est jamais suivi. Tests : `DossierDonneesTests.cs`.

### Point 143 — une version qui a changé depuis les plantages

« Application instable : veyon-worker.exe (8 crashs) […] toujours installé (Veyon v4.11.7.0) — problème toujours d'actualité ». Or les huit plantages viennent de la version 4.11.5.0, écrite dans chaque événement de Windows. La règle ne compare que les dates, et la date d'installation de Veyon est absente sur ce poste.

**Proposé** : lire la version dans l'événement ; si celle qui est installée est plus récente, écrire « les plantages enregistrés viennent de la version 4.11.5.0, plus ancienne que celle installée : aucun ne montre que la version actuelle plante aussi ». L'avertissement RESTE : un programme peut garder un ancien numéro après une mise à jour, et rassurer à tort serait pire.

**Écrit** : version lue dans les données de l'événement 1000, comparée seulement si le premier numéro est le même. Tests : `VersionDuPlantageTests.cs`.

### Point 144 — un fichier dit présent, et dit introuvable

La carte des services dit « Vérifié : le programme des services qui ne démarrent pas existe encore », alors que les événements 7000 de PRI-Driver portent « Le fichier spécifié est introuvable ». Dernier échec le 14/12 : le fichier a pu revenir depuis, ou la vérification se trompe.

**Cause trouvée** (`sc.exe qc` le même jour) : PRI-Driver est un pilote en démarrage **à la demande** (START_TYPE 3). La collecte ne cherche que les pilotes qui démarrent avec Windows ; la phrase « Vérifié » était pourtant écrite dès que la liste des services avait été lue. **Le fichier manque bien** : le rapport de la 1.14.2 le dit, le même soir. Windows avait raison, et la phrase « existe encore » était fausse.

**Écrit** : la collecte note les noms dont le fichier a été cherché et trouvé ; « Vérifié » n'est écrit que si tous y sont. Un pilote à la demande sans fichier rejoint les inscriptions sans programme dès que Windows a noté son échec, pas avant.

---

## Point 139 — « aucun nom d'utilisateur Windows n'est collecté » : faux depuis la 1.12.0 — CONSTATÉ et CORRIGÉ en ligne le 26/12/2026

Les articles 30 et 31 de palisser.fr (« Données personnelles » / « Personal data ») disent : « Aucun nom d'utilisateur Windows n'est collecté — le logiciel ne lit jamais l'identité de la session ». Or la section « Derniers arrêts et démarrages » du rapport (point 125, depuis la 1.12.0) écrit qui a demandé l'arrêt : « demandé par shutdown.exe, au nom de DOMAINE\\utilisateur » (`ArretsEtDemarrages.cs`, compte lu dans l'événement 1074 de Windows). Claude ne l'avait pas relevé en relisant ces articles pour la 1.12.0 et les versions suivantes.

**Proposé** : corriger le texte des deux articles (« Un nom de compte Windows peut apparaître : celui qui a demandé un arrêt ou un redémarrage du poste, tel que Windows l'a noté. »). **Autre choix possible** : masquer le compte dans le rapport — mais savoir qui a éteint le poste sert au diagnostic, et le rapport reste sur le poste.

**Fait le 26/12/2026, go de l'auteur** : phrase fausse retirée des deux articles ; « Un nom de compte Windows peut apparaître : celui qui a demandé un arrêt ou un redémarrage du poste, tel que Windows l'a noté. » ajoutée au paragraphe « Ce qui peut identifier quelqu'un ». Pages publiques vérifiées.

**Phrase validée mais NON publiée** : « Le logiciel ne relève aucune autre identité de session. » Claude l'a vérifiée dans le code après l'avoir proposée : elle est fausse. `WindowsUpdateWindow.xaml.cs` écrit « Machine : … — utilisateur : … » en tête de `Documents\FaultTracePC\MajWindows_<date>.txt`, quand on se sert de la fenêtre Windows Update (depuis la 1.1). Ce fichier reste sur le poste et n'est pas dans le rapport. **Proposé à l'auteur** : ajouter « Le journal des mises à jour Windows, un fichier à part écrit dans vos Documents, note aussi le nom de l'utilisateur. » **Publié le 26/12/2026 dans les articles 30 et 31, go de l'auteur** ; pages publiques vérifiées.

**Relecture de toute la section dans le code (26/12/2026)** — deux phrases corrigées, **publiées le 26/12/2026 dans les articles 30 et 31, go de l'auteur**, pages publiques vérifiées :

1. **D'autres journaux notent l'utilisateur.** Le script de réparation et le script de déploiement ouvrent une transcription PowerShell (`Start-Transcript`), et PowerShell écrit le nom de l'utilisateur dans l'en-tête. Constaté sur un vrai `Reparation_log_*.txt` ; pour le déploiement, déduit du code, pas constaté sur un fichier. **Proposé**, à la place de la phrase sur le seul journal des mises à jour : « Les journaux des mises à jour Windows, des réparations et du déploiement, des fichiers à part, notent aussi le nom de l'utilisateur. »
2. **« Où cela vit. Dans votre dossier Documents, et nulle part ailleurs. » est faux.** `HtmlReportGenerator.WriteToDisk` copie chaque rapport dans `C:\ProgramData\FaultTracePC\Reports`, que le mode Client soit actif ou non ; la surveillance écrit son journal dans `C:\ProgramData\FaultTracePC\Flight`, avec des messages de Windows coupés à 220 caractères ; la console range dans le dossier temporaire de l'administrateur le rapport récupéré à distance. **Proposé** : « Dans votre dossier Documents, avec une copie dans C:\ProgramData\FaultTracePC\Reports, sur le même poste. Si la surveillance est installée, son journal est aussi dans C:\ProgramData\FaultTracePC. Et si vous activez le mode Client, la console de parc peut récupérer les rapports par le réseau local. »

**Demande de l'auteur (26/12/2026)** : ne plus valider petit bout par petit bout ; tout signaler d'un coup. Les quatre articles (30 à 33) ont donc été relus en entier et leurs affirmations au présent comparées au code. **Corrigé en une seule validation, publié le 26/12/2026** (pages publiques vérifiées sans session ; anglais aligné) :

- « Données personnelles » : manquent le nom du domaine Windows, le nom des cartes réseau (adresse MAC en partie masquée) et le nom donné aux disques ; « le rapport reste sur votre machine » ne tient pas compte du mode Client ; « deux usages centralisent » oublie le diagnostic à distance et l'archive des alertes de la console ; « aucun traitement à distance » n'est vrai que sans le mode Client.
- « FaultTracePC ne contacte jamais Internet de lui-même » : faux, voir le point 140. La phrase est aussi dans les deux README.
- « si vous activez le mode parc — écouter sur un port » : c'est le mode Client qui écoute, pas la console. « État en lecture seule » : la console peut aussi demander un diagnostic.
- « Activez la surveillance » (30 à 33) : le programme d'installation l'active déjà ; seule la version portable demande de le faire.
- 32 et 33 : la température du processeur « bloquée sur Windows 11 récent » ne dit pas que PawnIO la rétablit ; « il ne part nulle part » oublie le mode Client.
- README : commande d'installation encore en 1.5.1 ; passée en 1.14.0.

Retouche faite sans la montrer avant : « mais rien réparer ni installer par ce canal » est devenu « Par ce canal, la console ne peut rien réparer ni installer », plus clair. **Reste** : la section « Nouveau en 1.14.0 » des articles 30 et 31 dit « Tout ce qui contacte Internet le dit » ; ce sera vrai avec la prochaine version, à rectifier dans sa section.

---

## Point 140 — l'analyse profonde (WinDbg) contacte Internet sans le dire — CONSTATÉ et ÉCRIT le 26/12/2026

`CdbAnalyzer.cs` donne à CDB le serveur de symboles de Microsoft (`https://msdl.microsoft.com/download/symbols`). La case « Analyse profonde (WinDbg) » est cochée par défaut ; l'assistant guidé et le diagnostic à distance font la même analyse. Le contact n'a lieu que si WinDbg est installé et qu'il y a un vidage d'écran bleu à lire. L'assistant guidé lance aussi de lui-même `DISM /RestoreHealth` quand l'image de Windows est abîmée, et DISM télécharge alors les fichiers sains.

Oublié le 21/12/2026, quand la règle « tout ce qui contacte Internet le dit » a été posée : la recherche avait porté sur winget, GitHub et Windows Update. Les notes de la 1.14.0 et palisser.fr affirment donc à tort que tout est annoncé.

**Proposé** : le dire dans les bulles d'aide (case, assistant, réparation DISM, diagnostic à distance) et afficher l'avertissement orange à côté de la case tant qu'elle est cochée. Ne pas la décocher : c'est elle qui nomme le pilote fautif.

**Écrit le 26/12/2026** : mention orange « 🌐 peut contacter Internet (Microsoft) » à côté de la case ; bulles d'aide de la case, de l'assistant guidé, de la réparation DISM et du diagnostic à distance ; une ligne dans la confirmation du diagnostic à distance. Deux bulles disaient aussi une chose fausse et sont corrigées : « ne contacte jamais Internet de lui-même » (case « au démarrage ») et « ne télécharge et n'installe jamais rien tout seul ». Garde : `AvertissementInternetTests.cs`.

---

## Point 141 — les rapports copiés dans ProgramData sont lisibles par tous — MESURÉ et ÉCRIT le 26/12/2026, essai commencé

`icacls` sur `C:\ProgramData\FaultTracePC\Reports` d'un poste installé : le groupe Utilisateurs peut lire (RX) et créer des fichiers (WD, AD), droits hérités de ProgramData. Une autre personne qui ouvre une session sur le même poste peut donc lire les rapports. Seul `remote.json` est protégé (1.5.0). Mesuré sur un seul poste ; les droits étant hérités, les autres devraient être dans le même cas.

**Proposé** : réserver tout le dossier `C:\ProgramData\FaultTracePC` au compte système et aux administrateurs, y compris sur les postes déjà installés. D'après le code, rien ne devrait casser : l'application et la ligne de commande exigent les droits d'administrateur, le service tourne sous le compte système. **À prouver par un essai** (application, service, diagnostic à distance) avant publication.

**Écrit le 26/12/2026** : `FileProtection.RestrictFolderToSystemAndAdministrators` et `RemoteConfig.ProtegerLeDossier`, appelé au démarrage du service et de l'application, avant chaque copie de rapport et à l'enregistrement de la configuration. Garde-fou : si le dossier ou un de ses sous-dossiers est un lien vers un autre endroit du disque, on ne touche à rien et on l'écrit dans `erreurs.log`.

**Trouvé en écrivant** : avec la version portable, le service de surveillance s'exécute depuis `C:\ProgramData\FaultTracePC\Service`, sous le compte système. Un utilisateur ordinaire pouvait y déposer un fichier que le service aurait pu charger. Le programme d'installation n'est pas concerné (Program Files). Corrigé dans le même lot : dossier protégé AVANT la copie, sinon le service n'est pas installé ; ancien contenu vidé avant de recopier.

**Conséquence** : ouvrir `C:\ProgramData\FaultTracePC` ou `erreurs.log` hors du logiciel demande désormais les droits d'administrateur. **Limite** : un dossier créé par un utilisateur avant l'installation lui appartient encore, et le propriétaire d'un dossier peut en changer les droits.

**Essai du 26/12/2026, sur un poste déjà installé en 1.14.0** : compilation sans erreur, 1 240 tests sur 1 240 dans une session administrateur. Après l'ouverture de l'application compilée, `icacls` sur `Reports` ne montre plus que le système et les administrateurs, en droits hérités du dossier parent : les fichiers déjà présents sont donc couverts. Le service, encore en 1.14.0, répondait toujours à la console. **Deuxième passage le même jour** : 1 244 tests sur 1 244, boutons et avertissements bien placés (captures de l'auteur). Une des captures montre le service **arrêté** à l'ouverture de l'application, puis redémarré par le bouton, sans erreur. Explication probable, **à confirmer par l'auteur** : le menu de l'icône près de l'horloge propose « Tout arrêter (surveillance comprise) et quitter », et il fallait fermer FaultTracePC avant de compiler. Vu au passage : « Ouvrir FaultTracePC », dans ce menu, restait en français dans la version anglaise ; corrigé. **Reste** : un diagnostic à distance avec le paquet de la prochaine version, et la surveillance installée depuis l'archive ZIP.

**Pas vérifié par Claude** : les droits de Windows ne se testent pas dans son environnement, et la partie WPF ne s'y compile pas. Les deux tests qui relisent les droits du dossier ne comptent que dans une session administrateur ; ailleurs ils passent sans rien vérifier.

---

## Point 138 — console : boutons coupés et boutons désactivés illisibles — CONSTATÉ et ÉCRIT le 26/12/2026

**Constaté** sur les captures de la 1.14.0, onglet Supervision :
1. **« Rapport du parc » disparaît quand la case winget est cochée.** Les boutons du bas étaient sur une seule rangée alignée à droite, sans retour à la ligne : la mention « le poste contactera Internet » l'allonge, et le premier bouton sort de la fenêtre. Défaut apporté par Claude au lot 1-b2 — et **déjà visible sur la capture de l'essai du 22/12**, où Claude ne l'a pas vu. Contournement en 1.14.0 : agrandir la fenêtre, ou décocher la case.
2. **« Lancer un diagnostic à distance » devient illisible pendant le diagnostic** : texte blanc sur fond presque blanc. Même défaut que celui du 23/10/2026 (point 116), corrigé alors dans une seule fenêtre. Trois autres boutons l'avaient : « Lancer la réparation » et « Analyser cette machine » (fenêtre principale), le bouton de départ de la réparation guidée.

**Écrit** : `ParkWindow.xaml` — les boutons passent à la ligne quand la place manque ; la case, son avertissement et son bouton restent ensemble. `MainWindow.xaml`, `GuidedRepairWindow.xaml`, `ParkWindow.xaml` — les quatre boutons prennent le style existant `BoutonPrincipal` (gris, texte foncé, quand ils sont désactivés). `BoutonsDesactivesTests.cs` (1 test) : un bouton qui peut être désactivé ne fixe pas son texte en blanc ; vérifié qu'il échoue sur les fichiers d'avant. Vérifié chez Claude : 146 tests du banc réduit, fichiers d'écran bien formés ; l'affichage lui-même se vérifie chez l'auteur.

**Suite, constatée le 26/12/2026 sur une autre capture de l'auteur** : le bouton « Surveillance : ACTIVE », sous la souris, était blanc sur bleu clair, illisible. C'est le survol ordinaire de Windows ; tous les boutons à texte blanc sans le style `BoutonPrincipal` étaient touchés. Corrigé : langue, « ? », surveillance, « Je ne sais pas ce que j'ai », Vérifier, Déployer, Appliquer (réseau), point de restauration. Chacun garde sa couleur. Sur la même capture, l'avertissement Internet de l'analyse WinDbg (point 140) passait seul à la ligne suivante, devant la case winget : case et avertissement sont maintenant dans un même bloc. Gardes ajoutées dans `BoutonsDesactivesTests.cs`.

---

## Point 134 — rapport du parc : des écrans bleus anciens présentés comme « cause commune critique » — ÉCRIT le 12/12/2026

**Constaté** au rapport du parc du 10/12/2026 (ligne 1.13.0 du tableau des versions, incohérence (d)) : carte **critique** « Le même écran bleu frappe 2 postes : VIDEO_SCHEDULER_INTERNAL_ERROR », alors que les rapports des deux postes datent ces écrans bleus du 06/02/2026 et du 04/05/2026 et les disent « antérieurs à la période analysée (30 jours) : rappelé ici, il ne décide pas du verdict » (point 105) ; le pilote graphique avait été changé depuis (06/08/2026). **Cause, lue dans le code** : `ParkComparator` (parties 3 « même code d'arrêt » et 4 « même pilote mis en cause ») regroupait tous les écrans bleus du résumé de chaque poste, sans regarder leur date.

**Go de l'auteur le 12/12/2026** (« go 2 »), après la proposition du même soir.

**Écrit** :
- `Analysis/ParkComparator.cs` : `DansLaPeriode` — un écran bleu compte comme « de la période » s'il est postérieur à `GeneratedAt − ScanPeriodDays` du résumé du poste, la même limite que le rapport du poste (`RulesEngine.DebutDePeriode`) ; un résumé sans période connue (0) est traité comme avant. Parties 3 et 4 : la carte reste **critique** (texte inchangé) seulement si **au moins deux postes** l'ont eu pendant leur période analysée ; sinon, une carte **Information** — « Un même écran bleu ancien sur N postes : … » / « Le pilote … a été mis en cause autrefois sur N postes » — qui donne la date du dernier sur chaque poste, dit qu'ils sont tous antérieurs à la période (ou qu'un seul poste l'a eu dans sa période : « le rapprochement est trop faible pour conclure à une cause commune »), et conseille « rien à faire tant que cet écran bleu ne revient pas ».
- `tests/…/ParcEcransBleusAnciensTests.cs` (nouveau, 5 tests, dates des rapports réels) : deux écrans bleus anciens → Information, dates citées ; deux de la période → critique comme avant ; un seul poste dans sa période → Information ; résumé sans période → comportement d'avant ; même pilote mis en cause autrefois → Information.
- Vérifié chez Claude : 982 cas réussis (977 + les 5 nouveaux), les 21 mêmes échecs d'environnement qu'avant (Linux) ; les tests de traduction passent. Le changement est dans le noyau, utilisé par la console : il agira quand la console aura la version qui le contient — rien à redéployer sur les postes pour lui. **CI verte le 12/12/2026** (relevé par l'auteur) — compilation et tests sous Windows compris.

**Reste, noté le 10/12/2026, sans décision** : la console et le rapport du parc comptent encore « critiques » les alertes de température écrites avant la 1.13.0, alors que le rapport de diagnostic les relit « à surveiller » (même famille ; elles sortent d'elles-mêmes de la fenêtre de 90 jours).

---

## Point 133 — la langue écrite sur un poste par le déploiement depuis la console — CONSTATÉ le 10/12/2026, décision attendue

**Constaté** (poste de l'auteur passé en anglais, FaultTracePC 1.13.1 installé, rapport de 20:56 et commandes relevées par l'auteur) : l'application reste en français alors que la langue d'affichage de la session est `en-GB` (`Get-UICulture`) et qu'aucune langue n'est forcée (`Get-WinUILanguageOverride` vide). Le fichier de langue **du poste**, `C:\ProgramData\FaultTracePC\langue.txt`, contient `fr`.

**Cause, lue dans le code** : l'ordre de résolution de `Lang.Resolve` est — argument de ligne de commande, puis préférence **de l'utilisateur** (`Documents\FaultTracePC\langue.txt`), puis préférence **du poste**, puis langue de la session. Quand l'utilisateur est en « auto », la préférence du poste (`fr`) passe donc avant la session (`en`) — c'est voulu (« c'est précisément quand la session dit français et que l'administrateur veut l'anglais que ce réglage existe »). Et ce `fr` vient du déploiement : la console passe sa propre langue au script (`ParkWindow.Inventaire.cs` : « La langue du parc suit celle de l'interface »), qui installe avec `FTPCLANG=<langue de la console>` (`Deployer-FaultTracePC.ps1`). **Tout poste déployé depuis une console en français est donc fixé en français**, quelle que soit la langue de ses utilisateurs.

**Pourquoi c'était fait, et pourquoi ce n'est plus nécessaire** : le but affiché était qu'« un rapport produit sur un poste distant sorte dans la langue de l'administrateur ». Or, depuis le point de la 1.5.2, la console joint SA langue à chaque demande (`TelemetryService` lit `?lang=` dans la requête) : le rapport distant suit la console, quelle que soit la langue du poste. Et les titres d'alerte reçus sont réécrits dans la langue de la console (`AlertCatalog.LocalizeAll`, point 122). Le réglage du poste n'apporte donc plus rien à l'administrateur, mais impose sa langue à l'utilisateur du poste.

**Détail relevé au passage, sans conséquence** : sur ce poste, le dossier Documents est redirigé vers un autre disque ; `$env:USERPROFILE\Documents` ne contient donc pas la préférence de l'utilisateur, mais FaultTracePC la cherche bien au bon endroit (`Environment.SpecialFolder.MyDocuments`). La préférence de l'utilisateur y valait `en` au moment du relevé (l'auteur avait d'abord relevé `auto`) : elle passe avant celle du poste, l'application doit donc s'afficher en anglais à son prochain démarrage — à confirmer.

**Proposé à l'auteur le 10/12/2026, décision attendue** : que le déploiement depuis la console installe avec `FTPCLANG=auto` au lieu de la langue de la console — chaque poste suit alors la langue de Windows de son utilisateur ; les rapports distants et les alertes restent dans la langue de l'administrateur (voir ci-dessus). Un redéploiement efface le `fr` déjà écrit (« `FTPCLANG=auto` efface un réglage posé auparavant »). Le paramètre `-Langue` du script ne sert qu'à cela (lu dans le script : sa seule utilisation est `FTPCLANG=$langue`) ; sa valeur par défaut, `fr`, serait à revoir de la même façon pour un usage du script seul (clé USB, article 34). Une langue imposée à tout un parc reste possible à la main (`FTPCLANG=fr` par stratégie de groupe, ou `FaultTracePC.Cli.exe --set-machine-lang`). Contournement immédiat sur un poste : `FaultTracePC.Cli.exe --set-machine-lang auto` en administrateur.

---

## Point 132 — remises à zéro du réseau, proposées seulement quand le diagnostic les justifie — RETENU pour plus tard le 06/12/2026

**Origine** : le 02/12/2026, l'auteur a lu un article sur **FixWin 11** (The Windows Club, gratuit, portable, version 11.2.0 du 13/06/2025 d'après MajorGeeks — non vérifié chez l'éditeur, dont la page n'a pas pu être lue). FixWin applique des réparations toutes faites (modifications du registre ou commandes), rangées en six catégories, et des remises à zéro (« Quick Fixes ») : Winsock, TCP/IP, cache DNS, stratégies de groupe, pare-feu, base WMI. **Il ne diagnostique rien** : l'utilisateur choisit la recette. Il ne crée pas de point de restauration lui-même (MajorGeeks et Softpedia disent que c'est à l'utilisateur de le faire avant). Comparaison faite ce jour-là : FaultTracePC répond à « pourquoi ce PC a un problème ? », FixWin à « je connais le symptôme, quelle recette ? » — ils se complètent. Ce que FixWin a de solide existe déjà dans la réparation guidée (`GuidedRepairWindow.xaml.cs`) : vrai point de restauration (`Checkpoint-Computer`), DISM puis sfc dans le bon ordre, compte rendu illisible dit comme tel.

**Retenu par l'auteur le 06/12/2026** (« je suis d'accord avec les deux points et toutes les remarques que tu as faites ») :
- proposer une remise à zéro du réseau (Winsock, cache DNS, éventuellement TCP/IP) **seulement** quand le diagnostic trouve un problème réseau qui la justifie — un bouton de la réparation guidée, relié à la carte du rapport comme les autres boutons de la boîte à outils, **jamais en libre-service** ;
- un point de restauration avant, comme pour sfc et DISM ;
- une seule réparation à la fois (le développeur de FixWin le conseille lui-même, d'après MajorGeeks).

**Exclu** :
- **stratégies de groupe locales et pare-feu** — sur un poste du domaine, les remettre à zéro efface des réglages posés exprès ;
- **base WMI** — c'est d'elle que lisent FaultTracePC, GLPI-Agent et d'autres outils ; Microsoft la réserve au dernier recours, d'après le souvenir de Claude — **non vérifié auprès d'une source Microsoft**, à vérifier si le sujet revient.

**Avis de Claude, noté** : moins de valeur que le lot D du point 129 (qui détecte ce que personne ne voit) ; ici, ce n'est qu'un raccourci vers des commandes connues. **Avant d'écrire** : go de l'auteur ; dire quels constats du diagnostic justifient chaque remise à zéro ; documentation Microsoft de chaque commande.

Sources : [FixWin 11 — MajorGeeks](https://www.majorgeeks.com/files/details/fixwin_11.html) ; [FixWin 11 Review — Softpedia](https://www.softpedia.com/reviews/windows/fixwin-11-review-536743.shtml).

---

## Point 131 — surveiller les composants de FaultTracePC — ÉCRIT le 22/11/2026

**Go de l'auteur le 22/11/2026** pour les propositions 1 et 3 du contrôle des composants (section suivante) ; la proposition 2 est un réglage GitHub, fait par l'auteur.

1. **Une faille connue « élevée » ou « critique » arrête la construction** — `Directory.Build.props` (nouveau, à la racine du dépôt, donc valable pour tous les projets : application, ligne de commande, service, tests) : `<WarningsAsErrors>$(WarningsAsErrors);NU1903;NU1904</WarningsAsErrors>`, réglage recommandé par Microsoft. Les failles faibles et moyennes (NU1901, NU1902) restent des avertissements. Conséquences voulues : la CI peut passer au rouge **sans changement de code**, le jour où une faille est publiée pour un composant déjà utilisé ; la construction du MSI s'arrête aussi. Si une faille n'a pas de correctif : `NuGetAuditSuppress`, faille par faille, en dernier recours, avec la raison écrite ici. Vérifié chez Claude : le fichier est lu par la construction (`WarningsAsErrors` contient bien NU1903 et NU1904) ; la CI dira si un composant actuel est déjà touché.
2. **Alertes Dependabot** — constaté sur la capture de l'auteur du 22/11/2026 : **déjà activées** (« Dependabot alerts : On »), sans qu'il y ait touché ; « Dependabot security updates » (propositions de modification automatiques) désactivé, comme conseillé ; « Malware alerts » désactivé, puis **activé par l'auteur le 22/11/2026** sur conseil de Claude (simple alerte ; composants couverts non vérifiés) ; une règle de tri automatique active (réglage par défaut de GitHub, non examinée). **CI verte le 22/11/2026** avec `Directory.Build.props` : aucun composant actuel n'a de faille connue élevée ou critique.
3. **Tâche planifiée mensuelle du 15 élargie** (le 22/11/2026, même identifiant, même horaire : le 15 à 8 h 50, heure de Paris) — renommée « FaultTracePC : contrôle mensuel des composants (.NET, capteurs, WiX, tests, CI) » ; en plus de .NET et des quatre bibliothèques Microsoft : LibreHardwareMonitorLib, les trois paquets de test, l'outil WiX (avec le rappel de lire la licence avant un passage en version 7) et les actions GitHub ; conclusion en tableau, en séparant « mise à jour de sécurité » de « simple nouvelle version » ; elle ne modifie toujours rien. Le piège du tableau `releases.md` en retard (15/11/2026) y est rappelé. Prochaine exécution : 15/12/2026.

---

## Contrôle des composants de FaultTracePC — 22/11/2026

**Question de l'auteur** : « est-ce qu'il est possible de contrôler si ce qu'on utilise pour FaultTracePC est à jour […] parce qu'il y a beaucoup de failles en ce moment ». Contrôle fait par Claude le 22/11/2026 (fichiers du projet lus sur le poste de l'auteur ; versions publiées lues sur les pages officielles) — aucun fichier du projet modifié.

| Composant | Rôle | Version du projet | Constat du 22/11/2026 |
|---|---|---|---|
| .NET (embarqué) et 4 bibliothèques Microsoft (`System.Management`, `System.Diagnostics.EventLog`, `System.DirectoryServices`, `Microsoft.Extensions.Hosting.WindowsServices`) | livrés avec le logiciel | 10.0.15 | à jour : mise à jour de sécurité du 10/11/2026 ; suivante le 08/12/2026 (contrôle automatique du 15 de chaque mois) |
| `LibreHardwareMonitorLib` | livré (capteurs ; passe par le pilote PawnIO) | 0.9.6 | dernière version **stable** d'après sa page NuGet (seule une préversion 0.9.7 existe) ; aucune alerte de faille affichée |
| Outil WiX (construction du MSI) | sert à construire, pas livré tel quel | 6.0.2 (28/08/2025) | aucune version 6 plus récente ; une **7.0.1** existe (26/10/2026). Contenu sécurité des versions 7 : **non vérifié** (notes réduites à des liens). Les pages de version mentionnent une licence « Open Source Maintenance Fee » : à lire avant tout passage en 7 |
| Paquets de test (`xunit.v3` 3.2.2, `xunit.runner.visualstudio` 3.1.5, `Microsoft.NET.Test.Sdk` 18.8.1) | tests seulement, jamais livrés | — | versions récentes non vérifiées ce jour |
| Actions GitHub (`actions/checkout@v5`, `actions/setup-dotnet@v5`, `actions/upload-artifact@v6`) | CI | — | versions récentes non vérifiées ce jour |

**Ce qui surveille déjà, sans rien faire** : à chaque `dotnet restore` (donc à chaque CI), l'audit NuGet vérifie les paquets contre la base des failles connues ; pour un projet en .NET 10, il vérifie **aussi les paquets indirects** (`NuGetAuditMode` = `all` par défaut, documentation Microsoft). Mais il n'émet que des **avertissements** (NU1901 à NU1904) : une CI reste verte même avec une faille connue — à lire dans le journal de la CI.

**Proposé à l'auteur le 22/11/2026** (l'auteur penche pour les trois et demande l'avis de Claude ; avis donné le même jour : oui aux trois — 1 limité à « élevée » et « critique », 2 limité aux **alertes**, sans demandes de fusion automatiques, 3 parce que l'audit NuGet ne voit ni l'outil WiX ni les actions GitHub ; go attendu pour 1 et 3, le 2 est un réglage que fait l'auteur) : 1) faire échouer la CI sur une faille connue de gravité élevée ou critique (NU1903, NU1904) ; 2) activer, dans les réglages GitHub du dépôt, les alertes Dependabot (l'auteur clique, rien à écrire dans le dépôt) ; 3) élargir la tâche planifiée mensuelle du 15 (aujourd'hui : .NET seulement) à LibreHardwareMonitor, WiX, les paquets de test et les actions GitHub.

Sources : [NuGetAudit et paquets indirects (.NET 10) — Microsoft Learn](https://learn.microsoft.com/en-us/dotnet/core/compatibility/sdk/10.0/nugetaudit-transitive-packages) ; [LibreHardwareMonitorLib — NuGet](https://www.nuget.org/packages/LibreHardwareMonitorLib/) ; [Versions de WiX — GitHub](https://github.com/wixtoolset/wix/releases).

---

## Point 130 — rapport du parc : ne comparer que les pilotes réellement chargés — ÉCRIT le 17/11/2026

**Constaté** au rapport du parc du 17/11/2026 et **confirmé le même jour** par l'auteur sur un poste à processeur Intel (voir « Mode parc de la 1.12.0 en usage réel », constat 2) : des pilotes de puce AMD « à mettre à jour », alors qu'ils y sont « Stopped », jamais chargés. Cause, lue dans le code : le résumé d'un diagnostic gardait tous les pilotes inscrits dans Windows (`Win32_SystemDriver`), et le comparateur les comparait tous.

**Ordre de travail décidé le 17/11/2026** — l'auteur : « on continue avec ton avis d'expert par rapport à ce qui a été dit ce jour et constaté » : 1) ce point 130 ; 2) le lot A du point 120, **élargi** (sans plantage à expliquer, une alerte en temps réel ne fait plus écrire de « cause » au verdict) — compris comme accepté par cette phrase, à confirmer par l'auteur au moment d'écrire ; 3) le point 88 (correction de `Update-LigneCsv`, puis le bouton « Réveiller ») ; 4) le lot C du point 120. Le tout dans une seule version **1.13.0**, publiée après la mise à jour de sécurité de .NET du 08/12/2026.

**Écrit** (défaut constaté, sans demande) :
- `Report/ScanHistory.cs` : `ScanSummary.PilotesCharges` — noms de fichier des pilotes à l'état « Running » (valeur non traduite de WMI, relevée telle quelle sur un Windows en français), **champ ajouté sans changer le format** comme aux points 99 et 126 ; `null` si aucun état n'a été lu (mieux vaut tout comparer que rien) ; méthode `PilotesCharges` ;
- `Analysis/ParkComparator.cs` : quand un poste a transmis cette liste, seuls ses pilotes chargés entrent dans les cartes « pilote ancien partagé » et « divergence de version » ; un poste plus ancien, sans la liste, garde l'ancien comportement ;
- `tests/…/PilotesChargesTests.cs` (nouveau, 4 tests, versions du rapport réel) : un pilote inscrit mais jamais chargé n'est plus comparé, un pilote chargé partout garde sa carte ; résumé ancien sans la liste : comportement d'avant ; le résumé ne garde que les pilotes « Running » ; sans aucun état lu, pas de liste.
- Vérifié chez Claude : 49 cas sur 49 (les 4 nouveaux et les tests existants du comparateur de parc et du format des résumés). Environnement de test de Claude recréé ce jour (le précédent avait disparu) ; un test a dû y être lancé avec des chemins à barres obliques (`/`), Linux ne découpant pas les chemins Windows — sur Windows (CI), le test tel qu'écrit s'applique. Fichiers du poste comparés avant écriture, empreintes vérifiées après.
- **CI verte le 22/11/2026** (relevé par l'auteur).

**Effet sur le vrai parc** : seulement quand les postes auront la version qui écrit ce champ, et un diagnostic récent. **Non traité ici** : la comparaison entre modèles différents (pilotes audio Realtek d'un fabricant à l'autre) — question à part, à décider.

---

## Mode parc de la 1.12.0 en usage réel — VÉRIFIÉ les 16 et 17/11/2026

**Question de l'auteur** (16/11/2026) : « la dernière version en mode parc lit-elle tout comme il le faut ? ». Matière : captures de la console (16/11), trois diagnostics à distance et un rapport du parc (17/11, 08:06–08:15), lus par Claude. Noms de postes remplacés ici par leur rôle.

**Lu correctement** : 11 postes en « surveillance active », relevés à jour ; diagnostics à distance complets (sections de la 1.12.0 présentes, alertes en français, texte nuancé du point 123 — dont le cas LibreOffice) ; rapport du parc produit. Le poste injoignable en permanence depuis le travail est le PC du domicile de l'auteur (adresse de réseau domestique) : normal.

**Cases vides expliquées** : température du processeur — PawnIO absent (décision 2, ouverte), et chaque rapport le dit ; température de la carte graphique vide sur deux postes — **confirmé par l'auteur** : pas de carte graphique, écran branché sur la sortie vidéo de la carte mère, donc pas de capteur à lire.

**Doutes levés** :
- le poste suivi depuis le début (installé pour un problème signalé par une collègue) affichait 37 alertes critiques sur 90 jours dans la console : **aucune dans les 30 derniers jours** — elles sont antérieures ; depuis le 02/11, seulement des avertissements (erreurs PCI Express corrigées sur le même port que les autres postes de la salle, défaut commun au modèle) ; 72 « erreurs disque » du 13/11 à 09:05 sur un support débranché depuis (clé USB probablement), « rien à réparer » dit le rapport ;
- le poste d'une salle de cours (8 Go de RAM) : mémoire engagée jusqu'à 97 % le 13/11, plusieurs fois au-dessus de 90 % ; **cause confirmée par l'auteur** : l'enseignante ouvre beaucoup d'onglets dans Edge. Aucun plantage ;
- le rapport du parc du 17/11 à 08:15 ne compare que 6 postes sur 12 : cinq postes de la salle étaient éteints à cette heure-là — la carte du point 126 ne peut alors pas apparaître ; un rapport du parc se génère de préférence quand la salle est en service.

**Constaté, à traiter (rien d'écrit dans le code)** :
1. **Verdict « Cause la plus probable : SATURATION DE LA MÉMOIRE » sans aucune panne** sur le poste de la salle de cours : une alerte en temps réel classée critique suffit à faire écrire une « cause » — même famille que le « MATÉRIELLE » du poste de l'auteur (point 120, A + C). Proposé à l'auteur le 17/11/2026 : élargir le lot A — sans plantage à expliquer, le verdict dit « pas de panne, mais un point de vigilance : … », l'alerte restant visible. **Décision attendue.**
2. **Cartes « divergence de version » de pilotes non pertinentes** : le résumé d'un diagnostic (`Report/ScanHistory.cs`, `DriverVersions`) garde **tous** les pilotes inscrits dans Windows (`Win32_SystemDriver`), chargés ou non ; le comparateur (`Analysis/ParkComparator.cs`) compare donc aussi des pilotes livrés avec Windows et inutilisés. Exemple du 17/11 : des pilotes de puce AMD (`amdi2c.sys`, `amdgpio2.sys`) « à mettre à jour » sur des postes à processeur Intel, d'après la version installée par le fabricant sur le seul portable AMD du parc ; et des pilotes audio Realtek comparés entre modèles différents (une version de constructeur est propre à son modèle). **Vérifié par l'auteur le 17/11/2026** sur un poste à processeur Intel : `amdi2c` et `amdgpio2` sont « Stopped », démarrage « Manual » — inscrits dans Windows, jamais chargés. **Défaut confirmé** — corrigé au point 130 (17/11/2026). Piste : garder dans le résumé, en plus, la liste des pilotes réellement chargés (champ ajouté sans changer le format, comme aux points 99 et 126) et ne comparer que ceux-là ; un poste plus ancien, sans ce champ, garde l'ancien comportement. La comparaison entre modèles différents (pilotes audio Realtek) est une question à part, à décider.
3. **Alerte en temps réel « Erreur disque signalée par Windows »** : elle conseille « Sauvegarder les données importantes sans attendre » pour un support débranché (clé USB) ; le rapport, lui, conclut « rien à réparer ». Même famille : l'alerte en temps réel en dit plus qu'elle ne sait. Noté, pas de décision.
4. Recommandation de la carte mémoire : la phrase sur WSL/Docker (au conditionnel) ne sert à rien sur un poste bureautique. Noté.

---

## Point 129 — ce qui démarre avec Windows — RETENU pour plus tard le 17/11/2026

**Origine** (discussion du 17/11/2026) : l'auteur a entendu parler d'**Autoruns** (Sysinternals, Microsoft) en le croyant intégré à Windows, et y a vu un moyen de repérer virus et mouchards. **Autoruns n'est pas livré avec Windows** (téléchargement gratuit sur le site de Microsoft, ou lancement depuis Sysinternals Live — version 14.3 du 17/06/2026 d'après sa page) : l'auteur ne veut pas dépendre d'un outil à installer. Mais Autoruns ne fait que lire des emplacements que **Windows fournit lui-même** (registre, Planificateur de tâches, services, signatures des fichiers) : FaultTracePC peut les lire directement. Règle : **ne rien copier d'Autoruns** (ni code, ni liste d'emplacements) ; partir de la documentation de Microsoft. Retenu par l'auteur (« je prends tout ça »), à faire plus tard, dans cet ordre :

**Lot A — « Nouveau au démarrage depuis le dernier diagnostic »** (priorité de l'auteur et de Claude). Dans la partie « Évolution depuis le dernier scan » du rapport, qui dit déjà « Pilotes mis à jour » (`Report/ScanHistory.cs`) : « N nouveaux programmes démarrent avec Windows depuis le … ». Intérêt : relier la date d'apparition d'un élément au démarrage à la date où les plantages ont commencé — le métier de FaultTracePC. Intérêt secondaire, sans rien prétendre de plus : un logiciel indésirable doit s'ajouter au démarrage pour survivre à un redémarrage ; il apparaîtrait là comme un **changement constaté**, jamais comme « virus détecté ». Pour comparer, le résumé d'un diagnostic devra garder la liste de ces éléments (ajout de champ sans changer le format, comme aux points 99 et 126).

**Lot B — restes de désinstallation, au-delà des services et pilotes** (prolonge le point 123). `Collectors/ServiceCollector.cs` repère déjà les services et pilotes dont le programme est introuvable ; ajouter les clés « Run » du registre (machine et utilisateur) et les **tâches planifiées** dont le programme est introuvable (une tâche qui lance un programme supprimé échoue en silence ou affiche une erreur à chaque ouverture de session). Même texte nuancé qu'au point 123 : « souvent un reste de désinstallation, mais pas forcément ».

**Lot C — points de démarrage détournés** : peu nombreux, presque toujours à leur valeur d'origine, et quand ils changent, cause de pannes **et** technique connue de logiciels malveillants :
- programme lancé à l'ouverture de session (Winlogon « Shell » et « Userinit » ; normalement l'Explorateur Windows et userinit.exe) — classé technique de persistance par MITRE ATT&CK (T1547.004) ; remplacé, il donne par exemple un écran noir à la connexion ;
- DLL injectées dans tous les programmes (« AppInit_DLLs ») — Microsoft les déconseille (« même légitimes, elles peuvent provoquer des blocages et des problèmes de performance ») et les désactive quand le démarrage sécurisé est actif (depuis Windows 8) ;
- détournement du lancement d'un programme (« Image File Execution Options », valeur « Debugger »).
Exception légitime connue : des outils qui remplacent volontairement le Gestionnaire des tâches. Formulation retenue : « configuration de démarrage inhabituelle », **jamais** « virus ».

**Lot D — réglages de démarrage oubliés après un dépannage (msconfig)** — idée discutée le 25/11/2026 (question de l'auteur : que tirer de dxdiag et de msconfig ?), retenue par l'auteur le 06/12/2026 (« je suis d'accord avec les deux points et toutes les remarques que tu as faites »). msconfig ne fait rien lui-même : il modifie la configuration de démarrage de Windows (BCD) et la liste des services lancés. Une case cochée pour dépanner, jamais décochée, laisse le poste bridé sans que personne sache pourquoi. À relever, avec la réparation en une phrase :
- **démarrage sécurisé** resté actif (`safeboot`) — le poste redémarre toujours en mode sans échec ;
- **nombre de processeurs** limité (`numproc`) — poste anormalement lent ;
- **mémoire maximale** limitée (`truncatememory` / `removememory`) — moins de mémoire utilisable qu'installée ;
- **vidéo de base, journal de démarrage, pas d'écran de démarrage, débogage** (`basevideo`, `bootlog`, `quietboot`, `debug`) — démarrage ou affichage dégradés ;
- **démarrage sélectif ou diagnostic** jamais annulé (le « clean boot » de Microsoft, qui dit lui-même de revenir ensuite au démarrage normal) — antivirus, impression ou logiciels qui ne démarrent plus.
Intérêt : presque aucune fausse alerte (sur un poste d'établissement, aucun de ces réglages n'a de raison d'être actif) ; une cause de lenteur ou de panne que les journaux de Windows ne montrent pas. Même règle que le lot C : constater et dire comment revenir en arrière (« msconfig › Démarrage › décocher », « msconfig › Général › Démarrage normal »), **jamais** modifier soi-même.
- **Droits** : FaultTracePC demande déjà les droits d'administrateur (`requestedExecutionLevel level="requireAdministrator"` dans les deux `app.manifest`, remarque de l'auteur le 06/12/2026) — la lecture de la configuration de démarrage (`bcdedit /enum` ou le fournisseur WMI de Microsoft) ne devrait donc pas poser de problème de droits ; reste à le constater sur un poste.
- **À mesurer avant d'écrire** : l'endroit exact où msconfig enregistre le démarrage sélectif (non vérifié) ; la sortie réelle de `bcdedit /enum` sur un poste propre et sur un poste réglé exprès, pour connaître les valeurs d'origine.
- **Mesure du 06/12/2026, poste de l'auteur (Windows 11 en français), `bcdedit /enum "{current}"` en administrateur** : aucun des réglages du lot D (ni `safeboot`, ni `numproc`, ni `truncatememory` / `removememory`, ni `bootlog`, `basevideo`, `quietboot`, `debug`) — c'est l'état attendu d'un poste normal. Présents, et **normaux, à ne jamais signaler** : `nx OptIn` (protection de la mémoire, valeur par défaut d'un Windows de bureau), `hypervisorlaunchtype Auto` (l'hyperviseur de Windows démarre — sécurité fondée sur la virtualisation, Hyper-V ou WSL), `recoveryenabled Yes`, `isolatedcontext Yes`, `bootmenupolicy Standard`. Les identifiants entre accolades (séquence de récupération, reprise) sont propres à chaque poste : non recopiés ici.
- **Leçon de cette mesure : la sortie de `bcdedit` est en partie traduite** — en-tête « Chargeur de démarrage Windows » et première colonne « identificateur » en français, alors que les noms des réglages (`path`, `nx`, `safeboot`…) et les valeurs (`Yes`) restent en anglais sur ce poste. Lire le texte de `bcdedit` dépendrait donc de la langue de Windows : **préférer le fournisseur WMI de la configuration de démarrage**, qui ne dépend pas de la langue (non encore essayé ici — à vérifier par une mesure avant d'écrire). Non confirmé : que les valeurs restent en anglais dans toutes les langues de Windows.
- **Ce que la mesure ne dit pas encore** : un poste réglé exprès (par exemple « Nombre de processeurs » limité dans msconfig, puis remis) pour voir la ligne apparaître ; et l'endroit où msconfig enregistre le démarrage sélectif.
- **Écarté le même jour : dxdiag** — FaultTracePC lit déjà la carte graphique, la version et la date de son pilote (`SystemInfoCollector`, Win32_VideoController) ; dxdiag n'apporterait que ses « Notes » par onglet, le modèle de pilote (WDDM) et les pilotes audio, pour un outil lent dont le rapport est fait pour être lu par un humain.
Sources : [BCDEdit /set — Microsoft Learn](https://learn.microsoft.com/en-gb/windows-hardware/drivers/devtest/bcdedit--set) ; [BCD Boot Options Reference — Microsoft Learn](https://learn.microsoft.com/en-ca/windows-hardware/drivers/devtest/bcd-boot-options-reference) ; [Boot Parameters to Manipulate Memory — Microsoft Learn](https://learn.microsoft.com/en-sg/WINDOWS-HARDWARE/DRIVERS/devtest/boot-parameters-to-manipulate-memory) ; [Mapping boot options to elements (fournisseur WMI) — Microsoft Learn](https://learn.microsoft.com/en-us/previous-versions/windows/desktop/bcd/mapping-boot-options-to-elements) ; [How to perform a clean boot in Windows — Microsoft Support](https://support.microsoft.com/help/929135) ; [dxdiag — Computer Hope](https://computerhope.com/jargon/d/dxdiag.htm).

**Noté, non retenu à ce stade** : afficher l'éditeur qui a signé les pilotes tiers (sur Windows 64 bits, les pilotes sont presque tous signés : peu révélateur).

**Exclu** : l'envoi à VirusTotal (données envoyées à un service extérieur ; une variante d'Autoruns envoie même les fichiers) ; tout bouton de suppression ou de désactivation (FaultTracePC constate, il ne casse rien — retirer la mauvaise entrée peut empêcher Windows de démarrer) ; la liste complète des centaines d'emplacements d'Autoruns (trop de bruit pour un rapport destiné à un technicien).

**Avant d'écrire** : go de l'auteur, lot par lot ; pour chaque emplacement, la documentation Microsoft d'abord (et les valeurs d'origine sur un Windows 11 propre, mesurées et non supposées) ; mesure sur un poste du parc et sur un poste personnel pour compter les fausses alertes.

Sources : [Autoruns — Microsoft Learn](https://learn.microsoft.com/en-us/sysinternals/downloads/autoruns) ; [AppInit DLLs and Secure Boot — Microsoft Learn](https://learn.microsoft.com/en-us/windows/win32/dlls/secure-boot-and-appinit-dlls) ; [T1547.004 Winlogon Helper DLL — MITRE ATT&CK](https://attack.mitre.org/techniques/T1547/004/).

---

## Point 128 — protection antivirus : présence, état et mise à jour, quel que soit l'antivirus — RETENU sur le principe le 17/11/2026

**Question de l'auteur** (17/11/2026, discussion) : peut-on détecter un comportement suspect pour repérer un virus ou un mouchard ? Puis, précisé : le logiciel doit rester utilisable **partout**, avec des antivirus différents d'un poste à l'autre, parfois aucun, ou pire, un antivirus désactivé — ne vaudrait-il pas mieux détecter si un antivirus est présent, toujours actif et surtout à jour ?

**Écarté : écrire une détection « maison » de virus ou de mouchard.** Raisons retenues :
- les antivirus et outils de détection d'entreprise (au parc : un outil de détection professionnel en plus de Defender) ont des pilotes au cœur de Windows, des bases de menaces mises à jour en continu et des analystes ; une détection maison raterait les vraies menaces et lèverait de fausses alertes sur des programmes légitimes (outils de supervision de salle, agent d'inventaire, scripts d'administration) ;
- le pire serait une **fausse tranquillité** : une carte « rien de suspect » affirmerait ce que l'outil ne peut pas garantir — contraire à la règle du projet de ne rien affirmer sans preuve ;
- FaultTracePC est déjà un service qui tourne sous le compte SYSTEM, joignable à distance et **non signé** : y ajouter une surveillance des processus et du réseau augmenterait le risque qu'un antivirus le bloque comme logiciel espion ;
- chercher un mouchard revient à surveiller ce que font les utilisateurs (au parc : des élèves) — données personnelles, à voir avec le délégué à la protection des données avant toute idée de ce genre (obligations exactes non vérifiées).

**Ce qui existe déjà (point 81, lu dans le code le 17/11/2026)** : `Collectors/ProtectionCollector.cs` lit le Centre de sécurité de Windows (`root\SecurityCenter2`, `AntiVirusProduct` : nom, chemin du programme, `productState`) — registre où **chaque antivirus s'inscrit lui-même**, quelle que soit sa marque — et l'état de Defender. `RulesEngine.AnalyzeProtection` en tire trois conclusions : antivirus mal désinstallé (inscrit, programme absent), deux antivirus actifs en même temps, aucune protection en temps réel (couvre aussi l'antivirus désactivé quand il n'en reste aucun d'actif). `Models.cs` calcule déjà `SignaturesAJour` (bit `0x10` de `productState`) et le rapport l'affiche dans le tableau de la protection (`HtmlReportGenerator`), **sans en tirer de conclusion** : un antivirus périmé passe inaperçu sauf à lire le tableau.

**Retenu** : compléter le point 81 par une **carte « antivirus pas à jour »** :
- pour **tout antivirus inscrit** : « à jour / pas à jour » d'après `productState`, sans date — confiance **moyenne**, comme pour « actif », parce que ce codage n'est pas documenté par Microsoft ;
- pour **Defender** : l'âge exact des signatures (date de dernière mise à jour lue par `Get-MpComputerStatus` / `MSFT_MpComputerStatus`, déjà affichée dans la boîte à outils, pas dans le rapport) — « signatures vieilles de N jours » ; seuil à fixer.
- vérifier que les cas déjà couverts restent justes : présence, actif, désactivé, aucun antivirus, antivirus mal désinstallé.

**Précautions et limites, à écrire telles quelles dans le rapport et les notes** :
- un antivirus qui ne s'inscrit pas au Centre de sécurité est invisible (rare pour les antivirus grand public ; possible pour certains outils d'entreprise — non vérifié pour celui du parc) ;
- le Centre de sécurité n'existe que sur Windows 10/11 (pas Windows Server) — c'est la cible de FaultTracePC ;
- « à jour » est ce que l'antivirus **déclare** ; une menace capable de le neutraliser pourrait fausser cette déclaration : un indicateur, jamais une preuve ;
- les **détections** d'un antivirus (ce qu'il a trouvé) ne se lisent de façon standard que pour Defender (son journal d'événements) ; chaque autre marque garde les siennes dans son propre format. Lecture des détections de Defender : **piste optionnelle, non retenue à ce stade** ; si un jour : numéros d'événements (1116 à 1119 détections, 5001 protection en temps réel coupée) **à confirmer sur la documentation officielle de Microsoft avant toute ligne de code**, et mesure préalable sur un poste où un autre outil de détection est installé (Defender s'y met souvent en mode passif et peut écrire peu de choses).

**Avant d'écrire** : go de l'auteur ; vérifier sur la documentation Microsoft le nom exact de la propriété de date des signatures de Defender ; mesurer sur un poste du parc et sur un poste personnel (autre antivirus, si disponible) ce que renvoient `productState` et `Get-MpComputerStatus` ; fixer le seuil « pas à jour » de Defender avec l'auteur.

---

## Essai pilote de la 1.12.0 — FAIT par l'auteur le 12/11/2026

**Fait** : MSI de l'essai (empreinte relevée à la ligne 1.12.0 du tableau des versions) déployé par l'onglet Inventaire ; capture de la console envoyée par l'auteur : les postes joignables affichent 1.12.0. Diagnostics à distance de neuf postes entre 21:16 et 21:20 (les six postes de la salle, trois autres postes du parc), puis rapport du parc à 21:21 (12 machines, 2 injoignables : « délai dépassé »). Diagnostic du poste de l'auteur à 21:31. CI verte après chaque envoi de ces résultats (relevé par l'auteur). **Bilan : essai pilote réussi, points 120 à 126 confirmés** ; reste, avant publication, la validation des notes de version et le go de l'auteur. Rapports lus par Claude le 12/11/2026 ; noms de postes remplacés ici par « poste A », « poste B ».

| Point | Résultat constaté |
|---|---|
| 121 — tri | **Confirmé par l'auteur** : « le tri fonctionne très bien » (capture : colonne Version triée ▲). |
| 122 — langue | **Confirmé** : colonne « Dernière alerte / erreur » en français — « Température du processeur élevée : 100 °C », « Erreur matérielle corrigée (WHEA, événement 17) ». Plus aucun titre en anglais dans le rapport du parc. |
| 123 — programme introuvable | **Confirmé** : sur sept rapports, carte « 1 service(s) ou pilote(s) inscrit(s) dont le programme est introuvable » (service Synaptics), avec le texte nuancé et la recommandation « Si le logiciel concerné n'est plus installé… S'il l'est encore et fonctionne, ce n'est pas une panne ». |
| 124 — événement d'information | **Confirmé** sur le poste B : « 12 erreur(s) matérielle(s) CORRIGÉE(S) — lien PCI Express », Avertissement, conseils de lien ; le verdict ne dit plus « MATÉRIELLE » (il nomme désormais une application instable). 12 et non 18 : la période de 30 jours a avancé depuis le matin (explication plausible, non vérifiée événement par événement). |
| 125 — arrêts et démarrages | **Confirmé** : section « Derniers arrêts et démarrages » sur les neuf rapports ; les arrêts programmés apparaissent comme « arrêt propre, demandé par shutdown.exe … (« Redémarrer ») » à 20:31 et « (« s'arrêter ») » à 21:00. Poste A, **cas réel** : « Poste resté éteint 21 j 11 h (du 21/10 à 21:00 au 12/11 à 08:02) », session d'avant terminée par l'arrêt programmé, « Redémarrage : démarrage à froid ». La liste attendue disait « ni erreur matérielle, ni plantage… » : le rapport écrit à la place ce que Windows a enregistré dans les 24 heures avant l'arrêt (« Windows Update (4) »), comme prévu au lot B. La date limite du 19/11 est donc sans objet. |
| 126 — postes restés éteints | **Confirmé** : carte « 2 postes du même modèle sont restés éteints plusieurs jours pendant que les autres démarraient » — poste A (21 j 11 h, 5 autres postes du même modèle ont démarré pendant ce temps) et poste B (14 j 16 h, du 21/10 au 05/11, 4 autres) ; « Rien ne les distingue des 4 autre(s) poste(s) du même modèle sur : version du BIOS, carte graphique et pilote, erreurs matérielles par composant. » Conforme au récit de l'auteur (poste B revenu trois jours après les autres). |
| 120 (a) — sondes | **Confirmé** sur le poste de l'auteur (relevé par lui le 12/11/2026) : ligne de début de session de la 1.12.0 (20:57) `…|temp=Core (Tctl/Tdie)|pawnio=Running` — le nom de la sonde est écrit, avant l'état de PawnIO. **Champ `ctn` : aucune ligne** ce jour-là. Lecture : il n'est écrit qu'à 80 °C ou plus, et les relevés chauds du jour (alerte à 100 °C à 20:28, pendant la compilation de la 1.12.0 selon l'auteur) datent probablement d'avant l'installation de la 1.12.0 (20:57), donc de l'ancien service, qui ne l'écrit pas — non vérifié. **Revérifié par l'auteur le même soir : confirmé** — relevé de 21:36:56 sous la 1.12.0 : `"ct":81.6,…,"cf":4691,"cw":7.1,"ctn":"Core (Tctl/Tdie)"` (température, fréquence, consommation et nom de la sonde du maximum). |
| 120 (C) — bridage | **Confirmé** (rapport du poste de l'auteur, 21:31) : carte Information « Processeur à sa limite de température sous charge, sans ralentir — 31 min au-dessus de 85 °C » : 100 % de la fréquence habituelle (4,59 GHz), plus long épisode 4,8 min le 11/11 à 20:07 (pointe 100,2 °C), mesuré sur 86 h 56 de relevés. Plus de conseil de pâte thermique. **Limite connue, attendue** : la carte d'alerte en temps réel reste Critique (« Alerte préventive répétée (17×) : Température du processeur élevée : 100 °C »), et c'est elle qui fait dire au verdict « MATÉRIELLE (CPU/carte mère/alimentation ou surchauffe). Les erreurs WHEA et/ou codes STOP matériels dominent » — phrase fausse ici : aucun code d'arrêt, et seulement 3 erreurs WHEA corrigées (Avertissement). C'est exactement ce que réglera le travail A + C du point 120 (une alerte de température seule n'est jamais critique), prévu plus tard. |

**Relevé au passage, sans décision** :
- La conclusion « Poste resté éteint … » (Information, à partir de 5 jours) apparaît sur **les neuf postes**, pour les vacances de la Toussaint (11 j). C'est le comportement prévu (la recommandation dit « vacances : rien à faire »), mais sur un parc entier elle se répète ; la carte du point 126, elle, fait déjà la différence entre « tout le monde éteint » et « un poste seul éteint ». Piste possible, non proposée : ne pas la montrer quand la période correspond à celle des autres postes — seule la console peut le savoir.
- Rapport du parc, carte de divergence de version d'un pilote SMBus Intel : la version dite « la plus récente » (19.5.32.69, datée d'août 2019) est plus ancienne par sa date que celle des six postes de la salle (19.3.4.226, juin 2020). La comparaison suit le numéro de version ; lequel des deux est réellement le plus récent, je ne peux pas le confirmer.

---

## Point 127 — campagne de vol de secrets dans GitHub, novembre 2026 — VÉRIFICATION le 12/11/2026

**Question de l'auteur** (article lu le 12/11/2026) : des milliers de comptes GitHub détournés pour voler les secrets des chaînes de construction ; comment savoir si ce dépôt a été compromis ?
**Ce que disent les sources** (GBHackers, 12/11/2026) : identifiants volés de 4 837 comptes ; à partir du 10/11/2026 12:45 UTC, injection de workflows dans les dépôts où ces comptes avaient le droit d'écrire (61 839 demandes de fusion recensées jusqu'au 11/11 15:00 UTC) ; traces : demande de fusion « docs: dependency audit notes » depuis une branche `wfx-docs`, commits « ci: refresh build cache », « chore: add ci helper » (script `.ci-xxxxxx.sh` lancé par un `postinstall` npm), « chore: add dependency audit workflow » sur une branche temporaire `chore/xxxxxxxx`, branches `ci-check-NNNN` ; modifications annulées en une minute environ, exécutions et journaux supprimés — **un trou dans la numérotation des exécutions peut être la seule trace** ; envoi vers 194.150.166[.]244:8080 et 18.143.168[.]96:8080 (`/exfil`). Un article de DEV Community cite aussi le déclencheur `pull_request_target` comme porte d'entrée.
**Exposition de ce dépôt, lue dans `.github/workflows` le 12/11/2026** : aucun `pull_request_target`, aucun `workflow_run` ni `issue_comment` ; aucun secret enregistré utilisé — seul le jeton temporaire de GitHub (`GITHUB_TOKEN`, `contents: write` dans « Publication ») ; ni npm, ni nuage (AWS, Azure, Google). **Il n'y a donc presque rien à voler.** Le vrai risque serait autre : un compte de l'auteur détourné pour glisser du code dans le dépôt, qui finirait dans un MSI construit par la CI. `ci.yml` et `installeur.yml` n'ont pas de bloc `permissions:` (leurs droits sont ceux fixés par défaut dans les réglages du dépôt — non vérifié).
**Vérifications transmises à l'auteur (lecture seule)** : journal de sécurité de son compte sur la période ; activité du dépôt (branches créées ou supprimées, poussées forcées) ; numérotation continue des exécutions des 10 et 11/11 ; branches distantes (`git ls-remote --heads origin`) et commits de `main` depuis le 10/11 ; jetons, sessions, clés SSH et applications autorisées ; double authentification. Pages publiques non lisibles depuis l'environnement de Claude (accès des robots refusé par GitHub, activité réservée aux comptes connectés) : vérification par l'auteur.
**Proposé (go attendu)** : `permissions: contents: read` en tête de `ci.yml` et `installeur.yml` (recommandation des articles), sans changer leur fonctionnement.
**Résultats relevés par l'auteur le 12/11/2026 au soir** : (1) journal de sécurité du 10 au 12/11 : seulement deux événements `oauth_access.destroy`, faits par « GitHub System » — révocation de jetons de l'application « Copilot SWE Agent » (l'un il y a deux jours, l'autre il y a treize heures) ; une révocation est un geste de défense, pas d'attaque ; la raison n'est pas donnée (non confirmée) ; aucune connexion, aucun jeton créé, aucune poussée étrangère ; (2) activité du dépôt : uniquement des poussées de l'auteur sur `main` ; (3) `git ls-remote --heads origin` : une seule branche, `main` ; (4) commits de `main` depuis le 10/11 : tous de l'auteur, tous de la session de travail en cours. **Aucun signe de compromission.** Restent à regarder : la numérotation des exécutions des 10 et 11/11, les filtres « Branch creations » / « Force pushes » de la page d'activité, et les accès du compte (jetons, sessions, clés SSH, applications) — dont l'application Copilot, si l'auteur ne s'en sert pas.
**L'auteur ne se sert pas de l'agent Copilot de GitHub** (précisé le 12/11/2026) : des jetons existaient pourtant pour cette application sur son compte ; GitHub les a révoqués. Origine non établie (Copilot activé par défaut sur le compte ? non vérifié). Conseillé : retirer l'application dans les réglages du compte et vérifier les réglages Copilot.
**Durcissement : go de l'auteur le 12/11/2026 ; écrit le même jour** : `permissions: contents: read` en tête de `.github/workflows/ci.yml` et `.github/workflows/installeur.yml`, avec un commentaire qui dit pourquoi. Aucun de ces deux workflows n'écrit dans le dépôt (le dépôt des fichiers produits passe par `upload-artifact`, qui n'utilise pas ce droit). « Publication » garde `contents: write`, dont elle a besoin pour créer la release. À vérifier : la CI verte des deux workflows après ce changement. **« Compilation et tests » n° 324 : verte en lecture seule** (12/11/2026) ; « Construction de l'installeur » n° 48 : en attente au moment du relevé.

## Point 126 — postes restés éteints pendant que les autres démarraient — VALIDÉ et ÉCRIT le 12/11/2026

**Pourquoi** : deux postes d'une salle de 32 postes identiques (même fournisseur, même livraison, même image) ne se rallumaient plus. L'auteur penche pour une faiblesse du modèle et attendait de FaultTracePC qu'il aide à la confirmer. Une panne qui survient poste éteint ne s'écrit nulle part ; mais un poste qui ne démarre plus pendant que ses voisins démarrent chaque jour, cela se voit dans les résumés que la console rapatrie.
**Écrit** :
- `Report/ScanHistory.cs` : le résumé d'un diagnostic (`ScanSummary`) gagne `PeriodesEteintes` (périodes d'au moins 6 heures sans démarrage — les nuits comprises, pas les redémarrages — au plus 200, avec la façon dont la session s'était terminée) et `CarteGraphique` (nom et version du pilote) ; champs ajoutés sans changer le format, comme au point 99 : un poste plus ancien ne les fournit pas, une console plus ancienne les ignore ;
- `Analysis/ParkComparator.cs` : `PostesRestesEteints` — un poste est retenu s'il est resté éteint **au moins 48 heures** pendant que d'autres postes **du même modèle** démarraient **au moins 2 jours différents** (un week-end ou des vacances, où tout le monde est éteint, ne comptent donc pas) ; carte « à surveiller », « poste isolé » pour un seul poste, « point commun » à partir de deux ; la phrase reste prudente : « Soit ces postes n'ont pas été allumés, soit ils ne se sont pas allumés » ; puis `CeQuiLesDistingue` : version du BIOS, carte graphique et pilote, erreurs matérielles par composant — ce que les postes touchés partagent et qu'aucun autre poste du même modèle n'a, ou, honnêtement, « Rien ne les distingue des N autre(s) poste(s) du même modèle sur : … » (critère inconnu d'un côté : pas de conclusion) ; action : garantie, corriger d'abord sur un seul poste un point distinctif, sinon piste des exemplaires défaillants ;
- `tests/…/ParcEteintsTests.cs` (nouveau, 4 tests : la période réelle du poste A contre un calendrier simulé de la salle ; deux postes touchés avec un BIOS que les autres n'ont pas ; vacances ; autre modèle).
- Vérifié : 213 cas sur 213 chez Claude ; fichiers comparés avant écriture, empreintes vérifiées après.
**Pour que la carte apparaisse sur le vrai parc** : les postes doivent avoir la version qui écrit ces champs (la prochaine), et un diagnostic récent ; la console compare alors les résumés. Les postes de la salle encore sans FaultTracePC ne peuvent pas entrer dans la comparaison — d'où l'intérêt, une fois la version jugée fiable par l'auteur, de l'installer sur les autres.

## Point 125 — comment le poste s'est arrêté, comment il a redémarré — PROPOSÉ le 12/11/2026

**Question de l'auteur** : deux postes du parc ne se rallumaient plus et n'ont redémarré qu'après plusieurs heures ou jours sans courant ; il attendait de FaultTracePC qu'il dise ce qui s'est passé juste avant (mise à jour, pilote, autre).
**Ce que FaultTracePC voit aujourd'hui** : un arrêt brutal pendant que Windows tourne (Kernel-Power 41, avec la boîte noire : les dernières secondes). **Ce qu'il ne voit pas** : un poste éteint normalement — ou mis en veille — qui refuse ensuite de se rallumer ; Windows n'écrit rien pendant qu'il est éteint, et la boîte noire n'enregistre que des secondes normales. Sur ces deux postes, la boîte noire n'avait en outre qu'un jour de journal (service installé à l'ajout dans la console).
**Ce que le journal de Windows sait pourtant, et que FaultTracePC ne lit pas encore** : qui a demandé l'arrêt (événement 1074), arrêt propre (6006), mise en veille (Kernel-Power 42) et sortie de veille (Power-Troubleshooter 1, avec la source du réveil), arrêt du noyau (Kernel-General 13), et surtout **le type de démarrage** (Kernel-Boot 27 : démarrage à froid, reprise après « démarrage rapide », reprise après veille prolongée). Un poste qui ne se réveille pas d'une veille ou d'un « démarrage rapide » et qu'il faut débrancher est un cas connu ; seul ce journal permet de le reconnaître.
**Proposé (go attendu)** : une section « Derniers arrêts et démarrages » dans le rapport — pour chaque redémarrage récent, comment le poste s'était arrêté, combien de temps il est resté éteint, et comment il a redémarré ; et une conclusion quand un long arrêt suit une veille ou un démarrage rapide. Mesure préalable demandée à l'auteur : la liste de ces événements sur un des deux postes (commande en lecture seule, à distance).
**Go de l'auteur le 12/11/2026.** **Première mesure (poste A, 15 derniers jours)** : seulement trois événements, tous du démarrage de ce matin — Kernel-General 12 (08:02:06), Kernel-Boot 27 « type de démarrage 0x0 » (démarrage à froid), EventLog 6005 ; « démarrage rapide » **désactivé** (`HiberbootEnabled = 0`). Aucun arrêt, aucun démarrage, ni aucun 41 ou 6008 dans les 15 jours précédents. Relu dans son rapport de 30 jours : **dernière activité le 21/10/2026** (reconfiguration d'Office à 16:25, une mise à jour du Store à 16:31, puis à 20:31 l'échec habituel du service Synaptics — marque d'un démarrage — et l'arrêt inattendu de l'agent GLPI à 20:31 et 21:00), **puis plus rien jusqu'au 12/11 08:02** : le poste n'a pas tourné pendant **22 jours**. Pas de Kernel-Power 41 ni de 6008 au redémarrage du 12/11 : la dernière session (21/10) s'est terminée **par un arrêt propre**, et c'est le **rallumage** qui a échoué. Le même rythme 20:31 / 21:00 se lit chaque jour sur les deux postes (démarrage puis arrêt programmés ? à confirmer par l'auteur). Les erreurs de lien PCIe de ce poste datent des 13 et 14/10, une semaine avant. Ce que le rapport de 30 jours contenait déjà, mais ne disait pas : ce trou de 22 jours et la manière dont la dernière session avait fini — c'est l'objet de ce point. Mesure suivante demandée : les mêmes événements du 20 au 23/10.
**Mesure du 20 au 23/10, faite par l'auteur le 12/11/2026 (poste A)** : 21/10 16:15:51 démarrage à froid ; **20:30:01 redémarrage demandé par `shutdown.exe`** au nom du compte d'administration de l'auteur (programmation qu'il a mise en place sur la plupart des postes : redémarrage à 20:30, arrêt à 21:00) ; 20:31:03 arrêt propre (6006), 20:31:08 arrêt du système, 20:31:26 démarrage à froid ; **21:00:02 arrêt demandé par `shutdown.exe`**, 21:00:02 arrêt propre, 21:00:05 arrêt du système — **puis plus rien jusqu'au 12/11 08:02**. **Conclusion** : la dernière session s'est terminée par l'arrêt programmé, propre, de 21:00 ; rien d'anormal n'est écrit avant. La panne est survenue **pendant que le poste était éteint** ; elle se situe avant Windows (alimentation, circuit de veille de la carte mère, micrologiciel — hypothèses, non vérifiées). L'autre poste (B), même modèle, a été touché « le jour même ou la veille », selon l'auteur.
**Lot A, écrit le 12/11/2026 — lire, sans encore rien montrer** : `EvenementAlimentation` (Models.cs) et `DiagnosticReport.ArretsEtDemarrages` ; `EventLogCollector.ArretsEtDemarrages(jours)` (Kernel-General 12/13, Kernel-Boot 27 avec le type de démarrage, User32 1074 avec programme, action et compte, EventLog 6006/6008, Kernel-Power 41/42/107), appelé par `ScanOrchestrator` ; `Analysis/ArretsEtDemarrages.Periodes` (nouveau) : pour chaque démarrage, la période où le poste n'a pas tourné, comment la session précédente s'est terminée (arrêt demandé, arrêt sans demande lue, arrêt inattendu, veille, inconnu) et comment il a repris (démarrage à froid, démarrage rapide, sortie de veille prolongée, sortie de veille). Tests `ArretsEtDemarragesTests.cs` (4) — dont la séquence réelle du poste A, qui donne bien une période de plus de 21 jours, après « s'arrêter » demandé par `shutdown.exe`, reprise à froid. 205 cas sur 205 chez Claude ; la lecture du journal elle-même n'est pas testable chez Claude ; fichiers comparés avant écriture, empreintes vérifiées après. **Lot A : CI verte le 12/11/2026.** **Objection de l'auteur, juste, le même jour** : la salle compte 32 postes sur le même disjoncteur, et seuls 2 ont eu le problème — l'hypothèse d'un incident électrique en devient peu probable ; l'auteur penche pour une faiblesse du modèle et attendait de FaultTracePC qu'il l'aide à la confirmer. **Ce que FaultTracePC peut apporter** : pas la preuve d'un défaut (la panne a lieu poste éteint), mais (1) compter, sur tout le parc, les postes qui ont manqué leur cycle programmé (démarrage, arrêt) pendant que les autres le faisaient — combien, et quand ; (2) comparer ces postes aux autres : modèle, BIOS, carte graphique et son pilote, erreurs sur le lien de la carte graphique, arrêts brutaux. Si les postes touchés partagent ce que les autres n'ont pas, l'hypothèse se renforce ; si les 32 sont identiques, la piste va vers des exemplaires défaillants (garantie). Proposé à l'auteur : point 126 (comparaison de parc), après le lot B ; et d'ajouter à la console d'autres postes de la salle. **Précisé par l'auteur le 12/11/2026** : les 32 postes de la salle sont identiques (même fournisseur, même livraison, même image) ; 6 sont dans la console ; il attend que FaultTracePC soit le plus fiable possible avant de l'installer sur les autres. **Il valide toutes les propositions** (lot B, point 126, ajout des postes). **Relevé dans le rapport du parc du matin** : les 4 autres postes de cette série déjà comparés ont AUSSI des erreurs corrigées sur un lien PCI Express (59, 34, 15 et 3 sur 30 jours) — sans avoir eu la panne : sur ces seuls chiffres, les erreurs de lien sont un trait de la série, pas ce qui distingue les deux postes touchés (à confirmer : même port ou non). **Correction** : la période du poste A dure 21 jours et 11 heures (21/10 21:00 → 12/11 08:02), et non « 22 jours » comme écrit plus haut.
**Lot B, écrit le 12/11/2026 — montrer** : `Analysis/ArretsEtDemarrages` gagne `Duree` (« 21 j 11 h »), `FinLisible`, `RepriseLisible`, `PeriodeLongue` (5 jours — un week-end n'en fait pas) ; `RulesEngine.AnalyzeLonguesPeriodesEteintes` : pour la plus récente période d'au moins 5 jours, une **Information** « Poste resté éteint 21 j 11 h (du 21/10 à 21:00 au 12/11 à 08:02) » — comment la session d'avant s'est terminée (« arrêt propre, demandé par shutdown.exe, au nom de … (« s'arrêter ») »), ce que Windows a enregistré dans les 24 heures avant l'arrêt (échecs de services exclus : coupés par l'arrêt), comment il a repris, et « si le poste devait fonctionner et ne s'allumait pas, la panne s'est produite pendant qu'il était éteint » ; recommandation : vacances → rien ; sinon chercher avant Windows (alimentation, carte mère, BIOS), comparer avec des postes du même modèle, garantie. Rapport : section « Derniers arrêts et démarrages » (30 dernières périodes ; longues et inattendues surlignées), après l'historique des événements. `HtmlReportGenerator.CategoryEventLabel` passe en `internal` pour la conclusion. Tests : 4 de plus dans `ArretsEtDemarragesTests.cs` (classe `ArretsEtDemarragesRapportTests`). 209 cas sur 209 chez Claude ; empreintes vérifiées. **Vérification en vrai à faire** : rediagnostiquer à distance le poste A. **Ancienne mention** : la section du rapport, et une conclusion quand une longue période d'arrêt suit — avec ce que Windows a enregistré dans les heures avant cet arrêt (mises à jour, pilotes, erreurs matérielles).

## Point 124 — carte WHEA : une erreur non « corrigée » fait basculer tout le lot — CONSTATÉ le 12/11/2026

**Constaté** sur deux postes du parc de même modèle (même carte mère, même BIOS, même image de déploiement), tous deux concernés par des démarrages impossibles avant plusieurs heures ou jours sans courant :
- poste A : 13 événements WHEA 17 (erreur **corrigée**), tous sur le port racine PCI Express `0x0:0x1:0x0`, les 13 et 14/10/2026 → carte « 13 erreur(s) matérielle(s) CORRIGÉE(S) — lien PCI Express », **Avertissement**, conseils de lien (réenfoncer la carte, gestion d'alimentation du lien, pilote, génération PCIe) — cohérent ;
- poste B : 18 événements WHEA 17 sur **le même port** (13–14/10, puis 09/11) **et un événement WHEA-Logger n° 3** (« Un événement matériel s'est produit », 05/11 13:47) → carte « Erreurs matérielles WHEA détectées (19) — lien PCI Express », **Critique**, avec les conseils génériques « températures, alimentation, overclocking/XMP, BIOS… CPU, carte mère, alimentation ou RAM » — qui contredisent le diagnostic de lien affiché dans la même carte. Le verdict du poste devient « MATÉRIELLE (CPU/carte mère/alimentation ou surchauffe) ».
**Lecture** : la règle des erreurs corrigées (points 48, 49, 112) ne s'applique que si TOUS les événements sont des 17 ; un seul autre numéro fait retomber le lot entier dans la règle générale. **Non corrigé** : la nature de l'événement n° 3 n'est pas connue (je ne peux pas la confirmer) ; il faut d'abord son contenu. Commande transmise à l'auteur (à lancer sur le poste B) : `Get-WinEvent -FilterHashtable @{LogName='System'; ProviderName='Microsoft-Windows-WHEA-Logger'; Id=3} -MaxEvents 3 | Format-List TimeCreated, Id, LevelDisplayName, Message`.
**Relevé par l'auteur le 12/11/2026** : l'événement n° 3 est de niveau **Information** — « Un événement matériel s'est produit. La description de l'erreur est fournie dans la section des données de cet événement. » (05/11/2026 13:47:17). **Ce n'est pas une erreur.** **Corrigé le même jour (défaut constaté)** : `Collectors/EventLogCollector.cs` ne retient plus, du fournisseur WHEA-Logger, que les niveaux critique, erreur et avertissement (`Level=1 or Level=2 or Level=3`, comme pour les erreurs disque) ; même filtre dans l'abonnement en direct du service (`Monitor/FlightRecorderService.cs`), qui créait sinon une alerte « à surveiller » pour un événement d'information. Sur le poste B, la carte redevient « 18 erreur(s) matérielle(s) CORRIGÉE(S) — lien PCI Express », Avertissement, conseils de lien. Pas de test automatique (lecture du journal de Windows, hors des tests) ; à vérifier sur le prochain diagnostic du poste B. Empreintes vérifiées sur le poste.
**Relevé pour l'auteur** (pas un défaut du logiciel) : `0x0:0x1:0x0` est très probablement, sur ces cartes mères Intel, le port du connecteur de la carte graphique (à vérifier : Gestionnaire de périphériques → Affichage → Périphériques par connexion) ; les erreurs des deux postes tombent les **mêmes jours** (13 et 14/10/2026) ; un seul arrêt brutal (Kernel-Power 41) en 30 jours, sur le poste B (09/11 16:30), aucun sur le poste A. Un PC qui **ne s'allume pas** n'écrit rien dans le journal de Windows : FaultTracePC ne peut pas voir cet incident lui-même — seulement ce qui l'entoure.

## Point 123 — « désinstallation incomplète » affirmé à tort — CONSTATÉ et CORRIGÉ (texte) le 12/11/2026

**Constaté** : diagnostic à distance d'un poste du parc (12/11/2026) — carte « 1 service(s) ou pilote(s) inscrit(s) dont le programme n'existe plus » : « LibreOffice Maintenance Service » (`LibreOfficeMaintenance`), démarrage Manual, Stopped — `C:\Program Files\LibreOffice\program\update_service.exe`, « C'est en général la trace d'une désinstallation incomplète ». L'auteur : LibreOffice n'a jamais été désinstallé et fonctionne — « c'est une erreur d'appréciation ».
**Lu dans le code** : `ServiceCollector.Orphelins` lit le chemin du service (WMI `Win32_Service.PathName`) et vérifie seulement que le fichier existe ; la lecture du chemin est correcte pour ce cas (chemin entier, `.exe`). Le **fait** (fichier absent) est donc probablement juste ; c'est **l'interprétation** qui était fausse. Piste documentée : depuis LibreOffice 24.2, le service de maintenance (mises à jour « MAR ») est inscrit sur Windows même quand le composant « Online Update » n'est pas installé (bug LibreOffice 159979, accepté comme demande d'évolution) — que le fichier manque dans ce cas est **plausible, non vérifié**. Vérification demandée à l'auteur sur le poste : `Test-Path "C:\Program Files\LibreOffice\program\update_service.exe"` et la version de LibreOffice. **Faite le 12/11/2026, à distance (`Invoke-Command`)** : `False` — le fichier est bien absent — et LibreOffice **26.8.1.1**. Le constat de FaultTracePC était juste ; seule l'interprétation était fausse, et elle est corrigée.
**Corrigé** (`Analysis/RulesEngine.cs`, `AnalyzeInscriptionsOrphelines`) : titre « … dont le programme est introuvable » ; « le fichier qu'elle désigne est absent » (et non « a disparu ») ; « C'est souvent la trace d'une désinstallation incomplète. Mais un logiciel toujours installé, et qui fonctionne, peut aussi garder l'inscription d'un composant qu'il n'a pas installé ou qu'une mise à jour a retiré ; et une image de déploiement peut apporter un service qui ne sert pas sur ce modèle. » ; recommandation : « Si le logiciel concerné n'est plus installé, terminer sa désinstallation… S'il l'est encore et fonctionne, ce n'est pas une panne : rien d'urgent. » (la mise en garde sur l'effacement à la main est gardée). Même nuance dans la carte des échecs de services (« une inscription dont le fichier manque — le plus souvent le reste d'une désinstallation incomplète — »). Test `InscriptionOrphelineNuanceTests.cs` (nouveau) ; 196 cas sur 196 chez Claude (dont `ServicesEnEchecTests`) ; empreintes vérifiées sur le poste. Même service orphelin `SynTPEnhService` (pilote de pavé tactile Synaptics) sur deux postes fixes installés le même jour depuis la même image : cas de l'image de déploiement.

## Point 122 — rapport du parc : titre d'alerte en anglais — CONSTATÉ et CORRIGÉ le 12/11/2026

**Constaté** dans le rapport du parc du 12/11/2026 (console en français) : colonne « Dernière alerte / erreur » du poste de l'auteur, « 12/11 00:13 — Processor temperature high: 100 °C ». **Cause, lue dans le code** : la console (`ParkWindow.xaml.cs`, construction des lignes du rapport) reprend le titre de l'alerte tel que le service distant l'a écrit ; or le service tourne sous le compte SYSTEM, dont la langue n'est pas celle de l'utilisateur (même cause qu'au point 86). La fenêtre « Historique des alertes », elle, réécrivait déjà les alertes dans la langue du moment (`AlertCatalog.LocalizeAll`). **Corrigé** : même appel avant de choisir la dernière alerte. Pas de test automatique (fenêtre WPF, hors des tests) ; à vérifier sur le prochain rapport du parc. Empreinte vérifiée sur le poste après écriture.

## Point 121 — console de parc : trier les colonnes — DEMANDÉ le 12/11/2026

**Demande de l'auteur** : cliquer sur l'en-tête d'une colonne (Machine, Hôte, État, Version…) pour trier par ordre croissant puis décroissant, le nombre de machines grandissant (13 ce jour-là, dont trois postes à problème ajoutés).

**Lu dans le code** : la liste est une `ListView` à colonnes (`GridView`), sans tri ; elle est reconstruite à chaque actualisation (`RenderRows`) ; toutes les valeurs sont du texte (« 98,8 », « 51,6 °C », « 48 (14 ⛔) »).

**Proposé à l'auteur, validé en entier le 12/11/2026 (« je valide tout », onglet Inventaire compris)** : clic = croissant, second clic = décroissant, flèche ▲/▼ dans l'en-tête ; colonnes chiffrées triées comme des nombres (sinon « 10 » passe avant « 9 »), « Dernier relevé » comme une date, « Alertes 90 j » sur le total ; noms de machines dans l'ordre naturel (POSTE-2 avant POSTE-10) ; les cases vides toujours en bas ; le tri gardé après « Actualiser » ; pour la session seulement ; l'onglet « Inventaire » en option.

**Écrit le 12/11/2026** (après la CI verte des points 123–124) : `Core/TriColonnes.cs` (nouveau, testé — case vide toujours en bas, valeurs typées comparées comme telles, texte commençant par un nombre comparé sur ce nombre avec virgule ou point, sinon ordre naturel sans tenir compte des majuscules) ; `App/TriParEnTete.cs` (nouveau — clic sur l'en-tête : croissant, puis décroissant ; flèche ▲/▼ ; tri sur la VUE de la liste, `ListCollectionView.CustomSort`, jamais sur la liste elle-même ; propriété `…Tri` utilisée si elle existe ; colonne sans valeur affichée — cases à cocher — non triable) ; `ParkWindow.xaml.cs` (`Row.DernierReleveTri`, tri remis après chaque actualisation) ; `ParkWindow.Inventaire.cs` (`DerniereSessionTri`, tri remis après chaque lecture) ; `tests/…/TriColonnesTests.cs` (5 tests, valeurs de la console du 12/11). Vérifié : 201 cas sur 201 chez Claude ; **la fenêtre elle-même n'a pas pu être compilée chez Claude** (WPF) — seule la CI le dira ; fichiers comparés avant écriture, empreintes vérifiées après.

**Relevé au passage dans le même rapport (pour la décision 2 du point 120)** : sur les 10 postes joignables, la température du processeur n'est lue que sur le poste de l'auteur, où PawnIO a été installé — **aucun poste du parc n'a PawnIO**. Trois des postes ajoutés n'ont jamais été analysés : un diagnostic à distance de chacun donnera leur rapport, avec la note PawnIO.

## Point 120 — fréquence et consommation du processeur dans la boîte noire — idée validée le 07/11/2026

**D'où vient l'idée.** TMOG (« Task Manager OG »), gestionnaire des tâches de Dave Plummer sorti en 1.0 fin septembre 2026, affiche la consommation du processeur en watts et sa fréquence ; il dit « ne pas inventer de valeur » quand un capteur manque. Son enregistreur de vol est réservé à sa version Pro payante — celui de FaultTracePC est gratuit, argument à faire valoir. Sources : IT-Connect et Next, septembre 2026 ; MajorGeeks (TMOG 1.1.1).

**Le manque, lu dans le code.** La boîte noire (`FlightSample`, `Monitor/SensorReader.cs`) enregistre charge et température du processeur et de la carte graphique, mémoire et processus — ni fréquence ni consommation. Sans elles, FaultTracePC ne peut pas distinguer un processeur **bridé par la chaleur** (cause fréquente de « mon PC rame ») d'un processeur simplement occupé.

**Plan proposé le 07/11/2026** (validé sur le principe par l'auteur « avec tes remarques ») :
- **Lot A — enregistrer** : à chaque relevé, la fréquence la plus haute des cœurs (MHz) et la consommation du processeur (W), quand la bibliothèque de capteurs les fournit ; champs vides dans les anciens journaux ; filtre de vraisemblance (fréquence nulle ou > 7 000 MHz, consommation nulle ou > 500 W → non retenue) ; **noms des capteurs trouvés** écrits dans la ligne de début de session — on ne sait pas d'avance comment la bibliothèque les nomme selon la marque du processeur.
- **Lot B — montrer** : colonnes « Fréquence » et « Puissance » dans les dernières secondes avant un incident ; « non mesuré » quand le capteur n'existe pas.
- **Pause de mesure** : quelques jours de relevés réels (poste de l'auteur, quelques postes du parc ; rien n'est attendu dans une machine virtuelle).
- **Lot C — conclure** : la règle « processeur bridé par la chaleur » (charge forte + température haute + fréquence nettement sous ce que CE poste atteint d'habitude), seuils fixés **sur les données mesurées**, pas devinés — pour ne pas confondre avec un portable qui baisse sa fréquence pour économiser la batterie.
- **Version visée** : 1.11.0, avec les corrections du point 119.
- **Go pour le lot A le 07/11/2026 ; lot A écrit le même jour** :
  - `Models.cs` : `FlightSample.CpuClockMHz` (« cf ») et `CpuPowerW` (« cw ») — null dans les journaux antérieurs et quand le capteur manque, jamais 0 ;
  - `Analysis/CapteursProcesseur.cs` (nouveau, testé) : `Frequence` = la plus haute des sondes d'horloge du processeur, **sauf celle du bus** (« Bus Speed », ~100 MHz) ; `Puissance` = la sonde dont le nom contient « Package » — les consommations par cœur ne sont **jamais additionnées** (leur somme oublie le reste de la puce) ; valeur nulle, négative, NaN, > 7 000 MHz ou > 500 W → absente ;
  - `Analysis/DiagnosticCapteurs.cs` : `EncoderComplet` — la ligne de début de session porte en plus `freq=` et `puiss=` avec le nom des sondes trouvées, **même vides** (« freq=|puiss= » dira qu'il n'y en a aucune) ; `Lire` ignore ces champs, la description reste la même ;
  - `Monitor/SensorReader.cs` et `Monitor/FlightRecorderService.cs` : lecture et enregistrement à chaque relevé ;
  - `tests/…/CapteursProcesseurTests.cs` (nouveau, 12 tests, 17 cas).
  - Vérifié : 136 cas sur 136 dans l'environnement de Claude (dont `TraductionTests`) ; `SensorReader.cs` compilé contre une imitation de la bibliothèque de capteurs (le paquet NuGet n'est pas joignable ici) ; empreintes vérifiées sur le poste après écriture. Rien n'est encore **montré** dans le rapport : c'est le lot B.
- **Lot A : CI verte. Go pour le lot B le 07/11/2026 ; lot B écrit le même jour** :
  - `Report/HtmlReportGenerator.cs` : dans « Dernières secondes avant l'incident », deux colonnes **« Fréquence CPU »** (en GHz, « 4,21 GHz ») et **« Puissance CPU »** (en W), à côté de la température du processeur ; et `NoteFrequenceAbsente` : quand aucun relevé du contexte n'a de fréquence (ou de consommation), une note — « Fréquence et consommation du processeur non mesurées : un tiret n'est pas un zéro. La version 1.11.0 est la première à les enregistrer, et seulement quand le processeur expose ces capteurs. » — suivie, si le service l'a écrit, de « Capteurs trouvés par le service à son dernier démarrage — fréquence : … ; consommation : … » (« aucun » le cas échéant) ;
  - `Analysis/DiagnosticCapteurs.cs` : `Sondes(brut)` relit ces noms dans la ligne de début de session (null pour un service antérieur à la 1.11.0) ;
  - `tests/…/BoiteNoireFrequenceTests.cs` (nouveau, 8 tests).
  - Relevé, non corrigé : les colonnes existantes (températures, pourcentages) et la puissance suivent la culture de la MACHINE pour le séparateur décimal, pas la langue du rapport — un rapport anglais sur un Windows français écrit « 15,2 W ». Comportement antérieur, sans gravité ; la fréquence, elle, suit la langue du rapport.
  - Vérifié : 144 cas sur 144 dans l'environnement de Claude (dont `TraductionTests`, `RenduAnglaisTests`) ; empreintes vérifiées sur le poste après écriture.
  - **Suite** : la pause de mesure (publier la 1.11.0, laisser tourner quelques jours sur des postes réels, relever les noms des capteurs et les valeurs), puis le lot C.
- **Lot B : CI verte le 07/11/2026.** Prochaine étape : publier la 1.11.0 (point 119 + point 120 lots A et B), sur go de l'auteur.
- **Go pour la publication de la 1.11.0 le 07/11/2026** : lot 1 (numéro de version et notes) écrit le même jour — voir la ligne 1.11.0 du tableau des versions.
- **08/11/2026** : lot 1 en CI verte ; publication décidée après la mise à jour de .NET du 10/11/2026, essai sur le poste de l'auteur d'abord.
- **Essai sur le poste de l'auteur, 08/11/2026 — la fréquence et la consommation ne sont PAS mesurées.** MSI 1.11.0 construit localement (63,3 Mo) et installé par-dessus la 1.10.0 ; service « Running ». Ligne de début de session (06:46) : processeur AMD Ryzen 7 7735U ; sondes d'horloge `Cores (Average)`, `Cores (Average Effective)`, `Core #1` à `Core #8` et leurs `(Effective)` ; sondes de puissance `Package` et `Core #1 (SMU)` à `Core #8 (SMU)`. **Les sondes existent, mais aucun relevé ne porte `cf` ni `cw`** (valeurs nulles, donc non écrites) — **ni `ct`, la température du processeur**. La charge (`cpu`), la température et la charge de la carte graphique, la mémoire sont écrites. Le choix des sondes (`CapteursProcesseur`) n'est pas en cause : « Package » et les horloges de cœur y sont acceptées ; les valeurs arrivent vides de la bibliothèque.
  - **Ce n'est pas nouveau pour la température** : le rapport du 03/11/2026 de ce poste, « Températures dans la durée », ne montre que la carte graphique, sur 188 h de mesure — la température du processeur n'y a jamais été lue. Au point 86, son absence avait été mise sur le compte des portables qui ne l'exposent pas ; cette explication est désormais douteuse.
  - **Cause probable, NON démontrée** : le pilote **PawnIO** absent du poste. LibreHardwareMonitorLib 0.9.6 lit la température, la puissance et les horloges des cœurs par ce pilote, qu'elle n'installe pas ; sans lui, ces sondes restent vides, même en administrateur (notes de version du logiciel Pulse, v1.3.1 et v1.3.3, github.com/caste9612/Pulse/releases ; page PyPI du paquet HardwareMonitor : « For many system sensors … it is required to install the PawnIO driver »). Le README de LibreHardwareMonitor ne le dit pas. Paquet winget `namazso.PawnIO` (vu en 2.2.0 sur wingetgui.com, non vérifié à la source). La charge (API de Windows) et la carte graphique (pilote du fabricant) ne passent pas par lui : c'est cohérent avec ce qui est mesuré.
  - **Conséquence si la cause se confirme** : sur tout poste sans PawnIO, FaultTracePC n'a jamais lu la température du processeur — les alertes `CpuTempWarn` / `CpuTempCrit` ne peuvent pas se déclencher — et la 1.11.0 n'apporterait ni fréquence ni consommation.
  - **Texte à corriger avant toute publication** : les notes de version et la note du rapport disent « seulement quand le processeur expose ces capteurs » — ici, le processeur les expose et ils sont vides. L'auteur avait validé les notes « si ça fonctionne » : **elles ne sont donc pas validées**.
  - **Publication de la 1.11.0 suspendue** jusqu'à décision de l'auteur. Prochaine mesure proposée (lecture seule) : vérifier si PawnIO est présent sur le poste.
  - **Mesuré le 08/11/2026 (lecture seule)** : `Get-CimInstance Win32_SystemDriver | Where-Object Name -like '*pawn*'` ne renvoie **rien** — aucun pilote dont le nom contient « pawn » n'est inscrit sur le poste. Cohérent avec la cause probable ; reste à la démontrer en installant PawnIO sur ce seul poste (décision de l'auteur : un pilote du noyau s'installe dans Windows).
  - **Ce qu'on sait de PawnIO** (fil de discussion LibreHardwareMonitor n° 984, github.com/LibreHardwareMonitor/LibreHardwareMonitor/issues/984) : pilote du noyau écrit par namazso, qui exécute de petits modules ; sa version signée par Microsoft ne charge que des modules signés par son auteur et n'accepte que les appels d'un administrateur, du noyau ou de SYSTEM ; présenté par un intervenant comme « generally better than WinRing0 » (le pilote vulnérable, CVE-2020-14979, que les antivirus bloquent), avec la réserve d'un interpréteur complet au cœur de Windows et d'une clé de signature unique. Le mainteneur de LibreHardwareMonitor y dit vouloir garder l'installation de PawnIO dans son application, pas dans la bibliothèque : c'est à l'application qui utilise la bibliothèque — ici FaultTracePC — de choisir. Le logiciel Pulse, dans le même cas, propose une case « Install the PawnIO driver » dans son installateur (version 2.2.0, empreinte vérifiée contre le manifeste winget) ou `winget install namazso.PawnIO`.
  - **CAUSE DÉMONTRÉE le 08/11/2026** sur le poste de l'auteur, sur sa décision : `winget show --id namazso.PawnIO -e` (2.2.0, éditeur namazso, page pawnio.eu, licence « Proprietary (Freeware) », installateur `PawnIO_setup.exe` publié sur GitHub, 3,25 Mo, empreinte vérifiée par winget) puis `winget install --id namazso.PawnIO -e` → « Installé correctement » ; pilote `PawnIO` inscrit et « Running ». Après `Restart-Service FaultTracePCMonitor` (07:19:49) : la sonde `Bus Speed` apparaît dans la liste (écartée, comme prévu), et **les deux premiers relevés portent `ct`, `cf` et `cw`** — 75,9 °C, 4 221 MHz, 20,4 W ; puis 66,1 °C, 4 602 MHz, 10,7 W. **La lecture du lot A fonctionne** ; il ne lui manquait que le pilote. Le service ne voit le pilote qu'à son démarrage : après l'installation de PawnIO, il faut redémarrer le service (ou le poste).
  - **Conséquence établie** : sur un poste sans PawnIO, FaultTracePC ne lit ni la température, ni la fréquence, ni la consommation du processeur, et ne le dit pas sous sa vraie raison. Le parc n'a jamais été vérifié : à mesurer.
  - **Décisions à prendre par l'auteur** (proposées le 08/11/2026, rien de commencé) : (1) que le service note si PawnIO est présent et que le rapport donne cette raison au lieu de « le processeur n'expose pas ces capteurs » ; (2) comment installer PawnIO sur le parc — FaultTracePC n'installe aujourd'hui aucun pilote, et la licence de PawnIO (« Proprietary (Freeware) ») ne dit pas, à ce stade, si l'installateur peut être redistribué dans le MSI ; (3) le contenu de la 1.11.0 et ses notes, à réécrire.
  - **Premières températures du processeur, rapport du 11/11/2026 (poste de l'auteur, 1.11.0, PawnIO installé le 08/11)** — question de l'auteur : des « hausses inquiétantes » pour un PC d'un peu plus d'un an, mise à jour ou charge ? Lu dans le rapport : ligne « Processeur » mesurée sur **53 h 54 seulement**, c'est-à-dire depuis l'installation de PawnIO — **il n'existe aucune mesure antérieure à comparer** : ce ne sont pas des hausses, ce sont les premières mesures. Maximum 100,4 °C, moyenne 50,8 °C, 14 min au-dessus de 85 °C (0,4 % du temps), 5 min au-dessus de 95 °C, épisodes de 1 à 5 minutes ; dix alertes du 08/11 au 11/11. La première (08/11 07:43, 100 °C) tombe pendant la construction locale du MSI (`build-msi.ps1`, trois publications .NET puis WiX) : charge connue. Le 10/11 à 16:13, la carte graphique — intégrée à la même puce — atteint aussi son maximum (85 °C) : charge combinée. Mises à jour de la période : signatures Defender, applications du Store, outil de suppression de logiciels malveillants, un seul pilote (`AppleLowerFilter.sys`, pilote USB pour appareils Apple) — rien qui touche au processeur ou à son refroidissement. Spécification AMD (fiche du Ryzen 7 PRO 7735U, même puce) : « Max. Operating Temperature (Tjmax) : 95°C ».
  - **Relevé pour le produit, rien de corrigé** : (1) `SensorReader` garde le **maximum de toutes les sondes de température** du processeur, sans en noter les noms — on ne peut pas dire quelle sonde a donné 100,4 °C, au-dessus de la Tjmax annoncée par AMD ; (2) depuis que la température est lue, le verdict de ce poste devient « MATÉRIELLE (… ou surchauffe) » et la carte dit « la machine s'éteint brutalement » alors qu'aucun arrêt n'a eu lieu : les seuils 85/95 °C conviennent mal à un processeur de portable conçu pour monter jusqu'à sa limite sous forte charge — c'est l'objet du lot C (juger sur la fréquence, pas sur la seule température), qui demandera un go ; (3) la recommandation « renouveler la pâte thermique si la machine a plus de 3-4 ans » ne s'applique pas ici. Mesure proposée à l'auteur : relire dans le journal les relevés à 90 °C et plus, avec charge, fréquence, consommation et processus.
  - **Mesure faite le 11/11/2026** (journaux `flight_202611*.jsonl`, relevés `ct` ≥ 90 °C, 96 lignes du 08/11 07:42 au 11/11 10:29) — **premières données réelles pour le lot C** :
    - **aucun bridage** : à 90–100,4 °C, la fréquence reste presque toujours entre 4,2 et 4,77 GHz, c'est-à-dire au niveau du boost maximal annoncé par AMD (« Up to 4.75 GHz ») ; trois creux isolés seulement (2 795, 3 583, 1 633 MHz), sur un relevé chacun ;
    - **charge totale faible** : le plus souvent 8 à 15 %, rarement plus de 35 % (maximum 57,4 %) ; sur ce processeur à 16 fils d'exécution, un seul fil à plein fait environ 6 % : les pointes viennent d'un ou deux cœurs poussés à leur fréquence maximale, pas de la machine entière ;
    - **consommation modeste** : 10,5 à 26,7 W, souvent 15–17 W ;
    - **ce qui tournait** : 08/11 07:42–07:43, construction locale du MSI ; 08/11 10:01–10:06 (l'épisode le plus long), compilation Rust (`rustc` jusqu'à 2,7 Go dans les relevés) ; le reste en petites rafales de 10 à 30 s. Attention : la colonne `top` classe les processus **par mémoire**, pas par processeur — elle dit ce qui était ouvert, pas ce qui chauffait ;
    - **lecture** : si la sonde lue était celle sur laquelle le processeur se règle pour ne pas dépasser 95 °C (Tjmax AMD), il aurait baissé sa fréquence au-delà ; il ne l'a pas fait. Probable, **non démontré** : le maximum gardé par `SensorReader` vient d'une sonde de point chaud (un cœur), pas de la valeur de régulation. Les noms des sondes de température ne sont pas enregistrés : on ne peut pas trancher.
    - **Conséquences proposées à l'auteur (rien de commencé)** : (a) écrire aussi dans la ligne de début de session les noms des sondes de **température** du processeur, comme pour la fréquence et la consommation ; (b) lot C : une température haute **sans** baisse de fréquence ne doit pas donner une carte « Critique » ni « la machine s'éteint brutalement » sur un portable — le juger sur la fréquence, avec les seuils tirés de ces mesures.
    - **Premier cas « PawnIO absent » vu en vrai, 11/11/2026** : second poste du domicile de l'auteur (portable, Intel Core i5-8300H, 4 cœurs / 8 fils), 1.11.0 installée le même jour à 10:16, rapport de 11:59. Sous « Températures dans la durée », seule la carte graphique (80,2 °C au plus, 262 h 56 de mesure), puis la note attendue : « Pas de ligne pour le processeur : sa température n'est pas lue, et les alertes « Température du processeur élevée » ne peuvent donc pas se déclencher. Le pilote PawnIO […] n'est pas installé sur ce poste », avec la commande. **La décision 1 fonctionne sur un poste réel**, pas seulement dans les tests. Intérêt pour le lot C, si l'auteur y installe PawnIO : une seconde marque (Intel), donc d'autres noms de sondes, et un portable plus ancien (2018) ; proposé à l'auteur : un essai de charge contrôlée de 3 minutes sur tous les cœurs, sur ce poste et sur le premier — les pointes relevées jusqu'ici ne chargeaient qu'un ou deux cœurs.
    - **Essai de charge contrôlée, 11/11/2026, second poste (Intel Core i5-8300H), PawnIO installé par l'auteur** — 8 calculs en parallèle pendant 3 minutes (`Start-Job`), relevés de 12:05:30 à 12:09:22 :
      - avant : charge 18–20 %, 75–92 °C, 3,9–4,0 GHz, 20–22 W ;
      - sous charge à 100 % : **95 à 99 °C** dès la première demi-minute et jusqu'à la fin ; fréquence **3,8 GHz au début, puis 3,3–3,5 GHz** ; consommation **52 W au début, puis en baisse continue jusqu'à 33 W** ;
      - après : 4,0 GHz, 87 puis 70–78 °C.
      - Spécifications Intel (fiche officielle) : base 2,30 GHz, turbo maximal 4,00 GHz, TDP 45 W, « TJUNCTION 100°C », sortie au 2e trimestre 2018 ; turbo sur 4 cœurs 3,9 GHz (UltrabookReview, source non officielle).
      - **Lecture** : température maintenue juste sous la limite de 100 °C, consommation qui tombe sous le TDP alors que la charge reste à 100 %, fréquence 10 à 15 % sous le turbo tous cœurs : **ce processeur se bride par la chaleur**, modérément (il reste bien au-dessus de sa fréquence de base). C'est le contraste attendu avec le poste AMD, qui ne se bridait pas (mais ses pointes ne chargeaient qu'un ou deux cœurs ; il n'a pas fait l'essai de charge).
    - **(a) — go de l'auteur le 11/11/2026 (« si les réponses aident à passer à la suite alors go ») ; écrit le même jour** :
      - `Analysis/CapteursProcesseur.cs` : `Temperature(sondes)` — même calcul qu'avant (maximum de toutes les sondes, arrondi, null si ≤ 1 °C ou ≥ 120 °C), et en plus le **nom de la sonde** qui a donné ce maximum, à partir de 80 °C (`NommerLaSondeDes`) ;
      - `Models.cs` : `FlightSample.CpuTempSensor`, clé `ctn` dans le journal, écrite seulement à partir de 80 °C ;
      - `Analysis/DiagnosticCapteurs.cs` : `EncoderComplet(…, sondesTemperature)` écrit `|temp=` avec les noms des sondes de température (avant `|pawnio=`), `SondesTemperature(brut)` les relit ;
      - `Monitor/SensorReader.cs` et `Monitor/FlightRecorderService.cs` : lecture et enregistrement ;
      - `Report/HtmlReportGenerator.cs` : la phrase « Capteurs trouvés… » ajoute « ; température : … » quand le service les a notés ;
      - `tests/…/SondesTemperatureTests.cs` (nouveau, 5 tests).
      - Vérifié : 158 cas sur 158 dans l'environnement de Claude ; `SensorReader.cs` compilé contre l'imitation de la bibliothèque ; fichiers du poste comparés avant écriture (seules ces modifications diffèrent) ; empreintes vérifiées après écriture.
    - **(b) lot C — plan proposé le 11/11/2026, à valider par l'auteur avant d'écrire** (il change des verdicts) :
      - **fréquence de référence** de chaque poste : ce qu'il atteint sous charge (≥ 50 %) quand il est encore frais (< 80 °C), tirée de son propre journal ;
      - **« Processeur bridé par la chaleur »** : au moins 60 secondes d'affilée avec charge ≥ 80 %, température ≥ 90 °C, et fréquence ≤ 90 % de la référence — niveau **Attention**, avec le pourcentage de ralentissement ; **Critique** seulement si un arrêt brutal suit un tel épisode, ou si la fréquence tombe sous 70 % de la référence ;
      - **température haute sans ralentissement** (le cas du poste AMD) : plus de carte « Critique » ni de « la machine s'éteint brutalement » ; une information : le processeur atteint sa limite sous charge, sans ralentir ;
      - **conseil de pâte thermique** : seulement sur un ralentissement mesuré, plus selon l'âge seul ;
      - seuils **provisoires**, tirés de deux postes : à revoir avec les relevés du parc.
    - **Lot C validé par l'auteur le 11/11/2026 (« le lot C me va on peut y aller »)** — découpé en deux petits lots :
      - **C1, écrit le 11/11/2026 — mesurer, sans rien changer au rapport** : `Analysis/BridageThermique.cs` (nouveau) lit le journal en un seul passage, comme `ThermalHistory` ; fréquence de référence = 95e centile des relevés frais (< 80 °C) et chargés (≥ 50 %, au moins 6 relevés), ou à défaut de tous les relevés frais (au moins 30 — référence alors marquée moins sûre, `ReferenceSousCharge = false`, parce qu'un processeur tient souvent sur tous ses cœurs un peu moins que sur un seul) ; épisode = au moins 60 s de relevés consécutifs (écart ≤ 25 s) avec charge ≥ 80 %, température ≥ 90 °C et fréquence ≤ 90 % de la référence ; arrêt brutal du service dans les 2 minutes qui suivent rattaché à l'épisode ; rapport médian fréquence/référence au-dessus du seuil d'alerte. `FlightInfo.Bridage` (Models.cs) ; `FlightJournalCollector` l'alimente. Tests `BridageThermiqueTests.cs` (6) : l'essai Intel réel donne **un épisode de 88 s (12:07:24–12:08:52), 3 466 MHz en moyenne, 86,5 % de la référence (ralenti d'environ 13 %)** ; les pointes réelles du poste AMD ne donnent **aucun** épisode et une fréquence au chaud ≥ 90 % de la référence. Les périodes fraîches de référence des tests sont simulées, et le disent. Remarque : avec la seule référence « tous relevés frais » (pointes sur un cœur), le seuil de 90 % serait atteint par un processeur qui tient simplement un peu moins sur tous ses cœurs — d'où la confiance moindre à prévoir en C2 dans ce cas.
      - Vérifié : 164 cas sur 164 dans l'environnement de Claude ; empreintes vérifiées sur le poste après écriture.
      - **C1 : CI verte le 11/11/2026.**
      - **C2, écrit le 11/11/2026 — les conclusions du rapport** (`Analysis/RulesEngine.cs`, nouvelle méthode `ConclureSurLaFrequence`, appelée par `AnalyzeThermal` pour le seul processeur) :
        - **bridage mesuré** (au moins un épisode) : carte « Processeur bridé par la chaleur : jusqu'à N % plus lent sous forte charge » — nombre d'épisodes, durée cumulée, fréquence tenue contre fréquence à froid, le plus long, « le poste devient lent, sans panne » ; **Attention**, **Critique** si un arrêt brutal a suivi ou si la fréquence est tombée sous 70 % ; confiance **élevée** si la référence vient de relevés frais et chargés, sinon **faible**, et la carte le dit ; conseil : dépoussiérer, aérations, pas d'overclocking, puis pâte thermique si le ralentissement persiste — « c'est ce ralentissement mesuré qui le justifie, pas l'âge de la machine » ; la carte « Surchauffe » n'est alors pas émise ;
        - **chaud sans ralentir** (pas d'épisode, fréquence médiane au chaud ≥ 90 % de la référence, et assez de chaleur pour qu'une carte ait été émise) : **Information** « Processeur à sa limite de température sous charge, sans ralentir », avec le pourcentage de fréquence gardé ; « Ce n'est pas une panne » ; conseil : rien à réparer, aérations, mode d'alimentation « Équilibré » ou « Économie d'énergie » si la chaleur gêne ; plus de « s'éteint brutalement » ni de « Critique » ;
        - **sinon** (journal antérieur à la 1.11.0, PawnIO absent, trop peu de relevés frais, ou fréquence au chaud trop basse pour conclure) : l'ancienne règle « Surchauffe » / « Températures élevées » s'applique, inchangée sauf le conseil ;
        - **conseil de pâte thermique selon l'âge supprimé** de la carte « Surchauffe » (« sur une machine de plus de trois ans… ») et de l'alerte temps réel « Température du processeur élevée » (`AlertCatalog.cs`, « … si la machine a plus de 3-4 ans ») ; les alertes archivées prennent le nouveau texte à la lecture. **Laissé tel quel, volontairement** : la carte « SURCHAUFFE mesurée juste avant le crash » garde « renouveler la pâte thermique si la machine a plusieurs années » — un plantage suit la chaleur, c'est plus qu'un ralentissement ; à revoir si l'auteur le souhaite ;
        - tests `BridageRapportTests.cs` (nouveau, 7 tests, 8 cas) — l'épisode Intel réel donne « jusqu'à 14 % plus lent » (1 − 0,865 = 13,5 %, arrondi) et « 3,47 GHz au lieu de 4,01 GHz » ;
        - vérifié : 172 cas sur 172 dans l'environnement de Claude ; fichiers du poste comparés avant écriture (seules ces modifications diffèrent) ; empreintes vérifiées après écriture.
        - **C2 : CI verte le 11/11/2026.**
        - **Carte « SURCHAUFFE mesurée juste avant le crash » alignée le 11/11/2026, à la demande de l'auteur** (« oui on peut l'aligner ») : « renouveler la pâte thermique si la machine a plusieurs années » devient « Si la surchauffe revient après dépoussiérage, faire renouveler la pâte thermique » — le conseil s'appuie sur une mesure, plus sur l'âge. Test ajouté dans `BridageRapportTests.cs` ; 173 cas sur 173 chez Claude ; empreintes vérifiées sur le poste. Il ne reste plus aucun conseil de pâte thermique fondé sur l'âge dans le code.
        - **Alerte TEMPS RÉEL « Température du processeur élevée » — à décider, expliquée à l'auteur le 11/11/2026.** Lu dans le code : le service (`Monitor/AlertEngine.cs`) alerte après 3 relevés consécutifs (30 s) au-dessus de 85 °C, « critique » à 95 °C, au plus une fois par heure par règle (`alerts.json` : `ConsecutiveSamples`, `RepeatMinutes`) ; l'alerte a **trois effets** : une bulle de notification si l'application est ouverte (`MainWindow`), une ligne dans le tableau « Alertes préventives émises en temps réel », et **une carte du rapport** (`AnalyzePreventiveAlerts`) — « ⚠ Alerte préventive répétée (N×) : Température du processeur élevée », **Critique** dès qu'une alerte a atteint 95 °C. **Conséquence relevée** : sur le poste AMD, C2 remplace la carte « Surchauffe » par une Information, mais cette carte d'alerte, critique, reste — et pèse toujours dans le verdict. Pistes présentées : (A) dans le rapport, ne plus doubler cette carte quand la fréquence a permis de conclure (bridé ou non), comme on le fait déjà quand un crash l'explique — les alertes restent listées ; (B) rendre le service lui-même capable de reconnaître un bridage pendant qu'il se produit ; (C) changer les seuils ou le niveau de l'alerte.
        - **Avis de l'auteur, 11/11/2026** : A est le minimum ; B lui plaît beaucoup mais c'est un gros chantier, pour un autre jour ; C lui paraît le meilleur compromis pour aller vite. **Avis de Claude** : A d'abord, quoi qu'il arrive (c'est le rapport qui sert à décider, et il doit être juste) ; C, oui, mais dans sa variante « niveau » et pas « seuils » — l'alerte fondée sur la seule température resterait émise à 85 °C mais ne serait **plus jamais « critique »** (le service ne peut pas savoir s'il y a bridage ; c'est le rapport qui juge, avec la fréquence) ; relever les seuils serait la mauvaise variante (95 °C chez AMD, 100 °C chez Intel : un seuil unique est faux pour l'un ou l'autre, et on perdrait l'alerte sur une vraie surchauffe). Les cas graves restent critiques par d'autres chemins : arrêt brutal (Kernel-Power 41), surchauffe avant un crash, bridage fort dans le rapport. B ensuite, avec les relevés du parc. **Rien de commencé** : go attendu.
        - **Décision de l'auteur, 11/11/2026** : il suit l'avis — **A + C (variante « niveau »)**, mais **plus tard** ; B un autre jour. À reprendre sur son go.
    - Relevé au passage, sans lien avec la chaleur : `CrossDeviceService` passe de 864 Mo (08/11) à 1 475 Mo (11/11) dans la colonne des plus gros processus — croissance continue sur trois jours, cause non établie.
- **Décision 1 : go le 08/11/2026 ; écrite le même jour** (« dire la vraie raison ») :
    - `Monitor/SensorReader.cs` : à l'ouverture des capteurs, le service relève l'état du pilote par la même requête que la vérification à la main (`Win32_SystemDriver`, nom `PawnIO`) et l'écrit en fin de ligne de début de session : `|pawnio=absent`, ou l'état donné par Windows (`Running`, `Stopped`…) ; rien si la requête échoue ;
    - `Analysis/DiagnosticCapteurs.cs` : `EncoderComplet(…, pilotePawnIO)`, `EtatPawnIO(brut)`, constantes `PawnIOAbsent` / `PawnIOActif` ; `Lire` et `Sondes` ignorent ce champ ;
    - `Report/HtmlReportGenerator.cs` : la note sous « Dernières secondes avant l'incident » couvre désormais aussi la **température** du processeur (« Température, fréquence et consommation du processeur non mesurées ») et donne la raison selon le pilote — absent : il n'est pas installé, FaultTracePC ne l'installe pas lui-même, commande `winget install --id namazso.PawnIO -e` puis `Restart-Service FaultTracePCMonitor` ; actif : la bibliothèque ne fournit pas ces mesures sur ce processeur ; autre état : installé mais pas en marche, état cité ; inconnu : service antérieur à la 1.11.0. **L'ancienne raison « seulement quand le processeur expose ces capteurs » est supprimée.** Sous « Températures dans la durée », quand il n'y a pas de ligne pour le processeur ET que le service a relevé PawnIO absent : « Pas de ligne pour le processeur : sa température n'est pas lue, et les alertes « Température du processeur élevée » ne peuvent donc pas se déclencher », avec la même commande ; rien quand la raison n'est pas connue ;
    - `tests/…/PilotePawnIOTests.cs` (nouveau, 9 tests) ; les tests du lot B passent sans retouche.
    - Vérifié : 153 cas sur 153 dans l'environnement de Claude (dont `TraductionTests` : une première version était refusée par le garde-fou « moitié anglaise écrasée », corrigée en sortant le calcul du texte) ; `SensorReader.cs` compilé contre une imitation de la bibliothèque de capteurs et de `System.Management` ; empreintes vérifiées sur le poste après écriture.
    - **Essayé le 08/11/2026 sur le poste de l'auteur** (commit `2add8cc`) : MSI reconstruit (63,4 Mo) et réinstallé ; à 07:43:57, la ligne de début de session se termine par **`|pawnio=Running`**, et le premier relevé porte `ct` 81,9 °C, `cf` 4 217 MHz, `cw` 12,5 W. Le cas « absent » n'a pas été essayé en vrai (PawnIO reste installé sur ce poste) : il est couvert par les tests. CI de ce commit : **verte** (communiqué par l'auteur le 08/11/2026).
  - **Notes de version 1.11.0 réécrites le 08/11/2026** (écriture de trace, sans demande) : nouvelle partie « Ces mesures demandent un pilote : PawnIO » — mesuré sur un poste réel ; la température du processeur aussi, et pas seulement depuis cette version ; FaultTracePC n'installe pas PawnIO ; commande pour un poste ; le rapport dit la vraie raison. Limites : sans PawnIO rien de nouveau ; sur un parc, FaultTracePC ne déploie pas PawnIO, winget inutilisable sous le compte système (mesure du 02/11/2026), manière de faire non encore documentée. « Ce qu'il faut mettre à jour » : PawnIO en plus. Résumé anglais : même ajout, « when the processor exposes those sensors » retiré. **Texte validé par l'auteur le 08/11/2026.** Décision 2 (PawnIO sur le parc) : reportée après le déploiement de la 1.11.0, sur les rapports des postes. Reste : publication après la mise à jour de .NET du 10/11/2026 (reconstruire si .NET a changé, notes à ajuster en conséquence).

## Point 119 — le script de réparation examinait aussi un disque externe en panne — CONSTATÉ et CORRIGÉ le 03/11/2026

**Constaté** sur le poste de l'auteur (03/11/2026, 20:56, FaultTracePC 1.10.0). Un disque dur externe USB, au système de fichiers illisible (RAW), a été branché pour en récupérer les données. FaultTracePC, ouvert à ce moment-là, l'a signalé en temps réel (« Erreur disque signalée par Windows », une alerte par heure), puis le diagnostic a produit la bonne carte : « Erreurs sur un support amovible (au moins 500) », disque nommé, « Tous les disques mis en cause sont des supports AMOVIBLES », et la recommandation de le recopier d'abord. L'auteur, le même jour : *« je découvre aujourd'hui que le logiciel donne des alertes sur un HDD défectueux c'est génial »*.

**Le défaut** : le script de réparation produit par ce même diagnostic contenait, dans la section « Santé du stockage », une ligne exécutée **sans demande** : `Get-Volume | Where-Object DriveLetter | ForEach-Object { … Repair-Volume -DriveLetter … -Scan }` — c'est-à-dire un examen de **chaque** volume ayant une lettre, le disque externe en panne compris. Or un disque qui lâche doit être recopié avant toute autre lecture : c'est ce que dit la carte elle-même. La boîte à outils (« Vérifier le disque système ») et la réparation guidée, elles, n'examinent que C:.

**Corrigé** (`Report/RepairScriptGenerator.cs`) : le script n'examine plus que le disque système (`Repair-Volume -DriveLetter $env:SystemDrive[0] -Scan`) et dit pourquoi : « Les autres disques ne sont pas examinés : un disque externe qui renvoie des erreurs doit d'abord être recopié, pas sollicité. » Test ajouté dans `ScriptReparationTests.cs`. Vérifié : 104 cas sur 104 dans l'environnement de Claude (dont `TraductionTests` et `RenduAnglaisTests`).

**Relevé dans le même rapport, puis corrigé le même jour sur go de l'auteur** :
- la fiche « Disques physiques » disait « santé : Sain » pour ce disque externe, au moment même où Windows enregistrait des centaines de « blocs défectueux ». À travers un boîtier USB, l'état de santé que Windows rapporte n'est le plus souvent pas mesuré sur le disque. Désormais (`HtmlReportGenerator.SanteLisible`) : « non mesurable à travers l'USB (Windows indique « Sain ») » pour un disque USB sain ou non lu ; un état MAUVAIS rapporté pour un disque USB reste affiché tel quel ; un disque interne ne change pas. Disque reconnu USB par son interface ou par son modèle (« … USB Device »).
- le texte des alertes « Erreur disque signalée par Windows » conseillait à tout disque de « mettre à jour le firmware du SSD ». Désormais (`AlertCatalog.cs`) : « Sauvegarder les données importantes sans attendre, et vérifier la santé SMART du disque et ses câbles. Disque externe : le recopier avant tout, sans lancer de réparation dessus. SSD interne : vérifier aussi son firmware chez le fabricant. » Les alertes déjà archivées prennent le nouveau texte à la lecture (elles sont refabriquées depuis la règle). Même retouche dans le script de réparation : « Pour un SSD, vérifier aussi son firmware chez le fabricant. »
- Tests : `SanteDisqueUsbTests.cs` (5). Vérifié : 109 cas sur 109 dans l'environnement de Claude ; empreintes des fichiers vérifiées sur le poste après écriture.
- **Enregistré le 03/11/2026 (commit `86445bf`, avec la correction du script), CI verte.** Partira dans la prochaine version.
- **L'auteur précise** : le disque n'est pas à réparer — les données ont déjà été récupérées, et le logiciel de récupération a trouvé trop de secteurs défectueux pour le réparer.

## Point 118 — « Aucun nouveau crash… La réparation semble efficace » malgré une coupure brutale — CONSTATÉ le 02/11/2026

**Constaté** sur le diagnostic à distance 1.10.0 d'un portable du parc (02/11/2026, 16:50) : la carte critique dit « 4 coupure(s) brutale(s) sans écran bleu — dernière occurrence : 02/11/2026 09:05 », la boîte noire montre l'arrêt brutal du 02/11 à 09:06 — et la section « Évolution depuis le dernier scan » (scan précédent : 21/10/2026) dit « Aucun nouveau crash depuis le scan du 21/10/2026 (12,2 jour(s)). La réparation semble efficace. », avec « ✅ Aucun nouveau crash système ».

**Cause, lue dans le code** (`Report/ScanHistory.cs`, `Compare`) : « nouveau crash » ne compte que les **écrans bleus** postérieurs au scan précédent (`r.Bsods`). Les coupures brutales (Kernel-Power 41) et les arrêts inattendus n'y entrent pas. Deuxième défaut dans la même phrase : « La réparation semble efficace » suppose qu'une réparation a eu lieu — rien ne le dit ; le même texte apparaît sur un autre poste où aucune réparation n'a été faite.

**À corriger** (défaut constaté, sans permission requise selon la règle du 17/08/2026) : compter aussi les coupures brutales postérieures au scan précédent dans la comparaison, et ne plus parler de « réparation » quand rien ne l'atteste. Test à écrire sur ce cas : coupure après le scan précédent → la carte ne dit ni « aucun nouveau crash » ni « réparation efficace ».

**Relevé au passage, non traité** : sur le même portable, la seconde batterie affiche « Charge actuelle : 113 % » (capacité restante annoncée supérieure à la capacité pleine) — à examiner : borner l'affichage ou dire que la jauge de la batterie est décalibrée.

## Point 15 — le bloc winget, plan arrêté le 19/09/2026

**Ce que l'auteur en attend, dit le 21/10/2026** : des logiciels restés anciens alors que Windows, lui, avance — et qui, parfois (rarement), finissent par poser problème. Mettre à jour les logiciels fait donc partie de la réparation, pas seulement du confort.

Validé sur le principe depuis le début, repoussé deux fois — par les notes de la 1.3.0, puis par le périmètre de la 1.4 (*« un logiciel qui vient de découvrir qu'il ne savait pas signaler ses propres pannes n'a pas besoin de surface supplémentaire »*). Les deux reports étaient justes. Le terrain est maintenant dégagé.

**Pourquoi 1.8.0 et pas 1.7.0.** La 1.7.0 est une version « parc », winget est une fonction « poste » : mélanger les deux donne une version dont on ne peut pas résumer ce qu'elle apporte. Surtout, **tout ce que fait le logiciel aujourd'hui est de la lecture.** Mettre à jour des logiciels, c'est agir sur la machine — redémarrer une application en cours d'usage, changer une interface sous les doigts d'un enseignant, saturer la bande passante un lundi matin. Ça mérite son propre thème et ses propres garde-fous, pas une section ajoutée en fin de version.

**Ce qui est établi, vérifié sur `winget --version` = v1.29.290 le 19/09/2026 :**

- **Aucune sortie exploitable par programme pour `upgrade`** — ni `--output`, ni `--format`, ni JSON dans la liste des options. Le point 24 reste donc obligatoire : découper **aux positions de l'en-tête**, jamais sur « deux espaces ou plus ».
- **Les deux boutons du point 15 correspondent à deux commandes réelles** : `winget upgrade --id <Identifiant> --exact` pour le choix par logiciel, `--all` (alias `-r`, `--recurse`) pour tout.
- **Quatre options à ne jamais passer par défaut** : `--allow-reboot` (sans elle winget ne redémarre pas la machine — c'est la seule protection contre un poste qui redémarre sous les doigts de quelqu'un), `--uninstall-previous` (si la nouvelle version échoue, le logiciel a disparu), `--force` (continuer malgré ce qui devrait arrêter), et `--ignore-security-hash`, qui ne doit même pas être proposée dans l'interface.
- **Trois options à passer, sinon la commande se bloque en silence** : `--disable-interactivity`, `--accept-package-agreements`, `--accept-source-agreements`. Plus `--silent` quand le paquet le supporte.
- **`--include-pinned` : jamais forcé.** Une épingle a été posée exprès. Le paquet s'affiche « épinglé » plutôt que de laisser croire qu'il est à jour.
- **`--proxy` existe**, ce qui compte dans un établissement filtré : les sources winget bloquées par stratégie sont un cas fréquent, déjà rencontré en 1.2.3.

**La question ouverte, à trancher par l'essai avant d'écrire quoi que ce soit dans le rapport :** `winget upgrade` liste les paquets de la machine **plus ceux du profil du compte qui l'exécute**. Or le logiciel demande les droits d'administrateur. Élever son propre compte ne change rien ; ouvrir en tant qu'**autre** administrateur ferait disparaître les logiciels installés « pour l'utilisateur courant ». Le rapport dirait « rien à mettre à jour » sur un poste qui en a dix. **Non vérifié à ce jour.**

### Repris le 26/10/2026 — mesures et décisions de l'auteur

Décidé le même jour : la 1.10.0 (winget) se prépare **sans attendre** le déploiement de la 1.9.3 du 02/11, en lots qui laissent **chacun** le logiciel publiable (d'abord la lecture : lister les mises à jour dans le rapport ; l'installation ensuite) — pour pouvoir sortir une 1.9.4 corrective sans travail à moitié fait dans le dépôt.

**Mesure du 26/10/2026, poste de l'auteur** : `winget --version` = **v1.29.380**. L'aide de `winget upgrade` ne propose **toujours aucune sortie structurée** (ni JSON, ni format) — le point 24 tient : découper aux positions de l'en-tête. L'en-tête est **traduit** (« Nom ID Version Disponible Source » en français) et la ligne de tirets est continue : les positions se prennent sur les mots de l'en-tête, pas sur les tirets. `--scope` existe pour `upgrade` : c'est un **filtre** sur l'étendue du paquet installé (`user` ou `machine`). `winget upgrade` sur ce poste : 7 mises à jour, et une ligne finale « 1 package(s) a(ont) des numéros de version qui ne peuvent pas être déterminés » (option `--include-unknown`).

**Ce que l'auteur dit de son contexte et de son expérience** :
- sur son propre poste, son compte est administrateur ;
- sur le parc, il est administrateur des postes, mais la session ouverte est le plus souvent celle d'un utilisateur **non administrateur**, ou il n'y en a aucune ;
- d'expérience : les logiciels installés dans le profil (`AppData`), qui ne demandent pas de droits d'administrateur, se mettent à jour ; tous les autres font demander le mot de passe d'un administrateur.

**Ce que dit Microsoft, et qui change le plan** (page « Troubleshooting » de WinGet, Microsoft Learn) : *le WinGet en ligne de commande n'est pas pris en charge sous le compte système* — c'est une application empaquetée (MSIX), qui doit être enregistrée pour un utilisateur, et SYSTEM ne peut pas l'être. *Le module PowerShell `Microsoft.WinGet.Client` peut, lui, être utilisé sous le compte système, pour les applications installées pour toute la machine.* Or le diagnostic à distance de la console s'exécute sous SYSTEM, par le service. **Pour le parc, la ligne de commande `winget` est donc exclue** ; le module PowerShell est la voie documentée. Il a un second avantage : il rend des **objets**, pas du texte à découper. À vérifier : sa présence sur les postes, son installation depuis la PowerShell Gallery derrière le filtrage de l'établissement, et le proxy vu par SYSTEM (qui n'est pas celui de la session).

**Proposé par l'auteur le 26/10/2026, à retenir pour la conception** :
- **en mode parc**, n'installer qu'avec `--scope machine` — ce que la documentation impose de toute façon sous SYSTEM, et ce que l'avis d'un conseiller indépendant sur Microsoft Q&A recommande aussi (*« si vous restez sous SYSTEM, utilisez explicitement --scope machine »*) ;
- **hors mode parc** (l'utilisateur devant son poste, FaultTracePC élevé), **laisser le choix** : avec ou sans `--scope machine`.

**À mesurer avant d'écrire le lot 1** : sur le poste de l'auteur, la liste avec `--scope machine` puis `--scope user` (lesquels des 7 sont « machine ») ; au retour sur le parc, le module `Microsoft.WinGet.Client` sous SYSTEM sur un poste de l'établissement.

**Mesure du 26/10/2026, poste de l'auteur, suite** (PowerShell non administrateur) :

| Commande | Résultat |
|---|---|
| `winget upgrade` (sans `--scope`) | 7 : MobaXterm, Ollama, Python 3.14, WSL, Terminal Windows, WinDbg, WinSCP — plus « 1 paquet de version indéterminée » |
| `winget upgrade --scope machine` | **1** : MobaXterm — plus « 1 paquet de version indéterminée » |
| `winget upgrade --scope user` | **7** : **Notepad++** (8.8.5 → 8.9.8.1), Ollama, Python 3.14, WSL, Terminal Windows, WinDbg, WinSCP |

Ce que ce tableau apprend :

- **Sur ce poste, presque tout est « utilisateur »** : 7 mises à jour sur 8. Parmi elles, trois paquets du Store (WSL, Terminal Windows, WinDbg) — enregistrés par utilisateur par nature. Sous SYSTEM, en mode parc, seul MobaXterm aurait été vu.
- **La liste sans `--scope` n'est pas la réunion des deux** : Notepad++ n'y apparaît pas, alors que `--scope user` le donne en retard. Hypothèse, **non vérifiée** : deux installations de Notepad++ (une pour la machine, une pour l'utilisateur), et la liste par défaut n'en retient qu'une — peut-être celle « de version indéterminée ». Leçon pour la conception, quelle que soit la cause : **lister séparément `machine` et `user`, puis réunir**, plutôt que se fier à la liste par défaut. Mesure proposée pour trancher : `winget list --id Notepad++.Notepad++`.
  **Mesuré le même jour** : `winget list --id Notepad++.Notepad++` ne donne **qu'une** installation (8.8.5, 8.9.8.1 disponible). L'hypothèse des deux installations est **fausse**. Pourquoi la liste par défaut ne le montre pas reste **inexpliqué** ; la leçon de conception, elle, tient.

### Plan du lot 1 de la 1.10.0 — proposé le 26/10/2026, à valider point par point

Lot 1 = **lecture seule** : dire dans le rapport quels logiciels ont une mise à jour, sans rien installer.

1. **Une option, désactivée par défaut — à décider.** `winget upgrade` interroge la source winget sur Internet. Or le logiciel promet, dans ses articles et son interface, qu'il *« ne contacte jamais Internet de lui-même »* sans case cochée. La recherche des mises à jour de logiciels doit donc être une **case**, non cochée par défaut, qui dit qu'elle contacte Internet — comme la vérification des mises à jour de FaultTracePC lui-même.
2. **Seulement en diagnostic local dans ce lot.** Le diagnostic à distance tourne sous SYSTEM, où la ligne de commande `winget` n'est pas prise en charge (Microsoft). Le rapport d'un diagnostic à distance dira « non vérifié — sous le compte système, prévu dans un lot suivant », jamais « à jour ».
3. **Deux interrogations, réunies** : `--scope machine` puis `--scope user`, toujours avec `--disable-interactivity --accept-source-agreements`, délai d'une minute chacune. Jamais `upgrade` sans filtre (Notepad++).
4. **Lecture du tableau aux positions des mots de l'en-tête** (ligne qui précède les tirets), quelle que soit la langue ; arrêt à la première ligne vide ou au résumé. Une cellule coupée par winget (« … ») est signalée telle quelle ; **un identifiant coupé n'est jamais deviné** — la ligne garde son nom et dit « identifiant illisible ».
5. **Dire ce qui n'a pas pu être mesuré** : winget absent, source injoignable (filtrage, proxy), délai dépassé, tableau illisible → la raison, jamais « tout est à jour ».
6. **Dans le rapport** : une section dans les détails techniques — nom, identifiant, version installée, version disponible, étendue (machine / utilisateur) ; une conclusion de niveau « Information » qui donne le nombre ; et, **le vrai apport**, sur la carte d'une application qui plante, la mention « une mise à jour est disponible : 8.8.5 → 8.9.8.1 » quand c'est le cas — le lien entre un logiciel resté ancien et ses plantages, qui est ce que l'auteur attend de winget.
7. **Tests** : le lecteur de tableau sur les sorties réelles du 26/10/2026 (en-têtes français), une sortie en anglais, des lignes coupées, une sortie vide, un message d'erreur de source.

- **Décision de l'auteur, 26/10/2026** : points 1, 2, 3, 4, 6 et 7 **validés**. Le point 5 (dire ce qui n'a pas pu être mesuré) n'est pas cité dans la validation : question posée, en attente. Le codage n'a pas commencé.
- **Point 5 validé le même jour, et go pour le lot 1a.** Découpage retenu : **1a** lecteur du tableau et ses tests ; **1b** lancement de winget (deux étendues, une minute, raisons d'échec) ; **1c** rapport ; **1d** case à cocher, traductions, « non vérifié » à distance.
- **Lot 1a écrit le 26/10/2026** — `src/FaultTracePC.Core/Collectors/LecteurWinget.cs` (`LecteurWinget.Lire`, fonction pure : reçoit le texte, ne lance rien) et `tests/FaultTracePC.Tests/LecteurWingetTests.cs` (17 tests, 22 cas). Ce qu'il fait : repère l'en-tête comme la ligne au-dessus d'une ligne de tirets continue ; prend les colonnes au début de chaque mot de l'en-tête ; refuse un en-tête qui n'a pas 5 mots (`EnTeteInattendu`) ; vérifie sur chaque ligne que chaque valeur commence pile au début de sa colonne avec un espace avant, sinon la compte **illisible** sans la deviner ; garde un nom coupé (« … ») en le signalant ; rend un identifiant coupé à `null` (jamais deviné) ; s'arrête à une ligne vide, trop courte, ou à une phrase (source contenant des espaces) ; rend le nombre annoncé sous le premier tableau, pour « lu N sur N » (point 28) ; numérote un éventuel second tableau ; rejoue les retours chariot comme un terminal (animation d'attente) et retire les séquences de couleur. **« Aucun tableau » ne veut jamais dire « à jour »** : c'est au lot 1b, avec le code de sortie de winget, de distinguer « rien à mettre à jour » d'une source injoignable.
  - **Vérifié comment** : pas de NuGet dans l'environnement de Claude (accès refusé) — le lecteur et ses tests ont été compilés seuls avec le SDK .NET 10.0.113 et un remplaçant minimal de xUnit : 22 cas sur 22 réussis. La suite complète n'a PAS été lancée : c'est la CI qui le fera.
  - **Limite connue** : les sorties des tests sont **construites** d'après la structure mesurée à l'écran ; seule la ligne Notepad++ reprend des valeurs réelles. Restent à mesurer sur une **sortie redirigée** (ce que FaultTracePC recevra) : présence de l'animation, largeur des colonnes sans console, encodage, texte exact d'un échec de source. Captures demandées à l'auteur le même jour, dans `_to_delete\` (ignoré par git) ; elles deviendront des tests à l'étape suivante.
  - **Captures faites le même jour** (`cmd /c "winget upgrade --scope machine|user --disable-interactivity --accept-source-agreements > _to_delete\winget_….txt 2>&1"`, code de sortie **0** les deux fois). Ce que montre la sortie **redirigée** : UTF-8 sans BOM, CRLF ; **aucune animation** ; colonnes taillées sur la plus longue valeur, **rien de coupé** ; « MicrosoftCorporationII.WindowsSubsystemForLinux » remplit sa colonne et ne laisse qu'un espace (le point 24 en vrai) ; « Sous-système Windows pour Linux » est aligné en caractères ; sous le tableau : « N mises à niveau disponibles. ». Les deux captures sont devenues deux tests (recopiées octet pour octet) ; le lecteur les lit **2 sur 2** et **7 sur 7**, sans ligne illisible. Total : 19 tests, 24 cas, réussis dans l'environnement de Claude (même méthode qu'au-dessus). Conséquence pour le lot 1b : lire la sortie en **UTF-8**.
  - **Deux constats pour le lot 1b** : (1) **le même logiciel apparaît dans les deux étendues** — `Microsoft.WSL`, nommé « MicrosoftCorporationII.WindowsSubsystemForLinux » côté machine et « Sous-système Windows pour Linux » côté utilisateur : la réunion devra se faire **par identifiant**, sans doublon, en disant les deux étendues. (2) **L'étendue machine donne 2 lignes** (WSL et MobaXterm) alors que la mesure à l'écran du même jour en donnait 1 (MobaXterm). Cause **non établie** — la mesure à l'écran était notée « PowerShell non administrateur », celle-ci n'est pas précisée. À ne pas trancher sans nouvelle mesure ; cela confirme seulement qu'il faut interroger les deux étendues. **Précisé par l'auteur le même jour : la capture a été faite dans un PowerShell administrateur** (la mesure à l'écran, en non administrateur). L'élévation est donc une explication possible de l'écart, **non démontrée** : une seule mesure de chaque côté.
- **Lot 1a : CI verte le 26/10/2026. Go pour le lot 1b le même jour.**
- **Lot 1b écrit le 26/10/2026** — `src/FaultTracePC.Core/Collectors/WingetCollector.cs` et `tests/FaultTracePC.Tests/WingetCollectorTests.cs` (14 tests, 15 cas) ; `LecteurWingetTests.cs` : les deux captures passent de `private` à `internal` pour servir aux deux fichiers de tests. Ce qu'il fait :
  - `Arguments(étendue)` : `upgrade --scope machine|user --disable-interactivity --accept-source-agreements`, rien d'autre — un test vérifie qu'aucune option qui agit (`--all`, `--id`, `--allow-reboot`, `--force`, `--uninstall-previous`, `--ignore-security-hash`) ni `--include-unknown` / `--include-pinned` n'y figure ;
  - `Collecter()` : machine puis utilisateur, l'une après l'autre, **une minute** chacune, arrêt de winget et de ses enfants au-delà ; sortie lue **en UTF-8** (mesuré) ; **sous le compte système, rien n'est lancé** (« non vérifié ») ; winget introuvable pour la première étendue → pas de second essai ;
  - `Interpreter` : code ≠ 0 → **échec**, avec le code au format de Microsoft (`0x8A15…`) et la première ligne de winget ; code 0 + tableau → **lu** ; code 0 + en-tête inattendu → **tableau illisible** ; code 0 sans tableau → **« rien de signalé »**, avec la phrase de winget gardée pour être **citée**, pas interprétée ;
  - `Reunir` : par **identifiant** (sans tenir compte des majuscules) **et** version installée ; même identifiant, versions différentes → deux lignes ; identifiant illisible → jamais rapproché ; le nom « écrit pour être lu » (avec un espace) l'emporte, choix d'affichage seulement. Sur les captures réelles : **8 logiciels** (2 + 7, WSL réuni et marqué « machine + utilisateur ») ;
  - `BilanWinget.Complet` n'est vrai que si **les deux** étendues ont répondu normalement : sinon la liste est partielle et le rapport (lot 1c) devra le dire.
  - **Appelé par rien** pour l'instant : la case à cocher (lot 1d) est la seule porte d'entrée prévue. Le logiciel reste publiable tel quel.
  - **Vérifié comment** : même méthode que le lot 1a (compilation seule, remplaçant de xUnit) : 39 cas sur 39 réussis pour les deux fichiers. La partie qui lance réellement winget (`Interroger`) n'est **pas** testée automatiquement : elle le sera au premier essai du lot 1d sur le poste de l'auteur.
  - **Reste à mesurer** : la sortie exacte et le code de winget quand **il n'y a aucune mise à jour**, et quand **la source est injoignable** — les tests de ces cas utilisent des phrases d'exemple, signalées comme telles.
- **Lot 1b : CI verte le 26/10/2026. Go pour le lot 1c le même jour.**
- **Lot 1c écrit le 26/10/2026** — le rapport. Fichiers : `src/FaultTracePC.Core/Analysis/MisesAJourLogiciels.cs` (nouveau), `Models.cs` (`DiagnosticReport.Winget`), `Analysis/RulesEngine.cs` (deux ajouts), `Report/HtmlReportGenerator.cs` (nouvelle section), `tests/FaultTracePC.Tests/MisesAJourLogicielsTests.cs` (nouveau, 15 tests, 19 cas), `RenduAnglaisTests.cs` (le rapport de démonstration porte maintenant une liste winget partielle, pour que le contrôle « aucune phrase française dans le rapport anglais » couvre ces textes).
  - **`DiagnosticReport.Winget` à `null` = recherche non demandée** (case non cochée) : **le rapport n'en dit rien**, ni conclusion ni section. Choix fait par Claude en écrivant le lot, **à valider par l'auteur** : l'autre possibilité est une ligne « mises à jour des logiciels : non recherchées (case non cochée) ».
  - **Conclusion « Information »** (code `winget.misesajour`, catégorie aucune, sans effet sur le verdict ni sur le script de réparation — tous deux ignorent les conclusions « Information ») : « N logiciel(s) avec une mise à jour disponible », les 8 premiers nommés avec leurs versions, puis « et N autre(s) » ; « — liste incomplète » et la raison de chaque étendue en échec ; les lignes illisibles ; l'écart entre le nombre annoncé et le nombre lu. Sans liste : « winget ne signale aucune mise à jour » en **citant** winget, ou « non vérifiées » / « vérification incomplète » avec « ce qui ne veut PAS dire que tout est à jour ». Ajoutée **après** « Aucune anomalie significative détectée », qu'elle ne doit pas effacer : un test vérifie que toutes les autres conclusions et le verdict sont identiques avec et sans liste.
  - **Section « Mises à jour des logiciels (winget) »** dans les détails techniques, après « Logiciels installés » : d'abord ce que chaque recherche a donné (une recherche en échec se lit AVANT la liste), puis le tableau nom, identifiant, installée, disponible, « installé pour » (tout le poste / ce compte / les deux), source.
  - **Sur la carte d'une application qui plante** : « Une mise à jour est disponible pour « Notepad++ » selon winget : 8.8.5 → 8.9.8.1. Rapprochement fait sur le nom : vérifier qu'il s'agit bien du même logiciel. » Rapprochement par la **même règle** que pour la liste des programmes installés (`FindByExecutable` : noms comparés sans espaces ni ponctuation) — c'est une ressemblance de noms, pas une preuve, d'où la phrase qui nomme le paquet retenu. Jamais pour un composant de Windows ni un composant graphique. Vérifié sur les captures réelles : `notepad++.exe`, `python.exe`, `WinSCP.exe`, `MobaXterm.exe` retrouvent leur paquet ; un nom sans ressemblance n'en retrouve aucun.
  - **Vérifié comment** : cette fois, le cœur du logiciel (moteur de règles, générateur du rapport, modèles) a été **compilé** dans l'environnement de Claude, avec des remplaçants pour les seules parties qui exigent les paquets NuGet (lecture WMI et journaux) ; ont tourné : les tests winget des lots 1a à 1c, `RenduAnglaisTests` et `TraductionTests` (le garde-fou des traductions, sur tout `src`) — **84 cas sur 84 réussis**. La suite complète reste à la CI.
- **Lot 1c : le `git commit` a été sauté** le 26/10/2026 (fichiers ajoutés à l'index, puis `git push` → « Everything up-to-date ») : rien n'était parti. Commit demandé à part, AVANT d'ajouter le lot 1d, pour garder un commit par lot. Go pour le lot 1d donné dans le même message.
- **Lot 1d écrit le 26/10/2026** — la case à cocher. Fichiers : `Models.cs` (`ScanOptions.RechercherMisesAJourLogiciels`, **faux par défaut**), `ScanOrchestrator.cs` (si la case est cochée : étape « Recherche des mises à jour de logiciels (winget, Internet)… » à 88 %, juste avant le moteur de règles ; une exception devient une limite de l'analyse, jamais un arrêt), `App/MainWindow.xaml` et `.xaml.cs` (case `ChkWinget` après « Analyse profonde (WinDbg) », **décochée**), `App/L.cs` (libellé « Mises à jour des logiciels (winget) » et son info-bulle : contacte Internet, n'installe rien, jusqu'à deux minutes), `MisesAJourLogicielsTests.cs` (+1 test : l'option est fausse par défaut).
  - **Ce qui ne la coche jamais** : le service (diagnostic à distance, sous SYSTEM), la réparation guidée, la ligne de commande — ils construisent leurs options sans ce champ. Le choix n'est **pas retenu** d'un lancement à l'autre : décochée à chaque ouverture. Les deux sont des choix de Claude en écrivant le lot, signalés à l'auteur.
  - **Conséquence pour le point 2 du plan** : un diagnostic à distance ne peut pas demander winget ; avec le choix « rien quand ce n'est pas demandé » (lot 1c, en attente de validation), son rapport n'en dit rien — il ne dit pas non plus « non vérifié ». Si l'auteur préfère la ligne « non recherchées », elle couvrira aussi ce cas.
  - **Vérifié comment** : `TraductionTests` (XAML et `L.cs` compris) et les tests winget : 85 sur 85 dans l'environnement de Claude. L'interface WPF ne se compile pas ici : premier essai réel sur le poste de l'auteur, demandé le même jour.
  - **Découpage des commits, constaté le même jour** : le `git add` du lot 1c a été relancé avant son commit, alors que les fichiers du 1d étaient déjà écrits. Le commit `bb54024` (« lot 1c ») contient donc aussi trois morceaux du 1d : l'option `RechercherMisesAJourLogiciels` dans `Models.cs`, son test, et cette entrée de la feuille de route. Sans conséquence : l'option, faux par défaut, n'y est lue par personne, et la CI de `bb54024` est verte. Le commit suivant (« lot 1d ») porte le reste : `ScanOrchestrator.cs`, la fenêtre (`MainWindow.xaml`, `.xaml.cs`) et `L.cs`.
- **Premier essai réel réussi le 26/10/2026** (poste de l'auteur, `dotnet run` depuis le dépôt, PowerShell administrateur ; le rapport affiche encore « v1.9.3 », le numéro n'ayant pas changé) :
  - **case cochée** (rapport de 17:35) : conclusion « 8 logiciel(s) avec une mise à jour disponible », confiance élevée, les 8 nommés avec leurs versions — exactement les captures du matin ; section « Mises à jour des logiciels (winget) » : « Recherche pour tout le poste : 2 mise(s) à jour lue(s) », « Recherche pour ce compte : 7 mise(s) à jour lue(s) », WSL marqué « tout le poste et ce compte ». Les deux applications qui plantent sur ce poste (`veyon-worker.exe`, `KeePass.exe`) ne sont **pas** dans la liste de winget : aucune mention sur leur carte — pas de faux rapprochement ;
  - **case décochée** (rapport de 17:36) : le mot « winget » n'apparaît nulle part dans le rapport.
  - **Validé par l'auteur le même jour** : rien dans le rapport quand la recherche n'est pas demandée (diagnostic à distance compris) ; case décochée à chaque ouverture.
- **Mesure sous le compte système, 02/11/2026** (un poste de l'établissement, à distance : tâche planifiée temporaire au nom de SYSTEM créée par WinRM, lue puis supprimée ; script `_to_delete\Essai-WinGet-Systeme.ps1`, hors dépôt ; rien installé) :
  - compte : `autorite nt\système`, PowerShell 5.1.26100 ;
  - proxy : WinHTTP en **accès direct**, et .NET ne voit **aucun proxy** pour la PowerShell Gallery ;
  - **la PowerShell Gallery répond** (HTTP 200) derrière le filtrage de l'établissement ;
  - module `Microsoft.WinGet.Client` : **absent** ; fournisseur NuGet (nécessaire à `Install-Module` sous PowerShell 5.1) : **absent** ;
  - `winget.exe` : **introuvable** pour le compte système (conforme à la documentation Microsoft), alors que le paquet App Installer est bien sur la machine (1.25.340 et **1.29.380**, dans `C:\Program Files\WindowsApps`).
  - Conséquence pour le lot « winget pour le parc » : la voie documentée (le module) demande d'abord d'**installer** le fournisseur NuGet et le module sur chaque poste. Le téléchargement du fournisseur NuGet passe par une autre adresse que la Gallery : **non mesuré**. L'autre voie — appeler `winget.exe` par son chemin complet sous SYSTEM — fonctionne souvent mais n'est **pas prise en charge** par Microsoft : écartée sauf décision contraire.
  - Point 118 et batterie à 113 % : **reportés à la demande de l'auteur** (« beaucoup plus tard »), le 02/11/2026.
  - **12/11/2026** : le portable de la batterie à 113 % est hors service ; l'auteur l'a retiré de la console de parc. La remarque sur la batterie ne pourra plus être vérifiée sur lui.
- **Demande de l'auteur, 15/12/2026 — le vrai besoin** : « mettre à jour à distance les logiciels sur un poste où je ne suis pas connecté et où l'utilisateur connecté n'a pas les droits d'installer », avec FaultTracePC. Contexte donné le même jour : seuls deux comptes de l'établissement ont le droit d'installer ; WSUS a été retiré du parc, notamment pour les portables que leurs utilisateurs ramènent rarement et qui, hors de l'établissement, ne joignaient plus le serveur ; l'auteur passe aujourd'hui sur chaque poste un script à lui (Windows Update puis `winget upgrade --all`, Veyon épinglé, GLPI-Agent mis à jour avec ses paramètres), qui demande sa session.
  - **Faisable, d'après ce qui est déjà mesuré** : le service de FaultTracePC tourne sous SYSTEM sur chaque poste, donc avec le droit d'installer, sans session ouverte ; la voie prise en charge par Microsoft sous SYSTEM est le module `Microsoft.WinGet.Client` (la commande `winget` ne l'est pas) ; la PowerShell Gallery répond depuis un poste de l'établissement (mesure du 02/11 ci-dessous).
  - **Limites à dire dès maintenant** : seulement les logiciels installés **pour toute la machine** (un logiciel installé dans le profil d'un utilisateur ne se met pas à jour depuis SYSTEM) ; un logiciel ouvert peut bloquer ou être fermé par son installateur ; GLPI-Agent (paramètres particuliers) et Veyon restent exclus, comme dans le script de l'auteur ; le poste doit être allumé et joindre Internet.
  - **Proposé par Claude, go attendu, par étapes** : (0) **mesure** sur un poste, sous SYSTEM, comme le 02/11 — installer le fournisseur NuGet et le module (adresse du fournisseur non encore mesurée), lister les mises à jour, puis mettre à jour **un seul** logiciel sans enjeu ; (1) le service sait lister ces mises à jour : la section winget apparaît aussi dans le diagnostic à distance ; (2) dans la console, « Mettre à jour les logiciels » sur un poste puis sur une sélection, avec les garde-fous habituels (liste annoncée avant, confirmation, exclusions, journal poste par poste). Le module serait installé par le script de déploiement de la console, pas par le service de lui-même.
  - **Précisé par l'auteur le même jour** (« GLPI-Agent et Veyon exclus : parfait ») : pouvoir mettre à jour **100 % des logiciels** si on le souhaite, **en gardant la portée de chacun** (installé pour tout le poste, ou seulement pour un utilisateur) ; **choisir** ce qu'on met à jour, logiciel par logiciel ; ou, à l'inverse, tenir une **liste d'exclusions** (Veyon par exemple). Rien de décidé sur le calendrier.
  - **Ce que cela implique, noté par Claude** : un logiciel installé **pour un seul utilisateur** ne peut pas être mis à jour depuis SYSTEM ; il faut agir **dans la session de cet utilisateur** — ce qui est possible sans droits d'administrateur (ces logiciels s'installent dans son profil), mais seulement **quand il est connecté**. Les logiciels « tout le poste » se mettent à jour à toute heure, session ouverte ou non. GLPI-Agent pourrait être inclus plus tard avec ses paramètres propres (comme dans le script de l'auteur) plutôt qu'exclu. À mesurer à l'étape 0.
  - **Go pour l'étape 0 le 20/12/2026** (« dans l'ordre proposé » : étape 0, puis point 136). Choix de Claude, signalé à l'auteur : l'étape 0 est **coupée en deux**. **0a** installe, s'ils manquent, le fournisseur NuGet et le module, puis **liste** les mises à jour sous SYSTEM, sans rien mettre à jour. **0b**, après lecture du résultat, met à jour **un seul** logiciel choisi par l'auteur. 0a se fait sur le **poste de l'auteur** : la liste vue depuis sa session y est déjà connue (rapport du même jour), ce qui permet de comparer. Reste à mesurer sur un poste du parc : le téléchargement du fournisseur NuGet depuis le réseau de l'établissement.
    - **Comment** : script `_to_delete\Essai-WinGet-Systeme-Etape0.ps1` (hors dépôt), lancé par une tâche planifiée temporaire au nom de SYSTEM, sans déclencheur ; résultat dans `_to_delete\etape0_resultat.txt` et `_to_delete\etape0_paquets.csv`. Windows PowerShell 5.1 seulement, puisque c'est ce qu'ont les postes. Si la liste échoue, le script réessaie une fois dans un processus PowerShell en mode « MTA » : piste citée par un utilisateur qui travaille sous SYSTEM dans le ticket winget-cli n° 4798, **non confirmée** par Microsoft. `Repair-WinGetPackageManager`, que la page de dépannage de Microsoft donne dans sa procédure, **n'est pas lancé** : il installe ou remplace winget lui-même, ce qui dépasse une mesure.
    - **Sources relues le 20/12/2026** : page « Troubleshooting » de WinGet (Microsoft Learn, mise à jour du 19/07/2026) : la ligne de commande n'est pas prise en charge sous SYSTEM ; le module l'est « pour les applications installées pour toute la machine » ; la page ne dit rien de la version de PowerShell nécessaire. Page « Bootstrap the NuGet components for Windows PowerShell 5.1 » (Microsoft Learn, 27/01/2026) : fournisseur NuGet **2.8.5.201 au minimum** ; aucune adresse de téléchargement donnée. Un article de PatchMyPC (juin, mis à jour en septembre 2025) montre que ce fournisseur se télécharge depuis `onegetcdn.azureedge.net` et que ce site a eu des certificats expirés : si l'installation du fournisseur échoue, c'est la première piste.
  - **Constaté le 20/12/2026 en comparant deux mesures du poste de l'auteur faites le même jour** : le rapport de FaultTracePC (case winget cochée : 17 mises à jour, 11 « tout le poste », 8 « ce compte », Teams et Outlook dans les deux) et un `winget list` lancé dans sa session.
    - **GLPI-Agent 1.21 → 1.22** figure dans `winget list` mais **pas dans le rapport**. Deux explications possibles, **non vérifiées**. (1) Une **épingle** : `winget upgrade` laisse de côté les paquets épinglés, et le script de l'auteur épingle déjà Veyon. (2) Une **étendue indéterminée** : un paquet dont winget ne sait pas s'il est installé « pour la machine » ou « pour l'utilisateur » échapperait aux deux interrogations filtrées (`--scope machine`, `--scope user`) que fait FaultTracePC depuis la 1.10.0. Si c'est (2), la liste du rapport peut être **incomplète sans le dire** : à trancher avant l'étape 1. Mesures proposées : `winget pin list`, puis `winget upgrade --id GLPI-Project.GLPI-Agent --exact` sans `--scope`.
    - **Notepad++** : `winget list` montre deux installations (8.8.5, et 8.9.9.1 « 64-bit x64 ») et aucune mise à jour ; le rapport donne 8.8.5 → 8.9.9.1 pour « ce compte ». Cohérent si la 8.8.5 est installée pour ce compte et la 8.9.9.1 pour le poste ; la liste sans filtre ne signale pas que l'ancienne a une mise à jour, comme le 26/10.
    - Deux logiciels de version « Unknown » (EaseUS MobiMover, WinX DVD Ripper Platinum) ont une version disponible dans `winget list` ; le rapport ne les liste pas, puisque FaultTracePC ne passe pas `--include-unknown` (choix du lot 1b).
  - **Suite du 20/12/2026, premier lancement de l'étape 0a** : la tâche planifiée a été créée, puis démarrée, mais elle est restée **« Queued »** (en file d'attente) et **aucun fichier de résultat** n'a été écrit. Cause probable, **non vérifiée** : une tâche créée par `Register-ScheduledTask` sans réglages ne démarre pas quand le portable est **sur batterie** (réglage par défaut du Planificateur de tâches). Relance demandée avec `New-ScheduledTaskSettingsSet -AllowStartIfOnBatteries -DontStopIfGoingOnBatteries`, puis lecture de `Get-ScheduledTaskInfo` (heure du dernier lancement, code de retour). La suppression de la tâche a échoué : un point tapé après `-Confirm:$false.` a été lu par PowerShell comme un argument de plus (le dossier de tâches « . »), d'où « aucun objet trouvé » ; la tâche existe donc toujours.
  - **GLPI-Agent absent du rapport : explication (1) confirmée le même jour.** `winget pin list` sur le poste de l'auteur : **GLPI-Agent et Veyon sont épinglés**, type « Pinning ». `winget upgrade` laisse les paquets épinglés de côté : le rapport n'était donc pas faux, mais **il n'en dit rien**. Voir le point 137.
  - **Erreur de Claude, 20/12/2026 — à ne pas refaire.** Pour vérifier l'explication, Claude a donné `winget upgrade --id GLPI-Project.GLPI-Agent --exact` comme une commande de **mesure**. Ce n'en est pas une : avec un identifiant, `winget upgrade` **installe** la mise à jour. GLPI-Agent est passé de 1.21 à 1.22 sur le poste de l'auteur, **sans les paramètres** que son script lui passe d'habitude. L'épingle n'a rien empêché : d'après la page « pin command » de Microsoft (19/07/2026), une épingle « Pinning » exclut le paquet de `winget upgrade --all` mais **autorise** `winget upgrade <paquet>` ; seule une épingle « Blocking » bloque aussi la mise à jour demandée nommément (la même page dit à un endroit que `--force` passe outre, à un autre que non : contradiction non résolue). Ce que dit la documentation de GLPI-Agent : sa configuration est dans le registre (`HKEY_LOCAL_MACHINE\SOFTWARE\GLPI-Agent`) et, à l'installation, les valeurs « de l'installation actuelle » passent avant les valeurs par défaut — ce qui laisse penser qu'une mise à jour sans paramètres garde la configuration, **sans que la page le dise en toutes lettres**. Vérification demandée à l'auteur : la clé de registre et le service. **Règles tirées** : (a) pour une mesure, `winget upgrade` **sans** identifiant ni `--all` seulement (il liste) ; `winget list --id …` pour un logiciel précis ; (b) pour FaultTracePC, une épingle « Pinning » ne protège **pas** un logiciel d'une mise à jour demandée nommément : la liste d'exclusions de l'étape 2 devra être appliquée par FaultTracePC lui-même, **y compris** quand on choisit « tout mettre à jour ». (c) Cet incident est aussi une mesure : si la configuration de GLPI-Agent a survécu, GLPI-Agent pourrait un jour être mis à jour comme les autres.
  - **Configuration de GLPI-Agent après la mise à jour involontaire, vérifiée par l'auteur le 20/12/2026** : la clé `HKEY_LOCAL_MACHINE\SOFTWARE\GLPI-Agent` contient toujours l'adresse du serveur et les autres réglages, et le service « GLPI Agent » tourne. Une mise à jour par le MSI **sans paramètres** a donc gardé la configuration sur ce poste. Limite : aucune copie de la clé n'avait été prise avant ; on sait que la configuration est là, pas qu'elle est identique en tout point. L'auteur gère son poste lui-même et signale l'incident pour la suite.
  - **Exigence de l'auteur, 20/12/2026** : FaultTracePC doit respecter la liste d'exclusions **même quand on choisit « tout mettre à jour »** — celui qui gère un poste peut vouloir garder une ancienne version pour des raisons qui le regardent.
  - **Résultat de l'étape 0a, 20/12/2026, 15:18** (deuxième lancement, réglage « batterie » ajouté : la tâche a bien démarré ; cause du premier blocage donc très probablement la batterie, non démontrée) :
    - compte `AUTORITE NT\Système`, Windows PowerShell 5.1.26100, Windows build 26300 ; WinHTTP en accès direct ; `winget.exe` introuvable (attendu) ;
    - fournisseur NuGet **2.8.5.208** et module `Microsoft.WinGet.Client` **1.29.280** **déjà présents** sur ce poste (installés avant ce jour) : le script n'a rien installé. Ce poste n'est donc pas représentatif du parc, où les deux manquaient le 02/11 ;
    - le module **se charge**, mais `Get-WinGetVersion`, `Get-WinGetSource` et `Get-WinGetPackage` échouent tous avec **« This cmdlet is not supported in Windows PowerShell. »** (exception `WindowsPowerShellNotSupported`). **Sous SYSTEM, le module ne fonctionne pas dans Windows PowerShell 5.1.**
    - Ce que disent les sources, relues le même jour : la page « Troubleshooting » de Microsoft dit que le module peut servir sous SYSTEM, **sans préciser** qu'il faut PowerShell 7 ; dans le ticket winget-cli n° 3183, un responsable du projet chez Microsoft écrit que le module « a besoin de PowerShell 7 » ; dans le ticket n° 5991 (« PowerShell module not working in system context »), un autre responsable écrit que le module « est pris en charge » sous SYSTEM (session 0), et un utilisateur y signale exactement la même erreur sous 5.1 lancé par psexec. **La mesure tranche pour ce poste** : sous SYSTEM, il faut **PowerShell 7**. Le lancement en mode « MTA » n'y change rien d'après un utilisateur du ticket n° 3183.
    - **Défaut du script d'essai** : après les échecs, l'essai en mode MTA a arrêté le script (code de retour 1 de la tâche) — sous Windows PowerShell 5.1, avec `$ErrorActionPreference = 'Stop'`, la moindre ligne écrite par un programme sur sa sortie d'erreur (`2>&1`) devient une erreur bloquante. Sans conséquence ici : l'erreur précédente suffit à conclure.
    - **Deux voies pour la suite, décision de l'auteur attendue** : (A) installer **PowerShell 7** sur les postes (paquet MSI de Microsoft, pour toute la machine) avec le module, et faire appeler `pwsh.exe` par le service ; (B) faire appeler par FaultTracePC lui-même, sans PowerShell, l'interface de programmation de winget que le module utilise sous PowerShell 7 — plus propre, mais plus long à écrire et à vérifier. La troisième voie, `winget.exe` par son chemin complet sous SYSTEM, reste écartée (non prise en charge par Microsoft). Proposition de Claude : mesurer (A) d'abord sur le poste de l'auteur, garder (B) pour plus tard.
  - **Question de l'auteur, 20/12/2026 : la voie A peut-elle passer par FaultTracePC (mode parc), ou faut-il une GPO ?** Réponse de Claude, à valider : **par la console de FaultTracePC**, sans GPO. La console déploie déjà son propre MSI de cette façon (`scripts/Deployer-FaultTracePC.ps1` : copie du paquet par le partage administratif, puis `msiexec` lancé à distance par WinRM, résultat poste par poste, reprise des seuls postes en échec) ; le MSI de PowerShell 7 se déploie de la même manière. Le module `Microsoft.WinGet.Client` peut être **copié** depuis le partage (dossier préparé une fois par `Save-Module` sur le poste d'administration) plutôt que téléchargé par chaque poste : cela évite de dépendre de la PowerShell Gallery derrière le filtrage. Une GPO d'installation de logiciel marcherait aussi, mais seulement au démarrage d'un poste branché sur le réseau du domaine — la limite qui a fait retirer WSUS pour les portables — et sans compte rendu dans la console. Faits relus sur la page Microsoft « Install PowerShell 7 on Windows » (mise à jour du 21/09/2026, version stable 7.6.6) : le MSI est recommandé pour les déploiements en entreprise ; PowerShell 7 s'installe **à côté** de Windows PowerShell 5.1 sans le remplacer, dans `C:\Program Files\PowerShell\7` ; les options `USE_MU=1` et `ENABLE_MU=1` (valeurs par défaut) le font mettre à jour par Microsoft Update — donc par Windows Update, que le parc utilise depuis le retrait de WSUS. Rien de décidé : c'est un ajout à la console, go de l'auteur nécessaire, après la mesure de la voie A sur son poste.
  - **Décidé par l'auteur le même jour** : si c'est possible, le déploiement de PowerShell 7 et du module par la console sera une **option** : seuls ceux qui veulent mettre à jour les logiciels à distance l'installent. Les autres postes restent tels quels. Prochaine étape : mesurer la voie A sur le poste de l'auteur (installer PowerShell 7, relancer l'essai sous SYSTEM avec `pwsh.exe`), sur son go.
  - **Go de l'auteur le 20/12/2026** : « go mesure A », et go pour l'option de déploiement par la console **après** la mesure. Mesure préparée : (1) l'auteur installe PowerShell 7 sur son poste par `winget install --id Microsoft.PowerShell --exact --scope machine --source winget` — une **installation**, annoncée comme telle ; (2) script `_to_delete\Essai-WinGet-Systeme-VoieA.ps1` (hors dépôt), lancé par `pwsh.exe -NonInteractive` dans une tâche planifiée temporaire au nom de SYSTEM (réglage batterie compris). Il **liste** seulement : version de winget, sources, logiciels vus et leurs mises à jour, plus deux témoins (GLPI-Agent, Veyon) ; il lit la dernière version du module publiée sur la PowerShell Gallery sans l'installer. Il **n'installe rien**, pas même le module : celui déjà présent (1.29.280, dans le dossier des modules de Windows PowerShell, que PowerShell 7 lit aussi) est utilisé. `-NonInteractive` : une question posée par PowerShell sous SYSTEM, où personne ne peut répondre, devient une erreur au lieu de bloquer la tâche. Le script de l'étape 0a garde son défaut (essai « MTA ») : celui-ci n'a plus cet essai.
  - **Mesure A, 20/12/2026 — première tentative échouée, et un changement chez Microsoft.** `winget install --id Microsoft.PowerShell --exact --scope machine --source winget` a trouvé **PowerShell 7.7.1** et téléchargé un paquet **MSIX** (`PowerShell-7.7.1.msixbundle`, empreinte vérifiée), puis l'installation a échoué à 92 % : code `0x80070005`, « Accès refusé ». `pwsh.exe` n'existe pas dans `C:\Program Files\PowerShell\7`. Ce que disent les sources relues le même jour :
    - billet de l'équipe PowerShell du 10/04/2026 (« PowerShell MSI deprecation ») : **plus de paquet MSI à partir de la 7.7** ; la 7.6 garde le sien ; et, en toutes lettres, le MSIX **ne prend pas en charge** « l'exécution par des services du système » (comme le Planificateur de tâches) ;
    - billet d'annonce de la 7.7 (10/11/2026) : la 7.7 est une version **à support court** (STS) ; dans les commentaires, l'auteur du billet (Microsoft) répond que l'installation pour tous les utilisateurs et pour les comptes de service n'est **pas encore** prise en charge par le MSIX (ticket PowerShell n° 27565), et que **le MSI de la 7.6 est la solution d'ici là** ;
    - page « PowerShell Support Lifecycle » (13/08/2026) : **7.6 (LTS), fin du support le 14/11/2028** ;
    - un fil du forum ElevenForum du 08/12/2026 annonce la 7.6.11 **avec** un MSI 64 bits. Adresse exacte et empreinte du MSI : **non confirmées** par Claude (la page de la version sur GitHub n'a pas pu être lue) ; la commande donnée à l'auteur les lit dans l'interface de GitHub et vérifie la signature de Microsoft avant installation.
    - **Conséquence pour la voie A** : elle ne peut reposer que sur le **MSI de la 7.6 LTS**, donc jusqu'au 14/11/2028 au plus, sauf si Microsoft règle le cas SYSTEM pour le MSIX d'ici là. Une archive ZIP de PowerShell 7 resterait possible, mais sans mise à jour par Windows Update. **La voie B** (FaultTracePC appelle lui-même l'interface de winget, sans PowerShell) devient la solution durable. La mesure A garde tout son intérêt : si le module fonctionne sous SYSTEM avec PowerShell 7, c'est que l'interface de winget que la voie B utiliserait fonctionne sous SYSTEM. Le go donné pour « l'option de déploiement de PowerShell 7 par la console » est donc **à redemander** à l'auteur après la mesure, avec ce changement sur la table.
    - Deuxième tentative demandée : télécharger le MSI de la 7.6.11 depuis GitHub, vérifier sa signature, l'installer avec `msiexec` (`USE_MU=1 ENABLE_MU=1 ADD_PATH=1`), puis relancer l'essai sous SYSTEM.
  - **Mesure A réussie, 20/12/2026, 15:44** (deuxième tentative). PowerShell **7.6.11** installé sur le poste de l'auteur par le MSI de GitHub : taille 118 083 584 octets, empreinte SHA-256 `630c66f5…ab9db87` identique à celle affichée par GitHub, signature valide de Microsoft Corporation ; `msiexec` code 0. Puis la tâche planifiée SYSTEM a lancé `Essai-WinGet-Systeme-VoieA.ps1` avec `pwsh.exe` : code de retour 0. Résultat :
    - compte `AUTORITE NT\Système`, PowerShell 7.6.11 (Core) ; le module 1.29.280 installé pour Windows PowerShell est **trouvé et chargé** par PowerShell 7 (son dossier fait partie des chemins de modules de PowerShell 7) ; dernière version publiée sur la Gallery : 1.30.320 ;
    - `Get-WinGetVersion`, `Get-WinGetSource` (sources msstore, winget, winget-font) et `Get-WinGetPackage` **fonctionnent** sous SYSTEM : **71 logiciels vus en 2,6 s, 11 avec une mise à jour**. **Le module fonctionne sous SYSTEM avec PowerShell 7** — ce qui montre aussi que l'interface de winget sur laquelle reposerait la voie B fonctionne sous SYSTEM.
    - **Comparaison avec la recherche « tout le poste » faite dans la session de l'auteur le même jour (11 mises à jour)** — 7 en commun : TeamViewer, VirtualBox, GitHub CLI, K-Lite, Wireshark, Build Tools, MobaXterm.
      - **Vus seulement sous SYSTEM** : deux composants de Microsoft (`Microsoft.VCLibs.14` 14.0.30704.0 → 14.0.33519.0, `Microsoft.WindowsAppRuntime.1.7` 1.7.8 → 1.7.9), et **deux logiciels de version « Unknown »** (EaseUS MobiMover, WinX DVD Ripper) que le module compte comme ayant une mise à jour, alors que la ligne de commande les met de côté sans `--include-unknown`. À traiter dans l'étape 1 : une version inconnue ne permet pas de dire qu'une mise à jour est nécessaire.
      - **Vus dans la session mais pas sous SYSTEM** : Teams et Outlook (installés par paquet MSIX, enregistré par utilisateur : attendu) ; et **Firefox** et **Wondershare Recoverit**, pourtant installés pour tout le poste. Sous SYSTEM, ils apparaissent avec un identifiant brut (`ARP\Machine\…`), **non reliés** au catalogue winget, donc sans mise à jour signalée. Hypothèse, **non vérifiée** : dans la session, winget les relie au catalogue grâce à ce qu'il a retenu lui-même (pour ce compte) quand il les a installés ou mis à jour ; SYSTEM n'a pas cette mémoire et ne les reconnaît pas. Conséquence si elle se confirme : **sous SYSTEM, une partie des logiciels « tout le poste » ne sera pas mise à jour**, et le rapport devra le dire plutôt que de les déclarer à jour.
      - Témoins : GLPI-Agent 1.22 et Veyon 4.11.7.0 vus, sans mise à jour disponible — le comportement des épingles sous SYSTEM n'a donc **pas pu être observé** cette fois.
  - **Étape 0b préparée le même jour** : `_to_delete\Essai-WinGet-Systeme-Etape0b.ps1` met à jour **un seul** logiciel, GitHub CLI (`GitHub.cli`, 2.106.1 → 2.108.0, installé pour tout le poste, sans enjeu, petit MSI), sous SYSTEM avec `pwsh.exe` : `Update-WinGetPackage -Id GitHub.cli -MatchOption Equals -Mode Silent -Scope SystemOrUnknown`, rien d'autre ; il s'arrête sans rien faire s'il ne trouve pas exactement un logiciel avec cet identifiant ; il note l'état avant et après et tout ce que rend la commande. Lancement soumis à la confirmation de l'auteur (choix du logiciel compris).
  - **Étape 0b réussie, 20/12/2026, 15:55** (lancée par l'auteur avec GitHub CLI) : sous SYSTEM, avec PowerShell 7.6.11 et le module 1.29.280, `Update-WinGetPackage` a mis à jour GitHub CLI de **2.106.1 à 2.108.0** en **8 s** : `Status` Ok, `InstallerErrorCode` 0, `RebootRequired` False ; après coup, plus de mise à jour signalée. Le logiciel reste installé pour tout le poste, comme avant : rien n'a été installé pour d'autres comptes. **L'étape 0 est terminée : lister et mettre à jour un logiciel « tout le poste » sous SYSTEM, sans session ouverte, fonctionne** (avec PowerShell 7.6 et le module).
  - **Dit par l'auteur le même jour, à retenir pour l'étape 2** :
    - Firefox se met à jour tout seul dans ses dernières versions : pas grave si winget ne le reconnaît pas sous SYSTEM ; Wondershare est un logiciel spécialisé, plus courant sur un PC personnel dont l'utilisateur sait ce qu'il fait que sur un parc ;
    - la mise à jour des logiciels est une **option**, pas une obligation ;
    - FaultTracePC devra **dire clairement** qu'il ne met à jour **que ce qu'il voit** et qu'il est possible de mettre à jour, **pas 100 % des logiciels**, et qu'un **contrôle manuel** reste nécessaire pour qui veut vraiment tout mettre à jour ;
    - GitHub CLI s'adresse à des gens qui s'y connaissent : pas sûr qu'il soit utile sur tous les profils — il n'a servi ici que de logiciel d'essai, déjà présent sur son poste.
  - **Prochaines étapes** : point 136 (go donné le 20/12 dans l'ordre proposé), point 137 (défaut constaté), puis l'étape 1 (le service liste les mises à jour). Question posée à l'auteur avant l'étape 1 : voie A (PowerShell 7.6 déployé en option par la console, valable jusqu'au 14/11/2028) ou voie B (FaultTracePC appelle lui-même winget, sans PowerShell).
- **Décision de l'auteur, 20/12/2026** : « je vais suivre ton avis sur B » — l'étape 1 se fera par la **voie B** (FaultTracePC appelle lui-même l'interface de programmation de winget, sans PowerShell). **Go pour l'étape 1 le même jour**, après la fin des points 136 et 137.
- **Ce que disent les sources, relues le 20/12/2026 pour la voie B** :
  - le module PowerShell de Microsoft crée ses objets winget de deux façons (fichier `ManagementDeploymentFactory.cs` du dépôt winget-cli) : **dans le processus** (« in-proc »), par un simple `new T()` — avec ce commentaire : « ne fonctionne pas sous Windows PowerShell […] il faut quelque chose qui charge Microsoft.Management.Deployment.dll pour .NET Framework, comme CsWinRT le fait pour .NET Core » — ou **hors processus**, par une activation manuelle du serveur COM de winget quand le compte est administrateur. La condition exacte du choix (`UsesInProcWinget`) est dans un autre fichier, **non lu** ;
  - ticket winget-cli n° 5991 : sous SYSTEM, le module « n'a pas besoin du paquet MSIX » ; ticket n° 3409 : les commandes de gestion des paquets marchent sous SYSTEM, pas celles qui ne passent pas par l'interface COM (`Get-WinGetVersion`…) — or la mesure A du 20/12 a vu `Get-WinGetVersion` fonctionner sous SYSTEM avec la 1.29.280 : le ticket est plus ancien ;
  - ticket n° 5752, réponse d'un responsable du projet : sous SYSTEM, les installations « pour toute la machine » fonctionnent ; celles d'un utilisateur, non (pas d'emprunt d'identité dans winget) — ce que la mesure A a montré ;
  - paquets NuGet de Microsoft : `Microsoft.WindowsPackageManager.InProcCom` (« binaires COM in-proc », licence MIT, **paquet de 96 Mo** toutes architectures confondues, version 1.30.320 du 07/12/2026) et `Microsoft.WindowsPackageManager.ComInterop` (projection pour .NET 8, dernière version en **préversion**, 1.30.100-preview) ;
  - l'interface (fichier `PackageManager.idl`) : catalogue composite (`CreateCompositePackageCatalog`, recherche `LocalCatalogs`), `FindPackages`, et pour chaque logiciel `Id`, `Name`, `InstalledVersion`, `IsUpdateAvailable`, `DefaultInstallVersion` ; l'étendue installée se lit par `GetMetadata(InstalledScope)`.
- **Plan de l'étape 1, proposé par Claude** (petits lots, mesure d'abord) :
  - **1-M1** : regarder de quoi le module installé sur le poste de l'auteur (1.29.280, qui fonctionne sous SYSTEM avec PowerShell 7) a besoin pour travailler « dans le processus » : liste de ses fichiers, versions de .NET visées, bibliothèques natives par architecture et leur taille. Copie du dossier du module dans `_to_delete` (hors dépôt), lecture seule.
  - **1-M2** : un petit programme d'essai, hors du logiciel, construit sur le poste de l'auteur et lancé sous SYSTEM par une tâche planifiée temporaire : lister les logiciels et leurs mises à jour par l'interface de winget, sans PowerShell. Rien installé.
  - **1-a et suivants**, seulement si 1-M2 réussit : le service de FaultTracePC liste les mises à jour sous SYSTEM ; la section winget du diagnostic à distance cesse de dire « non vérifié ».
  - **À trancher avec l'auteur après 1-M1** : le poids ajouté au MSI (aujourd'hui environ 63 Mo) par les bibliothèques de winget pour x64.
- **1-M1 fait le 20/12/2026** — le dossier du module 1.29.280 copié par l'auteur dans `_to_delete\module-winget-1.29.280` (hors dépôt), examiné par Claude :
  - 54 Mo en tout, dont deux versions complètes (Windows PowerShell `net48` et PowerShell 7 `net8.0-windows10.0.26100.0`), chacune avec les bibliothèques natives pour arm64, x64 et x86 ;
  - **pour x64, trois bibliothèques natives**, toutes en version 1.29.280 : `WindowsPackageManager.dll` (**7,6 Mo** — winget lui-même), `Microsoft.Management.Deployment.dll` (53 Ko — exporte `DllGetActivationFactory` : c'est la fabrique qui permet de créer les objets winget **dans le processus**, sans enregistrement) et `winrtact.dll` (147 Ko — exporte `WinGetServerManualActivation_CreateInstance` : l'activation **hors processus**, inutile sous SYSTEM). `WindowsPackageManager.dll` n'importe que des bibliothèques de Windows (C runtime universel compris) : rien d'autre à installer ;
  - la partie .NET du module pour PowerShell 7 (`Microsoft.WinGet.Client.Engine.dll`, 2,8 Mo) **embarque** la projection C# de l'interface de winget (espace de noms `ABI.Microsoft.Management.Deployment`, 250 types) : c'est ce qui lui permet d'écrire `new PackageManager()` ;
  - **ordre de grandeur pour FaultTracePC** : environ **7,7 Mo** de bibliothèques natives pour x64, plus la projection et ce qu'elle tire de .NET — à mesurer à l'étape 1-M2 (taille du dossier du programme d'essai). Compressé dans le MSI, moins : à mesurer aussi.
- **1-M2 préparé le 20/12/2026** : programme d'essai `_to_delete\EssaiWingetCom` (hors dépôt ; `EssaiWingetCom.csproj` et `Program.cs`), cible `net10.0-windows10.0.26100.0`, x64. Projection : paquet NuGet de Microsoft `Microsoft.WindowsPackageManager.ComInterop` **1.29.280** (même version que les bibliothèques natives copiées du module). Il crée `PackageManager` par `new` (création dans le processus), réunit les catalogues en un catalogue composite (recherche `LocalCatalogs`), liste les logiciels, et écrit pour chacun : nom, identifiant, version installée, version disponible, mise à jour oui/non, étendue (`InstalledScope`), catalogue. **Lecture seule.** Résultat dans `etape1_resultat_session.txt` ou `etape1_resultat_systeme.txt` selon le compte (les deux essais ne s'écrasent pas), plus la taille du dossier du programme. Construit sur le poste de l'auteur (Claude n'a pas accès à NuGet) : il n'a donc **jamais été compilé** avant le premier essai.
- **1-M2, premiers essais du 20/12/2026** :
  - **première construction** : erreur `NETSDK1152` — le paquet `ComInterop` apporte lui-même un fichier `Microsoft.Management.Deployment.dll` (dossier `bin\win-x64\native\static`), et le programme copiait aussi celui du module. Copie du module retirée. **Erreur de Claude au passage** : il a annoncé à l'auteur que les deux fichiers étaient identiques ; la comparaison portait en fait sur la copie du module déposée par la première construction, pas sur le fichier du paquet ;
  - **deuxième construction réussie, essais** : dans la session de l'auteur, `PackageManagerSettings` → « classe non enregistrée » (`0x80040154`), puis `new PackageManager()` → `0x800706BA` (« serveur RPC indisponible ») après **31 secondes** ; sous SYSTEM, `PackageManagerSettings` → même « classe non enregistrée », puis **arrêt brutal du programme** (code de la tâche `0xC0000409`, arrêt d'urgence du processus) ;
  - **cause trouvée par Claude** (lecture du fichier publié) : le `Microsoft.Management.Deployment.dll` du paquet `ComInterop` (127 800 octets) est la variante **hors processus** — son nom d'origine, dans ses propriétés, est « Microsoft.Management.Deployment.OutOfProc.dll », et il contacte le serveur de winget par le canal `\pipe\WinGetServerManualActivation_`. Sous SYSTEM, ce serveur n'existe pas ; dans la session, il n'a pas répondu. La variante **dans le processus**, celle du module (53 600 octets), importe `WindowsPackageManager.dll` et ne contacte aucun serveur ;
  - **correction** : le programme d'essai remplace, après la construction et la publication, le fichier du paquet par celui du module (deux cibles MSBuild dans `EssaiWingetCom.csproj`). À retenir pour FaultTracePC : **le paquet `ComInterop` seul ne suffit pas** sous SYSTEM ; il faudra la fabrique « dans le processus » (module, ou paquet `InProcCom`) ;
  - **poids mesuré du dossier publié** : environ 34 Mo, dont `Microsoft.Windows.SDK.NET.dll` **26 Mo** (projection de toute l'interface de Windows, tirée par la cible `net10.0-windows10.0.26100.0`), `WindowsPackageManager.dll` 7,6 Mo, `WinRT.Runtime.dll` 0,5 Mo, la projection de winget 0,3 Mo. Les 26 Mo sont à éviter pour FaultTracePC (le module de Microsoft, lui, embarque seulement ce qu'il utilise).
- **1-M2 réussi le 20/12/2026, 17:07** (troisième construction : fabrique « dans le processus » du module en place, 53 600 octets vérifiés par l'auteur) :
  - **sous SYSTEM** (tâche planifiée, code 0) : `PackageManager` créé en 0,1 s, **sans PowerShell** ; catalogues msstore, winget, winget-font ; connexion « Ok » en 1,6 s ; **71 logiciels vus en 0,7 s, 9 avec une mise à jour**, tout compris en **3,2 s**. L'étendue installée se lit (`InstalledScope` : « System » pour les logiciels de tout le poste). Mêmes résultats que le module sous PowerShell 7 l'après-midi (TeamViewer, VirtualBox, K-Lite, Wireshark, Build Tools, MobaXterm, Windows App Runtime 1.7, et les deux versions « Unknown » d'EaseUS et WinX DVD) ; GitHub CLI n'y est plus, mis à jour à l'étape 0b. **La voie B fonctionne.**
  - **dans la session de l'auteur** : 168 logiciels, 10 avec une mise à jour, dont Python 3.14 et Ollama (« User »). Teams et Outlook (paquets MSIX) y apparaissent avec une version plus récente mais **sans** « mise à jour disponible », et Firefox, Wondershare ou WinSCP restent **non reliés** au catalogue, comme sous SYSTEM : l'interface de winget ne voit pas tout ce que voit la ligne de commande dans la même session. Sans conséquence pour le service (SYSTEM) ; à garder en tête si on l'utilisait un jour dans la session.
  - **poids** : dossier du programme **33,4 Mo**, dont 26 Mo pour `Microsoft.Windows.SDK.NET.dll` — inacceptable tel quel pour le MSI.
- **Étape suivante proposée, 1-M3** : même programme, mais avec une projection **embarquée** (paquet `Microsoft.Windows.CsWinRT`, mode « embedded ») qui ne garde que l'interface de winget et les quelques types de Windows qu'elle utilise — comme le fait le module de Microsoft — pour se passer des 26 Mo ; mesurer la taille obtenue, puis seulement après, décider avec l'auteur et passer au lot 1-a dans FaultTracePC.
- **Go de l'auteur pour 1-M3 le 20/12/2026. Préparé le même jour** : `_to_delete\EssaiWingetCom2` (hors dépôt), même `Program.cs` que 1-M2 (résultats dans `etape1m3_resultat_<compte>.txt`), cible `net10.0-windows` **sans** numéro de version de Windows, paquet `Microsoft.Windows.CsWinRT` 2.3.1 en mode « embedded » (`CsWinRTEmbedded`), projection limitée à `Microsoft.Management.Deployment`, `Windows.Foundation` et `Windows.System.ProcessorArchitecture` (`CsWinRTIncludes`), métadonnées de winget prises du `.winmd` du module, métadonnées de Windows prises du kit de développement 10.0.26100 du poste ; plus de paquet `ComInterop` ; les deux bibliothèques natives « dans le processus » du module. Sources : documentation de C#/WinRT (`docs/embedded.md`, `nuget/readme.md`), qui ne donne **aucun** exemple de ce cas précis (un `.winmd` tiers en mode embarqué) : réglages déduits, premier essai susceptible d'échouer à la construction.
- **1-M3, première construction (20/12/2026) : 22 erreurs**, 4 661 avertissements. Les types de Windows retenus ne suffisaient pas : `Windows.Foundation.Diagnostics` utilise `Windows.Storage`, et l'interface de winget elle-même utilise `Windows.Security.Cryptography.Certificates.Certificate` (pour la validation de connexion à un catalogue). **Correction** : la liste des types de Windows à projeter est désormais **exactement** celle que le module de Microsoft 1.29.280 a embarquée — 740 types relevés par Claude dans `Microsoft.WinGet.Client.Engine.dll` (Windows.Foundation, Windows.Storage, Windows.Networking et Networking.Connectivity, Windows.Security.Cryptography.Certificates, Windows.System.User…, Windows.Devices.Geolocation…), fichier `_to_delete\EssaiWingetCom2\inclusions-windows.txt`, lu par le projet. Les avertissements CS0436 (types en double avec `WinRT.Runtime` 2.3.1) sont sans effet : le compilateur garde les types embarqués.
- **1-M3, deuxième construction (20/12/2026) : 310 erreurs** — erreur de Claude dans le projet : la liste des 740 types était lue par une fonction de propriété MSBuild (`ReadAllText`), et ses points-virgules n'ont pas servi de séparateurs ; le générateur a reçu un seul `-include` géant (vu dans `cswinrt.rsp`, sur le poste) et n'a projeté presque aucun type de Windows. **Correction** : la liste est écrite en clair dans `_to_delete\EssaiWingetCom2\inclusions-windows.props`, importé par le projet (`inclusions-windows.txt` n'est plus utilisé).
- **1-M3, troisième et quatrième constructions (20/12/2026)** : une erreur `CS0101` (`Windows.Foundation.PropertyType` défini deux fois : la liste relevée dans le module contenait aussi des types que C#/WinRT embarque de lui-même ; retiré de la liste), puis des dizaines d'erreurs `CS0121` (appels ambigus : en plus des sources embarquées, le paquet `Microsoft.Windows.CsWinRT` ajoutait sa bibliothèque `WinRT.Runtime.dll` toute faite ; corrigé par `ExcludeAssets="compile;runtime"` sur la référence au paquet : on n'en garde que le générateur). Les avertissements CS0436 et CS8305 (plusieurs milliers, sans effet) sont masqués dans le projet d'essai : ils cachaient la vraie erreur.
- **1-M3 réussi le 20/12/2026, 17:31** (cinquième construction, sans erreur) — mêmes résultats que 1-M2 :
  - **sous SYSTEM** (code 0) : 71 logiciels, **9 mises à jour**, les mêmes qu'en 1-M2, en **3,2 s** ;
  - **dans la session** : 168 logiciels, 10 mises à jour, en 2,3 s ;
  - **poids du dossier : 11,3 Mo au lieu de 33,4 Mo** — `WindowsPackageManager.dll` 7,6 Mo, le programme avec sa projection embarquée 2,5 Mo, `Microsoft.Management.Deployment.dll` 53 Ko, le reste (fichier de débogage `.pdb` 1,6 Mo, lanceur) ne partirait pas tel quel dans FaultTracePC. Plus de `Microsoft.Windows.SDK.NET.dll` ni de `WinRT.Runtime.dll`. **Ordre de grandeur ajouté à FaultTracePC : environ 10 Mo non compressés** ; ce que cela donne une fois compressé dans le MSI n'est pas mesuré.
- **À trancher avec l'auteur avant le lot 1-a** : accepter ces quelque 10 Mo. Points à régler ensuite dans le logiciel, relevés par Claude : (1) d'où viennent les bibliothèques natives dans la construction et la CI — pas du dossier du module sur un poste, mais du paquet NuGet de Microsoft `Microsoft.WindowsPackageManager.InProcCom` (licence MIT), dont l'organisation interne reste à vérifier ; (2) la CI doit pouvoir lire les métadonnées de Windows 10.0.26100 (kit de développement Windows présent sur la machine de construction GitHub : à vérifier) ; (3) où placer le code : un petit projet à part plutôt que dans `FaultTracePC.Core`, pour que les 2,5 Mo de projection ne touchent que ce qui s'en sert ; (4) la licence et les mentions de Microsoft à reprendre dans les notices du logiciel.
- **Décision de l'auteur, 20/12/2026** : les quelque 10 Mo sont **acceptés**. L'intégration dans FaultTracePC peut se préparer (go de l'étape 1, donné le même jour, valable pour les lots qui suivent une mesure réussie).
- **Plan d'intégration proposé par Claude, en petits lots** :
  - **1-a0 (mesure)** : télécharger le paquet NuGet officiel `Microsoft.WindowsPackageManager.InProcCom` 1.29.280 sur le poste de l'auteur, dans `_to_delete`, pour en relever l'organisation (où sont les bibliothèques x64, le `.winmd`, les mentions de licence) — la construction et la CI devront y prendre les fichiers, pas dans le module installé sur un poste ;
  - **1-a** : un petit projet à part dans le dépôt (bibliothèque .NET 10 pour Windows, projection embarquée comme 1-M3, bibliothèques natives du paquet), qui sait seulement **lister** les logiciels et leurs mises à jour ; tests sur ce qui peut l'être sans Windows ; la CI dira si sa machine sait générer la projection (kit de développement Windows 10.0.26100) ;
  - **1-b** : le service s'en sert pour le diagnostic à distance — la section winget cesse de dire « non vérifié » sous SYSTEM ; les limites dites par l'auteur (pas 100 % des logiciels, contrôle manuel) écrites dans le rapport ;
  - **1-c** : MSI et archive portable (les deux bibliothèques de Microsoft installées avec le service), mentions de licence de Microsoft, mesure du poids réel du MSI.
  - L'étape 2 (mettre à jour depuis la console, avec la liste d'exclusions) ne commence qu'après.
- **1-a0 fait le 20/12/2026** — paquet `Microsoft.WindowsPackageManager.InProcCom` 1.29.280 téléchargé par l'auteur dans `_to_delete` (101 Mo), lu par Claude : licence MIT (`requireLicenseAcceptance` : vrai), `NOTICE.txt` de 514 Ko (mentions des composants tiers) ; `runtimes\win-x64\native\` : `WindowsPackageManager.dll`, `Microsoft.Management.Deployment.InProc.dll` (la fabrique « dans le processus »), son manifeste d'activation sans enregistrement, le `.winmd`, et des `.pdb` de **135 Mo** (débogage, à ne jamais copier) ; idem pour arm64 et x86 ; `lib\Microsoft.Management.Deployment.winmd`. Les trois fichiers x64 utiles sont **identiques, octet pour octet**, à ceux du module 1.29.280 qui ont servi aux essais (la fabrique y porte seulement un autre nom).
- **Lot 1-a écrit le 20/12/2026** — nouveau projet `src/FaultTracePC.Winget` (bibliothèque `net10.0-windows`), ajouté à `FaultTracePC.slnx` ; **appelé par rien** pour l'instant :
  - `FaultTracePC.Winget.csproj` : projection C#/WinRT embarquée comme à l'essai 1-M3 (`Microsoft.Windows.CsWinRT` 2.3.1, générateur seulement) ; fichiers de winget pris dans le paquet `InProcCom` par `GeneratePathProperty` (rien d'automatique, pour ne jamais embarquer les `.pdb`) ; la fabrique copiée sous le nom `Microsoft.Management.Deployment.dll` (nom cherché par C#/WinRT, nom qui a fonctionné aux essais) ; `.winmd` du paquet ; x64 seulement ;
  - `ProjectionWinget.props` : les 740 types à projeter (winget + Windows), sur une seule ligne comme à l'essai ;
  - `ListeurWinget.cs` : `ListeurWinget.Lister()` rend `ListeWinget` (étape atteinte, détail brut de l'échec, code, logiciels, durée) ; chaque `LogicielWinget` : nom, identifiant, version installée, version disponible, mise à jour oui/non, étendue (`Machine`, `Utilisateur`, `Inconnue`), catalogue, et `VersionInconnue` pour les versions « Unknown ». **Lecture seule** : aucune méthode d'installation appelée. Ne lève pas. Aucun texte destiné au lecteur (le rapport, au lot 1-b, s'en chargera en deux langues).
  - **Vérifié comment** : `ListeurWinget.cs` compilé dans l'environnement de Claude contre la projection **générée sur le poste de l'auteur à l'essai 1-M3** (mêmes métadonnées, octet pour octet) : sans erreur. `TraductionTests` réussis. Le projet complet (générateur C#/WinRT, paquets NuGet) n'a **pas** pu être construit par Claude : construction locale demandée à l'auteur avant le commit, puis la CI. **Non vérifié** : que la machine de construction de GitHub ait le kit de développement Windows 10.0.26100 que le générateur lit (`CsWinRTWindowsMetadata`). Pas de tests automatiques dans ce lot : le seul morceau pur (lecture de l'étendue) sera testé au lot 1-b, quand le projet de tests y fera référence.
  - **Construit sur le poste de l'auteur le 20/12/2026, avant le commit** (`dotnet build src\FaultTracePC.Winget\FaultTracePC.Winget.csproj -c Release`) : **0 erreur**, 776 avertissements (non relevés un par un : à examiner, ils ne doivent pas noyer le journal de la CI). Fichiers produits : `FaultTracePC.Winget.dll` 2 496 000 octets (la projection embarquée), `Microsoft.Management.Deployment.dll` 53 600, `WindowsPackageManager.dll` 7 588 664, plus le `.pdb` du projet (1,6 Mo) ; **aucun** `.pdb` de Microsoft. Conforme à l'essai 1-M3.
  - **CI verte le 20/12/2026** sur le commit du lot 1-a : la machine de construction de GitHub (`windows-latest`) a donc les métadonnées de Windows 10.0.26100 que lit le générateur — le point laissé « non vérifié » est levé. **Prochain lot proposé, 1-b** : regarder les 776 avertissements, puis brancher `ListeurWinget` sur le diagnostic lancé sous SYSTEM (la section winget ne dit plus « non vérifié »), avec les limites dites par l'auteur écrites dans le rapport, et des tests sur ce qui est pur (lecture de l'étendue, passage de `ListeWinget` au bilan du rapport).
- **Go de l'auteur pour le lot 1-b, 21/12/2026.** Découpage proposé par Claude :
  - **1-b0 (mesure)** : relever les 776 avertissements de la construction de `FaultTracePC.Winget` dans un journal (`_to_delete\winget-avertissements.log`), pour savoir lesquels masquer et lesquels corriger ;
  - **1-b1 (Core)** : `FaultTracePC.Core` fait référence à `FaultTracePC.Winget` ; sous SYSTEM, `WingetCollector.Collecter()` passe par `ListeurWinget` au lieu de répondre « non vérifié ». Dans une session, rien ne change : la ligne de commande y voit davantage (logiciels de l'utilisateur, épingles, Firefox relié au catalogue — mesures du 20/12/2026). Passage de `ListeWinget` au `BilanWinget` du rapport par une fonction pure, testée : étendue « tout le poste » lue ; étendue « ce compte » non visible sous SYSTEM ; versions « Unknown » comptées à part comme le fait la ligne de commande sans `--include-unknown` ; épingles non lisibles sous SYSTEM ;
  - **1-b2 (service et console)** : la demande de diagnostic à distance porte un paramètre de plus (`winget=1`, ignoré par un service plus ancien) ; la console le pose selon une case ;
  - **1-b3 (rapport)** : les limites dites par l'auteur le 20/12/2026, écrites dans la section winget.
- **Deux décisions demandées à l'auteur le 21/12/2026, avant 1-b1** :
  - **(1) Diagnostic à distance** : la recherche des mises à jour contacte Internet (la source winget) ; FaultTracePC promet de ne jamais le faire sans case cochée. Proposition de Claude : une case « Mises à jour des logiciels (winget) » dans la console, **décochée par défaut**, comme sur le poste. L'autre choix (toujours faire la recherche à distance) reviendrait sur cette promesse.
  - **(2) Textes existants à changer** (règle : on demande avant de toucher un texte français existant) : sous SYSTEM, la recherche « pour ce compte » ne dira plus « non vérifié : sous le compte système (diagnostic à distance), winget ne peut pas être utilisé — prévu dans une version suivante », mais une phrase sur les logiciels installés pour un utilisateur, non visibles sous le compte système ; et une phrase nouvelle sur les limites (pas 100 % des logiciels, contrôle manuel).
- **Décisions de l'auteur, 21/12/2026** :
  - **(1)** case « Mises à jour des logiciels (winget) » dans la console pour le diagnostic à distance, **décochée par défaut** — **validée**, avec une demande en plus : **quand on la coche, un message avertit qu'une connexion à Internet sera établie** pour la recherche des mises à jour (comme le fait Windows Update) ;
  - **(2)** les deux textes proposés **validés tels quels** : « non visible depuis le compte système : les logiciels installés pour un seul utilisateur ne se lisent que dans sa session » (remplace « non vérifié : sous le compte système (diagnostic à distance), winget ne peut pas être utilisé — prévu dans une version suivante » pour la recherche « pour ce compte ») ; et, ajoutée dans la section winget d'un diagnostic à distance : « Sous le compte système, winget ne voit que les logiciels installés pour tout le poste, et pas tous : ceux qu'il ne relie à aucun catalogue (Firefox, par exemple) n'apparaissent pas. Pour être sûr de tout mettre à jour, un contrôle manuel reste nécessaire. »
- **1-b0 fait le 21/12/2026** — journal des avertissements (`_to_delete\winget-avertissements.log`, construction faite par l'auteur) : **776 avertissements, tous dans le code généré par C#/WinRT** sauf deux `NU1701` (le paquet `InProcCom` ne déclare que .NET Framework ; sans effet, rien n'en est référencé) ; **aucun dans `ListeurWinget.cs`**. Détail : 734 avertissements de nullité (CS8600 à CS8769 — les sources embarquées de C#/WinRT ne sont pas écrites pour les annotations de nullité), 33 CS9191, 8 CS0618. **Correction** (`FaultTracePC.Winget.csproj`, `ListeurWinget.cs`) : annotations de nullité désactivées pour le projet et réactivées dans notre seul fichier (`#nullable enable`) ; CS0618 et CS9191 masqués (code généré seulement) ; `NU1701` masqué sur la seule référence au paquet `InProcCom`. Vérifié chez Claude : `ListeurWinget.cs` compile sans erreur ni avertissement dans ce réglage (contre la projection de l'essai 1-M3) ; nombre d'avertissements restants à confirmer par la construction de l'auteur.
  - **À vérifier avant l'étape 2** : les épingles de winget sont, d'après Claude, enregistrées **par utilisateur** (dans les données de l'application App Installer du profil) — si c'est le cas, les épingles que l'auteur pose dans sa session ne sont **pas vues** sous SYSTEM. **Non vérifié.** Raison de plus pour que la liste d'exclusions soit tenue par FaultTracePC.
- **1-b0 confirmé le 21/12/2026** (construction de l'auteur) : **0 avertissement, 0 erreur** ; commit `6eb12b0`, CI verte.
- **1-b1 écrit le 21/12/2026** (Claude ; construction de l'auteur et CI à faire) — `FaultTracePC.Core.csproj`, `WingetCollector.cs`, `MisesAJourLogiciels.cs`, nouveau `tests/FaultTracePC.Tests/WingetSousSystemeTests.cs` (8 tests) :
  - `FaultTracePC.Core` fait référence à `FaultTracePC.Winget` ;
  - sous SYSTEM, `Collecter()` passe par `ListeurWinget.Lister()` ; une bibliothèque absente devient un **échec** dans le rapport, pas un arrêt (try placé chez l'appelant, méthode jamais mise en ligne) ;
  - `BilanSousSysteme` (fonction pure) : recherche « pour tout le poste » = logiciels avec mise à jour, **sauf** version « Unknown » (comptés à part, comme la ligne de commande sans `--include-unknown`) et **sauf** ceux installés pour un utilisateur ; « pour ce compte » et épingles restent « non vérifiés » ; en cas d'échec, le message est l'appel de winget en cause (`PackageManager`, `Connect`, `FindPackages`) suivi du détail brut, et le code ;
  - texte validé appliqué à « pour ce compte » sous SYSTEM (FR) ; version anglaise écrite par Claude : « not visible from the system account: programs installed for a single user can only be read in that user's session ». L'ancienne phrase reste pour la recherche « pour tout le poste » des bilans d'avant ce lot ;
  - **aucun effet tant que 1-b2 n'est pas fait** : le service ne demande pas encore la recherche winget (option `RechercherMisesAJourLogiciels` jamais posée à distance) ;
  - vérifié chez Claude : 130 tests passent dans le banc réduit (Core compilé avec des substituts, sans la projection) ; la construction réelle reste à faire chez l'auteur ;
  - **à traiter au lot 1-c** : `FaultTracePC.App` est publié en fichier unique avec `IncludeNativeLibrariesForSelfExtract` — les bibliothèques de winget (environ 10 Mo) y seront donc **embarquées**, alors que l'application, lancée dans une session, ne s'en sert pas. À mesurer, puis à exclure si confirmé.
- **1-b1 confirmé le 21/12/2026** : construction de l'auteur sans erreur, **1 219 tests réussis sur 1 219** ; commit `32205ad`, CI verte.
- **Question de l'auteur, 21/12/2026 — avertir d'Internet « partout ou nulle part »** (FaultTracePC installe aussi WinDbg, qui demande Internet). **Avis de Claude : partout, avec une seule règle** — tout ce qui contacte Internet le dit avec le mot « Internet » ; la forme dépend du moment où la connexion se fait :
  - **case à cocher** (la connexion se fait plus tard, sans que la personne la voie) → message **au moment où on coche** : case winget de la console (déjà validée), et, par cohérence, **case winget du poste** et case « au démarrage » (vérification des versions de FaultTracePC) ;
  - **bouton** (le clic EST l'accord, la connexion se fait tout de suite, sous les yeux) → la **bulle d'aide** le dit, sans fenêtre de plus : « Installer WinDbg », « Rechercher et installer les mises à jour », « Réparation sur place », « Vérifier les mises à jour » ;
  - **écart constaté par Claude** : la boîte à outils demande confirmation avant toute action qui modifie le système (commentaire du code : « Actions qui MODIFIENT le système : confirmation préalable »), mais « Installer WinDbg », qui installe un logiciel, n'en a pas. Proposé : une confirmation qui dit aussi qu'Internet sera contacté ;
  - constaté dans le code : la fenêtre Windows Update ne cherche qu'au clic sur son bouton de recherche, pas à l'ouverture ; la confirmation de DISM /RestoreHealth dit déjà qu'il télécharge depuis Windows Update.
  - **En attente de la décision de l'auteur** (textes français existants touchés, comportement ajouté).
  - **Décision de l'auteur, 21/12/2026 : validé tel quel** (« ok », « go »), forme laissée au choix de Claude. À faire en **lot séparé, après 1-b2** ; textes proposés avant d'écrire le code.
- **1-b2 écrit le 21/12/2026** (Claude ; construction de l'auteur et CI à faire) — `ParkProtocol.cs`, `TelemetryService.cs`, `Models.cs` (commentaire), `L.cs`, `ParkWindow.xaml`, `ParkWindow.xaml.cs`, `ParkProtocolTests.cs` (2 tests) :
  - la demande `/api/scan` porte `winget=1` **seulement** case cochée ; case décochée → paramètre absent, demande identique à avant. Le service ne lance la recherche que pour la valeur exacte « 1 » ;
  - console, à gauche du bouton « Lancer un diagnostic à distance » : case « Mises à jour des logiciels (winget) », **décochée par défaut et jamais retenue** d'une ouverture à l'autre ;
  - **forme de l'avertissement choisie par Claude** (l'auteur a laissé le choix) : pas de fenêtre au moment de cocher, mais une mention **« 🌐 le poste contactera Internet »**, en orange, affichée à côté de la case **tant qu'elle est cochée** — elle se lit sans clic et ne peut pas être fermée sans être lue ; et une phrase de plus dans la confirmation du diagnostic à distance (qui existait déjà) : « Mises à jour des logiciels (winget) : le poste contactera Internet (la source winget) pour les rechercher. Rien ne sera installé. » Bulle d'aide de la case : dit aussi que, sous le compte système, winget ne voit que les logiciels installés pour tout le poste ;
  - la case est lue **une fois, avant la confirmation** : la demande envoyée est celle que la confirmation a annoncée ;
  - un poste resté sur une version antérieure ignore `winget=1` : son rapport n'a **pas de section winget** (corrigé le 26/12/2026 : Claude avait écrit ici, dans le code et à l'auteur, qu'il disait « non vérifié » — faux, relu dans `ScanOrchestrator`) ;
  - vérifié chez Claude : 139 tests du banc réduit passent (la partie console, en WPF, ne se compile que chez l'auteur) ;
  - **à mesurer** (quand un service construit avec ce lot tournera sur un poste) : la durée réelle de la recherche par le service, et le cas d'un poste **sans accès Internet ou filtré** — `ListeurWinget` n'a **pas de délai maximal** : si winget ne rendait jamais la main, le diagnostic attendrait (la console abandonne au bout de 15 minutes). Non observé aux essais (3 s), **non vérifié** hors ligne.
- **1-b2 confirmé le 21/12/2026** : construction de l'auteur sans erreur, **1 221 tests réussis sur 1 221** ; commit `f175e9c`, CI verte.
- **1-b3 écrit le 21/12/2026** (Claude ; construction de l'auteur et CI à faire) — `MisesAJourLogiciels.cs`, `HtmlReportGenerator.cs`, `WingetSousSystemeTests.cs` (+3 tests) :
  - la section « Mises à jour des logiciels (winget) » d'un diagnostic à distance dit, sous l'explication existante, le texte de l'auteur (validé le 21/12/2026) : « Sous le compte système, winget ne voit que les logiciels installés pour tout le poste, et pas tous : ceux qu'il ne relie à aucun catalogue (Firefox, par exemple) n'apparaissent pas. Pour être sûr de tout mettre à jour, un contrôle manuel reste nécessaire. » ; version anglaise de Claude ;
  - affichée seulement quand le bilan vient de l'interface de winget sous SYSTEM (`LuSousSysteme`) — que la liste soit lue, vide ou en échec ; jamais dans une session, ni pour un bilan d'avant le lot 1-b1 ;
  - section seulement, pas la conclusion (décision du 21/12/2026 : « ajoutée à la section winget ») ;
  - **incohérence constatée par Claude, non corrigée (texte français existant)** : l'explication de la section dit que winget est « interrogé deux fois : pour les logiciels installés pour tout le poste, puis pour ceux installés pour ce compte » — faux sous SYSTEM, où il n'est interrogé qu'une fois. Variante proposée à l'auteur pour le seul cas SYSTEM, en attente de sa décision.
- **1-b3 confirmé le 21/12/2026** : construction de l'auteur sans erreur, **1 224 tests réussis sur 1 224** ; commit `899882c`, CI verte.
- **Variante de l'explication validée par l'auteur le 21/12/2026** (« oui ») et écrite le même jour — `HtmlReportGenerator.cs`, `WingetSousSystemeTests.cs` (+1 test) : sous SYSTEM seulement, l'explication de la section devient « Liste donnée par winget, le gestionnaire de paquets de Windows, interrogé depuis le compte système pour les logiciels installés pour tout le poste. Rien n'a été installé : c'est une lecture. Un logiciel que winget ne connaît pas n'apparaît pas ici, même s'il est en retard. » (anglais de Claude) ; dans une session, l'explication d'avant (« interrogé deux fois… ») reste. Confirmé le 21/12/2026 : 1 225 tests réussis sur 1 225, commit `b6d04bf`, CI verte.
- **Avertissement Internet partout — textes validés tels quels par l'auteur le 21/12/2026, écrits le même jour** (Claude ; construction de l'auteur et CI à faire) — `L.cs`, `MainWindow.xaml`, `MainWindow.xaml.cs`, `RepairToolboxWindow.xaml.cs` :
  - **cases** (mention orange, visible tant que la case est cochée, comme dans la console) : case winget du poste → « 🌐 contactera Internet » ; case « au démarrage » → « 🌐 contactera Internet (GitHub) ». Cette dernière case est **retenue** d'une ouverture à l'autre : la mention est mise à jour avant le garde de chargement, pour s'afficher dès l'ouverture quand la case est cochée ;
  - **bulles d'aide** (phrase ajoutée à la fin, texte existant inchangé) : « Vérifier les mises à jour » → « Contacte Internet. » ; « Réparation sur place » → « Windows est téléchargé depuis Internet (Windows Update). » ; « Rechercher et installer les mises à jour » → « La recherche contacte Internet (Microsoft Update). Sans les pilotes, un poste rattaché à un serveur de mises à jour interne (WSUS) interroge ce serveur à la place. » (vérifié dans `WindowsUpdateWindow.xaml.cs` : avec les pilotes, catalogue Microsoft Update ; sans, le service par défaut du poste) ; « Installer WinDbg » → « Contacte Internet (la source winget) pour le télécharger. » ;
  - **confirmation** avant « Installer WinDbg » (ajoutée à la liste des actions qui modifient le système) : « Installer WinDbg (outils de débogage Microsoft) ? — Le poste contactera Internet (la source winget) pour le télécharger, puis l'installera. Sans lui, le code d'arrêt est lu mais le pilote fautif reste souvent anonyme. » ;
  - versions anglaises écrites par Claude ; pas de test automatique (fenêtres WPF) : vérification à l'œil chez l'auteur.
  - **Confirmé le 21/12/2026** : construction de l'auteur sans erreur, 1 225 tests réussis sur 1 225 ; commit `e60b76c`, CI verte.
- **Go de l'auteur pour le lot 1-c, 21/12/2026. 1-c écrit le même jour** (Claude ; construction, publication et CI à faire) — `src/FaultTracePC.Winget/FaultTracePC.Winget.csproj`, nouveau `THIRD-PARTY-NOTICES.txt` (racine) :
  - **constat en lisant les scripts** : `build/publish.ps1` publie les trois programmes dans UN dossier (`dist\FaultTracePC`) et `installer/FaultTracePC.wxs` reprend **tout** ce dossier (`<Files Include="$(SourceDir)\**">`). Les deux bibliothèques de winget, copiées dans le dossier de chaque programme depuis le lot 1-a, arrivent donc d'elles-mêmes dans l'archive portable et dans le MSI : rien à ajouter au MSI ;
  - **correction d'une note de Claude (1-b1)** : « l'application est publiée en fichier unique, les bibliothèques y seront embarquées » est **faux pour les versions publiées** — `publish.ps1` passe `-p:PublishSingleFile=false`. Le réglage « fichier unique » du projet ne joue que pour un `dotnet publish` lancé à la main sur l'application seule ;
  - **licences** : les deux bibliothèques (paquet `Microsoft.WindowsPackageManager.InProcCom` 1.29.280) et le code généré par C#/WinRT 2.3.1 sont sous licence MIT, qui demande que l'avis de copyright et le texte de la licence accompagnent les copies. `THIRD-PARTY-NOTICES.txt` les reproduit (lignes de copyright vérifiées le 21/12/2026 sur les fichiers LICENSE des dépôts github.com/microsoft/winget-cli — « Copyright (c) Microsoft Corporation. All rights reserved. » — et github.com/microsoft/CsWinRT — « Copyright (c) Microsoft Corporation. » ; texte MIT standard, identique à celui de FaultTracePC). Le `NOTICE.txt` du paquet (≈ 500 Ko, composants tiers inclus par Microsoft) est livré **tel quel**, sous le nom `winget-NOTICE.txt`. Les deux fichiers sont copiés à côté des programmes, donc dans l'archive et le MSI ;
  - **à mesurer chez l'auteur** : la publication (`build\publish.ps1`) — présence des 4 fichiers et taille du dossier, à comparer avec la taille d'avant. Point de départ relevé par Claude sur le poste de l'auteur le 21/12/2026 : `dist\FaultTracePC` d'une publication du 12/11/2026 = 189 048 829 octets, 524 fichiers, aucun fichier winget (comparaison approximative : d'autres changements ont eu lieu depuis). Taille du MSI : à relever à la prochaine publication (construire un MSI d'essai maintenant écraserait la copie locale de la 1.13.1 sous le même nom) ;
  - **non traité, à examiner plus tard** : FaultTracePC est publié avec le moteur .NET embarqué (« autonome ») ; si les avis de licence de .NET doivent aussi l'accompagner, ce n'est pas fait aujourd'hui. **Non vérifié** — à regarder avant la prochaine publication.
- **1-c mesuré et confirmé le 21/12/2026** (construction de l'auteur sans erreur, 1 225 tests sur 1 225 ; `build\publish.ps1` ; commit `b93e95d`, CI verte) :
  - les 5 fichiers sont dans `dist\FaultTracePC` : `FaultTracePC.Winget.dll` 2 478 592 octets, `Microsoft.Management.Deployment.dll` 53 600, `WindowsPackageManager.dll` 7 588 664, `THIRD-PARTY-NOTICES.txt` 3 970, `winget-NOTICE.txt` 513 963 — **10 638 789 octets (≈ 10,1 Mio)**, dans la fourchette de « environ 10 Mo » acceptée par l'auteur le 20/12/2026 ;
  - dossier publié : **201 302 609 octets** (192 Mo affichés), contre 189 048 829 pour la publication du 12/11/2026 : + 12 253 780 octets, dont 10,1 Mio pour winget et ≈ 1,5 Mio pour les autres changements depuis le 12/11 ;
  - taille du MSI : à relever à la prochaine publication (les MSI précédents font environ 66 Mo).
- **Point 15, étape 1 terminée** (lots 1-a, 1-b0 à 1-b3, 1-c, avertissement Internet). Restent avant de la considérer comme éprouvée : la **mesure de bout en bout** (un service construit avec ces lots, un diagnostic à distance case cochée — durée, poste sans Internet ou filtré, absence de délai maximal dans `ListeurWinget`) et la question des **avis de licence de .NET**. Ensuite, sur go : **étape 2** (mise à jour des logiciels depuis la console, liste d'exclusions appliquée par FaultTracePC même avec « tout mettre à jour »).
- **Essai de bout en bout — séance 1, 21/12/2026 (10 h–10 h 25)**, sur une VM Hyper-V de l'auteur (point de contrôle « Windows propre » disponible) :
  - état mesuré : **Windows 11 Professionnel build 26300**, App Installer **1.26.509.0** (ancien : winget propose 1.29.380), Windows non activé (« mode notification »), commutateur Hyper-V par défaut — adresse privée dans 172.16.0.0/12, donc **acceptée** par la règle de pare-feu et par le service (plages RFC 1918, `FirewallRule.PlagesPrivees`) ;
  - MSI 1.13.1 installé sur la VM, puis la publication du jour copiée sur son bureau (copier-coller de la session Hyper-V) ;
  - **diagnostic local case winget cochée, lancé depuis la publication du jour** (la version affichée reste « 1.13.1 » : le numéro n'a pas encore été changé) : la mention orange « 🌐 contactera Internet » s'affiche sous la case (vérification à l'œil du lot « avertissement Internet » faite) ; dans la session, la ligne de commande winget a marché sur ce Windows propre : 2 mises à jour « pour tout le poste », 4 « pour ce compte » (Teams, Outlook, App Installer, Terminal), aucune épingle ;
  - **reste pour la séance 2** : point de contrôle de la VM dans cet état ; mode Client sur la VM (`--configure-remote`, secret maître tapé par l'auteur, jamais transmis à Claude) ; remplacer les fichiers installés par la publication du jour (service arrêté) ; ajouter la VM dans la console ; diagnostic à distance case cochée — durée, section winget sous SYSTEM ; puis le même **sans Internet**.
- **Essai de bout en bout — séance 2, 22/12/2026** :
  - incident hors FaultTracePC, rapporté par l'auteur : pendant les mises à jour Windows de la VM, écran noir trop long ; retour au point de contrôle « Windows propre », puis mises à jour refaites sans souci, et nouveau point de contrôle. D'après ce que l'auteur a lu, une mise à jour Windows de décembre pose problème ; elle n'était pas proposée la deuxième fois — proposée la première fois ou non : **inconnu**. Aucun lien établi avec FaultTracePC ;
  - MSI 1.13.1 réinstallé ; mode Client par `FaultTracePC.Cli.exe --configure-remote --master-secret -` (secret tapé par l'auteur) : règle de pare-feu posée, service à jour en 30 s ; port 58620 joint depuis le poste de l'auteur (`Test-NetConnection` : succès) ;
  - fichiers installés remplacés par la publication du 21/12 (service arrêté, copie, service redémarré) : les 3 bibliothèques winget en place, service en marche ;
  - console lancée depuis la publication du 21/12, poste ajouté par son nom (jeton déduit du secret maître) : **la case, la mention orange et la phrase de la confirmation s'affichent comme prévu** ;
  - **diagnostic à distance case cochée : RÉUSSI sous le compte système.** Section winget : explication « interrogé depuis le compte système », phrase des limites, « pour tout le poste : 2 mise(s) à jour lue(s) » (Windows App Runtime 1.6 : 1.6.6 → 1.6.9 ; Windows App Runtime 2.0 : 2.5.1.0 → 2.7.0), « pour ce compte : non visible depuis le compte système… », épingles « non vérifié sous le compte système ». Conclusion : 2 logiciels, « liste incomplète », confiance moyenne ;
  - **constat** : Teams et Outlook, vus « pour tout le poste » par la ligne de commande dans la session la veille, n'apparaissent pas sous SYSTEM ; à l'inverse, les deux Windows App Runtime y apparaissent. Même écart qu'à l'essai 1-M3 (l'interface de winget sous SYSTEM ne voit pas les mêmes applications de type MSIX que la ligne de commande dans une session). Déjà couvert par la phrase des limites ;
  - **durée non mesurée** (heures de début et de fin non relevées) — à relever à l'essai suivant ;
  - **reste** : le même diagnostic **sans Internet** (simulé par des règles de pare-feu sortantes sur la VM qui bloquent les adresses publiques et laissent passer le réseau privé de la console).
- **Essai sans Internet, 22/12/2026** (même VM, même publication) : deux règles de pare-feu sortantes « bloquer » sur la VM — IPv4 publiques (toutes les plages hors 10/8, 127/8, 172.16/12, 192.168/16) et IPv6 2000::/3 ; vérifié : `Test-NetConnection www.microsoft.com -Port 443` → échec. Diagnostic à distance case cochée lancé à 10 h 28, rapport revenu à 10 h 29 (**environ une minute, diagnostic complet compris**) :
  - **pas de blocage** : le risque « aucun délai maximal dans `ListeurWinget` » ne s'est pas produit dans ce cas (connexions bloquées sans réponse) ;
  - **même résultat qu'avec Internet** : les 2 mêmes mises à jour (Windows App Runtime 1.6 et 2.0), aucun échec signalé. Interprétation de Claude, **non vérifiée** : winget a utilisé la copie de son catalogue gardée sur le poste lors du diagnostic de 10 h 24, sans pouvoir la rafraîchir — et le rapport ne dit pas que la liste peut dater ;
  - **non essayé** : un poste sans Internet dont winget n'a **jamais** téléchargé le catalogue sous le compte système (premier diagnostic hors ligne). Possible en revenant au point de contrôle d'avant l'installation de FaultTracePC.
- **Essai « premier diagnostic sans Internet » écarté, 26/12/2026** : remarque de l'auteur — il y a très peu de postes sans Internet, tout le monde s'en sert aujourd'hui. Claude retire sa proposition (cet essai, et la phrase « la liste peut dater » dans le rapport) : le cas est trop rare pour ce travail. À rouvrir seulement si un diagnostic à distance du parc montre un échec ou une attente anormale. **L'étape 1 du point 15 est considérée comme éprouvée.**
- **Changement de modèle de Claude, 26/12/2026** (Opus 5.5 → Opus 5.6) : dépôt relu, aucun fichier ne nomme un modèle — rien à corriger. Seule la ligne « Co-Authored-By » des nouveaux commits change ; les anciens commits gardent la leur, elle dit qui a travaillé à ce moment-là.
- **Où on en est, 26/12/2026** : version publiée 1.13.1 ; écrits et en attente de publication : points 134, 135, 136, 137, point 15 étape 1 (winget à distance, lecture seule), avertissement Internet. **Avant de publier** : avis de licence du moteur .NET embarqué (à vérifier), numéro de version, notes de version, taille du MSI. **Après** : étape 2 du point 15 (installer les mises à jour depuis la console, avec liste d'exclusions). Décision toujours attendue : point 133.
- **Licences des composants embarqués : vérifiées le 26/12/2026, il en manque.** `THIRD-PARTY-NOTICES.txt` (lot 1-c) ne cite que winget et C#/WinRT ; oubli de Claude, qui n'avait pas relu les autres bibliothèques livrées. Inventaire fait sur `dist\FaultTracePC` (fichiers `*.deps.json`) :
  - **moteur .NET 10.0.16 et WPF** : MIT, sauf, sous Windows, `coreclr.dll`, `PresentationNative_cor3.dll`, `vcruntime140_cor3.dll` et `wpfgfx_cor3.dll` (« .NET Library License » de Microsoft, qui autorise la distribution avec une application, sous conditions) et `D3DCompiler_47_cor3.dll` (licence du SDK Windows, **non lue**). Source : github.com/dotnet/core, `license-information-windows.md`. Aucun fichier de licence de .NET dans le dossier publié ;
  - **capteurs (service de surveillance)** : LibreHardwareMonitorLib 0.9.6, DiskInfoToolkit 1.1.2, BlackSharp.Core 1.0.7, RAMSPDToolkit-NDD 1.4.2 sous **MPL 2.0** — qui demande de dire à ceux qui reçoivent le programme où trouver le code source de ces bibliothèques (article 3.2). FaultTracePC ne le dit nulle part, dans aucune version publiée. HidSharp 2.6.4 (Apache d'après ses notes de version 2.0) et Mono.Posix.NETStandard 1.0.0 : licence exacte **non vérifiée** ;
  - rien n'interdit de distribuer FaultTracePC, et sa propre licence MIT ne change pas : il manque des mentions. Avis technique, pas un avis juridique ;
  - **correction proposée, un seul petit lot avant la prochaine publication** : compléter `THIRD-PARTY-NOTICES.txt` (composant, version, licence, adresse du code source), joindre les textes MPL 2.0 et ceux de .NET. Ensuite, à revoir seulement quand un composant est ajouté, retiré ou change de licence. **Go attendu.**
- **Tâches planifiées passées sur Opus 5.6 le 26/12/2026** (demande de l'auteur) : contrôle mensuel des composants (prochain passage le 15/01/2027) ; et une seconde tâche, hors FaultTracePC, qui reste en pause.
- **Premier diagnostic à distance avec winget sur un vrai poste, 26/12/2026** (1.14.0 publiée, poste de l'auteur, compte système) : réussi. 6 logiciels en retard « pour tout le poste », 1 de version indéterminée, « pour ce compte » non visible, épingles non vérifiées. **À retenir pour l'étape 2** : GLPI-Agent est proposé à la mise à jour, comme n'importe quel autre logiciel — sous le compte système, FaultTracePC ne voit pas les épingles. La liste d'exclusions tenue par FaultTracePC est donc indispensable **avant** toute installation à distance.
- **Comparaison session / compte système sur le même poste, 26/12/2026** (`winget upgrade` dans la session de l'auteur, sans rien installer) : **14** mises à jour dans la session, **6** à distance. Absents à distance : 4K Video Downloader, Microsoft 365 companion apps, Firefox, Ollama, Outlook, Peek, PowerShell 7, Python, Raspberry Pi Imager, WinDbg. Déjà couvert par la phrase des limites, mais l'écart est grand : à redire dans la console à l'étape 2.
  - **GLPI-Agent est l'inverse** : absent de la liste de la session (winget y annonce « 1 package(s) have pins that prevent upgrade »), mais proposé 1.21 → 1.22 sous le compte système. **Constaté : l'épingle posée dans la session ne protège pas un logiciel sous le compte système.** La liste d'exclusions de FaultTracePC est donc une condition de l'étape 2, pas un confort.
  - **Correction d'un constat du 20/12 (point 137)** : « winget tait les épingles » n'est pas toujours vrai. Ici, winget en donne le **nombre** sous le tableau, sans nommer les logiciels ; sur la capture du 20/12, aucune ligne. Cause de la différence : inconnue. Les notes de la 1.14.0 (« sans un mot ») sont donc un peu trop fortes ; FaultTracePC, lui, les nomme.
  - **REPRISE ICI (26/12/2026)** : l'étape 2 commence un autre jour, à la demande de l'auteur. Premier pas, 30 à 45 minutes : sur la machine virtuelle, point de contrôle d'abord, mettre à jour UN logiciel sans risque sous le compte système, avec le moteur winget embarqué. Aucune interface avant ce résultat : s'il échoue, le plan change.
    - **2-M1 préparé le 31/12/2026** (« on reprend ») : programme d'essai `_to_delete\EssaiMiseAJour` (hors dépôt), autonome, qui refuse de tourner ailleurs que sur une machine virtuelle et sous le compte système. Il installe exprès une version ancienne, vérifie que winget la voit en retard, la met à jour, puis relit la version. **Deux logiciels au lieu d'un**, dans le même passage : GitHub CLI (MSI, déjà mis à jour par l'autre voie à l'étape 0b) et 7-Zip (installateur EXE). Il mesure aussi l'installation, jamais essayée non plus par le moteur embarqué. Compilé par Claude contre la projection générée le 20/12 : sans erreur ; pas exécuté.
    - **2-M1, premier passage (31/12/2026) : arrêt immédiat, rien installé** — `0x8000000D`, « Une modification d'état illégale a été demandée ». Erreur de Claude dans le programme d'essai : l'accord sur les conditions des catalogues (`AcceptSourceAgreements`) était posé sur le catalogue réuni, alors qu'il se pose sur chaque catalogue avant la réunion. `ListeurWinget`, dans FaultTracePC, ne le pose nulle part : il n'est pas concerné. Corrigé ; à relancer. Le copier-coller entre l'hôte et la machine virtuelle ne marchant pas, l'essai se lance désormais depuis l'hôte (`New-PSSession -VMName`).
    - **2-M1 RÉUSSI (31/12/2026, 13:49)**, deuxième passage, machine virtuelle, compte système, code de retour 0 (rendu seulement si les deux mises à jour sont réussies) :
      - **GitHub CLI (MSI)** : 2.107.0 installée en 5,0 s, vue en retard, mise à jour en **2.108.0 en 3,5 s**, plus en retard après ; code de l'installateur 0, pas de redémarrage demandé ; étendue « System » avant et après ;
      - **7-Zip (EXE)** : 26.06 installée en 2,3 s, puis mise à jour réussie (la fin de l'écran n'est pas sur la capture ; le code 0 la prouve) ;
      - **conséquence** : la voie B sait installer ET mettre à jour, sans PowerShell 7, sans module et sans session ouverte. L'étape 2 est faisable avec les bibliothèques déjà livrées dans la 1.14 ;
      - **pas mesuré** : un logiciel ouvert pendant sa mise à jour, un échec d'installateur, une demande de redémarrage, les paramètres par logiciel, un logiciel installé pour un seul utilisateur.
    - **Connexion à la machine virtuelle depuis l'hôte refusée** (« Les informations d'identification ne sont pas valides ») : le compte de test n'a pas de mot de passe, cause très probable. L'auteur a refait l'essai à la main.
    - **Découpage proposé le 31/12/2026, validé le même jour** (remplace 2-a et 2-b plus bas) : **2-a** le moteur (mettre à jour une liste choisie, un logiciel après l'autre, avec un résultat par logiciel) et le fichier des choix (« ne jamais mettre à jour », paramètres) ; **2-b** la fenêtre sur le **poste local** ; **2-c** la même chose **à distance** depuis la console. Le local d'abord : il éprouve tout, sans rien ouvrir sur le réseau. **Avis de Claude pour 2-c** : passer par le compte administrateur du déploiement, et laisser le service en lecture seule.
    - **Essai 2-a RÉUSSI (31/12/2026, 14:27)**, machine virtuelle, compte système, 1 278 tests sur 1 278 chez l'auteur, commit 876ae32 :
      - PuTTY (MSI) 0.84 → 0.85 en 3 secondes ; Notepad++ marqué « Ne jamais mettre à jour » laissé en 8.9.9 alors que la 8.9.9.1 existe ; logiciel inexistant signalé, code 1 ;
      - fichier des choix abîmé : code 3, rien n'est mis à jour ;
      - **le paramètre ajouté arrive à l'installateur** (retrouvé dans le journal du MSI). Ces paramètres y sont donc **en clair** : ne jamais y mettre un mot de passe, la fenêtre le dit ;
      - dossier `MisesAJour` réservé au système et aux administrateurs (droits hérités, vérifiés).
    - **2-b écrit le 31/12/2026, à essayer sur la machine virtuelle** : fenêtre « Mises à jour des logiciels » (`LogicielsWindow`), ouverte depuis la **boîte à outils**, à côté de Windows Update.
      - rien de coché au départ ; « Tout cocher » ; les exclus, les épinglés et les versions inconnues restent visibles, en gris, avec la raison ; case pour voir aussi les logiciels à jour, afin d'en régler un d'avance ;
      - réglages d'un logiciel (`ReglagesLogicielWindow`) : ne jamais mettre à jour, paramètres ajoutés ou remplacés ;
      - confirmation qui nomme les logiciels et les versions, et prévient que les conditions des éditeurs sont acceptées ; résultat ligne par ligne ;
      - « Arrêter après ce logiciel » : jamais au milieu d'un installateur, qui pourrait laisser un logiciel à moitié installé. La fenêtre refuse de se fermer pendant une installation, et le changement de langue attend le prochain démarrage. Elle n'a **pas** de fenêtre propriétaire : WPF ferme les fenêtres possédées sans leur laisser refuser ;
      - si les épingles de winget sont illisibles, « Tout cocher » est désactivé ; un logiciel coché un par un reste possible.
    - **Essai 2-b (31/12/2026, machine virtuelle, commit b8a5c23, 1 281 tests)** : liste, exclusion en gris, décochage, mise à jour de Notepad++ 8.9.9 → 8.9.9.1 et résultat en vert, tout fonctionne **sauf « Tout cocher », toujours grisé**.
      - **Cause très probable, trouvée dans le code source de winget** : « winget pin list » ouvre aussi les sources ; sur un poste où personne n'a encore utilisé winget, il attend l'accord sur leurs conditions et échoue quand on lui interdit de poser la question. L'option `--accept-source-agreements` manquait (elle était déjà passée à « winget upgrade »). Sur le poste de l'auteur, l'accord avait été donné depuis longtemps : le défaut y était invisible. Sans aucune épingle, winget répond normalement ;
      - corrigé, et l'avertissement donne désormais la **raison** : un bouton grisé sans raison ne s'explique pas. **À confirmer par un second passage** ;
      - colonnes des versions élargies : celles de Teams étaient coupées ;
      - leçon : le banc de compilation de Claude donnait à la fenêtre un accès interne que le projet n'accorde pas ; une erreur de construction est passée. Remis aux mêmes règles.
    - **Essai 2-b RÉUSSI au second passage (31/12/2026, commit b6c7b0a)** : l'avertissement a disparu, « Tout cocher » fonctionne, ce qui confirme la cause ci-dessus. App Installer (winget lui-même), Teams et Outlook mis à jour à la suite, tous trois du type Microsoft Store (MSIX), dans la session d'un administrateur.
      - corrigé ensuite : le bilan « Terminé : 3 mis à jour sur 3 » était aussitôt remplacé par « Aucun logiciel à mettre à jour ». Après un clic, WPF fait passer la suite d'un `await` devant les actions en file ; le dernier résultat arrivait donc après le bilan ;
      - la colonne « État » dit « mis à jour (avant : …) », la nouvelle version étant déjà dans « Installée » ; barre de défilement inutile retirée ;
      - **toujours pas mesuré** : un logiciel ouvert pendant sa mise à jour, un échec d'installateur, une demande de redémarrage, un logiciel installé pour un seul utilisateur, « remplacer » les paramètres.
    - **2-c, proposition détaillée de Claude, VALIDÉE par l'auteur le 31/12/2026**, avec la publication de la 1.15.0 juste après :
      - depuis la console de parc, la **même fenêtre** que sur le poste local, ouverte pour un poste choisi. Un poste à la fois d'abord ; plusieurs ensuite ;
      - le chemin est celui du déploiement : gestion à distance de Windows (WinRM), avec le compte qui a ouvert la console. Sur le poste, une tâche planifiée temporaire lance `FaultTracePC.Cli.exe` sous le compte système, puis disparaît. Le service de surveillance n'est pas concerné. Il faut donc, sur le poste, la version de FaultTracePC qui contient ces commandes ;
      - **exclusions : celles de la console et celles du poste s'ajoutent** ; un logiciel marqué « jamais » d'un côté ou de l'autre n'est pas touché. Pour les paramètres, ceux de la console l'emportent ;
      - limites à écrire dans la fenêtre : seuls les logiciels installés pour tout le poste sont vus, et la personne qui travaille dessus n'est pas prévenue.
      - **demande de l'auteur en validant** : cet avertissement doit apparaître **avant** de lancer, pour que celui qui met à jour ne se fasse pas avoir. Il sera donc dans la confirmation, et dira en plus si une session est ouverte sur le poste à ce moment-là.
    - **2-c1 écrit le 31/12/2026, à essayer sur la machine virtuelle** (pas encore de fenêtre) :
      - `scripts/Logiciels-A-Distance.ps1`, embarqué comme celui du déploiement : dépose la demande sur le poste dans un dossier neuf réservé au système et aux administrateurs, la fait exécuter par une tâche planifiée temporaire, recopie la réponse au fur et à mesure, puis efface tout. La tâche continue si la liaison tombe, et disparaît d'elle-même après 13 heures si la console n'a pas pu la retirer ;
      - `FaultTracePC.Cli.exe --software-request <fichier>` : lit la demande et l'efface aussitôt, applique les exclusions de la console **et** du poste, répond en JSON, une ligne par événement, avec des codes et jamais de phrase ;
      - la réponse dit si une **session est ouverte** sur le poste (Explorateur Windows en route), sans nommer personne ;
      - **une seule mise à jour à la fois par poste** (`VerrouMisesAJour`), que la demande vienne de la fenêtre, de la ligne de commande ou de la console ;
      - vérifié chez Claude : 222 tests du banc réduit, application et ligne de commande compilées, syntaxe du script contrôlée. **Le script n'a jamais été exécuté** : pas de PowerShell chez Claude. Essai prêt : `_to_delete\Essai2c`.
    - **Essai 2-c1 RÉUSSI (31/12/2026, 16:03)**, machine virtuelle, commit c0b2a14, 1 289 tests ; le script a marché dès son premier lancement :
      - liste en 4 secondes, 10 logiciels vus et 4 en retard, session ouverte bien détectée ; erreur « absent » ; exclusion de la console respectée ; aucune tâche ni aucun dossier laissé sur le poste ;
      - **arrêt** : l'ordre arrive environ une seconde et demie après le départ. Le premier logiciel (WinMerge 2.16.60.0 → 2.16.60.2) va donc au bout et le suivant n'est pas lancé : c'est bien « arrêter après ce logiciel » ;
      - la liaison passait par Hyper-V (`-VMName`), **pas encore par WinRM**, qui sert pour un vrai poste.
    - **2-c2 écrit le 31/12/2026, à essayer** : bouton « 📦 Logiciels du poste… » dans l'onglet Supervision de la console. C'est la même fenêtre que sur le poste local (`ICibleLogiciels` : ce poste, ou un poste distant).
      - **l'avertissement demandé par l'auteur** est affiché en permanence dans la fenêtre, puis en tête de la confirmation. Juste avant celle-ci, le poste est interrogé de nouveau : la confirmation dit si quelqu'un a une session ouverte **à ce moment-là**, ou qu'on ne peut pas le savoir ;
      - « Ne jamais mettre à jour » posé sur le poste lui-même : dit comme tel, il ne se change que là-bas. Les réglages faits depuis la console valent pour tous ses postes **et pour le PC de la console** (même fichier) ; la fenêtre des réglages le dit ;
      - une réponse coupée n'est jamais présentée comme une réussite ; chaque erreur a sa phrase et dit quoi faire ;
      - chaque mise à jour laisse une trace dans le journal du poste **et** dans celui de la console ;
      - le poste est joint par son nom Windows. Vérifié chez Claude : 228 tests du banc réduit, application compilée.
    - **Essai 2-c2 RÉUSSI (31/12/2026, machine virtuelle, commit e3eeb2d, 1 296 tests), par WinRM** : la machine virtuelle se gérait elle-même depuis sa console.
      - KeePassXC 2.7.12 → 2.8.0 à distance ; Windows App Runtime 2.0 marqué « jamais », laissé de côté ; confirmation avec « QUELQU'UN A UNE SESSION OUVERTE SUR CE POSTE ». Avis de l'auteur : « avertissement parfait » ;
      - **Windows App Runtime 1.6 : winget annonce une réussite, la version reste 1.6.6.** La fenêtre le dit, en rouge. Cause **non établie** ; hypothèse, à ne pas présenter comme un fait : Windows garde plusieurs versions de ce composant côte à côte, et winget relit l'ancienne ;
      - **corrigé** : cocher une case sélectionne sa ligne ; avant, « Réglages du logiciel… » restait grisé sans que l'auteur comprenne pourquoi. Fenêtre et colonne « État » élargies, les raisons étaient coupées ;
      - incidents de l'essai, sans rapport avec le logiciel : le service de surveillance d'un essai précédent gardait les fichiers ouverts, et la case « Mode parc » n'avait pas été cochée à l'installation dans cette machine.
    - **1.15.0 préparée le 31/12/2026** : numéros, notes, les deux README (nombre de tests et numéro d'exemple périmés corrigés au passage), `docs/DEPLOIEMENT.md`. **Publiée le même jour, articles 30 à 33 mis à jour** (le résumé des articles 30 et 31 disait encore « aucune donnée envoyée nulle part » : inexact, corrigé). **Pas encore essayé** : un vrai poste du domaine, un logiciel ouvert pendant sa mise à jour, une demande de redémarrage. Plusieurs postes à la fois : plus tard.
    - **Premier vrai poste, 31/12/2026 au soir, en 1.15.0 publiée** : le chemin à distance fonctionne hors machine virtuelle, sur un poste membre du domaine (connexion, liste, mise à jour, résultats). Mis à jour : 7-Zip, K-Lite Mega Codec Pack, Oracle VirtualBox, Wireshark. En échec, et **d'après l'auteur, ces logiciels ne se mettent pas à jour non plus avec winget lancé directement sur le poste** : ce n'est donc pas le trajet à distance.
      - **CopyTrans Studio bloque sans fin.** Son installateur en lance un second (CopyTrans HEIC) ; au moment du diagnostic, bien après, les deux processus temporaires étaient toujours là, sans utiliser le processeur. Très probable : une fenêtre attend une réponse, invisible sous le compte système. FaultTracePC a attendu 45 minutes, puis a arrêté la liste, comme prévu. **C'est trop long, et un seul logiciel prive tous les suivants de leur mise à jour** : amélioration proposée à l'auteur, **go le soir même**, voir 1.15.1 juste après ;
      - **MobaXterm et Microsoft .NET Native Runtime : `0x8A15005C`**, « Failed to extract archive » dans la documentation de winget. FaultTracePC écrivait « l'installateur du logiciel a échoué », ce qui est faux : **corrigé**, les codes documentés par winget sont maintenant expliqués, et écrits une seule fois au lieu de trois ;
      - **Teams : `InvalidOptions`, `0x80070057`** (paramètre incorrect). Cause non établie. Dans la session d'un administrateur, sur la machine virtuelle, il s'était mis à jour ;
      - **Windows App Runtime 1.5 et 1.6** : réussite annoncée, version inchangée, comme sur la machine virtuelle. Cause non établie. Piste lue dans le code de winget : pour tout le poste, un paquet MSIX est préparé pour les prochains comptes, ce qui ne remplace pas forcément la version déjà en service ;
      - GLPI Agent proposé, non coché par l'auteur ; WinX DVD Ripper laissé de côté, version inconnue.
    - **1.15.1 écrite le 31/12/2026** (go de l'auteur : « si c'est possible et pas trop compliqué ») :
      - **15 minutes au plus une fois l'installateur lancé** ; le téléchargement garde ses 45 minutes. La liste s'arrête toujours après un abandon : l'installateur bloqué tourne encore, et en lancer un second par-dessus est risqué. Limite connue : un très gros logiciel qui télécharge pendant son installation (Visual Studio) peut dépasser ce délai ;
      - **les échecs sont retenus par le poste**, pour la version proposée : `C:\ProgramData\FaultTracePC\logiciels-echecs.json`. « Tout cocher » et `--update-software all` passent leur tour ; on peut toujours cocher le logiciel ou donner son identifiant. Une version plus récente ou une réussite efface le souvenir. Ne sont **pas** retenus : réseau coupé, logiciel ouvert, redémarrage en attente ;
      - ce n'est pas une exclusion : un fichier illisible se lit comme vide, à l'inverse de `logiciels.json` ;
      - un poste resté en 1.15.0 fonctionne avec une console en 1.15.1, sans la mémoire des échecs ;
      - 234 tests du banc réduit. **Pas encore vu en vrai** : l'abandon après 15 minutes.
    - **Essai en local sur le poste de l'auteur, 31/12/2026 au soir : 9 sur 9.** 7-Zip, Microsoft 365 Companion Apps, **MobaXterm**, Ollama, Outlook, PowerToys, Python 3.14, Raspberry Pi Imager, WinDbg. Ollama, PowerToys et Python étaient installés **pour un seul compte** : jamais essayé jusqu'ici, et cela marche dans la session de ce compte.
      - **Correction d'une conclusion du même soir** : « ces logiciels ne se mettent pas à jour non plus avec winget en direct, ce n'est donc pas le trajet à distance ». Faux pour MobaXterm : il échoue sous le compte système et réussit dans une session, avec le même moteur. L'auteur précise que sa propre commande winget, elle, n'y arrivait pas ;
      - **cause très probable, lue dans le code de winget** (`ArchiveFlow.cpp`, `Archive.cpp`, `Settings.md`) : les archives sont ouvertes par défaut avec les fonctions de l'Explorateur, faites pour une session avec un bureau ; l'autre méthode est `tar`. MobaXterm et .NET Native Runtime, les deux échecs `0x8A15005C`, ont ce point commun ;
      - **corrigé dans la 1.15.1** (`ReglagesWinget`) : sous le compte système seulement, FaultTracePC demande `tar`. Dans une session, rien n'est changé, car ces réglages remplaceraient ceux de l'utilisateur. **À confirmer** en mettant MobaXterm à jour à distance ;
      - **piste pour plus tard, sans urgence** : Teams et Windows App Runtime (type MSIX) échouent sous le compte système et réussissent dans une session, au moins pour Teams. Peut-être faut-il y demander l'installation pour tout le poste ; à essayer sur la machine virtuelle avant d'y toucher.
    - **1.15.1 essayée sur le même vrai poste, 31/12/2026, de 18:57 à 19:42** (relevé fait à distance, lecture seule) :
      - **l'abandon et la mémoire fonctionnent** : CopyTrans Studio abandonné 15 minutes pile après son lancement (19:05 → 19:20) ; MobaXterm signalé « a échoué le… » et laissé de côté par « Tout cocher » ;
      - **sur le poste, dans une session : 8 sur 8**, dont MobaXterm et CopyTrans Studio. Pour les logiciels difficiles, la boîte à outils sur le poste reste la bonne voie ;
      - **« tar » n'a pas été pris en compte**, avec le bon MSI. Le journal de winget (`C:\Windows\Temp\WinGet\defaultState`) montre qu'il est passé par `Archive.cpp`, donc par l'Explorateur, qui rend `0x80010105` (« Le serveur a généré une exception ») sous le compte système. Cela **confirme la cause de l'échec**, et montre que nos réglages ont été refusés : ils étaient donnés après le nom de l'appelant, ce qui charge sans doute déjà ceux de winget. **Ordre inversé**, et un refus laisse désormais une trace dans `erreurs.log` ;
      - **fausse piste : l'ordre n'y était pour rien** (essai de 20:14, `SetUserSettings` = false alors qu'il était appelé en premier). Vraie cause, lue dans le code de winget 1.29.280 : dès son chargement, il nettoie ses journaux dans un fil à part (`FileLogger.cpp`, `BeginCleanup`), qui charge les réglages avant nous. `SetUserSettings` arrive donc trop tard. **Remplacé par un fichier** : sous le compte système seulement, `settings.json` est posé dans les réglages de winget **avant** de le charger, puis retiré à la fin. Un fichier déjà présent, choisi par un administrateur, n'est jamais modifié. Réservé aux commandes de mise à jour : le service, qui tourne en permanence, ne le pose pas. **Confirmé sur le vrai poste le 01/01/2027** : `tar.exe` lancé par winget, « Successfully extracted archive », fichier de réglages retiré ensuite. Essayé avec Microsoft .NET Native Runtime ; MobaXterm était déjà à jour, il n'a donc pas été rejoué à distance ;
      - **seconde barrière, sans rapport avec les archives** : une fois l'archive ouverte, .NET Native Runtime échoue encore (`0x80070057`). C'est un paquet au format du Store (MSIX), et Windows répond que « le compte Système local n'est pas autorisé » à l'enregistrer. C'est très probablement aussi la cause de l'échec de Teams, qui rend le même code. Winget sait faire autrement (`AddPackageMachineScope`, si l'on demande la portée « machine »), mais cela **installe l'application pour tous les utilisateurs du poste**. **Décision à prendre, hors 1.15.1** ; d'ici là, ces applications se mettent à jour dans une session, et les notes de version le disent ;
      - **essai préparé le 01/01/2027, go de l'auteur**, sur son poste de test plutôt que dans la machine virtuelle (son choix : c'est là que la panne se produit). Hors du logiciel : le code de la 1.15.1, copié à part, avec une ligne en plus (`PackageInstallScope.System`), sur Microsoft .NET Native Runtime seulement. Ce que Microsoft écrit : une application peut être enregistrée pour n'importe quel utilisateur **sauf** le compte système, et une version posée « pour tous » arrive à **l'ouverture de session suivante** (devblogs.microsoft.com/insidemsix/msix-per-user-vs-all-users). Non trouvé : si un composant partagé (« framework »), comme .NET Native Runtime, peut être posé ainsi. S'il est refusé, cela ne dira rien de Teams, qui est une application ordinaire ;
      - **essai du 01/01/2027, 11:18 : n'a rien testé.** Le poste a répondu « occupe » (une autre mise à jour y était en cours), donc rien n'a été lancé. Et le relevé « avant » montre .NET Native Runtime 2.2.28604 déjà installé pour quatre comptes : ce composant n'est plus en retard, il ne peut plus servir d'essai. Il s'est mis à jour entre 10:52 et 11:18, hors de nos essais ; par quoi, ce n'est pas établi. « occupe » s'explique : une mise à jour de Raspberry Pi Imager, demandée par la console, a été abandonnée à 11:33 après 15 minutes, donc lancée vers 11:18. Le même logiciel s'était mis à jour dans une session la veille ;
      - **Teams, relevé du 01/01/2027** (question de l'auteur : l'ancien Teams de l'image de déploiement ?) : pas d'ancien Teams « classique » sur le poste. Mais l'image propose à chaque nouveau compte deux versions anciennes : `MicrosoftTeams` 24033 (le Teams personnel livré avec Windows) et `MSTeams` 25212 (le Teams professionnel, de l'été 2025 d'après son numéro et la date du complément de réunion). **Aucun compte du poste n'a le Teams professionnel installé** : il n'y a donc rien à y réparer à distance. **Avis de Claude** : ne pas poser les applications du Store « pour tous » depuis FaultTracePC (arrivée à l'ouverture de session suivante seulement, installation imposée à tous les comptes) ; pour Teams, l'outil de Microsoft (`teamsbootstrapper.exe -p`), dans l'image et sur les postes. **Décision de l'auteur, 01/01/2027 : ne pas abandonner les applications du Store à distance**, garder l'idée ou trouver une autre solution qui marche ;
      - **autre voie, essai préparé le même jour** (`UpdateScanMethod`, classe `MDM_EnterpriseModernAppManagement_AppManagement01`, espace `root\cimv2\mdm\dmmap`) : demander au Microsoft Store du poste de faire ses propres mises à jour. Microsoft exige le compte système pour ces commandes (learn.microsoft.com, « Using PowerShell scripting with the WMI Bridge Provider ») : c'est celui que nous utilisons déjà. Avantage attendu : rien n'est imposé aux comptes qui n'ont pas l'application. Limites annoncées par un essai publié (oddsandendpoints.co.uk) : une application installée pour un utilisateur ne se met à jour que s'il est connecté, et la commande ne rend aucun résultat par logiciel ;
      - **essai du 01/01/2027, 12:26, sur le poste de test : demande acceptée** (retour 0, dernière erreur 0, session ouverte, aucune stratégie sur le Store), **mais aucun paquet n'a changé en dix minutes**. On ne peut pas conclure : le poste était peut-être déjà à jour. **Suite, idée de l'auteur** : refaire l'essai là où il y a du vieux, sur la machine virtuelle, avec un point de contrôle avant et quelques minutes d'observation sans rien demander, pour ne pas attribuer à l'essai une mise à jour faite par Windows seul. Un vieux logiciel classique (VLC par exemple) ne prouverait rien ici : il ne passe pas par le Store ;
      - **essai du 01/01/2027, 12:42, machine virtuelle : ÇA MARCHE.** Quatre minutes de témoin sans aucun changement, demande acceptée, puis `MicrosoftCorporationII.WinAppRuntime.Singleton` 6000.519 → 8002.7 environ une minute plus tard. Un seul composant, sur une seule machine : bon signe, pas une preuve pour toutes les applications. Rien ne dit que Teams suivra. Point de contrôle gardé : « Avant essai Store 2027-01-01 12-42 » ;
      - **écrit pour la 1.15.2, bouton et textes validés par l'auteur** : « Applications du Store », dans « Logiciels du poste… » d'un poste distant. Demande au Store, cinq minutes d'observation, comparaison des versions, journal sur le poste et sur la console (`StoreDuPoste`). Passe par la même tâche temporaire sous le compte système que les mises à jour winget, et prend le même verrou. Format de demande à part : un poste plus ancien la refuse au lieu de répondre à côté. Un texte ajouté ensuite, **validé lui aussi** : « FaultTracePC y est trop ancien pour cette demande. Déploie la même version que cette console. » ;
      - **à essayer avec le vrai bouton**, sur la machine virtuelle remise à ce point de contrôle. En même temps, idée de l'auteur : y installer une ancienne version d'un logiciel qui échouait à distance et marchait dans une session. MobaXterm 26.4 est le bon candidat : son archive n'a jamais été rejouée à distance depuis la correction « tar » de la 1.15.1 ;
      - **MobaXterm 26.4 → 26.7 à distance : RÉUSSI** (01/01/2027, machine virtuelle, par WinRM et le compte système). La correction « tar » de la 1.15.1 est confirmée jusqu'au bout ;
      - **bouton du Store essayé le même jour** : confirmation, demande acceptée, cinq minutes d'observation, réponse « Rien n'a changé ». Le chemin complet fonctionne ; l'effet n'est pas encore prouvé avec le bouton, car Windows a pu faire la mise à jour pendant la préparation. **Expliqué par le relevé de 15:01** : le composant repère était déjà en 8002.7, installé à **12:46:26**, pendant le premier essai et quelques secondes après sa demande (le témoin avait commencé à 12:42). C'est donc bien la demande qui l'a mis à jour, et « Rien n'a changé » était juste : le point de contrôle n'avait pas été remis. **Refait depuis ce point de contrôle, avec le vrai bouton : RÉUSSI** (`WinAppRuntime.Singleton` 6000.519 → 8002.7, annoncé dans la fenêtre). Ce composant correspond très probablement à « Windows App Runtime 2.0 », marqué « Ne jamais mettre à jour » dans FaultTracePC sur cette machine : le Store n'en tient pas compte, comme les notes de version l'annoncent ;
      - **défaut trouvé par hasard, corrigé** : deux tests automatiques écrivaient leurs faux résultats (« [PC] A : mis à jour, 1.0 → 2.0 ») dans le vrai journal des mises à jour du PC qui lance les tests, depuis le 31/12/2026. Le journal est maintenant un paramètre obligatoire de `LogicielsDUnPosteDistant` : chaque test donne le sien. Les versions publiées n'ont jamais eu ce défaut, il ne concernait que le PC de développement ;
      - **poste « invisible » après un redémarrage** : Windows démarré à 18:52:07, gestion à distance lancée à 18:54:41, car elle est en démarrage automatique **différé**. Explication la plus probable : la console a été essayée pendant ces deux minutes et demie. Rien, dans le chemin à distance, ne dépend de l'ouverture de FaultTracePC sur le poste. Non prouvé : le message affiché à ce moment-là n'a pas été relevé. **Fait** : le message de la console le dit ;
      - **piège de réseau relevé** : le nom du poste mène à deux adresses, la vraie et celle de sa carte virtuelle VirtualBox, qui est par défaut la même sur les PC équipés de VirtualBox. Si la console en a une aussi, elle peut s'adresser à elle-même. **Confirmé le lendemain** : connexion refusée avec `0x80090322`, et l'adresse de VirtualBox appartenait bien aussi au PC de la console, qui se répondait à lui-même. Kerberos a refusé, parce que ce n'était pas la machine nommée : rien n'a été exécuté au mauvais endroit. L'autre adresse, celle du VPN, ne répondait pas. C'est aussi une cause possible, non prouvée, du déploiement refusé la veille (« partage administratif inaccessible »). **Fait** : le message d'erreur donne les adresses trouvées. **Confirmé par l'auteur, avec la 1.15.1 publiée** : VPN coupé sur sa console, la même recherche fonctionne ; VPN actif, elle échoue. Pourquoi le VPN change la réponse : **pas établi**. Claude l'avait attribué au DNS du domaine ; à tort, semble-t-il : `Resolve-DnsName -DnsOnly`, demandé VPN actif, répond que ce nom n'y existe pas (01/01/2027). Ces adresses viennent donc plutôt d'une réponse directe du réseau local (LLMNR ou NetBIOS). Les adresses ajoutées au message ont permis de le voir, mais elles sont à la fin d'un très long texte de Windows. **Écrit pour la 1.15.2, textes validés par l'auteur** : code « adresse », quand une adresse du poste est aussi celle de la console ; sinon, la première ligne du message de Windows seulement. **Vérifié par l'auteur le même jour** : message affiché avec le VPN, liste revenue sans lui. Redémarrer un poste n'y change rien ; couper le VPN, si. Le réglage DNS des cartes VirtualBox, un temps prévu, est **abandonné** : il ne corrigerait rien.
    - **Défaut constaté en relisant la fenêtre Windows Update, corrigé dans le même lot** : en anglais, « Pilote », « Logiciel », « Oui », « Non » et les tailles « Ko », « Mo », « Go » restaient en français.
    - **Claude peut maintenant compiler toute l'application avant de livrer**, fenêtres comprises, avec les bibliothèques WPF du paquet NuGet déjà présent chez l'auteur (`microsoft.windowsdesktop.app.runtime.win-x64`). Il ne peut toujours pas l'**afficher** : l'aspect se vérifie chez l'auteur.
    - **À prévoir pour 2-c** : porter le fichier des choix d'un poste à l'autre depuis la console. Le dossier étant réservé aux administrateurs, ne pas proposer de l'ouvrir dans l'Explorateur : Windows y offrirait d'ajouter des droits à l'utilisateur.
    - **Paramètres par logiciel : l'API embarquée les a** (relevé dans la projection le 31/12/2026) : `InstallOptions.AdditionalInstallerArguments` (ajoute, comme `--custom`) et `ReplacementInstallerArguments` (remplace, comme `--override`). Le fichier de configuration demandé par l'auteur est donc faisable. Pas encore essayé.
    - **Plan VALIDÉ par l'auteur le 31/12/2026** (« oui je valide ») : 2-a le moteur et le fichier des choix, 2-b la fenêtre sur le poste local, 2-c la même chose à distance, **par le compte administrateur qui sert déjà au déploiement**. Le service des postes reste en lecture seule. La question de sécurité notée plus bas est donc tranchée.
    - **Connexion à la machine virtuelle depuis l'hôte : réglée le 31/12/2026** par un mot de passe sur le compte de test. L'essai 2-M1 relancé de cette façon à 14:15 rend le code 2, « winget ne propose pas de mise à jour » : normal, GitHub CLI et 7-Zip étaient déjà à jour depuis 13:49.
    - **2-a écrit le 31/12/2026** (essayé le jour même, voir plus bas) :
      - moteur `MetteurAJourWinget` (projet Winget) : un logiciel à la fois, portée gardée, 45 minutes au plus, version relue après coup. Il n'installe jamais un logiciel absent ;
      - fichier des choix `C:\ProgramData\FaultTracePC\logiciels.json` : « Ne jamais mettre à jour », paramètres ajoutés ou remplacés. **JSON et non XML** : c'est le format de tous les autres fichiers de FaultTracePC. **Dans ce dossier et pas dans les documents** : ces paramètres sont exécutés avec les droits d'un administrateur, et le dossier est réservé aux administrateurs depuis la 1.14.1. Vide au départ, aucune exclusion livrée ;
      - **fichier illisible = rien n'est mis à jour** : le prendre pour vide mettrait à jour les logiciels exclus ;
      - `PlanMisesAJour` : la liste est établie avant de lancer, avec la raison de chaque logiciel laissé de côté (exclu, épinglé, version inconnue, déjà à jour, pas vu). Un échec n'arrête pas la suite ; un délai dépassé, si ;
      - journal `C:\ProgramData\FaultTracePC\MisesAJour`, un fichier par mois, avec les journaux des installateurs ;
      - commandes `--list-software-updates` et `--update-software <all|identifiants> --accept-package-agreements` : pour éprouver le moteur sans fenêtre, puis pour l'étape 2-c ;
      - vérifié chez Claude : 212 tests du banc réduit (moteur remplacé), moteur compilé contre la projection. **Pas encore exécuté pour de vrai.** Essai prêt : `_to_delete\Essai2a` (hors dépôt), avec PuTTY et Notepad++ ;
      - **reste à mesurer après cet essai** : un logiciel ouvert pendant sa mise à jour, un échec d'installateur, une demande de redémarrage, un logiciel installé pour un seul utilisateur, « remplacer » les paramètres. À la publication : ajouter les deux commandes aux README.
  - **Demande de l'auteur, 26/12/2026 (soir), qui REMPLACE les exclusions imposées** : GLPI-Agent et Veyon concernent son parc ; FaultTracePC est distribué ailleurs, où ces exclusions n'ont pas lieu d'être. Ce qu'il veut : cocher tout et tout se met à jour, ou cocher seulement ce qu'on veut, le reste étant exclu de fait ; pouvoir exclure le logiciel de son choix ; et pouvoir joindre un fichier (il propose XML) avec une configuration précise pour un logiciel, afin de ne pas la perdre à la mise à jour.
    - **Plan proposé** : aucune exclusion livrée d'avance ; une case par logiciel, rien de coché au départ ; « Tout cocher » ; une marque « Ne jamais mettre à jour » retenue d'une fois à l'autre et respectée par « Tout cocher » ; les paramètres d'installation par logiciel ; le tout dans un seul fichier, à copier d'une console à l'autre.
    - **Ce que winget permet** (documentation de Microsoft, page « upgrade », mise à jour le 19/07/2026, lue le 26/12/2026) : `--custom` ajoute des arguments à ceux de l'installateur, `--override` les remplace. La page ne décrit **aucun** fichier de configuration par logiciel : c'est FaultTracePC qui devra le tenir. L'équivalent dans l'API embarquée (InProcCom) reste **à vérifier**.
    - **À dire à l'utilisateur** : transmettre des paramètres ne garantit pas que la configuration survit ; cela dépend de chaque installateur, donc un essai par logiciel.
  - **Remarque de l'auteur, 26/12/2026, après la 1.14.1** : « winget ne met pas à jour les logiciels ni à distance ni sur le pc local ». C'est l'état voulu jusqu'ici : la case ne fait que LISTER, rien n'installe dans FaultTracePC. **À retenir pour l'étape 2** : elle doit couvrir aussi le poste local, pas seulement la console, avec la même liste d'exclusions et le même choix logiciel par logiciel. Go à confirmer.
  - **Ce poste est gardé volontairement en retard** par l'auteur pour les essais à distance ; si l'étape 2 fonctionne, FaultTracePC sera déployé sur davantage de postes.
- **Étape 2, demandée par l'auteur le 26/12/2026** (« si je veux mettre à jour winget sur le pc distant je fais comment ? ») : aujourd'hui, FaultTracePC ne sait que lister ; il faut ouvrir une session administrateur sur le poste. **Découpage proposé par Claude, go attendu** :
  - **2-M1 (mesure, sur la VM, point de contrôle d'abord)** : mettre à jour **un** logiciel sans risque sous le compte système, par le moteur winget embarqué (`UpgradePackageAsync`), sans PowerShell. Fait jusqu'ici seulement avec le module PowerShell 7 (étape 0b) ; jamais par la voie B ;
  - **2-a** : la liste d'exclusions, par identifiant winget, tenue dans la console, GLPI-Agent et Veyon déjà dedans ; appliquée même avec « tout mettre à jour » ;
  - **2-b** : dans la console, choix logiciel par logiciel, confirmation qui nomme les logiciels et les versions, compte rendu ligne par ligne ;
  - **question de sécurité à trancher avant 2-b** : le service du poste ne fait aujourd'hui que **lire** à la demande du réseau. Lui permettre d'**installer** augmente ce que gagnerait quelqu'un qui vole le secret maître. Deux voies : une autorisation à activer poste par poste, éteinte par défaut ; ou passer par le compte administrateur qui sert déjà au déploiement, sans rien ouvrir de plus sur les postes.
- **Lot « licences » : go de l'auteur et écrit le 26/12/2026** (construction, publication et CI à faire chez l'auteur) :
  - `THIRD-PARTY-NOTICES.txt` refait : capteurs (avec l'adresse du code source de la version exacte livrée), HidSharp, Mono.Posix, moteur .NET et WPF (dont les 5 fichiers sous conditions Microsoft), winget, C#/WinRT ;
  - nouveau dossier `licences/` : `MPL-2.0.txt`, `LibreHardwareMonitor-NOTICES.txt`, `DiskInfoToolkit-NOTICES.txt` (copiés des dépôts, au commit indiqué par chaque paquet NuGet), `HidSharp-LICENSE.txt` (copié du paquet). **Découvert en les lisant** : LibreHardwareMonitorLib et RAMSPDToolkit-NDD contiennent des modules PawnIO compilés, sous LGPL 2.1 ; DiskInfoToolkit reprend du code de CrystalDiskInfo (MIT) : tous deux sont cités ;
  - à la publication, les deux textes de .NET sont pris dans le paquet du moteur réellement embarqué (cible `LicencesDotNet` de `FaultTracePC.App.csproj`) : rien à recopier à chaque mise à jour mensuelle ; `winget-NOTICE.txt` passe dans `licences\` ;
  - **garde-fous** : `build/publish.ps1` s'arrête si une bibliothèque livrée n'est pas citée avec sa version, ou si un texte manque ; `LicencesTests.cs` (2 tests) fait échouer la CI si une version change dans un `.csproj` sans mise à jour des avis. Conséquence : monter la version d'un capteur, de winget ou de C#/WinRT demandera de mettre à jour ce fichier ;
  - une ligne ajoutée à la section Licence des deux README ;
  - vérifié chez Claude : 145 tests du banc réduit, test d'une version volontairement fausse (il échoue bien), cible `LicencesDotNet` essayée sur un petit projet (présente, manquante, sans moteur). **Non essayé** : la partie PowerShell de `publish.ps1` (pas de PowerShell chez Claude) ;
  - **confirmé le 26/12/2026** : construction de l'auteur sans erreur, 1 227 tests sur 1 227 ; `publish.ps1` affiche « tous les composants livrés sont cités, textes présents », 7 textes dans `licences` ; commit `d911c5b`, « Compilation et tests » n° 413 et « Construction de l'installeur » n° 56 verts (le MSI se construit donc avec winget et les licences) ;
  - **Mono.Posix.NETStandard résolu** : l'auteur a ouvert l'adresse donnée par le paquet et transmis le fichier LICENSE de Mono — MIT pour le moteur et les bibliothèques, BSD pour quelques parties, dont minizip (licence Info-ZIP). Livré tel quel : `licences/Mono-LICENSE.txt`.
- **Lot 1 terminé.** Restent à mesurer, sans urgence : la réponse de winget quand **aucune** mise à jour n'existe, et quand **la source est injoignable** (dans la VM, carte réseau déconnectée) — les tests de ces cas utilisent des phrases d'exemple. Au parc (02/11) : le module `Microsoft.WinGet.Client` sous SYSTEM, pour un lot ultérieur.
- **Mesure hors ligne, 26/10/2026** (VM propre, carte Ethernet désactivée, PowerShell administrateur, `cmd /c "winget upgrade --scope machine --disable-interactivity --accept-source-agreements > winget_horsligne.txt 2>&1"`) :
  - **code de sortie `-1978335157` = `0x8A15004B`**, `APPINSTALLER_CLI_ERROR_FAILED_TO_OPEN_ALL_SOURCES`, « Failed to open one or more sources » (table des codes de winget, reprise par la base de connaissances FileWave ; la page Microsoft elle-même n'a pas été relue ce jour-là). Le lot 1b le range bien en **échec**, avec ce code ;
  - **l'animation d'attente EST dans le fichier** (`- \ | /` répété), alors qu'elle n'y était pas en ligne : la règle du lecteur qui rejoue les retours chariot n'était donc pas superflue. Caractère exact qui sépare les images de l'animation (retour chariot ou retour arrière) : **non confirmé** sur le texte collé — octets demandés à l'auteur (`Format-Hex`) ;
  - le message est **en anglais** sur une VM en français : « Failed when opening source(s); try the 'source reset' command if the problem persists. ». Le rapport le cite tel quel ;
  - **à proposer avant la publication** : ce conseil de winget (« source reset ») est trompeur quand la cause est l'absence d'Internet ou le filtrage — une phrase d'explication pour ce code précis serait plus utile au lecteur. **Décidé le même jour**, texte de l'auteur : « winget n'a pas pu joindre sa source : pas d'accès à Internet, ou accès filtré. Réessayer avec une connexion qui l'autorise. »
  - **Octets confirmés par `Format-Hex`** (330 octets) : vingt images `0D 20 20 20 <car> 20` (`\r`, trois espaces, `- \ | /`, un espace), puis `0D` et 120 espaces, puis `0D` et le message, puis `0D 0A`. C'est donc bien le **retour chariot** : le lecteur ramène la sortie à sa seule phrase.
- **Lot 1e, 26/10/2026 — le cas hors ligne dans le code** (go de l'auteur pour le texte) :
  - `LecteurWingetTests.cs` : la capture hors ligne reconstruite **octet pour octet** d'après le vidage (un test vérifie ses 330 octets), et un test : aucun tableau, une seule ligne non vide — la phrase de winget ;
  - `WingetCollectorTests.cs` : cette capture avec le code `-1978335157` donne **échec**, `0x8A15004B`, et la phrase exacte ;
  - `MisesAJourLogiciels.cs` : `Explication(code)` — pour `0x8A15004B` seulement, la phrase de l'auteur est ajoutée à la raison ; pour tout autre code, **rien** (pas d'explication inventée) ; deux tests dans `MisesAJourLogicielsTests.cs` ;
  - `LecteurWinget.cs` : commentaire mis à jour (la mesure hors ligne).
  - **Trouvé en préparant ce lot** : le commentaire de `LecteurWinget.cs` mis à jour lors des « tests sur les captures réelles » **n'avait jamais atteint le dépôt** — le fichier sur le poste était resté celui du premier envoi. Cause probable : le second envoi réutilisait le même chemin de dépôt intermédiaire que le premier, et c'est l'ancienne copie qui a été écrite. Seul ce commentaire était touché (vérifié par empreintes : tous les autres fichiers du point 15 sur le poste sont identiques à ceux de Claude). Corrigé par ce lot ; désormais chaque envoi passe par un chemin neuf, et les empreintes sont comparées après écriture.
  - **Vérifié** : 90 cas sur 90 dans l'environnement de Claude (tests winget, `RenduAnglaisTests`, `TraductionTests`).

- **Incident sans conséquence pendant la mesure** : le résultat a été recollé par erreur dans PowerShell ; chaque ligne a été lue comme une commande. Une seule a lancé un programme (`Ollama version …` → « unknown command »), sans effet. À retenir pour les procédures : donner les commandes une par une, et rappeler de ne coller que la commande.

---

## Points 72 à 78 — ce que la 1.6.1 a montré à son tour

Même méthode, même jour : un rapport produit par la version qu'on vient de publier, relu ligne à ligne. Sept points de plus, dont **deux créés par la 1.6.1 elle-même** — c'est le prix d'une version qui change la structure des conclusions, et il vaut mieux le payer tout de suite.

**72 — La phrase de comptage était en double, et la première était fausse. FAIT le 18/09/2026.**

La carte des 20 réinitialisations de contrôleur portait « Le journal Windows en contient davantage », qui se lit « il y en a plus de 20 ». **Rien ne l'établit.** Ce qui a buté sur le plafond, c'est la CATÉGORIE ; rien ne dit que la coupe a touché ces 20-là plutôt que les 479 autres. La phrase suivante disait déjà la chose correcte. Les deux fusionnent en une, qui ne parle que du total de la catégorie.

**73 — Une désinstallation affirmée sur une absence de preuve. FAIT le 18/09/2026.**

« MicrosoftEdgeUpdate.exe (27 crashs) — ce logiciel ne figure plus parmi les programmes installés », écrit pendant que **six processus `msedge` tournaient, listés dans le même rapport**. Deux fautes cumulées : la correspondance échouait sur un espace entre « Microsoft Edge » et « MicrosoftEdgeUpdate » ; et l'absence de la liste des programmes installés était présentée comme une preuve, alors que les composants de Windows, les applications du Microsoft Store et les logiciels portables n'y figurent pas. La comparaison se fait désormais sur les lettres et les chiffres seulement, et le texte dit ce qu'il constate sans conclure au-delà.

**74 — Les services en échec étaient comptés, pas nommés. FAIT le 18/09/2026.**

« Échecs de services Windows répétés (29) », suivi de « Consulter le détail dans la section Événements ». Le logiciel avait les 29 événements sous la main, chacun portant le service dans ses **données** — lues là, jamais dans la phrase du message, qui est traduite. C'est le reproche exact du thème de la 1.6.0, revenu sur une autre règle.

**75 — Les deux moitiés de la réponse n'étaient pas collées. FAIT le 18/09/2026.**

Un événement `Ntfs 55` nommait « le volume D: » ; la lecture du registre proposait, deux cartes plus loin, « D: (Kingston DataTraveler 3.0 USB Device) ». Le rapprochement n'est écrit que si la lettre est citée par les événements de cette carte, que le support est amovible et qu'il n'est pas monté aujourd'hui — et il est annoncé comme une piste plus serrée, jamais comme une preuve.

**76 — Deux services couvrant 28 échecs sur 29 étaient déclarés « dispersés ». FAIT le 18/09/2026.**

Le seuil demandait qu'**un seul** service pèse la moitié. `GLPI Agent` 14 fois, `TmWSCSvc` 14 fois, un troisième 1 fois : aucun n'atteignait la moitié, et le rapport concluait « aucun ne domine, ce qui désigne plutôt le système » en renvoyant vers `sfc` et `DISM` — **pour deux agents tiers**. La règle compte désormais combien de services il faut réunir pour couvrir les quatre cinquièmes : un ou deux, on les nomme ; trois ou plus, la dispersion est réelle.

**77 — Le point 65 avait ramené le mélange par une autre porte. FAIT le 18/09/2026.**

L'alerte de la surveillance temps réel citait « le volume D: » et se retrouvait collée à la carte du **port de contrôleur SATA**. La faute n'était pas dans la fusion des doublons : le point 65 a changé le sens de l'identifiant `disk_event`, qui désignait LA carte des erreurs disque et désigne désormais **la première nature présente**. Une leçon à retenir pour la suite : *changer le sens d'un identifiant partagé déplace le problème au lieu de le résoudre, tant qu'on n'a pas cherché qui d'autre s'y appuie.*

**78 — Un service qui ne démarre pas et un service qui meurt étaient dits pareil. FAIT le 18/09/2026.**

`7000`/`7001` — « n'a pas pu démarrer » — et `7031`/`7034` — « s'est terminé de manière inattendue » — ne se regardent pas au même endroit : le premier renvoie à son inscription et à son fichier, le second à son propre journal. La distinction se lit sur l'**identifiant** de l'événement, jamais sur sa phrase.

Et une règle posée par l'auteur ce jour-là, qui vaut au-delà de ce point : **« mettre en avant l'attention que l'utilisateur doit apporter, pas obligatoirement la solution quand il n'y en a pas »** — le logiciel doit valoir pour toutes les machines, pas décrire celle qui a servi à trouver le défaut.

### 1.6.1 — points 65 à 71, le lendemain de la 1.6.0

Thème : **ce qu'un rapport affirme, il doit pouvoir le soutenir.**

Sept points, tous nés du même geste : l'auteur envoie deux rapports de la 1.6.0 tout juste publiée, un dans chaque langue, sur deux machines **saines**. Sur une machine saine, tout ce que le logiciel signale est un faux positif — et c'est ce qui rend ces deux rapports plus utiles qu'une machine en panne.

| # | Ce qui n'allait pas | Constaté sur |
|---|---|---|
| 65 ✔ | un service à la demande arrêté signalé comme devant tourner (`NlaSvc`) | les deux machines, 18/09 |
| 66 ✔ | une carte Wi-Fi Direct virtuelle comptée comme carte sans fil — défaut latent | relecture du code, 18/09 |
| 67 ✔ | états et modes de démarrage des services affichés en anglais dans le rapport français | poste de l'auteur, 18/09 |
| 68 ✔ | `afd.sys : 10.0.26100.8875 → 10.0.26100.8875` — une date de fichier prise pour une mise à jour | poste de l'auteur, 18/09 |
| 69 ✔ | « Erreurs disque répétées (500) » — 500 était le plafond de collecte, pas un décompte | poste de l'auteur, 18/09 |
| 70 ✔ | une seule carte pour un support débranché, un port de contrôleur et un volume | poste de l'auteur, 18/09 |
| 71 ✔ | un support débranché ne pouvait être désigné que par un numéro qui ne vaut plus rien | poste de l'auteur, 18/09 |

Les points **65 à 69** sont des corrections, livrées sans qu'il soit besoin de les demander. Les points **70 et 71** sont deux ajouts, décidés le 18/09/2026 après la question « c'est des erreurs de clé USB ? » — question à laquelle le rapport ne permettait pas de répondre.

Deux d'entre eux valaient plus que leur apparence :

- Le **68** n'était pas un défaut d'affichage. La liste des pilotes changés alimente le point 55 : une fausse mise à jour y disculpait un pilote qui n'avait jamais été remplacé.
- Le **69** touche à ce que ce logiciel promet. Un plafond présenté comme une mesure fausse l'appréciation de la gravité dans les deux sens, et aucune relecture du rapport ne pouvait le détecter — le chiffre avait l'air d'un chiffre.

Les sept points sont livrés, en quatre lots du 18/09/2026, chacun compilé et testé avant le suivant. Le projet passe de 468 à **513 tests**.

Ce que la version change, en une phrase : **le logiciel ne signale plus d'anomalie sur une machine saine, et ne présente plus une limite technique comme un fait mesuré.**

### 1.7.0 — le parc entre dans le logiciel

Thème : **ce que l'administrateur fait à la main sur trente postes, l'outil doit savoir le faire et s'en souvenir.**

| # | Ce qui manque | Pourquoi maintenant |
|---|---|---|
| 64 | le déploiement se fait par un script distribué à part | quatre lots : la liste des postes, la vérification sans modification, le déploiement réel, le journal et la reprise |
| 43 | la console affiche les alertes et les oublie | un poste réimagé repart vierge ; on perd la preuve qu'il chauffait depuis six mois, au moment où elle servirait à le faire remplacer |
| 46 | `/api/flight` existe dans le service et personne ne l'appelle | après une coupure, voir ce que le poste a enregistré dans ses dernières minutes sans s'y rendre |

Les trois sont livrables séparément, et les trois vivent **sur la console, pas sur les postes** — c'est ce qui en fait une version cohérente. Le script publié sur palisser.fr n'est pas abandonné : il devient le moteur du point 64 et reste utilisable seul.

Cette version est volontairement tenue à l'écart de la 1.6.0 : son thème est l'action sur un parc, pas la qualité d'un rapport. Les mélanger aurait fait une version qui ne raconte rien.

## La question qui devrait décider de l'ordre

Ce découpage suppose que la localisation vient en premier. Ce n'est vrai que si rien d'autre n'a de date.

**Or la 1.3 attend un signal qui n'est pas venu** — le README anglais est en ligne depuis ce matin. Pendant ce temps, un déploiement de parc à la rentrée, lui, aurait une date.

Si tu comptes déployer sur ton établissement en septembre, alors le bloc **token + ACL + script GPO** (13, 14, 27) devient prioritaire sur la localisation, et devrait passer devant — la 1.3 deviendrait le déploiement, la 1.4 le texte.

C'est le calendrier qui doit trancher, pas les numéros de version.

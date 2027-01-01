using FaultTracePC.Core;

namespace FaultTracePC.App;

/// <summary>
/// Libellés de l'interface, destinés au XAML.
///
/// POURQUOI CETTE CLASSE EXISTE
/// Le XAML ne peut pas appeler <c>Lang.T(fr, en)</c> : c'est du balisage, pas du
/// code. Il sait en revanche lire une propriété statique — <c>{x:Static loc:L.X}</c>.
/// Chaque libellé est donc une propriété d'une ligne, avec les deux langues côte à
/// côte, exactement comme partout ailleurs dans le logiciel. Aucun système de clés
/// à maintenir en parallèle du texte, et rien qui puisse « manquer » en silence :
/// une propriété absente ne compile pas.
///
/// UNE LIMITE À CONNAÎTRE
/// <c>{x:Static}</c> est résolu à la CONSTRUCTION de la fenêtre. Changer de langue
/// en cours d'exécution n'affecte donc pas une fenêtre déjà ouverte : il faut la
/// rouvrir. C'est sans conséquence au démarrage, puisque Lang.Initialize s'exécute
/// dans App.OnStartup, avant la création de la première fenêtre.
/// </summary>
public static class L
{
    // ---------------------------------------------------------------- fenêtre principale
    public static string MainTitle => Lang.T("FaultTracePC — Diagnostic de pannes Windows",
                                             "FaultTracePC — Windows fault diagnosis");
    public static string MainTagline => Lang.T(
        "Trouver la cause d'une panne Windows 10/11 — scan post-mortem et surveillance temps réel",
        "Find the cause of a Windows 10/11 failure — post-mortem scan and real-time monitoring");
    public static string MainAboutTip => Lang.T("Version installée et informations utiles au dépannage",
                                                "Installed version and information useful for troubleshooting");

    public static string MainScan => Lang.T("🔍  Analyser cette machine", "🔍  Analyse this machine");
    public static string MainMonitor => Lang.T("📡  Surveillance temps réel", "📡  Real-time monitoring");
    public static string MainMonitorTip => Lang.T(
        "Installe/désinstalle le service boîte noire : journal continu (températures, mémoire, événements) écrit sur disque pour retrouver les secondes précédant un crash. Moins de 1 % de CPU.",
        "Installs/removes the flight recorder service: a continuous log (temperatures, memory, events) written to disk so the seconds before a crash can be recovered. Less than 1% CPU.");
    public static string MainLive => Lang.T("📈  Voir en direct", "📈  Watch live");
    public static string MainLiveTip => Lang.T(
        "Ouvre le visualiseur du journal : relevés en direct (CPU, températures), historique sur plusieurs jours, données brutes, bascule °C/°F.",
        "Opens the log viewer: live readings (CPU, temperatures), history over several days, raw data, °C/°F toggle.");
    public static string MainNetwork => Lang.T("🌐  Réseau", "🌐  Network");
    public static string MainNetworkTip => Lang.T(
        "Mode réseau de cette machine : Local (rien d'exposé) ou Client (télémétrie et rapports en lecture seule, réservés aux adresses privées munies du token).",
        "Network mode of this machine: Local (nothing exposed) or Client (read-only telemetry and reports, restricted to private addresses holding the token).");
    public static string MainFleet => Lang.T("🖥  Parc", "🖥  Fleet");
    public static string MainFleetTip => Lang.T(
        "Console maître : état temps réel et rapports de toutes tes machines clientes.",
        "Master console: live state and reports of all your client machines.");
    public static string MainGuided => Lang.T("🧭  Je ne sais pas ce que j'ai", "🧭  I don't know what's wrong with it");
    public static string MainGuidedTip => Lang.T(
        "Assistant guidé : point de restauration, analyse, réparations sans risque, puis vérification. Une conclusion en une phrase, et les actions qui demandent ton accord proposées une par une. Peut contacter Internet : Windows télécharge des fichiers sains si son image est abîmée, et l'analyse d'un écran bleu par WinDbg télécharge les symboles de Microsoft.",
        "Guided assistant: restore point, analysis, risk-free repairs, then a re-check. One sentence of conclusion, and the actions needing your agreement offered one at a time. May contact the Internet: Windows downloads healthy files if its image is damaged, and the WinDbg analysis of a blue screen downloads Microsoft symbols.");
    public static string MainTools => Lang.T("🧰  Outils", "🧰  Tools");
    public static string MainToolsTip => Lang.T(
        "Boîte à outils de réparation : désinstaller une mise à jour Windows, réinitialiser Windows Update, sfc/DISM/chkdsk, diagnostic mémoire… à un clic, dans une fenêtre PowerShell visible.",
        "Repair toolbox: uninstall a Windows update, reset Windows Update, sfc/DISM/chkdsk, memory diagnostic… one click each, in a visible PowerShell window.");

    public static string MainPeriod => Lang.T("Période :", "Period:");
    public static string MainDays7 => Lang.T("7 jours", "7 days");
    public static string MainDays30 => Lang.T("30 jours", "30 days");
    public static string MainDays90 => Lang.T("90 jours", "90 days");
    public static string MainDriverInventory => Lang.T("Inventaire des pilotes", "Driver inventory");
    // Libellé cité par le rapport et par le moteur de règles — voir docs/GLOSSAIRE_EN.md.
    public static string MainDeepAnalysis => Lang.T("Analyse profonde (WinDbg)", "Deep analysis (WinDbg)");
    public static string MainDeepAnalysisTip => Lang.T(
        "Exécute !analyze -v sur les 5 derniers dumps via CDB pour nommer le pilote fautif. Nécessite WinDbg (winget install Microsoft.WinDbg) ; ignoré proprement s'il est absent. Contacte Internet (Microsoft) pour télécharger les symboles, des fichiers qui servent à nommer le pilote.",
        "Runs !analyze -v on the last 5 dumps through CDB to name the faulting driver. Requires WinDbg (winget install Microsoft.WinDbg); skipped cleanly if absent. Contacts the Internet (Microsoft) to download the symbols, files used to name the driver.");
    // Point 140 (26/12/2026) : oubliée le 21/12. « peut » : sans WinDbg ou sans écran bleu à
    // analyser, rien n'est contacté.
    public static string MainDeepInternet => Lang.T("🌐 peut contacter Internet (Microsoft)", "🌐 may contact the Internet (Microsoft)");

    // Point 15, lot 1d : la case qui autorise winget à contacter Internet.
    public static string MainSoftwareUpdates => Lang.T("Mises à jour des logiciels (winget)", "Software updates (winget)");
    public static string MainSoftwareUpdatesTip => Lang.T(
        "Demande à winget quels logiciels ont une version plus récente, et le dit dans le rapport — notamment sur la carte d'une application qui plante. Contacte Internet (la source winget) : décoché par défaut. N'installe rien. Ajoute jusqu'à deux minutes à l'analyse.",
        "Asks winget which programs have a newer version, and says so in the report — notably on the card of an application that crashes. Contacts the Internet (the winget source): unticked by default. Installs nothing. Adds up to two minutes to the analysis.");

    public static string MainReady => Lang.T(
        "Prêt. Lance l'analyse pour examiner dumps, journaux d'événements, fiabilité et état matériel.",
        "Ready. Start the analysis to examine dumps, event logs, reliability and hardware state.");
    public static string MainFooterTip => Lang.T(
        "Diagnostic des pannes, boîte noire temps réel, alertes préventives, console de parc et aide à la réparation.",
        "Fault diagnosis, real-time flight recorder, preventive alerts, fleet console and repair assistance.");

    public static string MainCheckUpdates => Lang.T("🔄 Vérifier les mises à jour", "🔄 Check for updates");
    public static string MainCheckUpdatesTip => Lang.T(
        "Interroge la page des versions publiées sur GitHub. FaultTracePC n'installe jamais rien tout seul : il te dit ce qui existe, tu décides. Contacte Internet.",
        "Queries the published releases page on GitHub. FaultTracePC never installs anything by itself: it tells you what exists, you decide. Contacts the Internet.");
    // Point 15, avertissement Internet (validé par l'auteur le 21/12/2026) : mentions affichées
    // à côté d'une case tant qu'elle est cochée.
    public static string MainAtStartupInternet => Lang.T("🌐 contactera Internet (GitHub)", "🌐 will contact the Internet (GitHub)");
    public static string MainWingetInternet => Lang.T("🌐 contactera Internet", "🌐 will contact the Internet");
    public static string MainAtStartup => Lang.T("au démarrage", "at startup");
    public static string MainAtStartupTip => Lang.T(
        "Décoché par défaut : sans cette case, FaultTracePC ne cherche jamais de nouvelle version de lui-même. À laisser décoché sur un poste d'établissement si les sorties réseau sont contrôlées.",
        "Unticked by default: without this box, FaultTracePC never looks for a new version on its own. Leave it unticked on a managed machine if outbound traffic is controlled.");

    public static string MainRunRepair => Lang.T("🛠  Lancer la réparation", "🛠  Run the repair");
    public static string MainRunRepairTip => Lang.T(
        "Exécute le script PowerShell de réparation généré par le dernier scan (tests en lecture seule automatiques, actions avec confirmation O/N).",
        "Runs the PowerShell repair script produced by the last scan (read-only checks automatic, actions with a Y/N confirmation).");
    public static string MainPdf => Lang.T("📑  PDF", "📑  PDF");
    public static string MainPdfTip => Lang.T(
        "Crée un PDF du dernier rapport, à la demande uniquement — aucun PDF n'est généré automatiquement. Le document contient le rapport COMPLET, détails techniques inclus, pour être joint à un ticket ou transmis à un réparateur.",
        "Creates a PDF of the last report, on demand only — no PDF is ever generated automatically. The document holds the COMPLETE report, technical detail included, to attach to a ticket or hand to a repairer.");
    public static string MainOpenReport => Lang.T("📄  Ouvrir le dernier rapport", "📄  Open the last report");

    // ---------------------------------------------------------------- boîte à outils
    //
    // ATTENTION : onze de ces libellés sont CITÉS mot pour mot par le rapport HTML
    // (« bouton 🧰 Tools, puis : “💽 Check the system drive (read-only)” »). Ils sont
    // figés dans docs/GLOSSAIRE_EN.md. Les changer ici sans changer le rapport ferait
    // chercher un bouton qui n'existe pas.
    public static string ToolTitle => Lang.T("FaultTracePC — Boîte à outils de réparation",
                                             "FaultTracePC — Repair toolbox");
    public static string ToolHeader => Lang.T(
        "🧰 Boîte à outils — chaque action s'exécute dans une fenêtre PowerShell visible",
        "🧰 Toolbox — every action runs in a visible PowerShell window");

    public static string ToolGrpBefore => Lang.T(" Avant toute réparation ", " Before any repair ");
    public static string ToolBeforeText => Lang.T(
        "Un point de restauration permet de revenir en arrière si une réparation tourne mal. C'est trente secondes, et c'est le seul filet de sécurité qui existe.",
        "A restore point makes it possible to go back if a repair turns out badly. It takes thirty seconds, and it is the only safety net there is.");
    public static string ToolRestorePoint => Lang.T("💾 Créer un point de restauration", "💾 Create a restore point");
    public static string ToolRestorePointTip => Lang.T(
        "Crée un point de restauration système nommé « FaultTracePC — avant réparation ».",
        "Creates a system restore point named “FaultTracePC — before repair”.");
    public static string ToolOpenRestore => Lang.T("↩ Ouvrir la restauration du système", "↩ Open System Restore");
    public static string ToolOpenRestoreTip => Lang.T(
        "Ouvre l'assistant Windows pour revenir à un point de restauration existant.",
        "Opens the Windows wizard to roll back to an existing restore point.");

    public static string ToolGrpSpace => Lang.T(" Libérer de l'espace disque ", " Free up disk space ");
    public static string ToolSpaceText => Lang.T(
        "Ces nettoyages récupèrent des gigaoctets réels — contrairement au « nettoyage de registre », qui ne libère rien et casse parfois des choses.",
        "These cleanups recover real gigabytes — unlike “registry cleaning”, which frees nothing and sometimes breaks things.");
    public static string ToolWhereSpace => Lang.T("📊 Où est passée la place ?", "📊 Where did the space go?");
    public static string ToolWhereSpaceTip => Lang.T(
        "Mesure l'espace occupé par les composants Windows, les temporaires, la corbeille et Windows.old.",
        "Measures the space taken by the Windows components, temporary files, the recycle bin and Windows.old.");
    public static string ToolCleanComponents => Lang.T("🧹 Purger les composants Windows obsolètes",
                                                       "🧹 Purge obsolete Windows components");
    public static string ToolCleanComponentsTip => Lang.T(
        "DISM /StartComponentCleanup : supprime les anciennes versions des composants remplacés par les mises à jour. Récupère souvent plusieurs Go.",
        "DISM /StartComponentCleanup: removes the old versions of components replaced by updates. Often recovers several GB.");
    public static string ToolCleanTemp => Lang.T("🗑 Vider les fichiers temporaires", "🗑 Empty the temporary files");
    public static string ToolCleanTempTip => Lang.T(
        "Vide %TEMP% et le dossier Temp de Windows (les fichiers en cours d'utilisation sont ignorés).",
        "Empties %TEMP% and the Windows Temp folder (files in use are skipped).");
    public static string ToolDiskCleanup => Lang.T("🧰 Nettoyage de disque Windows", "🧰 Windows Disk Cleanup");
    public static string ToolDiskCleanupTip => Lang.T(
        "Ouvre l'outil intégré, avec les options système (Windows.old, anciennes mises à jour).",
        "Opens the built-in tool, with the system options (Windows.old, old updates).");

    public static string ToolGrpStartup => Lang.T(" Démarrage, sécurité et réseau ", " Startup, security and network ");
    public static string ToolStartupApps => Lang.T("🚀 Programmes lancés au démarrage", "🚀 Programs launched at startup");
    public static string ToolStartupAppsTip => Lang.T(
        "Liste ce qui se lance au démarrage (registre, dossier Démarrage) — la vraie cause d'un PC lent à démarrer. Lecture seule.",
        "Lists what starts with Windows (registry, Startup folder) — the real cause of a slow-booting PC. Read-only.");
    public static string ToolQuickScan => Lang.T("🛡 Analyse rapide Microsoft Defender", "🛡 Microsoft Defender quick scan");
    public static string ToolQuickScanTip => Lang.T(
        "Start-MpScan -ScanType QuickScan : quelques minutes, sans redémarrage.",
        "Start-MpScan -ScanType QuickScan: a few minutes, no restart.");
    public static string ToolFullScan => Lang.T("🛡 Analyse complète (longue)", "🛡 Full scan (long)");
    public static string ToolFullScanTip => Lang.T("Analyse complète du système : peut durer plus d'une heure.",
                                                   "Full system scan: can take more than an hour.");
    public static string ToolThreats => Lang.T("📜 Menaces détectées récemment", "📜 Threats detected recently");
    public static string ToolThreatsTip => Lang.T(
        "Historique des détections de Microsoft Defender et état de la protection.",
        "History of Microsoft Defender detections and protection status.");
    public static string ToolNetReset => Lang.T("🌐 Réinitialiser la pile réseau", "🌐 Reset the network stack");
    public static string ToolNetResetTip => Lang.T(
        "netsh winsock reset + réinitialisation IP + vidage du cache DNS. Nécessite un redémarrage.",
        "netsh winsock reset + IP reset + DNS cache flush. Requires a restart.");
    public static string ToolBatteryReport => Lang.T("🔋 Rapport de batterie détaillé", "🔋 Detailed battery report");
    public static string ToolBatteryReportTip => Lang.T(
        "powercfg /batteryreport : historique complet de capacité et d'autonomie.",
        "powercfg /batteryreport: full history of capacity and runtime.");
    public static string ToolResMon => Lang.T("📈 Moniteur de ressources", "📈 Resource Monitor");
    public static string ToolResMonTip => Lang.T(
        "Ouvre l'outil Windows : processeur, disque, réseau et mémoire par processus, en direct.",
        "Opens the Windows tool: CPU, disk, network and memory per process, live.");

    public static string ToolGrpUpdate => Lang.T(" Mise à jour Windows qui s'est mal passée ",
                                                 " A Windows update that went wrong ");
    public static string ToolUpdateText => Lang.T(
        "Démarche recommandée : 1) désinstaller la mise à jour fautive ci-dessous · 2) si Windows Update lui-même est cassé, réinitialiser ses composants · 3) en dernier recours, réparation sur place.",
        "Recommended order: 1) uninstall the offending update below · 2) if Windows Update itself is broken, reset its components · 3) as a last resort, an in-place repair.");
    public static string ToolColType => Lang.T("Type", "Type");
    public static string ToolColInstalled => Lang.T("Installée le", "Installed on");
    public static string ToolRefresh => Lang.T("🔄 Actualiser la liste", "🔄 Refresh the list");
    public static string ToolUninstallUpdate => Lang.T("🗑 Désinstaller la mise à jour sélectionnée",
                                                       "🗑 Uninstall the selected update");
    public static string ToolUninstallUpdateTip => Lang.T(
        "wusa /uninstall /kb:… — Windows demandera un redémarrage. La mise à jour se réinstallera ensuite via Windows Update, sauf si elle est mise en pause.",
        "wusa /uninstall /kb:… — Windows will ask for a restart. The update will reinstall later through Windows Update, unless it is paused.");
    public static string ToolResetWu => Lang.T("♻ Réinitialiser les composants Windows Update",
                                               "♻ Reset the Windows Update components");
    public static string ToolResetWuTip => Lang.T(
        "Arrête les services, purge SoftwareDistribution et catroot2 (caches de téléchargement), redémarre les services.",
        "Stops the services, purges SoftwareDistribution and catroot2 (download caches), restarts the services.");
    public static string ToolInPlace => Lang.T("🩹 Réparation sur place (réinstaller Windows sans perte)",
                                               "🩹 In-place repair (reinstall Windows without losing anything)");
    public static string ToolInPlaceTip => Lang.T(
        "Ouvre Paramètres → Récupération : « Résoudre les problèmes à l'aide de Windows Update » réinstalle la même version en conservant fichiers et applications. Windows est téléchargé depuis Internet (Windows Update).",
        "Opens Settings → Recovery: “Fix problems using Windows Update” reinstalls the same version while keeping files and applications. Windows is downloaded from the Internet (Windows Update).");
    public static string ToolFindUpdates => Lang.T("⬇ Rechercher et installer les mises à jour (optionnelles et pilotes inclus)",
                                                   "⬇ Find and install updates (optional and driver updates included)");
    public static string ToolFindUpdatesTip => Lang.T(
        "Ouvre la fenêtre de mise à jour : liste tout ce qui est disponible, y compris les mises à jour optionnelles et les pilotes que la page Paramètres masque. La recherche contacte Internet (Microsoft Update). Sans les pilotes, un poste rattaché à un serveur de mises à jour interne (WSUS) interroge ce serveur à la place.",
        "Opens the update window: lists everything available, including the optional updates and drivers the Settings page hides. The search contacts the Internet (Microsoft Update). Without drivers, a machine attached to an internal update server (WSUS) queries that server instead.");

    public static string ToolGrpSoftware => Lang.T(" Mises à jour des logiciels ", " Software updates ");
    public static string ToolSoftwareText => Lang.T(
        "Voir les logiciels de ce poste qui ont une version plus récente, et mettre à jour ceux que tu choisis.",
        "See which programs on this machine have a newer version, and update the ones you choose.");
    public static string ToolSoftware => Lang.T("📦 Mettre à jour les logiciels…", "📦 Update the programs…");

    public static string ToolGrpRepair => Lang.T(" Réparations système ", " System repairs ");
    public static string ToolSfc => Lang.T("🧪 sfc /scannow (fichiers système)", "🧪 sfc /scannow (system files)");
    public static string ToolSfcTip => Lang.T("Vérifie et répare les fichiers système Windows (~10 min).",
                                              "Checks and repairs the Windows system files (~10 min).");
    public static string ToolDismScan => Lang.T("🔍 DISM — vérifier l'image Windows", "🔍 DISM — check the Windows image");
    public static string ToolDismScanTip => Lang.T("DISM /Online /Cleanup-Image /ScanHealth (~5 min, lecture seule).",
                                                   "DISM /Online /Cleanup-Image /ScanHealth (~5 min, read-only).");
    public static string ToolDismRestore => Lang.T("🔧 DISM — réparer l'image Windows", "🔧 DISM — repair the Windows image");
    public static string ToolDismRestoreTip => Lang.T(
        "DISM /Online /Cleanup-Image /RestoreHealth (~15 min, télécharge les fichiers sains — à faire AVANT sfc si sfc échoue). Contacte Internet (Windows Update).",
        "DISM /Online /Cleanup-Image /RestoreHealth (~15 min, downloads the healthy files — do this BEFORE sfc if sfc fails). Contacts the Internet (Windows Update).");
    public static string ToolCheckDisk => Lang.T("💽 Vérifier le disque système (lecture seule)",
                                                 "💽 Check the system drive (read-only)");
    public static string ToolCheckDiskTip => Lang.T("Repair-Volume -Scan sur C: — sans redémarrage.",
                                                    "Repair-Volume -Scan on C: — no restart.");
    public static string ToolChkdsk => Lang.T("💽 Planifier chkdsk C: /f (au redémarrage)",
                                              "💽 Schedule chkdsk C: /f (at restart)");
    public static string ToolChkdskTip => Lang.T("Répare le système de fichiers au prochain redémarrage.",
                                                 "Repairs the file system at the next restart.");
    public static string ToolMemDiag => Lang.T("🧠 Diagnostic mémoire Windows (redémarre !)",
                                               "🧠 Windows Memory Diagnostic (reboots!)");
    public static string ToolMemDiagTip => Lang.T("mdsched — le PC redémarre immédiatement pour tester la RAM.",
                                                  "mdsched — the PC restarts immediately to test the RAM.");
    public static string ToolEnergy => Lang.T("⚡ Rapport d'énergie (60 s)", "⚡ Energy report (60 s)");
    public static string ToolEnergyTip => Lang.T("powercfg /energy — analyse alimentation/veille pendant 60 secondes.",
                                                 "powercfg /energy — analyses power and sleep for 60 seconds.");
    public static string ToolSmart => Lang.T("🌡 Santé des disques (SMART)", "🌡 Drive health (SMART)");
    public static string ToolSmartTip => Lang.T(
        "Get-PhysicalDisk + compteurs de fiabilité (température, usure, erreurs).",
        "Get-PhysicalDisk plus the reliability counters (temperature, wear, errors).");
    public static string ToolWinDbg => Lang.T("🐞 Installer WinDbg (analyse des dumps)",
                                              "🐞 Install WinDbg (dump analysis)");
    public static string ToolWinDbgTip => Lang.T(
        "Installe les outils de débogage Microsoft via winget. Sans eux, le code d'arrêt est lu mais le pilote fautif reste souvent anonyme. Contacte Internet (la source winget) pour le télécharger.",
        "Installs the Microsoft debugging tools through winget. Without them the stop code is read but the faulting driver often stays anonymous. Contacts the Internet (the winget source) to download it.");
    // Point 15, avertissement Internet (21/12/2026) : l'installation modifie le système —
    // confirmation préalable, comme les autres actions de la boîte à outils qui le font.
    public static string ToolWinDbgConfirm => Lang.T(
        "Installer WinDbg (outils de débogage Microsoft) ?\n\nLe poste contactera Internet (la source winget) pour le télécharger, puis l'installera. Sans lui, le code d'arrêt est lu mais le pilote fautif reste souvent anonyme.",
        "Install WinDbg (Microsoft debugging tools)?\n\nThe machine will contact the Internet (the winget source) to download it, then install it. Without it, the stop code is read but the faulting driver often stays anonymous.");
    public static string ToolLinkPower => Lang.T("🔌 Alimentation des liens (réinitialisations de contrôleur)",
                                                 "🔌 Link power management (controller resets)");
    public static string ToolLinkPowerTip => Lang.T(
        "Affiche le réglage actuel de la gestion d'alimentation des liens PCI Express et des disques, puis ouvre le panneau pour le modifier.",
        "Shows the current PCI Express link and disk power management setting, then opens the panel to change it.");

    public static string ToolGrpConsoles => Lang.T(" Consoles Windows utiles ", " Useful Windows consoles ");
    public static string ToolReliability => Lang.T("📊 Moniteur de fiabilité", "📊 Reliability Monitor");
    public static string ToolEventViewer => Lang.T("📋 Observateur d'événements", "📋 Event Viewer");
    public static string ToolWuSettings => Lang.T("🔄 Paramètres Windows Update", "🔄 Windows Update settings");
    public static string ToolDiskMgmt => Lang.T("💾 Gestion des disques", "💾 Disk Management");
    public static string ToolSysInfo => Lang.T("🖥 Informations système", "🖥 System Information");
    // Point 116 : exporter les journaux bruts, pour la personne de son choix.
    public static string ToolExportLogs => Lang.T("📤 Exporter les journaux Windows (.evtx)", "📤 Export the Windows logs (.evtx)");
    public static string ToolExportLogsTip => Lang.T(
        "Écrit les journaux de Windows dans des fichiers à confier à la personne de ton choix. Rien n'est envoyé ; une fenêtre explique d'abord ce que contiennent ces fichiers.",
        "Writes the Windows logs to files you can hand to the person of your choice. Nothing is sent; a window first explains what these files contain.");
    public static string ToolFooter => Lang.T(
        "Les actions qui modifient le système demandent confirmation. FaultTracePC étant administrateur, les fenêtres PowerShell le sont aussi.",
        "Actions that change the system ask for confirmation. Since FaultTracePC runs as administrator, the PowerShell windows do too.");

    // ---------------------------------------------------------------- surveillance en direct
    public static string MonTitle => Lang.T("FaultTracePC — Surveillance en direct", "FaultTracePC — Live monitoring");
    public static string MonHeader => Lang.T("📈 Journal de la boîte noire", "📈 Flight recorder log");
    public static string MonFahrenheit => Lang.T("Afficher en Fahrenheit (°F)", "Show in Fahrenheit (°F)");
    public static string MonNoCpuTemp => Lang.T(
        "ℹ La température CPU n'est pas exposée par les capteurs de cette machine.",
        "ℹ CPU temperature is not exposed by the sensors on this machine.");
    public static string MonTabLive => Lang.T("  En direct  ", "  Live  ");
    public static string MonLoading => Lang.T("Chargement du journal…", "Loading the log…");
    public static string MonColTime => Lang.T("Heure", "Time");
    public static string MonColCpu => Lang.T("CPU %", "CPU %");
    public static string MonColCpuTemp => Lang.T("Temp. CPU", "CPU temp.");
    public static string MonColGpuTemp => Lang.T("Temp. GPU", "GPU temp.");
    public static string MonColRam => Lang.T("RAM %", "RAM %");
    public static string MonColInfo => Lang.T("Infos (événements, processus…)", "Info (events, processes…)");
    public static string MonTabCharts => Lang.T("  Courbes  ", "  Charts  ");
    public static string MonPeriod => Lang.T("Période :", "Period:");
    public static string Mon1h => Lang.T("1 heure", "1 hour");
    public static string Mon6h => Lang.T("6 heures", "6 hours");
    public static string Mon24h => Lang.T("24 heures", "24 hours");
    public static string Mon7d => Lang.T("7 jours", "7 days");
    public static string MonCpuTempLabel => Lang.T("Température CPU", "CPU temperature");
    public static string MonGpuTempLabel => Lang.T("Température GPU", "GPU temperature");
    public static string MonMemLabel => Lang.T("Mémoire utilisée (%)", "Memory used (%)");
    public static string MonChartHint => Lang.T(
        "Survole la courbe pour lire les valeurs. Les incidents (alertes, événements) apparaissent en rouge.",
        "Hover the curve to read the values. Incidents (alerts, events) appear in red.");
    public static string MonTabHistory => Lang.T("  Historique  ", "  History  ");
    public static string MonHist24h => Lang.T("24 heures", "24 hours");
    public static string MonHist3d => Lang.T("3 jours", "3 days");
    public static string MonHist7d => Lang.T("7 jours", "7 days");
    public static string MonHist14d => Lang.T("14 jours", "14 days");
    public static string MonLoad => Lang.T("Charger", "Load");
    public static string MonColCpuAvg => Lang.T("CPU moy %", "CPU avg %");
    public static string MonColCpuMax => Lang.T("CPU max %", "CPU max %");
    public static string MonColCpuTempMax => Lang.T("T° CPU max", "CPU temp. max");
    public static string MonColGpuTempMax => Lang.T("T° GPU max", "GPU temp. max");
    public static string MonColRamMax => Lang.T("RAM max %", "RAM max %");
    public static string MonColCommitMax => Lang.T("Mém. virt. max %", "Virtual mem. max %");
    public static string MonColEvents => Lang.T("Événements", "Events");
    public static string MonTabRaw => Lang.T("  Données brutes (avancé)  ", "  Raw data (advanced)  ");
    public static string MonRefresh => Lang.T("Actualiser", "Refresh");

    // ---------------------------------------------------------------- mode réseau
    public static string NetTitle => Lang.T("FaultTracePC — Mode réseau", "FaultTracePC — Network mode");
    public static string NetHeader => Lang.T("🌐 Mode réseau de cette machine", "🌐 Network mode of this machine");
    public static string NetLocal => Lang.T(
        "Local — rien n'est exposé sur le réseau (défaut, recommandé pour un poste isolé)",
        "Local — nothing is exposed on the network (default, recommended for a standalone machine)");
    public static string NetClient => Lang.T(
        "Client — cette machine publie sa télémétrie et ses rapports en LECTURE SEULE",
        "Client — this machine publishes its telemetry and reports READ-ONLY");
    public static string NetPort => Lang.T("Port TCP :", "TCP port:");
    public static string NetSecret => Lang.T("🔑 Secret maître :", "🔑 Master secret:");
    public static string NetSecretTip => Lang.T(
        "Le secret de parc, produit une seule fois par « FaultTracePC.Cli.exe --generate-master-secret ». Cette machine s’en sert pour calculer SON jeton, puis l’oublie : elle ne l’enregistre nulle part.",
        "The fleet secret, produced once by “FaultTracePC.Cli.exe --generate-master-secret”. This machine uses it to compute ITS token, then forgets it: it is stored nowhere.");
    public static string NetMachine => Lang.T("Nom Windows :", "Windows name:");
    public static string NetMachineTip => Lang.T(
        "Le nom à inscrire dans la console de parc. C’est lui qui entre dans le calcul du jeton : un autre libellé ferait refuser l’interrogation.",
        "The name to enter in the fleet console. It is what goes into the token computation: any other label would get the query refused.");
    public static string PsClose => Lang.T("Appuyer sur Entrée pour fermer cette fenêtre",
                                          "Press Enter to close this window");
    public static string NetApply => Lang.T("Appliquer", "Apply");
    public static string NetTokenPresent => Lang.T(
        "Un jeton est en place sur cette machine — laisser le champ vide le conserve.",
        "A token is in place on this machine — leaving the field empty keeps it.");
    public static string NetTokenAbsent => Lang.T(
        "Aucun jeton sur cette machine : le secret maître est nécessaire pour en calculer un.",
        "No token on this machine: the master secret is needed to compute one.");
    public static string NetFileProtected => Lang.T(
        "remote.json est réservé à SYSTEM et aux administrateurs.",
        "remote.json is restricted to SYSTEM and administrators.");
    public static string NetFileOpen => Lang.T(
        "⚠ remote.json n’est pas encore protégé — il le sera au prochain « Appliquer ».",
        "⚠ remote.json is not protected yet — it will be at the next “Apply”.");
    public static string NetClose => Lang.T("Fermer", "Close");

    // ---------------------------------------------------------------- console de parc
    public static string ParkTitle => Lang.T("FaultTracePC — Console Parc", "FaultTracePC — Fleet console");
    public static string ParkHeader => Lang.T("🖥 Console Parc — état des machines clientes",
                                              "🖥 Fleet console — state of the client machines");
    public static string ParkName => Lang.T("Nom :", "Name:");
    public static string ParkHost => Lang.T("Hôte/IP :", "Host/IP:");
    public static string ParkPort => Lang.T("Port :", "Port:");
    public static string ParkToken => Lang.T("Jeton (facultatif) :", "Token (optional):");
    public static string ParkTokenTip => Lang.T(
        "À laisser vide : le jeton se déduit du secret maître et du nom Windows du poste. Ne le remplir que pour un poste configuré avant la 1.5, qui porte encore un jeton tiré au sort.",
        "Leave empty: the token is derived from the master secret and the machine’s Windows name. Fill it in only for a machine configured before 1.5, which still carries a randomly drawn token.");
    public static string ParkNameTip => Lang.T(
        "Le NOM WINDOWS du poste, celui que renvoie « hostname ». C’est lui qui sert à calculer le jeton : un libellé de fantaisie ferait refuser l’interrogation.",
        "The machine’s WINDOWS NAME, the one “hostname” returns. It is what the token is computed from: a friendly label would get the query refused.");
    public static string ParkSecretLabel => Lang.T("🔑 Secret maître :", "🔑 Master secret:");
    public static string ParkSecretSave => Lang.T("Enregistrer", "Save");
    public static string ParkSecretForget => Lang.T("Oublier", "Forget");
    public static string ParkSecretTip => Lang.T(
        "Le secret de parc produit par « FaultTracePC.Cli.exe --generate-master-secret ». Il est chiffré par Windows pour ton compte et ne quitte pas cette machine ; les postes ne le reçoivent jamais.",
        "The fleet secret produced by “FaultTracePC.Cli.exe --generate-master-secret”. Windows encrypts it for your account and it never leaves this machine; the client machines never receive it.");
    public static string ParkAdd => Lang.T("➕ Ajouter", "➕ Add");
    public static string ParkRemove => Lang.T("🗑 Retirer la sélection", "🗑 Remove the selection");
    public static string ParkRefreshAll => Lang.T("🔄 Actualiser tout", "🔄 Refresh all");
    // Point 94 : menu du clic droit sur un poste de la Supervision.
    // Point 93 : sélection de plusieurs postes dans la Supervision.
    public static string ParkRefreshSelection => Lang.T("🔄 Actualiser la sélection", "🔄 Refresh the selection");
    public static string ParkRefreshSelectionTip => Lang.T(
        "Interroge seulement les postes sélectionnés. Ctrl+clic pour ajouter un poste à la sélection, Maj+clic pour une plage.",
        "Queries only the selected machines. Ctrl+click to add a machine to the selection, Shift+click for a range.");
    public static string ParkMenuRefreshOne => Lang.T("🔄 Actualiser ce poste", "🔄 Refresh this machine");
    public static string ParkMenuUpdateOne => Lang.T("⬆ Mettre à jour ce poste…", "⬆ Update this machine…");
    // Point 88, lot 3 : agit sur TOUS les postes sélectionnés (Ctrl+clic, Maj+clic).
    public static string ParkMenuWake => Lang.T("⏰ Réveiller le(s) poste(s) sélectionné(s)", "⏰ Wake the selected machine(s)");
    public static string ParkColMachine => Lang.T("Machine", "Machine");
    public static string ParkColHost => Lang.T("Hôte", "Host");
    public static string ParkColState => Lang.T("État", "State");
    public static string ParkColVersion => Lang.T("Version", "Version");
    // Point 100 : le sens des flèches de la colonne, que la forme courte ne dit plus en toutes lettres.
    public static string ParkColVersionTip => Lang.T(
        "⬆ 1.8.0 → 1.9.0 : poste plus ancien que cette console, à mettre à jour vers la version indiquée. ⚠ : poste plus récent que cette console — c'est elle qu'il faut mettre à jour.",
        "⬆ 1.8.0 → 1.9.0: machine older than this console, to be updated to the version shown. ⚠: machine newer than this console — it is the console that needs updating.");
    public static string ParkColLast => Lang.T("Dernier relevé", "Last reading");
    public static string ParkColCpu => Lang.T("CPU %", "CPU %");
    public static string ParkColCpuTemp => Lang.T("T° CPU", "CPU temp.");
    public static string ParkColGpuTemp => Lang.T("T° GPU", "GPU temp.");
    public static string ParkColRam => Lang.T("RAM %", "RAM %");
    public static string ParkColTop => Lang.T("Top processus", "Top processes");
    public static string ParkHint => Lang.T(
        "Ajoute tes machines clientes (mode Client activé sur chacune via 🌐), puis Actualiser.",
        "Add your client machines (Client mode enabled on each through 🌐), then Refresh.");
    public static string ParkReport => Lang.T("📊 Rapport du parc", "📊 Fleet report");
    public static string ParkReportTip => Lang.T(
        "Génère une page HTML récapitulant l'état de toutes les machines (imprimable, transmissible).",
        "Generates an HTML page summarising the state of every machine (printable, shareable).");
    public static string ParkRemoteScan => Lang.T("🩺 Lancer un diagnostic à distance", "🩺 Run a remote diagnosis");
    public static string ParkRemoteScanTip => Lang.T(
        "Déclenche un scan complet sur la machine sélectionnée puis ouvre son rapport HTML. Peut prendre plusieurs minutes. Si WinDbg est installé sur le poste, l'analyse d'un écran bleu contacte Internet (Microsoft).",
        "Triggers a full scan on the selected machine then opens its HTML report. Can take several minutes. If WinDbg is installed on the machine, analysing a blue screen contacts the Internet (Microsoft).");
    public static string ParkRemoteScanDeepLine => Lang.T(
        "\n\nAnalyse des écrans bleus : si WinDbg est installé sur le poste, celui-ci contactera Internet (Microsoft) pour télécharger les symboles.",
        "\n\nBlue screen analysis: if WinDbg is installed on the machine, it will contact the Internet (Microsoft) to download the symbols.");
    public static string ParkSoftware => Lang.T("📦 Logiciels du poste…", "📦 Machine's programs…");
    public static string ParkSoftwareTip => Lang.T(
        "Voir les logiciels du poste sélectionné qui ont une version plus récente, et mettre à jour ceux que tu choisis. Passe par la gestion à distance de Windows, avec ton compte administrateur, comme le déploiement. Le poste contacte Internet.",
        "See which programs on the selected machine have a newer version, and update the ones you choose. Goes through Windows remote management, with your administrator account, like the deployment. The machine contacts the Internet.");
    public static string ParkOpenReport => Lang.T("📄 Ouvrir le dernier rapport", "📄 Open the last report");

    // Point 15, lot 1-b2 : la case de la console pour la recherche winget à distance.
    public static string ParkRemoteWinget => Lang.T("Mises à jour des logiciels (winget)", "Software updates (winget)");
    public static string ParkRemoteWingetTip => Lang.T(
        "Le diagnostic à distance demande aussi à winget quels logiciels du poste ont une version plus récente. Le poste contacte alors Internet (la source winget) : décoché par défaut. N'installe rien. Sous le compte système, winget ne voit que les logiciels installés pour tout le poste.",
        "The remote diagnosis also asks winget which programs on the machine have a newer version. The machine then contacts the Internet (the winget source): unticked by default. Installs nothing. Under the system account, winget only sees programs installed for the whole machine.");
    public static string ParkRemoteWingetInternet => Lang.T("🌐 le poste contactera Internet", "🌐 the machine will contact the Internet");
    public static string ParkRemoteScanWingetLine => Lang.T(
        "\n\nMises à jour des logiciels (winget) : le poste contactera Internet (la source winget) pour les rechercher. Rien ne sera installé.",
        "\n\nSoftware updates (winget): the machine will contact the Internet (the winget source) to look for them. Nothing will be installed.");

    // ------------------------------------------------- boite noire distante (point 46)
    public static string FlightOpen => Lang.T("📈 Boîte noire du poste", "📈 Computer flight recorder");
    public static string FlightOpenTip => Lang.T(
        "Relit ce que le service de surveillance a enregistré sur le poste sélectionné : températures, charge, mémoire, événements. Rien n'est lancé sur le poste, on lit seulement ce qui y est déjà écrit.",
        "Re-reads what the monitoring service recorded on the selected computer: temperatures, load, memory, events. Nothing is started on the computer, only what is already written there is read.");
    public static string FlightTitle => Lang.T("FaultTracePC — boîte noire", "FaultTracePC — flight recorder");
    public static string FlightLimit => Lang.T(
        "⚠ UN RELEVÉ TOUTES LES 10 SECONDES. Pour une surchauffe, qui monte en minutes, c'est largement suffisant. Pour un pic de charge d'une seconde, on peut passer à côté — ce n'est pas un enregistrement continu.",
        "⚠ ONE READING EVERY 10 SECONDS. For overheating, which builds over minutes, that is more than enough. A one-second load spike can be missed — this is not a continuous recording.");
    public static string FlightPeriod => Lang.T("Montrer :", "Show:");
    public static string FlightRefresh => Lang.T("🔄 Actualiser", "🔄 Refresh");
    public static string FlightColTime => Lang.T("Heure", "Time");
    public static string FlightColCpu => Lang.T("CPU", "CPU");
    public static string FlightColCpuTemp => Lang.T("T° CPU", "CPU temp.");
    public static string FlightColGpuTemp => Lang.T("T° GPU", "GPU temp.");
    public static string FlightColGpu => Lang.T("GPU", "GPU");
    public static string FlightColRam => Lang.T("RAM", "RAM");
    // « Mém. virt. » et pas « Engagée » : c'est le mot que le logiciel emploie déjà
    // dans la console de surveillance et dans les conclusions du rapport. Deux mots
    // pour la même chose obligeraient le lecteur à deviner que c'est la même chose.
    public static string FlightColCommit => Lang.T("Mém. virt.", "Virtual mem.");
    public static string FlightColDetail => Lang.T("Détail", "Detail");


    // ------------------------------------------------- historique des alertes (point 43)
    // « Alertes 90 j » et pas « Alertes » tout court : un décompte sans période
    // affichée se lit comme un total depuis toujours, et ferait paraître un poste
    // ancien plus malade qu'un poste récent.
    public static string ParkColAlertes90 => Lang.T("Alertes 90 j", "Alerts 90 d");
    public static string ParkColAlertes90Tip => Lang.T(
        "Nombre d'alertes archivées par cette console pour ce poste sur les 90 derniers jours, et entre parenthèses combien étaient critiques. « — » signifie aucune alerte archivée, ce qui peut aussi vouloir dire que le poste n'a jamais été interrogé.",
        "Number of alerts archived by this console for this machine over the last 90 days, and in brackets how many were critical. “—” means no archived alert, which can also mean the machine was never queried.");
    public static string ParkHistoAlertes => Lang.T("📜 Historique des alertes", "📜 Alert history");
    public static string ParkHistoAlertesTip => Lang.T(
        "Montre toutes les alertes que cette console a archivées pour le poste sélectionné. Aucune machine n'est contactée : la fenêtre répond même si le poste est éteint.",
        "Shows every alert this console has archived for the selected machine. No machine is contacted: the window answers even if the computer is off.");
    public static string HistoTitle => Lang.T("FaultTracePC — historique des alertes", "FaultTracePC — alert history");
    public static string HistoIntro => Lang.T(
        "Cette fenêtre relit l'archive tenue par cette console, dans Documents\\FaultTracePC\\Alertes. Elle ne contacte aucune machine et rien n'y est jamais effacé : un poste réinstallé garde donc l'historique d'avant.",
        "This window re-reads the archive kept by this console, in Documents\\FaultTracePC\\Alertes. It contacts no machine and nothing is ever deleted from it: a reinstalled computer therefore keeps its earlier history.");
    public static string HistoPeriod => Lang.T("Montrer :", "Show:");
    public static string HistoOpenFolder => Lang.T("📁 Ouvrir le dossier d'archive", "📁 Open the archive folder");
    public static string HistoOpenFolderTip => Lang.T(
        "Ouvre le dossier qui contient un fichier par poste. C'est là qu'on supprime l'historique d'un poste retiré du parc — le logiciel n'efface rien tout seul.",
        "Opens the folder holding one file per machine. That is where the history of a machine removed from the fleet is deleted — the software never deletes anything on its own.");
    public static string HistoColDate => Lang.T("Quand", "When");
    public static string HistoColLevel => Lang.T("Niveau", "Level");
    public static string HistoColTitle => Lang.T("Alerte", "Alert");
    public static string HistoColDetail => Lang.T("Détail", "Detail");

    // ------------------------------------------------- onglet Inventaire (point 64, lot A-3)
    public static string ParkTabMonitoring => Lang.T("📡  Supervision", "📡  Monitoring");
    public static string ParkTabInventory => Lang.T("🗂  Inventaire", "🗂  Inventory");
    public static string ParkInvIntro => Lang.T(
        "Cet onglet ne contacte aucune machine : il lit l'annuaire, la liste de la console et le fichier postes.csv, puis les rapproche. Il dit quels postes EXISTENT, pas lesquels vont bien.",
        "This tab contacts no machine: it reads the directory, the console list and the postes.csv file, then matches them up. It says which computers EXIST, not which ones are healthy.");
    public static string ParkInvOuLabel => Lang.T("Unité d'organisation :", "Organizational unit:");
    public static string ParkInvOuTip => Lang.T(
        "Laisser vide interroge la racine du domaine, découverte toute seule — c'est ce qu'il faut dans la plupart des cas. Sinon, un nom distinctif complet, par exemple OU=Postes,DC=exemple,DC=fr.",
        "Leave empty to query the domain root, discovered on its own — that is what most setups need. Otherwise, a full distinguished name, for example OU=Computers,DC=example,DC=com.");
    public static string ParkInvPickLabel => Lang.T("Ou choisir dans l'annuaire :", "Or pick from the directory:");
    public static string ParkInvPickTip => Lang.T(
        "Choisir ici remplit le champ du dessus avec le chemin exact, ce qui évite les fautes de frappe — une virgule oubliée dans un nom d'unité rend une liste vide sans aucune erreur.",
        "Picking here fills the field above with the exact path, which avoids typing mistakes — a missed comma in a unit name returns an empty list with no error at all.");
    public static string ParkInvListUnits => Lang.T("📋 Lister mes unités", "📋 List my units");
    public static string ParkInvListUnitsTip => Lang.T(
        "Interroge l'annuaire pour lister les unités d'organisation du domaine. Lecture seule, avec le compte qui a lancé le logiciel : aucun mot de passe n'est demandé.",
        "Queries the directory for the domain's organizational units. Read-only, using the account that started the software: no password is asked for.");
    public static string ParkInvRefresh => Lang.T("🔄 Actualiser l'inventaire", "🔄 Refresh the inventory");
    public static string ParkInvRefreshTip => Lang.T(
        "Relit les trois sources et reconstruit la liste. Aucune machine n'est contactée, et rien n'est écrit dans l'annuaire.",
        "Re-reads the three sources and rebuilds the list. No machine is contacted, and nothing is written to the directory.");
    public static string ParkInvMacLabel => Lang.T("Annuaire d'adresses MAC :", "MAC address directory:");
    public static string ParkInvMacTip => Lang.T(
        "Le fichier postes.csv écrit par le script de déploiement. Laisser vide le cherche à côté de parc.json. Un dossier convient autant qu'un chemin de fichier. Sans lui, la colonne « MAC connue » reste vide : l'annuaire Active Directory ne stocke aucune adresse MAC.",
        "The postes.csv file written by the deployment script. Leave empty to look for it next to parc.json. A folder works as well as a file path. Without it the “MAC known” column stays empty: Active Directory stores no MAC address at all.");
    public static string ParkInvDhcpLabel => Lang.T("Serveur DHCP :", "DHCP server:");
    public static string ParkInvDhcpTip => Lang.T(
        "Le nom du serveur DHCP du site. Il est consulté uniquement pour retrouver l'adresse MAC d'un poste éteint, poste par poste, au moment où on en a besoin — jamais de balayage. Laisser vide si vous n'en avez pas : le réveil réseau se rabattra sur postes.csv, qu'il faudra alors remplir à la main.",
        "The name of your site's DHCP server. It is queried only to find the MAC address of a powered-off computer, one computer at a time, when needed — never a sweep. Leave empty if you have none: wake-on-LAN then falls back to postes.csv, which you will have to fill in by hand.");
    public static string ParkInvBrowse => Lang.T("📁 Parcourir…", "📁 Browse…");
    public static string ParkInvPackageLabel => Lang.T("Paquet à déployer :", "Package to deploy:");
    public static string ParkInvPackageTip => Lang.T(
        "Le fichier .msi de FaultTracePC, sur un partage lisible par les ORDINATEURS du domaine — pas seulement par les utilisateurs : l'installation se fait sous le compte machine.",
        "The FaultTracePC .msi file, on a share readable by the domain COMPUTERS — not only by users: the installation runs under the machine account.");
    public static string ParkInvColSources => Lang.T("Vu par", "Seen by");
    public static string ParkInvColUnit => Lang.T("Unité d'organisation", "Organizational unit");
    public static string ParkInvColLastLogon => Lang.T("Dernière session", "Last logon");
    public static string ParkInvColAccount => Lang.T("Compte", "Account");
    public static string ParkInvColMac => Lang.T("MAC connue", "MAC known");
    public static string ParkInvColCheck => Lang.T("Vérification", "Check");
    public static string ParkInvCheckAll => Lang.T("Tout cocher", "Tick all");
    public static string ParkInvUncheckAll => Lang.T("Tout décocher", "Untick all");
    public static string ParkInvResume => Lang.T("↩ Reprendre les échecs", "↩ Resume the failures");
    public static string ParkInvResumeTip => Lang.T(
        "Relit le dernier journal de cette console et recoche UNIQUEMENT les postes qui y ont échoué. Rien n'est lancé : la sélection est préparée, c'est à vous de cliquer ensuite sur Vérifier ou sur Déployer.",
        "Re-reads this console's last journal and ticks ONLY the computers that failed in it. Nothing is started: the selection is prepared, it is up to you to then click Check or Deploy.");
    public static string ParkInvVerify => Lang.T("\U0001F50E Vérifier la sélection", "\U0001F50E Check the selection");
    public static string ParkInvVerifyTip => Lang.T(
        "Contrôle, pour chaque poste coché, qu'il est prêt à recevoir le paquet : compte d'ordinateur, réponse réseau, partage administratif et gestion à distance. AUCUNE MACHINE N'EST MODIFIÉE — ni copie, ni installation, ni réveil réseau.",
        "Checks, for each ticked computer, that it is ready to receive the package: computer account, network answer, administrative share and remote management. NO MACHINE IS MODIFIED — no copy, no install, no wake-on-LAN.");
    public static string ParkInvWake => Lang.T("⏰ Réveiller la sélection", "⏰ Wake the selection");
    public static string ParkInvWakeTip => Lang.T(
        "Allume par le réseau (Wake-on-LAN) les postes cochés qui sont éteints. RIEN N'EST INSTALLÉ NI MODIFIÉ : un poste déjà allumé est seulement constaté allumé. L'adresse MAC vient du serveur DHCP, du fichier d'adresses ou du cache ARP, et le compte rendu dit laquelle. Le signal ne traverse pas les routeurs.",
        "Turns on over the network (Wake-on-LAN) the ticked computers that are off. NOTHING IS INSTALLED OR CHANGED: a computer that is already on is only noted as on. The MAC address comes from the DHCP server, the address file or the ARP cache, and the report says which. The signal does not cross routers.");
    public static string ParkInvParkMode => Lang.T("Mettre aussi en mode parc", "Also switch to fleet mode");
    public static string ParkInvParkModeTip => Lang.T(
        "Rend le poste visible depuis cette console après l'installation. Sans cela, le logiciel est installé mais le poste reste INVISIBLE ici. Le secret maître sera demandé une fois, dans la fenêtre PowerShell : il n'est jamais écrit sur le disque.",
        "Makes the computer visible from this console after the install. Without it, the software is installed but the computer stays INVISIBLE here. The master secret is asked once, in the PowerShell window: it is never written to disk.");
    public static string ParkInvDeploy => Lang.T("📦 Déployer la sélection", "📦 Deploy the selection");
    public static string ParkInvDeployTip => Lang.T(
        "Copie le paquet sur chaque poste coché et l'installe à distance. MODIFIE LES POSTES : réveil réseau des machines éteintes, démarrage du service de gestion à distance s'il est arrêté, puis installation silencieuse.",
        "Copies the package to each ticked computer and installs it remotely. MODIFIES THE COMPUTERS: wake-on-LAN for those that are off, start of the remote management service if stopped, then a silent install.");
    public static string ConfirmTitle => Lang.T("FaultTracePC — confirmation", "FaultTracePC — confirmation");
    public static string ConfirmCancel => Lang.T("Annuler", "Cancel");
    public static string ConfirmGo => Lang.T("Lancer", "Go ahead");
    public static string ParkInvHint => Lang.T(
        "Renseigner l'unité d'organisation si besoin, puis actualiser. La date de dernière session vient de l'annuaire : elle n'est répliquée que tous les neuf à quatorze jours, elle est donc APPROXIMATIVE par construction — elle répond à « ce poste a-t-il été vu ce mois-ci », jamais à « ce poste est-il allumé ».",
        "Set the organizational unit if needed, then refresh. The last logon date comes from the directory: it is replicated only every nine to fourteen days, so it is APPROXIMATE by design — it answers “has this computer been seen this month”, never “is this computer on”.");

    // ---------------------------------------------------------------- mises à jour Windows
    public static string WuTitle => Lang.T("FaultTracePC — Mises à jour Windows (optionnelles et pilotes inclus)",
                                           "FaultTracePC — Windows updates (optional and drivers included)");
    public static string WuHeader => Lang.T("⬇ Mises à jour Windows", "⬇ Windows updates");
    public static string WuIntro => Lang.T(
        "Cette fenêtre interroge directement le service Windows Update et affiche TOUT ce qui est disponible, y compris ce que la page Paramètres masque.",
        "This window queries the Windows Update service directly and shows EVERYTHING available, including what the Settings page hides.");
    public static string WuSearch => Lang.T("🔍 Rechercher les mises à jour", "🔍 Search for updates");
    public static string WuIncludeDrivers => Lang.T("Inclure les pilotes et autres produits Microsoft",
                                                    "Include drivers and other Microsoft products");
    public static string WuIncludeDriversTip => Lang.T(
        "Utilise le catalogue « Microsoft Update » (pilotes, Office, Visual C++…). Si ce catalogue n'est pas enregistré sur le poste, la recherche se limite à Windows.",
        "Uses the “Microsoft Update” catalogue (drivers, Office, Visual C++…). If that catalogue is not registered on the machine, the search is limited to Windows.");
    public static string WuIncludeHidden => Lang.T("Inclure les mises à jour masquées", "Include hidden updates");
    public static string WuIncludeHiddenTip => Lang.T(
        "Affiche aussi les mises à jour que quelqu'un a explicitement masquées sur ce poste.",
        "Also shows the updates someone has explicitly hidden on this machine.");
    public static string WuCheckImportant => Lang.T("Cocher les importantes", "Tick the important ones");
    public static string WuCheckAll => Lang.T("Tout cocher", "Tick everything");
    public static string WuUncheckAll => Lang.T("Tout décocher", "Untick everything");
    public static string WuColUpdate => Lang.T("Mise à jour", "Update");
    public static string WuColType => Lang.T("Type", "Type");
    public static string WuColCategory => Lang.T("Catégorie", "Category");
    public static string WuColSize => Lang.T("Taille", "Size");
    public static string WuColReboot => Lang.T("Redémarrage", "Restart");
    public static string WuColKb => Lang.T("KB", "KB");
    public static string WuTabDetail => Lang.T(
        "  Détail technique — aussi enregistré dans Documents\\FaultTracePC\\MajWindows_AAAA-MM-JJ.txt  ",
        "  Technical detail — also saved to Documents\\FaultTracePC\\MajWindows_YYYY-MM-DD.txt  ");
    public static string WuHint => Lang.T(
        "Clique sur « Rechercher les mises à jour » pour interroger Windows Update.",
        "Click “Search for updates” to query Windows Update.");
    public static string WuInstall => Lang.T("⬇ Télécharger et installer la sélection",
                                             "⬇ Download and install the selection");

    // ---------------------------------------------------------------- mises à jour des logiciels (point 15, étape 2-b)
    public static string SoftTitle => Lang.T("FaultTracePC — Mises à jour des logiciels", "FaultTracePC — Software updates");
    public static string SoftHeader => Lang.T("📦 Mises à jour des logiciels", "📦 Software updates");
    public static string SoftIntro => Lang.T(
        "Coche les logiciels à mettre à jour : rien n'est coché d'avance. La liste vient de winget, l'outil de Microsoft. Les logiciels installés seulement pour un autre compte n'y sont pas.",
        "Tick the programs to update: nothing is ticked beforehand. The list comes from winget, Microsoft's tool. Programs installed only for another account are not in it.");
    public static string SoftIntroRemote => Lang.T(
        "Coche les logiciels à mettre à jour : rien n'est coché d'avance. La liste vient de winget, interrogé sur le poste avec le compte système. Seuls les logiciels installés pour tout le poste y sont, et pas tous.",
        "Tick the programs to update: nothing is ticked beforehand. The list comes from winget, queried on the machine under the system account. Only programs installed for the whole machine are in it, and not all of them.");
    public static string SoftRemoteWarning => Lang.T(
        "⚠ La personne qui travaille sur ce poste ne verra aucun message, et un logiciel peut se fermer pendant sa mise à jour : préviens-la avant.",
        "⚠ Anyone working on this machine will see no message, and a program may close while it is being updated: warn them first.");
    public static string SoftSearch => Lang.T("🔍 Rechercher", "🔍 Search");
    public static string SoftSearchTip => Lang.T(
        "Demande à winget quels logiciels ont une version plus récente. Contacte Internet. La recherche n'installe rien.",
        "Asks winget which programs have a newer version. Contacts the Internet. The search installs nothing.");
    public static string SoftCheckAllTip => Lang.T(
        "Coche tout ce qui est proposé. Restent de côté : les logiciels en gris, et ceux qui ont déjà bloqué ou échoué sur ce poste. Ces derniers peuvent être cochés à la main.",
        "Ticks everything offered. Left out: the programs in grey, and those that already got stuck or failed on this machine. The latter can be ticked by hand.");
    public static string SoftSettings => Lang.T("⚙ Réglages du logiciel…", "⚙ Program settings…");
    public static string SoftSettingsTip => Lang.T(
        "Sélectionne d'abord une ligne. Permet de ne jamais mettre à jour ce logiciel, ou de donner des paramètres à son installateur.",
        "Select a line first. Lets you never update this program, or give arguments to its installer.");
    public static string SoftStore => Lang.T("🛍 Applications du Store", "🛍 Store apps");
    public static string SoftStoreTip => Lang.T(
        "Demande au Microsoft Store du poste de mettre à jour ses applications.",
        "Asks the computer's Microsoft Store to update its apps.");
    public static string SoftShowAll => Lang.T("Afficher aussi les logiciels à jour", "Also show up-to-date programs");
    public static string SoftShowAllTip => Lang.T(
        "Pour régler d'avance un logiciel qui n'a pas encore de mise à jour.",
        "To set up a program in advance, before it has an update.");
    public static string SoftPinsUnknown => Lang.T(
        "⚠ Impossible de lire les logiciels épinglés dans winget : « Tout cocher » est désactivé. Coche un par un ce que tu veux.",
        "⚠ The programs pinned in winget could not be read: “Tick everything” is disabled. Tick what you want one by one.");
    public static string SoftColName => Lang.T("Logiciel", "Program");
    public static string SoftColInstalled => Lang.T("Installée", "Installed");
    public static string SoftColNew => Lang.T("Nouvelle", "New");
    public static string SoftColScope => Lang.T("Installé pour", "Installed for");
    public static string SoftColState => Lang.T("État", "State");
    public static string SoftHint => Lang.T("Clique sur « Rechercher » pour commencer.", "Click “Search” to start.");
    public static string SoftStop => Lang.T("Arrêter après ce logiciel", "Stop after this program");
    public static string SoftStopTip => Lang.T(
        "Le logiciel en cours va jusqu'au bout : couper un installateur peut l'abîmer. Les suivants ne sont pas lancés.",
        "The current program runs to the end: cutting off an installer can damage it. The next ones are not started.");
    public static string SoftInstall => Lang.T("⬇ Mettre à jour la sélection…", "⬇ Update the selection…");

    public static string SoftSetTitle => Lang.T("Réglages du logiciel", "Program settings");
    public static string SoftSetScope => Lang.T(
        "Ces réglages valent pour tous les postes mis à jour depuis cette console, et pour ce PC.",
        "These settings apply to every machine updated from this console, and to this PC.");
    public static string SoftSetNever => Lang.T("Ne jamais mettre à jour ce logiciel", "Never update this program");
    public static string SoftSetNeverText => Lang.T(
        "FaultTracePC ne le proposera plus, même avec « Tout cocher ». Le logiciel, lui, peut encore se mettre à jour tout seul.",
        "FaultTracePC will no longer offer it, even with “Tick everything”. The program itself may still update on its own.");
    public static string SoftSetArgs => Lang.T("Paramètres pour son installateur (facultatif)", "Arguments for its installer (optional)");
    public static string SoftSetArgsText => Lang.T(
        "Pour garder une configuration précise, par exemple l'adresse d'un serveur. Chaque installateur a les siens : ils sont dans la documentation du logiciel.",
        "To keep a specific configuration, such as a server address. Every installer has its own: they are in the program's documentation.");
    public static string SoftSetAdd => Lang.T("Les ajouter à ceux de winget (conseillé)", "Add them to winget's own (recommended)");
    public static string SoftSetReplace => Lang.T(
        "Remplacer ceux de winget : l'installateur peut alors ouvrir des fenêtres et attendre une réponse",
        "Replace winget's own: the installer may then open windows and wait for an answer");
    public static string SoftSetWarning => Lang.T(
        "N'écris pas de mot de passe ici : ces paramètres sont gardés en clair, dans un fichier et dans le journal de l'installateur. Essaie-les d'abord sur un seul poste : c'est l'installateur qui décide s'il garde la configuration.",
        "Do not type a password here: these arguments are kept in plain text, in a file and in the installer's log. Try them on a single machine first: the installer decides whether it keeps the configuration.");
    public static string SoftSetSave => Lang.T("Enregistrer", "Save");

    // ---------------------------------------------------------------- assistant « Je ne sais pas ce que j'ai »
    public static string GrTitle => Lang.T("FaultTracePC — Je ne sais pas ce que j'ai",
                                           "FaultTracePC — I don't know what's wrong");
    public static string GrHeader => Lang.T("Je ne sais pas ce que j'ai", "I don't know what's wrong");
    public static string GrIntro => Lang.T(
        "Cet assistant examine l'ordinateur, applique les réparations sans risque, puis vérifie si le problème a disparu. Il commence par créer un point de restauration : tout reste annulable. Rien qui puisse casser quelque chose n'est fait sans ton accord.",
        "This assistant examines the computer, applies the risk-free repairs, then checks whether the problem is gone. It starts by creating a restore point: everything stays reversible. Nothing that could break anything is done without your agreement.");
    public static string GrReady => Lang.T(
        "Prêt. Clique sur « Démarrer » : l'assistant s'occupe du reste.",
        "Ready. Click “Start”: the assistant takes care of the rest.");
    public static string GrConclusionLabel => Lang.T("CONCLUSION", "CONCLUSION");
    public static string GrProposalsIntro => Lang.T(
        "Ce qui reste à faire demande ton accord, parce que ces actions ne sont pas anodines. Chacune s'explique ; tu décides une par une.",
        "What is left to do needs your agreement, because these actions are not trivial. Each one is explained; you decide one at a time.");
    public static string GrLogHeader => Lang.T("  Détail technique (ce que l'assistant exécute)",
                                               "  Technical detail (what the assistant runs)");
    public static string GrFooterHint => Lang.T(
        "Compte 20 à 40 minutes. Tu peux laisser tourner et revenir plus tard.",
        "Allow 20 to 40 minutes. You can leave it running and come back later.");
    public static string GrOpenReport => Lang.T("Ouvrir le rapport complet", "Open the full report");
    public static string GrStart => Lang.T("Démarrer", "Start");

    // ---------------------------------------------------------------- sélecteur de langue
    public static string LangTip => Lang.T("Choisir la langue de FaultTracePC", "Choose the FaultTracePC language");
    public static string LangFrench => Lang.T("Français", "French");
    public static string LangEnglish => Lang.T("Anglais", "English");
    public static string LangAuto => Lang.T("Automatique (suivre Windows)", "Automatic (follow Windows)");

    // ------------------------------------------------- encart de sécurité du mode réseau
    // Découpé en fragments parce que le texte porte des mots en gras au milieu :
    // un seul libellé perdrait l'emphase, et la mettre dans le XAML la figerait
    // en français.
    public static string NetSecTitle => Lang.T("Sécurité du mode Client :", "Client mode security:");
    public static string NetSecA => Lang.T(
        " l'API est en lecture seule et refuse toute requête qui ne vient pas d'une adresse privée (127.0.0.1, 10.x, 172.16-31.x, 192.168.x) ",
        " the API is read-only and refuses any request that does not come from a private address (127.0.0.1, 10.x, 172.16-31.x, 192.168.x) ");
    public static string NetSecOr => Lang.T("ou", "or");
    public static string NetSecB => Lang.T(
        " dont la signature est invalide — les deux verrous sont exigés. Le token ne circule ",
        " or whose signature is invalid — both locks are required. The token ");
    public static string NetSecNever => Lang.T("jamais", "never");
    public static string NetSecC => Lang.T(
        " sur le réseau : il sert de clé pour signer chaque requête (HMAC-SHA256), avec horodatage et nonce contre le rejeu. Une règle de pare-feu limitée à ces mêmes plages est ajoutée en plus. Rien n'est accessible depuis Internet.",
        " travels over the network: it is the key used to sign each request (HMAC-SHA256), with a timestamp and a nonce against replay. A firewall rule limited to those same ranges is added on top. Nothing is reachable from the Internet.");
    public static string NetClockTitle => Lang.T("Note :", "Note:");
    public static string NetClockBody => Lang.T(
        " les horloges des deux machines doivent être à moins de 5 minutes d'écart.",
        " the clocks of both machines must be within 5 minutes of each other.");
    public static string NetMasterTitle => Lang.T("Côté machine « maître » :", "On the “master” machine:");
    public static string NetMasterBody => Lang.T(
        " ouvre la console 🖥 Parc, saisis-y le même secret maître, puis ajoute cette machine avec son nom Windows, son hôte (ou IP) et le port. Le jeton n'a plus à être recopié : la console le recalcule.",
        " open the 🖥 Fleet console, enter the same master secret there, then add this machine with its Windows name, its host (or IP) and the port. The token no longer has to be copied: the console recomputes it.");
}

using System.Globalization;
using FaultTracePC.Core.Collectors;

namespace FaultTracePC.Core.Analysis;

/// <summary>
/// Moteur de corrélation : croise dumps, journaux d'événements, fiabilité et
/// état matériel pour produire des conclusions hiérarchisées, avec un niveau
/// de confiance affiché honnêtement (élevée / moyenne / faible).
/// </summary>
public sealed class RulesEngine
{
    public void Analyze(DiagnosticReport r)
    {
        r.Bsods = BuildIncidents(r);

        AnalyzeBsodPatterns(r);
        AnalyzeFaultingDrivers(r);
        AnalyzeWhea(r);
        AnalyzeMemory(r);
        AnalyzeResourceExhaustion(r);
        AnalyzeMemoryPressureNow(r);
        AnalyzeVirtualizationMemory(r);
        AnalyzeDumpWindow(r);
        AnalyzeFlightRecorder(r);
        AnalyzeSmart(r);
        AnalyzeBattery(r);
        AnalyzeThermal(r);
        AnalyzeEcritureVidage(r);
        AnalyzeStorage(r);
        AnalyzeGpu(r);
        AnalyzePowerLoss(r);
        AnalyzeAppCrashes(r);
        AnalyzeArretsInattendus(r);
        AnalyzeLonguesPeriodesEteintes(r);
        RetenirLesPilotesALaDemandeEnEchec(r);
        AnalyzeServiceFailures(r);
        AnalyzeUpdateCorrelation(r);
        AnalyzeReseau(r);
        AnalyzeDiskSpace(r);
        AnalyzeProtection(r);
        ConfronterStockageALaMesure(r);
        ConfronterMemoireAuDiagnostic(r);
        AnalyzeSeriesDePlantages(r);
        AnalyzePilotesAuDebutDesSeries(r);
        AnalyzeLogicielsAuDebutDesSeries(r);
        AnalyzeInscriptionsOrphelines(r);

        if (r.Findings.Count == 0)
        {
            r.Findings.Add(new Finding
            {
                Severity = Severity.Info,
                Confidence = Confidence.High,
                Category = FaultCategory.None,
                Title = Lang.T("Aucune anomalie significative détectée", "No significant anomaly detected"),
                Details = Lang.T($"Aucun BSOD, aucune erreur matérielle WHEA, aucune erreur disque et aucun arrêt inattendu sur les {r.ScanPeriodDays} derniers jours.", $"No BSOD, no WHEA hardware error, no disk error and no unexpected shutdown over the last {r.ScanPeriodDays} days."),
                Recommendation = Lang.T("Si un problème persiste malgré tout, augmenter la période d'analyse ou activer la surveillance temps réel (mode 2) pour capturer le prochain incident.", "If a problem persists anyway, widen the analysis period or turn on real-time monitoring (mode 2) to capture the next incident.")
            });
        }

        // POINT 15, lot 1c. APRÈS la conclusion « aucune anomalie » : une liste de
        // logiciels à mettre à jour n'est pas une anomalie, et ne doit pas l'effacer.
        if (r.Winget is { } bilanWinget)
            r.Findings.Add(MisesAJourLogiciels.Conclusion(bilanWinget));

        // Deux chemins peuvent rapporter le même fait : le journal de Windows et la
        // surveillance temps réel. Le lecteur voyait alors deux problèmes là où il
        // n'y en a qu'un, avec deux gravités contradictoires. Constaté sur un
        // rapport réel du 19/08/2026 : « Erreurs matérielles WHEA détectées (3) »
        // en avertissement, et « Alerte préventive répétée (2×) : erreur matérielle
        // signalée par le processeur » en critique — même matériel, même dernière
        // occurrence. Fait ICI, après toutes les règles : l'ordre dans lequel elles
        // s'exécutent ne doit pas décider de ce qui survit.
        FusionnerLesDoublons(r.Findings);
        NePasDoublerLAlerteDeTemperature(r);

        // Tri : critiques d'abord, puis avertissements, puis infos.
        r.Findings = r.Findings
            .OrderBy(f => f.Severity)
            .ThenBy(f => f.Confidence)
            .ToList();

        ComputeVerdict(r);
    }

    /// <summary>
    /// Fusionne les conclusions qui portent le MÊME identifiant de fait.
    ///
    /// La conclusion conservée est la plus utile au lecteur : celle qui porte une
    /// recommandation, à défaut celle dont le détail est le plus long. Elle hérite
    /// de la gravité et de la confiance les plus fortes des deux, puis annonce que
    /// le fait vient de deux chemins indépendants — ce qui le confirme au lieu de
    /// le dédoubler.
    ///
    /// PIÈGE À NE PAS REPRODUIRE : dans <see cref="Severity"/> comme dans
    /// <see cref="Confidence"/>, la valeur la plus BASSE est la plus grave et la
    /// plus sûre (Critical = 0, High = 0). Écrire « &gt; » ici dégraderait
    /// silencieusement une conclusion critique en avertissement.
    /// </summary>
    /// <summary>Code de la carte « Processeur bridé par la chaleur » (point 120, C2).</summary>
    internal const string CodeProcesseurBride = "cpu.bride";
    /// <summary>Code de la carte « Processeur à sa limite de température sous charge, sans ralentir » (point 120, C2).</summary>
    internal const string CodeProcesseurSansRalentir = "cpu.sans_ralentir";

    /// <summary>
    /// POINT 120, LOT A (décidé par l'auteur le 11/11/2026, placé le 17/11/2026).
    /// Quand la fréquence du processeur a permis de conclure — bridé, ou chaud sans
    /// ralentir —, la carte de l'alerte en temps réel « Température du processeur
    /// élevée », fondée sur la seule température, n'est plus montrée EN PLUS : elle
    /// disait « critique » là où la mesure dit « ralenti » ou « pas de ralentissement ».
    /// C'est ce que l'on faisait déjà quand un plantage explique l'alerte. Les alertes
    /// restent toutes listées dans la boîte noire, et la carte de fréquence le dit.
    /// Constaté sur le poste de l'auteur (12/11/2026) : carte « Alerte préventive
    /// répétée (17×) : Température du processeur élevée : 100 °C » à côté de « … sans
    /// ralentir », et un verdict « MATÉRIELLE » sans aucune panne.
    /// </summary>
    internal static void NePasDoublerLAlerteDeTemperature(DiagnosticReport r)
    {
        var frequence = r.Findings.FirstOrDefault(f => f.Code is CodeProcesseurBride or CodeProcesseurSansRalentir);
        if (frequence is null) return;
        var alerte = r.Findings.FirstOrDefault(f => f.Code == "cpu_temp" && f.AlerteTempsReel);
        if (alerte is null) return;

        var nombre = r.Flight.Alerts.Count(a => a.RuleId == "cpu_temp");
        r.Findings.Remove(alerte);
        frequence.Details = frequence.Details.TrimEnd() + Lang.T(
            $" Les alertes en temps réel « Température du processeur élevée » ({nombre}) restent listées dans la boîte noire : elles reposent sur la seule température, cette conclusion sur la fréquence mesurée.",
            $" The real-time “Processor temperature high” alerts ({nombre}) remain listed in the black box: they rest on temperature alone, this conclusion on the measured frequency.");
    }

    internal static void FusionnerLesDoublons(List<Finding> findings)
    {
        var groupes = findings.Where(f => f.Code.Length > 0)
                              .GroupBy(f => f.Code)
                              .Where(g => g.Count() > 1)
                              .ToList();

        foreach (var groupe in groupes)
        {
            var gardee = groupe.OrderBy(f => string.IsNullOrEmpty(f.Recommendation) ? 1 : 0)
                               .ThenByDescending(f => f.Details.Length)
                               .First();
            // Point 120, lot A élargi : un fait confirmé par un AUTRE chemin n'est plus
            // une simple alerte de seuil.
            gardee.AlerteTempsReel = groupe.All(f => f.AlerteTempsReel);

            foreach (var autre in groupe.Where(f => !ReferenceEquals(f, gardee)))
            {
                if (autre.Severity < gardee.Severity) gardee.Severity = autre.Severity;
                if (autre.Confidence < gardee.Confidence) gardee.Confidence = autre.Confidence;

                // ON N'EFFACE PAS CE QUE L'AUTRE CHEMIN AVAIT CONSTATÉ.
                // Première version de ce code : la carte perdante disparaissait
                // entièrement. Vérifié sur un rapport réel, le rapport y perdait le
                // nombre d'occurrences relevées sur la période (3 événements, quand
                // la carte gardée n'annonçait que 2 alertes) et le matériel nommé —
                // ni l'un ni l'autre n'étant écrits ailleurs en mode simple. Un
                // outil de diagnostic ne jette pas un fait qu'il a collecté, et
                // sous-estimer une magnitude est pire que répéter une date.
                if (!string.IsNullOrWhiteSpace(autre.Details)
                    && !gardee.Details.Contains(autre.Details, StringComparison.Ordinal))
                    gardee.Details = gardee.Details.TrimEnd() + " " + autre.Details.Trim();

                if (string.IsNullOrWhiteSpace(gardee.Recommendation))
                    gardee.Recommendation = autre.Recommendation;

                findings.Remove(autre);
            }

            gardee.Details += Lang.T(
                " Ce fait a été signalé par deux chemins indépendants — le journal de Windows et la surveillance temps réel — ce qui le confirme.",
                " This fact was reported through two independent paths — the Windows log and real-time monitoring — which confirms it.");
        }
    }

    // ------------------------------------------------------------------
    // Construction des incidents BSOD (fusion dumps + événements 1001)
    // ------------------------------------------------------------------

    private static List<BsodIncident> BuildIncidents(DiagnosticReport r)
    {
        var incidents = new List<BsodIncident>();

        foreach (var d in r.Dumps.Where(d =>
                     d.Kind is DumpKind.KernelMinidump or DumpKind.FullMemoryDump && d.BugCheckCode is not null))
        {
            incidents.Add(new BsodIncident
            {
                TimeLocal = d.CrashTimeFromHeader ?? d.LastWriteTime,
                // Code ramené à sa base (0x1000007E → 0x7E) : sans cela, le minidump et
                // MEMORY.DMP d'un même plantage ne se reconnaissent pas — voir Canonique.
                BugCheckCode = BugCheckCatalog.Canonique(d.BugCheckCode!.Value),
                Parameters = d.BugCheckParameters,
                BugCheckName = BugCheckCatalog.NameOf(BugCheckCatalog.Canonique(d.BugCheckCode!.Value)),
                DumpPath = d.Path,
                // Analyse symbolique (Phase 2) : le module fautif nommé par CDB fait foi.
                SuspectDriver = d.FaultingModule,
                Sources = { d.Kind == DumpKind.FullMemoryDump ? "MEMORY.DMP" : "Minidump" },
            });
        }

        // POINT 50. Un Kernel-Power 41 porte un champ BugcheckCode. S'il n'est pas nul,
        // il y a EU un écran bleu — même si aucun fichier de vidage n'a pu être écrit.
        // Ne se fier qu'aux vidages revenait à confondre « je n'ai pas de trace » et
        // « il ne s'est rien passé » : sur POSTE-ELEVE-01, le 14/09/2026, quinze
        // plantages réels étaient annoncés comme « aucun BSOD détecté sur la période ».
        //
        // Le code est écrit en DÉCIMAL dans le XML de l'événement, contrairement au
        // 1001 qui le donne en hexadécimal. Le confondre ferait nommer n'importe quoi.
        var sourceKernelPower = Lang.T("Événement Kernel-Power 41", "Kernel-Power event 41");
        var periodes = ArretsEtDemarrages.Periodes(r.ArretsEtDemarrages); // point 136, lot B
        foreach (var e in r.Events.Where(e => e.Category == EventCategory.PowerLoss))
        {
            if (!uint.TryParse(e.Extracted.GetValueOrDefault("BugcheckCode"), out var codeKp) || codeKp == 0) continue;
            codeKp = BugCheckCatalog.Canonique(codeKp);

            // L'événement 41 est journalisé au REDÉMARRAGE : il suit le plantage de
            // quelques instants. On regroupe donc large plutôt que de compter double.
            var deja = incidents.FirstOrDefault(i => Math.Abs((i.TimeLocal - e.TimeLocal).TotalMinutes) < 15);
            if (deja is not null)
            {
                if (!deja.Sources.Contains(sourceKernelPower)) deja.Sources.Add(sourceKernelPower);
                deja.BugCheckCode ??= codeKp;
                continue;
            }

            incidents.Add(new BsodIncident
            {
                TimeLocal = e.TimeLocal,
                BugCheckCode = codeKp,
                BugCheckName = BugCheckCatalog.NameOf(codeKp),
                Sources = { sourceKernelPower },
                DernierSigneDeVie = SigneDeVieAvant(periodes, e.TimeLocal),
            });
        }

        foreach (var e in r.Events.Where(e => e.Category == EventCategory.Bsod))
        {
            uint? code = ParseHex(e.Extracted.GetValueOrDefault("BugCheckCode")) is uint brut ? BugCheckCatalog.Canonique(brut) : null;
            var existing = incidents.FirstOrDefault(i =>
                Math.Abs((i.TimeLocal - e.TimeLocal).TotalMinutes) < 10 &&
                (code is null || i.BugCheckCode == code));

            var sourceBugCheck = Lang.T("Événement BugCheck 1001", "BugCheck event 1001");
            if (existing is not null)
            {
                if (!existing.Sources.Contains(sourceBugCheck))
                    existing.Sources.Add(sourceBugCheck);
            }
            else
            {
                incidents.Add(new BsodIncident
                {
                    TimeLocal = e.TimeLocal,
                    BugCheckCode = code,
                    BugCheckName = code is null ? Lang.T("(code non extrait)", "(code not extracted)") : BugCheckCatalog.NameOf(code.Value),
                    DumpPath = e.Extracted.GetValueOrDefault("DumpPath"),
                    Sources = { sourceBugCheck },
                });
            }
        }

        // Pilote suspect via TDR proche (cas GPU) — utilisé seulement si CDB n'a rien nommé.
        foreach (var i in incidents.Where(i => i.SuspectDriver is null &&
                                               i.BugCheckCode is 0x116 or 0x117 or 0x119 or 0xEA))
        {
            var tdr = r.Events.FirstOrDefault(e => e.Category == EventCategory.Tdr &&
                Math.Abs((e.TimeLocal - i.TimeLocal).TotalMinutes) < 30);
            if (tdr is not null && tdr.Extracted.TryGetValue("Driver", out var drv) && !string.IsNullOrWhiteSpace(drv))
                i.SuspectDriver = drv;
        }

        // Dédoublonnage : un même crash apparaît souvent deux fois (Minidump + MEMORY.DMP,
        // et parfois l'événement 1001). Même code + horodatages à moins de 5 min = un seul incident.
        var deduped = new List<BsodIncident>();
        foreach (var i in incidents.OrderByDescending(x => x.TimeLocal))
        {
            var dup = deduped.FirstOrDefault(x =>
                x.BugCheckCode == i.BugCheckCode &&
                Math.Abs((x.TimeLocal - i.TimeLocal).TotalMinutes) < 5);
            if (dup is null) { deduped.Add(i); continue; }
            foreach (var s in i.Sources.Where(s => !dup.Sources.Contains(s))) dup.Sources.Add(s);
            dup.SuspectDriver ??= i.SuspectDriver;
            dup.DumpPath ??= i.DumpPath;
            dup.DernierSigneDeVie ??= i.DernierSigneDeVie;
        }
        // Un fichier de vidage date le plantage lui-même (heure écrite dans son en-tête) : le signe
        // de vie n'a plus lieu d'être. L'événement 1001, lui, est écrit au redémarrage comme le 41.
        foreach (var i in deduped.Where(i => i.Sources.Contains("Minidump") || i.Sources.Contains("MEMORY.DMP"))) i.DernierSigneDeVie = null;
        return deduped;
    }

    /// <summary>
    /// POINT 136, lot B — en dessous de cet écart entre le dernier signe de vie et le
    /// redémarrage, l'heure du redémarrage suffit à dater l'écran bleu : rien n'est ajouté.
    /// </summary>
    internal static readonly TimeSpan EcartSigneDeVie = TimeSpan.FromMinutes(15);

    /// <summary>
    /// POINT 136, lot B — le dernier signe de vie avant le redémarrage INATTENDU auquel
    /// appartient un Kernel-Power 41 écrit à <paramref name="quand"/> (dans les 5 minutes qui
    /// suivent le démarrage), s'il précède ce démarrage d'au moins <see cref="EcartSigneDeVie"/>.
    /// Le Kernel-Power 41 est écrit AU DÉMARRAGE SUIVANT : constaté le 15/12/2026 sur un
    /// portable resté éteint 38 jours, dont la carte datait l'écran bleu du 14/12 alors qu'il
    /// s'était produit à la fin de la session du 06/11.
    /// </summary>
    internal static DateTime? SigneDeVieAvant(IEnumerable<PeriodeEteinte> periodes, DateTime quand) =>
        periodes.Where(p => p.FinDeSession == FinDeSession.Inattendue && p.Debut is not null
                            && quand >= p.Fin && quand - p.Fin <= TimeSpan.FromMinutes(5)
                            && p.Fin - p.Debut!.Value >= EcartSigneDeVie)
                .OrderByDescending(p => p.Fin)
                .Select(p => p.Debut)
                .FirstOrDefault();

    private static uint? ParseHex(string? s)
    {
        if (string.IsNullOrWhiteSpace(s)) return null;
        s = s.Trim();
        if (s.StartsWith("0x", StringComparison.OrdinalIgnoreCase)) s = s[2..];
        return uint.TryParse(s, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var v) ? v : null;
    }

    // ------------------------------------------------------------------
    // Règles
    // ------------------------------------------------------------------

    private static void AnalyzeBsodPatterns(DiagnosticReport r)
    {
        if (r.Bsods.Count == 0) return;

        // Un finding par code STOP distinct, avec détection de récurrence.
        foreach (var group in r.Bsods.Where(b => b.BugCheckCode is not null).GroupBy(b => b.BugCheckCode!.Value))
        {
            var entry = BugCheckCatalog.Lookup(group.Key);
            int n = group.Count();
            var last = group.Max(b => b.TimeLocal);
            var drivers = group.Where(b => b.SuspectDriver is not null).Select(b => b.SuspectDriver!).Distinct().ToList();

            var details = Lang.T($"{n} occurrence(s) de l'écran bleu {BugCheckCatalog.NameOf(group.Key)} (0x{group.Key:X8}), dernière le {last:dd/MM/yyyy HH:mm}.", $"{n} occurrence(s) of the {BugCheckCatalog.NameOf(group.Key)} blue screen (0x{group.Key:X8}), last one on {last:yyyy-MM-dd HH:mm}.");
            // Point 136, lot B : la dernière occurrence n'est connue que par le redémarrage qui a suivi.
            if (group.OrderByDescending(b => b.TimeLocal).First().DernierSigneDeVie is { } signe)
                details += Lang.T(
                    $" Cet écran bleu n'est connu que par le redémarrage qui a suivi : il s'est produit après le dernier signe de vie du poste, le {Lang.DateMinute(signe)}, et Windows ne l'a signalé qu'au démarrage du {Lang.DateMinute(last)}.",
                    $" This blue screen is known only from the restart that followed: it happened after the computer's last sign of life, on {Lang.DateMinute(signe)}, and Windows reported it only at the startup of {Lang.DateMinute(last)}.");
            if (entry is not null) details += " " + entry.Description;
            if (drivers.Count > 0) details += Lang.T($" Pilote suspect : {string.Join(", ", drivers)}.", $" Suspect driver: {string.Join(", ", drivers)}.");
            if (last < DebutDePeriode(r)) details += PhraseHorsPeriode(r);

            // Si l'analyse symbolique a nommé un pilote pour TOUS les incidents du groupe,
            // la catégorie de la cause est « Pilote », pas celle générique du code STOP.
            bool allDriverIdentified = group.All(b => b.SuspectDriver is not null &&
                                                     !KernelPseudoModules.Contains(b.SuspectDriver));
            r.Findings.Add(new Finding
            {
                Severity = Severity.Critical,
                Confidence = n >= 2 ? Confidence.High : Confidence.Medium,
                // Un code par code d'arrêt — donc jamais deux conclusions du même code,
                // et rien à fusionner. Sert à reconnaître ce qui vient des SEULS codes
                // d'arrêt, pour le confronter à la mesure (point 82).
                Code = $"{PrefixeCodeArret}{group.Key:X}",
                Category = allDriverIdentified ? FaultCategory.Driver : entry?.Category ?? FaultCategory.Driver,
                Title = n >= 2
                    ? Lang.T($"BSOD récurrent : {BugCheckCatalog.NameOf(group.Key)} ({n}×)", $"Recurring BSOD: {BugCheckCatalog.NameOf(group.Key)} ({n}×)")
                    : Lang.T($"BSOD : {BugCheckCatalog.NameOf(group.Key)}", $"BSOD: {BugCheckCatalog.NameOf(group.Key)}"),
                Details = details,
                Recommendation = entry?.Advice ?? Lang.T("Ce code d'arrêt n'est pas encore décrit par FaultTracePC. Pour nommer le module fautif, installer, s'ils manquent, les « Debugging Tools for Windows » (Windows SDK) ou WinDbg : FaultTracePC analysera alors lui-même le fichier de vidage au prochain scan.", "FaultTracePC does not describe this stop code yet. To name the faulting module, install the Debugging Tools for Windows (Windows SDK) or WinDbg if they are missing: FaultTracePC will then analyse the dump file itself at the next scan."),
                DerniereTrace = last,
            });
        }

        var noCode = r.Bsods.Count(b => b.BugCheckCode is null);
        if (noCode > 0)
        {
            r.Findings.Add(new Finding
            {
                Severity = Severity.Warning,
                Confidence = Confidence.Medium,
                Category = FaultCategory.None,
                Title = Lang.T($"{noCode} crash(s) sans code STOP extrait", $"{noCode} crash(es) with no STOP code extracted"),
                Details = Lang.T("Un redémarrage après erreur a été journalisé mais le code n'a pas pu être lu (dump absent ou purgé).", "A restart after an error was logged, but the code could not be read (dump missing or purged)."),
                Recommendation = Lang.T("Vérifier que la création de dumps est activée : Système > Paramètres avancés > Démarrage et récupération > « Image mémoire du noyau ».", "Check that dump creation is enabled: System > Advanced system settings > Startup and Recovery > “Kernel memory dump”.")
            });
        }
    }

    /// <summary>
    /// Identifiants WHEA dont la gravité est établie : 17 = erreur matérielle CORRIGÉE,
    /// 18 = erreur matérielle FATALE. Les autres ne sont pas classés ici — on préfère
    /// ne rien affirmer plutôt que de deviner la gravité d'un code qu'on n'a pas vérifié.
    /// </summary>
    private static readonly int[] WheaCorrige = { 17 };
    internal static readonly int[] WheaFatal = { 18 };

    private static void AnalyzeWhea(DiagnosticReport r)
    {
        var whea = r.Events.Where(e => e.Category == EventCategory.Whea).ToList();
        if (whea.Count == 0) return;

        bool bsod124 = r.Bsods.Any(b => b.BugCheckCode == 0x124);
        var corriges = whea.Where(e => WheaCorrige.Contains(e.EventId)).ToList();
        var fatales = whea.Where(e => WheaFatal.Contains(e.EventId)).ToList();
        bool tousCorriges = corriges.Count == whea.Count;

        // POINT 48. Le composant est écrit dans l'événement ; il était lu, puis ignoré.
        // « Le processeur a signalé N erreurs » n'est pas faux — sur Intel les ports
        // racines PCIe sont dans le paquet du processeur — mais pour qui lit, c'est
        // trompeur : le fautif est un lien et son périphérique, pas un cœur.
        var composants = whea.Select(e => e.Extracted.GetValueOrDefault("Composant"))
                             .Where(c => !string.IsNullOrEmpty(c)).Distinct().ToList();
        var triplets = whea.Select(e => e.Extracted.GetValueOrDefault("Bdf"))
                           .Where(b => !string.IsNullOrEmpty(b)).Distinct().Take(3).ToList();

        bool pcie = composants.Any(c => c!.Contains("PCI Express", StringComparison.OrdinalIgnoreCase));
        bool coeur = composants.Any(c => c!.Contains("Processor Core", StringComparison.OrdinalIgnoreCase)
                                      || c!.Contains("Cache Hierarchy", StringComparison.OrdinalIgnoreCase));
        bool memoire = composants.Any(c => c!.Contains("Memory Controller", StringComparison.OrdinalIgnoreCase));

        // Une erreur CORRIGÉE veut dire que le matériel a récupéré : rien n'a été perdu.
        // La classer critique au même titre qu'une erreur fatale faisait paniquer pour
        // un lien qui fonctionne — et détournait de la seule piste utile.
        var severite = (fatales.Count > 0 || bsod124) ? Severity.Critical
                     : tousCorriges ? Severity.Warning
                     : whea.Count >= 5 ? Severity.Critical
                     : Severity.Warning;

        var quoi = pcie ? Lang.T("lien PCI Express", "PCI Express link")
                 : memoire ? Lang.T("contrôleur mémoire", "memory controller")
                 : coeur ? Lang.T("processeur", "processor")
                 : Lang.T("matériel", "hardware");

        var titre = tousCorriges
            ? Lang.T($"{whea.Count} erreur(s) matérielle(s) CORRIGÉE(S) — {quoi}", $"{whea.Count} CORRECTED hardware error(s) — {quoi}")
            : Lang.T($"Erreurs matérielles WHEA détectées ({whea.Count}) — {quoi}", $"Hardware errors reported by WHEA ({whea.Count}) — {quoi}");

        var details = new List<string>();
        details.Add(tousCorriges
            ? Lang.T($"Windows a enregistré {whea.Count} erreur(s) matérielle(s) CORRIGÉE(S) (WHEA-Logger {string.Join(", ", whea.Select(e => e.EventId).Distinct().OrderBy(x => x))}) : le matériel a récupéré à chaque fois, aucune donnée n'a été perdue.",
                     $"Windows recorded {whea.Count} CORRECTED hardware error(s) (WHEA-Logger {string.Join(", ", whea.Select(e => e.EventId).Distinct().OrderBy(x => x))}): the hardware recovered every time and no data was lost.")
            : Lang.T($"Windows a enregistré {whea.Count} erreur(s) matérielle(s) (WHEA-Logger) sur la période.",
                     $"Windows recorded {whea.Count} hardware error(s) (WHEA-Logger) over the period."));

        if (composants.Count > 0)
            details.Add(Lang.T($"Composant mis en cause : {string.Join(", ", composants!)}.", $"Component implicated: {string.Join(", ", composants!)}."));
        if (triplets.Count > 0)
            details.Add(Lang.T($"Lien concerné (bus:appareil:fonction) : {string.Join(", ", triplets!)}. C'est cette adresse qui désigne le périphérique fautif, pas le processeur qui la rapporte.",
                               $"Link involved (bus:device:function): {string.Join(", ", triplets!)}. That address names the faulty device — not the processor reporting it."));
        if (bsod124)
            details.Add(Lang.T("Un écran bleu WHEA_UNCORRECTABLE_ERROR (0x124) confirme une erreur matérielle fatale.", "A WHEA_UNCORRECTABLE_ERROR (0x124) blue screen confirms a fatal hardware error."));
        details.Add(Lang.T($"Dernier événement : {whea.Max(e => e.TimeLocal):dd/MM/yyyy HH:mm}.", $"Last event: {whea.Max(e => e.TimeLocal):yyyy-MM-dd HH:mm}."));
        if (!pcie)
            details.Add(Lang.T($"Matériel de la machine : CPU {r.System.Cpu.Name} · carte mère {r.System.Bios.BaseboardManufacturer} {r.System.Bios.BaseboardProduct} (BIOS {r.System.Bios.Version}).",
                               $"Machine hardware: CPU {r.System.Cpu.Name} · motherboard {r.System.Bios.BaseboardManufacturer} {r.System.Bios.BaseboardProduct} (BIOS {r.System.Bios.Version})."));

        string reco;
        if (pcie && tousCorriges)
            reco = Lang.T(
                "Ce sont des erreurs de LIEN, pas de processeur : ni l'overclocking, ni la mémoire XMP, ni l'alimentation ne sont en cause ici. "
                + "Dans l'ordre : réenfoncer la carte dans son connecteur après avoir débranché le secteur ; désactiver la gestion d'alimentation du lien "
                + "(Options d'alimentation → Paramètres avancés → PCI Express → Gestion de l'alimentation de l'état de liaison → Désactivé) ; "
                + "mettre à jour le pilote du périphérique concerné ; enfin, forcer une génération PCIe inférieure dans le BIOS. "
                + "Mesurer le nombre d'erreurs par heure sous tension avant et après chaque étape : c'est le seul moyen de savoir laquelle a servi.",
                "These are LINK errors, not processor errors: neither overclocking, nor XMP memory, nor the power supply is involved here. "
                + "In order: reseat the card in its slot after unplugging the mains; turn off link state power management "
                + "(Power Options → Advanced settings → PCI Express → Link State Power Management → Off); "
                + "update the driver of the device concerned; finally, force a lower PCIe generation in the BIOS. "
                + "Measure the number of errors per powered hour before and after each step: that is the only way to know which one helped.");
        else if (memoire)
            reco = Lang.T(
                "Le contrôleur mémoire est mis en cause : retirer tout profil XMP/EXPO, tester les barrettes une par une avec MemTest86, et mettre à jour le BIOS.",
                "The memory controller is implicated: remove any XMP/EXPO profile, test the sticks one at a time with MemTest86, and update the BIOS.");
        else
            reco = Lang.T(
                "Vérifier les températures et la stabilité de l'alimentation ; retirer tout overclocking/XMP ; mettre à jour le BIOS. "
                + "Des WHEA récurrentes pointent vers CPU, carte mère, alimentation ou RAM — à tester dans cet ordre.",
                "Check temperatures and power supply stability; remove any overclocking/XMP; update the BIOS. "
                + "Recurring WHEA errors point to the CPU, motherboard, power supply or RAM — test in that order.");

        r.Findings.Add(new Finding
        {
            Severity = severite,
            Confidence = (fatales.Count > 0 || bsod124) ? Confidence.High : Confidence.Medium,
            Category = FaultCategory.Hardware,
            // Même identifiant de fait que la règle d'alerte « whea » : les deux
            // rapportent la même erreur, vue par deux chemins. Voir FusionnerLesDoublons.
            Code = "whea",
            Title = titre,
            Details = string.Join(" ", details),
            Recommendation = reco
        });
    }

    private static void AnalyzeMemory(DiagnosticReport r)
    {
        // Les incidents dont l'analyse symbolique a nommé un vrai pilote ne comptent PAS
        // comme suspicion RAM : leur cause est connue, inutile d'inquiéter sur le matériel.
        var memBsods = r.Bsods.Where(b => b.BugCheckCode is 0x1A or 0x50 or 0x4E or 0x12B &&
                                          (b.SuspectDriver is null || KernelPseudoModules.Contains(b.SuspectDriver)))
                              .ToList();
        var diagErrors = r.Events.Any(e => e.Category == EventCategory.MemoryDiag &&
                                           e.Extracted.GetValueOrDefault("HasErrors") == "True");
        var diagOk = r.Events.Any(e => e.Category == EventCategory.MemoryDiag &&
                                       e.Extracted.GetValueOrDefault("HasErrors") == "False");

        if (diagErrors)
        {
            r.Findings.Add(new Finding
            {
                Severity = Severity.Critical,
                Confidence = Confidence.High,
                Category = FaultCategory.Memory,
                Title = Lang.T("RAM défectueuse confirmée par le diagnostic mémoire Windows", "Faulty RAM confirmed by the Windows memory diagnostic"),
                Details = Lang.T("Le diagnostic mémoire Windows (mdsched) a détecté des erreurs matérielles sur la période analysée.", "The Windows memory diagnostic (mdsched) found hardware errors over the period analysed.") + HardwareRamList(r),
                Recommendation = Lang.T("Tester les barrettes une par une (MemTest86, plusieurs passes) et remplacer la barrette fautive. Désactiver XMP le temps du test.", "Test the sticks one at a time (MemTest86, several passes) and replace the faulty one. Disable XMP for the duration of the test.")
            });
        }
        else if (memBsods.Count >= 2)
        {
            // Nuance importante : si la virtualisation monopolise la RAM, la piste
            // logicielle est au moins aussi crédible que la RAM physique — on le dit.
            bool vmHeavy = VirtualizationBytes(r) > (long)r.System.Os.TotalVisibleMemoryKB * 1024 / 5;
            r.Findings.Add(new Finding
            {
                Severity = Severity.Critical,
                // Point 82 : un diagnostic mémoire Windows sans erreur ne confirme pas la RAM.
                Confidence = vmHeavy || diagOk ? Confidence.Low : Confidence.Medium,
                Category = FaultCategory.Memory,
                Title = vmHeavy
                    ? Lang.T("BSOD mémoire récurrents — RAM défectueuse OU pénurie causée par la virtualisation", "Recurring memory BSODs — faulty RAM OR a shortage caused by virtualisation")
                    : Lang.T("Suspicion de RAM défectueuse (BSOD mémoire récurrents)", "Suspected faulty RAM (recurring memory BSODs)"),
                Details = Lang.T($"{memBsods.Count} BSOD de type mémoire (MEMORY_MANAGEMENT / PAGE_FAULT…) sur la période.", $"{memBsods.Count} memory-type BSOD (MEMORY_MANAGEMENT / PAGE_FAULT…) over the period.")
                          + (diagOk ? Lang.T(" Le dernier diagnostic mémoire Windows n'avait rien détecté — MemTest86 est plus sensible.", " The last Windows memory diagnostic found nothing — MemTest86 is more sensitive.") : "")
                          + (vmHeavy ? Lang.T(" ATTENTION : la virtualisation (vmmem) réserve une grosse part de la RAM — voir la conclusion dédiée ; un manque de mémoire peut produire ces mêmes écrans bleus sans que la RAM soit défectueuse.", " CAUTION: virtualisation (vmmem) reserves a large share of the RAM — see the dedicated conclusion; a memory shortage can produce these very same blue screens without the RAM being faulty.") : "")
                          + HardwareRamList(r),
                Recommendation = (vmHeavy ? Lang.T("1) Limiter la mémoire de la virtualisation (voir conclusion dédiée). 2) ", "1) Cap the memory given to virtualisation (see the dedicated conclusion). 2) ") : "")
                               + Lang.T(
                                   "Lancer MemTest86 (4+ passes) pour exclure la RAM physique. Si XMP/DOCP est actif, le désactiver et re-tester. "
                                   + "L'analyse symbolique WinDbg (case « Analyse profonde » cochée) nommera le module fautif et permettra de trancher.",
                                   "Run MemTest86 (4+ passes) to rule out the physical RAM. If XMP/DOCP is enabled, disable it and test again. "
                                   + "Symbolic analysis with WinDbg (the “Deep analysis” box ticked) will name the faulting module and settle the question.")
            });
        }
    }

    /// <summary>Modules « fautifs » de CDB qui ne désignent pas un vrai pilote tiers.</summary>
    private static readonly HashSet<string> KernelPseudoModules = new(StringComparer.OrdinalIgnoreCase)
    {
        "ntoskrnl.exe", "ntkrnlmp.exe", "ntkrnlpa.exe", "ntkrpamp.exe",
        "memory_corruption", "hardware", "Unknown_Image", "Pool_Corruption", "win32k.sys", "win32kfull.sys",
    };

    /// <summary>
    /// Exploite les verdicts de l'analyse symbolique CDB (Phase 2) :
    /// pilote fautif nommé, récurrence par pilote, et interprétation honnête des
    /// pseudo-modules (memory_corruption → RAM, ntoskrnl → souvent RAM/matériel).
    /// </summary>
    private static void AnalyzeFaultingDrivers(DiagnosticReport r)
    {
        var analyzed = r.Dumps.Where(d => d.DeepAnalyzed && !string.IsNullOrEmpty(d.FaultingModule)).ToList();
        if (analyzed.Count == 0) return;

        // 1) Vrais pilotes désignés par l'analyse symbolique
        foreach (var g in analyzed
                     .Where(d => !KernelPseudoModules.Contains(d.FaultingModule!))
                     .GroupBy(d => d.FaultingModule!, StringComparer.OrdinalIgnoreCase))
        {
            var inv = Collectors.DriverCollector.FindBySysName(r.System.Drivers, g.Key);
            var invInfo = inv is null ? ""
                : Lang.T($" Pilote installé : {inv.DisplayName} — {inv.CompanyName} v{inv.FileVersion}", $" Installed driver: {inv.DisplayName} — {inv.CompanyName} v{inv.FileVersion}")
                  // Deux dates coexistent pour un même pilote : celle du FICHIER .sys et
                  // celle du PAQUET déclaré par Windows. Les afficher toutes deux comme
                  // « le pilote du … » donnait deux dates contradictoires dans le même
                  // rapport. On dit désormais laquelle on montre.
                  + (inv.FileDate is { } fd ? Lang.T($" (fichier du {fd:dd/MM/yyyy})", $" (file dated {fd:yyyy-MM-dd})") : "") + ".";
            bool isMicrosoft = inv?.IsMicrosoft ?? false;

            // Le pilote a-t-il été mis à jour APRÈS le dernier crash ? Si oui, le correctif
            // est peut-être déjà en place — information précieuse, on la donne.
            var lastCrash = g.Max(d => d.CrashTimeFromHeader ?? d.LastWriteTime);
            bool updatedSince = inv?.FileDate is { } fdate && fdate > lastCrash;

            var processes = g.Select(d => d.CrashProcessName)
                             .Where(p => !string.IsNullOrEmpty(p)).Distinct().ToList();

            string reco;
            var kb = DriverKnowledgeBase.Lookup(g.Key);
            if (kb is not null)
            {
                // Signature connue : contexte et correctif précis, éprouvés.
                invInfo += $" [{kb.Owner}] {kb.Context}";
                reco = kb.Fix
                     + (updatedSince ? Lang.T(" Note : le pilote a déjà été mis à jour depuis le dernier crash — le correctif est peut-être déjà en place ; surveiller.", " Note: the driver has already been updated since the last crash — the fix may already be in place; keep an eye on it.") : "");
            }
            else if (isMicrosoft)
            {
                reco = Lang.T($"{g.Key} est un composant de Windows : la correction passe par Windows Update, pas par un site d'éditeur. ", $"{g.Key} is a Windows component: the fix comes through Windows Update, not from a vendor website. ")
                     + Lang.T("Le script de réparation vérifie et applique lui-même ces mises à jour (WSL, Windows Update) et t'affiche le résultat. ", "The repair script checks and applies those updates itself (WSL, Windows Update) and shows you the result. ")
                     + (updatedSince
                         ? Lang.T("Bonne nouvelle : le pilote a été mis à jour depuis le dernier crash — le correctif est peut-être déjà en place ; surveiller si le crash se reproduit.", "Good news: the driver has been updated since the last crash — the fix may already be in place; watch whether the crash comes back.")
                         : Lang.T("Si le crash persiste système à jour, limiter la charge du composant déclencheur en attendant un correctif Microsoft.", "If the crash persists on an up-to-date system, reduce the load on the triggering component while waiting for a Microsoft fix."));
            }
            else
            {
                reco = Lang.T($"Mettre à jour {g.Key} depuis le site de l'éditeur", $"Update {g.Key} from the vendor's website")
                     + (inv is not null && !string.IsNullOrEmpty(inv.CompanyName) ? $" ({inv.CompanyName})" : "")
                     + Lang.T(", ou désinstaller le logiciel associé s'il ne sert plus. ", ", or uninstall the associated software if it is no longer used. ")
                     + Lang.T("Si le crash persiste avec la dernière version, revenir à une version antérieure stable.", "If the crash persists with the latest version, roll back to an earlier stable one.")
                     + (updatedSince ? Lang.T(" Note : le pilote a déjà été mis à jour depuis le dernier crash — le problème est peut-être déjà résolu.", " Note: the driver has already been updated since the last crash — the problem may already be solved.") : "");
            }

            r.Findings.Add(new Finding
            {
                Severity = Severity.Critical,
                Confidence = g.Count() >= 2 ? Confidence.High : Confidence.Medium,
                Category = FaultCategory.Driver,
                Code = "driver.identified",
                Subject = g.Key,
                Title = g.Count() >= 2
                    ? Lang.T($"Pilote fautif identifié (récurrent) : {g.Key} — {g.Count()} crashs", $"Faulting driver identified (recurring): {g.Key} — {g.Count()} crashes")
                    : Lang.T($"Pilote fautif identifié : {g.Key}", $"Faulting driver identified: {g.Key}"),
                Details = Lang.T($"L'analyse symbolique WinDbg (!analyze) désigne {g.Key} dans {g.Count()} dump(s).", $"Symbolic analysis with WinDbg (!analyze) names {g.Key} in {g.Count()} dump(s).")
                          + (g.First().FailureBucket is { } b ? Lang.T($" Signature : {b}.", $" Signature: {b}.") : "")
                          + (processes.Count > 0 ? Lang.T($" Processus déclencheur : {string.Join(", ", processes)}.", $" Triggering process: {string.Join(", ", processes)}.") : "")
                          + invInfo
                          + (updatedSince ? Lang.T($" ⚠ Le pilote a été mis à jour APRÈS le dernier crash ({lastCrash:dd/MM/yyyy}).", $" ⚠ The driver was updated AFTER the last crash ({lastCrash:yyyy-MM-dd}).") : ""),
                Recommendation = reco
            });
        }

        // 2) Pseudo-modules : CDB n'a pas pu incriminer un pilote → lecture honnête
        var pseudo = analyzed.Where(d => KernelPseudoModules.Contains(d.FaultingModule!)).ToList();
        var memCorruption = pseudo.Count(d =>
            d.FaultingModule!.Equals("memory_corruption", StringComparison.OrdinalIgnoreCase));
        if (memCorruption > 0)
        {
            r.Findings.Add(new Finding
            {
                Severity = Severity.Critical,
                Confidence = memCorruption >= 2 ? Confidence.High : Confidence.Medium,
                Category = FaultCategory.Memory,
                Title = Lang.T($"Corruption mémoire détectée par l'analyse symbolique ({memCorruption} dump(s))", $"Memory corruption found by symbolic analysis ({memCorruption} dump(s))"),
                Details = Lang.T(
                              "WinDbg conclut à « memory_corruption » : la mémoire a été altérée sans qu'un pilote précis "
                              + "puisse être incriminé. Ce verdict pointe le plus souvent vers la RAM physique (ou un "
                              + "overclocking/XMP instable), parfois vers un pilote qui écrit hors de sa zone.",
                              "WinDbg concludes “memory_corruption”: memory was altered without any specific driver "
                              + "being blamed. That verdict most often points to the physical RAM (or unstable "
                              + "overclocking/XMP), sometimes to a driver writing outside its own area.")
                          + HardwareRamList(r),
                Recommendation = Lang.T(
                                 "MemTest86 en priorité (4+ passes, XMP désactivé). Si la RAM est saine, activer le "
                                 + "vérificateur de pilotes avec précaution (voir le script de réparation).",
                                 "MemTest86 first (4+ passes, XMP disabled). If the RAM is sound, enable Driver Verifier "
                                 + "carefully (see the repair script).")
            });
        }
        else if (pseudo.Count > 0 && analyzed.Count == pseudo.Count)
        {
            r.Findings.Add(new Finding
            {
                Severity = Severity.Warning,
                Confidence = Confidence.Low,
                Category = FaultCategory.None,
                Title = Lang.T("Analyse symbolique sans coupable direct", "Symbolic analysis with no direct culprit"),
                Details = Lang.T(
                    $"CDB désigne le noyau Windows ({string.Join(", ", pseudo.Select(d => d.FaultingModule).Distinct())}) — "
                    + "cela signifie généralement que le vrai fautif (RAM, matériel ou pilote masqué) a corrompu "
                    + "l'état du système avant le crash, pas que Windows lui-même est en cause.",
                    $"CDB names the Windows kernel ({string.Join(", ", pseudo.Select(d => d.FaultingModule).Distinct())}) — "
                    + "this usually means the real culprit (RAM, hardware or a hidden driver) corrupted the system "
                    + "state before the crash, not that Windows itself is at fault."),
                Recommendation = Lang.T("Croiser avec les autres conclusions (WHEA, mémoire, disque) ; tester la RAM.",
                                        "Cross-check with the other conclusions (WHEA, memory, disk); test the RAM.")
            });
        }
    }

    /// <summary>
    /// Saturation de la mémoire virtuelle détectée par Windows lui-même
    /// (Resource-Exhaustion-Detector 2004) : cause LOGICIELLE, avec les processus
    /// coupables nommés — cas typique d'un logiciel de virtualisation ou d'une fuite mémoire.
    /// </summary>
    private static void AnalyzeResourceExhaustion(DiagnosticReport r)
    {
        var events = r.Events.Where(e => e.Category == EventCategory.ResourceExhaustion).ToList();
        if (events.Count == 0) return;

        var culprits = events
            .SelectMany(e => (e.Extracted.GetValueOrDefault("Processus") ?? "").Split(", ", StringSplitOptions.RemoveEmptyEntries))
            .GroupBy(p => p, StringComparer.OrdinalIgnoreCase)
            .OrderByDescending(g => g.Count())
            .Select(g => $"{g.Key} ({g.Count()}×)")
            .Take(5).ToList();

        r.Findings.Add(new Finding
        {
            Severity = events.Count >= 2 ? Severity.Critical : Severity.Warning,
            Confidence = Confidence.High,
            // Point 115 : une mémoire saturée n'est pas une corruption de Windows.
            Category = FaultCategory.Resources,
            // Même identifiant de fait que la règle d'alerte « exhaustion ».
            Code = "exhaustion",
            Title = Lang.T($"Mémoire saturée : Windows a détecté l'épuisement de la mémoire virtuelle ({events.Count}×)", $"Memory exhausted: Windows detected virtual memory exhaustion ({events.Count}×)"),
            Details = Lang.T("Windows a diagnostiqué une pénurie de mémoire virtuelle (événement Resource-Exhaustion-Detector 2004). ", "Windows diagnosed a virtual memory shortage (Resource-Exhaustion-Detector event 2004). ")
                      + (culprits.Count > 0
                          ? Lang.T($"Processus les plus gourmands identifiés par Windows : {string.Join(", ", culprits)}. ", $"Most demanding processes identified by Windows: {string.Join(", ", culprits)}. ")
                          : "")
                      + Lang.T(
                          "Ce profil est LOGICIEL : un programme consomme toute la mémoire (virtualisation, fuite mémoire, trop d'applications), "
                          + "ce qui provoque gels, plantages d'applications et parfois des BSOD mémoire — sans que la RAM soit défectueuse.",
                          "This profile is a SOFTWARE one: a program eats all the memory (virtualisation, memory leak, too many applications), "
                          + "which causes freezes, application crashes and sometimes memory BSODs — without the RAM being faulty.")
                      + Lang.T($" Dernière occurrence : {events.Max(e => e.TimeLocal):dd/MM/yyyy HH:mm}.", $" Last occurrence: {events.Max(e => e.TimeLocal):yyyy-MM-dd HH:mm}."),
            Recommendation = Lang.T(
                "Limiter la mémoire du processus en cause (ex. pour la virtualisation : réduire la RAM allouée aux VM, "
                + "ou fichier .wslconfig pour WSL/Docker avec « memory=8GB »). Vérifier la taille du fichier d'échange "
                + "(recommandé : géré automatiquement). Le script de réparation inclut ces vérifications.",
                "Cap the memory of the process at fault (for virtualisation: reduce the RAM given to the VMs, "
                + "or a .wslconfig file for WSL/Docker with “memory=8GB”). Check the page file size "
                + "(recommended: managed automatically). The repair script includes those checks.")
        });
    }

    /// <summary>État mémoire au moment du scan (instantané) : signale une pression mémoire en cours.</summary>
    private static void AnalyzeMemoryPressureNow(DiagnosticReport r)
    {
        var os = r.System.Os;
        if (os.TotalVirtualMemoryKB == 0) return;
        var commitUsedPct = 100.0 * (os.TotalVirtualMemoryKB - os.FreeVirtualMemoryKB) / os.TotalVirtualMemoryKB;
        var physUsedPct = os.TotalVisibleMemoryKB == 0 ? 0
            : 100.0 * (os.TotalVisibleMemoryKB - os.FreePhysicalMemoryKB) / os.TotalVisibleMemoryKB;
        if (commitUsedPct < 90 && physUsedPct < 92) return;

        var top = r.Processes.Take(3)
            .Select(p => $"{p.Name} ({FormatBytes((ulong)p.PrivateBytes)})").ToList();

        r.Findings.Add(new Finding
        {
            Severity = Severity.Warning,
            Confidence = Confidence.High,
            Category = FaultCategory.Resources,
            Title = Lang.T($"Pression mémoire ÉLEVÉE en ce moment ({commitUsedPct:0} % de la mémoire virtuelle utilisée)", $"Memory pressure is HIGH right now ({commitUsedPct:0}% of virtual memory in use)"),
            Details = Lang.T($"Au moment du scan : mémoire physique utilisée à {physUsedPct:0} %, mémoire virtuelle (RAM + fichier d'échange) à {commitUsedPct:0} %. ", $"At scan time: physical memory {physUsedPct:0}% used, virtual memory (RAM + page file) {commitUsedPct:0}% used. ")
                      + (top.Count > 0 ? Lang.T($"Plus gros consommateurs actuels : {string.Join(", ", top)}.", $"Largest current consumers: {string.Join(", ", top)}.") : ""),
            Recommendation = Lang.T("Voir la section « Processus en cours » du rapport pour le détail complet, et réduire la consommation du ou des processus en tête.", "See the “Running processes” section of the report for the full detail, and reduce the consumption of the leading process(es).")
        });
    }

    /// <summary>Mémoire privée cumulée des conteneurs de virtualisation (WSL2/Docker/Hyper-V).</summary>
    internal static long VirtualizationBytes(DiagnosticReport r) =>
        r.Processes.Where(p => p.Name.StartsWith("vmmem", StringComparison.OrdinalIgnoreCase) ||
                               p.Name.Equals("vmwp", StringComparison.OrdinalIgnoreCase))
                   .Sum(p => p.PrivateBytes);

    /// <summary>
    /// Nomme explicitement la virtualisation (vmmem…) quand elle réserve une part
    /// importante de la RAM — même sans saturation au moment du scan. C'est la cause
    /// la plus fréquente des « plus de mémoire » incompris sur les postes de dev/admin.
    /// </summary>
    private static void AnalyzeVirtualizationMemory(DiagnosticReport r)
    {
        var vmBytes = VirtualizationBytes(r);
        var totalBytes = (long)r.System.Os.TotalVisibleMemoryKB * 1024;
        if (totalBytes == 0 || vmBytes < totalBytes * 0.20) return;

        var pct = 100.0 * vmBytes / totalBytes;
        var vmNames = string.Join(", ", r.Processes
            .Where(p => p.Name.StartsWith("vmmem", StringComparison.OrdinalIgnoreCase))
            .Select(p => $"{p.Name} ({FormatBytes((ulong)p.PrivateBytes)})"));
        bool memCrashes = r.Bsods.Any(b => b.BugCheckCode is 0x1A or 0x50 or 0x4E or 0x12B) ||
                          r.Events.Any(e => e.Category == EventCategory.ResourceExhaustion);

        r.Findings.Add(new Finding
        {
            Severity = memCrashes ? Severity.Warning : Severity.Info,
            Confidence = Confidence.High,
            Category = FaultCategory.Resources,
            Title = Lang.T($"La virtualisation réserve {FormatBytes((ulong)vmBytes)} de RAM ({pct:0} %) — {vmNames.Split(' ')[0]}", $"Virtualisation is reserving {FormatBytes((ulong)vmBytes)} of RAM ({pct:0}%) — {vmNames.Split(' ')[0]}"),
            Details = Lang.T($"Les processus de virtualisation ({vmNames}) occupent {pct:0} % de la mémoire de la machine. ", $"The virtualisation processes ({vmNames}) are using {pct:0}% of the machine's memory. ")
                      + Lang.T(
                          "« vmmem » héberge WSL2, Docker Desktop ou les machines virtuelles Hyper-V : par défaut il peut "
                          + "grossir jusqu'à consommer presque toute la RAM, ce qui provoque gels et plantages d'applications",
                          "“vmmem” hosts WSL2, Docker Desktop or Hyper-V virtual machines: by default it can grow until "
                          + "it consumes nearly all the RAM, which causes freezes and application crashes")
                      + (memCrashes
                          ? Lang.T(
                              " — et des BSOD de type mémoire peuvent en découler quand un pilote gère mal la pénurie. "
                              + "Vu les crashs mémoire relevés sur cette machine, cette piste LOGICIELLE doit être vérifiée "
                              + "AVANT de conclure à une RAM défectueuse.",
                              " — and memory-type BSODs can follow when a driver handles the shortage badly. "
                              + "Given the memory crashes seen on this machine, this SOFTWARE lead must be checked "
                              + "BEFORE concluding that the RAM is faulty.")
                          : "."),
            Recommendation = Lang.T(
                "Limiter la mémoire de la virtualisation : pour WSL2/Docker, créer le fichier "
                + @"%USERPROFILE%\.wslconfig contenant deux lignes « [wsl2] » puis « memory=8GB » (à adapter), "
                + "puis exécuter « wsl --shutdown ». Pour une VM Hyper-V : réduire sa RAM ou activer la mémoire dynamique.",
                "Cap the memory given to virtualisation: for WSL2/Docker, create the file "
                + @"%USERPROFILE%\.wslconfig containing two lines, “[wsl2]” then “memory=8GB” (adjust to taste), "
                + "then run “wsl --shutdown”. For a Hyper-V VM: reduce its RAM or enable dynamic memory.")
        });
    }

    /// <summary>
    /// Signale les crashs plus anciens que la fenêtre d'analyse : leurs événements
    /// (BugCheck 1001, saturation mémoire…) n'ont pas pu être corrélés.
    /// </summary>
    private static void AnalyzeDumpWindow(DiagnosticReport r)
    {
        var cutoff = DateTime.Now.AddDays(-r.ScanPeriodDays);
        var older = r.Bsods.Where(b => b.TimeLocal < cutoff).ToList();
        if (older.Count == 0) return;

        r.Findings.Add(new Finding
        {
            Severity = Severity.Info,
            Confidence = Confidence.High,
            Category = FaultCategory.None,
            Title = Lang.T($"{older.Count} crash(s) antérieurs à la période analysée ({r.ScanPeriodDays} jours)", $"{older.Count} crash(es) older than the period analysed ({r.ScanPeriodDays} days)"),
            Details = Lang.T($"Des dumps de crash datent d'avant la fenêtre d'analyse (le plus récent : {older.Max(b => b.TimeLocal):dd/MM/yyyy}). ", $"Some crash dumps predate the analysis window (most recent: {older.Max(b => b.TimeLocal):yyyy-MM-dd}). ")
                      + Lang.T("Le journal d'événements de ces dates n'a donc pas été examiné : le diagnostic de ces crashs est incomplet.", "The event log for those dates was therefore not examined: the diagnosis of those crashes is incomplete."),
            Recommendation = Lang.T("Relancer le scan avec une période de 90 jours pour corréler ces crashs avec les événements de l'époque.", "Run the scan again with a 90-day period to correlate those crashes with the events of the time.")
        });
    }

    /// <summary>
    /// Transforme les alertes préventives (émises en temps réel par le service) en
    /// conclusions du diagnostic. Une alerte déjà couverte par une analyse de contexte
    /// de crash n'est pas répétée : on évite les doublons dans le rapport.
    /// </summary>
    private static void AnalyzePreventiveAlerts(DiagnosticReport r, FlightInfo f)
    {
        if (f.Alerts.Count == 0) return;

        // Catégories déjà expliquées par un contexte de crash (surchauffe/saturation mesurées).
        var covered = new HashSet<string>(StringComparer.Ordinal);
        foreach (var ctx in f.Contexts)
        {
            if (ctx.Samples.Any(s => s.CpuTemp >= 90)) covered.Add("cpu_temp");
            if (ctx.Samples.Any(s => s.GpuTemp >= 92)) covered.Add("gpu_temp");
            if (ctx.Samples.Any(s => s.CommitPct >= 95)) covered.Add("commit");
        }

        // POINT 112. Une alerte WHEA écrite avant la 1.8.1 ne porte ni numéro
        // d'événement ni niveau fiable : elle est « crit » par défaut. Le journal de
        // Windows de la même période, lui, porte le vrai numéro. Voir RelireWheaAncienne.
        var wheaDuJournal = r.Events.Where(e => e.Category == EventCategory.Whea).ToList();
        var alertes = f.Alerts.Select(a => RelireWheaAncienne(a, wheaDuJournal))
                              .Select(RelireTemperature).ToList();

        foreach (var g in alertes.GroupBy(a => a.RuleId))
        {
            if (covered.Contains(g.Key)) continue;

            // Le texte de la carte vient de l'alerte la plus GRAVE (la plus récente
            // d'entre elles), pas simplement de la plus récente : depuis le point
            // 98, une même règle WHEA peut mêler erreurs corrigées (« à surveiller »)
            // et erreurs graves. Une carte critique titrée « erreur corrigée »
            // se contredirait.
            var latest = g.OrderBy(a => a.Level == "crit" ? 0 : 1)
                          .ThenByDescending(a => a.Time).First();
            r.Findings.Add(new Finding
            {
                Severity = g.Any(a => a.Level == "crit") ? Severity.Critical : Severity.Warning,
                Confidence = Confidence.High,
                // L'identifiant de la règle EST l'identifiant du fait : c'est lui qui
                // permet de reconnaître la même erreur rapportée par le journal de
                // Windows. Voir FusionnerLesDoublons.
                Code = g.Key,
                Category = latest.RuleId switch
                {
                    "cpu_temp" or "gpu_temp" or "whea" or "power41" => FaultCategory.Hardware,
                    // Point 115 : saturation de la mémoire, pas corruption de Windows.
                    "commit" or "exhaustion" => FaultCategory.Resources,
                    _ when latest.RuleId.StartsWith("disk", StringComparison.Ordinal) => FaultCategory.Storage,
                    _ => FaultCategory.None,
                },
                Title = g.Count() > 1
                    ? Lang.T($"⚠ Alerte préventive répétée ({g.Count()}×) : {latest.Title}", $"⚠ Repeated preventive alert ({g.Count()}×): {latest.Title}")
                    : Lang.T($"⚠ Alerte préventive : {latest.Title}", $"⚠ Preventive alert: {latest.Title}"),
                Details = latest.Details + Lang.T($" Détecté en temps réel par la surveillance, dernière fois le {latest.Time:dd/MM/yyyy à HH:mm}.", $" Detected live by the monitoring service, most recently on {latest.Time:yyyy-MM-dd HH:mm}."),
                Recommendation = latest.Recommendation,
                AlerteTempsReel = true,
            });
        }
    }

    /// <summary>
    /// POINT 112. Constaté le 21/10/2026 sur neuf diagnostics du parc : cinq verdicts
    /// « MATÉRIELLE (CPU/carte mère/alimentation ou surchauffe) », chacun porté par une
    /// carte critique « N erreur(s) matérielle(s) CORRIGÉE(S) — lien PCI Express ».
    /// La règle du journal classait pourtant ces erreurs « à surveiller » (points 48 et
    /// 49) : c'est la fusion avec les alertes de la surveillance qui les remontait en
    /// critique. Sur chacun des cinq postes, la dernière alerte datait d'avant le
    /// déploiement de la 1.8.1 (28/09 au 12/10) — des alertes sans numéro, donc
    /// « crit » par défaut, et dont le texte d'origine (« corrigée ou fatale… CPU,
    /// mémoire, carte mère ou alimentation ») contredisait la recommandation de la
    /// même carte (« ce sont des erreurs de LIEN, pas de processeur »).
    ///
    /// La surveillance déclenche ces alertes sur les événements WHEA du journal
    /// Système. Quand ce journal, sur la même période, ne contient QUE des erreurs
    /// corrigées (identifiant 17), une alerte ancienne de cette période ne peut venir
    /// que de l'une d'elles : elle est relue comme une erreur corrigée, événement 17.
    /// Deux conditions, sans lesquelles rien n'est changé :
    ///   - le journal ne contient aucune autre erreur que des 17 — une seule 18
    ///     (fatale), ou un identifiant inconnu, et l'alerte reste critique ;
    ///   - l'alerte est postérieure au plus ancien événement WHEA lu — avant, le
    ///     journal ne couvre plus sa date (il peut avoir été tronqué ou vidé) et ne
    ///     peut pas répondre pour elle.
    /// On ne baisse pas une alarme sans savoir ; ici, on sait.
    ///
    /// Une COPIE est rendue : les alertes de la boîte noire restent telles qu'elles
    /// ont été écrites, partout ailleurs dans le rapport.
    /// </summary>
    /// <summary>
    /// POINT 120, LOT C — côté lecteur. Le service n'écrit plus d'alerte « critique »
    /// sur la seule température du processeur, ni de la carte graphique (22/11/2026) ; celles écrites AVANT (jusqu'à la 1.12.0)
    /// le restaient dans les rapports pendant toute leur durée de conservation. Elles
    /// sont relues au niveau « à surveiller », pour que la règle soit la même pour tout
    /// l'historique. Une COPIE est rendue : la boîte noire garde ce qui a été écrit, et
    /// son tableau des alertes le montre tel quel.
    /// </summary>
    internal static PreventiveAlert RelireTemperature(PreventiveAlert a)
    {
        // Carte graphique ajoutée sur décision de l'auteur le 22/11/2026.
        if (a.RuleId is not ("cpu_temp" or "gpu_temp") || a.Level != "crit") return a;
        return new PreventiveAlert
        {
            Time = a.Time,
            RuleId = a.RuleId,
            Level = "warn",
            Value = a.Value,
            Extract = a.Extract,
            Title = a.Title,
            Details = a.Details,
            Recommendation = a.Recommendation,
        };
    }

    internal static PreventiveAlert RelireWheaAncienne(PreventiveAlert a, IReadOnlyList<WinEvent> wheaDuJournal)
    {
        if (a.RuleId != "whea" || a.Value is not null || a.Level != "crit") return a;
        if (wheaDuJournal.Count == 0 || !wheaDuJournal.All(e => WheaCorrige.Contains(e.EventId))) return a;
        if (a.Time < wheaDuJournal.Min(e => e.TimeLocal)) return a;

        var relue = new PreventiveAlert
        {
            Time = a.Time,
            RuleId = a.RuleId,
            Level = "warn",
            Value = WheaCorrige[0],
            Extract = a.Extract,
        };
        // Texte d'une erreur corrigée, dans la langue du rapport.
        if (!AlertCatalog.Localize(relue))
        {
            relue.Title = a.Title;
            relue.Details = a.Details;
            relue.Recommendation = a.Recommendation;
        }
        return relue;
    }

    /// <summary>
    /// Exploite la boîte noire : que se passait-il dans les secondes AVANT chaque crash ?
    /// Surchauffe, saturation mémoire ou rien d'anormal — chaque cas a sa conclusion.
    /// </summary>
    private static void AnalyzeFlightRecorder(DiagnosticReport r)
    {
        var f = r.Flight;

        // Les alertes préventives sont exploitées même si le journal de vol a été purgé
        // (rotation 14 jours) : elles se suffisent à elles-mêmes.
        AnalyzePreventiveAlerts(r, f);

        // Pas de journal : proposer la surveillance seulement s'il y a des pannes à élucider.
        if (!f.JournalFound)
        {
            if (r.Bsods.Count > 0 || r.Events.Any(e => e.Category == EventCategory.PowerLoss))
            {
                r.Findings.Add(new Finding
                {
                    Severity = Severity.Info,
                    Confidence = Confidence.High,
                    Category = FaultCategory.None,
                    Title = Lang.T("Surveillance temps réel non installée — le contexte des crashs est perdu", "Real-time monitoring not installed — the context of the crashes is lost"),
                    Details = Lang.T("Cette machine a des crashs mais aucune boîte noire : impossible de savoir quelles étaient les températures, la mémoire et les processus au moment exact des pannes.", "This machine has crashes but no flight recorder: there is no way to know what the temperatures, the memory and the processes were at the exact moment of the failures."),
                    Recommendation = Lang.T("Activer la surveillance temps réel (bouton « 📡 » dans FaultTracePC) : le prochain crash sera capturé avec ses dernières secondes de contexte.", "Turn on real-time monitoring (the “📡” button in FaultTracePC): the next crash will be captured with its last seconds of context.")
                });
            }
            return;
        }

        foreach (var ctx in f.Contexts)
        {
            var last = ctx.Samples.LastOrDefault();
            if (last is null) continue;
            var maxCpuTemp = ctx.Samples.Max(s => s.CpuTemp ?? 0);
            var maxGpuTemp = ctx.Samples.Max(s => s.GpuTemp ?? 0);
            var maxCommit = ctx.Samples.Max(s => s.CommitPct ?? 0);

            if (maxCpuTemp >= 90 || maxGpuTemp >= 92)
            {
                r.Findings.Add(new Finding
                {
                    Severity = Severity.Critical,
                    Confidence = Confidence.High,
                    Category = FaultCategory.Hardware,
                    Title = Lang.T($"SURCHAUFFE mesurée juste avant le crash du {ctx.CrashTime:dd/MM HH:mm} ",
                                    $"OVERHEATING measured just before the crash of {ctx.CrashTime:MM-dd HH:mm} ")
                          + $"({(maxCpuTemp >= 90 ? $"CPU {maxCpuTemp:0} °C" : $"GPU {maxGpuTemp:0} °C")})",
                    Details = Lang.T(
                                  $"La boîte noire montre {(maxCpuTemp >= 90 ? $"le CPU à {maxCpuTemp:0} °C" : $"le GPU à {maxGpuTemp:0} °C")} "
                                  + "dans les secondes précédant le crash — une surchauffe qui déclenche la protection matérielle. "
                                  + $"Derniers relevés : CPU {last.CpuLoad:0} % / {last.CpuTemp:0} °C, mémoire {last.MemPct:0} %.",
                                  $"The flight recorder shows {(maxCpuTemp >= 90 ? $"the CPU at {maxCpuTemp:0} °C" : $"the GPU at {maxGpuTemp:0} °C")} "
                                  + "in the seconds before the crash — overheating that trips the hardware protection. "
                                  + $"Last readings: CPU {last.CpuLoad:0}% / {last.CpuTemp:0} °C, memory {last.MemPct:0}%."),
                    // Point 120, lot C2 (aligné le 11/11/2026 à la demande de l'auteur) : plus de pâte
                    // thermique selon l'âge ; elle est conseillée si la surchauffe REVIENT, c'est-à-dire
                    // sur une mesure.
                    Recommendation = Lang.T(
                        "Dépoussiérer radiateurs et ventilateurs, vérifier leur rotation, contrôler la ventilation du boîtier. Si la surchauffe revient après dépoussiérage, faire renouveler la pâte thermique.",
                        "Clear the dust from heatsinks and fans, check that they still spin, and check the case airflow. If the overheating comes back after dusting, have the thermal paste renewed.")
                });
            }
            else if (maxCommit >= 95)
            {
                r.Findings.Add(new Finding
                {
                    Severity = Severity.Critical,
                    Confidence = Confidence.High,
                    Category = FaultCategory.Resources,
                    Title = Lang.T($"Mémoire virtuelle SATURÉE juste avant le crash du {ctx.CrashTime:dd/MM HH:mm} ({maxCommit:0} %)",
                                    $"Virtual memory EXHAUSTED just before the crash of {ctx.CrashTime:MM-dd HH:mm} ({maxCommit:0}%)"),
                    Details = Lang.T(
                        $"La boîte noire montre la mémoire virtuelle à {maxCommit:0} % dans les secondes précédant le crash. "
                        + $"Processus dominants alors : {ctx.Samples.LastOrDefault(s => s.TopProcesses is not null)?.TopProcesses ?? "non relevés"}.",
                        $"The flight recorder shows virtual memory at {maxCommit:0}% in the seconds before the crash. "
                        + $"Leading processes at that moment: {ctx.Samples.LastOrDefault(s => s.TopProcesses is not null)?.TopProcesses ?? "not recorded"}."),
                    Recommendation = Lang.T(
                        "Identifier le processus dominant ci-dessus et limiter sa consommation (virtualisation → .wslconfig ; fuite mémoire → mise à jour de l'application).",
                        "Identify the leading process above and cap its consumption (virtualisation → .wslconfig; memory leak → update the application).")
                });
            }
        }

        if (f.AbruptSessionEnds > 0 && f.Contexts.Count == 0)
        {
            r.Findings.Add(new Finding
            {
                Severity = Severity.Info,
                Confidence = Confidence.Medium,
                Category = FaultCategory.None,
                Title = Lang.T($"{f.AbruptSessionEnds} arrêt(s) brutal(aux) détecté(s) par la boîte noire", $"{f.AbruptSessionEnds} abrupt shutdown(s) detected by the flight recorder"),
                Details = Lang.T("Le journal de surveillance s'est interrompu sans arrêt propre — la machine s'est éteinte brutalement. Voir la section « Boîte noire » pour les derniers relevés.", "The monitoring log stopped without a clean shutdown — the machine went off abruptly. See the “Flight recorder” section for the last readings."),
                Recommendation = Lang.T("Croiser avec les conclusions alimentation/température ci-dessus.", "Cross-check with the power and temperature conclusions above.")
            });
        }
    }

    /// <summary>
    /// Verdict SMART par disque. On ne parle QUE des indicateurs à valeur
    /// prédictive démontrée : secteurs défectueux, erreurs de câble, usure SSD.
    /// </summary>
    private static void AnalyzeSmart(DiagnosticReport r)
    {
        foreach (var d in r.System.Disks)
        {
            if (d.Smart is not { } s) continue;

            var facts = new List<string>();
            var severity = Severity.Info;
            var reco = "";

            // Un NVMe ne compte pas en « secteurs » : ses indicateurs de dégradation
            // sont la réserve de blocs et les erreurs d'intégrité. On adapte donc le
            // vocabulaire, sous peine de dire des choses fausses à l'utilisateur.
            bool isNvme = s.AvailableSparePercent is not null
                       || s.Source.StartsWith("SMART NVMe", StringComparison.OrdinalIgnoreCase);

            // Le disque annonce lui-même sa fin : c'est le signal le plus grave qui existe.
            if (s.PredictedFailure == true)
            {
                severity = Severity.Critical;
                var detail = s.CriticalWarning is { } w && w != 0
                    ? Collectors.NvmeSmartReader.DescribeWarning(w)
                    : "";
                facts.Add(detail.Length > 0
                    ? Lang.T($"le disque lève lui-même une ALERTE CRITIQUE : {detail}", $"the drive raises a CRITICAL ALERT itself: {detail}")
                    : Lang.T("le disque signale lui-même une DÉFAILLANCE IMMINENTE (SMART)", "the drive reports IMMINENT FAILURE itself (SMART)"));
                reco = Lang.T("Sauvegarder les données MAINTENANT et remplacer ce disque. Ne pas attendre.", "Back up the data NOW and replace this drive. Do not wait.");
            }

            if (isNvme)
            {
                // La réserve de blocs de remplacement est LE signal de fin de vie d'un NVMe.
                if (s.SpareExhausted)
                {
                    severity = Severity.Critical;
                    facts.Add(Lang.T($"réserve de blocs de remplacement épuisée : {s.AvailableSparePercent} % restants ", $"spare block reserve exhausted: {s.AvailableSparePercent}% left ")
                            + Lang.T($"pour un seuil constructeur de {s.AvailableSpareThresholdPercent} %", $"against a manufacturer threshold of {s.AvailableSpareThresholdPercent}%"));
                    if (reco.Length == 0)
                        reco = Lang.T("Le disque n'a plus de blocs de rechange pour compenser l'usure : sauvegarder et remplacer.", "The drive has no spare blocks left to compensate for wear: back up and replace it.");
                }
                else if (s.AvailableSparePercent is { } sp && s.AvailableSpareThresholdPercent is { } th && th > 0 && sp <= th + 10)
                {
                    severity = severity == Severity.Critical ? severity : Severity.Warning;
                    facts.Add(Lang.T($"réserve de blocs proche du seuil : {sp} % pour un seuil de {th} %", $"spare reserve close to the threshold: {sp}% against a threshold of {th}%"));
                    if (reco.Length == 0)
                        reco = Lang.T("La réserve approche du seuil constructeur : surveiller son évolution à chaque scan et prévoir le remplacement.", "The reserve is approaching the manufacturer threshold: watch it at every scan and plan the replacement.");
                }

                // Media and Data Integrity Errors : des données que le contrôleur
                // n'a pas su restituer. C'est l'équivalent NVMe d'un secteur illisible.
                if (s.UncorrectableSectors is { } media && media > 0)
                {
                    severity = media >= 10 ? Severity.Critical
                             : severity == Severity.Critical ? severity : Severity.Warning;
                    facts.Add(Lang.T($"{media} erreur(s) d'intégrité des données non corrigée(s)", $"{media} uncorrected data integrity error(s)"));
                    reco += (reco.Length > 0 ? " " : "")
                         + Lang.T("Ces erreurs signifient que le disque n'a pas pu restituer des données qu'il avait écrites. "
                                  + "Sauvegarder, vérifier l'intégrité des fichiers importants, et surveiller si le compteur augmente : "
                                  + "une progression d'un scan à l'autre condamne le disque.",
                                    "These errors mean the drive could not return data it had written. "
                                  + "Back up, check the integrity of the important files, and watch whether the counter grows: "
                                  + "a progression from one scan to the next condemns the drive.");
                }

                if (s.UnsafeShutdowns is { } us && s.PowerCycles is { } pc && pc > 10 && us > pc / 2)
                    facts.Add(Lang.T($"{us} arrêt(s) brutal(s) sur {pc} démarrages — coupures d'alimentation fréquentes", $"{us} abrupt shutdown(s) out of {pc} power-ups — frequent power losses"));
            }

            // Secteurs défectueux : le cœur de la question « mon disque est-il bon ? »
            if (isNvme) { /* le vocabulaire « secteurs » ne s'applique pas au NVMe */ }
            else if (s.PendingSectors is > 0)
            {
                severity = Severity.Critical;
                facts.Add(Lang.T($"{s.PendingSectors} secteur(s) instable(s) en attente de réallocation", $"{s.PendingSectors} unstable sector(s) awaiting reallocation"));
                reco = Lang.T("Secteurs en cours de dégradation : sauvegarder sans tarder, puis lancer une vérification complète du disque (chkdsk /r) qui forcera leur traitement. Si le nombre augmente d'un scan à l'autre, remplacer le disque.", "Sectors are degrading: back up without delay, then run a full disk check (chkdsk /r), which will force them to be dealt with. If the number grows from one scan to the next, replace the drive.");
            }
            else if (s.ReallocatedSectors is > 0 || s.UncorrectableSectors is > 0)
            {
                severity = severity == Severity.Critical ? severity : Severity.Warning;
                var bad = s.BadSectors;
                facts.Add(Lang.T($"{bad} secteur(s) défectueux déjà remplacés par la réserve", $"{bad} bad sector(s) already replaced from the spare area"));
                if (reco.Length == 0)
                    reco = bad >= 50
                        ? Lang.T("Le nombre de secteurs défectueux est élevé : prévoir le remplacement du disque et surveiller son évolution à chaque scan.", "The number of bad sectors is high: plan to replace the drive and watch it at every scan.")
                        : Lang.T("Quelques secteurs défectueux isolés sont tolérables sur un disque ancien ; ce qui compte est leur ÉVOLUTION — FaultTracePC la suivra d'un scan à l'autre.", "A few isolated bad sectors are tolerable on an old drive; what matters is their TREND — FaultTracePC will follow it from one scan to the next.");
            }

            // Attribut 199 : presque toujours un problème de câble, pas de disque.
            if (s.UdmaCrcErrors is > 0)
            {
                severity = severity == Severity.Critical ? severity : Severity.Warning;
                facts.Add(Lang.T($"{s.UdmaCrcErrors} erreur(s) de transmission (CRC)", $"{s.UdmaCrcErrors} transmission error(s) (CRC)"));
                reco += (reco.Length > 0 ? " " : "")
                     + Lang.T("Les erreurs CRC viennent presque toujours du CÂBLE SATA ou de son connecteur, pas du disque : rebrancher fermement des deux côtés, ou remplacer le câble (quelques euros) avant d'envisager autre chose.", "CRC errors almost always come from the SATA CABLE or its connector, not from the drive: reseat it firmly at both ends, or replace the cable (a few euros) before considering anything else.");
            }

            // Usure SSD
            if (s.SsdLifeLeftPercent is { } life)
            {
                if (life <= 10)
                {
                    severity = Severity.Critical;
                    facts.Add(Lang.T($"durée de vie restante du SSD : {life} %", $"SSD life remaining: {life}%"));
                    reco += (reco.Length > 0 ? " " : "") + Lang.T("Le SSD arrive en fin de vie : prévoir son remplacement.", "The SSD is reaching end of life: plan its replacement.");
                }
                else if (life <= 25)
                {
                    severity = severity == Severity.Critical ? severity : Severity.Warning;
                    facts.Add(Lang.T($"durée de vie restante du SSD : {life} %", $"SSD life remaining: {life}%"));
                    reco += (reco.Length > 0 ? " " : "") + Lang.T("Usure avancée : surveiller et prévoir le remplacement à moyen terme.", "Advanced wear: monitor it and plan a replacement in the medium term.");
                }
            }

            if (facts.Count == 0) continue;

            var age = s.PowerOnHours is { } h ? Lang.T($" Disque en service depuis {h / 24 / 365.0:0.#} an(s) ({h} heures).", $" Drive in service for {(h / 24 / 365.0).ToString("0.#", Lang.Culture)} year(s) ({h} hours).") : "";
            r.Findings.Add(new Finding
            {
                Severity = severity,
                Confidence = Confidence.High,
                Category = FaultCategory.Storage,
                Title = severity == Severity.Critical
                    ? Lang.T($"Disque à remplacer : {d.Model}", $"Drive to replace: {d.Model}")
                    : Lang.T($"Disque à surveiller : {d.Model}", $"Drive to watch: {d.Model}"),
                Details = Lang.T($"Analyse SMART — {string.Join(" ; ", facts)}.{age} Source : {s.Source}.", $"SMART analysis — {string.Join(" ; ", facts)}.{age} Source: {s.Source}."),
                Recommendation = reco,
            });
        }
    }

    /// <summary>
    /// POINT 120, LOT C2 (plan validé par l'auteur le 11/11/2026) — conclure sur la
    /// température du PROCESSEUR à l'aide de sa fréquence (<see cref="BridageThermique"/>).
    /// Mesuré le 11/11/2026 : un portable AMD à 100 °C gardait sa fréquence maximale (il
    /// travaillait) ; un portable Intel à 95–99 °C la perdait de 13 % (il se bridait).
    /// Rend true si une conclusion a été posée — la carte « Surchauffe » à l'ancienne,
    /// fondée sur la seule température, n'est alors pas émise. Rend false quand la
    /// fréquence ne permet pas de conclure (journal antérieur à la 1.11.0, pilote PawnIO
    /// absent, trop peu de relevés frais) : l'ancienne règle s'applique.
    /// </summary>
    private static bool ConclureSurLaFrequence(DiagnosticReport r, ThermalStats t, TimeSpan crit, TimeSpan warn,
                                               string episode, string context)
    {
        if (r.Flight.Bridage is not { ReferenceMHz: { } reference } b) return false;

        static string GHz(double mhz) => (mhz / 1000).ToString("0.00", Lang.Culture);
        var prudence = b.ReferenceSousCharge
            ? ""
            : Lang.T(" Confiance faible : la fréquence habituelle de ce processeur n'a pu être relevée qu'à faible charge, et un processeur tient souvent un peu moins sur tous ses cœurs que sur un seul.",
                     " Low confidence: this processor's usual frequency could only be read at low load, and a processor often holds a little less on all its cores than on one.");

        if (b.Episodes.Count > 0)
        {
            var pire = b.Episodes.MinBy(e => e.Rapport)!;
            var plusLong = b.Episodes.MaxBy(e => e.Duree)!;
            var cumul = TimeSpan.FromTicks(b.Episodes.Sum(e => e.Duree.Ticks));
            var ralenti = (int)Math.Round((1 - pire.Rapport) * 100);
            var arret = b.Episodes.Any(e => e.SuiviDArretBrutal);
            var critique = arret || pire.Rapport < BridageThermique.RapportFort;
            r.Findings.Add(new Finding
            {
                Severity = critique ? Severity.Critical : Severity.Warning,
                Confidence = b.ReferenceSousCharge ? Confidence.High : Confidence.Low,
                Category = FaultCategory.Hardware,
                Code = CodeProcesseurBride,
                Title = Lang.T($"Processeur bridé par la chaleur : jusqu'à {ralenti} % plus lent sous forte charge",
                               $"Processor throttled by heat: up to {ralenti}% slower under heavy load"),
                Details = Lang.T(
                              $"{b.Episodes.Count} épisode(s), {ThermalHistory.Humanize(cumul)} au total, où le processeur, chargé à plus de {BridageThermique.ChargeMin:0} % et à {pire.TemperatureMax:0.#} °C, "
                              + $"n'a tenu que {GHz(pire.FrequenceMoyenneMHz)} GHz au lieu de {GHz(reference)} GHz, sa fréquence quand il est frais. "
                              + $"Le plus long : {ThermalHistory.Humanize(plusLong.Duree)} le {plusLong.Debut:dd/MM à HH:mm}. "
                              + "Le processeur se protège en ralentissant : le poste devient lent, sans panne.",
                              $"{b.Episodes.Count} episode(s), {ThermalHistory.Humanize(cumul)} in total, where the processor, loaded above {BridageThermique.ChargeMin:0}% and at {pire.TemperatureMax.ToString("0.#", Lang.Culture)} °C, "
                              + $"held only {GHz(pire.FrequenceMoyenneMHz)} GHz instead of {GHz(reference)} GHz, its frequency when cool. "
                              + $"The longest: {ThermalHistory.Humanize(plusLong.Duree)} on {plusLong.Debut:MM-dd HH:mm}. "
                              + "The processor protects itself by slowing down: the computer gets slow, without failing.")
                          + (arret ? Lang.T(" Un arrêt brutal a suivi l'un de ces épisodes.", " An abrupt shutdown followed one of these episodes.") : "")
                          + prudence + context,
                Recommendation = Lang.T(
                    "Dépoussiérer les ventilateurs et les grilles d'aération, vérifier qu'aucune sortie d'air n'est obstruée ; sur un portable, ne pas l'utiliser posé sur un lit ou un canapé. "
                    + "Retirer tout overclocking. Si le ralentissement persiste après dépoussiérage, faire renouveler la pâte thermique : c'est ce ralentissement mesuré qui le justifie, pas l'âge de la machine.",
                    "Clear the dust from the fans and the air vents, check that no air outlet is blocked; on a laptop, do not use it on a bed or a sofa. "
                    + "Remove any overclocking. If the slowdown persists after dusting, have the thermal paste renewed: it is this measured slowdown that justifies it, not the machine's age."),
            });
            return true;
        }

        // Pas de bridage mesuré, mais assez de chaleur pour une carte : la fréquence
        // est-elle restée haute au chaud ? Alors ce n'est ni critique ni une panne.
        var carteMeritee = crit >= TimeSpan.FromMinutes(5) || warn >= TimeSpan.FromMinutes(30) || t.WarnPercent >= 20;
        if (!carteMeritee || b.RapportMedianAuChaud is not { } tenue || tenue < BridageThermique.RapportBride)
            return false;

        r.Findings.Add(new Finding
        {
            Severity = Severity.Info,
            Confidence = b.ReferenceSousCharge ? Confidence.High : Confidence.Medium,
            Category = FaultCategory.Hardware,
            Code = CodeProcesseurSansRalentir,
            Title = Lang.T($"Processeur à sa limite de température sous charge, sans ralentir — {ThermalHistory.Humanize(warn)} au-dessus de {t.WarnThreshold:0} °C",
                           $"Processor at its temperature limit under load, without slowing down — {ThermalHistory.Humanize(warn)} above {t.WarnThreshold:0} °C"),
            Details = Lang.T(
                          $"Au-dessus de {t.WarnThreshold:0} °C, le processeur a gardé {Math.Round(tenue * 100):0} % de sa fréquence habituelle ({GHz(reference)} GHz) : il ne s'est pas bridé, le poste n'a pas ralenti. "
                          + "Ce n'est pas une panne : sous forte charge, un processeur accélère tant que sa température le permet.",
                          $"Above {t.WarnThreshold:0} °C, the processor kept {Math.Round(tenue * 100):0}% of its usual frequency ({GHz(reference)} GHz): it did not throttle, the computer did not slow down. "
                          + "This is not a failure: under heavy load, a processor speeds up as far as its temperature allows.")
                      + episode + prudence + context,
            Recommendation = Lang.T(
                "Rien à réparer. Garder les aérations dégagées. Si la chaleur gêne, le mode d'alimentation « Équilibré » ou « Économie d'énergie » de Windows limite les accélérations.",
                "Nothing to repair. Keep the vents clear. If the heat is a nuisance, Windows' “Balanced” or “Power saver” power mode limits the boosts."),
        });
        return true;
    }

    /// <summary>
    /// Surchauffe dans la durée. Une pointe à 95 °C pendant dix secondes est sans
    /// conséquence ; une heure cumulée au-dessus de 90 °C use le matériel et
    /// provoque des arrêts de protection que rien, dans les journaux, ne relie
    /// spontanément à la température.
    /// </summary>
    private static void AnalyzeThermal(DiagnosticReport r)
    {
        foreach (var t in r.System is not null ? r.Flight.Thermal : [])
        {
            if (!t.HasData || t.Observed < TimeSpan.FromMinutes(10)) continue;

            var crit = t.AboveCrit;
            var warn = t.AboveWarn;
            if (warn < TimeSpan.FromMinutes(2)) continue; // rien de significatif

            var longest = t.LongestEpisodes.FirstOrDefault();
            var episode = longest is not null
                ? Lang.T($" Le plus long épisode a duré {longest.Minutes:0.#} minute(s) le {longest.Start:dd/MM à HH:mm}, avec une pointe à {longest.PeakC:0.#} °C.", $" The longest episode lasted {longest.Minutes.ToString("0.#", Lang.Culture)} minute(s) on {longest.Start:MM-dd HH:mm}, peaking at {longest.PeakC.ToString("0.#", Lang.Culture)} °C.")
                : "";
            var context = Lang.T($" Mesuré sur {ThermalHistory.Humanize(t.Observed)} de relevés", $" Measured over {ThermalHistory.Humanize(t.Observed)} of readings")
                        + (t.MaxC is { } mx ? Lang.T($", maximum {mx:0.#} °C le {t.MaxAt:dd/MM à HH:mm}", $", peak {mx.ToString("0.#", Lang.Culture)} °C on {t.MaxAt:MM-dd HH:mm}") : "") + ".";

            // Point 120, lot C2 : pour le processeur, la fréquence départage un processeur
            // BRIDÉ par la chaleur d'un processeur qui chauffe en travaillant normalement.
            if (t.Sensor == ThermalHistory.CapteurCpu && ConclureSurLaFrequence(r, t, crit, warn, episode, context))
                continue;

            if (crit >= TimeSpan.FromMinutes(5))
            {
                r.Findings.Add(new Finding
                {
                    Severity = Severity.Critical,
                    Confidence = Confidence.High,
                    Category = FaultCategory.Hardware,
                    Title = Lang.T(
                        $"Surchauffe — {t.Sensor} : {ThermalHistory.Humanize(crit)} au-dessus de {t.CritThreshold:0} °C",
                        $"Overheating — {t.Sensor}: {ThermalHistory.Humanize(crit)} above {t.CritThreshold:0} °C"),
                    Details = Lang.T(
                                $"Le {t.Sensor.ToLowerInvariant()} a passé {ThermalHistory.Humanize(crit)} au-delà du seuil critique "
                                + $"de {t.CritThreshold:0} °C, et {ThermalHistory.Humanize(warn)} au-delà de {t.WarnThreshold:0} °C "
                                + $"({t.WarnPercent:0.#} % du temps mesuré).",
                                $"The {t.Sensor.ToLowerInvariant()} spent {ThermalHistory.Humanize(crit)} past the critical threshold "
                                + $"of {t.CritThreshold:0} °C, and {ThermalHistory.Humanize(warn)} past {t.WarnThreshold:0} °C "
                                + $"({t.WarnPercent.ToString("0.#", Lang.Culture)}% of the measured time).") + episode + context
                            + Lang.T(
                                " À ces températures, la machine se protège en ralentissant, puis s'éteint brutalement — "
                                + "des arrêts que rien, dans les journaux, ne relie spontanément à la chaleur.",
                                " At those temperatures the machine protects itself by slowing down, then shuts off abruptly — "
                                + "shutdowns that nothing in the logs spontaneously links to heat."),
                    Recommendation = Lang.T(
                        // Point 120, lot C2 : plus de conseil de pâte thermique selon l'âge seul —
                        // il est donné quand un ralentissement est mesuré (ConclureSurLaFrequence).
                        "Dépoussiérer les ventilateurs et les grilles d'aération, vérifier qu'aucune sortie d'air n'est obstruée. "
                        + "Retirer tout overclocking. Sur un portable, éviter de l'utiliser posé sur un lit ou un canapé, qui bouchent les aérations.",
                        "Clear the dust from the fans and the air vents, check that no air outlet is blocked. "
                        + "Remove any overclocking. On a laptop, avoid using it on a bed or a sofa, which block the vents."),
                });
            }
            else if (warn >= TimeSpan.FromMinutes(30) || t.WarnPercent >= 20)
            {
                r.Findings.Add(new Finding
                {
                    Severity = Severity.Warning,
                    Confidence = Confidence.High,
                    Category = FaultCategory.Hardware,
                    Title = Lang.T(
                        $"Températures élevées — {t.Sensor} : {ThermalHistory.Humanize(warn)} au-dessus de {t.WarnThreshold:0} °C",
                        $"High temperatures — {t.Sensor}: {ThermalHistory.Humanize(warn)} above {t.WarnThreshold:0} °C"),
                    Details = Lang.T(
                                $"Le {t.Sensor.ToLowerInvariant()} a passé {ThermalHistory.Humanize(warn)} au-delà de {t.WarnThreshold:0} °C, "
                                + $"soit {t.WarnPercent:0.#} % du temps mesuré.",
                                $"The {t.Sensor.ToLowerInvariant()} spent {ThermalHistory.Humanize(warn)} past {t.WarnThreshold:0} °C, "
                                + $"that is {t.WarnPercent.ToString("0.#", Lang.Culture)}% of the measured time.") + episode + context
                            + Lang.T(
                                " Ce n'est pas une panne, mais c'est le signe avant-coureur des arrêts thermiques.",
                                " This is not a failure, but it is the early sign of thermal shutdowns."),
                    Recommendation = Lang.T(
                        "Dépoussiérer les aérations et surveiller l'évolution : si la durée passée trop haut augmente d'un scan à l'autre, "
                        + "le refroidissement se dégrade. Vérifier aussi qu'un logiciel ne sollicite pas le matériel en permanence "
                        + "(voir les processus en cours dans ce rapport).",
                        "Clear the vents and watch the trend: if the time spent too high grows from one scan to the next, "
                        + "the cooling is degrading. Also check that no software is loading the hardware permanently "
                        + "(see the running processes in this report)."),
                });
            }
        }
    }

    /// <summary>Usure de la batterie, exprimée simplement.</summary>
    private static void AnalyzeBattery(DiagnosticReport r)
    {
        foreach (var b in r.System.Batteries)
        {
            if (b.WearPercent is not { } wear)
            {
                // Batterie détectée mais capacités non exposées par le firmware.
                r.Findings.Add(new Finding
                {
                    Severity = Severity.Info,
                    Confidence = Confidence.Low,
                    Category = FaultCategory.Hardware,
                    Title = Lang.T("Usure de la batterie non mesurable", "Battery wear cannot be measured"),
                    Details = Lang.T($"La batterie « {b.Name} » est détectée, mais son firmware n'expose pas les capacités nécessaires au calcul d'usure.", $"The battery “{b.Name}” is detected, but its firmware does not expose the capacities needed to compute wear."),
                    Recommendation = Lang.T("Utiliser le rapport de batterie Windows (bouton dédié dans la boîte à outils) pour une analyse détaillée.", "Use the Windows battery report (dedicated button in the toolbox) for a detailed analysis."),
                });
                continue;
            }

            var health = 100 - wear;
            var capacity = b.DesignedCapacity is { } dc && b.FullChargedCapacity is { } fc
                ? Lang.T($" Elle ne retient plus que {fc} mWh sur les {dc} mWh prévus d'origine.", $" It now holds only {fc} mWh out of the {dc} mWh it was designed for.")
                : "";
            var cycles = b.CycleCount is { } c and > 0 ? Lang.T($" {c} cycles de charge.", $" {c} charge cycles.") : "";

            var (sev, title, reco) = wear switch
            {
                >= 70 => (Severity.Critical, Lang.T($"Batterie HORS D'USAGE — {health} % de santé restante", $"Battery WORN OUT — {health}% health left"),
                          Lang.T("La batterie ne tient pratiquement plus la charge : la machine s'éteindra dès qu'elle sera débranchée. Remplacement nécessaire.", "The battery barely holds a charge any more: the machine will switch off as soon as it is unplugged. It needs replacing.")),
                >= 40 => (Severity.Warning, Lang.T($"Batterie très usée — {health} % de santé restante", $"Battery heavily worn — {health}% health left"),
                          Lang.T("L'autonomie est fortement réduite. Prévoir le remplacement de la batterie ; en attendant, éviter de compter sur elle en déplacement.", "Battery life is much reduced. Plan to replace the battery; until then, do not rely on it away from a socket.")),
                >= 20 => (Severity.Info, Lang.T($"Batterie usée — {health} % de santé restante", $"Battery worn — {health}% health left"),
                          Lang.T("Usure normale pour une batterie de quelques années. Rien d'urgent : surveiller l'évolution.", "Normal wear for a battery a few years old. Nothing urgent: keep an eye on the trend.")),
                _ => (Severity.Info, Lang.T($"Batterie en bon état — {health} % de santé restante", $"Battery in good condition — {health}% health left"),
                      Lang.T("Aucune action nécessaire.", "No action needed.")),
            };

            r.Findings.Add(new Finding
            {
                Severity = sev,
                Confidence = Confidence.High,
                Category = FaultCategory.Hardware,
                Title = title,
                Details = Lang.T($"Usure mesurée : {wear} %.{capacity}{cycles}", $"Measured wear: {wear}%.{capacity}{cycles}")
                        + (b.ChargeRemainingPercent is { } ch ? Lang.T($" Charge actuelle : {ch} %.", $" Current charge: {ch}%.") : ""),
                Recommendation = reco,
            });
        }
    }

    /// <summary>
    /// Support amovible (clé USB, disque externe, lecteur de cartes) ?
    ///
    /// La distinction n'est pas cosmétique : sur une clé USB, les conseils habituels
    /// — gestion d'alimentation du lien PCI Express, câble SATA, firmware du SSD —
    /// n'ont aucun sens. Les servir quand même envoie l'utilisateur démonter une
    /// machine saine pour un support qu'il suffisait de remplacer.
    /// </summary>
    private static bool EstAmovible(DiskInfo d) =>
        d.InterfaceType.Contains("USB", StringComparison.OrdinalIgnoreCase)
        || d.InterfaceType.Contains("1394", StringComparison.OrdinalIgnoreCase)
        || d.Model.Contains("USB Device", StringComparison.OrdinalIgnoreCase)
        || d.Model.Contains("Flash Disk", StringComparison.OrdinalIgnoreCase)
        || d.Model.Contains("Card Reader", StringComparison.OrdinalIgnoreCase);

    /// <summary>Disques de la machine réellement mis en cause par les événements cités.</summary>
    private static List<DiskInfo> DisquesMisEnCause(List<(string Device, int Count)> devices, List<DiskInfo> inventaire)
    {
        var trouves = new List<DiskInfo>();
        foreach (var (device, _) in devices)
        {
            var m = System.Text.RegularExpressions.Regex.Match(device, @"Harddisk(\d+)", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
            if (!m.Success || !int.TryParse(m.Groups[1].Value, out var idx)) continue;
            var d = inventaire.FirstOrDefault(x => x.Index == idx);
            if (d is not null && !trouves.Contains(d)) trouves.Add(d);
        }
        return trouves;
    }

    /// <summary>
    /// Identifiants par lesquels volmgr signale un problème d'ÉCRITURE du vidage de
    /// plantage — pas un défaut du disque. Microsoft attribue l'événement 46
    /// (« Crash dump initialization failed ») à un fichier d'échange absent ou non
    /// configuré, et recommande d'en terminer la configuration.
    /// </summary>
    private static readonly int[] IdsEcritureVidage = { 45, 46, 49, 161, 162 };

    /// <remarks>Interne : le résumé d'analyse et la partie « Évolution » l'utilisent aussi (point 135).</remarks>
    internal static bool EstEcritureVidage(WinEvent e) =>
        e.Provider.Equals("volmgr", StringComparison.OrdinalIgnoreCase)
        && IdsEcritureVidage.Contains(e.EventId);

    /// <summary>
    /// Constaté le 14/09/2026 sur POSTE-ELEVE-01, puis le 17/09 sur POSTE-TEMOIN : ces
    /// messages étaient comptés parmi les « erreurs disque » et menaient à un contrôle
    /// de disque. Ils disent en réalité que Windows n'a pas pu écrire le fichier qui
    /// aurait permis de diagnostiquer les plantages — et c'est tout autre chose : le
    /// disque va bien, mais les crashs ne laissent aucune trace exploitable.
    /// </summary>
    private static void AnalyzeEcritureVidage(DiagnosticReport r)
    {
        var events = r.Events.Where(EstEcritureVidage).ToList();
        if (events.Count == 0) return;

        var ids = events.GroupBy(e => e.EventId).OrderByDescending(g => g.Count())
                        .Select(g => $"volmgr {g.Key} ×{g.Count()}").ToList();

        // Des plantages sans fichier d'analyse : c'est la conséquence qui compte.
        var sansVidage = r.Bsods.Count(b => string.IsNullOrEmpty(b.DumpPath));

        // POINT 87 : ce que disent les réglages LUS. Jusqu'au 10/10/2026, ce texte
        // affirmait « la destination du vidage manque ou est trop petite » et
        // recommandait « d'activer les petits vidages », sans avoir rien lu — sur une
        // machine réglée d'origine, qui écrivait ses petits vidages.
        var os = r.System.Os;
        bool desactive = os.CrashDumpEnabled == 0;
        bool echangeManuel = os.FichierEchangeGereParWindows == false;
        bool reglagesBons = os.CrashDumpEnabled is not null && !desactive && os.FichierEchangeGereParWindows == true;
        bool reglageEnCause = desactive || echangeManuel;

        var details = Lang.T(
            $"Windows a signalé {events.Count} fois qu'il ne parvenait pas à préparer ou à écrire le fichier de diagnostic de plantage ({string.Join(", ", ids)}). CE NE SONT PAS DES ERREURS DE DISQUE.",
            $"Windows reported {events.Count} times that it could not prepare or write the crash diagnostic file ({string.Join(", ", ids)}). THESE ARE NOT DISK ERRORS.")
            + Lang.T($" Réglage lu : {ReglageVidage.Nom(os)} ; fichier d'échange : {ReglageVidage.FichierEchange(os)} ({os.PageFileInfo}).",
                     $" Setting read: {ReglageVidage.Nom(os)}; page file: {ReglageVidage.FichierEchange(os)} ({os.PageFileInfo}).");

        if (desactive)
            details += Lang.T(" Le réglage est sur « aucun » : Windows n'écrit aucun fichier de plantage, c'est la cause.",
                              " The setting is “none”: Windows writes no crash file, that is the cause.");
        else if (echangeManuel)
            details += Lang.T(" Le fichier d'échange est réglé à la main : Microsoft attribue l'événement 46 à un fichier d'échange absent ou mal configuré.",
                              " The page file is set manually: Microsoft attributes event 46 to a missing or misconfigured page file.");
        else if (reglagesBons)
            details += Lang.T(" Les deux réglages lus sont en place : ce n'est pas un réglage à corriger. Un fichier de plantage s'écrit sur le disque au moment même du plantage ; l'échec est à rapprocher de ce qui se passait alors, en particulier sur le stockage.",
                              " Both settings read are in place: this is not a setting to fix. A crash file is written to the drive at the very moment of the crash; the failure should be related to what was happening then, storage in particular.");
        else
            details += Lang.T(" Les réglages n'ont pas pu être lus entièrement : rien ne permet d'affirmer qu'ils sont en cause.",
                              " The settings could not be fully read: nothing allows claiming they are to blame.");

        if (sansVidage > 0)
            details += reglageEnCause
                ? Lang.T($" Conséquence directe : {sansVidage} écran(s) bleu(s) ne disposent d'aucun fichier d'analyse, et les suivants n'en auront pas non plus tant que ce réglage n'est pas corrigé.",
                         $" Direct consequence: {sansVidage} blue screen(s) have no analysis file, and the next ones will not either until this setting is fixed.")
                : Lang.T($" {sansVidage} écran(s) bleu(s) ne disposent d'aucun fichier d'analyse.",
                         $" {sansVidage} blue screen(s) have no analysis file.");

        var recommandation =
            desactive ? Lang.T(
                "Remettre le réglage d'origine de Windows : Paramètres système avancés → Démarrage et récupération → Écriture des informations de débogage → « Vidage mémoire automatique ».",
                "Restore the Windows default: Advanced system settings → Startup and Recovery → Write debugging information → “Automatic memory dump”.")
            : echangeManuel ? Lang.T(
                "Laisser Windows gérer le fichier d'échange : Paramètres système avancés → Performances → Paramètres → Avancé → Mémoire virtuelle → gestion automatique.",
                "Let Windows manage the page file: Advanced system settings → Performance → Settings → Advanced → Virtual memory → automatic management.")
            : reglagesBons ? Lang.T(
                "Ne pas modifier ces réglages : ils sont corrects. Regarder plutôt les alertes de stockage du rapport, s'il y en a, à la date des plantages sans fichier.",
                "Do not change these settings: they are correct. Look instead at the report's storage alerts, if any, at the dates of the crashes with no file.")
            : Lang.T(
                "Vérifier les deux réglages : Paramètres système avancés → Démarrage et récupération (Windows est réglé d'origine sur « Vidage mémoire automatique »), et Performances → Mémoire virtuelle (gestion automatique d'origine).",
                "Check both settings: Advanced system settings → Startup and Recovery (Windows defaults to “Automatic memory dump”), and Performance → Virtual memory (automatic management by default).");

        r.Findings.Add(new Finding
        {
            Severity = sansVidage > 0 ? Severity.Warning : Severity.Info,
            Confidence = Confidence.High,
            // Catégorie neutre (point 87, même défaut qu'au point 81) : en « Logiciel »,
            // la carte recevait l'indication « sfc /scannow, puis DISM », sans rapport.
            Category = FaultCategory.None,
            Title = Lang.T($"Le vidage de plantage n'a pas pu être écrit ({events.Count} événement(s) volmgr)", $"The crash dump could not be written ({events.Count} volmgr event(s))"),
            Details = details,
            Recommendation = recommandation,
        });
    }


    // ------------------------------------------------------------------
    // Plafond de collecte : dire « au moins » plutôt qu'un chiffre rond
    // ------------------------------------------------------------------
    //
    // EventLogCollector s'arrête à MaxEvenementsParRequete événements par requête.
    // Une machine a donc rapporté « Erreurs disque répétées (500) » alors que 500
    // était la limite, pas un comptage — le vrai total pouvait être 501 comme
    // 40 000. Un chiffre rond présenté comme une mesure fausse l'appréciation de
    // la gravité, et c'est exactement ce que ce logiciel doit éviter.

    /// <summary>
    /// Écrit un nombre d'événements en tenant compte du plafond : « 500 » devient
    /// « au moins 500 » quand la collecte de cette catégorie a été coupée.
    /// </summary>
    internal static string Denombrer(DiagnosticReport r, EventCategory categorie, int nombre) =>
        r.TruncatedEventCategories.Contains(categorie)
            ? Lang.T($"au moins {nombre}", $"at least {nombre}")
            : nombre.ToString();

    /// <summary>
    /// Une seule phrase pour dire d'où vient le nombre affiché sur une carte de
    /// stockage : combien la machine a enregistré, si ce total est un plancher, et
    /// pourquoi il est réparti sur plusieurs cartes.
    ///
    /// POURQUOI ELLE EN REMPLACE DEUX
    /// Constaté le 18/09/2026 sur le poste de l'auteur, en 1.6.1. La carte des 20
    /// réinitialisations de contrôleur portait « Le journal Windows en contient
    /// davantage », qui se lit « il y en a plus de 20 » — ce que rien n'établit. Ce
    /// qui est établi, c'est que la CATÉGORIE a buté sur son plafond ; rien ne dit
    /// que la coupe a touché ces 20-là plutôt que les autres. La phrase suivante
    /// disait déjà la même chose, correctement. Les deux n'en font plus qu'une, qui
    /// parle du total de la catégorie et de lui seul.
    ///
    /// Chaîne vide quand il n'y a ni plafond atteint ni répartition : un rapport ne
    /// commente pas une limite qui n'a pas joué.
    /// </summary>
    internal static string ContexteDuComptage(DiagnosticReport r, EventCategory categorie, int total, bool separe)
    {
        bool tronque = r.TruncatedEventCategories.Contains(categorie);
        if (!tronque && !separe) return "";

        var nombre = Denombrer(r, categorie, total);

        var plafond = tronque
            ? Lang.T($" La collecte s'arrête à {EventLogCollector.MaxEvenementsParRequete} événements par catégorie : ce nombre est un plancher, pas un décompte.",
                     $" Collection stops at {EventLogCollector.MaxEvenementsParRequete} events per category: this number is a floor, not a count.")
            : "";

        var repartition = separe
            ? Lang.T(" Elles sont séparées ici par périphérique concerné : les gestes ne sont pas les mêmes selon la nature du support.",
                     " They are split here by the device concerned: the actions differ with the kind of medium.")
            : "";

        return Lang.T($" Cette machine a enregistré {nombre} erreur(s) de stockage sur la période.",
                      $" This machine recorded {nombre} storage error(s) over the period.")
               + plafond + repartition;
    }

    private static void AnalyzeStorage(DiagnosticReport r)
    {
        // Point 51 : les événements d'écriture de vidage sortent du comptage. Les laisser
        // ici gonflait le nombre d'« erreurs disque » avec des messages qui ne parlent
        // pas du disque, et poussait vers un chkdsk là où il fallait un fichier d'échange.
        var diskEvents = r.Events.Where(e => e.Category == EventCategory.DiskError && !EstEcritureVidage(e)).ToList();
        var badDisks = r.System.Disks.Where(d =>
            d.Health.IsDegraded() ||
            (!string.IsNullOrEmpty(d.WmiStatus) && !d.WmiStatus.Equals("OK", StringComparison.OrdinalIgnoreCase))).ToList();
        var storageBsods = r.Bsods.Where(b => b.BugCheckCode is 0x24 or 0x7A or 0xF4 or 0x154 or 0xDE).ToList();

        foreach (var d in badDisks)
        {
            r.Findings.Add(new Finding
            {
                Severity = Severity.Critical,
                Confidence = Confidence.High,
                Category = FaultCategory.Storage,
                Title = Lang.T($"Disque en mauvaise santé : {d.Model}", $"Drive in poor health: {d.Model}"),
                Details = Lang.T($"État signalé : {(d.Health == DiskHealth.NotReported ? d.WmiStatus : d.Health.Label())}.", $"Reported status: {(d.Health == DiskHealth.NotReported ? d.WmiStatus : d.Health.Label())}.")
                          + (d.ReadErrorsTotal > 0 ? Lang.T($" {d.ReadErrorsTotal} erreurs de lecture cumulées.", $" {d.ReadErrorsTotal} cumulative read errors.") : ""),
                Recommendation = Lang.T("Sauvegarder immédiatement les données puis remplacer le disque. Vérifier le rapport SMART complet (CrystalDiskInfo) pour confirmation.", "Back up the data immediately, then replace the drive. Check the full SMART report (CrystalDiskInfo) for confirmation.")
            });
        }

        if (diskEvents.Count >= 3 || (diskEvents.Count > 0 && storageBsods.Count > 0))
        {
            // POINT 65. Une seule carte additionnait des choses de natures différentes.
            // Constaté le 18/09/2026 sur le poste de l'auteur : « Erreurs disque répétées (500) »
            // réunissait 479 événements sur un support DÉBRANCHÉ depuis, 20 réinitialisations
            // d'un port de contrôleur SATA, et une erreur de système de fichiers sur un
            // volume. Trois choses sans rapport, un seul chiffre, une seule recommandation —
            // qui commençait par le firmware du SSD, inutile pour les trois.
            //
            // Les événements sont donc répartis par NATURE du périphérique cité, et chaque
            // nature reçoit sa carte, sa gravité et son conseil.
            var parNature = diskEvents
                .GroupBy(e => ClasserEvenement(e, r.System.Disks))
                .ToDictionary(g => g.Key, g => g.ToList());

            var natures = OrdreDesNatures.Where(parNature.ContainsKey).ToList();
            bool separe = natures.Count > 1;

            // Les conclusions déjà posées par la SURVEILLANCE TEMPS RÉEL portent
            // l'identifiant de règle « disk_event ». Relevées ici, AVANT que les cartes
            // n'existent, pour être recodées ensuite — voir RecoderLesAlertesDisque.
            var alertesDisque = r.Findings.Where(f => f.Code == "disk_event").ToList();
            var codeParNature = new Dictionary<NatureCitee, string>();

            for (int rang = 0; rang < natures.Count; rang++)
            {
                var nature = natures[rang];
                var evenements = parNature[nature];

                // La première nature de l'ordre de priorité garde l'identifiant historique
                // « disk_event » : c'est celle qui concerne le plus directement la machine,
                // et c'est sur cet identifiant que la fusion des doublons et l'historique
                // se sont toujours appuyés. Les autres reçoivent le leur — deux cartes qui
                // partageraient un identifiant seraient refusionnées en une seule.
                var code = rang == 0 ? "disk_event" : CodeDeNature(nature);

                // Un BSOD de type stockage parle du disque de la machine, pas d'une clé
                // débranchée : la corrélation ne s'attache qu'à la carte principale.
                var bsods = rang == 0 ? storageBsods : new List<BsodIncident>();

                codeParNature[nature] = code;
                r.Findings.Add(CarteDisque(r, nature, evenements, code, bsods, separe, diskEvents.Count));
            }

            RecoderLesAlertesDisque(r, alertesDisque, codeParNature);
        }
    }

    /// <summary>
    /// Rattache une alerte de la surveillance temps réel à la carte du périphérique
    /// QU'ELLE CITE.
    ///
    /// LE DÉFAUT QUE CECI CORRIGE, ET D'OÙ IL VIENT
    /// Constaté le 18/09/2026 sur le poste de l'auteur. L'alerte disait « une défaillance a
    /// été détectée dans la structure du système de fichiers sur le volume D: » et
    /// s'est retrouvée collée à la carte du PORT DE CONTRÔLEUR SATA. La cause n'est pas
    /// dans la fusion : c'est le point 65 qui a changé le sens de l'identifiant
    /// « disk_event ». Il désignait LA carte des erreurs disque, il désigne désormais
    /// la PREMIÈRE NATURE PRÉSENTE — qui n'a aucune raison d'être celle du périphérique
    /// cité par l'alerte. Le mélange que le point 65 devait faire cesser était revenu
    /// par une autre porte.
    ///
    /// Une alerte dont la nature n'a pas de carte reçoit le code de SA nature : elle
    /// reste une conclusion à part, au lieu d'être recollée à une carte qui parle
    /// d'autre chose.
    /// </summary>
    private static void RecoderLesAlertesDisque(
        DiagnosticReport r, List<Finding> alertes, Dictionary<NatureCitee, string> codeParNature)
    {
        foreach (var alerte in alertes)
        {
            // Le périphérique n'est cité que par le texte de l'alerte : c'est la seule
            // chose dont on dispose, et le chemin « \Device\… » n'y est pas traduit.
            var nature = ClasserEvenement(new WinEvent { Message = alerte.Details }, r.System.Disks);
            alerte.Code = codeParNature.TryGetValue(nature, out var code) ? code : CodeDeNature(nature);
        }
    }

    // ------------------------------------------------------------------
    // Point 65 : répartition des erreurs disque par nature de périphérique
    // ------------------------------------------------------------------

    /// <summary>
    /// Nature du périphérique cité par un événement de stockage. Le classement ne
    /// repose que sur le chemin « \Device\… », que Windows n'a jamais traduit.
    /// </summary>
    public enum NatureCitee
    {
        /// <summary>Un disque présent à l'inventaire et non amovible : la machine est concernée.</summary>
        DisqueMonte,
        /// <summary>Un port du contrôleur de stockage (RaidPort, Scsi…) : pas un disque en particulier.</summary>
        PortControleur,
        /// <summary>Un volume nommé (\Device\HarddiskVolumeN) : le système de fichiers, pas le support.</summary>
        VolumeNomme,
        /// <summary>L'événement ne nomme aucun périphérique.</summary>
        NonIdentifie,
        /// <summary>Un disque présent à l'inventaire et amovible : clé, carte, disque externe.</summary>
        SupportAmovible,
        /// <summary>Un numéro de disque qui n'existe plus : le support a été débranché depuis.</summary>
        DisqueAbsent,
    }

    /// <summary>
    /// Ordre d'affichage ET de priorité. Le premier de cette liste présent dans le
    /// rapport garde l'identifiant de fait « disk_event » : d'abord ce qui concerne
    /// le matériel encore monté sur la machine, en dernier ce qui n'y est plus.
    /// </summary>
    private static readonly NatureCitee[] OrdreDesNatures =
    {
        NatureCitee.DisqueMonte, NatureCitee.PortControleur, NatureCitee.VolumeNomme,
        NatureCitee.NonIdentifie, NatureCitee.SupportAmovible, NatureCitee.DisqueAbsent,
    };

    public static NatureCitee ClasserEvenement(WinEvent e, List<DiskInfo> inventaire)
    {
        var m = System.Text.RegularExpressions.Regex.Match(e.Message ?? "", @"\\Device\\([A-Za-z0-9]+)");
        if (!m.Success) return NatureCitee.NonIdentifie;
        var nom = m.Groups[1].Value;

        // « Harddisk1 » seul est un numéro de disque ; « HarddiskVolume3 » est un volume.
        // L'ancre de fin évite de confondre les deux.
        var hd = System.Text.RegularExpressions.Regex.Match(nom, @"^Harddisk(\d+)$", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
        if (hd.Success && int.TryParse(hd.Groups[1].Value, out var index))
        {
            var disque = inventaire.FirstOrDefault(d => d.Index == index);
            if (disque is null) return NatureCitee.DisqueAbsent;
            return EstAmovible(disque) ? NatureCitee.SupportAmovible : NatureCitee.DisqueMonte;
        }

        if (nom.StartsWith("HarddiskVolume", StringComparison.OrdinalIgnoreCase)) return NatureCitee.VolumeNomme;
        return NatureCitee.PortControleur;
    }

    private static string CodeDeNature(NatureCitee nature) => nature switch
    {
        NatureCitee.DisqueMonte => "disk_event_disque",
        NatureCitee.PortControleur => "disk_event_controleur",
        NatureCitee.VolumeNomme => "disk_event_volume",
        NatureCitee.NonIdentifie => "disk_event_sans_peripherique",
        NatureCitee.SupportAmovible => "disk_event_amovible",
        NatureCitee.DisqueAbsent => "disk_event_absent",
        _ => "disk_event",
    };

    private static string TitreDeNature(NatureCitee nature, string nombre) => nature switch
    {
        NatureCitee.DisqueMonte => Lang.T($"Erreurs disque répétées ({nombre})", $"Repeated disk errors ({nombre})"),
        NatureCitee.PortControleur => Lang.T($"Erreurs signalées par le contrôleur de stockage ({nombre})", $"Errors reported by the storage controller ({nombre})"),
        NatureCitee.VolumeNomme => Lang.T($"Erreurs sur un volume ({nombre})", $"Errors on a volume ({nombre})"),
        NatureCitee.SupportAmovible => Lang.T($"Erreurs sur un support amovible ({nombre})", $"Errors on removable media ({nombre})"),
        NatureCitee.DisqueAbsent => Lang.T($"Erreurs sur un support qui n'est plus connecté ({nombre})", $"Errors on a medium that is no longer connected ({nombre})"),
        _ => Lang.T($"Erreurs disque sans périphérique identifié ({nombre})", $"Disk errors with no device identified ({nombre})"),
    };

    /// <summary>
    /// Noms possibles d'un support qui n'est plus branché.
    ///
    /// Le journal ne laisse qu'un numéro de disque, réattribué à chaque branchement :
    /// « un disque qui portait le numéro 1 » était tout ce que le rapport savait dire.
    /// Windows, lui, retient quelle lettre a été montée par quel matériel. On propose
    /// donc les supports amovibles qu'il connaît et qui ne sont pas montés aujourd'hui.
    ///
    /// LE MOT « PISTE » N'EST PAS UNE PRÉCAUTION DE STYLE. Rien ne relie une lettre de
    /// lecteur au numéro de disque qu'elle portait ce jour-là. Présenter ce
    /// rapprochement comme une identification ferait accuser un support au hasard —
    /// exactement le genre d'erreur que ce logiciel existe pour éviter.
    /// </summary>
    internal static string PistesSupportsAbsents(DiagnosticReport r)
    {
        var historique = r.System.StorageHistory;

        // « Pas pu regarder » n'est pas « rien trouvé » : le dire vaut mieux que de
        // laisser croire que Windows ne connaissait aucun support.
        if (!historique.Readable)
            return historique.Note.Length > 0 ? " " + historique.Note : "";

        var candidats = historique.AmoviblesAbsents;
        if (candidats.Count == 0) return "";

        var liste = string.Join(", ", candidats.Take(4).Select(v => $"{v.Letter} ({v.Label})"));
        var reste = candidats.Count > 4
            ? Lang.T($" (et {candidats.Count - 4} autre(s))", $" (and {candidats.Count - 4} more)")
            : "";

        return Lang.T(
            $" Windows garde la trace des supports déjà montés sur ce poste : {candidats.Count} support(s) amovible(s) qu'il connaît ne sont pas montés aujourd'hui — {liste}{reste}. C'est une PISTE, pas une identification : rien ne relie une lettre de lecteur au numéro de disque qu'elle portait ce jour-là.",
            $" Windows keeps a record of the media already mounted on this machine: {candidats.Count} removable medium/media it knows are not mounted today — {liste}{reste}. This is a LEAD, not an identification: nothing links a drive letter to the disk number it carried on that day.");
    }

    /// <summary>
    /// Lettre de lecteur citée par un message d'événement — « … sur le volume D: ».
    ///
    /// Les deux gardes comptent autant que le motif lui-même :
    ///   - RIEN D'ALPHANUMÉRIQUE AVANT, sans quoi le « e » de « Note: » ferait une
    ///     lettre de lecteur ;
    ///   - NI BARRE OBLIQUE NI CARACTÈRE ALPHANUMÉRIQUE APRÈS, sans quoi « C:\Windows »
    ///     serait pris pour une référence au volume C: — ce qui est vrai mais inutile,
    ///     tous les messages citant un chemin système le feraient remonter.
    ///
    /// Une heure comme « 09:24 » ne peut pas correspondre : le motif exige une LETTRE.
    /// </summary>
    internal static readonly System.Text.RegularExpressions.Regex LettreDeVolumeRx =
        new(@"(?<![A-Za-z0-9])([A-Za-z]):(?![\\/A-Za-z0-9])", System.Text.RegularExpressions.RegexOptions.Compiled);

    internal static List<string> LettresCitees(IEnumerable<WinEvent> evenements) =>
        evenements.SelectMany(e => LettreDeVolumeRx.Matches(e.Message ?? "")
                                                   .Select(m => m.Groups[1].Value.ToUpperInvariant() + ":"))
                  .Distinct(StringComparer.OrdinalIgnoreCase)
                  .OrderBy(l => l, StringComparer.OrdinalIgnoreCase)
                  .ToList();

    /// <summary>
    /// Rapproche une lettre de volume citée par les événements d'un support amovible
    /// que Windows connaît et qui n'est pas monté aujourd'hui.
    ///
    /// D'OÙ VIENT CE RAPPROCHEMENT
    /// Constaté le 18/09/2026 sur le poste de l'auteur : un événement Ntfs 55 nommait
    /// « le volume D: », et la lecture du registre proposait, deux cartes plus loin,
    /// « D: (Kingston DataTraveler 3.0 USB Device) ». Le logiciel tenait les deux
    /// moitiés sans les coller.
    ///
    /// CE QUE ÇA VAUT, ET PAS PLUS
    /// Une lettre de lecteur est réattribuée à chaque branchement, exactement comme un
    /// numéro de disque. Le rapprochement resserre la piste — il ne la transforme pas
    /// en preuve, et la phrase le dit. Le filtre « amovible ET non monté » écarte de
    /// lui-même l'écrasante majorité des correspondances fortuites.
    /// </summary>
    internal static string VolumeCiteReconnu(DiagnosticReport r, IEnumerable<WinEvent> evenements)
    {
        var historique = r.System.StorageHistory;
        if (!historique.Readable) return "";

        var candidats = historique.AmoviblesAbsents;
        if (candidats.Count == 0) return "";

        var lettres = LettresCitees(evenements);
        if (lettres.Count == 0) return "";

        var trouves = candidats
            .Where(v => lettres.Contains(v.Letter, StringComparer.OrdinalIgnoreCase))
            .ToList();
        if (trouves.Count == 0) return "";

        var liste = string.Join(", ", trouves.Select(v => $"{v.Letter} ({v.Label})"));

        return Lang.T(
            $" Rapprochement : {liste}. Ces lettres sont citées par les événements ci-dessus ET ne sont pas montées aujourd'hui ; Windows les associe en dernier au matériel indiqué. Une lettre de lecteur est réattribuée à chaque branchement, comme un numéro de disque : c'est une piste plus serrée que la précédente, pas une preuve.",
            $" Match: {liste}. These letters are cited by the events above AND are not mounted today; Windows last associated them with the hardware shown. A drive letter is reassigned on every connection, just like a disk number: this is a tighter lead than the previous one, not proof.");
    }

    /// <summary>
    /// Construit la carte d'une nature. Tout ce qui est compté, cité ou conseillé ici
    /// ne porte que sur les événements de CETTE nature : c'est précisément ce que le
    /// chiffre unique d'avant rendait impossible.
    /// </summary>
    private static Finding CarteDisque(
        DiagnosticReport r, NatureCitee nature, List<WinEvent> evenements, string code,
        List<BsodIncident> storageBsods, bool separe, int totalToutesNatures)
    {
        // Sources RÉELLEMENT observées, avec leurs identifiants. Jusqu'à la 1.2.1
        // ce texte citait « disk 153 / stornvme 129 » quels que soient les
        // événements collectés — une phrase toute faite qui pouvait nommer des
        // identifiants absents du rapport, deux lignes sous le tableau qui
        // affichait les vrais.
        var bySource = evenements
            .GroupBy(e => $"{e.Provider} {e.EventId}")
            .OrderByDescending(g => g.Count())
            .Select(g => $"{g.Key} ×{g.Count()}").ToList();

        var devices = DevicesCited(evenements);

        var misEnCause = DisquesMisEnCause(devices, r.System.Disks);
        var amovibles = misEnCause.Where(EstAmovible).ToList();
        var fixesMisEnCause = misEnCause.Where(d => !EstAmovible(d)).ToList();
        bool queDeLAmovible = amovibles.Count > 0 && fixesMisEnCause.Count == 0;

        var resets = evenements.Count(e => e.EventId == 129);
        var paging = evenements.Count(e => e.Provider.Equals("disk", StringComparison.OrdinalIgnoreCase) && e.EventId == 51);
        bool tousAbsents = nature == NatureCitee.DisqueAbsent;

        var nombre = Denombrer(r, EventCategory.DiskError, evenements.Count);

        return new Finding
        {
            Severity = storageBsods.Count > 0 ? Severity.Critical
                     // Un support débranché ou une clé fatiguée n'est pas un avertissement
                     // sur la machine : elle se remplace pour trois euros et n'annonce
                     // aucune panne du poste.
                     : nature is NatureCitee.DisqueAbsent or NatureCitee.SupportAmovible ? Severity.Info
                     : queDeLAmovible ? Severity.Info
                     : Severity.Warning,
            Confidence = storageBsods.Count > 0 ? Confidence.High : Confidence.Medium,
            Category = FaultCategory.Storage,
            Code = code,
            Title = TitreDeNature(nature, nombre),
            Details = Lang.T($"Sources : {string.Join(", ", bySource)}.", $"Sources: {string.Join(", ", bySource)}.")
                      + ContexteDuComptage(r, EventCategory.DiskError, totalToutesNatures, separe)
                      + (storageBsods.Count > 0 ? Lang.T($" Corrélées à {storageBsods.Count} BSOD de type stockage.", $" Correlated with {storageBsods.Count} storage-type BSOD.") : "")
                      + " " + DescribeDevices(devices, r.System.Disks, evenements)
                      + (resets > 0 ? Lang.T($" {resets} de ces événements sont des réinitialisations de contrôleur (ID 129) : l'opération a été retentée, pas perdue.", $" {resets} of those events are controller resets (ID 129): the operation was retried, not lost.") : "")
                      + (paging > 0 ? Lang.T($" {paging} concernent une opération de pagination (disk 51) — Windows lisait ou écrivait le fichier d'échange.", $" {paging} concern a paging operation (disk 51) — Windows was reading from or writing to the page file.") : "")
                      + (tousAbsents ? Lang.T(" Aucun disque actuellement monté sur cette machine n'est mis en cause : ces erreurs concernent uniquement des supports qui ne sont plus connectés.", " No drive currently mounted on this machine is implicated: these errors concern only media that are no longer connected.") : "")
                      + (tousAbsents ? PistesSupportsAbsents(r) : "")
                      + VolumeCiteReconnu(r, evenements)
                      + (nature == NatureCitee.PortControleur ? Lang.T(" Un port de contrôleur ne désigne aucun disque en particulier : ces événements ne disent pas lequel des disques montés était visé.", " A controller port designates no particular drive: these events do not say which of the mounted drives was targeted.") : "")
                      + (amovibles.Count > 0
                          ? Lang.T($" {(queDeLAmovible ? "Tous les disques mis en cause sont des supports AMOVIBLES" : "Une partie des disques mis en cause sont des supports AMOVIBLES")} ({string.Join(", ", amovibles.Select(d => d.Model))}) : sur ce type de support, ni la gestion d'alimentation du lien, ni un câble SATA, ni le firmware d'un SSD ne sont en jeu.",
                                   $" {(queDeLAmovible ? "Every disk implicated is REMOVABLE media" : "Some of the disks implicated are REMOVABLE media")} ({string.Join(", ", amovibles.Select(d => d.Model))}): on that kind of medium, neither link power management, nor a SATA cable, nor SSD firmware is involved.")
                          : ""),
            Recommendation = StorageAdvice(r.System.Disks, devices, resets, paging, tousAbsents, amovibles, fixesMisEnCause)
        };
    }

    /// <summary>
    /// Périphériques cités par les événements, du plus fréquent au moins fréquent.
    ///
    /// Le chemin « \Device\… » n'est jamais traduit par Windows, contrairement au
    /// reste du message : c'est le seul identifiant exploitable quelle que soit la
    /// langue du système, et c'est l'information la plus utile de toute la règle —
    /// sans elle, l'utilisateur sait qu'il a des erreurs mais pas sur quoi agir.
    /// </summary>
    private static List<(string Device, int Count)> DevicesCited(List<WinEvent> events) =>
        events.Select(e => System.Text.RegularExpressions.Regex.Match(e.Message ?? "", @"\\Device\\[A-Za-z0-9]+"))
              .Where(m => m.Success)
              .GroupBy(m => m.Value, StringComparer.OrdinalIgnoreCase)
              .OrderByDescending(g => g.Count())
              .Select(g => (g.Key, g.Count()))
              .ToList();

    /// <summary>
    /// Traduit les chemins « \Device\… » en langage compréhensible.
    ///
    /// PIÈGE ÉVITÉ ICI : le numéro de disque n'est PAS un identifiant stable. Il
    /// est attribué à l'énumération, au démarrage ou au branchement. Écrire
    /// « Disque 1 » pour un périphérique qui n'est plus connecté enverrait le
    /// lecteur ouvrir le Gestionnaire de disques, n'y rien trouver, et conclure que
    /// le rapport se trompe. On ne nomme donc un disque que lorsqu'il est
    /// réellement là ; sinon on donne ce qui reste vrai : quand il était là.
    /// </summary>
    private static string DescribeDevices(
        List<(string Device, int Count)> devices, List<DiskInfo> inventory, List<WinEvent> events)
    {
        if (devices.Count == 0) return Lang.T("Les événements ne nomment aucun périphérique précis.", "The events do not name any specific device.");

        var parts = new List<string>();
        foreach (var (device, count) in devices.Take(4))
        {
            var hd = System.Text.RegularExpressions.Regex.Match(device, @"Harddisk(\d+)", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
            if (hd.Success && int.TryParse(hd.Groups[1].Value, out var idx))
            {
                var match = inventory.FirstOrDefault(d => d.Index == idx);
                if (match is not null)
                {
                    // Présent : on le nomme de la façon la plus reconnaissable
                    // possible — numéro du Gestionnaire de disques, modèle, lettres.
                    var lettres = match.Letters.Count > 0 ? $" ({string.Join(", ", match.Letters)})" : "";
                    parts.Add(Lang.T($"Disque {idx}{lettres} — {match.Model} (×{count}, « {device} »)", $"Disk {idx}{lettres} — {match.Model} (×{count}, “{device}”)"));
                }
                else
                {
                    parts.Add(Lang.T($"un disque qui portait le numéro {idx} au moment des faits, ABSENT aujourd'hui de la machine ", $"a disk that carried number {idx} at the time, ABSENT from the machine today ")
                            + Lang.T($"(×{count}, « {device} ») — le Gestionnaire de disques ne l'affichera donc pas.", $"(×{count}, “{device}”) — Disk Management will therefore not show it.")
                            + WhenSeen(device, events));
                }
                continue;
            }

            if (device.Contains("RaidPort", StringComparison.OrdinalIgnoreCase))
            {
                parts.Add(Lang.T($"« {device} » (×{count}) désigne un port du contrôleur de stockage, pas un disque en particulier", $"“{device}” (×{count}) designates a port on the storage controller, not one particular disk"));
                continue;
            }

            parts.Add(Lang.T($"« {device} » (×{count})", $"“{device}” (×{count})"));
        }
        // Les fragments peuvent déjà se terminer par un point (WhenSeen rend des
        // phrases complètes) : on ne le double pas.
        var texte = string.Join(Lang.T(" ; ", "; "), parts);
        return Lang.T("Périphériques mis en cause : ", "Devices implicated: ") + texte + (texte.EndsWith('.') ? "" : ".");
    }

    /// <summary>
    /// Quand un périphérique disparu a-t-il été vu, et sur combien de branchements
    /// distincts ?
    ///
    /// Pour un périphérique absent, la date est la SEULE information exploitable :
    /// le numéro ne désigne plus rien, mais « le 21/07 à 08:19 » permet de se
    /// rappeler ce qui était branché. Le suffixe « \DRn » change à chaque
    /// rattachement : deux valeurs distinctes signalent deux branchements, donc un
    /// support amovible plutôt qu'un disque fixe.
    /// </summary>
    private static string WhenSeen(string device, List<WinEvent> events)
    {
        var liés = events.Where(e => (e.Message ?? "").Contains(device, StringComparison.OrdinalIgnoreCase)).ToList();
        if (liés.Count == 0) return "";

        var dates = liés.Select(e => e.TimeLocal).OrderBy(d => d).ToList();
        var instances = liés
            .Select(e => System.Text.RegularExpressions.Regex.Match(e.Message ?? "", System.Text.RegularExpressions.Regex.Escape(device) + @"\\(DR\d+)"))
            .Where(m => m.Success).Select(m => m.Groups[1].Value)
            .Distinct(StringComparer.OrdinalIgnoreCase).Count();

        var quand = dates.Count == 1
            ? Lang.T($" Vu le {dates[0]:dd/MM/yyyy} à {dates[0]:HH:mm}.", $" Seen on {dates[0]:yyyy-MM-dd} at {dates[0]:HH:mm}.")
            : Lang.T($" Vu entre le {dates[0]:dd/MM/yyyy} à {dates[0]:HH:mm} et le {dates[^1]:dd/MM/yyyy} à {dates[^1]:HH:mm}.", $" Seen between {dates[0]:yyyy-MM-dd} at {dates[0]:HH:mm} and {dates[^1]:yyyy-MM-dd} at {dates[^1]:HH:mm}.");

        var branchements = instances >= 2
            ? Lang.T($" Le compteur de rattachement prend {instances} valeurs différentes : c'est un support qui a été branché puis débranché à plusieurs reprises, pas un disque fixe.", $" The attachment counter takes {instances} different values: this is a medium that was plugged and unplugged several times, not a fixed drive.")
            : "";

        return quand + branchements;
    }

    /// <summary>
    /// Conseil bâti sur ce qui a réellement été observé — et sur le matériel
    /// réellement présent. Conseiller de vérifier un câble SATA à quelqu'un dont le
    /// seul disque est un NVMe lui fait chercher un câble qui n'existe pas.
    /// </summary>
    private static string StorageAdvice(
        List<DiskInfo> inventory, List<(string Device, int Count)> devices, int resets, int paging, bool tousAbsents,
        List<DiskInfo> amovibles, List<DiskInfo> fixesMisEnCause)
    {
        // Un conseil ne vaut que pour le matériel qu'il vise. Si les seuls disques mis
        // en cause sont amovibles, les gestes machine — lien PCI Express, câble SATA,
        // firmware SSD — ne s'appliquent à rien de ce qui a produit ces erreurs.
        bool queDeLAmovible = amovibles.Count > 0 && fixesMisEnCause.Count == 0;
        bool anySata = !queDeLAmovible && inventory.Any(d => !IsNvme(d));
        bool unknownDevice = devices.Any(d =>
        {
            var hd = System.Text.RegularExpressions.Regex.Match(d.Device, @"Harddisk(\d+)", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
            return hd.Success && int.TryParse(hd.Groups[1].Value, out var i) && inventory.All(x => x.Index != i);
        });

        // Quand tout se rapporte à des supports débranchés, il n'y a rien à réparer
        // ici : le dire en une phrase vaut mieux qu'une liste d'actions inutiles.
        if (tousAbsents)
            return Lang.T(
                "Rien à réparer sur cette machine : toutes ces erreurs se rapportent à des supports qui n'y sont plus connectés. "
                + "Si l'un d'eux vous appartient, c'est LUI qu'il faut examiner, rebranché, avec un contrôle du disque et une lecture de ses compteurs SMART. "
                + "Les dates ci-dessus permettent de retrouver de quel support il s'agissait.",
                "Nothing to repair on this machine: all these errors relate to media that are no longer connected to it. "
                + "If one of them is yours, THAT is what needs examining, plugged back in, with a disk check and a reading of its SMART counters. "
                + "The dates above make it possible to work out which medium it was.");

        var steps = new List<string>();

        if (amovibles.Count > 0)
            steps.Add(Lang.T(
                $"Traiter d'abord le support amovible mis en cause ({string.Join(", ", amovibles.Select(d => d.Model))}) : le tester sur une autre machine, en recopier le contenu, et le remplacer s'il recommence. "
                + "Une clé ou un disque externe fatigué produit exactement ces erreurs sans que la machine y soit pour quoi que ce soit.",
                $"Deal first with the removable medium implicated ({string.Join(", ", amovibles.Select(d => d.Model))}): test it on another machine, copy its contents off, and replace it if it recurs. "
                + "A worn USB stick or external drive produces exactly these errors without the machine being at fault."));

        // La cause la plus fréquemment documentée des réinitialisations de contrôleur
        // n'est ni un disque mourant ni un câble : c'est la mise en veille du lien.
        if (resets > 0 && !queDeLAmovible)
            steps.Add(Lang.T(
                "Commencer par la gestion d'alimentation des liens, cause la plus fréquemment documentée de ces réinitialisations : "
                + "Options d'alimentation → Modifier les paramètres avancés → PCI Express → Gestion de l'alimentation à l'état de liaison → Désactivé, "
                + "et Disque dur → Arrêter le disque dur après → Jamais. Un redémarrage est nécessaire.",
                "Start with link power management, the most frequently documented cause of these resets: "
                + "Power Options → Change advanced power settings → PCI Express → Link State Power Management → Off, "
                + "and Hard disk → Turn off hard disk after → Never. A restart is required."));

        if (unknownDevice)
            steps.Add(Lang.T(
                "Identifier le périphérique non inventorié avant toute réparation : Gestionnaire de disques, ou brancher/débrancher les supports amovibles et relancer une analyse. "
                + "Tant qu'il n'est pas identifié, une réparation lancée sur le disque système ne corrigera rien.",
                "Identify the uninventoried device before any repair: Disk Management, or plug and unplug the removable media and run another analysis. "
                + "Until it is identified, a repair run on the system drive will fix nothing."));

        if (paging > 0)
            steps.Add(Lang.T("Les erreurs de pagination visent le fichier d'échange : si elles portent sur le disque système, un contrôle du disque est justifié.", "The paging errors target the page file: if they concern the system drive, a disk check is warranted."));

        if (anySata)
            steps.Add(Lang.T("Sur les disques SATA, vérifier le câble de données et l'alimentation — une erreur de liaison se prend souvent pour un disque en fin de vie.", "On SATA drives, check the data cable and the power connector — a link error is often mistaken for a dying drive."));

        if (!queDeLAmovible)
            steps.Add(Lang.T("Mettre à jour le firmware du SSD et les pilotes de contrôleur de stockage du fabricant.", "Update the SSD firmware and the manufacturer's storage controller drivers."));
        steps.Add(Lang.T("Surveiller l'ÉVOLUTION des compteurs SMART d'une analyse à l'autre : c'est la progression qui annonce une panne, pas la valeur atteinte.", "Watch the TREND of the SMART counters from one analysis to the next: it is the progression that announces a failure, not the value reached."));

        return string.Join(" ", steps.Select((s, i) => $"{i + 1}. {s}"));
    }

    /// <summary>
    /// Disque NVMe ? On se fie aux compteurs réellement lus plutôt qu'à
    /// InterfaceType, que Windows renseigne souvent à « SCSI » pour du NVMe.
    /// </summary>
    private static bool IsNvme(DiskInfo d) =>
        d.Smart?.AvailableSparePercent is not null
        || (d.Smart?.Source.Contains("NVMe", StringComparison.OrdinalIgnoreCase) ?? false)
        || d.InterfaceType.Contains("NVMe", StringComparison.OrdinalIgnoreCase);

    /// <summary>
    /// Codes que Windows écrit dans LiveKernelReports quand l'affichage se fige SANS
    /// écran bleu : le moteur graphique n'a pas répondu, Windows l'a réinitialisé.
    /// Ces gels ne laissent aucune trace dans le journal d'événements — ils n'existent
    /// que sous forme de fichier .dmp. Les ignorer revenait à annoncer
    /// « 0 réinitialisation » sur une machine qui en accumulait des dizaines.
    /// </summary>
    private static readonly uint[] CodesGelGpu = { 0x141, 0x117, 0x119, 0x193 };

    /// <summary>Date de l'incident : celle de l'en-tête du dump si elle est lisible, sinon celle du fichier.</summary>
    private static DateTime DateDump(DumpFileInfo d) => d.CrashTimeFromHeader ?? d.LastWriteTime;

    private static void AnalyzeGpu(DiagnosticReport r)
    {
        var tdr = r.Events.Where(e => e.Category == EventCategory.Tdr).ToList();
        var gpuBsods = r.Bsods.Where(b => b.BugCheckCode is 0x116 or 0x117 or 0x119 or 0xEA)
                              .OrderBy(b => b.TimeLocal).ToList();

        var gels = r.Dumps.Where(d => d.Kind == DumpKind.LiveKernelReport
                                      && d.BugCheckCode.HasValue
                                      && CodesGelGpu.Contains(d.BugCheckCode.Value))
                          .OrderBy(DateDump).ToList();

        if (tdr.Count == 0 && gpuBsods.Count == 0 && gels.Count == 0) return;

        var drivers = tdr.Select(e => e.Extracted.GetValueOrDefault("Driver"))
                         .Where(d => !string.IsNullOrWhiteSpace(d)).Distinct().ToList();

        // Un gel suivi de près par un écran bleu vidéo, c'est une réinitialisation qui a
        // ÉCHOUÉ. La proportion de gels qui échouent, et la date à laquelle elle a basculé,
        // séparent un pilote instable (échecs dispersés) d'un matériel qui lâche
        // (échecs rares au début, systématiques à la fin).
        var gelsRates = gels.Where(g => gpuBsods.Any(b => (b.TimeLocal - DateDump(g)).TotalMinutes is >= -2 and <= 10)).ToList();

        var recos = new List<string>();
        var faits = new List<string>();

        if (gels.Count > 0)
        {
            faits.Add(Lang.T(
                $"{gels.Count} gel(s) du moteur graphique enregistrés par Windows sans écran bleu, du {DateDump(gels[0]):dd/MM/yyyy} au {DateDump(gels[^1]):dd/MM/yyyy}. Ces gels n'apparaissent pas dans le journal d'événements : ils ne sont visibles que dans C:\\Windows\\LiveKernelReports.",
                $"{gels.Count} graphics engine hang(s) recorded by Windows with no blue screen, from {DateDump(gels[0]):yyyy-MM-dd} to {DateDump(gels[^1]):yyyy-MM-dd}. These hangs leave no trace in the event log: they exist only in C:\\Windows\\LiveKernelReports."));
        }

        bool materielDesigne = false;

        if (gelsRates.Count > 0 && gels.Count >= 3)
        {
            var premierRate = gelsRates.Min(DateDump);
            var gelsAvant = gels.Count(g => DateDump(g) < premierRate);
            faits.Add(Lang.T(
                $"{gelsRates.Count} de ces gels se sont soldés par un écran bleu, le premier le {premierRate:dd/MM/yyyy}. Les {gelsAvant} gel(s) antérieurs avaient tous été récupérés sans plantage : la réinitialisation du processeur graphique échoue désormais là où elle réussissait.",
                $"{gelsRates.Count} of those hangs ended in a blue screen, the first on {premierRate:yyyy-MM-dd}. The {gelsAvant} earlier hang(s) were all recovered without a crash: resetting the graphics processor now fails where it used to succeed."));
            if (gelsAvant >= 5)
            {
                materielDesigne = true;
                recos.Add(Lang.T(
                    "Le symptôme est ancien et s'aggrave : ce profil désigne la CARTE, pas le pilote. Test décisif, sans rien acheter : retirer la carte graphique et brancher l'écran sur la sortie vidéo de la carte mère si le processeur en possède une, ou permuter la carte avec celle d'un autre poste. Si les gels cessent, la carte est à remplacer.",
                    "The symptom is long-standing and getting worse: this profile points at the CARD, not the driver. Decisive test, at no cost: remove the graphics card and plug the monitor into the motherboard's video output if the processor has one, or swap the card with another machine's. If the hangs stop, the card must be replaced."));
            }
        }

        // Le pilote ne peut pas être responsable d'un symptôme apparu avant son installation.
        if (gels.Count >= 5)
        {
            var premierGel = DateDump(gels[0]);
            var pilotesPosterieurs = r.System.Gpus
                .Where(g => g.DriverDate.HasValue && g.DriverDate.Value > premierGel)
                .ToList();
            if (pilotesPosterieurs.Count > 0 && pilotesPosterieurs.Count == r.System.Gpus.Count)
            {
                materielDesigne = true;
                faits.Add(Lang.T(
                    $"Le premier gel date du {premierGel:dd/MM/yyyy}, soit AVANT l'installation du pilote actuellement en place ({string.Join(" ; ", pilotesPosterieurs.Select(g => $"{g.DriverVersion}, paquet du {g.DriverDate:dd/MM/yyyy}"))}). Le pilote installé aujourd'hui ne peut donc pas avoir causé un symptôme qui lui est antérieur.",
                    $"The first hang dates from {premierGel:yyyy-MM-dd}, i.e. BEFORE the currently installed driver ({string.Join(" ; ", pilotesPosterieurs.Select(g => $"{g.DriverVersion}, package dated {g.DriverDate:yyyy-MM-dd}"))}). The driver in place today therefore cannot have caused a symptom that predates it."));
            }
        }

        // La température mesurée dit si la piste « surchauffe » tient encore. Recommander
        // de surveiller une température que la boîte noire a déjà mesurée pendant des
        // jours, c'est faire refaire à l'utilisateur le travail que le logiciel a fait.
        var thermiqueGpu = r.Flight.Thermal.FirstOrDefault(t => t.Sensor == ThermalHistory.CapteurGpu && t.HasData);
        if (thermiqueGpu is not null && thermiqueGpu.AboveWarn <= TimeSpan.Zero && thermiqueGpu.MaxC.HasValue)
        {
            faits.Add(Lang.T(
                $"La surchauffe est écartée par la mesure : maximum {thermiqueGpu.MaxC:0.#} °C sur {ThermalHistory.Humanize(thermiqueGpu.Observed)} de relevés, jamais au-dessus du seuil d'alerte de {thermiqueGpu.WarnThreshold:0} °C.",
                $"Overheating is ruled out by measurement: peak {thermiqueGpu.MaxC:0.#} °C over {ThermalHistory.Humanize(thermiqueGpu.Observed)} of readings, never above the {thermiqueGpu.WarnThreshold:0} °C warning threshold."));
        }

        if (!materielDesigne)
        {
            recos.Add(Lang.T(
                "Désinstallation propre du pilote (DDU en mode sans échec) puis installation de la dernière version stable ; surveiller la température GPU en charge ; tester sans overclocking.",
                "Clean driver removal (DDU in safe mode) then install the latest stable version; watch the GPU temperature under load; test without overclocking."));
        }
        else if (recos.Count == 0)
        {
            // Le matériel est désigné par l'antériorité du symptôme, sans qu'une escalade
            // ait été mesurée : on ne laisse pas la conclusion sans consigne pour autant.
            recos.Add(Lang.T(
                "Tester la machine sans la carte graphique — écran branché sur la sortie vidéo de la carte mère si le processeur en possède une — ou permuter la carte avec celle d'un autre poste. C'est le seul test qui sépare la carte du reste, et il ne coûte rien.",
                "Test the machine without the graphics card — monitor plugged into the motherboard's video output if the processor has one — or swap the card with another machine's. It is the only test that separates the card from everything else, and it costs nothing."));
        }

        var titre = Lang.T(
            $"Instabilité graphique : {gels.Count} gel(s) du moteur, {tdr.Count} réinitialisation(s) journalisée(s), {gpuBsods.Count} écran(s) bleu(s)",
            $"Graphics instability: {gels.Count} engine hang(s), {tdr.Count} logged reset(s), {gpuBsods.Count} blue screen(s)");

        var details = Lang.T(
            $"Le pilote d'affichage a cessé de répondre{(drivers.Count > 0 ? $" — pilote : {string.Join(", ", drivers!)}" : "")}.",
            $"The display driver stopped responding{(drivers.Count > 0 ? $" — driver: {string.Join(", ", drivers!)}" : "")}.")
            + (r.System.Gpus.Count > 0
                ? Lang.T($" Matériel concerné : {string.Join(" ; ", r.System.Gpus.Select(g => $"{g.Name} (pilote {g.DriverVersion}, paquet du {g.DriverDate:dd/MM/yyyy})"))}.", $" Hardware involved: {string.Join(" ; ", r.System.Gpus.Select(g => $"{g.Name} (driver {g.DriverVersion}, package dated {g.DriverDate:yyyy-MM-dd})"))}.")
                : "")
            + (faits.Count > 0 ? " " + string.Join(" ", faits) : "");

        // POINT 105 : la trace la plus récente de cette instabilité.
        var tracesGpu = tdr.Select(e => e.TimeLocal).Concat(gpuBsods.Select(b => b.TimeLocal)).Concat(gels.Select(DateDump)).ToList();
        DateTime? derniereTraceGpu = tracesGpu.Count > 0 ? tracesGpu.Max() : null;
        if (derniereTraceGpu < DebutDePeriode(r)) details += PhraseHorsPeriode(r);

        r.Findings.Add(new Finding
        {
            Severity = gpuBsods.Count > 0 || materielDesigne ? Severity.Critical : Severity.Warning,
            Confidence = (tdr.Count + gpuBsods.Count + gels.Count) >= 3 ? Confidence.High : Confidence.Medium,
            Category = FaultCategory.GpuDriver,
            Title = titre,
            Details = details,
            Recommendation = string.Join(" ", recos),
            DerniereTrace = derniereTraceGpu,
        });
    }

    /// <summary>
    /// Kernel-Power 41 avec BugcheckCode=0 et sans BSOD proche = coupure d'alimentation
    /// brutale. Partagé avec <see cref="ArretsInexpliques"/> (point 114) : les deux
    /// règles doivent s'accorder sur ce qu'est une coupure franche.
    /// </summary>
    private static List<WinEvent> CoupuresFranches(DiagnosticReport r) =>
        r.Events.Where(e =>
            e.Category == EventCategory.PowerLoss &&
            e.Extracted.GetValueOrDefault("BugcheckCode", "0") == "0" &&
            !r.Bsods.Any(b => Math.Abs((b.TimeLocal - e.TimeLocal).TotalMinutes) < 5)).ToList();

    /// <summary>
    /// POINT 114. Un arrêt inattendu (6008) et une coupure franche (Kernel-Power 41)
    /// sont la MÊME coupure quand ils sont journalisés au même démarrage. Les deux
    /// événements sont écrits au redémarrage suivant : on les rapproche sur 15 minutes,
    /// comme pour l'événement 41 et l'écran bleu.
    /// </summary>
    private static bool ExpliqueParUneCoupure(WinEvent arret, List<WinEvent> coupures) =>
        coupures.Any(k => Math.Abs((k.TimeLocal - arret.TimeLocal).TotalMinutes) <= 15);

    private static void AnalyzePowerLoss(DiagnosticReport r)
    {
        var hardLosses = CoupuresFranches(r);

        if (hardLosses.Count == 0) return;

        // POINT 114. Les arrêts inattendus (6008) qui sont ces mêmes coupures ne font
        // plus leur propre carte : ils sont dits ici, avec la piste que leur carte
        // portait et qui ne figurait nulle part ailleurs — le bouton maintenu.
        var memesCoupures = r.Events.Count(e => e.Category == EventCategory.UnexpectedShutdown
            && !r.Bsods.Any(b => Math.Abs((b.TimeLocal - e.TimeLocal).TotalMinutes) <= 15)
            && ExpliqueParUneCoupure(e, hardLosses));
        var vuDeuxFois = memesCoupures == 0 ? "" : Lang.T(
            $" Pour {memesCoupures} de ces coupures, Windows a aussi noté au démarrage suivant que l'arrêt précédent n'avait pas été propre (événement 6008) : c'est la même coupure vue par deux journaux, comptée une seule fois. Une coupure de ce type vient aussi, souvent, de quelqu'un qui a maintenu le bouton d'alimentation : sur un poste partagé, demander d'abord aux utilisateurs.",
            $" For {memesCoupures} of these power losses, Windows also noted at the next start-up that the previous shutdown had not been clean (event 6008): it is the same power loss seen by two logs, counted once. A power loss of this kind also often comes from someone holding the power button down: on a shared machine, ask the people who use it first.");

        r.Findings.Add(new Finding
        {
            Severity = hardLosses.Count >= 2 ? Severity.Critical : Severity.Warning,
            Confidence = Confidence.Medium,
            Category = FaultCategory.Power,
            Title = Lang.T($"{hardLosses.Count} coupure(s) brutale(s) sans écran bleu", $"{hardLosses.Count} abrupt power loss(es) with no blue screen"),
            Details = Lang.T("Le système s'est éteint sans arrêt propre ni BSOD enregistré (Kernel-Power 41, code 0). ", "The system switched off without a clean shutdown and without a recorded BSOD (Kernel-Power 41, code 0). ")
                      + Lang.T("Causes typiques : alimentation (PSU) défaillante ou sous-dimensionnée, surchauffe déclenchant la protection thermique, "
                             + "câble/prise, ou blocage matériel complet. Ce profil n'est PAS un bug logiciel classique.",
                               "Typical causes: a failing or undersized power supply, overheating tripping the thermal protection, "
                             + "a cable or socket, or a complete hardware freeze. This profile is NOT a classic software bug.")
                      + Lang.T($" Dernière occurrence : {hardLosses.Max(e => e.TimeLocal):dd/MM/yyyy HH:mm}.", $" Last occurrence: {hardLosses.Max(e => e.TimeLocal):yyyy-MM-dd HH:mm}.")
                      + vuDeuxFois,
            Recommendation = Lang.T("Vérifier températures CPU/GPU en charge, dépoussiérer, contrôler les branchements. Si récurrent, tester avec une autre alimentation. ", "Check CPU/GPU temperatures under load, clear the dust, check the connections. If it recurs, test with another power supply. ")
                           + Lang.T("La surveillance temps réel (mode 2) enregistrera les températures juste avant la prochaine coupure.", "Real-time monitoring (mode 2) will record the temperatures right before the next power loss.")
        });
    }

    /// <summary>
    /// Composants de Windows. Ils ne figurent JAMAIS dans la liste des programmes
    /// installés — il n'y a rien à désinstaller. En conclure « ce logiciel n'est plus
    /// installé, problème sans objet » revient à écarter une panne réelle au motif
    /// qu'on n'a pas trouvé son entrée dans le Panneau de configuration.
    /// </summary>
    private static readonly HashSet<string> BinairesSysteme = new(StringComparer.OrdinalIgnoreCase)
    {
        "dwm.exe", "explorer.exe", "csrss.exe", "svchost.exe", "lsass.exe", "winlogon.exe",
        "services.exe", "smss.exe", "wininit.exe", "conhost.exe", "dllhost.exe", "sihost.exe",
        "taskhostw.exe", "ctfmon.exe", "audiodg.exe", "spoolsv.exe", "fontdrvhost.exe",
        "RuntimeBroker.exe", "SearchHost.exe", "SearchIndexer.exe", "ShellExperienceHost.exe",
        "StartMenuExperienceHost.exe", "TextInputHost.exe", "WmiPrvSE.exe", "MsMpEng.exe",
    };

    /// <summary>
    /// Composants de Windows qui dépendent directement de la carte graphique. Quand le
    /// gestionnaire de fenêtres meurt à répétition, ce n'est pas « une application
    /// instable » : c'est l'affichage qui s'effondre sous lui. Le ranger dans les
    /// problèmes logiciels, c'est écarter la meilleure corroboration d'une panne
    /// graphique au moment précis où on en cherche une.
    /// </summary>
    private static readonly HashSet<string> BinairesGraphiques = new(StringComparer.OrdinalIgnoreCase)
    {
        "dwm.exe", "ShellExperienceHost.exe",
    };

    /// <summary>Modules dont la présence dans un plantage désigne la chaîne graphique.</summary>
    private static readonly string[] ModulesGraphiques =
    {
        "dwmcore.dll", "dxgkrnl", "dxgi.dll", "d3d9.dll", "d3d10", "d3d11", "d3d12",
        "nvlddmkm", "nvwgf2um", "igdumd", "igd10", "atidx", "amdxc", "amdvlk", "opengl32.dll", "vulkan-1.dll",
    };

    private static bool EstGraphique(string exe, IEnumerable<string?> modules) =>
        BinairesGraphiques.Contains(exe)
        || modules.Any(m => m is not null && ModulesGraphiques.Any(g => m.Contains(g, StringComparison.OrdinalIgnoreCase)));

    /// <summary>
    /// POINT 113. Un plantage d'application .NET laisse DEUX événements : « .NET
    /// Runtime » 1026 (l'exception non gérée), puis « Application Error » 1000 (le
    /// processus qui tombe), à quelques secondes d'intervalle. Constaté le 21/10/2026
    /// sur un poste du parc : « MicrosoftSearchInBing.exe (33 crashs) » et
    /// « (inconnue) (33 crashs) » — le même plantage, compté deux fois.
    ///
    /// Un 1026 est écarté quand un 1000 de la même application (ou, si son nom n'a pas
    /// pu être lu, un 1000 quelconque) est enregistré dans les deux minutes. Un 1026
    /// SEUL reste compté : c'est alors la seule trace du plantage.
    /// </summary>
    internal static List<WinEvent> SansDoublonsDotNet(List<WinEvent> crashes)
    {
        static bool EstDotNet(WinEvent e) => e.EventId == 1026
            && string.Equals(e.Provider, ".NET Runtime", StringComparison.OrdinalIgnoreCase);

        var erreursApplication = crashes.Where(e => e.EventId == 1000
            && string.Equals(e.Provider, "Application Error", StringComparison.OrdinalIgnoreCase)).ToList();

        return crashes.Where(e =>
        {
            if (!EstDotNet(e)) return true;
            var app = e.Extracted.GetValueOrDefault("App");
            return !erreursApplication.Any(m =>
                Math.Abs((m.TimeLocal - e.TimeLocal).TotalMinutes) <= 2
                && (string.IsNullOrEmpty(app)
                    || string.Equals(m.Extracted.GetValueOrDefault("App"), app, StringComparison.OrdinalIgnoreCase)));
        }).ToList();
    }

    private static void AnalyzeAppCrashes(DiagnosticReport r)
    {
        var crashes = SansDoublonsDotNet(r.Events.Where(e => e.Category == EventCategory.AppCrash).ToList());
        if (crashes.Count == 0) return;

        // « (inconnue) » passait tel quel dans le rapport anglais.
        var inconnue = Lang.T("(inconnue)", "(unknown)");
        var topApps = crashes.GroupBy(e => e.Extracted.GetValueOrDefault("App", inconnue))
            .OrderByDescending(g => g.Count()).Take(5).ToList();

        foreach (var g in topApps.Where(g => g.Count() >= 3))
        {
            var modules = g.Select(e => e.Extracted.GetValueOrDefault("Module"))
                           .Where(m => !string.IsNullOrWhiteSpace(m)).Distinct().Take(3).ToList();

            // « Ce problème existe-t-il encore ? » — on vérifie l'état ACTUEL du
            // logiciel au lieu de laisser l'utilisateur devant un crash périmé.
            var lastCrash = g.Max(e => e.TimeLocal);
            var (statusText, statusReco, stillActive) = CheckAppStatus(r, g.Key, lastCrash,
                g.OrderByDescending(e => e.TimeLocal).First().Extracted.GetValueOrDefault("AppVersion"));

            // Un composant graphique de Windows qui tombe en série n'est pas un problème
            // logiciel : c'est la panne d'affichage, vue depuis l'autre bout. On le range
            // donc avec le matériel graphique, et on le relie à la conclusion existante
            // au lieu d'en faire une ligne isolée que le lecteur écarte.
            var graphique = EstGraphique(g.Key, modules);
            var conclusionGpu = r.Findings.FirstOrDefault(f => f.Category == FaultCategory.GpuDriver);

            var titre = stillActive
                ? Lang.T($"Application instable : {g.Key} ({g.Count()} crashs)", $"Unstable application: {g.Key} ({g.Count()} crashes)")
                : Lang.T($"Application anciennement instable : {g.Key} ({g.Count()} crashs) — {statusText}", $"Formerly unstable application: {g.Key} ({g.Count()} crashes) — {statusText}");
            var complement = "";
            var reco = statusReco;

            if (graphique)
            {
                titre = Lang.T($"Composant graphique de Windows en échec : {g.Key} ({g.Count()} crashs)", $"Windows graphics component failing: {g.Key} ({g.Count()} crashes)");
                complement = conclusionGpu is not null
                    ? Lang.T($" Ces plantages ne sont pas un problème logiciel distinct : ils CORROBORENT la conclusion graphique ci-dessus (« {conclusionGpu.Title} »). {g.Key} s'appuie directement sur la carte, et tombe quand elle cesse de répondre.",
                             $" These crashes are not a separate software problem: they CORROBORATE the graphics conclusion above (“{conclusionGpu.Title}”). {g.Key} relies directly on the card, and goes down when it stops responding.")
                    : Lang.T($" {g.Key} s'appuie directement sur la carte graphique : des plantages répétés de ce composant désignent le pilote ou la carte, pas un logiciel à réinstaller. Aucune autre trace graphique n'a été relevée dans ce rapport — c'est donc le seul indice, et il mérite une vérification du pilote et de la carte.",
                             $" {g.Key} relies directly on the graphics card: repeated crashes of this component point at the driver or the card, not at some application to reinstall. No other graphics evidence was found in this report — so this is the only clue, and it warrants checking the driver and the card.");
                reco = conclusionGpu is not null
                    ? Lang.T("Traiter la conclusion graphique : c'est elle qui porte la panne. Rien à faire sur ce composant lui-même.", "Deal with the graphics conclusion: that is where the fault lies. Nothing to do on this component itself.")
                    : Lang.T("Vérifier le pilote graphique et l'état de la carte avant toute autre piste.", "Check the display driver and the state of the card before any other lead.");
            }

            r.Findings.Add(new Finding
            {
                Severity = graphique ? Severity.Warning : (stillActive ? Severity.Warning : Severity.Info),
                Confidence = Confidence.High,
                // POINT 107. Constaté le 19/10/2026 sur un poste du parc : 10 plantages de
                // veyon-server.exe (module windows-platform.dll, celui de Veyon), et la
                // boîte à outils, tirée de la catégorie Logiciel, proposait sfc et DISM
                // — la réparation de Windows pour un logiciel d'un autre éditeur. Seul
                // un composant de Windows qui plante justifie la catégorie Logiciel.
                Category = graphique ? FaultCategory.GpuDriver
                         : BinairesSysteme.Contains(g.Key) ? FaultCategory.Software
                         : FaultCategory.None,
                Title = titre,
                Details = Lang.T($"{g.Count()} plantages sur la période, dernier le {lastCrash:dd/MM/yyyy}", $"{g.Count()} crashes over the period, the last on {lastCrash:yyyy-MM-dd}")
                          + (modules.Count > 0 ? Lang.T($", module(s) fautif(s) : {string.Join(", ", modules!)}", $", faulting module(s): {string.Join(", ", modules!)}") : "")
                          + Lang.T($". État actuel : {statusText}", $". Current state: {statusText}")
                          + complement
                          // POINT 15, lot 1c : le lien entre un logiciel resté ancien et
                          // ses plantages. Pas pour un composant de Windows ni graphique :
                          // winget ne les met pas à jour.
                          + (!graphique && !BinairesSysteme.Contains(g.Key)
                             && MisesAJourLogiciels.MiseAJourPour(r.Winget, g.Key) is { } maj
                                 ? MisesAJourLogiciels.PhraseSurLaCarte(maj) : ""),
                Recommendation = reco,
            });
        }

        // Module fautif commun à plusieurs applications = cause transversale.
        var crossModule = crashes
            .Where(e => e.Extracted.ContainsKey("Module"))
            .GroupBy(e => e.Extracted["Module"], StringComparer.OrdinalIgnoreCase)
            .Where(g => g.Select(e => e.Extracted.GetValueOrDefault("App", "")).Distinct().Count() >= 3)
            .OrderByDescending(g => g.Count())
            .FirstOrDefault();

        if (crossModule is not null && !crossModule.Key.Equals("unknown", StringComparison.OrdinalIgnoreCase))
        {
            r.Findings.Add(new Finding
            {
                Severity = Severity.Warning,
                Confidence = Confidence.Medium,
                Category = FaultCategory.Software,
                Title = Lang.T($"Module fautif commun à plusieurs applications : {crossModule.Key}", $"Faulting module shared by several applications: {crossModule.Key}"),
                Details = Lang.T($"Ce module apparaît dans les crashs de {crossModule.Select(e => e.Extracted.GetValueOrDefault("App", "")).Distinct().Count()} applications différentes — la cause est probablement ce composant, pas les applications.", $"This module appears in the crashes of {crossModule.Select(e => e.Extracted.GetValueOrDefault("App", "")).Distinct().Count()} different applications — the cause is probably this component, not the applications."),
                Recommendation = Lang.T("Identifier à quoi appartient ce module (pilote, runtime, antivirus, overlay) et le mettre à jour ou le désinstaller.", "Identify what this module belongs to (driver, runtime, antivirus, overlay) and update or uninstall it.")
            });
        }
    }

    /// <summary>
    /// Point 143. Même premier numéro exigé : certains logiciels numérotent leur programme et
    /// leur produit chacun à leur façon, et « 1.0 » contre « 25.3 » ne prouve rien.
    /// </summary>
    internal static bool PlantageDUneVersionPlusAncienne(string? plantage, string? installee)
    {
        static Version? Lire(string? v) => Version.TryParse(v?.Trim(), out var x)
            ? new Version(x.Major, x.Minor, Math.Max(x.Build, 0), Math.Max(x.Revision, 0)) : null;
        return Lire(plantage) is { } p && Lire(installee) is { } i && p.Major == i.Major && p < i;
    }

    /// <summary>
    /// Un crash daté ne dit pas si le problème est toujours là. On confronte le
    /// nom de l'exécutable fautif aux logiciels réellement installés :
    /// désinstallé depuis ? mis à jour depuis le crash ? toujours identique ?
    /// </summary>
    private static (string Status, string Recommendation, bool StillActive) CheckAppStatus(
        DiagnosticReport r, string exeName, DateTime lastCrash, string? versionDuPlantage)
    {
        if (r.System.InstalledApps.Count == 0)
            return (Lang.T("non vérifié (inventaire des logiciels indisponible)", "not checked (software inventory unavailable)"),
                    Lang.T("Réinstaller ou mettre à jour l'application.", "Reinstall or update the application."), true);

        // Un composant de Windows n'a pas d'entrée de désinstallation : son absence de
        // l'inventaire ne prouve rien et ne doit surtout pas clore le dossier.
        if (BinairesSysteme.Contains(exeName))
        {
            return (Lang.T("composant de Windows — il n'a pas d'entrée de désinstallation, son absence de la liste des programmes ne veut rien dire", "a Windows component — it has no uninstall entry, so its absence from the program list means nothing"),
                    Lang.T("Ne pas chercher à le réinstaller : traiter ce qui le fait tomber. Un composant de Windows qui plante à répétition est le symptôme d'un pilote, d'un matériel ou d'une corruption système, jamais la cause.", "Do not try to reinstall it: deal with whatever is bringing it down. A Windows component crashing repeatedly is the symptom of a driver, a piece of hardware or system corruption — never the cause."),
                    true);
        }

        var app = Collectors.InstalledSoftwareCollector.FindByExecutable(r.System.InstalledApps, exeName);
        if (app is null)
        {
            // ON N'AFFIRME PAS UNE DÉSINSTALLATION QU'ON N'A PAS CONSTATÉE.
            // La liste des programmes installés se lit dans la base de registre : les
            // composants livrés avec Windows, les applications du Microsoft Store et les
            // logiciels portables n'y figurent pas, et n'y ont jamais figuré. Écrire
            // « problème probablement sans objet » sur cette seule base, c'est clore un
            // dossier sur une absence de preuve.
            return (Lang.T("aucun programme installé ne porte ce nom — ce qui ne prouve pas une désinstallation : les composants de Windows, les applications du Microsoft Store et les logiciels portables n'ont pas d'entrée de désinstallation", "no installed program carries this name — which does not prove an uninstall: Windows components, Microsoft Store applications and portable software have no uninstall entry"),
                    Lang.T("Vérifier d'abord si le logiciel est encore là, sous une autre forme : application du Microsoft Store, version portable, ou composant livré avec Windows. S'il a bien été désinstallé, il n'y a rien à faire. S'il est toujours présent, les plantages le sont probablement aussi.", "First check whether the software is still there in another form: a Microsoft Store application, a portable version, or a component shipped with Windows. If it really was uninstalled, there is nothing to do. If it is still present, the crashes probably are too."),
                    false);
        }

        var version = string.IsNullOrEmpty(app.Version) ? "" : $" v{app.Version}";
        if (app.InstallDate is { } installed && installed.Date > lastCrash.Date)
        {
            return (Lang.T($"toujours installé ({app.Name}{version}), mais RÉINSTALLÉ ou MIS À JOUR le {installed:dd/MM/yyyy}, après le dernier crash — le problème est peut-être déjà corrigé", $"still installed ({app.Name}{version}), but REINSTALLED or UPDATED on {installed:yyyy-MM-dd}, after the last crash — the problem may already be fixed"),
                    Lang.T("Surveiller : si aucun nouveau crash n'apparaît au prochain scan, l'affaire est close.", "Keep watching: if no new crash appears at the next scan, the case is closed."),
                    false);
        }

        // POINT 143. Constaté le 26/12/2026 : huit plantages de Veyon 4.11.5, la 4.11.7 est
        // installée, et le rapport écrivait « problème toujours d'actualité ». La date
        // d'installation manquait ; la version, elle, est dans l'événement de Windows.
        // L'AVERTISSEMENT RESTE : un programme peut garder un ancien numéro après une mise à
        // jour, et rassurer à tort serait pire.
        if (PlantageDUneVersionPlusAncienne(versionDuPlantage, app.Version))
        {
            return (Lang.T($"toujours installé ({app.Name}{version}), mais les plantages enregistrés viennent de la version {versionDuPlantage}, plus ancienne : aucun ne montre que la version installée plante aussi",
                           $"still installed ({app.Name}{version}), but the recorded crashes come from version {versionDuPlantage}, which is older: none of them shows that the installed version crashes too"),
                    Lang.T("Surveiller. Si un nouveau plantage apparaît avec la version installée, réinstaller proprement le logiciel ou signaler le problème à son éditeur.",
                           "Keep watching. If a new crash appears with the installed version, reinstall the software cleanly or report the problem to its vendor."),
                    true);
        }

        return (Lang.T($"toujours installé ({app.Name}{version}", $"still installed ({app.Name}{version}")
                + (app.InstallDate is { } d ? Lang.T($", installé le {d:dd/MM/yyyy}", $", installed on {d:yyyy-MM-dd}") : "") + Lang.T(") — problème toujours d'actualité", ") — problem still current"),
                Lang.T($"Mettre à jour {app.Name} vers sa dernière version, ou le réinstaller proprement. ", $"Update {app.Name} to its latest version, or reinstall it cleanly. ")
                + Lang.T("Si le module fautif est une DLL système ou de pilote (graphique, antivirus), traiter ce composant en priorité.", "If the faulting module is a system or driver DLL (display, antivirus), deal with that component first."),
                true);
    }

    /// <summary>
    /// Arrêts inattendus (EventLog 6008) restés SANS explication : ni écran bleu, ni
    /// coupure franche déjà signalée. Ils étaient collectés, affichés dans le tableau
    /// des événements… et n'alimentaient aucune conclusion. Le 14/09/2026, le rapport
    /// de POSTE-ELEVE-01 a donc rassuré sur une machine qui plantait toutes les
    /// semaines depuis quatre mois. C'est le pire mode de défaillance de cet outil :
    /// se tromper est réparable, rassurer à tort ne l'est pas.
    ///
    /// POINT 114. Le code n'écartait que les arrêts proches d'un écran bleu, pas ceux
    /// qu'une coupure franche explique déjà — ce que cette description annonçait
    /// pourtant. Constaté le 21/10/2026 sur deux postes : « 3 coupure(s) brutale(s) »
    /// et « 3 arrêt(s) inattendu(s) », mêmes dates, en deux cartes.
    /// </summary>
    private static List<WinEvent> ArretsInexpliques(DiagnosticReport r)
    {
        var coupures = CoupuresFranches(r);
        return r.Events.Where(e => e.Category == EventCategory.UnexpectedShutdown
                                   && !r.Bsods.Any(b => Math.Abs((b.TimeLocal - e.TimeLocal).TotalMinutes) <= 15)
                                   && !ExpliqueParUneCoupure(e, coupures))
                       .OrderBy(e => e.TimeLocal)
                       .ToList();
    }

    /// <summary>
    /// POINT 125, lot B (go de l'auteur le 12/11/2026) — la plus récente période d'au
    /// moins <see cref="ArretsEtDemarrages.PeriodeLongue"/> sans démarrage : comment la
    /// session d'avant s'était terminée, ce que Windows a enregistré dans les 24 heures
    /// avant, comment le poste a repris. Une INFORMATION : un poste éteint pendant des
    /// vacances n'est pas en panne — mais si celui-ci ne se rallumait plus, c'est la
    /// dernière chose que Windows a pu en dire. Mesuré le 12/11/2026 sur un poste du parc
    /// resté 21 jours et demi sans démarrer après un arrêt programmé propre.
    /// </summary>
    internal static void AnalyzeLonguesPeriodesEteintes(DiagnosticReport r)
    {
        var p = ArretsEtDemarrages.Periodes(r.ArretsEtDemarrages)
            .Where(x => x.Duree >= ArretsEtDemarrages.PeriodeLongue)
            .OrderByDescending(x => x.Fin)
            .FirstOrDefault();
        if (p is not { Debut: { } debut, Duree: { } duree }) return;

        var avant = r.Events
            .Where(e => e.TimeLocal <= debut && debut - e.TimeLocal <= TimeSpan.FromHours(24)
                        && e.Category != EventCategory.ServiceFailure)
            .GroupBy(e => e.Category)
            .OrderByDescending(g => g.Count())
            .Select(g => $"{Report.HtmlReportGenerator.CategoryEventLabel(g.Key)} ({g.Count()})")
            .ToList();
        var veille = avant.Count == 0
            ? Lang.T(" Dans les 24 heures avant cet arrêt, Windows n'a enregistré ni erreur matérielle, ni plantage, ni arrêt brutal, ni mise à jour.",
                     " In the 24 hours before this stop, Windows recorded no hardware error, no crash, no abrupt stop and no update.")
            : Lang.T($" Dans les 24 heures avant cet arrêt, Windows a enregistré : {string.Join(", ", avant)} — voir l'historique des événements.",
                     $" In the 24 hours before this stop, Windows recorded: {string.Join(", ", avant)} — see the event history.");

        r.Findings.Add(new Finding
        {
            Severity = Severity.Info,
            Confidence = Confidence.High,
            Category = FaultCategory.None,
            Code = "arrets.longue-periode",
            Title = Lang.T(
                $"Poste resté éteint {ArretsEtDemarrages.Duree(duree)} (du {debut:dd/MM à HH:mm} au {p.Fin:dd/MM à HH:mm})",
                $"Computer stayed off for {ArretsEtDemarrages.Duree(duree)} (from {debut:MM-dd HH:mm} to {p.Fin:MM-dd HH:mm})"),
            Details = Lang.T($"La session d'avant s'est terminée par : {ArretsEtDemarrages.FinLisible(p)}.",
                             $"The previous session ended with: {ArretsEtDemarrages.FinLisible(p)}.")
                      + veille
                      + Lang.T($" Redémarrage : {ArretsEtDemarrages.RepriseLisible(p)}.",
                               $" Restart: {ArretsEtDemarrages.RepriseLisible(p)}.")
                      + Lang.T(" Si le poste devait fonctionner pendant cette période et ne s'allumait pas, la panne s'est produite pendant qu'il était éteint : Windows n'a rien pu en écrire, et ce qui précède est la dernière chose qu'il a enregistrée.",
                               " If the computer was meant to run during this period and would not power on, the failure happened while it was off: Windows could record nothing of it, and the above is the last thing it recorded."),
            Recommendation = Lang.T(
                "Si cette période correspond à des vacances ou à un poste rangé, rien à faire. Si le poste ne se rallumait pas : la cause est à chercher avant Windows — alimentation, carte mère, micrologiciel (BIOS) — et à comparer avec des postes du même modèle ; un poste encore sous garantie se signale à son fabricant avec ce rapport.",
                "If this period matches holidays or a computer put away, nothing to do. If the computer would not power on: look for the cause before Windows — power supply, motherboard, firmware (BIOS) — and compare with computers of the same model; a computer still under warranty is reported to its maker with this report."),
        });
    }

    private static void AnalyzeArretsInattendus(DiagnosticReport r)
    {
        var arrets = ArretsInexpliques(r);
        if (arrets.Count == 0) return;

        var dates = string.Join(", ", arrets.TakeLast(5).Select(e => Lang.T($"{e.TimeLocal:dd/MM à HH:mm}", $"{e.TimeLocal:yyyy-MM-dd HH:mm}")));

        r.Findings.Add(new Finding
        {
            Severity = Severity.Warning,
            Confidence = Confidence.High,
            Category = FaultCategory.Power,
            Title = Lang.T($"{arrets.Count} arrêt(s) inattendu(s) sans écran bleu associé", $"{arrets.Count} unexpected shutdown(s) with no matching blue screen"),
            Details = Lang.T(
                $"Windows a constaté au démarrage que l'arrêt précédent n'avait pas été propre (événement 6008), {arrets.Count} fois sur la période, sans qu'aucun écran bleu ne soit enregistré au même moment. Derniers cas : {dates}.",
                $"At start-up Windows found that the previous shutdown had not been clean (event 6008), {arrets.Count} time(s) over the period, with no blue screen recorded at the same moment. Most recent: {dates}.")
                + Lang.T(" Un arrêt de ce type n'est jamais normal : soit la machine a perdu son alimentation, soit quelqu'un a maintenu le bouton, soit elle s'est figée au point de ne plus rien pouvoir écrire.",
                         " A shutdown of this kind is never normal: either the machine lost power, or someone held the button down, or it froze so hard it could no longer write anything."),
            Recommendation = Lang.T(
                "Commencer par établir si ces arrêts sont subis ou provoqués : demander aux utilisateurs du poste. Si personne ne force l'extinction, vérifier l'alimentation et les températures, puis s'assurer que les vidages de plantage sont bien activés — sans eux, ces arrêts resteront sans explication à chaque analyse.",
                "Start by establishing whether these shutdowns are suffered or caused: ask the people who use the machine. If nobody forces the power off, check the power supply and the temperatures, then make sure crash dumps are enabled — without them these shutdowns will stay unexplained at every analysis.")
        });
    }

    /// <summary>
    /// Échecs de services répétés.
    ///
    /// Constaté le 18/09/2026 sur le poste de l'auteur : « Échecs de services Windows
    /// répétés (29) », suivi de « Consulter le détail dans la section Événements pour
    /// identifier le(s) service(s) concerné(s) ». Le logiciel avait les 29 événements
    /// sous la main, chacun portant le nom du service dans ses données. Il renvoyait
    /// au lecteur un travail qu'il pouvait faire lui-même — le reproche exact du thème
    /// de la 1.6.0.
    ///
    /// Le nom relevé est le nom D'AFFICHAGE, celui de services.msc. C'est pourquoi la
    /// recommandation renvoie à services.msc et jamais à sc.exe, qui attend le nom
    /// court et échouerait sur celui-là.
    /// </summary>
    /// <summary>Identifiants du Gestionnaire de contrôle des services : le service n'a pas pu démarrer.</summary>
    private static readonly int[] IdsDemarrageEchoue = { 7000, 7001 };

    /// <summary>Identifiants : le service tournait et s'est terminé de lui-même.</summary>
    private static readonly int[] IdsArretInattendu = { 7031, 7034 };

    /// <summary>
    /// Ce qui est arrivé au service, en toutes lettres.
    ///
    /// La distinction se lit sur l'IDENTIFIANT de l'événement, jamais sur sa phrase :
    /// le message est traduit par Windows, les identifiants non. Et elle compte, parce
    /// que les deux ne se regardent pas au même endroit — un service qui ne démarre pas
    /// renvoie à son inscription et à son fichier, un service qui meurt renvoie à son
    /// propre journal.
    /// </summary>
    private static string NatureDeLEchec(IEnumerable<WinEvent> evenements)
    {
        bool demarrage = evenements.Any(e => IdsDemarrageEchoue.Contains(e.EventId));
        bool arret = evenements.Any(e => IdsArretInattendu.Contains(e.EventId));

        if (demarrage && arret) return Lang.T("n'a pas démarré, et s'est aussi terminé de manière inattendue", "failed to start, and also terminated unexpectedly");
        if (demarrage) return Lang.T("n'a pas pu démarrer", "failed to start");
        if (arret) return Lang.T("s'est terminé de manière inattendue", "terminated unexpectedly");
        return Lang.T("en échec", "failing");
    }

    /// <summary>
    /// POINT 144. Un pilote en démarrage À LA DEMANDE dont le fichier manque est banal, et
    /// n'est pas signalé pour lui-même. Il compte dès que Windows a noté son échec : il rejoint
    /// alors les inscriptions sans programme.
    /// </summary>
    internal static void RetenirLesPilotesALaDemandeEnEchec(DiagnosticReport r)
    {
        var enEchec = r.Events.Where(e => e.Category == EventCategory.ServiceFailure)
            .Select(e => e.Extracted.GetValueOrDefault("Service", ""))
            .Where(n => n.Length > 0).ToHashSet(StringComparer.OrdinalIgnoreCase);
        foreach (var p in r.System.PilotesALaDemandeSansFichier)
            if ((enEchec.Contains(p.Nom) || enEchec.Contains(p.NomAffiche)) && !ProgrammeDisparu(r, p.Nom))
                r.System.ServicesOrphelins.Add(p);
    }

    /// <summary>
    /// Le programme de ce service (ou pilote) est-il mesuré comme disparu ? Le nom
    /// relevé dans l'événement peut être le nom court ou le nom d'affichage : on
    /// compare aux deux. Ne conclut que sur une MESURE (ServiceCollector,
    /// DriverCollector) — jamais sur le texte de l'événement.
    /// </summary>
    internal static bool ProgrammeDisparu(DiagnosticReport r, string nom) =>
        r.System.ServicesOrphelins.Any(o => nom.Equals(o.Nom, StringComparison.OrdinalIgnoreCase)
                                         || nom.Equals(o.NomAffiche, StringComparison.OrdinalIgnoreCase))
        || r.System.Drivers.Any(d => d.FichierPresent == false
                                  && (nom.Equals(d.Name, StringComparison.OrdinalIgnoreCase)
                                      || nom.Equals(d.DisplayName, StringComparison.OrdinalIgnoreCase)));

    /// <summary>
    /// POINT 109 — ce service a-t-il « planté » au moment même où Windows s'arrêtait ?
    /// Seuls les arrêts inattendus (7031, 7034) sont concernés : un service qui ne
    /// DÉMARRE pas (7000) n'a rien à voir avec un arrêt. Fenêtre : de 1 seconde après
    /// à 10 secondes avant le 6006 — mesuré : même seconde dans les 9 cas relevés.
    /// </summary>
    internal static bool CoupePendantUnArret(DiagnosticReport r, WinEvent e) =>
        IdsArretInattendu.Contains(e.EventId)
        && r.ArretsDeWindows.Any(a => (a - e.TimeLocal).TotalSeconds is >= -1.0 and <= 10.0);

    private static void AnalyzeServiceFailures(DiagnosticReport r)
    {
        var tous = r.Events.Where(e => e.Category == EventCategory.ServiceFailure).ToList();
        // Un service coupé pendant l'arrêt de Windows n'a pas échoué : il ne compte pas.
        var coupes = tous.Where(e => CoupePendantUnArret(r, e)).ToList();
        var fails = tous.Except(coupes).ToList();
        if (fails.Count < 5) return;

        var parService = fails
            .GroupBy(e => e.Extracted.GetValueOrDefault("Service", "").Trim())
            .Where(g => g.Key.Length > 0)
            .OrderByDescending(g => g.Count())
            .ThenBy(g => g.Key, StringComparer.OrdinalIgnoreCase)
            .ToList();

        string details, reco;

        // CONSTATÉ LE 19/10/2026 sur un poste du parc : 27 échecs, tous de GLPI Agent,
        // un service TIERS. La carte disait bien « c'est lui qu'il faut traiter », puis
        // la boîte à outils, tirée de la catégorie Logiciel, renvoyait vers sfc et DISM
        // — la réparation de Windows pour la panne d'un autre éditeur. Seule la
        // dispersion sur plusieurs services désigne le système : c'est le seul cas où la
        // catégorie Logiciel, et donc sfc et DISM, est juste. Sinon, aucune catégorie.
        var categorie = FaultCategory.None;

        if (parService.Count == 0)
        {
            // Aucun nom lisible : on le DIT, au lieu de laisser croire qu'on n'a pas cherché.
            details = Lang.T("Des services n'ont pas démarré ou se sont arrêtés de façon inattendue de manière répétée. Aucun de ces événements ne porte de nom de service exploitable.",
                             "Services failed to start or stopped unexpectedly, repeatedly. None of these events carries a usable service name.");
            reco = Lang.T("Ouvrir l'Observateur d'événements, journal Système, et filtrer sur la source « Service Control Manager » pour retrouver les services concernés.",
                          "Open Event Viewer, System log, and filter on the “Service Control Manager” source to find which services are involved.");
        }
        else
        {
            var nommes = string.Join(", ", parService.Take(4).Select(g =>
                Lang.T($"{g.Key} ({g.Count()}× — {NatureDeLEchec(g)}, dernier le {Lang.ShortDateMinute(g.Max(e => e.TimeLocal))})",
                       $"{g.Key} ({g.Count()}× — {NatureDeLEchec(g)}, last on {Lang.ShortDateMinute(g.Max(e => e.TimeLocal))})")));

            var reste = parService.Count > 4
                ? Lang.T($" et {parService.Count - 4} autre(s) service(s)", $" and {parService.Count - 4} more service(s)")
                : "";

            details = Lang.T($"Services concernés, du plus touché au moins touché : {nommes}{reste}.",
                             $"Services involved, from the most affected to the least: {nommes}{reste}.");

            if (coupes.Count > 0)
                details += Lang.T(
                    $" {coupes.Count} autre(s) arrêt(s) ne sont pas comptés : ils sont survenus au moment où Windows s'arrêtait ou redémarrait — le service a été coupé, il n'a pas planté.",
                    $" {coupes.Count} other stop(s) are not counted: they happened as Windows was shutting down or restarting — the service was cut off, it did not crash.");

            // COMBIEN DE SERVICES FAUT-IL POUR EXPLIQUER L'ESSENTIEL DES ÉCHECS ?
            //
            // Première version : « un service qui pèse la moitié à lui seul domine ».
            // Constaté faux le 18/09/2026 sur le poste de l'auteur — GLPI Agent 14 fois,
            // TmWSCSvc 14 fois, un troisième service 1 fois. Aucun n'atteignait la
            // moitié, le rapport concluait « aucun ne domine, ce qui désigne plutôt le
            // système », et renvoyait vers sfc et DISM. Or deux services nommés
            // couvraient 28 échecs sur 29 : ce n'est pas une dispersion, et Windows n'y
            // est pour rien.
            //
            // Ce qui compte n'est donc pas le poids du premier, mais le NOMBRE de
            // services qu'il faut réunir pour couvrir les quatre cinquièmes. Un ou deux :
            // on les nomme, ce sont eux qu'on traite. Trois ou plus : la dispersion est
            // réelle, et c'est le système qu'il faut regarder.
            //
            // POINT 104 (validé le 19/10/2026). Un service dont le programme a DISPARU a
            // une cause établie : il ne désigne pas le système et ne doit pas compter
            // dans la dispersion. Constaté le 19/10/2026 sur un poste du parc : 31, 31,
            // 30 et 1 échecs, dont un service sans programme ; la règle concluait
            // « aucun ne domine, ce qui désigne plutôt le système » et proposait sfc et
            // DISM. On met donc ces services à part AVANT de compter.
            var expliques = parService.Where(g => ProgrammeDisparu(r, g.Key)).ToList();
            var aCompter = parService.Where(g => !ProgrammeDisparu(r, g.Key)).ToList();
            int aCompterTotal = aCompter.Sum(g => g.Count());

            int cumul = 0, noyau = 0;
            foreach (var g in aCompter)
            {
                cumul += g.Count();
                noyau++;
                if (cumul * 5 >= aCompterTotal * 4) break;
            }
            // Constaté le 19/10/2026 au soir sur le poste de l'auteur : 9 échecs, dont 8
            // d'un service sans programme mis à part ; restait UN échec d'un autre
            // service, et la carte concluait « c'est lui qu'il faut traiter en
            // premier ». Ce qui reste après la mise à part doit lui-même atteindre le
            // seuil de la carte (5) pour désigner un coupable ; en dessous, on le dit.
            bool resteIsole = expliques.Count > 0 && aCompterTotal is > 0 and < 5;
            if (resteIsole) noyau = 0;
            bool concentre = noyau <= 2;
            var coupables = aCompter.Take(noyau).ToList();
            var nomsCoupables = string.Join(Lang.T(" et ", " and "), coupables.Select(g => g.Key));

            if (expliques.Count > 0)
            {
                var nomsExpliques = string.Join(", ", expliques.Select(g => g.Key));
                int nbExpliques = expliques.Sum(g => g.Count());
                details += Lang.T(
                    $" {nbExpliques} de ces échecs viennent d'une inscription dont le programme n'existe plus ({nomsExpliques}) : leur cause est établie, ils sont mis à part dans ce qui suit.",
                    $" {nbExpliques} of these failures come from an entry whose program no longer exists ({nomsExpliques}): their cause is established, so they are set aside in what follows.");
            }

            // « des 23 échecs » quand rien n'est mis à part ; « des 62 autres échecs »
            // sinon — le lecteur doit pouvoir refaire le compte.
            var surQuoi = expliques.Count > 0 ? Lang.T($"{aCompterTotal} autres", $"{aCompterTotal} other") : $"{aCompterTotal}";

            details += resteIsole
                ? Lang.T($" Les {aCompterTotal} autre(s) échec(s) sont trop peu nombreux pour désigner un coupable : rien ne désigne le système, ni un autre service.",
                         $" The {aCompterTotal} other failure(s) are too few to point at a culprit: nothing points at the system, nor at another service.")
                : noyau == 0
                ? Lang.T(" Tous ces échecs ont donc une cause établie : rien ne désigne le système.",
                         " All of these failures therefore have an established cause: nothing points at the system.")
                : !concentre
                ? Lang.T($" Les échecs se répartissent sur {aCompter.Count} services différents — aucun ne domine, ce qui désigne plutôt le système que l'un d'eux.",
                         $" The failures are spread over {aCompter.Count} different services — none dominates, which points at the system rather than at any one of them.")
                : noyau == 1
                    ? Lang.T($" {coupables[0].Key} concentre {cumul} des {surQuoi} échecs : c'est lui qu'il faut traiter en premier.",
                             $" {coupables[0].Key} accounts for {cumul} of the {surQuoi} failures: that is the one to deal with first.")
                    : Lang.T($" Deux services concentrent {cumul} des {surQuoi} échecs — {nomsCoupables} : ce sont eux qu'il faut traiter, pas le système.",
                             $" Two services account for {cumul} of the {surQuoi} failures — {nomsCoupables}: those are what to deal with, not the system.");

            // UN SERVICE QUI NE DÉMARRE PAS ET UN SERVICE QUI MEURT NE SE REGARDENT PAS
            // AU MÊME ENDROIT. Le premier appelle une vérification que le logiciel ne
            // peut pas faire à la place de l'utilisateur ; on lui dit donc où porter son
            // attention, sans lui promettre une solution qui n'existe pas toujours.
            if (fails.Any(e => IdsDemarrageEchoue.Contains(e.EventId)))
            {
                // POINT 85, LOT 2a. L'existence du fichier, que cette phrase demandait de
                // vérifier, est désormais MESURÉE (ServiceCollector). Constaté le
                // 10/10/2026 sur le poste de l'auteur : la carte demandait de vérifier
                // le programme de TmWSCSvc, alors qu'une autre carte du même rapport
                // établissait qu'il n'existait plus.
                var nonDemarres = parService.Where(g => g.Any(e => IdsDemarrageEchoue.Contains(e.EventId))).Select(g => g.Key).ToList();
                var orphelins = r.System.ServicesOrphelins
                    .Where(o => nonDemarres.Any(n => n.Equals(o.Nom, StringComparison.OrdinalIgnoreCase) || n.Equals(o.NomAffiche, StringComparison.OrdinalIgnoreCase)))
                    .ToList();

                if (orphelins.Count > 0)
                    details += Lang.T(
                        $" Vérifié : le programme de {string.Join(" et ", orphelins.Select(o => o.Nom))} n'existe plus ({string.Join(" ; ", orphelins.Select(o => o.Chemin))}). C'est une inscription dont le fichier manque — le plus souvent le reste d'une désinstallation incomplète —, et Windows retente de la démarrer à chaque déclenchement — voir la conclusion sur les services et pilotes sans programme.",
                        $" Checked: the program of {string.Join(" and ", orphelins.Select(o => o.Nom))} no longer exists ({string.Join("; ", orphelins.Select(o => o.Chemin))}). It is a registration whose file is missing — most often what an incomplete uninstall left behind —, and Windows retries starting it at every trigger — see the conclusion on services and drivers with no program.");
                // POINT 144. « Vérifié » seulement si le fichier a été CHERCHÉ ET TROUVÉ pour
                // chacun. Constaté le 26/12/2026 : dit d'un pilote en démarrage à la demande,
                // que la collecte laissait de côté, alors que Windows le notait « introuvable ».
                else if (nonDemarres.Count > 0 && nonDemarres.All(r.System.ProgrammesTrouves.Contains))
                    details += Lang.T(
                        " Vérifié : le programme des services qui ne démarrent pas existe encore — ce n'est pas une inscription restée derrière une désinstallation.",
                        " Checked: the program of the services that fail to start still exists — this is not a registration left behind by an uninstall.");
                else
                    details += Lang.T(
                        " Un service qui ne parvient pas à DÉMARRER de façon répétée est souvent une inscription restée derrière une désinstallation incomplète : l'entrée existe encore, son exécutable non, et Windows retente à chaque déclenchement. Le point à vérifier est donc l'existence du fichier avant de chercher plus loin.",
                        " A service that repeatedly fails to START is often a registration left behind by an incomplete uninstall: the entry is still there, its executable is not, and Windows retries at every trigger. The thing to check is therefore whether the file still exists, before looking any further.");
            }

            if (!concentre) categorie = FaultCategory.Software;

            reco = noyau == 0
                ? Lang.T("Terminer la désinstallation des logiciels concernés — voir la conclusion sur les services et pilotes sans programme. Windows cessera alors de retenter leur démarrage.",
                         "Finish uninstalling the software concerned — see the conclusion on services and drivers with no program. Windows will then stop retrying to start them.")
                : concentre
                ? Lang.T($"Ouvrir services.msc et y chercher {nomsCoupables} : les propriétés d'un service donnent son compte de démarrage et ses actions de récupération. Un service TIERS qui tombe se met à jour ou se désinstalle ; un service de WINDOWS qui tombe est un symptôme et pas une cause — chercher alors du côté des pilotes et des fichiers système.",
                         $"Open services.msc and look for {nomsCoupables}: a service's properties show its startup account and its recovery actions. A THIRD-PARTY service that keeps failing gets updated or uninstalled; a WINDOWS service that keeps failing is a symptom and not a cause — look at drivers and system files instead.")
                : Lang.T("Des échecs dispersés sur plusieurs services désignent rarement ces services : vérifier d'abord les fichiers système et l'image Windows, puis les mises à jour installées à la même période.",
                         "Failures spread across several services rarely point at those services: check the system files and the Windows image first, then the updates installed over the same period.");
        }

        r.Findings.Add(new Finding
        {
            Severity = Severity.Info,
            Confidence = Confidence.Medium,
            Category = categorie,
            Code = "service_failure",
            Title = Lang.T($"Échecs de services Windows répétés ({fails.Count})", $"Repeated Windows service failures ({fails.Count})"),
            Details = details,
            Recommendation = reco,
        });
    }

    private static void AnalyzeUpdateCorrelation(DiagnosticReport r)
    {
        var updates = r.Events.Where(e => e.Category == EventCategory.WindowsUpdate && e.EventId == 19).ToList();
        if (updates.Count == 0 || r.Bsods.Count == 0) return;

        var correlated = r.Bsods.Where(b => updates.Any(u =>
            b.TimeLocal > u.TimeLocal && b.TimeLocal < u.TimeLocal.AddHours(48))).ToList();

        if (correlated.Count > 0)
        {
            r.Findings.Add(new Finding
            {
                Severity = Severity.Info,
                Confidence = Confidence.Low,
                Category = FaultCategory.WindowsUpdate,
                Title = Lang.T($"{correlated.Count} crash(s) survenus dans les 48 h après une mise à jour Windows", $"{correlated.Count} crash(es) within 48 h of a Windows update"),
                Details = Lang.T("Corrélation temporelle uniquement — ce n'est pas une preuve de causalité, mais un point à vérifier si les crashs ont commencé après une mise à jour précise.", "Timing correlation only — this is not proof of causation, but a point to check if the crashes started after one particular update."),
                Recommendation = Lang.T("Si le début des crashs coïncide avec une mise à jour, envisager sa désinstallation (Paramètres > Windows Update > Historique) ou une mise à jour des pilotes concernés.", "If the start of the crashes coincides with an update, consider uninstalling it (Settings > Windows Update > Update history) or updating the drivers involved.")
            });
        }
    }

    /// <summary>
    /// POINT 53, seconde moitié. Les faits réseau étaient collectés depuis le lot
    /// précédent ; ici on en tire la conclusion que l'auteur avait dû reconstituer à la
    /// main le 14/09/2026 sur POSTE-ELEVE-01 : carte Wi-Fi présente et active, ZÉRO
    /// réseau enregistré, machine du domaine jamais revue depuis sa réinstallation.
    /// « Plus de Wi-Fi » n'était pas une panne de carte : c'était une absence de profil.
    /// </summary>
    private static void AnalyzeReseau(DiagnosticReport r)
    {
        var net = r.System.Network;
        if (net.Adapters.Count == 0) return;

        // Seules les cartes RÉELLES comptent : un adaptateur VPN ou Wi-Fi Direct ferait
        // conclure à une panne de Wi-Fi sur une machine qui n'a pas de radio.
        var sansFil = net.Adapters.Where(a => a.IsWireless && a.IsPhysical).ToList();
        var cableConnecte = net.Adapters.Any(a => !a.IsWireless && a.HasIpV4);
        var aucuneIp = net.Adapters.All(a => !a.HasIpV4);

        // --- 1. carte Wi-Fi présente, aucun réseau enregistré ---------------------
        // Le compteur vaut -1 quand le dossier des profils n'a pas pu être lu : on ne
        // conclut alors RIEN. Confondre « zéro » et « pas regardé » ferait annoncer une
        // panne sur une machine saine, ce qui est pire que de se taire.
        if (sansFil.Count > 0 && net.WifiProfileCount == 0)
        {
            var noms = string.Join(", ", sansFil.Select(a => a.Name));

            var details = Lang.T(
                $"La machine porte une carte Wi-Fi ({noms}), mais AUCUN réseau n'y est enregistré — ni par stratégie de groupe, ni par l'utilisateur. Ce n'est pas une panne de la carte : Windows n'a simplement rien à proposer, donc la liste des réseaux reste vide.",
                $"The machine has a Wi-Fi adapter ({noms}), but NO network is stored on it — neither by group policy nor by the user. This is not an adapter failure: Windows simply has nothing to offer, so the network list stays empty.");

            if (net.PartOfDomain)
                details += Lang.T(
                    $" Le poste appartient au domaine {net.Domain} : ses profils Wi-Fi viennent normalement des stratégies de groupe. Sans réseau, il ne les reçoit pas ; sans elles, il n'a pas de Wi-Fi. C'est une boucle, et seul un câble la casse.",
                    $" The machine belongs to the {net.Domain} domain: its Wi-Fi profiles normally come from group policy. With no network it never receives them; without them it has no Wi-Fi. That is a loop, and only a cable breaks it.");

            details += cableConnecte
                ? Lang.T(" Un câble est actuellement connecté : la correction peut être lancée tout de suite.", " A cable is currently connected: the fix can be applied right now.")
                : Lang.T(" Aucune connexion filaire active en ce moment.", " No wired connection is active at the moment.");

            var reco = net.PartOfDomain
                ? Lang.T(
                    "Brancher un câble Ethernet, puis ouvrir une invite de commandes en administrateur et lancer « gpupdate /force ». Les stratégies de groupe rapportent les profils Wi-Fi, qui réapparaissent aussitôt dans la liste des réseaux. Vérifier ensuite que le poste reste joignable par le domaine.",
                    "Plug in an Ethernet cable, then open an administrator command prompt and run \"gpupdate /force\". Group policy brings the Wi-Fi profiles back, and they reappear in the network list straight away. Then check that the machine stays reachable from the domain.")
                : Lang.T(
                    "Enregistrer le réseau à la main (Paramètres → Réseau et Internet → Wi-Fi → Gérer les réseaux connus) : hors domaine, aucun mécanisme ne le fera à votre place.",
                    "Add the network by hand (Settings → Network & Internet → Wi-Fi → Manage known networks): off-domain, nothing will do it for you.");

            r.Findings.Add(new Finding
            {
                Severity = aucuneIp ? Severity.Critical : Severity.Warning,
                Confidence = Confidence.High,
                Category = FaultCategory.Network,
                Code = "wifi_sans_profil",
                Title = Lang.T("Aucun réseau Wi-Fi enregistré — la liste des réseaux restera vide", "No Wi-Fi network stored — the network list will stay empty"),
                Details = details,
                Recommendation = reco
            });
        }

        // --- 2. un service sans lequel il n'y a pas de réseau est arrêté -----------
        foreach (var svc in net.Services.Where(x => !x.State.Equals("Running", StringComparison.OrdinalIgnoreCase)))
        {
            // Le service Wi-Fi arrêté sur une machine sans carte sans fil est normal.
            if (svc.Name.Equals("WlanSvc", StringComparison.OrdinalIgnoreCase) && sansFil.Count == 0) continue;

            // Un service à démarrage « à la demande » est CONÇU pour rester arrêté tant
            // que rien ne le réclame. Le signaler revenait à écrire un défaut sur chaque
            // poste du parc — le 18/09/2026, NlaSvc était ainsi accusé sur deux machines
            // en parfait état. Un faux positif universel décrédibilise tout le rapport.
            var voulu = svc.StartMode.Equals("Disabled", StringComparison.OrdinalIgnoreCase);
            if (!voulu && !svc.DoitTourner) continue;

            r.Findings.Add(new Finding
            {
                Severity = voulu ? Severity.Info : Severity.Warning,
                Confidence = Confidence.High,
                Category = FaultCategory.Network,
                Title = Lang.T($"Service réseau arrêté : {svc.Name}", $"Network service stopped: {svc.Name}"),
                Details = Lang.T(
                    $"{svc.DisplayName} ({svc.Name}) est à l'état « {svc.StateLabel} », démarrage « {svc.StartModeLabel} ».",
                    $"{svc.DisplayName} ({svc.Name}) is {svc.StateLabel}, startup {svc.StartModeLabel}.")
                    + (voulu
                        ? Lang.T(" Il a été désactivé volontairement : ce n'est signalé que pour mémoire.", " It has been disabled on purpose: this is reported for the record only.")
                        : Lang.T(" Il devrait tourner. Tant qu'il est arrêté, la fonction qu'il rend est indisponible, quelle que soit la santé du matériel.", " It should be running. While it is stopped, the function it provides is unavailable, whatever the state of the hardware.")),
                Recommendation = voulu
                    ? Lang.T("Aucune action si l'arrêt est voulu. Sinon, repasser le démarrage en automatique.", "No action if the shutdown is intended. Otherwise set the startup back to automatic.")
                    : Lang.T($"Redémarrer le service et vérifier qu'il tient : « sc.exe start {svc.Name} », puis contrôler son démarrage automatique.", $"Restart the service and check that it holds: \"sc.exe start {svc.Name}\", then check its automatic startup.")
            });
        }
    }

    private static void AnalyzeDiskSpace(DiagnosticReport r)
    {
        foreach (var v in r.System.Volumes.Where(v => v.SizeBytes > 0 && v.PercentFree < 8))
        {
            r.Findings.Add(new Finding
            {
                Severity = v.PercentFree < 4 ? Severity.Warning : Severity.Info,
                Confidence = Confidence.High,
                Category = FaultCategory.Storage,
                Title = Lang.T($"Espace disque faible sur {v.Letter} ({v.PercentFree} % libre)", $"Low disk space on {v.Letter} ({v.PercentFree}% free)"),
                Details = Lang.T($"Volume {v.Letter} ({v.Label}) : {FormatBytes(v.FreeBytes)} libres sur {FormatBytes(v.SizeBytes)}. Un disque système saturé provoque lenteurs et échecs d'écriture du fichier d'échange ou des dumps.", $"Volume {v.Letter} ({v.Label}): {FormatBytes(v.FreeBytes)} free out of {FormatBytes(v.SizeBytes)}. A saturated system drive causes slowness and write failures for the page file or the dumps."),
                Recommendation = Lang.T("Libérer de l'espace (nettoyage de disque, %TEMP%, anciens dumps volumineux comme MEMORY.DMP une fois analysé).", "Free up space (disk cleanup, %TEMP%, large old dumps such as MEMORY.DMP once analysed).")
            });
        }
    }

    /// <summary>
    /// POINT 81, LOT 2b — les conclusions sur la protection antivirus.
    ///
    /// Trois faits, chacun dit seulement s'il est MESURÉ :
    ///
    /// - deux protections en temps réel actives en même temps (le soupçon du
    ///   24/09/2026, qui s'était révélé faux : il faut donc le mesurer, pas le
    ///   déduire des processus) ;
    /// - aucune protection en temps réel ;
    /// - un antivirus déclaré dont le programme a disparu (cas réel du 09/10/2026 :
    ///   Apex One mal désinstallé sur le poste de l'auteur).
    ///
    /// LES DEUX SEUILS SONT VOLONTAIREMENT DIFFÉRENTS. Pour crier « deux
    /// antivirus », un antivirus tiers doit être déclaré actif ET son programme
    /// vérifié présent. Pour crier « aucune protection », il suffit qu'un tiers
    /// déclaré actif ne soit pas prouvé absent. Dans le doute — chemin non
    /// vérifiable — on ne crie dans aucun des deux sens.
    ///
    /// Rien n'est conclu sur l'ensemble si l'une des deux lectures a échoué :
    /// « rien pu lire » ne doit jamais devenir « rien trouvé ».
    ///
    /// CATÉGORIE « None », PAS « Software » — constaté sur le rapport réel du
    /// 09/10/2026. Classée « Logiciel », la conclusion « Antivirus mal désinstallé »
    /// recevait l'indication de la boîte à outils propre à cette catégorie :
    /// « sfc /scannow, puis DISM ». Ces deux outils réparent les fichiers de Windows ;
    /// ils ne retirent pas un antivirus. Et un avertissement « Logiciel » aurait aussi
    /// ajouté au script de réparation les sections prévues pour une corruption
    /// système. Aucun outil du logiciel ne traite ces cas : la catégorie neutre
    /// n'en promet aucun.
    /// </summary>
    internal static void AnalyzeProtection(DiagnosticReport r)
    {
        var p = r.System.Protection;
        if (!p.CentreSecuriteLu) return;

        var tiers = p.Antivirus.Where(a => !a.EstDefender).ToList();

        foreach (var a in tiers.Where(a => a.ProgrammePresent == false))
        {
            var declare = a.Actif ? Lang.T("actif", "active") : Lang.T("inactif", "inactive");
            r.Findings.Add(new Finding
            {
                Severity = Severity.Info,
                Confidence = Confidence.High,
                Category = FaultCategory.None,
                Code = "protection.orpheline",
                Subject = a.Nom,
                Title = Lang.T($"Antivirus mal désinstallé : {a.Nom}", $"Antivirus not fully uninstalled: {a.Nom}"),
                Details = Lang.T(
                    $"{a.Nom} est encore déclaré au Centre de sécurité de Windows, comme {declare}, mais son programme n'existe plus ({a.CheminProduit}). C'est la trace d'une désinstallation incomplète : d'autres restes, services ou pilotes, peuvent subsister. Ce logiciel ne protège pas la machine.",
                    $"{a.Nom} is still declared to the Windows Security Center, as {declare}, but its program no longer exists ({a.CheminProduit}). This is the trace of an incomplete uninstall: other leftovers, services or drivers, may remain. This software does not protect the machine."),
                Recommendation = Lang.T(
                    "Terminer la désinstallation avec l'outil de nettoyage fourni par l'éditeur de cet antivirus.",
                    "Finish the uninstall with the cleanup tool provided by this antivirus vendor."),
            });
        }

        if (!p.DefenderLu || p.DefenderTempsReel is null) return;
        var defenderActif = p.DefenderTempsReel == true;

        var tiersProuves = tiers.Where(a => a.Actif && a.ProgrammePresent == true).ToList();
        if ((defenderActif && tiersProuves.Count > 0) || tiersProuves.Count > 1)
        {
            var noms = tiersProuves.Select(a => a.Nom).ToList();
            if (defenderActif) noms.Insert(0, "Windows Defender");
            var liste = string.Join(Lang.T(" et ", " and "), noms);
            r.Findings.Add(new Finding
            {
                Severity = Severity.Warning,
                // Moyenne : l'état des antivirus tiers vient du code non documenté
                // du Centre de sécurité.
                Confidence = Confidence.Medium,
                Category = FaultCategory.None,
                Code = "protection.deux",
                Subject = string.Join(", ", noms),
                Title = Lang.T($"{noms.Count} antivirus surveillent la machine en même temps", $"{noms.Count} antivirus products are watching the machine at the same time"),
                Details = Lang.T(
                    $"{liste} sont actifs en temps réel en même temps, et leurs programmes sont bien présents. Deux antivirus qui examinent chaque fichier en même temps peuvent se gêner : lenteurs, blocages.",
                    $"{liste} are active in real time at the same time, and their programs are present. Two antivirus products examining every file at the same time can get in each other's way: slowness, freezes."),
                Recommendation = Lang.T(
                    "N'en garder qu'un. Normalement, Windows Defender se met de lui-même en retrait quand un autre antivirus est installé : s'il ne l'a pas fait, vérifier que l'autre antivirus est complet et à jour, ou le désinstaller avec l'outil de son éditeur.",
                    "Keep only one. Windows Defender normally stands back by itself when another antivirus is installed: if it did not, check that the other antivirus is complete and up to date, or uninstall it with its vendor's tool."),
            });
        }

        var tiersPossibles = tiers.Where(a => a.Actif && a.ProgrammePresent != false).ToList();
        if (!defenderActif && tiersPossibles.Count == 0)
        {
            var mode = ModeDefender.EntreParentheses(p.DefenderMode);
            r.Findings.Add(new Finding
            {
                Severity = Severity.Warning,
                Confidence = Confidence.Medium,
                Category = FaultCategory.None,
                Code = "protection.aucune",
                Title = Lang.T("Aucune protection antivirus en temps réel", "No real-time antivirus protection"),
                Details = Lang.T(
                    $"Windows Defender n'a pas de protection en temps réel{mode}, et aucun autre antivirus actif dont le programme existe n'est déclaré au Centre de sécurité de Windows.",
                    $"Windows Defender has no real-time protection{mode}, and no other active antivirus whose program exists is declared to the Windows Security Center."),
                Recommendation = Lang.T(
                    "Réactiver la protection en temps réel dans Sécurité Windows (Protection contre les virus et menaces), ou installer l'antivirus prévu pour ce poste.",
                    "Turn real-time protection back on in Windows Security (Virus & threat protection), or install the antivirus intended for this machine."),
            });
        }
    }

    /// <summary>Début de la période analysée : la date du rapport moins sa durée.</summary>
    internal static DateTime DebutDePeriode(DiagnosticReport r) => r.GeneratedAt.AddDays(-r.ScanPeriodDays);

    /// <summary>POINT 105 — la conclusion repose-t-elle uniquement sur des traces antérieures à la période ?</summary>
    internal static bool HorsPeriode(DiagnosticReport r, Finding f) =>
        f.DerniereTrace is DateTime d && d < DebutDePeriode(r);

    private static string PhraseHorsPeriode(DiagnosticReport r) => Lang.T(
        $" Antérieur à la période analysée ({r.ScanPeriodDays} jours) : rappelé ici, il ne décide pas du verdict.",
        $" Older than the period analysed ({r.ScanPeriodDays} days): shown here, it does not decide the verdict.");

    internal static void ComputeVerdict(DiagnosticReport r)
    {
        // POINT 105 (validé le 19/10/2026). Une conclusion critique dont la dernière
        // trace précède la période reste AFFICHÉE, mais ne décide plus du verdict —
        // et le verdict le dit, pour que le lecteur ne s'étonne pas d'une carte
        // critique sous un verdict rassurant.
        var anciennes = r.Findings.Where(f => f.Severity == Severity.Critical && HorsPeriode(r, f)).ToList();
        var noteAnciennes = anciennes.Count == 0 ? "" : Lang.T(
            $" Des plantages plus anciens que la période analysée (le dernier le {Lang.Date(anciennes.Max(f => f.DerniereTrace!.Value))}) sont rappelés plus bas : ils ne décident pas de ce verdict.",
            $" Crashes older than the period analysed (the last on {Lang.Date(anciennes.Max(f => f.DerniereTrace!.Value))}) are listed below: they do not decide this verdict.");
        ComputeVerdictSur(r, r.Findings.Where(f => f.Severity == Severity.Critical && !HorsPeriode(r, f)).ToList());
        r.Verdict += noteAnciennes;
    }

    private static void ComputeVerdictSur(DiagnosticReport r, List<Finding> critical)
    {
        if (critical.Count == 0)
        {
            var warnings = r.Findings.Where(f => f.Severity == Severity.Warning).ToList();
            // POINT 52. Un verdict rassurant est irréversible : l'utilisateur referme le
            // rapport. On compte donc d'abord les arrêts ANORMAUX — écrans bleus, et
            // arrêts inattendus qu'aucun écran bleu n'explique — avant de prononcer quoi
            // que ce soit de rassurant.
            // Point 105 : seuls les écrans bleus DE LA PÉRIODE comptent — la phrase dit « sur la période ».
            var arretsAnormaux = ArretsAnormaux(r);

            if (warnings.Count == 0)
            {
                if (arretsAnormaux == 0)
                {
                    r.Verdict = Lang.T("Système sain sur la période analysée : aucun crash ni signe de défaillance détecté.", "System healthy over the period analysed: no crash and no sign of failure detected.");
                    r.VerdictCategory = FaultCategory.None;
                    return;
                }
                r.VerdictCategory = FaultCategory.None;
                r.Verdict = Lang.T(
                    $"La machine s'est arrêtée anormalement {arretsAnormaux} fois sur la période, sans qu'une cause ait pu être établie. Ce n'est pas un système sain : il manque des traces, pas des pannes.",
                    $"The machine shut down abnormally {arretsAnormaux} time(s) over the period, with no cause established. This is not a healthy system: what is missing is evidence, not failures.");
                return;
            }

            var w = warnings.First();
            r.VerdictCategory = w.Category;
            if (arretsAnormaux > 0)
            {
                r.Verdict = Lang.T(
                    $"Aucune cause unique ne se dégage, mais la machine s'est arrêtée anormalement {arretsAnormaux} fois sur la période — ce n'est pas une machine saine. Point le plus notable : {w.Title}.",
                    $"No single cause stands out, but the machine shut down abnormally {arretsAnormaux} time(s) over the period — this is not a healthy machine. Most notable point: {w.Title}.");
                return;
            }
            r.Verdict = Lang.T($"Pas de panne critique, mais des points de vigilance — le plus notable : {w.Title}.", $"No critical failure, but some points to watch — the most notable: {w.Title}.");
            return;
        }

        // POINT 120, LOT A ÉLARGI (ordre de travail décidé par l'auteur le 17/11/2026).
        // Toutes les conclusions critiques ne sont que des alertes de seuil émises en
        // temps réel, et rien ne s'est arrêté anormalement : il n'y a pas de panne à
        // expliquer, donc pas de « cause » à nommer. Constaté le 17/11/2026 : « Cause la
        // plus probable : SATURATION DE LA MÉMOIRE » sur un poste sans aucun plantage,
        // dont la mémoire montait à 97 % avec de nombreux onglets ouverts. Les cartes,
        // elles, restent critiques et en tête du rapport.
        if (critical.All(f => f.AlerteTempsReel) && ArretsAnormaux(r) == 0)
        {
            var premiere = critical[0];
            r.VerdictCategory = critical.GroupBy(f => f.Category).OrderByDescending(g => g.Count()).First().Key;
            r.Verdict = Lang.T(
                $"Pas de panne sur la période : aucun plantage, aucun arrêt anormal. Mais la surveillance en temps réel a relevé un point à surveiller — {premiere.Title}. ({critical.Count} alerte(s) critique(s))",
                $"No failure over the period: no crash, no abnormal shutdown. But real-time monitoring raised a point to watch — {premiere.Title}. ({critical.Count} critical alert(s))");
            return;
        }

        // Priorité à la preuve la plus forte : un pilote nommé par l'analyse symbolique
        // l'emporte sur les catégories déduites des seuls codes STOP.
        // Reconnaissance par CODE, jamais par le titre : celui-ci est traduit.
        var identified = critical.FirstOrDefault(f => f.Code == "driver.identified");
        if (identified is not null)
        {
            r.VerdictCategory = FaultCategory.Driver;
            // Le nom du pilote était extrait du titre à coups de Split(':') — il est
            // désormais transporté tel quel, sans dépendre d'une ponctuation traduite.
            var name = identified.Subject;
            r.Verdict = Lang.T(
                Lang.T($"Cause identifiée : PILOTE {name} (analyse symbolique des dumps — voir la conclusion dédiée pour la marche à suivre). ({critical.Count} conclusion(s) critique(s))", $" ({critical.Count} critical conclusion(s))"),
                $"Cause identified: DRIVER {name} (symbolic analysis of the dumps — see the dedicated conclusion for what to do). ({critical.Count} critical conclusion(s))");
            return;
        }

        var top = critical.GroupBy(f => f.Category).OrderByDescending(g => g.Count()).First().Key;
        r.VerdictCategory = top;

        // POINT 82 : un verdict « stockage » ne se prononce pas sans avoir regardé le disque,
        // ni un verdict « mémoire » sans avoir regardé le diagnostic mémoire.
        var nuance = "";
        if (top == FaultCategory.Memory)
        {
            var (teste, enErreur, date) = DiagnosticMemoire(r);
            if (teste && !enErreur)
                nuance = Lang.T(
                    $" Mais le diagnostic mémoire Windows du {date:dd/MM/yyyy} n'a trouvé aucune erreur : piste à confirmer par un test plus poussé (MemTest86) avant de remplacer une barrette.",
                    $" But the Windows memory diagnostic of {date:yyyy-MM-dd} found no error: a lead to confirm with a deeper test (MemTest86) before replacing a module.");
            else if (!teste)
                nuance = Lang.T(
                    " La mémoire n'a pas été testée sur la période : lancer le diagnostic mémoire avant de conclure.",
                    " The memory was not tested over the period: run the memory diagnostic before concluding.");
        }
        if (top == FaultCategory.Storage && MesureDisqueSystemeSaine(r) is not null)
            nuance = AutresAlertesStockage(r)
                ? Lang.T(" Le disque système ne montre pourtant aucun défaut dans ses propres compteurs (SMART) : examiner les autres alertes de stockage avant d'envisager de le remplacer.",
                         " Yet the system drive shows no defect in its own counters (SMART): examine the other storage alerts before considering replacing it.")
                : Lang.T(" Mais le disque système ne montre aucun défaut mesurable : piste à confirmer — ne pas remplacer le disque sur la seule foi des codes d'arrêt.",
                         " But the system drive shows no measurable defect: a lead to confirm — do not replace the drive on the strength of the stop codes alone.");

        r.Verdict = top switch
        {
            FaultCategory.Hardware => Lang.T("Cause la plus probable : MATÉRIELLE (CPU/carte mère/alimentation ou surchauffe). Les erreurs WHEA et/ou codes STOP matériels dominent.", "Most likely cause: HARDWARE (CPU/motherboard/power supply or overheating). WHEA errors and/or hardware STOP codes dominate."),
            FaultCategory.Memory => Lang.T("Cause la plus probable : MÉMOIRE RAM. Les codes STOP et/ou diagnostics pointent vers la RAM.", "Most likely cause: RAM. The STOP codes and/or diagnostics point to the memory."),
            FaultCategory.Storage => Lang.T("Cause la plus probable : STOCKAGE (disque/SSD, câblage ou firmware).", "Most likely cause: STORAGE (disk/SSD, cabling or firmware)."),
            FaultCategory.GpuDriver => Lang.T("Cause la plus probable : PILOTE GRAPHIQUE ou carte graphique (TDR/BSOD vidéo).", "Most likely cause: DISPLAY DRIVER or graphics card (TDR/video BSOD)."),
            FaultCategory.Driver => Lang.T("Cause la plus probable : PILOTE défectueux (voir le détail des BSOD pour le module concerné).", "Most likely cause: a faulty DRIVER (see the BSOD detail for the module involved)."),
            FaultCategory.Power => Lang.T("Cause la plus probable : ALIMENTATION ou surchauffe (coupures brutales sans écran bleu).", "Most likely cause: POWER SUPPLY or overheating (abrupt losses with no blue screen)."),
            FaultCategory.Software => Lang.T("Cause la plus probable : LOGICIELLE (corruption système ou application).", "Most likely cause: SOFTWARE (system corruption or an application)."),
            FaultCategory.Network => Lang.T("Cause la plus probable : RÉSEAU (configuration, profils ou services — pas le matériel).", "Most likely cause: NETWORK (configuration, profiles or services — not the hardware)."),
            // Point 115.
            FaultCategory.Resources => Lang.T("Cause la plus probable : SATURATION DE LA MÉMOIRE (un programme qui consomme trop, ou un fichier d'échange trop petit — ni une panne de Windows, ni une barrette de RAM).", "Most likely cause: MEMORY EXHAUSTION (a program using too much, or a page file that is too small — neither a Windows fault nor a faulty RAM module)."),
            _ => Lang.T("Pannes détectées — voir le détail des conclusions ci-dessous.", "Failures detected — see the detail of the conclusions below."),
        } + nuance + $" ({critical.Count} conclusion(s) critique(s))";
    }

    /// <summary>Écrans bleus DE LA PÉRIODE et arrêts inattendus qu'aucun écran bleu n'explique (points 52 et 105).</summary>
    private static int ArretsAnormaux(DiagnosticReport r) =>
        r.Bsods.Count(b => b.TimeLocal >= DebutDePeriode(r)) + ArretsInexpliques(r).Count;

    /// <summary>Préfixe du <see cref="Finding.Code"/> des conclusions tirées des seuls codes d'arrêt.</summary>
    internal const string PrefixeCodeArret = "bsod.0x";

    /// <summary>
    /// POINT 82 — confronter les codes d'arrêt « stockage » à la mesure du disque.
    ///
    /// Constaté le 24/09/2026 : verdict « Cause la plus probable : STOCKAGE »,
    /// alors que le même rapport mesurait un SSD sans aucun défaut (0 secteur
    /// réalloué, 0 erreur de transfert, 0 % d'usure). Les codes 0x154 et 0x7A
    /// désignent le stockage ; ils ne disent pas que le DISQUE est usé.
    ///
    /// Deux cas, selon ce que le reste du rapport mesure :
    /// - AUCUNE autre alerte de stockage : rien ne confirme les codes. La confiance
    ///   tombe à « faible » et le rapport dit que la piste est à confirmer ;
    /// - D'AUTRES alertes de stockage existent (le cas réel du 24/09/2026 : 10
    ///   réinitialisations signalées par le contrôleur) : la piste du stockage tient,
    ///   la confiance est gardée, mais le rapport dit que le disque lui-même ne
    ///   montre rien et renvoie vers ces alertes avant tout remplacement.
    ///
    /// Rien n'est dit si le disque système n'est pas identifié ou si ses compteurs
    /// n'ont pas été lus : une mesure absente n'est pas une mesure saine.
    /// </summary>
    internal static void ConfronterStockageALaMesure(DiagnosticReport r, string? lettreSysteme = null)
    {
        var parCodes = r.Findings
            .Where(f => f.Code.StartsWith(PrefixeCodeArret, StringComparison.Ordinal) && f.Category == FaultCategory.Storage)
            .ToList();
        if (parCodes.Count == 0) return;

        if (MesureDisqueSystemeSaine(r, lettreSysteme) is not { } mesure) return;

        bool autres = AutresAlertesStockage(r);
        foreach (var f in parCodes)
        {
            if (!autres)
            {
                f.Confidence = Confidence.Low;
                f.Details += Lang.T(
                    $" Mais la mesure ne le confirme pas : {mesure}. Les codes d'arrêt désignent le stockage ; le disque lui-même ne montre aucun défaut mesurable. Un défaut peut échapper à ces compteurs — la piste n'est pas exclue, mais elle n'est pas confirmée. Ne pas remplacer le disque sur la seule foi de ces codes.",
                    $" But the measurements do not confirm it: {mesure}. The stop codes point to storage; the drive itself shows no measurable defect. A defect can escape these counters — the lead is not ruled out, but it is not confirmed. Do not replace the drive on the strength of these codes alone.");
            }
            else
            {
                f.Details += Lang.T(
                    $" Le disque lui-même ne montre aucun défaut dans ses compteurs : {mesure}. D'autres alertes de stockage existent (voir les conclusions « Stockage ») : ce sont elles qui permettront de dire si le disque, sa liaison ou son contrôleur est en cause.",
                    $" The drive itself shows no defect in its counters: {mesure}. Other storage alerts exist (see the “Storage” conclusions): they are what will tell whether the drive, its link or its controller is at fault.");
            }
        }
    }

    /// <summary>
    /// Résumé lisible de la mesure du disque système s'il est MESURÉ et SAIN, sinon null.
    ///
    /// « Sain » veut dire : au moins un compteur de défauts réellement lu, et aucun
    /// signal contraire — ni alerte du disque, ni secteur défectueux, ni erreur de
    /// transfert, ni réserve épuisée, ni état Windows « avertissement » ou « défaillant ».
    /// </summary>
    internal static string? MesureDisqueSystemeSaine(DiagnosticReport r, string? lettreSysteme = null)
    {
        var lettre = (lettreSysteme ?? Environment.GetEnvironmentVariable("SystemDrive") ?? "C:").TrimEnd('\\');
        var d = r.System.Disks.FirstOrDefault(x => x.Letters.Contains(lettre, StringComparer.OrdinalIgnoreCase));
        if (d?.Smart is not { } s) return null;

        bool compteurLu = s.ReallocatedSectors is not null || s.PendingSectors is not null
                       || s.UncorrectableSectors is not null || s.CriticalWarning is not null;
        if (!compteurLu) return null;

        if (s.PredictedFailure == true || s.BadSectors > 0 || s.UdmaCrcErrors is > 0
            || s.ReportedUncorrectable is > 0 || s.CriticalWarning is > 0 || s.SpareExhausted
            || d.Health is DiskHealth.Warning or DiskHealth.Failing)
            return null;

        var faits = new List<string> { Lang.T("aucun secteur défectueux ni alerte du disque", "no bad sector and no alert from the drive") };
        if (s.UdmaCrcErrors is 0) faits.Add(Lang.T("aucune erreur de transfert", "no transfer error"));
        var usure = d.WearPercent ?? (s.SsdLifeLeftPercent is { } vie ? 100 - vie : null);
        if (usure is { } u) faits.Add(Lang.T($"usure {u} %", $"wear {u}%"));
        return Lang.T($"{d.Model} (disque système) — ", $"{d.Model} (system drive) — ") + string.Join(", ", faits);
    }

    /// <summary>
    /// POINT 82, LOT 2 — confronter les codes d'arrêt « mémoire » au diagnostic
    /// mémoire Windows (mdsched), quand il a été lancé.
    ///
    /// - diagnostic SANS erreur sur la période : la confiance tombe à « faible » et
    ///   le rapport dit que la mesure ne met pas la mémoire en cause — en rappelant
    ///   que ce test ne voit pas tout ;
    /// - AUCUN diagnostic sur la période : le rapport dit que la mémoire n'a pas été
    ///   testée (sans toucher à la confiance : rien n'a été mesuré) ;
    /// - diagnostic EN ERREUR : rien à ajouter, la conclusion « RAM défectueuse
    ///   confirmée » le dit déjà.
    /// </summary>
    internal static void ConfronterMemoireAuDiagnostic(DiagnosticReport r)
    {
        var parCodes = r.Findings
            .Where(f => f.Code.StartsWith(PrefixeCodeArret, StringComparison.Ordinal) && f.Category == FaultCategory.Memory)
            .ToList();
        if (parCodes.Count == 0) return;

        var (teste, enErreur, date) = DiagnosticMemoire(r);
        if (enErreur) return;

        foreach (var f in parCodes)
        {
            if (teste)
            {
                f.Confidence = Confidence.Low;
                f.Details += Lang.T(
                    $" Le diagnostic mémoire Windows du {date:dd/MM/yyyy} n'a trouvé aucune erreur. Ce test ne voit pas tout — MemTest86, sur plusieurs passes, est plus sensible —, mais en l'état rien ne confirme que la mémoire soit défectueuse.",
                    $" The Windows memory diagnostic of {date:yyyy-MM-dd} found no error. This test does not see everything — MemTest86, over several passes, is more sensitive — but as things stand nothing confirms that the memory is faulty.");
            }
            else
            {
                f.Details += Lang.T(
                    " Aucun diagnostic mémoire Windows n'a été lancé sur la période analysée : la mémoire n'a pas été testée.",
                    " No Windows memory diagnostic was run over the period analysed: the memory has not been tested.");
            }
        }
    }

    /// <summary>
    /// Le diagnostic mémoire Windows a-t-il été lancé sur la période, a-t-il trouvé
    /// des erreurs, et quand a eu lieu le dernier passage.
    /// </summary>
    private static (bool Teste, bool EnErreur, DateTime? Date) DiagnosticMemoire(DiagnosticReport r)
    {
        var resultats = r.Events
            .Where(e => e.Category == EventCategory.MemoryDiag && e.Extracted.ContainsKey("HasErrors"))
            .ToList();
        if (resultats.Count == 0) return (false, false, null);
        return (true,
                resultats.Any(e => e.Extracted["HasErrors"] == "True"),
                resultats.Max(e => e.TimeLocal));
    }

    /// <summary>
    /// Écart à partir duquel deux plantages appartiennent à deux séries distinctes.
    /// CHOIX, pas mesure : deux semaines sans plantage sur une machine qui en fait
    /// plusieurs est déjà un fait remarquable. À revoir sur des cas réels.
    /// </summary>
    internal static readonly TimeSpan EcartEntreSeries = TimeSpan.FromDays(14);

    /// <summary>
    /// POINT 83 — regrouper les plantages en séries dans le temps.
    ///
    /// Constaté le 24/09/2026 : sept plantages, trois en juillet puis quatre en
    /// septembre, séparés de 74 jours sans rien. Le rapport les listait dans un
    /// tableau et s'arrêtait là. La première question d'un technicien devant ce
    /// profil est « qu'est-ce qui a changé juste avant la reprise ? » : le rapport
    /// la pose désormais, avec la date.
    ///
    /// Une information seulement : elle ne change pas le verdict. Rien n'est dit
    /// s'il y a moins de trois plantages ou une seule série.
    /// </summary>
    internal static void AnalyzeSeriesDePlantages(DiagnosticReport r)
    {
        if (r.Bsods.Count < 3) return;
        var series = SeriesDePlantages(r.Bsods);
        if (series.Count < 2) return;

        var morceaux = new List<string>();
        for (int i = 0; i < series.Count; i++)
        {
            if (i > 0)
            {
                var jours = (int)(series[i][0].TimeLocal - series[i - 1][^1].TimeLocal).TotalDays;
                morceaux.Add(Lang.T($"— {jours} jours sans plantage —", $"— {jours} days without a crash —"));
            }
            morceaux.Add(DecrireSerie(i + 1, series[i]));
        }

        var plusLongEcart = Enumerable.Range(1, series.Count - 1)
            .Max(i => (int)(series[i][0].TimeLocal - series[i - 1][^1].TimeLocal).TotalDays);
        var reprise = series[^1][0].TimeLocal;

        r.Findings.Add(new Finding
        {
            Severity = Severity.Info,
            Confidence = Confidence.High,
            Category = FaultCategory.None,
            Code = "plantages.series",
            Title = Lang.T(
                $"{r.Bsods.Count} plantages en {series.Count} séries, jusqu'à {plusLongEcart} jours sans rien entre deux",
                $"{r.Bsods.Count} crashes in {series.Count} series, up to {plusLongEcart} days without anything in between"),
            Details = string.Join(" ", morceaux),
            Recommendation = Lang.T(
                $"Les plantages ne sont pas répartis au hasard : ils reprennent le {reprise:dd/MM/yyyy}. Chercher ce qui a changé juste avant cette date — mise à jour Windows, logiciel ou pilote installé, intervention sur le matériel, déplacement de la machine.",
                $"The crashes are not spread at random: they resume on {reprise:yyyy-MM-dd}. Look for what changed just before that date — a Windows update, software or a driver installed, work on the hardware, the machine being moved."),
        });
    }

    /// <summary>
    /// POINT 84 — rapprocher la date des pilotes tiers du début d'une série de plantages.
    ///
    /// Constaté le 24/09/2026 : quatorze pilotes du même éditeur portaient la date du
    /// 22/09/2026, jour du premier plantage de la série de septembre (20 h 35) ; un
    /// seul pilote du même éditeur gardait une date ancienne. Le rapport donnait ces
    /// dates dans son inventaire, sans jamais les rapprocher des plantages.
    ///
    /// UNE PISTE, JAMAIS UNE PREUVE. La date retenue est celle du fichier .sys : elle
    /// correspond le plus souvent à l'installation ou à la mise à jour du pilote,
    /// parfois à sa fabrication. Et une coïncidence de dates n'est pas une cause.
    /// D'où la confiance « faible » et la catégorie neutre : aucun outil de
    /// réparation n'est proposé sur cette seule base.
    ///
    /// Fenêtre retenue (CHOIX, pas mesure) : fichier daté du jour du premier plantage
    /// de la série ou des deux jours précédents. On compare des DATES, pas des heures :
    /// l'inventaire ne garde que le jour, et un pilote posé le soir même reste une piste.
    /// Seules les séries d'au moins deux plantages sont examinées.
    /// </summary>
    internal static void AnalyzePilotesAuDebutDesSeries(DiagnosticReport r)
    {
        var tiers = r.System.Drivers
            .Where(d => !d.IsMicrosoft && d.FileDate is not null && d.CompanyName.Length > 0)
            .ToList();
        if (tiers.Count == 0 || r.Bsods.Count < 2) return;

        foreach (var serie in SeriesDePlantages(r.Bsods).Where(s => s.Count >= 2))
        {
            var debut = serie[0].TimeLocal;
            var poses = tiers
                .Where(d => d.FileDate!.Value.Date <= debut.Date && d.FileDate.Value.Date >= debut.Date.AddDays(-2))
                .GroupBy(d => d.CompanyName)
                .OrderByDescending(g => g.Count())
                .ToList();
            if (poses.Count == 0) continue;

            var parEditeur = new List<string>();
            foreach (var g in poses)
            {
                var fichiers = g.Select(d => System.IO.Path.GetFileName(d.Path)).Where(f => f.Length > 0).OrderBy(f => f).ToList();
                var liste = fichiers.Count <= 6
                    ? string.Join(", ", fichiers)
                    : string.Join(", ", fichiers.Take(6)) + Lang.T($" et {fichiers.Count - 6} autre(s)", $" and {fichiers.Count - 6} more");
                var jours = string.Join(", ", g.Select(d => d.FileDate!.Value.Date).Distinct().OrderBy(j => j)
                    .Select(j => Lang.T($"{j:dd/MM/yyyy}", $"{j:yyyy-MM-dd}")));
                var texte = Lang.T(
                    $"{g.Count()} pilote(s) de {g.Key} daté(s) du {jours} ({liste}).",
                    $"{g.Count()} driver(s) from {g.Key} dated {jours} ({liste}).");

                var anciens = tiers.Where(d => d.CompanyName == g.Key && !g.Contains(d)).ToList();
                if (anciens.Count > 0)
                    texte += Lang.T(
                        $" {anciens.Count} autre(s) pilote(s) du même éditeur garde(nt) une date différente ({string.Join(", ", anciens.Select(d => $"{System.IO.Path.GetFileName(d.Path)}, {d.FileDate:dd/MM/yyyy}"))}).",
                        $" {anciens.Count} other driver(s) from the same vendor keep a different date ({string.Join(", ", anciens.Select(d => $"{System.IO.Path.GetFileName(d.Path)}, {d.FileDate:yyyy-MM-dd}"))}).");
                parEditeur.Add(texte);
            }

            var titreEditeurs = string.Join(", ", poses.Select(g => $"{g.Key} ({g.Count()})"));
            r.Findings.Add(new Finding
            {
                Severity = Severity.Warning,
                Confidence = Confidence.Low,
                Category = FaultCategory.None,
                Code = "pilotes.debut_serie",
                Subject = string.Join(", ", poses.Select(g => g.Key)),
                Title = Lang.T(
                    $"Pilotes posés juste avant le début des plantages : {titreEditeurs}",
                    $"Drivers installed just before the crashes began: {titreEditeurs}"),
                Details = Lang.T(
                    $"Une série de {serie.Count} plantages commence le {debut:dd/MM/yyyy} à {debut:HH:mm}. Le même jour ou dans les deux jours précédents : ",
                    $"A series of {serie.Count} crashes begins on {debut:yyyy-MM-dd} at {debut:HH:mm}. On the same day or in the two days before: ")
                    + string.Join(" ", parEditeur)
                    + Lang.T(
                        " La date retenue est celle du fichier du pilote : elle correspond le plus souvent à son installation ou à sa mise à jour, parfois à sa fabrication.",
                        " The date used is that of the driver file: it usually matches its installation or update, sometimes its build."),
                Recommendation = Lang.T(
                    "Piste à vérifier, pas une preuve : quel logiciel de cet éditeur a été installé ou mis à jour ce jour-là ? Si les plantages cessent après l'avoir désinstallé ou remis à sa version précédente, la piste est confirmée.",
                    "A lead to check, not a proof: which software from this vendor was installed or updated that day? If the crashes stop after uninstalling it or rolling it back to its previous version, the lead is confirmed."),
            });
        }
    }

    /// <summary>
    /// POINT 85, LOT 1 — les logiciels installés juste avant le début d'une série de
    /// plantages. Même principe et même fenêtre que les pilotes (point 84).
    ///
    /// Décidé le 10/10/2026 : le rapport n'affiche, dans ses conclusions, que les
    /// logiciels qui servent au diagnostic ; la liste complète est repliée en bas
    /// du rapport.
    ///
    /// La date est celle que le logiciel déclare dans le registre de désinstallation
    /// (InstallDate) : certains n'en déclarent aucune, et une mise à jour ne la
    /// change pas toujours. Une piste, jamais une preuve.
    /// </summary>
    internal static void AnalyzeLogicielsAuDebutDesSeries(DiagnosticReport r)
    {
        var dates = r.System.InstalledApps.Where(a => a.InstallDate is not null).ToList();
        if (dates.Count == 0 || r.Bsods.Count < 2) return;

        foreach (var serie in SeriesDePlantages(r.Bsods).Where(s => s.Count >= 2))
        {
            var debut = serie[0].TimeLocal;
            var poses = dates
                .Where(a => a.InstallDate!.Value.Date <= debut.Date && a.InstallDate.Value.Date >= debut.Date.AddDays(-2))
                .OrderBy(a => a.Name)
                .ToList();
            if (poses.Count == 0) continue;

            var liste = string.Join(Lang.T(" ; ", "; "), poses.Select(a =>
                a.Name
                + (a.Version.Length > 0 ? $" {a.Version}" : "")
                + (a.Publisher.Length > 0 ? $" ({a.Publisher})" : "")
                + Lang.T($", le {a.InstallDate:dd/MM/yyyy}", $", on {a.InstallDate:yyyy-MM-dd}")));

            r.Findings.Add(new Finding
            {
                Severity = Severity.Warning,
                Confidence = Confidence.Low,
                Category = FaultCategory.None,
                Code = "logiciels.debut_serie",
                Subject = string.Join(", ", poses.Select(a => a.Name)),
                Title = Lang.T(
                    $"Logiciel(s) installé(s) juste avant le début des plantages : {string.Join(", ", poses.Select(a => a.Name))}",
                    $"Software installed just before the crashes began: {string.Join(", ", poses.Select(a => a.Name))}"),
                Details = Lang.T(
                    $"Une série de {serie.Count} plantages commence le {debut:dd/MM/yyyy} à {debut:HH:mm}. Le même jour ou dans les deux jours précédents : {liste}. La date est celle que le logiciel déclare à Windows : certains n'en déclarent aucune, et une mise à jour ne la change pas toujours.",
                    $"A series of {serie.Count} crashes begins on {debut:yyyy-MM-dd} at {debut:HH:mm}. On the same day or in the two days before: {liste}. The date is the one the software declares to Windows: some declare none, and an update does not always change it."),
                Recommendation = Lang.T(
                    "Piste à vérifier, pas une preuve : si les plantages cessent après avoir désinstallé ce logiciel, ou l'avoir remis à sa version précédente, la piste est confirmée.",
                    "A lead to check, not a proof: if the crashes stop after uninstalling this software, or rolling it back to its previous version, the lead is confirmed."),
            });
        }
    }

    /// <summary>
    /// POINT 85, LOT 2 — services et pilotes inscrits dont le programme n'existe plus.
    ///
    /// Une INFORMATION : c'est une trace de désinstallation incomplète, pas une panne
    /// en soi. Le seul effet établi est qu'un service en démarrage automatique dont
    /// le fichier manque ne peut pas démarrer, ce que Windows note dans son journal.
    /// La recommandation interdit d'effacer une inscription à la main sans savoir à
    /// quoi elle sert : retirer un pilote de démarrage peut empêcher Windows de
    /// démarrer.
    /// </summary>
    internal static void AnalyzeInscriptionsOrphelines(DiagnosticReport r)
    {
        var lignes = new List<string>();
        foreach (var sv in r.System.ServicesOrphelins.OrderBy(x => x.NomAffiche, StringComparer.OrdinalIgnoreCase))
            lignes.Add(sv.EstPilote
                // Point 103 : pilote lu dans le registre — pas d'état, Windows n'a pas pu le charger.
                ? Lang.T($"pilote « {sv.NomAffiche} » ({sv.Nom}), démarrage {sv.Demarrage} — {sv.Chemin}",
                         $"driver “{sv.NomAffiche}” ({sv.Nom}), start mode {sv.Demarrage} — {sv.Chemin}")
                : Lang.T($"service « {sv.NomAffiche} » ({sv.Nom}), démarrage {sv.Demarrage}, {sv.Etat} — {sv.Chemin}",
                         $"service “{sv.NomAffiche}” ({sv.Nom}), start mode {sv.Demarrage}, {sv.Etat} — {sv.Chemin}"));
        foreach (var d in r.System.Drivers.Where(d => d.FichierPresent == false).OrderBy(d => d.Name, StringComparer.OrdinalIgnoreCase))
            lignes.Add(Lang.T(
                $"pilote « {d.DisplayName} » ({d.Name}), démarrage {d.StartMode} — {d.Path}",
                $"driver “{d.DisplayName}” ({d.Name}), start mode {d.StartMode} — {d.Path}"));
        if (lignes.Count == 0) return;

        r.Findings.Add(new Finding
        {
            Severity = Severity.Info,
            Confidence = Confidence.High,
            Category = FaultCategory.None,
            Code = "inscriptions.orphelines",
            Title = Lang.T(
                $"{lignes.Count} service(s) ou pilote(s) inscrit(s) dont le programme est introuvable",
                $"{lignes.Count} registered service(s) or driver(s) whose program cannot be found"),
            Details = Lang.T(
                // Point 123 — constaté le 12/11/2026 sur un poste du parc : « LibreOffice
                // Maintenance Service » signalé alors que LibreOffice, jamais désinstallé,
                // fonctionne. Le fichier absent est un fait mesuré ; « désinstallation
                // incomplète » n'en est qu'une cause possible.
                $"Windows garde l'inscription de ces éléments, mais le fichier qu'elle désigne est absent : {string.Join(" ; ", lignes)}. C'est souvent la trace d'une désinstallation incomplète. Mais un logiciel toujours installé, et qui fonctionne, peut aussi garder l'inscription d'un composant qu'il n'a pas installé ou qu'une mise à jour a retiré ; et une image de déploiement peut apporter un service qui ne sert pas sur ce modèle.",
                $"Windows keeps these entries, but the file they point to is missing: {string.Join("; ", lignes)}. This is often the trace of an incomplete uninstall. But software that is still installed, and works, can also keep the entry of a component it did not install or that an update removed; and a deployment image can bring a service that is of no use on this model."),
            Recommendation = Lang.T(
                "Si le logiciel concerné n'est plus installé, terminer sa désinstallation avec l'outil de nettoyage de son éditeur. S'il l'est encore et fonctionne, ce n'est pas une panne : rien d'urgent. Ne pas effacer une inscription à la main sans savoir à quoi elle sert : retirer un pilote de démarrage peut empêcher Windows de démarrer.",
                "If the software concerned is no longer installed, finish uninstalling it with its vendor's cleanup tool. If it still is and works, this is not a failure: nothing urgent. Do not delete an entry by hand without knowing what it is for: removing a boot driver can stop Windows from starting."),
        });
    }

    /// <summary>Découpe les plantages, triés par date, là où l'écart dépasse <see cref="EcartEntreSeries"/>.</summary>
    internal static List<List<BsodIncident>> SeriesDePlantages(IEnumerable<BsodIncident> plantages)
    {
        var series = new List<List<BsodIncident>>();
        foreach (var b in plantages.OrderBy(b => b.TimeLocal))
        {
            if (series.Count == 0 || b.TimeLocal - series[^1][^1].TimeLocal >= EcartEntreSeries)
                series.Add(new List<BsodIncident>());
            series[^1].Add(b);
        }
        return series;
    }

    private static string DecrireSerie(int numero, List<BsodIncident> serie)
    {
        var codes = string.Join(", ", serie
            .GroupBy(b => b.BugCheckCode)
            .OrderByDescending(g => g.Count())
            .Select(g => (g.Key is { } c ? BugCheckCatalog.NameOf(c) : Lang.T("sans code", "no code")) + $" ×{g.Count()}"));
        var debut = serie[0].TimeLocal;
        var fin = serie[^1].TimeLocal;
        var quand = debut.Date == fin.Date
            ? Lang.T($"le {debut:dd/MM/yyyy}", $"on {debut:yyyy-MM-dd}")
            : Lang.T($"du {debut:dd/MM/yyyy} au {fin:dd/MM/yyyy}", $"from {debut:yyyy-MM-dd} to {fin:yyyy-MM-dd}");
        return Lang.T(
            $"Série {numero} : {serie.Count} plantage(s) {quand} ({codes}).",
            $"Series {numero}: {serie.Count} crash(es) {quand} ({codes}).");
    }

    /// <summary>Y a-t-il une alerte de stockage qui ne vient PAS des seuls codes d'arrêt ?</summary>
    private static bool AutresAlertesStockage(DiagnosticReport r) =>
        r.Findings.Any(f => f.Category == FaultCategory.Storage && f.Severity != Severity.Info
                         && !f.Code.StartsWith(PrefixeCodeArret, StringComparison.Ordinal));

    /// <summary>Liste marque/modèle des barrettes RAM installées, pour les conclusions mémoire.</summary>
    private static string HardwareRamList(DiagnosticReport r) =>
        r.System.RamModules.Count == 0 ? ""
        : Lang.T(" Barrettes installées : ", " Modules fitted: ") + string.Join(Lang.T(" ; ", "; "),
            r.System.RamModules.Select(m => $"{m.DeviceLocator} {m.Manufacturer} {m.PartNumber} ({FormatBytes(m.CapacityBytes)})")) + ".";

    /// <summary>
    /// Taille lisible, unité et séparateur décimal suivant la langue du rapport.
    ///
    /// Constaté sur un rapport réel du 19/08/2026 : la version anglaise affichait
    /// 147 tailles en « Ko », « Mo » et « Go ». Ni accent, ni mot outil, ni
    /// typographie française — aucun des trois signaux du test de traduction ne
    /// pouvait voir des unités de deux lettres.
    ///
    /// Le séparateur compte autant que l'unité : « 4,2 Go » dans un document
    /// anglais se lit mal, et un lecteur américain peut prendre la virgule pour un
    /// séparateur de milliers — soit dix fois la valeur réelle. C'est le même
    /// raisonnement qui avait fait écarter le jj/mm/aaaa britannique en 1.3.0.
    /// </summary>
    internal static string FormatBytes(ulong bytes)
    {
        string[] units = Lang.IsFrench
            ? ["o", "Ko", "Mo", "Go", "To"]
            : ["B", "KB", "MB", "GB", "TB"];
        double v = bytes; int u = 0;
        while (v >= 1024 && u < units.Length - 1) { v /= 1024; u++; }
        return v.ToString("0.#", Lang.Culture) + " " + units[u];
    }
}

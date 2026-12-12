using FaultTracePC.Core.Report;

namespace FaultTracePC.Core.Analysis;

/// <summary>
/// Comparateur de parc : ce qu'aucun diagnostic individuel ne peut voir.
///
/// Sur une machine isolée, un pilote de 2019 est « un suspect potentiel ». Quand
/// six postes sur douze portent exactement le même, ce n'est plus une hypothèse :
/// c'est une image de déploiement à corriger, et la réparation se fait une fois
/// pour tout le parc au lieu de douze fois à l'aveugle.
///
/// Trois familles de corrélations, dans l'ordre de ce qu'elles font gagner :
///
///  · CE QUI EST COMMUN — un pilote ancien, un code d'arrêt ou un modèle de
///    disque partagés par plusieurs postes. Une cause unique, une action unique.
///  · CE QUI DIVERGE — le même pilote en trois versions différentes. Le parc a
///    dérivé ; les postes en retard sont ceux qui plantent.
///  · CE QUI EST ISOLÉ — un poste qui accumule seul les conclusions critiques.
///    Là, c'est la machine qu'il faut regarder, pas le parc.
///
/// Aucune de ces corrélations n'a de sens sur une seule machine : le comparateur
/// ne produit rien en dessous de deux postes, et le dit plutôt que d'afficher un
/// tableau vide.
/// </summary>
public static class ParkComparator
{
    /// <summary>Un poste et son dernier résumé de scan.</summary>
    public sealed record MachineSummary(string Name, ScanHistory.ScanSummary Summary);

    public sealed class Correlation
    {
        public required string Kind { get; init; }        // "commun", "divergence", "isolé"
        public required string Severity { get; init; }    // "crit", "warn", "info"
        public required string Title { get; init; }
        public required string Details { get; init; }
        public required string Action { get; init; }
        /// <summary>Postes concernés — nommer permet d'agir tout de suite.</summary>
        public List<string> Machines { get; init; } = new();
    }

    public sealed class ParkAnalysis
    {
        public int MachineCount { get; set; }
        public int WithSummary { get; set; }
        public List<Correlation> Correlations { get; } = new();
        public string Summary { get; set; } = "";
        /// <summary>Point 97 : les postes réellement comparés, nommés.</summary>
        public List<string> Compares { get; } = new();
        /// <summary>Point 97 : les postes restés hors de la comparaison, avec la raison. Rempli par la console.</summary>
        public List<PosteNonCompare> NonCompares { get; } = new();
    }

    /// <summary>Pourquoi un poste du parc n'est pas entré dans la comparaison.</summary>
    public enum MotifAbsence
    {
        /// <summary>Le poste répond, mais n'a jamais eu de diagnostic complet.</summary>
        JamaisAnalyse,
        /// <summary>Son dernier diagnostic est dans un format que cette console ne lit pas.</summary>
        FormatIncompatible,
        /// <summary>La réponse ne se lit pas du tout.</summary>
        Illisible,
        /// <summary>Le poste a refusé la demande (code HTTP d'échec).</summary>
        Refuse,
        /// <summary>Pas de réponse réseau.</summary>
        Injoignable,
        /// <summary>Ni jeton ni secret maître : la console n'a pas pu signer la demande.</summary>
        SecretAbsent,
    }

    public sealed record PosteNonCompare(string Nom, MotifAbsence Motif);

    /// <summary>Âge à partir duquel un pilote mérite d'être signalé quand il est partagé.</summary>
    private static readonly TimeSpan OldDriver = TimeSpan.FromDays(4 * 365);

    /// <summary>
    /// L'écran bleu a-t-il eu lieu PENDANT la période analysée par ce poste ? Même
    /// limite que le rapport du poste (<c>RulesEngine.DebutDePeriode</c>, point 105).
    /// Un résumé sans période connue (0) est traité comme avant : tout compte.
    /// </summary>
    internal static bool DansLaPeriode(ScanHistory.ScanSummary s, ScanHistory.BsodBrief b) =>
        s.ScanPeriodDays <= 0 || b.Time >= s.GeneratedAt.AddDays(-s.ScanPeriodDays);

    /// <summary>« Dernier sur chaque poste : A le 06/02/2026, B le 04/05/2026. »</summary>
    private static string DernieresDates(IEnumerable<(string Name, DateTime Time)> occurrences)
    {
        var parPoste = occurrences.GroupBy(x => x.Name).OrderBy(x => x.Key)
            .Select(x => Lang.T($"{x.Key} le {Lang.Date(x.Max(y => y.Time))}", $"{x.Key} on {Lang.Date(x.Max(y => y.Time))}"));
        return Lang.T("Dernier sur chaque poste : ", "Last on each machine: ") + string.Join(", ", parPoste) + ". ";
    }

    private static string PhraseAncien(int recents) => recents == 0
        ? Lang.T("Tous antérieurs à la période analysée de chaque poste : rappelés ici, ils ne désignent pas une cause actuelle.",
                 "All older than each machine's analysed period: shown here, they do not point to a current cause.")
        : Lang.T("Un seul de ces postes l'a eu pendant sa période analysée : le rapprochement est trop faible pour conclure à une cause commune.",
                 "Only one of these machines had it during its analysed period: the link is too weak to conclude to a shared cause.");

    public static ParkAnalysis Analyze(IReadOnlyList<MachineSummary> machines, DateTime? now = null)
    {
        var today = now ?? DateTime.Now;
        var a = new ParkAnalysis { MachineCount = machines.Count, WithSummary = machines.Count };
        a.Compares.AddRange(machines.Select(m => m.Name).OrderBy(x => x, StringComparer.OrdinalIgnoreCase));

        if (machines.Count < 2)
        {
            a.Summary = machines.Count == 0
                ? Lang.T("Aucun poste n'a encore transmis de résumé d'analyse : le comparateur n'a rien à comparer.",
                         "No machine has sent an analysis summary yet: the comparator has nothing to compare.")
                : Lang.T(
                    "Un seul poste dispose d'un résumé d'analyse. La comparaison de parc demande au moins deux machines — "
                    + "c'est précisément ce qu'elle apporte par rapport à un diagnostic individuel.",
                    "Only one machine has an analysis summary. Fleet comparison needs at least two machines — "
                    + "that is precisely what it adds over an individual diagnosis.");
            return a;
        }

        // ---------------------------------------------------------------
        // 1. Pilotes anciens partagés — la corrélation la plus rentable
        // ---------------------------------------------------------------
        var byDriver = new Dictionary<string, List<(string Machine, string Version, DateTime? Date)>>(StringComparer.OrdinalIgnoreCase);
        foreach (var m in machines)
        {
            // POINT 130 — seulement les pilotes CHARGÉS, quand le poste a transmis la
            // liste : un pilote inscrit mais jamais chargé (matériel absent) n'est ni
            // « ancien partagé », ni « en retard ». Résumé plus ancien : tout, comme avant.
            HashSet<string>? charges = m.Summary.PilotesCharges is { } l
                ? new HashSet<string>(l, StringComparer.OrdinalIgnoreCase) : null;
            foreach (var (file, packed) in m.Summary.DriverVersions)
            {
                if (charges is not null && !charges.Contains(file)) continue;
                var (version, date) = Unpack(packed);
                if (!byDriver.TryGetValue(file, out var list)) byDriver[file] = list = new();
                list.Add((m.Name, version, date));
            }
        }

        // Point 96 : divergences mises de côté pour être regroupées (voir plus bas).
        var divergencesWindows = new List<(string Fichier, List<IGrouping<string, (string Machine, string Version, DateTime? Date)>> Versions)>();
        var divergencesDefender = new List<(string Fichier, List<IGrouping<string, (string Machine, string Version, DateTime? Date)>> Versions)>();

        foreach (var (file, entries) in byDriver.OrderByDescending(e => e.Value.Count))
        {
            if (entries.Count < 2) continue;

            var oldOnes = entries.Where(e => e.Date is { } d && today - d > OldDriver).ToList();
            if (oldOnes.Count >= 2)
            {
                var oldest = oldOnes.Min(e => e.Date!.Value);
                var kb = DriverKnowledgeBase.Lookup(file);
                a.Correlations.Add(new Correlation
                {
                    Kind = "commun",
                    Severity = oldOnes.Count >= machines.Count / 2.0 ? "warn" : "info",
                    Title = Lang.T($"{oldOnes.Count} poste(s) sur {machines.Count} partagent le même pilote ancien : {file}", $"{oldOnes.Count} machine(s) out of {machines.Count} share the same old driver: {file}"),
                    Details = Lang.T($"Version la plus ancienne datée du {oldest:dd/MM/yyyy}", $"Oldest version dated {oldest:yyyy-MM-dd}")
                            + (kb is not null ? Lang.T($". Ce pilote appartient à {kb.Owner}. {kb.Context}", $". This driver belongs to {kb.Owner}. {kb.Context}") : Lang.T(". Ce pilote n'est pas documenté dans la base de FaultTracePC.", ". This driver is not documented in the FaultTracePC knowledge base."))
                            + Lang.T(" Un pilote identique sur plusieurs postes vient presque toujours de l'image de déploiement ou d'une installation groupée : la corriger une fois règle le problème partout.",
                                     " An identical driver on several machines almost always comes from the deployment image or a bulk installation: fixing it once solves the problem everywhere."),
                    Action = kb?.Fix ?? Lang.T("Identifier le logiciel ou le matériel associé, puis mettre à jour l'ensemble du parc en une opération.", "Identify the associated software or hardware, then update the whole fleet in a single operation."),
                    Machines = oldOnes.Select(e => e.Machine).Distinct().OrderBy(x => x).ToList(),
                });
            }

            // -----------------------------------------------------------
            // 2. Divergence de version — le parc a dérivé
            // -----------------------------------------------------------
            var versions = entries.Where(e => e.Version.Length > 0)
                                  .GroupBy(e => e.Version)
                                  .OrderByDescending(g => g.Count()).ToList();
            if (versions.Count >= 2 && entries.Count >= 3)
            {
                switch (Famille(file, versions.Select(g => g.Key)))
                {
                    case FamillePilote.Windows: divergencesWindows.Add((file, versions)); break;
                    case FamillePilote.Defender: divergencesDefender.Add((file, versions)); break;
                    default: a.Correlations.Add(Divergence(file, versions)); break;
                }
            }
        }

        // POINT 96 — constaté sur les rapports du parc du 12/10/2026 (88 cartes) et du
        // 19/10/2026 (175 cartes, dont 145 pour des pilotes de Windows). Les pilotes
        // livrés avec Windows changent TOUS ENSEMBLE à chaque mise à jour cumulative ;
        // ceux de Defender, avec sa plateforme. Une carte par fichier noyait les vrais
        // écarts — ceux des pilotes de constructeurs — sous un seul fait répété cent
        // fois. Regroupés en une carte par famille, à partir de DEUX fichiers : un seul
        // fichier garde sa carte, qui dit déjà tout.
        AjouterGroupe(a, divergencesWindows, FamillePilote.Windows);
        AjouterGroupe(a, divergencesDefender, FamillePilote.Defender);

        // ---------------------------------------------------------------
        // 3. Même code d'arrêt sur plusieurs postes
        // ---------------------------------------------------------------
        // CONSTATÉ le 10/12/2026 au rapport du parc : carte CRITIQUE « le même écran
        // bleu frappe 2 postes » pour deux écrans bleus de février et mai, que le
        // rapport de chaque poste disait lui-même « antérieurs à la période analysée :
        // rappelés ici, ils ne décident pas du verdict » (point 105) — le pilote mis
        // en cause avait été changé depuis. Le comparateur ne regardait pas les dates.
        // Désormais : CRITIQUE seulement si au moins deux postes l'ont eu PENDANT leur
        // période analysée ; sinon, une simple INFORMATION qui dit les dates.
        var byCode = machines
            .SelectMany(m => m.Summary.Bsods.Where(b => b.Code is not null)
                .Select(b => (m.Name, Code: b.Code!.Value, b.Time, Recent: DansLaPeriode(m.Summary, b))))
            .GroupBy(x => x.Code)
            .Where(g => g.Select(x => x.Name).Distinct().Count() >= 2);

        foreach (var g in byCode)
        {
            var names = g.Select(x => x.Name).Distinct().OrderBy(x => x).ToList();
            var recents = g.Where(x => x.Recent).Select(x => x.Name).Distinct().Count();
            if (recents >= 2)
            {
                a.Correlations.Add(new Correlation
                {
                    Kind = "commun",
                    Severity = "crit",
                    Title = Lang.T($"Le même écran bleu frappe {names.Count} postes : {BugCheckCatalog.NameOf(g.Key)}", $"The same blue screen hits {names.Count} machines: {BugCheckCatalog.NameOf(g.Key)}"),
                    Details = Lang.T($"Code 0x{g.Key:X8}, observé sur {names.Count} machines distinctes. ", $"Code 0x{g.Key:X8}, seen on {names.Count} distinct machines. ")
                            + Lang.T("Un code d'arrêt identique sur plusieurs postes désigne une cause partagée — pilote déployé en masse, mise à jour commune, ou modèle de matériel identique — et non un incident isolé.",
                                     "An identical stop code on several machines points to a shared cause — a mass-deployed driver, a common update, or the same hardware model — not an isolated incident."),
                    Action = Lang.T("Comparer les rapports de ces postes pour isoler ce qu'ils ont en commun et que les autres n'ont pas : ", "Compare these machines' reports to isolate what they share and the others do not: ")
                           + Lang.T("même pilote, même mise à jour récente, même modèle de machine.", "same driver, same recent update, same machine model."),
                    Machines = names,
                });
            }
            else
            {
                a.Correlations.Add(new Correlation
                {
                    Kind = "commun",
                    Severity = "info",
                    Title = Lang.T($"Un même écran bleu ancien sur {names.Count} postes : {BugCheckCatalog.NameOf(g.Key)}", $"The same old blue screen on {names.Count} machines: {BugCheckCatalog.NameOf(g.Key)}"),
                    Details = Lang.T($"Code 0x{g.Key:X8}. ", $"Code 0x{g.Key:X8}. ")
                            + DernieresDates(g.Select(x => (x.Name, x.Time)))
                            + PhraseAncien(recents),
                    Action = Lang.T("Rien à faire tant que cet écran bleu ne revient pas. S'il revient, comparer les rapports de ces postes.",
                                    "Nothing to do as long as this blue screen does not come back. If it does, compare these machines' reports."),
                    Machines = names,
                });
            }
        }

        // ---------------------------------------------------------------
        // 4. Même pilote incriminé sur plusieurs postes
        // ---------------------------------------------------------------
        // Même règle que le point 3 (10/12/2026) : critique seulement sur des
        // écrans bleus de la période analysée d'au moins deux postes.
        var bySuspect = machines
            .SelectMany(m => m.Summary.Bsods.Where(b => !string.IsNullOrEmpty(b.Driver))
                .Select(b => (m.Name, Driver: b.Driver!, b.Time, Recent: DansLaPeriode(m.Summary, b))))
            .GroupBy(x => x.Driver, StringComparer.OrdinalIgnoreCase)
            .Where(g => g.Select(x => x.Name).Distinct().Count() >= 2);

        foreach (var g in bySuspect)
        {
            var names = g.Select(x => x.Name).Distinct().OrderBy(x => x).ToList();
            var recents = g.Where(x => x.Recent).Select(x => x.Name).Distinct().Count();
            var kb = DriverKnowledgeBase.Lookup(g.Key);
            if (recents >= 2)
            {
                a.Correlations.Add(new Correlation
                {
                    Kind = "commun",
                    Severity = "crit",
                    Title = Lang.T($"Le pilote {g.Key} est mis en cause sur {names.Count} postes", $"Driver {g.Key} is implicated on {names.Count} machines"),
                    Details = (kb is not null ? $"{kb.Owner} — {kb.Context} " : "")
                            + Lang.T("L'analyse symbolique le désigne sur plusieurs machines : ce n'est plus une coïncidence.", "Symbolic analysis names it on several machines: this is no longer a coincidence."),
                    Action = kb?.Fix ?? Lang.T("Mettre ce pilote à jour sur l'ensemble du parc, ou retirer le logiciel qui l'installe.", "Update this driver across the whole fleet, or remove the software that installs it."),
                    Machines = names,
                });
            }
            else
            {
                a.Correlations.Add(new Correlation
                {
                    Kind = "commun",
                    Severity = "info",
                    Title = Lang.T($"Le pilote {g.Key} a été mis en cause autrefois sur {names.Count} postes", $"Driver {g.Key} was implicated in the past on {names.Count} machines"),
                    Details = (kb is not null ? $"{kb.Owner} — {kb.Context} " : "")
                            + DernieresDates(g.Select(x => (x.Name, x.Time)))
                            + PhraseAncien(recents),
                    Action = Lang.T("Vérifier que ce pilote a été mis à jour depuis ; rien d'autre à faire tant que ces écrans bleus ne reviennent pas.",
                                    "Check that this driver has been updated since; nothing else to do as long as these blue screens do not come back."),
                    Machines = names,
                });
            }
        }

        // ---------------------------------------------------------------
        // 5. Même modèle de disque en dégradation
        // ---------------------------------------------------------------
        var byDisk = machines
            .SelectMany(m => m.Summary.Disks
                .Where(d => (d.BadSectors ?? 0) > 0 || d.Health.IsDegraded())
                .Select(d => (m.Name, d.Model)))
            .Where(x => !string.IsNullOrWhiteSpace(x.Model))
            .GroupBy(x => x.Model, StringComparer.OrdinalIgnoreCase)
            .Where(g => g.Select(x => x.Name).Distinct().Count() >= 2);

        foreach (var g in byDisk)
        {
            var names = g.Select(x => x.Name).Distinct().OrderBy(x => x).ToList();
            a.Correlations.Add(new Correlation
            {
                Kind = "commun",
                Severity = "crit",
                Title = Lang.T($"Le modèle de disque {g.Key} se dégrade sur {names.Count} postes", $"Drive model {g.Key} is degrading on {names.Count} machines"),
                Details = Lang.T("Plusieurs exemplaires du même modèle montrent des secteurs défectueux ou un état de santé dégradé. ", "Several units of the same model show bad sectors or a degraded health status. ")
                        + Lang.T("Un modèle qui faiblit en série relève du défaut de série ou d'un lot arrivé en fin de vie au même moment, pas de la malchance.",
                                 "A model failing in series points to a batch defect or a batch reaching end of life at the same time, not to bad luck."),
                Action = Lang.T("Sauvegarder ces postes en priorité, vérifier l'existence d'une mise à jour de firmware chez le fabricant, et anticiper le remplacement des autres exemplaires du même modèle avant qu'ils ne lâchent à leur tour.",
                                "Back up these machines first, check whether the manufacturer has a firmware update, and plan the replacement of the other units of the same model before they fail in turn."),
                Machines = names,
            });
        }

        // ---------------------------------------------------------------
        // 5 bis. Erreurs matérielles (WHEA) sur plusieurs postes — POINT 99, lot 99a
        //
        // Constaté sur les rapports du parc des 12/10 et 19/10/2026 : quatre postes
        // d'une même série signalaient des erreurs WHEA corrigées sur un lien PCI
        // Express, chacune sur sa carte, et rien ne les rapprochait. Le nombre
        // d'erreurs WHEA est dans le résumé depuis avant la 1.8.1 : cette carte vaut
        // donc dès aujourd'hui pour tout le parc, sans réinstaller les postes.
        // ---------------------------------------------------------------
        var avecWhea = machines.Where(m => m.Summary.WheaEvents > 0)
                               .OrderByDescending(m => m.Summary.WheaEvents)
                               .ThenBy(m => m.Name, StringComparer.OrdinalIgnoreCase)
                               .ToList();
        if (avecWhea.Count >= 2)
        {
            var liste = string.Join(", ", avecWhea.Select(m => m.Summary.WheaFatales > 0
                ? Lang.T($"{m.Name} ({m.Summary.WheaEvents}, dont {m.Summary.WheaFatales} fatale(s))", $"{m.Name} ({m.Summary.WheaEvents}, {m.Summary.WheaFatales} of them fatal)")
                : $"{m.Name} ({m.Summary.WheaEvents})"));
            int fatales = avecWhea.Sum(m => m.Summary.WheaFatales);
            a.Correlations.Add(new Correlation
            {
                Kind = "commun",   // pas-de-traduction : clé interne, lue par ParkReportGenerator.
                // Lot 99b : critique dès qu'une erreur est FATALE, à surveiller sinon.
                Severity = fatales > 0 ? "crit" : "warn",
                Title = Lang.T($"Erreurs matérielles (WHEA) sur {avecWhea.Count} postes sur {machines.Count}",
                               $"Hardware errors (WHEA) on {avecWhea.Count} machines out of {machines.Count}"),
                Details = Lang.T($"Nombre d'événements WHEA sur la période analysée de chaque poste : {liste}. ",
                                 $"Number of WHEA events over each machine's analysed period: {liste}. ")
                        + PointsCommunsWhea(avecWhea)
                        + Lang.T("Plusieurs postes qui signalent des erreurs matérielles sur la même période font chercher d'abord une cause commune — même modèle, même version de BIOS, même pilote de chipset — avant une panne propre à chacun. Le rapport de chaque poste dit quel composant est en cause.",
                                 "Several machines reporting hardware errors over the same period call for a shared cause first — same model, same BIOS version, same chipset driver — before a fault specific to each. Each machine's report says which component is involved."),
                Action = Lang.T("Comparer le modèle et la version du BIOS de ces postes. S'ils sont identiques, chercher chez le fabricant une mise à jour du BIOS ou du pilote de chipset, l'appliquer d'abord sur un seul poste, et comparer son nombre d'erreurs par jour avant et après.",
                                "Compare the model and BIOS version of these machines. If they are identical, look for a BIOS or chipset driver update from the manufacturer, apply it to one machine first, and compare its number of errors per day before and after."),
                Machines = avecWhea.Select(m => m.Name).OrderBy(x => x, StringComparer.OrdinalIgnoreCase).ToList(),
            });
        }

        PostesRestesEteints(machines, a);

        // ---------------------------------------------------------------
        // 6. Poste isolé qui accumule — là, c'est la machine
        // ---------------------------------------------------------------
        var avgCritical = machines.Average(m => m.Summary.CriticalFindings.Count);
        foreach (var m in machines.Where(m => m.Summary.CriticalFindings.Count >= 3
                                           && m.Summary.CriticalFindings.Count >= avgCritical * 2))
            a.Correlations.Add(new Correlation
            {
                Kind = "isolé",   // pas-de-traduction : clé interne, lue par ParkReportGenerator.
                Severity = "warn",
                Title = Lang.T($"{m.Name} concentre {m.Summary.CriticalFindings.Count} problèmes critiques, bien plus que le reste du parc", $"{m.Name} concentrates {m.Summary.CriticalFindings.Count} critical problems, far more than the rest of the fleet"),
                Details = Lang.T($"Moyenne du parc : {avgCritical:0.#} problème(s) critique(s) par poste. ", $"Fleet average: {avgCritical.ToString("0.#", Lang.Culture)} critical problem(s) per machine. ")
                        + Lang.T("Concernant ce poste : ", "On this machine: ") + string.Join(" · ", m.Summary.CriticalFindings.Take(5)) + ".",
                Action = Lang.T("Traiter cette machine individuellement : son problème lui est propre et ne se réglera pas par une action de parc.", "Treat this machine individually: its problem is its own and will not be solved by a fleet-wide action."),
                Machines = [m.Name],
            });

        // ---------------------------------------------------------------

        int crit = a.Correlations.Count(c => c.Severity == "crit");
        a.Summary = a.Correlations.Count == 0
            ? Lang.T($"Aucune corrélation entre les {machines.Count} postes analysés : les problèmes éventuels sont propres à chaque machine.", $"No correlation between the {machines.Count} machines analysed: any problems are specific to each machine.")
            : crit > 0
                ? Lang.T($"{crit} corrélation(s) critique(s) sur {machines.Count} postes : une même cause touche plusieurs machines, ", $"{crit} critical correlation(s) across {machines.Count} machines: one cause affects several machines, ")
                + Lang.T("et une seule action peut donc les corriger ensemble.", "so a single action can fix them together.")
                : Lang.T($"{a.Correlations.Count} point(s) de convergence relevés sur {machines.Count} postes, sans gravité immédiate.", $"{a.Correlations.Count} point(s) of convergence found across {machines.Count} machines, none immediately serious.");

        a.Correlations.Sort((x, y) => Rank(x.Severity).CompareTo(Rank(y.Severity)));
        return a;
    }

    /// <summary>
    /// Point 97, constaté le 12/10/2026 : un poste jamais analysé répond
    /// <c>{"available":false,…}</c>. Lu comme un résumé, cela donnait un format 0,
    /// et la console le comptait parmi les postes « écartés : résumé produit par
    /// une version antérieure » — six postes sur un parc de dix, faussement.
    /// Ici, la réponse de <c>/api/summary</c> est classée : résumé lisible, poste
    /// jamais analysé, format incompatible, ou réponse illisible.
    /// </summary>
    public static (ScanHistory.ScanSummary? Resume, MotifAbsence? Motif) LireReponse(string json)
    {
        if (ScanHistory.Lire(json) is { } resume) return (resume, null);
        try
        {
            using var doc = System.Text.Json.JsonDocument.Parse(json);
            if (doc.RootElement.ValueKind != System.Text.Json.JsonValueKind.Object)
                return (null, MotifAbsence.Illisible);
            foreach (var p in doc.RootElement.EnumerateObject())
                if (string.Equals(p.Name, "available", StringComparison.OrdinalIgnoreCase)
                    && p.Value.ValueKind == System.Text.Json.JsonValueKind.False)
                    return (null, MotifAbsence.JamaisAnalyse);
            return (null, MotifAbsence.FormatIncompatible);
        }
        catch { return (null, MotifAbsence.Illisible); }
    }

    /// <summary>Le motif d'absence, dit dans la langue en cours, avec ce qu'il faut faire.</summary>
    public static string TexteMotif(MotifAbsence motif) => motif switch
    {
        MotifAbsence.JamaisAnalyse => Lang.T("jamais analysé — lancer un diagnostic à distance", "never analysed — run a remote diagnosis"),
        MotifAbsence.FormatIncompatible => Lang.T("dernier diagnostic dans un format que cette console ne lit pas — mettre le poste et la console à la même version, puis relancer un diagnostic",
                                                  "last diagnosis in a format this console cannot read — bring the machine and the console to the same version, then run a new diagnosis"),
        MotifAbsence.Illisible => Lang.T("réponse illisible", "unreadable answer"),
        MotifAbsence.Refuse => Lang.T("demande refusée par le poste", "request refused by the machine"),
        MotifAbsence.Injoignable => Lang.T("injoignable", "unreachable"),
        _ => Lang.T("secret maître absent", "master secret missing"),
    };

    /// <summary>
    /// Point 97 : la phrase qui dit sur quels postes porte la comparaison. Sans
    /// elle, « 2 poste(s) sur 3 » se lisait « deux tiers du parc » alors qu'il
    /// s'agissait de 2 des 3 postes comparés, sur un parc de 10.
    /// </summary>
    public static string Perimetre(ParkAnalysis a)
    {
        var total = a.Compares.Count + a.NonCompares.Count;
        var texte = Lang.T($"Comparaison faite sur {a.Compares.Count} poste(s) sur {total}", $"Comparison made on {a.Compares.Count} machine(s) out of {total}")
                  + (a.Compares.Count > 0 ? Lang.T(" : ", ": ") + string.Join(", ", a.Compares) : "")
                  + ".";
        if (a.NonCompares.Count == 0) return texte;

        return texte
             + Lang.T($" Non comparés ({a.NonCompares.Count}) : ", $" Not compared ({a.NonCompares.Count}): ")
             + string.Join(Lang.T(" ; ", "; "), a.NonCompares
                   .OrderBy(p => p.Nom, StringComparer.OrdinalIgnoreCase)
                   .Select(p => $"{p.Nom} ({TexteMotif(p.Motif)})"))
             + Lang.T(". Les chiffres « N poste(s) sur M » ci-dessous comptent seulement les postes comparés.",
                      ". The “N machine(s) out of M” figures below count the compared machines only.");
    }

    /// <summary>
    /// Point 95, constaté le 12/10/2026 sur un rapport réel : la version
    /// « majoritaire » était la plus fréquente, et tous les autres postes étaient
    /// dits « en retard ». Le poste qui avait un mois de mises à jour Windows
    /// d'avance était ainsi désigné comme retardataire, et le conseil revenait à
    /// lui faire installer une version plus ancienne. Avec trois versions sur
    /// trois postes, la « majorité » dépendait de l'ordre de lecture.
    ///
    /// Désormais : si toutes les versions se comparent, les postes en retard sont
    /// ceux qui n'ont pas la PLUS RÉCENTE. Sinon, on ne désigne personne : on
    /// donne la répartition et on dit qu'il faut vérifier laquelle est à jour.
    /// </summary>
    private static Correlation Divergence(string file, List<IGrouping<string, (string Machine, string Version, DateTime? Date)>> versions)
    {
        var repartition = Lang.T("Répartition : ", "Spread: ")
            + string.Join(" · ", versions.Select(g => Lang.T($"{g.Key} sur {g.Count()} poste(s)", $"{g.Key} on {g.Count()} machine(s)")));
        var titre = Lang.T($"{file} existe en {versions.Count} versions différentes sur le parc", $"{file} exists in {versions.Count} different versions across the fleet");

        var numeros = versions.Select(g => (Groupe: g, Numero: NumeroDeVersion(g.Key))).ToList();
        if (numeros.All(x => x.Numero is not null))
        {
            var plusRecente = numeros.OrderByDescending(x => x.Numero).First();
            var enRetard = numeros.Where(x => x.Numero < plusRecente.Numero)
                                  .SelectMany(x => x.Groupe.Select(e => e.Machine))
                                  .Distinct().OrderBy(x => x).ToList();
            return new Correlation
            {
                Kind = "divergence",
                Severity = "info",
                Title = titre,
                Details = repartition
                        + Lang.T($". La plus récente est {plusRecente.Groupe.Key}, présente sur {plusRecente.Groupe.Count()} poste(s) ; les postes nommés ci-dessous ont une version plus ancienne.",
                                 $". The newest is {plusRecente.Groupe.Key}, found on {plusRecente.Groupe.Count()} machine(s); the machines named below have an older version."),
                Action = Lang.T($"Mettre à jour les postes en retard vers la version la plus récente ({plusRecente.Groupe.Key}), ", $"Update the lagging machines to the newest version ({plusRecente.Groupe.Key}), ")
                       + Lang.T("sauf si c'est justement cette version qui a introduit le problème — le rapport de chaque poste le dira.", "unless it is precisely this version that introduced the problem — each machine's own report will say."),
                Machines = enRetard,
            };
        }

        return new Correlation
        {
            Kind = "divergence",
            Severity = "info",
            Title = titre,
            Details = repartition
                    + Lang.T(". Ces numéros de version ne se comparent pas entre eux : le logiciel ne peut pas dire lequel est le plus récent.",
                             ". These version numbers cannot be compared with each other: the software cannot tell which one is the newest."),
            Action = Lang.T("Vérifier chez l'éditeur quelle version est la plus récente, puis aligner les autres postes dessus.",
                            "Check with the vendor which version is the newest, then bring the other machines in line with it."),
            Machines = versions.SelectMany(g => g.Select(e => e.Machine)).Distinct().OrderBy(x => x).ToList(),
        };
    }

    /// <summary>
    /// Point 99, lot 99b — ce que les postes en erreur WHEA ont en commun : modèle,
    /// version du BIOS, composant désigné. Ne dit que ce que les résumés MESURENT ;
    /// un poste plus ancien que la 1.9.0 n'envoie pas ces informations, et la phrase
    /// le dit au lieu de conclure sur une partie du parc.
    /// </summary>
    /// <summary>Point 126 — durée minimale d'une période éteinte pour être comparée aux autres postes.</summary>
    internal static readonly TimeSpan EteintMin = TimeSpan.FromHours(48);
    /// <summary>Point 126 — nombre minimal de JOURS où d'autres postes du même modèle ont démarré pendant cette période.</summary>
    internal const int JoursAutresMin = 2;

    /// <summary>
    /// POINT 126 (validé par l'auteur le 12/11/2026) — les postes restés éteints pendant
    /// que les autres postes du MÊME modèle démarraient, et ce qui les distingue d'eux.
    ///
    /// Constaté le 12/11/2026 : deux postes d'une salle de 32 postes identiques ne se
    /// rallumaient plus, et ne sont repartis qu'après plusieurs heures ou jours sans
    /// courant. Une panne qui survient poste éteint ne s'écrit nulle part ; mais un poste
    /// qui ne démarre plus pendant que ses voisins démarrent chaque jour, cela se voit — et
    /// la comparaison avec ces voisins est ce qui peut confirmer, ou écarter, un défaut
    /// commun. Seuils : au moins 48 heures éteint, et d'autres postes du même modèle
    /// démarrés au moins 2 jours différents pendant ce temps (un week-end ou des vacances,
    /// où tout le monde est éteint, ne comptent donc pas). La phrase reste prudente : un
    /// poste peut aussi, simplement, ne pas avoir été allumé.
    /// </summary>
    internal static void PostesRestesEteints(IReadOnlyList<MachineSummary> machines, ParkAnalysis a)
    {
        var touches = new List<(MachineSummary Poste, ScanHistory.PeriodeBreve Periode, int Autres)>();
        foreach (var m in machines.Where(x => x.Summary.Modele.Length > 0))
        {
            var memeModele = machines.Where(o => !ReferenceEquals(o, m)
                && o.Summary.Modele.Equals(m.Summary.Modele, StringComparison.OrdinalIgnoreCase)).ToList();
            var pire = m.Summary.PeriodesEteintes
                .Where(p => p.Debut is { } d && p.Fin - d >= EteintMin)
                .Select(p => (Periode: p,
                              Autres: memeModele.Where(o => o.Summary.PeriodesEteintes.Any(q => q.Fin > p.Debut && q.Fin < p.Fin)).ToList(),
                              Jours: memeModele.SelectMany(o => o.Summary.PeriodesEteintes)
                                               .Where(q => q.Fin > p.Debut && q.Fin < p.Fin)
                                               .Select(q => q.Fin.Date).Distinct().Count()))
                .Where(x => x.Jours >= JoursAutresMin)
                .OrderByDescending(x => x.Periode.Fin - x.Periode.Debut!.Value)
                .FirstOrDefault();
            if (pire.Periode is not null) touches.Add((m, pire.Periode, pire.Autres.Count));
        }
        if (touches.Count == 0) return;

        var lignes = touches.OrderBy(t => t.Poste.Name, StringComparer.OrdinalIgnoreCase).Select(t =>
        {
            var p = t.Periode;
            var fin = ArretsEtDemarrages.FinLisible(new PeriodeEteinte { Debut = p.Debut, Fin = p.Fin, FinDeSession = p.FinDeSession });
            return Lang.T(
                $"{t.Poste.Name} : éteint du {p.Debut:dd/MM à HH:mm} au {p.Fin:dd/MM à HH:mm} ({ArretsEtDemarrages.Duree(p.Fin - p.Debut!.Value)}), après : {fin} ; pendant ce temps, {t.Autres} autre(s) poste(s) du même modèle ont démarré",
                $"{t.Poste.Name}: off from {p.Debut:MM-dd HH:mm} to {p.Fin:MM-dd HH:mm} ({ArretsEtDemarrages.Duree(p.Fin - p.Debut!.Value)}), after: {fin}; meanwhile, {t.Autres} other machine(s) of the same model started");
        });

        var modele = touches[0].Poste.Summary.Modele;
        var nomsTouches = touches.Select(t => t.Poste.Name).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var autres = machines.Where(o => !nomsTouches.Contains(o.Name)
                                      && o.Summary.Modele.Equals(modele, StringComparison.OrdinalIgnoreCase)).ToList();

        a.Correlations.Add(new Correlation
        {
            Kind = touches.Count >= 2 ? "commun" : "isolé",   // pas-de-traduction : clé interne, lue par ParkReportGenerator.
            Severity = "warn",
            Title = touches.Count >= 2
                ? Lang.T($"{touches.Count} postes du même modèle sont restés éteints plusieurs jours pendant que les autres démarraient",
                         $"{touches.Count} machines of the same model stayed off for days while the others were starting")
                : Lang.T($"{touches[0].Poste.Name} est resté éteint plusieurs jours pendant que les autres postes du même modèle démarraient",
                         $"{touches[0].Poste.Name} stayed off for days while the other machines of the same model were starting"),
            Details = string.Join(Lang.T(" ; ", "; "), lignes) + ". "
                    + Lang.T("Soit ces postes n'ont pas été allumés, soit ils ne se sont pas allumés : une panne qui survient poste éteint ne s'écrit nulle part. ",
                             "Either these machines were not switched on, or they would not power on: a failure that happens while a machine is off is recorded nowhere. ")
                    + CeQuiLesDistingue(touches.Select(t => t.Poste).ToList(), autres),
            Action = Lang.T("Si ces postes ne se rallumaient pas : les signaler au fabricant (garantie) avec leurs rapports. Si un point distinctif est nommé ci-dessus, le corriger d'abord sur un seul poste et observer ; sinon, la piste va vers des exemplaires défaillants (alimentation, carte mère) plutôt que vers un réglage commun.",
                            "If these machines would not power on: report them to the manufacturer (warranty) with their reports. If a distinguishing point is named above, fix it on one machine first and watch; otherwise, the lead goes towards faulty units (power supply, motherboard) rather than a shared setting."),
            Machines = nomsTouches.OrderBy(x => x, StringComparer.OrdinalIgnoreCase).ToList(),
        });
    }

    /// <summary>
    /// Point 126 — ce que les postes touchés partagent et qu'aucun autre poste du même
    /// modèle n'a : version du BIOS, carte graphique et son pilote, composants désignés
    /// par les erreurs matérielles. Dit aussi, honnêtement, quand rien ne les distingue.
    /// </summary>
    internal static string CeQuiLesDistingue(List<MachineSummary> touches, List<MachineSummary> autres)
    {
        if (autres.Count == 0)
            return Lang.T("Aucun autre poste du même modèle n'a de résumé : pas de comparaison possible.",
                          "No other machine of the same model has a summary: no comparison possible.");

        var criteres = new (string Nom, Func<ScanHistory.ScanSummary, string> Valeur)[]
        {
            (Lang.T("version du BIOS", "BIOS version"), s => s.VersionBios),
            (Lang.T("carte graphique et pilote", "graphics card and driver"), s => s.CarteGraphique),
            (Lang.T("erreurs matérielles par composant", "hardware errors by component"),
             s => string.Join(", ", s.WheaComposants.OrderBy(x => x, StringComparer.OrdinalIgnoreCase))),
        };

        var distinctifs = new List<string>();
        var compares = new List<string>();
        foreach (var (nom, valeur) in criteres)
        {
            var vt = touches.Select(m => valeur(m.Summary)).ToList();
            var va = autres.Select(m => valeur(m.Summary)).Where(v => v.Length > 0).ToList();
            if (vt.Any(v => v.Length == 0) || va.Count == 0) continue; // inconnu d'un côté : on ne conclut pas
            compares.Add(nom);
            var communs = vt.Distinct(StringComparer.OrdinalIgnoreCase).ToList();
            if (communs.Count == 1 && !va.Contains(communs[0], StringComparer.OrdinalIgnoreCase))
                distinctifs.Add(Lang.T($"{nom} : {communs[0]} — les autres : {string.Join(" ; ", va.Distinct(StringComparer.OrdinalIgnoreCase))}",
                                       $"{nom}: {communs[0]} — the others: {string.Join("; ", va.Distinct(StringComparer.OrdinalIgnoreCase))}"));
        }

        if (distinctifs.Count > 0)
            return Lang.T($"Ce qui les distingue des {autres.Count} autre(s) poste(s) du même modèle : {string.Join(" ; ", distinctifs)}.",
                          $"What sets them apart from the {autres.Count} other machine(s) of the same model: {string.Join("; ", distinctifs)}.");
        return compares.Count == 0
            ? Lang.T("Les résumés ne permettent pas encore de les comparer aux autres postes du même modèle.",
                     "The summaries do not yet allow comparing them with the other machines of the same model.")
            : Lang.T($"Rien ne les distingue des {autres.Count} autre(s) poste(s) du même modèle sur : {string.Join(", ", compares)}.",
                     $"Nothing sets them apart from the {autres.Count} other machine(s) of the same model on: {string.Join(", ", compares)}.");
    }

    internal static string PointsCommunsWhea(List<MachineSummary> postes)
    {
        var phrase = "";
        var connus = postes.Where(m => m.Summary.Modele.Length > 0).ToList();
        if (connus.Count >= 2)
        {
            var modeles = connus.Select(m => m.Summary.Modele).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
            var bios = connus.Select(m => m.Summary.VersionBios).Where(v => v.Length > 0).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
            phrase += modeles.Count == 1
                ? Lang.T($"Même modèle pour les {connus.Count} postes dont il est connu : {modeles[0]}", $"Same model for the {connus.Count} machines where it is known: {modeles[0]}")
                  + (bios.Count == 1 ? Lang.T($", même version de BIOS ({bios[0]}). ", $", same BIOS version ({bios[0]}). ")
                     : bios.Count > 1 ? Lang.T($", mais {bios.Count} versions de BIOS différentes ({string.Join(", ", bios)}). ", $", but {bios.Count} different BIOS versions ({string.Join(", ", bios)}). ")
                     : ". ")
                : Lang.T($"Modèles différents : {string.Join(", ", modeles)}. ", $"Different models: {string.Join(", ", modeles)}. ");
        }

        var avecComposants = postes.Where(m => m.Summary.WheaComposants.Count > 0).ToList();
        if (avecComposants.Count >= 2)
        {
            var communs = avecComposants.Skip(1).Aggregate(
                new HashSet<string>(avecComposants[0].Summary.WheaComposants, StringComparer.OrdinalIgnoreCase),
                (acc, m) => { acc.IntersectWith(m.Summary.WheaComposants); return acc; });
            if (communs.Count > 0)
                phrase += Lang.T($"Même composant mis en cause sur ces postes : {string.Join(", ", communs.OrderBy(x => x, StringComparer.OrdinalIgnoreCase))}. ",
                                 $"Same component involved on these machines: {string.Join(", ", communs.OrderBy(x => x, StringComparer.OrdinalIgnoreCase))}. ");
        }

        // Constaté le 19/10/2026 au premier rapport du parc en 1.9.0 : un poste DÉJÀ
        // en 1.9.0 manquait encore, parce que son dernier diagnostic datait d'avant.
        // L'ancienne phrase (« seuls les postes en 1.9.0 les transmettent ») était donc
        // fausse pour lui. Ce qui compte est la version qui a fait le DIAGNOSTIC : on
        // nomme les postes concernés et on dit quoi faire.
        var sansModele = postes.Where(m => m.Summary.Modele.Length == 0).Select(m => m.Name).OrderBy(x => x, StringComparer.OrdinalIgnoreCase).ToList();
        if (sansModele.Count > 0)
            phrase += Lang.T($"Modèle et composant inconnus pour {string.Join(", ", sansModele)} : ils ne figurent que dans un diagnostic fait avec la 1.9.0 ou plus — relancer un diagnostic à distance sur ce(s) poste(s). ",
                             $"Model and component unknown for {string.Join(", ", sansModele)}: they only appear in a diagnosis made with 1.9.0 or later — run a remote diagnosis again on these machine(s). ");
        return phrase;
    }

    internal enum FamillePilote { Constructeur, Windows, Defender }

    /// <summary>
    /// Point 96. Famille d'un pilote, reconnue à ce que Windows en dit lui-même :
    /// la mention « WinBuild » que portent les versions des fichiers livrés avec
    /// Windows (« 10.0.26100.9549 (WinBuild.160101.0800) ») ; pour Defender, un nom
    /// en « Wd » et une version de plateforme « 4.18.x » (WdFilter, WdBoot,
    /// WdNisDrv…). Tout le reste est un pilote de constructeur et garde sa carte.
    /// </summary>
    internal static FamillePilote Famille(string fichier, IEnumerable<string> versions)
    {
        var liste = versions.ToList();
        if (liste.Any(v => v.Contains("(WinBuild.", StringComparison.OrdinalIgnoreCase)))
            return FamillePilote.Windows;
        if (fichier.StartsWith("Wd", StringComparison.OrdinalIgnoreCase)
            && liste.All(v => v.TrimStart().StartsWith("4.18.", StringComparison.Ordinal)))
            return FamillePilote.Defender;
        // KslD.sys est aussi un pilote de Defender (déjà nommé comme tel au rapport du
        // 12/10/2026), mais son nom ne commence pas par « Wd » et sa version non plus
        // par 4.18 : constaté seul sur sa carte au rapport du parc du 19/10/2026 au soir.
        if (fichier.Equals("KslD.sys", StringComparison.OrdinalIgnoreCase))
            return FamillePilote.Defender;
        return FamillePilote.Constructeur;
    }

    /// <summary>Postes dont la version de ce fichier est plus ancienne que la plus récente observée — vide si les versions ne se comparent pas.</summary>
    private static List<string> EnRetard(List<IGrouping<string, (string Machine, string Version, DateTime? Date)>> versions)
    {
        var numeros = versions.Select(g => (Groupe: g, Numero: NumeroDeVersion(g.Key))).ToList();
        if (!numeros.All(x => x.Numero is not null)) return new();
        var max = numeros.Max(x => x.Numero)!;
        return numeros.Where(x => x.Numero < max).SelectMany(x => x.Groupe.Select(e => e.Machine)).Distinct().ToList();
    }

    private static void AjouterGroupe(ParkAnalysis a,
        List<(string Fichier, List<IGrouping<string, (string Machine, string Version, DateTime? Date)>> Versions)> groupe,
        FamillePilote famille)
    {
        if (groupe.Count == 0) return;
        if (groupe.Count == 1) { a.Correlations.Add(Divergence(groupe[0].Fichier, groupe[0].Versions)); return; }

        // Pour chaque poste : sur combien de ces fichiers il est en retard.
        var retards = groupe.SelectMany(d => EnRetard(d.Versions))
                            .GroupBy(m => m, StringComparer.OrdinalIgnoreCase)
                            .OrderByDescending(g => g.Count()).ThenBy(g => g.Key, StringComparer.OrdinalIgnoreCase)
                            .ToList();
        var fichiers = groupe.Select(d => d.Fichier).OrderBy(f => f, StringComparer.OrdinalIgnoreCase).ToList();
        var exemples = string.Join(", ", fichiers.Take(5)) + (fichiers.Count > 5 ? Lang.T($" et {fichiers.Count - 5} autre(s)", $" and {fichiers.Count - 5} more") : "");
        var postes = retards.Count == 0
            ? Lang.T(" Les numéros de version ne permettent pas de dire quel poste est en retard.", " The version numbers do not tell which machine is behind.")
            : Lang.T(" Postes en retard sur au moins un de ces fichiers : ", " Machines behind on at least one of these files: ")
              + string.Join(", ", retards.Select(g => Lang.T($"{g.Key} ({g.Count()} fichier(s))", $"{g.Key} ({g.Count()} file(s))"))) + ".";

        bool windows = famille == FamillePilote.Windows;
        a.Correlations.Add(new Correlation
        {
            Kind = "divergence",
            Severity = "info",
            Title = windows
                ? Lang.T($"{fichiers.Count} pilotes de Windows en versions différentes : le niveau de mise à jour de Windows n'est pas le même partout",
                         $"{fichiers.Count} Windows drivers in different versions: Windows is not at the same update level everywhere")
                : Lang.T($"{fichiers.Count} pilotes de Microsoft Defender en versions différentes : la plateforme Defender n'est pas la même partout",
                         $"{fichiers.Count} Microsoft Defender drivers in different versions: the Defender platform is not the same everywhere"),
            Details = (windows
                ? Lang.T("Ces pilotes sont livrés avec Windows et changent tous ensemble à chaque mise à jour cumulative : un écart sur l'un est un écart sur tous, une seule carte le dit. ",
                         "These drivers ship with Windows and all change together with each cumulative update: a gap on one is a gap on all, so a single card says it. ")
                : Lang.T("Ces pilotes appartiennent à l'antivirus de Windows et changent ensemble quand sa plateforme se met à jour : une seule carte le dit. ",
                         "These drivers belong to the Windows antivirus and change together when its platform updates: a single card says it. "))
                + Lang.T($"Fichiers concernés : {exemples}.", $"Files involved: {exemples}.")
                + postes,
            Action = windows
                ? Lang.T("Installer les mises à jour de Windows sur les postes nommés : leurs pilotes suivront. Un poste en retard sur quelques fichiers seulement a souvent une mise à jour facultative non installée.",
                         "Install the Windows updates on the machines named: their drivers will follow. A machine behind on only a few files often has an optional update not installed.")
                : Lang.T("Vérifier que Windows Update s'applique sur les postes nommés : c'est par lui que la plateforme Defender se met à jour.",
                         "Check that Windows Update is applied on the machines named: that is how the Defender platform gets updated."),
            Machines = retards.Select(g => g.Key).OrderBy(x => x, StringComparer.OrdinalIgnoreCase).ToList(),
        });
    }

    /// <summary>
    /// Le numéro en tête d'une version de fichier : « 10.0.26100.9549 (WinBuild…) »,
    /// « 6.0.8923.1 built by: WinDDK », « 4.18.26080.4 (empreinte) ». Null si la
    /// chaîne ne commence pas par un numéro à deux à quatre parties.
    /// </summary>
    internal static Version? NumeroDeVersion(string texte)
    {
        var m = System.Text.RegularExpressions.Regex.Match(texte ?? "", @"^\s*(\d+(?:\.\d+){1,3})");
        return m.Success && Version.TryParse(m.Groups[1].Value, out var v) ? v : null;
    }

    private static int Rank(string severity) => severity switch { "crit" => 0, "warn" => 1, _ => 2 };

    /// <summary>Le résumé stocke « version|aaaa-mm-jj » ; on le redécompose.</summary>
    private static (string Version, DateTime? Date) Unpack(string packed)
    {
        var parts = (packed ?? "").Split('|');
        var version = parts.Length > 0 ? parts[0].Trim() : "";
        // InvariantCulture explicite : cette valeur est ÉCRITE par une machine et
        // RELUE par une autre. Un poste dont les paramètres régionaux diffèrent de
        // ceux de la console ne doit pas disparaître silencieusement du comparateur.
        DateTime? date = parts.Length > 1 && DateTime.TryParse(
            parts[1], System.Globalization.CultureInfo.InvariantCulture,
            System.Globalization.DateTimeStyles.None, out var d) ? d : null;
        return (version, date);
    }
}

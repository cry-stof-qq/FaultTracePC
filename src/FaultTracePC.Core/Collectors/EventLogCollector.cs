using System.Diagnostics.Eventing.Reader;
using System.Text.RegularExpressions;

namespace FaultTracePC.Core.Collectors;

/// <summary>
/// Interroge le journal d'événements Windows de façon ciblée (requêtes XPath par
/// fournisseur/ID) plutôt que de balayer tout le journal : rapide et léger.
/// </summary>
public sealed class EventLogCollector
{
    private readonly List<string> _errors;

    /// <summary>
    /// Nombre maximum d'événements chargés PAR REQUÊTE.
    ///
    /// POURQUOI CE NOMBRE SE DIT AU LIEU DE RESTER CACHÉ
    /// Une machine a rapporté « Erreurs disque répétées (500) » : 500 n'était pas
    /// un comptage, c'était ce plafond atteint. Un chiffre rond présenté comme une
    /// mesure trompe sur la gravité — dans les deux sens, car le vrai total peut
    /// être 501 comme 40 000. Quand la limite est atteinte, la catégorie est notée
    /// dans <see cref="CategoriesTronquees"/> et le rapport écrit « au moins ».
    /// </summary>
    public const int MaxEvenementsParRequete = 500;

    /// <summary>
    /// Catégories dont au moins une requête a atteint <see cref="MaxEvenementsParRequete"/>.
    /// Pour celles-là, le nombre d'événements collectés est un plancher, pas un total.
    /// </summary>
    public HashSet<EventCategory> CategoriesTronquees { get; } = new();

    public EventLogCollector(List<string> errors) => _errors = errors;

    public List<WinEvent> Collect(int days)
    {
        var events = new List<WinEvent>();
        long ms = (long)TimeSpan.FromDays(days).TotalMilliseconds;

        // --- Journal Système -------------------------------------------------
        Collect(events, "System", $"*[System[Provider[@Name='Microsoft-Windows-WER-SystemErrorReporting'] and (EventID=1001) and TimeCreated[timediff(@SystemTime) <= {ms}]]]", EventCategory.Bsod);
        Collect(events, "System", $"*[System[Provider[@Name='Microsoft-Windows-Kernel-Power'] and (EventID=41) and TimeCreated[timediff(@SystemTime) <= {ms}]]]", EventCategory.PowerLoss);
        Collect(events, "System", $"*[System[Provider[@Name='EventLog'] and (EventID=6008) and TimeCreated[timediff(@SystemTime) <= {ms}]]]", EventCategory.UnexpectedShutdown);
        // Point 124 — constaté le 12/11/2026 sur un poste du parc : un événement WHEA-Logger
        // n° 3 de niveau INFORMATION (« Un événement matériel s'est produit ») était compté
        // comme une erreur matérielle, et faisait passer 18 erreurs corrigées en carte
        // critique. Seuls les niveaux critique, erreur et avertissement sont des erreurs.
        Collect(events, "System", $"*[System[Provider[@Name='Microsoft-Windows-WHEA-Logger'] and (Level=1 or Level=2 or Level=3) and TimeCreated[timediff(@SystemTime) <= {ms}]]]", EventCategory.Whea);
        Collect(events, "System", $"*[System[Provider[@Name='Display'] and (EventID=4101) and TimeCreated[timediff(@SystemTime) <= {ms}]]]", EventCategory.Tdr);
        Collect(events, "System", $"*[System[(Provider[@Name='disk'] or Provider[@Name='Ntfs'] or Provider[@Name='volmgr'] or Provider[@Name='stornvme'] or Provider[@Name='storahci'] or Provider[@Name='iaStorA'] or Provider[@Name='iaStorAC']) and (Level=1 or Level=2 or Level=3) and TimeCreated[timediff(@SystemTime) <= {ms}]]]", EventCategory.DiskError);
        Collect(events, "System", $"*[System[Provider[@Name='Service Control Manager'] and (EventID=7000 or EventID=7001 or EventID=7031 or EventID=7034) and TimeCreated[timediff(@SystemTime) <= {ms}]]]", EventCategory.ServiceFailure);
        Collect(events, "System", $"*[System[Provider[@Name='Microsoft-Windows-MemoryDiagnostics-Results'] and TimeCreated[timediff(@SystemTime) <= {ms}]]]", EventCategory.MemoryDiag);
        Collect(events, "System", $"*[System[Provider[@Name='Microsoft-Windows-WindowsUpdateClient'] and (EventID=19 or EventID=20) and TimeCreated[timediff(@SystemTime) <= {ms}]]]", EventCategory.WindowsUpdate);
        // Saturation de la mémoire virtuelle : Windows nomme les processus les plus gourmands.
        Collect(events, "System", $"*[System[Provider[@Name='Microsoft-Windows-Resource-Exhaustion-Detector'] and (EventID=2004) and TimeCreated[timediff(@SystemTime) <= {ms}]]]", EventCategory.ResourceExhaustion);

        // --- Journal Application --------------------------------------------
        Collect(events, "Application", $"*[System[Provider[@Name='Application Error'] and (EventID=1000) and TimeCreated[timediff(@SystemTime) <= {ms}]]]", EventCategory.AppCrash);
        Collect(events, "Application", $"*[System[Provider[@Name='Application Hang'] and (EventID=1002) and TimeCreated[timediff(@SystemTime) <= {ms}]]]", EventCategory.AppHang);
        Collect(events, "Application", $"*[System[Provider[@Name='.NET Runtime'] and (EventID=1026) and TimeCreated[timediff(@SystemTime) <= {ms}]]]", EventCategory.AppCrash);

        return events.OrderByDescending(e => e.TimeLocal).ToList();
    }

    /// <summary>
    /// POINT 109 — heures des arrêts de Windows (EventLog 6006) sur la période. Un
    /// simple repère horaire, voir <see cref="DiagnosticReport.ArretsDeWindows"/>.
    /// En cas d'échec de lecture, liste vide : aucun échec de service n'est alors
    /// mis à part, ce qui revient au comportement d'avant.
    /// </summary>
    public List<DateTime> ArretsDeWindows(int days)
    {
        var heures = new List<DateTime>();
        long ms = (long)TimeSpan.FromDays(days).TotalMilliseconds;
        try
        {
            var query = new EventLogQuery("System", PathType.LogName,
                $"*[System[Provider[@Name='EventLog'] and (EventID=6006) and TimeCreated[timediff(@SystemTime) <= {ms}]]]") { ReverseDirection = true };
            using var reader = new EventLogReader(query);
            for (EventRecord? rec = reader.ReadEvent(); rec is not null && heures.Count < MaxEvenementsParRequete * 4; rec = reader.ReadEvent())
                using (rec)
                    if (rec.TimeCreated is DateTime t) heures.Add(t.ToLocalTime());
        }
        catch (EventLogNotFoundException) { /* journal absent : ignoré */ }
        catch (Exception ex)
        {
            _errors.Add(Lang.T($"Journal System (arrêts de Windows) : {ex.Message}", $"System log (Windows shutdowns): {ex.Message}"));
        }
        return heures;
    }

    /// <summary>
    /// POINT 125 — démarrages, arrêts et mises en veille sur la période (voir
    /// <see cref="EvenementAlimentation"/>). Lus à part des événements du rapport : ce
    /// ne sont pas des incidents, mais la trame qui dit quand le poste a tourné. En cas
    /// d'échec de lecture, liste vide : la section du rapport ne dira alors rien.
    /// </summary>
    public List<EvenementAlimentation> ArretsEtDemarrages(int days)
    {
        var liste = new List<EvenementAlimentation>();
        long ms = (long)TimeSpan.FromDays(days).TotalMilliseconds;
        var xpath = "*[System[("
                  + "(Provider[@Name='Microsoft-Windows-Kernel-General'] and (EventID=12 or EventID=13)) or "
                  + "(Provider[@Name='Microsoft-Windows-Kernel-Boot'] and EventID=27) or "
                  + "(Provider[@Name='User32'] and EventID=1074) or "
                  + "(Provider[@Name='EventLog'] and (EventID=6006 or EventID=6008)) or "
                  + "(Provider[@Name='Microsoft-Windows-Kernel-Power'] and (EventID=41 or EventID=42 or EventID=107))"
                  + $") and TimeCreated[timediff(@SystemTime) <= {ms}]]]";
        try
        {
            var query = new EventLogQuery("System", PathType.LogName, xpath) { ReverseDirection = true };
            using var reader = new EventLogReader(query);
            for (EventRecord? rec = reader.ReadEvent(); rec is not null && liste.Count < MaxEvenementsParRequete * 4; rec = reader.ReadEvent())
                using (rec)
                {
                    if (rec.TimeCreated is not DateTime t) continue;
                    var e = new EvenementAlimentation { Heure = t.ToLocalTime(), Source = rec.ProviderName ?? "", Id = rec.Id };
                    try
                    {
                        var p = rec.Properties;
                        if (rec.Id == 27 && p.Count > 0)
                            e.TypeDemarrage = Convert.ToInt32(p[0].Value, System.Globalization.CultureInfo.InvariantCulture);
                        else if (rec.Id == 1074 && p.Count >= 7)
                        {
                            e.Processus = Convert.ToString(p[0].Value)?.Trim();
                            e.Action = Convert.ToString(p[4].Value)?.Trim();
                            e.Compte = Convert.ToString(p[6].Value)?.Trim();
                        }
                    }
                    catch { /* détail best-effort : l'heure et le numéro suffisent */ }
                    liste.Add(e);
                }
        }
        catch (EventLogNotFoundException) { /* journal absent : ignoré */ }
        catch (Exception ex)
        {
            _errors.Add(Lang.T($"Journal System (démarrages et arrêts) : {ex.Message}", $"System log (startups and shutdowns): {ex.Message}"));
        }
        // Point 136 : après un redémarrage inattendu, le dernier signe de vie du poste.
        var debutFenetre = DateTime.Now - TimeSpan.FromDays(days);
        return Analysis.ArretsEtDemarrages.AvecSignesDeVie(liste, limite => DernierEvenementAvant(limite, debutFenetre));
    }

    /// <summary>
    /// POINT 136 — heure du dernier événement écrit dans les journaux System et Application
    /// avant <paramref name="limite"/> (heure locale), sans remonter avant
    /// <paramref name="debutFenetre"/> ; null si rien. Les événements Kernel-Boot sont sautés :
    /// ils appartiennent au démarrage suivant, même datés un peu avant. Une requête par
    /// redémarrage inattendu, qui ne lit que quelques événements : légère.
    /// </summary>
    private static DateTime? DernierEvenementAvant(DateTime limite, DateTime debutFenetre)
    {
        var utc = limite.ToUniversalTime().ToString("yyyy-MM-dd'T'HH:mm:ss.fff'Z'", System.Globalization.CultureInfo.InvariantCulture);
        DateTime? meilleur = null;
        foreach (var journal in new[] { "System", "Application" })
        {
            try
            {
                var query = new EventLogQuery(journal, PathType.LogName, $"*[System[TimeCreated[@SystemTime < '{utc}']]]") { ReverseDirection = true };
                using var reader = new EventLogReader(query);
                int lus = 0;
                for (EventRecord? rec = reader.ReadEvent(); rec is not null && lus < 20; rec = reader.ReadEvent(), lus++)
                    using (rec)
                    {
                        if (rec.TimeCreated is not DateTime t) continue;
                        if ((rec.ProviderName ?? "").EndsWith("Kernel-Boot", StringComparison.OrdinalIgnoreCase)) continue;
                        var local = t.ToLocalTime();
                        if (local >= debutFenetre && local < limite && (meilleur is null || local > meilleur)) meilleur = local;
                        break;
                    }
            }
            catch { /* journal illisible : la période garde son début d'avant */ }
        }
        return meilleur;
    }

    private void Collect(List<WinEvent> target, string logName, string xpath, EventCategory category)
    {
        try
        {
            var query = new EventLogQuery(logName, PathType.LogName, xpath) { ReverseDirection = true };
            using var reader = new EventLogReader(query);
            int count = 0;
            for (EventRecord? rec = reader.ReadEvent(); rec is not null; rec = reader.ReadEvent())
            {
                using (rec)
                {
                    if (++count > MaxEvenementsParRequete)
                    {
                        // Garde-fou : on ne charge jamais plus que ce plafond par requête.
                        // On retient QUE la coupe a eu lieu, pour que le rapport ne
                        // présente pas le plafond comme un décompte.
                        CategoriesTronquees.Add(category);
                        break;
                    }
                    target.Add(ToWinEvent(rec, logName, category));
                }
            }
        }
        catch (EventLogNotFoundException) { /* journal absent : ignoré */ }
        catch (Exception ex)
        {
            _errors.Add(Lang.T($"Journal {logName} ({category}) : {ex.Message}", $"Log {logName} ({category}): {ex.Message}"));
        }
    }

    private static WinEvent ToWinEvent(EventRecord rec, string logName, EventCategory category)
    {
        var e = new WinEvent
        {
            TimeLocal = rec.TimeCreated?.ToLocalTime() ?? DateTime.MinValue,
            LogName = logName,
            Provider = rec.ProviderName ?? "",
            EventId = rec.Id,
            Category = category,
        };

        try { e.Level = rec.LevelDisplayName ?? ""; } catch { e.Level = ""; }

        string message = "";
        try { message = rec.FormatDescription() ?? ""; } catch { /* description indisponible */ }
        e.Message = Truncate(message, 600);

        try { ExtractDetails(rec, e, message); }
        catch { /* l'extraction fine est best-effort */ }

        return e;
    }

    private static readonly Regex HexRx = new(@"0x[0-9a-fA-F]{8,16}", RegexOptions.Compiled);
    private static readonly Regex DumpPathRx = new(@"[A-Za-z]:\\[^\r\n""]+?\.(?:dmp|DMP)", RegexOptions.Compiled);
    private static readonly Regex BugcheckCodeXmlRx = new(@"BugcheckCode[""']>(\d+)<", RegexOptions.Compiled);

    /// <summary>
    /// Triplet bus:appareil:fonction d'un événement WHEA, par exemple « 0x0:0x1:0x0 ».
    /// On le reconnaît à sa FORME et non au libellé qui le précède : celui-ci est
    /// traduit par Windows, la forme ne l'est pas.
    /// </summary>
    private static readonly Regex WheaBdfRx = new(@"0x[0-9A-Fa-f]{1,4}:0x[0-9A-Fa-f]{1,4}:0x[0-9A-Fa-f]{1,4}", RegexOptions.Compiled);

    /// <summary>
    /// Noms de composants WHEA. Windows traduit les étiquettes du message, mais pas
    /// ces valeurs : elles viennent de la spécification et restent en anglais dans
    /// un journal français. L'ordre compte — « PCI Express Root Port » doit être
    /// testé avant « PCI Express Device », dont il contient le préfixe.
    /// </summary>
    private static readonly string[] ComposantsWhea =
    {
        "PCI Express Root Port", "PCI Express Endpoint", "PCI Express Device",
        "Processor Core", "Cache Hierarchy", "Memory Controller",
        "Platform Security Processor", "Generic Component",
    };

    private static void ExtractDetails(EventRecord rec, WinEvent e, string message)
    {
        switch (e.Category)
        {
            case EventCategory.Bsod:
            {
                // Événement 1001 : "La vérification d'erreur était : 0x00000133 (0x…, 0x…, 0x…, 0x…)"
                var hexes = HexRx.Matches(message).Select(m => m.Value).ToList();
                if (hexes.Count == 0 && rec.Properties.Count > 0)
                    hexes = HexRx.Matches(string.Join(" ", rec.Properties.Select(p => p.Value?.ToString() ?? "")))
                                 .Select(m => m.Value).ToList();
                if (hexes.Count >= 1) e.Extracted["BugCheckCode"] = hexes[0];
                if (hexes.Count >= 5) e.Extracted["Parameters"] = string.Join(", ", hexes.Skip(1).Take(4));

                var dump = DumpPathRx.Match(message);
                if (!dump.Success && rec.Properties.Count >= 2)
                    dump = DumpPathRx.Match(rec.Properties[1].Value?.ToString() ?? "");
                if (dump.Success) e.Extracted["DumpPath"] = dump.Value;
                break;
            }
            case EventCategory.Whea:
                ExtraireWhea(e, message);
                break;

            case EventCategory.PowerLoss:
            {
                // Kernel-Power 41 : BugcheckCode=0 → coupure brute (pas de BSOD enregistré).
                var xml = rec.ToXml();
                var m = BugcheckCodeXmlRx.Match(xml);
                if (m.Success) e.Extracted["BugcheckCode"] = m.Groups[1].Value;
                break;
            }
            case EventCategory.AppCrash when string.Equals(rec.ProviderName, "Application Error", StringComparison.OrdinalIgnoreCase):
            {
                // EventData 1000 : [0]=application, [1]=sa version, [3]=module fautif, [6]=code exception
                var p = rec.Properties;
                if (p.Count > 0) e.Extracted["App"] = p[0].Value?.ToString() ?? "";
                if (p.Count > 1) e.Extracted["AppVersion"] = p[1].Value?.ToString() ?? "";
                if (p.Count > 3) e.Extracted["Module"] = p[3].Value?.ToString() ?? "";
                if (p.Count > 6) e.Extracted["ExceptionCode"] = p[6].Value?.ToString() ?? "";
                break;
            }
            case EventCategory.AppCrash when string.Equals(rec.ProviderName, ".NET Runtime", StringComparison.OrdinalIgnoreCase):
            {
                // POINT 113. L'événement 1026 n'a qu'une donnée : un texte dont la
                // première ligne nomme l'application (« Application: X.exe »). Sans ce
                // nom, chaque 1026 était rangé sous « (inconnue) » — constaté le
                // 21/10/2026 : 33 plantages comptés une seconde fois.
                var texte = rec.Properties.Count > 0 ? rec.Properties[0].Value?.ToString() ?? "" : "";
                if ((NomApplicationDotNet(texte) ?? NomApplicationDotNet(message)) is { } app)
                    e.Extracted["App"] = app;
                break;
            }
            case EventCategory.ServiceFailure when string.Equals(rec.ProviderName, "Service Control Manager", StringComparison.OrdinalIgnoreCase):
            {
                // Les quatre identifiants collectés (7000, 7001, 7031, 7034) portent tous
                // le service en premier paramètre. On le lit DANS LES DONNÉES de
                // l'événement, jamais dans sa phrase : le message est traduit, l'ordre
                // des paramètres non.
                //
                // C'est le nom D'AFFICHAGE du service, pas son nom court : c'est celui
                // que Windows montre dans services.msc, donc celui que l'utilisateur
                // retrouvera. Il ne convient PAS à sc.exe, qui attend le nom court —
                // d'où une recommandation qui renvoie à services.msc et pas à une ligne
                // de commande qui échouerait.
                if (rec.Properties.Count > 0)
                    e.Extracted["Service"] = rec.Properties[0].Value?.ToString() ?? "";
                break;
            }
            case EventCategory.AppHang:
            {
                var p = rec.Properties;
                if (p.Count > 0) e.Extracted["App"] = p[0].Value?.ToString() ?? "";
                break;
            }
            case EventCategory.MemoryDiag:
            {
                if (DiagnosticMemoireEnErreur(rec.Id) is { } enErreur)
                    e.Extracted["HasErrors"] = enErreur.ToString();
                break;
            }
            case EventCategory.ResourceExhaustion:
            {
                // Le message 2004 liste les plus gros consommateurs, ex :
                // « … consommation de mémoire virtuelle : vmmem.exe (12345) a consommé 17179869184 octets… »
                var procs = System.Text.RegularExpressions.Regex
                    .Matches(message, @"([\w.\-]+\.exe)", System.Text.RegularExpressions.RegexOptions.IgnoreCase)
                    .Select(m => m.Groups[1].Value)
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .Take(5).ToList();
                if (procs.Count > 0) e.Extracted["Processus"] = string.Join(", ", procs);
                break;
            }
            case EventCategory.Tdr:
            {
                // Display 4101 : le nom du pilote réinitialisé est dans les données (ex: nvlddmkm)
                if (rec.Properties.Count > 0)
                    e.Extracted["Driver"] = rec.Properties[0].Value?.ToString() ?? "";
                break;
            }
        }
    }

    /// <summary>
    /// POINT 49. Le triplet bus:appareil:fonction est la SEULE donnée qui nomme le lien
    /// fautif, et il se trouve en FIN de message — donc après la coupe à 600 caractères
    /// qui protège le reste du rapport. Il est extrait ici, sur le message COMPLET : le
    /// 06/09/2026 il avait fallu retourner au journal de la machine pour l'obtenir,
    /// exactement le travail que cet outil est censé éviter.
    ///
    /// Méthode à part, et non un bloc dans le switch : elle ne dépend que du texte,
    /// donc elle se teste sans fabriquer un EventRecord.
    /// </summary>
    /// <summary>
    /// Résultat du diagnostic mémoire Windows d'après l'identifiant de l'événement
    /// (source Microsoft-Windows-MemoryDiagnostics-Results) : 1101 et 1201 = aucune
    /// erreur ; 1102 et 1202 = erreurs matérielles détectées. Chaque passage écrit
    /// les deux événements de sa paire. Null pour un identifiant non répertorié.
    ///
    /// CORRIGÉ LE 10/10/2026. Seul 1202 comptait comme erreur : un 1102 était lu
    /// « aucune erreur ». Sur un passage en échec, le rapport voyait donc à la fois
    /// une erreur (1202) et un résultat sain (1102). La conclusion « RAM défectueuse
    /// confirmée » l'emportait, mais la phrase « le dernier diagnostic n'avait rien
    /// détecté » pouvait s'y ajouter à tort. Sources consultées (pas de page
    /// Microsoft trouvée) : tenforums.com, tutoriel 91178 ; flamingo.run,
    /// « windows-memory-diagnostic-results » — concordants.
    /// </summary>
    /// <summary>
    /// POINT 113. Nom de l'application dans un événement « .NET Runtime » 1026 :
    /// « Application: MicrosoftSearchInBing.exe » — ou « Application : … » quand le
    /// message est rendu en français. Null si aucun nom d'exécutable n'est lisible.
    /// </summary>
    internal static string? NomApplicationDotNet(string? texte)
    {
        var m = System.Text.RegularExpressions.Regex.Match(texte ?? "",
            @"Application\s*:\s*([^\r\n]+?\.exe)\b", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
        return m.Success ? m.Groups[1].Value.Trim() : null;
    }

    internal static bool? DiagnosticMemoireEnErreur(int eventId) => eventId switch
    {
        1101 or 1201 => false,
        1102 or 1202 => true,
        _ => null,
    };

    internal static void ExtraireWhea(WinEvent e, string message)
    {
        var bdf = WheaBdfRx.Match(message ?? "");
        if (bdf.Success) e.Extracted["Bdf"] = bdf.Value;

        var composant = ComposantsWhea.FirstOrDefault(c => (message ?? "").Contains(c, StringComparison.OrdinalIgnoreCase));
        if (composant is not null) e.Extracted["Composant"] = composant;
    }

    private static string Truncate(string s, int max) =>
        s.Length <= max ? s : s[..max] + "…";
}

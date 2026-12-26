using System.Text.Json;
using System.Text.Json.Serialization;

namespace FaultTracePC.Core.Report;

/// <summary>
/// Historique des scans : chaque analyse est résumée en JSON dans
/// Documents\FaultTracePC\Historique (voir <see cref="DossierDonnees"/> pour un diagnostic à distance), et le scan suivant se compare au précédent
/// pour répondre à LA question qui suit une réparation : « est-ce que c'est réglé ? ».
/// </summary>
public static class ScanHistory
{
    private static string HistoryDir =>
        Path.Combine(DossierDonnees.Racine, "Historique");

    // ------------------------------------------------------------------
    // Résumé persisté (volontairement compact : l'essentiel pour comparer)
    // ------------------------------------------------------------------

    /// <summary>
    /// Version du format de ces fichiers.
    ///
    /// POURQUOI CE NUMÉRO EXISTE
    /// Jusqu'à la 1.3 incluse, aucun fichier persisté ne disait de quel format il
    /// était. Chaque évolution obligeait donc à écrire du code qui reconnaît les
    /// anciennes écritures à leur allure — un mot français ici, un champ absent
    /// là — et ce code ne s'enlève jamais. Un fichier qui annonce son format se
    /// refuse proprement au lieu d'être mal compris.
    ///
    /// Un résumé écrit avant la 1.4 n'a pas ce champ : il vaut alors 0, et se
    /// distingue sans ambiguïté. Un résumé écrit par une version PLUS RÉCENTE
    /// portera un numéro supérieur, et sera refusé de la même façon — cette
    /// version-ci ne saurait pas le lire correctement.
    /// </summary>
    public const int FormatActuel = 2;

    public sealed class ScanSummary
    {
        /// <summary>Voir <see cref="FormatActuel"/>. Absent (donc 0) sur tout fichier écrit avant la 1.4.</summary>
        [JsonPropertyName("format")]
        public int Format { get; set; }

        public DateTime GeneratedAt { get; set; }
        public int ScanPeriodDays { get; set; }
        public List<BsodBrief> Bsods { get; set; } = new();
        public Dictionary<string, string> DriverVersions { get; set; } = new(StringComparer.OrdinalIgnoreCase);
        public List<DiskBrief> Disks { get; set; } = new();
        public int DiskErrorEvents { get; set; }
        public int WheaEvents { get; set; }
        public int AppCrashEvents { get; set; }
        public double MemUsedPct { get; set; }
        public long VirtualizationBytes { get; set; }
        public List<string> CriticalFindings { get; set; } = new();

        // POINT 99, lot 99b (validé le 19/10/2026). Champs AJOUTÉS sans changer
        // FormatActuel : une console plus ancienne les ignore à la lecture, et le
        // résumé d'un poste plus ancien ne les contient pas (valeurs vides). Ils
        // permettent à la carte « erreurs matérielles sur plusieurs postes » de dire
        // si les postes sont du même modèle, avec le même BIOS, et si c'est le même
        // composant qui est en cause.

        /// <summary>Fabricant et modèle du poste, tels que le BIOS les déclare.</summary>
        public string Modele { get; set; } = "";
        /// <summary>Version du BIOS.</summary>
        public string VersionBios { get; set; } = "";
        /// <summary>Erreurs matérielles FATALES (WHEA-Logger 18) sur la période.</summary>
        public int WheaFatales { get; set; }
        /// <summary>Composants désignés par les événements WHEA, avec leur adresse quand elle est connue (au plus 5).</summary>
        public List<string> WheaComposants { get; set; } = new();

        // POINT 126 (validé par l'auteur le 12/11/2026). Champs AJOUTÉS sans changer
        // FormatActuel, comme au point 99 : la console compare les périodes où chaque
        // poste n'a pas tourné, pour trouver ceux qui sont restés éteints pendant que
        // les autres postes du même modèle démarraient — et ce qui les distingue.

        /// <summary>Périodes d'au moins 6 heures sans démarrage (les nuits comprises), au plus 200.</summary>
        public List<PeriodeBreve> PeriodesEteintes { get; set; } = new();
        /// <summary>Carte(s) graphique(s) et version de leur pilote.</summary>
        public string CarteGraphique { get; set; } = "";

        // POINT 130 (défaut constaté au rapport du parc du 17/11/2026, confirmé le même
        // jour sur un poste). Champ AJOUTÉ sans changer FormatActuel, comme aux points 99
        // et 126. DriverVersions garde TOUS les pilotes inscrits dans Windows, chargés ou
        // non — dont ceux que Windows installe d'office pour du matériel absent : le
        // rapport du parc conseillait de « mettre à jour » des pilotes de puce AMD sur
        // des postes à processeur Intel, où ils sont « Stopped », jamais chargés. Le
        // comparateur ne compare plus que les pilotes chargés quand cette liste existe.

        /// <summary>
        /// Noms de fichier des pilotes CHARGÉS au moment du diagnostic (état « Running »).
        /// Null quand l'état n'a pu être lu, et sur le résumé d'un poste plus ancien :
        /// le comparateur garde alors tous ses pilotes, comme avant.
        /// </summary>
        public List<string>? PilotesCharges { get; set; }
    }

    /// <summary>Point 126 — une période sans démarrage, réduite à ce que la console compare.</summary>
    public sealed class PeriodeBreve
    {
        public DateTime? Debut { get; set; }
        public DateTime Fin { get; set; }
        public Analysis.FinDeSession FinDeSession { get; set; }
    }

    /// <summary>
    /// Point 130 — fichiers des pilotes chargés (état « Running », valeur non traduite de
    /// WMI : relevée telle quelle sur un Windows en français le 17/11/2026). Null si
    /// aucun pilote n'a d'état lu : mieux vaut tout comparer que ne rien comparer.
    /// </summary>
    internal static List<string>? PilotesCharges(IEnumerable<DriverInfo> pilotes)
    {
        var liste = pilotes.Where(d => !string.IsNullOrEmpty(d.Path)).ToList();
        if (!liste.Any(d => !string.IsNullOrWhiteSpace(d.State))) return null;
        return liste.Where(d => string.Equals(d.State.Trim(), "Running", StringComparison.OrdinalIgnoreCase))
                    .Select(d => Path.GetFileName(d.Path))
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .OrderBy(x => x, StringComparer.OrdinalIgnoreCase)
                    .ToList();
    }

    /// <summary>Durée minimale d'une période gardée dans le résumé : une nuit en fait partie, un redémarrage non.</summary>
    public static readonly TimeSpan PeriodeResumeMin = TimeSpan.FromHours(6);

    public sealed class BsodBrief
    {
        public DateTime Time { get; set; }
        public uint? Code { get; set; }
        public string? Driver { get; set; }
    }

    public sealed class DiskBrief
    {
        public string Model { get; set; } = "";
        public DiskHealth Health { get; set; } = DiskHealth.NotReported;
        public int? TemperatureC { get; set; }
        public int? WearPercent { get; set; }
        public ulong? ReadErrorsTotal { get; set; }
        /// <summary>Secteurs défectueux cumulés : leur ÉVOLUTION est le vrai signal d'alarme.</summary>
        public ulong? BadSectors { get; set; }
        public ulong? CrcErrors { get; set; }
    }

    // ------------------------------------------------------------------

    public static ScanSummary Summarize(DiagnosticReport r)
    {
        var os = r.System.Os;
        return new ScanSummary
        {
            Format = FormatActuel,
            GeneratedAt = r.GeneratedAt,
            ScanPeriodDays = r.ScanPeriodDays,
            Bsods = r.Bsods.Select(b => new BsodBrief { Time = b.TimeLocal, Code = b.BugCheckCode, Driver = b.SuspectDriver }).ToList(),
            DriverVersions = r.System.Drivers
                .Where(d => !string.IsNullOrEmpty(d.Path) && !string.IsNullOrEmpty(d.FileVersion))
                .GroupBy(d => Path.GetFileName(d.Path), StringComparer.OrdinalIgnoreCase)
                .ToDictionary(g => g.Key, g => $"{g.First().FileVersion}|{g.First().FileDate:yyyy-MM-dd}", StringComparer.OrdinalIgnoreCase),
            PilotesCharges = PilotesCharges(r.System.Drivers),
            Disks = r.System.Disks.Select(d => new DiskBrief
            {
                Model = d.Model, Health = d.Health,
                TemperatureC = d.TemperatureC, WearPercent = d.WearPercent, ReadErrorsTotal = d.ReadErrorsTotal,
                BadSectors = d.Smart?.BadSectors, CrcErrors = d.Smart?.UdmaCrcErrors,
            }).ToList(),
            // Point 135 : sans les messages de volmgr sur l'ÉCRITURE du vidage de plantage
            // (45, 46, 49, 161, 162), que le rapport lui-même dit « pas des erreurs de disque ».
            DiskErrorEvents = r.Events.Count(e => e.Category == EventCategory.DiskError && !Analysis.RulesEngine.EstEcritureVidage(e)),
            WheaEvents = r.Events.Count(e => e.Category == EventCategory.Whea),
            // Point 113 : un plantage .NET laisse deux événements ; il n'en compte qu'un.
            AppCrashEvents = FaultTracePC.Core.Analysis.RulesEngine.SansDoublonsDotNet(
                r.Events.Where(e => e.Category == EventCategory.AppCrash).ToList()).Count,
            MemUsedPct = os.TotalVisibleMemoryKB == 0 ? 0
                : Math.Round(100.0 * (os.TotalVisibleMemoryKB - os.FreePhysicalMemoryKB) / os.TotalVisibleMemoryKB, 1),
            VirtualizationBytes = Analysis.RulesEngine.VirtualizationBytes(r),
            // Point 105 : une conclusion critique dont la dernière trace précède la
            // période ne compte pas — sinon la console de parc désignait un poste
            // « qui concentre 4 problèmes critiques » dont 3 vieux de plusieurs mois
            // (constaté au rapport du parc du 19/10/2026 au soir), alors que le verdict
            // du poste lui-même n'en retenait qu'un.
            CriticalFindings = r.Findings.Where(f => f.Severity == Severity.Critical && !Analysis.RulesEngine.HorsPeriode(r, f)).Select(f => f.Title).ToList(),
            Modele = $"{r.System.Bios.SystemManufacturer} {r.System.Bios.SystemModel}".Trim(),
            VersionBios = r.System.Bios.Version.Trim(),
            WheaFatales = r.Events.Count(e => e.Category == EventCategory.Whea && Analysis.RulesEngine.WheaFatal.Contains(e.EventId)),
            WheaComposants = r.Events
                .Where(e => e.Category == EventCategory.Whea)
                .Select(e => $"{e.Extracted.GetValueOrDefault("Composant", "")} {e.Extracted.GetValueOrDefault("Bdf", "")}".Trim())
                .Where(x => x.Length > 0)
                .GroupBy(x => x, StringComparer.OrdinalIgnoreCase)
                .OrderByDescending(g => g.Count())
                .Select(g => g.Key)
                .Take(5)
                .ToList(),
            PeriodesEteintes = Analysis.ArretsEtDemarrages.Periodes(r.ArretsEtDemarrages)
                .Where(p => p.Duree >= PeriodeResumeMin)
                .OrderByDescending(p => p.Fin)
                .Take(200)
                .Select(p => new PeriodeBreve { Debut = p.Debut, Fin = p.Fin, FinDeSession = p.FinDeSession })
                .ToList(),
            CarteGraphique = string.Join(" + ", r.System.Gpus
                .Where(g => g.Name.Length > 0)
                .Select(g => g.DriverVersion.Length > 0 ? $"{g.Name} ({g.DriverVersion})" : g.Name)),
        };
    }

    /// <summary>Durée au-delà de laquelle un résumé peut être supprimé.</summary>
    private const int RetentionDays = 90;

    /// <summary>
    /// Nombre de résumés conservés quoi qu'il arrive, même très anciens.
    ///
    /// Purger uniquement sur l'âge ferait perdre son scan précédent à une machine
    /// analysée une fois par an — et avec lui la réponse à « est-ce que c'est
    /// réglé ? », qui est la raison d'être de cet historique. Dix suffisent à
    /// garantir la continuité ; au-delà, sur une machine peu analysée, une pente
    /// calculée sur des points étalés sur dix ans ne serait plus une tendance.
    /// </summary>
    private const int RetentionMinimumCount = 10;

    /// <summary>Sauvegarde le résumé du scan courant (après analyse).</summary>
    public static void Save(DiagnosticReport r, List<string> errors)
    {
        try
        {
            Directory.CreateDirectory(HistoryDir);
            var path = Path.Combine(HistoryDir, $"Scan_{r.GeneratedAt:yyyy-MM-dd_HHmmss}.json");
            var json = JsonSerializer.Serialize(Summarize(r), JsonOpts);
            File.WriteAllText(path, json);
        }
        catch (Exception ex) { errors.Add(Lang.T($"Historique des scans (écriture) : {ex.Message}",
                                                $"Scan history (write): {ex.Message}")); }

        if (Purge() is { } note) r.Notes.Add(note);
    }

    /// <summary>
    /// Supprime les résumés à la fois PLUS VIEUX que la rétention ET au-delà des
    /// derniers conservés — les deux conditions réunies, jamais une seule.
    ///
    /// Retourne une phrase décrivant ce qui a été supprimé, ou null si rien ne
    /// l'a été. La suppression est annoncée dans le rapport : effacer en silence
    /// des données de l'utilisateur détonnerait avec un logiciel qui ne fait rien
    /// d'irréversible sans le dire.
    /// </summary>
    internal static string? Purge(DateTime? now = null)
    {
        try
        {
            if (!Directory.Exists(HistoryDir)) return null;

            var fichiers = Directory.EnumerateFiles(HistoryDir, "Scan_*.json")
                                    .Select(f => (Path: f, Modifie: File.GetLastWriteTime(f)))
                                    .ToList();

            var candidats = ACandidats(fichiers, now ?? DateTime.Now);
            if (candidats.Count == 0) return null;

            var supprimes = 0;
            foreach (var f in candidats)
            {
                try { File.Delete(f); supprimes++; } catch { /* fichier verrouillé : on réessaiera au prochain scan */ }
            }
            if (supprimes == 0) return null;

            return Lang.T(
                $"Historique : {supprimes} résumé(s) de plus de {RetentionDays} jours supprimé(s). "
                + $"Les {RetentionMinimumCount} plus récents sont conservés quel que soit leur âge, "
                + "pour qu'une comparaison reste toujours possible.",
                $"History: {supprimes} summary(ies) older than {RetentionDays} days deleted. "
                + $"The {RetentionMinimumCount} most recent ones are kept whatever their age, "
                + "so that a comparison always stays possible.");
        }
        catch
        {
            return null;
        }
    }

    /// <summary>
    /// Désérialise un résumé et REFUSE tout ce qui n'est pas au format courant.
    ///
    /// C'est la seule porte d'entrée en lecture, y compris pour un résumé reçu
    /// d'une autre machine par le mode parc : un poste resté en 1.3 envoie un
    /// résumé sans tampon, et le lire comme s'il était à jour donnerait une
    /// comparaison fausse plutôt qu'une absence de comparaison.
    ///
    /// Renvoie null aussi bien pour un JSON illisible que pour un format
    /// étranger. L'appelant qui a besoin de distinguer les deux compte les
    /// refus lui-même.
    /// </summary>
    public static ScanSummary? Lire(string json)
    {
        try
        {
            var s = JsonSerializer.Deserialize<ScanSummary>(json, JsonOpts);
            return s is null || s.Format != FormatActuel ? null : s;
        }
        catch { return null; }
    }

    /// <summary>
    /// Phrase annonçant les résumés qu'on n'a pas relus. Les fichiers ne sont
    /// PAS supprimés : refuser de relire est un choix technique, effacer les
    /// données de quelqu'un en serait un autre, et celui-là ne se prend pas en
    /// silence.
    /// </summary>
    internal static string? NoteAncienFormat(int nombre) => nombre <= 0 ? null : Lang.T(
        $"Historique : {nombre} analyse(s) enregistrée(s) par une version antérieure n'ont pas été relues — leur format a changé. Les fichiers restent dans le dossier Historique, rien n'a été supprimé.",
        $"History: {nombre} analysis(es) recorded by an earlier version were not read back — their format has changed. The files remain in the Historique folder, nothing has been deleted.");

    /// <summary>
    /// Résumé du dernier scan de cette machine, ou null si elle n'a jamais été
    /// analysée. C'est ce que le mode parc rapatrie pour comparer les postes entre
    /// eux : il contient déjà versions de pilotes, crashs, disques et conclusions
    /// critiques, sans rien exposer de nominatif.
    /// </summary>
    public static ScanSummary? LoadLatest()
    {
        try
        {
            if (!Directory.Exists(HistoryDir)) return null;
            foreach (var file in Directory.EnumerateFiles(HistoryDir, "Scan_*.json").OrderByDescending(f => f))
            {
                try
                {
                    if (Lire(File.ReadAllText(file)) is { } s) return s;
                }
                catch { /* fichier illisible ou format étranger : on essaie le précédent */ }
            }
        }
        catch { /* historique illisible */ }
        return null;
    }

    /// <summary>
    /// Charge le résumé du scan le plus récent AVANT le scan courant.
    /// <paramref name="ignoresAncienFormat"/> compte les fichiers écartés parce
    /// qu'ils ne portent pas le format courant — l'utilisateur doit l'apprendre.
    /// </summary>
    public static ScanSummary? LoadPrevious(DateTime before, List<string> errors, out int ignoresAncienFormat)
    {
        ignoresAncienFormat = 0;
        try
        {
            if (!Directory.Exists(HistoryDir)) return null;
            foreach (var file in Directory.EnumerateFiles(HistoryDir, "Scan_*.json").OrderByDescending(f => f))
            {
                try
                {
                    var brut = File.ReadAllText(file);
                    if (Lire(brut) is { } s)
                    {
                        if (s.GeneratedAt < before.AddMinutes(-1)) return s;
                        continue;
                    }
                    // Un JSON valide mais sans le bon tampon est un ancien fichier,
                    // pas un fichier corrompu : les deux ne se racontent pas pareil.
                    if (brut.TrimStart().StartsWith('{')) ignoresAncienFormat++;
                }
                catch { /* fichier illisible : on passe au précédent */ }
            }
        }
        catch (Exception ex) { errors.Add(Lang.T($"Historique des scans (lecture) : {ex.Message}",
                                                $"Scan history (read): {ex.Message}")); }
        return null;
    }

    // ------------------------------------------------------------------
    // Comparaison
    // ------------------------------------------------------------------

    /// <summary>
    /// Extrait la version d'une valeur empaquetée « version|date de fichier » telle
    /// qu'elle est stockée dans <see cref="ScanSummary.DriverVersions"/>.
    /// Renvoie la chaîne entière si elle ne contient pas de séparateur.
    /// </summary>
    internal static string VersionSeule(string empaquete) =>
        (empaquete ?? "").Split('|')[0].Trim();

    public static ScanComparison? CompareWithPrevious(DiagnosticReport r, List<string> errors)
    {
        var prev = LoadPrevious(r.GeneratedAt, errors, out var ignores);
        if (NoteAncienFormat(ignores) is { } note) r.Notes.Add(note);
        if (prev is null) return null;
        return Compare(r, prev);
    }

    /// <summary>
    /// Cœur de la comparaison, sans aucun accès disque.
    ///
    /// Séparé de <see cref="CompareWithPrevious"/> pour être testable : le verdict
    /// est ce que l'utilisateur lit en premier, c'est donc la dernière chose qui
    /// devrait dépendre du contenu de son dossier Documents pour être vérifiée.
    /// </summary>
    internal static ScanComparison Compare(DiagnosticReport r, ScanSummary prev)
    {
        var c = new ScanComparison { PreviousScanAt = prev.GeneratedAt };

        // Nouveaux crashs = postérieurs au scan précédent.
        var newBsods = r.Bsods.Where(b => b.TimeLocal > prev.GeneratedAt).ToList();
        c.NewBsodCount = newBsods.Count;
        c.NewBsods = newBsods.Select(b =>
            $"{Lang.ShortDateMinute(b.TimeLocal)} — {b.BugCheckName}{(b.SuspectDriver is not null ? $" ({b.SuspectDriver})" : "")}").ToList();

        // Même signature qu'avant ? (code ou pilote déjà vus)
        var prevCodes = prev.Bsods.Where(b => b.Code is not null).Select(b => b.Code!.Value).ToHashSet();
        var prevDrivers = prev.Bsods.Where(b => b.Driver is not null).Select(b => b.Driver!).ToHashSet(StringComparer.OrdinalIgnoreCase);
        c.SameSignatureRecurred = newBsods.Any(b =>
            (b.BugCheckCode is not null && prevCodes.Contains(b.BugCheckCode.Value)) ||
            (b.SuspectDriver is not null && prevDrivers.Contains(b.SuspectDriver)));

        // Pilotes mis à jour depuis le scan précédent.
        // (le dictionnaire relu du JSON perd son comparateur : on le reconstruit insensible à la casse)
        var prevDriverVersions = new Dictionary<string, string>(prev.DriverVersions, StringComparer.OrdinalIgnoreCase);
        var tousLesPilotesChanges = new List<string>();
        foreach (var (sys, cur) in Summarize(r).DriverVersions)
        {
            if (!prevDriverVersions.TryGetValue(sys, out var old)) continue;

            // La valeur stockée est « version|date de fichier ». Comparer la valeur
            // ENTIÈRE faisait passer pour une mise à jour un simple changement de date
            // de fichier — un rapport réel affichait « afd.sys : 10.0.26100.8875 →
            // 10.0.26100.8875 », une flèche entre deux fois le même numéro. Windows
            // réécrit ces fichiers (réparation de l'image, restauration de composants)
            // sans changer le pilote. Seule la version dit qu'il a changé.
            //
            // Ce n'est pas qu'une question d'affichage : la liste alimente le point 55,
            // qui conclut « le pilote accusé a été remplacé et les plantages ont
            // continué ». Sur une fausse mise à jour, cette phrase disculpe un pilote
            // qui n'a jamais été remplacé.
            var avant = VersionSeule(old);
            var apres = VersionSeule(cur);
            if (string.Equals(avant, apres, StringComparison.OrdinalIgnoreCase)) continue;

            // Un retour en arrière reste un REMPLACEMENT pour le point 55 : si deux
            // versions différentes du pilote accusé ont planté avec la même signature,
            // la version n'est pas en cause. Seul l'affichage les sépare.
            tousLesPilotesChanges.Add(sys);

            // POINT 110. Une version plus ANCIENNE n'est pas une mise à jour. Constaté le
            // 19/10/2026 : « Pilotes mis à jour » listait 10.0.26100.9549 → 10.0.26100.8875.
            // Les numéros sont comparés comme des versions (9549 > 8875), pas comme du
            // texte. Quand l'un des deux ne se lit pas comme un numéro, on ne peut rien
            // conclure sur le sens : la ligne reste parmi les mises à jour, comme avant.
            var numAvant = FaultTracePC.Core.Analysis.ParkComparator.NumeroDeVersion(avant);
            var numApres = FaultTracePC.Core.Analysis.ParkComparator.NumeroDeVersion(apres);
            var ligne = Lang.T($"{sys} : {avant} → {apres}", $"{sys}: {avant} → {apres}");
            if (numAvant is not null && numApres is not null && numApres < numAvant)
                c.DriverDowngrades.Add(ligne);
            else
                c.DriverUpdates.Add(ligne);
        }
        if (c.DriverUpdates.Count > 12) c.DriverUpdates = c.DriverUpdates.Take(12).ToList();
        if (c.DriverDowngrades.Count > 12) c.DriverDowngrades = c.DriverDowngrades.Take(12).ToList();

        // POINT 55. Le pilote accusé a-t-il été remplacé entre les deux analyses, et les
        // plantages ont-ils continué quand même ? Les deux données existaient déjà, à
        // quatre cents lignes l'une de l'autre ; il manquait de les rapprocher.
        //
        // La liste des mises à jour est calculée AVANT la troncature à douze, pour
        // qu'un parc riche en pilotes ne fasse pas disparaître le seul qui compte.
        if (c.SameSignatureRecurred)
        {
            var accuses = newBsods
                .Where(b => !string.IsNullOrEmpty(b.SuspectDriver) && prevDrivers.Contains(b.SuspectDriver!))
                .Select(b => b.SuspectDriver!)
                .Distinct(StringComparer.OrdinalIgnoreCase);

            foreach (var accuse in accuses)
            {
                // « nvlddmkm.sys » côté conclusion, « nvlddmkm » côté inventaire.
                var racine = Path.GetFileNameWithoutExtension(accuse);
                if (racine.Length == 0) continue;
                if (tousLesPilotesChanges.Any(u => u.StartsWith(racine, StringComparison.OrdinalIgnoreCase)))
                {
                    c.SuspectDriverReplacedInVain = accuse;
                    break;
                }
            }
        }

        // Évolution des disques (santé, usure, température, erreurs de lecture).
        //
        // Deux listes sont alimentées ici, et il ne faut pas les confondre :
        //   - DiskChanges      : TOUT ce qui a bougé, y compris anodin — c'est le détail affiché.
        //   - HardwareConcerns : seulement ce qui s'est DÉGRADÉ — c'est ce qui pèse sur le verdict.
        // Une température qui varie ou une santé qui redevient « Sain » appartiennent
        // à la première et pas à la seconde.
        foreach (var d in r.System.Disks)
        {
            var old = prev.Disks.FirstOrDefault(x => x.Model.Equals(d.Model, StringComparison.OrdinalIgnoreCase));
            if (old is null) continue;

            if (old.Health != DiskHealth.NotReported && d.Health != DiskHealth.NotReported && old.Health != d.Health)
            {
                c.DiskChanges.Add(Lang.T($"{d.Model} : santé {old.Health.Label()} → {d.Health.Label()}",
                                         $"{d.Model}: health {old.Health.Label()} → {d.Health.Label()}"));
                // Seule une AGGRAVATION compte. Un disque qui repasse de « Avertissement »
                // à « Sain » ne doit pas déclencher d'alarme, et un état inconnu ne permet
                // de conclure ni dans un sens ni dans l'autre — c'est Rank() qui refuse de
                // classer « inconnu » et « non mesuré », en renvoyant -1.
                int before = old.Health.Rank(), after = d.Health.Rank();
                if (before >= 0 && after > before)
                    AddConcern(c, after >= 2 ? "crit" : "warn",
                        Lang.T($"{d.Model} : l'état de santé rapporté par le disque est passé de « {old.Health.Label()} » à « {d.Health.Label()} » depuis le scan précédent.",
                               $"{d.Model}: the health status reported by the drive went from “{old.Health.Label()}” to “{d.Health.Label()}” since the previous scan."));
            }

            if (old.WearPercent is { } ow && d.WearPercent is { } nw && nw > ow)
            {
                c.DiskChanges.Add(Lang.T($"{d.Model} : usure {ow} % → {nw} %",
                                         $"{d.Model}: wear {ow}% → {nw}%"));
                // Un point d'usure de plus sur un SSD est le fonctionnement normal.
                // Une progression franche entre deux scans, non.
                if (nw - ow >= 2)
                    AddConcern(c, "warn",
                        Lang.T($"{d.Model} : l'usure du SSD est passée de {ow} % à {nw} % entre deux scans — une progression rapide à ce rythme raccourcit nettement la durée de vie annoncée.",
                               $"{d.Model}: SSD wear went from {ow}% to {nw}% between two scans — sustained at that rate, it markedly shortens the announced lifespan."));
            }

            if (old.ReadErrorsTotal is { } oe && d.ReadErrorsTotal is { } ne && ne > oe)
            {
                c.DiskChanges.Add(Lang.T($"{d.Model} : erreurs de lecture {oe} → {ne}",
                                         $"{d.Model}: read errors {oe} → {ne}"));
                AddConcern(c, "warn",
                    Lang.T($"{d.Model} : {ne - oe} nouvelle(s) erreur(s) de lecture depuis le scan précédent. Le disque a dû s'y reprendre à plusieurs fois pour relire des données.",
                           $"{d.Model}: {ne - oe} new read error(s) since the previous scan. The drive had to retry several times to read data back."));
            }

            // L'augmentation des secteurs défectueux est LE signal d'un disque qui meurt.
            if (old.BadSectors is { } ob && d.Smart?.BadSectors is { } nb && nb > ob)
            {
                c.DiskChanges.Add(Lang.T($"⚠ {d.Model} : secteurs défectueux {ob} → {nb} — dégradation en cours, sauvegarder",
                                         $"⚠ {d.Model}: bad sectors {ob} → {nb} — degrading now, back up"));
                AddConcern(c, "crit",
                    Lang.T($"{d.Model} : les secteurs défectueux sont passés de {ob} à {nb}. Un disque qui en perd entre deux scans est en train de se dégrader, même quand son propre auto-diagnostic se déclare sain — c'est la PROGRESSION qui alerte, pas le nombre atteint. Sauvegardez maintenant, avant toute autre manipulation.",
                           $"{d.Model}: bad sectors went from {ob} to {nb}. A drive losing sectors between two scans is degrading, even when its own self-diagnosis declares itself healthy — what raises the alarm is the PROGRESSION, not the number reached. Back up now, before anything else."));
            }

            if (old.CrcErrors is { } oc && d.Smart?.UdmaCrcErrors is { } nc && nc > oc)
            {
                c.DiskChanges.Add(Lang.T($"{d.Model} : erreurs de câble (CRC) {oc} → {nc}",
                                         $"{d.Model}: cable errors (CRC) {oc} → {nc}"));
                // Ce compteur accuse la LIAISON, jamais le disque. Le confondre avec une
                // usure conduit à remplacer un disque sain à la place d'un câble à 5 €.
                AddConcern(c, "warn",
                    Lang.T($"{d.Model} : {nc - oc} nouvelle(s) erreur(s) CRC. Ce compteur met en cause la LIAISON, pas le disque : câble SATA, connecteur ou alimentation. Le disque lui-même peut être parfaitement sain — changez le câble avant d'envisager de le remplacer.",
                           $"{d.Model}: {nc - oc} new CRC error(s). This counter blames the LINK, not the drive: SATA cable, connector or power supply. The drive itself may be perfectly healthy — change the cable before considering replacing it."));
            }

            if (old.TemperatureC is { } ot && d.TemperatureC is { } nt && Math.Abs(nt - ot) >= 8)
                c.DiskChanges.Add(Lang.T($"{d.Model} : température {ot} °C → {nt} °C",
                                         $"{d.Model}: temperature {ot} °C → {nt} °C"));
        }

        // Événements disque/WHEA apparus depuis le scan précédent.
        // POINT 135 — constaté le 14/12/2026 : « 1 nouvelle erreur disque » pour un seul
        // événement volmgr 161 (le vidage de plantage n'a pas pu être écrit), alors que
        // la carte juste en dessous dit « CE NE SONT PAS DES ERREURS DE DISQUE ». Même
        // exclusion que les conclusions du rapport.
        c.NewDiskErrorEvents = r.Events.Count(e => e.Category == EventCategory.DiskError && !Analysis.RulesEngine.EstEcritureVidage(e) && e.TimeLocal > prev.GeneratedAt);
        c.NewWheaEvents = r.Events.Count(e => e.Category == EventCategory.Whea && e.TimeLocal > prev.GeneratedAt);

        // Ces deux compteurs étaient déjà affichés, mais n'entraient pas dans la
        // conclusion : une machine accumulant des erreurs matérielles sans planter
        // était déclarée stable. Ils comptent désormais.
        //
        // Sévérité « warn » et non « crit » : le détail et la gravité réelle sont
        // établis par le moteur de règles, qui sait distinguer une erreur corrigée
        // d'une erreur fatale. Ici on constate seulement une évolution défavorable.
        //
        // Les deux nombres passent par Denombrer : quand la collecte a buté sur son
        // plafond, « 500 » devient « au moins 500 ». Un plafond présenté comme un
        // décompte fausse la comparaison entre deux scans dans les deux sens.
        if (c.NewWheaEvents > 0)
        {
            var n = Analysis.RulesEngine.Denombrer(r, EventCategory.Whea, c.NewWheaEvents);
            AddConcern(c, "warn",
                Lang.T($"{n} nouvelle(s) erreur(s) matérielle(s) (WHEA) enregistrée(s) depuis le scan précédent — le matériel signale des incidents que Windows a pour l'instant absorbés.",
                       $"{n} new hardware error(s) (WHEA) recorded since the previous scan — the hardware is reporting incidents that Windows has absorbed so far."));
        }

        if (c.NewDiskErrorEvents > 0)
        {
            var n = Analysis.RulesEngine.Denombrer(r, EventCategory.DiskError, c.NewDiskErrorEvents);
            AddConcern(c, "warn",
                Lang.T($"{n} nouvelle(s) erreur(s) disque dans le journal Windows depuis le scan précédent.",
                       $"{n} new disk error(s) in the Windows event log since the previous scan."));
        }

        // Tendance mémoire (virtualisation).
        var curVm = Analysis.RulesEngine.VirtualizationBytes(r);
        if (prev.VirtualizationBytes > 0 || curVm > 0)
        {
            var deltaGb = (curVm - prev.VirtualizationBytes) / 1024.0 / 1024 / 1024;
            if (Math.Abs(deltaGb) >= 1)
                c.MemoryTrend = Lang.T(
                    $"Virtualisation (vmmem) : {(deltaGb > 0 ? "+" : "")}{deltaGb:0.#} Go depuis le dernier scan.",
                    // Culture explicite : sans elle, « 1.5 GB » sortirait « 1,5 GB »
                    // sur un Windows français basculé en anglais.
                    $"Virtualisation (vmmem): {(deltaGb > 0 ? "+" : "")}{deltaGb.ToString("0.#", Lang.Culture)} GB since the last scan.");
        }

        // ------------------------------------------------------------------
        // Synthèse honnête.
        //
        // RÈGLE : le verdict ne parle pas QUE des plantages.
        //
        // Jusqu'à la 1.2.0, ce bloc ne regardait que les crashs. Conséquence : une
        // machine n'ayant jamais planté mais dont le disque perdait des secteurs
        // recevait une carte verte titrée « Machine stable », l'avertissement étant
        // relégué en petit dessous. C'est le seul cas où l'utilisateur n'a aucun
        // autre signal pour se méfier — donc le pire endroit possible pour le
        // rassurer. Le volet matériel peut désormais faire basculer le verdict à
        // lui seul.
        // ------------------------------------------------------------------
        bool prevHadProblems = prev.Bsods.Count > 0 || prev.CriticalFindings.Count > 0;

        // Un problème critique TOUJOURS présent, mais qui n'empire pas, ne produit
        // aucune « dégradation » : sans ce test, « rien n'a bougé » se dirait
        // « tout va bien ».
        bool standingCritical = r.Findings.Any(f => f.Severity == Severity.Critical);

        string crashTone;
        string crashSentence;
        if (c.SameSignatureRecurred)
        {
            crashTone = "crit";
            // Date : jj/mm/aaaa en français, aaaa-mm-jj en anglais. « 03/04/2026 »
            // se lit à l'envers d'un pays à l'autre ; la forme ISO ne s'ambiguïse nulle part.
            crashSentence = Lang.T(
                $"Le problème PERSISTE : un nouveau crash avec la même signature qu'au scan du {prev.GeneratedAt:dd/MM/yyyy} s'est produit. La réparation n'a pas suffi.",
                $"The problem PERSISTS: a new crash with the same signature as in the scan of {prev.GeneratedAt:yyyy-MM-dd} occurred. The repair was not enough.");

            // POINT 55. Si le pilote accusé a été remplacé entre les deux analyses et
            // que les plantages ont continué, ce n'est plus « la réparation n'a pas
            // suffi » : c'est le pilote qui est hors de cause. Le dire change tout ce
            // qui suit, à commencer par la recommandation.
            if (c.SuspectDriverReplacedInVain is { } pilote)
                crashSentence += Lang.T(
                    $" Et le rapprochement clôt le dossier : {pilote} a été REMPLACÉ entre les deux analyses, et les plantages ont continué avec la même signature. Ce n'est donc pas le pilote — inutile de le réinstaller une fois de plus, c'est le matériel qu'il faut regarder.",
                    $" And the cross-check closes the case: {pilote} was REPLACED between the two analyses, and the crashes continued with the same signature. So it is not the driver — no point reinstalling it once more; the hardware is what needs looking at.");
        }
        else if (c.NewBsodCount > 0)
        {
            crashTone = "warn";
            crashSentence = Lang.T(
                $"{c.NewBsodCount} nouveau(x) crash(s) depuis le scan du {prev.GeneratedAt:dd/MM/yyyy}, mais avec une signature DIFFÉRENTE : l'ancien problème semble réglé, un nouveau est apparu.",
                $"{c.NewBsodCount} new crash(es) since the scan of {prev.GeneratedAt:yyyy-MM-dd}, but with a DIFFERENT signature: the old problem seems fixed, a new one has appeared.");
        }
        else if (prevHadProblems)
        {
            // Trois paliers, et non deux.
            //
            // Sous deux heures, la machine n'a pas eu le temps de reproduire quoi que
            // ce soit : « aucun nouveau crash » y est exact et vide de sens. Deux scans
            // à dix minutes d'intervalle affichaient « Bon signe » — un utilisateur en
            // a conclu, à tort, que quelque chose s'était amélioré entre les deux.
            var ecoule = r.GeneratedAt - prev.GeneratedAt;
            var days = ecoule.TotalDays;
            crashTone = "ok";

            if (ecoule < TimeSpan.FromHours(2))
            {
                crashSentence = Lang.T(
                    $"Scan précédent il y a {Humaniser(ecoule)} seulement : "
                    + "trop récent pour conclure quoi que ce soit. Une comparaison n'a de sens qu'après "
                    + "plusieurs heures d'utilisation normale.",
                    $"Previous scan only {Humaniser(ecoule)} ago: "
                    + "far too recent to conclude anything. A comparison only makes sense after "
                    + "several hours of normal use.");
            }
            else
            {
                crashSentence = Lang.T(
                    $"Aucun nouveau crash depuis le scan du {prev.GeneratedAt:dd/MM/yyyy} ({days:0.#} jour(s)). "
                    + (days >= 7 ? "La réparation semble efficace." : "Bon signe — à confirmer sur la durée (recommandé : re-scanner après une semaine d'utilisation normale)."),
                    $"No new crash since the scan of {prev.GeneratedAt:yyyy-MM-dd} ({days.ToString("0.#", Lang.Culture)} day(s)). "
                    + (days >= 7 ? "The repair looks effective." : "Good sign — to be confirmed over time (recommended: scan again after a week of normal use)."));
            }
        }
        else
        {
            crashTone = "ok";
            // « Machine stable » n'est affirmé que si rien d'autre ne le contredit :
            // sinon on se contente de constater l'absence de crash.
            crashSentence = (c.HardwareConcerns.Count > 0 || standingCritical)
                ? Lang.T($"Aucun crash système avant comme après le scan du {prev.GeneratedAt:dd/MM/yyyy}.",
                         $"No system crash either before or after the scan of {prev.GeneratedAt:yyyy-MM-dd}.")
                : Lang.T($"Machine stable depuis le scan du {prev.GeneratedAt:dd/MM/yyyy} : aucun crash avant comme après.",
                         $"Machine stable since the scan of {prev.GeneratedAt:yyyy-MM-dd}: no crash before or after.");
        }

        // La tonalité retenue est la PIRE des deux : matériel ou plantages.
        c.Tone = ToneRank(c.HardwareSeverity) > ToneRank(crashTone) ? c.HardwareSeverity : crashTone;

        if (c.HardwareConcerns.Count > 0)
        {
            // La dégradation la plus grave est reprise dans le titre : c'est elle
            // que l'utilisateur doit lire en premier, pas en note de bas de carte.
            var worst = c.HardwareConcerns.OrderByDescending(h => ToneRank(h.Severity)).First();
            c.Assessment = crashSentence + (c.HardwareSeverity == "crit"
                ? Lang.T(" En revanche, le MATÉRIEL se dégrade : ", " However, the HARDWARE is degrading: ") + worst.Message
                : Lang.T(" Un point de vigilance matériel : ", " One hardware point to watch: ") + worst.Message);
        }
        else if (standingCritical && crashTone == "ok")
        {
            c.Assessment = crashSentence
                + Lang.T(" En revanche, un problème critique signalé dans ce rapport est toujours là : rien ne s'est aggravé depuis le dernier scan, mais rien n'est réglé non plus.",
                         " However, a critical problem reported here is still present: nothing has got worse since the last scan, but nothing is fixed either.");
            c.Tone = "warn";
        }
        else
        {
            c.Assessment = crashSentence;
        }

        return c;
    }

    /// <summary>
    /// Règle de purge, isolée de l'accès disque pour être vérifiable.
    ///
    /// Un fichier n'est candidat que s'il remplit les DEUX conditions : plus vieux
    /// que la rétention, ET au-delà des N derniers. Une seule des deux ne suffit
    /// jamais — c'est ce qui garantit qu'une machine analysée une fois par an
    /// conserve de quoi se comparer.
    /// </summary>
    internal static List<string> ACandidats(IEnumerable<(string Path, DateTime Modifie)> fichiers, DateTime now)
    {
        var limite = now.AddDays(-RetentionDays);

        // Tri par nom : les fichiers sont nommés Scan_aaaa-MM-jj_HHmmss.json, donc
        // l'ordre alphabétique décroissant est l'ordre chronologique inverse.
        return fichiers
            .OrderByDescending(f => f.Path, StringComparer.Ordinal)
            .Skip(RetentionMinimumCount)
            .Where(f => f.Modifie < limite)
            .Select(f => f.Path)
            .ToList();
    }

    /// <summary>Durée courte en langage humain : « 12 minutes », « 1 h 40 ».</summary>
    private static string Humaniser(TimeSpan d) =>
        d.TotalMinutes < 1 ? Lang.T("moins d'une minute", "less than a minute")
        : d.TotalMinutes < 60 ? Lang.T($"{(int)d.TotalMinutes} minute(s)", $"{(int)d.TotalMinutes} minute(s)")
        : Lang.T($"{(int)d.TotalHours} h {d.Minutes:00}", $"{(int)d.TotalHours}h{d.Minutes:00}");

    /// <summary>
    /// Enregistre une dégradation et relève la sévérité globale si nécessaire.
    /// </summary>
    private static void AddConcern(ScanComparison c, string severity, string message)
    {
        c.HardwareConcerns.Add(new HardwareConcern { Severity = severity, Message = message });
        if (ToneRank(severity) > ToneRank(c.HardwareSeverity)) c.HardwareSeverity = severity;
    }

    /// <summary>Ordre de gravité des tonalités d'affichage.</summary>
    private static int ToneRank(string? tone) => tone switch { "crit" => 2, "warn" => 1, _ => 0 };

    /// <summary>
    /// Gravité d'un état de santé disque, pour ne réagir qu'aux AGGRAVATIONS.
    /// Renvoie -1 quand la valeur est inconnue : on préfère ne rien conclure
    /// plutôt que de conclure à tort.
    ///
    /// Les libellés anglais sont acceptés en plus des français : le collecteur les
    /// traduit aujourd'hui, mais un rapport relu depuis un historique plus ancien
    /// ou produit par une future version anglaise ne doit pas passer à travers.
    /// </summary>
    private static readonly JsonSerializerOptions JsonOpts = new()
    {
        WriteIndented = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    };
}

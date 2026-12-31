using FaultTracePC.Winget;

namespace FaultTracePC.Core;

/// <summary>Pourquoi un logiciel demandé n'est pas mis à jour.</summary>
public enum MotifEcarte
{
    /// <summary>« Ne jamais mettre à jour », dans le fichier des choix.</summary>
    ExcluParChoix,

    /// <summary>Épinglé dans winget (« winget pin ») : quelqu'un a voulu garder cette version.</summary>
    Epingle,

    /// <summary>Winget ne connaît pas la version installée : il ne peut pas dire qu'elle est ancienne.</summary>
    VersionInconnue,

    /// <summary>Aucune version plus récente au catalogue.</summary>
    DejaAJour,

    /// <summary>Winget ne voit pas ce logiciel sur ce poste, avec ce compte.</summary>
    PasVu,
}

public sealed record LogicielEcarte(string Identifiant, string Nom, MotifEcarte Motif);

/// <summary>
/// POINT 15, ÉTAPE 2-a — ce qui sera mis à jour, et ce qui ne le sera pas avec sa raison. Établi AVANT
/// de lancer quoi que ce soit, pour que la confirmation annonce exactement ce qui va se passer.
/// </summary>
public sealed record PlanMisesAJour(IReadOnlyList<DemandeMiseAJour> AFaire, IReadOnlyList<LogicielEcarte> Ecartes)
{
    /// <param name="vus">Ce que winget voit sur ce poste.</param>
    /// <param name="demandes">Identifiants cochés ; null pour « tout ce qui est en retard ».</param>
    /// <param name="epingles">Identifiants épinglés dans winget ; vide si on n'a pas pu les lire.</param>
    public static PlanMisesAJour Preparer(
        IReadOnlyList<LogicielWinget> vus, IReadOnlyCollection<string>? demandes, ChoixLogiciels choix, IReadOnlyCollection<string> epingles)
    {
        var aFaire = new List<DemandeMiseAJour>();
        var ecartes = new List<LogicielEcarte>();
        var identifiants = (demandes ?? vus.Where(l => l.MiseAJourDisponible).Select(l => l.Identifiant))
            .Distinct(StringComparer.OrdinalIgnoreCase);

        foreach (var id in identifiants)
        {
            var logiciel = Choisir(vus, id);
            var decision = choix.Pour(id);

            MotifEcarte? motif =
                logiciel is null ? MotifEcarte.PasVu
                : decision is { JamaisMettreAJour: true } ? MotifEcarte.ExcluParChoix
                : epingles.Contains(id, StringComparer.OrdinalIgnoreCase) ? MotifEcarte.Epingle
                : logiciel.VersionInconnue ? MotifEcarte.VersionInconnue
                : !logiciel.MiseAJourDisponible ? MotifEcarte.DejaAJour
                : null;

            if (motif is { } m) ecartes.Add(new(id, logiciel?.Nom ?? id, m));
            else aFaire.Add(new(logiciel!.Identifiant, logiciel.Nom,
                string.IsNullOrWhiteSpace(decision?.Parametres) ? null : decision!.Parametres.Trim(),
                decision?.RemplacerParametres ?? false));
        }
        return new(aFaire, ecartes);
    }

    /// <summary>
    /// Le logiciel qui porte cet identifiant. Deux versions installées côte à côte portent le même :
    /// celle qui est en retard d'abord.
    /// </summary>
    public static LogicielWinget? Choisir(IReadOnlyList<LogicielWinget> vus, string identifiant)
    {
        var memes = vus.Where(l => l.Identifiant.Equals(identifiant, StringComparison.OrdinalIgnoreCase)).ToList();
        return memes.FirstOrDefault(l => l.MiseAJourDisponible) ?? memes.FirstOrDefault();
    }

    /// <summary>
    /// Un logiciel après l'autre : deux installateurs en même temps se gênent. Un échec n'arrête pas la
    /// liste ; un délai dépassé, si : l'installateur précédent tourne peut-être encore.
    /// </summary>
    /// <param name="mettreAJour">Le moteur ; remplacé dans les tests.</param>
    /// <param name="fini">Appelé après chaque logiciel, pour l'afficher et l'écrire aussitôt.</param>
    public IReadOnlyList<ResultatMiseAJour> Executer(
        Func<DemandeMiseAJour, ResultatMiseAJour> mettreAJour, Action<DemandeMiseAJour>? commence,
        Action<ResultatMiseAJour>? fini, CancellationToken arret)
    {
        var resultats = new List<ResultatMiseAJour>();
        var bloque = false;
        foreach (var demande in AFaire)
        {
            ResultatMiseAJour r;
            if (bloque || arret.IsCancellationRequested) r = new(demande, IssueMiseAJour.NonLancee);
            else
            {
                commence?.Invoke(demande);
                r = mettreAJour(demande);
                bloque = r.Issue == IssueMiseAJour.DelaiDepasse;
            }
            resultats.Add(r);
            fini?.Invoke(r);
        }
        return resultats;
    }

    // ------------------------------------------------------------------ phrases

    public static string Phrase(LogicielEcarte e) => e.Nom + Lang.T(" : ", ": ") + Phrase(e.Motif);

    /// <summary>La raison seule, pour la colonne « État » de la fenêtre.</summary>
    public static string Phrase(MotifEcarte motif) => motif switch
    {
        MotifEcarte.ExcluParChoix => Lang.T("laissé de côté, marqué « Ne jamais mettre à jour »", "left out, marked “Never update”"),
        MotifEcarte.Epingle => Lang.T("laissé de côté, épinglé dans winget", "left out, pinned in winget"),
        MotifEcarte.VersionInconnue => Lang.T("laissé de côté, winget ne connaît pas la version installée", "left out, winget does not know the installed version"),
        MotifEcarte.DejaAJour => Lang.T("rien à faire, aucune version plus récente", "nothing to do, no newer version"),
        _ => Lang.T("introuvable, winget ne le voit pas sur ce poste avec ce compte", "not found, winget does not see it on this computer with this account"),
    };

    public static string Phrase(ResultatMiseAJour r) => r.Demande.Nom + Lang.T(" : ", ": ") + PhraseSansNom(r);

    public static string PhraseSansNom(ResultatMiseAJour r)
    {
        var versions = r.VersionApres is null || r.VersionApres == r.VersionAvant ? r.VersionAvant : $"{r.VersionAvant} → {r.VersionApres}";
        var phrase = r.Issue switch
        {
            IssueMiseAJour.Reussie => Lang.T($"mis à jour, {versions}", $"updated, {versions}"),
            IssueMiseAJour.SansEffet => r.RedemarrageDemande
                ? Lang.T($"installation faite, version encore en {versions} avant le redémarrage", $"installed, version still {versions} until the restart")
                : Lang.T($"winget annonce une réussite, mais la version est restée en {versions}", $"winget reports success, but the version is still {versions}"),
            IssueMiseAJour.DejaAJour => Lang.T($"rien à faire, déjà à jour ({versions})", $"nothing to do, already up to date ({versions})"),
            IssueMiseAJour.Introuvable => Lang.T("introuvable, winget ne le voit plus sur ce poste", "not found, winget no longer sees it on this computer"),
            IssueMiseAJour.DelaiDepasse => Lang.T("délai dépassé. Son installateur tourne peut-être encore : vérifier avant de relancer", "timed out. Its installer may still be running: check before trying again"),
            IssueMiseAJour.Annulee => Lang.T("arrêté à ta demande", "stopped at your request"),
            IssueMiseAJour.NonLancee => Lang.T("pas lancé, la liste s'est arrêtée avant", "not started, the list stopped before it"),
            _ => Lang.T("échec, ", "failed, ") + Raison(r),
        };
        return r.RedemarrageDemande ? phrase + Lang.T(" (redémarrage demandé)", " (restart required)") : phrase;
    }

    private static string Raison(ResultatMiseAJour r)
    {
        // Le mot de winget est expliqué quand il est connu ; sinon il est donné tel quel, sans l'interpréter.
        var raison = r.Statut switch
        {
            "BlockedByPolicy" => Lang.T("une stratégie du poste l'interdit", "a policy on this computer forbids it"),
            "DownloadError" => Lang.T("le téléchargement n'a pas abouti", "the download did not complete"),
            "InstallError" => Lang.T("l'installateur du logiciel a échoué", "the program's installer failed"),
            "NoApplicableInstallers" => Lang.T("aucun installateur ne convient à ce poste", "no installer suits this computer"),
            "NoApplicableUpgrade" => Lang.T("aucune mise à jour ne convient à la façon dont il est installé", "no update suits the way it is installed"),
            { } autre => autre,
            null => Lang.T("winget n'a pas pu la lancer", "winget could not start it"),
        };
        if (r.CodeInstallateur is { } code && code != 0) raison += Lang.T($", code {code}", $", code {code}");
        if (r.CodeErreur is { } hr && hr != 0) raison += $" (0x{hr:X8})";
        return string.IsNullOrWhiteSpace(r.Detail) ? raison : raison + Lang.T(" : ", ": ") + r.Detail.Trim();
    }
}

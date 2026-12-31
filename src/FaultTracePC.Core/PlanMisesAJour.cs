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

    /// <summary>
    /// Cette même version a déjà bloqué ou échoué sur ce poste. Seulement pour « tout » : un logiciel
    /// demandé par son nom est essayé de nouveau.
    /// </summary>
    DejaEchoue,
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
    /// <param name="echecs">Échecs retenus sur ce poste ; ne comptent que pour « tout ».</param>
    public static PlanMisesAJour Preparer(
        IReadOnlyList<LogicielWinget> vus, IReadOnlyCollection<string>? demandes, ChoixLogiciels choix, IReadOnlyCollection<string> epingles,
        IReadOnlyList<EchecRetenu>? echecs = null)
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
                : demandes is null && EchecsMisesAJour.Pour(echecs ?? [], logiciel) is not null ? MotifEcarte.DejaEchoue
                : null;

            if (motif is { } m) ecartes.Add(new(id, logiciel?.Nom ?? id, m));
            else aFaire.Add(new(logiciel!.Identifiant, logiciel.Nom,
                string.IsNullOrWhiteSpace(decision?.Parametres) ? null : decision!.Parametres.Trim(),
                decision?.RemplacerParametres ?? false, logiciel.VersionDisponible));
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
        MotifEcarte.DejaEchoue => Lang.T("laissé de côté, cette version a déjà bloqué ou échoué sur ce poste ; donne son identifiant pour réessayer",
                                         "left out, this version already got stuck or failed on this machine; give its identifier to try again"),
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
            IssueMiseAJour.DelaiDepasse => Lang.T("trop long, abandonné. Son installateur attend peut-être encore : redémarre le poste avant de relancer", "took too long, given up. Its installer may still be waiting: restart the machine before trying again"),
            IssueMiseAJour.Annulee => Lang.T("arrêté à ta demande", "stopped at your request"),
            IssueMiseAJour.NonLancee => Lang.T("pas lancé, la liste s'est arrêtée avant", "not started, the list stopped before it"),
            _ => Lang.T("échec, ", "failed, ") + Raison(r),
        };
        return r.RedemarrageDemande ? phrase + Lang.T(" (redémarrage demandé)", " (restart required)") : phrase;
    }

    private static string Raison(ResultatMiseAJour r)
    {
        // Le mot de winget est expliqué quand il est connu ; sinon il est donné tel quel, sans l'interpréter.
        // Le code d'abord : « InstallError » couvre aussi des cas où l'installateur n'a jamais démarré.
        var raison = SelonLeCode(r.CodeErreur) ?? r.Statut switch
        {
            "InvalidOptions" => Lang.T("winget refuse cette mise à jour", "winget refuses this update"),
            "BlockedByPolicy" => Lang.T("une stratégie du poste l'interdit", "a policy on this computer forbids it"),
            "DownloadError" => Lang.T("le téléchargement n'a pas abouti", "the download did not complete"),
            "InstallError" => Lang.T("l'installateur du logiciel a échoué", "the program's installer failed"),
            "NoApplicableInstallers" => Lang.T("aucun installateur ne convient à ce poste", "no installer suits this computer"),
            "NoApplicableUpgrade" => Lang.T("aucune mise à jour ne convient à la façon dont il est installé", "no update suits the way it is installed"),
            { } autre => autre,
            null => Lang.T("winget n'a pas pu la lancer", "winget could not start it"),
        };
        var hr = r.CodeErreur is { } c && c != 0 ? $"0x{c:X8}" : null;
        // Winget répète parfois le même code à trois endroits : comme code d'installateur, comme
        // erreur, et comme message. Une fois suffit.
        if (r.CodeInstallateur is { } code && code != 0 && $"0x{code:X8}" != hr)
            raison += Lang.T(", code ", ", code ") + (code > int.MaxValue ? $"0x{code:X8}" : code.ToString());
        if (hr is not null) raison += $" ({hr})";
        var detail = r.Detail?.Trim();
        return string.IsNullOrEmpty(detail) || detail.Equals(hr, StringComparison.OrdinalIgnoreCase)
            ? raison : raison + Lang.T(" : ", ": ") + detail;
    }

    /// <summary>
    /// Les codes que winget documente, quand ils disent mieux que son statut ce qui s'est passé
    /// (« returnCodes.md », dépôt de winget). Premier vrai poste, 31/12/2026 : 0x8A15005C s'affichait
    /// « l'installateur du logiciel a échoué », alors que winget n'avait pas pu ouvrir l'archive.
    /// Null : code inconnu, on garde le statut.
    /// </summary>
    private static string? SelonLeCode(int? code) => code is null ? null : unchecked((uint)code.Value) switch
    {
        0x8A15005C => Lang.T("winget n'a pas pu ouvrir l'archive téléchargée", "winget could not extract the downloaded archive"),
        0x8A15005B or 0x8A15005D => Lang.T("winget n'a pas trouvé l'installateur dans l'archive téléchargée", "winget did not find the installer in the downloaded archive"),
        0x8A150011 => Lang.T("le fichier téléchargé n'est pas celui que winget attendait", "the downloaded file is not the one winget expected"),
        0x8A15002D => Lang.T("le fichier téléchargé a été refusé par un contrôle de sécurité", "the downloaded file was refused by a security check"),
        0x8A150056 => Lang.T("son installateur refuse d'être lancé par un administrateur", "its installer refuses to be run by an administrator"),
        0x8A15007D => Lang.T("installé pour un seul utilisateur, il ne peut pas être mis à jour par un administrateur", "installed for a single user, it cannot be updated by an administrator"),
        0x8A150101 or 0x8A150103 or 0x8A150111 => Lang.T("le logiciel est en cours d'utilisation, ferme-le puis recommence", "the program is in use, close it then try again"),
        0x8A15010A => Lang.T("il faut redémarrer le poste, puis recommencer", "the machine must be restarted, then try again"),
        _ => null,
    };
}

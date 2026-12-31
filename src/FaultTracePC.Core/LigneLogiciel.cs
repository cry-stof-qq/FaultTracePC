using FaultTracePC.Winget;

namespace FaultTracePC.Core;

/// <summary>
/// POINT 15, ÉTAPE 2-b — un logiciel tel que la fenêtre des mises à jour le montre, avec la raison
/// pour laquelle on ne peut pas le cocher, s'il y en a une.
/// </summary>
/// <param name="EnRetard">Winget connaît une version plus récente, même si le logiciel est exclu.</param>
/// <param name="Motif">Null : il peut être coché.</param>
/// <param name="Choix">Ce que le fichier des choix dit de lui ; null s'il n'en dit rien.</param>
public sealed record LigneLogiciel(
    string Identifiant, string Nom, string VersionInstallee, string? VersionDisponible,
    EtendueInstallation Etendue, bool EnRetard, MotifEcarte? Motif, ChoixLogiciel? Choix)
{
    /// <summary>« Ne jamais mettre à jour » vient du poste distant, pas de la console : il ne se change que là-bas.</summary>
    public bool ExcluParLePoste { get; init; }

    /// <summary>Cette version a déjà bloqué ou échoué ici : « Tout cocher » passe son tour, on peut la cocher.</summary>
    public EchecRetenu? Echec { get; init; }

    public bool VersionInconnue => string.Equals(VersionInstallee, "Unknown", StringComparison.OrdinalIgnoreCase);

    /// <summary>
    /// Une ligne par logiciel, par nom. Les logiciels qu'aucun catalogue ne propose n'y sont pas :
    /// winget ne pourrait pas les mettre à jour. Ce qui est exclu ou épinglé reste visible, avec sa
    /// raison : une liste qui les cacherait se lirait « il n'y a rien ». Fonction pure.
    /// </summary>
    public static IReadOnlyList<LigneLogiciel> Construire(
        IReadOnlyList<LogicielWinget> vus, ChoixLogiciels choix, IReadOnlyCollection<string> epingles, ChoixLogiciels? duPoste = null,
        IReadOnlyList<EchecRetenu>? echecs = null)
    {
        var identifiants = vus.Where(l => l.Catalogue is not null).Select(l => l.Identifiant)
            .Distinct(StringComparer.OrdinalIgnoreCase).ToList();
        // Le même tri que celui qui décidera de ce qui est lancé : la liste ne peut pas dire autre chose.
        var ensemble = duPoste is null ? choix : ChoixLogiciels.Reunir(choix, duPoste);
        var motifs = PlanMisesAJour.Preparer(vus, identifiants, ensemble, epingles).Ecartes
            .ToDictionary(e => e.Identifiant, e => e.Motif, StringComparer.OrdinalIgnoreCase);

        return identifiants.Select(id =>
            {
                var l = PlanMisesAJour.Choisir(vus, id)!;
                return new LigneLogiciel(l.Identifiant, l.Nom, l.VersionInstallee, l.VersionDisponible, l.Etendue,
                    l.MiseAJourDisponible, motifs.TryGetValue(id, out var m) ? m : null, ensemble.Pour(id))
                {
                    ExcluParLePoste = m == MotifEcarte.ExcluParChoix && motifs.ContainsKey(id) && choix.Pour(id)?.JamaisMettreAJour != true,
                    Echec = EchecsMisesAJour.Pour(echecs ?? [], l),
                };
            })
            .OrderBy(l => l.Nom, StringComparer.CurrentCultureIgnoreCase).ToList();
    }

    /// <summary>
    /// Ce que winget dirait maintenant de la liste, après une mise à jour réussie. Évite de tout
    /// rechercher pour une seule ligne. Fonction pure.
    /// </summary>
    public static IReadOnlyList<LogicielWinget> ApresMiseAJour(IReadOnlyList<LogicielWinget> vus, ResultatMiseAJour r)
    {
        if (r.Issue != IssueMiseAJour.Reussie || r.VersionApres is null) return vus;
        return vus.Select(l => l.Identifiant.Equals(r.Demande.Identifiant, StringComparison.OrdinalIgnoreCase) && l.MiseAJourDisponible
            ? l with { VersionInstallee = r.VersionApres, MiseAJourDisponible = false }
            : l).ToList();
    }
}

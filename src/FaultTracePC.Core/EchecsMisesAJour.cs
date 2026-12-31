using System.Text.Json;
using System.Text.Json.Serialization;
using FaultTracePC.Winget;

namespace FaultTracePC.Core;

/// <summary>Une mise à jour qui n'a pas marché sur CE poste, pour CETTE version.</summary>
public sealed record EchecRetenu(string Identifiant, string Version, IssueMiseAJour Issue, DateTime Date);

/// <summary>
/// 1.15.1 (go de l'auteur le 31/12/2026) — se souvenir de ce qui a bloqué ou échoué. Premier vrai poste :
/// un installateur bloqué a arrêté toute la liste ; « Tout cocher » l'aurait repris la fois suivante, et
/// les logiciels d'après n'auraient jamais eu leur tour.
///
/// CE N'EST PAS UNE EXCLUSION. « Tout cocher » passe son tour, mais on peut toujours cocher ce logiciel.
/// Une version plus récente, ou une réussite, efface le souvenir.
///
/// Tenu par le poste où l'échec a eu lieu : le même logiciel peut très bien passer ailleurs. Un fichier
/// illisible se lit donc comme vide : on y perd une commodité, pas une protection (à l'inverse du
/// fichier des choix).
/// </summary>
public static class EchecsMisesAJour
{
    public static string Chemin => Path.Combine(RemoteConfig.BaseDir, "logiciels-echecs.json");

    private static readonly JsonSerializerOptions Json = new() { WriteIndented = true, Converters = { new JsonStringEnumConverter() } };

    public static IReadOnlyList<EchecRetenu> Lire(string? chemin = null)
    {
        chemin ??= Chemin;
        try
        {
            if (!File.Exists(chemin)) return [];
            var lus = JsonSerializer.Deserialize<List<EchecRetenu?>>(File.ReadAllText(chemin), Json) ?? [];
            return lus.OfType<EchecRetenu>().Where(e => !string.IsNullOrEmpty(e.Identifiant) && !string.IsNullOrEmpty(e.Version)).ToList();
        }
        catch (Exception ex) { ErrorLog.Write("EchecsMisesAJour.Lire", ex); return []; }
    }

    /// <summary>À appeler après chaque logiciel, sur le poste mis à jour. Ne lève pas.</summary>
    public static void Noter(ResultatMiseAJour r)
    {
        try
        {
            var avant = Lire();
            var apres = Apres(avant, r, DateTime.Now);
            if (apres.SequenceEqual(avant) || !RemoteConfig.ProtegerLeDossier()) return;
            var provisoire = Chemin + ".tmp";
            File.WriteAllText(provisoire, JsonSerializer.Serialize(apres, Json));
            File.Move(provisoire, Chemin, overwrite: true);
        }
        catch (Exception ex) { ErrorLog.Write("EchecsMisesAJour.Noter", ex); }
    }

    /// <summary>La liste après ce résultat. Fonction pure.</summary>
    public static IReadOnlyList<EchecRetenu> Apres(IReadOnlyList<EchecRetenu> avant, ResultatMiseAJour r, DateTime maintenant)
    {
        var retenir = MeriteDEtreRetenu(r);
        var oublier = r.Issue is IssueMiseAJour.Reussie or IssueMiseAJour.DejaAJour;
        if (!retenir && !oublier) return avant;
        var liste = avant.Where(e => !e.Identifiant.Equals(r.Demande.Identifiant, StringComparison.OrdinalIgnoreCase)).ToList();
        if (retenir) liste.Add(new(r.Demande.Identifiant, r.Demande.VersionProposee!, r.Issue, maintenant));
        return liste;
    }

    /// <summary>
    /// Seulement ce qui recommencera pareil. Un réseau coupé, un logiciel ouvert ou un redémarrage en
    /// attente peuvent se passer mieux la fois suivante : ils ne sont pas retenus.
    /// </summary>
    internal static bool MeriteDEtreRetenu(ResultatMiseAJour r) => !string.IsNullOrEmpty(r.Demande.VersionProposee) && r.Issue switch
    {
        IssueMiseAJour.DelaiDepasse => true,
        IssueMiseAJour.SansEffet => !r.RedemarrageDemande,
        IssueMiseAJour.Echec => r.Statut is not (null or "DownloadError") && !r.RedemarrageDemande
            && unchecked((uint)(r.CodeErreur ?? 0)) is not (0x8A150101 or 0x8A150103 or 0x8A150111 or 0x8A15010A),
        _ => false,
    };

    /// <summary>L'échec retenu pour la version proposée aujourd'hui ; null s'il n'y en a pas.</summary>
    public static EchecRetenu? Pour(IReadOnlyList<EchecRetenu> echecs, LogicielWinget l) => echecs.FirstOrDefault(e =>
        l.MiseAJourDisponible && e.Identifiant.Equals(l.Identifiant, StringComparison.OrdinalIgnoreCase) && e.Version == l.VersionDisponible);

    public static string Phrase(EchecRetenu e) => e.Issue == IssueMiseAJour.DelaiDepasse
        ? Lang.T($"a bloqué le {Lang.Date(e.Date)} : « Tout cocher » passe son tour", $"got stuck on {Lang.Date(e.Date)}: “Tick everything” skips it")
        : Lang.T($"a échoué le {Lang.Date(e.Date)} : « Tout cocher » passe son tour", $"failed on {Lang.Date(e.Date)}: “Tick everything” skips it");
}

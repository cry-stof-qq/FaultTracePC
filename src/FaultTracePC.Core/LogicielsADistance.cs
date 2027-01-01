using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using FaultTracePC.Winget;

namespace FaultTracePC.Core;

/// <summary>
/// POINT 15, ÉTAPE 2-c (validé par l'auteur le 31/12/2026) — ce que la console demande à un poste.
/// Déposé sur le poste par la gestion à distance de Windows, avec le compte administrateur du
/// déploiement, puis lu par « FaultTracePC.Cli.exe --software-request » sous le compte système.
/// Le service de surveillance n'intervient pas : il reste en lecture seule.
/// </summary>
/// <param name="Identifiants">Null : seulement lister. Sinon, les logiciels cochés dans la console.</param>
/// <param name="Choix">Les choix de la console ; ceux du poste s'y ajoutent sur place.</param>
/// <param name="Store">1.15.2 : demander au Microsoft Store du poste de mettre à jour ses applications.</param>
public sealed record DemandeDistante(int Format, IReadOnlyList<string>? Identifiants, ChoixLogiciels Choix, bool Store = false)
{
    public const int FormatActuel = 1;

    /// <summary>
    /// Un format à part : un poste plus ancien ignorerait « Store » et répondrait par une simple liste.
    /// Là, il refuse la demande (« demande »), et la console sait quoi dire.
    /// </summary>
    public const int FormatStore = 2;

    public static DemandeDistante PourLeStore() => new(FormatStore, null, new ChoixLogiciels { Format = ChoixLogiciels.FormatActuel }, Store: true);
}

public enum TypeDeMessage { Liste, Ecarte, Commence, Etape, Resultat, Erreur, Fin, StoreAccepte, Store }

/// <summary>
/// Une ligne de la réponse, en JSON. Des CODES, jamais de phrase : c'est la console qui les écrit,
/// dans sa langue (même règle que le journal de déploiement).
/// </summary>
public sealed record MessageDistant(TypeDeMessage Type)
{
    /// <summary>Liste : ce que winget voit sur le poste, sous le compte système.</summary>
    public IReadOnlyList<LogicielWinget>? Logiciels { get; init; }

    /// <summary>Liste : les choix enregistrés sur le poste lui-même.</summary>
    public ChoixLogiciels? Choix { get; init; }

    /// <summary>
    /// Liste : quelqu'un a une session ouverte sur le poste, même verrouillée. Demande de l'auteur du
    /// 31/12/2026 : l'administrateur doit le savoir AVANT de lancer. Pas de nom : il n'est pas utile.
    /// </summary>
    public bool? SessionOuverte { get; init; }

    /// <summary>Liste : échecs retenus par le poste. Absent d'un poste en 1.15.0.</summary>
    public IReadOnlyList<EchecRetenu>? Echecs { get; init; }

    public LogicielEcarte? Ecarte { get; init; }
    public string? Identifiant { get; init; }
    public EtapeMiseAJour? Etape { get; init; }
    public ResultatMiseAJour? Resultat { get; init; }

    /// <summary>Store : ce qui a changé de version pendant l'observation ; vide si rien.</summary>
    public IReadOnlyList<MajDuStore>? Changements { get; init; }

    /// <summary>Erreur : connexion, adresse, absent, muet, perdu (script) ; demande, choix, winget, store, occupe, interne (poste).</summary>
    public string? Code { get; init; }

    /// <summary>Texte brut de Windows ou de winget : cité, jamais interprété.</summary>
    public string? Detail { get; init; }

    private static readonly JsonSerializerOptions Json = new()
    {
        PropertyNameCaseInsensitive = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        Converters = { new JsonStringEnumConverter() },
    };

    public string EnLigne() => JsonSerializer.Serialize(this, Json);

    /// <summary>Null si la ligne n'est pas lisible : l'appelant le compte, il ne devine pas.</summary>
    public static MessageDistant? Lire(string ligne)
    {
        try { return JsonSerializer.Deserialize<MessageDistant>(ligne, Json); }
        catch (JsonException) { return null; }
    }

    public static string EcrireDemande(DemandeDistante demande) => JsonSerializer.Serialize(demande, Json);

    /// <summary>Null si elle est abîmée ou d'un autre format : rien n'est alors mis à jour.</summary>
    public static DemandeDistante? LireDemande(string texte)
    {
        try
        {
            var d = JsonSerializer.Deserialize<DemandeDistante>(texte, Json);
            return d is { Format: DemandeDistante.FormatActuel, Store: false, Choix.Logiciels: not null }
                    or { Format: DemandeDistante.FormatStore, Store: true, Choix.Logiciels: not null }
                && d.Choix.Logiciels.All(l => l is not null && !string.IsNullOrWhiteSpace(l.Identifiant)) ? d : null;
        }
        catch (JsonException) { return null; }
    }
}

/// <summary>Le script qui porte la demande jusqu'au poste ; embarqué comme celui du déploiement.</summary>
public static class ScriptLogicielsADistance
{
    public const string NomRessource = "FaultTracePC.Logiciels-A-Distance.ps1";
    public const string NomFichier = "Logiciels-A-Distance.ps1";

    public static byte[] Octets() => ScriptDeDeploiement.OctetsDe(NomRessource);

    /// <summary>Écrase toujours : la version embarquée fait foi.</summary>
    public static string Extraire(string dossier)
    {
        Directory.CreateDirectory(dossier);
        var chemin = Path.Combine(dossier, NomFichier);
        File.WriteAllBytes(chemin, Octets());
        return chemin;
    }
}

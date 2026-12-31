using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace FaultTracePC.Core;

/// <summary>Ce qu'un administrateur a décidé pour UN logiciel.</summary>
public sealed class ChoixLogiciel
{
    /// <summary>Identifiant winget (« GLPI-Project.GLPI-Agent »).</summary>
    public string Identifiant { get; set; } = "";

    /// <summary>Nom affiché, pour s'y retrouver en lisant le fichier.</summary>
    public string Nom { get; set; } = "";

    /// <summary>« Ne jamais mettre à jour ». Respecté même par « Tout cocher ».</summary>
    public bool JamaisMettreAJour { get; set; }

    /// <summary>Paramètres donnés à l'installateur ; vide : ceux que winget connaît.</summary>
    public string Parametres { get; set; } = "";

    /// <summary>Vrai : <see cref="Parametres"/> remplace ceux de winget. Faux : s'y ajoute.</summary>
    public bool RemplacerParametres { get; set; }

    /// <summary>Ni exclusion ni paramètre : cette ligne ne dit rien, elle n'est pas gardée.</summary>
    [JsonIgnore]
    public bool Vide => !JamaisMettreAJour && string.IsNullOrWhiteSpace(Parametres);
}

/// <summary>Résultat d'une lecture : les choix, ou pourquoi on ne les connaît pas.</summary>
public sealed record LectureChoix(ChoixLogiciels? Choix, string? Erreur);

/// <summary>
/// POINT 15, ÉTAPE 2-a (31/12/2026) — les choix de mise à jour, logiciel par logiciel, dans un seul
/// fichier : <c>C:\ProgramData\FaultTracePC\logiciels.json</c>. Il se copie d'un poste à l'autre.
///
/// VIDE AU DÉPART. Aucune exclusion n'est livrée d'avance (demande de l'auteur du 26/12/2026) :
/// ce qui compte dans un parc n'a pas de sens dans un autre.
///
/// POURQUOI DANS ProgramData ET PAS DANS LES DOCUMENTS. Les paramètres écrits ici sont exécutés avec
/// des droits d'administrateur : celui qui écrit ce fichier commande l'installation. Ce dossier est
/// réservé aux administrateurs (point 141) ; et deux administrateurs d'un même poste y lisent les
/// mêmes exclusions.
///
/// UN FICHIER ILLISIBLE N'EST PAS UN FICHIER VIDE. Le prendre pour vide mettrait à jour les logiciels
/// qu'on avait exclus. La lecture rend alors une erreur, et rien n'est mis à jour.
/// </summary>
public sealed class ChoixLogiciels
{
    public const int FormatActuel = 1;

    /// <summary>Zéro si le fichier ne le dit pas : il n'a pas été écrit par FaultTracePC.</summary>
    public int Format { get; set; }

    public List<ChoixLogiciel> Logiciels { get; set; } = new();

    public static string Chemin => Path.Combine(RemoteConfig.BaseDir, "logiciels.json");

    private static readonly JsonSerializerOptions Json = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true,
        // Lisible à l'œil nu : « é » et non « \u00E9 ». Ce fichier n'est jamais mis dans une page web.
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    };

    public ChoixLogiciel? Pour(string identifiant) =>
        Logiciels.FirstOrDefault(l => l.Identifiant.Equals(identifiant, StringComparison.OrdinalIgnoreCase));

    /// <summary>Remplace la ligne de ce logiciel, ou l'enlève si elle ne dit plus rien.</summary>
    public void Definir(ChoixLogiciel choix)
    {
        Logiciels.RemoveAll(l => l.Identifiant.Equals(choix.Identifiant, StringComparison.OrdinalIgnoreCase));
        if (!choix.Vide) Logiciels.Add(choix);
    }

    /// <summary>
    /// POINT 15, ÉTAPE 2-c — les choix de la console et ceux du poste, ensemble (validé par l'auteur le
    /// 31/12/2026) : « Ne jamais mettre à jour » d'un côté ou de l'autre suffit ; pour les paramètres,
    /// ceux de la console l'emportent quand elle en a. Fonction pure.
    /// </summary>
    public static ChoixLogiciels Reunir(ChoixLogiciels console, ChoixLogiciels poste)
    {
        var r = new ChoixLogiciels { Format = FormatActuel };
        foreach (var id in console.Logiciels.Concat(poste.Logiciels).Select(l => l.Identifiant).Distinct(StringComparer.OrdinalIgnoreCase))
        {
            var c = console.Pour(id);
            var p = poste.Pour(id);
            var parametres = string.IsNullOrWhiteSpace(c?.Parametres) ? p : c;
            r.Definir(new ChoixLogiciel
            {
                Identifiant = id,
                Nom = c?.Nom ?? p?.Nom ?? "",
                JamaisMettreAJour = c?.JamaisMettreAJour == true || p?.JamaisMettreAJour == true,
                Parametres = parametres?.Parametres ?? "",
                RemplacerParametres = parametres?.RemplacerParametres ?? false,
            });
        }
        return r;
    }

    /// <summary>Fichier absent : aucun choix, ce n'est pas une erreur.</summary>
    public static LectureChoix Lire(string? chemin = null)
    {
        chemin ??= Chemin;
        try
        {
            if (!File.Exists(chemin)) return new(new ChoixLogiciels { Format = FormatActuel }, null);
            var lu = JsonSerializer.Deserialize<ChoixLogiciels>(File.ReadAllText(chemin), Json);
            if (lu is null || lu.Logiciels is null || lu.Logiciels.Any(l => l is null || string.IsNullOrWhiteSpace(l.Identifiant)))
                return new(null, Lang.T($"Le fichier des choix est incomplet : {chemin}", $"The choices file is incomplete: {chemin}"));
            if (lu.Format != FormatActuel)
                return new(null, Lang.T($"Le fichier des choix vient d'une autre version de FaultTracePC : {chemin}",
                                        $"The choices file comes from another version of FaultTracePC: {chemin}"));
            return new(lu, null);
        }
        catch (Exception ex)
        {
            return new(null, Lang.T($"Le fichier des choix est illisible : {chemin} ({ex.Message})",
                                    $"The choices file cannot be read: {chemin} ({ex.Message})"));
        }
    }

    /// <summary>
    /// Écrit à côté puis remplace : une coupure ne laisse pas un fichier à moitié écrit, donc des
    /// exclusions perdues. Rend une phrase d'erreur, ou null.
    /// </summary>
    public string? Enregistrer(string? chemin = null)
    {
        // Refus, et non simple avertissement : sans protection, un utilisateur du poste pourrait
        // écrire des paramètres exécutés avec les droits d'un administrateur.
        if (chemin is null && !RemoteConfig.ProtegerLeDossier())
            return Lang.T($"Choix non enregistrés : l'accès au dossier {RemoteConfig.BaseDir} n'a pas pu être limité aux administrateurs.",
                          $"Choices not saved: access to the folder {RemoteConfig.BaseDir} could not be limited to administrators.");
        chemin ??= Chemin;
        try
        {
            Format = FormatActuel;
            Logiciels = Logiciels.Where(l => !l.Vide).OrderBy(l => l.Identifiant, StringComparer.OrdinalIgnoreCase).ToList();
            var provisoire = chemin + ".tmp";
            File.WriteAllText(provisoire, JsonSerializer.Serialize(this, Json));
            File.Move(provisoire, chemin, overwrite: true);
            return null;
        }
        catch (Exception ex)
        {
            return Lang.T($"Choix non enregistrés : {ex.Message}", $"Choices not saved: {ex.Message}");
        }
    }
}

namespace FaultTracePC.Core.Collectors;

/// <summary>Une ligne de « winget pin list » : un logiciel épinglé.</summary>
/// <param name="Nom">Nom affiché par winget. Peut finir par « … » s'il a été coupé.</param>
/// <param name="Identifiant">Identifiant winget ; <c>null</c> s'il a été coupé (jamais deviné).</param>
/// <param name="Version">Version écrite par winget sur la ligne de l'épingle.</param>
/// <param name="Source">Source winget (« winget », « msstore »…).</param>
/// <param name="Type">
/// Le type d'épingle, tel qu'écrit par winget (« Pinning », « Blocking », « Gating »…),
/// avec ce qui le suit éventuellement sur la ligne. Gardé tel quel : il n'est pas traduit
/// par winget, et la forme exacte d'une épingle « Gating » n'est pas encore mesurée.
/// </param>
public sealed record EpingleWinget(
    string Nom,
    string? Identifiant,
    string Version,
    string Source,
    string Type);

/// <summary>Résultat de la lecture d'une sortie de « winget pin list ».</summary>
/// <param name="Etat">
/// <see cref="EtatLectureWinget.AucunTableau"/> ne veut PAS dire « aucune épingle » à lui
/// seul : c'est au lancement, avec le code de sortie de winget, de le dire.
/// </param>
/// <param name="Epingles">Les lignes lues, dans l'ordre de la sortie.</param>
/// <param name="LignesIllisibles">Lignes du tableau décalées : comptées, jamais devinées.</param>
public sealed record LectureEpinglesWinget(
    EtatLectureWinget Etat,
    IReadOnlyList<EpingleWinget> Epingles,
    int LignesIllisibles);

/// <summary>
/// POINT 137 (constaté le 20/12/2026), lot A — lit le tableau de « winget pin list ».
/// Fonction pure : elle reçoit le texte, elle ne lance rien.
///
/// POURQUOI. « winget upgrade » laisse de côté les logiciels épinglés SANS LE DIRE
/// (capture du 20/12/2026 : aucune ligne à leur sujet). Sur le poste de l'auteur, GLPI-Agent
/// avait une mise à jour et le rapport n'en disait rien : un lecteur pouvait le croire à
/// jour. La liste des épingles se demande donc à part, à winget lui-même.
///
/// POURQUOI UN LECTEUR À PART. <see cref="LecteurWinget"/> prend une colonne au début de
/// chaque mot de l'en-tête et exige cinq mots. Ici, la dernière colonne a un titre en
/// DEUX mots (« Type d’épingle », « Pin type » en anglais). Les quatre premières colonnes
/// (nom, identifiant, version, source) se prennent donc au début de leur mot, comme
/// ailleurs ; tout ce qui suit le début du cinquième mot est le type d'épingle, gardé tel
/// quel. Les mêmes règles qu'ailleurs s'appliquent : lignes rejouées comme un terminal,
/// valeurs alignées pile au début de leur colonne, identifiant coupé jamais deviné.
///
/// LA SORTIE REDIRIGÉE, MESURÉE LE 20/12/2026 (poste de l'auteur,
/// « cmd /c winget pin list --disable-interactivity > fichier », code de sortie 0) :
/// UTF-8 sans BOM, fins de ligne CRLF, aucune animation, aucune phrase sous le tableau ;
/// « GLPI Agent 1.22 » remplit sa colonne et ne laisse qu'un espace avant l'identifiant.
/// Non mesuré : la sortie quand AUCUNE épingle n'existe, et la ligne d'une épingle « Gating ».
/// </summary>
public static class LecteurEpinglesWinget
{
    /// <summary>Nom, identifiant, version, source — puis le type, d'un mot ou plus.</summary>
    internal const int ColonnesFixes = 4;

    public static LectureEpinglesWinget Lire(string? sortie)
    {
        var lignes = LecteurWinget.Lignes(sortie);
        bool refuse = false;

        for (int i = 1; i < lignes.Count; i++)
        {
            if (!LecteurWinget.EstLigneDeTirets(lignes[i])) continue;

            var debuts = LecteurWinget.DebutsDeColonnes(lignes[i - 1]);
            if (debuts.Count < ColonnesFixes + 1)
            {
                refuse = true;
                continue;
            }
            var colonnes = debuts.Take(ColonnesFixes + 1).ToList();

            var epingles = new List<EpingleWinget>();
            int illisibles = 0;
            for (int j = i + 1; j < lignes.Count; j++)
            {
                var ligne = lignes[j];
                if (ligne.Length <= colonnes[^1]) break;

                var lue = LireLigne(ligne, colonnes, out bool finDuTableau);
                if (finDuTableau) break;
                if (lue is null) illisibles++;
                else epingles.Add(lue);
            }
            // Un seul tableau dans « winget pin list » : on s'arrête au premier.
            return new LectureEpinglesWinget(EtatLectureWinget.Lu, epingles, illisibles);
        }

        return new LectureEpinglesWinget(refuse ? EtatLectureWinget.EnTeteInattendu : EtatLectureWinget.AucunTableau,
                                         Array.Empty<EpingleWinget>(), 0);
    }

    /// <summary>
    /// Lit une ligne. Rend <c>null</c> si elle est décalée. <paramref name="finDuTableau"/>
    /// passe à vrai quand la ligne est une phrase : la source contient alors des espaces.
    /// </summary>
    private static EpingleWinget? LireLigne(string ligne, List<int> colonnes, out bool finDuTableau)
    {
        finDuTableau = false;
        string Cellule(int c)
        {
            int debut = colonnes[c];
            int fin = c + 1 < colonnes.Count ? Math.Min(colonnes[c + 1], ligne.Length) : ligne.Length;
            return debut < fin ? ligne[debut..fin].Trim() : "";
        }

        var source = Cellule(3);
        if (source.Contains(' '))
        {
            finDuTableau = true;
            return null;
        }

        for (int c = 0; c < colonnes.Count; c++)
        {
            int debut = colonnes[c];
            if (ligne[debut] == ' ') return null;
            if (c > 0 && ligne[debut - 1] != ' ') return null;
        }

        var nom = Cellule(0);
        var identifiant = Cellule(1);
        var version = Cellule(2);
        var type = Cellule(4);
        if (identifiant.Contains(' ') || identifiant.Length == 0 || version.Length == 0 || source.Length == 0 || type.Length == 0)
            return null;

        return new EpingleWinget(
            Nom: nom,
            Identifiant: identifiant.EndsWith(LecteurWinget.PointsDeSuspension) ? null : identifiant,
            Version: version,
            Source: source,
            Type: type);
    }
}

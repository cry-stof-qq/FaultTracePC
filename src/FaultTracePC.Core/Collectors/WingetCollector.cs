using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.Versioning;
using System.Security.Principal;
using System.Text;

namespace FaultTracePC.Core.Collectors;

/// <summary>Les deux étendues d'installation que winget distingue.</summary>
public enum EtendueWinget
{
    /// <summary>« --scope machine » : installé pour tous les comptes du poste.</summary>
    Machine,

    /// <summary>« --scope user » : installé dans le profil du compte qui lance winget.</summary>
    Utilisateur,
}

/// <summary>Les étendues où un même logiciel a été vu (il peut l'être dans les deux).</summary>
[Flags]
public enum EtenduesWinget
{
    Aucune = 0,
    Machine = 1,
    Utilisateur = 2,
}

/// <summary>
/// Ce qu'une interrogation de winget a donné. Plan du lot 1, point 5 : chaque état
/// qui n'est pas <see cref="Lu"/> dit POURQUOI on ne sait pas — aucun ne veut dire
/// « tout est à jour ».
/// </summary>
public enum EtatWinget
{
    /// <summary>Code de sortie 0 et au moins un tableau lu.</summary>
    Lu,

    /// <summary>
    /// Code de sortie 0 et aucun tableau. winget n'a rien signalé ; sa propre phrase
    /// est gardée dans <see cref="InterrogationWinget.Message"/>, pour que le rapport
    /// la CITE plutôt que de conclure à sa place.
    /// </summary>
    RienDeSignale,

    /// <summary>Code de sortie 0, mais un tableau dont l'en-tête n'a pas la forme attendue.</summary>
    TableauIllisible,

    /// <summary>Code de sortie différent de 0 : source injoignable, filtrage, erreur de winget…</summary>
    Echec,

    /// <summary>winget n'a pas rendu la main dans le délai ; il a été arrêté.</summary>
    DelaiDepasse,

    /// <summary>winget introuvable pour ce compte (absent, ou non enregistré pour lui).</summary>
    WingetAbsent,

    /// <summary>
    /// FaultTracePC tourne sous le compte système (diagnostic à distance) : la ligne de
    /// commande winget n'y est pas prise en charge (Microsoft) ; elle n'est pas lancée.
    /// Depuis le point 15, lot 1-b1, la recherche « pour tout le poste » y passe par
    /// l'interface de winget : cet état ne reste que pour « pour ce compte » (invisible
    /// depuis SYSTEM) et pour les épingles (commande de la ligne de commande).
    /// </summary>
    NonVerifieSousSysteme,
}

/// <summary>Une interrogation de winget, pour une étendue.</summary>
/// <param name="CodeDeSortie">Code rendu par winget, s'il a tourné jusqu'au bout.</param>
/// <param name="Message">
/// Première ligne non vide de ce que winget a écrit, telle quelle (dans la langue de
/// winget), ou la description de l'exception. Sert à dire la raison d'un échec.
/// </param>
public sealed record InterrogationWinget(
    EtendueWinget Etendue,
    EtatWinget Etat,
    int? CodeDeSortie,
    string? Message,
    LectureWinget? Lecture)
{
    /// <summary>
    /// Le code au format où Microsoft documente les erreurs de winget (« 0x8A15… »).
    /// winget rend un HRESULT : en entier signé il est négatif et illisible.
    /// </summary>
    public string? CodeHexadecimal => CodeDeSortie is int c ? $"0x{unchecked((uint)c):X8}" : null;
}

/// <summary>
/// POINT 137 — l'interrogation « winget pin list » : les logiciels épinglés, que
/// « winget upgrade » laisse de côté sans le dire. Mêmes états que les mises à jour ;
/// <see cref="EtatWinget.RienDeSignale"/> garde la phrase de winget pour la citer.
/// </summary>
public sealed record InterrogationEpingles(
    EtatWinget Etat,
    int? CodeDeSortie,
    string? Message,
    LectureEpinglesWinget? Lecture)
{
    /// <summary>Le code au format où Microsoft documente les erreurs de winget.</summary>
    public string? CodeHexadecimal => CodeDeSortie is int c ? $"0x{unchecked((uint)c):X8}" : null;
}

/// <summary>Un logiciel qui a une mise à jour, après réunion des deux étendues.</summary>
/// <param name="Tableau">Plus petit numéro de tableau où il a été lu (voir <see cref="MiseAJourWinget.Tableau"/>).</param>
public sealed record LogicielAMettreAJour(
    string Nom,
    string? Identifiant,
    string VersionInstallee,
    string VersionDisponible,
    string Source,
    EtenduesWinget Etendues,
    int Tableau,
    bool NomCoupe,
    bool VersionCoupee);

/// <summary>Le bilan des deux interrogations, et la liste réunie.</summary>
public sealed record BilanWinget(
    IReadOnlyList<InterrogationWinget> Interrogations,
    IReadOnlyList<LogicielAMettreAJour> Logiciels)
{
    /// <summary>
    /// Vrai seulement si les DEUX étendues ont répondu normalement. Faux : la liste est
    /// partielle, et le rapport doit le dire (point 5).
    /// </summary>
    public bool Complet =>
        Interrogations.Count > 0 &&
        Interrogations.All(i => i.Etat is EtatWinget.Lu or EtatWinget.RienDeSignale);

    /// <summary>Lignes de tableau qu'on n'a pas pu lire, toutes étendues confondues.</summary>
    public int LignesIllisibles => Interrogations.Sum(i => i.Lecture?.LignesIllisibles ?? 0);

    /// <summary>
    /// POINT 137 — la liste des épingles. <c>null</c> : pas demandée (rapport antérieur au
    /// point 137). Ne change pas <see cref="Complet"/> : elle complète la liste des mises à
    /// jour, elle n'en fait pas partie.
    /// </summary>
    public InterrogationEpingles? Epingles { get; init; }
}

/// <summary>
/// POINT 15, LOT 1b de la 1.10.0 (go de l'auteur le 26/10/2026).
/// Lance « winget upgrade » pour chaque étendue, lit la réponse avec
/// <see cref="LecteurWinget"/>, et réunit les deux listes.
///
/// CE QUE CE CODE NE FAIT PAS
/// Il n'installe rien : « winget upgrade » SANS identifiant ni « --all » ne fait que
/// lister. Les options qui agissent (--all, --allow-reboot, --force…) ne sont jamais
/// passées ici. Et il n'est appelé par rien tant que la case à cocher du lot 1d
/// n'existe pas : winget contacte Internet, et le logiciel promet de ne jamais le
/// faire sans case cochée.
///
/// POURQUOI DEUX INTERROGATIONS (mesures du 26/10/2026, poste de l'auteur)
/// La liste sans « --scope » n'est pas la réunion des deux étendues : Notepad++,
/// en retard côté utilisateur, n'y figurait pas. Et un même logiciel peut apparaître
/// des deux côtés — Microsoft.WSL, sous deux noms différents. On interroge donc
/// « machine » puis « user », et on réunit PAR IDENTIFIANT.
///
/// POURQUOI PAS SOUS LE COMPTE SYSTÈME
/// Documentation Microsoft (WinGet, « Troubleshooting ») : la ligne de commande winget
/// n'est pas prise en charge sous SYSTEM. Le diagnostic à distance tourne sous SYSTEM :
/// il rend « non vérifié » sans rien lancer. Le module PowerShell Microsoft.WinGet.Client,
/// documenté pour SYSTEM, est prévu dans un lot suivant, après essai sur le parc.
/// </summary>
[SupportedOSPlatform("windows")]
public static class WingetCollector
{
    /// <summary>Délai par interrogation (plan du lot 1, point 3).</summary>
    public static readonly TimeSpan Delai = TimeSpan.FromMinutes(1);

    /// <summary>
    /// POINT 137 — délai de « winget pin list », qui ne lit que la liste locale des épingles.
    /// Il est en plus pris sur ce qui reste des deux minutes annoncées dans l'info-bulle de
    /// la case (« Ajoute jusqu'à deux minutes à l'analyse ») : la promesse reste vraie.
    /// </summary>
    public static readonly TimeSpan DelaiEpingles = TimeSpan.FromSeconds(30);

    /// <summary>En dessous de ce temps restant, la liste des épingles n'est pas demandée.</summary>
    internal static readonly TimeSpan DelaiEpinglesMinimum = TimeSpan.FromSeconds(5);

    /// <summary>
    /// Délai accordé à « winget pin list » après <paramref name="ecoule"/> passé sur les deux
    /// interrogations ; <c>null</c> s'il ne reste pas assez de temps. Fonction pure : testée.
    /// </summary>
    internal static TimeSpan? DelaiRestantPourEpingles(TimeSpan ecoule)
    {
        var reste = Delai + Delai - ecoule;
        if (reste > DelaiEpingles) reste = DelaiEpingles;
        return reste >= DelaiEpinglesMinimum ? reste : null;
    }

    /// <summary>Longueur au-delà de laquelle un message de winget est raccourci.</summary>
    internal const int LongueurMessageMax = 300;

    /// <summary>
    /// Arguments d'une interrogation. Fonction pure : testée.
    /// « --disable-interactivity » : sans elle, winget peut attendre une réponse au
    /// clavier que personne ne donnera. « --accept-source-agreements » : sans elle, la
    /// première utilisation de la source s'arrête sur une question d'acceptation.
    /// « --include-unknown » n'est PAS passé (point 25 de la feuille de route).
    /// </summary>
    public static List<string> Arguments(EtendueWinget etendue) => new()
    {
        "upgrade",
        "--scope", etendue == EtendueWinget.Machine ? "machine" : "user",
        "--disable-interactivity",
        "--accept-source-agreements",
    };

    /// <summary>
    /// POINT 137 — arguments de « winget pin list ». Lecture seule : « pin list » ne fait
    /// que lister ; « pin add » et « pin remove » ne sont jamais passés. Fonction pure : testée.
    /// « --accept-source-agreements » (31/12/2026) : « pin list » ouvre aussi les sources. Sur un
    /// poste où personne n'a encore utilisé winget, il échouait donc, faute de réponse à la
    /// question d'acceptation (code source de winget, PinCommand.cpp et PromptFlow.cpp).
    /// </summary>
    public static List<string> ArgumentsEpingles() => new()
    {
        "pin", "list",
        "--disable-interactivity",
        "--accept-source-agreements",
    };

    /// <summary>
    /// Interroge les deux étendues, l'une après l'autre, puis la liste des épingles
    /// (trois minutes au plus). Ne lève pas : chaque échec devient un état, pour que le
    /// rapport puisse le dire.
    /// </summary>
    public static BilanWinget Collecter()
    {
        var etendues = new[] { EtendueWinget.Machine, EtendueWinget.Utilisateur };

        // Point 15, lot 1-b1 : sous SYSTEM, la ligne de commande n'est pas prise en charge
        // (Microsoft) ; l'interface de winget, chargée dans le processus, l'est (essais 1-M2 et
        // 1-M3 du 20/12/2026). Dans une session, la ligne de commande reste : elle y voit
        // davantage (logiciels de l'utilisateur, épingles, logiciels reliés au catalogue).
        if (EstLeCompteSysteme())
        {
            // Le try est ICI, pas dans la méthode appelée : si la bibliothèque
            // FaultTracePC.Winget.dll manquait (copie incomplète), l'erreur se produirait au
            // moment de préparer CollecterSousSysteme, donc avant d'entrer dans un try placé
            // à l'intérieur. Elle devient un « échec » dans le rapport, pas un arrêt.
            try { return CollecterSousSysteme(); }
            catch (Exception ex) { return SousSystemeEchoue(ErrorLog.Describe(ex), ex.HResult); }
        }

        var chrono = Stopwatch.StartNew();
        var interrogations = new List<InterrogationWinget>();
        foreach (var etendue in etendues)
        {
            // winget introuvable pour la première étendue : il le sera pour la seconde.
            if (interrogations.Count > 0 && interrogations[0].Etat == EtatWinget.WingetAbsent)
            {
                interrogations.Add(interrogations[0] with { Etendue = etendue });
                continue;
            }
            interrogations.Add(Interroger(etendue));
        }

        var epingles = interrogations[0].Etat == EtatWinget.WingetAbsent
            ? new InterrogationEpingles(EtatWinget.WingetAbsent, null, interrogations[0].Message, null)
            : DelaiRestantPourEpingles(chrono.Elapsed) is { } delai
                ? InterrogerEpingles(delai)
                : new InterrogationEpingles(EtatWinget.DelaiDepasse, null, null, null);
        return Bilan(interrogations) with { Epingles = epingles };
    }

    /// <summary>Construit le bilan à partir d'interrogations déjà faites. Fonction pure : testée.</summary>
    public static BilanWinget Bilan(IReadOnlyList<InterrogationWinget> interrogations) =>
        new(interrogations, Reunir(interrogations));

    /// <summary>
    /// Donne un état à ce que winget a rendu. Fonction pure : testée sur les captures
    /// réelles du 26/10/2026 (code 0, tableau lu).
    /// </summary>
    public static InterrogationWinget Interpreter(EtendueWinget etendue, int codeDeSortie, string? sortie, string? erreurs = null)
    {
        var lecture = LecteurWinget.Lire(sortie);
        var message = PremiereLigne(sortie) ?? PremiereLigne(erreurs);

        var etat = codeDeSortie != 0 ? EtatWinget.Echec
                 : lecture.Etat switch
                 {
                     EtatLectureWinget.Lu => EtatWinget.Lu,
                     EtatLectureWinget.EnTeteInattendu => EtatWinget.TableauIllisible,
                     _ => EtatWinget.RienDeSignale,
                 };

        // Le message ne sert qu'à expliquer : inutile quand le tableau a été lu.
        return new InterrogationWinget(etendue, etat, codeDeSortie, etat == EtatWinget.Lu ? null : message, lecture);
    }

    /// <summary>
    /// POINT 15, LOT 1-b1 — sous SYSTEM, par l'interface de winget. Seule méthode, avec
    /// <see cref="BilanSousSysteme"/>, qui touche aux types de FaultTracePC.Winget ; jamais mise
    /// en ligne, pour que l'appelant puisse en attraper le chargement. Lister() ne lève pas
    /// (une bibliothèque native absente devient une liste « échouée à la création »).
    /// </summary>
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static BilanWinget CollecterSousSysteme() => BilanSousSysteme(FaultTracePC.Winget.ListeurWinget.Lister());

    /// <summary>
    /// POINT 15, LOT 1-b1 — ce que l'interface de winget a rendu sous SYSTEM, mis dans la forme du
    /// rapport. Fonction pure : testée.
    ///
    /// · Recherche « pour tout le poste » : les logiciels qui ont une mise à jour, sauf ceux de
    ///   version inconnue (« Unknown ») — comptés à part, comme la ligne de commande sans
    ///   « --include-unknown » — et sauf ceux installés pour un utilisateur, que SYSTEM ne voit
    ///   pas en temps normal (s'il en voyait un, le ranger « pour tout le poste » serait faux).
    /// · Recherche « pour ce compte » : non visible sous SYSTEM (texte validé par l'auteur le
    ///   21/12/2026).
    /// · Épingles : « winget pin list » est une commande de la ligne de commande ; non lues.
    /// · Échec : l'appel de winget qui a échoué et le détail brut de Windows ou de winget.
    /// </summary>
    public static BilanWinget BilanSousSysteme(FaultTracePC.Winget.ListeWinget liste)
    {
        if (!liste.Reussie)
        {
            // L'étape est nommée par l'appel de winget qui a échoué : un nom d'interface, le même
            // dans les deux langues du rapport.
            var appel = liste.Etape switch
            {
                FaultTracePC.Winget.EtapeWinget.Creation => "PackageManager",
                FaultTracePC.Winget.EtapeWinget.Connexion => "Connect",
                _ => "FindPackages",
            };
            return SousSystemeEchoue(string.IsNullOrWhiteSpace(liste.Detail) ? appel : $"{appel}: {liste.Detail}", liste.CodeErreur);
        }

        var aJour = liste.Logiciels
            .Where(l => l.MiseAJourDisponible && l.Etendue != FaultTracePC.Winget.EtendueInstallation.Utilisateur)
            .ToList();
        var lignes = aJour.Where(l => !l.VersionInconnue)
            .Select(l => new MiseAJourWinget(
                Nom: l.Nom,
                Identifiant: string.IsNullOrWhiteSpace(l.Identifiant) ? null : l.Identifiant,
                VersionInstallee: l.VersionInstallee,
                VersionDisponible: l.VersionDisponible ?? "",
                Source: string.IsNullOrWhiteSpace(l.Catalogue) ? "winget" : l.Catalogue,
                Tableau: 0, NomCoupe: false, VersionCoupee: false))
            .ToList();
        int inconnues = aJour.Count(l => l.VersionInconnue);
        var lecture = new LectureWinget(lignes.Count > 0 ? EtatLectureWinget.Lu : EtatLectureWinget.AucunTableau,
            lignes, LignesIllisibles: 0, NombreAnnonce: null, EnTetesRefuses: 0)
        {
            VersionsIndeterminees = inconnues > 0 ? inconnues : null,
        };
        return SousSysteme(new InterrogationWinget(EtendueWinget.Machine,
            lignes.Count > 0 ? EtatWinget.Lu : EtatWinget.RienDeSignale, 0, null, lecture));
    }

    /// <summary>Lot 1-b1 — la recherche « pour tout le poste » a échoué sous SYSTEM. Fonction pure.</summary>
    internal static BilanWinget SousSystemeEchoue(string detail, int? code) =>
        SousSysteme(new InterrogationWinget(EtendueWinget.Machine, EtatWinget.Echec, code,
            detail.Length <= LongueurMessageMax ? detail : detail[..LongueurMessageMax] + LecteurWinget.PointsDeSuspension, null));

    /// <summary>Lot 1-b1 — complète un bilan sous SYSTEM : « pour ce compte » et épingles non vérifiés.</summary>
    private static BilanWinget SousSysteme(InterrogationWinget machine)
    {
        var utilisateur = new InterrogationWinget(EtendueWinget.Utilisateur, EtatWinget.NonVerifieSousSysteme, null, null, null);
        return Bilan(new[] { machine, utilisateur })
               with { Epingles = new InterrogationEpingles(EtatWinget.NonVerifieSousSysteme, null, null, null) };
    }

    /// <summary>
    /// POINT 137 — donne un état à ce que « winget pin list » a rendu. Fonction pure :
    /// testée sur la capture réelle du 20/12/2026 (code 0, tableau lu).
    /// </summary>
    public static InterrogationEpingles InterpreterEpingles(int codeDeSortie, string? sortie, string? erreurs = null)
    {
        var lecture = LecteurEpinglesWinget.Lire(sortie);
        var message = PremiereLigne(sortie) ?? PremiereLigne(erreurs);

        var etat = codeDeSortie != 0 ? EtatWinget.Echec
                 : lecture.Etat switch
                 {
                     EtatLectureWinget.Lu => EtatWinget.Lu,
                     EtatLectureWinget.EnTeteInattendu => EtatWinget.TableauIllisible,
                     _ => EtatWinget.RienDeSignale,
                 };
        return new InterrogationEpingles(etat, codeDeSortie, etat == EtatWinget.Lu ? null : message, lecture);
    }

    /// <summary>
    /// Réunit les lignes des interrogations LUES. Fonction pure : testée.
    ///
    /// Même identifiant ET même version installée → une seule ligne, qui porte les deux
    /// étendues. Même identifiant, versions différentes → deux lignes : ce sont deux
    /// installations distinctes, chacune en retard. Sans identifiant (coupé par
    /// winget) → jamais réunie : on ne rapproche pas ce qu'on ne sait pas nommer.
    ///
    /// Le nom : winget peut nommer le même paquet de deux façons
    /// (« MicrosoftCorporationII.WindowsSubsystemForLinux » côté machine, « Sous-système
    /// Windows pour Linux » côté utilisateur). On garde celui qui contient un espace —
    /// un nom écrit pour être lu — quand l'autre n'en a pas. Choix d'affichage seulement.
    /// </summary>
    public static List<LogicielAMettreAJour> Reunir(IEnumerable<InterrogationWinget> interrogations)
    {
        var liste = new List<LogicielAMettreAJour>();
        var index = new Dictionary<(string, string), int>();

        foreach (var interrogation in interrogations)
        {
            if (interrogation.Etat != EtatWinget.Lu || interrogation.Lecture is null) continue;
            var etendue = interrogation.Etendue == EtendueWinget.Machine ? EtenduesWinget.Machine : EtenduesWinget.Utilisateur;

            foreach (var m in interrogation.Lecture.MisesAJour)
            {
                if (m.Identifiant is { } id)
                {
                    var cle = (id.ToLowerInvariant(), m.VersionInstallee);
                    if (index.TryGetValue(cle, out int k))
                    {
                        var deja = liste[k];
                        bool nomPlusLisible = !deja.Nom.Contains(' ') && m.Nom.Contains(' ');
                        liste[k] = deja with
                        {
                            Etendues = deja.Etendues | etendue,
                            Nom = nomPlusLisible ? m.Nom : deja.Nom,
                            NomCoupe = nomPlusLisible ? m.NomCoupe : deja.NomCoupe,
                            Tableau = Math.Min(deja.Tableau, m.Tableau),
                        };
                        continue;
                    }
                    index[cle] = liste.Count;
                }

                liste.Add(new LogicielAMettreAJour(m.Nom, m.Identifiant, m.VersionInstallee, m.VersionDisponible,
                    m.Source, etendue, m.Tableau, m.NomCoupe, m.VersionCoupee));
            }
        }
        return liste;
    }

    /// <summary>Première ligne non vide, raccourcie. Null s'il n'y en a pas.</summary>
    internal static string? PremiereLigne(string? texte)
    {
        var ligne = LecteurWinget.Lignes(texte).Select(l => l.Trim()).FirstOrDefault(l => l.Length > 0);
        if (ligne is null) return null;
        return ligne.Length <= LongueurMessageMax ? ligne : ligne[..LongueurMessageMax] + LecteurWinget.PointsDeSuspension;
    }

    private static bool EstLeCompteSysteme()
    {
        try
        {
            using var identite = WindowsIdentity.GetCurrent();
            return identite.IsSystem;
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// Lance winget sans fenêtre et lit sa réponse EN UTF-8 : c'est l'encodage mesuré
    /// sur la sortie redirigée le 26/10/2026 ; lue autrement, « Sous-système » serait
    /// abîmé. Sorties lues en parallèle, pour que rien ne bloque.
    /// </summary>
    private static InterrogationWinget Interroger(EtendueWinget etendue) =>
        Lancer(Arguments(etendue), Delai,
               (code, sortie, erreurs) => Interpreter(etendue, code, sortie, erreurs),
               (etat, message) => new InterrogationWinget(etendue, etat, null, message, null));

    /// <summary>
    /// POINT 15, ÉTAPE 2-a — identifiants épinglés dans winget par ce compte, à ne pas mettre à jour.
    /// Null, avec la raison, si winget n'a pas pu répondre : ce n'est pas « aucune ». Vide sous le
    /// compte système, qui n'a pas d'épingles à lui (les épingles sont propres à chaque compte :
    /// constaté le 26/12/2026), et sans winget, où personne n'a pu en poser.
    /// </summary>
    public static (IReadOnlyCollection<string>? Identifiants, string? Raison) LireEpingles()
    {
        if (EstLeCompteSysteme()) return (Array.Empty<string>(), null);
        var r = InterrogerEpingles(DelaiEpingles);
        return Identifiants(r) is { } ids
            ? (ids, null)
            : (null, Analysis.MisesAJourLogiciels.RaisonEpingles(r)
                     ?? Lang.T("une ligne de sa réponse est illisible", "one line of its answer cannot be read"));
    }

    /// <summary>
    /// Fonction pure. Une seule ligne illisible suffit à répondre « on ne sait pas » : ce serait
    /// peut-être justement le logiciel que quelqu'un voulait garder.
    /// </summary>
    internal static IReadOnlyCollection<string>? Identifiants(InterrogationEpingles r) => r.Etat switch
    {
        EtatWinget.WingetAbsent or EtatWinget.RienDeSignale => Array.Empty<string>(),
        EtatWinget.Lu when r.Lecture is { LignesIllisibles: 0 } lu && lu.Epingles.All(e => !string.IsNullOrEmpty(e.Identifiant)) =>
            lu.Epingles.Select(e => e.Identifiant!).ToList(),
        _ => null,
    };

    /// <summary>POINT 137 — « winget pin list », lancé comme les deux interrogations.</summary>
    private static InterrogationEpingles InterrogerEpingles(TimeSpan delai) =>
        Lancer(ArgumentsEpingles(), delai,
               (code, sortie, erreurs) => InterpreterEpingles(code, sortie, erreurs),
               (etat, message) => new InterrogationEpingles(etat, null, message, null));

    /// <summary>
    /// Lance winget avec ces arguments ; <paramref name="interpreter"/> reçoit le code et
    /// les sorties, <paramref name="sansReponse"/> fabrique le résultat quand winget n'a pas
    /// rendu de code (absent, délai dépassé, exception).
    /// </summary>
    private static T Lancer<T>(List<string> arguments, TimeSpan delai,
                               Func<int, string?, string?, T> interpreter,
                               Func<EtatWinget, string?, T> sansReponse)
    {
        try
        {
            var utf8 = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);
            var psi = new ProcessStartInfo("winget.exe")
            {
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                StandardOutputEncoding = utf8,
                StandardErrorEncoding = utf8,
            };
            foreach (var a in arguments) psi.ArgumentList.Add(a);

            using var p = Process.Start(psi);
            if (p is null)
                return sansReponse(EtatWinget.WingetAbsent, null);

            var sortie = p.StandardOutput.ReadToEndAsync();
            var erreurs = p.StandardError.ReadToEndAsync();
            if (!p.WaitForExit(delai))
            {
                try { p.Kill(entireProcessTree: true); } catch { /* déjà terminé */ }
                return sansReponse(EtatWinget.DelaiDepasse, null);
            }
            p.WaitForExit(); // termine la lecture des sorties redirigées
            return interpreter(p.ExitCode, sortie.Result, erreurs.Result);
        }
        catch (Win32Exception ex) when (ex.NativeErrorCode == 2 || ex.NativeErrorCode == 3)
        {
            // 2 = fichier introuvable, 3 = chemin introuvable : winget n'est pas là
            // pour ce compte (absent, ou application non enregistrée pour lui).
            return sansReponse(EtatWinget.WingetAbsent, ErrorLog.Describe(ex));
        }
        catch (Exception ex)
        {
            return sansReponse(EtatWinget.Echec, ErrorLog.Describe(ex));
        }
    }
}

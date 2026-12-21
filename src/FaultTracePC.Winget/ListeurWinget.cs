#nullable enable   // le projet désactive les annotations pour le code généré (voir le .csproj)

using System.Diagnostics;
using System.Runtime.Versioning;
using Microsoft.Management.Deployment;

namespace FaultTracePC.Winget;

/// <summary>Pour qui un logiciel est installé, d'après winget.</summary>
public enum EtendueInstallation
{
    /// <summary>winget ne le dit pas (paquet MSIX, logiciel non relié au catalogue…).</summary>
    Inconnue,

    /// <summary>« System » : installé pour tout le poste.</summary>
    Machine,

    /// <summary>« User » : installé dans le profil d'un utilisateur.</summary>
    Utilisateur,
}

/// <summary>Un logiciel vu par winget.</summary>
/// <param name="Nom">Nom donné par winget.</param>
/// <param name="Identifiant">
/// Identifiant winget (« GitHub.cli ») ; pour un logiciel que winget ne relie à aucun catalogue,
/// un identifiant local (« ARP\Machine\X64\… », « MSIX\… ») — jamais utilisable pour une mise à jour.
/// </param>
/// <param name="VersionInstallee">Version installée, telle que winget l'écrit (« Unknown » si elle est inconnue).</param>
/// <param name="VersionDisponible">Version proposée par le catalogue ; null si le logiciel n'est relié à aucun catalogue.</param>
/// <param name="MiseAJourDisponible">Ce que winget répond à « une version plus récente existe-t-elle ? ».</param>
/// <param name="Etendue">Pour qui il est installé.</param>
/// <param name="Catalogue">Nom du catalogue qui le propose (« winget », « msstore ») ; null s'il n'est relié à aucun.</param>
public sealed record LogicielWinget(
    string Nom,
    string Identifiant,
    string VersionInstallee,
    string? VersionDisponible,
    bool MiseAJourDisponible,
    EtendueInstallation Etendue,
    string? Catalogue)
{
    /// <summary>
    /// La version installée est inconnue (« Unknown ») : winget annonce alors une mise à jour
    /// qu'il ne peut pas vraiment établir (essai 1-M2 : EaseUS MobiMover, WinX DVD Ripper).
    /// La ligne de commande, elle, les met de côté sans « --include-unknown ».
    /// </summary>
    public bool VersionInconnue => string.Equals(VersionInstallee, "Unknown", StringComparison.OrdinalIgnoreCase);
}

/// <summary>Où la lecture s'est arrêtée, si elle n'a pas abouti.</summary>
public enum EtapeWinget
{
    /// <summary>Lecture complète.</summary>
    Terminee,

    /// <summary>La création de l'objet winget a échoué (fabrique ou bibliothèque absente…).</summary>
    Creation,

    /// <summary>La connexion aux catalogues a été refusée ou a échoué (réseau, filtrage…).</summary>
    Connexion,

    /// <summary>La recherche des logiciels a échoué.</summary>
    Recherche,
}

/// <summary>Résultat d'une lecture.</summary>
/// <param name="Etape">Où la lecture s'est arrêtée ; <see cref="EtapeWinget.Terminee"/> si elle a abouti.</param>
/// <param name="Detail">
/// Pourquoi elle s'est arrêtée, tel que Windows ou winget l'a dit (message d'exception, état de
/// connexion) — jamais traduit, jamais interprété ; null si elle a abouti.
/// </param>
/// <param name="CodeErreur">Le code d'erreur (HRESULT) quand il y en a un.</param>
/// <param name="Logiciels">Les logiciels vus, dans l'ordre de winget ; vide si la lecture n'a pas abouti.</param>
/// <param name="Duree">Temps passé.</param>
public sealed record ListeWinget(
    EtapeWinget Etape,
    string? Detail,
    int? CodeErreur,
    IReadOnlyList<LogicielWinget> Logiciels,
    TimeSpan Duree)
{
    public bool Reussie => Etape == EtapeWinget.Terminee;
}

/// <summary>
/// POINT 15, ÉTAPE 1-a (20/12/2026) — liste les logiciels vus par winget et leurs mises à
/// jour, par l'interface de programmation de winget chargée DANS CE PROCESSUS. Fonctionne sous
/// le compte système (essais 1-M2 et 1-M3 : 71 logiciels, 9 mises à jour, environ 3 secondes)
/// comme dans une session.
///
/// CE QUE CE CODE NE FAIT PAS : il n'installe rien et ne met rien à jour. Aucune méthode
/// d'installation de l'interface (InstallPackageAsync, UpgradePackageAsync…) n'est appelée ici.
///
/// CE QU'IL NE VOIT PAS (mesuré aux essais, à dire dans le rapport) : sous SYSTEM, les
/// logiciels installés pour un utilisateur ; et certains logiciels installés pour tout le poste
/// que winget ne relie à aucun catalogue (Firefox, sur le poste de l'auteur), donc sans mise à
/// jour signalée. Il ne voit pas 100 % des logiciels.
///
/// Ne lève pas : chaque échec devient un résultat, avec l'étape où il s'est produit.
/// </summary>
[SupportedOSPlatform("windows")]
public static class ListeurWinget
{
    /// <summary>Nom sous lequel FaultTracePC se présente à winget (journaux de winget).</summary>
    internal const string IdentifiantAppelant = "FaultTracePC";

    public static ListeWinget Lister()
    {
        var chrono = Stopwatch.StartNew();
        ListeWinget Echec(EtapeWinget etape, string detail, int? code) =>
            new(etape, detail, code, Array.Empty<LogicielWinget>(), chrono.Elapsed);

        PackageManager gestionnaire;
        try
        {
            // Facultatif : nomme l'appelant dans les journaux de winget. Un échec n'empêche rien.
            try { new PackageManagerSettings().SetCallerIdentifier(IdentifiantAppelant); } catch { }
            gestionnaire = new PackageManager();
        }
        catch (Exception e)
        {
            return Echec(EtapeWinget.Creation, e.Message, e.HResult);
        }

        PackageCatalog catalogue;
        try
        {
            // Catalogue « composite » : les logiciels INSTALLÉS (LocalCatalogs), reliés à tous
            // les catalogues connus (winget, msstore…) pour savoir s'il existe plus récent.
            var options = new CreateCompositePackageCatalogOptions();
            foreach (var c in gestionnaire.GetPackageCatalogs()) options.Catalogs.Add(c);
            options.CompositeSearchBehavior = CompositeSearchBehavior.LocalCatalogs;
            var connexion = gestionnaire.CreateCompositePackageCatalog(options).Connect();
            if (connexion.Status != ConnectResultStatus.Ok)
                return Echec(EtapeWinget.Connexion, connexion.Status.ToString(), null);
            catalogue = connexion.PackageCatalog;
        }
        catch (Exception e)
        {
            return Echec(EtapeWinget.Connexion, e.Message, e.HResult);
        }

        try
        {
            var resultat = catalogue.FindPackages(new FindPackagesOptions());
            if (resultat.Status != FindPackagesResultStatus.Ok)
                return Echec(EtapeWinget.Recherche, resultat.Status.ToString(), resultat.ExtendedErrorCode?.HResult);

            var logiciels = new List<LogicielWinget>(resultat.Matches.Count);
            foreach (var m in resultat.Matches)
                logiciels.Add(Lire(m.CatalogPackage));
            return new ListeWinget(EtapeWinget.Terminee, null, null, logiciels, chrono.Elapsed);
        }
        catch (Exception e)
        {
            return Echec(EtapeWinget.Recherche, e.Message, e.HResult);
        }
    }

    /// <summary>
    /// Une ligne : chaque propriété est lue à part — une propriété illisible pour un logiciel
    /// ne fait perdre ni ce logiciel ni les autres.
    /// </summary>
    private static LogicielWinget Lire(CatalogPackage p)
    {
        string nom = Essayer(() => p.Name) ?? "";
        string id = Essayer(() => p.Id) ?? "";
        var installee = Essayer(() => p.InstalledVersion);
        var proposee = Essayer(() => p.DefaultInstallVersion);
        return new LogicielWinget(
            Nom: nom,
            Identifiant: id,
            VersionInstallee: Essayer(() => installee?.Version) ?? "",
            VersionDisponible: Essayer(() => proposee?.Version),
            MiseAJourDisponible: Essayer(() => (bool?)p.IsUpdateAvailable) ?? false,
            Etendue: Etendue(Essayer(() => installee?.GetMetadata(PackageVersionMetadataField.InstalledScope))),
            Catalogue: Essayer(() => proposee?.PackageCatalog?.Info?.Name));
    }

    /// <summary>
    /// « System » ou « User », tels que winget les a rendus aux essais 1-M2 et 1-M3 ; tout le
    /// reste (vide, valeur inconnue) → <see cref="EtendueInstallation.Inconnue"/>. Fonction pure.
    /// </summary>
    internal static EtendueInstallation Etendue(string? valeur) => valeur?.Trim().ToLowerInvariant() switch
    {
        "system" or "machine" => EtendueInstallation.Machine,
        "user" => EtendueInstallation.Utilisateur,
        _ => EtendueInstallation.Inconnue,
    };

    private static T? Essayer<T>(Func<T?> lecture)
    {
        try { return lecture(); }
        catch { return default; }
    }
}

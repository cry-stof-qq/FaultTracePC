#nullable enable   // le projet désactive les annotations pour le code généré (voir le .csproj)

using System.Diagnostics;
using System.Runtime.Versioning;
using Microsoft.Management.Deployment;
using Windows.Foundation;

namespace FaultTracePC.Winget;

/// <summary>
/// POINT 15, ÉTAPE 2-a — met à jour UN logiciel par le moteur winget chargé dans ce processus.
/// Prouvé par l'essai 2-M1 du 31/12/2026, machine virtuelle, compte système : un MSI (GitHub CLI)
/// et un EXE (7-Zip).
///
/// CE QUE CE CODE NE FAIT PAS : choisir. Il met à jour ce qu'on lui nomme, sans regarder le
/// fichier des choix ; c'est <c>PlanMisesAJour</c>, dans FaultTracePC.Core, qui écarte les
/// logiciels exclus. Il n'installe jamais un logiciel absent.
///
/// LA PORTÉE EST GARDÉE (demande de l'auteur du 15/12/2026) : un logiciel installé pour tout le
/// poste le reste, un logiciel installé pour un utilisateur aussi.
///
/// Ne lève pas : chaque échec devient un résultat.
/// </summary>
[SupportedOSPlatform("windows")]
public static class MetteurAJourWinget
{
    /// <summary>Téléchargement compris. Un gros logiciel sur une liaison lente dépasse largement dix minutes.</summary>
    public static readonly TimeSpan DelaiMaximal = TimeSpan.FromMinutes(45);

    /// <summary>
    /// Une fois l'installateur lancé (go de l'auteur le 31/12/2026). Sous le compte système, une fenêtre
    /// qui attend une réponse est invisible : l'installateur resterait bloqué sans fin (CopyTrans Studio).
    /// </summary>
    public static readonly TimeSpan DelaiInstallation = TimeSpan.FromMinutes(15);

    /// <summary>Faut-il cesser d'attendre ? Fonction pure.</summary>
    /// <param name="installation">Temps depuis que l'installateur est lancé ; null s'il ne l'est pas encore.</param>
    internal static bool TropLong(TimeSpan total, TimeSpan? installation) =>
        installation is { } i ? i > DelaiInstallation : total > DelaiMaximal;

    /// <summary>Temps laissé à winget pour s'arrêter après une demande d'annulation.</summary>
    private static readonly TimeSpan DelaiApresAnnulation = TimeSpan.FromMinutes(1);

    /// <param name="dossierJournaux">Où l'installateur du logiciel écrit son journal ; null pour ne pas en demander.</param>
    public static ResultatMiseAJour MettreAJour(
        DemandeMiseAJour demande, string? dossierJournaux, Action<EtapeMiseAJour>? avancement, CancellationToken arret)
    {
        var chrono = Stopwatch.StartNew();
        string? avant = null;
        try
        {
            try { new PackageManagerSettings().SetCallerIdentifier(ListeurWinget.IdentifiantAppelant); } catch { }
            var gestionnaire = new PackageManager();

            var paquet = Installe(gestionnaire, demande.Identifiant);
            if (paquet is null) return new(demande, IssueMiseAJour.Introuvable, Duree: chrono.Elapsed);
            avant = paquet.InstalledVersion?.Version;
            if (!paquet.IsUpdateAvailable)
                return new(demande, IssueMiseAJour.DejaAJour, avant, avant, Duree: chrono.Elapsed);

            var etendue = ListeurWinget.Etendue(paquet.InstalledVersion?.GetMetadata(PackageVersionMetadataField.InstalledScope));
            var options = new InstallOptions
            {
                PackageInstallMode = PackageInstallMode.Silent,
                PackageInstallScope = etendue switch
                {
                    EtendueInstallation.Machine => PackageInstallScope.SystemOrUnknown,
                    EtendueInstallation.Utilisateur => PackageInstallScope.UserOrUnknown,
                    _ => PackageInstallScope.Any,
                },
                // L'appelant a prévenu que les conditions des éditeurs seraient acceptées :
                // la ligne de commande et la fenêtre le demandent avant de lancer.
                AcceptPackageAgreements = true,
            };
            if (!string.IsNullOrWhiteSpace(demande.Parametres))
            {
                if (demande.RemplacerParametres) options.ReplacementInstallerArguments = demande.Parametres;
                else options.AdditionalInstallerArguments = demande.Parametres;
            }
            if (dossierJournaux is not null)
                options.LogOutputPath = Path.Combine(dossierJournaux, NomDuJournal(demande.Identifiant, DateTime.Now));

            if (arret.IsCancellationRequested) return new(demande, IssueMiseAJour.NonLancee, avant, avant, Duree: chrono.Elapsed);

            var operation = gestionnaire.UpgradePackageAsync(paquet, options);
            if (Attendre(operation, chrono, avancement, arret) is { } interrompue)
                return new(demande, interrompue, avant, Duree: chrono.Elapsed);

            if (operation.Status != AsyncStatus.Completed)
                return new(demande, IssueMiseAJour.Echec, avant, Statut: operation.Status.ToString(),
                    Detail: operation.ErrorCode?.Message, CodeErreur: operation.ErrorCode?.HResult, Duree: chrono.Elapsed);

            var r = operation.GetResults();
            if (r.Status != InstallResultStatus.Ok)
                return new(demande, IssueMiseAJour.Echec, avant, Version(gestionnaire, demande.Identifiant), r.RebootRequired,
                    r.Status.ToString(), r.InstallerErrorCode, r.ExtendedErrorCode?.Message, r.ExtendedErrorCode?.HResult, chrono.Elapsed);

            // On ne croit pas sur parole : la version est relue. Un redémarrage demandé peut
            // expliquer qu'elle n'ait pas encore changé.
            var apres = Version(gestionnaire, demande.Identifiant);
            var change = apres is not null && apres != avant;
            return new(demande, change ? IssueMiseAJour.Reussie : IssueMiseAJour.SansEffet, avant, apres,
                r.RebootRequired, r.Status.ToString(), r.InstallerErrorCode, Duree: chrono.Elapsed);
        }
        catch (Exception e)
        {
            return new(demande, IssueMiseAJour.Echec, avant, Detail: e.Message, CodeErreur: e.HResult, Duree: chrono.Elapsed);
        }
    }

    /// <summary>Null si l'opération est allée à son terme ; sinon, pourquoi on a cessé de l'attendre.</summary>
    private static IssueMiseAJour? Attendre(
        IAsyncOperationWithProgress<InstallResult, InstallProgress> operation, Stopwatch chrono,
        Action<EtapeMiseAJour>? avancement, CancellationToken arret)
    {
        var verrou = new object();
        EtapeMiseAJour? derniere = null;
        TimeSpan? installeDepuis = null;
        // Un suivi impossible, ou une erreur de l'appelant, n'empêche pas la mise à jour. Sans suivi,
        // seul le délai total compte.
        try
        {
            operation.Progress = (_, p) =>
            {
                var etape = Etape(p.State);
                lock (verrou)
                {
                    if (derniere == etape) return;
                    derniere = etape;
                    if (etape is EtapeMiseAJour.Installation or EtapeMiseAJour.Finition) installeDepuis ??= chrono.Elapsed;
                }
                try { avancement?.Invoke(etape); } catch { }
            };
        }
        catch { }

        while (operation.Status == AsyncStatus.Started)
        {
            TimeSpan? installation;
            lock (verrou) installation = chrono.Elapsed - installeDepuis;
            IssueMiseAJour? motif = arret.IsCancellationRequested ? IssueMiseAJour.Annulee
                                  : TropLong(chrono.Elapsed, installation) ? IssueMiseAJour.DelaiDepasse : null;
            if (motif is not null)
            {
                operation.Cancel();
                var limite = chrono.Elapsed + DelaiApresAnnulation;
                while (operation.Status == AsyncStatus.Started && chrono.Elapsed < limite) Thread.Sleep(200);
                // Winget ne sait pas arrêter un installateur déjà lancé. Encore en cours : le dire.
                if (operation.Status == AsyncStatus.Started) return IssueMiseAJour.DelaiDepasse;
                // Terminée juste avant l'annulation : le vrai résultat compte plus que la demande.
                return operation.Status == AsyncStatus.Completed ? null : motif;
            }
            Thread.Sleep(200);
        }
        return null;
    }

    private static EtapeMiseAJour Etape(PackageInstallProgressState etat) => etat switch
    {
        PackageInstallProgressState.Queued => EtapeMiseAJour.Attente,
        PackageInstallProgressState.Downloading => EtapeMiseAJour.Telechargement,
        PackageInstallProgressState.Installing => EtapeMiseAJour.Installation,
        _ => EtapeMiseAJour.Finition,
    };

    private static string? Version(PackageManager gestionnaire, string identifiant)
    {
        try { return Installe(gestionnaire, identifiant)?.InstalledVersion?.Version; }
        catch { return null; }
    }

    /// <summary>Le logiciel INSTALLÉ, relié aux catalogues. Relu à neuf à chaque appel.</summary>
    private static CatalogPackage? Installe(PackageManager gestionnaire, string identifiant)
    {
        var options = new CreateCompositePackageCatalogOptions { CompositeSearchBehavior = CompositeSearchBehavior.LocalCatalogs };
        foreach (var c in gestionnaire.GetPackageCatalogs())
        {
            // Sur chaque catalogue, jamais sur leur réunion : winget le refuse (0x8000000D, essai 2-M1).
            c.AcceptSourceAgreements = true;
            options.Catalogs.Add(c);
        }
        var connexion = gestionnaire.CreateCompositePackageCatalog(options).Connect();
        if (connexion.Status != ConnectResultStatus.Ok)
            throw new InvalidOperationException($"Connect: {connexion.Status}");

        var recherche = new FindPackagesOptions();
        recherche.Selectors.Add(new PackageMatchFilter
        {
            Field = PackageMatchField.Id,
            Option = PackageFieldMatchOption.EqualsCaseInsensitive,
            Value = identifiant,
        });
        var resultat = connexion.PackageCatalog.FindPackages(recherche);
        if (resultat.Status != FindPackagesResultStatus.Ok)
            throw new InvalidOperationException($"FindPackages: {resultat.Status}");

        // Deux versions installées côte à côte portent le même identifiant : celle qui est en retard d'abord.
        var trouves = resultat.Matches.Select(m => m.CatalogPackage).ToList();
        return trouves.FirstOrDefault(p => p.IsUpdateAvailable) ?? trouves.FirstOrDefault();
    }

    /// <summary>Nom de fichier sûr : l'identifiant vient d'un catalogue extérieur. Fonction pure.</summary>
    internal static string NomDuJournal(string identifiant, DateTime date)
    {
        var sur = string.Concat(identifiant.Select(c => char.IsAsciiLetterOrDigit(c) || c is '.' or '-' or '_' ? c : '_'));
        return $"{date:yyyy-MM-dd_HHmmss}_{(sur.Length > 80 ? sur[..80] : sur)}.log";
    }
}

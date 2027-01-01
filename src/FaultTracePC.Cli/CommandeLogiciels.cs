using FaultTracePC.Core;
using FaultTracePC.Core.Collectors;
using FaultTracePC.Winget;

namespace FaultTracePC.Cli;

/// <summary>
/// POINT 15, ÉTAPE 2-a — « --list-software-updates » et « --update-software ». Sert à éprouver le moteur
/// sans fenêtre, et servira à la console pour les postes distants (étape 2-c).
/// </summary>
internal static class CommandeLogiciels
{
    internal const string Lister = "--list-software-updates";
    internal const string MettreAJour = "--update-software";
    internal const string Accepter = "--accept-package-agreements";

    /// <param name="Identifiants">Null pour « all ».</param>
    internal sealed record Demande(bool Liste, IReadOnlyList<string>? Identifiants, string? Erreur);

    /// <summary>Null si aucune des deux options n'est là. Une option de trop est refusée, jamais ignorée.</summary>
    internal static Demande? Analyser(string[] args)
    {
        bool Est(string a, string option) => a.Equals(option, StringComparison.OrdinalIgnoreCase);
        var liste = args.Any(a => Est(a, Lister));
        var maj = args.Any(a => Est(a, MettreAJour));
        if (!liste && !maj) return null;

        Demande Refus(string raison) => new(false, null, raison);
        if (liste && maj) return Refus(Lang.T($"{Lister} et {MettreAJour} ne vont pas ensemble", $"{Lister} and {MettreAJour} cannot be combined"));

        string? valeur = null;
        var accepte = false;
        for (int i = 0; i < args.Length; i++)
        {
            if (Est(args[i], Lister)) continue;
            if (Est(args[i], Accepter) && maj) { accepte = true; continue; }
            if ((Est(args[i], "--lang") || Est(args[i], "--langue")) && i + 1 < args.Length && !args[i + 1].StartsWith('-')) { i++; continue; }
            if (Est(args[i], MettreAJour))
            {
                if (i + 1 < args.Length && !args[i + 1].StartsWith('-')) { valeur = args[++i]; continue; }
                return Refus(Lang.T($"valeur manquante pour {MettreAJour} (all, ou des identifiants winget)", $"missing value for {MettreAJour} (all, or winget identifiers)"));
            }
            return Refus(Lang.T($"option inconnue avec cette commande : {args[i]}", $"unknown option with this command: {args[i]}"));
        }
        if (liste) return new(true, null, null);

        if (!accepte)
            return Refus(Lang.T($"ajoute {Accepter} pour accepter les conditions des éditeurs", $"add {Accepter} to accept the vendors' terms"));
        if (Est(valeur!, "all")) return new(false, null, null);
        var ids = valeur!.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        return ids.Length == 0
            ? Refus(Lang.T($"valeur manquante pour {MettreAJour} (all, ou des identifiants winget)", $"missing value for {MettreAJour} (all, or winget identifiers)"))
            : new(false, ids, null);
    }

    public static int? Executer(string[] args)
    {
        if (Analyser(args) is not { } demande) return null;
        if (demande.Erreur is not null) return Erreur(demande.Erreur);

        // AVANT d'interroger winget : sans les exclusions, on ne met rien à jour.
        var lecture = ChoixLogiciels.Lire();
        if (lecture.Choix is not { } choix) return Erreur(lecture.Erreur!);

        Console.WriteLine(Lang.T("Recherche des mises à jour (winget, Internet)…", "Searching for updates (winget, Internet)…"));
        ReglagesWinget.OuvrirLesArchivesAvecTar(); // avant de charger winget ; sans effet dans une session
        var vus = ListeurWinget.Lister();
        if (!vus.Reussie) return Erreur(Lang.T($"winget n'a pas répondu : {vus.Detail}", $"winget did not answer: {vus.Detail}"));

        var (epingles, raison) = WingetCollector.LireEpingles();
        if (epingles is null)
        {
            var phrase = Lang.T($"les logiciels épinglés dans winget n'ont pas pu être lus : {raison}", $"the programs pinned in winget could not be read: {raison}");
            // « Tout » sans connaître les épingles pourrait en mettre une à jour. Un logiciel nommé
            // est un choix explicite : on prévient seulement.
            if (!demande.Liste && demande.Identifiants is null) return Erreur(phrase);
            Console.WriteLine(Lang.T("Attention : ", "Warning: ") + phrase);
        }

        var plan = PlanMisesAJour.Preparer(vus.Logiciels, demande.Identifiants, choix, epingles ?? Array.Empty<string>(), EchecsMisesAJour.Lire());

        if (demande.Liste)
        {
            Console.WriteLine(Lang.T($"À mettre à jour : {plan.AFaire.Count}", $"To update: {plan.AFaire.Count}"));
            foreach (var d in plan.AFaire)
            {
                var l = vus.Logiciels.First(x => x.Identifiant == d.Identifiant && x.MiseAJourDisponible);
                Console.WriteLine($"  {l.Identifiant}  |  {l.Nom}  |  {l.VersionInstallee} → {l.VersionDisponible}"
                    + (d.Parametres is null ? "" : Lang.T("  |  paramètres particuliers", "  |  custom arguments")));
            }
            foreach (var e in plan.Ecartes) Console.WriteLine("  " + PlanMisesAJour.Phrase(e));
            return 0;
        }

        using var verrou = VerrouMisesAJour.Prendre();
        if (verrou is null) return Erreur(VerrouMisesAJour.Occupe);

        foreach (var e in plan.Ecartes) Dire(PlanMisesAJour.Phrase(e));

        using var arret = new CancellationTokenSource();
        Console.CancelKeyPress += (_, ctrlC) =>
        {
            ctrlC.Cancel = true; // laisser winget s'arrêter proprement, puis dire où on en était
            arret.Cancel();
        };
        var journaux = JournalMisesAJour.Preparer();
        var resultats = plan.Executer(
            d => MetteurAJourWinget.MettreAJour(d, journaux, null, arret.Token),
            d => Console.WriteLine(Lang.T($"{d.Nom} : mise à jour en cours…", $"{d.Nom}: updating…")),
            r => { Dire(PlanMisesAJour.Phrase(r)); EchecsMisesAJour.Noter(r); },
            arret.Token);

        Dire(Lang.T($"Terminé : {resultats.Count(r => r.Issue == IssueMiseAJour.Reussie)} mis à jour sur {plan.AFaire.Count}.",
                    $"Done: {resultats.Count(r => r.Issue == IssueMiseAJour.Reussie)} updated out of {plan.AFaire.Count}."));
        return CodeDeSortie(demande, plan, resultats);
    }

    /// <summary>
    /// 0 si tout ce qui était demandé est fait. Un logiciel exclu ne compte comme un manque que s'il
    /// a été demandé par son nom : « all » veut dire « tout, sauf les exclus ». Fonction pure.
    /// </summary>
    internal static int CodeDeSortie(Demande demande, PlanMisesAJour plan, IReadOnlyList<ResultatMiseAJour> resultats)
    {
        var manque = resultats.Any(r => !(r.Issue is IssueMiseAJour.Reussie or IssueMiseAJour.DejaAJour
                                          || r is { Issue: IssueMiseAJour.SansEffet, RedemarrageDemande: true }))
                  || (demande.Identifiants is not null && plan.Ecartes.Any(e => e.Motif != MotifEcarte.DejaAJour));
        return manque ? 1 : 0;
    }

    /// <summary>À l'écran et dans le journal du poste.</summary>
    private static void Dire(string phrase)
    {
        Console.WriteLine(phrase);
        JournalMisesAJour.Ecrire(phrase);
    }

    private static int Erreur(string raison)
    {
        Console.Error.WriteLine(Lang.T("ERREUR : ", "ERROR: ") + raison);
        return 3;
    }
}

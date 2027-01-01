using System.Diagnostics;
using System.Text;
using FaultTracePC.Core;
using FaultTracePC.Core.Collectors;
using FaultTracePC.Winget;

namespace FaultTracePC.Cli;

/// <summary>
/// POINT 15, ÉTAPE 2-c — « --software-request fichier » : exécute la demande que la console a déposée.
/// Lancée par une tâche planifiée temporaire, sous le compte système. La réponse s'écrit ligne par ligne
/// à côté de la demande, dans « resultat.jsonl » ; un fichier « arret » arrête la liste après le logiciel
/// en cours. Ne contacte jamais la console.
/// </summary>
internal static class CommandeDistante
{
    internal const string Option = "--software-request";

    public static int? Executer(string[] args)
    {
        if (!args.Any(a => a.Equals(Option, StringComparison.OrdinalIgnoreCase))) return null;
        if (args.Length != 2 || !args[0].Equals(Option, StringComparison.OrdinalIgnoreCase) || !File.Exists(args[1]))
        {
            Console.Error.WriteLine(Lang.T("ERREUR : demande introuvable.", "ERROR: request not found."));
            return 3;
        }

        var demande = Path.GetFullPath(args[1]);
        var dossier = Path.GetDirectoryName(demande)!;
        using var flux = new FileStream(Path.Combine(dossier, "resultat.jsonl"), FileMode.Create, FileAccess.Write, FileShare.ReadWrite | FileShare.Delete);
        using var sortie = new StreamWriter(flux, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false)) { AutoFlush = true, NewLine = "\n" };
        var verrouSortie = new object(); // les étapes arrivent d'un autre fil
        void Dire(MessageDistant m) { lock (verrouSortie) sortie.WriteLine(m.EnLigne()); }

        try
        {
            var texte = File.ReadAllText(demande);
            File.Delete(demande); // elle peut porter des paramètres : elle ne reste pas sur le poste
            var code = Traiter(texte, Path.Combine(dossier, "arret"), Dire);
            Dire(new(TypeDeMessage.Fin));
            return code;
        }
        catch (Exception ex)
        {
            ErrorLog.Write("CommandeDistante", ex);
            Dire(new(TypeDeMessage.Erreur) { Code = "interne", Detail = ex.Message });
            return 3;
        }
    }

    private static int Traiter(string texte, string fichierArret, Action<MessageDistant> dire)
    {
        int Refus(string code, string? detail = null)
        {
            dire(new(TypeDeMessage.Erreur) { Code = code, Detail = detail });
            return 3;
        }

        if (MessageDistant.LireDemande(texte) is not { } demande) return Refus("demande");

        if (demande.Store) return Store(dire, Refus);

        // Les exclusions du poste valent aussi pour la console. Illisibles : rien n'est mis à jour.
        var lecture = ChoixLogiciels.Lire();
        if (lecture.Choix is not { } duPoste) return Refus("choix", lecture.Erreur);

        ReglagesWinget.OuvrirLesArchivesAvecTar(); // avant de charger winget
        var vus = ListeurWinget.Lister();
        if (!vus.Reussie) return Refus("winget", vus.Detail);
        // Sans conséquence pour la plupart des logiciels, mais ceux livrés en archive échoueront.
        if (ReglagesWinget.ArchivesAvecTar == false) ErrorLog.Write("winget", "settings.json: archiveExtractionMethod=tar not applied");

        if (demande.Identifiants is null)
        {
            dire(new(TypeDeMessage.Liste)
            {
                Logiciels = vus.Logiciels.Where(l => l.Catalogue is not null).ToList(),
                Choix = duPoste,
                SessionOuverte = SessionOuverte(),
                Echecs = EchecsMisesAJour.Lire(),
            });
            return 0;
        }

        using var verrou = VerrouMisesAJour.Prendre();
        if (verrou is null) return Refus("occupe");

        var (epingles, _) = WingetCollector.LireEpingles(); // vide sous le compte système
        var plan = PlanMisesAJour.Preparer(vus.Logiciels, demande.Identifiants,
            ChoixLogiciels.Reunir(demande.Choix, duPoste), epingles ?? Array.Empty<string>());
        foreach (var e in plan.Ecartes)
        {
            JournalMisesAJour.Ecrire(PlanMisesAJour.Phrase(e));
            dire(new(TypeDeMessage.Ecarte) { Ecarte = e });
        }

        using var arret = new CancellationTokenSource();
        void Guetter() { try { if (File.Exists(fichierArret)) arret.Cancel(); } catch (ObjectDisposedException) { } }
        Guetter();
        using var guet = new Timer(_ => Guetter(), null, 1000, 1000);

        var journaux = JournalMisesAJour.Preparer();
        plan.Executer(
            d => MetteurAJourWinget.MettreAJour(d, journaux,
                e => dire(new(TypeDeMessage.Etape) { Identifiant = d.Identifiant, Etape = e }), CancellationToken.None),
            d => dire(new(TypeDeMessage.Commence) { Identifiant = d.Identifiant }),
            r =>
            {
                JournalMisesAJour.Ecrire(PlanMisesAJour.Phrase(r) + Lang.T(" (demandé par la console de parc)", " (requested by the fleet console)"));
                EchecsMisesAJour.Noter(r);
                // Les paramètres ne refont pas le voyage : la console les connaît.
                dire(new(TypeDeMessage.Resultat) { Resultat = r with { Demande = r.Demande with { Parametres = null } } });
            },
            arret.Token);
        return 0;
    }

    /// <summary>1.15.2 — le verrou aussi : un installateur de winget et le Store ne doivent pas se gêner.</summary>
    private static int Store(Action<MessageDistant> dire, Func<string, string?, int> refus)
    {
        using var verrou = VerrouMisesAJour.Prendre();
        if (verrou is null) return refus("occupe", null);

        var bilan = StoreDuPoste.MettreAJour(() => dire(new(TypeDeMessage.StoreAccepte)));
        if (bilan.Changements is not { } changements) return refus("store", bilan.Erreur);
        JournalMisesAJour.Ecrire("Microsoft Store — " + StoreDuPoste.Phrase(changements) + Lang.T(" (demandé par la console de parc)", " (requested by the fleet console)"));
        dire(new(TypeDeMessage.Store) { Changements = changements });
        return 0;
    }

    /// <summary>Un Explorateur ouvert, c'est quelqu'un de connecté, même session verrouillée. Null : on ne sait pas.</summary>
    private static bool? SessionOuverte()
    {
        try { return Process.GetProcessesByName("explorer").Length > 0; }
        catch { return null; }
    }
}

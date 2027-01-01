using System.Diagnostics;
using System.Text;
using FaultTracePC.Core.Collectors;
using FaultTracePC.Winget;

namespace FaultTracePC.Core;

/// <summary>Ce qu'une recherche a rendu.</summary>
/// <param name="Vus">Null si elle a échoué ; <paramref name="Erreur"/> dit pourquoi.</param>
/// <param name="Epingles">Null : winget n'a pas pu les dire.</param>
/// <param name="DuPoste">Choix enregistrés sur le poste distant ; null pour ce poste-ci.</param>
/// <param name="SessionOuverte">Poste distant : quelqu'un y a une session. Null : on ne sait pas.</param>
public sealed record ReleveLogiciels(
    IReadOnlyList<LogicielWinget>? Vus, IReadOnlyCollection<string>? Epingles = null, string? RaisonEpingles = null,
    ChoixLogiciels? DuPoste = null, bool? SessionOuverte = null, string? Erreur = null,
    IReadOnlyList<EchecRetenu>? Echecs = null);

/// <summary>Ce que la fenêtre veut savoir au fur et à mesure. Appelé depuis un autre fil que le sien.</summary>
public sealed record SuiviMisesAJour(
    Action<string> Commence, Action<string, EtapeMiseAJour> Etape, Action<ResultatMiseAJour> Fini);

/// <param name="Ecartes">Laissés de côté au dernier moment, par le poste lui-même.</param>
/// <param name="Erreur">Phrase, si tout n'a pas pu être fait ou su.</param>
public sealed record BilanMisesAJour(
    IReadOnlyList<ResultatMiseAJour> Resultats, IReadOnlyList<LogicielEcarte> Ecartes, string? Erreur);

/// <summary>
/// POINT 15, ÉTAPE 2-c — où les logiciels sont mis à jour : ce poste, ou un poste distant. La fenêtre
/// est la même dans les deux cas. Les appels durent : jamais depuis le fil de l'interface.
/// </summary>
public interface ICibleLogiciels
{
    /// <summary>Nom du poste distant ; null pour ce poste-ci.</summary>
    string? Poste { get; }
    ReleveLogiciels Lister();
    BilanMisesAJour Executer(PlanMisesAJour plan, ChoixLogiciels console, SuiviMisesAJour suivi, CancellationToken arret);
}

/// <summary>Ce poste-ci : le moteur winget, dans ce processus.</summary>
public sealed class LogicielsDeCePoste : ICibleLogiciels
{
    public string? Poste => null;

    public ReleveLogiciels Lister()
    {
        var vus = ListeurWinget.Lister();
        if (!vus.Reussie)
            return new(null, Erreur: Lang.T($"winget n'a pas répondu : {vus.Detail}", $"winget did not answer: {vus.Detail}"));
        var (epingles, raison) = WingetCollector.LireEpingles();
        return new(vus.Logiciels, epingles, raison, Echecs: EchecsMisesAJour.Lire());
    }

    public BilanMisesAJour Executer(PlanMisesAJour plan, ChoixLogiciels console, SuiviMisesAJour suivi, CancellationToken arret)
    {
        using var verrou = VerrouMisesAJour.Prendre();
        if (verrou is null) return new([], [], VerrouMisesAJour.Occupe);

        var journaux = JournalMisesAJour.Preparer();
        var resultats = plan.Executer(
            // L'arrêt ne vaut qu'entre deux logiciels : couper un installateur en route peut laisser
            // un logiciel à moitié installé.
            d => MetteurAJourWinget.MettreAJour(d, journaux, e => suivi.Etape(d.Identifiant, e), CancellationToken.None),
            d => suivi.Commence(d.Identifiant),
            r =>
            {
                JournalMisesAJour.Ecrire(PlanMisesAJour.Phrase(r));
                EchecsMisesAJour.Noter(r);
                suivi.Fini(r);
            },
            arret);
        return new(resultats, [], null);
    }
}

/// <summary>Un poste distant, par la gestion à distance de Windows et le compte administrateur du déploiement.</summary>
public sealed class LogicielsDUnPosteDistant : ICibleLogiciels
{
    /// <summary>Porte une demande et rend les messages un par un ; remplacé dans les tests.</summary>
    internal delegate void Transport(DemandeDistante demande, CancellationToken arret, Action<MessageDistant> recu);

    private readonly string _poste;
    private readonly Transport _transport;
    private readonly Action<string> _journal;

    public LogicielsDUnPosteDistant(string poste)
        : this(poste, (d, a, r) => TransportParScript.Envoyer(poste, d, a, r), JournalMisesAJour.Ecrire) { }

    /// <param name="journal">
    /// Obligatoire, pour que chaque test choisisse : sans cela, leurs faux résultats s'écrivaient dans le
    /// vrai journal du PC qui les lance (constaté le 01/01/2027).
    /// </param>
    internal LogicielsDUnPosteDistant(string poste, Transport transport, Action<string> journal) =>
        (_poste, _transport, _journal) = (poste, transport, journal);

    public string Poste => _poste;

    public ReleveLogiciels Lister()
    {
        ReleveLogiciels? releve = null;
        string? erreur = null;
        _transport(new(DemandeDistante.FormatActuel, null, new ChoixLogiciels { Format = ChoixLogiciels.FormatActuel }), CancellationToken.None, m =>
        {
            if (m is { Type: TypeDeMessage.Liste, Logiciels: { } vus, Choix: { } choix })
                releve = new(vus, Array.Empty<string>(), DuPoste: choix, SessionOuverte: m.SessionOuverte, Echecs: m.Echecs);
            else if (m.Type == TypeDeMessage.Erreur) erreur ??= Phrase(m.Code, m.Detail, _poste);
        });
        return releve ?? new(null, Erreur: erreur ?? Phrase("coupe", null, _poste));
    }

    public BilanMisesAJour Executer(PlanMisesAJour plan, ChoixLogiciels console, SuiviMisesAJour suivi, CancellationToken arret)
    {
        var resultats = new List<ResultatMiseAJour>();
        var ecartes = new List<LogicielEcarte>();
        string? erreur = null;
        _transport(new(DemandeDistante.FormatActuel, plan.AFaire.Select(d => d.Identifiant).ToList(), console), arret, m =>
        {
            switch (m)
            {
                case { Type: TypeDeMessage.Commence, Identifiant: { } id }: suivi.Commence(id); break;
                case { Type: TypeDeMessage.Etape, Identifiant: { } id, Etape: { } etape }: suivi.Etape(id, etape); break;
                case { Type: TypeDeMessage.Resultat, Resultat: { } r }:
                    resultats.Add(r);
                    _journal($"[{_poste}] {PlanMisesAJour.Phrase(r)}");
                    suivi.Fini(r);
                    break;
                case { Type: TypeDeMessage.Ecarte, Ecarte: { } e }: ecartes.Add(e); break;
                case { Type: TypeDeMessage.Erreur }: erreur ??= Phrase(m.Code, m.Detail, _poste); break;
            }
        });

        // Chaque logiciel demandé doit avoir une réponse. Sinon, on ne sait pas, et on le dit.
        var repondus = resultats.Select(r => r.Demande.Identifiant).Concat(ecartes.Select(e => e.Identifiant))
            .ToHashSet(StringComparer.OrdinalIgnoreCase);
        if (plan.AFaire.Any(d => !repondus.Contains(d.Identifiant))) erreur ??= Phrase("coupe", null, _poste);
        return new(resultats, ecartes, erreur);
    }

    /// <summary>1.15.2 — le Microsoft Store du poste met à jour ses applications. Dure plusieurs minutes.</summary>
    /// <param name="accepte">Appelé, depuis un autre fil, dès que le Store a accepté.</param>
    public BilanDuStore MettreAJourLeStore(Action accepte)
    {
        IReadOnlyList<MajDuStore>? changements = null;
        string? erreur = null;
        _transport(DemandeDistante.PourLeStore(), CancellationToken.None, m =>
        {
            switch (m)
            {
                case { Type: TypeDeMessage.StoreAccepte }: accepte(); break;
                case { Type: TypeDeMessage.Store, Changements: { } c }: changements = c; break;
                case { Type: TypeDeMessage.Erreur }: erreur ??= Phrase(m.Code, m.Detail, _poste); break;
            }
        });
        if (changements is null) return new(null, erreur ?? Phrase("coupe", null, _poste));
        _journal($"[{_poste}] Microsoft Store — {StoreDuPoste.Phrase(changements)}");
        return new(changements);
    }

    /// <summary>Le code du poste ou du script, en clair. Fonction pure.</summary>
    internal static string Phrase(string? code, string? detail, string poste)
    {
        var brut = string.IsNullOrWhiteSpace(detail) ? "" : Lang.T($" Message reçu : {detail.Trim()}", $" Message received: {detail.Trim()}");
        return code switch
        {
            "connexion" => Lang.T($"{poste} : la gestion à distance de Windows ne répond pas, ou refuse ce compte. Un poste qui vient de démarrer peut mettre trois minutes à répondre. Sinon : poste éteint, ou droits d'administrateur manquants ? L'onglet Inventaire sait le vérifier.",
                                  $"{poste}: Windows remote management does not answer, or refuses this account. A machine that has just started can take three minutes to answer. Otherwise: machine off, or missing administrator rights? The Inventory tab can check it.") + brut,
            "adresse" => Lang.T($"{poste} : ce nom mène à une mauvaise adresse ({detail}), dont une est aussi celle de ce PC. Cause fréquente : un VPN, ou une carte virtuelle (VirtualBox, Hyper-V). Si tu es sur le même réseau que le poste, coupe le VPN et réessaie.",
                                $"{poste}: this name leads to a wrong address ({detail}), one of which also belongs to this PC. Common cause: a VPN, or a virtual network card (VirtualBox, Hyper-V). If you are on the same network as the computer, turn the VPN off and try again."),
            "nom" => Lang.T($"« {poste} » n'est pas un nom Windows de poste. Retire-le de la liste, puis ajoute-le avec le nom que donne la commande « hostname ».",
                            $"“{poste}” is not a Windows machine name. Remove it from the list, then add it with the name given by the “hostname” command."),
            "absent" => Lang.T($"{poste} : FaultTracePC n'y est pas installé. Déploie-le d'abord depuis l'onglet Inventaire.",
                               $"{poste}: FaultTracePC is not installed there. Deploy it first from the Inventory tab."),
            "muet" => Lang.T($"{poste} : FaultTracePC y est installé en version {detail}, mais n'a rien répondu. Elle est sans doute trop ancienne : déploie la même version que cette console.",
                             $"{poste}: FaultTracePC {detail} is installed there, but gave no answer. It is probably too old: deploy the same version as this console."),
            "perdu" or "coupe" => Lang.T($"{poste} : la réponse s'est arrêtée avant la fin. La mise à jour continue peut-être là-bas : attends quelques minutes, puis relance une recherche.",
                                         $"{poste}: the answer stopped before the end. The update may still be running there: wait a few minutes, then search again.") + brut,
            "occupe" => Lang.T($"{poste} : une autre mise à jour de logiciels y est déjà en cours. Attends qu'elle se termine.",
                               $"{poste}: another software update is already running there. Wait for it to finish."),
            "choix" => Lang.T($"{poste} : son fichier des choix est illisible, rien n'a été mis à jour.",
                              $"{poste}: its choices file cannot be read, nothing was updated.") + brut,
            "store" => Lang.T($"Le Store de {poste} a refusé la demande : {detail}.", $"The Store on {poste} refused the request: {detail}."),
            "demande" => Lang.T($"{poste} : FaultTracePC y est trop ancien pour cette demande. Déploie la même version que cette console.",
                                $"{poste}: FaultTracePC is too old there for this request. Deploy the same version as this console."),
            "winget" => Lang.T($"{poste} : winget n'y a pas répondu.", $"{poste}: winget did not answer there.") + brut,
            _ => Lang.T($"{poste} : erreur inattendue, rien ne dit que la mise à jour a été faite.",
                        $"{poste}: unexpected error, nothing shows that the update was done.") + brut,
        };
    }
}

/// <summary>Lance « Logiciels-A-Distance.ps1 » sans fenêtre et relit sa réponse au fur et à mesure.</summary>
internal static class TransportParScript
{
    /// <summary>Le nom part dans une ligne de commande : rien d'autre qu'un nom de machine n'y entre.</summary>
    internal static bool NomValable(string poste) =>
        poste.Length is > 0 and <= 255 && char.IsAsciiLetterOrDigit(poste[0])
        && poste.All(c => char.IsAsciiLetterOrDigit(c) || c is '-' or '.' or '_');

    public static void Envoyer(string poste, DemandeDistante demande, CancellationToken arret, Action<MessageDistant> recu)
    {
        void Erreur(string? detail) => recu(new(TypeDeMessage.Erreur) { Code = "script", Detail = detail });

        if (!NomValable(poste)) { recu(new(TypeDeMessage.Erreur) { Code = "nom" }); return; }
        // Réservé aux administrateurs : la demande peut porter des paramètres, et le script est exécuté.
        if (JournalMisesAJour.Preparer() is not { } racine) { Erreur(Lang.T("dossier de travail indisponible", "working folder unavailable")); return; }

        var dossier = Path.Combine(racine, "console-" + Guid.NewGuid().ToString("N"));
        try
        {
            var script = ScriptLogicielsADistance.Extraire(dossier);
            string aller = Path.Combine(dossier, "demande.json"), retour = Path.Combine(dossier, "sortie.jsonl"), signal = Path.Combine(dossier, "arret");
            File.WriteAllText(aller, MessageDistant.EcrireDemande(demande), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));

            var psi = new ProcessStartInfo(Path.Combine(Environment.SystemDirectory, "WindowsPowerShell", "v1.0", "powershell.exe"))
            {
                UseShellExecute = false, CreateNoWindow = true, RedirectStandardOutput = true, RedirectStandardError = true,
            };
            foreach (var a in new[] { "-NoProfile", "-NonInteractive", "-ExecutionPolicy", "Bypass", "-File", script,
                                      "-Poste", poste, "-Demande", aller, "-Sortie", retour, "-Arret", signal })
                psi.ArgumentList.Add(a);

            using var p = Process.Start(psi) ?? throw new InvalidOperationException("powershell.exe");
            var bavardage = p.StandardOutput.ReadToEndAsync();
            var erreurs = p.StandardError.ReadToEndAsync();
            using var abonnement = arret.Register(() => { try { File.WriteAllText(signal, ""); } catch (IOException) { } });

            var lecteur = new LecteurDeLignes(retour);
            var lues = 0;
            void Relever()
            {
                foreach (var ligne in lecteur.Nouvelles())
                {
                    lues++;
                    if (MessageDistant.Lire(ligne) is { } m) recu(m);
                }
            }
            while (!p.WaitForExit(300)) Relever();
            Relever();
            // Refusé avant sa première ligne (stratégie d'exécution, antivirus) : son message est la seule piste.
            if (lues == 0) Erreur(Raccourcir(erreurs.Result + bavardage.Result));
        }
        catch (Exception ex)
        {
            ErrorLog.Write("TransportParScript", ex);
            Erreur(ex.Message);
        }
        finally
        {
            try { Directory.Delete(dossier, recursive: true); } catch { /* retiré au prochain nettoyage */ }
        }
    }

    private static string Raccourcir(string s)
    {
        s = string.Join(' ', s.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
        return s.Length <= 400 ? s : s[..400] + "…";
    }
}

/// <summary>Rend les lignes ENTIÈRES ajoutées à un fichier depuis la dernière fois.</summary>
internal sealed class LecteurDeLignes(string chemin)
{
    private long _lu;

    public IReadOnlyList<string> Nouvelles()
    {
        if (!File.Exists(chemin)) return [];
        byte[] octets;
        try
        {
            using var flux = new FileStream(chemin, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
            flux.Seek(_lu, SeekOrigin.Begin);
            octets = new byte[Math.Max(0, flux.Length - _lu)];
            Array.Resize(ref octets, flux.ReadAtLeast(octets, octets.Length, throwOnEndOfStream: false));
        }
        catch (IOException) { return []; } // en train d'être écrit : au tour suivant

        var fin = Array.LastIndexOf(octets, (byte)'\n');
        if (fin < 0) return [];
        _lu += fin + 1;
        return Encoding.UTF8.GetString(octets, 0, fin).Split('\n').Select(l => l.Trim('\r', '\uFEFF')).Where(l => l.Length > 0).ToList();
    }
}

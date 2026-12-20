namespace FaultTracePC.Core.Analysis;

/// <summary>
/// POINT 125 (go de l'auteur le 12/11/2026) — les périodes où le poste n'a pas tourné,
/// et pour chacune : comment la session précédente s'était terminée, et comment le poste
/// a redémarré.
///
/// POURQUOI. Deux postes du parc ne se rallumaient plus et n'ont redémarré qu'après des
/// heures ou des jours sans courant. Le journal de l'un, relu à la main le 12/11/2026,
/// disait tout ce que le rapport taisait : redémarrage programmé à 20:30, arrêt
/// programmé à 21:00 le 21/10 (shutdown.exe, arrêt propre), puis plus rien pendant
/// 21 jours et demi, puis un démarrage à froid le 12/11. Une panne survenue PENDANT que le poste
/// est éteint ne s'écrit nulle part ; mais la façon dont il s'est éteint juste avant, et
/// la durée pendant laquelle il n'a pas tourné, se lisent — et c'est ce qu'on cherche.
///
/// Placé dans Core pour être testé à partir de relevés réels.
/// </summary>
public static class ArretsEtDemarrages
{
    /// <summary>Événements rattachés à un démarrage s'ils le suivent de moins de ce délai.</summary>
    private static readonly TimeSpan PresDuDemarrage = TimeSpan.FromMinutes(5);

    public static List<PeriodeEteinte> Periodes(IEnumerable<EvenementAlimentation> evenements)
    {
        var ev = evenements.OrderBy(e => e.Heure).ToList();
        var periodes = new List<PeriodeEteinte>();
        int debutSession = 0;

        for (int i = 0; i < ev.Count; i++)
        {
            var e = ev[i];

            // Veille : 42 (entrée) puis 107 (sortie), sans nouveau démarrage de Windows.
            if (Est(e, "Kernel-Power", 107))
            {
                var entree = ev.Take(i).LastOrDefault(x => Est(x, "Kernel-Power", 42) && x.Heure >= ev[debutSession].Heure);
                if (entree is not null)
                    periodes.Add(new PeriodeEteinte
                    {
                        Debut = entree.Heure, Fin = e.Heure, FinDeSession = FinDeSession.Veille, Reprise = Reprise.SortieDeVeille,
                    });
                continue;
            }

            if (!Est(e, "Kernel-General", 12)) continue;

            // La session qui précède ce démarrage : ses événements depuis le démarrage d'avant.
            var avant = ev.Skip(debutSession).Take(i - debutSession).ToList();
            var arret = avant.LastOrDefault(x => Est(x, "Kernel-General", 13));
            var demande = avant.LastOrDefault(x => Est(x, "User32", 1074));
            var apres = ev.Skip(i + 1).TakeWhile(x => x.Heure - e.Heure <= PresDuDemarrage && !Est(x, "Kernel-General", 12)).ToList();
            bool inattendu = apres.Any(x => Est(x, "Kernel-Power", 41) || Est(x, "EventLog", 6008));
            var type = apres.FirstOrDefault(x => Est(x, "Kernel-Boot", 27))?.TypeDemarrage;

            periodes.Add(new PeriodeEteinte
            {
                Debut = inattendu ? avant.LastOrDefault()?.Heure : arret?.Heure,
                Fin = e.Heure,
                FinDeSession = inattendu ? FinDeSession.Inattendue
                             : arret is null ? FinDeSession.Inconnue
                             : demande is null ? FinDeSession.ArretSansDemandeLue
                             : FinDeSession.ArretDemande,
                Processus = inattendu ? null : demande?.Processus,
                Action = inattendu ? null : demande?.Action,
                Compte = inattendu ? null : demande?.Compte,
                Reprise = type switch
                {
                    0 => Reprise.DemarrageAFroid,
                    1 => Reprise.DemarrageRapide,
                    2 => Reprise.SortieDeVeilleProlongee,
                    _ => Reprise.Inconnue,
                },
            });
            debutSession = i;
        }
        return periodes;
    }

    /// <summary>Source des « signes de vie » ajoutés par <see cref="AvecSignesDeVie"/> : ce n'est pas un fournisseur de Windows.</summary>
    public const string SourceSigneDeVie = "FaultTracePC.SigneDeVie";

    /// <summary>
    /// Un événement écrit moins de ce délai avant un démarrage n'est pas retenu comme signe de
    /// vie : au démarrage, Windows écrit des événements (Kernel-Boot…) datés de quelques
    /// secondes AVANT « le système a démarré ». Prudent dans l'autre sens : si le dernier signe
    /// de vie tombe dans ce délai, la période garde son début d'avant, plus ancien — jamais un
    /// début trop tardif.
    /// </summary>
    public static readonly TimeSpan MargeAvantDemarrage = TimeSpan.FromMinutes(2);

    /// <summary>
    /// POINT 136, lot A (go de l'auteur le 20/12/2026) — le début d'une période qui finit par
    /// un redémarrage INATTENDU est le DERNIER SIGNE DE VIE du poste, pas le démarrage d'avant.
    ///
    /// POURQUOI. Constaté le 15/12/2026 sur un portable : « Poste resté éteint 38 j 6 h (du 06/11
    /// à 09:59 au 14/12 à 16:38) ». 09:59 était le démarrage de la session ; la session a vécu
    /// au moins jusqu'à 10:16 (mises à jour de Windows, alerte de mémoire). Après un arrêt
    /// inattendu, Windows n'écrit rien qui dise QUAND il s'est arrêté : l'heure de l'événement
    /// 6008 n'est qu'approchée (le même journal avait des événements plus tardifs), et elle est
    /// écrite en texte selon la langue du poste. Le meilleur repère est donc le dernier
    /// événement que Windows a écrit avant le redémarrage.
    ///
    /// Pour chaque démarrage suivi (dans les 5 minutes) d'un Kernel-Power 41 ou d'un 6008,
    /// demande à <paramref name="dernierEvenementAvant"/> l'heure du dernier événement écrit
    /// avant (démarrage − <see cref="MargeAvantDemarrage"/>), et l'ajoute à la liste sous la
    /// source <see cref="SourceSigneDeVie"/> s'il est plus récent que tout ce que la liste
    /// contient déjà pour cette session. <see cref="Periodes"/> le prend alors tout seul comme
    /// début : il prend déjà le dernier événement de la session.
    ///
    /// Fonction pure : la lecture du journal est passée en paramètre, pour être testée sans
    /// Windows. Une erreur de lecture laisse la période telle qu'elle était.
    /// </summary>
    public static List<EvenementAlimentation> AvecSignesDeVie(IEnumerable<EvenementAlimentation> evenements,
                                                             Func<DateTime, DateTime?> dernierEvenementAvant)
    {
        var ev = evenements.OrderBy(e => e.Heure).ToList();
        var ajouts = new List<EvenementAlimentation>();
        for (int i = 0; i < ev.Count; i++)
        {
            var e = ev[i];
            if (!Est(e, "Kernel-General", 12)) continue;
            var apres = ev.Skip(i + 1).TakeWhile(x => x.Heure - e.Heure <= PresDuDemarrage && !Est(x, "Kernel-General", 12));
            if (!apres.Any(x => Est(x, "Kernel-Power", 41) || Est(x, "EventLog", 6008))) continue;

            var limite = e.Heure - MargeAvantDemarrage;
            DateTime? lu;
            try { lu = dernierEvenementAvant(limite); }
            catch { continue; }
            if (lu is not { } vu || vu >= limite) continue;

            // Plus récent que ce que la liste sait déjà de cette session — sinon rien à apprendre.
            var precedent = ev.Take(i).LastOrDefault();
            if (precedent is not null && vu <= precedent.Heure) continue;

            ajouts.Add(new EvenementAlimentation { Heure = vu, Source = SourceSigneDeVie, Id = 0 });
        }
        return ajouts.Count == 0 ? ev : ev.Concat(ajouts).OrderBy(x => x.Heure).ToList();
    }

    /// <summary>À partir de cette durée sans démarrage, la période fait l'objet d'une conclusion (un week-end n'en fait pas).</summary>
    public static readonly TimeSpan PeriodeLongue = TimeSpan.FromDays(5);

    /// <summary>Durée lisible : « 22 j 11 h », « 14 h 05 », « 18 s ».</summary>
    public static string Duree(TimeSpan d)
    {
        if (d < TimeSpan.FromMinutes(1)) return $"{(int)d.TotalSeconds} s";
        if (d < TimeSpan.FromHours(1)) return $"{(int)d.TotalMinutes} min";
        if (d < TimeSpan.FromDays(2)) return Lang.T($"{(int)d.TotalHours} h {d.Minutes:00}", $"{(int)d.TotalHours}h{d.Minutes:00}");
        return Lang.T($"{(int)d.TotalDays} j {d.Hours} h", $"{(int)d.TotalDays} d {d.Hours} h");
    }

    /// <summary>Comment la session s'est terminée, en clair.</summary>
    public static string FinLisible(PeriodeEteinte p)
    {
        var programme = Programme(p.Processus);
        var par = (programme, p.Compte) switch
        {
            ({ } prog, { Length: > 0 } compte) => Lang.T($" par {prog}, au nom de {compte}", $" by {prog}, on behalf of {compte}"),
            ({ } prog, _) => Lang.T($" par {prog}", $" by {prog}"),
            _ => "",
        };
        var action = string.IsNullOrWhiteSpace(p.Action) ? "" : Lang.T($" (« {p.Action!.TrimEnd('.')} »)", $" (“{p.Action!.TrimEnd('.')}”)");
        return p.FinDeSession switch
        {
            FinDeSession.ArretDemande => Lang.T($"arrêt propre, demandé{par}{action}", $"clean shutdown, requested{par}{action}"),
            FinDeSession.ArretSansDemandeLue => Lang.T("arrêt propre", "clean shutdown"),
            FinDeSession.Inattendue => Lang.T("arrêt INATTENDU : Windows a redémarré sans s'être arrêté proprement", "UNEXPECTED stop: Windows restarted without a clean shutdown"),
            FinDeSession.Veille => Lang.T("mise en veille", "sleep"),
            _ => Lang.T("inconnue (avant le début du journal lu)", "unknown (before the start of the log read)"),
        };
    }

    /// <summary>Comment le poste a repris, en clair.</summary>
    public static string RepriseLisible(PeriodeEteinte p) => p.Reprise switch
    {
        Analysis.Reprise.DemarrageAFroid => Lang.T("démarrage à froid", "cold boot"),
        Analysis.Reprise.DemarrageRapide => Lang.T("« démarrage rapide » (reprise d'un arrêt hybride)", "“fast startup” (resume from a hybrid shutdown)"),
        Analysis.Reprise.SortieDeVeilleProlongee => Lang.T("sortie de veille prolongée", "resume from hibernation"),
        Analysis.Reprise.SortieDeVeille => Lang.T("sortie de veille", "resume from sleep"),
        _ => Lang.T("non précisé par Windows", "not stated by Windows"),
    };

    /// <summary>« C:\Windows\System32\shutdown.exe (POSTE) » devient « shutdown.exe ».</summary>
    internal static string? Programme(string? processus)
    {
        if (string.IsNullOrWhiteSpace(processus)) return null;
        var chemin = processus.Split(" (", 2)[0].Trim();
        var nom = chemin[(chemin.LastIndexOfAny(['\\', '/']) + 1)..];
        return nom.Length > 0 ? nom : chemin;
    }

    private static bool Est(EvenementAlimentation e, string fournisseur, int id) =>
        e.Id == id && e.Source.EndsWith(fournisseur, StringComparison.OrdinalIgnoreCase);
}

public enum FinDeSession
{
    /// <summary>Arrêt de Windows enregistré, et la demande d'arrêt (programme, compte) lue.</summary>
    ArretDemande,
    /// <summary>Arrêt de Windows enregistré, sans demande lue (bouton Démarrer, mise à jour…).</summary>
    ArretSansDemandeLue,
    /// <summary>Redémarrage sans arrêt propre (Kernel-Power 41 ou EventLog 6008 au démarrage).</summary>
    Inattendue,
    /// <summary>Mise en veille.</summary>
    Veille,
    /// <summary>Rien dans la période lue (début du journal).</summary>
    Inconnue,
}

public enum Reprise { DemarrageAFroid, DemarrageRapide, SortieDeVeilleProlongee, SortieDeVeille, Inconnue }

public sealed class PeriodeEteinte
{
    /// <summary>Dernier signe de vie avant la période ; null si inconnu.</summary>
    public DateTime? Debut { get; set; }
    public DateTime Fin { get; set; }
    public TimeSpan? Duree => Debut is { } d ? Fin - d : null;
    public FinDeSession FinDeSession { get; set; }
    public string? Processus { get; set; }
    public string? Action { get; set; }
    public string? Compte { get; set; }
    public Reprise Reprise { get; set; }
}

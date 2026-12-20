using FaultTracePC.Core;
using FaultTracePC.Core.Analysis;
using Xunit;

namespace FaultTracePC.Tests;

/// <summary>
/// Point 136, lot A : après un redémarrage INATTENDU, la période éteinte commence au
/// dernier signe de vie du poste, pas au démarrage d'avant. Séquence construite d'après
/// le portable du 15/12/2026 (démarré le 06/11 à 09:59, dernier événement écrit à 10:16,
/// redémarré le 14/12 à 16:38 avec un Kernel-Power 41) ; les heures sont celles du rapport,
/// les secondes sont reconstituées.
/// </summary>
[Collection("Langue")]
public class SigneDeVieTests
{
    private static DateTime D(string quand) => DateTime.Parse(quand, System.Globalization.CultureInfo.InvariantCulture);

    private static EvenementAlimentation E(string quand, string source, int id, int? type = null) =>
        new() { Heure = D(quand), Source = source, Id = id, TypeDemarrage = type };

    private const string General = "Microsoft-Windows-Kernel-General";
    private const string Boot = "Microsoft-Windows-Kernel-Boot";
    private const string Power = "Microsoft-Windows-Kernel-Power";

    /// <summary>Démarrage le 06/11, puis plus rien jusqu'au redémarrage inattendu du 14/12.</summary>
    private static readonly EvenementAlimentation[] Portable =
    {
        E("2026-11-06 09:59:12", General, 12), E("2026-11-06 09:59:12", Boot, 27, type: 0),
        E("2026-12-14 16:38:40", General, 12), E("2026-12-14 16:38:40", Boot, 27, type: 0),
        E("2026-12-14 16:38:55", Power, 41), E("2026-12-14 16:39:02", "EventLog", 6008),
    };

    private static readonly DateTime DernierSigneDeVie = D("2026-11-06 10:16:05");

    [Fact]
    public void Apres_un_redemarrage_inattendu_la_periode_commence_au_dernier_signe_de_vie()
    {
        DateTime? demande = null;
        var liste = ArretsEtDemarrages.AvecSignesDeVie(Portable, limite => { demande = limite; return DernierSigneDeVie; });
        var p = ArretsEtDemarrages.Periodes(liste);

        Assert.Equal(D("2026-12-14 16:38:40") - ArretsEtDemarrages.MargeAvantDemarrage, demande);
        var derniere = p[^1];
        Assert.Equal(FinDeSession.Inattendue, derniere.FinDeSession);
        Assert.Equal((DateTime?)DernierSigneDeVie, derniere.Debut);       // et non 09:59:12
        Assert.Equal(D("2026-12-14 16:38:40"), derniere.Fin);
        Assert.Single(liste, e => e.Source == ArretsEtDemarrages.SourceSigneDeVie);
    }

    [Fact]
    public void Sans_signe_de_vie_lu_la_periode_reste_comme_avant()
    {
        var sansRien = ArretsEtDemarrages.Periodes(ArretsEtDemarrages.AvecSignesDeVie(Portable, _ => null));
        var enErreur = ArretsEtDemarrages.Periodes(ArretsEtDemarrages.AvecSignesDeVie(Portable, _ => throw new InvalidOperationException("journal illisible")));

        Assert.Equal((DateTime?)D("2026-11-06 09:59:12"), sansRien[^1].Debut);
        Assert.Equal((DateTime?)D("2026-11-06 09:59:12"), enErreur[^1].Debut);
    }

    [Fact]
    public void Un_arret_propre_ne_declenche_aucune_lecture()
    {
        int appels = 0;
        var propre = new[]
        {
            E("2026-10-21 16:15:51", General, 12), E("2026-10-21 16:15:51", Boot, 27, type: 0),
            E("2026-10-21 21:00:05", General, 13),
            E("2026-11-12 08:02:06", General, 12), E("2026-11-12 08:02:06", Boot, 27, type: 0),
        };

        var liste = ArretsEtDemarrages.AvecSignesDeVie(propre, _ => { appels++; return D("2026-10-21 22:00:00"); });

        Assert.Equal(0, appels);
        Assert.DoesNotContain(liste, e => e.Source == ArretsEtDemarrages.SourceSigneDeVie);
    }

    [Fact]
    public void Un_signe_de_vie_plus_ancien_que_ce_qu_on_sait_deja_n_apporte_rien()
    {
        // Le dernier événement lu date d'AVANT le démarrage de la session : il appartient à une autre session.
        var liste = ArretsEtDemarrages.AvecSignesDeVie(Portable, _ => D("2026-11-05 18:00:00"));

        Assert.DoesNotContain(liste, e => e.Source == ArretsEtDemarrages.SourceSigneDeVie);
        Assert.Equal((DateTime?)D("2026-11-06 09:59:12"), ArretsEtDemarrages.Periodes(liste)[^1].Debut);
    }

    [Fact]
    public void Un_evenement_colle_au_demarrage_n_est_pas_un_signe_de_vie()
    {
        // Une lecture qui rendrait un événement plus récent que la limite demandée est ignorée :
        // jamais de début de période dans les 2 minutes qui précèdent le démarrage.
        var liste = ArretsEtDemarrages.AvecSignesDeVie(Portable, _ => D("2026-12-14 16:38:10"));

        Assert.DoesNotContain(liste, e => e.Source == ArretsEtDemarrages.SourceSigneDeVie);
    }

    [Fact]
    public void La_conclusion_du_poste_reste_eteint_part_du_dernier_signe_de_vie()
    {
        var initial = Lang.Current;
        try
        {
            Lang.Apply(AppLanguage.French);
            var r = new DiagnosticReport { ScanPeriodDays = 60, System = new SystemSnapshot { MachineName = "PORTABLE-1" } };
            r.ArretsEtDemarrages.AddRange(ArretsEtDemarrages.AvecSignesDeVie(Portable, _ => DernierSigneDeVie));

            RulesEngine.AnalyzeLonguesPeriodesEteintes(r);

            var c = Assert.Single(r.Findings);
            Assert.Equal("Poste resté éteint 38 j 6 h (du 06/11 à 10:16 au 14/12 à 16:38)", c.Title);
            Assert.Contains("arrêt INATTENDU", c.Details);
        }
        finally { Lang.Apply(initial); }
    }
}

/// <summary>
/// Point 136, lot B : un écran bleu connu seulement par le Kernel-Power 41 du redémarrage
/// suivant dit quand le poste a donné son dernier signe de vie. Même portable que le lot A :
/// code 0x154 (340 en décimal dans l'événement), écrit au démarrage du 14/12.
/// </summary>
[Collection("Langue")]
public class SigneDeVieEcranBleuTests
{
    private static DateTime D(string quand) => DateTime.Parse(quand, System.Globalization.CultureInfo.InvariantCulture);

    private static EvenementAlimentation E(string quand, string source, int id) =>
        new() { Heure = D(quand), Source = source, Id = id };

    private static DiagnosticReport Portable(DateTime dernierSigneDeVie)
    {
        var r = new DiagnosticReport
        {
            GeneratedAt = D("2026-12-15 09:03:00"),
            ScanPeriodDays = 30,
            System = new SystemSnapshot { MachineName = "PORTABLE-1" },
        };
        var alimentation = new[]
        {
            E("2026-11-06 09:59:12", "Microsoft-Windows-Kernel-General", 12),
            E("2026-12-14 16:38:40", "Microsoft-Windows-Kernel-General", 12),
            E("2026-12-14 16:38:55", "Microsoft-Windows-Kernel-Power", 41),
            E("2026-12-14 16:39:02", "EventLog", 6008),
        };
        r.ArretsEtDemarrages.AddRange(ArretsEtDemarrages.AvecSignesDeVie(alimentation, _ => dernierSigneDeVie));

        var kp41 = new WinEvent
        {
            Category = EventCategory.PowerLoss, Provider = "Microsoft-Windows-Kernel-Power", EventId = 41,
            TimeLocal = D("2026-12-14 16:38:55"),
            Message = "Le systeme a redemarre sans s'etre arrete correctement au prealable.",
        };
        kp41.Extracted["BugcheckCode"] = "340"; // 0x154, UNEXPECTED_STORE_EXCEPTION
        r.Events.Add(kp41);
        return r;
    }

    private static void Analyser(DiagnosticReport r)
    {
        var initial = Lang.Current;
        try { Lang.Apply(AppLanguage.French); new RulesEngine().Analyze(r); }
        finally { Lang.Apply(initial); }
    }

    [Fact]
    public void La_carte_dit_le_dernier_signe_de_vie_et_le_demarrage_qui_l_a_signale()
    {
        var r = Portable(D("2026-11-06 10:16:05"));
        Analyser(r);

        var incident = Assert.Single(r.Bsods);
        Assert.Equal(0x154u, incident.BugCheckCode);
        Assert.Equal((DateTime?)D("2026-11-06 10:16:05"), incident.DernierSigneDeVie);
        Assert.Equal(D("2026-12-14 16:38:55"), incident.TimeLocal); // la période analysée se compte toujours sur le redémarrage

        var carte = Assert.Single(r.Findings, f => f.Code == "bsod.0x154");
        Assert.Contains("dernière le 14/12/2026 16:38", carte.Details);
        Assert.Contains("il s'est produit après le dernier signe de vie du poste, le 06/11/2026 10:16, et Windows ne l'a signalé qu'au démarrage du 14/12/2026 16:38.", carte.Details);
    }

    [Fact]
    public void Un_redemarrage_juste_apres_le_plantage_ne_change_rien()
    {
        // Dernier signe de vie 5 minutes avant le démarrage : l'heure du redémarrage suffit.
        var r = Portable(D("2026-12-14 16:33:40"));
        Analyser(r);

        Assert.Null(Assert.Single(r.Bsods).DernierSigneDeVie);
        Assert.DoesNotContain(r.Findings, f => f.Details.Contains("dernier signe de vie"));
    }

    [Fact]
    public void Sans_signe_de_vie_plus_recent_la_carte_cite_le_demarrage_de_la_session()
    {
        // Rien de plus récent que le démarrage du 06/11 : ce démarrage est le dernier signe de
        // vie connu, et c'est lui que la carte cite.
        var r = Portable(D("2026-11-06 09:59:12"));
        Analyser(r);

        Assert.Equal((DateTime?)D("2026-11-06 09:59:12"), Assert.Single(r.Bsods).DernierSigneDeVie);
    }
}

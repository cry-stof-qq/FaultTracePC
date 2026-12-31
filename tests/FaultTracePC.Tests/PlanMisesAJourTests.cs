using FaultTracePC.Core;
using FaultTracePC.Core.Collectors;
using FaultTracePC.Winget;
using Xunit;

namespace FaultTracePC.Tests;

/// <summary>
/// POINT 15, ÉTAPE 2-a (31/12/2026) — ce qui est mis à jour, ce qui ne l'est pas, et pourquoi.
/// Le moteur est remplacé : ces tests n'installent rien.
/// </summary>
[Collection("Langue")]
public class PlanMisesAJourTests
{
    private static LogicielWinget Vu(string id, string installee = "1.0", string? disponible = "2.0", bool retard = true) =>
        new("Nom de " + id, id, installee, disponible, retard, EtendueInstallation.Machine, "winget");

    private static ChoixLogiciels Choix(params ChoixLogiciel[] lignes)
    {
        var c = new ChoixLogiciels { Format = ChoixLogiciels.FormatActuel };
        foreach (var l in lignes) c.Definir(l);
        return c;
    }

    private static readonly string[] SansEpingle = [];

    private static string EnFrancais(Func<string> f)
    {
        var initial = Lang.Current;
        try { Lang.Apply(AppLanguage.French); return f(); }
        finally { Lang.Apply(initial); }
    }

    [Fact]
    public void Tout_met_a_jour_ce_qui_est_en_retard_et_rien_d_autre()
    {
        var plan = PlanMisesAJour.Preparer([Vu("A.A"), Vu("B.B", retard: false), Vu("C.C")], null, Choix(), SansEpingle);
        Assert.Equal(new[] { "A.A", "C.C" }, plan.AFaire.Select(d => d.Identifiant).ToArray());
        Assert.Empty(plan.Ecartes);
    }

    [Fact]
    public void Aucune_exclusion_n_est_livree_d_avance()
    {
        // Demande de l'auteur du 26/12/2026 : ce qui vaut pour son parc ne vaut pas ailleurs.
        var plan = PlanMisesAJour.Preparer([Vu("GLPI-Project.GLPI-Agent"), Vu("VeyonSolutions.Veyon")], null, Choix(), SansEpingle);
        Assert.Equal(2, plan.AFaire.Count);
    }

    [Fact]
    public void Jamais_mettre_a_jour_est_respecte_par_tout_et_par_un_nom()
    {
        var choix = Choix(new ChoixLogiciel { Identifiant = "a.a", JamaisMettreAJour = true });
        foreach (var demandes in new[] { null, new[] { "A.A" } })
        {
            var plan = PlanMisesAJour.Preparer([Vu("A.A")], demandes, choix, SansEpingle);
            Assert.Empty(plan.AFaire);
            Assert.Equal(MotifEcarte.ExcluParChoix, plan.Ecartes.Single().Motif);
        }
    }

    [Fact]
    public void Chaque_motif_a_sa_raison()
    {
        var vus = new[] { Vu("Pin.X"), Vu("Inconnue.X", installee: "Unknown"), Vu("Ajour.X", retard: false) };
        var plan = PlanMisesAJour.Preparer(vus, ["Pin.X", "Inconnue.X", "Ajour.X", "Absent.X"], Choix(), ["pin.x"]);
        Assert.Empty(plan.AFaire);
        Assert.Equal(new[] { MotifEcarte.Epingle, MotifEcarte.VersionInconnue, MotifEcarte.DejaAJour, MotifEcarte.PasVu },
            plan.Ecartes.Select(e => e.Motif).ToArray());
    }

    [Fact]
    public void Les_parametres_du_fichier_arrivent_au_moteur()
    {
        var choix = Choix(new ChoixLogiciel { Identifiant = "A.A", Parametres = " /SERVEUR=exemple ", RemplacerParametres = true });
        var d = PlanMisesAJour.Preparer([Vu("A.A"), Vu("B.B")], null, choix, SansEpingle).AFaire;
        Assert.Equal("/SERVEUR=exemple", d[0].Parametres);
        Assert.True(d[0].RemplacerParametres);
        Assert.Null(d[1].Parametres);
    }

    [Fact]
    public void Deux_versions_cote_a_cote_ne_donnent_qu_une_demande()
    {
        var plan = PlanMisesAJour.Preparer([Vu("A.A", "2.0", retard: false), Vu("A.A")], ["A.A", "a.a"], Choix(), SansEpingle);
        Assert.Equal("A.A", plan.AFaire.Single().Identifiant);
    }

    [Fact]
    public void La_liste_montre_les_exclus_avec_leur_raison_et_cache_ce_que_winget_ne_connait_pas()
    {
        var choix = Choix(new ChoixLogiciel { Identifiant = "Exclu.X", JamaisMettreAJour = true });
        var inconnu = new LogicielWinget("Local", @"ARP\Machine\X64\Local", "1.0", null, false, EtendueInstallation.Machine, null);
        var lignes = LigneLogiciel.Construire([Vu("B.B"), Vu("Exclu.X"), Vu("Pin.X"), Vu("A.A", retard: false), Vu("a.a"), inconnu], choix, ["Pin.X"]);

        Assert.Equal(new[] { "a.a", "B.B", "Exclu.X", "Pin.X" }, lignes.Select(l => l.Identifiant).ToArray());
        Assert.Equal(new MotifEcarte?[] { null, null, MotifEcarte.ExcluParChoix, MotifEcarte.Epingle }, lignes.Select(l => l.Motif).ToArray());
        Assert.All(lignes, l => Assert.True(l.EnRetard));
    }

    [Fact]
    public void Un_logiciel_mis_a_jour_n_est_plus_propose_et_un_echec_l_est_encore()
    {
        IReadOnlyList<LogicielWinget> vus = [Vu("A.A"), Vu("B.B")];
        vus = LigneLogiciel.ApresMiseAJour(vus, new(new("a.a", "A"), IssueMiseAJour.Reussie, "1.0", "2.0"));
        vus = LigneLogiciel.ApresMiseAJour(vus, new(new("B.B", "B"), IssueMiseAJour.Echec, "1.0"));

        var lignes = LigneLogiciel.Construire(vus, Choix(), SansEpingle);
        Assert.Equal("2.0", lignes[0].VersionInstallee);
        Assert.Equal(MotifEcarte.DejaAJour, lignes[0].Motif);
        Assert.Null(lignes[1].Motif);
    }

    private static PlanMisesAJour Trois() =>
        PlanMisesAJour.Preparer([Vu("A.A"), Vu("B.B"), Vu("C.C")], null, Choix(), SansEpingle);

    [Fact]
    public void Un_echec_n_arrete_pas_la_liste()
    {
        var r = Trois().Executer(d => new(d, d.Identifiant == "A.A" ? IssueMiseAJour.Echec : IssueMiseAJour.Reussie), null, null, TestContext.Current.CancellationToken);
        Assert.Equal(new[] { IssueMiseAJour.Echec, IssueMiseAJour.Reussie, IssueMiseAJour.Reussie }, r.Select(x => x.Issue).ToArray());
    }

    [Fact]
    public void Un_delai_depasse_arrete_la_liste()
    {
        // L'installateur précédent tourne peut-être encore : ne pas en lancer un deuxième.
        var lances = 0;
        var r = Trois().Executer(d => { lances++; return new(d, IssueMiseAJour.DelaiDepasse); }, null, null, TestContext.Current.CancellationToken);
        Assert.Equal(1, lances);
        Assert.Equal(new[] { IssueMiseAJour.DelaiDepasse, IssueMiseAJour.NonLancee, IssueMiseAJour.NonLancee }, r.Select(x => x.Issue).ToArray());
    }

    [Fact]
    public void Une_annulation_ne_lance_pas_les_suivants()
    {
        using var arret = new CancellationTokenSource();
        var r = Trois().Executer(d => { arret.Cancel(); return new(d, IssueMiseAJour.Annulee); }, null, null, arret.Token);
        Assert.Equal(new[] { IssueMiseAJour.Annulee, IssueMiseAJour.NonLancee, IssueMiseAJour.NonLancee }, r.Select(x => x.Issue).ToArray());
    }

    [Fact]
    public void Les_phrases_disent_ce_qui_s_est_passe()
    {
        var d = new DemandeMiseAJour("A.A", "Logiciel");
        string P(ResultatMiseAJour r) => EnFrancais(() => PlanMisesAJour.Phrase(r));

        Assert.Equal("Logiciel : mis à jour, 1.0 → 2.0", P(new(d, IssueMiseAJour.Reussie, "1.0", "2.0")));
        Assert.Contains("la version est restée en 1.0", P(new(d, IssueMiseAJour.SansEffet, "1.0", "1.0")));
        Assert.Contains("redémarrage", P(new(d, IssueMiseAJour.SansEffet, "1.0", "1.0", RedemarrageDemande: true)));
        Assert.Contains("code 1603", P(new(d, IssueMiseAJour.Echec, "1.0", Statut: "InstallError", CodeInstallateur: 1603)));
        // Un mot de winget inconnu est cité, pas interprété.
        Assert.Contains("MotNouveau", P(new(d, IssueMiseAJour.Echec, "1.0", Statut: "MotNouveau")));
    }

    [Fact]
    public void Un_code_de_winget_est_explique_et_ecrit_une_seule_fois()
    {
        // Relevés du premier vrai poste, 31/12/2026.
        var d = new DemandeMiseAJour("A.A", "Logiciel");
        string P(ResultatMiseAJour r) => EnFrancais(() => PlanMisesAJour.PhraseSansNom(r));

        Assert.Equal("échec, winget n'a pas pu ouvrir l'archive téléchargée (0x8A15005C)",
            P(new(d, IssueMiseAJour.Echec, "1.0", Statut: "InstallError", Detail: "0x8A15005C", CodeErreur: unchecked((int)0x8A15005C))));
        Assert.Equal("échec, winget refuse cette mise à jour (0x80070057) : Paramètre incorrect.",
            P(new(d, IssueMiseAJour.Echec, "1.0", Statut: "InvalidOptions", CodeInstallateur: 0x80070057, Detail: "Paramètre incorrect.", CodeErreur: unchecked((int)0x80070057))));
        // Un code qu'on ne connaît pas garde le statut, et un code d'installateur différent reste visible.
        Assert.Equal("échec, l'installateur du logiciel a échoué, code 1603 (0x8A150FFF)",
            P(new(d, IssueMiseAJour.Echec, "1.0", Statut: "InstallError", CodeInstallateur: 1603, CodeErreur: unchecked((int)0x8A150FFF))));
    }

    [Fact]
    public void Une_epingle_illisible_n_est_pas_une_absence_d_epingle()
    {
        InterrogationEpingles R(EtatWinget e, LectureEpinglesWinget? l = null) => new(e, null, null, l);
        Assert.Empty(WingetCollector.Identifiants(R(EtatWinget.RienDeSignale))!);
        Assert.Empty(WingetCollector.Identifiants(R(EtatWinget.WingetAbsent))!);
        Assert.Null(WingetCollector.Identifiants(R(EtatWinget.Echec)));
        Assert.Null(WingetCollector.Identifiants(R(EtatWinget.DelaiDepasse)));

        var ligne = new EpingleWinget("GLPI Agent", "GLPI-Project.GLPI-Agent", "1.21", "winget", "Pinning");
        Assert.Equal("GLPI-Project.GLPI-Agent",
            WingetCollector.Identifiants(R(EtatWinget.Lu, new(EtatLectureWinget.Lu, [ligne], 0)))!.Single());
        Assert.Null(WingetCollector.Identifiants(R(EtatWinget.Lu, new(EtatLectureWinget.Lu, [ligne], 1))));
    }
}

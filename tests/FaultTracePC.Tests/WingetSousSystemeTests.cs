using FaultTracePC.Core;
using FaultTracePC.Core.Analysis;
using FaultTracePC.Core.Collectors;
using FaultTracePC.Core.Report;
using FaultTracePC.Winget;
using Xunit;

namespace FaultTracePC.Tests;

/// <summary>
/// Point 15, lot 1-b1 : sous le compte système, la liste vient de l'interface de winget
/// (<see cref="ListeurWinget"/>) et est mise dans la forme du rapport par
/// <see cref="WingetCollector.BilanSousSysteme"/>. Les logiciels ci-dessous reprennent des
/// cas de l'essai sous SYSTEM du 20/12/2026 (1-M3) : mise à jour réelle, version
/// « Unknown », logiciel sans catalogue ; noms et versions simplifiés.
/// </summary>
[Collection("Langue")]
public class WingetSousSystemeTests
{
    private static T EnLangue<T>(AppLanguage langue, Func<T> action)
    {
        var initial = Lang.Current;
        try { Lang.Apply(langue); return action(); }
        finally { Lang.Apply(initial); }
    }

    private static LogicielWinget Logiciel(string nom, string installee, string? disponible, bool maj,
                                           EtendueInstallation etendue = EtendueInstallation.Machine, string? catalogue = "winget") =>
        new(nom, "Editeur." + nom.Replace(" ", ""), installee, disponible, maj, etendue, catalogue);

    private static ListeWinget Reussie(params LogicielWinget[] logiciels) =>
        new(EtapeWinget.Terminee, null, null, logiciels, TimeSpan.FromSeconds(3));

    private static InterrogationWinget Machine(BilanWinget b) => b.Interrogations.Single(i => i.Etendue == EtendueWinget.Machine);
    private static InterrogationWinget Utilisateur(BilanWinget b) => b.Interrogations.Single(i => i.Etendue == EtendueWinget.Utilisateur);

    [Fact]
    public void Seules_les_mises_a_jour_etablies_du_poste_entrent_dans_la_liste()
    {
        var bilan = WingetCollector.BilanSousSysteme(Reussie(
            Logiciel("Outil A", "1.2.0", "1.3.0", true),
            Logiciel("Outil B", "4.0", "4.0", false),
            Logiciel("Lecteur C", "Unknown", "9.1", true),
            Logiciel("Outil D", "2.0", "2.1", true, EtendueInstallation.Utilisateur),
            Logiciel("Outil E", "5.0", "6.0", true, EtendueInstallation.Inconnue, catalogue: null)));

        var m = Machine(bilan);
        Assert.Equal(EtatWinget.Lu, m.Etat);
        Assert.Equal(0, m.CodeDeSortie);
        Assert.Equal(new[] { "Outil A", "Outil E" }, m.Lecture!.MisesAJour.Select(l => l.Nom));
        Assert.Equal(1, m.Lecture.VersionsIndeterminees);
        Assert.Equal(new[] { "Outil A", "Outil E" }, bilan.Logiciels.Select(l => l.Nom));

        var a = m.Lecture.MisesAJour[0];
        Assert.Equal(("Editeur.OutilA", "1.2.0", "1.3.0", "winget"), (a.Identifiant, a.VersionInstallee, a.VersionDisponible, a.Source));
        Assert.Equal("winget", m.Lecture.MisesAJour[1].Source);
    }

    [Fact]
    public void Ce_compte_et_les_epingles_restent_non_verifies_sous_systeme()
    {
        var bilan = WingetCollector.BilanSousSysteme(Reussie(Logiciel("Outil A", "1.2.0", "1.3.0", true)));

        Assert.Equal(EtatWinget.NonVerifieSousSysteme, Utilisateur(bilan).Etat);
        Assert.Equal(EtatWinget.NonVerifieSousSysteme, bilan.Epingles!.Etat);
    }

    [Fact]
    public void Sans_mise_a_jour_rien_n_est_signale_et_rien_n_est_dit_a_jour()
    {
        var bilan = WingetCollector.BilanSousSysteme(Reussie(Logiciel("Outil B", "4.0", "4.0", false)));

        Assert.Equal(EtatWinget.RienDeSignale, Machine(bilan).Etat);
        Assert.Null(Machine(bilan).Lecture!.VersionsIndeterminees);
        Assert.Empty(bilan.Logiciels);

        var f = EnLangue(AppLanguage.French, () => MisesAJourLogiciels.Conclusion(bilan));
        Assert.DoesNotContain("tout est à jour.", f.Details.Replace("ne veut PAS dire que tout est à jour", ""));
    }

    [Fact]
    public void Une_version_inconnue_seule_est_comptee_pas_listee()
    {
        var bilan = WingetCollector.BilanSousSysteme(Reussie(Logiciel("Lecteur C", "Unknown", "9.1", true)));

        Assert.Equal(EtatWinget.RienDeSignale, Machine(bilan).Etat);
        Assert.Equal(1, Machine(bilan).Lecture!.VersionsIndeterminees);
        Assert.NotNull(MisesAJourLogiciels.PhraseVersionsIndeterminees(Machine(bilan)));
    }

    [Fact]
    public void Un_echec_garde_l_etape_le_detail_et_le_code()
    {
        var bilan = WingetCollector.BilanSousSysteme(new ListeWinget(
            EtapeWinget.Connexion, "CatalogError", unchecked((int)0x8A15000F), Array.Empty<LogicielWinget>(), TimeSpan.Zero));

        var m = Machine(bilan);
        Assert.Equal(EtatWinget.Echec, m.Etat);
        Assert.Equal("0x8A15000F", m.CodeHexadecimal);
        Assert.Equal("Connect: CatalogError", m.Message);
        Assert.Null(m.Lecture);
        Assert.Empty(bilan.Logiciels);
    }

    [Fact]
    public void Un_detail_trop_long_est_coupe()
    {
        var bilan = WingetCollector.BilanSousSysteme(new ListeWinget(
            EtapeWinget.Creation, new string('x', 1000), null, Array.Empty<LogicielWinget>(), TimeSpan.Zero));

        var message = Machine(bilan).Message!;
        Assert.Equal(WingetCollector.LongueurMessageMax + 1, message.Length);
        Assert.EndsWith("…", message);
    }

    [Fact]
    public void La_raison_pour_ce_compte_est_le_texte_valide_en_francais_et_en_anglais()
    {
        var bilan = WingetCollector.BilanSousSysteme(Reussie(Logiciel("Outil A", "1.2.0", "1.3.0", true)));

        var fr = EnLangue(AppLanguage.French, () => MisesAJourLogiciels.Raison(Utilisateur(bilan)));
        var en = EnLangue(AppLanguage.English, () => MisesAJourLogiciels.Raison(Utilisateur(bilan)));

        Assert.Equal("non visible depuis le compte système : les logiciels installés pour un seul utilisateur ne se lisent que dans sa session", fr);
        Assert.Equal("not visible from the system account: programs installed for a single user can only be read in that user's session", en);
        var conclusion = EnLangue(AppLanguage.French, () => MisesAJourLogiciels.Conclusion(bilan));
        Assert.DoesNotContain("prévu dans une version suivante", conclusion.Details);
        Assert.Contains("Outil A", conclusion.Details);
    }

    private static string Section(BilanWinget bilan) => System.Net.WebUtility.HtmlDecode(EnLangue(AppLanguage.French, () =>
        HtmlReportGenerator.SectionMisesAJourWinget(new DiagnosticReport { System = new SystemSnapshot { MachineName = "POSTE-A" }, Winget = bilan })));

    private const string DebutLimites = "Sous le compte système, winget ne voit que les logiciels installés pour tout le poste, et pas tous";

    [Fact]
    public void La_section_dit_les_limites_sous_systeme_qu_il_y_ait_une_liste_ou_non()
    {
        // Lot 1-b3 : liste lue, rien de signalé, échec — la limite vaut dans les trois cas.
        Assert.Contains(DebutLimites, Section(WingetCollector.BilanSousSysteme(Reussie(Logiciel("Outil A", "1.2.0", "1.3.0", true)))));
        Assert.Contains(DebutLimites, Section(WingetCollector.BilanSousSysteme(Reussie())));
        Assert.Contains(DebutLimites, Section(WingetCollector.SousSystemeEchoue("Connect: CatalogError", null)));
    }

    [Fact]
    public void Sous_systeme_l_explication_ne_dit_pas_interroge_deux_fois()
    {
        var html = Section(WingetCollector.BilanSousSysteme(Reussie(Logiciel("Outil A", "1.2.0", "1.3.0", true))));

        Assert.Contains("interrogé depuis le compte système pour les logiciels installés pour tout le poste", html);
        Assert.DoesNotContain("interrogé deux fois", html);
    }

    [Fact]
    public void La_section_ne_dit_pas_ces_limites_hors_systeme_ni_pour_un_ancien_bilan()
    {
        var session = WingetCollector.Bilan(new[]
        {
            WingetCollector.Interpreter(EtendueWinget.Machine, 0, LecteurWingetTests.SortieMachine),
            WingetCollector.Interpreter(EtendueWinget.Utilisateur, 0, LecteurWingetTests.SortieUtilisateur),
        });
        var ancien = WingetCollector.Bilan(new[]
        {
            new InterrogationWinget(EtendueWinget.Machine, EtatWinget.NonVerifieSousSysteme, null, null, null),
            new InterrogationWinget(EtendueWinget.Utilisateur, EtatWinget.NonVerifieSousSysteme, null, null, null),
        });

        Assert.False(MisesAJourLogiciels.LuSousSysteme(session));
        Assert.False(MisesAJourLogiciels.LuSousSysteme(ancien));
        Assert.DoesNotContain(DebutLimites, Section(session));
        Assert.DoesNotContain(DebutLimites, Section(ancien));
        // Hors SYSTEM, l'explication d'avant reste.
        Assert.Contains("interrogé deux fois", Section(session));
    }

    [Fact]
    public void Les_limites_sous_systeme_existent_en_anglais()
    {
        var en = EnLangue(AppLanguage.English, () => MisesAJourLogiciels.PhraseLimitesSousSysteme);
        Assert.StartsWith("Under the system account, winget only sees programs installed for the whole computer", en);
    }

    [Fact]
    public void Un_ancien_bilan_tout_poste_non_verifie_garde_l_ancienne_phrase()
    {
        var i = new InterrogationWinget(EtendueWinget.Machine, EtatWinget.NonVerifieSousSysteme, null, null, null);

        var fr = EnLangue(AppLanguage.French, () => MisesAJourLogiciels.Raison(i));

        Assert.Contains("prévu dans une version suivante", fr);
    }
}

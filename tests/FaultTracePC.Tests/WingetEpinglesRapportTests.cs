using FaultTracePC.Core;
using FaultTracePC.Core.Analysis;
using FaultTracePC.Core.Collectors;
using FaultTracePC.Core.Report;
using Xunit;

namespace FaultTracePC.Tests;

/// <summary>
/// Point 137, lot B2 : le rapport dit quels logiciels sont épinglés, et combien winget n'en
/// liste pas faute de version connue. Bilan construit sur les captures RÉELLES du 20/12/2026
/// (« tout le poste » et « winget pin list ») et celle du 26/10/2026 (« ce compte »).
/// </summary>
[Collection("Langue")]
public class WingetEpinglesRapportTests
{
    private static BilanWinget Bilan(InterrogationEpingles? epingles) =>
        WingetCollector.Bilan(new[]
        {
            WingetCollector.Interpreter(EtendueWinget.Machine, 0, WingetEpinglesTests.SortieMachine20Decembre),
            WingetCollector.Interpreter(EtendueWinget.Utilisateur, 0, LecteurWingetTests.SortieUtilisateur),
        }) with { Epingles = epingles };

    private static InterrogationEpingles EpinglesReelles() =>
        WingetCollector.InterpreterEpingles(0, LecteurEpinglesWingetTests.CaptureReelle);

    private static T EnFrancais<T>(Func<T> action)
    {
        var initial = Lang.Current;
        try { Lang.Apply(AppLanguage.French); return action(); }
        finally { Lang.Apply(initial); }
    }

    private static string Section(BilanWinget bilan) => System.Net.WebUtility.HtmlDecode(EnFrancais(() =>
        HtmlReportGenerator.SectionMisesAJourWinget(new DiagnosticReport { System = new SystemSnapshot { MachineName = "POSTE-A" }, Winget = bilan })));

    [Fact]
    public void La_conclusion_nomme_les_epingles_et_les_versions_inconnues()
    {
        var f = EnFrancais(() => MisesAJourLogiciels.Conclusion(Bilan(EpinglesReelles())));

        Assert.Equal(Confidence.High, f.Confidence); // rien d'incomplet : ce sont des précisions
        Assert.DoesNotContain("INCOMPLÈTE", f.Details);
        Assert.Contains("Épinglé(s) dans winget, donc absent(s) de cette liste même s'ils sont en retard : GLPI Agent 1.22 (1.22), Veyon (4.11.7.0).", f.Details);
        Assert.Contains("2 logiciel(s) pour tout le poste dont winget ne peut pas déterminer la version installée : il ne les liste pas, même s'ils sont en retard.", f.Details);
    }

    [Fact]
    public void La_section_montre_les_epingles_et_les_versions_inconnues()
    {
        var html = Section(Bilan(EpinglesReelles()));

        Assert.Contains("Logiciels épinglés : winget ne les met pas à jour", html);
        Assert.Contains("<td class=\"small\">GLPI-Project.GLPI-Agent</td>", html);
        Assert.Contains("<td class=\"small\">Pinning</td>", html);
        Assert.Contains("FaultTracePC ne la retire pas", html);
        Assert.Contains("11 mise(s) à jour lue(s) — 2 logiciel(s) pour tout le poste dont winget ne peut pas déterminer la version installée", html);
    }

    [Fact]
    public void Sans_liste_des_epingles_demandee_rien_n_est_ajoute()
    {
        var f = EnFrancais(() => MisesAJourLogiciels.Conclusion(Bilan(null)));
        var html = Section(Bilan(null));

        Assert.DoesNotContain("pinglé", f.Details);
        Assert.DoesNotContain("pinglé", html);
    }

    [Fact]
    public void Une_liste_non_lue_est_dite_avec_sa_raison()
    {
        var echec = WingetCollector.InterpreterEpingles(-1978335157, LecteurWingetTests.SortieHorsLigne);
        var html = Section(Bilan(echec));
        var f = EnFrancais(() => MisesAJourLogiciels.Conclusion(Bilan(echec)));

        Assert.Contains("Logiciels épinglés : winget a échoué (code 0x8A15004B)", html);
        Assert.DoesNotContain("Épinglé(s) dans winget", f.Details);
    }

    [Fact]
    public void Une_reponse_sans_tableau_est_citee_jamais_traduite_en_aucune_epingle()
    {
        // Construit : la phrase réelle quand aucune épingle n'existe n'est pas mesurée.
        var html = Section(Bilan(WingetCollector.InterpreterEpingles(0, "Aucune épingle n'est configurée.\r\n")));

        Assert.Contains("Logiciels épinglés : winget n'en signale aucun (« Aucune épingle n'est configurée. »).", html);
    }

    [Fact]
    public void Sous_le_compte_systeme_la_section_le_dit()
    {
        var html = Section(Bilan(new InterrogationEpingles(EtatWinget.NonVerifieSousSysteme, null, null, null)));

        Assert.Contains("Logiciels épinglés : non vérifié sous le compte système.", html);
    }
}

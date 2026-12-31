using FaultTracePC.Core;
using FaultTracePC.Winget;
using Xunit;

namespace FaultTracePC.Tests;

/// <summary>1.15.1 — se souvenir de ce qui a bloqué, sans jamais en faire une exclusion.</summary>
public class EchecsMisesAJourTests
{
    private static readonly DateTime Jour = new(2026, 12, 31);
    private static readonly ChoixLogiciels AucunChoix = new() { Format = ChoixLogiciels.FormatActuel };

    private static LogicielWinget Vu(string id, string disponible = "2.0") =>
        new("Nom de " + id, id, "1.0", disponible, true, EtendueInstallation.Machine, "winget");

    private static ResultatMiseAJour R(string id, IssueMiseAJour issue, string? statut = null, uint code = 0, bool redemarrage = false) =>
        new(new(id, id, VersionProposee: "2.0"), issue, "1.0", RedemarrageDemande: redemarrage, Statut: statut, CodeErreur: unchecked((int)code));

    [Fact]
    public void Tout_passe_le_tour_de_ce_qui_a_bloque_mais_un_nom_l_essaie_encore()
    {
        var echecs = EchecsMisesAJour.Apres([], R("A.A", IssueMiseAJour.DelaiDepasse), Jour);
        LogicielWinget[] vus = [Vu("a.a"), Vu("B.B")];

        var tout = PlanMisesAJour.Preparer(vus, null, AucunChoix, [], echecs);
        Assert.Equal("B.B", tout.AFaire.Single().Identifiant);
        Assert.Equal(MotifEcarte.DejaEchoue, tout.Ecartes.Single().Motif);
        Assert.Equal(2, PlanMisesAJour.Preparer(vus, ["a.a", "B.B"], AucunChoix, [], echecs).AFaire.Count);

        // Dans la fenêtre : cochable, avec sa raison.
        var ligne = LigneLogiciel.Construire(vus, AucunChoix, [], null, echecs).First(l => l.Identifiant == "a.a");
        Assert.Null(ligne.Motif);
        Assert.NotNull(ligne.Echec);
    }

    [Fact]
    public void Une_nouvelle_version_ou_une_reussite_efface_le_souvenir()
    {
        var echecs = EchecsMisesAJour.Apres([], R("A.A", IssueMiseAJour.Echec, "InstallError"), Jour);
        Assert.NotNull(EchecsMisesAJour.Pour(echecs, Vu("A.A")));
        Assert.Null(EchecsMisesAJour.Pour(echecs, Vu("A.A", "2.1")));
        Assert.Empty(EchecsMisesAJour.Apres(echecs, R("a.a", IssueMiseAJour.Reussie), Jour));
        // Pas lancé : on n'a rien appris, le souvenir reste.
        Assert.Single(EchecsMisesAJour.Apres(echecs, R("A.A", IssueMiseAJour.NonLancee), Jour));
    }

    [Fact]
    public void Ce_qui_peut_mieux_se_passer_la_fois_suivante_n_est_pas_retenu()
    {
        ResultatMiseAJour[] passagers =
        [
            R("A.A", IssueMiseAJour.Echec, "DownloadError"),
            R("A.A", IssueMiseAJour.Echec), // winget n'a pas démarré
            R("A.A", IssueMiseAJour.Echec, "InstallError", 0x8A150101),
            R("A.A", IssueMiseAJour.Echec, "InstallError", 0x8A15010A),
            R("A.A", IssueMiseAJour.SansEffet, "Ok", redemarrage: true),
            R("A.A", IssueMiseAJour.Annulee),
            R("A.A", IssueMiseAJour.NonLancee),
        ];
        Assert.All(passagers, r => Assert.Empty(EchecsMisesAJour.Apres([], r, Jour)));

        ResultatMiseAJour[] durables =
        [
            R("A.A", IssueMiseAJour.DelaiDepasse),
            R("A.A", IssueMiseAJour.SansEffet, "Ok"),
            R("A.A", IssueMiseAJour.Echec, "InstallError", 0x8A15005C),
            R("A.A", IssueMiseAJour.Echec, "InvalidOptions", 0x80070057),
        ];
        Assert.All(durables, r => Assert.Single(EchecsMisesAJour.Apres([], r, Jour)));
    }

    [Fact]
    public void Un_fichier_illisible_se_lit_comme_vide()
    {
        var chemin = Path.GetTempFileName();
        try
        {
            foreach (var contenu in new[] { "", "{", "null", "[null]", "[{}]", "{\"a\":1}" })
            {
                File.WriteAllText(chemin, contenu);
                Assert.Empty(EchecsMisesAJour.Lire(chemin));
            }
            File.WriteAllText(chemin, "[{\"Identifiant\":\"A.A\",\"Version\":\"2.0\",\"Issue\":\"DelaiDepasse\",\"Date\":\"2026-12-31T00:00:00\"}]");
            Assert.Equal(new EchecRetenu("A.A", "2.0", IssueMiseAJour.DelaiDepasse, Jour), EchecsMisesAJour.Lire(chemin).Single());
        }
        finally { File.Delete(chemin); }
    }

    [Fact]
    public void Un_poste_en_1_15_0_ne_dit_rien_des_echecs_et_cela_se_lit()
    {
        var m = MessageDistant.Lire("{\"Type\":\"Liste\",\"Logiciels\":[],\"Choix\":{\"Format\":1,\"Logiciels\":[]}}")!;
        Assert.Null(m.Echecs);
        var neuf = new MessageDistant(TypeDeMessage.Liste) { Echecs = [new("A.A", "2.0", IssueMiseAJour.Echec, Jour)] };
        Assert.Equal(neuf.Echecs[0], MessageDistant.Lire(neuf.EnLigne())!.Echecs!.Single());
    }
}

using FaultTracePC.Cli;
using FaultTracePC.Core;
using FaultTracePC.Winget;
using Xunit;

namespace FaultTracePC.Tests;

/// <summary>POINT 15, ÉTAPE 2-a — la ligne de commande n'installe rien par malentendu.</summary>
public class CommandeLogicielsTests
{
    [Fact]
    public void Sans_ces_options_la_commande_ne_s_en_mele_pas()
    {
        Assert.Null(CommandeLogiciels.Analyser(["--days", "7"]));
        Assert.Null(CommandeLogiciels.Analyser([]));
    }

    [Fact]
    public void Ce_qui_est_ambigu_est_refuse()
    {
        string[][] refusees =
        [
            ["--update-software"],
            ["--update-software", "--accept-package-agreements"],
            ["--update-software", ",", "--accept-package-agreements"],
            ["--update-software", "all"],                                       // conditions pas acceptées
            ["--update-software", "A.A", "B.B", "--accept-package-agreements"], // une espace au lieu d'une virgule
            ["--update-software", "all", "--accept-package-agreements", "--quiet"],
            ["--list-software-updates", "--update-software", "all"],
            ["--list-software-updates", "--accept-package-agreements"],
        ];
        foreach (var a in refusees)
        {
            var d = CommandeLogiciels.Analyser(a);
            Assert.NotNull(d);
            Assert.NotNull(d!.Erreur);
        }
    }

    [Fact]
    public void Tout_et_une_liste_sont_compris()
    {
        var tout = CommandeLogiciels.Analyser(["--update-software", "ALL", "--accept-package-agreements", "--lang", "en"])!;
        Assert.Null(tout.Erreur);
        Assert.Null(tout.Identifiants);

        var liste = CommandeLogiciels.Analyser(["--accept-package-agreements", "--update-software", "A.A, B.B"])!;
        Assert.Equal(new[] { "A.A", "B.B" }, liste.Identifiants!.ToArray());

        Assert.True(CommandeLogiciels.Analyser(["--list-software-updates"])!.Liste);
    }

    [Fact]
    public void Le_code_de_sortie_ne_cache_pas_un_logiciel_oublie()
    {
        var d = new DemandeMiseAJour("A.A", "A");
        var exclu = new PlanMisesAJour([], [new("X.X", "X", MotifEcarte.ExcluParChoix)]);
        var rien = new PlanMisesAJour([d], []);
        CommandeLogiciels.Demande tout = new(false, null, null), nomme = new(false, ["X.X"], null);

        Assert.Equal(0, CommandeLogiciels.CodeDeSortie(tout, exclu, []));
        Assert.Equal(1, CommandeLogiciels.CodeDeSortie(nomme, exclu, []));
        Assert.Equal(0, CommandeLogiciels.CodeDeSortie(tout, rien, [new(d, IssueMiseAJour.Reussie)]));
        Assert.Equal(1, CommandeLogiciels.CodeDeSortie(tout, rien, [new(d, IssueMiseAJour.SansEffet)]));
        Assert.Equal(0, CommandeLogiciels.CodeDeSortie(tout, rien, [new(d, IssueMiseAJour.SansEffet, RedemarrageDemande: true)]));
        Assert.Equal(1, CommandeLogiciels.CodeDeSortie(tout, rien, [new(d, IssueMiseAJour.NonLancee)]));
    }
}

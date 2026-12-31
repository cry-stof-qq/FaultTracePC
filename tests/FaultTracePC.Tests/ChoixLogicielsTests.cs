using FaultTracePC.Core;
using Xunit;

namespace FaultTracePC.Tests;

/// <summary>POINT 15, ÉTAPE 2-a — le fichier des choix. Illisible n'est jamais pris pour vide.</summary>
public class ChoixLogicielsTests
{
    private static void AvecFichier(string? contenu, Action<string> essai)
    {
        var chemin = Path.Combine(Path.GetTempPath(), "ftpc-choix-" + Guid.NewGuid().ToString("N") + ".json");
        try
        {
            if (contenu is not null) File.WriteAllText(chemin, contenu);
            essai(chemin);
        }
        finally { File.Delete(chemin); }
    }

    [Fact]
    public void Sans_fichier_il_n_y_a_aucun_choix_et_aucune_erreur() => AvecFichier(null, chemin =>
    {
        var l = ChoixLogiciels.Lire(chemin);
        Assert.Null(l.Erreur);
        Assert.Empty(l.Choix!.Logiciels);
    });

    [Fact]
    public void Un_fichier_abime_ou_etranger_est_une_erreur()
    {
        foreach (var contenu in new[] { "", "{", "null", "{}", "[]", "{\"Format\":99,\"Logiciels\":[]}", "{\"Format\":1,\"Logiciels\":null}",
                                        "{\"Format\":1,\"Logiciels\":[null]}", "{\"Format\":1,\"Logiciels\":[{\"JamaisMettreAJour\":true}]}" })
            AvecFichier(contenu, chemin =>
            {
                var l = ChoixLogiciels.Lire(chemin);
                Assert.Null(l.Choix);
                Assert.NotNull(l.Erreur);
            });
    }

    [Fact]
    public void Ce_qui_est_enregistre_est_relu() => AvecFichier(null, chemin =>
    {
        var c = new ChoixLogiciels();
        c.Definir(new ChoixLogiciel { Identifiant = "B.B", Nom = "Éditeur B", JamaisMettreAJour = true });
        c.Definir(new ChoixLogiciel { Identifiant = "A.A", Parametres = "/S \"C:\\Mon dossier\"", RemplacerParametres = true });
        c.Definir(new ChoixLogiciel { Identifiant = "C.C" }); // ne dit rien : pas gardée
        Assert.Null(c.Enregistrer(chemin));

        var lu = ChoixLogiciels.Lire(chemin).Choix!;
        Assert.Equal(2, lu.Logiciels.Count);
        Assert.True(lu.Pour("b.b")!.JamaisMettreAJour);
        Assert.Equal("/S \"C:\\Mon dossier\"", lu.Pour("A.A")!.Parametres);
        Assert.True(lu.Pour("A.A")!.RemplacerParametres);
        Assert.Contains("Éditeur B", File.ReadAllText(chemin)); // lisible à l'œil nu
    });

    [Fact]
    public void Definir_remplace_et_enleve()
    {
        var c = new ChoixLogiciels();
        c.Definir(new ChoixLogiciel { Identifiant = "A.A", JamaisMettreAJour = true });
        c.Definir(new ChoixLogiciel { Identifiant = "a.a", Parametres = "/X" });
        Assert.Single(c.Logiciels);
        Assert.False(c.Pour("A.A")!.JamaisMettreAJour);
        c.Definir(new ChoixLogiciel { Identifiant = "A.A" });
        Assert.Empty(c.Logiciels);
    }
}

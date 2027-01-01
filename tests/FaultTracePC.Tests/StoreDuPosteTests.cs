using FaultTracePC.Core;
using Xunit;

namespace FaultTracePC.Tests;

/// <summary>1.15.2 — le Microsoft Store d'un poste, demandé depuis la console.</summary>
public class StoreDuPosteTests
{
    [Fact]
    public void Seule_une_version_plus_haute_compte_et_une_application_ne_compte_qu_une_fois()
    {
        var c = StoreDuPoste.Comparer(
            [("Calc", "11.0.9.0"), ("Calc", "11.0.9.0"), ("Singleton", "6000.519.329.0"), ("Fixe", "1.0.0.0"), ("Retiree", "3.0")],
            [("Calc", "11.0.9.0"), ("calc", "11.0.10.0"), ("Singleton", "8002.7.2.0"), ("Fixe", "1.0.0.0"), ("Nouvelle", "1.0")]);
        // 10 après 9 : des versions, pas du texte. L'ancienne reste à côté de la nouvelle.
        Assert.Equal(new[] { new MajDuStore("Calc", "11.0.9.0", "11.0.10.0"), new MajDuStore("Singleton", "6000.519.329.0", "8002.7.2.0") }, c);
    }

    [Fact]
    public void La_reponse_du_poste_se_lit_et_une_reponse_coupee_ne_conclut_pas()
    {
        var acceptees = 0;
        string[] debut = ["AVANT|A|1.0", "ACCEPTE|", "APRES|A|2.0"];
        Assert.Null(StoreDuPoste.Lire(debut, () => acceptees++));
        Assert.Equal("2.0", StoreDuPoste.Lire([.. debut, "FIN|"], () => acceptees++)!.Changements!.Single().Apres);
        Assert.Equal(2, acceptees);

        var refus = StoreDuPoste.Lire(["AVANT|A|1.0", "ERREUR|Accès refusé | 5"], () => acceptees++)!;
        Assert.Null(refus.Changements);
        Assert.Equal("Accès refusé | 5", refus.Erreur);
        Assert.Equal(2, acceptees);
    }

    /// <summary>Un poste en 1.15.1 ignorerait le mot « Store » et répondrait par une liste : il doit refuser.</summary>
    [Fact]
    public void La_demande_a_son_propre_format()
    {
        var texte = MessageDistant.EcrireDemande(DemandeDistante.PourLeStore());
        Assert.True(MessageDistant.LireDemande(texte)!.Store);
        Assert.NotEqual(DemandeDistante.FormatActuel, MessageDistant.LireDemande(texte)!.Format);
        Assert.Null(MessageDistant.LireDemande(texte.Replace("\"Format\":2,\"Choix\"", "\"Format\":1,\"Choix\"")));
    }

    [Fact]
    public void La_console_rend_ce_que_le_poste_a_vu_ou_sa_raison()
    {
        var accepte = false;
        var journal = new List<string>();
        var bon = new LogicielsDUnPosteDistant("PC", (d, _, recu) =>
        {
            Assert.True(d.Store);
            recu(new(TypeDeMessage.StoreAccepte));
            recu(MessageDistant.Lire(new MessageDistant(TypeDeMessage.Store) { Changements = [new("A", "1.0", "2.0")] }.EnLigne())!);
        }, journal.Add).MettreAJourLeStore(() => accepte = true);
        Assert.True(accepte);
        Assert.Contains("A 1.0 → 2.0", StoreDuPoste.Phrase(bon.Changements!));
        Assert.StartsWith("[PC] Microsoft Store", journal.Single());

        foreach (var code in new[] { "store", "demande", "occupe" })
            Assert.Contains("PC", new LogicielsDUnPosteDistant("PC", (_, _, recu) => recu(new(TypeDeMessage.Erreur) { Code = code, Detail = "x" }), journal.Add).MettreAJourLeStore(() => { }).Erreur);
        Assert.NotNull(new LogicielsDUnPosteDistant("PC", (_, _, _) => { }, journal.Add).MettreAJourLeStore(() => { }).Erreur); // coupé
        Assert.Single(journal); // un refus ou une réponse coupée ne change rien au poste
    }

    [Fact]
    public void Une_longue_liste_est_raccourcie_a_l_ecran_mais_comptee_en_entier()
    {
        var phrase = StoreDuPoste.Phrase(Enumerable.Range(1, 12).Select(i => new MajDuStore($"App{i}", "1.0", "2.0")).ToList(), montrees: 8);
        Assert.StartsWith("12 ", phrase);
        Assert.DoesNotContain("App9", phrase);
        Assert.Contains("…", phrase);
    }
}

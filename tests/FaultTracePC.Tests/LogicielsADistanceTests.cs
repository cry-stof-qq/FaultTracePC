using System.Text;
using FaultTracePC.Core;
using FaultTracePC.Winget;
using Xunit;

namespace FaultTracePC.Tests;

/// <summary>POINT 15, ÉTAPE 2-c — ce que la console et le poste s'échangent.</summary>
public class LogicielsADistanceTests
{
    private static ChoixLogiciels Choix(params ChoixLogiciel[] lignes)
    {
        var c = new ChoixLogiciels { Format = ChoixLogiciels.FormatActuel };
        foreach (var l in lignes) c.Definir(l);
        return c;
    }

    [Fact]
    public void Une_exclusion_d_un_cote_ou_de_l_autre_suffit()
    {
        var r = ChoixLogiciels.Reunir(
            Choix(new() { Identifiant = "Console.X", JamaisMettreAJour = true }, new() { Identifiant = "Deux.X", Parametres = "/A" }),
            Choix(new() { Identifiant = "Poste.X", JamaisMettreAJour = true }, new() { Identifiant = "deux.x", JamaisMettreAJour = true }));
        foreach (var id in new[] { "Console.X", "Poste.X", "Deux.X" }) Assert.True(r.Pour(id)!.JamaisMettreAJour);
        Assert.Equal(3, r.Logiciels.Count);
    }

    [Fact]
    public void Les_parametres_de_la_console_l_emportent_avec_leur_mode()
    {
        var r = ChoixLogiciels.Reunir(
            Choix(new() { Identifiant = "A.A", Parametres = "/CONSOLE" }, new() { Identifiant = "B.B", JamaisMettreAJour = true }),
            Choix(new() { Identifiant = "A.A", Parametres = "/POSTE", RemplacerParametres = true }, new() { Identifiant = "B.B", Parametres = "/POSTE", RemplacerParametres = true }));
        Assert.Equal("/CONSOLE", r.Pour("A.A")!.Parametres);
        Assert.False(r.Pour("A.A")!.RemplacerParametres);
        Assert.Equal("/POSTE", r.Pour("B.B")!.Parametres);
        Assert.True(r.Pour("B.B")!.RemplacerParametres);
    }

    [Fact]
    public void Une_demande_fait_l_aller_retour()
    {
        var texte = MessageDistant.EcrireDemande(new(DemandeDistante.FormatActuel, ["A.A"], Choix(new ChoixLogiciel { Identifiant = "É.É", Parametres = "/S \"x\"" })));
        var d = MessageDistant.LireDemande(texte)!;
        Assert.Equal("A.A", d.Identifiants!.Single());
        Assert.Equal("/S \"x\"", d.Choix.Pour("É.É")!.Parametres);

        // Lister et mettre à jour ne doivent jamais se confondre.
        Assert.Null(MessageDistant.LireDemande(MessageDistant.EcrireDemande(new(DemandeDistante.FormatActuel, null, Choix())))!.Identifiants);
    }

    [Fact]
    public void Une_demande_abimee_ou_d_un_autre_format_est_refusee()
    {
        foreach (var texte in new[] { "", "{", "null", "{}", "{\"Format\":1}", "{\"Format\":2,\"Choix\":{\"Format\":1,\"Logiciels\":[]}}",
                                      "{\"Format\":1,\"Choix\":{\"Format\":1,\"Logiciels\":null}}", "{\"Format\":1,\"Choix\":{\"Format\":1,\"Logiciels\":[{}]}}" })
            Assert.Null(MessageDistant.LireDemande(texte));
    }

    [Fact]
    public void Chaque_message_tient_sur_une_ligne_et_se_relit()
    {
        var r = new ResultatMiseAJour(new("A.A", "Éditeur A"), IssueMiseAJour.Echec, "1.0", Statut: "InstallError", CodeInstallateur: 1603, Detail: "deux\nlignes");
        var ligne = new MessageDistant(TypeDeMessage.Resultat) { Resultat = r }.EnLigne();
        Assert.DoesNotContain("\n", ligne);
        Assert.Contains("\"Echec\"", ligne); // des mots, pas des numéros : une valeur ajoutée ne décale rien
        Assert.Equal(r, MessageDistant.Lire(ligne)!.Resultat);

        var liste = new MessageDistant(TypeDeMessage.Liste)
        {
            Logiciels = [new("A", "A.A", "1.0", "2.0", true, EtendueInstallation.Machine, "winget")], Choix = Choix(), SessionOuverte = true,
        };
        var lue = MessageDistant.Lire(liste.EnLigne())!;
        Assert.Equal(liste.Logiciels[0], lue.Logiciels!.Single());
        Assert.Equal(true, lue.SessionOuverte);
        Assert.Null(MessageDistant.Lire("{\"Type\":\"Res"));
    }

    [Fact]
    public void L_erreur_ecrite_par_le_script_se_lit()
    {
        var m = MessageDistant.Lire("{\"Type\":\"Erreur\",\"Code\":\"connexion\",\"Detail\":\"refus\\u0026\"}")!;
        Assert.Equal(TypeDeMessage.Erreur, m.Type);
        Assert.Equal("connexion", m.Code);
        Assert.Equal("refus&", m.Detail);
    }

    [Fact]
    public void Le_script_est_embarque_avec_sa_marque_et_les_codes_que_la_console_attend()
    {
        var octets = ScriptLogicielsADistance.Octets();
        Assert.Equal(new byte[] { 0xEF, 0xBB, 0xBF }, octets.Take(3).ToArray()); // sinon PowerShell 5.1 abîme les accents
        var texte = Encoding.UTF8.GetString(octets);
        foreach (var code in new[] { "connexion", "absent", "muet", "perdu", "script" }) Assert.Contains($"'{code}'", texte);
        Assert.Contains("--software-request", texte);
    }

    [Fact]
    public void Une_seule_mise_a_jour_a_la_fois()
    {
        var dossier = Directory.CreateTempSubdirectory("ftpc-verrou").FullName;
        try
        {
            using (var premier = VerrouMisesAJour.Prendre(dossier))
            {
                Assert.NotNull(premier);
                Assert.Null(VerrouMisesAJour.Prendre(dossier));
            }
            using var ensuite = VerrouMisesAJour.Prendre(dossier);
            Assert.NotNull(ensuite);
        }
        finally { Directory.Delete(dossier, recursive: true); }
    }
}

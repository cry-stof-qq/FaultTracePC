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
        foreach (var code in new[] { "connexion", "adresse", "absent", "muet", "perdu", "script" }) Assert.Contains($"'{code}'", texte);
        Assert.Contains("--software-request", texte);
    }

    // ------------------------------------------------------------------ vu de la console

    private static LogicielWinget Vu(string id) => new("Nom de " + id, id, "1.0", "2.0", true, EtendueInstallation.Machine, "winget");
    private static readonly SuiviMisesAJour Muet = new(_ => { }, (_, _) => { }, _ => { });
    private static PlanMisesAJour Plan() => PlanMisesAJour.Preparer([Vu("A.A"), Vu("B.B")], null, Choix(), []);

    [Fact]
    public void La_liste_du_poste_arrive_avec_ses_exclusions_et_la_session()
    {
        var cible = new LogicielsDUnPosteDistant("PC", (d, _, recu) =>
        {
            Assert.Null(d.Identifiants); // lister n'est jamais une demande de mise à jour
            recu(new(TypeDeMessage.Liste) { Logiciels = [Vu("A.A")], Choix = Choix(new ChoixLogiciel { Identifiant = "A.A", JamaisMettreAJour = true }), SessionOuverte = true });
            recu(new(TypeDeMessage.Fin));
        }, _ => Assert.Fail("lister n'est pas un changement : rien au journal"));
        var r = cible.Lister();
        Assert.Null(r.Erreur);
        Assert.Equal(true, r.SessionOuverte);

        var ligne = LigneLogiciel.Construire(r.Vus!, Choix(), r.Epingles!, r.DuPoste).Single();
        Assert.Equal(MotifEcarte.ExcluParChoix, ligne.Motif);
        Assert.True(ligne.ExcluParLePoste);
        // Exclu aussi dans la console : c'est là qu'on peut le changer, on ne renvoie pas vers le poste.
        Assert.False(LigneLogiciel.Construire(r.Vus!, r.DuPoste!, r.Epingles!, r.DuPoste).Single().ExcluParLePoste);
    }

    [Fact]
    public void Une_reponse_coupee_n_est_jamais_une_reussite()
    {
        var journal = new List<string>();
        var cible = new LogicielsDUnPosteDistant("PC", (d, _, recu) =>
            recu(new(TypeDeMessage.Resultat) { Resultat = new(new(d.Identifiants![0], "A"), IssueMiseAJour.Reussie, "1.0", "2.0") }), journal.Add);
        var b = cible.Executer(Plan(), Choix(), Muet, TestContext.Current.CancellationToken);
        Assert.Single(b.Resultats);
        Assert.NotNull(b.Erreur);
        Assert.StartsWith("[PC] A", journal.Single()); // la console garde la trace, avec le nom du poste

        var muette = new LogicielsDUnPosteDistant("PC", (_, _, _) => { }, _ => { });
        Assert.NotNull(muette.Lister().Erreur);
        Assert.Null(muette.Lister().Vus);
        Assert.NotNull(muette.Executer(Plan(), Choix(), Muet, TestContext.Current.CancellationToken).Erreur);
    }

    [Fact]
    public void Un_logiciel_ecarte_par_le_poste_compte_comme_une_reponse()
    {
        var cible = new LogicielsDUnPosteDistant("PC", (d, _, recu) =>
        {
            recu(new(TypeDeMessage.Ecarte) { Ecarte = new("A.A", "A", MotifEcarte.ExcluParChoix) });
            recu(new(TypeDeMessage.Resultat) { Resultat = new(new("B.B", "B"), IssueMiseAJour.Reussie, "1.0", "2.0") });
        }, _ => { });
        var b = cible.Executer(Plan(), Choix(), Muet, TestContext.Current.CancellationToken);
        Assert.Null(b.Erreur);
        Assert.Equal("A.A", b.Ecartes.Single().Identifiant);
    }

    [Fact]
    public void Chaque_code_a_sa_phrase_et_nomme_le_poste()
    {
        var phrases = new[] { "connexion", "adresse", "absent", "muet", "perdu", "occupe", "choix", "winget", "demande", "script" }
            .Select(c => LogicielsDUnPosteDistant.Phrase(c, "x", "PC-1")).ToList();
        Assert.Equal(phrases.Count, phrases.Distinct().Count());
        Assert.All(phrases, p => Assert.StartsWith("PC-1", p));
    }

    /// <summary>1.15.2 : la console se répondait à elle-même, et l'information était au bout d'une page de texte.</summary>
    [Fact]
    public void Un_nom_qui_mene_a_ce_pc_donne_les_adresses_sans_le_texte_de_windows()
    {
        var phrase = LogicielsDUnPosteDistant.Phrase("adresse", "192.0.2.1, 192.168.56.1", "PC-1");
        Assert.Contains("(192.0.2.1, 192.168.56.1)", phrase);
        Assert.Contains("VPN", phrase);
        Assert.DoesNotContain("Message", phrase);
    }

    [Fact]
    public void Seul_un_nom_de_machine_part_dans_la_ligne_de_commande()
    {
        foreach (var bon in new[] { "PC-01", "salle12.exemple.fr", "a_b" }) Assert.True(TransportParScript.NomValable(bon));
        foreach (var mauvais in new[] { "", "-Sortie", "a b", "a;b", "a\"b", "a$b", "é" }) Assert.False(TransportParScript.NomValable(mauvais));
    }

    [Fact]
    public void Une_ligne_en_cours_d_ecriture_attend_le_tour_suivant()
    {
        var chemin = Path.GetTempFileName();
        try
        {
            var lecteur = new LecteurDeLignes(chemin);
            Assert.Empty(lecteur.Nouvelles());
            File.AppendAllText(chemin, "un\ndeu");
            Assert.Equal(new[] { "un" }, lecteur.Nouvelles().ToArray());
            Assert.Empty(lecteur.Nouvelles());
            File.AppendAllText(chemin, "x é\n");
            Assert.Equal(new[] { "deux é" }, lecteur.Nouvelles().ToArray());
        }
        finally { File.Delete(chemin); }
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

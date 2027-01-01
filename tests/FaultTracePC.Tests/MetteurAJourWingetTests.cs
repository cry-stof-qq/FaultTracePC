using FaultTracePC.Winget;
using Xunit;

namespace FaultTracePC.Tests;

public class MetteurAJourWingetTests
{
    /// <summary>1.15.1 : le téléchargement garde son temps, l'installateur a le sien.</summary>
    [Fact]
    public void Un_installateur_bloque_est_abandonne_sans_presser_un_telechargement()
    {
        Assert.False(MetteurAJourWinget.TropLong(TimeSpan.FromMinutes(44), null));
        Assert.True(MetteurAJourWinget.TropLong(TimeSpan.FromMinutes(46), null));
        Assert.True(MetteurAJourWinget.TropLong(TimeSpan.FromMinutes(20), TimeSpan.FromMinutes(16)));
        // Quarante minutes de téléchargement, puis dix d'installation : on attend encore.
        Assert.False(MetteurAJourWinget.TropLong(TimeSpan.FromMinutes(50), TimeSpan.FromMinutes(10)));
    }

    /// <summary>Winget ignore en silence un texte qu'il ne comprend pas : au moins, que ce soit du JSON juste.</summary>
    [Fact]
    public void Sous_le_compte_systeme_les_archives_s_ouvrent_avec_tar()
    {
        using var json = System.Text.Json.JsonDocument.Parse(ReglagesWinget.PourLeCompteSysteme);
        Assert.Equal("tar", json.RootElement.GetProperty("installBehavior").GetProperty("archiveExtractionMethod").GetString());
    }

    /// <summary>1.15.1 : le réglage est posé le temps de s'en servir, puis retiré par le dernier parti.</summary>
    [Fact]
    public void Le_reglage_des_archives_ne_reste_pas_sur_le_poste()
    {
        var racine = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
        var chemin = Path.Combine(racine, "defaultState", "settings.json");
        try
        {
            var premier = ReglagesWinget.Poser(chemin)!;
            Assert.Equal(ReglagesWinget.PourLeCompteSysteme, File.ReadAllText(chemin));

            var second = ReglagesWinget.Poser(chemin)!;
            ReglagesWinget.Retirer(premier, chemin);
            Assert.True(File.Exists(chemin), "retiré alors qu'un autre s'en sert");
            ReglagesWinget.Retirer(second, chemin);
            Assert.False(File.Exists(chemin));
        }
        finally { Directory.Delete(racine, true); }
    }

    /// <summary>Un administrateur a pu régler winget pour le compte système : ses choix restent les siens.</summary>
    [Fact]
    public void Des_reglages_deja_presents_ne_sont_jamais_touches()
    {
        var racine = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
        var chemin = Path.Combine(racine, "settings.json");
        Directory.CreateDirectory(racine);
        try
        {
            File.WriteAllText(chemin, "{\"network\":{}}");
            Assert.Null(ReglagesWinget.Poser(chemin));
            Assert.Equal("{\"network\":{}}", File.ReadAllText(chemin));
        }
        finally { Directory.Delete(racine, true); }
    }

    /// <summary>L'identifiant vient d'un catalogue extérieur : il ne doit jamais choisir un autre dossier.</summary>
    [Theory]
    [InlineData("GitHub.cli", "GitHub.cli")]
    [InlineData(@"..\..\Windows\x", ".._.._Windows_x")]
    [InlineData("Notepad++.Notepad++", "Notepad__.Notepad__")]
    [InlineData("C:/a", "C__a")]
    public void Le_nom_du_journal_reste_un_simple_nom_de_fichier(string identifiant, string attendu)
        => Assert.Equal($"2026-12-31_140000_{attendu}.log",
            MetteurAJourWinget.NomDuJournal(identifiant, new DateTime(2026, 12, 31, 14, 0, 0)));
}

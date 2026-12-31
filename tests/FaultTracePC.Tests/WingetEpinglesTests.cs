using System.Text;
using FaultTracePC.Core.Collectors;
using Xunit;

namespace FaultTracePC.Tests;

/// <summary>
/// Point 137, lot B1 : « winget pin list » lancé et interprété, et la phrase de winget sur
/// les versions indéterminées. Captures RÉELLES du 20/12/2026 (poste de l'auteur, sorties
/// redirigées, code 0), recopiées octet pour octet.
/// </summary>
public class WingetEpinglesTests
{
    /// <summary>« winget upgrade --scope machine », 20/12/2026 : 1765 octets, UTF-8 sans BOM, CRLF.</summary>
    internal static readonly string SortieMachine20Decembre = string.Join("\r\n",
        "Nom                                   ID                                Version              Disponible           Source",
        "------------------------------------------------------------------------------------------------------------------------",
        "GitHub CLI                            GitHub.cli                        2.106.1              2.108.0              winget",
        "K-Lite Mega Codec Pack 20.2.0         CodecGuide.K-LiteCodecPack.Mega   20.2.0               20.3.0               winget",
        "Microsoft Teams                       Microsoft.Teams                   26304.1215.5447.8183 26334.1703.5459.7547 winget",
        "MobaXterm                             Mobatek.MobaXterm                 26.6.0.5560          26.7.0.5580          winget",
        "Mozilla Firefox (x64 en-US)           Mozilla.Firefox                   162.0                162.0.1              winget",
        "Oracle VirtualBox 7.2.22              Oracle.VirtualBox                 7.2.22               7.2.24               winget",
        "Outlook for Windows                   Microsoft.Outlook                 1.2026.1026.100      1.2026.1201.200      winget",
        "TeamViewer                            TeamViewer.TeamViewer             15.84.8              15.85.3              winget",
        "Visual Studio Build Tools 2026        Microsoft.VisualStudio.BuildTools 18.13.1              18.13.2              winget",
        "Wireshark 4.6.10 x64                  WiresharkFoundation.Wireshark     4.6.10               5.0.1                winget",
        "Wondershare Recoverit(Build 15.0.6.7) Wondershare.Recoverit             15.0.6.7             15.0.7.13            winget",
        "11 mises à niveau disponibles.",
        "2 package(s) a(ont) des numéros de version qui ne peuvent pas être déterminés. Utilisez --include-unknown pour afficher tous les résultats.",
        "");

    [Fact]
    public void La_capture_du_20_decembre_est_recopiee_octet_pour_octet()
    {
        Assert.Equal(1765, new UTF8Encoding(false).GetByteCount(SortieMachine20Decembre));
    }

    [Fact]
    public void La_phrase_sur_les_versions_indeterminees_est_lue()
    {
        var l = LecteurWinget.Lire(SortieMachine20Decembre);

        Assert.Equal(11, l.MisesAJour.Count);
        Assert.Equal(11, l.NombreAnnonce);
        Assert.Equal(0, l.LignesIllisibles);
        Assert.Equal(2, l.VersionsIndeterminees);
    }

    [Fact]
    public void La_capture_du_26_octobre_donne_aussi_son_nombre()
    {
        Assert.Equal(1, LecteurWinget.Lire(LecteurWingetTests.SortieMachine).VersionsIndeterminees);
    }

    [Fact]
    public void Sans_la_phrase_rien_n_est_suppose()
    {
        Assert.Null(LecteurWinget.Lire(LecteurWingetTests.SortieUtilisateur).VersionsIndeterminees);
        // Une ligne qui commence par un nombre sans citer l'option n'est pas cette phrase.
        Assert.Null(LecteurWinget.Lire(SortieMachine20Decembre.Replace("--include-unknown", "")).VersionsIndeterminees);
    }

    [Fact]
    public void La_liste_des_epingles_ne_fait_que_lire()
    {
        var a = WingetCollector.ArgumentsEpingles();

        Assert.Equal(new List<string> { "pin", "list", "--disable-interactivity", "--accept-source-agreements" }, a);
        foreach (var interdit in new[] { "add", "remove", "reset", "--force", "--blocking" })
            Assert.DoesNotContain(a, x => x == interdit);
    }

    [Fact]
    public void La_capture_des_epingles_donne_un_etat_lu()
    {
        var i = WingetCollector.InterpreterEpingles(0, LecteurEpinglesWingetTests.CaptureReelle);

        Assert.Equal(EtatWinget.Lu, i.Etat);
        Assert.Null(i.Message);
        Assert.Equal(2, i.Lecture!.Epingles.Count);
        Assert.Equal("VeyonSolutions.Veyon", i.Lecture.Epingles[1].Identifiant);
    }

    [Fact]
    public void Un_code_d_erreur_est_un_echec_avec_sa_phrase()
    {
        var i = WingetCollector.InterpreterEpingles(-1978335157, LecteurWingetTests.SortieHorsLigne);

        Assert.Equal(EtatWinget.Echec, i.Etat);
        Assert.Equal("0x8A15004B", i.CodeHexadecimal);
        Assert.NotNull(i.Message);
    }

    [Fact]
    public void Code_zero_sans_tableau_la_phrase_de_winget_est_gardee()
    {
        // Construit : la phrase réelle quand aucune épingle n'existe n'est pas mesurée.
        var i = WingetCollector.InterpreterEpingles(0, "Aucune épingle n'est configurée.\r\n");

        Assert.Equal(EtatWinget.RienDeSignale, i.Etat);
        Assert.Equal("Aucune épingle n'est configurée.", i.Message);
    }

    [Fact]
    public void Les_epingles_ne_changent_pas_le_bilan_des_mises_a_jour()
    {
        var interrogations = new List<InterrogationWinget>
        {
            WingetCollector.Interpreter(EtendueWinget.Machine, 0, SortieMachine20Decembre),
            WingetCollector.Interpreter(EtendueWinget.Utilisateur, 0, LecteurWingetTests.SortieUtilisateur),
        };
        var sans = WingetCollector.Bilan(interrogations);
        var avec = sans with { Epingles = WingetCollector.InterpreterEpingles(0, LecteurEpinglesWingetTests.CaptureReelle) };

        Assert.Null(sans.Epingles);
        Assert.Equal(sans.Complet, avec.Complet);
        Assert.Equal(sans.Logiciels.Count, avec.Logiciels.Count);
    }

    [Fact]
    public void La_liste_des_epingles_tient_dans_les_deux_minutes_annoncees()
    {
        Assert.Equal(TimeSpan.FromSeconds(30), WingetCollector.DelaiRestantPourEpingles(TimeSpan.FromSeconds(20)));
        Assert.Equal(TimeSpan.FromSeconds(10), WingetCollector.DelaiRestantPourEpingles(TimeSpan.FromSeconds(110)));
        Assert.Null(WingetCollector.DelaiRestantPourEpingles(TimeSpan.FromSeconds(117)));
        Assert.Null(WingetCollector.DelaiRestantPourEpingles(TimeSpan.FromMinutes(2)));
    }
}

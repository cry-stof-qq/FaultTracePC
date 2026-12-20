using System.Text;
using FaultTracePC.Core.Collectors;
using Xunit;

namespace FaultTracePC.Tests;

/// <summary>
/// Point 137, lot A : la lecture de « winget pin list ». La première sortie est la capture
/// RÉELLE du 20/12/2026 (poste de l'auteur, sortie redirigée, code 0), recopiée octet pour
/// octet ; les autres sont construites sur sa structure et signalées comme telles.
/// </summary>
public class LecteurEpinglesWingetTests
{
    /// <summary>Capture du 20/12/2026 : UTF-8 sans BOM, CRLF, 277 octets.</summary>
    internal static readonly string CaptureReelle = string.Join("\r\n",
        "Nom             ID                      Version  Source Type d’épingle",
        "----------------------------------------------------------------------",
        "GLPI Agent 1.22 GLPI-Project.GLPI-Agent 1.22     winget Pinning",
        "Veyon           VeyonSolutions.Veyon    4.11.7.0 winget Pinning",
        "");

    [Fact]
    public void La_capture_est_recopiee_octet_pour_octet()
    {
        Assert.Equal(277, new UTF8Encoding(false).GetByteCount(CaptureReelle));
    }

    [Fact]
    public void La_capture_reelle_donne_les_deux_epingles()
    {
        var l = LecteurEpinglesWinget.Lire(CaptureReelle);

        Assert.Equal(EtatLectureWinget.Lu, l.Etat);
        Assert.Equal(0, l.LignesIllisibles);
        Assert.Equal(2, l.Epingles.Count);

        // « GLPI Agent 1.22 » remplit sa colonne : un seul espace avant l'identifiant.
        Assert.Equal(new EpingleWinget("GLPI Agent 1.22", "GLPI-Project.GLPI-Agent", "1.22", "winget", "Pinning"), l.Epingles[0]);
        Assert.Equal(new EpingleWinget("Veyon", "VeyonSolutions.Veyon", "4.11.7.0", "winget", "Pinning"), l.Epingles[1]);
    }

    [Fact]
    public void Un_en_tete_anglais_se_lit_pareil()
    {
        // Construit : même structure, en-tête de winget en anglais (« Pin type », deux mots).
        var sortie = string.Join("\r\n",
            "Name  Id                   Version  Source Pin type",
            "---------------------------------------------------",
            "Veyon VeyonSolutions.Veyon 4.11.7.0 winget Blocking",
            "");

        var e = Assert.Single(LecteurEpinglesWinget.Lire(sortie).Epingles);
        Assert.Equal("VeyonSolutions.Veyon", e.Identifiant);
        Assert.Equal("Blocking", e.Type);
    }

    [Fact]
    public void Ce_qui_suit_le_type_est_garde_tel_quel()
    {
        // Construit : la forme réelle d'une épingle « Gating » n'est pas encore mesurée.
        var sortie = string.Join("\r\n",
            "Nom   ID                   Version  Source Type d’épingle",
            "---------------------------------------------------------",
            "Veyon VeyonSolutions.Veyon 4.11.7.0 winget Gating 4.11.*",
            "");

        Assert.Equal("Gating 4.11.*", Assert.Single(LecteurEpinglesWinget.Lire(sortie).Epingles).Type);
    }

    [Fact]
    public void Sans_tableau_rien_n_est_affirme()
    {
        // Construit : la phrase réelle quand aucune épingle n'existe n'est pas mesurée.
        var l = LecteurEpinglesWinget.Lire("Aucune épingle n'est configurée.\r\n");

        Assert.Equal(EtatLectureWinget.AucunTableau, l.Etat);
        Assert.Empty(l.Epingles);
        Assert.Equal(EtatLectureWinget.AucunTableau, LecteurEpinglesWinget.Lire(null).Etat);
    }

    [Fact]
    public void Un_en_tete_trop_court_est_refuse()
    {
        var sortie = string.Join("\r\n",
            "Nom   ID                   Version",
            "----------------------------------",
            "Veyon VeyonSolutions.Veyon 4.11.7.0",
            "");

        Assert.Equal(EtatLectureWinget.EnTeteInattendu, LecteurEpinglesWinget.Lire(sortie).Etat);
    }

    [Fact]
    public void Une_ligne_decalee_est_comptee_et_un_identifiant_coupe_n_est_pas_devine()
    {
        var sortie = string.Join("\r\n",
            "Nom             ID                      Version  Source Type d’épingle",
            "----------------------------------------------------------------------",
            "GLPI Agent 1.22  GLPI-Project.GLPI-Agen 1.22     winget Pinning",
            "Veyon           VeyonSolutions.Veyo…    4.11.7.0 winget Pinning",
            "");

        var l = LecteurEpinglesWinget.Lire(sortie);
        Assert.Equal(1, l.LignesIllisibles);
        var e = Assert.Single(l.Epingles);
        Assert.Equal("Veyon", e.Nom);
        Assert.Null(e.Identifiant);
    }

    [Fact]
    public void Une_phrase_sous_le_tableau_l_arrete()
    {
        var sortie = CaptureReelle + "Une phrase ajoutée sous le tableau, plus longue que la dernière colonne.\r\n";

        var l = LecteurEpinglesWinget.Lire(sortie);
        Assert.Equal(2, l.Epingles.Count);
        Assert.Equal(0, l.LignesIllisibles);
    }
}

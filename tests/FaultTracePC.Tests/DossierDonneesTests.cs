using FaultTracePC.Core;
using FaultTracePC.Core.Report;
using Xunit;

namespace FaultTracePC.Tests;

/// <summary>
/// POINT 142 (26/12/2026) — un diagnostic à distance écrivait ses scripts et son historique
/// dans System32, et le rapport envoyait le lecteur les chercher dans ses Documents.
/// </summary>
[Collection("Langue")]
public class DossierDonneesTests
{
    private const string Machine = @"C:\ProgramData\FaultTracePC";

    [Fact]
    public void Sans_dossier_Documents_on_ecrit_dans_le_dossier_de_la_machine()
    {
        Assert.Equal(Machine, DossierDonnees.Choisir("", Machine));
        Assert.Equal(Machine, DossierDonnees.Choisir(@"C:\WINDOWS\system32\config\systemprofile\Documents", Machine));
    }

    [Fact]
    public void Une_personne_garde_ses_Documents()
    {
        var documents = @"C:\Users\Exemple\Documents";
        Assert.Equal(Path.Combine(documents, "FaultTracePC"), DossierDonnees.Choisir(documents, Machine));
    }

    [Fact]
    public void Les_anciens_fichiers_sont_repris_et_les_autres_laisses()
    {
        var racine = Path.Combine(Path.GetTempPath(), "ftpc-reprise-" + Guid.NewGuid().ToString("N"));
        var ancien = Path.Combine(racine, "ancien");
        var nouveau = Path.Combine(racine, "nouveau");
        try
        {
            Directory.CreateDirectory(Path.Combine(ancien, "Historique"));
            var date = new DateTime(2026, 8, 30, 12, 3, 2);
            var resume = Path.Combine(ancien, "Historique", "Scan_2026-08-30_120244.json");
            File.WriteAllText(resume, "{}");
            File.SetLastWriteTime(resume, date);
            File.WriteAllText(Path.Combine(ancien, "Reparation_PC_2026-11-11_1159.ps1"), "a");
            File.WriteAllText(Path.Combine(ancien, "Reparation_PC_2026-11-11_1159.bat"), "b");
            File.WriteAllText(Path.Combine(ancien, "note de l'administrateur.txt"), "c");
            File.WriteAllText(Path.Combine(ancien, "Reparation_PC_2026-11-11_1159.ps1.bak"), "d");

            Assert.Equal(3, DossierDonnees.Reprendre(ancien, nouveau));

            var repris = Path.Combine(nouveau, "Historique", "Scan_2026-08-30_120244.json");
            Assert.True(File.Exists(repris));
            Assert.Equal(date, File.GetLastWriteTime(repris));
            Assert.True(File.Exists(Path.Combine(nouveau, "Reparation_PC_2026-11-11_1159.ps1")));
            Assert.False(Directory.Exists(Path.Combine(ancien, "Historique")));
            Assert.Equal(2, Directory.GetFiles(ancien).Length);
            Assert.Equal(0, DossierDonnees.Reprendre(ancien, nouveau));
        }
        finally { Directory.Delete(racine, recursive: true); }
    }

    [Fact]
    public void Un_fichier_different_deja_present_n_est_ni_ecrase_ni_efface()
    {
        var racine = Path.Combine(Path.GetTempPath(), "ftpc-reprise-" + Guid.NewGuid().ToString("N"));
        var ancien = Path.Combine(racine, "ancien");
        var nouveau = Path.Combine(racine, "nouveau");
        try
        {
            Directory.CreateDirectory(ancien);
            Directory.CreateDirectory(nouveau);
            const string nom = "Reparation_PC_2026-11-11_1159.ps1";
            File.WriteAllText(Path.Combine(ancien, nom), "ancien contenu");
            File.WriteAllText(Path.Combine(nouveau, nom), "autre");

            Assert.Equal(0, DossierDonnees.Reprendre(ancien, nouveau));
            Assert.Equal("autre", File.ReadAllText(Path.Combine(nouveau, nom)));
            Assert.True(File.Exists(Path.Combine(ancien, nom)));
        }
        finally { Directory.Delete(racine, recursive: true); }
    }

    private static string Rapport(string dossier)
    {
        var r = new DiagnosticReport { ScanPeriodDays = 30, System = new SystemSnapshot { MachineName = "POSTE-TEST" } };
        r.RepairScriptPath = Path.Combine(dossier, "Reparation_PC_2026-12-26_1908.ps1");
        r.RepairLauncherPath = Path.Combine(dossier, "Reparation_PC_2026-12-26_1908.bat");
        var initial = Lang.Current;
        try { Lang.Apply(AppLanguage.French); return HtmlReportGenerator.Generate(r); }
        finally { Lang.Apply(initial); }
    }

    [Fact]
    public void Un_rapport_distant_n_envoie_pas_dans_les_Documents_du_lecteur()
    {
        var html = Rapport(RemoteConfig.BaseDir);
        Assert.Contains("ce diagnostic a été fait sur <strong>POSTE-TEST</strong>", html);
        Assert.DoesNotContain("dans ton dossier <code>Documents", html);
    }

    [Fact]
    public void Un_rapport_local_garde_sa_consigne()
        => Assert.Contains("dans ton dossier <code>Documents", Rapport(Path.Combine(Path.GetTempPath(), "FaultTracePC")));
}

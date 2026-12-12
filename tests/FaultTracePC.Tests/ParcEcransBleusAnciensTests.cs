using FaultTracePC.Core;
using FaultTracePC.Core.Analysis;
using FaultTracePC.Core.Report;
using Xunit;

namespace FaultTracePC.Tests;

/// <summary>
/// Constaté au rapport du parc du 10/12/2026 : carte CRITIQUE « le même écran bleu
/// frappe 2 postes : VIDEO_SCHEDULER_INTERNAL_ERROR » pour deux écrans bleus du
/// 06/02/2026 et du 04/05/2026, que le rapport de chaque poste disait antérieurs à
/// sa période analysée (30 jours). Dates reprises des deux rapports réels.
/// </summary>
[Collection("Langue")]
public class ParcEcransBleusAnciensTests
{
    private const uint VideoScheduler = 0x119;
    private static readonly DateTime Releve = new(2026, 12, 10, 18, 12, 0);

    private static ParkComparator.MachineSummary Poste(string nom, DateTime ecranBleu, int periode = 30, string? pilote = null)
    {
        var s = new ScanHistory.ScanSummary { GeneratedAt = Releve, ScanPeriodDays = periode };
        s.Bsods.Add(new ScanHistory.BsodBrief { Time = ecranBleu, Code = VideoScheduler, Driver = pilote });
        return new ParkComparator.MachineSummary(nom, s);
    }

    private static List<ParkComparator.Correlation> Cartes(params ParkComparator.MachineSummary[] postes)
    {
        var initial = Lang.Current;
        try
        {
            Lang.Apply(AppLanguage.French);
            return ParkComparator.Analyze(postes, Releve).Correlations;
        }
        finally { Lang.Apply(initial); }
    }

    [Fact]
    public void Deux_ecrans_bleus_anciens_ne_font_plus_une_carte_critique()
    {
        var cartes = Cartes(Poste("POSTE-02", new DateTime(2026, 2, 6, 10, 6, 0)), Poste("POSTE-24", new DateTime(2026, 5, 4, 9, 19, 0)));

        Assert.DoesNotContain(cartes, c => c.Severity == "crit");
        var carte = Assert.Single(cartes, c => c.Title.Contains("VIDEO_SCHEDULER_INTERNAL_ERROR", StringComparison.Ordinal));
        Assert.Equal("info", carte.Severity);
        Assert.Contains("POSTE-02 le 06/02/2026", carte.Details, StringComparison.Ordinal);
        Assert.Contains("POSTE-24 le 04/05/2026", carte.Details, StringComparison.Ordinal);
        Assert.Contains("antérieurs à la période analysée", carte.Details, StringComparison.Ordinal);
    }

    [Fact]
    public void Deux_ecrans_bleus_de_la_periode_restent_une_carte_critique()
    {
        var cartes = Cartes(Poste("POSTE-02", new DateTime(2026, 12, 1)), Poste("POSTE-24", new DateTime(2026, 12, 8)));

        var carte = Assert.Single(cartes, c => c.Title.Contains("VIDEO_SCHEDULER_INTERNAL_ERROR", StringComparison.Ordinal));
        Assert.Equal("crit", carte.Severity);
        Assert.StartsWith("Le même écran bleu frappe 2 postes", carte.Title, StringComparison.Ordinal);
    }

    [Fact]
    public void Un_seul_poste_dans_sa_periode_ne_suffit_pas()
    {
        var cartes = Cartes(Poste("POSTE-02", new DateTime(2026, 12, 1)), Poste("POSTE-24", new DateTime(2026, 5, 4)));

        var carte = Assert.Single(cartes, c => c.Title.Contains("VIDEO_SCHEDULER_INTERNAL_ERROR", StringComparison.Ordinal));
        Assert.Equal("info", carte.Severity);
        Assert.Contains("Un seul de ces postes", carte.Details, StringComparison.Ordinal);
    }

    [Fact]
    public void Un_resume_sans_periode_connue_garde_le_comportement_d_avant()
    {
        var cartes = Cartes(Poste("POSTE-02", new DateTime(2026, 2, 6), periode: 0), Poste("POSTE-24", new DateTime(2026, 5, 4), periode: 0));

        Assert.Contains(cartes, c => c.Severity == "crit" && c.Title.Contains("VIDEO_SCHEDULER_INTERNAL_ERROR", StringComparison.Ordinal));
    }

    [Fact]
    public void Le_meme_pilote_mis_en_cause_autrefois_n_est_plus_critique()
    {
        var cartes = Cartes(
            Poste("POSTE-02", new DateTime(2026, 2, 6), pilote: "nvlddmkm.sys"),
            Poste("POSTE-24", new DateTime(2026, 5, 4), pilote: "nvlddmkm.sys"));

        var carte = Assert.Single(cartes, c => c.Title.Contains("nvlddmkm.sys", StringComparison.Ordinal));
        Assert.Equal("info", carte.Severity);
        Assert.Contains("autrefois", carte.Title, StringComparison.Ordinal);
    }
}

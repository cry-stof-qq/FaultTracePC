using FaultTracePC.Core;
using FaultTracePC.Core.Analysis;
using Xunit;

namespace FaultTracePC.Tests;

/// <summary>
/// POINT 143 (26/12/2026) — huit plantages d'une ancienne version, une version plus récente
/// installée, et le rapport écrivait « problème toujours d'actualité ».
/// </summary>
[Collection("Langue")]
public class VersionDuPlantageTests
{
    private static Finding Carte(string versionDuPlantage, string versionInstallee)
    {
        var r = new DiagnosticReport { ScanPeriodDays = 30, System = new SystemSnapshot { MachineName = "POSTE-TEST" } };
        for (int i = 0; i < 8; i++)
            r.Events.Add(new WinEvent
            {
                Category = EventCategory.AppCrash, Provider = "Application Error", EventId = 1000,
                TimeLocal = new DateTime(2026, 12, 6, 16, 0, 0).AddMinutes(i * 10),
                Extracted = { ["App"] = "veyon-worker.exe", ["AppVersion"] = versionDuPlantage, ["Module"] = "Qt6Gui.dll" },
            });
        r.System.InstalledApps.Add(new InstalledApp { Name = "Veyon", Version = versionInstallee });

        var initial = Lang.Current;
        try { Lang.Apply(AppLanguage.French); new RulesEngine().Analyze(r); }
        finally { Lang.Apply(initial); }
        return r.Findings.First(f => f.Title.Contains("veyon-worker.exe"));
    }

    [Fact]
    public void Une_version_plus_recente_est_installee_le_rapport_le_dit_sans_rassurer()
    {
        var f = Carte("4.11.5.0", "4.11.7.0");
        Assert.Contains("viennent de la version 4.11.5.0, plus ancienne", f.Details);
        Assert.DoesNotContain("toujours d'actualité", f.Details);
        Assert.Equal(Severity.Warning, f.Severity);
    }

    [Fact]
    public void La_meme_version_plante_le_probleme_est_actuel()
    {
        Assert.Contains("toujours d'actualité", Carte("4.11.7.0", "4.11.7.0").Details);
        Assert.Contains("toujours d'actualité", Carte("4.11.7.0", "4.11.7").Details);
    }

    [Fact]
    public void Deux_numerotations_differentes_ne_prouvent_rien()
    {
        Assert.False(RulesEngine.PlantageDUneVersionPlusAncienne("1.0.0.0", "25.3"));
        Assert.False(RulesEngine.PlantageDUneVersionPlusAncienne("", "4.11.7.0"));
        Assert.False(RulesEngine.PlantageDUneVersionPlusAncienne("4.11.5.0", "inconnue"));
        Assert.False(RulesEngine.PlantageDUneVersionPlusAncienne("4.11.8.0", "4.11.7.0"));
        Assert.True(RulesEngine.PlantageDUneVersionPlusAncienne("4.11.5.0", "4.11.7.0"));
    }
}

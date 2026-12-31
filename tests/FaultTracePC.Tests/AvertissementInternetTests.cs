using System.Text.RegularExpressions;
using Xunit;

namespace FaultTracePC.Tests;

/// <summary>
/// POINT 140 (26/12/2026) — tout ce qui contacte Internet le dit. L'analyse WinDbg avait été
/// oubliée le 21/12/2026 : elle télécharge les symboles de Microsoft, case cochée au départ.
/// </summary>
public class AvertissementInternetTests
{
    private static string TextesDeLApplication()
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
            if (File.Exists(Path.Combine(dir.FullName, "FaultTracePC.slnx")))
                return File.ReadAllText(Path.Combine(dir.FullName, "src", "FaultTracePC.App", "L.cs"));
        throw new DirectoryNotFoundException("Racine du dépôt introuvable.");
    }

    [Theory]
    [InlineData("MainDeepAnalysisTip")]
    [InlineData("MainDeepInternet")]
    [InlineData("MainGuidedTip")]
    [InlineData("MainSoftwareUpdatesTip")]
    [InlineData("MainCheckUpdatesTip")]
    [InlineData("ToolDismRestoreTip")]
    [InlineData("ParkRemoteScanTip")]
    [InlineData("ParkRemoteScanDeepLine")]
    [InlineData("ParkRemoteWingetTip")]
    [InlineData("SoftSearchTip")]
    [InlineData("ParkSoftwareTip")]
    public void Ce_qui_contacte_Internet_le_dit_dans_les_deux_langues(string nom)
    {
        var texte = Regex.Match(TextesDeLApplication(), $@"string {nom} => Lang\.T\((.*?)\);\r?\n", RegexOptions.Singleline);

        Assert.True(texte.Success, nom);
        Assert.Equal(2, Regex.Matches(texte.Groups[1].Value, "Internet").Count);
    }
}

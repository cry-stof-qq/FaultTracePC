using System.Text.RegularExpressions;
using Xunit;

namespace FaultTracePC.Tests;

/// <summary>
/// POINT 138 (26/12/2026) — un bouton désactivé reste lisible. Texte blanc posé directement
/// sur le bouton : une fois désactivé, il est blanc sur fond clair (constaté le 23/10/2026,
/// puis le 26/12/2026 sur quatre boutons). Un bouton qui peut être désactivé prend le style
/// « BoutonPrincipal » d'App.xaml, qui change aussi la couleur du texte.
/// </summary>
public class BoutonsDesactivesTests
{
    private static string DossierApp()
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
            if (File.Exists(Path.Combine(dir.FullName, "FaultTracePC.slnx")))
                return Path.Combine(dir.FullName, "src", "FaultTracePC.App");
        throw new DirectoryNotFoundException("Racine du dépôt introuvable.");
    }

    [Fact]
    public void Un_bouton_qui_peut_etre_desactive_ne_fixe_pas_son_texte_en_blanc()
    {
        var fautifs = new List<string>();
        var examines = 0;
        foreach (var xaml in Directory.EnumerateFiles(DossierApp(), "*.xaml"))
        {
            var code = File.Exists(xaml + ".cs") ? File.ReadAllText(xaml + ".cs") : "";
            foreach (Match b in Regex.Matches(File.ReadAllText(xaml), "<Button\\b[^>]*>"))
            {
                examines++;
                var nom = Regex.Match(b.Value, "x:Name=\"(\\w+)\"").Groups[1].Value;
                var desactivable = b.Value.Contains("IsEnabled=")
                    || (nom.Length > 0 && Regex.IsMatch(code, $@"\b{nom}\.IsEnabled\s*="));
                if (desactivable && b.Value.Contains("Foreground=\"White\""))
                    fautifs.Add($"{Path.GetFileName(xaml)} : {nom}");
            }
        }

        Assert.NotEqual(0, examines);
        Assert.Empty(fautifs);
    }

    /// <summary>
    /// Même défaut au SURVOL (capture du 26/12/2026) : le bouton ordinaire de Windows devient
    /// bleu clair sous la souris, et un texte blanc y disparaît. Aucun bouton ne fixe donc son
    /// texte en blanc lui-même, ni dans le XAML ni dans le code.
    /// </summary>
    [Fact]
    public void Aucun_bouton_ne_fixe_lui_meme_son_texte_en_blanc()
    {
        var fautifs = Directory.EnumerateFiles(DossierApp(), "*.xaml")
            .SelectMany(f => Regex.Matches(File.ReadAllText(f), "<Button\\b[^>]*Foreground=\"White\"")
                .Select(m => $"{Path.GetFileName(f)} : {m.Value}"))
            .Concat(Directory.EnumerateFiles(DossierApp(), "*.cs")
                .SelectMany(f => Regex.Matches(File.ReadAllText(f), @"\bBtn\w+\.Foreground\s*=.*White")
                    .Select(m => $"{Path.GetFileName(f)} : {m.Value}")))
            .ToList();

        Assert.Empty(fautifs);
    }

    /// <summary>L'avertissement Internet reste collé à sa case quand la fenêtre passe à la ligne.</summary>
    [Theory]
    [InlineData("ChkDeep", "TxtDeepInternet")]
    [InlineData("ChkWinget", "TxtWingetInternet")]
    [InlineData("ChkUpdateStartup", "TxtStartupInternet")]
    public void L_avertissement_Internet_est_dans_le_meme_bloc_que_sa_case(string caseACocher, string mention)
    {
        var xaml = File.ReadAllText(Path.Combine(DossierApp(), "MainWindow.xaml"));
        Assert.Contains(Regex.Matches(xaml, "<StackPanel Orientation=\"Horizontal\">(.*?)</StackPanel>", RegexOptions.Singleline),
            m => m.Value.Contains($"x:Name=\"{caseACocher}\"") && m.Value.Contains($"x:Name=\"{mention}\""));
    }
}

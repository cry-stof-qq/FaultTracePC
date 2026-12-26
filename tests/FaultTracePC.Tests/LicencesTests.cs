using System.Text.RegularExpressions;
using Xunit;

namespace FaultTracePC.Tests;

/// <summary>
/// LICENCES (26/12/2026) — les composants tiers ajoutés par le projet sont cités, avec leur
/// version exacte, dans THIRD-PARTY-NOTICES.txt. Changer une version dans un .csproj sans
/// relire ce fichier fait échouer ce test, donc la CI. Les bibliothèques amenées par ces
/// composants sont contrôlées à la publication (build/publish.ps1).
/// </summary>
public class LicencesTests
{
    private static string Racine()
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
            if (File.Exists(Path.Combine(dir.FullName, "FaultTracePC.slnx")))
                return dir.FullName;
        throw new DirectoryNotFoundException("Racine du dépôt introuvable.");
    }

    private static string Avis() => File.ReadAllText(Path.Combine(Racine(), "THIRD-PARTY-NOTICES.txt"));

    [Fact]
    public void Chaque_paquet_tiers_du_projet_est_cite_avec_sa_version()
    {
        var avis = Avis();
        var paquets = Directory.EnumerateFiles(Path.Combine(Racine(), "src"), "*.csproj", SearchOption.AllDirectories)
            .SelectMany(f => Regex.Matches(File.ReadAllText(f), "<PackageReference Include=\"([^\"]+)\" Version=\"([^\"]+)\""))
            .Select(m => $"{m.Groups[1].Value} {m.Groups[2].Value}")
            // System.* et Microsoft.Extensions.* font partie de .NET, cité en bloc.
            .Where(p => !p.StartsWith("System.") && !p.StartsWith("Microsoft.Extensions."))
            .Distinct().ToList();

        Assert.NotEmpty(paquets);
        var absents = paquets.Where(p => !avis.Contains(p)).ToList();
        Assert.Empty(absents);
    }

    [Fact]
    public void Chaque_texte_de_licence_cite_existe_dans_le_depot()
    {
        // Pris dans les paquets à la construction ou à la publication, pas dans le dépôt.
        var fournisParLesPaquets = new[] { "winget-NOTICE.txt", "dotnet-LICENSE.txt", "dotnet-THIRD-PARTY-NOTICES.txt" };
        var cites = Regex.Matches(Avis(), @"licences/([A-Za-z0-9.\-]+\.txt)").Select(m => m.Groups[1].Value).Distinct();

        var absents = cites.Except(fournisParLesPaquets)
            .Where(f => !File.Exists(Path.Combine(Racine(), "licences", f))).ToList();
        Assert.Empty(absents);
    }
}

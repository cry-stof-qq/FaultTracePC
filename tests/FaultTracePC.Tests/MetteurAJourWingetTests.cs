using FaultTracePC.Winget;
using Xunit;

namespace FaultTracePC.Tests;

public class MetteurAJourWingetTests
{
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

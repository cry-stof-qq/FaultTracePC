using FaultTracePC.Core;
using FaultTracePC.Core.Report;
using Xunit;

namespace FaultTracePC.Tests;

/// <summary>
/// Point 135 — constaté sur un rapport du 14/12/2026 : la partie « Évolution depuis le
/// dernier scan » annonçait « 1 nouvelle erreur disque » pour un seul événement
/// volmgr 161 (le vidage de plantage n'a pas pu être écrit), alors que la carte juste
/// en dessous disait « CE NE SONT PAS DES ERREURS DE DISQUE ». Texte de l'événement
/// repris du rapport réel.
/// </summary>
[Collection("Langue")]
public class VidageEvolutionTests
{
    private static readonly DateTime ScanPrecedent = new(2026, 11, 2, 9, 0, 0);

    private static WinEvent Volmgr161() => new()
    {
        TimeLocal = new DateTime(2026, 12, 14, 16, 38, 0),
        LogName = "System",
        Provider = "volmgr",
        EventId = 161,
        Category = EventCategory.DiskError,
        Message = "La création du fichier de vidage a échoué en raison d’une erreur lors de la création de l’image mémoire. BugCheckProgress était : 0x00040049",
    };

    private static WinEvent VraieErreurDisque() => new()
    {
        TimeLocal = new DateTime(2026, 12, 14, 16, 40, 0),
        LogName = "System",
        Provider = "disk",
        EventId = 7,
        Category = EventCategory.DiskError,
        Message = @"Le périphérique \Device\Harddisk0\DR0 a un bloc défectueux.",
    };

    private static DiagnosticReport Rapport(params WinEvent[] evenements)
    {
        var r = new DiagnosticReport { GeneratedAt = new DateTime(2026, 12, 14, 17, 1, 0), ScanPeriodDays = 30 };
        r.Events.AddRange(evenements);
        return r;
    }

    private static ScanComparison Comparer(DiagnosticReport r)
    {
        var initial = Lang.Current;
        try
        {
            Lang.Apply(AppLanguage.French);
            return ScanHistory.Compare(r, new ScanHistory.ScanSummary { GeneratedAt = ScanPrecedent, ScanPeriodDays = 30 });
        }
        finally { Lang.Apply(initial); }
    }

    [Fact]
    public void Un_echec_d_ecriture_du_vidage_n_est_pas_une_nouvelle_erreur_disque()
    {
        Assert.Equal(0, Comparer(Rapport(Volmgr161())).NewDiskErrorEvents);
    }

    [Fact]
    public void Une_vraie_erreur_disque_reste_comptee()
    {
        Assert.Equal(1, Comparer(Rapport(Volmgr161(), VraieErreurDisque())).NewDiskErrorEvents);
    }

    [Fact]
    public void Le_resume_ne_compte_pas_non_plus_l_echec_d_ecriture_du_vidage()
    {
        Assert.Equal(1, ScanHistory.Summarize(Rapport(Volmgr161(), VraieErreurDisque())).DiskErrorEvents);
    }
}

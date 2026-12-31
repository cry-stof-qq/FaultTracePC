#nullable enable   // le projet désactive les annotations pour le code généré (voir le .csproj)

using System.Runtime.Versioning;
using System.Security.Principal;
using Microsoft.Management.Deployment;

namespace FaultTracePC.Winget;

/// <summary>
/// Ce qu'on dit à winget avant de s'en servir. Il ne l'accepte qu'UNE fois par processus, avant la
/// première création de PackageManager : tout passe donc par ici.
/// </summary>
[SupportedOSPlatform("windows")]
public static class ReglagesWinget
{
    /// <summary>Sous le compte système : winget a-t-il accepté « tar » ? Null dans une session, ou avant tout appel.</summary>
    public static bool? ArchivesAvecTar { get; private set; }

    private static int _fait;

    /// <summary>
    /// 1.15.1 (31/12/2026) — sous le compte système, ouvrir les archives avec « tar », livré avec Windows,
    /// et non avec l'Explorateur, qui est le choix par défaut de winget (Archive.cpp : IFileOperation et
    /// IShellFolder, faits pour une session avec un bureau).
    ///
    /// CONSTATÉ : MobaXterm, livré en archive, échoue à distance (0x8A15005C, « Failed to extract
    /// archive ») et se met à jour dans la session d'un administrateur, avec ce même moteur.
    /// </summary>
    internal const string PourLeCompteSysteme = """{"installBehavior":{"archiveExtractionMethod":"tar"}}""";

    /// <summary>
    /// Dans une session, on ne touche à rien : ces réglages REMPLACENT ceux que l'utilisateur a choisis
    /// dans winget. Le compte système, lui, n'en a pas. Ne lève pas : un refus n'empêche rien.
    /// </summary>
    /// <remarks>
    /// LES RÉGLAGES D'ABORD, LE NOM ENSUITE. Winget refuse des réglages une fois les siens chargés, et
    /// donner un nom d'appelant suffit apparemment à les charger (AppInstallerTelemetry.cpp, commentaire
    /// d'AnonymizeString). Dans l'autre ordre, « tar » n'a pas été pris en compte : constaté le 31/12/2026
    /// dans le journal de winget d'un vrai poste.
    /// </remarks>
    internal static void Preparer()
    {
        if (Interlocked.Exchange(ref _fait, 1) != 0) return; // winget n'écoute que la première fois
        try
        {
            var reglages = new PackageManagerSettings();
            using (var compte = WindowsIdentity.GetCurrent())
                if (compte.IsSystem) ArchivesAvecTar = reglages.SetUserSettings(PourLeCompteSysteme);
            // Facultatif : nomme l'appelant dans les journaux de winget.
            reglages.SetCallerIdentifier(ListeurWinget.IdentifiantAppelant);
        }
        catch { }
    }
}

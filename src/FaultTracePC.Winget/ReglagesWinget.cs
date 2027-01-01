#nullable enable   // le projet désactive les annotations pour le code généré (voir le .csproj)

using System.Runtime.Versioning;
using System.Security.Principal;
using Microsoft.Management.Deployment;

namespace FaultTracePC.Winget;

/// <summary>
/// Ce qu'on dit à winget avant de s'en servir. Il ne l'écoute qu'UNE fois par processus : ses réglages
/// sont lus dès qu'il est chargé, donc avant la première création d'un de ses objets.
/// </summary>
[SupportedOSPlatform("windows")]
public static class ReglagesWinget
{
    /// <summary>
    /// 1.15.1 (31/12/2026) — sous le compte système, ouvrir les archives avec « tar », livré avec Windows,
    /// et non avec l'Explorateur, qui est le choix par défaut de winget (Archive.cpp : IFileOperation et
    /// IShellFolder, faits pour une session avec un bureau).
    ///
    /// CONSTATÉ : MobaXterm, livré en archive, échoue à distance (0x8A15005C, « Failed to extract
    /// archive ») et se met à jour dans la session d'un administrateur, avec ce même moteur.
    /// </summary>
    internal const string PourLeCompteSysteme = """{"installBehavior":{"archiveExtractionMethod":"tar"}}""";

    /// <summary>Sous le compte système : le réglage est-il en place ? Null dans une session, ou avant tout appel.</summary>
    public static bool? ArchivesAvecTar { get; private set; }

    private static int _fait;

    /// <summary>
    /// À appeler par les commandes de mise à jour, avant toute autre chose. PAS par le service, qui liste
    /// aussi les logiciels : il tourne en permanence, et le réglage ne serait jamais retiré.
    ///
    /// Dans une session, on ne touche à rien : les réglages de winget sont ceux que l'utilisateur a
    /// choisis. Le compte système, lui, n'en a normalement pas. Ne lève pas : un échec n'empêche rien.
    /// </summary>
    /// <remarks>
    /// POURQUOI UN FICHIER, ET PAS PackageManagerSettings.SetUserSettings. Dès son chargement, winget
    /// nettoie ses journaux dans un fil à part, qui lit les réglages (FileLogger.cpp, BeginCleanup, version
    /// 1.29.280). Une fois lus, SetUserSettings est refusé : il a répondu « false » sur un vrai poste le
    /// 31/12/2026, même appelé en premier. Ce fil lit le fichier de réglages : on le pose donc AVANT.
    /// </remarks>
    public static void OuvrirLesArchivesAvecTar()
    {
        if (Interlocked.Exchange(ref _fait, 1) != 0) return;
        try
        {
            using var compte = WindowsIdentity.GetCurrent();
            if (compte.IsSystem)
            {
                var chemin = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData, Environment.SpecialFolderOption.DoNotVerify),
                    "Microsoft", "WinGet", "Settings", "defaultState", "settings.json");
                var pose = Poser(chemin);
                ArchivesAvecTar = pose is not null;
                if (pose is not null) AppDomain.CurrentDomain.ProcessExit += (_, _) => Retirer(pose, chemin);
            }
        }
        catch { ArchivesAvecTar = false; }
    }

    /// <summary>Facultatif : nomme l'appelant dans les journaux de winget, qui n'en accepte qu'un par processus.</summary>
    internal static void SePresenter()
    {
        try { new PackageManagerSettings().SetCallerIdentifier(ListeurWinget.IdentifiantAppelant); }
        catch { }
    }

    /// <summary>
    /// Pose nos réglages, et les garde ouverts : un autre FaultTracePC qui finit ne peut pas les retirer
    /// pendant qu'on s'en sert. Null si des réglages existent déjà et ne sont pas les nôtres : ceux d'un
    /// administrateur ne sont jamais modifiés.
    /// </summary>
    internal static IDisposable? Poser(string chemin)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(chemin)!);
        try
        {
            using var nouveau = new FileStream(chemin, FileMode.CreateNew, FileAccess.Write, FileShare.Read);
            nouveau.Write(System.Text.Encoding.ASCII.GetBytes(PourLeCompteSysteme));
        }
        catch (IOException) when (File.Exists(chemin)) { } // déjà là : à nous, ou à quelqu'un d'autre

        var ouvert = new FileStream(chemin, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
        using var lecteur = new StreamReader(ouvert, leaveOpen: true);
        if (lecteur.ReadToEnd() == PourLeCompteSysteme) return ouvert;
        ouvert.Dispose();
        return null;
    }

    /// <summary>Le dernier parti retire le fichier. S'il reste, il est sans danger, et la fois suivante le retire.</summary>
    internal static void Retirer(IDisposable pose, string chemin)
    {
        pose.Dispose();
        try { File.Delete(chemin); } catch { }
    }
}

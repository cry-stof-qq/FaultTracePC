using System.Runtime.Versioning;
using System.Text.RegularExpressions;

namespace FaultTracePC.Core;

/// <summary>
/// POINT 142 (constaté le 26/12/2026) — où écrire les scripts de réparation et
/// l'historique des analyses.
///
/// Pour une personne : Documents\FaultTracePC. Mais un diagnostic à distance tourne sous
/// le compte système, qui n'a pas de dossier Documents : Windows répondait par un nom vide,
/// et les fichiers partaient dans C:\Windows\System32\FaultTracePC (mesuré sur un poste, avec
/// des fichiers remontant au 30/08/2026), lisibles par tous les utilisateurs du poste. Sous le
/// compte système, on écrit désormais dans C:\ProgramData\FaultTracePC, réservé aux
/// administrateurs (point 141).
/// </summary>
public static class DossierDonnees
{
    public static string Racine =>
        Choisir(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), RemoteConfig.BaseDir);

    /// <summary>Fonction pure : testée. « \systemprofile\ » est le profil du compte système.</summary>
    internal static string Choisir(string documents, string dossierMachine) =>
        string.IsNullOrWhiteSpace(documents) || documents.Contains(@"\systemprofile\", StringComparison.OrdinalIgnoreCase)
            ? dossierMachine
            : Path.Combine(documents, "FaultTracePC");

    /// <summary>Vrai si ce fichier a été écrit par le compte système : le lecteur du rapport ne l'a pas dans ses Documents.</summary>
    internal static bool EcritParLeSysteme(string? chemin) =>
        chemin is not null && chemin.StartsWith(RemoteConfig.BaseDir, StringComparison.OrdinalIgnoreCase);

    /// <summary>
    /// Les SEULS noms repris : ceux que FaultTracePC donne lui-même, à la lettre près.
    /// Tout autre fichier est laissé où il est.
    /// </summary>
    private static readonly Regex NomDeFichier = new(
        @"^(Reparation_PC_\d{4}-\d{2}-\d{2}_\d{4}\.(ps1|bat)|Diagnostic_[A-Za-z0-9_-]+_\d{4}-\d{2}-\d{2}_\d{4}\.(html|json))$",
        RegexOptions.Compiled);

    private static readonly Regex NomDeResume = new(@"^Scan_\d{4}-\d{2}-\d{2}_\d{6}\.json$", RegexOptions.Compiled);

    /// <summary>
    /// Range les fichiers des versions précédentes. À n'appeler que depuis le service, après
    /// <see cref="RemoteConfig.ProtegerLeDossier"/>. Ne lève jamais.
    /// </summary>
    [SupportedOSPlatform("windows")]
    public static void ReprendreLesAnciensFichiers()
    {
        try
        {
            if (Racine != RemoteConfig.BaseDir) return; // pas le compte système
            Reprendre(Path.Combine(Environment.SystemDirectory, "FaultTracePC"), RemoteConfig.BaseDir);
        }
        catch (Exception ex) { ErrorLog.Write("DossierDonnees.ReprendreLesAnciensFichiers", ex); }
    }

    /// <summary>
    /// Copie puis efface l'original, au lieu de déplacer : un fichier DÉPLACÉ garde ses anciens
    /// droits, un fichier copié prend ceux du dossier protégé. Rien n'est effacé sans une copie
    /// de même taille. Rend le nombre de fichiers repris.
    /// </summary>
    internal static int Reprendre(string ancien, string nouveau)
    {
        var repris = ReprendreUnDossier(Path.Combine(ancien, "Historique"), Path.Combine(nouveau, "Historique"), NomDeResume)
                   + ReprendreUnDossier(ancien, nouveau, NomDeFichier);
        return repris;
    }

    private static int ReprendreUnDossier(string source, string destination, Regex noms)
    {
        var dossier = new DirectoryInfo(source);
        // Un lien mènerait ailleurs sur le disque : on n'y touche pas.
        if (!dossier.Exists || dossier.Attributes.HasFlag(FileAttributes.ReparsePoint)) return 0;

        var repris = 0;
        foreach (var fichier in dossier.EnumerateFiles().ToList())
        {
            if (!noms.IsMatch(fichier.Name) || fichier.Attributes.HasFlag(FileAttributes.ReparsePoint)) continue;
            try
            {
                Directory.CreateDirectory(destination);
                var cible = Path.Combine(destination, fichier.Name);
                if (!File.Exists(cible))
                {
                    File.Copy(fichier.FullName, cible, overwrite: false);
                    File.SetLastWriteTime(cible, fichier.LastWriteTime); // l'historique se range par date
                }
                if (new FileInfo(cible).Length != fichier.Length) continue;
                fichier.Delete();
                repris++;
            }
            catch { /* fichier tenu ou refusé : il sera repris au prochain démarrage */ }
        }

        // Sans « recursive » : Windows refuse d'effacer un dossier qui n'est pas vide.
        try { if (!dossier.EnumerateFileSystemInfos().Any()) dossier.Delete(); }
        catch { /* dossier laissé en place */ }
        return repris;
    }
}

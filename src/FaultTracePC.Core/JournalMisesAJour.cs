using System.Text;

namespace FaultTracePC.Core;

/// <summary>
/// POINT 15, ÉTAPE 2-a — installer une mise à jour modifie durablement le poste : cela laisse une trace
/// sur le disque, pas seulement à l'écran (même règle que pour Windows Update). Un fichier par mois, à
/// côté des journaux que les installateurs écrivent. Ne lève jamais.
/// </summary>
public static class JournalMisesAJour
{
    public static string Dossier => Path.Combine(RemoteConfig.BaseDir, "MisesAJour");

    /// <summary>Crée le dossier, protégé. Null s'il n'a pas pu l'être : les installateurs n'y écriront pas.</summary>
    public static string? Preparer()
    {
        try
        {
            if (!RemoteConfig.ProtegerLeDossier()) return null;
            Directory.CreateDirectory(Dossier);
            return Dossier;
        }
        catch (Exception ex) { ErrorLog.Write("JournalMisesAJour.Preparer", ex); return null; }
    }

    public static void Ecrire(string ligne)
    {
        try
        {
            if (Preparer() is not { } dossier) return;
            File.AppendAllText(Path.Combine(dossier, $"Journal_{DateTime.Now:yyyy-MM}.txt"),
                $"{DateTime.Now:yyyy-MM-dd HH:mm:ss}  {ligne}{Environment.NewLine}", new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
        }
        catch (Exception ex) { ErrorLog.Write("JournalMisesAJour.Ecrire", ex); }
    }
}

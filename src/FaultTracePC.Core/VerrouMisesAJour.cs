namespace FaultTracePC.Core;

/// <summary>
/// POINT 15, ÉTAPE 2-c — une seule mise à jour de logiciels à la fois sur un poste, qu'elle vienne de la
/// fenêtre, de la ligne de commande ou de la console : deux installateurs ensemble se gênent. Un fichier
/// ouvert sans partage : Windows le libère même si le programme est coupé.
/// </summary>
public static class VerrouMisesAJour
{
    /// <summary>Null : une autre mise à jour est en cours. À libérer (Dispose) à la fin.</summary>
    public static IDisposable? Prendre(string? dossier = null)
    {
        // Dossier impossible à préparer : pas de verrou, mais ce n'est pas « une autre mise à jour ».
        if ((dossier ?? JournalMisesAJour.Preparer()) is not { } d) return new MemoryStream();
        try
        {
            return new FileStream(Path.Combine(d, "en-cours.lock"), FileMode.OpenOrCreate, FileAccess.ReadWrite,
                FileShare.None, 1, FileOptions.DeleteOnClose);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { return null; }
    }

    public static string Occupe => Lang.T(
        "Une autre mise à jour de logiciels est déjà en cours sur ce poste. Attends qu'elle se termine.",
        "Another software update is already running on this machine. Wait for it to finish.");
}

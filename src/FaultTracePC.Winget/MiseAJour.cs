#nullable enable   // le projet désactive les annotations pour le code généré (voir le .csproj)

namespace FaultTracePC.Winget;

// POINT 15, ÉTAPE 2-a (go de l'auteur le 31/12/2026). Les types de la mise à jour, sans rien de
// winget dedans : le reste de FaultTracePC et ses tests s'en servent sans charger le moteur.

/// <summary>Un logiciel à mettre à jour.</summary>
/// <param name="Identifiant">Identifiant winget (« GitHub.cli »).</param>
/// <param name="Nom">Nom affiché, pour les messages.</param>
/// <param name="Parametres">
/// Paramètres donnés à l'installateur, ou null. Écrits par un administrateur dans le fichier des
/// choix, jamais reçus du réseau ni du catalogue.
/// </param>
/// <param name="RemplacerParametres">
/// Vrai : ces paramètres REMPLACENT ceux que winget aurait donnés, y compris ceux qui rendent
/// l'installation silencieuse. Faux : ils s'y ajoutent.
/// </param>
/// <param name="VersionProposee">Version que winget propose ; sert à se souvenir d'un échec, pas à la choisir.</param>
public sealed record DemandeMiseAJour(
    string Identifiant,
    string Nom,
    string? Parametres = null,
    bool RemplacerParametres = false,
    string? VersionProposee = null);

/// <summary>Comment une mise à jour s'est terminée.</summary>
public enum IssueMiseAJour
{
    /// <summary>La version installée a changé, relue après coup.</summary>
    Reussie,

    /// <summary>Winget annonce une réussite, mais la version relue est la même qu'avant.</summary>
    SansEffet,

    /// <summary>Le logiciel n'est plus installé, ou winget ne le voit plus.</summary>
    Introuvable,

    /// <summary>Winget ne propose plus de version plus récente : rien à faire.</summary>
    DejaAJour,

    /// <summary>Winget ou l'installateur a échoué ; voir le statut et les codes.</summary>
    Echec,

    /// <summary>Le délai est dépassé. L'installateur tourne PEUT-ÊTRE encore.</summary>
    DelaiDepasse,

    /// <summary>Arrêtée à la demande de l'utilisateur, en cours de route.</summary>
    Annulee,

    /// <summary>Jamais lancée : la liste s'est arrêtée avant elle.</summary>
    NonLancee,
}

/// <summary>Résultat d'une mise à jour.</summary>
/// <param name="Statut">Le mot de winget (« NoApplicableUpgrade »…), jamais traduit ; null si winget n'a rien rendu.</param>
/// <param name="CodeInstallateur">Code rendu par l'installateur du logiciel ; null s'il n'y en a pas.</param>
/// <param name="Detail">Message de Windows ou de winget, tel quel.</param>
/// <param name="CodeErreur">Code d'erreur (HRESULT) quand il y en a un.</param>
public sealed record ResultatMiseAJour(
    DemandeMiseAJour Demande,
    IssueMiseAJour Issue,
    string? VersionAvant = null,
    string? VersionApres = null,
    bool RedemarrageDemande = false,
    string? Statut = null,
    uint? CodeInstallateur = null,
    string? Detail = null,
    int? CodeErreur = null,
    TimeSpan Duree = default);

/// <summary>Où en est la mise à jour en cours.</summary>
public enum EtapeMiseAJour { Attente, Telechargement, Installation, Finition }

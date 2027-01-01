using System.Diagnostics;
using System.Text;

namespace FaultTracePC.Core;

/// <summary>Une application que le Microsoft Store a fait changer de version.</summary>
public sealed record MajDuStore(string Nom, string Avant, string Apres);

/// <summary>Ce que le Store a fait, vu du poste.</summary>
/// <param name="Changements">Null s'il a refusé la demande ; <paramref name="Erreur"/> cite alors Windows.</param>
public sealed record BilanDuStore(IReadOnlyList<MajDuStore>? Changements, string? Erreur = null);

/// <summary>
/// 1.15.2 (bouton et textes validés par l'auteur le 01/01/2027) — demander au Microsoft Store de CE poste
/// de mettre à jour ses applications, comme son bouton « Obtenir les mises à jour ».
///
/// POURQUOI PAS WINGET : Windows interdit au compte système d'enregistrer une application du Store
/// (0x80070057). Winget ne sait le contourner qu'en l'installant pour tous les comptes du poste.
///
/// La commande (UpdateScanMethod, fournisseur « MDM Bridge ») exige le compte système, celui des mises à
/// jour à distance. Elle vaut pour toutes les applications, et ne rend aucun résultat par application :
/// on compare donc les versions avant et après. ESSAYÉ le 01/01/2027 sur une machine virtuelle : un
/// composant mis à jour une minute après la demande, aucun pendant les quatre minutes d'avant.
/// </summary>
public static class StoreDuPoste
{
    internal const int MinutesObservees = 5;

    /// <summary>Si PowerShell ne finit jamais : l'observation, et de quoi relever les versions.</summary>
    private static readonly TimeSpan DelaiMaximal = TimeSpan.FromMinutes(MinutesObservees + 10);

    // Des codes en tête de ligne, pas de phrase : elles s'écrivent ici, dans la langue du logiciel.
    internal static readonly string Script = """
        $ErrorActionPreference = 'Stop'
        $ProgressPreference = 'SilentlyContinue'
        try { [Console]::OutputEncoding = New-Object Text.UTF8Encoding($false) } catch { }
        function Releve($code) {
            Get-AppxPackage -AllUsers -PackageTypeFilter @('Main', 'Framework') | ForEach-Object { "$code|$($_.Name)|$($_.Version)" } | Sort-Object -Unique
        }
        try {
            Releve 'AVANT'
            $classe = 'MDM_EnterpriseModernAppManagement_AppManagement01'
            $store = @(Get-CimInstance -Namespace 'root\cimv2\mdm\dmmap' -ClassName $classe)
            if ($store.Count -eq 0) { throw "$classe = 0" }
            foreach ($s in $store) {
                $r = Invoke-CimMethod -InputObject $s -MethodName 'UpdateScanMethod'
                if ($r.ReturnValue -ne 0) { throw "UpdateScanMethod = $($r.ReturnValue)" }
            }
            'ACCEPTE|'
            Start-Sleep -Seconds SECONDES
            Releve 'APRES'
            'FIN|'
        }
        catch { 'ERREUR|' + ($_.Exception.Message -replace '\s+', ' ') }
        """.Replace("SECONDES", (MinutesObservees * 60).ToString(System.Globalization.CultureInfo.InvariantCulture));

    /// <summary>Dure plusieurs minutes. Ne lève pas.</summary>
    /// <param name="accepte">Appelé dès que le Store a accepté la demande.</param>
    public static BilanDuStore MettreAJour(Action accepte)
    {
        try
        {
            var psi = new ProcessStartInfo(Path.Combine(Environment.SystemDirectory, "WindowsPowerShell", "v1.0", "powershell.exe"))
            {
                UseShellExecute = false, CreateNoWindow = true, RedirectStandardOutput = true, RedirectStandardError = true,
                StandardOutputEncoding = Encoding.UTF8,
            };
            foreach (var a in new[] { "-NoProfile", "-NonInteractive", "-EncodedCommand", Convert.ToBase64String(Encoding.Unicode.GetBytes(Script)) })
                psi.ArgumentList.Add(a);

            using var p = Process.Start(psi) ?? throw new InvalidOperationException("powershell.exe");
            var erreurs = p.StandardError.ReadToEndAsync();
            using var limite = new Timer(_ => { try { p.Kill(entireProcessTree: true); } catch { } }, null, DelaiMaximal, Timeout.InfiniteTimeSpan);
            var bilan = Lire(Lignes(p.StandardOutput), accepte);
            p.WaitForExit();
            return bilan ?? new(null, string.IsNullOrWhiteSpace(erreurs.Result) ? $"powershell.exe = {p.ExitCode}" : erreurs.Result.Trim());
        }
        catch (Exception ex)
        {
            ErrorLog.Write("StoreDuPoste", ex);
            return new(null, ex.Message);
        }
    }

    private static IEnumerable<string> Lignes(StreamReader lecteur)
    {
        while (lecteur.ReadLine() is { } ligne) yield return ligne;
    }

    /// <summary>La réponse du script. Null si elle s'arrête avant la fin : on ne sait pas, donc on ne conclut pas.</summary>
    internal static BilanDuStore? Lire(IEnumerable<string> lignes, Action accepte)
    {
        var avant = new List<(string, string)>();
        var apres = new List<(string, string)>();
        foreach (var ligne in lignes)
        {
            var m = ligne.Trim().Split('|', 3);
            switch (m[0])
            {
                case "AVANT" when m.Length == 3: avant.Add((m[1], m[2])); break;
                case "APRES" when m.Length == 3: apres.Add((m[1], m[2])); break;
                case "ACCEPTE": accepte(); break;
                case "ERREUR": return new(null, string.Join('|', m.Skip(1)));
                case "FIN": return new(Comparer(avant, apres));
            }
        }
        return null;
    }

    /// <summary>
    /// Une ligne par application, sur sa version la plus haute : la même existe souvent en plusieurs
    /// architectures, et l'ancienne version reste à côté de la nouvelle. Une application qui n'était pas
    /// là avant n'est pas une mise à jour.
    /// </summary>
    internal static IReadOnlyList<MajDuStore> Comparer(IEnumerable<(string Nom, string Version)> avant, IEnumerable<(string Nom, string Version)> apres)
    {
        static Dictionary<string, Version> PlusHautes(IEnumerable<(string Nom, string Version)> vues) => vues
            .Select(v => (v.Nom, Version: Version.TryParse(v.Version, out var n) ? n : null))
            .Where(v => v.Version is not null)
            .GroupBy(v => v.Nom, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.Max(v => v.Version)!, StringComparer.OrdinalIgnoreCase);

        var anciennes = PlusHautes(avant);
        return PlusHautes(apres)
            .Where(a => anciennes.TryGetValue(a.Key, out var vieille) && a.Value > vieille)
            .OrderBy(a => a.Key, StringComparer.OrdinalIgnoreCase)
            .Select(a => new MajDuStore(a.Key, anciennes[a.Key].ToString(), a.Value.ToString()))
            .ToList();
    }

    /// <param name="montrees">Au-delà, « … » : la fenêtre n'a que quelques lignes, le journal a tout.</param>
    public static string Phrase(IReadOnlyList<MajDuStore> changements, int montrees = int.MaxValue)
    {
        if (changements.Count == 0)
            return Lang.T($"Rien n'a changé en {MinutesObservees} minutes. Soit tout est à jour, soit le Store n'a pas fini : réessaie plus tard.",
                          $"Nothing changed in {MinutesObservees} minutes. Either everything is up to date, or the Store has not finished: try again later.");
        var liste = string.Join(", ", changements.Take(montrees).Select(c => $"{c.Nom} {c.Avant} → {c.Apres}")) + (changements.Count > montrees ? "…" : "");
        return Lang.T($"{changements.Count} application(s) mise(s) à jour par le Store : {liste}.", $"{changements.Count} app(s) updated by the Store: {liste}.");
    }

    public static string DemandeAcceptee => Lang.T(
        $"Demande acceptée. On regarde ce qui change pendant {MinutesObservees} minutes…",
        $"Request accepted. Watching what changes for {MinutesObservees} minutes…");
}

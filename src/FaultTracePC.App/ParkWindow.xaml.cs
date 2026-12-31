using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Text.Json;
using System.Windows;
using FaultTracePC.Core;

namespace FaultTracePC.App;

/// <summary>
/// Console « maître » : interroge les machines en mode Client (état temps réel,
/// dernier rapport) via leur API en lecture seule. La liste des machines est
/// enregistrée dans Documents\FaultTracePC\parc.json.
/// </summary>
public partial class ParkWindow : Window
{
    private static string ParkFile => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "FaultTracePC", "parc.json");

    /// <summary>
    /// Client HTTP qui parle DIRECTEMENT au poste, sans passer par le proxy web
    /// du système.
    ///
    /// POURQUOI C'EST NÉCESSAIRE
    /// Par défaut, .NET envoie toute requête HTTP dans le proxy déclaré par
    /// Windows. C'est ce qu'il faut pour aller sur Internet ; c'est absurde pour
    /// joindre une machine du réseau local par son nom ou son adresse privée. Le
    /// proxy refait alors la requête à notre place — et un proxy ne recopie pas
    /// forcément les en-têtes qu'il ne connaît pas. Or toute l'authentification
    /// tient dans trois en-têtes maison : horodatage, nonce, signature. Perdus en
    /// route, le poste répond « 403 » et la console conclut à un mauvais jeton.
    ///
    /// Le symptôme serait déroutant parce qu'il dépendrait de l'ENDROIT d'où l'on
    /// se connecte : là où le proxy est contourné pour les adresses locales tout
    /// fonctionnerait, ailleurs la même console refuserait tous les postes. Ni le
    /// secret, ni le nom, ni l'horloge ne dépendent du chemin réseau ; un proxy,
    /// si.
    ///
    /// ET IL Y A PIRE QU'UNE PANNE : un proxy qui relaie fait voir au poste
    /// l'adresse DU PROXY, pas celle de l'appelant. Le premier verrou du service,
    /// qui n'accepte que les plages privées, se prononcerait alors sur la mauvaise
    /// adresse. Retirer le proxy du chemin ne l'affaiblit pas, il le remet en état.
    ///
    /// CE N'EST PAS L'EXPLICATION DU PROBLÈME DU 19/09/2026. Ce jour-là, la console
    /// refusait tous les postes par VPN ; le proxy a été soupçonné, puis MIS HORS
    /// DE CAUSE par la mesure — la machine était en accès direct, et la requête
    /// refaite à la main sans proxy recevait le même refus. Ce garde-fou est donc
    /// une précaution, pas un correctif : il est écrit ici pour que cette panne-là
    /// ne puisse pas arriver le jour où une stratégie de groupe poserait un proxy.
    ///
    /// Le déploiement n'est de toute façon jamais concerné : SMB, WinRM et le test
    /// de port ne passent par aucun proxy web.
    /// </summary>
    private static HttpClient ClientDirect(TimeSpan delai) =>
        new(new HttpClientHandler { UseProxy = false }) { Timeout = delai };

    private static readonly HttpClient Http = ClientDirect(TimeSpan.FromSeconds(4));

    /// <summary>Client dédié aux diagnostics distants : un scan complet peut durer plusieurs minutes.</summary>
    private static readonly HttpClient ScanHttp = ClientDirect(TimeSpan.FromMinutes(15));

    private List<ParkMachine> _machines = new();

    /// <summary>
    /// Secret maître du parc, en mémoire le temps de la session. Il ne sert qu'à
    /// RECALCULER les jetons : il n'est jamais envoyé, et aucun poste ne le connaît.
    /// </summary>
    private string? _secretMaitre;

    /// <summary>Point 121 — tri par clic sur l'en-tête des colonnes (voir TriParEnTete).</summary>
    private TriParEnTete? _triMachines;
    private TriParEnTete? _triInventaire;

    public ParkWindow()
    {
        InitializeComponent();
        _triMachines = new TriParEnTete(LvMachines);
        _triInventaire = new TriParEnTete(LvInventaire);
        _secretMaitre = ParkSecret.Load();
        MajEtatSecret();
        LoadMachines();
        if (_machines.Count > 0) _ = RefreshAllAsync();
    }

    // ------------------------------------------------------------------
    // Secret maître
    // ------------------------------------------------------------------

    private void MajEtatSecret() =>
        TxtSecretEtat.Text = _secretMaitre is null
            ? Lang.T("aucun secret enregistré — les postes sans jeton ne seront pas interrogés.",
                     "no secret stored — machines without a token will not be queried.")
            : Lang.T("secret enregistré sur cette machine, chiffré pour ta session.",
                     "secret stored on this machine, encrypted for your session.");

    private void BtnSecretSave_Click(object sender, RoutedEventArgs e)
    {
        if (!ParkSecret.Save(PwdSecret.Password, out var erreur))
        {
            MessageBox.Show(this, erreur, "FaultTracePC", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        _secretMaitre = PwdSecret.Password.Trim();
        PwdSecret.Clear();          // il n'a plus rien à faire à l'écran
        MajEtatSecret();
        if (_machines.Count > 0) _ = RefreshAllAsync();
    }

    private void BtnSecretForget_Click(object sender, RoutedEventArgs e)
    {
        if (MessageBox.Show(this,
                Lang.T("Oublier le secret maître sur cette machine ?\n\n", "Forget the master secret on this machine?\n\n") +
                Lang.T("Les postes ne sont pas touchés : ils gardent leur jeton. C'est cette console qui cessera de savoir le recalculer, jusqu'à ce que tu ressaisisses le secret.",
                       "The client machines are untouched: they keep their token. It is this console that will stop being able to recompute it, until you enter the secret again."),
                Lang.T("FaultTracePC — oublier le secret", "FaultTracePC — forget the secret"),
                MessageBoxButton.OKCancel, MessageBoxImage.Question, MessageBoxResult.Cancel) != MessageBoxResult.OK)
            return;

        if (!ParkSecret.Forget(out var erreur))
        {
            MessageBox.Show(this, erreur, "FaultTracePC", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        _secretMaitre = null;
        MajEtatSecret();
    }

    /// <summary>
    /// Jeton d'une machine : celui qui est inscrit s'il y en a un — dérogation
    /// pour les postes configurés avant le secret maître —, sinon celui qu'on
    /// déduit. Null quand ni l'un ni l'autre n'est disponible : l'appelant doit
    /// alors le DIRE, pas signer avec une chaîne vide.
    /// </summary>
    private string? JetonDe(ParkMachine m) => RemoteConfig.TokenFor(m.Token, _secretMaitre, m.Name);

    /// <summary>
    /// Vrai — et l'explique dans la barre d'état — quand le jeton de cette machine
    /// ne peut être ni lu ni recalculé. Les actions qui suivent doivent renoncer :
    /// une requête non signée ne rapporterait qu'un « refusé » incompréhensible.
    /// </summary>
    private bool SansJeton(ParkMachine m)
    {
        if (JetonDe(m) is not null) return false;

        TxtStatus.Text = Lang.T($"{m.Name} : ni jeton inscrit, ni secret maître — renseigne le secret en haut de cette fenêtre.",
                                $"{m.Name}: no stored token and no master secret — enter the secret at the top of this window.");
        return true;
    }

    // ------------------------------------------------------------------
    // Persistance de la liste
    // ------------------------------------------------------------------

    public sealed class ParkMachine
    {
        /// <summary>Nom WINDOWS du poste : c'est de lui que le jeton se déduit.</summary>
        public string Name { get; set; } = "";

        public string Host { get; set; } = "";
        public int Port { get; set; } = 58620;

        /// <summary>
        /// Jeton inscrit à la main. FACULTATIF depuis le secret maître : il ne
        /// subsiste que pour les postes configurés avant, qui portent encore un
        /// jeton tiré au sort. Vide, le jeton est recalculé à chaque interrogation
        /// et il n'y a plus de liste de secrets à garder dans Documents.
        /// </summary>
        public string Token { get; set; } = "";
    }

    private void LoadMachines()
    {
        try
        {
            if (File.Exists(ParkFile))
                _machines = JsonSerializer.Deserialize<List<ParkMachine>>(File.ReadAllText(ParkFile)) ?? new();
        }
        catch { _machines = new(); }
        RenderRows(null);
    }

    private void SaveMachines()
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(ParkFile)!);
            File.WriteAllText(ParkFile, JsonSerializer.Serialize(_machines, new JsonSerializerOptions { WriteIndented = true }));
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, Lang.T("Impossible d'enregistrer la liste : ", "Could not save the list: ") + ex.Message, "FaultTracePC",
                MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    // ------------------------------------------------------------------
    // Actions
    // ------------------------------------------------------------------

    private void BtnAdd_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(TxtHost.Text))
        {
            MessageBox.Show(this, Lang.T("L'hôte (nom réseau ou adresse IP) est obligatoire.", "The host (network name or IP address) is required."),
                "FaultTracePC", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        var jetonSaisi = TxtToken.Text.Trim();
        var derive = jetonSaisi.Length == 0;

        // Sans jeton inscrit, il faut de quoi le calculer. Refuser ici plutôt que
        // d'ajouter une machine qui répondrait « refusé » sans que rien ne dise
        // pourquoi.
        if (derive && string.IsNullOrWhiteSpace(_secretMaitre))
        {
            MessageBox.Show(this,
                Lang.T("Renseigne d'abord le secret maître en haut de cette fenêtre, ou colle le jeton du poste.\n\n", "Enter the master secret at the top of this window first, or paste the machine's token.\n\n") +
                Lang.T("Le secret maître se produit une seule fois, avec « FaultTracePC.Cli.exe --generate-master-secret », et sert pour tout le parc.", "The master secret is produced once, with “FaultTracePC.Cli.exe --generate-master-secret”, and serves the whole fleet."),
                "FaultTracePC", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        // Le nom entre dans le calcul du jeton : il ne peut pas être deviné à
        // partir de l'adresse, qui est souvent numérique.
        if (derive && string.IsNullOrWhiteSpace(TxtName.Text))
        {
            MessageBox.Show(this,
                Lang.T("Le nom est obligatoire quand le jeton est déduit : c'est le NOM WINDOWS du poste qui entre dans le calcul.\n\n", "The name is required when the token is derived: it is the machine's WINDOWS NAME that goes into the computation.\n\n") +
                Lang.T("Sur le poste, la commande « hostname » le donne.", "On the machine, the “hostname” command gives it."),
                "FaultTracePC", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        var nom = string.IsNullOrWhiteSpace(TxtName.Text) ? TxtHost.Text.Trim() : TxtName.Text.Trim();

        _machines.Add(new ParkMachine
        {
            Name = nom,
            Host = TxtHost.Text.Trim(),
            Port = int.TryParse(TxtPort.Text, out var p) && p is >= 1024 and <= 65535 ? p : 58620,
            Token = jetonSaisi,
        });
        SaveMachines();
        TxtName.Clear(); TxtHost.Clear(); TxtToken.Clear();

        TxtStatus.Text = derive
            ? Lang.T($"« {nom} » ajoutée, jeton déduit du secret maître. Un « refusé » signifierait que ce n'est pas son nom Windows exact.",
                     $"“{nom}” added, token derived from the master secret. A “refused” would mean this is not its exact Windows name.")
            : Lang.T($"« {nom} » ajoutée avec le jeton inscrit.", $"“{nom}” added with the stored token.");

        _ = RefreshAllAsync();
    }

    /// <summary>
    /// Point 93 : les postes sélectionnés, dans l'ordre de la liste. La liste
    /// accepte désormais la sélection multiple (Ctrl+clic, Maj+clic).
    /// </summary>
    private List<Row> PostesSelectionnes() =>
        LvMachines.SelectedItems.OfType<Row>()
            .OrderBy(r => LvMachines.Items.IndexOf(r))
            .ToList();

    /// <summary>
    /// Point 93 : pour les actions qui visent UN poste (boîte noire, historique,
    /// diagnostic à distance, dernier rapport, menu du clic droit). Avec la
    /// sélection multiple, <c>SelectedItem</c> rendrait le premier poste
    /// sélectionné — l'action partirait sur un poste choisi au hasard de l'ordre
    /// des clics. On le dit au lieu de deviner.
    /// </summary>
    private Row? UnSeulPoste()
    {
        var choisis = PostesSelectionnes();
        if (choisis.Count == 1) return choisis[0];

        MessageBox.Show(this,
            choisis.Count == 0
                ? Lang.T("Sélectionne d'abord une machine dans la liste.", "Select a machine in the list first.")
                : Lang.T($"Cette action vise un seul poste, et {choisis.Count} sont sélectionnés. Clique sur un seul poste, puis recommence.",
                         $"This action targets a single machine, and {choisis.Count} are selected. Click a single machine, then try again."),
            "FaultTracePC", MessageBoxButton.OK, MessageBoxImage.Information);
        return null;
    }

    private void BtnRemove_Click(object sender, RoutedEventArgs e)
    {
        // Point 93 : plusieurs postes sélectionnés — une confirmation qui fait
        // TAPER leur nombre, comme pour un déploiement. Retirer se rattrape (on
        // rajoute le poste), mais retirer dix postes d'un geste malheureux, puis
        // retrouver leurs noms, adresses et jetons, coûte cher.
        var choisis = PostesSelectionnes();
        if (choisis.Count > 1)
        {
            RetirerPlusieurs(choisis);
            return;
        }

        if (LvMachines.SelectedItem is not Row row)
        {
            MessageBox.Show(this,
                Lang.T("Sélectionne d'abord une machine dans la liste, puis clique sur « Retirer la sélection ».", "Select a machine in the list first, then click “Remove the selection”."),
                "FaultTracePC", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        if (MessageBox.Show(this,
                Lang.T($"Retirer « {row.Name} » ({row.Host}) de la console de parc ?\n\n", $"Remove “{row.Name}” ({row.Host}) from the fleet console?\n\n") +
                Lang.T("Cela retire seulement la machine de TA liste de supervision :\n", "This only removes the machine from YOUR monitoring list:\n") +
                Lang.T("• rien n'est désinstallé sur le poste distant ;\n", "• nothing is uninstalled on the remote machine;\n") +
                Lang.T("• son historique de scans local n'est pas touché ;\n", "• its local scan history is untouched;\n") +
                Lang.T("• tu pourras la rajouter plus tard avec son nom, son adresse et son jeton.", "• you can add it back later with its name, address and token."),
                Lang.T("FaultTracePC — retirer une machine", "FaultTracePC — remove a machine"),
                MessageBoxButton.OKCancel, MessageBoxImage.Question, MessageBoxResult.Cancel) != MessageBoxResult.OK)
            return;

        // Attention : la colonne « Host » affichée vaut « hôte:port ».
        // Comparer m.Host à row.Host ne correspond JAMAIS — la machine n'était
        // alors pas réellement retirée (bogue corrigé en 1.1).
        int removed = _machines.RemoveAll(m => m.Name == row.Name && $"{m.Host}:{m.Port}" == row.Host);
        SaveMachines();

        // On repart des derniers résultats connus : les autres machines gardent
        // leur état affiché au lieu de repasser en « inconnu ».
        foreach (var k in _lastResults.Keys.Where(k => k.Name == row.Name && $"{k.Host}:{k.Port}" == row.Host).ToList())
            _lastResults.Remove(k);
        RenderRows(_lastResults);

        TxtStatus.Text = removed > 0
            ? Lang.T($"« {row.Name} » retirée de la liste. {_machines.Count} machine(s) supervisée(s).", $"“{row.Name}” removed from the list. {_machines.Count} machine(s) monitored.")
            : Lang.T($"« {row.Name} » n'était plus dans la liste.", $"“{row.Name}” was no longer in the list.");
    }

    private void BtnRefresh_Click(object sender, RoutedEventArgs e) => _ = RefreshAllAsync();

    /// <summary>Point 93 : retirer plusieurs postes, après confirmation chiffrée.</summary>
    private void RetirerPlusieurs(List<Row> choisis)
    {
        var noms = string.Join(", ", choisis.Select(r => r.Name));
        var question = Lang.T($"Retirer {choisis.Count} postes de la console de parc ?", $"Remove {choisis.Count} machines from the fleet console?");
        var detail = noms;
        var consequences = Lang.T("Cela retire seulement ces postes de TA liste de supervision :", "This only removes these machines from YOUR monitoring list:") + "\n"
            + Lang.T("• rien n'est désinstallé sur les postes distants ;", "• nothing is uninstalled on the remote machines;") + "\n"
            + Lang.T("• leur historique local n'est pas touché ;", "• their local history is untouched;") + "\n"
            + Lang.T("• tu pourras les rajouter plus tard, un par un, avec leur nom et leur adresse.", "• you can add them back later, one by one, with their name and address.");
        if (!ConfirmationChiffreeWindow.Demander(this, choisis.Count, question, detail, consequences)) return;

        var cles = new HashSet<string>(choisis.Select(r => $"{r.Name}|{r.Host}"));
        int retires = _machines.RemoveAll(m => cles.Contains($"{m.Name}|{m.Host}:{m.Port}"));
        SaveMachines();
        foreach (var k in _lastResults.Keys.Where(k => cles.Contains($"{k.Name}|{k.Host}:{k.Port}")).ToList())
            _lastResults.Remove(k);
        RenderRows(_lastResults);

        TxtStatus.Text = Lang.T($"{retires} poste(s) retiré(s) de la liste. {_machines.Count} machine(s) supervisée(s).",
                                $"{retires} machine(s) removed from the list. {_machines.Count} machine(s) monitored.");
    }

    /// <summary>
    /// Point 93 : « Actualiser la sélection » — interroge seulement les postes
    /// sélectionnés, archive leurs alertes (point 43), et rend la sélection
    /// telle qu'elle était après le réaffichage de la liste.
    /// </summary>
    private async void BtnRefreshSelection_Click(object sender, RoutedEventArgs e)
    {
        var choisis = PostesSelectionnes();
        if (choisis.Count == 0)
        {
            MessageBox.Show(this,
                Lang.T("Sélectionne d'abord un ou plusieurs postes (Ctrl+clic ou Maj+clic pour en choisir plusieurs).",
                       "Select one or more machines first (Ctrl+click or Shift+click to pick several)."),
                "FaultTracePC", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        var cles = new HashSet<string>(choisis.Select(r => $"{r.Name}|{r.Host}"));
        var machines = _machines.Where(m => cles.Contains($"{m.Name}|{m.Host}:{m.Port}")).ToList();
        if (machines.Count == 0) return;

        TxtStatus.Text = Lang.T($"Interrogation de {machines.Count} poste(s)…", $"Querying {machines.Count} machine(s)…");
        var resultats = await Task.WhenAll(machines.Select(QueryAsync));
        foreach (var r in resultats) _lastResults[r.Machine] = r;
        var archivage = await ArchiverLesAlertes(resultats);
        RenderRows(_lastResults);
        Reselectionner(cles);

        TxtStatus.Text = Lang.T($"{machines.Count} poste(s) actualisé(s) à {DateTime.Now:HH:mm:ss} — {resultats.Count(r => r.Ok)} joignable(s).",
                                $"{machines.Count} machine(s) refreshed at {DateTime.Now:HH:mm:ss} — {resultats.Count(r => r.Ok)} reachable.")
            + archivage;
    }

    /// <summary>Après un réaffichage de la liste, resélectionne les postes donnés (clé « nom|hôte:port »).</summary>
    private void Reselectionner(HashSet<string> cles)
    {
        foreach (var r in LvMachines.Items.OfType<Row>().Where(r => cles.Contains($"{r.Name}|{r.Host}")).ToList())
            LvMachines.SelectedItems.Add(r);
    }

    /// <summary>
    /// Point 94 : le menu ne s'ouvre que sur une LIGNE — chaque entrée agit sur le
    /// poste visé. Un clic droit dans une zone vide, alors qu'un autre poste est
    /// resté sélectionné, aurait sinon agi sur ce poste-là sans qu'on l'ait visé.
    /// (WPF sélectionne la ligne sous le pointeur au clic droit, avant ce moment.)
    /// </summary>
    private void LvMachines_ContextMenuOpening(object sender, System.Windows.Controls.ContextMenuEventArgs e)
    {
        DependencyObject? noeud = e.OriginalSource as DependencyObject;
        while (noeud is not null and not System.Windows.Controls.ListViewItem)
            noeud = noeud is System.Windows.Media.Visual or System.Windows.Media.Media3D.Visual3D
                ? System.Windows.Media.VisualTreeHelper.GetParent(noeud)
                : LogicalTreeHelper.GetParent(noeud);   // un Run dans un texte n'est pas un Visual
        if (noeud is null || LvMachines.SelectedItem is not Row) e.Handled = true;
    }

    /// <summary>
    /// Point 94, lot 2 (option A, choisie par l'auteur le 17/10/2026) : NE
    /// DÉPLOIE RIEN. Lit l'inventaire s'il n'est pas encore affiché. Ouvre l'onglet Inventaire avec CE SEUL poste coché, tous les
    /// autres décochés ; le déploiement reste celui du bouton « Déployer la
    /// sélection », avec la vérification du paquet, le choix du mode parc et la
    /// confirmation par saisie du nombre. Un seul chemin pour une opération qui
    /// installe un logiciel sur une machine distante.
    /// </summary>
    private async void MnuMettreAJourPoste_Click(object sender, RoutedEventArgs e)
    {
        if (UnSeulPoste() is not Row row) return;
        var machine = _machines.FirstOrDefault(m => m.Name == row.Name && $"{m.Host}:{m.Port}" == row.Host);

        TabsParc.SelectedItem = TabInventaire;
        var lignes = LignesAffichees().ToList();

        // Demandé par l'auteur le 17/10/2026, après essai : devoir d'abord
        // actualiser l'inventaire à la main n'était pas intuitif. S'il n'est pas
        // encore affiché, on le lit ici — c'est sans risque, aucune machine n'est
        // contactée. S'il l'est déjà, on n'y touche pas : une actualisation
        // effacerait les vérifications faites entre-temps.
        if (lignes.Count == 0)
        {
            await ActualiserInventaireAsync();
            lignes = LignesAffichees().ToList();
        }

        if (lignes.Count == 0)
        {
            // Le message de la lecture (unité mal saisie, annuaire injoignable…)
            // est gardé à la suite : c'est lui qui dit quoi corriger.
            var raison = (TxtInvStatus.Text ?? "").Trim();
            TxtInvStatus.Text = Lang.T(
                $"Impossible de cocher {row.Name} : l'inventaire n'a pas pu être affiché. ",
                $"Could not tick {row.Name}: the inventory could not be displayed. ") + raison;
            return;
        }

        // Le nom affiché d'abord, l'hôte ensuite : un poste inscrit par le
        // déploiement porte le même nom aux deux endroits, un poste ajouté à la
        // main peut n'avoir que l'un des deux sous la forme de l'annuaire.
        var cibles = lignes.Where(l => ListeDePostes.MemePoste(l.Nom, row.Name)).ToList();
        if (cibles.Count == 0 && machine is not null)
            cibles = lignes.Where(l => ListeDePostes.MemePoste(l.Nom, machine.Host)).ToList();

        if (cibles.Count == 0)
        {
            TxtInvStatus.Text = Lang.T(
                $"{row.Name} n'apparaît pas dans l'inventaire affiché — aucun poste n'a été coché. Vérifie la source de l'inventaire (unité d'organisation, fichier de postes), ou coche-le à la main.",
                $"{row.Name} does not appear in the displayed inventory — no computer was ticked. Check the inventory source (organisational unit, computer list file), or tick it by hand.");
            return;
        }

        foreach (var l in lignes) l.Coche = cibles.Contains(l);
        LvInventaire.ScrollIntoView(cibles[0]);
        TxtInvStatus.Text = Lang.T(
            $"{row.Name} est coché, et lui seul. Vérifie le paquet, puis clique sur « Déployer la sélection » : la confirmation habituelle suivra.",
            $"{row.Name} is ticked, and nothing else. Check the package, then click “Deploy the selection”: the usual confirmation will follow.");
    }

    private void MnuActualiserPoste_Click(object sender, RoutedEventArgs e)
    {
        if (UnSeulPoste() is not Row row) return;
        var machine = _machines.FirstOrDefault(m => m.Name == row.Name && $"{m.Host}:{m.Port}" == row.Host);
        if (machine is not null) _ = RefreshOneAsync(machine);
    }

    /// <summary>
    /// Point 94 : interroge UN poste au lieu de tout le parc. Mêmes étapes que
    /// <see cref="RefreshAllAsync"/> pour ce poste — archivage des alertes
    /// compris (point 43) —, sans toucher à l'état connu des autres.
    /// </summary>
    private async Task RefreshOneAsync(ParkMachine machine)
    {
        TxtStatus.Text = Lang.T($"Interrogation de {machine.Name}…", $"Querying {machine.Name}…");
        var resultat = await QueryAsync(machine);
        _lastResults[machine] = resultat;
        var archivage = await ArchiverLesAlertes([resultat]);
        RenderRows(_lastResults);
        Reselectionner([$"{machine.Name}|{machine.Host}:{machine.Port}"]);
        TxtStatus.Text = (resultat.Ok
                ? Lang.T($"{machine.Name} actualisé à {DateTime.Now:HH:mm:ss} — joignable.", $"{machine.Name} refreshed at {DateTime.Now:HH:mm:ss} — reachable.")
                : Lang.T($"{machine.Name} actualisé à {DateTime.Now:HH:mm:ss} — injoignable.", $"{machine.Name} refreshed at {DateTime.Now:HH:mm:ss} — unreachable."))
            + archivage;
    }

    /// <summary>Dernier état connu, réutilisé pour le rapport de parc.</summary>
    private Dictionary<ParkMachine, QueryResult> _lastResults = new();

    private async Task RefreshAllAsync()
    {
        TxtStatus.Text = Lang.T($"Interrogation de {_machines.Count} machine(s)…", $"Querying {_machines.Count} machine(s)…");
        var results = await Task.WhenAll(_machines.Select(QueryAsync));
        _lastResults = results.ToDictionary(r => r.Machine, r => r);

        // POINT 43 — AVANT d'afficher, on archive. Les postes ne gardent leurs
        // alertes que sept jours et un poste réimagé repart vide : cette
        // actualisation est le seul moment où la console les a sous la main.
        // Voir ParkWindow.Alertes.cs.
        var archivage = await ArchiverLesAlertes(results);

        RenderRows(_lastResults);

        // Synthèse des versions : la question posée devant un parc n'est pas
        // « quelle version tourne où » mais « qu'est-ce que je dois mettre à jour,
        // et est-ce que c'est ma console ou les postes ».
        var joignables = results.Where(r => r.Ok).ToList();
        var enRetard = joignables.Count(r => string.IsNullOrEmpty(r.Version)
                                          || (Version.TryParse(r.Version, out var v)
                                              && Version.TryParse(ConsoleVersion, out var loc) && v < loc));
        var enAvance = joignables.Count(r => Version.TryParse(r.Version, out var v)
                                          && Version.TryParse(ConsoleVersion, out var loc) && v > loc);

        var versions = enAvance > 0
            ? Lang.T($" ⚠ {enAvance} poste(s) plus récent(s) que cette console ({ConsoleVersion}) — c'est ELLE qu'il faut mettre à jour.", $" ⚠ {enAvance} machine(s) newer than this console ({ConsoleVersion}) — it is THE CONSOLE that needs updating.")
            : enRetard > 0
                ? Lang.T($" ⬆ {enRetard} poste(s) à mettre à jour vers la {ConsoleVersion}.", $" ⬆ {enRetard} machine(s) to update to {ConsoleVersion}.")
                : joignables.Count > 0 ? Lang.T($" Tous les postes joignables sont en {ConsoleVersion}.", $" All reachable machines are on {ConsoleVersion}.") : "";

        TxtStatus.Text = Lang.T($"Actualisé à {DateTime.Now:HH:mm:ss} — {joignables.Count}/{_machines.Count} machine(s) joignable(s).", $"Refreshed at {DateTime.Now:HH:mm:ss} — {joignables.Count}/{_machines.Count} machine(s) reachable.") + versions + archivage;
    }

    /// <summary>Génère et ouvre le rapport HTML consolidé du parc.</summary>
    private async void BtnParkReport_Click(object sender, RoutedEventArgs e)
    {
        if (_machines.Count == 0)
        {
            MessageBox.Show(this, Lang.T("Aucune machine enregistrée. Ajoute d'abord tes postes clients.", "No machine registered. Add your client machines first."),
                "FaultTracePC", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        try
        {
            // On repart d'un état frais : un rapport doit refléter l'instant présent.
            TxtStatus.Text = Lang.T("Interrogation des machines pour le rapport…", "Querying the machines for the report…");
            await RefreshAllAsync();

            var lines = _machines.Select(m =>
            {
                _lastResults.TryGetValue(m, out var r);
                var alerts = r?.Alerts ?? new List<PreventiveAlert>();
                // Constaté le 12/11/2026 dans le rapport du parc : « Processor temperature
                // high: 100 °C » dans un rapport en français. Le service tourne sous le
                // compte SYSTEM, dont la langue n'est pas celle de l'utilisateur (point 86) :
                // le titre reçu doit être réécrit dans la langue de la console, comme le
                // fait déjà la fenêtre « Historique des alertes ».
                AlertCatalog.LocalizeAll(alerts);
                var latest = alerts.OrderByDescending(a => a.Time).FirstOrDefault();
                return new ParkReportGenerator.MachineLine
                {
                    Name = m.Name,
                    Host = $"{m.Host}:{m.Port}",
                    Reachable = r?.Ok ?? false,
                    MonitoringActive = r?.Active ?? false,
                    Error = r?.Error ?? Lang.T("non interrogée", "not queried"),
                    LastSample = r?.Last?.Time,
                    CpuLoad = r?.Last?.CpuLoad,
                    CpuTemp = r?.Last?.CpuTemp,
                    GpuTemp = r?.Last?.GpuTemp,
                    MemPct = r?.Last?.MemPct,
                    TopProcesses = r?.Last?.TopProcesses ?? "",
                    CriticalAlerts = alerts.Count(a => a.Level == "crit"),
                    WarningAlerts = alerts.Count(a => a.Level != "crit"),
                    LastAlert = latest is null ? "" : $"{Lang.ShortDateMinute(latest.Time)} — {latest.Title}",
                };
            }).ToList();

            // Comparateur de parc : on rapatrie le résumé du dernier scan de chaque
            // poste joignable. C'est la seule information qui permette de corréler —
            // les relevés temps réel disent l'état, pas l'inventaire.
            TxtStatus.Text = Lang.T("Récupération des résumés d'analyse pour la comparaison…", "Fetching the analysis summaries for the comparison…");
            var summaries = new List<Core.Analysis.ParkComparator.MachineSummary>();
            // Point 97 : chaque poste qui reste hors de la comparaison est noté avec
            // sa raison, et le rapport les nomme. Avant, ils disparaissaient sans
            // trace, et un poste jamais analysé était compté « version antérieure ».
            var nonCompares = new List<Core.Analysis.ParkComparator.PosteNonCompare>();
            var ignoresFormat = 0;
            foreach (var m in _machines)
            {
                try
                {
                    using var req = SignedRequest(m, HttpMethod.Get, "/api/summary");
                    if (req is null)
                    {
                        nonCompares.Add(new(m.Name, Core.Analysis.ParkComparator.MotifAbsence.SecretAbsent));
                        continue;
                    }
                    using var resp = await Http.SendAsync(req);
                    if (!resp.IsSuccessStatusCode)
                    {
                        nonCompares.Add(new(m.Name, Core.Analysis.ParkComparator.MotifAbsence.Refuse));
                        continue;
                    }
                    var json = await resp.Content.ReadAsStringAsync();
                    // LireReponse() plutôt qu'une désérialisation directe : un poste
                    // resté en 1.3 renvoie un résumé sans tampon de format. Le lire
                    // comme s'il était à jour produirait une comparaison fausse, ce
                    // qui est pire qu'un poste absent du tableau.
                    var (sum, motif) = Core.Analysis.ParkComparator.LireReponse(json);
                    if (sum is not null)
                        summaries.Add(new Core.Analysis.ParkComparator.MachineSummary(m.Name, sum));
                    else
                    {
                        nonCompares.Add(new(m.Name, motif ?? Core.Analysis.ParkComparator.MotifAbsence.Illisible));
                        if (motif == Core.Analysis.ParkComparator.MotifAbsence.FormatIncompatible) ignoresFormat++;
                    }
                }
                catch
                {
                    nonCompares.Add(new(m.Name, Core.Analysis.ParkComparator.MotifAbsence.Injoignable));
                }
            }

            var comparison = Core.Analysis.ParkComparator.Analyze(summaries);
            comparison.NonCompares.AddRange(nonCompares);
            var path = ParkReportGenerator.WriteToDisk(lines, comparison);
            Process.Start(new ProcessStartInfo(path) { UseShellExecute = true });
            TxtStatus.Text = Lang.T($"Rapport du parc généré : {path}", $"Fleet report generated: {path}")
                + (ignoresFormat > 0
                    ? Lang.T($" — {ignoresFormat} poste(s) écarté(s) : résumé produit par une version antérieure, à mettre à jour.",
                             $" — {ignoresFormat} machine(s) left out: summary produced by an earlier version, to be updated.")
                    : "");
        }
        catch (Exception ex)
        {
            TxtStatus.Text = Lang.T("Échec de la génération du rapport : ", "Report generation failed: ") + ex.Message;
        }
    }

    private sealed record QueryResult(ParkMachine Machine, bool Ok, bool Active, FlightSample? Last, string Error)
    {
        /// <summary>Alertes préventives récupérées lors de la même interrogation.</summary>
        public List<PreventiveAlert> Alerts { get; init; } = new();

        /// <summary>
        /// Explication longue, montrée au survol de la ligne. La colonne « État »
        /// fait 150 pixels : une phrase qui dit vraiment quoi faire n'y tient pas,
        /// et la tronquer reviendrait à ne rien dire.
        /// </summary>
        public string Aide { get; init; } = "";

        /// <summary>
        /// Version du poste, telle qu'il l'annonce. Vide si le client est antérieur
        /// à la 1.2.2 : le champ n'existait pas, ce n'est pas une erreur.
        /// </summary>
        public string Version { get; init; } = "";
    }

    /// <summary>
    /// Construit une requête signée : le token sert de clé HMAC et ne quitte
    /// jamais cette machine — seule la signature circule.
    /// </summary>
    private HttpRequestMessage? SignedRequest(ParkMachine m, HttpMethod method, string path, string query = "")
    {
        if (JetonDe(m) is not { } jeton) return null;

        var host = m.Host.Trim().Trim('/');
        var url = $"http://{host}:{m.Port}{path}" + (query.Length > 0 ? "?" + query : "");
        var req = new HttpRequestMessage(method, url);
        foreach (var (name, value) in RemoteConfig.BuildAuthHeaders(jeton, method.Method, path, query))
            req.Headers.Add(name, value);
        return req;
    }

    private async Task<QueryResult> QueryAsync(ParkMachine m)
    {
        // Ni jeton inscrit ni secret maître : le dire franchement. Signer avec une
        // chaîne vide produirait un « refusé » que personne ne saurait interpréter.
        if (SignedRequest(m, HttpMethod.Get, "/api/status") is not { } premiere)
            return new(m, false, false, null,
                Lang.T("secret maître absent", "master secret missing"));

        try
        {
            using var req = premiere;
            using var resp = await Http.SendAsync(req);
            if (!resp.IsSuccessStatusCode)
            {
                if (resp.StatusCode != System.Net.HttpStatusCode.Forbidden)
                    return new(m, false, false, null, $"HTTP {(int)resp.StatusCode}");

                // LE SERVICE RÉPOND « 403 » POUR DEUX RAISONS TRÈS DIFFÉRENTES —
                // adresse source refusée, ou signature refusée — et il répond la
                // même chose dans les deux cas, délibérément : en dire plus à un
                // appelant non authentifié, ce serait le renseigner. La console ne
                // peut donc pas trancher. Elle nomme les causes, dans l'ordre où
                // elles se produisent en vrai, plutôt que d'en désigner une seule.
                return new(m, false, false, null, Lang.T("refusé (403)", "refused (403)"))
                {
                    Aide = Lang.T(
                        "Le poste répond mais refuse la requête. Quatre causes possibles, de la plus fréquente à la plus rare :\n\n"
                      + "1. LE SECRET MAÎTRE de cette console n'est pas celui avec lequel le poste a été configuré. C'est le cas le plus courant : le jeton se calcule à partir du secret, les deux doivent être identiques au caractère près.\n\n"
                      + "2. LE NOM ne correspond pas. Le jeton se calcule aussi à partir du nom Windows du poste : un libellé de fantaisie dans la colonne « Machine » produit exactement ce refus. La casse, elle, n'a pas d'importance.\n\n"
                      + "3. L'ADRESSE SOURCE est refusée. Le service n'accepte que la boucle locale et les plages privées (10.0.0.0/8, 172.16.0.0/12, 192.168.0.0/16). ATTENTION : l'adresse que le poste voit n'est pas forcément celle que cette console croit avoir — un pare-feu peut la traduire en chemin. Seul le poste le sait, et il l'écrit : C:\\ProgramData\\FaultTracePC\\erreurs.log.\n\n"
                      + "4. LES HORLOGES sont décalées de plus de 5 minutes entre cette console et le poste.",

                        "The computer answers but refuses the request. Four possible causes, from the most frequent to the rarest:\n\n"
                      + "1. THE MASTER SECRET of this console is not the one the computer was configured with. This is the most common case: the token is derived from the secret, and both must match character for character.\n\n"
                      + "2. THE NAME does not match. The token is also derived from the computer's Windows name: a made-up label in the “Machine” column produces exactly this refusal. Case, however, does not matter.\n\n"
                      + "3. THE SOURCE ADDRESS is refused. The service accepts only loopback and the private ranges (10.0.0.0/8, 172.16.0.0/12, 192.168.0.0/16). BEWARE: the address the computer sees is not necessarily the one this console believes it has — a firewall may translate it on the way. Only the computer knows, and it writes it down: C:\\ProgramData\\FaultTracePC\\erreurs.log.\n\n"
                      + "4. THE CLOCKS differ by more than 5 minutes between this console and the computer."),
                };
            }

            using var doc = JsonDocument.Parse(await resp.Content.ReadAsStringAsync());
            bool active = doc.RootElement.TryGetProperty("active", out var a) && a.GetBoolean();
            FlightSample? last = null;
            if (doc.RootElement.TryGetProperty("lastSample", out var ls) && ls.ValueKind == JsonValueKind.Object)
                last = ls.Deserialize<FlightSample>();

            // Champ apparu en 1.2.2 : absent chez les clients antérieurs, ce qui est
            // une information en soi (« ce poste est en retard ») et non une panne.
            var version = doc.RootElement.TryGetProperty("version", out var v) && v.ValueKind == JsonValueKind.String
                ? v.GetString() ?? "" : "";

            // Alertes préventives des 7 derniers jours (best effort : une machine
            // avec un service ancien n'expose pas encore cet endpoint).
            var alerts = new List<PreventiveAlert>();
            try
            {
                using var alertReq = SignedRequest(m, HttpMethod.Get, "/api/alerts", "days=7");
                if (alertReq is null) throw new InvalidOperationException();
                using var alertResp = await Http.SendAsync(alertReq);
                if (alertResp.IsSuccessStatusCode)
                    alerts = JsonSerializer.Deserialize<List<PreventiveAlert>>(
                        await alertResp.Content.ReadAsStringAsync()) ?? new();
            }
            catch { }

            return new(m, true, active, last, "") { Alerts = alerts, Version = version };
        }
        catch (Exception ex)
        {
            // DEUX ÉCHECS QUI N'ONT RIEN À VOIR, et c'est voulu.
            //
            //   · « délai dépassé »  — le délai d'attente a expiré. On a donc
            //     trouvé où frapper, on a frappé, et personne n'a répondu dans les
            //     quatre secondes. Le poste est éteint, muet, ou filtré.
            //
            //   · « injoignable »    — tout le reste, et en pratique surtout la
            //     résolution du nom qui échoue : on n'a même pas su OÙ frapper.
            //
            // Constaté le 20/09/2026 par l'auteur, VPN coupé : dans la même liste,
            // les postes enregistrés avec une ADRESSE affichaient « délai dépassé »
            // et ceux enregistrés avec leur NOM affichaient « injoignable ». Ce
            // n'est pas une incohérence : sans VPN, une adresse se tente jusqu'au
            // délai, un nom ne se résout pas du tout.
            //
            // LES DEUX MOTS DISAIENT LA VÉRITÉ SANS QUE PERSONNE PUISSE LA LIRE.
            // Deux mots de deux syllabes se lisent tous les deux « ça ne répond
            // pas ». Le survol dit donc ce que chacun veut dire ET quoi vérifier —
            // et les listes sont volontairement différentes, parce qu'il n'y a
            // AUCUN recouvrement entre les deux pannes : chercher le pare-feu d'un
            // poste dont on n'a pas su résoudre le nom, c'est chercher au mauvais
            // endroit.
            bool delai = ex is TaskCanceledException;

            return new(m, false, false, null,
                       delai ? Lang.T("délai dépassé", "timed out") : Lang.T("injoignable", "unreachable"))
            {
                Aide = delai
                    ? Lang.T(
                        "DÉLAI DÉPASSÉ — l'adresse a été trouvée, la console a frappé, et rien n'a répondu en 4 secondes.\n\n"
                      + "Ce n'est donc NI le nom, NI le jeton, NI le secret maître : la console n'est pas allée jusque-là.\n\n"
                      + "À vérifier, dans cet ordre :\n"
                      + "1. Le poste est-il allumé ?\n"
                      + "2. Le service de surveillance FaultTracePC y tourne-t-il ? Le mode parc doit avoir été activé sur ce poste.\n"
                      + "3. Son pare-feu laisse-t-il entrer le port indiqué dans la colonne « Hôte » ?\n"
                      + "4. Ce poste est-il sur un réseau joignable depuis cette machine en ce moment ? Hors du réseau de l'établissement, il faut le VPN.",

                        "TIMED OUT — the address was found, the console knocked, and nothing answered within 4 seconds.\n\n"
                      + "So it is NEITHER the name, NOR the token, NOR the master secret: the console never got that far.\n\n"
                      + "To check, in this order:\n"
                      + "1. Is the computer switched on?\n"
                      + "2. Is the FaultTracePC monitoring service running on it? Fleet mode must have been enabled on that computer.\n"
                      + "3. Does its firewall allow the port shown in the “Host” column?\n"
                      + "4. Is that computer on a network reachable from here right now? Outside the site network, the VPN is required.")

                    : Lang.T(
                        "INJOIGNABLE — la console n'a même pas su OÙ frapper : le nom n'a pas pu être traduit en adresse, ou aucune route ne mène à l'adresse indiquée.\n\n"
                      + "Ce n'est donc NI le jeton, NI le secret maître, NI le pare-feu du poste : aucune connexion n'a été tentée.\n\n"
                      + "À vérifier, dans cet ordre :\n"
                      + "1. Le nom écrit dans la colonne « Hôte » est-il exact ?\n"
                      + "2. Le serveur DNS du domaine est-il joignable ? Hors du réseau de l'établissement et sans VPN, un nom de poste ne se résout pas — et c'est la cause la plus fréquente de ce message.\n"
                      + "3. Si tu as inscrit une ADRESSE plutôt qu'un nom : est-elle encore la bonne ? En DHCP, elle change. Le nom est préférable, précisément pour cette raison.",

                        "UNREACHABLE — the console did not even know WHERE to knock: the name could not be turned into an address, or no route leads to the address given.\n\n"
                      + "So it is NEITHER the token, NOR the master secret, NOR the computer's firewall: no connection was ever attempted.\n\n"
                      + "To check, in this order:\n"
                      + "1. Is the name in the “Host” column correct?\n"
                      + "2. Is the domain DNS server reachable? Outside the site network and without the VPN a computer name cannot be resolved — and that is the most frequent cause of this message.\n"
                      + "3. If you entered an ADDRESS rather than a name: is it still the right one? With DHCP it changes. The name is preferable, for exactly that reason."),
            };
        }
    }

    // ------------------------------------------------------------------
    // Affichage
    // ------------------------------------------------------------------

    public sealed class Row
    {
        public string Name { get; set; } = "";
        public string Host { get; set; } = "";
        public string Etat { get; set; } = "";
        public string DernierReleve { get; set; } = "";

        /// <summary>Point 121 — la date du relevé, pour trier « Dernier relevé » comme une date et non comme le texte « 12/11 08:27 ».</summary>
        public DateTime? DernierReleveTri { get; set; }
        public string Cpu { get; set; } = "";
        public string TempCpu { get; set; } = "";
        public string TempGpu { get; set; } = "";
        public string Ram { get; set; } = "";
        public string Top { get; set; } = "";

        /// <summary>Version du poste, comparée à celle de cette console.</summary>
        public string Version { get; set; } = "";

        /// <summary>Explication longue montrée au survol de la ligne.</summary>
        public string Aide { get; set; } = "";

        /// <summary>
        /// Alertes archivées sur 90 jours — point 43. Un TEXTE et pas un nombre :
        /// la colonne doit pouvoir écrire « — » quand il n'y a rien, et rappeler
        /// entre parenthèses combien étaient critiques.
        /// </summary>
        public string Alertes90 { get; set; } = "—";
    }

    /// <summary>Version de cette console — la référence à laquelle les postes sont comparés.</summary>
    private static string ConsoleVersion => UpdateChecker.CurrentVersion.ToString(3);

    /// <summary>
    /// Compare la version d'un poste à celle de la console.
    ///
    /// Volontairement symétrique : c'est parfois la CONSOLE qui est en retard, et
    /// une colonne qui ne saurait dire que « le poste est vieux » ferait mettre à
    /// jour la mauvaise machine — exactement la question qu'on se pose devant un parc.
    /// </summary>
    private static string DescribeVersion(QueryResult? r) =>
        VersionDuPoste.Decrire(r is { Ok: true }, r?.Version, ConsoleVersion);   // point 100 : voir Core/VersionDuPoste.cs

    private void RenderRows(Dictionary<ParkMachine, QueryResult>? results)
    {
        LvMachines.ItemsSource = _machines.Select(m =>
        {
            var r = results is not null && results.TryGetValue(m, out var q) ? q : null;

            var etat = r is null ? Lang.T("— pas encore interrogée", "— not queried yet")
                     : !r.Ok ? $"🔴 {r.Error}"
                     : r.Active ? Lang.T("🟢 surveillance active", "🟢 monitoring active")
                     : Lang.T("🟠 joignable, surveillance arrêtée", "🟠 reachable, monitoring stopped");

            return new Row
            {
                Name = m.Name,
                Host = $"{m.Host}:{m.Port}",
                // La colonne reste courte ; c'est « etat » qui est repris au survol
                // quand il n'y a pas d'explication plus longue à donner.
                Etat = r is null ? "—" : etat,
                DernierReleve = r?.Last?.Time is { } rt ? Lang.ShortDateSecond(rt) : "",
                DernierReleveTri = r?.Last?.Time,
                Cpu = r?.Last?.CpuLoad?.ToString("0.#") ?? "",
                TempCpu = r?.Last?.CpuTemp is { } ct ? $"{ct:0.#} °C" : "",
                TempGpu = r?.Last?.GpuTemp is { } gt ? $"{gt:0.#} °C" : "",
                Ram = r?.Last?.MemPct?.ToString("0.#") ?? "",
                Top = r?.Last?.TopProcesses ?? "",
                Version = DescribeVersion(r),
                Alertes90 = LibelleAlertes90(m.Name),
                // LE SURVOL N'EST JAMAIS VIDE. À défaut d'explication particulière,
                // il reprend l'état complet — la colonne est étroite, et une bulle
                // d'aide vide est une petite boîte blanche qui n'apprend rien.
                Aide = !string.IsNullOrEmpty(r?.Aide) ? r!.Aide : etat,
            };
        }).ToList();
        _triMachines?.Appliquer(); // point 121 : le tri choisi tient après chaque actualisation
    }

    // ------------------------------------------------------------------
    // Rapport distant
    // ------------------------------------------------------------------

    /// <summary>
    /// Point 15, lot 1-b2 — l'avertissement « le poste contactera Internet » reste visible
    /// à côté de la case tant qu'elle est cochée : il se lit sans clic de plus.
    /// </summary>
    private void ChkWingetDistant_Changed(object sender, RoutedEventArgs e) =>
        TxtWingetInternet.Visibility = ChkWingetDistant.IsChecked == true ? Visibility.Visible : Visibility.Collapsed;

    /// <summary>
    /// Déclenche un scan complet sur la machine sélectionnée puis rapatrie et ouvre
    /// son rapport HTML — le « diagnostic sans se déplacer ».
    /// </summary>
    private async void BtnRemoteScan_Click(object sender, RoutedEventArgs e)
    {
        // Point 93 : cette action vise UN poste — voir UnSeulPoste().
        if (UnSeulPoste() is not Row row) return;
        var machine = _machines.FirstOrDefault(m => m.Name == row.Name && $"{m.Host}:{m.Port}" == row.Host);
        if (machine is null) return;

        // Point 15, lot 1-b2 : lue UNE fois, avant la confirmation — la demande envoyée
        // est celle que la confirmation a annoncée, même si la case change entre-temps.
        bool winget = ChkWingetDistant.IsChecked == true;
        if (MessageBox.Show(this,
                Lang.T($"Lancer un diagnostic complet sur {machine.Name} ?\n\n", $"Run a full diagnosis on {machine.Name}?\n\n") +
                Lang.T("Le scan s'exécute sur la machine distante (période 30 jours, analyse des dumps comprise) ", "The scan runs on the remote machine (30-day period, dump analysis included) ") +
                Lang.T("et peut prendre plusieurs minutes ; son rapport s'ouvrira automatiquement ici.", "and can take several minutes; its report will open here automatically.") +
                L.ParkRemoteScanDeepLine +
                (winget ? L.ParkRemoteScanWingetLine : ""),
                "FaultTracePC", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
            return;

        if (SansJeton(machine)) return;

        BtnRemoteScan.IsEnabled = false;
        try
        {
            TxtStatus.Text = Lang.T($"🩺 Diagnostic en cours sur {machine.Name}… (plusieurs minutes possibles, ne pas fermer cette fenêtre)", $"🩺 Diagnosis running on {machine.Name}… (may take several minutes, do not close this window)");
            using var req = SignedRequest(machine, HttpMethod.Post, "/api/scan", ParkProtocol.ScanQuery(30, Lang.Current, winget))!;
            using var resp = await ScanHttp.SendAsync(req);

            if ((int)resp.StatusCode == 429)
            {
                TxtStatus.Text = Lang.T($"{machine.Name} : un diagnostic est déjà en cours — réessaie dans quelques minutes.", $"{machine.Name}: a diagnosis is already running — try again in a few minutes.");
                return;
            }
            resp.EnsureSuccessStatusCode();
            var res = ParkProtocol.ReadScanResponse(await resp.Content.ReadAsStringAsync());
            if (!res.Ok)
            {
                // Le motif vient du poste : il est donc écrit dans la langue du
                // poste, et on le présente comme tel plutôt que de le faire passer
                // pour une phrase de la console.
                TxtStatus.Text = Lang.T($"{machine.Name} : échec du scan distant — ", $"{machine.Name}: remote scan failed — ") +
                    (string.IsNullOrWhiteSpace(res.Error) ? Lang.T("réponse inexploitable", "unusable response") : res.Error);
                return;
            }

            await DownloadAndOpenReportAsync(machine, res.ReportName);
            TxtStatus.Text = Lang.T($"✅ Diagnostic de {machine.Name} terminé — ", $"✅ Diagnosis of {machine.Name} complete — ") + (res.Level is { } niveau
                // Poste à jour : la phrase est écrite ICI, dans la langue de la console.
                ? niveau.Sentence(res.Critical, res.Warnings)
                // Poste antérieur à la 1.3.0 : il n'envoie pas de code, on affiche sa
                // phrase telle quelle. La retraduire serait inventer.
                : string.IsNullOrWhiteSpace(res.RemoteSentence) ? Lang.T("voir le rapport", "see the report") : res.RemoteSentence);
        }
        catch (Exception ex)
        {
            TxtStatus.Text = Lang.T($"Échec du diagnostic distant : {(ex is TaskCanceledException ? "délai dépassé" : ex.Message)}",
                                     $"Remote diagnosis failed: {(ex is TaskCanceledException ? "timed out" : ex.Message)}");
        }
        finally
        {
            BtnRemoteScan.IsEnabled = true;
        }
    }

    /// <summary>
    /// POINT 15, ÉTAPE 2-c — par le NOM WINDOWS du poste, pas son adresse : la gestion à distance d'un
    /// domaine refuse une adresse. Le jeton de supervision ne sert pas ici.
    /// </summary>
    private void BtnLogiciels_Click(object sender, RoutedEventArgs e)
    {
        if (UnSeulPoste() is { } row) LogicielsWindow.Ouvrir(row.Name);
    }

    private async Task DownloadAndOpenReportAsync(ParkMachine machine, string name)
    {
        if (SansJeton(machine)) return;

        var query = $"name={Uri.EscapeDataString(name)}";
        using var dlReq = SignedRequest(machine, HttpMethod.Get, "/api/reports/download", query)!;
        // Client à long délai : un rapport volumineux sur une liaison lente
        // dépasserait les 4 secondes du client d'interrogation d'état.
        using var dlResp = await ScanHttp.SendAsync(dlReq);
        dlResp.EnsureSuccessStatusCode();
        var safeName = string.Concat($"{machine.Name}_{name}"
            .Select(c => Path.GetInvalidFileNameChars().Contains(c) ? '_' : c));
        var tmp = Path.Combine(Path.GetTempPath(), safeName);
        await File.WriteAllTextAsync(tmp, await dlResp.Content.ReadAsStringAsync());
        Process.Start(new ProcessStartInfo(tmp) { UseShellExecute = true });
    }

    private async void BtnOpenReport_Click(object sender, RoutedEventArgs e)
    {
        // Point 93 : cette action vise UN poste — voir UnSeulPoste().
        if (UnSeulPoste() is not Row row) return;
        var machine = _machines.FirstOrDefault(m => m.Name == row.Name && $"{m.Host}:{m.Port}" == row.Host);
        if (machine is null) return;
        if (SansJeton(machine)) return;

        try
        {
            TxtStatus.Text = Lang.T($"Récupération du dernier rapport de {machine.Name}…", $"Fetching the last report from {machine.Name}…");
            using var listReq = SignedRequest(machine, HttpMethod.Get, "/api/reports")!;
            using var listResp = await Http.SendAsync(listReq);
            listResp.EnsureSuccessStatusCode();
            using var doc = JsonDocument.Parse(await listResp.Content.ReadAsStringAsync());
            var first = doc.RootElement.EnumerateArray().FirstOrDefault();
            if (first.ValueKind != JsonValueKind.Object)
            {
                TxtStatus.Text = Lang.T($"{machine.Name} : aucun rapport partagé (lancer un scan sur cette machine).", $"{machine.Name}: no shared report (run a scan on that machine).");
                return;
            }
            var name = first.GetProperty("name").GetString()!;

            await DownloadAndOpenReportAsync(machine, name);
            TxtStatus.Text = Lang.T($"Rapport {name} de {machine.Name} ouvert.", $"Report {name} from {machine.Name} opened.");
        }
        catch (Exception ex)
        {
            TxtStatus.Text = Lang.T($"Échec : {ex.Message}", $"Failed: {ex.Message}");
        }
    }
}

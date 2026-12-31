using System.ComponentModel;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using FaultTracePC.Core;
using FaultTracePC.Core.Collectors;
using FaultTracePC.Winget;

namespace FaultTracePC.App;

/// <summary>
/// POINT 15, ÉTAPE 2-b — mettre à jour les logiciels de CE poste : une case par logiciel, rien de
/// coché au départ, « Tout cocher » pour tout prendre (demande de l'auteur du 26/12/2026).
///
/// La fenêtre ne décide de rien : <see cref="LigneLogiciel"/> dit ce qui peut être coché,
/// <see cref="PlanMisesAJour"/> refait le tri juste avant de lancer, et les deux sont testés.
///
/// SANS FENÊTRE PROPRIÉTAIRE, volontairement : WPF ferme les fenêtres possédées avec leur
/// propriétaire sans leur laisser refuser. Fermer la boîte à outils aurait donc fait disparaître
/// cette fenêtre au milieu d'une installation.
///
/// Le moteur winget tourne dans des Task.Run (appartement MTA), jamais sur le fil de l'interface.
/// </summary>
public partial class LogicielsWindow : Window
{
    private readonly TriParEnTete _tri;
    private List<Ligne> _lignes = new();
    private IReadOnlyList<LogicielWinget> _vus = Array.Empty<LogicielWinget>();

    /// <summary>Null : winget n'a pas pu les dire.</summary>
    private IReadOnlyCollection<string>? _epingles = Array.Empty<string>();

    /// <summary>Non nul pendant une mise à jour.</summary>
    private CancellationTokenSource? _arret;
    private bool _occupe;

    public LogicielsWindow()
    {
        InitializeComponent();
        _tri = new TriParEnTete(LvLogiciels);
    }

    /// <summary>Une seule fenêtre à la fois : deux listes lanceraient deux installateurs ensemble.</summary>
    public static void Ouvrir()
    {
        var fenetre = Application.Current.Windows.OfType<LogicielsWindow>().FirstOrDefault();
        if (fenetre is null)
        {
            new LogicielsWindow().Show();
            return;
        }
        if (fenetre.WindowState == WindowState.Minimized) fenetre.WindowState = WindowState.Normal;
        fenetre.Activate();
    }

    /// <summary>Vrai pendant une installation : FaultTracePC ne doit pas s'arrêter maintenant.</summary>
    public static bool MiseAJourEnCours =>
        Application.Current.Windows.OfType<LogicielsWindow>().Any(f => f._arret is not null);

    // ------------------------------------------------------------------ une ligne

    public sealed class Ligne : INotifyPropertyChanged
    {
        private LigneLogiciel _logiciel;
        private ResultatMiseAJour? _resultat;
        private string? _etape;
        private bool _coche;

        public Ligne(LigneLogiciel logiciel) => _logiciel = logiciel;

        public LigneLogiciel Logiciel
        {
            get => _logiciel;
            set { _logiciel = value; if (!Cochable) _coche = false; ToutAChange(); }
        }

        /// <summary>Reste affiché jusqu'à la prochaine recherche.</summary>
        public ResultatMiseAJour? Resultat
        {
            get => _resultat;
            set { _resultat = value; _etape = null; ToutAChange(); }
        }

        /// <summary>« téléchargement… », pendant que ce logiciel est traité.</summary>
        public string? Etape
        {
            get => _etape;
            set { _etape = value; ToutAChange(); }
        }

        public bool Coche
        {
            get => _coche;
            set { if (_coche != value && (Cochable || !value)) { _coche = value; ToutAChange(); } }
        }

        public bool Cochable => _logiciel.Motif is null;
        public string Nom => _logiciel.Nom;
        public string Installee => _logiciel.VersionInconnue ? Lang.T("inconnue", "unknown") : _logiciel.VersionInstallee;
        public string Nouvelle => _logiciel.EnRetard ? _logiciel.VersionDisponible ?? "—" : "—";

        public string Etendue => _logiciel.Etendue switch
        {
            EtendueInstallation.Machine => Lang.T("tout le poste", "whole machine"),
            EtendueInstallation.Utilisateur => Lang.T("ce compte", "this account"),
            _ => Lang.T("non précisé", "not stated"),
        };

        public string Etat =>
            _etape ?? (
            // La nouvelle version est déjà dans la colonne « Installée ».
            _resultat is { Issue: IssueMiseAJour.Reussie, RedemarrageDemande: false } ok
                ? Lang.T($"mis à jour (avant : {ok.VersionAvant})", $"updated (before: {ok.VersionAvant})")
            : _resultat is { } r ? PlanMisesAJour.PhraseSansNom(r)
            : _logiciel.Motif is { } m ? PlanMisesAJour.Phrase(m)
            : string.IsNullOrWhiteSpace(_logiciel.Choix?.Parametres) ? ""
            : Lang.T("paramètres particuliers", "custom arguments"));

        public string Infobulle => Etat.Length == 0 ? _logiciel.Identifiant : _logiciel.Identifiant + "\n" + Etat;

        public string Aspect =>
            _etape is not null ? ""
            : _resultat is { } r ? r.Issue is IssueMiseAJour.Reussie or IssueMiseAJour.DejaAJour ? "Reussi"
                                 : r is { Issue: IssueMiseAJour.SansEffet, RedemarrageDemande: true } or { Issue: IssueMiseAJour.NonLancee } ? ""
                                 : "Echec"
            : Cochable ? "" : "Ecarte";

        public event PropertyChangedEventHandler? PropertyChanged;
        private void ToutAChange() => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(null));
    }

    // ------------------------------------------------------------------ recherche

    private async void BtnChercher_Click(object sender, RoutedEventArgs e)
    {
        if (_occupe) return;

        // Avant de contacter Internet : sans les exclusions, rien ne pourrait être proposé.
        if (LireLesChoix() is not { } choix) return;

        Occuper(true, Lang.T("Recherche en cours auprès de winget…", "Asking winget…"));
        try
        {
            var (vus, (epingles, raison)) = await Task.Run(() => (ListeurWinget.Lister(), WingetCollector.LireEpingles()));
            if (!vus.Reussie)
            {
                Afficher(new(), Array.Empty<LogicielWinget>(), Array.Empty<string>());
                TxtStatut.Text = Lang.T($"winget n'a pas répondu : {vus.Detail}", $"winget did not answer: {vus.Detail}");
                return;
            }
            Afficher(LigneLogiciel.Construire(vus.Logiciels, choix, epingles ?? Array.Empty<string>()).Select(l => new Ligne(l)).ToList(),
                     vus.Logiciels, epingles);
            // La raison avec l'avertissement : sans elle, un bouton grisé ne s'explique pas (essai 2-b).
            if (epingles is null) TxtEpingles.Text = L.SoftPinsUnknown + Lang.T($" Raison : {raison}.", $" Reason: {raison}.");
            DireOuOnEnEst();
        }
        catch (Exception ex)
        {
            ErrorLog.Write("LogicielsWindow.Chercher", ex);
            TxtStatut.Text = Lang.T($"La recherche a échoué : {ex.Message}", $"The search failed: {ex.Message}");
        }
        finally { Occuper(false, null); }
    }

    private void Afficher(List<Ligne> lignes, IReadOnlyList<LogicielWinget> vus, IReadOnlyCollection<string>? epingles)
    {
        foreach (var l in _lignes) l.PropertyChanged -= Ligne_PropertyChanged;
        _lignes = lignes;
        _vus = vus;
        _epingles = epingles;
        foreach (var l in _lignes) l.PropertyChanged += Ligne_PropertyChanged;
        LvLogiciels.ItemsSource = _lignes;
        _tri.Appliquer();
        Filtrer();
        TxtEpingles.Visibility = epingles is null ? Visibility.Visible : Visibility.Collapsed;
    }

    /// <summary>Un logiciel tout juste mis à jour reste visible : son résultat est ce qu'on vient chercher.</summary>
    private void Filtrer()
    {
        if (LvLogiciels.ItemsSource is null) return;
        var tous = ChkTous.IsChecked == true;
        CollectionViewSource.GetDefaultView(LvLogiciels.ItemsSource).Filter =
            o => o is Ligne l && (tous || l.Logiciel.EnRetard || l.Resultat is not null || l.Coche);
    }

    private void DireOuOnEnEst()
    {
        var possibles = _lignes.Count(l => l.Cochable);
        var coches = _lignes.Count(l => l.Coche);
        var ecartes = _lignes.Count(l => l.Logiciel.EnRetard && !l.Cochable);
        TxtStatut.Text =
            (possibles == 0 ? Lang.T("Aucun logiciel à mettre à jour.", "No program to update.")
                : Lang.T($"{possibles} logiciel(s) à mettre à jour, {coches} coché(s).", $"{possibles} program(s) to update, {coches} ticked."))
            + (ecartes == 0 ? "" : Lang.T($" {ecartes} laissé(s) de côté, en gris avec la raison.", $" {ecartes} left out, in grey with the reason."));
    }

    // ------------------------------------------------------------------ cases et réglages

    private void Ligne_PropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (_occupe) return;
        DireOuOnEnEst();
        ActualiserBoutons();
    }

    private void BtnToutCocher_Click(object sender, RoutedEventArgs e) => Cocher(true);
    private void BtnToutDecocher_Click(object sender, RoutedEventArgs e) => Cocher(false);

    private void Cocher(bool coche)
    {
        foreach (var l in _lignes) l.Coche = coche && l.Cochable;
    }

    private void ChkTous_Changed(object sender, RoutedEventArgs e) => Filtrer();

    private void LvLogiciels_SelectionChanged(object sender, SelectionChangedEventArgs e) => ActualiserBoutons();

    private void BtnReglages_Click(object sender, RoutedEventArgs e)
    {
        if (_occupe || LvLogiciels.SelectedItem is not Ligne ligne) return;

        // Relu à chaque fois : un autre administrateur a pu le changer depuis la recherche.
        if (LireLesChoix() is not { } choix) return;
        var fenetre = new ReglagesLogicielWindow(ligne.Logiciel, choix.Pour(ligne.Logiciel.Identifiant)) { Owner = this };
        if (fenetre.ShowDialog() != true || fenetre.Choix is not { } nouveau) return;

        choix.Definir(nouveau);
        if (choix.Enregistrer() is { } erreur)
        {
            MessageBox.Show(this, erreur, "FaultTracePC", MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }
        Reconstruire(choix);
        ActualiserBoutons();
    }

    /// <summary>Remet les lignes d'accord avec les choix et les versions, sans perdre cases ni résultats.</summary>
    private void Reconstruire(ChoixLogiciels choix)
    {
        var parId = LigneLogiciel.Construire(_vus, choix, _epingles ?? Array.Empty<string>())
            .ToDictionary(l => l.Identifiant, StringComparer.OrdinalIgnoreCase);
        foreach (var l in _lignes)
            if (parId.TryGetValue(l.Logiciel.Identifiant, out var nouveau)) l.Logiciel = nouveau;
    }

    private ChoixLogiciels? LireLesChoix()
    {
        var lecture = ChoixLogiciels.Lire();
        if (lecture.Choix is { } choix) return choix;
        MessageBox.Show(this,
            lecture.Erreur + Lang.T("\n\nRien ne sera mis à jour tant qu'il n'est pas lisible : les logiciels marqués « Ne jamais mettre à jour » y sont notés.",
                                    "\n\nNothing will be updated until it can be read: the programs marked “Never update” are listed in it."),
            "FaultTracePC", MessageBoxButton.OK, MessageBoxImage.Error);
        return null;
    }

    // ------------------------------------------------------------------ mise à jour

    private async void BtnInstaller_Click(object sender, RoutedEventArgs e)
    {
        if (_occupe) return;
        if (LireLesChoix() is not { } choix) return;
        Reconstruire(choix); // un logiciel exclu entre-temps se décoche ici, avant la confirmation

        var coches = _lignes.Where(l => l.Coche).Select(l => l.Logiciel.Identifiant).ToList();
        var plan = PlanMisesAJour.Preparer(_vus, coches, choix, _epingles ?? Array.Empty<string>());
        if (plan.AFaire.Count == 0 || !Confirmer(plan)) return;

        using var verrou = VerrouMisesAJour.Prendre();
        if (verrou is null)
        {
            MessageBox.Show(this, VerrouMisesAJour.Occupe, "FaultTracePC", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        var lignes = _lignes.ToDictionary(l => l.Logiciel.Identifiant, StringComparer.OrdinalIgnoreCase);
        // « Invoke », qui attend, et non « BeginInvoke » : après un clic, la suite d'un « await » passe
        // DEVANT les actions mises en file. Le dernier résultat s'affichait donc après le bilan et
        // l'effaçait (constaté à l'essai du 31/12/2026).
        void Interface(Action action) => Dispatcher.Invoke(action);

        _arret = new CancellationTokenSource();
        var arret = _arret.Token;
        var fait = 0;
        Occuper(true, Lang.T("Préparation…", "Preparing…"));
        BtnArreter.IsEnabled = true;
        BtnArreter.Visibility = Visibility.Visible;
        try
        {
            var resultats = await Task.Run(() =>
            {
                var journaux = JournalMisesAJour.Preparer();
                return plan.Executer(
                    // L'arrêt ne vaut qu'entre deux logiciels : couper un installateur en route peut
                    // laisser un logiciel à moitié installé.
                    d => MetteurAJourWinget.MettreAJour(d, journaux,
                        // Sans attendre, elle : winget appelle depuis son propre fil. En retard, elle est ignorée.
                        etape => Dispatcher.BeginInvoke(() => { if (lignes[d.Identifiant].Resultat is null) lignes[d.Identifiant].Etape = Nommer(etape); }),
                        CancellationToken.None),
                    d => Interface(() =>
                    {
                        lignes[d.Identifiant].Resultat = null;
                        lignes[d.Identifiant].Etape = Nommer(EtapeMiseAJour.Attente);
                        LvLogiciels.ScrollIntoView(lignes[d.Identifiant]);
                        fait++;
                        TxtStatut.Text = Lang.T($"Mise à jour {fait} sur {plan.AFaire.Count} : {d.Nom}", $"Update {fait} of {plan.AFaire.Count}: {d.Nom}");
                    }),
                    r =>
                    {
                        JournalMisesAJour.Ecrire(PlanMisesAJour.Phrase(r));
                        Interface(() => lignes[r.Demande.Identifiant].Resultat = r);
                    },
                    arret);
            });

            foreach (var r in resultats)
            {
                _vus = LigneLogiciel.ApresMiseAJour(_vus, r);
                var ligne = lignes[r.Demande.Identifiant];
                ligne.Resultat = r;
                // Ce qui a échoué ou n'a pas été lancé reste coché, pour pouvoir recommencer.
                if (r.Issue is IssueMiseAJour.Reussie or IssueMiseAJour.DejaAJour or IssueMiseAJour.SansEffet) ligne.Coche = false;
            }
            Reconstruire(choix);
            TxtStatut.Text = Bilan(resultats);
        }
        catch (Exception ex)
        {
            ErrorLog.Write("LogicielsWindow.Installer", ex);
            TxtStatut.Text = Lang.T($"La mise à jour s'est arrêtée : {ex.Message}", $"The update stopped: {ex.Message}");
        }
        finally
        {
            _arret.Dispose();
            _arret = null;
            BtnArreter.Visibility = Visibility.Collapsed;
            Occuper(false, null);
        }
    }

    private bool Confirmer(PlanMisesAJour plan)
    {
        const int montres = 20;
        var texte = new StringBuilder();
        texte.AppendLine(Lang.T($"Mettre à jour {plan.AFaire.Count} logiciel(s) ?", $"Update {plan.AFaire.Count} program(s)?")).AppendLine();
        foreach (var d in plan.AFaire.Take(montres))
        {
            var l = PlanMisesAJour.Choisir(_vus, d.Identifiant)!;
            texte.AppendLine($"  • {d.Nom}{Lang.T(" : ", ": ")}{l.VersionInstallee} → {l.VersionDisponible}"
                + (d.Parametres is null ? "" : Lang.T(" (paramètres particuliers)", " (custom arguments)")));
        }
        if (plan.AFaire.Count > montres)
            texte.AppendLine(Lang.T($"  … et {plan.AFaire.Count - montres} autre(s).", $"  … and {plan.AFaire.Count - montres} more."));
        texte.AppendLine()
            .AppendLine(Lang.T("⚠ En continuant, tu ACCEPTES en ton nom les conditions de licence de leurs éditeurs.",
                               "⚠ By continuing, you ACCEPT their vendors' licence terms in your own name."))
            .AppendLine(Lang.T("• Ils seront téléchargés depuis Internet, puis installés l'un après l'autre.",
                               "• They will be downloaded from the Internet, then installed one after the other."))
            .AppendLine(Lang.T("• Enregistre ton travail et ferme ces logiciels : leur installateur peut les fermer sans prévenir.",
                               "• Save your work and close these programs: their installer may close them without warning."))
            .AppendLine(Lang.T("• Si un redémarrage est nécessaire, FaultTracePC le dit et te laisse le faire.",
                               "• If a restart is needed, FaultTracePC says so and leaves it to you."));

        return MessageBox.Show(this, texte.ToString(), "FaultTracePC — confirmation",
            MessageBoxButton.OKCancel, MessageBoxImage.Question, MessageBoxResult.Cancel) == MessageBoxResult.OK;
    }

    private static string Nommer(EtapeMiseAJour etape) => etape switch
    {
        EtapeMiseAJour.Telechargement => Lang.T("téléchargement…", "downloading…"),
        EtapeMiseAJour.Installation => Lang.T("installation…", "installing…"),
        EtapeMiseAJour.Finition => Lang.T("finition…", "finishing…"),
        _ => Lang.T("démarrage…", "starting…"),
    };

    private static string Bilan(IReadOnlyList<ResultatMiseAJour> resultats)
    {
        var reussis = resultats.Count(r => r.Issue == IssueMiseAJour.Reussie);
        return Lang.T($"Terminé : {reussis} mis à jour sur {resultats.Count}.", $"Done: {reussis} updated out of {resultats.Count}.")
            + (reussis == resultats.Count ? "" : Lang.T(" La colonne « État » dit pourquoi pour les autres.", " The “State” column says why for the others."))
            + (resultats.Any(r => r.RedemarrageDemande) ? Lang.T(" ⚠ Redémarre le poste quand tu es prêt.", " ⚠ Restart the machine when you are ready.") : "");
    }

    private void BtnArreter_Click(object sender, RoutedEventArgs e)
    {
        _arret?.Cancel();
        BtnArreter.IsEnabled = false;
        TxtStatut.Text = Lang.T("Arrêt demandé : le logiciel en cours se termine, les suivants ne seront pas lancés.",
                                "Stop requested: the current program finishes, the next ones will not start.");
    }

    private void Fenetre_Closing(object? sender, CancelEventArgs e)
    {
        if (_arret is null) return;
        e.Cancel = true;
        MessageBox.Show(this,
            Lang.T("Une mise à jour est en cours. Attends la fin, ou clique sur « Arrêter après ce logiciel », avant de fermer cette fenêtre.",
                   "An update is in progress. Wait for it to finish, or click “Stop after this program”, before closing this window."),
            "FaultTracePC", MessageBoxButton.OK, MessageBoxImage.Warning);
    }

    // ------------------------------------------------------------------ utilitaires

    private void Occuper(bool occupe, string? statut)
    {
        _occupe = occupe;
        PbTravail.Visibility = occupe ? Visibility.Visible : Visibility.Collapsed;
        BtnChercher.IsEnabled = ChkTous.IsEnabled = !occupe;
        if (statut is not null) TxtStatut.Text = statut;
        ActualiserBoutons();
    }

    private void ActualiserBoutons()
    {
        BtnToutCocher.IsEnabled = !_occupe && _epingles is not null && _lignes.Any(l => l.Cochable);
        BtnToutDecocher.IsEnabled = BtnInstaller.IsEnabled = !_occupe && _lignes.Any(l => l.Coche);
        BtnReglages.IsEnabled = !_occupe && LvLogiciels.SelectedItem is Ligne;
    }
}

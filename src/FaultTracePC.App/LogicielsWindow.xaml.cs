using System.ComponentModel;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using FaultTracePC.Core;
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
/// ÉTAPE 2-c — la même fenêtre sert pour un poste distant, ouverte depuis la console de parc : seule la
/// cible change (<see cref="ICibleLogiciels"/>).
///
/// Le moteur winget tourne dans des Task.Run (appartement MTA), jamais sur le fil de l'interface.
/// </summary>
public partial class LogicielsWindow : Window
{
    private readonly TriParEnTete _tri;
    private readonly ICibleLogiciels _cible;

    /// <summary>Ce que le poste distant a dit à la dernière recherche ; null ou vide pour ce poste-ci.</summary>
    private ChoixLogiciels? _choixDuPoste;
    private bool? _sessionOuverte;

    /// <summary>Ce qui a bloqué ou échoué sur le poste, tenu à jour ici après chaque passage.</summary>
    private IReadOnlyList<EchecRetenu> _echecs = Array.Empty<EchecRetenu>();
    private List<Ligne> _lignes = new();
    private IReadOnlyList<LogicielWinget> _vus = Array.Empty<LogicielWinget>();

    /// <summary>Null : winget n'a pas pu les dire.</summary>
    private IReadOnlyCollection<string>? _epingles = Array.Empty<string>();

    /// <summary>Non nul pendant une mise à jour.</summary>
    private CancellationTokenSource? _arret;
    private bool _occupe;

    private LogicielsWindow(ICibleLogiciels cible)
    {
        _cible = cible;
        InitializeComponent();
        _tri = new TriParEnTete(LvLogiciels);
        if (cible.Poste is not { } poste) return;

        Title += Lang.T(" sur ", " on ") + poste;
        TxtEntete.Text += Lang.T(" sur ", " on ") + poste;
        TxtIntro.Text = L.SoftIntroRemote;
        TxtInternet.Text = L.ParkRemoteWingetInternet;
        TxtDistance.Visibility = BtnStore.Visibility = Visibility.Visible;
    }

    /// <summary>Une seule fenêtre par poste : deux listes lanceraient deux installateurs ensemble.</summary>
    /// <param name="poste">Nom Windows du poste distant ; null pour ce poste-ci.</param>
    public static void Ouvrir(string? poste = null)
    {
        var fenetre = Application.Current.Windows.OfType<LogicielsWindow>()
            .FirstOrDefault(f => string.Equals(f._cible.Poste, poste, StringComparison.OrdinalIgnoreCase));
        if (fenetre is null)
        {
            new LogicielsWindow(poste is null ? new LogicielsDeCePoste() : new LogicielsDUnPosteDistant(poste)).Show();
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
            : _logiciel.ExcluParLePoste ? Lang.T("laissé de côté, marqué « Ne jamais mettre à jour » sur le poste lui-même", "left out, marked “Never update” on the machine itself")
            : _logiciel.Motif is { } m ? PlanMisesAJour.Phrase(m)
            : _logiciel.Echec is { } echec ? EchecsMisesAJour.Phrase(echec)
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

        Occuper(true, _cible.Poste is { } p
            ? Lang.T($"Connexion à {p} et recherche… (moins d'une minute en général)", $"Connecting to {p} and searching… (usually under a minute)")
            : Lang.T("Recherche en cours auprès de winget…", "Asking winget…"));
        try
        {
            var releve = await Task.Run(_cible.Lister);
            _choixDuPoste = releve.DuPoste;
            _sessionOuverte = releve.SessionOuverte;
            _echecs = releve.Echecs ?? Array.Empty<EchecRetenu>();
            if (releve.Vus is not { } vus)
            {
                Afficher(new(), Array.Empty<LogicielWinget>(), Array.Empty<string>());
                TxtStatut.Text = releve.Erreur;
                return;
            }
            Afficher(LigneLogiciel.Construire(vus, choix, releve.Epingles ?? Array.Empty<string>(), _choixDuPoste, _echecs).Select(l => new Ligne(l)).ToList(),
                     vus, releve.Epingles);
            // La raison avec l'avertissement : sans elle, un bouton grisé ne s'explique pas (essai 2-b).
            if (releve.Epingles is null)
                TxtEpingles.Text = L.SoftPinsUnknown + Lang.T($" Raison : {releve.RaisonEpingles}.", $" Reason: {releve.RaisonEpingles}.");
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
        // Ce qui a déjà bloqué ou échoué se coche à la main, pas d'office. Déjà coché à la main : gardé.
        foreach (var l in _lignes) l.Coche = coche && l.Cochable && (l.Logiciel.Echec is null || l.Coche);
    }

    private void ChkTous_Changed(object sender, RoutedEventArgs e) => Filtrer();

    /// <summary>
    /// Cocher une case sélectionne aussi sa ligne. Sans cela, « Réglages du logiciel… » restait grisé
    /// alors qu'on venait de cliquer sur le logiciel (constaté à l'essai du 31/12/2026).
    /// </summary>
    private void LvLogiciels_Click(object sender, RoutedEventArgs e)
    {
        if (e.OriginalSource is CheckBox { DataContext: Ligne ligne }) LvLogiciels.SelectedItem = ligne;
    }

    private void LvLogiciels_SelectionChanged(object sender, SelectionChangedEventArgs e) => ActualiserBoutons();

    private void BtnReglages_Click(object sender, RoutedEventArgs e)
    {
        if (_occupe || LvLogiciels.SelectedItem is not Ligne ligne) return;

        // Relu à chaque fois : un autre administrateur a pu le changer depuis la recherche.
        if (LireLesChoix() is not { } choix) return;
        var fenetre = new ReglagesLogicielWindow(ligne.Logiciel, choix.Pour(ligne.Logiciel.Identifiant), _cible.Poste is not null) { Owner = this };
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
        var parId = LigneLogiciel.Construire(_vus, choix, _epingles ?? Array.Empty<string>(), _choixDuPoste, _echecs)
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
        if (_cible.Poste is not null && (!await RevoirLePoste() || !IsVisible)) return; // fermée entre-temps
        Reconstruire(choix); // un logiciel exclu entre-temps se décoche ici, avant la confirmation

        var coches = _lignes.Where(l => l.Coche).Select(l => l.Logiciel.Identifiant).ToList();
        var plan = PlanMisesAJour.Preparer(_vus, coches,
            _choixDuPoste is null ? choix : ChoixLogiciels.Reunir(choix, _choixDuPoste), _epingles ?? Array.Empty<string>());
        if (plan.AFaire.Count == 0)
        {
            DireOuOnEnEst(); // la liste a changé depuis la recherche : le dire plutôt que ne rien faire
            return;
        }
        if (!Confirmer(plan)) return;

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
            var suivi = new SuiviMisesAJour(
                Commence: id => Interface(() =>
                {
                    if (!lignes.TryGetValue(id, out var ligne)) return;
                    ligne.Resultat = null;
                    ligne.Etape = Nommer(EtapeMiseAJour.Attente);
                    LvLogiciels.ScrollIntoView(ligne);
                    fait++;
                    if (!arret.IsCancellationRequested)
                        TxtStatut.Text = Lang.T($"Mise à jour {fait} sur {plan.AFaire.Count} : {ligne.Nom}", $"Update {fait} of {plan.AFaire.Count}: {ligne.Nom}");
                }),
                // Sans attendre, elle : winget appelle depuis son propre fil. En retard, elle est ignorée.
                Etape: (id, etape) => Dispatcher.BeginInvoke(() =>
                {
                    if (lignes.TryGetValue(id, out var ligne) && ligne.Resultat is null) ligne.Etape = Nommer(etape);
                }),
                Fini: r => Interface(() => { if (lignes.TryGetValue(r.Demande.Identifiant, out var ligne)) ligne.Resultat = r; }));
            var bilan = await Task.Run(() => _cible.Executer(plan, choix, suivi, arret));

            foreach (var r in bilan.Resultats)
            {
                _vus = LigneLogiciel.ApresMiseAJour(_vus, r);
                _echecs = EchecsMisesAJour.Apres(_echecs, r, DateTime.Now);
                if (!lignes.TryGetValue(r.Demande.Identifiant, out var ligne)) continue;
                ligne.Resultat = r;
                // Reste coché ce qui peut mieux se passer tout de suite : pas lancé, réseau coupé, logiciel
                // ouvert. Un échec retenu se décoche, sinon il bloquerait encore la liste suivante.
                if (r.Issue is IssueMiseAJour.Reussie or IssueMiseAJour.DejaAJour or IssueMiseAJour.SansEffet
                    || EchecsMisesAJour.Pour(_echecs, PlanMisesAJour.Choisir(_vus, r.Demande.Identifiant)!) is not null)
                    ligne.Coche = false;
            }
            foreach (var l in lignes.Values) l.Etape = null; // réponse coupée : plus rien n'est « en cours » ici
            Reconstruire(choix);
            // Après, et non avant : le poste a le dernier mot sur ce qu'il a refusé.
            foreach (var refus in bilan.Ecartes)
                if (lignes.TryGetValue(refus.Identifiant, out var ligne)) ligne.Logiciel = ligne.Logiciel with { Motif = refus.Motif };
            TxtStatut.Text = bilan.Erreur is null ? Bilan(bilan.Resultats, bilan.Ecartes.Count)
                : bilan.Resultats.Count == 0 ? bilan.Erreur
                : bilan.Erreur + " " + Bilan(bilan.Resultats, bilan.Ecartes.Count);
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

    /// <summary>
    /// Demande de l'auteur du 31/12/2026 : l'avertissement AVANT de lancer. Une session a pu s'ouvrir
    /// depuis la recherche ; le poste est donc interrogé de nouveau, quelques secondes.
    /// </summary>
    private async Task<bool> RevoirLePoste()
    {
        Occuper(true, Lang.T($"Vérification de {_cible.Poste} avant de lancer…", $"Checking {_cible.Poste} before starting…"));
        try
        {
            var releve = await Task.Run(_cible.Lister);
            if (releve.Vus is not { } vus)
            {
                TxtStatut.Text = releve.Erreur;
                return false;
            }
            (_vus, _choixDuPoste, _sessionOuverte) = (vus, releve.DuPoste, releve.SessionOuverte);
            _echecs = releve.Echecs ?? Array.Empty<EchecRetenu>();
            return true;
        }
        catch (Exception ex)
        {
            ErrorLog.Write("LogicielsWindow.RevoirLePoste", ex);
            TxtStatut.Text = Lang.T($"La vérification a échoué : {ex.Message}", $"The check failed: {ex.Message}");
            return false;
        }
        finally { Occuper(false, null); }
    }

    private bool Confirmer(PlanMisesAJour plan)
    {
        const int montres = 20;
        var texte = new StringBuilder();
        texte.AppendLine(_cible.Poste is { } p
            ? Lang.T($"Mettre à jour {plan.AFaire.Count} logiciel(s) sur {p} ?", $"Update {plan.AFaire.Count} program(s) on {p}?")
            : Lang.T($"Mettre à jour {plan.AFaire.Count} logiciel(s) ?", $"Update {plan.AFaire.Count} program(s)?")).AppendLine();
        if (_cible.Poste is not null)
            texte.AppendLine(_sessionOuverte switch
            {
                true => Lang.T("⚠ QUELQU'UN A UNE SESSION OUVERTE SUR CE POSTE. Préviens-le avant de continuer : il ne verra aucun message, et un logiciel peut se fermer pendant qu'il travaille.",
                               "⚠ SOMEONE HAS AN OPEN SESSION ON THIS MACHINE. Warn them before continuing: they will see no message, and a program may close while they are working."),
                false => Lang.T("Personne n'a de session ouverte sur ce poste en ce moment. Si quelqu'un l'ouvre pendant la mise à jour, il ne verra aucun message.",
                                "Nobody has an open session on this machine right now. Anyone who opens one during the update will see no message."),
                _ => Lang.T("⚠ Impossible de savoir si quelqu'un utilise ce poste. Vérifie avant de continuer : il ne verrait aucun message, et un logiciel peut se fermer pendant qu'il travaille.",
                            "⚠ No way to know whether someone is using this machine. Check before continuing: they would see no message, and a program may close while they are working."),
            }).AppendLine();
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
                               "• They will be downloaded from the Internet, then installed one after the other."));
        if (_cible.Poste is null)
            texte.AppendLine(Lang.T("• Enregistre ton travail et ferme ces logiciels : leur installateur peut les fermer sans prévenir.",
                                    "• Save your work and close these programs: their installer may close them without warning."));
        texte
            .AppendLine(Lang.T("• Si un redémarrage est nécessaire, FaultTracePC le dit et te laisse le faire.",
                               "• If a restart is needed, FaultTracePC says so and leaves it to you."));

        return MessageBox.Show(this, texte.ToString(), "FaultTracePC — confirmation",
            MessageBoxButton.OKCancel,
            _cible.Poste is not null && _sessionOuverte != false ? MessageBoxImage.Warning : MessageBoxImage.Question,
            MessageBoxResult.Cancel) == MessageBoxResult.OK;
    }

    private static string Nommer(EtapeMiseAJour etape) => etape switch
    {
        EtapeMiseAJour.Telechargement => Lang.T("téléchargement…", "downloading…"),
        EtapeMiseAJour.Installation => Lang.T("installation…", "installing…"),
        EtapeMiseAJour.Finition => Lang.T("finition…", "finishing…"),
        _ => Lang.T("démarrage…", "starting…"),
    };

    private string Bilan(IReadOnlyList<ResultatMiseAJour> resultats, int ecartes)
    {
        var reussis = resultats.Count(r => r.Issue == IssueMiseAJour.Reussie);
        var demandes = resultats.Count + ecartes;
        return Lang.T($"Terminé : {reussis} mis à jour sur {demandes}.", $"Done: {reussis} updated out of {demandes}.")
            + (reussis == demandes ? "" : Lang.T(" La colonne « État » dit pourquoi pour les autres.", " The “State” column says why for the others."))
            + (resultats.Any(r => r.RedemarrageDemande) ? _cible.Poste is { } p
                ? Lang.T($" ⚠ {p} doit être redémarré pour finir.", $" ⚠ {p} must be restarted to finish.")
                : Lang.T(" ⚠ Redémarre le poste quand tu es prêt.", " ⚠ Restart the machine when you are ready.") : "");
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

    // ------------------------------------------------------------------ Microsoft Store (1.15.2)

    private async void BtnStore_Click(object sender, RoutedEventArgs e)
    {
        if (_occupe || _cible is not LogicielsDUnPosteDistant distant) return;
        var poste = distant.Poste;
        if (MessageBox.Show(this,
                Lang.T($"Le Microsoft Store de {poste} va mettre à jour ses applications, toutes à la fois : on ne peut pas choisir lesquelles. Une application ouverte peut se fermer : préviens la personne. Si aucune session n'est ouverte, certaines applications ne seront pas mises à jour. Continuer ?",
                       $"The Microsoft Store on {poste} will update its apps, all at once: you cannot choose which ones. An open app may close: warn the person. If nobody is signed in, some apps will not be updated. Continue?"),
                "FaultTracePC — confirmation", MessageBoxButton.OKCancel, MessageBoxImage.Warning, MessageBoxResult.Cancel) != MessageBoxResult.OK) return;

        Occuper(true, Lang.T("Préparation…", "Preparing…"));
        try
        {
            // « Invoke », qui attend : sinon ce message pourrait passer après le résultat et l'effacer.
            var bilan = await Task.Run(() => distant.MettreAJourLeStore(() => Dispatcher.Invoke(() => TxtStatut.Text = StoreDuPoste.DemandeAcceptee)));
            TxtStatut.Text = bilan.Changements is { } c ? StoreDuPoste.Phrase(c, montrees: 8) : bilan.Erreur;
        }
        catch (Exception ex)
        {
            ErrorLog.Write("LogicielsWindow.Store", ex);
            TxtStatut.Text = Lang.T($"La mise à jour s'est arrêtée : {ex.Message}", $"The update stopped: {ex.Message}");
        }
        finally { Occuper(false, null); }
    }

    // ------------------------------------------------------------------ utilitaires

    private void Occuper(bool occupe, string? statut)
    {
        _occupe = occupe;
        PbTravail.Visibility = occupe ? Visibility.Visible : Visibility.Collapsed;
        BtnChercher.IsEnabled = BtnStore.IsEnabled = ChkTous.IsEnabled = !occupe;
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

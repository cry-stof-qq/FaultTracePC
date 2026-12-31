using System.Windows;
using System.Windows.Controls;
using FaultTracePC.Core;

namespace FaultTracePC.App;

/// <summary>
/// POINT 15, ÉTAPE 2-b — ce qu'on retient pour UN logiciel : ne jamais le mettre à jour, et les
/// paramètres donnés à son installateur. N'écrit rien : la fenêtre appelante enregistre.
/// </summary>
public partial class ReglagesLogicielWindow : Window
{
    private readonly LigneLogiciel _logiciel;

    /// <summary>Le choix validé ; null tant que rien n'est validé.</summary>
    public ChoixLogiciel? Choix { get; private set; }

    public ReglagesLogicielWindow(LigneLogiciel logiciel, ChoixLogiciel? actuel, bool distant)
    {
        _logiciel = logiciel;
        InitializeComponent();
        TxtNom.Text = logiciel.Nom;
        if (distant) TxtPortee.Visibility = Visibility.Visible;
        TxtIdentifiant.Text = logiciel.Identifiant;
        ChkJamais.IsChecked = actuel?.JamaisMettreAJour == true;
        TxtParametres.Text = actuel?.Parametres ?? "";
        RbRemplacer.IsChecked = actuel?.RemplacerParametres == true;
        ActualiserMode();
    }

    private void TxtParametres_TextChanged(object sender, TextChangedEventArgs e) => ActualiserMode();

    /// <summary>« Ajouter » ou « remplacer » n'a de sens qu'avec des paramètres.</summary>
    private void ActualiserMode()
    {
        if (RbAjouter is null || RbRemplacer is null) return; // appelé pendant la construction
        RbAjouter.IsEnabled = RbRemplacer.IsEnabled = !string.IsNullOrWhiteSpace(TxtParametres.Text);
    }

    private void BtnEnregistrer_Click(object sender, RoutedEventArgs e)
    {
        var parametres = TxtParametres.Text.Trim();
        Choix = new ChoixLogiciel
        {
            Identifiant = _logiciel.Identifiant,
            Nom = _logiciel.Nom,
            JamaisMettreAJour = ChkJamais.IsChecked == true,
            Parametres = parametres,
            RemplacerParametres = parametres.Length > 0 && RbRemplacer.IsChecked == true,
        };
        DialogResult = true;
    }
}

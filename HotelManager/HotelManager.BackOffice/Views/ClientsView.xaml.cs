using HotelManager.Core.Models;
using HotelManager.Core.Repositories;
using HotelManager.Core.Services;
using Microsoft.Data.SqlClient;
using System.Net.Mail;
using System.Windows;
using System.Windows.Controls;

namespace HotelManager.BackOffice.Views
{
    public partial class ClientsView : UserControl
    {
        private readonly ClientRepository repository = new ClientRepository();
        private List<Client> clients = new List<Client>();
        private int page;
        private const int TaillePage = 10;
        private Client? clientSelectionne;

        public ClientsView()
        {
            InitializeComponent();
            ChargerClients();
        }

        private void ChargerClients()
        {
            try
            {
                bool? actif = CmbActif.SelectedItem is ComboBoxItem item && item.Tag is string tag && tag != ""
                    ? bool.Parse(tag) : null;
                clients = repository.Afficher(actif, TxtRecherche.Text);
                page = 0;
                AfficherPage();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Erreur", MessageBoxButton.OK, MessageBoxImage.Error); }
        }

        private void AfficherPage()
        {
            int totalPages = Math.Max(1, (int)Math.Ceiling(clients.Count / (double)TaillePage));
            page = Math.Min(page, totalPages - 1);
            DgClients.ItemsSource = clients.Skip(page * TaillePage).Take(TaillePage).ToList();
            TxtPage.Text = $"Page {page + 1}/{totalPages} ({clients.Count} client(s))";
        }

        private void DgClients_SelectionChanged(object sender, SelectionChangedEventArgs e) =>
            clientSelectionne = DgClients.SelectedItem as Client;
        private void Filtre_Changed(object sender, SelectionChangedEventArgs e) { if (IsInitialized) ChargerClients(); }
        private void BtnRechercher_Click(object sender, RoutedEventArgs e) => ChargerClients();
        private void BtnActualiser_Click(object sender, RoutedEventArgs e) => ChargerClients();
        private void BtnPrecedent_Click(object sender, RoutedEventArgs e) { if (page > 0) { page--; AfficherPage(); } }
        private void BtnSuivant_Click(object sender, RoutedEventArgs e) { if ((page + 1) * TaillePage < clients.Count) { page++; AfficherPage(); } }

        private void BtnAjouter_Click(object sender, RoutedEventArgs e)
        {
            var client = new Client();
            if (!AfficherFormulaire(client, true)) return;
            try { repository.Ajouter(client); ChargerClients(); }
            catch (SqlException ex) when (ex.Number is 2601 or 2627) { Erreur("Cet email existe déjà."); }
            catch (Exception ex) { Erreur(ex.Message); }
        }

        private void BtnModifier_Click(object sender, RoutedEventArgs e)
        {
            if (clientSelectionne is null) { Erreur("Sélectionnez un client."); return; }
            var client = Copier(clientSelectionne);
            if (!AfficherFormulaire(client, false)) return;
            try { repository.Modifier(client); ChargerClients(); }
            catch (SqlException ex) when (ex.Number is 2601 or 2627) { Erreur("Cet email existe déjà."); }
            catch (Exception ex) { Erreur(ex.Message); }
        }

        private void BtnDesactiver_Click(object sender, RoutedEventArgs e)
        {
            if (clientSelectionne is null) { Erreur("Sélectionnez un client."); return; }
            if (MessageBox.Show("Désactiver ce compte ?", "Confirmation", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;
            try { repository.Supprimer(clientSelectionne.IdPersonne); ChargerClients(); }
            catch (Exception ex) { Erreur(ex.Message); }
        }

        private void BtnReactiver_Click(object sender, RoutedEventArgs e)
        {
            if (clientSelectionne is null) { Erreur("Sélectionnez un client."); return; }
            try { repository.Reactiver(clientSelectionne.IdPersonne); ChargerClients(); }
            catch (Exception ex) { Erreur(ex.Message); }
        }

        private static bool AfficherFormulaire(Client client, bool nouveau)
        {
            var nom = Champ("Nom", client.Nom); var prenom = Champ("Prénom", client.Prenom);
            var email = Champ("Email", client.Email); var telephone = Champ("Téléphone", client.Telephone ?? "");
            var adresse = Champ("Adresse", client.Adresse ?? "");
            var motDePasse = nouveau ? new PasswordBox { Margin = new Thickness(0, 3, 0, 8) } : null;
            var panneau = new StackPanel { Margin = new Thickness(20) };
            foreach (var champ in new[] { nom, prenom, email, telephone, adresse }) { panneau.Children.Add(champ.Label); panneau.Children.Add(champ.TextBox); }
            if (motDePasse != null) { panneau.Children.Add(new TextBlock { Text = "Mot de passe" }); panneau.Children.Add(motDePasse); }
            var ok = new Button { Content = nouveau ? "Ajouter" : "Enregistrer", IsDefault = true, Height = 30, Margin = new Thickness(0, 8, 0, 0) };
            panneau.Children.Add(ok);
            var fenetre = new Window { Title = nouveau ? "Nouveau client" : "Modifier le client", Content = panneau, Width = 380, SizeToContent = SizeToContent.Height, WindowStartupLocation = WindowStartupLocation.CenterOwner };
            ok.Click += (_, _) =>
            {
                try
                {
                    client.Nom = nom.TextBox.Text.Trim(); client.Prenom = prenom.TextBox.Text.Trim(); client.Email = email.TextBox.Text.Trim();
                    client.Telephone = ValeurOuNull(telephone.TextBox.Text); client.Adresse = ValeurOuNull(adresse.TextBox.Text);
                    if (nouveau)
                    {
                        if (motDePasse == null || string.IsNullOrWhiteSpace(motDePasse.Password)) throw new ArgumentException("Le mot de passe est obligatoire.");
                        client.PasswordHash = PasswordService.Hacher(motDePasse.Password);
                    }
                    _ = new MailAddress(client.Email);
                    fenetre.DialogResult = true;
                }
                catch (Exception ex) { MessageBox.Show(ex.Message, "Validation", MessageBoxButton.OK, MessageBoxImage.Warning); }
            };
            return fenetre.ShowDialog() == true;
        }

        private static (TextBlock Label, TextBox TextBox) Champ(string titre, string valeur) =>
            (new TextBlock { Text = titre }, new TextBox { Text = valeur, Margin = new Thickness(0, 3, 0, 8), MaxLength = 255 });
        private static string? ValeurOuNull(string valeur) => string.IsNullOrWhiteSpace(valeur) ? null : valeur.Trim();
        private static Client Copier(Client c) => new Client { IdPersonne = c.IdPersonne, Nom = c.Nom, Prenom = c.Prenom, Email = c.Email, Telephone = c.Telephone, Adresse = c.Adresse, Actif = c.Actif, PasswordHash = c.PasswordHash };
        private static void Erreur(string message) => MessageBox.Show(message, "Clients", MessageBoxButton.OK, MessageBoxImage.Warning);
    }
}

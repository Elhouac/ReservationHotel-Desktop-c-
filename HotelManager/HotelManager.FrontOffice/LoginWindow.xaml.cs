using HotelManager.Core.Models;
using HotelManager.Core.Services;
using System.Windows;

namespace HotelManager.FrontOffice
{
    public partial class LoginWindow : Window
    {
        private readonly AuthService authService = new AuthService();

        public LoginWindow()
        {
            InitializeComponent();
            TxtEmail.Focus();
        }

        private void BtnConnexion_Click(object sender, RoutedEventArgs e)
        {
            TxtErreur.Text = string.Empty;
            try
            {
                var utilisateur = authService.Authentifier(TxtEmail.Text, TxtMotDePasse.Password);
                if (utilisateur is not Client client)
                {
                    TxtErreur.Text = "Accès refusé : seuls les comptes clients peuvent accéder au FrontOffice.";
                    return;
                }

                SessionService.Ouvrir(client);
                var fenetrePrincipale = new MainWindow();
                Application.Current.MainWindow = fenetrePrincipale;
                fenetrePrincipale.Show();
                Close();
            }
            catch (Exception ex)
            {
                TxtErreur.Text = $"Connexion impossible : {ex.Message}";
            }
        }

        private void BtnInscription_Click(object sender, RoutedEventArgs e)
        {
            new RegisterWindow { Owner = this }.ShowDialog();
        }
    }
}

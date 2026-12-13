using HotelManager.Core.Services;
using HotelManager.Core.Models;
using System.Windows;

namespace HotelManager.BackOffice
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
                if (utilisateur is not Employe employe || !employe.EstAdmin())
                {
                    TxtErreur.Text = "Accès refusé : seuls les administrateurs peuvent accéder au BackOffice.";
                    return;
                }

                SessionService.Ouvrir(employe);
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
    }
}

using HotelManager.Core.Data;
using HotelManager.Core.Services;
using Microsoft.Data.SqlClient;
using System.Net.Mail;
using System.Text.RegularExpressions;
using System.Windows;

namespace HotelManager.FrontOffice
{
    public partial class RegisterWindow : Window
    {
        public RegisterWindow()
        {
            InitializeComponent();
        }

        private void BtnInscription_Click(object sender, RoutedEventArgs e)
        {
            TxtMessage.Foreground = System.Windows.Media.Brushes.DarkRed;
            try
            {
                ValiderFormulaire();
                string hash = PasswordService.Hacher(TxtMotDePasse.Password);
                using var connexion = Database.GetConnection();
                using var commande = new SqlCommand("dbo.InscrireClient", connexion)
                {
                    CommandType = System.Data.CommandType.StoredProcedure
                };
                commande.Parameters.Add("@nom", System.Data.SqlDbType.NVarChar, 100).Value = TxtNom.Text.Trim();
                commande.Parameters.Add("@prenom", System.Data.SqlDbType.NVarChar, 100).Value = TxtPrenom.Text.Trim();
                commande.Parameters.Add("@email", System.Data.SqlDbType.NVarChar, 255).Value = TxtEmail.Text.Trim().ToLowerInvariant();
                commande.Parameters.Add("@passwordHash", System.Data.SqlDbType.VarChar, 255).Value = hash;
                commande.Parameters.Add("@telephone", System.Data.SqlDbType.NVarChar, 30).Value = ValeurOuNull(TxtTelephone.Text);
                commande.Parameters.Add("@adresse", System.Data.SqlDbType.NVarChar, 255).Value = ValeurOuNull(TxtAdresse.Text);
                connexion.Open();
                commande.ExecuteScalar();
                TxtMessage.Foreground = System.Windows.Media.Brushes.DarkGreen;
                TxtMessage.Text = "Compte créé avec succès. Vous pouvez maintenant vous connecter.";
                TxtMotDePasse.Clear();
                TxtConfirmation.Clear();
            }
            catch (SqlException ex) when (ex.Number is 2601 or 2627)
            {
                TxtMessage.Text = "Cette adresse email est déjà utilisée.";
            }
            catch (Exception ex)
            {
                TxtMessage.Text = ex.Message;
            }
        }

        private void ValiderFormulaire()
        {
            if (string.IsNullOrWhiteSpace(TxtNom.Text) || string.IsNullOrWhiteSpace(TxtPrenom.Text))
                throw new ArgumentException("Le nom et le prénom sont obligatoires.");
            try { _ = new MailAddress(TxtEmail.Text.Trim()); }
            catch (FormatException) { throw new ArgumentException("L'adresse email est invalide."); }
            if (!Regex.IsMatch(TxtMotDePasse.Password, "^(?=.*[a-z])(?=.*[A-Z])(?=.*\\d)(?=.*[^\\da-zA-Z]).{8,}$"))
                throw new ArgumentException("Le mot de passe doit contenir 8 caractères, une majuscule, une minuscule, un chiffre et un symbole.");
            if (TxtMotDePasse.Password != TxtConfirmation.Password)
                throw new ArgumentException("La confirmation du mot de passe ne correspond pas.");
        }

        private static object ValeurOuNull(string valeur) =>
            string.IsNullOrWhiteSpace(valeur) ? DBNull.Value : valeur.Trim();
    }
}

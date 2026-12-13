using HotelManager.Core.DTOs;
using System.Windows;

namespace HotelManager.FrontOffice
{
    public partial class ConfirmationWindow : Window
    {
        public ConfirmationWindow(ReservationResult resultat, string? messageEmail = null)
        {
            InitializeComponent();
            TxtConfirmation.Text = $"Référence : {resultat.Reference}\n" +
                $"Montant total : {resultat.MontantTotal:N2} DH\n" +
                $"Statut : {resultat.Statut}" +
                (string.IsNullOrWhiteSpace(messageEmail) ? string.Empty : $"\n\n{messageEmail}");
        }

        private void BtnFermer_Click(object sender, RoutedEventArgs e) => Close();
    }
}

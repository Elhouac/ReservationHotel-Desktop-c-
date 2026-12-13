using HotelManager.Core.Models;
using HotelManager.Core.Repositories;
using System.Windows;
using System.Windows.Controls;

namespace HotelManager.BackOffice.Views
{
    public partial class ReservationsView : UserControl
    {
        private readonly ReservationRepository repository = new ReservationRepository();
        private List<Reservation> reservations = new();

        public ReservationsView() { InitializeComponent(); Charger(); }

        private void Charger()
        {
            try
            {
                reservations = repository.Afficher();
                string recherche = TxtRecherche.Text.Trim();
                string statut = (CmbStatut.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "Tous";
                DateTime? debut = DateDebut.SelectedDate; DateTime? fin = DateFin.SelectedDate;
                DgReservations.ItemsSource = reservations.Where(r =>
                    (recherche == "" || r.Reference.Contains(recherche, StringComparison.OrdinalIgnoreCase) || r.IdClient.ToString() == recherche) &&
                    (statut == "Tous" || r.Statut == statut) && (!debut.HasValue || r.DateArrivee >= debut.Value) && (!fin.HasValue || r.DateDepart <= fin.Value)).ToList();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Réservations", MessageBoxButton.OK, MessageBoxImage.Error); }
        }
        private void BtnFiltrer_Click(object sender, RoutedEventArgs e) => Charger();
        private void BtnActualiser_Click(object sender, RoutedEventArgs e) => Charger();
        private void BtnStatut_Click(object sender, RoutedEventArgs e)
        {
            if (DgReservations.SelectedItem is not Reservation reservation) { MessageBox.Show("Sélectionnez une réservation."); return; }
            string? statut = (CmbNouveauStatut.SelectedItem as ComboBoxItem)?.Content?.ToString();
            if (statut is null) { MessageBox.Show("Sélectionnez un statut."); return; }
            try { repository.ModifierStatut(reservation.IdReservation, statut); Charger(); }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Réservations", MessageBoxButton.OK, MessageBoxImage.Warning); }
        }
    }
}

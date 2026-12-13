using HotelManager.Core.Models;
using HotelManager.Core.Repositories;
using HotelManager.Core.Services;
using Microsoft.Win32;
using System.Windows;
using System.Windows.Controls;

namespace HotelManager.FrontOffice.Views
{
    public partial class MesReservationsView : UserControl
    {
        private readonly ReservationService service = new();
        private List<Reservation> reservations = new();
        public MesReservationsView() { InitializeComponent(); Charger(); }
        private void Charger()
        {
            try { reservations = service.MesReservations(SessionService.ClientConnecte()); DgReservations.ItemsSource = reservations; TxtEtat.Text = reservations.Count == 0 ? "Aucune réservation." : ""; }
            catch (Exception ex) { TxtEtat.Text = ex.Message; }
        }

        private void BtnPdf_Click(object sender, RoutedEventArgs e)
        {
            if (DgReservations.SelectedItem is not Reservation reservation) { TxtEtat.Text = "Sélectionnez une réservation."; return; }
            try
            {
                var chambre = new ReservationRepository().RecupererChambre(reservation.IdChambre);
                var dialogue = new SaveFileDialog { Filter = "Fichier PDF|*.pdf", FileName = $"Reservation-{reservation.Reference}.pdf" };
                if (dialogue.ShowDialog() != true) return;
                new PdfService().GenererBon(reservation, SessionService.ClientConnecte(), chambre.Numero, chambre.Type, dialogue.FileName);
                TxtEtat.Text = "Bon PDF enregistré.";
            }
            catch (Exception ex) { TxtEtat.Text = $"Génération PDF impossible : {ex.Message}"; }
        }
        private void BtnActualiser_Click(object sender, RoutedEventArgs e) => Charger();
        private void BtnAnnuler_Click(object sender, RoutedEventArgs e)
        {
            if (DgReservations.SelectedItem is not Reservation reservation) { TxtEtat.Text = "Sélectionnez une réservation."; return; }
            if (MessageBox.Show("Annuler cette réservation ?", "Confirmation", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;
            try { service.Annuler(SessionService.ClientConnecte(), reservation.IdReservation); Charger(); }
            catch (Exception ex) { TxtEtat.Text = ex.Message; }
        }
    }
}

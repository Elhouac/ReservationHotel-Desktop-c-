using HotelManager.Core.DTOs;
using HotelManager.Core.Services;
using System.Windows;
using System.Windows.Controls;

namespace HotelManager.FrontOffice.Views
{
    public partial class ChambresView : UserControl
    {
        private readonly ReservationService service = new();
        private List<ChambreDisponible> chambres = new();
        public ChambresView() { InitializeComponent(); DateArrivee.SelectedDate = DateTime.Today.AddDays(1); DateDepart.SelectedDate = DateTime.Today.AddDays(2); }
        private void BtnRechercher_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!int.TryParse(TxtPersonnes.Text, out int personnes)) throw new ArgumentException("Le nombre de personnes est invalide.");
                chambres = service.RechercherDisponibles(DateArrivee.SelectedDate ?? default, DateDepart.SelectedDate ?? default, personnes);
                DgChambres.ItemsSource = chambres; TxtEtat.Text = chambres.Count == 0 ? "Aucune chambre disponible." : $"{chambres.Count} chambre(s) disponible(s).";
            }
            catch (Exception ex) { TxtEtat.Text = ex.Message; }
        }
        private void BtnReserver_Click(object sender, RoutedEventArgs e)
        {
            if (DgChambres.SelectedItem is not ChambreDisponible chambre) { TxtEtat.Text = "Sélectionnez une chambre."; return; }
            if (!int.TryParse(TxtPersonnes.Text, out int personnes)) { TxtEtat.Text = "Nombre de personnes invalide."; return; }
            var fenetre = new ReservationWindow(chambre, DateArrivee.SelectedDate!.Value, DateDepart.SelectedDate!.Value, personnes) { Owner = Window.GetWindow(this) };
            fenetre.ShowDialog();
        }
    }
}

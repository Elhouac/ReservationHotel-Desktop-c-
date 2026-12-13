using HotelManager.Core.DTOs;
using HotelManager.Core.Services;
using System.Windows;

namespace HotelManager.FrontOffice
{
    public partial class ReservationWindow : Window
    {
        private readonly ChambreDisponible chambre;
        private readonly DateTime arrivee;
        private readonly DateTime depart;
        private readonly int personnes;
        private readonly ReservationService service = new();
        public ReservationWindow(ChambreDisponible chambre, DateTime arrivee, DateTime depart, int personnes)
        {
            InitializeComponent(); this.chambre = chambre; this.arrivee = arrivee; this.depart = depart; this.personnes = personnes;
            TxtDetails.Text = $"Chambre {chambre.Numero} - {chambre.TypeChambre}\n" + $"Du {arrivee:d} au {depart:d}\n" + $"{personnes} personne(s), { (depart - arrivee).Days } nuit(s)\n" + $"Estimation : {(depart - arrivee).Days * chambre.TarifNuit:N2} DH";
        }
        private async void BtnConfirmer_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var resultat = service.CreerReservation(SessionService.ClientConnecte(), chambre.IdChambre, arrivee, depart, personnes);
                bool emailEnvoye = await new EmailService().EnvoyerConfirmationAsync(SessionService.ClientConnecte(), new HotelManager.Core.Models.Reservation
                {
                    IdReservation = resultat.IdReservation, Reference = resultat.Reference, IdClient = SessionService.ClientConnecte().IdPersonne,
                    IdChambre = chambre.IdChambre, DateArrivee = arrivee, DateDepart = depart, NbPersonnes = personnes,
                    TarifNuit = chambre.TarifNuit, MontantTotal = resultat.MontantTotal, Statut = resultat.Statut
                });
                string messageEmail = emailEnvoye
                    ? "Email de confirmation envoyé."
                    : "Email non envoyé : configuration SMTP absente ou incomplète.";
                new ConfirmationWindow(resultat, messageEmail) { Owner = this }.ShowDialog();
                DialogResult = true;
            }
            catch (Exception ex) { TxtEtat.Text = ex.Message; }
        }
    }
}

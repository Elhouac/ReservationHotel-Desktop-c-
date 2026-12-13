using HotelManager.Core.DTOs;
using HotelManager.Core.Models;
using HotelManager.Core.Repositories;

namespace HotelManager.Core.Services
{
    public class ReservationService
    {
        private readonly ReservationRepository repository;

        public ReservationService(ReservationRepository? repository = null)
        {
            this.repository = repository ?? new ReservationRepository();
        }

        public List<ChambreDisponible> RechercherDisponibles(DateTime arrivee, DateTime depart, int personnes)
        {
            ValiderDates(arrivee, depart, personnes, false);
            return repository.RechercherDisponibles(arrivee, depart, personnes);
        }

        public ReservationResult CreerReservation(Client client, int idChambre, DateTime arrivee, DateTime depart, int personnes)
        {
            if (client is null || !client.Actif) throw new InvalidOperationException("Le client doit être connecté et actif.");
            ValiderDates(arrivee, depart, personnes, true);
            return repository.CreerReservation(client.IdPersonne, idChambre, arrivee, depart, personnes);
        }

        public List<Reservation> MesReservations(Client client)
        {
            VerifierClient(client);
            return repository.AfficherClient(client.IdPersonne);
        }

        public Reservation? TrouverPourClient(Client client, int idReservation)
        {
            VerifierClient(client);
            return repository.Trouver(idReservation, client.IdPersonne);
        }

        public void Annuler(Client client, int idReservation)
        {
            VerifierClient(client);
            var reservation = repository.Trouver(idReservation, client.IdPersonne)
                ?? throw new InvalidOperationException("Réservation introuvable ou inaccessible.");
            if (reservation.Statut is "Annulee" or "Terminee" || reservation.DateArrivee.Date <= DateTime.Today)
                throw new InvalidOperationException("Cette réservation ne peut plus être annulée.");
            repository.Annuler(idReservation, client.IdPersonne);
        }

        private static void VerifierClient(Client client)
        {
            if (client is null || !client.Actif) throw new InvalidOperationException("Client authentifié requis.");
        }

        private static void ValiderDates(DateTime arrivee, DateTime depart, int personnes, bool reservation)
        {
            if (depart.Date <= arrivee.Date || personnes < 1)
                throw new ArgumentException("Les dates ou le nombre de personnes sont invalides.");
            if (reservation && arrivee.Date < DateTime.Today)
                throw new ArgumentException("La date d'arrivée ne peut pas être passée.");
        }
    }
}

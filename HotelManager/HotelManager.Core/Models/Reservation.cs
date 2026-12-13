using System;

namespace HotelManager.Core.Models
{
    public class Reservation
    {
        public int IdReservation { get; set; }
        public string Reference { get; set; } = "";
        public int IdClient { get; set; }
        public int IdChambre { get; set; }
        public DateTime DateArrivee { get; set; }
        public DateTime DateDepart { get; set; }
        public int NbPersonnes { get; set; }
        public decimal TarifNuit { get; set; }
        public decimal MontantTotal { get; set; }
        public string Statut { get; set; } = "Confirmee";
        public DateTime DateCreation { get; set; }
    }
}

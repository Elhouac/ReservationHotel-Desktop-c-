using System;

namespace HotelManager.Core.Models
{
    public class Paiement
    {
        public int IdPaiement { get; set; }
        public int IdReservation { get; set; }
        public decimal Montant { get; set; }
        public string ModePaiement { get; set; } = "Especes";
        public DateTime DatePaiement { get; set; }
        public string Statut { get; set; } = "Valide";
    }
}

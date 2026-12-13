namespace HotelManager.Core.DTOs
{
    public class ReservationResult
    {
        public int IdReservation { get; set; }
        public string Reference { get; set; } = "";
        public decimal MontantTotal { get; set; }
        public string Statut { get; set; } = "";
    }
}

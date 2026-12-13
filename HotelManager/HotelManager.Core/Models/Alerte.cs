using System;

namespace HotelManager.Core.Models
{
    public class Alerte
    {
        public int IdAlerte { get; set; }
        public int? IdReservation { get; set; }
        public string Message { get; set; } = "";
        public DateTime DateCreation { get; set; }
        public bool Lue { get; set; }
    }
}

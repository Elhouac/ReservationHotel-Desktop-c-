using System;

namespace HotelManager.Core.Models
{
    public class TypeChambre
    {
        public int IdType { get; set; }
        public string Nom { get; set; } = "";
        public string? Description { get; set; }
        public decimal TarifNuit { get; set; }
        public int Capacite { get; set; }
        public string? Image { get; set; }
    }
}

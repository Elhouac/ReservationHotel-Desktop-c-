using System;

namespace HotelManager.Core.Models
{
    public class Historique
    {
        public int IdHistorique { get; set; }
        public int? IdPersonne { get; set; }
        public string Action { get; set; } = "";
        public string? Details { get; set; }
        public DateTime DateAction { get; set; }
    }
}

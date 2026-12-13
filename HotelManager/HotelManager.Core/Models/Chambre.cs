using System;

namespace HotelManager.Core.Models
{
    public class Chambre
    {
        public int IdChambre { get; set; }
        public string Numero { get; set; } = "";
        public int IdType { get; set; }
        public string Etat { get; set; } = "Active";
    }
}

namespace HotelManager.Core.DTOs
{
    public class ChambreDisponible
    {
        public int IdChambre { get; set; }
        public string Numero { get; set; } = "";
        public int IdType { get; set; }
        public string TypeChambre { get; set; } = "";
        public string? Description { get; set; }
        public decimal TarifNuit { get; set; }
        public int Capacite { get; set; }
        public string? Image { get; set; }
    }
}

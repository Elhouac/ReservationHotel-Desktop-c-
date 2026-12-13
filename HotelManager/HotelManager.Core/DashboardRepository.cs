using System;
using Microsoft.Data.SqlClient;
using HotelManager.Core.Data;

namespace HotelManager.Core.Repositories
{
    public class DashboardRepository
    {
        private decimal Executer(string sql)
        {
            using var cn = Database.GetConnection();
            cn.Open();

            using var cmd = new SqlCommand(sql, cn);

            return Convert.ToDecimal(cmd.ExecuteScalar());
        }

        public int NombreChambres()
        {
            return (int)Executer(
                "SELECT COUNT(*) FROM Chambre");
        }

        public int NombreMaintenance()
        {
            return (int)Executer(
                "SELECT COUNT(*) FROM Chambre WHERE etat = 'Maintenance'");
        }

        public int NombreReservations()
        {
            return (int)Executer(
                "SELECT COUNT(*) FROM Reservation WHERE statut = 'Confirmee'");
        }

        public int NombreEmployes()
        {
            return (int)Executer(
                "SELECT COUNT(*) FROM Personne WHERE role = 'Employe' AND actif = 1");
        }

        public decimal TotalPaiements()
        {
            return Executer(
                "SELECT ISNULL(SUM(montant), 0) FROM Paiement WHERE statut = 'Valide'");
        }

        public int NombreAlertes()
        {
            return (int)Executer(
                "SELECT COUNT(*) FROM Alerte WHERE lue = 0");
        }
    }
}
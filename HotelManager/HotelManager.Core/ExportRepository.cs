using System.Data;
using Microsoft.Data.SqlClient;
using HotelManager.Core.Data;

namespace HotelManager.Core.Repositories
{
    public class ExportRepository
    {
        public DataTable RecupererDonnees(string choix)
        {
            string sql = "";

            switch (choix)
            {
                case "Chambres":
                    sql = @"SELECT c.numero, t.nom AS type,
                            t.tarifNuit, c.etat
                            FROM Chambre c
                            JOIN TypeChambre t
                            ON c.idType = t.idType";
                    break;

                case "Employes":
                    sql = @"SELECT p.nom, p.prenom,
                            p.email, p.telephone, e.fonction
                            FROM Personne p
                            JOIN Employe e
                            ON p.idPersonne = e.idEmploye
                            WHERE p.actif = 1
                            AND p.role = 'Employe'";
                    break;

                case "Reservations":
                    sql = @"SELECT reference, idClient,
                            idChambre, dateArrivee,
                            dateDepart, montantTotal, statut
                            FROM Reservation";
                    break;

                case "Paiements":
                    sql = "SELECT * FROM Paiement";
                    break;

                default:
                    throw new ArgumentException(
                        "Choix invalide !");
            }

            using var cn = Database.GetConnection();
            cn.Open();

            using var adapter = new SqlDataAdapter(sql, cn);

            DataTable table = new DataTable();

            adapter.Fill(table);

            return table;
        }
    }
}
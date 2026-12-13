using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using HotelManager.Core.Data;
using HotelManager.Core.Models;
using HotelManager.Core.Interfaces;

namespace HotelManager.Core.Repositories
{
    public class ChambreRepository : IRepository<Chambre>
    {
        public void Ajouter(Chambre chambre)
        {
            using var cn = Database.GetConnection();
            cn.Open();

            string sql = @"INSERT INTO Chambre
                (numero, idType, etat)
                VALUES (@numero, @idType, @etat)";

            SqlCommand cmd = new SqlCommand(sql, cn);

            cmd.Parameters.AddWithValue("@numero", chambre.Numero);
            cmd.Parameters.AddWithValue("@idType", chambre.IdType);
            cmd.Parameters.AddWithValue("@etat", chambre.Etat);

            cmd.ExecuteNonQuery();
        }

        public List<Chambre> Afficher()
        {
            List<Chambre> liste = new List<Chambre>();

            using var cn = Database.GetConnection();
            cn.Open();

            SqlCommand cmd = new SqlCommand(
                "SELECT * FROM Chambre", cn);

            SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                Chambre c = new Chambre();

                c.IdChambre = (int)reader["idChambre"];
                c.Numero = reader["numero"].ToString()!;
                c.IdType = (int)reader["idType"];
                c.Etat = reader["etat"].ToString()!;

                liste.Add(c);
            }

            return liste;
        }

        public void Modifier(Chambre chambre)
        {
            using var cn = Database.GetConnection();
            cn.Open();

            string sql = @"UPDATE Chambre
                SET numero = @numero,
                    idType = @idType,
                    etat = @etat
                WHERE idChambre = @id";

            SqlCommand cmd = new SqlCommand(sql, cn);

            cmd.Parameters.AddWithValue("@numero", chambre.Numero);
            cmd.Parameters.AddWithValue("@idType", chambre.IdType);
            cmd.Parameters.AddWithValue("@etat", chambre.Etat);
            cmd.Parameters.AddWithValue("@id", chambre.IdChambre);

            cmd.ExecuteNonQuery();
        }

        public void Supprimer(int id)
        {
            using var cn = Database.GetConnection();
            cn.Open();

            SqlCommand cmd = new SqlCommand(
                "DELETE FROM Chambre WHERE idChambre = @id", cn);

            cmd.Parameters.AddWithValue("@id", id);

            cmd.ExecuteNonQuery();
        }
    }
}
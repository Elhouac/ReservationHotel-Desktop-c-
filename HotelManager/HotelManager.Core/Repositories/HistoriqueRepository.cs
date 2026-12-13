using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using HotelManager.Core.Data;
using HotelManager.Core.Models;

namespace HotelManager.Core.Repositories
{
    public class HistoriqueRepository
    {
        public void Ajouter(string action, string details)
        {
            using var cn = Database.GetConnection();
            cn.Open();

            string sql = @"INSERT INTO Historique
                (action, details)
                VALUES (@action, @details)";

            using var cmd = new SqlCommand(sql, cn);

            cmd.Parameters.AddWithValue("@action", action);
            cmd.Parameters.AddWithValue("@details", details);

            cmd.ExecuteNonQuery();
        }

        public List<Historique> Afficher()
        {
            List<Historique> liste = new List<Historique>();

            using var cn = Database.GetConnection();
            cn.Open();

            string sql = @"SELECT * FROM Historique
                           ORDER BY dateAction DESC";

            using var cmd = new SqlCommand(sql, cn);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                Historique h = new Historique();

                h.IdHistorique = (int)reader["idHistorique"];

                if (reader["idPersonne"] != DBNull.Value)
                {
                    h.IdPersonne = (int)reader["idPersonne"];
                }

                h.Action = reader["action"].ToString()!;
                h.Details = reader["details"].ToString();
                h.DateAction = (DateTime)reader["dateAction"];

                liste.Add(h);
            }

            return liste;
        }
    }
}
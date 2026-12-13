using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using HotelManager.Core.Data;
using HotelManager.Core.Models;

namespace HotelManager.Core.Repositories
{
    public class AlerteRepository
    {
        public List<Alerte> Afficher()
        {
            List<Alerte> liste = new List<Alerte>();

            using var cn = Database.GetConnection();
            cn.Open();

            string sql = @"SELECT * FROM Alerte
                           ORDER BY dateCreation DESC";

            using var cmd = new SqlCommand(sql, cn);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                Alerte a = new Alerte();

                a.IdAlerte = (int)reader["idAlerte"];

                if (reader["idReservation"] != DBNull.Value)
                {
                    a.IdReservation =
                        (int)reader["idReservation"];
                }

                a.Message = reader["message"].ToString()!;
                a.DateCreation = (DateTime)reader["dateCreation"];
                a.Lue = (bool)reader["lue"];

                liste.Add(a);
            }

            return liste;
        }

        public void MarquerCommeLue(int id)
        {
            using var cn = Database.GetConnection();
            cn.Open();

            string sql = @"UPDATE Alerte
                           SET lue = 1
                           WHERE idAlerte = @id";

            using var cmd = new SqlCommand(sql, cn);

            cmd.Parameters.AddWithValue("@id", id);

            cmd.ExecuteNonQuery();
        }

        public void MarquerToutesCommeLues()
        {
            using var cn = Database.GetConnection();
            cn.Open();

            string sql = "UPDATE Alerte SET lue = 1 WHERE lue = 0";

            using var cmd = new SqlCommand(sql, cn);

            cmd.ExecuteNonQuery();
        }
    }
}

using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using HotelManager.Core.Data;
using HotelManager.Core.Models;
using HotelManager.Core.Interfaces;

namespace HotelManager.Core.Repositories
{
    public class EmployeRepository : IRepository<Employe>
    {
        // CREATE
        public void Ajouter(Employe emp)
        {
            using var cn = Database.GetConnection();
            cn.Open();

            using var transaction = cn.BeginTransaction();

            try
            {
                string sql = @"INSERT INTO Personne
                    (nom, prenom, email, telephone,
                     passwordHash, role, actif)
                    VALUES
                    (@nom, @prenom, @email, @telephone,
                     @password, 'Employe', 1);

                    SELECT CAST(SCOPE_IDENTITY() AS INT);";

                using var cmd = new SqlCommand(
                    sql, cn, transaction);

                cmd.Parameters.AddWithValue("@nom", emp.Nom);
                cmd.Parameters.AddWithValue("@prenom", emp.Prenom);
                cmd.Parameters.AddWithValue("@email", emp.Email);
                cmd.Parameters.AddWithValue("@telephone",
                    emp.Telephone ?? "");
                cmd.Parameters.AddWithValue("@password",
                    emp.PasswordHash);

                int id = (int)cmd.ExecuteScalar()!;

                string sql2 = @"INSERT INTO Employe
                    (idEmploye, fonction)
                    VALUES (@id, @fonction)";

                using var cmd2 = new SqlCommand(
                    sql2, cn, transaction);

                cmd2.Parameters.AddWithValue("@id", id);
                cmd2.Parameters.AddWithValue(
                    "@fonction", emp.Fonction);

                cmd2.ExecuteNonQuery();

                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        // READ
        public List<Employe> Afficher()
        {
            List<Employe> liste = new List<Employe>();

            using var cn = Database.GetConnection();
            cn.Open();

            string sql = @"SELECT p.idPersonne, p.nom,
                p.prenom, p.email, p.telephone,
                e.fonction
                FROM Personne p
                INNER JOIN Employe e
                    ON p.idPersonne = e.idEmploye
                WHERE p.actif = 1
                AND p.role = 'Employe'";

            using var cmd = new SqlCommand(sql, cn);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                Employe emp = new Employe();

                emp.IdPersonne = (int)reader["idPersonne"];
                emp.Nom = reader["nom"].ToString()!;
                emp.Prenom = reader["prenom"].ToString()!;
                emp.Email = reader["email"].ToString()!;
                emp.Telephone = reader["telephone"].ToString();
                emp.Fonction = reader["fonction"].ToString()!;

                liste.Add(emp);
            }

            return liste;
        }

        // UPDATE
        public void Modifier(Employe emp)
        {
            using var cn = Database.GetConnection();
            cn.Open();

            using var transaction = cn.BeginTransaction();

            try
            {
                string sql = @"UPDATE Personne
                    SET nom = @nom,
                        prenom = @prenom,
                        email = @email,
                        telephone = @telephone
                    WHERE idPersonne = @id
                    AND role = 'Employe'
                    AND actif = 1";

                using var cmd = new SqlCommand(
                    sql, cn, transaction);

                cmd.Parameters.AddWithValue("@nom", emp.Nom);
                cmd.Parameters.AddWithValue("@prenom", emp.Prenom);
                cmd.Parameters.AddWithValue("@email", emp.Email);
                cmd.Parameters.AddWithValue("@telephone",
                    emp.Telephone ?? "");
                cmd.Parameters.AddWithValue("@id", emp.IdPersonne);

                if (cmd.ExecuteNonQuery() == 0)
                    throw new Exception("Employé introuvable.");

                string sql2 = @"UPDATE Employe
                    SET fonction = @fonction
                    WHERE idEmploye = @id";

                using var cmd2 = new SqlCommand(
                    sql2, cn, transaction);

                cmd2.Parameters.AddWithValue("@id",
                    emp.IdPersonne);
                cmd2.Parameters.AddWithValue("@fonction",
                    emp.Fonction);

                if (cmd2.ExecuteNonQuery() == 0)
                    throw new Exception("Employé introuvable.");

                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        // DELETE : désactivation
        public void Supprimer(int id)
        {
            using var cn = Database.GetConnection();
            cn.Open();

            string sql = @"UPDATE Personne
                SET actif = 0
                WHERE idPersonne = @id
                AND role = 'Employe'";

            using var cmd = new SqlCommand(sql, cn);

            cmd.Parameters.AddWithValue("@id", id);

            cmd.ExecuteNonQuery();
        }
    }
}
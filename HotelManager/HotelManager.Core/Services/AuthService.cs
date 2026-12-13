using HotelManager.Core.Data;
using HotelManager.Core.Models;
using Microsoft.Data.SqlClient;

namespace HotelManager.Core.Services
{
    public class AuthService
    {
        public Personne? Authentifier(string email, string motDePasse)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrEmpty(motDePasse))
                return null;

            using var connexion = Database.GetConnection();
            using var commande = new SqlCommand(@"
                SELECT p.idPersonne, p.nom, p.prenom, p.email, p.telephone,
                       p.passwordHash, p.role, p.actif,
                       c.adresse, e.fonction
                FROM dbo.Personne p
                LEFT JOIN dbo.Client c ON c.idClient = p.idPersonne
                LEFT JOIN dbo.Employe e ON e.idEmploye = p.idPersonne
                WHERE p.email = @email", connexion);
            commande.Parameters.Add("@email", System.Data.SqlDbType.NVarChar, 255).Value =
                email.Trim().ToLowerInvariant();

            connexion.Open();
            using var lecteur = commande.ExecuteReader();
            if (!lecteur.Read() || !lecteur.GetBoolean(7))
                return null;

            string hash = lecteur.GetString(5);
            if (!PasswordService.Verifier(motDePasse, hash))
                return null;

            string role = lecteur.GetString(6);
            return role switch
            {
                "Client" => ConstruireClient(lecteur),
                "Employe" or "Admin" => ConstruireEmploye(lecteur),
                _ => null
            };
        }

        private static Client ConstruireClient(SqlDataReader lecteur)
        {
            return new Client
            {
                IdPersonne = lecteur.GetInt32(0),
                Nom = lecteur.GetString(1),
                Prenom = lecteur.GetString(2),
                Email = lecteur.GetString(3),
                Telephone = lecteur.IsDBNull(4) ? null : lecteur.GetString(4),
                PasswordHash = lecteur.GetString(5),
                Actif = lecteur.GetBoolean(7),
                Adresse = lecteur.IsDBNull(8) ? null : lecteur.GetString(8)
            };
        }

        private static Employe ConstruireEmploye(SqlDataReader lecteur)
        {
            var employe = new Employe
            {
                IdPersonne = lecteur.GetInt32(0),
                Nom = lecteur.GetString(1),
                Prenom = lecteur.GetString(2),
                Email = lecteur.GetString(3),
                Telephone = lecteur.IsDBNull(4) ? null : lecteur.GetString(4),
                PasswordHash = lecteur.GetString(5),
                Actif = lecteur.GetBoolean(7),
                Fonction = lecteur.IsDBNull(9) ? string.Empty : lecteur.GetString(9)
            };
            employe.Role = lecteur.GetString(6);
            return employe;
        }
    }
}

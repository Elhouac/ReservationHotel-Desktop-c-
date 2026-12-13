using HotelManager.Core.Data;
using HotelManager.Core.Interfaces;
using HotelManager.Core.Models;
using HotelManager.Core.Services;
using Microsoft.Data.SqlClient;
using System.Data;

namespace HotelManager.Core.Repositories
{
    public class ClientRepository : IRepository<Client>
    {
        public List<Client> Afficher() => Afficher(null, null);

        public List<Client> Afficher(bool? actif, string? recherche = null)
        {
            var clients = new List<Client>();
            using var connexion = Database.GetConnection();
            using var commande = new SqlCommand(@"
                SELECT p.idPersonne, p.nom, p.prenom, p.email, p.telephone,
                       p.passwordHash, p.actif, c.adresse
                FROM dbo.Personne p
                INNER JOIN dbo.Client c ON c.idClient = p.idPersonne
                WHERE p.role = 'Client'
                  AND (@actif IS NULL OR p.actif = @actif)
                  AND (@recherche = '' OR p.nom LIKE @mot OR p.prenom LIKE @mot
                       OR p.email LIKE @mot OR ISNULL(p.telephone, '') LIKE @mot)
                ORDER BY p.nom, p.prenom, p.idPersonne", connexion);
            commande.Parameters.Add("@actif", SqlDbType.Bit).Value = (object?)actif ?? DBNull.Value;
            commande.Parameters.Add("@recherche", SqlDbType.NVarChar, 255).Value = recherche?.Trim() ?? string.Empty;
            commande.Parameters.Add("@mot", SqlDbType.NVarChar, 260).Value = $"%{recherche?.Trim() ?? string.Empty}%";
            connexion.Open();
            using var lecteur = commande.ExecuteReader();
            while (lecteur.Read()) clients.Add(LireClient(lecteur));
            return clients;
        }

        public void Ajouter(Client client)
        {
            Valider(client, true);
            using var connexion = Database.GetConnection();
            using var commande = new SqlCommand("dbo.InscrireClient", connexion)
            {
                CommandType = CommandType.StoredProcedure
            };
            AjouterParametresInscription(commande, client);
            connexion.Open();
            client.IdPersonne = Convert.ToInt32(commande.ExecuteScalar());
        }

        public void Modifier(Client client)
        {
            Valider(client, false);
            using var connexion = Database.GetConnection();
            connexion.Open();
            using var transaction = connexion.BeginTransaction();
            try
            {
                using (var personne = new SqlCommand(@"
                    UPDATE dbo.Personne SET nom=@nom, prenom=@prenom,
                        email=@email, telephone=@telephone WHERE idPersonne=@id AND role='Client'", connexion, transaction))
                {
                    AjouterParametresPersonne(personne, client);
                    personne.Parameters.Add("@id", SqlDbType.Int).Value = client.IdPersonne;
                    if (personne.ExecuteNonQuery() == 0)
                        throw new InvalidOperationException("Client introuvable.");
                }
                using (var adresse = new SqlCommand("UPDATE dbo.Client SET adresse=@adresse WHERE idClient=@id", connexion, transaction))
                {
                    adresse.Parameters.Add("@adresse", SqlDbType.NVarChar, 255).Value = ValeurOuNull(client.Adresse);
                    adresse.Parameters.Add("@id", SqlDbType.Int).Value = client.IdPersonne;
                    adresse.ExecuteNonQuery();
                }
                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        public void Supprimer(int id) => ChangerActivation(id, false);

        public void Reactiver(int id) => ChangerActivation(id, true);

        private static void ChangerActivation(int id, bool actif)
        {
            using var connexion = Database.GetConnection();
            using var commande = new SqlCommand("UPDATE dbo.Personne SET actif=@actif WHERE idPersonne=@id AND role='Client'", connexion);
            commande.Parameters.Add("@actif", SqlDbType.Bit).Value = actif;
            commande.Parameters.Add("@id", SqlDbType.Int).Value = id;
            connexion.Open();
            if (commande.ExecuteNonQuery() == 0)
                throw new InvalidOperationException("Client introuvable.");
        }

        private static Client LireClient(SqlDataReader lecteur)
        {
            return new Client
            {
                IdPersonne = lecteur.GetInt32(0),
                Nom = lecteur.GetString(1),
                Prenom = lecteur.GetString(2),
                Email = lecteur.GetString(3),
                Telephone = lecteur.IsDBNull(4) ? null : lecteur.GetString(4),
                PasswordHash = lecteur.GetString(5),
                Actif = lecteur.GetBoolean(6),
                Adresse = lecteur.IsDBNull(7) ? null : lecteur.GetString(7)
            };
        }

        private static void AjouterParametresInscription(SqlCommand commande, Client client)
        {
            commande.Parameters.Add("@nom", SqlDbType.NVarChar, 100).Value = client.Nom.Trim();
            commande.Parameters.Add("@prenom", SqlDbType.NVarChar, 100).Value = client.Prenom.Trim();
            commande.Parameters.Add("@email", SqlDbType.NVarChar, 255).Value = client.Email.Trim().ToLowerInvariant();
            commande.Parameters.Add("@passwordHash", SqlDbType.VarChar, 255).Value = client.PasswordHash;
            commande.Parameters.Add("@telephone", SqlDbType.NVarChar, 30).Value = ValeurOuNull(client.Telephone);
            commande.Parameters.Add("@adresse", SqlDbType.NVarChar, 255).Value = ValeurOuNull(client.Adresse);
        }

        private static void AjouterParametresPersonne(SqlCommand commande, Client client)
        {
            commande.Parameters.Add("@nom", SqlDbType.NVarChar, 100).Value = client.Nom.Trim();
            commande.Parameters.Add("@prenom", SqlDbType.NVarChar, 100).Value = client.Prenom.Trim();
            commande.Parameters.Add("@email", SqlDbType.NVarChar, 255).Value = client.Email.Trim().ToLowerInvariant();
            commande.Parameters.Add("@telephone", SqlDbType.NVarChar, 30).Value = ValeurOuNull(client.Telephone);
        }

        private static void Valider(Client client, bool avecMotDePasse)
        {
            if (string.IsNullOrWhiteSpace(client.Nom) || client.Nom.Trim().Length > 100 ||
                string.IsNullOrWhiteSpace(client.Prenom) || client.Prenom.Trim().Length > 100)
                throw new ArgumentException("Le nom et le prénom sont obligatoires (100 caractères maximum).");
            if (string.IsNullOrWhiteSpace(client.Email) || client.Email.Trim().Length > 255)
                throw new ArgumentException("L'email est obligatoire et limité à 255 caractères.");
            if (avecMotDePasse && string.IsNullOrWhiteSpace(client.PasswordHash))
                throw new ArgumentException("Le mot de passe est obligatoire pour un nouveau client.");
        }

        private static object ValeurOuNull(string? valeur) =>
            string.IsNullOrWhiteSpace(valeur) ? DBNull.Value : valeur.Trim();
    }
}

using HotelManager.Core.Data;
using HotelManager.Core.DTOs;
using HotelManager.Core.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace HotelManager.Core.Repositories
{
    public class ReservationRepository
    {
        public List<ChambreDisponible> RechercherDisponibles(DateTime arrivee, DateTime depart, int personnes)
        {
            var resultat = new List<ChambreDisponible>();
            using var connexion = Database.GetConnection();
            using var commande = new SqlCommand("dbo.ChambresDisponibles", connexion) { CommandType = CommandType.StoredProcedure };
            commande.Parameters.Add("@dateArrivee", SqlDbType.Date).Value = arrivee.Date;
            commande.Parameters.Add("@dateDepart", SqlDbType.Date).Value = depart.Date;
            commande.Parameters.Add("@nbPersonnes", SqlDbType.Int).Value = personnes;
            connexion.Open();
            using var lecteur = commande.ExecuteReader();
            while (lecteur.Read())
            {
                resultat.Add(new ChambreDisponible
                {
                    IdChambre = lecteur.GetInt32(0), Numero = lecteur.GetString(1), IdType = lecteur.GetInt32(2),
                    TypeChambre = lecteur.GetString(3), Description = lecteur.IsDBNull(4) ? null : lecteur.GetString(4),
                    TarifNuit = lecteur.GetDecimal(5), Capacite = lecteur.GetInt32(6), Image = lecteur.IsDBNull(7) ? null : lecteur.GetString(7)
                });
            }
            return resultat;
        }

        public ReservationResult CreerReservation(int idClient, int idChambre, DateTime arrivee, DateTime depart, int personnes)
        {
            using var connexion = Database.GetConnection();
            using var commande = new SqlCommand("dbo.CreerReservation", connexion) { CommandType = CommandType.StoredProcedure };
            commande.Parameters.Add("@idClient", SqlDbType.Int).Value = idClient;
            commande.Parameters.Add("@idChambre", SqlDbType.Int).Value = idChambre;
            commande.Parameters.Add("@dateArrivee", SqlDbType.Date).Value = arrivee.Date;
            commande.Parameters.Add("@dateDepart", SqlDbType.Date).Value = depart.Date;
            commande.Parameters.Add("@nbPersonnes", SqlDbType.Int).Value = personnes;
            connexion.Open();
            using var lecteur = commande.ExecuteReader();
            if (!lecteur.Read()) throw new InvalidOperationException("La base n'a pas retourné la réservation créée.");
            return new ReservationResult { IdReservation = lecteur.GetInt32(0), Reference = lecteur.GetString(1), MontantTotal = lecteur.GetDecimal(2), Statut = lecteur.GetString(3) };
        }

        public List<Reservation> Afficher()
        {
            var liste = new List<Reservation>();
            using var connexion = Database.GetConnection();
            using var commande = new SqlCommand(RequeteReservations + " ORDER BY r.dateArrivee DESC, r.idReservation DESC", connexion);
            connexion.Open();
            using var lecteur = commande.ExecuteReader();
            while (lecteur.Read()) liste.Add(LireReservation(lecteur));
            return liste;
        }

        public List<Reservation> AfficherClient(int idClient)
        {
            var liste = new List<Reservation>();
            using var connexion = Database.GetConnection();
            using var commande = new SqlCommand(RequeteReservations + " WHERE r.idClient=@idClient ORDER BY r.dateArrivee DESC, r.idReservation DESC", connexion);
            commande.Parameters.Add("@idClient", SqlDbType.Int).Value = idClient;
            connexion.Open();
            using var lecteur = commande.ExecuteReader();
            while (lecteur.Read()) liste.Add(LireReservation(lecteur));
            return liste;
        }

        public Reservation? Trouver(int idReservation, int? idClient = null)
        {
            using var connexion = Database.GetConnection();
            using var commande = new SqlCommand(RequeteReservations + " WHERE r.idReservation=@id AND (@client IS NULL OR r.idClient=@client)", connexion);
            commande.Parameters.Add("@id", SqlDbType.Int).Value = idReservation;
            commande.Parameters.Add("@client", SqlDbType.Int).Value = (object?)idClient ?? DBNull.Value;
            connexion.Open();
            using var lecteur = commande.ExecuteReader();
            return lecteur.Read() ? LireReservation(lecteur) : null;
        }

        public (string Numero, string Type) RecupererChambre(int idChambre)
        {
            using var connexion = Database.GetConnection();
            using var commande = new SqlCommand(@"SELECT c.numero, t.nom
                FROM dbo.Chambre c INNER JOIN dbo.TypeChambre t ON t.idType = c.idType
                WHERE c.idChambre=@idChambre", connexion);
            commande.Parameters.Add("@idChambre", SqlDbType.Int).Value = idChambre;
            connexion.Open();
            using var lecteur = commande.ExecuteReader();
            if (!lecteur.Read()) throw new InvalidOperationException("Chambre introuvable.");
            return (lecteur.GetString(0), lecteur.GetString(1));
        }

        public void Annuler(int idReservation, int idClient)
        {
            ChangerStatut(idReservation, idClient, "Annulee", "Annulation réservation");
        }

        public void ModifierStatut(int idReservation, string statut)
        {
            if (!Statuts.Contains(statut)) throw new ArgumentException("Statut de réservation invalide.");
            var reservation = Trouver(idReservation);
            if (reservation is null) throw new InvalidOperationException("Réservation introuvable.");
            if (!TransitionAutorisee(reservation.Statut, statut)) throw new InvalidOperationException("Transition de statut interdite.");
            ChangerStatut(idReservation, null, statut, "Modification statut");
        }

        private void ChangerStatut(int idReservation, int? idClient, string statut, string action)
        {
            using var connexion = Database.GetConnection();
            connexion.Open();
            using var transaction = connexion.BeginTransaction();
            try
            {
                using var commande = new SqlCommand(@"UPDATE dbo.Reservation SET statut=@statut
                    WHERE idReservation=@id AND (@client IS NULL OR idClient=@client)
                    AND statut <> 'Annulee' AND (@statut <> 'Annulee' OR dateArrivee > CONVERT(date, GETDATE()))", connexion, transaction);
                commande.Parameters.Add("@statut", SqlDbType.VarChar, 20).Value = statut;
                commande.Parameters.Add("@id", SqlDbType.Int).Value = idReservation;
                commande.Parameters.Add("@client", SqlDbType.Int).Value = (object?)idClient ?? DBNull.Value;
                if (commande.ExecuteNonQuery() == 0) throw new InvalidOperationException("La réservation est introuvable ou ne peut plus être modifiée.");
                using var historique = new SqlCommand("INSERT dbo.Historique(idPersonne, action, details) SELECT idClient, @action, reference FROM dbo.Reservation WHERE idReservation=@id", connexion, transaction);
                historique.Parameters.Add("@action", SqlDbType.NVarChar, 100).Value = action;
                historique.Parameters.Add("@id", SqlDbType.Int).Value = idReservation;
                historique.ExecuteNonQuery();
                transaction.Commit();
            }
            catch { transaction.Rollback(); throw; }
        }

        private static bool TransitionAutorisee(string actuelle, string nouvelle) => actuelle == nouvelle || (actuelle, nouvelle) switch
        {
            ("En attente", "Confirmee") or ("En attente", "Annulee") => true,
            ("Confirmee", "En cours") or ("Confirmee", "Annulee") => true,
            ("En cours", "Terminee") => true,
            _ => false
        };

        private const string RequeteReservations = @"SELECT r.idReservation, r.reference, r.idClient, r.idChambre,
            r.dateArrivee, r.dateDepart, r.nbPersonnes, r.tarifNuit, r.montantTotal,
            r.statut, r.dateCreation FROM dbo.Reservation r";
        private static readonly HashSet<string> Statuts = new() { "En attente", "Confirmee", "En cours", "Terminee", "Annulee" };
        private static Reservation LireReservation(SqlDataReader lecteur) => new()
        {
            IdReservation = lecteur.GetInt32(0), Reference = lecteur.GetString(1), IdClient = lecteur.GetInt32(2), IdChambre = lecteur.GetInt32(3),
            DateArrivee = lecteur.GetDateTime(4), DateDepart = lecteur.GetDateTime(5), NbPersonnes = lecteur.GetInt32(6), TarifNuit = lecteur.GetDecimal(7),
            MontantTotal = lecteur.GetDecimal(8), Statut = lecteur.GetString(9), DateCreation = lecteur.GetDateTime(10)
        };
    }
}

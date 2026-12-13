using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using HotelManager.Core.Data;
using HotelManager.Core.Models;

namespace HotelManager.Core.Repositories
{
    public class PaiementRepository
    {
        public List<Paiement> Afficher()
        {
            List<Paiement> liste = new List<Paiement>();

            using var cn = Database.GetConnection();
            cn.Open();

            string sql = "SELECT * FROM Paiement";

            using var cmd = new SqlCommand(sql, cn);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                Paiement p = new Paiement();

                p.IdPaiement = (int)reader["idPaiement"];
                p.IdReservation = (int)reader["idReservation"];
                p.Montant = (decimal)reader["montant"];
                p.ModePaiement = reader["modePaiement"].ToString()!;
                p.DatePaiement = (DateTime)reader["datePaiement"];
                p.Statut = reader["statut"].ToString()!;

                liste.Add(p);
            }

            return liste;
        }

        public void Ajouter(Paiement p)
        {
            using var cn = Database.GetConnection();
            cn.Open();

            string sql = @"INSERT INTO Paiement
                (idReservation, montant, modePaiement)
                SELECT idReservation, @montant, @mode
                FROM Reservation WITH (UPDLOCK, HOLDLOCK)
                WHERE idReservation = @id
                AND statut <> 'Annulee'
                AND @montant > 0
                AND @montant <= montantTotal -
                (SELECT ISNULL(SUM(montant), 0)
                 FROM Paiement
                 WHERE idReservation = @id
                 AND statut = 'Valide')";

            using var cmd = new SqlCommand(sql, cn);

            cmd.Parameters.AddWithValue("@id", p.IdReservation);
            cmd.Parameters.AddWithValue("@montant", p.Montant);
            cmd.Parameters.AddWithValue("@mode", p.ModePaiement);

            if (cmd.ExecuteNonQuery() == 0)
                throw new Exception("Réservation ou montant invalide.");
        }

        public void Annuler(int id)
        {
            using var cn = Database.GetConnection();
            cn.Open();

            string sql = @"UPDATE Paiement
                SET statut = 'Annule'
                WHERE idPaiement = @id
                AND statut = 'Valide'";

            using var cmd = new SqlCommand(sql, cn);

            cmd.Parameters.AddWithValue("@id", id);

            if (cmd.ExecuteNonQuery() == 0)
                throw new Exception("Paiement déjà annulé ou introuvable.");
        }

        public List<Reservation> AfficherReservations()
        {
            List<Reservation> liste = new List<Reservation>();

            using var cn = Database.GetConnection();
            cn.Open();

            string sql = @"SELECT idReservation, reference
                           FROM Reservation
                           WHERE statut <> 'Annulee'";

            using var cmd = new SqlCommand(sql, cn);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                Reservation r = new Reservation();

                r.IdReservation = (int)reader["idReservation"];
                r.Reference = reader["reference"].ToString()!;

                liste.Add(r);
            }

            return liste;
        }
    }
}
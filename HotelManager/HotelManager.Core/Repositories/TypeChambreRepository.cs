using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using HotelManager.Core.Data;
using HotelManager.Core.Models;
using HotelManager.Core.Interfaces;

namespace HotelManager.Core.Repositories
{
    public class TypeChambreRepository : IRepository<TypeChambre>
    {
        // READ
        public List<TypeChambre> Afficher()
        {
            var liste = new List<TypeChambre>();
            using var cn = Database.GetConnection();
            using var cmd = new SqlCommand(@"SELECT idType, nom, description,
                tarifNuit, capacite, image FROM dbo.TypeChambre ORDER BY idType", cn);
            cn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                liste.Add(new TypeChambre
                {
                    IdType = reader.GetInt32(0),
                    Nom = reader.GetString(1),
                    Description = reader.IsDBNull(2) ? null : reader.GetString(2),
                    TarifNuit = reader.GetDecimal(3),
                    Capacite = reader.GetInt32(4),
                    Image = reader.IsDBNull(5) ? null : reader.GetString(5)
                });
            }
            return liste;
        }

        // CREATE
        public void Ajouter(TypeChambre type)
        {
            Valider(type);
            using var cn = Database.GetConnection();
            using var cmd = new SqlCommand(@"INSERT INTO dbo.TypeChambre
                (nom, description, tarifNuit, capacite, image)
                VALUES (@nom, @description, @tarifNuit, @capacite, @image)", cn);
            AjouterParametres(cmd, type);
            cn.Open();
            cmd.ExecuteNonQuery();
        }

        // UPDATE
        public void Modifier(TypeChambre type)
        {
            Valider(type);
            using var cn = Database.GetConnection();
            using var cmd = new SqlCommand(@"UPDATE dbo.TypeChambre
                SET nom=@nom, description=@description, tarifNuit=@tarifNuit,
                    capacite=@capacite, image=@image WHERE idType=@idType", cn);
            AjouterParametres(cmd, type);
            cmd.Parameters.Add("@idType", SqlDbType.Int).Value = type.IdType;
            cn.Open();
            if (cmd.ExecuteNonQuery() == 0)
                throw new InvalidOperationException("Type de chambre introuvable.");
        }

        // DELETE : les cles etrangeres empechent de supprimer un type utilise.
        public void Supprimer(int id)
        {
            using var cn = Database.GetConnection();
            using var cmd = new SqlCommand("DELETE FROM dbo.TypeChambre WHERE idType=@idType", cn);
            cmd.Parameters.Add("@idType", SqlDbType.Int).Value = id;
            cn.Open();
            if (cmd.ExecuteNonQuery() == 0)
                throw new InvalidOperationException("Type de chambre introuvable.");
        }

        private static void Valider(TypeChambre type)
        {
            if (string.IsNullOrWhiteSpace(type.Nom) || type.Nom.Trim().Length > 100)
                throw new ArgumentException("Nom obligatoire (100 caracteres maximum).");
            if (type.TarifNuit < 0 || type.TarifNuit > 99999999.99m ||
                decimal.Round(type.TarifNuit, 2) != type.TarifNuit)
                throw new ArgumentException("Tarif invalide (2 decimales maximum).");
            if (type.Capacite < 1) throw new ArgumentException("Capacite invalide.");
            if ((type.Description?.Length ?? 0) > 1000 || (type.Image?.Length ?? 0) > 500)
                throw new ArgumentException("Description ou chemin image trop long.");
        }
        private static void AjouterParametres(SqlCommand cmd, TypeChambre type)
        {
            cmd.Parameters.Add("@nom", SqlDbType.NVarChar, 100).Value = type.Nom.Trim();
            cmd.Parameters.Add("@description", SqlDbType.NVarChar, 1000).Value =
                (object?)type.Description ?? DBNull.Value;
            var tarif = cmd.Parameters.Add("@tarifNuit", SqlDbType.Decimal);
            tarif.Precision = 10;
            tarif.Scale = 2;
            tarif.Value = type.TarifNuit;
            cmd.Parameters.Add("@capacite", SqlDbType.Int).Value = type.Capacite;
            cmd.Parameters.Add("@image", SqlDbType.NVarChar, 500).Value =
                (object?)type.Image ?? DBNull.Value;
        }
    }
}

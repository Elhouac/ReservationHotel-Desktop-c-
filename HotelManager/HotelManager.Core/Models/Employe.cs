using System;

namespace HotelManager.Core.Models
{
    public class Employe : Personne
    {
        private string role = "Employe";
        public string Fonction { get; set; } = "";
        // L'identifiant SQL idEmploye correspond a IdPersonne.
        public override string Role
        {
            get => role;
            set
            {
                if (value != "Admin" && value != "Employe")
                    throw new ArgumentException("Role employe invalide.");
                role = value;
            }
        }
        public Employe() { }
        public Employe(string nom, string prenom, string email,
                       string fonction, string role = "Employe")
            : base(nom, prenom, email)
        {
            Fonction = fonction;
            Role = role;
        }
        public override string GetRole() => Role;
        public bool EstAdmin() => Role == "Admin";
    }
}

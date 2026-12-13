using System;

namespace HotelManager.Core.Models
{
    public class Client : Personne
    {
        public string? Adresse { get; set; }
        // L'identifiant SQL idClient correspond a IdPersonne.
        public override string Role
        {
            get => "Client";
            set
            {
                if (value != "Client")
                    throw new ArgumentException("Un client doit avoir le role Client.");
            }
        }
        public Client() { }
        public Client(string nom, string prenom, string email, string? adresse)
            : base(nom, prenom, email)
        {
            Adresse = adresse;
        }
        public override string GetRole() => Role;
    }
}

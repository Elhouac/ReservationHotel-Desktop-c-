namespace HotelManager.Core.Models
{
    public abstract class Personne
    {
        public int IdPersonne { get; set; }
        public string Nom { get; set; } = "";
        public string Prenom { get; set; } = "";
        public string Email { get; set; } = "";
        public string? Telephone { get; set; }
        public string PasswordHash { get; set; } = "";
        public abstract string Role { get; set; }
        public bool Actif { get; set; } = true;

        protected Personne() { }
        protected Personne(string nom, string prenom, string email)
        {
            Nom = nom;
            Prenom = prenom;
            Email = email;
        }
        public string NomComplet() => Nom + " " + Prenom;
        public abstract string GetRole();
    }
}

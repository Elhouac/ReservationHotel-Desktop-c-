using HotelManager.Core.Models;

namespace HotelManager.Core.Services
{
    public static class SessionService
    {
        public static Personne? Utilisateur { get; private set; }

        public static bool EstConnecte => Utilisateur is not null;

        public static void Ouvrir(Personne utilisateur)
        {
            Utilisateur = utilisateur ?? throw new ArgumentNullException(nameof(utilisateur));
        }

        public static void Fermer()
        {
            Utilisateur = null;
        }

        public static Client ClientConnecte()
        {
            return Utilisateur as Client
                ?? throw new InvalidOperationException("Un client doit être connecté pour effectuer cette opération.");
        }

        public static Employe EmployeConnecte()
        {
            return Utilisateur as Employe
                ?? throw new InvalidOperationException("Un employé doit être connecté pour effectuer cette opération.");
        }
    }
}

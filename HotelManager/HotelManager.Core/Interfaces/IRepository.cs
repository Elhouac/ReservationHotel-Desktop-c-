using System.Collections.Generic;
namespace HotelManager.Core.Interfaces
{
    public interface IRepository<T>
    {
        List<T> Afficher();
        void Ajouter(T objet);
        void Modifier(T objet);
        void Supprimer(int id);
    }
}

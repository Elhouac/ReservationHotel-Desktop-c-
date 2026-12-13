using System;
using System.Windows;
using HotelManager.Core.Repositories;

namespace HotelManager.BackOffice
{
    public static class Journal
    {
        public static void Enregistrer(string action, string details)
        {
            try
            {
                HistoriqueRepository repo =
                    new HistoriqueRepository();

                repo.Ajouter(action, details);
            }
            catch (Exception)
            {
                MessageBox.Show(
                    "Action effectuée, mais historique non enregistré !");
            }
        }
    }
}
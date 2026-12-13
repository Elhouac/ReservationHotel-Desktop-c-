using System;
using System.Windows;
using HotelManager.Core.Repositories;

namespace HotelManager.BackOffice
{
    public partial class HistoriqueWindow : Window
    {
        HistoriqueRepository repo = new HistoriqueRepository();

        public HistoriqueWindow()
        {
            InitializeComponent();
            ChargerHistorique();
        }

        private void ChargerHistorique()
        {
            try
            {
                DgHistorique.ItemsSource = repo.Afficher();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void Actualiser_Click(object sender,
                                     RoutedEventArgs e)
        {
            ChargerHistorique();
        }
    }
}
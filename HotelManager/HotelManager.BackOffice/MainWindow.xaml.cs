using System;
using System.Windows;
using System.Windows.Controls;
using HotelManager.Core.Repositories;
using HotelManager.Core.Services;
using HotelManager.BackOffice.Views;

namespace HotelManager.BackOffice
{
    public partial class MainWindow : Window
    {
        DashboardRepository repo = new DashboardRepository();

        public MainWindow()
        {
            InitializeComponent();
            ChargerDashboard();
        }

        private void Clients_Click(object sender, RoutedEventArgs e)
        {
            OuvrirVue(new ClientsView(), "Gestion des clients");
        }

        private void Reservations_Click(object sender, RoutedEventArgs e)
        {
            OuvrirVue(new ReservationsView(), "Gestion des réservations");
        }

        private static void OuvrirVue(UserControl vue, string titre)
        {
            new Window
            {
                Title = titre,
                Content = vue,
                Width = 1100,
                Height = 700,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            }.ShowDialog();
        }

        private void ChargerDashboard()
        {
            try
            {
                TxtChambres.Text =
                    repo.NombreChambres().ToString();

                TxtMaintenance.Text =
                    repo.NombreMaintenance().ToString();

                TxtReservations.Text =
                    repo.NombreReservations().ToString();

                TxtEmployes.Text =
                    repo.NombreEmployes().ToString();

                TxtPaiements.Text =
                    repo.TotalPaiements().ToString("F2") + " DH";

                TxtAlertes.Text =
                    repo.NombreAlertes().ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void Types_Click(object sender, RoutedEventArgs e)
        {
            TypeChambreWindow f = new TypeChambreWindow();
            f.ShowDialog();
            ChargerDashboard();
        }

        private void Chambres_Click(object sender, RoutedEventArgs e)
        {
            ChambreWindow f = new ChambreWindow();
            f.ShowDialog();
            ChargerDashboard();
        }

        private void Employes_Click(object sender, RoutedEventArgs e)
        {
            EmployeWindow f = new EmployeWindow();
            f.ShowDialog();
            ChargerDashboard();
        }

        private void Paiements_Click(object sender, RoutedEventArgs e)
        {
            PaiementWindow f = new PaiementWindow();
            f.ShowDialog();
            ChargerDashboard();
        }

        private void Alertes_Click(object sender, RoutedEventArgs e)
        {
            AlerteWindow f = new AlerteWindow();
            f.ShowDialog();
            ChargerDashboard();
        }

        private void Actualiser_Click(object sender, RoutedEventArgs e)
        {
            ChargerDashboard();
        }

        private void Export_Click(object sender, RoutedEventArgs e)
        {
            ExportWindow f = new ExportWindow();
            f.ShowDialog();
        }
        private void Historique_Click(object sender, RoutedEventArgs e)
        {
            HistoriqueWindow f = new HistoriqueWindow();
            f.ShowDialog();
        }
        private void Quitter_Click(object sender, RoutedEventArgs e)
        {
            SessionService.Fermer();
            Close();
        }
    }
}
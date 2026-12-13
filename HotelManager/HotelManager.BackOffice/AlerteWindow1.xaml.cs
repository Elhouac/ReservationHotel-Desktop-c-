using System;
using System.Windows;
using HotelManager.Core.Models;
using HotelManager.Core.Repositories;

namespace HotelManager.BackOffice
{
    public partial class AlerteWindow : Window
    {
        AlerteRepository repo = new AlerteRepository();

        public AlerteWindow()
        {
            InitializeComponent();
            ChargerAlertes();
        }

        private void ChargerAlertes()
        {
            try
            {
                var liste = repo.Afficher();

                DgAlertes.ItemsSource = liste;

                int compteur = 0;

                foreach (Alerte a in liste)
                {
                    if (a.Lue == false)
                    {
                        compteur++;
                    }
                }

                TxtNombre.Text =
                    "Alertes non lues : " + compteur;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void Lire_Click(object sender,
                               RoutedEventArgs e)
        {
            Alerte? a = DgAlertes.SelectedItem as Alerte;

            if (a == null)
            {
                MessageBox.Show("Sélectionner une alerte !");
                return;
            }

            try
            {
                repo.MarquerCommeLue(a.IdAlerte);
                Journal.Enregistrer("Lecture alerte", "ID : " + a.IdAlerte);

                ChargerAlertes();

                MessageBox.Show("Alerte marquée comme lue !");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void ToutLire_Click(object sender,
                                   RoutedEventArgs e)
        {
            try
            {
                repo.MarquerToutesCommeLues();
                Journal.Enregistrer("Lecture alertes", "Toutes les alertes");

                ChargerAlertes();

                MessageBox.Show("Toutes les alertes sont lues !");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void Actualiser_Click(object sender,
                                     RoutedEventArgs e)
        {
            ChargerAlertes();
        }
    }
}
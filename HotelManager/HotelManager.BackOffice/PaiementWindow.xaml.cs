using System;
using System.Windows;
using HotelManager.Core.Models;
using HotelManager.Core.Repositories;

namespace HotelManager.BackOffice
{
    public partial class PaiementWindow : Window
    {
        PaiementRepository repo = new PaiementRepository();

        public PaiementWindow()
        {
            InitializeComponent();

            try
            {
                CmbReservation.ItemsSource =
                    repo.AfficherReservations();

                ChargerPaiements();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void ChargerPaiements()
        {
            var liste = repo.Afficher();

            DgPaiements.ItemsSource = liste;

            decimal total = 0;

            foreach (Paiement p in liste)
            {
                if (p.Statut == "Valide")
                {
                    total = total + p.Montant;
                }
            }

            TxtTotal.Text = "Total encaissé : "
                + total.ToString("F2") + " DH";
        }

        private void Ajouter_Click(object sender,
                                   RoutedEventArgs e)
        {
            if (CmbReservation.SelectedValue == null)
            {
                MessageBox.Show("Choisir une réservation !");
                return;
            }

            decimal montant;

            if (!decimal.TryParse(TxtMontant.Text, out montant)
                || montant <= 0
                || decimal.Round(montant, 2) != montant)
            {
                MessageBox.Show("Montant invalide !");
                return;
            }

            try
            {
                Paiement p = new Paiement();

                p.IdReservation =
                    (int)CmbReservation.SelectedValue;

                p.Montant = montant;
                p.ModePaiement = CmbMode.Text;

                repo.Ajouter(p);
                Journal.Enregistrer("Ajout paiement", "Reservation " + p.IdReservation + " - " + p.Montant + " DH");

                ChargerPaiements();
                Vider();

                MessageBox.Show("Paiement ajouté !");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void Annuler_Click(object sender,
                                   RoutedEventArgs e)
        {
            Paiement? p = DgPaiements.SelectedItem as Paiement;

            if (p == null)
            {
                MessageBox.Show("Sélectionner un paiement !");
                return;
            }

            if (MessageBox.Show("Annuler ce paiement ?",
                "Confirmation",
                MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                try
                {
                    repo.Annuler(p.IdPaiement);
                    Journal.Enregistrer("Annulation paiement", "ID : " + p.IdPaiement);

                    ChargerPaiements();
                    Vider();

                    MessageBox.Show("Paiement annulé !");
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void Vider()
        {
            TxtMontant.Clear();
            CmbReservation.SelectedIndex = -1;
            CmbMode.SelectedIndex = 0;
            DgPaiements.SelectedItem = null;
        }

        private void Vider_Click(object sender,
                                 RoutedEventArgs e)
        {
            Vider();
        }
    }
}
using System;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Data.SqlClient;
using Microsoft.Win32;
using HotelManager.Core.Models;
using HotelManager.Core.Repositories;

namespace HotelManager.BackOffice
{
    public partial class TypeChambreWindow : Window
    {
        private readonly TypeChambreRepository repository = new TypeChambreRepository();
        private int idSelectionne;

        public TypeChambreWindow()
        {
            InitializeComponent();
            try { ChargerDonnees(); }
            catch (Exception ex) { AfficherErreur(ex); }
        }
        private void ChargerDonnees()
        {
            DgTypes.ItemsSource = repository.Afficher();
            ViderFormulaire();
        }
        private TypeChambre LireFormulaire()
        {
            if (string.IsNullOrWhiteSpace(TxtNom.Text))
                throw new ArgumentException("Le nom est obligatoire.");
            if (!decimal.TryParse(TxtTarif.Text, out decimal tarif) || tarif < 0)
                throw new ArgumentException("Tarif invalide.");
            if (!int.TryParse(TxtCapacite.Text, out int capacite) || capacite <= 0)
                throw new ArgumentException("Capacité invalide.");
            return new TypeChambre
            {
                IdType = idSelectionne,
                Nom = TxtNom.Text.Trim(),
                Description = string.IsNullOrWhiteSpace(TxtDescription.Text) ? null : TxtDescription.Text.Trim(),
                TarifNuit = tarif,
                Capacite = capacite,
                Image = string.IsNullOrWhiteSpace(TxtImage.Text) ? null : TxtImage.Text.Trim()
            };
        }
        private void BtnAjouter_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                repository.Ajouter(LireFormulaire());
                Journal.Enregistrer("Ajout type chambre", TxtNom.Text);
                MessageBox.Show("Ajout effectué !");
                ChargerDonnees();
            }
            catch (Exception ex) { AfficherErreur(ex); }
        }
        private void BtnModifier_Click(object sender, RoutedEventArgs e)
        {
            if (idSelectionne == 0) { MessageBox.Show("Sélectionnez un type."); return; }
            try
            {
                repository.Modifier(LireFormulaire());
                Journal.Enregistrer("Modification type chambre", TxtNom.Text);
                MessageBox.Show("Modification effectuée !");
                ChargerDonnees();
            }
            catch (Exception ex) { AfficherErreur(ex); }
        }
        private void BtnSupprimer_Click(object sender, RoutedEventArgs e)
        {
            if (idSelectionne == 0) { MessageBox.Show("Sélectionnez un type."); return; }
            if (MessageBox.Show("Supprimer ce type ?", "Confirmation", MessageBoxButton.YesNo,
                    MessageBoxImage.Question) != MessageBoxResult.Yes) return;
            try
            {
                repository.Supprimer(idSelectionne);
                Journal.Enregistrer("Suppression type chambre", "ID : " + idSelectionne);
                MessageBox.Show("Suppression effectuée !");
                ChargerDonnees();
            }
            catch (Exception ex) { AfficherErreur(ex); }
        }
        private void DgTypes_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (DgTypes.SelectedItem is TypeChambre type)
            {
                idSelectionne = type.IdType;
                TxtNom.Text = type.Nom;
                TxtDescription.Text = type.Description ?? "";
                TxtTarif.Text = type.TarifNuit.ToString();
                TxtCapacite.Text = type.Capacite.ToString();
                TxtImage.Text = type.Image ?? "";
            }
            else idSelectionne = 0;
        }
        private void ViderFormulaire()
        {
            DgTypes.SelectedItem = null;
            idSelectionne = 0;
            TxtNom.Clear(); TxtDescription.Clear(); TxtTarif.Clear();
            TxtCapacite.Clear(); TxtImage.Clear();
        }
        private void BtnVider_Click(object sender, RoutedEventArgs e) => ViderFormulaire();
        private void BtnActualiser_Click(object sender, RoutedEventArgs e)
        {
            try { ChargerDonnees(); }
            catch (Exception ex) { AfficherErreur(ex); }
        }
        private void BtnImage_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog { Filter = "Images|*.jpg;*.jpeg;*.png;*.bmp|Tous les fichiers|*.*" };
            if (dialog.ShowDialog() == true) TxtImage.Text = dialog.FileName;
        }
        private static void AfficherErreur(Exception ex)
        {
            string message = ex.Message;
            if (ex is SqlException sql)
            {
                if (sql.Number == 547) message = "Opération refusée : ce type est utilisé ou une contrainte SQL n'est pas respectée.";
                if (sql.Number == 2627 || sql.Number == 2601) message = "Ce nom existe déjà.";
            }
            MessageBox.Show(message, "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}

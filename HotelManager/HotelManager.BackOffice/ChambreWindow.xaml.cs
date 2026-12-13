using System;
using System.Windows;
using System.Windows.Controls;
using HotelManager.Core.Models;
using HotelManager.Core.Repositories;

namespace HotelManager.BackOffice
{
    public partial class ChambreWindow : Window
    {
        ChambreRepository repo = new ChambreRepository();

        TypeChambreRepository typeRepo =
            new TypeChambreRepository();

        public ChambreWindow()
        {
            InitializeComponent();

            try
            {
                CmbType.ItemsSource = typeRepo.Afficher();
                ChargerChambres();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void ChargerChambres()
        {
            DgChambres.ItemsSource = repo.Afficher();
        }

        private bool Valider()
        {
            if (string.IsNullOrWhiteSpace(TxtNumero.Text)
                || CmbType.SelectedValue == null)
            {
                MessageBox.Show("Remplir les champs !");
                return false;
            }

            return true;
        }

        private void Ajouter_Click(object sender,
                                   RoutedEventArgs e)
        {
            if (!Valider())
                return;

            try
            {
                Chambre c = new Chambre();

                c.Numero = TxtNumero.Text.Trim();
                c.IdType = (int)CmbType.SelectedValue;
                c.Etat = CmbEtat.Text;

                repo.Ajouter(c);
                Journal.Enregistrer("Ajout chambre", "Chambre " + c.Numero);

                ChargerChambres();
                Vider();

                MessageBox.Show("Chambre ajoutée !");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void Modifier_Click(object sender,
                                    RoutedEventArgs e)
        {
            Chambre? c = DgChambres.SelectedItem as Chambre;

            if (c == null)
            {
                MessageBox.Show("Sélectionner une chambre !");
                return;
            }

            if (!Valider())
                return;

            try
            {
                c.Numero = TxtNumero.Text.Trim();
                c.IdType = (int)CmbType.SelectedValue;
                c.Etat = CmbEtat.Text;

                repo.Modifier(c);
                Journal.Enregistrer("Modification chambre", "Chambre " + c.Numero);

                ChargerChambres();
                Vider();

                MessageBox.Show("Chambre modifiée !");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void Supprimer_Click(object sender,
                                     RoutedEventArgs e)
        {
            Chambre? c = DgChambres.SelectedItem as Chambre;

            if (c == null)
            {
                MessageBox.Show("Sélectionner une chambre !");
                return;
            }

            if (MessageBox.Show("Confirmer la suppression ?",
                "Confirmation",
                MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                try
                {
                    repo.Supprimer(c.IdChambre);
                    Journal.Enregistrer("Suppression chambre", "Chambre " + c.Numero);

                    ChargerChambres();
                    Vider();

                    MessageBox.Show("Chambre supprimée !");
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void DgChambres_SelectionChanged(
            object sender, SelectionChangedEventArgs e)
        {
            Chambre? c = DgChambres.SelectedItem as Chambre;

            if (c != null)
            {
                TxtNumero.Text = c.Numero;
                CmbType.SelectedValue = c.IdType;

                if (c.Etat == "Active")
                    CmbEtat.SelectedIndex = 0;
                else
                    CmbEtat.SelectedIndex = 1;
            }
        }

        private void Vider()
        {
            TxtNumero.Clear();
            CmbType.SelectedIndex = -1;
            CmbEtat.SelectedIndex = 0;
            DgChambres.SelectedItem = null;
        }

        private void Vider_Click(object sender,
                                 RoutedEventArgs e)
        {
            Vider();
        }
    }
}
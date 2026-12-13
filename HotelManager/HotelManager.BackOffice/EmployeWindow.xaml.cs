using System;
using System.Windows;
using System.Windows.Controls;
using HotelManager.Core.Models;
using HotelManager.Core.Repositories;
using HotelManager.Core.Services;

namespace HotelManager.BackOffice
{
    public partial class EmployeWindow : Window
    {
        EmployeRepository repo = new EmployeRepository();

        public EmployeWindow()
        {
            InitializeComponent();

            try
            {
                ChargerEmployes();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void ChargerEmployes()
        {
            DgEmployes.ItemsSource = repo.Afficher();
        }

        private bool Valider()
        {
            if (string.IsNullOrWhiteSpace(TxtNom.Text)
                || string.IsNullOrWhiteSpace(TxtPrenom.Text)
                || string.IsNullOrWhiteSpace(TxtEmail.Text)
                || string.IsNullOrWhiteSpace(TxtFonction.Text))
            {
                MessageBox.Show("Remplir les champs obligatoires !");
                return false;
            }

            return true;
        }

        private void Ajouter_Click(object sender,
                                   RoutedEventArgs e)
        {
            if (!Valider())
                return;

            if (TxtPassword.Password.Length < 8)
            {
                MessageBox.Show("Mot de passe : 8 caractères minimum !");
                return;
            }

            try
            {
                Employe emp = new Employe();

                emp.Nom = TxtNom.Text.Trim();
                emp.Prenom = TxtPrenom.Text.Trim();
                emp.Email = TxtEmail.Text.Trim().ToLower();
                emp.Telephone = TxtTelephone.Text;
                emp.Fonction = TxtFonction.Text.Trim();

                emp.PasswordHash = PasswordService.Hacher(
                    TxtPassword.Password);

                repo.Ajouter(emp);
                Journal.Enregistrer("Ajout employe", emp.Nom + " " + emp.Prenom);

                ChargerEmployes();
                Vider();

                MessageBox.Show("Employé ajouté !");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void Modifier_Click(object sender,
                                    RoutedEventArgs e)
        {
            Employe? emp = DgEmployes.SelectedItem as Employe;

            if (emp == null)
            {
                MessageBox.Show("Sélectionner un employé !");
                return;
            }

            if (!Valider())
                return;

            try
            {
                emp.Nom = TxtNom.Text.Trim();
                emp.Prenom = TxtPrenom.Text.Trim();
                emp.Email = TxtEmail.Text.Trim().ToLower();
                emp.Telephone = TxtTelephone.Text;
                emp.Fonction = TxtFonction.Text.Trim();

                repo.Modifier(emp);
                Journal.Enregistrer("Modification employe", "ID : " + emp.IdPersonne);

                ChargerEmployes();
                Vider();

                MessageBox.Show("Employé modifié !");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void Supprimer_Click(object sender,
                                     RoutedEventArgs e)
        {
            Employe? emp = DgEmployes.SelectedItem as Employe;

            if (emp == null)
            {
                MessageBox.Show("Sélectionner un employé !");
                return;
            }

            if (MessageBox.Show("Désactiver cet employé ?",
                "Confirmation",
                MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                try
                {
                    repo.Supprimer(emp.IdPersonne);
                    Journal.Enregistrer("Desactivation employe", "ID : " + emp.IdPersonne);

                    ChargerEmployes();
                    Vider();

                    MessageBox.Show("Employé désactivé !");
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void DgEmployes_SelectionChanged(
            object sender, SelectionChangedEventArgs e)
        {
            Employe? emp = DgEmployes.SelectedItem as Employe;

            if (emp != null)
            {
                TxtNom.Text = emp.Nom;
                TxtPrenom.Text = emp.Prenom;
                TxtEmail.Text = emp.Email;
                TxtTelephone.Text = emp.Telephone;
                TxtFonction.Text = emp.Fonction;
                TxtPassword.Clear();
            }
        }

        private void Vider()
        {
            TxtNom.Clear();
            TxtPrenom.Clear();
            TxtEmail.Clear();
            TxtTelephone.Clear();
            TxtFonction.Clear();
            TxtPassword.Clear();

            DgEmployes.SelectedItem = null;
        }

        private void Vider_Click(object sender,
                                 RoutedEventArgs e)
        {
            Vider();
        }
    }
}
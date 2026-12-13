using HotelManager.Core.Services;
using HotelManager.FrontOffice.Views;
using System.Windows;

namespace HotelManager.FrontOffice
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            Contenu.Content = new AccueilView();
        }

        private void BtnAccueil_Click(object sender, RoutedEventArgs e) => Contenu.Content = new AccueilView();
        private void BtnChambres_Click(object sender, RoutedEventArgs e) => Contenu.Content = new ChambresView();
        private void BtnReservations_Click(object sender, RoutedEventArgs e) => Contenu.Content = new MesReservationsView();

        private void BtnDeconnexion_Click(object sender, RoutedEventArgs e)
        {
            SessionService.Fermer();
            var login = new LoginWindow();
            Application.Current.MainWindow = login;
            login.Show();
            Close();
        }
    }
}
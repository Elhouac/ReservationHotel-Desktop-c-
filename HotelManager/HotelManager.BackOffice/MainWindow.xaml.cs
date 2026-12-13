using System.Windows;

namespace HotelManager.BackOffice
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Types_Click(object sender, RoutedEventArgs e)
        {
            TypeChambreWindow f = new TypeChambreWindow();
            f.ShowDialog();
        }

        private void Chambres_Click(object sender, RoutedEventArgs e)
        {
            ChambreWindow f = new ChambreWindow();
            f.ShowDialog();
        }

        private void Employes_Click(object sender, RoutedEventArgs e)
        {
            EmployeWindow f = new EmployeWindow();
            f.ShowDialog();
        }

        private void Paiements_Click(object sender, RoutedEventArgs e)
        {
            PaiementWindow f = new PaiementWindow();
            f.ShowDialog();
        }

        private void Alertes_Click(object sender, RoutedEventArgs e)
        {
            AlerteWindow f = new AlerteWindow();
            f.ShowDialog();
        }
    }
}
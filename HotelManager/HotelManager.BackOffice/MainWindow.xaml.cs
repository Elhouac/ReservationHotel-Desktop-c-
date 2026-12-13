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
            TypeChambreWindow fenetre = new TypeChambreWindow();
            fenetre.ShowDialog();
        }

        private void Chambres_Click(object sender, RoutedEventArgs e)
        {
            ChambreWindow fenetre = new ChambreWindow();
            fenetre.ShowDialog();
        }
        private void Employes_Click(object sender, RoutedEventArgs e)
        {
            EmployeWindow fenetre = new EmployeWindow();
            fenetre.ShowDialog();
        }
    }
}
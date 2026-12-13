using HotelManager.Core.Data;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace HotelManager.BackOffice
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();


            //try
            //{
            //     SqlConnectionTest();
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show(ex.Message);
            //}
        }

        //private void SqlConnectionTest()
        //{
        //    using var connexion = Database.GetConnection();

        //    connexion.Open();

        //    MessageBox.Show("Connexion réussie !");
        //}
    }
}
using CMD_Clinics_UI.Views.ClinicViews;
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

namespace CMD_Clinics_UI
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
        private void GetAllClinicsClick(object sender, RoutedEventArgs e)
        {
            // Create an instance of your UserControl
            var userControl = new GetAllClinicsView();

            // Add it to the UserControlContainer
            GetAllClinicsContainer.Content = userControl;

            // Make the container visible
            GetAllClinicsContainer.Visibility = Visibility.Visible;
        }
    }
}
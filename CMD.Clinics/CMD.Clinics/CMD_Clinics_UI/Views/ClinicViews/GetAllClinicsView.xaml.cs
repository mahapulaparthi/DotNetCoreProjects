using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace CMD_Clinics_UI.Views.ClinicViews
{
    /// <summary>
    /// Interaction logic for GetAllClinicsView.xaml
    /// </summary>
    public partial class GetAllClinicsView : UserControl
    {
        public GetAllClinicsView()
        {
            InitializeComponent();
        }
        private void AddClinicClick(object sender, RoutedEventArgs e)
        {
            // Create an instance of your UserControl
            (this.Parent as ContentControl).Content = new AddClinicView();

        }
    }
}

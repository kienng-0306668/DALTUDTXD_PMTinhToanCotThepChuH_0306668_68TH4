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

namespace LTUDTXD_PMTINHTOANCOTTHEP_0306668_68TH4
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
        private async void btnRun_Click(object sender, RoutedEventArgs e)
        {

        }
        public void UpdateConnectionStatus(bool isConnected)
        {
            if (isConnected)
            {
                StatusCircle.Fill = System.Windows.Media.Brushes.LimeGreen;
                StatusText.Text = "Connected";
            }
            else
            {
                StatusCircle.Fill = System.Windows.Media.Brushes.Gray;
                StatusText.Text = "Disconnected";
            }
        }

    }
}

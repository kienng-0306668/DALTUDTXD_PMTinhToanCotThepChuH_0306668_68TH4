using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Metadata.W3cXsd2001;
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

namespace LTUDTXD_PMTINHTOANCOTTHEP_0306668_68TH4.View
{
    /// <summary>
    /// Interaction logic for UC_Ribbon.xaml
    /// </summary>
    public partial class UC_Ribbon : UserControl
    {
        public UC_Ribbon()
        {
            InitializeComponent();
        }
        private void btnOpen_Click(object sender, RoutedEventArgs e)
        {
            // Code xử lý mở file (OpenFileDialog)
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            // Code xử lý lưu file (SaveFileDialog)
        }
        private async void btnEtabs_Click(object sender, RoutedEventArgs e)
        {
            pbLoading.Visibility = Visibility.Visible;
            txtLoadingStatus.Visibility = Visibility.Visible;

            try
            {
               MessageBox.Show("Đã kết nối ETABS thành công!", "Kết nối Etabs");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không kết nối được ETABS!\n" + ex.Message);

                var mainWindow = Window.GetWindow(this) as MainWindow;
                if (mainWindow != null)
                    mainWindow.UpdateConnectionStatus(false);
            }
            finally
            {
                pbLoading.Visibility = Visibility.Collapsed;
                txtLoadingStatus.Visibility = Visibility.Collapsed;
            }
        }
        private void btnVatLieu_Click(object sender, RoutedEventArgs e)
        {

          
        }

        private void btnThongSo_Click(object sender, RoutedEventArgs e)
        {
        }

        private void btnMatBang_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Đang chuyển sang chế độ xem Mặt Bằng.");
        }

        private void btn3D_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Đang chuyển sang chế độ xem 3D.");
        }

        private void btnZoomIn_Click(object sender, RoutedEventArgs e)
        {
            // Code xử lý phóng to
        }

        private void btnZoomOut_Click(object sender, RoutedEventArgs e)
        {
            // Code xử lý thu nhỏ
        }
    }
}

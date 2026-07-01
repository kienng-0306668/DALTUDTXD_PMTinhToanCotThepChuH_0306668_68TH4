using System.Windows;
using System.Windows.Controls;

namespace LTUDTXD_PMTINHTOANCOTTHEP_0306668_68TH4.ViewModel
{
    public partial class ThôngsoWindow : UserControl
    {
        public ThôngsoWindow()
        {
            InitializeComponent();
        }

        private void btnXacNhan_Click(object sender, RoutedEventArgs e)
        {
            // Viết code xử lý khi nhấn nút ở đây
            MessageBox.Show("Đã xác nhận thông số!");
        }
    }
}

using ETABSv1;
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
using LTUDTXD_PMTINHTOANCOTTHEP_0306668_68TH4.Model;

namespace LTUDTXD_PMTINHTOANCOTTHEP_0306668_68TH4
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        // 🔥 Tạo một biến toàn cục trong class để lưu trữ mô hình ETABS sau khi kết nối thành công
        private cSapModel _mySapModel;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void btnRun_Click(object sender, RoutedEventArgs e) // Sửa lại đúng tên hàm nút bấm của bạn
        {
            try
            {
                if (_mySapModel == null)
                {
                    System.Windows.MessageBox.Show("Chưa kết nối được với mô hình ETABS!");
                    return;
                }

                // 🛑 THÔNG BÁO KIỂM TRA 1
                System.Windows.MessageBox.Show("Bước 1: Bắt đầu quét danh sách cột từ ETABS...");

                EtabsService etabsService = new EtabsService(_mySapModel);
                List<Column> listColumns = etabsService.GetColumns();

                // Kiểm tra xem có bốc được cột nào không
                if (listColumns == null || listColumns.Count == 0)
                {
                    System.Windows.MessageBox.Show("DỪNG LẠI: Hàm GetColumns() trả về 0 cột! Không có cấu kiện nào để tính. Hãy kiểm tra lại hàm GetColumns().");
                    return;
                }

                // 🛑 THÔNG BÁO KIỂM TRA 2
                System.Windows.MessageBox.Show($"Bước 2: Tìm thấy {listColumns.Count} cột. Tiến hành lấy nội lực từ ETABS...");

                // Gán kích thước mẫu để test thuật toán
                foreach (var col in listColumns)
                {
                    col.B= 300; // mm
                    col.H = 400; // mm
                }

                // Gọi hàm bốc nội lực theo Load Case (Đảm bảo truyền đúng tên, ví dụ "DEAD")
                etabsService.UpdateForcesByLoadCase(listColumns, "DEAD");

                // 🛑 THÔNG BÁO KIỂM TRA 3
                System.Windows.MessageBox.Show("Bước 3: Đang đẩy dữ liệu vào hàm TinhToan.KiemTraCot...");

                List<KetQua> ketQuaTinhToan = TinhToan.KiemTraCot(listColumns);

                // SỬA CHỖ NÀY: Kiểm tra xem danh sách kết quả có phần tử nào không trước khi gọi [0]
                if (ketQuaTinhToan == null || ketQuaTinhToan.Count == 0)
                {
                    System.Windows.MessageBox.Show("DỪNG LẠI: Hàm TinhToan.KiemTraCot tính xong nhưng trả về danh sách rỗng!");
                    return;
                }

                // Nếu có dữ liệu rồi thì mới hiển thị phần tử [0] để tránh sập code
                System.Windows.MessageBox.Show($"THÀNH CÔNG! Đã tính toán xong {ketQuaTinhToan.Count} cột.\n" +
                                                $"Cột đầu tiên có Ratio = {ketQuaTinhToan[0].Ratio} | Status = {ketQuaTinhToan[0].Status}");

                dataGridResult.ItemsSource = null;
                dataGridResult.ItemsSource = ketQuaTinhToan;
            }
            catch (Exception ex)
            {
                // 🔴 ĐÂY LÀ LƯỚI HỨNG LỖI: Nếu code bị sập ở bất kỳ dòng nào, nó sẽ hiện nguyên hình ở đây!
                System.Windows.MessageBox.Show($"CODE BỊ SẬP GIỮA CHỪNG!\n" +
                                                $"Nguyên nhân lỗi: {ex.Message}\n\n" +
                                                $"Vị trí lỗi (StackTrace): {ex.StackTrace}");
            }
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

        // 🔥 ĐÃ SỬA: Lưu mô hình truyền từ UC_Ribbon vào biến nội bộ của MainWindow
        internal void SetSapModel(cSapModel mySapModel)
        {
            _mySapModel = mySapModel;
        }
    }
}
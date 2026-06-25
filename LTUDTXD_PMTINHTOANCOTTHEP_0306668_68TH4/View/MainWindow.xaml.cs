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

        private async void btnRun_Click(object sender, RoutedEventArgs e)
        {
            if (_mySapModel == null)
            {
                MessageBox.Show("Chưa kết nối với ETABS!", "Thông báo");
                return;
            }

            try
            {
                int numberNames = 0;
                string[] frameNames = Array.Empty<string>();

                // Lấy danh sách tất cả các Frame từ ETABS
                int ret = _mySapModel.FrameObj.GetNameList(ref numberNames, ref frameNames);

                if (ret != 0 || numberNames == 0)
                {
                    MessageBox.Show("Không lấy được dữ liệu cấu kiện từ mô hình.", "Thông báo");
                    return;
                }

                // Tạo danh sách để lưu các cột tìm thấy
                List<Column> listColumns = new List<Column>();

                foreach (string fName in frameNames)
                {
                    eFrameDesignOrientation orientation = eFrameDesignOrientation.Null;
                    _mySapModel.FrameObj.GetDesignOrientation(fName, ref orientation);

                    // Chỉ lọc lấy các cấu kiện là Cột
                    if (orientation == eFrameDesignOrientation.Column)
                    {
                        string propName = "";
                        string sAuto = "";
                        _mySapModel.FrameObj.GetSection(fName, ref propName, ref sAuto);

                        // --- PHẦN TÍNH TOÁN RATIO ---
                        // Tạm thời để mặc định/giả lập, sau này bạn viết hàm tính toán cốt thép 
                        // dựa vào lực lấy từ ETABS để tính ra Ratio thực tế nhé.
                        double dummyRatio = Math.Round(new Random().NextDouble() * 1.5, 2);
                        string status = dummyRatio <= 1.0 ? "OK" : "NG";

                        // Thêm vào danh sách đối tượng
                        listColumns.Add(new Column
                        {
                            MemberID = fName,
                            Section = propName,
                            // ...other properties if needed...
                            // Ratio and Status are not part of Column, so remove them or add them to Column class if needed
                        });
                    }
                }

                // Đổ dữ liệu vào DataGrid trên giao diện
                // Giả sử dataGridResult là x:Name của bảng Calculation Results ngoài XAML
                dataGridResult.ItemsSource = listColumns;

                // Tương tự cho bảng Column Selection nếu muốn hiển thị danh sách tương đương
                // dgColumnSelection.ItemsSource = listColumns; 

                MessageBox.Show($"Đã đồng bộ thành công {listColumns.Count} cột từ ETABS lên bảng tính toán!", "Xong");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi hiển thị dữ liệu lên bảng:\n" + ex.Message, "Lỗi");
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
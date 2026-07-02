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

        private void btnRun_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (_mySapModel == null)
                {
                    System.Windows.MessageBox.Show("Chưa kết nối được với mô hình ETABS!");
                    return;
                }

                // 1. Lấy danh sách cột từ ETABS
                EtabsService etabsService = new EtabsService(_mySapModel);
                List<Column> listColumns = etabsService.GetColumns();

                if (listColumns == null || listColumns.Count == 0)
                {
                    System.Windows.MessageBox.Show("Không tìm thấy dữ liệu cột nào từ ETABS!");
                    return;
                }

                // Gán tiết diện mẫu hình học phẳng
                foreach (var col in listColumns)
                {
                    col.B = 300; // mm
                    col.H = 400; // mm
                }

                // Bốc nội lực từ ETABS (LoadCase DEAD)
                etabsService.UpdateForcesByLoadCase(listColumns, "DEAD");

                // =================================================================
                // LUỒNG 1: ĐỔ DỮ LIỆU VÀO BẢNG PHẢI - "KIỂM TRA CHUYỂN VỊ" (dataGridResult)
                // Gọi chính xác hàm TinhToan.KiemTraCot của bạn
                // =================================================================
                List<KetQua> ketQuaChuyenVi = TinhToan.KiemTraCot(listColumns);

                dataGridResult.ItemsSource = null;
                dataGridResult.ItemsSource = ketQuaChuyenVi;

                // =================================================================
                // LUỒNG 2: ĐỔ DỮ LIỆU VÀO BẢNG TRÁI - "KIỂM TRA BỀN" (dataGridResult0)
                // Tính toán các hệ số bền phẳng theo TCVN 5575
                // =================================================================
                List<KetQua> ketQuaBen = new List<KetQua>();

                double f = 215.0;            // Cường độ chịu uốn nén (N/mm2)
                double fv = 0.58 * f;        // Cường độ chịu cắt (N/mm2)
                double gamma_c = 1.0;
                double c = 1.05;

                foreach (var col in listColumns)
                {
                    double b_mm = col.B <= 0 ? 300 : col.B;
                    double h_mm = col.H <= 0 ? 400 : col.H;

                    // ĐÃ SỬA: Xóa chữ public thừa ở đây để hết lỗi biên dịch
                    double A = b_mm * h_mm;
                    double W = (b_mm * h_mm * h_mm) / 6.0;

                    double lucDocN = Math.Abs(col.N);
                    double moMenM = Math.Abs(col.Mx);

                    // Tạm để lực cắt bằng 0 nếu class Column của bạn chưa bốc dữ liệu Q từ ETABS
                    double lucCatQ = col.Q;

                    // 1. KIỂM TRA CHỊU NÉN UỐN
                    double sigma = (lucDocN * 1000.0) / A + (moMenM * 1000000.0) / (c * W);
                    double ratioNenUon = Math.Round(sigma / (f * gamma_c), 3);

                    // 2. KIỂM TRA CHỊU CẮT
                    double tau = 1.5 * (lucCatQ * 1000.0) / A;
                    double ratioCat = Math.Round(tau / (fv * gamma_c), 3);

                    // 3. KIỂM TRA UỐN CẮT ĐỒNG THỜI (Ứng suất tương đương)
                    double sigma_td = Math.Sqrt(Math.Pow(sigma, 2) + 3 * Math.Pow(tau, 2));
                    double ratioUonCat = Math.Round(sigma_td / (1.15 * f * gamma_c), 3);

                    // Tìm tỉ số lớn nhất để đánh giá trạng thái chung
                    double ratioMax = Math.Max(ratioNenUon, Math.Max(ratioCat, ratioUonCat));
                    string statusben = (ratioMax <= 1.0) ? "Đạt" : "KHÔNG ĐẠT";

                    ketQuaBen.Add(new KetQua
                    {
                        ColumnLabel = col.ColumnLabel,
                        N = Math.Round(col.N, 2),
                        Mx = Math.Round(col.Mx, 2),   // Khớp {Binding Mx} hiển thị lên cột M (kN.m) của bảng bền
                        Q = Math.Round(lucCatQ, 2),   // Khớp {Binding Q} hiển thị lên cột Q (kN)
                        RatioNenUon = ratioNenUon,
                        RatioCat = ratioCat,
                        RatioUonCat = ratioUonCat,
                        RatioMax = ratioMax,
                        StatusBen = statusben         // Khớp {Binding StatusBen} trên XAML
                    });
                }

                // Đổ chuẩn vào bảng dataGridResult0 (Bảng kiểm tra bền)
                dataGridResult0.ItemsSource = null;
                dataGridResult0.ItemsSource = ketQuaBen;

                System.Windows.MessageBox.Show("Tính toán hoàn tất! Đã cập nhật dữ liệu đồng thời lên cả 2 bảng.");
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Lỗi hệ thống:\nChi tiết: {ex.Message}");
            }
            lstColumns.ItemsSource = null;
            lstColumns.ItemsSource = lstColumns;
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
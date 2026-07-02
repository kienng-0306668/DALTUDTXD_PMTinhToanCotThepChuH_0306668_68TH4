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
            LoadSavedData();
        }
        private void LoadSavedData()
        {
            try
            {
                // Tải dữ liệu cho bảng KIỂM TRA BỀN
                if (System.IO.File.Exists("SaveData_Ben.xml"))
                {
                    var serializer = new System.Xml.Serialization.XmlSerializer(typeof(List<KetQua>));
                    using (var reader = new System.IO.StreamReader("SaveData_Ben.xml"))
                    {
                        var listBen = (List<KetQua>)serializer.Deserialize(reader);
                        dataGridResult0.ItemsSource = listBen;
                    }
                }

                // Tải dữ liệu cho bảng KIỂM TRA CHUYỂN VỊ
                if (System.IO.File.Exists("SaveData_ChuyenVi.xml"))
                {
                    var serializer = new System.Xml.Serialization.XmlSerializer(typeof(List<KetQua>));
                    using (var reader = new System.IO.StreamReader("SaveData_ChuyenVi.xml"))
                    {
                        var listChuyenVi = (List<KetQua>)serializer.Deserialize(reader);
                        dataGridResult.ItemsSource = listChuyenVi;
                    }
                }
            }
            catch (Exception)
            {
                // Bỏ qua lỗi ngầm nếu file lưu bị hỏng hoặc cấu trúc Class Model bị thay đổi
            }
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

        
        internal void SetSapModel(cSapModel mySapModel)
        {
            _mySapModel = mySapModel;
            dataGridResult0.ItemsSource = null;
            dataGridResult.ItemsSource = null;
        }

        
        private void DataGrid_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            // 1. Nhận diện xem click vào bảng Bền hay bảng Chuyển vị
            var dataGrid = sender as System.Windows.Controls.DataGrid;
            if (dataGrid == null || dataGrid.SelectedItem == null) return;

            try
            {
                // Lấy dữ liệu thuộc tính "ColumnLabel" (Tên cột) từ dòng được chọn
                var propInfo = dataGrid.SelectedItem.GetType().GetProperty("ColumnLabel");
                if (propInfo == null) return;

                string rawColumnName = propInfo.GetValue(dataGrid.SelectedItem, null)?.ToString();
                if (string.IsNullOrEmpty(rawColumnName)) return;

                // 2. Phân tách chuỗi "C118 (Story 1)" thành Label và Story
                string[] parts = rawColumnName.Split('(');
                string label = parts[0].Trim(); // Lấy chữ "C118"

                string story = "";
                if (parts.Length > 1)
                {
                    story = parts[1].Replace(")", "").Trim(); // Lấy chữ "Story 1"
                }

                if (_mySapModel != null)
                {
                    string uniqueName = "";

                    // 3. Yêu cầu ETABS tìm Mã Độc Nhất (Unique Name) từ Label và Story
                    int retName = _mySapModel.FrameObj.GetNameFromLabel(label, story, ref uniqueName);

                    // Nếu tìm thấy Unique Name
                    if (retName == 0 && !string.IsNullOrEmpty(uniqueName))
                    {
                        string propName = "";
                        string sAuto = "";

                        // Dùng Unique Name để lấy Tên Tiết Diện (Ví dụ: "H400x200x8x13")
                        int ret1 = _mySapModel.FrameObj.GetSection(uniqueName, ref propName, ref sAuto);

                        if (ret1 == 0 && !string.IsNullOrEmpty(propName))
                        {
                            string fileName = "", matProp = "", notes = "", guid = "";
                            int color = 0;
                            double t3 = 0, t2 = 0, tf = 0, tw = 0, t2b = 0, tfb = 0;

                            // 4. Bốc kích thước chi tiết của tiết diện I/H
                            int ret2 = _mySapModel.PropFrame.GetISection(propName, ref fileName, ref matProp,
                                ref t3, ref t2, ref tf, ref tw, ref t2b, ref tfb, ref color, ref notes, ref guid);

                            if (ret2 == 0)
                            {
                                // LƯU Ý: Tùy đơn vị ETABS đang mở mà kết quả có thể là mét (0.4) hoặc mm (400)
                                // Nếu ETABS đang để mét, bạn hãy thêm * 1000 vào (ví dụ: Math.Round(t3 * 1000, 2))
                                txtTotalDepth.Text = Math.Round(t3, 2).ToString();
                                txtTopFlangeWidth.Text = Math.Round(t2, 2).ToString();
                                txtTopFlangeThickness.Text = Math.Round(tf, 2).ToString();
                                txtWebThickness.Text = Math.Round(tw, 2).ToString();
                                txtBottomFlangeWidth.Text = Math.Round(t2b, 2).ToString();
                                txtBottomFlangeThickness.Text = Math.Round(tfb, 2).ToString();
                                txtFilletRadius.Text = "0";
                                DrawCrossSection(t3, t2, tf, tw, t2b, tfb);
                            }
                            else
                            {
                                System.Windows.MessageBox.Show($"Tiết diện '{propName}' của cột {label} không phải là tiết diện thép chữ I/H ", "Thông báo");
                            }
                        }
                        else
                        {
                            System.Windows.MessageBox.Show($"Không lấy được thông tin tiết diện của cột {label}.", "Thông báo");
                        }
                    }
                    else
                    {
                        System.Windows.MessageBox.Show($"Không tìm thấy cột có Label='{label}' ở tầng '{story}' trong mô hình ETABS đang mở.", "Thông báo");
                    }
                }
                else
                {
                    System.Windows.MessageBox.Show("Mất kết nối với ETABS. Vui lòng thử kết nối lại!", "Lỗi");
                }
            }
            catch (System.Exception ex)
            {
                System.Windows.MessageBox.Show("Lỗi khi đọc dữ liệu từ ETABS: " + ex.Message);
            }
        }
        // Hàm này giúp hình vẽ tự động co giãn nếu bạn thay đổi kích thước cửa sổ phần mềm
        private void cvsCrossSection_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(txtTotalDepth.Text))
                {
                    // Lấy lại số liệu từ bảng Textbox để vẽ lại
                    double h = double.Parse(txtTotalDepth.Text);
                    double bTop = double.Parse(txtTopFlangeWidth.Text);
                    double tfTop = double.Parse(txtTopFlangeThickness.Text);
                    double tw = double.Parse(txtWebThickness.Text);
                    double bBot = double.Parse(txtBottomFlangeWidth.Text);
                    double tfBot = double.Parse(txtBottomFlangeThickness.Text);

                    DrawCrossSection(h, bTop, tfTop, tw, bBot, tfBot);
                }
            }
            catch { }
        }

        // Thuật toán vẽ mặt cắt chính
        private void DrawCrossSection(double h, double bTop, double tfTop, double tw, double bBot, double tfBot)
        {
            // Xóa hình vẽ cũ đi
            cvsCrossSection.Children.Clear();

            // Chống lỗi nếu số liệu bằng 0
            if (h <= 0 || bTop <= 0 || tw <= 0) return;

            // Kích thước của bảng vẽ Canvas
            double canvasW = cvsCrossSection.ActualWidth;
            double canvasH = cvsCrossSection.ActualHeight;
            if (canvasW == 0 || canvasH == 0) return;

            // Chừa lề 30 pixel để hình không chạm sát viền
            double padding = 30;
            double maxB = Math.Max(bTop, bBot);

            // Tính toán tỷ lệ co giãn (Scale) tổng thể
            double scaleX = (canvasW - padding * 2) / maxB;
            double scaleY = (canvasH - padding * 2) / h;
            double scale = Math.Min(scaleX, scaleY);

            double drawH = h * scale;
            double drawBTop = bTop * scale;
            double drawBBot = bBot * scale;

           
            double drawTw = Math.Max(tw * scale * 2.5, 12);
            double drawTfTop = Math.Max(tfTop * scale * 2.5, 12);
            double drawTfBot = Math.Max(tfBot * scale * 2.5, 12);

          
            drawTw = Math.Min(drawTw, drawBTop / 3);
            drawTfTop = Math.Min(drawTfTop, drawH / 4);
            drawTfBot = Math.Min(drawTfBot, drawH / 4);

            // Tọa độ tâm khung vẽ
            double cx = canvasW / 2;
            double cy = canvasH / 2;

            System.Windows.Media.PointCollection points = new System.Windows.Media.PointCollection();

            double topY = cy - drawH / 2;
            double botY = cy + drawH / 2;

            // Tính toán tọa độ 12 điểm của mặt cắt I/H
            // 1. Cánh trên
            points.Add(new System.Windows.Point(cx - drawBTop / 2, topY));
            points.Add(new System.Windows.Point(cx + drawBTop / 2, topY));
            points.Add(new System.Windows.Point(cx + drawBTop / 2, topY + drawTfTop));

            // 2. Bụng phải
            points.Add(new System.Windows.Point(cx + drawTw / 2, topY + drawTfTop));
            points.Add(new System.Windows.Point(cx + drawTw / 2, botY - drawTfBot));

            // 3. Cánh dưới
            points.Add(new System.Windows.Point(cx + drawBBot / 2, botY - drawTfBot));
            points.Add(new System.Windows.Point(cx + drawBBot / 2, botY));
            points.Add(new System.Windows.Point(cx - drawBBot / 2, botY));
            points.Add(new System.Windows.Point(cx - drawBBot / 2, botY - drawTfBot));

            // 4. Bụng trái
            points.Add(new System.Windows.Point(cx - drawTw / 2, botY - drawTfBot));
            points.Add(new System.Windows.Point(cx - drawTw / 2, topY + drawTfTop));

            // 5. Trở về sát mép trái cánh trên
            points.Add(new System.Windows.Point(cx - drawBTop / 2, topY + drawTfTop));

            // Đổ màu cho hình
            System.Windows.Shapes.Polygon iBeam = new System.Windows.Shapes.Polygon();
            iBeam.Points = points;
            iBeam.Stroke = System.Windows.Media.Brushes.DarkBlue;
            iBeam.StrokeThickness = 2;
            iBeam.Fill = System.Windows.Media.Brushes.LightSteelBlue;

            // Thêm hình lên giao diện
            cvsCrossSection.Children.Add(iBeam);
        }
    }
}
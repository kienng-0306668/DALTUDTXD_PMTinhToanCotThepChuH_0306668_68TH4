using ETABSv1;
using LTUDTXD_PMTINHTOANCOTTHEP_0306668_68TH4.Model;
using LTUDTXD_PMTINHTOANCOTTHEP_0306668_68TH4.ViewModel;
using System;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Collections;
using System.IO;
using System.Windows.Data;
using Microsoft.Win32;
using ClosedXML.Excel;
using iTextSharp.text;
using iTextSharp.text.pdf;
namespace LTUDTXD_PMTINHTOANCOTTHEP_0306668_68TH4.View
{
    public partial class UC_Ribbon : UserControl
    {
        public UC_Ribbon()
        {
            InitializeComponent();
        }

        private void btnOpen_Click(object sender, RoutedEventArgs e)
        {
            Microsoft.Win32.OpenFileDialog openFileDialog = new Microsoft.Win32.OpenFileDialog();
            openFileDialog.Title = "Chọn file ETABS cần mở";
            openFileDialog.Filter = "ETABS Files (*.edb)|*.edb|All Files (*.*)|*.*";

            if (openFileDialog.ShowDialog() == true)
            {
                string selectedFilePath = openFileDialog.FileName;
                if (System.IO.Path.GetExtension(selectedFilePath).ToLower() == ".edb")
                {
                    // 1. Lấy tên file từ đường dẫn dài
                    string fileName = System.IO.Path.GetFileName(selectedFilePath);

                    // Bật hiệu ứng chờ (xoay xoay) để người dùng không bấm lung tung
                    System.Windows.Input.Mouse.OverrideCursor = System.Windows.Input.Cursors.Wait;

                    // Khởi tạo service (nếu biến _etabsService của bạn được đặt tên khác thì sửa lại tên cho đúng nhé)
                    EtabsService etabsService = new EtabsService(null);

                    // Gọi lệnh mở file
                    etabsService.StartAndOpenFile(selectedFilePath);

                    // Tắt hiệu ứng chờ
                    System.Windows.Input.Mouse.OverrideCursor = null;

                    // 2. Gọi MainWindow để cập nhật giao diện sau khi mở file thành công
                    var mainWindow = System.Windows.Application.Current.MainWindow as MainWindow;
                    if (mainWindow != null)
                    {
                        // Hiển thị tên file
                        mainWindow.txtEtabsFileName.Text = "- File: " + fileName;

                       
                    }
                }
                else
                {
                    System.Windows.MessageBox.Show("Vui lòng chỉ chọn file .edb của ETABS", "Lỗi định dạng", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
                }
            }
        }
        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            var mainWindow = Application.Current.MainWindow as MainWindow;
            if (mainWindow == null) return;

            try
            {
                // 1. Lấy dữ liệu hiện tại từ 2 bảng
                var listBen = mainWindow.dataGridResult0.ItemsSource as System.Collections.Generic.List<LTUDTXD_PMTINHTOANCOTTHEP_0306668_68TH4.Model.KetQua>;
                var listChuyenVi = mainWindow.dataGridResult.ItemsSource as System.Collections.Generic.List<LTUDTXD_PMTINHTOANCOTTHEP_0306668_68TH4.Model.KetQua>;

                if (listBen == null && listChuyenVi == null)
                {
                    MessageBox.Show("Không có dữ liệu nào trong bảng để lưu!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Bật hiệu ứng chờ
                System.Windows.Input.Mouse.OverrideCursor = System.Windows.Input.Cursors.Wait;

                // 2. Lưu dữ liệu bảng Bền ra file XML
                if (listBen != null)
                {
                    var serializer = new System.Xml.Serialization.XmlSerializer(typeof(System.Collections.Generic.List<LTUDTXD_PMTINHTOANCOTTHEP_0306668_68TH4.Model.KetQua>));
                    using (var writer = new System.IO.StreamWriter("SaveData_Ben.xml"))
                    {
                        serializer.Serialize(writer, listBen);
                    }
                }

                // 3. Lưu dữ liệu bảng Chuyển vị ra file XML
                if (listChuyenVi != null)
                {
                    var serializer = new System.Xml.Serialization.XmlSerializer(typeof(System.Collections.Generic.List<LTUDTXD_PMTINHTOANCOTTHEP_0306668_68TH4.Model.KetQua>));
                    using (var writer = new System.IO.StreamWriter("SaveData_ChuyenVi.xml"))
                    {
                        serializer.Serialize(writer, listChuyenVi);
                    }
                }

                System.Windows.Input.Mouse.OverrideCursor = null;
                MessageBox.Show("Đã lưu dữ liệu thành công!\nLần sau mở phần mềm sẽ tự động tải lại bảng này.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                System.Windows.Input.Mouse.OverrideCursor = null;
                MessageBox.Show("Lỗi khi lưu dữ liệu: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnEtabs_Click(object sender, RoutedEventArgs e)
        {
            // Hiển thị loading (nếu có hiệu ứng)
            pbLoading.Visibility = Visibility.Visible;
            txtLoadingStatus.Visibility = Visibility.Visible;

            try
            {
                // 🔹 Sử dụng chính Helper của thư viện ETABS để bốc đối tượng đang chạy
                cHelper myHelper = new Helper();

                // Hàm GetObject này bản chất chính là đi tìm trong ROT tương tự hàm custom của bạn
                cOAPI etabsObject = myHelper.GetObject("CSI.ETABS.API.ETABSObject");

                if (etabsObject != null)
                {
                    cSapModel mySapModel = etabsObject.SapModel;

                    // Truyền mô hình về MainWindow trên cùng một luồng STA an toàn tuyệt đối
                    var mainWindow = Window.GetWindow(this) as MainWindow;
                    if (mainWindow != null)
                    {
                        mainWindow.SetSapModel(mySapModel);
                        mainWindow.UpdateConnectionStatus(true);
                    }

                    MessageBox.Show("Đã kết nối ETABS thành công!", "Thông báo");
                }
                else
                {
                    throw new Exception("Không tìm thấy tiến trình ETABS nào đang mở.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không kết nối được ETABS!\nChi tiết: " + ex.Message, "Lỗi kết nối");

                var mainWindow = Window.GetWindow(this) as MainWindow;
                if (mainWindow != null)
                    mainWindow.UpdateConnectionStatus(false);
            }
            finally
            {
                // Ẩn hiệu ứng loading
                pbLoading.Visibility = Visibility.Collapsed;
                txtLoadingStatus.Visibility = Visibility.Collapsed;
            }
        }
        private static object GetActiveObjectCustom(string progId)
        {
            Guid clsid;
            CLSIDFromProgID(progId, out clsid);

            IRunningObjectTable rot;
            if (GetRunningObjectTable(0, out rot) != 0) return null;

            IEnumMoniker monikerEnumerator;
            rot.EnumRunning(out monikerEnumerator);
            monikerEnumerator.Reset();

            IntPtr fetched = IntPtr.Zero;
            IMoniker[] monikers = new IMoniker[1];

            while (monikerEnumerator.Next(1, monikers, fetched) == 0)
            {
                IBindCtx bindCtx;
                CreateBindCtx(0, out bindCtx);

                string displayName;
                monikers[0].GetDisplayName(bindCtx, null, out displayName);

                if (displayName.Contains(clsid.ToString("B").ToUpper()))
                {
                    object compObject;
                    rot.GetObject(monikers[0], out compObject);
                    return compObject;
                }
            }
            return null;
        }

        // Import các hàm API của Windows từ dll hệ thống
        [DllImport("ole32.dll", PreserveSig = false)]
        private static extern void CLSIDFromProgID([MarshalAs(UnmanagedType.LPWStr)] string progId, out Guid clsid);

        [DllImport("ole32.dll")]
        private static extern int GetRunningObjectTable(int reserved, out IRunningObjectTable pprot);

        [DllImport("ole32.dll")]
        private static extern int CreateBindCtx(int reserved, out IBindCtx ppbc);

        // Các nút bấm khác của bạn giữ nguyên...
        private void btnVatLieu_Click(object sender, RoutedEventArgs e) { }
        private void btnThongSo_Click(object sender, RoutedEventArgs e) {
            // 1. Khởi tạo giao diện bảng thông số của bạn 
            
            var thongSoControl = new ThôngsoWindow();

            // 2. Tạo một Window trống để làm "vỏ bọc" chứa UserControl
            Window hostWindow = new Window
            {
                Title = "Cài đặt thông số",
                Content = thongSoControl, // Gắn giao diện của bạn vào giữa Window
                SizeToContent = SizeToContent.WidthAndHeight, // Cửa sổ tự động co giãn vừa khít với kích thước UserControl
                WindowStartupLocation = WindowStartupLocation.CenterScreen, // Cho pop-up hiện ngay giữa màn hình
                ResizeMode = ResizeMode.NoResize // Khóa kích thước, không cho người dùng kéo giãn làm méo form
            };

            // 3. Hiển thị cửa sổ (Dùng ShowDialog để bắt buộc người dùng phải đóng bảng này mới thao tác tiếp được phần mềm)
            hostWindow.ShowDialog();
        }
        private void btnMatBang_Click(object sender, RoutedEventArgs e) { }
        private void btn3D_Click(object sender, RoutedEventArgs e) { }
        private void btnRefresh_Click(object sender, RoutedEventArgs e)
        {
            // 1. Hỏi xác nhận trước khi xóa (để tránh người dùng bấm nhầm)
            MessageBoxResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa toàn bộ dữ liệu và làm mới không?",
                                                      "Xác nhận làm mới",
                                                      MessageBoxButton.YesNo,
                                                      MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                var mainWindow = Application.Current.MainWindow as MainWindow;
                if (mainWindow != null)
                {
                    try
                    {
                        // 2. Ngắt kết nối ETABS và đưa giao diện về màu đỏ (Disconnected)
                        mainWindow.SetSapModel(null);
                        mainWindow.UpdateConnectionStatus(false);
                        if (mainWindow.txtEtabsFileName != null)
                        {
                            mainWindow.txtEtabsFileName.Text = "";
                        }

                        // 3. Xóa trắng dữ liệu 2 bảng Kiểm tra
                        if (mainWindow.dataGridResult0 != null) mainWindow.dataGridResult0.ItemsSource = null;
                        if (mainWindow.dataGridResult != null) mainWindow.dataGridResult.ItemsSource = null;

                        // 4. Xóa trắng các ô thông số Section Dimensions
                        if (mainWindow.txtTotalDepth != null) mainWindow.txtTotalDepth.Text = "";
                        if (mainWindow.txtTopFlangeWidth != null) mainWindow.txtTopFlangeWidth.Text = "";
                        if (mainWindow.txtTopFlangeThickness != null) mainWindow.txtTopFlangeThickness.Text = "";
                        if (mainWindow.txtWebThickness != null) mainWindow.txtWebThickness.Text = "";
                        if (mainWindow.txtBottomFlangeWidth != null) mainWindow.txtBottomFlangeWidth.Text = "";
                        if (mainWindow.txtBottomFlangeThickness != null) mainWindow.txtBottomFlangeThickness.Text = "";
                        if (mainWindow.txtFilletRadius != null) mainWindow.txtFilletRadius.Text = "";

                        // 5. Xóa hình vẽ mặt cắt trên bảng vẽ Canvas
                        if (mainWindow.cvsCrossSection != null)
                        {
                            mainWindow.cvsCrossSection.Children.Clear();
                        }

                        // Thông báo thành công
                        MessageBox.Show("Đã làm mới toàn bộ !", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Có lỗi xảy ra khi làm mới: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }

        private void ExportDataGridToExcelSheet(DataGrid dataGrid, XLWorkbook workbook, string sheetName)
        {
            if (dataGrid == null) return;
            var worksheet = workbook.Worksheets.Add(sheetName);

            // 1. In tiêu đề cột
            for (int i = 0; i < dataGrid.Columns.Count; i++)
            {
                worksheet.Cell(1, i + 1).Value = dataGrid.Columns[i].Header?.ToString();
                worksheet.Cell(1, i + 1).Style.Font.Bold = true;
            }

            // 2. In dữ liệu từng dòng
            var items = dataGrid.ItemsSource as System.Collections.IList;
            if (items != null)
            {
                for (int row = 0; row < items.Count; row++)
                {
                    var item = items[row];
                    for (int col = 0; col < dataGrid.Columns.Count; col++)
                    {
                        var binding = (dataGrid.Columns[col] as DataGridBoundColumn)?.Binding as System.Windows.Data.Binding;
                        if (binding != null)
                        {
                            var propertyName = binding.Path.Path;
                            var propInfo = item.GetType().GetProperty(propertyName);
                            if (propInfo != null)
                            {
                                var value = propInfo.GetValue(item, null);
                                if (value != null)
                                {
                                    // 1. Nếu bản chất dữ liệu trong Model đã là dạng số, gán trực tiếp luôn
                                    if (value is double || value is float || value is decimal || value is int || value is long)
                                    {
                                        worksheet.Cell(row + 2, col + 1).Value = Convert.ToDouble(value);
                                    }
                                    else
                                    {
                                        string strValue = value.ToString();

                                        // 2. Nếu là chuỗi, đồng nhất mọi dấu phẩy (,) thành dấu chấm (.) để tránh lỗi Region
                                        string safeNumberString = strValue.Replace(",", ".");

                                        // Thử ép kiểu sang số thực
                                        if (double.TryParse(safeNumberString, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out double numValue))
                                        {
                                            worksheet.Cell(row + 2, col + 1).Value = numValue;
                                        }
                                        else
                                        {
                                            // 3. Nếu không phải số (ví dụ: Tên cột C116), ép cứng định dạng Text
                                            worksheet.Cell(row + 2, col + 1).DataType = XLDataType.Text;
                                            worksheet.Cell(row + 2, col + 1).Value = strValue;
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
            worksheet.Columns().AdjustToContents();
        }

        
        private PdfPTable CreatePdfTableFromDataGrid(DataGrid dataGrid, Font font)
        {
            if (dataGrid == null || dataGrid.Columns.Count == 0) return null;

            PdfPTable table = new PdfPTable(dataGrid.Columns.Count);
            table.WidthPercentage = 100;
            table.SpacingBefore = 10f;
            table.SpacingAfter = 10f;

            // 1. In tiêu đề cột
            foreach (var column in dataGrid.Columns)
            {
                PdfPCell cell = new PdfPCell(new Phrase(column.Header?.ToString(), font));
                cell.BackgroundColor = BaseColor.LIGHT_GRAY;
                table.AddCell(cell);
            }

            // 2. In dữ liệu từng dòng
            var items = dataGrid.ItemsSource as IList;
            if (items != null)
            {
                foreach (var item in items)
                {
                    foreach (var column in dataGrid.Columns)
                    {
                        string cellValue = "";
                        var binding = (column as DataGridBoundColumn)?.Binding as Binding;
                        if (binding != null)
                        {
                            var propInfo = item.GetType().GetProperty(binding.Path.Path);
                            if (propInfo != null)
                            {
                                cellValue = propInfo.GetValue(item, null)?.ToString() ?? "";
                            }
                        }
                        table.AddCell(new PdfPCell(new Phrase(cellValue, font)));
                    }
                }
            }
            return table;
        }
        private void btnExcel_Click(object sender, RoutedEventArgs e)
        {
            // Lấy cửa sổ chính chứa 2 bảng
            var mainWindow = Application.Current.MainWindow as MainWindow;
            if (mainWindow == null) return;

            SaveFileDialog sfd = new SaveFileDialog()
            {
                Filter = "Excel Workbook|*.xlsx",
                FileName = "KetQuaKiemTra.xlsx",
                Title = "Lưu file Excel"
            };

            if (sfd.ShowDialog() == true)
            {
                try
                {
                    using (var workbook = new XLWorkbook())
                    {
                        // Thay dgKiemTraBen / dgKiemTraChuyenVi bằng đúng x:Name bạn đặt ở Bước 1
                        ExportDataGridToExcelSheet(mainWindow.dataGridResult0, workbook, "Kiểm tra bền");
                        ExportDataGridToExcelSheet(mainWindow.dataGridResult, workbook, "Kiểm tra chuyển vị");

                        workbook.SaveAs(sfd.FileName);
                    }
                    MessageBox.Show("Xuất Excel thành công!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xuất Excel: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
        private void btnPDF_Click(object sender, RoutedEventArgs e)
        {
            var mainWindow = Application.Current.MainWindow as MainWindow;
            if (mainWindow == null) return;

            SaveFileDialog sfd = new SaveFileDialog()
            {
                Filter = "PDF Document|*.pdf",
                FileName = "KetQuaKiemTra.pdf",
                Title = "Lưu file PDF"
            };

            if (sfd.ShowDialog() == true)
            {
                try
                {
                    using (FileStream fs = new FileStream(sfd.FileName, FileMode.Create))
                    {
                        Document doc = new Document(PageSize.A4.Rotate()); // Khổ ngang cho dễ nhìn bảng nhiều cột
                        PdfWriter.GetInstance(doc, fs);
                        doc.Open();

                        // Tạo font chữ hỗ trợ tiếng Việt (Cần trỏ tới file font Arial trên Windows)
                        string arialPath = Environment.GetFolderPath(Environment.SpecialFolder.Fonts) + @"\arial.ttf";
                        BaseFont bf = BaseFont.CreateFont(arialPath, BaseFont.IDENTITY_H, BaseFont.EMBEDDED);
                        Font fontTitle = new Font(bf, 14, Font.BOLD);
                        Font fontTable = new Font(bf, 10, Font.NORMAL);

                        // --- BẢNG KIỂM TRA BỀN ---
                        doc.Add(new Paragraph("KẾT QUẢ KIỂM TRA BỀN", fontTitle));
                        var tableBen = CreatePdfTableFromDataGrid(mainWindow.dataGridResult0, fontTable);
                        if (tableBen != null) doc.Add(tableBen);

                        // --- BẢNG KIỂM TRA CHUYỂN VỊ ---
                        doc.Add(new Paragraph("KẾT QUẢ KIỂM TRA CHUYỂN VỊ", fontTitle));
                        var tableChuyenVi = CreatePdfTableFromDataGrid(mainWindow.dataGridResult, fontTable);
                        if (tableChuyenVi != null) doc.Add(tableChuyenVi);

                        doc.Close();
                    }
                    MessageBox.Show("Xuất PDF thành công!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xuất PDF: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
    }
}
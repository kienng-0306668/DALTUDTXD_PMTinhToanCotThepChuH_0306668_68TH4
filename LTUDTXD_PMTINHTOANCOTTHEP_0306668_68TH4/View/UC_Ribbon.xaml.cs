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

        // Hàm lõi xử lý bốc dữ liệu mặt bằng 2D từ ETABS
        private void XuLyLayHeTang2D()
        {
            try
            {
                // 1. Kiểm tra sự tồn tại của cửa sổ chính
                var mainWindow = Window.GetWindow(this) as MainWindow;
                if (mainWindow == null)
                {
                    MessageBox.Show("Không tìm thấy cửa sổ chính MainWindow!", "Lỗi hệ thống");
                    return;
                }

                // 2. Lấy đối tượng kết nối SapModel từ tiến trình ETABS đang active
                ETABSv1.cSapModel mySapModel = null;
                try
                {
                    cHelper myHelper = new Helper();
                    cOAPI etabsObject = myHelper.GetObject("CSI.ETABS.API.ETABSObject");
                    if (etabsObject != null)
                    {
                        mySapModel = etabsObject.SapModel;
                    }
                }
                catch
                {
                    // Ẩn lỗi nếu bốc trực tiếp thất bại
                }

                if (mySapModel == null)
                {
                    MessageBox.Show("Chưa kết nối được với mô hình ETABS!\nVui lòng nhấn nút 'Kết nối ETABS' màu đỏ trước.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Bật hiệu ứng chuột xoay chờ
                System.Windows.Input.Mouse.OverrideCursor = System.Windows.Input.Cursors.Wait;

                // 3. Khai báo các biến mảng để hứng dữ liệu hệ tầng từ API
                int numberStories = 0;
                string[] storyNames = null;
                double[] storyElevations = null;
                double[] storyHeights = null;
                bool[] isMasterStory = null;
                string[] similarToStory = null;
                bool[] spliceAbove = null;
                double[] spliceHeight = null;

                // 4. Gọi hàm API của ETABS bốc danh sách tầng
                int ret = mySapModel.Story.GetStories(
                    ref numberStories,
                    ref storyNames,
                    ref storyElevations,
                    ref storyHeights,
                    ref isMasterStory,
                    ref similarToStory,
                    ref spliceAbove,
                    ref spliceHeight
                );

                // Tắt hiệu ứng chuột chờ
                System.Windows.Input.Mouse.OverrideCursor = null;

                // 5. Kiểm tra kết quả trả về từ API
                if (ret == 0 && numberStories > 0)
                {
                    string logData = $"Đã lấy dữ liệu mặt bằng thành công!\nTổng số tầng: {numberStories}\n\nDanh sách các tầng :\n";
                    for (int i = 0; i < numberStories; i++)
                    {
                        logData += $"- Tầng số: {storyNames[i]} | Cao độ: {storyElevations[i]} mm | Chiều cao: {storyHeights[i]} mm\n";
                    }

                    // Hiển thị hộp thoại kết quả thành công viên mãn
                    MessageBox.Show(logData, "Kết quả API ETABS 2D", MessageBoxButton.OK, MessageBoxImage.Information);

                    // TODO: Dữ liệu mảng `storyNames` đã nằm ở đây, ông có thể đổ nó vào ComboBox mặt bằng để xử lý tiếp theo ý muốn.
                }
                else
                {
                    MessageBox.Show("Không lấy được dữ liệu tầng. Mô hình file ETABS của đã định nghĩa hệ tầng chưa?", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
            catch (Exception ex)
            {
                System.Windows.Input.Mouse.OverrideCursor = null;
                MessageBox.Show("Có lỗi xảy ra trong quá trình lấy dữ liệu: " + ex.Message, "Lỗi thực thi API", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Gán hàm xử lý cho sự kiện click btn2D
        private void btn2D_Click(object sender, RoutedEventArgs e)
        {
            XuLyLayHeTang2D();
        }

        private void btnMatBang_Click(object sender, RoutedEventArgs e)
        {
            XuLyLayHeTang2D();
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
                    string fileName = System.IO.Path.GetFileName(selectedFilePath);
                    System.Windows.Input.Mouse.OverrideCursor = System.Windows.Input.Cursors.Wait;

                    EtabsService etabsService = new EtabsService(null);
                    etabsService.StartAndOpenFile(selectedFilePath);

                    System.Windows.Input.Mouse.OverrideCursor = null;

                    var mainWindow = System.Windows.Application.Current.MainWindow as MainWindow;
                    if (mainWindow != null && mainWindow.txtEtabsFileName != null)
                    {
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
                var listBen = mainWindow.dataGridResult0?.ItemsSource as System.Collections.Generic.List<LTUDTXD_PMTINHTOANCOTTHEP_0306668_68TH4.Model.KetQua>;
                var listChuyenVi = mainWindow.dataGridResult?.ItemsSource as System.Collections.Generic.List<LTUDTXD_PMTINHTOANCOTTHEP_0306668_68TH4.Model.KetQua>;

                if (listBen == null && listChuyenVi == null)
                {
                    MessageBox.Show("Không có dữ liệu nào trong bảng để lưu!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                System.Windows.Input.Mouse.OverrideCursor = System.Windows.Input.Cursors.Wait;

                if (listBen != null)
                {
                    var serializer = new System.Xml.Serialization.XmlSerializer(typeof(System.Collections.Generic.List<LTUDTXD_PMTINHTOANCOTTHEP_0306668_68TH4.Model.KetQua>));
                    using (var writer = new System.IO.StreamWriter("SaveData_Ben.xml"))
                    {
                        serializer.Serialize(writer, listBen);
                    }
                }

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
            try
            {
                cHelper myHelper = new Helper();
                cOAPI etabsObject = myHelper.GetObject("CSI.ETABS.API.ETABSObject");

                if (etabsObject != null)
                {
                    cSapModel mySapModel = etabsObject.SapModel;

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

        [DllImport("ole32.dll", PreserveSig = false)]
        private static extern void CLSIDFromProgID([MarshalAs(UnmanagedType.LPWStr)] string progId, out Guid clsid);

        [DllImport("ole32.dll")]
        private static extern int GetRunningObjectTable(int reserved, out IRunningObjectTable pprot);

        [DllImport("ole32.dll")]
        private static extern int CreateBindCtx(int reserved, out IBindCtx ppbc);

        private void btnVatLieu_Click(object sender, RoutedEventArgs e) { }

        private void btnThongSo_Click(object sender, RoutedEventArgs e)
        {
            var thongSoControl = new ThôngsoWindow();
            Window hostWindow = new Window
            {
                Title = "Cài đặt thông số",
                Content = thongSoControl,
                SizeToContent = SizeToContent.WidthAndHeight,
                WindowStartupLocation = WindowStartupLocation.CenterScreen,
                ResizeMode = ResizeMode.NoResize
            };
            hostWindow.ShowDialog();
        }

        private void btn3D_Click(object sender, RoutedEventArgs e) { }

        private void btnRefresh_Click(object sender, RoutedEventArgs e)
        {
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
                        mainWindow.SetSapModel(null);
                        mainWindow.UpdateConnectionStatus(false);
                        if (mainWindow.txtEtabsFileName != null) mainWindow.txtEtabsFileName.Text = "";

                        if (mainWindow.dataGridResult0 != null) mainWindow.dataGridResult0.ItemsSource = null;
                        if (mainWindow.dataGridResult != null) mainWindow.dataGridResult.ItemsSource = null;

                        MessageBox.Show("Đã làm mới toàn bộ!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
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

            for (int i = 0; i < dataGrid.Columns.Count; i++)
            {
                worksheet.Cell(1, i + 1).Value = dataGrid.Columns[i].Header?.ToString();
                worksheet.Cell(1, i + 1).Style.Font.Bold = true;
            }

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
                                    if (value is double || value is float || value is decimal || value is int || value is long)
                                    {
                                        worksheet.Cell(row + 2, col + 1).Value = Convert.ToDouble(value);
                                    }
                                    else
                                    {
                                        string strValue = value.ToString();
                                        string safeNumberString = strValue.Replace(",", ".");

                                        if (double.TryParse(safeNumberString, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out double numValue))
                                        {
                                            worksheet.Cell(row + 2, col + 1).Value = numValue;
                                        }
                                        else
                                        {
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

            foreach (var column in dataGrid.Columns)
            {
                PdfPCell cell = new PdfPCell(new Phrase(column.Header?.ToString(), font));
                cell.BackgroundColor = BaseColor.LIGHT_GRAY;
                table.AddCell(cell);
            }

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
                        Document doc = new Document(PageSize.A4.Rotate());
                        PdfWriter.GetInstance(doc, fs);
                        doc.Open();

                        string arialPath = Environment.GetFolderPath(Environment.SpecialFolder.Fonts) + @"\arial.ttf";
                        BaseFont bf = BaseFont.CreateFont(arialPath, BaseFont.IDENTITY_H, BaseFont.EMBEDDED);
                        Font fontTitle = new Font(bf, 14, Font.BOLD);
                        Font fontTable = new Font(bf, 10, Font.NORMAL);

                        doc.Add(new Paragraph("KẾT QUẢ KIỂM TRA BỀN", fontTitle));
                        var tableBen = CreatePdfTableFromDataGrid(mainWindow.dataGridResult0, fontTable);
                        if (tableBen != null) doc.Add(tableBen);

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
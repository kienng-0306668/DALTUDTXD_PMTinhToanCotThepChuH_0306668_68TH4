using ETABSv1;
using LTUDTXD_PMTINHTOANCOTTHEP_0306668_68TH4.Model;
using LTUDTXD_PMTINHTOANCOTTHEP_0306668_68TH4.ViewModel;
using System;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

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
                    // Bật hiệu ứng chờ (xoay xoay) để người dùng không bấm lung tung
                    System.Windows.Input.Mouse.OverrideCursor = System.Windows.Input.Cursors.Wait;

                    // Khởi tạo service (nếu biến _etabsService của bạn được đặt tên khác thì sửa lại tên cho đúng nhé)
                    EtabsService etabsService = new EtabsService(null);

                    // Gọi lệnh mở file
                    etabsService.StartAndOpenFile(selectedFilePath);

                    // Tắt hiệu ứng chờ
                    System.Windows.Input.Mouse.OverrideCursor = null;
                }
                else
                {
                    System.Windows.MessageBox.Show("Vui lòng chỉ chọn file .edb của ETABS", "Lỗi định dạng", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
                }
            }
        }
        private void btnSave_Click(object sender, RoutedEventArgs e) { }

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
            // 1. Khởi tạo giao diện bảng thông số của bạn (Đang nằm trong thư mục ViewModel theo hình bạn chụp)
            // Nếu bị lỗi đỏ tên ThongsoWindow, hãy di chuột vào và ấn Alt + Enter để using namespace tương ứng nhé.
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

        private void RibbonButton_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}
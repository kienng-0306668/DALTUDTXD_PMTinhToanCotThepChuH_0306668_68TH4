using ETABSv1;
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

            // Thêm tùy chọn "All Files (*.*)" vào bộ lọc
            openFileDialog.Filter = "ETABS Files (*.edb)|*.edb|All Files (*.*)|*.*";

            bool? result = openFileDialog.ShowDialog();

            if (result == true)
            {
                string selectedFilePath = openFileDialog.FileName;

                // Lấy đuôi file và chuyển về chữ thường
                string fileExtension = System.IO.Path.GetExtension(selectedFilePath).ToLower();

                // Kiểm tra định dạng
                if (fileExtension == ".edb")
                {
                    MessageBox.Show("Mở file ETABS thành công:\n" + selectedFilePath, "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    // Báo lỗi khi người dùng chọn "All Files" và mở một file không phải .edb
                    MessageBox.Show("Lỗi: Định dạng file không hợp lệ!\nVui lòng chỉ chọn file của ETABS (.edb).", "Lỗi định dạng", MessageBoxButton.OK, MessageBoxImage.Error);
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
        private void btnThongSo_Click(object sender, RoutedEventArgs e) { }
        private void btnMatBang_Click(object sender, RoutedEventArgs e) { }
        private void btn3D_Click(object sender, RoutedEventArgs e) { }
    }
}
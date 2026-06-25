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

        private void btnOpen_Click(object sender, RoutedEventArgs e) { }
        private void btnSave_Click(object sender, RoutedEventArgs e) { }

        private async void btnEtabs_Click(object sender, RoutedEventArgs e)
        {
            pbLoading.Visibility = Visibility.Visible;
            txtLoadingStatus.Visibility = Visibility.Visible;

            try
            {
                cOAPI etabsObject = null;
                cSapModel mySapModel = null;

                // Sử dụng Task.Run để tránh đơ giao diện
                await Task.Run(() =>
                {
                    // Sử dụng hàm GetActiveObjectCustom tự viết ở dưới thay cho Marshal.GetActiveObject
                    object progObj = GetActiveObjectCustom("CSI.ETABS.API.ETABSObject");
                    if (progObj != null)
                    {
                        etabsObject = (cOAPI)progObj;
                        mySapModel = etabsObject.SapModel;
                    }
                    else
                    {
                        throw new Exception("Không tìm thấy tiến trình ETABS đang chạy trong hệ thống (ROT).");
                    }
                });

                var mainWindow = Window.GetWindow(this) as MainWindow;
                if (mainWindow != null)
                {
                    mainWindow.SetSapModel(mySapModel);
                    mainWindow.UpdateConnectionStatus(true);
                }

                MessageBox.Show("Đã kết nối ETABS thành công!", "OK");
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
                pbLoading.Visibility = Visibility.Collapsed;
                txtLoadingStatus.Visibility = Visibility.Collapsed;
            }
        }

        // 🔥 HÀM THAY THẾ CHO MARSHAL.GETACTIVEOBJECT TRÊN .NET CORE / .NET NEW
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
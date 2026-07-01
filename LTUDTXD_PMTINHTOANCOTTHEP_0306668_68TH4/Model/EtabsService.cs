using ETABSv1;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace LTUDTXD_PMTINHTOANCOTTHEP_0306668_68TH4.Model
{
    public class EtabsService
    {
        private cSapModel _sapModel;
        private cOAPI _etabsObject;
        public EtabsService(cSapModel sapModel)
        {
            _sapModel = sapModel;
        }

        public bool Connect()
        {
            try
            {
                // Use the cHelper interface because Helper implements the interface explicitly
                cHelper myHelper = new Helper();
                cOAPI etabsObj = myHelper.GetObject("CSI.ETABS.API.ETABSObject");

                if (etabsObj == null)
                {
                    MessageBox.Show("Không lấy được ETABS object");
                    return false;
                }

                cSapModel sapModel = etabsObj.SapModel;

                if (sapModel == null)
                {
                    MessageBox.Show("Không lấy được SapModel");
                    return false;
                }

                // store references for later use
                _etabsObject = etabsObj;
                _sapModel = sapModel;

                MessageBox.Show("Kết nối thành công");
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.ToString());
                return false;
            }
        }
        public bool StartAndOpenFile(string filePath)
        {
            try
            {
                cHelper myHelper = new Helper();
                // Khởi tạo một đối tượng phần mềm ETABS hoàn toàn mới
                cOAPI etabsObj = myHelper.CreateObjectProgID("CSI.ETABS.API.ETABSObject");

                if (etabsObj == null)
                {
                    System.Windows.MessageBox.Show("Không thể khởi tạo phần mềm ETABS qua API.", "Lỗi", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
                    return false;
                }

                // Ra lệnh bật giao diện ETABS lên màn hình
                etabsObj.ApplicationStart();

                // Yêu cầu ETABS mở file .edb (chương trình sẽ đứng chờ ở dòng này cho đến khi file mở xong)
                int ret = etabsObj.SapModel.File.OpenFile(filePath);

                if (ret != 0)
                {
                    System.Windows.MessageBox.Show("ETABS đã mở nhưng không thể load file. File có thể bị hỏng, lỗi hoặc khác phiên bản!", "Lỗi load file", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
                    return false;
                }

                // Load thành công -> Gán biến đối tượng vào class y hệt như lúc bấm Connect
                _etabsObject = etabsObj;
                _sapModel = etabsObj.SapModel;

                System.Windows.MessageBox.Show("Đã mở ETABS và load file thành công!\n\n" + filePath, "Thông báo", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
                return true;
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show("Lỗi khi mở ETABS qua API: " + ex.Message, "Lỗi", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
                return false;
            }
        }
        public List<string> GetLoadCasesAndCombos()
        {
            List<string> list = new List<string>();
            if (_sapModel == null) return list;

            try
            {
                // Lấy danh sách Load Cases
                int numberNames = 0;
                string[] myNames = null;
                _sapModel.LoadCases.GetNameList(ref numberNames, ref myNames);
                if (myNames != null) list.AddRange(myNames);

                // Lấy danh sách Load Combinations (Combos)
                numberNames = 0;
                myNames = null;
                _sapModel.RespCombo.GetNameList(ref numberNames, ref myNames);
                if (myNames != null) list.AddRange(myNames);
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show("Lỗi khi lấy danh sách tải trọng từ ETABS: " + ex.Message);
            }

            return list.Distinct().ToList();
        }
        public void UpdateForcesByLoadCase(List<Column> columns, string caseName)
        {
            if (_sapModel == null || columns == null || string.IsNullOrEmpty(caseName)) return;

            // Lưu lại đơn vị cũ và chuyển sang kN, m, C
            eUnits currentUnits = _sapModel.GetPresentUnits();
            _sapModel.SetPresentUnits(eUnits.kN_m_C);

            try
            {
                // 1. Xóa toàn bộ các thiết lập xuất lực trước đó
                _sapModel.Results.Setup.DeselectAllCasesAndCombosForOutput();

                // 🔥 ĐÂY LÀ ĐOẠN SỬA QUAN TRỌNG: Kích hoạt duy nhất LOAD CASE được truyền vào
                int retSetup = _sapModel.Results.Setup.SetCaseSelectedForOutput(caseName, true);

                if (retSetup != 0)
                {
                    System.Windows.MessageBox.Show($"[LỖI SETUP LOAD CASE]: ETABS không tìm thấy hoặc không chấp nhận Tải trọng (Load Case) có tên là '{caseName}'.\nHãy kiểm tra lại menu Define -> Load Cases trên ETABS xem có đúng chính tả chưa (ví dụ: 'DEAD', 'LIVE', 'WINDX'...)!");
                    return;
                }

                foreach (var col in columns)
                {
                    // Kiểm tra an toàn xem MemberID (Unique Name) đã có chưa
                    if (string.IsNullOrEmpty(col.MemberID)) continue;

                    int numberResults = 0; string[] obj = null; double[] objSta = null; string[] elm = null; double[] elmSta = null;
                    string[] loadCase = null; string[] stepType = null; double[] stepNum = null;
                    double[] p = null; double[] v2 = null; double[] v3 = null; double[] t = null; double[] m2 = null; double[] m3 = null;

                    // Gọi API bốc nội lực thanh
                    int ret = _sapModel.Results.FrameForce(
                        col.MemberID, eItemTypeElm.ObjectElm,
                        ref numberResults, ref obj, ref objSta, ref elm, ref elmSta,
                        ref loadCase, ref stepType, ref stepNum,
                        ref p, ref v2, ref v3, ref t, ref m2, ref m3
                    );

                    // Nếu thanh này không có nội lực hoặc lỗi API thì bỏ qua để chạy thanh tiếp theo
                    if (ret != 0 || numberResults == 0 || p == null) continue;

                    // 2. Xử lý hình học để tìm vị trí mặt cắt Đỉnh cột (Station)
                    string point1 = ""; string point2 = "";
                    _sapModel.FrameObj.GetPoints(col.MemberID, ref point1, ref point2);
                    double x1 = 0, y1 = 0, z1 = 0, x2 = 0, y2 = 0, z2 = 0;
                    _sapModel.PointObj.GetCoordCartesian(point1, ref x1, ref y1, ref z1);
                    _sapModel.PointObj.GetCoordCartesian(point2, ref x2, ref y2, ref z2);

                    // Tìm Station lớn nhất (chiều dài toàn bộ của phân tử cột)
                    double maxStationInEtabs = 0;
                    for (int i = 0; i < numberResults; i++)
                    {
                        if (objSta[i] > maxStationInEtabs) maxStationInEtabs = objSta[i];
                    }

                    // Nếu Điểm 1 cao hơn Điểm 2 -> Đỉnh ở Station = 0. Ngược lại Đỉnh ở Station max
                    double targetStation = (z1 > z2) ? 0.0 : maxStationInEtabs;

                    // 3. Quét mảng dữ liệu trả về để bốc đúng lực tại thiết diện Đỉnh
                    for (int i = 0; i < numberResults; i++)
                    {
                        // Kiểm tra đúng tên Load Case
                        if (string.Equals(loadCase[i], caseName, StringComparison.OrdinalIgnoreCase))
                        {
                            // Kiểm tra đúng vị trí mặt cắt Đỉnh cột (dung sai 1mm chống lỗi mesh)
                            if (Math.Abs(objSta[i] - targetStation) <= 0.001)
                            {
                                col.N = Math.Abs(p[i]); // Lực dọc (Trị tuyệt đối để lấy lực nén)
                                col.Mx = m3[i];        // Momen uốn quanh trục X (M3 trong ETABS)
                                col.My = m2[i];        // Momen uốn quanh trục Y (M2 trong ETABS)
                                break; // Vì Load Case đơn lẻ chỉ có 1 dòng dữ liệu tại 1 vị trí, tìm thấy là dừng vòng lặp luôn
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show("Lỗi lấy nội lực theo Load Case: " + ex.Message);
            }
            finally
            {
                // Trả lại đơn vị gốc cho ETABS tránh lỗi mô hình
                _sapModel.SetPresentUnits(currentUnits);
            }
        }

        public List<Column> GetColumns()
        {
            List<Column> codeColumnsList = new List<Column>();
            if (_sapModel == null) return codeColumnsList;

            int numberNames = 0;
            string[] myNames = null;

            // Lấy toàn bộ danh sách Unique Name của các thanh (gồm cả dầm và cột)
            int ret = _sapModel.FrameObj.GetNameList(ref numberNames, ref myNames);

            if (ret == 0 && numberNames > 0)
            {
                for (int i = 0; i < numberNames; i++)
                {
                    string frameUniqueName = myNames[i];

                    // Lấy Nhãn (Label - ví dụ: C1, B1, D1...) và Tên Tầng (Story)
                    string label = ""; string story = "";
                    _sapModel.FrameObj.GetLabelFromName(frameUniqueName, ref label, ref story);

                    // 🔥 ĐOẠN LỌC CHÍ MẠNG: 
                    // Chỉ lấy những thanh có Label bắt đầu bằng chữ "C" (Không phân biệt hoa thường)
                    // Và bỏ qua các thanh bắt đầu bằng chữ "B"
                    if (!string.IsNullOrEmpty(label) && label.StartsWith("C", StringComparison.OrdinalIgnoreCase))
                    {
                        Column newCol = new Column();
                        newCol.MemberID = frameUniqueName;
                        newCol.ColumnLabel = $"{label} ({story})"; // Hiển thị dạng: C1 (Story 1)

                        codeColumnsList.Add(newCol);
                    }
                }
            }
            return codeColumnsList;
        }

        private string GetTopPointName(string frameName)
        {
            string point1 = "";
            string point2 = "";
            _sapModel.FrameObj.GetPoints(frameName, ref point1, ref point2);

            double x1 = 0, y1 = 0, z1 = 0;
            double x2 = 0, y2 = 0, z2 = 0;
            _sapModel.PointObj.GetCoordCartesian(point1, ref x1, ref y1, ref z1);
            _sapModel.PointObj.GetCoordCartesian(point2, ref x2, ref y2, ref z2);

            // Điểm có cao độ Z lớn hơn là đỉnh cột
            return z1 > z2 ? point1 : point2;
        }

        public void UpdateDisplacements(List<Column> columns, string ttCase, string gioCase)
        {
            if (_sapModel == null || columns == null) return;

            eUnits currentUnits = _sapModel.GetPresentUnits();
            _sapModel.SetPresentUnits(eUnits.kN_m_C);

            try
            {
                // 🔹 ĐƯA RA NGOÀI VÒNG LẶP: Thiết lập bộ lọc kết quả một lần duy nhất
                _sapModel.Results.Setup.DeselectAllCasesAndCombosForOutput();

                // Chọn Tĩnh tải (Thử cả 2 hàm, hàm nào lỗi API sẽ tự bỏ qua, không gây sập)
                _sapModel.Results.Setup.SetCaseSelectedForOutput(ttCase, true);
                _sapModel.Results.Setup.SetComboSelectedForOutput(ttCase, true);

                // Chọn Gió
                _sapModel.Results.Setup.SetCaseSelectedForOutput(gioCase, true);
                _sapModel.Results.Setup.SetComboSelectedForOutput(gioCase, true);

                foreach (var col in columns)
                {
                    string topJoint = GetTopPointName(col.MemberID);
                    if (string.IsNullOrEmpty(topJoint)) continue;

                    double u1_tt = 0, u2_tt = 0;
                    GetJointDisplacementForCase(topJoint, ttCase, ref u1_tt, ref u2_tt);
                    col.U1_TT = u1_tt;
                    col.U2_TT = u2_tt;

                    double u1_g = 0, u2_g = 0;
                    GetJointDisplacementForCase(topJoint, gioCase, ref u1_g, ref u2_g);
                    col.U1_G = u1_g;
                    col.U2_G = u2_g;
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show("Lỗi trích xuất chuyển vị đỉnh từ ETABS: " + ex.Message);
            }
            finally
            {
                _sapModel.SetPresentUnits(currentUnits);
            }
        }

        private void GetJointDisplacementForCase(string jointName, string caseName, ref double u1_val, ref double u2_val)
        {
            if (string.IsNullOrEmpty(caseName)) return;

            // 🔹 ĐÃ XÓA đoạn code Setup.SetCaseSelected... ở đây để tối ưu tốc độ

            int numberResults = 0;
            string[] obj = null; string[] elm = null; string[] loadCase = null;
            string[] stepType = null; double[] stepNum = null;
            double[] u1 = null; double[] u2 = null; double[] u3 = null;
            double[] r1 = null; double[] r2 = null; double[] r3 = null;

            int ret = _sapModel.Results.JointDispl(
                jointName,
                eItemTypeElm.ObjectElm,
                ref numberResults, ref obj, ref elm, ref loadCase, ref stepType, ref stepNum,
                ref u1, ref u2, ref u3, ref r1, ref r2, ref r3
            );

            if (ret == 0 && numberResults > 0 && u1 != null && u1.Length > 0)
            {
                double maxU1 = 0; double maxU2 = 0;
                for (int i = 0; i < numberResults; i++)
                {
                    // Chỉ lọc lấy đúng dữ liệu của Case đang cần tính
                    if (loadCase[i] == caseName)
                    {
                        if (Math.Abs(u1[i]) > Math.Abs(maxU1)) maxU1 = u1[i];
                        if (Math.Abs(u2[i]) > Math.Abs(maxU2)) maxU2 = u2[i];
                    }
                }
                u1_val = maxU1;
                u2_val = maxU2;
            }
        }
        public void UpdateForcesAtTop(List<Column> columns, string comboName)
        {
            if (_sapModel == null || columns == null || string.IsNullOrEmpty(comboName)) return;

            eUnits currentUnits = _sapModel.GetPresentUnits();
            _sapModel.SetPresentUnits(eUnits.kN_m_C);

            try
            {
                // 1. Kiểm tra thiết lập xuất nội lực cho Combo
                _sapModel.Results.Setup.DeselectAllCasesAndCombosForOutput();
                int retSetup = _sapModel.Results.Setup.SetComboSelectedForOutput(comboName, true);

                // 🔴 BẪY THỬ NGHIỆM 1: Nếu dùng Load Case đơn lẻ (như DEAD, LIVE) thì dùng dòng dưới đây thay thế:
                // int retSetup = _sapModel.Results.Setup.SetCaseSelectedForOutput(comboName, true);

                if (retSetup != 0)
                {
                    System.Windows.MessageBox.Show($"[LỖI SETUP]: ETABS không tìm thấy hoặc không chấp nhận Tổ hợp/Tải trọng có tên là '{comboName}'. Hãy kiểm tra lại chính xác tên trong Define -> Load Combinations!");
                    return;
                }

                foreach (var col in columns)
                {
                    // 🔴 BẪY THỬ NGHIỆM 2: Kiểm tra ID thanh có bị rỗng không
                    if (string.IsNullOrEmpty(col.MemberID))
                    {
                        System.Windows.MessageBox.Show($"[LỖI DỮ LIỆU]: Cột có nhãn '{col.ColumnLabel}' đang có MemberID bị RỖNG. Bạn chưa sửa hàm GetColumns()!");
                        return;
                    }

                    int numberResults = 0; string[] obj = null; double[] objSta = null; string[] elm = null; double[] elmSta = null;
                    string[] loadCase = null; string[] stepType = null; double[] stepNum = null;
                    double[] p = null; double[] v2 = null; double[] v3 = null; double[] t = null; double[] m2 = null; double[] m3 = null;

                    int ret = _sapModel.Results.FrameForce(
                        col.MemberID, eItemTypeElm.ObjectElm,
                        ref numberResults, ref obj, ref objSta, ref elm, ref elmSta,
                        ref loadCase, ref stepType, ref stepNum,
                        ref p, ref v2, ref v3, ref t, ref m2, ref m3
                    );

                    // 🔴 BẪY THỬ NGHIỆM 3: Nếu vẫn bị lỗi ret != 0
                    if (ret != 0)
                    {
                        System.Windows.MessageBox.Show($"[LỖI API FRAMEFORCE]: ETABS từ chối lấy lực cho thanh có ID là '{col.MemberID}' (Nhãn hiển thị: {col.ColumnLabel}). Mã lỗi API: {ret}.");
                        return;
                    }

                    // --- Đoạn xử lý hình học và lọc nội lực giữ nguyên như cũ ---
                    string point1 = ""; string point2 = "";
                    _sapModel.FrameObj.GetPoints(col.MemberID, ref point1, ref point2);
                    double x1 = 0, y1 = 0, z1 = 0, x2 = 0, y2 = 0, z2 = 0;
                    _sapModel.PointObj.GetCoordCartesian(point1, ref x1, ref y1, ref z1);
                    _sapModel.PointObj.GetCoordCartesian(point2, ref x2, ref y2, ref z2);

                    double maxStationInEtabs = 0;
                    for (int i = 0; i < numberResults; i++) { if (objSta[i] > maxStationInEtabs) maxStationInEtabs = objSta[i]; }
                    double targetStation = (z1 > z2) ? 0.0 : maxStationInEtabs;

                    double maxN = 0; double maxMx = 0; double maxMy = 0; bool isFound = false;
                    for (int i = 0; i < numberResults; i++)
                    {
                        if (string.Equals(loadCase[i], comboName, StringComparison.OrdinalIgnoreCase))
                        {
                            if (Math.Abs(objSta[i] - targetStation) <= 0.001)
                            {
                                isFound = true;
                                if (Math.Abs(p[i]) > Math.Abs(maxN)) maxN = p[i];
                                if (Math.Abs(m3[i]) > Math.Abs(maxMx)) maxMx = m3[i];
                                if (Math.Abs(m2[i]) > Math.Abs(maxMy)) maxMy = m2[i];
                            }
                        }
                    }
                    if (isFound) { col.N = Math.Abs(maxN); col.Mx = maxMx; col.My = maxMy; }
                }
            }
            catch (Exception ex) { System.Windows.MessageBox.Show("Lỗi: " + ex.Message); }
            finally { _sapModel.SetPresentUnits(currentUnits); }
        }

    }
}

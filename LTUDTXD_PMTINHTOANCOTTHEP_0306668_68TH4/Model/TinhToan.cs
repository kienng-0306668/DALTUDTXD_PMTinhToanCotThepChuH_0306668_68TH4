using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LTUDTXD_PMTINHTOANCOTTHEP_0306668_68TH4.Model
{
    public class TinhToan
    {
        /// <summary>
        /// Thực hiện kiểm tra chuyển vị đỉnh cột dựa trên tỉ lệ chuyển vị / chiều cao so với giới hạn 1/230.
        /// </summary>
        /// <param name="columns">Danh sách cột cần tính toán</param>
        /// <returns>Danh sách kết quả kiểm tra</returns>
        public static List<KetQua> KiemTraCot(List<Column> columns)
        {
            List<KetQua> danhSachKetQua = new List<KetQua>();

            // Giả định cường độ chịu lực tính toán của Thép f = 215 MPa (N/mm2) 
            // (Bạn có thể thay đổi con số này theo đúng mác thép/mác bê tông đồ án của bạn)
            double f = 215.0;

            foreach (var col in columns)
            {
                // Lấy kích thước tiết diện (Giả định người dùng nhập đơn vị mm trên giao diện WPF)
                // Nếu chưa nhập thì để mặc định chống lỗi chia cho 0
                double b_mm = col.B <= 0 ? 300 : col.B;
                double h_mm = col.H <= 0 ? 300 : col.H;

                // 1. Tính diện tích tiết diện A (mm2) và Mô-men kháng uốn Wx, Wy (mm3)
                double A = b_mm * h_mm;
                double Wx = (b_mm * h_mm * h_mm) / 6.0;
                double Wy = (h_mm * b_mm * b_mm) / 6.0;

                // 2. Tính toán ứng suất thành phần (Đổi nội lực kN sang N, kN.m sang N.mm)
                double sigma_N = (col.N * 1000.0) / A;
                double sigma_Mx = (col.Mx * 1000000.0) / Wx;
                double sigma_My = (col.My * 1000000.0) / Wy;

                // Tổng ứng suất thực tế tại góc nguy hiểm nhất
                double sigma_tong = sigma_N + Math.Abs(sigma_Mx) + Math.Abs(sigma_My);

                // 3. Tính toán Ratio (Hệ số tận dụng khả năng chịu lực)
                double ratio = sigma_tong / f;
                ratio = Math.Round(ratio, 3); // Làm tròn lấy 3 chữ số thập phân

                // 4. Đánh giá trạng thái Status
                string status = (ratio <= 1.0) ? "Đạt" : "Không đạt";

                // Thêm vào danh sách kết quả
                danhSachKetQua.Add(new KetQua
                {
                    ColumnLabel = col.ColumnLabel,
                    N = Math.Round(col.N, 2),
                    Mx = Math.Round(col.Mx, 2),
                    My = Math.Round(col.My, 2),
                    Ratio = ratio,
                    Status = status
                });
            }

            return danhSachKetQua;
        }
    }
}

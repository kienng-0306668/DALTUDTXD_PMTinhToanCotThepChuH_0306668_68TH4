using ETABSv1;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LTUDTXD_PMTINHTOANCOTTHEP_0306668_68TH4.Model
{
    public class KetQua
    {
        public string MemberID { get; set; }
        public string ColumnLabel { get; set; }
        public string Section { get; set; }
        public double Ratio { get; set; }
        public string Status { get; set; }
        public double Length { get; set; }


        
        public double Fy { get; set; }
        public double E {  get; set; }
        public double Yc { get; set; }
        public double H { get; set; }
        public double B { get; set; }
        public double Tf { get; set; }     // mm
        public double Ix { get; set; }     // mm4
        public double Iy { get; set; }     // mm4

        public double N { get; set; }      // kN
        public double Mx { get; set; }     // kNm
        public double My { get; set; }     // kNm

        public double Lox { get; set; }    // m
        public double Loy { get; set; }    // m

        public double U1_TT { get; set; }  // Tĩnh tải theo X
        public double U2_TT { get; set; }  // Tĩnh tải theo Y
        public double U1_G { get; set; }   // Gió theo X
        public double U2_G { get; set; }   // Gió theo Y

        public double DeltaX { get { return Math.Abs(U1_TT) + Math.Abs(U1_G); } }
        public double DeltaY { get { return Math.Abs(U2_TT) + Math.Abs(U2_G); } }

        // Tỷ lệ chuyển vị / chiều cao (1/230 ≈ 0.00435)
        public double RatioX { get { return Length > 0 ? DeltaX / Length : 0; } }
        public double RatioY { get { return Length > 0 ? DeltaY / Length : 0; } }
        public double MaxRatio { get { return Math.Max(RatioX, RatioY); } }
        public static List<KetQua> KiemTraChuyểnVi(List<Column> columns)
        {
            List<KetQua> ketQuas = new List<KetQua>();
            if (columns == null) return ketQuas;

            foreach (var col in columns)
            {
                double uRatio = col.MaxRatio * 230.0;

                ketQuas.Add(new KetQua
                {
                    MemberID = col.MemberID,
                    Section = col.Section,
                    Length = col.Length,

                    // 🔹 Gán bổ sung các giá trị chuyển vị để hiển thị lên UI
                    U1_TT = col.U1_TT,
                    U2_TT = col.U2_TT,
                    U1_G = col.U1_G,
                    U2_G = col.U2_G,

                    // Nếu sau này bạn tính toán độ bền, gán thêm Fy, E, N, Mx, My vào đây...

                    Ratio = Math.Round(uRatio, 2),
                    Status = uRatio <= 1 ? "Đạt" : "Không đạt"
                });
            }

            return ketQuas;
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

   namespace LTUDTXD_PMTINHTOANCOTTHEP_0306668_68TH4.Model
    {
        public class Column
        {
            // 🔹 Thông tin chung
            public string MemberID { get; set; }
            public string Section { get; set; }
            public string Material { get; set; }
            public double Length { get; set; }
            public string ColumnLabel { get; set; }  // Nhãn cột (ví dụ: C1, C2, ...)

        // 🔹 Vật liệu
            public double Fy { get; set; }     // MPa
            public double E { get; set; }      // MPa
            public double Yc { get; set; }     // Hệ số

            // 🔹 Hình học
            public double H { get; set; }      // mm
            public double B { get; set; }      // mm
            public double Tf { get; set; }     // mm
            public double Ix { get; set; }     // mm4
            public double Iy { get; set; }     // mm4

            // 🔹 Nội lực
            public double N { get; set; }      // kN
            public double Mx { get; set; }     // kNm
            public double My { get; set; }     // kNm
            public double Q { get; set; }      // kN

            // 🔹 Chiều dài tính toán
            public double Lox { get; set; }    // m
            public double Loy { get; set; }    // m

            // 🔹 Chuyển vị đỉnh cột (m)
            public double U1_TT { get; set; }  // Tĩnh tải theo X
            public double U2_TT { get; set; }  // Tĩnh tải theo Y
            public double U1_G { get; set; }   // Gió theo X
            public double U2_G { get; set; }   // Gió theo Y

            // Tổng hợp chuyển vị đỉnh (m)
            public double DeltaX { get { return Math.Abs(U1_TT) + Math.Abs(U1_G); } }
            public double DeltaY { get { return Math.Abs(U2_TT) + Math.Abs(U2_G); } }

            // Tỷ lệ chuyển vị / chiều cao (1/230 ≈ 0.00435)
            public double RatioX { get { return Length > 0 ? DeltaX / Length : 0; } }
            public double RatioY { get { return Length > 0 ? DeltaY / Length : 0; } }
            public double MaxRatio { get { return Math.Max(RatioX, RatioY); } }

            public string CheckStatus { get { return MaxRatio <= (1.0 / 230.0) ? "Thỏa mãn" : "Không TM"; } }
    }

    }


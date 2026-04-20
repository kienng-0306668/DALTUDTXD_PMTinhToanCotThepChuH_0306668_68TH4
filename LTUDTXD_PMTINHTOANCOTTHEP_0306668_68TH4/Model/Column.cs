using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LTUDTXD_PMTINHTOANCOTTHEP_0306668_68TH4.Model
{
   namespace LTUDTXD_PMTINHTOANCOTTHEP_0306668_68TH4.Model
    {
        public class Column
        {
            // 🔹 Thông tin chung
            public string MemberID { get; set; }
            public string Section { get; set; }
            public string Material { get; set; }
            public double Length { get; set; }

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

            // 🔹 Chiều dài tính toán
            public double Lox { get; set; }    // m
            public double Loy { get; set; }    // m
        }

    }
}

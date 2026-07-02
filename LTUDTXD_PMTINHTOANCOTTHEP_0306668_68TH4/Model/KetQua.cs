using System;

namespace LTUDTXD_PMTINHTOANCOTTHEP_0306668_68TH4.Model
{
    public class KetQua
    {
        // --- THÔNG TIN CHUNG ---
        public string ColumnLabel { get; set; }

        // --- NỘI LỰC (Dùng chung cho Binding hiển thị của cả 2 bảng) ---
        public double N { get; set; }      // Khớp {Binding N}
        public double Mx { get; set; }     // Khớp {Binding Mx} ở cả 2 bảng
        public double My { get; set; }     // Khớp {Binding My} ở bảng Chuyển vị
        public double Q { get; set; }      // Khớp {Binding Q} ở bảng Bền

        // --- THUỘC TÍNH BẢNG PHẢI: KIỂM TRA CHUYỂN VỊ (dataGridResult) ---
        public double Ratio { get; set; }  // Khớp {Binding Ratio}
        public string Status { get; set; } // Khớp {Binding Status}

        // --- THUỘC TÍNH BẢNG TRÁI: KIỂM TRA BỀN (dataGridResult0) ---
        public double RatioNenUon { get; set; } // Khớp {Binding RatioNenUon}
        public double RatioCat { get; set; }    // Khớp {Binding RatioCat}
        public double RatioUonCat { get; set; } // Khớp {Binding RatioUonCat}
        public double RatioMax { get; set; }    // Khớp {Binding RatioMax}
        public string StatusBen { get; set; }   // Khớp {Binding StatusBen}
    }
}
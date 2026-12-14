using System;
using System.Collections.Generic;
using System.Text;

namespace WPF
{
    // Một nước đã đi: quân nào, từ đâu, đến đâu, ăn quân nào (nếu có)
    record NuocDi(QuanCo Quan, ViTri Tu, ViTri Den, QuanCo? QuanBiAn)
    {
        // Câu mô tả để hiện trong danh sách lịch sử
        public string MoTa(int soThuTu)
        {
            var phe = Quan.Phe == PheCo.Do ? "Đỏ" : "Đen";
            var s = $"{soThuTu}. {phe} {Quan.Ten}  ({Tu.Cot},{Tu.Hang}) → ({Den.Cot},{Den.Hang})";

            if (QuanBiAn != null) s += $"  ăn {QuanBiAn.Ten}";
            return s;
        }
    }
}
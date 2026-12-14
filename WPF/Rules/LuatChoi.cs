using System;
using System.Collections.Generic;
using System.Text;

namespace WPF.Rules
{
    static class LuatChoi
    {
        // Trả về null nếu không còn Tướng trên bàn
        public static ViTri? TimTuong(BanCo banCo, PheCo phe)
        {
            var tuong = banCo.CacQuan()
                .FirstOrDefault(q => q is Tuong && q.Phe == phe);

            return tuong?.ViTri;
        }
        public static bool HaiTuongDoiMat(BanCo banCo)
        {
            if (TimTuong(banCo, PheCo.Do) is not ViTri tuongDo ||
                TimTuong(banCo, PheCo.Den) is not ViTri tuongDen ||
                tuongDo.Cot != tuongDen.Cot)
                return false;

            // Có quân đứng giữa thì không đối mặt
            for (int hang = tuongDen.Hang + 1; hang < tuongDo.Hang; hang++)
            {
                if (banCo.LayQuan(new ViTri(tuongDo.Cot, hang)) != null)
                    return false;
            }

            return true;
        }
        public static bool DangBiChieu(BanCo banCo, PheCo phe)
        {
            if (TimTuong(banCo, phe) is not ViTri oTuong) return false;

            // Có quân địch nào đi tới được ô Tướng không
            return banCo.CacQuan()
                .Where(q => q.Phe != phe)
                .Any(q => q.LayNuocDi(banCo).Contains(oTuong));
        }
        public static List<ViTri> LocNuocHopLe(BanCo banCo, QuanCo quan)
        {
            var ketQua = new List<ViTri>();
            var tu = quan.ViTri;

            foreach (var den in quan.LayNuocDi(banCo))
            {
                // 1. Đi thử
                var biAn = banCo.DiChuyen(tu, den);

                // 2. Kiểm tra: Tướng mình bị chiếu hoặc hai Tướng đối mặt
                bool hopLe = !DangBiChieu(banCo, quan.Phe)
                            && !HaiTuongDoiMat(banCo);

                // 3. Trả bàn cờ về như cũ
                banCo.DiChuyen(den, tu);
                if (biAn != null) banCo.DatQuan(biAn, den);

                if (hopLe) ketQua.Add(den);
            }

            return ketQua;
        }
        public static bool HetNuocDi(BanCo banCo, PheCo phe)
        {
            var quanCuaPhe = banCo.CacQuan().Where(q => q.Phe == phe).ToList();

            return !quanCuaPhe.Any(q => LocNuocHopLe(banCo, q).Count > 0);
        }

    }
}

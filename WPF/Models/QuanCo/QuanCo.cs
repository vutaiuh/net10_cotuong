using System.Collections.Generic;

namespace WPF
{
    // Class cha của mọi quân cờ
    abstract class QuanCo
    {
        public PheCo Phe { get; }
        public ViTri ViTri { get; set; }
        public abstract string Ten { get; }
        protected static readonly (int dCot, int dHang)[] BonHuong =
        { (1, 0), (-1, 0), (0, 1), (0, -1) };
        protected bool QuaSong(ViTri v) =>Phe == PheCo.Do ? v.Hang <= 4 : v.Hang >= 5;
        protected bool TrongCung(ViTri v) =>
        v.Cot >= 3 && v.Cot <= 5 &&
        (Phe == PheCo.Do ? v.Hang >= 7 && v.Hang <= 9
                        : v.Hang >= 0 && v.Hang <= 2);

        protected QuanCo(PheCo phe, ViTri viTri)
        {
            Phe = phe;
            ViTri = viTri;
        }

        // Mỗi quân tự viết cách đi (làm ở giai đoạn 3)
        public abstract List<ViTri> LayNuocDi(BanCo banCo);

        // Đích hợp lệ: trong bàn và không có quân cùng phe
        protected bool CoTheDen(BanCo banCo, ViTri dich)
        {
            if (!dich.TrongBan) return false;

            var quan = banCo.LayQuan(dich);
            return quan == null || quan.Phe != Phe;
        }
    }
}

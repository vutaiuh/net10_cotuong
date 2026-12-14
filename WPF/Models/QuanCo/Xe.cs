using System.Collections.Generic;

namespace WPF
{
    class Xe : QuanCo
    {
        public Xe(PheCo phe, ViTri viTri) : base(phe, viTri) { }

        public override string Ten => Phe == PheCo.Do ? "俥" : "車";

        // TODO giai đoạn 3: viết cách đi
        public override List<ViTri> LayNuocDi(BanCo banCo)
        {
            var ds = new List<ViTri>();

            foreach (var (dc, dh) in BonHuong)
            {
                var o = ViTri.Cong(dc, dh);

                while (o.TrongBan && banCo.LayQuan(o) == null)
                {
                    ds.Add(o);
                    o = o.Cong(dc, dh);
                }

                if (CoTheDen(banCo, o)) ds.Add(o);
            }

            return ds;
        }
    }
}

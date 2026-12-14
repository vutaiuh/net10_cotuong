using System.Collections.Generic;

namespace WPF
{
    class Tuong : QuanCo
    {
        public Tuong(PheCo phe, ViTri viTri) : base(phe, viTri) { }

        public override string Ten => Phe == PheCo.Do ? "帥" : "將";

        // TODO giai đoạn 3: viết cách đi
       public override List<ViTri> LayNuocDi(BanCo banCo)
        {
            var ds = new List<ViTri>();

            foreach (var (dc, dh) in BonHuong)
            {
                var dich = ViTri.Cong(dc, dh);
                if (TrongCung(dich) && CoTheDen(banCo, dich)) ds.Add(dich);
            }

            return ds;
        }
    }
}

using System.Collections.Generic;

namespace WPF
{
    class Si : QuanCo
    {
        public Si(PheCo phe, ViTri viTri) : base(phe, viTri) { }

        public override string Ten => Phe == PheCo.Do ? "仕" : "士";

        // TODO giai đoạn 3: viết cách đi
        public override List<ViTri> LayNuocDi(BanCo banCo)
        {
            var ds = new List<ViTri>();

            foreach (int dc in new[] { -1, 1 })
            foreach (int dh in new[] { -1, 1 })
            {
                var dich = ViTri.Cong(dc, dh);
                if (TrongCung(dich) && CoTheDen(banCo, dich)) ds.Add(dich);
            }

            return ds;
        }
    }
}

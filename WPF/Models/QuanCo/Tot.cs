using System.Collections.Generic;

namespace WPF
{
    class Tot : QuanCo
    {
        public Tot(PheCo phe, ViTri viTri) : base(phe, viTri) { }

        public override string Ten => Phe == PheCo.Do ? "兵" : "卒";

        // TODO giai đoạn 3: viết cách đi
        public override List<ViTri> LayNuocDi(BanCo banCo)
        {
            var ds = new List<ViTri>();
            int huongTien = Phe == PheCo.Do ? -1 : 1;

            var tien = ViTri.Cong(0, huongTien);
            if (CoTheDen(banCo, tien)) ds.Add(tien);

            if (QuaSong(ViTri))
            {
                foreach (int dc in new[] { -1, 1 })
                {
                    var ngang = ViTri.Cong(dc, 0);
                    if (CoTheDen(banCo, ngang)) ds.Add(ngang);
                }
            }

            return ds;
        }
    }
}

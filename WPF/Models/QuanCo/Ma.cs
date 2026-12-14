using System.Collections.Generic;

namespace WPF
{
    class Ma : QuanCo
    {
        public Ma(PheCo phe, ViTri viTri) : base(phe, viTri) { }

        public override string Ten => Phe == PheCo.Do ? "傌" : "馬";

        // TODO giai đoạn 3: viết cách đi
        public override List<ViTri> LayNuocDi(BanCo banCo)
        {
            var ds = new List<ViTri>();

            foreach (var (dc, dh) in BonHuong)
            {
                var chanMa = ViTri.Cong(dc, dh);
                 if (!chanMa.TrongBan || banCo.LayQuan(chanMa) != null) continue;

                foreach (int ben in new [] { -1, 1 })
                {
                    var dich = ViTri.Cong(2*dc + dh*ben, 2*dh + dc*ben);
                    if(CoTheDen(banCo,dich)) ds.Add(dich);
                }
                
            }

            return ds;
        }
    }
}

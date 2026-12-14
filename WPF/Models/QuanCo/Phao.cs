using System.Collections.Generic;

namespace WPF
{
    class Phao : QuanCo
    {
        public Phao(PheCo phe, ViTri viTri) : base(phe, viTri) { }

        public override string Ten => Phe == PheCo.Do ? "炮" : "砲";

        // TODO giai đoạn 3: viết cách đi
       public override List<ViTri> LayNuocDi(BanCo banCo)
        {
            var ds = new List<ViTri>();

            foreach (var (dc, dh) in BonHuong)
            {
                var o = ViTri.Cong(dc, dh);
                bool daCoNgoi = false;

                while (o.TrongBan)
                {
                    var quan = banCo.LayQuan(o);

                    if (!daCoNgoi)
                    {
                        if (quan == null) ds.Add(o);
                        else daCoNgoi = true;
                    } else if(quan != null)
                    {
                        if(quan.Phe != Phe) {
                            ds.Add(o);
                        }
                        break;
                    }

                    o = o.Cong(dc, dh);
                }
            }

            return ds;
        }
    }
}

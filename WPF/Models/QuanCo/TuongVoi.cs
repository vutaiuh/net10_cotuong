using System.Collections.Generic;

namespace WPF
{
    class TuongVoi : QuanCo
    {
        public TuongVoi(PheCo phe, ViTri viTri) : base(phe, viTri) { }

        public override string Ten => Phe == PheCo.Do ? "相" : "象";

        // TODO giai đoạn 3: viết cách đi
        public override List<ViTri> LayNuocDi(BanCo banCo)
        {
            var ds = new List<ViTri>();
            foreach (int dc in new [] { -1, 1 }){
                foreach (int dh in new[] {-1,1}){
                    var can = ViTri.Cong(dc,dh);
                    var dich = ViTri.Cong(2*dc , 2*dh);
                    if(CoTheDen(banCo, dich) && !QuaSong(dich) && banCo.LayQuan(can) == null) ds.Add(dich);
                }
            }
            return ds;
        }
    }
}

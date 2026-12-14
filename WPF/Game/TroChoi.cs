using System.Collections.Generic;
using WPF.Rules;

namespace WPF.Game
{
    class TroChoi
    {
        public BanCo BanCo { get; } = new();
        public PheCo LuotDi { get; private set; } = PheCo.Do;
        public QuanCo? QuanDangChon { get; private set; }
        public List<ViTri> NuocDiHopLe { get; private set; } = new();

        public bool KetThuc { get; private set; }
        public List<NuocDi> LichSu { get; } = new();

        public string TrangThai
        {
            get
            {
                if (KetThuc)
                {
                    // Phe vừa đi là phe thắng
                    var thang = LuotDi == PheCo.Do ? "Đen" : "Đỏ";
                    var lyDo = LuatChoi.DangBiChieu(BanCo, LuotDi)
                        ? "Chiếu bí!" : "Hết nước đi!";
                    return $"{lyDo} {thang} thắng";
                }

                var s = LuotDi == PheCo.Do ? "Lượt: Đỏ" : "Lượt: Đen";
                if (LuatChoi.DangBiChieu(BanCo, LuotDi)) s += " - Chiếu!";
                return s;
            }
        }

        public void XuLyClick(ViTri v)
        {
            if (KetThuc) return;

            var quan = BanCo.LayQuan(v);

            // 1. Click quân phe mình: chọn
            if (quan != null && quan.Phe == LuotDi)
            {
                QuanDangChon = quan;
                NuocDiHopLe = LuatChoi.LocNuocHopLe(BanCo, quan);
                return;
            }

            // 2. Click ô đi được: di chuyển, đổi lượt
            if (QuanDangChon != null && NuocDiHopLe.Contains(v))
            {
                var tu = QuanDangChon.ViTri;
                var biAn = BanCo.DiChuyen(tu, v);
                LichSu.Add(new NuocDi(QuanDangChon, tu, v, biAn));
                LuotDi = LuotDi == PheCo.Do ? PheCo.Den : PheCo.Do;
                KetThuc = LuatChoi.HetNuocDi(BanCo, LuotDi);
            }

            // 3. Đi xong hoặc click chỗ khác: bỏ chọn
            BoChon();
        }

        public void VanMoi()
        {
            BanCo.XepBanDau();
            LuotDi = PheCo.Do;
            KetThuc = false;
            LichSu.Clear();
            BoChon();
        }

        private void BoChon()
        {
            QuanDangChon = null;
            NuocDiHopLe = new();
        }
        public void DiLai()
        {
            if (LichSu.Count == 0) return;

            var nuoc = LichSu[^1];

            // 1. Đưa quân về ô cũ
            BanCo.DiChuyen(nuoc.Den, nuoc.Tu);

            // 2. Trả quân bị ăn về chỗ của nó
            if (nuoc.QuanBiAn != null)
                BanCo.DatQuan(nuoc.QuanBiAn, nuoc.Den);

            // 3. Xóa khỏi lịch sử, trả lượt, bỏ trạng thái hết ván
            LichSu.RemoveAt(LichSu.Count - 1);
            LuotDi = LuotDi == PheCo.Do ? PheCo.Den : PheCo.Do;
            KetThuc = false;
            BoChon();
        }
    }
    
}
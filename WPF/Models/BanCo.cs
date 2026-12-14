#nullable enable
using System;
using System.Collections.Generic;

namespace WPF
{
    // Giữ dữ liệu: ô nào đang có quân gì
    class BanCo
    {
        private readonly QuanCo?[,] _luoi = new QuanCo?[9, 10];

        public BanCo()
        {
            XepBanDau();
        }

        public void XepBanDau()
        {
            Array.Clear(_luoi, 0, _luoi.Length);

            // Phe đen ở trên
            XepMotPhe(PheCo.Den, hangCuoi: 0, hangPhao: 2, hangTot: 3);
            // Phe đỏ ở dưới
            XepMotPhe(PheCo.Do, hangCuoi: 9, hangPhao: 7, hangTot: 6);
        }

        private void XepMotPhe(PheCo phe, int hangCuoi, int hangPhao, int hangTot)
        {
            QuanCo[] hang =
            {
                new Xe(phe, new ViTri(0, hangCuoi)),
                new Ma(phe, new ViTri(1, hangCuoi)),
                new TuongVoi(phe, new ViTri(2, hangCuoi)),
                new Si(phe, new ViTri(3, hangCuoi)),
                new Tuong(phe, new ViTri(4, hangCuoi)),
                new Si(phe, new ViTri(5, hangCuoi)),
                new TuongVoi(phe, new ViTri(6, hangCuoi)),
                new Ma(phe, new ViTri(7, hangCuoi)),
                new Xe(phe, new ViTri(8, hangCuoi))
            };

            foreach (var quan in hang)
                DatQuan(quan, quan.ViTri);

            foreach (int c in new[] { 1, 7 })
                DatQuan(new Phao(phe, new ViTri(c, hangPhao)), new ViTri(c, hangPhao));

            foreach (int c in new[] { 0, 2, 4, 6, 8 })
                DatQuan(new Tot(phe, new ViTri(c, hangTot)), new ViTri(c, hangTot));
        }

        public QuanCo? LayQuan(ViTri v)
        {
            return v.TrongBan ? _luoi[v.Cot, v.Hang] : null;
        }

        public void DatQuan(QuanCo quan, ViTri v)
        {
            quan.ViTri = v;
            _luoi[v.Cot, v.Hang] = quan;
        }

        // Chuyển quân, trả về quân bị ăn (nếu có). Chưa kiểm tra luật.
        public QuanCo? DiChuyen(ViTri tu, ViTri den)
        {
            var quan = LayQuan(tu);
            if (quan == null || !den.TrongBan || tu == den) return null;

            var biAn = LayQuan(den);
            _luoi[tu.Cot, tu.Hang] = null;
            DatQuan(quan, den);
            return biAn;
        }

        public IEnumerable<QuanCo> CacQuan()
        {
            foreach (var quan in _luoi)
            {
                if (quan != null) yield return quan;
            }
        }
    }
}

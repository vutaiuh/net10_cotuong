using SkiaSharp;
using System;
using WPF.Game;

namespace WPF
{
    class BanCoRender
    {
        private float _o;
        private float _x0;
        private float _y0;

        // =====================================
        // HÀM VẼ CHÍNH
        // =====================================
        // ĐÁNH DẤU NƯỚC VỪA ĐI
        // =====================================
        private void VeNuocVuaDi(SKCanvas canvas, TroChoi troChoi)
        {
            if (troChoi.LichSu.Count == 0) return;

            var nuoc = troChoi.LichSu[^1];

            using var but = new SKPaint
            {
                IsAntialias = true,
                Color = SKColor.Parse("#E67E22"),
                Style = SKPaintStyle.Stroke,
                StrokeWidth = 0.06f * _o
            };

            // Ô xuất phát: vòng mờ. Ô đến: vòng đậm
            but.Color = but.Color.WithAlpha(120);
            canvas.DrawCircle(Diem(nuoc.Tu.Cot, nuoc.Tu.Hang), 0.47f * _o, but);

            but.Color = but.Color.WithAlpha(255);
            canvas.DrawCircle(Diem(nuoc.Den.Cot, nuoc.Den.Hang), 0.47f * _o, but);
        }

        // =====================================
        public void Ve(SKCanvas canvas, int rong, int cao, TroChoi troChoi)
        {
            canvas.Clear(SKColor.Parse("#3E2A17"));
            TinhKichThuoc(rong, cao);

            VeNenGo(canvas);
            VeLuoi(canvas);
            VeSong(canvas);
            VeDanhDauPhaoTot(canvas);

            // Vẽ quân sau cùng để đè lên lưới
            VeQuanCo(canvas, troChoi.BanCo);
            VeNuocVuaDi(canvas, troChoi);
            VeLuaChon(canvas, troChoi);
        }
        public ViTri? PixelSangViTri(float x, float y)
        {
            if (_o <= 0) return null;

            var v = new ViTri(
                (int)Math.Round((x - _x0) / _o),
                (int)Math.Round((y - _y0) / _o));

            return v.TrongBan ? v : null;
        }

        private void VeLuaChon(SKCanvas canvas, TroChoi troChoi)
        {
            if (troChoi.QuanDangChon == null) return;

            using var but = new SKPaint
            {
                IsAntialias = true,
                Color = SKColor.Parse("#1E8E3E"),
                Style = SKPaintStyle.Stroke,
                StrokeWidth = 0.07f * _o
            };

            // Vòng quanh quân đang chọn
            var chon = troChoi.QuanDangChon.ViTri;
            canvas.DrawCircle(Diem(chon.Cot, chon.Hang), 0.47f * _o, but);

            // Đánh dấu ô đi được
            but.Style = SKPaintStyle.Fill;
            foreach (var v in troChoi.NuocDiHopLe)
                canvas.DrawCircle(Diem(v.Cot, v.Hang), 0.13f * _o, but);
        }

        // =====================================
        // TÍNH KÍCH THƯỚC BÀN CỜ
        // =====================================
        private void TinhKichThuoc(int rong, int cao)
        {
            _o = Math.Min(rong / 10f, cao / 11f);
            _x0 = (rong - 8 * _o) / 2;
            _y0 = (cao - 9 * _o) / 2;
        }

        // =====================================
        // CHUYỂN TỌA ĐỘ HÀNG/CỘT THÀNH PIXEL
        // =====================================
        private SKPoint Diem(float cot, float hang)
        {
            return new SKPoint(_x0 + cot * _o, _y0 + hang * _o);
        }

        // =====================================
        // VẼ NỀN GỖ BÀN CỜ
        // =====================================
        private void VeNenGo(SKCanvas canvas)
        {
            var rect = new SKRect(
                _x0 - 0.8f * _o,
                _y0 - 0.8f * _o,
                _x0 + 8.8f * _o,
                _y0 + 9.8f * _o
            );

            // 1. Nền gỗ chuyển sắc
            using var nenGo = new SKPaint
            {
                IsAntialias = true,
                Shader = SKShader.CreateLinearGradient(
                    new SKPoint(rect.Left, rect.Top),
                    new SKPoint(rect.Right, rect.Bottom),
                    new[]
                    {
                        SKColor.Parse("#D9A45B"),
                        SKColor.Parse("#B87938"),
                        SKColor.Parse("#E2B875")
                    },
                    null,
                    SKShaderTileMode.Clamp
                )
            };
            canvas.DrawRect(rect, nenGo);

            // 2. Viền ngoài
            using var vienNgoai = new SKPaint
            {
                IsAntialias = true,
                Color = SKColor.Parse("#4A2815"),
                Style = SKPaintStyle.Stroke,
                StrokeWidth = 0.12f * _o
            };
            canvas.DrawRect(rect, vienNgoai);

            // 3. Viền trong
            var rectTrong = new SKRect(
                rect.Left + 0.12f * _o,
                rect.Top + 0.12f * _o,
                rect.Right - 0.12f * _o,
                rect.Bottom - 0.12f * _o
            );

            using var vienTrong = new SKPaint
            {
                IsAntialias = true,
                Color = SKColor.Parse("#F2D19A"),
                Style = SKPaintStyle.Stroke,
                StrokeWidth = 0.035f * _o
            };
            canvas.DrawRect(rectTrong, vienTrong);
        }

        // =====================================
        // VẼ LƯỚI BÀN CỜ
        // =====================================
        private void VeLuoi(SKCanvas canvas)
        {
            using var net = new SKPaint
            {
                IsAntialias = true,
                Color = SKColor.Parse("#4A2815"),
                Style = SKPaintStyle.Stroke,
                StrokeWidth = 0.025f * _o,
                StrokeCap = SKStrokeCap.Square
            };

            float trai = _x0;
            float phai = _x0 + 8 * _o;
            float tren = _y0;
            float duoi = _y0 + 9 * _o;

            // 1. Vẽ 10 đường ngang
            for (int r = 0; r < 10; r++)
            {
                float y = _y0 + r * _o;
                canvas.DrawLine(trai, y, phai, y, net);
            }

            // 2. Vẽ 2 đường dọc biên
            canvas.DrawLine(trai, tren, trai, duoi, net);
            canvas.DrawLine(phai, tren, phai, duoi, net);

            // 3. Vẽ 7 đường dọc ở giữa (ngắt tại sông)
            for (int c = 1; c < 8; c++)
            {
                float x = _x0 + c * _o;
                canvas.DrawLine(x, tren, x, _y0 + 4 * _o, net);
                canvas.DrawLine(x, _y0 + 5 * _o, x, duoi, net);
            }

            // 4. Cung tướng phía trên
            canvas.DrawLine(Diem(3, 0), Diem(5, 2), net);
            canvas.DrawLine(Diem(5, 0), Diem(3, 2), net);

            // 5. Cung tướng phía dưới
            canvas.DrawLine(Diem(3, 7), Diem(5, 9), net);
            canvas.DrawLine(Diem(5, 7), Diem(3, 9), net);
        }

        // =====================================
        // VẼ CHỮ Ở GIỮA SÔNG
        // =====================================
        private void VeSong(SKCanvas canvas)
        {
            using var typeface = SKTypeface.FromFamilyName(
                "Microsoft YaHei", SKFontStyle.Bold);
            using var font = new SKFont(typeface, 0.48f * _o);
            using var chuSong = new SKPaint
            {
                IsAntialias = true,
                Color = SKColor.Parse("#4A2815")
            };

            // Canh chữ đúng giữa sông theo thông số font
            SKFontMetrics m = font.Metrics;
            float y = _y0 + 4.5f * _o - (m.Ascent + m.Descent) / 2;

            canvas.DrawText("楚河", _x0 + 2f * _o, y,
                SKTextAlign.Center, font, chuSong);
            canvas.DrawText("漢界", _x0 + 6f * _o, y,
                SKTextAlign.Center, font, chuSong);
        }

        // =====================================
        // VẼ DẤU CHỮ L TẠI VỊ TRÍ PHÁO VÀ TỐT
        // =====================================
        private void VeDanhDauPhaoTot(SKCanvas canvas)
        {
            using var net = new SKPaint
            {
                IsAntialias = true,
                Color = SKColor.Parse("#4A2815"),
                Style = SKPaintStyle.Stroke,
                StrokeWidth = 0.035f * _o,
                StrokeCap = SKStrokeCap.Square
            };

            float khoangCach = 0.12f * _o;
            float doDai = 0.16f * _o;

            // 1. Vị trí Pháo
            foreach (int cot in new[] { 1, 7 })
            {
                VeDauL(canvas, cot, 2, khoangCach, doDai, net);
                VeDauL(canvas, cot, 7, khoangCach, doDai, net);
            }

            // 2. Vị trí Tốt
            foreach (int cot in new[] { 0, 2, 4, 6, 8 })
            {
                VeDauL(canvas, cot, 3, khoangCach, doDai, net);
                VeDauL(canvas, cot, 6, khoangCach, doDai, net);
            }
        }

        // =====================================
        // VẼ 4 DẤU GÓC CHỮ L
        // =====================================
        private void VeDauL(SKCanvas canvas, int cot, int hang,
            float khoangCach, float doDai, SKPaint net)
        {
            SKPoint p = Diem(cot, hang);

            // Bên trái (bỏ qua nếu ở biên trái)
            if (cot > 0)
            {
                VeGocL(canvas, p.X, p.Y, -1, -1, khoangCach, doDai, net);
                VeGocL(canvas, p.X, p.Y, -1, 1, khoangCach, doDai, net);
            }

            // Bên phải (bỏ qua nếu ở biên phải)
            if (cot < 8)
            {
                VeGocL(canvas, p.X, p.Y, 1, -1, khoangCach, doDai, net);
                VeGocL(canvas, p.X, p.Y, 1, 1, khoangCach, doDai, net);
            }
        }

        // =====================================
        // VẼ MỘT GÓC CHỮ L
        // =====================================
        private void VeGocL(SKCanvas canvas, float x, float y,
            int huongX, int huongY,
            float khoangCach, float doDai, SKPaint net)
        {
            float x1 = x + huongX * khoangCach;
            float y1 = y + huongY * khoangCach;

            canvas.DrawLine(x1, y1, x1 + huongX * doDai, y1, net); // ngang
            canvas.DrawLine(x1, y1, x1, y1 + huongY * doDai, net); // dọc
        }

        // =====================================
        // VẼ TẤT CẢ QUÂN CỜ
        // =====================================
        private void VeQuanCo(SKCanvas canvas, BanCo banCo)
        {
            using var typeface = SKTypeface.FromFamilyName(
                "Microsoft YaHei", SKFontStyle.Bold);
            using var font = new SKFont(typeface, 0.48f * _o);

            foreach (QuanCo quan in banCo.CacQuan())
            {
                VeMotQuan(canvas, quan, font);
            }
        }

        // =====================================
        // VẼ MỘT QUÂN CỜ
        // =====================================
        private void VeMotQuan(SKCanvas canvas, QuanCo quan, SKFont font)
        {
            SKPoint p = Diem(quan.ViTri.Cot, quan.ViTri.Hang);
            float banKinh = 0.43f * _o;

            SKColor mau = quan.Phe == PheCo.Do
                ? SKColor.Parse("#B3140F")
                : SKColor.Parse("#151515");

            // 1. Bóng đổ
            using var bong = new SKPaint
            {
                IsAntialias = true,
                Color = new SKColor(0, 0, 0, 90)
            };
            canvas.DrawCircle(p.X + 0.04f * _o, p.Y + 0.05f * _o, banKinh, bong);

            // 2. Thân quân cờ
            using var than = new SKPaint
            {
                IsAntialias = true,
                Color = SKColor.Parse("#F6E3B8")
            };
            canvas.DrawCircle(p, banKinh, than);

            // 3. Hai vòng viền
            using var vien = new SKPaint
            {
                IsAntialias = true,
                Color = mau,
                Style = SKPaintStyle.Stroke,
                StrokeWidth = 0.04f * _o
            };
            canvas.DrawCircle(p, banKinh, vien);

            vien.StrokeWidth = 0.02f * _o;
            canvas.DrawCircle(p, banKinh - 0.07f * _o, vien);

            // 4. Chữ nằm giữa quân
            using var chu = new SKPaint
            {
                IsAntialias = true,
                Color = mau
            };

            SKFontMetrics m = font.Metrics;
            float y = p.Y - (m.Ascent + m.Descent) / 2;

            canvas.DrawText(quan.Ten, p.X, y, SKTextAlign.Center, font, chu);
        }
    }
}
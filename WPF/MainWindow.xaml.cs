using SkiaSharp.Views.Desktop;
using System.Windows;
using System.Windows.Input;
using WPF.Game;

namespace WPF
{
    public partial class MainWindow : Window
    {
        private readonly TroChoi _troChoi = new();
        private readonly BanCoRender _render = new();

        public MainWindow()
        {
            InitializeComponent();

            SizeChanged += (_, _) => skBanCo.InvalidateVisual();
            skBanCo.MouseLeftButtonDown += skBanCo_Click;
            CapNhatGiaoDien();
        }

        private void skBanCo_PaintSurface(object? sender, SKPaintSurfaceEventArgs e)
        {
            _render.Ve(e.Surface.Canvas, e.Info.Width, e.Info.Height, _troChoi);
        }

        private void skBanCo_Click(object sender, MouseButtonEventArgs e)
        {
            var p = e.GetPosition(skBanCo);
            float x = (float)(p.X * skBanCo.CanvasSize.Width / skBanCo.ActualWidth);
            float y = (float)(p.Y * skBanCo.CanvasSize.Height / skBanCo.ActualHeight);

            if (_render.PixelSangViTri(x, y) is ViTri v)
            {
                _troChoi.XuLyClick(v);
                CapNhatGiaoDien();
            }
        }

        private void btnDiLai_Click(object sender, RoutedEventArgs e)
        {
            _troChoi.DiLai();
            CapNhatGiaoDien();
        }

        private void btnVanMoi_Click(object sender, RoutedEventArgs e)
        {
            _troChoi.VanMoi();
            CapNhatGiaoDien();
        }

        // Cập nhật tiêu đề, danh sách lịch sử và vẽ lại bàn cờ
        private void CapNhatGiaoDien()
        {
            lblTieuDe.Text = _troChoi.TrangThai;

            lstLichSu.Items.Clear();
            for (int i = 0; i < _troChoi.LichSu.Count; i++)
                lstLichSu.Items.Add(_troChoi.LichSu[i].MoTa(i + 1));

            if (lstLichSu.Items.Count > 0)
                lstLichSu.ScrollIntoView(lstLichSu.Items[^1]);

            skBanCo.InvalidateVisual();
        }
    }
}
namespace WPF
{
    // Một giao điểm trên bàn: cột 0..8, hàng 0..9
    record struct ViTri(int Cot, int Hang)
    {
        public bool TrongBan => Cot >= 0 && Cot <= 8 && Hang >= 0 && Hang <= 9;

        public ViTri Cong(int dCot, int dHang) => new ViTri(Cot + dCot, Hang + dHang);
    }
}

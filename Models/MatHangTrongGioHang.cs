namespace Lap3girl.Models
{
    public class MatHangTrongGioHang
    {
        public int SanPhamId { get; set; }
        public string? TenSanPham { get; set; }
        public string? HinhAnh { get; set; }
        public decimal Gia { get; set; }
        public int SoLuong { get; set; }
        public decimal TongTien => SoLuong * Gia;
    }
}
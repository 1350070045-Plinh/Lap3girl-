namespace Lap3girl.Models
{
    public class ChiTietDonHang
    {
        public int Id { get; set; }
        public int DonHangId { get; set; }
        public int SanPhamId { get; set; }

        // Phải đặt là SoLuongMua và GiaTaiThoiDiemMua 
        // để 24 cái lỗi ở Admin biến mất ngay lập tức!
        public int SoLuongMua { get; set; } 
        public decimal GiaTaiThoiDiemMua { get; set; }

        public virtual DonHang DonHang { get; set; } = null!;
        public virtual SanPham SanPham { get; set; } = null!;
    }
}
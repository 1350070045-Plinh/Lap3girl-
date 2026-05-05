namespace Lap3girl.Models;
public class AdminDashboardViewModel
{
    public List<SanPham> SanPhams { get; set; } = new();
    public List<DanhMuc> DanhMucs { get; set; } = new();
    public List<DonHang> DonHangs { get; set; } = new();
    // Thêm các thông số thống kê nhanh
    public int TongSoSanPham => SanPhams.Count;
    public decimal TongDoanhThu => DonHangs.Sum(d => d.TongTien);
}
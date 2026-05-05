namespace Lap3girl.Models
{
    public class DonHang
    {
        public int Id { get; set; }
        
        // Sửa NgayDat thành NgayDatHang để khớp với các View Admin má đang có
        public DateTime NgayDatHang { get; set; } 
        
        public string HoTen { get; set; } = string.Empty;
        public string SoDienThoai { get; set; } = string.Empty;
        public string DiaChi { get; set; } = string.Empty;
        public decimal TongTien { get; set; }
        
        // Thêm trường TrangThai vì các file Admin đang gọi trường này
        public string TrangThai { get; set; } = "Chờ xác nhận"; 

        public int NguoiDungId { get; set; }
        public virtual NguoiDung NguoiDung { get; set; } = null!;
    }
}
namespace Lap3girl.Models;

public class SanPham
{
    public int Id { get; set; }
    public string TenSanPham { get; set; } = string.Empty;
    public decimal GiaBan { get; set; }
    public int SoLuongTon { get; set; }
    public string? HinhAnh { get; set; }

    
    public string? CardDoHoa { get; set; }
    public string? DungLuongRam { get; set; }
    public string? O_Cung { get; set; }
    public string? KichThuocManHinh { get; set; }
    public string? CongNgheManHinh { get; set; }
    public string? Pin { get; set; }

    public int DanhMucId { get; set; }
    public virtual DanhMuc? DanhMuc { get; set; }
}
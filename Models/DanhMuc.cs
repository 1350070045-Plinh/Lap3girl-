using System.Collections.Generic;

namespace Lap3girl.Models;

public class DanhMuc
{
    public int Id { get; set; }

    public string TenDanhMuc { get; set; } = string.Empty;

    public string? HinhAnh { get; set; }

    public virtual ICollection<SanPham> SanPhams { get; set; } = new List<SanPham>();
}



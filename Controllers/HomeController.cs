using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Lap3girl.Models;
using Lap3girl.Data;

namespace Lap3girl.Controllers;

public class HomeController : Controller
{
    private readonly ApplicationDbContext _context;

    public HomeController(ApplicationDbContext context)
    {
        _context = context;
    }

    // 1. TRANG GIỚI THIỆU: Chỉ hiện Banner lớn
    public IActionResult Index()
    {
        return View();
    }

    // 2. TRANG CHỦ SẢN PHẨM: Hiện tất cả sản phẩm
 public async Task<IActionResult> Shop()
 {
    // Bước 1: Kiểm tra kết nối trước để tránh lỗi Timeout
    if (!await _context.Database.CanConnectAsync())
    {
        return Content("Không thể kết nối đến SQL Server, má kiểm tra lại service nhé!");
    }

    // Bước 2: Lấy dữ liệu (Chỉ khai báo MỘT LẦN duy nhất)
    // Tôi thêm .Include(s => s.DanhMuc) để trang Shop hiện được tên hãng laptop cho đẹp nhé má
    var listSanPham = await _context.SanPhams.Include(s => s.DanhMuc).ToListAsync();
    
    // Bước 3: Kiểm tra danh sách trống
    if (listSanPham == null || !listSanPham.Any())
    {
        ViewBag.Message = "Hiện chưa có sản phẩm nào.";
    }

    // Bước 4: Trả về View
    return View(listSanPham);
 }

    // 3. CHI TIẾT SẢN PHẨM (Đã sửa lỗi khai báo trùng tên biến)
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        // Chỉ khai báo biến sanPham MỘT LẦN duy nhất
        var sanPham = await _context.SanPhams
            .Include(s => s.DanhMuc)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (sanPham == null) return NotFound();
        
        return View(sanPham);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
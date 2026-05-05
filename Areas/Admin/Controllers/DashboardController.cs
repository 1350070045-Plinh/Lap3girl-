using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Lap3girl.Data;
using Lap3girl.Models;
using Microsoft.AspNetCore.Authorization;

namespace Lap3girl.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(AuthenticationSchemes = "AdminAuth")]
public class DashboardController : Controller
{
    private readonly ApplicationDbContext _context;

    public DashboardController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var viewModel = new AdminDashboardViewModel
        {
            SanPhams = await _context.SanPhams.Include(s => s.DanhMuc).Take(5).ToListAsync(), // Lấy 5 cái mới nhất
            DanhMucs = await _context.DanhMucs.ToListAsync(),
            DonHangs = await _context.DonHangs.OrderByDescending(d => d.NgayDatHang).Take(5).ToListAsync()
        };
        return View(viewModel);
    }
}
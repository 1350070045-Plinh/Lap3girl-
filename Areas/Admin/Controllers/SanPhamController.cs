using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Lap3girl.Data;
using Lap3girl.Models;

namespace Lap3girl.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class SanPhamController : Controller
    {
        private readonly ApplicationDbContext _context;

        public SanPhamController(ApplicationDbContext context)
        {
            _context = context;
        }

        // 1. Danh sách sản phẩm
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.SanPhams.Include(s => s.DanhMuc);
            return View(await applicationDbContext.ToListAsync());
        }

        // 2. GET: Tạo mới
        public IActionResult Create()
        {
            ViewBag.DanhMucId = new SelectList(_context.DanhMucs, "Id", "TenDanhMuc");
            return View();
        }

        // 3. POST: Tạo mới (Xử lý Up ảnh ở đây)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(SanPham sanPham, IFormFile fileAnh)
        {
            if (ModelState.IsValid)
            {
                if (fileAnh != null && fileAnh.Length > 0)
                {
                    // Lưu file vào wwwroot/images
                    string fileName = Guid.NewGuid().ToString() + Path.GetExtension(fileAnh.FileName);
                    string uploadDir = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images");
                    string filePath = Path.Combine(uploadDir, fileName);

                    if (!Directory.Exists(uploadDir)) Directory.CreateDirectory(uploadDir);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await fileAnh.CopyToAsync(stream);
                    }

                    // Lưu đường dẫn vào DB
                    sanPham.HinhAnh = "images/" + fileName;
                }

                _context.Add(sanPham);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewBag.DanhMucId = new SelectList(_context.DanhMucs, "Id", "TenDanhMuc", sanPham.DanhMucId);
            return View(sanPham);
        }

        // 4. GET: Edit
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var sanPham = await _context.SanPhams.FindAsync(id);
            if (sanPham == null) return NotFound();

            ViewBag.DanhMucId = new SelectList(_context.DanhMucs, "Id", "TenDanhMuc", sanPham.DanhMucId);
            return View(sanPham);
        }

        // 5. POST: Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, SanPham sanPham, IFormFile fileAnh)
        {
            if (id != sanPham.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    if (fileAnh != null && fileAnh.Length > 0)
                    {
                        string fileName = Guid.NewGuid().ToString() + Path.GetExtension(fileAnh.FileName);
                        string filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images", fileName);

                        using (var stream = new FileStream(filePath, FileMode.Create))
                        {
                            await fileAnh.CopyToAsync(stream);
                        }
                        sanPham.HinhAnh = "images/" + fileName;
                    }
                    
                    _context.Update(sanPham);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!SanPhamExists(sanPham.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            ViewBag.DanhMucId = new SelectList(_context.DanhMucs, "Id", "TenDanhMuc", sanPham.DanhMucId);
            return View(sanPham);
        }

        // 6. GET: Delete
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var sanPham = await _context.SanPhams
                .Include(s => s.DanhMuc)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (sanPham == null) return NotFound();

            return View(sanPham);
        }

        // 7. POST: Delete
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var sanPham = await _context.SanPhams.FindAsync(id);
            if (sanPham != null)
            {
                _context.SanPhams.Remove(sanPham);
            }
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool SanPhamExists(int id)
        {
            return _context.SanPhams.Any(e => e.Id == id);
        }
    }
}
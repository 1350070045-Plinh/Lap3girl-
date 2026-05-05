using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Lap3girl.Data;
using Lap3girl.Models;
using Lap3girl.Extensions;
using Newtonsoft.Json;

namespace Lap3girl.Controllers
{
    public class CartController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CartController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var cart = GetCartItems();
            return View(cart);
        }

        public async Task<IActionResult> AddToCart(int id)
        {
            var product = await _context.SanPhams.FindAsync(id);
            if (product == null) return NotFound();

            var cart = GetCartItems();
            var item = cart.FirstOrDefault(p => p.SanPhamId == id);

            if (item == null) 
            {
                cart.Add(new MatHangTrongGioHang
                {
                    SanPhamId = product.Id,
                    TenSanPham = product.TenSanPham,
                    Gia = product.GiaBan,
                    SoLuong = 1,
                    HinhAnh = product.HinhAnh
                });
            } 
            else 
            {
                item.SoLuong++;
            }

            SaveCartSession(cart);
            return RedirectToAction("Index");
        }

        public IActionResult RemoveFromCart(int id)
        {
            var cart = GetCartItems();
            var item = cart.FirstOrDefault(p => p.SanPhamId == id);
            
            if (item != null) {
                cart.Remove(item);
            }
            
            SaveCartSession(cart);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Checkout()
        {
            var cart = GetCartItems();
            if (cart.Count == 0) return RedirectToAction("Index");

            ViewBag.Total = cart.Sum(s => s.Gia * s.SoLuong);
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Checkout(string HoTen, string SoDienThoai, string DiaChi)
        {
            var cart = GetCartItems();
            if (cart.Count == 0) return RedirectToAction("Index");

            var donHang = new DonHang
            {
                NgayDatHang = DateTime.Now,
                HoTen = HoTen,
                SoDienThoai = SoDienThoai,
                DiaChi = DiaChi,
                TongTien = cart.Sum(s => s.Gia * s.SoLuong),
                TrangThai = "Chờ xác nhận",
                NguoiDungId = 1 
            };

            _context.DonHangs.Add(donHang);
            await _context.SaveChangesAsync();

            foreach (var item in cart)
            {
                var chiTiet = new ChiTietDonHang
                {
                    DonHangId = donHang.Id,
                    SanPhamId = item.SanPhamId,
                    // SỬA Ở ĐÂY: Dùng tên biến khớp với Model và View Admin
                    SoLuongMua = item.SoLuong, 
                    GiaTaiThoiDiemMua = item.Gia
                };
                _context.ChiTietDonHangs.Add(chiTiet);
            }
            await _context.SaveChangesAsync();

            HttpContext.Session.Remove("GioHang");

            return RedirectToAction("OrderSuccess"); 
        }

        public IActionResult OrderSuccess()
        {
            return View();
        }

        private List<MatHangTrongGioHang> GetCartItems()
        {
            return HttpContext.Session.Get<List<MatHangTrongGioHang>>("GioHang") ?? new List<MatHangTrongGioHang>();
        }

        private void SaveCartSession(List<MatHangTrongGioHang> cart)
        {
            HttpContext.Session.Set("GioHang", cart);
        }
    }
}
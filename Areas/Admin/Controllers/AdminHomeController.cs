using Microsoft.AspNetCore.Mvc;
using Lap3girl.Models;
using Lap3girl.Data;
namespace Lap3girl.Areas.Admin.Controllers
{
    [Area("Admin")] // Cực kỳ quan trọng: Để định danh đây là Area Admin
    public class AdminHomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
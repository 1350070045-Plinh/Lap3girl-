using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;

[Area("Admin")]
public class AccountController : Controller
{
    [HttpGet]
    public IActionResult Login() => View();

    [HttpPost]
    public async Task<IActionResult> Login(string username, string password)
    {
        // Ví dụ đăng nhập đơn giản (bạn nên thay bằng kiểm tra DB)
        if (username == "admin" && password == "220806Admin")
        {
            var claims = new List<Claim> { new Claim(ClaimTypes.Name, username) };
            var identity = new ClaimsIdentity(claims, "AdminAuth");
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync("AdminAuth", principal);
            return RedirectToAction("Index", "Dashboard");
        }
        
        ViewBag.Error = "Sai tài khoản hoặc mật khẩu!";
        return View();
    }

    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync("AdminAuth");
        return RedirectToAction("Login");
    }
}
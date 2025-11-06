using EF_Project03.Services;
using Microsoft.AspNetCore.Mvc;

namespace EF_Project03.Controllers
{
    public class AuthController : Controller
    {
        private readonly AuthService _authService;

        public AuthController(AuthService authService)
        {
            _authService = authService;
        }

        [HttpGet("Login")]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost("Login")]
        public IActionResult Login(string username, string password)
        {
            var user = _authService.Login(username, password);

            if (user != null)
            {
                HttpContext.Session.SetString("username", user.Username);
                return RedirectToAction("Index", "Admin", new { area = "Admin" });
            }

            ViewBag.Error = "Tên đăng nhập hoặc mật khẩu sai!";
            return View();
        }

        // ✅ Chức năng Đăng xuất và Xóa cache
        [HttpGet]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login", "Auth");
        }
    }
}

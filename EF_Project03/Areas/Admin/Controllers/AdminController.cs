using EF_Project03.Attributes;
using Microsoft.AspNetCore.Mvc;

namespace EF_Project03.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Route("Admin")]
    [AdminAuth]

    public class AdminController : Controller
    {
        [HttpGet("")]
        public IActionResult Index()
        {
            ViewData["Title"] = "Trang Admin";
            return View();
        }
    }
}

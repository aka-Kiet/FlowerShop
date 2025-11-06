using EF_Project03.Models;
using EF_Project03.Services;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace EF_Project03.Controllers
{
    [Route("")]
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ProductService _service;

        public HomeController(ILogger<HomeController> logger, ProductService service)
        {
            _logger = logger;
            _service = service;
        }

        [HttpGet("")]
        public IActionResult Index()
        {
            ViewData["Title"] = "Trang chủ";
            ViewData["PageName"] = "Home";
            var products = _service.GetAllProduct();

            return View(products);
        }

        [HttpGet("Contact")]
        public IActionResult Contact()
        {
            ViewData["Title"] = "Liên hệ";
            ViewData["PageName"] = "Contact";

            return View();
        }

        [HttpGet("About")]
        public IActionResult About()
        {
            ViewData["Title"] = "Giới thiệu";
            ViewData["PageName"] = "About";

            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
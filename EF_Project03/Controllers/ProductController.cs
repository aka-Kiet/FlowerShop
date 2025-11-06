using Microsoft.AspNetCore.Mvc;

namespace EF_Project03.Controllers
{
    [Route("Products")]
    public class ProductController : Controller
    {
        [HttpGet("")]
        public IActionResult Index()
        {
            ViewData["Title"] = "Sản phẩm";
            ViewData["PageName"] = "Product";
            return View();
        }

        [HttpGet("{id}")]
        public IActionResult Detail(int id)
        {
            ViewData["Title"] = "Chi tiết sản phẩm";
            ViewData["PageName"] = "Product";
            ViewData["ProductId"] = id;
            return View();
        }
    }
}

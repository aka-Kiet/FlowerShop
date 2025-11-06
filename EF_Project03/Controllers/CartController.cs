using Microsoft.AspNetCore.Mvc;

namespace EF_Project03.Controllers
{
    [Route("Cart")]
    public class CartController : Controller
    {
        [HttpGet("")]
        public IActionResult Index()
        {
            ViewData["Title"] = "Giỏ hàng";
            ViewData["PageName"] = "Cart";
            return View();
        }
    }
}

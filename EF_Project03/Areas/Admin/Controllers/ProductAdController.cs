using EF_Project03.Attributes;
using EF_Project03.Models;
using EF_Project03.Services;
using Microsoft.AspNetCore.Mvc;

namespace EF_Project03.Areas.Admin.Controllers
{
    [Area("Admin")]
    [AdminAuth]
    [Route("Admin")]
    public class ProductAdController : Controller
    {
        private readonly ProductService _service;
        private readonly IWebHostEnvironment _env;
        public ProductAdController(ProductService service, IWebHostEnvironment env)
        {
            _service = service;
            _env = env;
        }

        // ----- Hiển thị danh sách -----
        [HttpGet("Products")]
        public IActionResult Index()
        {
            var products = _service.GetAllProduct();
            return View(products);
        }

        // ----- Form thêm sản phẩm -----
        [HttpGet("Products/Create")]
        public IActionResult Create()
        {
            
            return View();
        }

        // ----- Xử lý khi bấm "Lưu" -----
        [HttpPost("Products/Create")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Product product, List<IFormFile> files)
        {
            if (!ModelState.IsValid) return View(product);

            // Khởi tạo danh sách để lưu đường dẫn tương đối của các ảnh đã upload Ví dụ: img/product/202510271200001.jpg
            var imageUrls = new List<string>();

            // Kiểm tra có file nào được chọn không
            if (files?.Count > 0)
            {
                // Tạo đường dẫn thư mục lưu ảnh wwwroot/img/product
                var folder = Path.Combine(_env.WebRootPath, "img", "product");
                // Tạo thư mục nếu chưa tồn tại
                Directory.CreateDirectory(folder);

                foreach (var file in files)
                {
                    // Bỏ qua file rỗng (người dùng chọn file nhưng không có nội dung)
                    if (file.Length == 0) continue;

                    // Lấy phần mở rộng của file gốc
                    var ext = Path.GetExtension(file.FileName);

                    // Tạo tên file duy nhất theo thời gian Ví dụ: 20251027120000123.png
                    var name = $"{DateTime.Now:yyyyMMddHHmmssfff}{ext}";

                    // Ghép đường dẫn đầy đủ để lưu file
                    var path = Path.Combine(folder, name);

                    using (var stream = new FileStream(path, FileMode.Create))
                        await file.CopyToAsync(stream);


                    // Thêm đường dẫn tương đối vào danh sách
                    imageUrls.Add($"img/product/{name}".Replace("\\", "/"));
                }
            }

            // Gọi service để lưu sản phẩm + danh sách ảnh vào DB
            await _service.AddAsync(product, imageUrls);

            // Lưu thông báo thành công vào TempData
            TempData["Success"] = "Thêm thành công!";

            // Chuyển hướng về danh sách sản phẩm
            return RedirectToAction("Index");
        }
    }
}



using EF_Project03.Data;
using EF_Project03.Models;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace EF_Project03.Services
{
    public class ProductService
    {
        private readonly AppDbContext _context;

        public ProductService(AppDbContext context)
        {
            _context = context;
        }

        public List<Product> GetAllProduct()
        {
            return _context.Products.ToList();
        }


        public async Task AddAsync(Product product, List<string> imageUrls)
        {
            product.HinhAnh = JsonSerializer.Serialize(imageUrls); // ["img/1.jpg", "img/2.jpg"]
            _context.Products.Add(product);
            await _context.SaveChangesAsync();
        }

    }
}

using EF_Project03.Models;
using Microsoft.EntityFrameworkCore;


namespace EF_Project03.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        //Khai báo bảng
        public DbSet<Product> Products { get; set; }
        public DbSet<User> Users { get; set; }

    }
}

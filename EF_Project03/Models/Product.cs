using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EF_Project03.Models
{
    public class Product
    {
        [Key]
        public int MaSP { get; set; }

        [Required, StringLength(200)]
        public string TenSP { get; set; } = null!;

        public int SoLuong { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Gia { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal GiaKM { get; set; }

        [StringLength(1000)]
        public string? MoTa { get; set; }

        public string? MaDanhMuc { get; set; }

        // Lưu danh sách ảnh dưới dạng JSON: ["img/product/1.jpg", "img/product/2.jpg"]
        public string? HinhAnh { get; set; }
    }
}

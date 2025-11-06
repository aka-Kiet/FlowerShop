using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EF_Project03.Models
{
    public class ProductImage
    {
        [Key] public int Id { get; set; }
        public int ProductId { get; set; }
        public string Url { get; set; } = null!;

        [ForeignKey("ProductId")]
        public virtual Product Product { get; set; } = null!;
    }
}

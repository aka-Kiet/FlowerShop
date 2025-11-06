using System.ComponentModel.DataAnnotations;

namespace EF_Project03.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string Username { get; set; }

        [Required]
        [MaxLength(100)]
        public string Password { get; set; }

        [MaxLength(20)]
        public string Role { get; set; } = "admin"; // mặc định là admin
    }
}

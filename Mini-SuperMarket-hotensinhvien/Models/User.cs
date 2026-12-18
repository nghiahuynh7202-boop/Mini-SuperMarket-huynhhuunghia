using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiniSupermarket.API.Models
{
    [Table("Users")]
    public class User
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int UserId { get; set; }

        [Required(ErrorMessage = "Tên tài khoản không được để trống!")]
        [StringLength(50)]
        public string Username { get; set; } = string.Empty;

        // Chuỗi băm BCrypt (60 ký tự), KHÔNG lưu mật khẩu thô
        [Required]
        [StringLength(100)]
        public string PasswordHash { get; set; } = string.Empty;

        [Required(ErrorMessage = "Họ tên không được để trống!")]
        [StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        // Admin, Cashier, Warehouse
        [Required]
        [StringLength(50)]
        public string Role { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;
    }
}
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiniSupermarket.API.Models
{
    // Thực thể hóa đơn bán lẻ, ánh xạ bảng [Orders]
    [Table("Orders")]
    public class Order
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int OrderId { get; set; }

        // Mã hóa đơn in trên bill (VD: HD20261201-001), duy nhất
        [Required]
        [StringLength(50)]
        public string OrderCode { get; set; } = string.Empty;

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        // Khóa ngoại tới Customers
        [Required]
        public int CustomerId { get; set; }

        // Tài khoản thu ngân lập hóa đơn
        [Required]
        [StringLength(50)]
        public string CashierUsername { get; set; } = string.Empty;

        public int TotalItems { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal FinalAmount { get; set; }

        public int RewardPoints { get; set; } = 0;

        [ForeignKey(nameof(CustomerId))]
        public virtual Customer? Customer { get; set; }

        public virtual ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();
    }
}
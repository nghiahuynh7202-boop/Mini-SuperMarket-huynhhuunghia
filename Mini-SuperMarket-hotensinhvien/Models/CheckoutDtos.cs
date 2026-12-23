// Họ tên sinh viên: Huỳnh Hữu Nghĩa
// Mã sinh viên: 2124110154
// Ngày tạo: 24/12/2026
// Buổi 5 - Tiết 5: DTO nhận giỏ hàng từ máy POS
namespace MiniSupermarket.API.Models
{
    // Một dòng sản phẩm trong giỏ hàng
    public class CartItemCheckoutDto
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }

    // Yêu cầu thanh toán
    public class CheckoutRequestDto
    {
        public string CashierUsername { get; set; } = string.Empty;

        // Khách vãng lai truyền CustomerId = 15
        public int CustomerId { get; set; }

        public List<CartItemCheckoutDto> Items { get; set; } = new();
    }
}

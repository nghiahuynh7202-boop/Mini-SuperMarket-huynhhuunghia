namespace MiniSupermarket.WinForms
{
    // Dòng trong giỏ hàng (FormPOS)
    public class CartItemDto
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
        public int Stock { get; set; } // tồn kho lúc tra mã, để chặn bán quá
        public decimal TotalPrice => UnitPrice * Quantity;
    }

    // Sản phẩm (FormPOS, FormProductManagement)
    public class ProductDto
    {
        public int ProductId { get; set; }
        public string Barcode { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
        public int CategoryId { get; set; }
    }

    // Nhóm hàng (FormProductManagement)
  

    // Tài khoản (FormUserManagement)
    public class UserDto
    {
        public int UserId { get; set; }
        public string Username { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public bool IsActive { get; set; }
    }
}
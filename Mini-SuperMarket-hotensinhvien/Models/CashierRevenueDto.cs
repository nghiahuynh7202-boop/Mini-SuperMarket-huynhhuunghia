// Họ tên sinh viên: Huỳnh Hữu Nghĩa
// Mã sinh viên: 2124110154
// Ngày tạo: 24/12/2026
// Buổi 5 - Tiết 3: DTO hứng dữ liệu từ các Stored Procedure báo cáo
namespace MiniSupermarket.API.Models
{
    // Kết quả sp_GetRevenueByCashier
    public class CashierRevenueDto
    {
        public string CashierUsername { get; set; } = string.Empty;
        public int TotalOrders { get; set; }
        public decimal TotalRevenue { get; set; }
        public int TotalPointsAwarded { get; set; }
    }

    // Kết quả sp_GetRevenueByDateRange (bài tập 3.1)
    public class DateRangeRevenueDto
    {
        public string CashierUsername { get; set; } = string.Empty;
        public int TotalOrders { get; set; }
        public decimal TotalRevenue { get; set; }
    }

    // Kết quả sp_GetTop5SellingProducts (bài tập 3.2)
    public class TopSellingProductDto
    {
        public int ProductId { get; set; }
        public string Barcode { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public int TotalQuantitySold { get; set; }
        public decimal TotalRevenue { get; set; }
    }
}

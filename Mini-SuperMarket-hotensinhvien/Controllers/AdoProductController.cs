// Họ tên sinh viên: Huỳnh Hữu Nghĩa
// Mã sinh viên: 2124110154
// Ngày tạo: 24/12/2026
// Buổi 5 - Tiết 2: ADO.NET thuần - tra cứu mã vạch (SqlDataReader) và mô hình ngắt kết nối (DataTable)
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;

namespace MiniSupermarket.API.Controllers
{
    // DTO tra cứu sản phẩm cho quầy POS
    public class ProductLookupDto
    {
        public int ProductId { get; set; }
        public string Barcode { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
    }

    // DTO đếm số sản phẩm theo nhóm hàng (bài tập 2.2)
    public class CategoryProductCountDto
    {
        public int CategoryId { get; set; }
        public int Total { get; set; }
    }

    [Route("api/ado-products")]
    [ApiController]
    [Authorize]
    public class AdoProductController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        public AdoProductController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        // THAO TÁC 1: Tra cứu theo mã vạch - Connected Mode (GET /api/ado-products/barcode/{barcode})
        [HttpGet("barcode/{barcode}")]
        public async Task<IActionResult> GetProductByBarcode(string barcode)
        {
            if (string.IsNullOrWhiteSpace(barcode))
            {
                return BadRequest(new { message = "Mã vạch không được để trống!" });
            }

            string connectionString = _configuration.GetConnectionString("DefaultConnection")!;

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = @"SELECT ProductId, Barcode, ProductName, Price, StockQuantity
                                 FROM Products
                                 WHERE Barcode = @Barcode";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    // Tham số hóa để chống SQL Injection
                    command.Parameters.AddWithValue("@Barcode", barcode.Trim());

                    try
                    {
                        await connection.OpenAsync();
                        using (SqlDataReader reader = await command.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                return Ok(MapProduct(column => reader[column]));
                            }
                        }
                    }
                    catch (SqlException ex)
                    {
                        return StatusCode(500, new { message = "Lỗi truy vấn SQL: " + ex.Message });
                    }
                }
            }

            return NotFound(new { message = $"Không tìm thấy sản phẩm có mã vạch: {barcode}" });
        }

        // THAO TÁC 2: Tải danh sách lưu đệm - Disconnected Mode (GET /api/ado-products/disconnected-cache)
        [HttpGet("disconnected-cache")]
        public async Task<IActionResult> GetProductsDisconnected()
        {
            string connectionString = _configuration.GetConnectionString("DefaultConnection")!;
            DataTable productTable = new DataTable("CachedProducts");

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = @"SELECT ProductId, Barcode, ProductName, Price, StockQuantity
                                 FROM Products
                                 ORDER BY ProductId ASC";

                using (SqlCommand command = new SqlCommand(query, connection))
                using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                {
                    // Fill() tự mở kết nối, đổ dữ liệu rồi tự đóng.
                    // DataAdapter không có FillAsync nên chạy trên luồng nền.
                    await Task.Run(() => adapter.Fill(productTable));
                }
            }

            // Từ đây chỉ làm việc trên RAM, không còn kết nối CSDL
            var resultList = new List<ProductLookupDto>();
            foreach (DataRow row in productTable.Rows)
            {
                resultList.Add(MapProduct(column => row[column]));
            }

            return Ok(new
            {
                totalLoaded = productTable.Rows.Count,
                cachedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                data = resultList
            });
        }

        // Bài tập 2.1: Sản phẩm tồn kho từ minStock trở xuống (GET /api/ado-products/filter-stock?minStock=50)
        [HttpGet("filter-stock")]
        public async Task<IActionResult> FilterByStock([FromQuery] int minStock = 50)
        {
            string connectionString = _configuration.GetConnectionString("DefaultConnection")!;
            var resultList = new List<ProductLookupDto>();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = @"SELECT ProductId, Barcode, ProductName, Price, StockQuantity
                                 FROM Products
                                 WHERE StockQuantity <= @MinStock
                                 ORDER BY StockQuantity ASC";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@MinStock", minStock);
                    await connection.OpenAsync();
                    using (SqlDataReader reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            resultList.Add(MapProduct(column => reader[column]));
                        }
                    }
                }
            }

            return Ok(resultList);
        }

        // Bài tập 2.2: Đếm sản phẩm theo nhóm hàng bằng DataTable (GET /api/ado-products/count-by-category)
        [HttpGet("count-by-category")]
        public async Task<IActionResult> CountByCategory()
        {
            string connectionString = _configuration.GetConnectionString("DefaultConnection")!;
            DataTable table = new DataTable("CategoryCounts");

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "SELECT CategoryId, COUNT(*) AS Total FROM Products GROUP BY CategoryId";

                using (SqlCommand command = new SqlCommand(query, connection))
                using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                {
                    await Task.Run(() => adapter.Fill(table));
                }
            }

            var resultList = new List<CategoryProductCountDto>();
            foreach (DataRow row in table.Rows)
            {
                resultList.Add(new CategoryProductCountDto
                {
                    CategoryId = Convert.ToInt32(row["CategoryId"]),
                    Total = Convert.ToInt32(row["Total"])
                });
            }

            return Ok(resultList);
        }

        // Dùng chung cho SqlDataReader và DataRow: cả hai đều đọc giá trị theo tên cột
        private static ProductLookupDto MapProduct(Func<string, object> column)
        {
            return new ProductLookupDto
            {
                ProductId = Convert.ToInt32(column("ProductId")),
                Barcode = column("Barcode").ToString() ?? string.Empty,
                ProductName = column("ProductName").ToString() ?? string.Empty,
                Price = Convert.ToDecimal(column("Price")),
                StockQuantity = Convert.ToInt32(column("StockQuantity"))
            };
        }
    }
}

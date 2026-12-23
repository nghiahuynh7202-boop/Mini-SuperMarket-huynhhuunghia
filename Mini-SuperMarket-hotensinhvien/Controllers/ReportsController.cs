// Họ tên sinh viên: Huỳnh Hữu Nghĩa
// Mã sinh viên: 2124110154
// Ngày tạo: 24/12/2026
// Buổi 5 - Tiết 3: Gọi Stored Procedure xuất báo cáo doanh thu bằng SqlDataReader
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using MiniSupermarket.API.Models;
using System.Data;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")] // Định tuyến cơ sở: /api/reports
    [ApiController]
    [Authorize(Roles = "Admin")] // Số liệu doanh thu chỉ Admin được xem
    public class ReportsController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        public ReportsController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        // GET /api/reports/revenue-by-cashier
        [HttpGet("revenue-by-cashier")]
        public async Task<IActionResult> GetRevenueByCashier()
        {
            var reportList = new List<CashierRevenueDto>();
            string connectionString = _configuration.GetConnectionString("DefaultConnection")!;

            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand("sp_GetRevenueByCashier", connection))
            {
                // Báo cho ADO.NET biết CommandText là tên thủ tục, không phải câu SQL
                command.CommandType = CommandType.StoredProcedure;

                try
                {
                    await connection.OpenAsync();
                    using (SqlDataReader reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            reportList.Add(new CashierRevenueDto
                            {
                                CashierUsername = reader["CashierUsername"].ToString() ?? string.Empty,
                                TotalOrders = Convert.ToInt32(reader["TotalOrders"]),
                                TotalRevenue = Convert.ToDecimal(reader["TotalRevenue"]),
                                TotalPointsAwarded = reader["TotalPointsAwarded"] != DBNull.Value
                                    ? Convert.ToInt32(reader["TotalPointsAwarded"])
                                    : 0
                            });
                        }
                    }
                }
                catch (SqlException ex)
                {
                    return StatusCode(500, new
                    {
                        success = false,
                        message = "Lỗi thực thi Stored Procedure trên SQL Server: " + ex.Message
                    });
                }
            }

            return Ok(new
            {
                success = true,
                generatedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                totalCashiers = reportList.Count,
                grandTotalRevenue = reportList.Sum(x => x.TotalRevenue),
                data = reportList
            });
        }

        // Bài tập 3.1: GET /api/reports/revenue-by-date-range?fromDate=2026-12-01&toDate=2026-12-31
        [HttpGet("revenue-by-date-range")]
        public async Task<IActionResult> GetRevenueByDateRange([FromQuery] DateTime? fromDate, [FromQuery] DateTime? toDate)
        {
            if (fromDate == null || toDate == null || fromDate > toDate
                || fromDate.Value.Year < 1753 || toDate.Value.Year > 9998) // ngoài khoảng DATETIME chứa được
            {
                return BadRequest(new { message = "Cần nhập fromDate và toDate, fromDate không được lớn hơn toDate!" });
            }

            // Nhập toDate không kèm giờ thì tính đến hết ngày đó (trừ 3ms là độ chính xác của DATETIME)
            DateTime to = toDate.Value.TimeOfDay == TimeSpan.Zero
                ? toDate.Value.AddDays(1).AddMilliseconds(-3)
                : toDate.Value;

            var reportList = new List<DateRangeRevenueDto>();
            string connectionString = _configuration.GetConnectionString("DefaultConnection")!;

            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand("sp_GetRevenueByDateRange", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@FromDate", fromDate.Value);
                command.Parameters.AddWithValue("@ToDate", to);

                try
                {
                    await connection.OpenAsync();
                    using (SqlDataReader reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            reportList.Add(new DateRangeRevenueDto
                            {
                                CashierUsername = reader["CashierUsername"].ToString() ?? string.Empty,
                                TotalOrders = Convert.ToInt32(reader["TotalOrders"]),
                                TotalRevenue = Convert.ToDecimal(reader["TotalRevenue"])
                            });
                        }
                    }
                }
                catch (SqlException ex)
                {
                    return StatusCode(500, new
                    {
                        success = false,
                        message = "Lỗi thực thi Stored Procedure trên SQL Server: " + ex.Message
                    });
                }
            }

            return Ok(new
            {
                success = true,
                grandTotalRevenue = reportList.Sum(x => x.TotalRevenue),
                data = reportList
            });
        }

        // Bài tập 3.2: GET /api/reports/top-selling-products (cho Dashboard Admin)
        [HttpGet("top-selling-products")]
        public async Task<IActionResult> GetTopSellingProducts()
        {
            var reportList = new List<TopSellingProductDto>();
            string connectionString = _configuration.GetConnectionString("DefaultConnection")!;

            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand("sp_GetTop5SellingProducts", connection))
            {
                command.CommandType = CommandType.StoredProcedure;

                try
                {
                    await connection.OpenAsync();
                    using (SqlDataReader reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            reportList.Add(new TopSellingProductDto
                            {
                                ProductId = Convert.ToInt32(reader["ProductId"]),
                                Barcode = reader["Barcode"].ToString() ?? string.Empty,
                                ProductName = reader["ProductName"].ToString() ?? string.Empty,
                                TotalQuantitySold = Convert.ToInt32(reader["TotalQuantitySold"]),
                                TotalRevenue = Convert.ToDecimal(reader["TotalRevenue"])
                            });
                        }
                    }
                }
                catch (SqlException ex)
                {
                    return StatusCode(500, new
                    {
                        success = false,
                        message = "Lỗi thực thi Stored Procedure trên SQL Server: " + ex.Message
                    });
                }
            }

            return Ok(new { success = true, data = reportList });
        }
    }
}

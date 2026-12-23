// Họ tên sinh viên: Huỳnh Hữu Nghĩa
// Mã sinh viên: 2124110154
// Ngày tạo: 24/12/2026
// Buổi 5 - Tiết 5: Thanh toán POS và hủy đơn, mỗi thao tác nằm trọn trong một SqlTransaction (ACID)
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")] // Định tuyến cơ sở: /api/checkout
    [ApiController]
    [Authorize]
    public class CheckoutController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        public CheckoutController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        // POST /api/checkout: tạo hóa đơn, lưu chi tiết, trừ kho, cộng điểm
        [HttpPost]
        [Authorize(Roles = "Admin,Cashier")]
        public async Task<IActionResult> ProcessCheckout([FromBody] CheckoutRequestDto request)
        {
            if (request.Items == null || request.Items.Count == 0)
            {
                return BadRequest(new { message = "Giỏ hàng rỗng, không thể tiến hành thanh toán!" });
            }
            if (string.IsNullOrWhiteSpace(request.CashierUsername))
            {
                return BadRequest(new { message = "Thiếu thông tin tài khoản thu ngân lập hóa đơn!" });
            }
            // Số lượng âm sẽ làm tăng tồn kho, nên chặn ngay từ đầu
            if (request.Items.Any(i => i.Quantity <= 0 || i.UnitPrice < 0))
            {
                return BadRequest(new { message = "Số lượng phải lớn hơn 0 và đơn giá không được âm!" });
            }

            string connectionString = _configuration.GetConnectionString("DefaultConnection")!;

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                await connection.OpenAsync();
                using (SqlTransaction transaction = (SqlTransaction)await connection.BeginTransactionAsync())
                {
                    try
                    {
                        decimal finalAmount = request.Items.Sum(i => i.Quantity * i.UnitPrice);
                        int totalItems = request.Items.Sum(i => i.Quantity);
                        int rewardPoints = (int)(finalAmount / 10000); // 10.000đ = 1 điểm
                        string orderCode = $"HD-{DateTime.Now:yyyyMMdd}-{Guid.NewGuid().ToString().Substring(0, 4).ToUpper()}";

                        // BƯỚC 1: Tạo hóa đơn, OUTPUT INSERTED.OrderId trả về khóa chính vừa sinh
                        string insertOrderSql = @"
                            INSERT INTO Orders (OrderCode, CreatedDate, CashierUsername, CustomerId, TotalItems, FinalAmount, RewardPoints)
                            OUTPUT INSERTED.OrderId
                            VALUES (@OrderCode, GETDATE(), @CashierUsername, @CustomerId, @TotalItems, @FinalAmount, @RewardPoints)";

                        int orderId;
                        using (SqlCommand cmdOrder = new SqlCommand(insertOrderSql, connection, transaction))
                        {
                            cmdOrder.Parameters.AddWithValue("@OrderCode", orderCode);
                            cmdOrder.Parameters.AddWithValue("@CashierUsername", request.CashierUsername.Trim());
                            cmdOrder.Parameters.AddWithValue("@CustomerId", request.CustomerId);
                            cmdOrder.Parameters.AddWithValue("@TotalItems", totalItems);
                            cmdOrder.Parameters.AddWithValue("@FinalAmount", finalAmount);
                            cmdOrder.Parameters.AddWithValue("@RewardPoints", rewardPoints);
                            orderId = Convert.ToInt32(await cmdOrder.ExecuteScalarAsync());
                        }

                        // BƯỚC 2 & 3: Với từng món: kiểm tra tồn, lưu chi tiết, trừ kho
                        foreach (var item in request.Items)
                        {
                            string checkStockSql = "SELECT StockQuantity, ProductName FROM Products WHERE ProductId = @ProductId";
                            int currentStock;
                            string productName;
                            using (SqlCommand cmdCheck = new SqlCommand(checkStockSql, connection, transaction))
                            {
                                cmdCheck.Parameters.AddWithValue("@ProductId", item.ProductId);
                                using (SqlDataReader reader = await cmdCheck.ExecuteReaderAsync())
                                {
                                    if (!await reader.ReadAsync())
                                    {
                                        throw new InvalidOperationException($"Không tìm thấy sản phẩm có ID: {item.ProductId}");
                                    }
                                    currentStock = Convert.ToInt32(reader["StockQuantity"]);
                                    productName = reader["ProductName"].ToString() ?? string.Empty;
                                }
                            }

                            string shortageMessage =
                                $"Sản phẩm '{productName}' (ID: {item.ProductId}) không đủ tồn kho! " +
                                $"(Tồn kho thực tế: {currentStock}, Số lượng yêu cầu mua: {item.Quantity})";

                            if (currentStock < item.Quantity)
                            {
                                throw new InvalidOperationException(shortageMessage);
                            }

                            string insertDetailSql = @"
                                INSERT INTO OrderDetails (OrderId, ProductId, Quantity, UnitPrice, LineTotal)
                                VALUES (@OrderId, @ProductId, @Quantity, @UnitPrice, @LineTotal)";
                            using (SqlCommand cmdDetail = new SqlCommand(insertDetailSql, connection, transaction))
                            {
                                cmdDetail.Parameters.AddWithValue("@OrderId", orderId);
                                cmdDetail.Parameters.AddWithValue("@ProductId", item.ProductId);
                                cmdDetail.Parameters.AddWithValue("@Quantity", item.Quantity);
                                cmdDetail.Parameters.AddWithValue("@UnitPrice", item.UnitPrice);
                                cmdDetail.Parameters.AddWithValue("@LineTotal", item.Quantity * item.UnitPrice);
                                await cmdDetail.ExecuteNonQueryAsync();
                            }

                            // Điều kiện StockQuantity >= @Qty chặn bán âm kho khi hai quầy bán cùng lúc
                            string updateStockSql = @"
                                UPDATE Products
                                SET StockQuantity = StockQuantity - @Qty
                                WHERE ProductId = @ProductId AND StockQuantity >= @Qty";
                            using (SqlCommand cmdStock = new SqlCommand(updateStockSql, connection, transaction))
                            {
                                cmdStock.Parameters.AddWithValue("@Qty", item.Quantity);
                                cmdStock.Parameters.AddWithValue("@ProductId", item.ProductId);
                                if (await cmdStock.ExecuteNonQueryAsync() == 0)
                                {
                                    throw new InvalidOperationException(shortageMessage);
                                }
                            }
                        }

                        // BƯỚC 4: Cộng điểm thưởng cho khách hàng
                        if (rewardPoints > 0)
                        {
                            string updatePointsSql = @"
                                UPDATE Customers
                                SET RewardPoints = RewardPoints + @Points
                                WHERE CustomerId = @CustomerId";
                            using (SqlCommand cmdCustomer = new SqlCommand(updatePointsSql, connection, transaction))
                            {
                                cmdCustomer.Parameters.AddWithValue("@Points", rewardPoints);
                                cmdCustomer.Parameters.AddWithValue("@CustomerId", request.CustomerId);
                                await cmdCustomer.ExecuteNonQueryAsync();
                            }
                        }

                        // BƯỚC 5: Mọi thao tác thành công thì lưu vĩnh viễn
                        await transaction.CommitAsync();

                        return Ok(new
                        {
                            success = true,
                            message = "Thanh toán hóa đơn POS thành công!",
                            orderId,
                            orderCode,
                            totalItems,
                            finalAmount,
                            rewardPointsAdded = rewardPoints
                        });
                    }
                    catch (Exception ex)
                    {
                        // BƯỚC 6: Có bất kỳ lỗi nào thì hoàn tác toàn bộ
                        try
                        {
                            await transaction.RollbackAsync();
                        }
                        catch (Exception rollbackEx)
                        {
                            return StatusCode(500, new
                            {
                                success = false,
                                message = "Lỗi nghiêm trọng khi thực thi Rollback: " + rollbackEx.Message
                            });
                        }

                        return BadRequest(new
                        {
                            success = false,
                            message = "Giao dịch thanh toán bị hủy và đã được Rollback an toàn!",
                            errorDetail = ex.Message
                        });
                    }
                }
            }
        }

        // Bài tập mở rộng: DELETE /api/checkout/cancel/{orderId} - hủy đơn, hoàn kho, trừ lại điểm
        [HttpDelete("cancel/{orderId}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CancelOrder(int orderId)
        {
            string connectionString = _configuration.GetConnectionString("DefaultConnection")!;

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                await connection.OpenAsync();
                using (SqlTransaction transaction = (SqlTransaction)await connection.BeginTransactionAsync())
                {
                    try
                    {
                        // 1. Kiểm tra hóa đơn. UPDLOCK giữ dòng này để hai lần hủy cùng lúc không hoàn kho hai lần
                        string getOrderSql = "SELECT CustomerId, RewardPoints FROM Orders WITH (UPDLOCK) WHERE OrderId = @OrderId";
                        int customerId;
                        int pointsToDeduct;
                        using (SqlCommand cmdGet = new SqlCommand(getOrderSql, connection, transaction))
                        {
                            cmdGet.Parameters.AddWithValue("@OrderId", orderId);
                            using (SqlDataReader reader = await cmdGet.ExecuteReaderAsync())
                            {
                                if (!await reader.ReadAsync())
                                {
                                    throw new InvalidOperationException($"Không tìm thấy hóa đơn ID = {orderId} để hủy!");
                                }
                                customerId = Convert.ToInt32(reader["CustomerId"]);
                                pointsToDeduct = Convert.ToInt32(reader["RewardPoints"]);
                            }
                        }

                        // 2. Lấy danh sách sản phẩm đã mua
                        var itemsToRestore = new List<(int ProductId, int Quantity)>();
                        string getDetailsSql = "SELECT ProductId, Quantity FROM OrderDetails WHERE OrderId = @OrderId";
                        using (SqlCommand cmdDetails = new SqlCommand(getDetailsSql, connection, transaction))
                        {
                            cmdDetails.Parameters.AddWithValue("@OrderId", orderId);
                            using (SqlDataReader reader = await cmdDetails.ExecuteReaderAsync())
                            {
                                while (await reader.ReadAsync())
                                {
                                    itemsToRestore.Add((
                                        Convert.ToInt32(reader["ProductId"]),
                                        Convert.ToInt32(reader["Quantity"])));
                                }
                            }
                        }

                        // 3. Hoàn trả tồn kho
                        foreach (var item in itemsToRestore)
                        {
                            string restoreStockSql = @"
                                UPDATE Products
                                SET StockQuantity = StockQuantity + @Qty
                                WHERE ProductId = @ProductId";
                            using (SqlCommand cmdRestore = new SqlCommand(restoreStockSql, connection, transaction))
                            {
                                cmdRestore.Parameters.AddWithValue("@Qty", item.Quantity);
                                cmdRestore.Parameters.AddWithValue("@ProductId", item.ProductId);
                                await cmdRestore.ExecuteNonQueryAsync();
                            }
                        }

                        // 4. Trừ lại điểm thưởng đã tặng, không để điểm âm
                        if (pointsToDeduct > 0)
                        {
                            string deductPointsSql = @"
                                UPDATE Customers
                                SET RewardPoints = CASE
                                    WHEN RewardPoints >= @Pts THEN RewardPoints - @Pts
                                    ELSE 0
                                END
                                WHERE CustomerId = @CustomerId";
                            using (SqlCommand cmdDeduct = new SqlCommand(deductPointsSql, connection, transaction))
                            {
                                cmdDeduct.Parameters.AddWithValue("@Pts", pointsToDeduct);
                                cmdDeduct.Parameters.AddWithValue("@CustomerId", customerId);
                                await cmdDeduct.ExecuteNonQueryAsync();
                            }
                        }

                        // 5. Xóa chi tiết trước để không vi phạm khóa ngoại
                        using (SqlCommand cmdDelDetails = new SqlCommand("DELETE FROM OrderDetails WHERE OrderId = @OrderId", connection, transaction))
                        {
                            cmdDelDetails.Parameters.AddWithValue("@OrderId", orderId);
                            await cmdDelDetails.ExecuteNonQueryAsync();
                        }

                        // 6. Xóa hóa đơn
                        using (SqlCommand cmdDelOrder = new SqlCommand("DELETE FROM Orders WHERE OrderId = @OrderId", connection, transaction))
                        {
                            cmdDelOrder.Parameters.AddWithValue("@OrderId", orderId);
                            await cmdDelOrder.ExecuteNonQueryAsync();
                        }

                        await transaction.CommitAsync();
                        return Ok(new
                        {
                            success = true,
                            message = $"Đã hủy thành công hóa đơn #{orderId} và hoàn trả toàn bộ tồn kho vào CSDL!"
                        });
                    }
                    catch (Exception ex)
                    {
                        await transaction.RollbackAsync();
                        return BadRequest(new
                        {
                            success = false,
                            message = "Hủy hóa đơn thất bại, giao dịch đã được Rollback!",
                            errorDetail = ex.Message
                        });
                    }
                }
            }
        }
    }
}

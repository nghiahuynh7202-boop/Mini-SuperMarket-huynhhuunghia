using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;
using System.Security.Claims;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")] // Định tuyến cơ sở: /api/orders
    [ApiController]
    [Authorize]
    public class OrdersController : ControllerBase
    {
        private readonly SupermarketDbContext _context;

        public OrdersController(SupermarketDbContext context)
        {
            _context = context;
        }

        // Lấy tên đăng nhập từ JWT (token lưu ClaimTypes.Name; tùy cấu hình có thể hiện là "unique_name" hoặc "name")
        private string? CurrentUsername() =>
            User.Identity?.Name
            ?? User.FindFirst(ClaimTypes.Name)?.Value
            ?? User.FindFirst("unique_name")?.Value
            ?? User.FindFirst("name")?.Value;

        // 1. READ: Lấy danh sách hóa đơn, kèm tên khách hàng (GET /api/orders)
        // Chỉ Admin xem được toàn bộ báo cáo doanh thu
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAll()
        {
            var list = await _context.Orders
                .AsNoTracking()
                .Include(o => o.Customer)
                .OrderByDescending(o => o.CreatedDate)
                .Select(o => new
                {
                    o.OrderId,
                    o.OrderCode,
                    o.CreatedDate,
                    CustomerName = o.Customer != null ? o.Customer.CustomerName : "Khách vãng lai",
                    o.CashierUsername,
                    o.TotalItems,
                    o.FinalAmount,
                    o.RewardPoints
                })
                .ToListAsync();

            return Ok(list);
        }

        // 1b. READ: Đơn hàng bán TRONG NGÀY HÔM NAY, kèm luôn chi tiết từng đơn (GET /api/orders/today)
        // Cashier chỉ thấy đơn do chính mình lập; Admin thấy toàn bộ đơn trong ngày
        [HttpGet("today")]
        [Authorize(Roles = "Admin,Cashier")]
        public async Task<IActionResult> GetToday()
        {
            var start = DateTime.Today;
            var end = start.AddDays(1);

            var query = _context.Orders
                .AsNoTracking()
                .Where(o => o.CreatedDate >= start && o.CreatedDate < end);

            if (!User.IsInRole("Admin"))
            {
                string? me = CurrentUsername();
                query = query.Where(o => o.CashierUsername == me);
            }

            var list = await query
                .OrderByDescending(o => o.CreatedDate)
                .Select(o => new
                {
                    o.OrderId,
                    o.OrderCode,
                    o.CreatedDate,
                    CustomerName = o.Customer != null ? o.Customer.CustomerName : "Khách vãng lai",
                    o.CashierUsername,
                    o.TotalItems,
                    o.FinalAmount,
                    o.RewardPoints,
                    Items = o.OrderDetails.Select(d => new
                    {
                        d.ProductId,
                        ProductName = d.Product != null ? d.Product.ProductName : "",
                        d.Quantity,
                        d.UnitPrice,
                        d.LineTotal
                    })
                })
                .ToListAsync();

            return Ok(list);
        }

        // 2. READ: Xem chi tiết 1 hóa đơn, kèm danh sách sản phẩm (GET /api/orders/{id})
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var order = await _context.Orders
                .AsNoTracking()
                .Include(o => o.Customer)
                .Include(o => o.OrderDetails)
                    .ThenInclude(d => d.Product)
                .FirstOrDefaultAsync(o => o.OrderId == id);

            if (order == null)
            {
                return NotFound(new { message = "Không tìm thấy hóa đơn!" });
            }

            // Thu ngân chỉ được xem đơn do chính mình lập (Admin xem tất cả)
            if (User.IsInRole("Cashier") && order.CashierUsername != CurrentUsername())
            {
                return Forbid();
            }

            var result = new
            {
                order.OrderId,
                order.OrderCode,
                order.CreatedDate,
                CustomerName = order.Customer != null ? order.Customer.CustomerName : "Khách vãng lai",
                order.CashierUsername,
                order.TotalItems,
                order.FinalAmount,
                order.RewardPoints,
                Items = order.OrderDetails.Select(d => new
                {
                    d.ProductId,
                    ProductName = d.Product != null ? d.Product.ProductName : "",
                    d.Quantity,
                    d.UnitPrice,
                    d.LineTotal
                })
            };

            return Ok(result);
        }

        // 3. CREATE: Thanh toán giỏ hàng từ màn hình POS (POST /api/orders/checkout)
        // Admin và Cashier được bán hàng
        [HttpPost("checkout")]
        [Authorize(Roles = "Admin,Cashier")]
        public async Task<IActionResult> Checkout([FromBody] OrderCheckoutRequestDto request)
        {
            if (request.Items == null || request.Items.Count == 0)
            {
                return BadRequest(new { message = "Giỏ hàng đang trống!" });
            }

            // Dùng transaction để đảm bảo: hoặc trừ kho + tạo hóa đơn đều thành công, hoặc không gì được lưu cả
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                decimal finalAmount = 0;
                int totalItems = 0;
                var orderDetails = new List<OrderDetail>();

                foreach (var item in request.Items)
                {
                    if (item.Quantity <= 0)
                    {
                        return BadRequest(new { message = $"Số lượng không hợp lệ cho sản phẩm ID = {item.ProductId}!" });
                    }

                    // Luôn lấy giá và tồn kho hiện hành từ Database, KHÔNG tin giá Client gửi lên
                    var product = await _context.Products.FindAsync(item.ProductId);
                    if (product == null)
                    {
                        return BadRequest(new { message = $"Sản phẩm ID = {item.ProductId} không tồn tại!" });
                    }
                    if (product.StockQuantity < item.Quantity)
                    {
                        return BadRequest(new { message = $"Sản phẩm '{product.ProductName}' không đủ tồn kho!" });
                    }

                    decimal lineTotal = product.Price * item.Quantity;
                    finalAmount += lineTotal;
                    totalItems += item.Quantity;

                    product.StockQuantity -= item.Quantity; // Trừ kho ngay khi bán

                    orderDetails.Add(new OrderDetail
                    {
                        ProductId = product.ProductId,
                        Quantity = item.Quantity,
                        UnitPrice = product.Price,
                        LineTotal = lineTotal
                    });
                }

                // Xác định khách hàng theo SĐT (nếu có); không có hoặc không tìm thấy -> khách vãng lai
                int? customerId = null;
                Customer? customer = null;
                if (!string.IsNullOrWhiteSpace(request.CustomerPhone))
                {
                    customer = await _context.Customers
                        .FirstOrDefaultAsync(c => c.PhoneNumber == request.CustomerPhone);
                    if (customer != null)
                    {
                        customerId = customer.CustomerId;
                    }
                }

                // Khách vãng lai cũng được cộng điểm như POST /api/checkout, để hủy đơn chỉ trừ đúng số đã cộng
                customer ??= await _context.Customers.FindAsync(Customer.WalkInId);

                int rewardPoints = (int)(finalAmount / 10000); // Quy đổi điểm thưởng: 10.000đ = 1 điểm

                var order = new Order
                {
                    OrderCode = $"HD{DateTime.Now:yyyyMMddHHmmss}",
                    CreatedDate = DateTime.Now,
                    CustomerId = customerId ?? Customer.WalkInId,
                    CashierUsername = request.CashierUsername,
                    TotalItems = totalItems,
                    FinalAmount = finalAmount,
                    RewardPoints = rewardPoints
                };

                _context.Orders.Add(order);
                await _context.SaveChangesAsync(); // Lưu Order trước để sinh OrderId

                foreach (var detail in orderDetails)
                {
                    detail.OrderId = order.OrderId;
                }
                _context.OrderDetails.AddRange(orderDetails);

                // Cộng điểm thưởng lũy kế cho khách hàng thành viên (nếu có)
                if (customer != null)
                {
                    customer.RewardPoints += rewardPoints;
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return Ok(new
                {
                    success = true,
                    orderId = order.OrderId,
                    orderCode = order.OrderCode,
                    finalAmount = order.FinalAmount,
                    rewardPoints = rewardPoints,
                    customerName = customer?.CustomerName ?? "Khách vãng lai"
                });
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                return StatusCode(500, new { message = "Thanh toán thất bại, vui lòng thử lại!" });
            }
        }
    }

    // DTO nhận yêu cầu thanh toán từ FormPOS
    // [LƯU Ý QUAN TRỌNG] KHÔNG nhận UnitPrice từ Client, chỉ nhận ProductId + Quantity,
    // giá luôn được Server tự tra lại từ bảng Products để chống sửa giá từ phía Client.
    public class OrderCheckoutRequestDto
    {
        public string CashierUsername { get; set; } = string.Empty;
        public string? CustomerPhone { get; set; }
        public List<CheckoutItemDto> Items { get; set; } = new();
    }

    public class CheckoutItemDto
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
    }
}
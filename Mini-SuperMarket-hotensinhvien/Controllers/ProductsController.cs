using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")] // Định tuyến cơ sở: /api/products
    [ApiController]
    [Authorize] // Bắt buộc phải có Token hợp lệ mới gọi được các API trong Controller này
    public class ProductsController : ControllerBase
    {
        private readonly SupermarketDbContext _context;

        public ProductsController(SupermarketDbContext context)
        {
            _context = context;
        }

        // 1. READ: Lấy toàn bộ sản phẩm (GET /api/products)
        // Cả 3 vai trò đều xem được (POS cần tra cứu, Warehouse cần quản lý)
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var list = await _context.Products.AsNoTracking().ToListAsync();
            return Ok(list);
        }

        // 2. READ: Lấy chi tiết 1 sản phẩm theo ID (GET /api/products/{id})
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return NotFound(new { message = "Không tìm thấy sản phẩm trong CSDL!" });
            }
            return Ok(product);
        }

        // 3. READ: Tra cứu theo mã vạch, dùng cho màn hình POS quét hàng (GET /api/products/barcode/{barcode})
        [HttpGet("barcode/{barcode}")]
        public async Task<IActionResult> GetByBarcode(string barcode)
        {
            var product = await _context.Products
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Barcode == barcode);

            if (product == null)
            {
                return NotFound(new { message = "Không tìm thấy sản phẩm có mã vạch này!" });
            }
            return Ok(product);
        }

        // 4. CREATE: Thêm mới sản phẩm (POST /api/products)
        // Chỉ Admin và Warehouse được thêm/sửa/xóa sản phẩm
        [HttpPost]
        [Authorize(Roles = "Admin,Warehouse")]
        public async Task<IActionResult> Create([FromBody] Product newProduct)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Kiểm tra mã vạch trùng trước khi lưu (tránh lỗi 500 do vi phạm Unique Index)
            bool barcodeExists = await _context.Products
                .AnyAsync(p => p.Barcode == newProduct.Barcode);
            if (barcodeExists)
            {
                return BadRequest(new { message = "Mã vạch này đã tồn tại trong hệ thống!" });
            }

            // Kiểm tra CategoryId phải thuộc nhóm hàng đã có
            bool categoryExists = await _context.Categories.AnyAsync(c => c.CategoryId == newProduct.CategoryId);
            if (!categoryExists)
            {
                return BadRequest(new { message = "Nhóm hàng không tồn tại!" });
            }

            _context.Products.Add(newProduct);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = newProduct.ProductId }, newProduct);
        }

        // 5. UPDATE: Cập nhật sản phẩm (PUT /api/products/{id})
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,Warehouse")]
        public async Task<IActionResult> Update(int id, [FromBody] Product updateProduct)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return NotFound(new { message = "Không tìm thấy sản phẩm cần sửa!" });
            }

            // Nếu đổi mã vạch thì kiểm tra trùng với sản phẩm khác
            bool barcodeExists = await _context.Products
                .AnyAsync(p => p.Barcode == updateProduct.Barcode && p.ProductId != id);
            if (barcodeExists)
            {
                return BadRequest(new { message = "Mã vạch này đã được dùng cho sản phẩm khác!" });
            }

            product.Barcode = updateProduct.Barcode;
            product.ProductName = updateProduct.ProductName;
            product.Price = updateProduct.Price;
            product.StockQuantity = updateProduct.StockQuantity;
            product.CategoryId = updateProduct.CategoryId;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // 6. DELETE: Xóa sản phẩm (DELETE /api/products/{id})
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin,Warehouse")]
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return NotFound(new { message = "Không tìm thấy sản phẩm cần xóa!" });
            }

            // Chặn xóa nếu sản phẩm đã phát sinh trong hóa đơn, tránh gãy báo cáo doanh thu cũ
            bool hasOrderDetails = await _context.OrderDetails.AnyAsync(d => d.ProductId == id);
            if (hasOrderDetails)
            {
                return BadRequest(new { message = "Sản phẩm đã phát sinh giao dịch bán hàng, không thể xóa!" });
            }

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
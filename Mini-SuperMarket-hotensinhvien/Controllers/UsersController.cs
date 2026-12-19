using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")] // Định tuyến cơ sở: /api/users
    [ApiController]
    [Authorize(Roles = "Admin")] // Toàn bộ Controller chỉ dành cho Admin quản trị tài khoản
    public class UsersController : ControllerBase
    {
        private readonly SupermarketDbContext _context;

        public UsersController(SupermarketDbContext context)
        {
            _context = context;
        }

        // 1. READ: Lấy toàn bộ tài khoản (GET /api/users)
        // KHÔNG trả PasswordHash ra ngoài, dù đã băm, để tránh lộ thông tin không cần thiết
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var list = await _context.Users
                .AsNoTracking()
                .Select(u => new
                {
                    u.UserId,
                    u.Username,
                    u.FullName,
                    u.Role,
                    u.IsActive
                })
                .ToListAsync();

            return Ok(list);
        }

        // 2. READ: Lấy chi tiết 1 tài khoản theo ID (GET /api/users/{id})
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var user = await _context.Users
                .AsNoTracking()
                .Where(u => u.UserId == id)
                .Select(u => new { u.UserId, u.Username, u.FullName, u.Role, u.IsActive })
                .FirstOrDefaultAsync();

            if (user == null)
            {
                return NotFound(new { message = "Không tìm thấy tài khoản trong CSDL!" });
            }
            return Ok(user);
        }

        // 3. CREATE: Tạo tài khoản mới (POST /api/users)
        // Mật khẩu gửi lên dạng thô, Server băm bằng BCrypt trước khi lưu
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateUserDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Username) || string.IsNullOrWhiteSpace(dto.Password))
            {
                return BadRequest(new { message = "Tên đăng nhập và mật khẩu không được để trống!" });
            }

            bool usernameExists = await _context.Users.AnyAsync(u => u.Username == dto.Username);
            if (usernameExists)
            {
                return BadRequest(new { message = "Tên đăng nhập đã tồn tại!" });
            }

            var newUser = new User
            {
                Username = dto.Username.Trim(),
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password), // Băm mật khẩu, không lưu dạng thô
                FullName = dto.FullName.Trim(),
                Role = dto.Role,
                IsActive = true
            };

            _context.Users.Add(newUser);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = newUser.UserId },
                new { newUser.UserId, newUser.Username, newUser.FullName, newUser.Role, newUser.IsActive });
        }

        // 4. UPDATE: Đặt lại mật khẩu (PUT /api/users/{id}/reset-password)
        [HttpPut("{id}/reset-password")]
        public async Task<IActionResult> ResetPassword(int id, [FromBody] ResetPasswordDto dto)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
            {
                return NotFound(new { message = "Không tìm thấy tài khoản!" });
            }

            if (string.IsNullOrWhiteSpace(dto.NewPassword))
            {
                return BadRequest(new { message = "Mật khẩu mới không được để trống!" });
            }

            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        // 5. UPDATE: Khóa / Mở khóa tài khoản (PUT /api/users/{id}/toggle-lock)
        [HttpPut("{id}/toggle-lock")]
        public async Task<IActionResult> ToggleLock(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
            {
                return NotFound(new { message = "Không tìm thấy tài khoản!" });
            }

            user.IsActive = !user.IsActive;
            await _context.SaveChangesAsync();

            return Ok(new { user.UserId, user.Username, user.IsActive });
        }
    }

    // DTO nhận dữ liệu tạo tài khoản (Password dạng thô, chỉ tồn tại trong request, không lưu DB)
    public class CreateUserDto
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Role { get; set; } = "Cashier";
    }

    public class ResetPasswordDto
    {
        public string NewPassword { get; set; } = string.Empty;
    }
}
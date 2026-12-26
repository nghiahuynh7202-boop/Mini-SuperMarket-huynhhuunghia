🛒 HỆ THỐNG QUẢN LÝ SIÊU THỊ MINI (MINISUPERMARKET SYSTEM)
Môn học: Lập trình Ứng dụng .NET Core (229162)
Buổi 1: RESTful API (In-Memory) & WinForms CRUD | Buổi 2: Bảo mật JWT | Buổi 3: SQL Server & EF Core Code-First | Buổi 4: Giao diện Shell (Sidebar) & Phân quyền Admin/Cashier/Warehouse

🏗️ 1. Kiến trúc hệ thống
Mini-SuperMarket-API (Backend, .NET 8): ASP.NET Core Web API, RESTful CRUD, bảo vệ bằng JWT Bearer (Buổi 2), lưu dữ liệu trong SQL Server qua EF Core Code-First (Buổi 3), bổ sung nghiệp vụ bán hàng/kho/tài khoản (Buổi 4).
MiniSupermarket.WinForms (Frontend, .NET 8): dùng HttpClient + System.Net.Http.Json gọi API, đính Bearer Token qua SessionManager. Từ Buổi 4, sau khi đăng nhập sẽ vào FormMainShell (Sidebar + Header + vùng nội dung nhúng động) thay vì mở Form rời rạc.

🛠️ 2. Công nghệ sử dụng
C# .NET 8, ASP.NET Core Web API, Entity Framework Core 8 (Code-First, Migrations, Seeding), JWT (HS256) + [Authorize(Roles = ...)], BCrypt.Net-Next (băm mật khẩu, Buổi 4), Windows Forms + System.Net.Http.Json, Swagger UI, SQL Server Management Studio.
⚠️ Gói NuGet cho project API phải cùng dùng bản 8.x (không dùng 10.x).

📂 3. Cấu trúc thư mục chính
Mini-SuperMarket-API/
 Models: Category, Product, Customer, User*, Order*, OrderDetail* (*mới ở Buổi 4)
 Data: SupermarketDbContext.cs — DbSet + Data Seeding cho cả 6 bảng
 Controllers: AuthController, CategoriesController, CustomersController, ProductsController*, OrdersController*, UsersController*
 appsettings.json, Program.cs

MiniSupermarket.WinForms/
 FormLogin.cs — đăng nhập, mở FormMainShell
 FormMainShell.cs* — khung Sidebar/Header, phân quyền RBAC, nhúng Form con
 FormPOS.cs*, FormProductManagement.cs*, FormUserManagement.cs*, FormQuickReport.cs*
 FormCategoryManagement.cs, FormCustomerManagement.cs
 SessionManager.cs, Program.cs

🧩 4. Kiến trúc Shell & Phân quyền (Buổi 4)
FormMainShell gồm panelSidebar (trái), panelTopHeader (trên), panelMainContent (giữa, nhúng Form con bằng OpenChildForm, không mở cửa sổ rời rạc). HighlightActiveButton tô màu nút đang chọn; ApplyRolePermissions ẩn/hiện nút theo vai trò; OpenDefaultScreenByRole mở sẵn màn hình đúng chuyên môn; btnLogout xóa SessionManager và quay về FormLogin.

Vai trò	Màn hình mặc định	Nút hiển thị
Admin	Quản lý Danh mục	Cả 6 nút
Cashier	Bán hàng (POS)	POS, Khách hàng
Warehouse	Quản lý Sản phẩm	Danh mục, Sản phẩm

🗄️ 5. Dữ liệu & EF Core
SupermarketDbContext khai báo DbSet cho 6 bảng, seed sẵn:
- 15 nhóm hàng, 15 sản phẩm (có mã vạch duy nhất), 3 khách hàng mẫu
- 15 tài khoản (mật khẩu gốc 123456, đã băm BCrypt): admin01/admin02/admin_backup/supervisor (Admin), cashier01→06 (Cashier), ware01→05 (Warehouse)
- 15 hóa đơn mẫu + các dòng chi tiết khớp tổng tiền/số lượng

Migrations: InitialCreateDatabase → AddCustomersTable → SeedProductsData → AddUsersTable → AddOrdersAndOrderDetails (chạy Update-Database sau mỗi lần).
Dữ liệu CRUD từ WinForms ghi thẳng SQL Server, tắt ứng dụng/API vẫn còn nguyên.

🔐 6. Bảo mật & Phân quyền API
AuthController tra cứu bảng Users, kiểm tra IsActive, xác thực bằng BCrypt.Verify, cấp JWT (hết hạn 2 giờ).

Chức năng	Cashier	Warehouse	Admin
Xem/Sửa/Thêm Nhóm hàng, Sản phẩm	✅	✅	✅
Xóa Nhóm hàng/Sản phẩm	❌	✅ (chỉ SP)	✅
Khách hàng (xem/sửa/thêm, xóa)	✅ / ❌	❌	✅ / ✅
POST /orders/checkout (bán hàng)	✅	❌	✅
GET /orders (báo cáo)	❌	❌	✅
/api/users (quản trị tài khoản)	❌	❌	✅

Tài khoản test nhanh: admin01/123456, cashier01/123456, ware01/123456.

🚀 7. Chạy & kiểm thử
Chuẩn bị: cài SQL Server + SSMS → sửa ConnectionStrings:DefaultConnection trong appsettings.json → Update-Database (tự tạo DB + 6 bảng + seed) → kiểm tra trong SSMS.
Chạy: mở .sln → Solution Properties → Multiple startup projects → đặt cả 2 project (API trước) thành Start → F5.
Lưu ý: cổng https://localhost:7066/api/ trong SessionManager.cs và các Form phải khớp cổng Swagger đang chạy.

Test nhanh:
- Swagger: login lấy token → Authorize → thử GET/POST/PUT/DELETE theo bảng phân quyền mục 6.
- WinForms: đăng nhập lần lượt ware01, cashier01, admin01 → kiểm tra Sidebar đúng như bảng mục 4, đăng xuất về lại FormLogin.
- Tính bền vững: thao tác CRUD/bán hàng → tắt cả 2 project → chạy lại → dữ liệu còn nguyên.

Mã HTTP dùng: 200 OK, 201 Created, 204 No Content, 400 Bad Request, 401 Unauthorized, 403 Forbidden, 404 Not Found, 409 Conflict.

## 🧾 Buổi 5: ADO.NET, Stored Procedure, SqlTransaction

| API | Chức năng | Quyền |
|---|---|---|
| `GET /api/ado-products/barcode/{barcode}` | Tra mã vạch bằng `SqlDataReader` | Đã đăng nhập |
| `GET /api/ado-products/disconnected-cache` | Danh sách qua `DataTable` + `SqlDataAdapter` | Đã đăng nhập |
| `GET /api/ado-products/filter-stock?minStock=50` | Hàng tồn từ mức này trở xuống | Đã đăng nhập |
| `GET /api/ado-products/count-by-category` | Số sản phẩm theo nhóm | Đã đăng nhập |
| `GET /api/reports/revenue-by-cashier` | Doanh thu theo thu ngân (stored procedure) | Admin |
| `GET /api/reports/revenue-by-date-range?fromDate=&toDate=` | Doanh thu theo khoảng ngày | Admin |
| `GET /api/reports/top-selling-products` | 5 sản phẩm bán chạy | Admin |
| `POST /api/checkout` | Thanh toán trong một `SqlTransaction`; khách vãng lai gửi `customerId: 15` | Admin, Cashier |
| `DELETE /api/checkout/cancel/{orderId}` | Hủy đơn, hoàn kho, trừ lại điểm | Admin |

Chạy `Update-Database` để tạo khách vãng lai và 3 stored procedure (không cần chạy script tay trên SSMS).

Bài console Tiết 1 và Tiết 4 nằm ở `Lab05_Tiet1_AdoNet/` (không thêm vào `.sln`):

```bash
dotnet run --project Lab05_Tiet1_AdoNet
```

Chuỗi kết nối mặc định giống `appsettings.json` của API; đổi trong `Lab05_Tiet1_AdoNet/Program.cs` hoặc đặt biến môi trường `MINIMART_CONNECTION`.

---

👨‍💻 8. Tác giả
Huỳnh Hữu Nghĩa — MSSV 2124110154 — Lớp CCQ2411E

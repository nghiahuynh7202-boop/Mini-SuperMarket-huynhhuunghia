# 🛒 HỆ THỐNG QUẢN LÝ SIÊU THỊ MINI (MINISUPERMARKET SYSTEM)

> **Môn học:** Lập trình Ứng dụng .NET Core (Mã môn: 229162)
> **Bài thực hành:** Buổi 1 – Xây dựng RESTful Web API (In-Memory) & Kết nối WinForms Client (CRUD)
> **Bài thực hành:** Buổi 2 – Bảo mật & Phân quyền JWT cho Web API (Backend & WinForms Client)
> **Bài thực hành:** Buổi 3 – Tích hợp SQL Server & Entity Framework Core Code-First (Backend & WinForms Client)

---

## 🏗️ 1. Mô hình Kiến trúc Hệ thống (Client - Server)

Dự án được tổ chức theo mô hình phân tầng chuẩn mực gồm 2 project độc lập trong cùng một Solution:

* **`Mini-SuperMarket-API` (Backend):** Dự án ASP.NET Core Web API (.NET 8.0) chịu trách nhiệm quản lý dữ liệu, xử lý nghiệp vụ và cung cấp các RESTful API chuẩn hóa (GET, POST, PUT, DELETE, Search).
  * **Từ Buổi 2:** API được bảo vệ bằng **JWT Bearer**, cấp token qua `AuthController` và phân quyền theo vai trò **Admin / Cashier**.
  * **Từ Buổi 3:** dữ liệu được lưu **vĩnh viễn trong Microsoft SQL Server** (cơ sở dữ liệu `HuynhHuuNghiaMiniSupermarketDb`) thông qua **Entity Framework Core Code-First**, thay cho danh sách lưu tạm trên RAM.
* **`MiniSupermarket.WinForms` (Frontend Client):** Ứng dụng Windows Forms (.NET 8.0) đóng vai trò giao diện quản lý tại quầy, sử dụng `HttpClient` và `System.Net.Http.Json` để giao tiếp với Web API và hiển thị dữ liệu trực quan lên `DataGridView`. Có màn hình đăng nhập `FormLogin`, lưu phiên làm việc bằng `SessionManager` và đính kèm **Bearer Token** trong mọi yêu cầu gọi API.

---

## 🛠️ 2. Công nghệ & Công cụ Sử dụng

* **Ngôn ngữ lập trình:** C# (.NET 8.0)
* **Backend:** ASP.NET Core Web API, Controllers, LINQ, `async/await`
* **Cơ sở dữ liệu (Buổi 3):** Microsoft SQL Server, **Entity Framework Core 8 Code-First** (`Microsoft.EntityFrameworkCore.SqlServer`, `Microsoft.EntityFrameworkCore.Tools`, `Microsoft.EntityFrameworkCore.Design`), Migrations, Data Seeding
* **Bảo mật (Buổi 2):** JWT (JSON Web Token) – thuật toán HS256, `Microsoft.AspNetCore.Authentication.JwtBearer`, `System.IdentityModel.Tokens.Jwt`, `[Authorize]` và `[Authorize(Roles = "...")]`, Data Annotations
* **Frontend:** Windows Forms App (.NET 8.0), `System.Net.Http.Json`
* **Kiểm thử API:** Swagger UI (`Swashbuckle.AspNetCore`) có nút **Authorize** để dán token; SQL Server Management Studio (SSMS) để đối soát dữ liệu
* **Môi trường phát triển:** Visual Studio 2022 / 2026

> ⚠️ Khi cài gói NuGet cho project API, phải chọn **phiên bản 8.x** (bản 10.x chỉ tương thích .NET 10). Ba gói EF Core phải **cùng phiên bản**.

---

## 📂 3. Cấu trúc Solution & Các phân hệ đã hoàn thành

```text
Mini-SuperMarket-huynhhuunghia/
│
├── Mini-SuperMarket-API/               # Dự án Backend Web API
│   ├── Models/
│   │   ├── Category.cs                 # Thực thể Nhóm hàng hóa (quan hệ 1 - N với Product)
│   │   ├── Product.cs                  # [Buổi 3] Thực thể Sản phẩm (khóa ngoại tới Category)
│   │   └── Customer.cs                 # Thực thể Khách hàng thân thiết (ánh xạ SQL Server + Data Annotations)
│   ├── Data/
│   │   └── SupermarketDbContext.cs     # [Buổi 3] DbContext: DbSet, Data Seeding, chỉ mục duy nhất cho SĐT
│   ├── Migrations/                     # [Buổi 3] Mã Migration do EF Core sinh ra (InitialCreateDatabase, AddCustomersTable)
│   ├── Controllers/
│   │   ├── AuthController.cs           # [Buổi 2] Đăng nhập & cấp JWT Token
│   │   ├── CategoriesController.cs     # API CRUD & Tìm kiếm Nhóm hàng (EF Core, [Authorize])
│   │   └── CustomersController.cs      # API CRUD, Tìm kiếm & Kiểm tra trùng SĐT (EF Core, phân quyền Admin/Cashier)
│   ├── appsettings.json                # [Buổi 3] Chuỗi kết nối SQL Server + khóa JWT
│   └── Program.cs                      # Cấu hình JwtBearer, Swagger (nút Authorize), AddDbContext (SQL Server)
│
├── MiniSupermarket.WinForms/           # Dự án Frontend Windows Forms
│   ├── FormLogin.cs                    # [Buổi 2] Giao diện Đăng nhập (form khởi chạy)
│   ├── SessionManager.cs               # [Buổi 2] SessionManager (lưu Token & Role) + ApiClientService
│   ├── FormCategoryManagement.cs       # Giao diện Quản lý Nhóm hàng (CRUD & Search, gọi API có Token)
│   ├── FormCustomerManagement.cs       # Giao diện Quản lý Khách hàng (CRUD & Search, khóa nút Xóa với Cashier)
│   └── Program.cs                      # Application.Run(new FormLogin())
│
└── README.md                           # Tài liệu mô tả dự án
```

### 🗄️ Tích hợp SQL Server & EF Core Code-First (Buổi 3)

| Thành phần | Mô tả |
|---|---|
| **`Category.cs`, `Product.cs`** | Lớp C# ánh xạ sang bảng `Categories`, `Products` bằng Data Annotations (`[Table]`, `[Key]`, `[DatabaseGenerated(Identity)]`, `[ForeignKey]`). Quan hệ **1 - N**: một nhóm hàng có nhiều sản phẩm. |
| **`Customer.cs` (bài tập mở rộng)** | Ánh xạ bảng `Customers`: `CustomerId` (INT, khóa chính, Identity), `CustomerName` (NVARCHAR(100)), `PhoneNumber` (VARCHAR(15)), `Address` (NVARCHAR(200)), `RewardPoints` (INT, mặc định 0), `MembershipRank` (NVARCHAR(50), mặc định "Chuẩn"). |
| **`SupermarketDbContext`** | Đại diện phiên làm việc với CSDL; khai báo `DbSet<Category>`, `DbSet<Product>`, `DbSet<Customer>`; nạp dữ liệu mồi (Data Seeding); đặt chỉ mục **duy nhất** cho số điện thoại khách hàng. |
| **Chuỗi kết nối** | Khai báo trong `appsettings.json` (`ConnectionStrings:DefaultConnection`), đọc bằng `GetConnectionString` và đăng ký qua `AddDbContext<SupermarketDbContext>(options => options.UseSqlServer(...))` (Dependency Injection). |
| **Migrations** | `Add-Migration InitialCreateDatabase` + `Update-Database` tạo CSDL cùng 2 bảng `Categories`, `Products`; `Add-Migration AddCustomersTable` + `Update-Database` tạo bảng `Customers`. |
| **Controller dùng EF Core** | `CategoriesController` và `CustomersController` tiêm `SupermarketDbContext` qua constructor, truy vấn bằng LINQ với `ToListAsync`, `FindAsync`, `AnyAsync`, `SaveChangesAsync` và `AsNoTracking()` (`async/await`). |

**Dữ liệu mồi (Data Seeding):**

* **15 nhóm hàng** (siêu thị mini mẹ và bé): Sữa bột công thức, Sữa tươi & Sữa chua cho bé, Bỉm & Tã trẻ em, Khăn giấy & Khăn ướt, Đồ ăn dặm & Bột ăn dặm, Bánh & Snack cho bé, Vitamin & Thực phẩm bổ sung, Bình sữa & Núm ti, Máy hút sữa & Phụ kiện, Tắm gội & Chăm sóc da bé, Đồ dùng vệ sinh cho bé, Quần áo & Phụ kiện sơ sinh, Đồ chơi & Học tập, Dinh dưỡng cho mẹ bầu & sau sinh, Chăm sóc mẹ sau sinh.
* **3 khách hàng mẫu:** Nguyễn Văn A (`0901122334`, Vàng, 150 điểm), Trần Thị B (`0918877665`, Bạc, 50 điểm), Lê Văn C (`0983344556`, Chuẩn, 10 điểm).

**Tính bền vững:** dữ liệu thêm / sửa / xóa trên WinForms được ghi trực tiếp xuống SQL Server, nên tắt ứng dụng hoặc khởi động lại API vẫn còn nguyên (khác Buổi 1 và 2, dữ liệu RAM bị mất khi tắt API).

### 🔐 Các chức năng bảo mật JWT (Buổi 2)

| Thành phần | Mô tả |
|---|---|
| **`AuthController`** | Endpoint `POST /api/auth/login`: kiểm tra tài khoản, sinh JWT (Claims: Name, Role; hết hạn sau 2 giờ). Sai thông tin → `401 Unauthorized`. |
| **Cấu hình `Program.cs`** | `AddAuthentication` + `AddJwtBearer`; gọi `UseAuthentication()` **trước** `UseAuthorization()`; cấu hình Swagger có nút **Authorize**. |
| **`[Authorize]`** | Gắn trên `CategoriesController`: bắt buộc có token hợp lệ. Có 2 endpoint kiểm tra quyền: `admin-dashboard` (Admin) và `staff-pos` (Admin, Cashier). `Delete` chỉ cho Admin. |
| **Phân quyền Customers** | `[Authorize(Roles = "Admin,Cashier")]` trên `CustomersController`; riêng `Delete` chỉ cho `Admin`. |
| **Data Annotations** | `Customer.cs` dùng `[Required]`, `[StringLength]`, `[RegularExpression]`, `[Range]` → dữ liệu sai bị API trả `400 Bad Request`. |
| **`FormLogin`** | Nhập tài khoản và mật khẩu, gọi API đăng nhập, lưu phiên và mở form quản lý. |
| **`SessionManager`** | Lớp tĩnh lưu `JwtToken` và `CurrentRole` dùng chung toàn ứng dụng. |
| **`GetAuthenticatedClient()`** | Tạo `HttpClient` gắn header `Authorization: Bearer <token>` trong các form quản lý. |
| **Phân quyền giao diện** | Tài khoản **Cashier** bị khóa nút **Xóa** trên các form quản lý; tiêu đề form hiển thị quyền hiện tại. |

**Tài khoản mẫu (dùng để kiểm thử):**

| Tài khoản | Mật khẩu | Vai trò |
|---|---|---|
| `admin` | `123456` | Admin |
| `cashier` | `123456` | Cashier |

**Bảng phân quyền:**

| Chức năng | Chưa đăng nhập | Cashier | Admin |
|---|---|---|---|
| Xem / Tìm kiếm / Thêm / Sửa Nhóm hàng | ❌ 401 | ✅ | ✅ |
| Xóa Nhóm hàng | ❌ 401 | ❌ 403 | ✅ 204 |
| `GET /api/categories/staff-pos` | ❌ 401 | ✅ 200 | ✅ 200 |
| `GET /api/categories/admin-dashboard` | ❌ 401 | ❌ 403 | ✅ 200 |
| Xem / Tìm kiếm / Thêm / Sửa Khách hàng | ❌ 401 | ✅ | ✅ |
| Xóa Khách hàng | ❌ 401 | ❌ 403 | ✅ 204 |

---

## 🚀 4. Hướng dẫn Chạy và Kiểm thử Dự án

### Chuẩn bị cơ sở dữ liệu (chỉ làm lần đầu)

1. Cài **SQL Server** và **SQL Server Management Studio (SSMS)**.
2. Mở `appsettings.json` của project API, sửa `ConnectionStrings:DefaultConnection` cho khớp với tên máy chủ SQL Server của bạn, ví dụ:
   ```json
   "DefaultConnection": "Server=<TênServer>;Database=HuynhHuuNghiaMiniSupermarketDb;Trusted_Connection=True;TrustServerCertificate=True;"
   ```
   (Nếu dùng tài khoản `sa`: thay `Trusted_Connection=True` bằng `User Id=sa;Password=<mật khẩu>`.)
3. Mở **Package Manager Console** (Tools → NuGet Package Manager), chọn **Default project** là `Mini-SuperMarket-API` và chạy:
   ```text
   Update-Database
   ```
   Lệnh này tự tạo CSDL `HuynhHuuNghiaMiniSupermarketDb` cùng các bảng `Categories`, `Products`, `Customers` và nạp dữ liệu mẫu (các Migration đã có sẵn trong thư mục `Migrations`).
4. Kiểm tra trong SSMS: mở CSDL → **Tables** → `dbo.Categories` (15 dòng) và `dbo.Customers` (3 dòng).

### Cách chạy đồng thời cả 2 Project trên Visual Studio

1. Mở tệp `.sln` bằng Visual Studio.
2. Nhấp chuột phải vào tên Solution (trên cùng) → chọn **Properties** (hoặc **Configure Startup Projects...**).
3. Chọn mục **Startup Project** → tích chọn **Multiple startup projects**.
4. Thiết lập cột **Action** cho cả 2 project thành **Start** (API đặt phía trên để chạy trước):
   * `Mini-SuperMarket-API` → **Start**
   * `MiniSupermarket.WinForms` → **Start**
5. Nhấn **Apply** → **OK**, sau đó nhấn **F5** để khởi chạy đồng thời Web API (Swagger UI) và giao diện WinForms (màn hình **Đăng nhập** xuất hiện đầu tiên).

> **Lưu ý:** Đảm bảo số cổng (Port) trong `BaseAddress` (ví dụ: `https://localhost:7066/api/`) tại `SessionManager.cs`, `FormCategoryManagement.cs` và `FormCustomerManagement.cs` trùng khớp với cổng HTTPS đang chạy của API (xem trên thanh địa chỉ Swagger).

### Kiểm thử trên Swagger UI

**Bảo mật (Buổi 2):**

1. **Chưa đăng nhập:** `GET /api/categories` → **401 Unauthorized**.
2. Gọi `POST /api/auth/login` với `cashier` / `123456` → copy chuỗi trong trường `token` (không lấy dấu ngoặc kép).
3. Bấm nút **Authorize** (hình ổ khóa) → dán token → **Authorize** → **Close**.
4. `GET /api/categories/staff-pos` → **200 OK**.
5. `GET /api/categories/admin-dashboard` → **403 Forbidden** (Cashier không đủ quyền Admin).
6. Đăng nhập lại bằng `admin` / `123456`, dán token mới → `GET /api/categories/admin-dashboard` → **200 OK**.

**Cơ sở dữ liệu SQL Server (Buổi 3):**

7. `GET /api/categories` → **200**, trả về **15 nhóm hàng** lấy trực tiếp từ SQL Server.
8. `POST /api/categories` (không gửi `categoryId`) → **201**, `categoryId` do SQL Server tự tăng (Identity). Mở SSMS, truy vấn `dbo.Categories` để đối soát dòng mới.
9. `GET /api/customers` → **200**, trả về 3 khách hàng mẫu.
10. `POST /api/customers` với số điện thoại mới hợp lệ → **201**; trùng số điện thoại → **409 Conflict**; số điện thoại `12345` hoặc `rewardPoints = -10` → **400 Bad Request**.
11. `PUT /api/customers/{id}` → **204**; `DELETE /api/customers/{id}` bằng token Cashier → **403**, bằng token Admin → **204**.

### Kiểm thử trên WinForms

1. Mở ứng dụng → hiện form **Đăng nhập**; nhập sai thông tin → báo "Sai tài khoản hoặc mật khẩu!".
2. Đăng nhập `cashier` / `123456` → tải được danh sách, thêm / sửa / tìm kiếm được, nút **Xóa bị khóa**.
3. Đăng nhập `admin` / `123456` → có đầy đủ quyền thêm, sửa, xóa, tìm kiếm.
4. **Kiểm tra tính bền vững (Buổi 3):** thêm / sửa / xóa một nhóm hàng và một khách hàng → tắt cả WinForms lẫn API → chạy lại → dữ liệu vừa thao tác **vẫn còn nguyên**.

### Các mã trạng thái HTTP sử dụng

| Mã | Ý nghĩa |
|---|---|
| `200 OK` | Lấy dữ liệu / đăng nhập thành công |
| `201 Created` | Thêm mới thành công |
| `204 No Content` | Sửa / xóa thành công |
| `400 Bad Request` | Dữ liệu không hợp lệ (Data Annotations) |
| `401 Unauthorized` | Chưa đăng nhập hoặc token không hợp lệ / hết hạn |
| `403 Forbidden` | Đã đăng nhập nhưng không đủ quyền |
| `404 Not Found` | Không tìm thấy bản ghi |
| `409 Conflict` | Trùng số điện thoại |

---

## 👨‍💻 5. Tác giả

* **Họ tên sinh viên:** Huỳnh Hữu Nghĩa
* **Mã sinh viên:** 2124110154
* **Lớp học phần:** CCQ2411E

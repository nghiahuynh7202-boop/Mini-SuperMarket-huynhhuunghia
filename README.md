# 🛒 HỆ THỐNG QUẢN LÝ SIÊU THỊ MINI (MINISUPERMARKET SYSTEM)

> **Môn học:** Lập trình Ứng dụng .NET Core (Mã môn: 229162)
> **Bài thực hành:** Buổi 1 – Xây dựng RESTful Web API (In-Memory) & Kết nối WinForms Client (CRUD)
> **Bài thực hành:** Buổi 2 – Bảo mật & Phân quyền JWT cho Web API (Backend & WinForms Client)

---

## 🏗️ 1. Mô hình Kiến trúc Hệ thống (Client - Server)

Dự án được tổ chức theo mô hình phân tầng chuẩn mực gồm 2 project độc lập trong cùng một Solution:

* **`Mini-SuperMarket-huynhhuunghia` (Backend):** Dự án ASP.NET Core Web API (.NET 8.0) chịu trách nhiệm quản lý dữ liệu, xử lý nghiệp vụ và cung cấp các RESTful API chuẩn hóa (GET, POST, PUT, DELETE, Search). **Từ Buổi 2:** API được bảo vệ bằng **JWT Bearer**, cấp token qua `AuthController` và phân quyền theo vai trò **Admin / Cashier**.
* **`MiniSupermarket.WinForms` (Frontend Client):** Ứng dụng Windows Forms (.NET 8.0) đóng vai trò giao diện quản lý tại quầy, sử dụng `HttpClient` và `System.Net.Http.Json` để giao tiếp với Web API và hiển thị dữ liệu trực quan lên `DataGridView`. **Từ Buổi 2:** có màn hình đăng nhập `FormLogin`, lưu phiên làm việc bằng `SessionManager` và đính kèm **Bearer Token** trong mọi yêu cầu gọi API.

---

## 🛠️ 2. Công nghệ & Công cụ Sử dụng

* **Ngôn ngữ lập trình:** C# (.NET 8.0)
* **Backend:** ASP.NET Core Web API, Controllers, In-Memory Data, LINQ
* **Bảo mật (Buổi 2):** JWT (JSON Web Token) – thuật toán HS256, `Microsoft.AspNetCore.Authentication.JwtBearer`, `System.IdentityModel.Tokens.Jwt`, `[Authorize]` và `[Authorize(Roles = "...")]`, Data Annotations
* **Frontend:** Windows Forms App (.NET 8.0), `System.Net.Http.Json`
* **Kiểm thử API:** Swagger UI (`Swashbuckle.AspNetCore`) có nút **Authorize** để dán token
* **Môi trường phát triển:** Visual Studio 2022 / 2026

> ⚠️ Khi cài gói NuGet cho project API, phải chọn **phiên bản 8.x** (bản 10.x chỉ tương thích .NET 10).

---

## 📂 3. Cấu trúc Solution & Các phân hệ đã hoàn thành

```text
Mini-SuperMarket-huynhhuunghia/
│
├── Mini-SuperMarket-huynhhuunghia/     # Dự án Backend Web API
│   ├── Models/
│   │   ├── Category.cs                 # Thực thể Nhóm hàng hóa
│   │   └── Customer.cs                 # Thực thể Khách hàng thân thiết (có Data Annotations)
│   ├── Controllers/
│   │   ├── AuthController.cs           # [Buổi 2] Đăng nhập & cấp JWT Token
│   │   ├── CategoriesController.cs     # API CRUD & Tìm kiếm Nhóm hàng ([Authorize])
│   │   └── CustomersController.cs      # API CRUD, Tìm kiếm & Kiểm tra trùng SĐT (phân quyền Admin/Cashier)
│   └── Program.cs                      # Cấu hình JwtBearer, Swagger UI (nút Authorize), thứ tự Middleware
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

### 🔐 Các chức năng bảo mật JWT (Buổi 2)

| Thành phần | Mô tả |
|---|---|
| **`AuthController`** | Endpoint `POST /api/auth/login`: kiểm tra tài khoản, sinh JWT (Claims: Name, Role; hết hạn sau 2 giờ). Sai thông tin → `401 Unauthorized`. |
| **Cấu hình `Program.cs`** | `AddAuthentication` + `AddJwtBearer`; gọi `UseAuthentication()` **trước** `UseAuthorization()`; cấu hình Swagger có nút **Authorize**. |
| **`[Authorize]`** | Gắn trên `CategoriesController`: bắt buộc có token hợp lệ. Thêm 2 endpoint kiểm tra quyền: `admin-dashboard` (Admin) và `staff-pos` (Admin, Cashier). |
| **Phân quyền Customers** | `[Authorize(Roles = "Admin,Cashier")]` trên `CustomersController`; riêng `Delete` chỉ cho `Admin`. |
| **Data Annotations** | `Customer.cs` dùng `[Required]`, `[StringLength]`, `[RegularExpression]`, `[Range]` → dữ liệu sai bị API trả `400 Bad Request`. |
| **`FormLogin`** | Nhập tài khoản và mật khẩu, gọi API đăng nhập, lưu phiên và mở form quản lý. |
| **`SessionManager`** | Lớp tĩnh lưu `JwtToken` và `CurrentRole` dùng chung toàn ứng dụng. |
| **`GetAuthenticatedClient()`** | Tạo `HttpClient` gắn header `Authorization: Bearer <token>` trong các form quản lý. |
| **Phân quyền giao diện** | Tài khoản **Cashier** bị khóa nút **Xóa** trên form Khách hàng; tiêu đề form hiển thị quyền hiện tại. |

**Tài khoản mẫu (dùng để kiểm thử):**

| Tài khoản | Mật khẩu | Vai trò |
|---|---|---|
| `admin` | `123456` | Admin |
| `cashier` | `123456` | Cashier |

**Bảng phân quyền:**

| Chức năng | Chưa đăng nhập | Cashier | Admin |
|---|---|---|---|
| Xem / Tìm kiếm / Thêm / Sửa Nhóm hàng | ❌ 401 | ✅ | ✅ |
| `GET /api/categories/staff-pos` | ❌ 401 | ✅ 200 | ✅ 200 |
| `GET /api/categories/admin-dashboard` | ❌ 401 | ❌ 403 | ✅ 200 |
| Xem / Tìm kiếm / Thêm / Sửa Khách hàng | ❌ 401 | ✅ | ✅ |
| Xóa Khách hàng | ❌ 401 | ❌ 403 | ✅ 204 |

---

## 🚀 4. Hướng dẫn Chạy và Kiểm thử Dự án

### Cách chạy đồng thời cả 2 Project trên Visual Studio

1. Mở tệp `.sln` bằng Visual Studio.
2. Nhấp chuột phải vào tên Solution (trên cùng) → chọn **Properties** (hoặc **Configure Startup Projects...**).
3. Chọn mục **Startup Project** → tích chọn **Multiple startup projects**.
4. Thiết lập cột **Action** cho cả 2 project thành **Start** (API đặt phía trên để chạy trước):
   * `Mini-SuperMarket-huynhhuunghia` (API) → **Start**
   * `MiniSupermarket.WinForms` → **Start**
5. Nhấn **Apply** → **OK**, sau đó nhấn **F5** để khởi chạy đồng thời Web API (Swagger UI) và giao diện WinForms (màn hình **Đăng nhập** xuất hiện đầu tiên).

> **Lưu ý:** Đảm bảo số cổng (Port) trong `BaseAddress` (ví dụ: `https://localhost:7066/api/`) tại `SessionManager.cs`, `FormCategoryManagement.cs` và `FormCustomerManagement.cs` trùng khớp với cổng HTTPS đang chạy của API (xem trên thanh địa chỉ Swagger).

### Kiểm thử bảo mật trên Swagger UI

1. **Chưa đăng nhập:** `GET /api/categories` → **401 Unauthorized**.
2. Gọi `POST /api/auth/login` với `cashier` / `123456` → copy chuỗi trong trường `token` (không lấy dấu ngoặc kép).
3. Bấm nút **Authorize** (hình ổ khóa) → dán token → **Authorize** → **Close**.
4. `GET /api/categories/staff-pos` → **200 OK**.
5. `GET /api/categories/admin-dashboard` → **403 Forbidden** (Cashier không đủ quyền Admin).
6. Đăng nhập lại bằng `admin` / `123456`, dán token mới → `GET /api/categories/admin-dashboard` → **200 OK**.
7. **Kiểm thử Data Annotations:** `POST /api/customers` với số điện thoại `12345` hoặc `rewardPoints = -10` → **400 Bad Request** kèm thông báo lỗi chi tiết.
8. **Kiểm thử phân quyền Xóa:** `DELETE /api/customers/1` bằng token Cashier → **403**; bằng token Admin → **204**.

### Kiểm thử trên WinForms

1. Mở ứng dụng → hiện form **Đăng nhập**; nhập sai thông tin → báo "Sai tài khoản hoặc mật khẩu!".
2. Đăng nhập `cashier` / `123456` → tải được danh sách, thêm / sửa / tìm kiếm được, nút **Xóa bị khóa** trên form Khách hàng.
3. Đăng nhập `admin` / `123456` → có đầy đủ quyền thêm, sửa, xóa, tìm kiếm.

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

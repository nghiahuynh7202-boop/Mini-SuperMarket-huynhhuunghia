# HỆ THỐNG QUẢN LÝ SIÊU THỊ MINI

**Môn:** Lập trình Ứng dụng .NET Core (229162)
**Sinh viên:** Huỳnh Hữu Nghĩa - **MSSV:** 2124110154 - **Lớp:** CCQ2411E

Tổng hợp lý thuyết Buổi 1 đến Buổi 5.

---

## Buổi 1: RESTful Web API và WinForms Client

**Mô hình Client - Server.** Client (WinForms) gửi yêu cầu, Server (Web API) xử lý nghiệp vụ và trả dữ liệu dạng JSON. Client không truy cập trực tiếp dữ liệu.

**RESTful API.** Mỗi tài nguyên có một địa chỉ (ví dụ `/api/categories`), thao tác được thể hiện bằng phương thức HTTP.

| Phương thức | Ý nghĩa | Mã thành công |
|---|---|---|
| GET | Đọc dữ liệu | 200 |
| POST | Thêm mới | 201 |
| PUT | Cập nhật | 204 |
| DELETE | Xóa | 204 |

**Controller** nhận yêu cầu HTTP và trả kết quả. `[Route]` khai báo địa chỉ, `[ApiController]` bật kiểm tra dữ liệu tự động.

**In-Memory Data.** Dữ liệu lưu trong danh sách trên RAM, truy vấn bằng LINQ, tắt ứng dụng thì mất.

**HttpClient.** WinForms dùng `HttpClient` với `async/await` để gọi API mà không làm đứng giao diện.

---

## Buổi 2: Bảo mật và phân quyền với JWT

**Xác thực (Authentication)** trả lời câu hỏi "bạn là ai". **Phân quyền (Authorization)** trả lời "bạn được làm gì".

**JWT** gồm 3 phần: Header (thuật toán), Payload (thông tin người dùng, vai trò, hạn dùng) và Signature (chữ ký chống sửa đổi). Payload chỉ được mã hóa Base64, ai cũng đọc được, nên không chứa mật khẩu.

**Quy trình:** đăng nhập, server cấp token, client gửi token trong header `Authorization: Bearer <token>`, server kiểm tra rồi cho phép hoặc từ chối.

- `UseAuthentication()` phải đặt trước `UseAuthorization()`.
- `[Authorize]` yêu cầu đăng nhập, `[Authorize(Roles = "Admin")]` yêu cầu đúng vai trò.
- `401` là chưa xác thực, `403` là đã xác thực nhưng không đủ quyền.

**Data Annotations** (`[Required]`, `[StringLength]`, `[Range]`, `[RegularExpression]`) kiểm tra dữ liệu đầu vào, sai thì trả `400`.

---

## Buổi 3: SQL Server và Entity Framework Core

**ORM** ánh xạ bảng trong cơ sở dữ liệu thành lớp C#, giúp thao tác dữ liệu mà ít phải viết SQL.

**Code-First:** viết lớp C# trước, EF Core sinh cơ sở dữ liệu từ các lớp đó.

- `DbContext` đại diện cho phiên làm việc với cơ sở dữ liệu.
- `DbSet<T>` đại diện cho một bảng.
- **Migration** ghi lại thay đổi cấu trúc. `Add-Migration` tạo bản ghi thay đổi, `Update-Database` áp dụng.
- **Data Seeding** nạp dữ liệu mẫu ban đầu.
- `SaveChangesAsync()` ghi các thay đổi xuống cơ sở dữ liệu.

---

## Buổi 4: Giao diện Shell và phân quyền theo vai trò

**Shell UI:** một form chính gồm Sidebar, Header và vùng nội dung. Các form con được nhúng vào vùng này thay vì mở cửa sổ rời.

**RBAC (Role-Based Access Control):** cấp quyền theo vai trò.

| Vai trò | Công việc chính |
|---|---|
| Admin | Quản trị toàn hệ thống, tài khoản, báo cáo |
| Cashier | Bán hàng, khách hàng |
| Warehouse | Danh mục, sản phẩm |

Ẩn nút trên giao diện chỉ để tiện dùng. API vẫn phải kiểm tra quyền.

**Băm mật khẩu (BCrypt):** mật khẩu được băm một chiều kèm salt. Khi đăng nhập dùng `BCrypt.Verify` để so khớp, không giải mã.

**Quan hệ dữ liệu 1-N:** Categories - Products, Customers - Orders, Orders - OrderDetails, Products - OrderDetails.

---

## Buổi 5: ADO.NET, Stored Procedure và giao dịch

### 1. Thành phần ADO.NET

| Đối tượng | Nhiệm vụ |
|---|---|
| `SqlConnection` | Kết nối tới SQL Server, nên đặt trong `using` |
| `SqlCommand` | Chứa câu SQL hoặc tên thủ tục |
| `SqlParameter` | Truyền tham số, chống SQL Injection |
| `SqlDataReader` | Đọc từng dòng, chỉ đọc, chỉ tiến |
| `SqlDataAdapter`, `DataTable` | Nạp dữ liệu vào RAM để dùng sau khi ngắt kết nối |

`ExecuteScalar()` trả một giá trị, `ExecuteNonQuery()` trả số dòng bị tác động, `ExecuteReader()` trả nhiều dòng.

### 2. Connected và Disconnected

**Connected** (`SqlDataReader`) giữ kết nối khi đọc, tốn ít RAM, hợp tra cứu mã vạch. **Disconnected** (`DataTable`) đóng kết nối sau khi `Fill()`, tốn RAM hơn, hợp hiển thị danh sách.

### 3. Stored Procedure

Là thủ tục SQL lưu sẵn trên server. Ưu điểm: tái sử dụng kế hoạch thực thi, giảm dữ liệu gửi qua mạng, dễ bảo trì, phân quyền chặt. Khi gọi phải đặt `CommandType.StoredProcedure`.

### 4. Transaction và ACID

| Tính chất | Ý nghĩa |
|---|---|
| Atomicity | Thành công tất cả hoặc không gì cả |
| Consistency | Dữ liệu luôn hợp lệ trước và sau giao dịch |
| Isolation | Các giao dịch đồng thời được cách ly theo mức đã chọn |
| Durability | Đã Commit thì không mất |

`BeginTransaction()` bắt đầu, `Commit()` lưu, `Rollback()` hoàn tác. Mọi `SqlCommand` trong giao dịch phải được gán transaction.

### 5. Thanh toán POS

Trong một giao dịch: tạo hóa đơn, kiểm tra tồn kho, ghi chi tiết, trừ kho, cộng điểm. Một bước lỗi thì Rollback toàn bộ. Hủy đơn thì hoàn kho và trừ lại điểm.

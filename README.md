# Mini SuperMarket – Thực hành Buổi 1

**Môn học:** Lập trình Ứng dụng .NET Core – Cao đẳng Công Thương TPHCM
**Sinh viên:** Huỳnh Hữu Nghĩa
**Công nghệ:** ASP.NET Core Web API (.NET 8) + Windows Forms (.NET 8) + HttpClient

---

## 1. Giới thiệu

Đây là bài thực hành xây dựng hệ thống quản lý siêu thị mini theo mô hình **Client – Server**:

- **Backend (Web API):** xử lý nghiệp vụ, cung cấp dữ liệu dạng JSON qua các endpoint REST.
- **Frontend (WinForms):** giao diện người dùng, gọi API bằng `HttpClient` để hiển thị và chỉnh sửa dữ liệu.

Dữ liệu được lưu tạm trong bộ nhớ (**In-Memory List**), chưa dùng cơ sở dữ liệu. Khi tắt API, dữ liệu thêm/sửa/xóa sẽ mất và trở về dữ liệu mẫu ban đầu.

## 2. Chức năng

| Phân hệ | Chức năng |
|---|---|
| **Nhóm hàng (Category)** | Xem danh sách, thêm, sửa, xóa, tìm kiếm theo tên |
| **Khách hàng (Customer)** | Xem danh sách, thêm, sửa, xóa, tìm kiếm theo tên hoặc số điện thoại |

Điểm nổi bật:
- Kiểm tra **trùng số điện thoại** khi thêm khách hàng (API trả mã `409 Conflict`).
- Kiểm tra dữ liệu bắt buộc (tên nhóm hàng, tên khách hàng, số điện thoại) – trả mã `400 Bad Request`.
- Kiểm thử API trực tiếp bằng **Swagger UI**.
- Màn hình chính có 2 nút để mở từng phân hệ.

## 3. Cấu trúc Solution

```
Mini-SuperMarket-huynhhuunghia (Solution)
│
├── Mini-SuperMarket-huynhhuunghia      ← Project Web API
│   ├── Models/
│   │   ├── Category.cs
│   │   └── Customer.cs
│   ├── Controllers/
│   │   ├── CategoriesController.cs
│   │   └── CustomersController.cs
│   └── Program.cs
│
└── MiniSupermarket.WinForms            ← Project giao diện
    ├── Form1.cs                        (màn hình chính)
    ├── FormCategoryManagement.cs       (quản lý nhóm hàng)
    ├── FormCustomerManagement.cs       (quản lý khách hàng)
    └── Program.cs
```

## 4. Các endpoint của API

### Categories – `/api/categories`

| Phương thức | Đường dẫn | Mô tả |
|---|---|---|
| GET | `/api/categories` | Lấy toàn bộ nhóm hàng |
| GET | `/api/categories/{id}` | Lấy một nhóm hàng theo ID |
| GET | `/api/categories/search?keyword=` | Tìm theo tên |
| POST | `/api/categories` | Thêm mới |
| PUT | `/api/categories/{id}` | Cập nhật |
| DELETE | `/api/categories/{id}` | Xóa |

### Customers – `/api/customers`

| Phương thức | Đường dẫn | Mô tả |
|---|---|---|
| GET | `/api/customers` | Lấy toàn bộ khách hàng |
| GET | `/api/customers/{id}` | Lấy một khách hàng theo ID |
| GET | `/api/customers/search?keyword=` | Tìm theo tên hoặc số điện thoại |
| POST | `/api/customers` | Thêm mới (trùng SĐT → `409`) |
| PUT | `/api/customers/{id}` | Cập nhật |
| DELETE | `/api/customers/{id}` | Xóa |

### Mã trạng thái HTTP sử dụng

| Mã | Ý nghĩa |
|---|---|
| `200 OK` | Lấy dữ liệu thành công |
| `201 Created` | Thêm mới thành công |
| `204 No Content` | Sửa / xóa thành công |
| `400 Bad Request` | Dữ liệu gửi lên không hợp lệ |
| `404 Not Found` | Không tìm thấy bản ghi |
| `409 Conflict` | Trùng số điện thoại |

## 5. Yêu cầu môi trường

- Windows 10/11
- Visual Studio 2022 (có workload *ASP.NET and web development* và *.NET desktop development*)
- .NET 8 SDK

## 6. Hướng dẫn chạy chương trình

1. Mở file `.sln` bằng Visual Studio 2022.
2. Chuột phải vào **Solution** → **Configure Startup Projects...** → chọn **Multiple startup projects**.
3. Đặt cả hai project là **Start**, trong đó **API nằm trên** (chạy trước), rồi nhấn **OK**.
4. Nhấn **F5**. Trình duyệt mở Swagger UI và cửa sổ WinForms xuất hiện.
5. Ở màn hình chính, chọn **Quản lý Nhóm hàng** hoặc **Quản lý Khách hàng**.

### Lưu ý về địa chỉ (port) của API

Code WinForms gọi API qua `BaseAddress`:

```csharp
BaseAddress = new Uri("http://localhost:5216/api/")
```

Port `5216` phải **trùng với port của API**. Cách kiểm tra: xem thanh địa chỉ khi Swagger mở (ví dụ `http://localhost:5216/swagger`), hoặc mở `Properties/launchSettings.json` của project API và xem mục `applicationUrl`. Nếu port khác, hãy sửa lại `BaseAddress` trong cả `FormCategoryManagement.cs` và `FormCustomerManagement.cs`.

## 7. Kiểm thử

### Trên Swagger UI
1. Chạy API, mở `/swagger`.
2. Chọn từng endpoint → **Try it out** → **Execute** → kiểm tra kết quả.
3. Thử `POST /api/customers` với số điện thoại đã tồn tại (ví dụ `0901122334`) → kết quả mong đợi: `409 Conflict`.

### Trên WinForms
1. Mở form Khách hàng → bảng hiển thị 5 khách hàng mẫu.
2. **Thêm** một khách hàng mới → bảng có thêm dòng.
3. Chọn một dòng → **Cập nhật** → giá trị thay đổi.
4. Chọn một dòng → **Xóa** → dòng biến mất.
5. Nhập tên hoặc số điện thoại vào ô tìm kiếm → **Tìm kiếm** → bảng lọc đúng kết quả.
6. Thêm khách hàng trùng số điện thoại → hiện thông báo thất bại.

## 8. Hình ảnh minh họa

> Chèn ảnh chụp màn hình vào thư mục `images/` rồi bỏ dấu chú thích bên dưới.

<!--
![Swagger UI](images/swagger.png)
![Màn hình chính](images/main-menu.png)
![Quản lý nhóm hàng](images/category.png)
![Quản lý khách hàng](images/customer.png)
-->

## 9. Kiến thức đạt được

- Tạo Web API với ASP.NET Core, xây dựng Controller CRUD và tìm kiếm bằng Query String (`[FromQuery]`) kết hợp LINQ.
- Kiểm thử API bằng Swagger UI.
- Sử dụng `HttpClient` và gói `System.Net.Http.Json` (`GetFromJsonAsync`, `PostAsJsonAsync`, `PutAsJsonAsync`, `DeleteAsync`) để giao tiếp với API.
- Xử lý bất đồng bộ (`async/await`) trên giao diện Windows Forms.
- Hiểu mô hình ứng dụng phân tầng Client – Server.

## 10. Hướng phát triển

- Kết nối cơ sở dữ liệu SQL Server với Entity Framework Core.
- Bổ sung xác thực và phân quyền bằng JWT.
- Mở rộng thêm các phân hệ: Sản phẩm, Đơn hàng, Tồn kho.

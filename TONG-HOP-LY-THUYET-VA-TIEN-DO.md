# Tổng hợp lý thuyết và tiến độ: Lập trình Ứng dụng .NET Core (229162)

> Cập nhật ngày 24/12/2026.
> **Nguồn:** bộ tài liệu `winfrom.zip` (đề cương, 7 bài giảng, thiết kế CSDL, mô tả ứng dụng, mẫu báo cáo, file điểm), hai bài thực hành buổi 5 và 6 (`.docx`), và mã nguồn nhánh `origin/buoi-4`.
> **Mức độ tin cậy:** phần tiến độ lấy từ việc đọc code, **chưa build và chưa chạy thử**.

## Cách dùng file này

| Bạn cần | Đọc mục |
|---|---|
| Ôn lý thuyết, chuẩn bị vấn đáp | Phần A (buổi 1–7) |
| Viết báo cáo Word | "Mẫu báo cáo đồ án" trong Phần A |
| Biết mình đang ở đâu | Phần B |
| Làm tiếp buổi 5, 6 và các tiêu chí còn thiếu | Phần C |

---

# Phần A. Lý thuyết

## Thông tin môn học

- **Thời lượng:** 60 giờ (lý thuyết 30, thực hành 27, kiểm tra 3), môn tích hợp.
- **4 chương theo đề cương:**

| Chương | Nội dung | Số giờ |
|---|---|---|
| 1 | Tổng quan .NET Core và C# | 5 |
| 2 | ASP.NET Core Web API (Controller, HTTP verb, cấu hình, Filter, JWT) | 30 |
| 3 | ADO.NET (Connection, Command, DataReader, DataAdapter, DataSet, DataTable, Transaction) | 10 |
| 4 | Entity Framework Core (DbContext, Model, quan hệ, CRUD, transaction, migration) | 15 |

- **Đánh giá:** quá trình 40% (chuyên cần 5%, bài tập 15%, kiểm tra 20%), đồ án cuối kỳ 60%. Phải dự tối thiểu 80% thời lượng.
- **Đồ án cuối kỳ** chấm theo 50 tiêu chí, mỗi tiêu chí 2 điểm (xem Phần B).

## Thiết kế CSDL đồ án (6 bảng, chuẩn 3NF theo tài liệu)

| Bảng | Cột chính | Ràng buộc đáng nhớ |
|---|---|---|
| `Users` | UserId, Username, PasswordHash, FullName, Role, IsActive | Username duy nhất; Role là Admin, Cashier hoặc Warehouse |
| `Categories` | CategoryId, CategoryName, Description | CategoryName duy nhất |
| `Products` | ProductId, Barcode, ProductName, CategoryId, CostPrice, SellingPrice, StockQuantity, Unit | Barcode duy nhất; giá và tồn kho không âm |
| `Customers` | CustomerId, CustomerName, PhoneNumber, Address, RewardPoints, MembershipRank | PhoneNumber duy nhất; hạng mặc định "Chuẩn" |
| `Orders` | OrderId, OrderCode, CreatedDate, CashierUsername, CustomerId, TotalItems, FinalAmount, RewardPoints | OrderCode duy nhất; CustomerId **NOT NULL** |
| `OrderDetails` | OrderDetailId, OrderId, ProductId, Quantity, UnitPrice, LineTotal | Quantity > 0 |

Quan hệ 1–N: Categories → Products, Customers → Orders, Orders → OrderDetails, Products → OrderDetails.

## Người dùng thấy gì và làm gì

1. **Đăng nhập** (`FormLogin`): gửi tài khoản lên API, nhận JWT.
2. **Màn hình chính:** menu hiện theo quyền. Admin thấy tất cả, thu ngân tập trung vào bán hàng.
3. **Nhóm hàng và sản phẩm:** xem, lọc, phân trang, thêm, sửa, xoá.
4. **Khách hàng:** đăng ký thành viên, tra điểm theo số điện thoại.
5. **Nhân viên:** tạo và khoá tài khoản (Admin).
6. **Bán hàng POS:** quét mã vạch, giỏ hàng, chọn khách, thanh toán; server ghi hoá đơn, trừ kho, cộng điểm trong một transaction.
7. **Báo cáo:** doanh thu theo ca và thu ngân, hàng sắp hết.

**Phân công công nghệ:** EF Core cho phần quản trị (ít nhất khoảng 70% nghiệp vụ: nhóm hàng, sản phẩm, khách hàng, tài khoản). ADO.NET cho thanh toán POS (`SqlTransaction`) và báo cáo (stored procedure, `SqlDataReader`).

---

## Buổi 1: Tổng quan .NET Core, C# hiện đại và Web API

Buổi 1 gồm 5 tiết: nền tảng .NET và CLR, cú pháp C#, kiến trúc SOA và REST, cấu trúc ASP.NET Core, Controller và bài thực chiến `Category`. Đồ án xuyên suốt môn học là **MiniSupermarket** (quản lý bán lẻ và tồn kho siêu thị mini).

### 1. Bối cảnh và đặc điểm của .NET hiện đại

Siêu thị cần chạy trên nhiều thiết bị (máy thu ngân WinForms, web đặt hàng, app kiểm kho), triển khai được lên cloud (Linux hoặc Windows) và chịu tải cao giờ đông khách.

| Tiêu chí | .NET Framework (cũ) | .NET Core / .NET hiện đại |
|---|---|---|
| Hệ điều hành | Chỉ Windows | Windows, Linux, macOS |
| Phạm vi | Đóng gói nguyên khối, cài theo máy | Một SDK cho Web API, Desktop, Mobile, AI |
| Cloud | Khó chạy trên Linux | Chạy được trong container Linux |

- **Đa nền tảng:** viết trên Windows hoặc macOS (Visual Studio, VS Code), triển khai lên Linux/Docker. Lệnh `dotnet new`, `dotnet build`, `dotnet run` giống nhau trên mọi terminal.
- **Mã nguồn mở:** Runtime, trình biên dịch Roslyn và ASP.NET Core công khai trên GitHub (giấy phép MIT, Apache 2.0), không tốn phí bản quyền.
- **LTS và STS:** LTS (.NET 6, 8, 10) hỗ trợ 3 năm, dùng cho sản xuất. STS (.NET 7, 9) hỗ trợ ngắn hơn (xem phần cần cẩn thận), dùng để trải nghiệm tính năng mới.
- **Kestrel:** máy chủ web tích hợp sẵn, nhẹ, I/O bất đồng bộ không chặn, cấp phát bộ nhớ thấp nhờ `Span<T>`, `Memory<T>`.

### 2. NuGet và tệp .csproj

Nguyên lý **Pay-for-Play**: dự án mới chỉ có phần lõi, cần gì thì cài thêm gói NuGet. Ví dụ: `Microsoft.EntityFrameworkCore.SqlServer` (truy xuất SQL Server), `Microsoft.AspNetCore.Authentication.JwtBearer` (JWT), `Swashbuckle.AspNetCore` (Swagger).

```xml
<Project Sdk="Microsoft.NET.Sdk.Web">
  <PropertyGroup>
    <TargetFramework>net8.0</TargetFramework>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
  </PropertyGroup>
  <ItemGroup>
    <PackageReference Include="Swashbuckle.AspNetCore" Version="6.6.2" />
  </ItemGroup>
</Project>
```

### 3. CLR, biên dịch và bộ nhớ

**CLR (CoreCLR)** là môi trường thực thi quản lý chương trình C# khi chạy, với 4 nhiệm vụ: quản lý bộ nhớ, kiểm tra an toàn kiểu (Type Safety), xử lý ngoại lệ có cấu trúc, quản lý luồng (Thread Pool).

**Biên dịch 2 bước:**

1. Roslyn biên dịch `.cs` thành **IL (CIL)**, đóng gói trong `.dll`, không phụ thuộc phần cứng.
2. Khi chạy, **JIT** dịch IL thành mã máy phù hợp CPU đang chạy.

| | Stack | Managed Heap |
|---|---|---|
| Lưu gì | Biến cục bộ kiểu giá trị (`int`, `decimal`, `bool`) và tham chiếu | Dữ liệu thật của đối tượng (`new Product()`, `string`, `List<T>`) |
| Đặc điểm | Rất nhanh, LIFO, tự giải phóng khi hàm kết thúc | Linh hoạt, chia sẻ giữa nhiều phương thức |
| Dọn dẹp | Tự động theo khung hàm | Garbage Collector |

**Garbage Collection 3 thế hệ:**

- **Gen 0:** đối tượng mới tạo (DTO của mỗi request), quét thường xuyên và rất nhanh.
- **Gen 1:** vùng đệm cho đối tượng sống sót qua Gen 0.
- **Gen 2:** đối tượng sống lâu (biến `static`, service Singleton), ít khi quét.

**Tài nguyên ngoài quản lý:** GC chỉ lo bộ nhớ, không đóng hộ kết nối CSDL hay file đúng lúc. Đối tượng thực thi `IDisposable` phải dùng `using`:

```csharp
using var connection = new SqlConnection(connectionString);
connection.Open();
// tự đóng khi ra khỏi phạm vi
```

### 4. Cú pháp C# hiện đại

C# là ngôn ngữ kiểu tĩnh (bắt lỗi kiểu khi biên dịch), có **LINQ** và kết hợp OOP với lập trình hàm.

**Namespace và Global Usings.** Namespace tránh trùng tên lớp. *File-scoped namespace* (C# 10) viết `namespace MiniSupermarket.API.Models;` để bớt một cấp ngoặc. Global Usings nạp sẵn các thư viện cơ bản.

**Object Initializer và Auto-Property:**

```csharp
public class Product
{
    public int ProductId { get; set; }
    public string Barcode { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int StockQuantity { get; set; }
    public bool IsInStock => StockQuantity > 0;   // thuộc tính tính toán, chỉ đọc
}

var p = new Product { ProductId = 1, Price = 12500, StockQuantity = 10 };
```

| Cú pháp | Ý nghĩa |
|---|---|
| `{ get; set; }` | Đọc và ghi tự do |
| `{ get; private set; }` | Đọc công khai, chỉ lớp đó được sửa (mã đơn, ngày tạo) |
| `{ get; init; }` (C# 9) | Chỉ gán lúc khởi tạo, sau đó bất biến |
| `required` (C# 11) | Bắt buộc phải gán khi tạo đối tượng, kiểm tra lúc biên dịch |

```csharp
public class CreateCategoryDto
{
    public required string CategoryName { get; init; }
    public string? Description { get; init; }
}
```

**Nullable Reference Types.** `NullReferenceException` xảy ra khi truy cập thành viên của `null`. Bật NRT thì `string` là cam kết không null, `string?` cho phép null và phải kiểm tra trước khi dùng. Vi phạm chỉ sinh cảnh báo biên dịch.

```csharp
string? name = product?.ProductName;        // ?.  product null thì trả null
string display = name ?? "Chưa có tên";     // ??  giá trị dự phòng
product.Description ??= "Không có mô tả";   // ??= chỉ gán khi đang null
```

**List<T>, LINQ, IEnumerable<T>.** `List<T>` an toàn kiểu, không boxing, tự co giãn (`Add`, `Remove`). `IEnumerable<T>` là giao diện cho mọi tập hợp duyệt được bằng `foreach`; trả `ActionResult<IEnumerable<Category>>` giúp Swagger hiểu kiểu dữ liệu.

```csharp
var item = categories.FirstOrDefault(c => c.CategoryId == 2);  // không thấy thì null
bool exists = categories.Any(c => c.CategoryName == "Đồ uống");
```

**async / await.** Xử lý đồng bộ giữ luồng đứng chờ CSDL, đông khách sẽ cạn Thread Pool. `await` trả luồng về phục vụ request khác, có kết quả thì chạy tiếp. Phương thức trả `Task<T>` và có hậu tố `Async`.

```csharp
public async Task<List<Product>> GetAllProductsAsync()
{
    return await _context.Products.ToListAsync();
}
```

### 5. Kiến trúc SOA và Client - Server

**SOA** tổ chức phần mềm thành các dịch vụ độc lập giao tiếp qua mạng. WinForms **không** nên nối thẳng SQL Server vì: lộ chuỗi kết nối trên máy trạm, đổi nghiệp vụ phải cài lại mọi máy, không tái dùng được cho app khác.

| Tầng | Thành phần | Nhiệm vụ |
|---|---|---|
| Presentation | WinForms POS | Giao diện, gửi HTTP kèm JWT, nhận JSON |
| Service | ASP.NET Core Web API | Kiểm tra quyền, xử lý bán hàng, trừ kho, tính tiền |
| Data | SQL Server (6 bảng) | Lưu trữ, chỉ API được truy cập |

Lợi ích: liên kết lỏng (một backend cho WinForms, web, mobile), tập trung nghiệp vụ, bảo mật nhiều lớp.

### 6. REST và thiết kế RESTful API

**REST** (Representational State Transfer) là tập ràng buộc kiến trúc, không phải thư viện hay giao thức. Mọi đối tượng nghiệp vụ là **tài nguyên** có URI riêng.

6 nguyên tắc: Client - Server, Stateless, Cacheable, Uniform Interface, Layered System, Code on Demand (tùy chọn).

- **Uniform Interface:** định danh bằng URI, thao tác qua biểu diễn JSON, thông điệp tự mô tả (`Content-Type`, status code).
- **Cacheable:** dữ liệu ít đổi (nhóm hàng) có thể lưu đệm.
- **Layered:** client không cần biết đang đi qua firewall hay load balancer.

**Quy tắc URI:**

| Sai | Đúng |
|---|---|
| `GET /api/getAllCategories` | `GET /api/categories` |
| `POST /api/createNewProduct` | `POST /api/products` |
| `POST /api/deleteProductById/5` | `DELETE /api/products/5` |

- Danh từ số nhiều, chữ thường, từ ghép dùng gạch nối (kebab-case).
- Quan hệ cha con: `/api/categories/2/products`.
- Lọc, phân trang dùng query string: `/api/products?pageNumber=1&pageSize=5`.

**Stateless:** máy chủ không lưu phiên; mỗi request phải mang đủ thông tin (ví dụ JWT). Lợi ích: dễ nhân bản nhiều máy chủ, không tốn RAM giữ session. Thách thức "làm sao biết ai đang gọi" được giải bằng **JWT**: đăng nhập đúng thì server cấp token có chữ ký, client lưu và gửi kèm mọi request.

### 7. HTTP và JSON

Một HTTP request có 3 phần: dòng yêu cầu (verb + URI), header, body.

```http
POST /api/products HTTP/1.1
Host: localhost:7123
Authorization: Bearer <token>
Content-Type: application/json

{ "productName": "Bánh Danisa", "price": 135000 }
```

| Verb | CRUD | Ý nghĩa |
|---|---|---|
| GET | Read | Chỉ đọc, không đổi dữ liệu, có thể cache |
| POST | Create | Tạo bản ghi mới (sản phẩm, chốt hóa đơn) |
| PUT | Update | Cập nhật toàn bộ bản ghi |
| DELETE | Delete | Xóa theo ID |

**JSON** là định dạng văn bản dạng key-value, nhẹ hơn XML. API tự **serialize** đối tượng C# thành JSON và ngược lại. Kết quả phân trang thường gồm `currentPage`, `totalPages`, `totalItems`, `items`.

### 8. Cấu trúc dự án và Program.cs

```text
MiniSupermarket.API
├── Controllers/     tiếp nhận request, điều phối, trả response
├── Models/          lớp thực thể ứng với bảng
├── Data/            DbContext
├── DTOs/            đối tượng trao đổi dữ liệu (tạo thêm)
├── Properties/launchSettings.json   cổng chạy khi phát triển
├── appsettings.json                 chuỗi kết nối, khóa JWT
└── Program.cs                       điểm khởi động
```

Từ .NET 6 dùng **Top-level statements** (C# 9): không cần viết `Main`, trình biên dịch tự bọc. Program.cs có 2 giai đoạn:

```csharp
var builder = WebApplication.CreateBuilder(args);
// Giai đoạn 1: đăng ký dịch vụ vào DI container
builder.Services.AddControllers();
builder.Services.AddSwaggerGen();

var app = builder.Build();
// Giai đoạn 2: cấu hình middleware pipeline
app.UseSwagger();
app.UseSwaggerUI();
app.MapControllers();
app.Run();
```

### 9. Dependency Injection và vòng đời dịch vụ

**DI**: hệ thống cấp sẵn đối tượng phụ thuộc cho lớp cần dùng, thay vì lớp tự `new`. Giảm kết dính, dễ viết unit test. **IoC Container** tạo và thu dọn các đối tượng này.

```csharp
public class ProductsController : ControllerBase
{
    private readonly AppDbContext _context;
    public ProductsController(AppDbContext context) => _context = context;
}
```

| Vòng đời | Khi nào tạo mới | Phù hợp |
|---|---|---|
| `AddTransient` | Mỗi lần được yêu cầu | Dịch vụ nhẹ, không trạng thái (mã hóa, gửi email) |
| `AddScoped` | Một lần cho mỗi HTTP request | `DbContext`, repository |
| `AddSingleton` | Một lần cho cả ứng dụng | Cache, cấu hình; phải lo an toàn đa luồng |

### 10. Middleware Pipeline

**Middleware** là các mắt xích xử lý request và response, mỗi mắt xích tự xử lý hoặc chuyển tiếp. Request đi vào theo thứ tự khai báo, response đi ra theo chiều ngược lại.

```csharp
app.UseRouting();
app.UseCors("AllowWinForms");
app.UseAuthentication();   // bạn là ai
app.UseAuthorization();    // bạn được làm gì
app.MapControllers();
```

### 11. Cấu hình appsettings.json

Không ghi cứng cấu hình trong code. Có thể thêm `appsettings.Development.json`, `appsettings.Production.json` theo môi trường.

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=MiniSupermarketDb;Trusted_Connection=True;TrustServerCertificate=True"
  }
}
```

```csharp
var connStr = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDbContext>(opt => opt.UseSqlServer(connStr));
```

### 12. Controller, routing, binding và Swagger

- Tên lớp kết thúc bằng `Controller`. Web API kế thừa **ControllerBase** (có `Ok()`, `NotFound()`, `BadRequest()`); lớp `Controller` dành cho MVC trả HTML (có `View()`, `ViewBag`).
- **[ApiController]:** bắt buộc attribute routing, tự trả 400 khi dữ liệu không hợp lệ, tự suy luận nguồn tham số.
- **Attribute Routing:** `[Route("api/[controller]")]` lấy tên lớp bỏ hậu tố `Controller`; `[HttpGet("{id}")]` khai báo tham số trên đường dẫn.

| Attribute | Lấy dữ liệu từ |
|---|---|
| `[FromRoute]` | Đường dẫn, ví dụ `/api/products/5` |
| `[FromQuery]` | Query string, ví dụ `?pageSize=5` |
| `[FromBody]` | JSON trong body (POST, PUT) |

```csharp
[Route("api/[controller]")]
[ApiController]
public class CategoriesController : ControllerBase
{
    // static để dữ liệu còn giữa các request (chưa có CSDL)
    private static List<Category> _categories = new()
    {
        new Category { CategoryId = 1, CategoryName = "Bánh kẹo & Đồ ăn vặt" }
    };

    [HttpGet]
    public IActionResult GetAllCategories() => Ok(_categories);
}
```

`Category` gồm `CategoryId`, `CategoryName`, `Description?`. **Swagger UI** đọc code sinh trang tài liệu OpenAPI: chạy F5, mở `/swagger`, chọn endpoint, Try it out, Execute.

**Bài tập cuối buổi:** thêm `GET /api/categories/{id}` (không thấy trả 404) và `POST` nhận `[FromBody]` (trả 200).

**Thuật ngữ:** *Payload* là phần dữ liệu trong body; *Endpoint* là URI gọi một chức năng. **Phím tắt:** F5 chạy, Ctrl+K, D định dạng code, Ctrl+. sửa nhanh, `prop`+Tab, `ctor`+Tab.

### Dễ bị hỏi vấn đáp

1. **IL và JIT là gì?** IL là mã trung gian do Roslyn sinh ra, độc lập phần cứng. JIT dịch IL thành mã máy khi chạy.
2. **Stack khác Heap thế nào?** Stack chứa khung hàm và biến cục bộ, tự giải phóng khi hàm kết thúc. Heap chứa đối tượng, do GC dọn.
3. **Đã có GC sao còn cần `using`?** GC không đảm bảo đóng kết nối, file đúng lúc. `using` gọi `Dispose()` ngay khi ra khỏi phạm vi.
4. **Lợi ích của `await` trong Web API?** Luồng được trả lại để phục vụ request khác trong lúc chờ I/O. Nó tăng khả năng chịu tải, không làm một truy vấn chạy nhanh hơn.
5. **Stateless nghĩa là gì?** Server không giữ phiên giữa các request, mỗi request tự mang thông tin xác thực. Nhờ đó dễ mở rộng nhiều máy chủ.
6. **Transient, Scoped, Singleton khác nhau thế nào?** Tạo mới mỗi lần, mỗi request một bản, cả ứng dụng một bản. `DbContext` dùng Scoped.
7. **ControllerBase khác Controller?** `Controller` kế thừa `ControllerBase` và thêm phần View của MVC. Web API chỉ cần `ControllerBase`.
8. **Vì sao thứ tự middleware quan trọng?** Mỗi middleware dựa trên kết quả của bước trước. Authorization chạy trước Authentication thì chưa biết người dùng là ai.

### Chỗ tài liệu sai hoặc cần cẩn thận

- **Hạn hỗ trợ:** bài ghi STS 18 tháng; chính sách hiện hành là 2 năm. LTS 3 năm. **.NET 8 đã hết hỗ trợ ngày 10/11/2026**, LTS hiện hành là .NET 10. Khi làm bài vẫn theo phiên bản giảng viên yêu cầu.
- Số nhóm hàng mẫu: slide mở đầu Tiết 5 nói 15, code mẫu chỉ có 4.
- Cuối bài ghi Buổi 2 là SQL Server và EF Core; thực tế Buổi 2 là Web API, Filter, JWT, còn EF Core ở Buổi 3.
- Ví dụ Object Initializer đặt `namespace ...;` cùng tệp với câu lệnh top-level: không biên dịch được.
- "Stateless" ghi là "bất đồng trạng thái"; đúng là **không trạng thái**.
- "Không còn hàm Main" nên hiểu là không bắt buộc viết; vẫn viết được.
- "Kiểu giá trị lưu ở Stack" chỉ đúng với biến cục bộ; trường kiểu giá trị trong một object nằm trên Heap.
- `[ApiController]` suy luận theo **kiểu tham số** hơn là theo verb: kiểu phức hợp mặc định lấy từ body, kiểu đơn giản từ route hoặc query.
- CORS do trình duyệt áp dụng; WinForms dùng `HttpClient` không bị CORS chặn.
- Cổng 7123 trong ví dụ chỉ để minh họa; dùng cổng trong `launchSettings.json` của dự án.

## Buổi 2: Chuyên sâu Web API, Filter và bảo mật JWT

Buổi 1 còn 3 vấn đề: dữ liệu đầu vào chưa được kiểm tra, chưa bắt lỗi tập trung và log hiệu năng, ai cũng gọi được API sửa xóa. Buổi 2 giải quyết cả ba.

### 1. Chuẩn hóa RESTful

Thiết kế tùy hứng (kiểu RPC) như `POST /api/deleteCategory`, hoặc lỗi nào cũng trả 200 kèm chữ "Error", khiến client không đoán được cách gọi, hỏng cache và khó bảo trì.

| Verb | CRUD | Safe (không đổi dữ liệu) | Idempotent | Status chuẩn |
|---|---|---|---|---|
| GET | Đọc | Có | Có | 200, 404 |
| POST | Tạo | Không | Không | 201, 400 |
| PUT | Cập nhật toàn phần | Không | Có | 200, 204, 404 |
| DELETE | Xóa | Không | Có | 204, 404 |

**Idempotent:** gọi 1 lần hay 10 lần thì trạng thái cuối trên server như nhau.

- **GET:** `/api/products` trả 200; `/api/products/{id}` không có thì 404; lọc bằng `?categoryId=2&page=1`. Không đưa mật khẩu lên query string vì URL bị lưu trong lịch sử và log.
- **POST:** nhận `[FromBody]`, kiểm tra, sinh ID, lưu, trả **201** bằng `CreatedAtAction` (có header `Location`).
- **PUT và PATCH:** PUT gửi đủ mọi trường, trả 204 hoặc 200. PATCH chỉ gửi trường cần đổi (giá bán, trạng thái).
- **DELETE:** kiểm tra tồn tại, xóa, trả 204. **Hard delete** xóa hẳn dòng, dễ vướng khóa ngoại với hóa đơn. **Soft delete** (khuyên dùng) chỉ đặt `IsDeleted = true` hoặc `Status = 0`.

### 2. HTTP Status Code

| Mã | Phương thức C# | Khi nào |
|---|---|---|
| 200 OK | `Ok(data)` | Thành công, có dữ liệu |
| 201 Created | `CreatedAtAction(...)` | Tạo mới thành công |
| 204 No Content | `NoContent()` | Thành công, không có body |
| 400 Bad Request | `BadRequest()` | JSON sai, thiếu trường, vi phạm ràng buộc |
| 401 Unauthorized | `Unauthorized()` | Chưa xác thực: thiếu token, sai chữ ký, hết hạn |
| 403 Forbidden | `Forbid()` | Đã xác thực nhưng không đủ quyền |
| 404 Not Found | `NotFound()` | Không có tài nguyên |
| 409 Conflict | `Conflict()` | Trùng dữ liệu (barcode đã có) |
| 500, 502, 503 | | Lỗi phía server |

2xx là thành công, 4xx là lỗi client, 5xx là lỗi server. **401** là "bạn là ai?" (client chuyển về màn hình đăng nhập). **403** là "bạn không được vào" (client báo không đủ quyền).

### 3. IActionResult và ActionResult<T>

`IActionResult` trả được mọi loại kết quả nhưng Swagger không biết kiểu dữ liệu nếu không khai `[ProducesResponseType]`. `ActionResult<T>` (khuyên dùng) vừa trả `T` vừa trả được `NotFound()`, Swagger tự sinh schema.

```csharp
[HttpGet("{id:int}")]
public ActionResult<Category> GetById(int id)
{
    var item = _categories.FirstOrDefault(c => c.CategoryId == id);
    if (item == null) return NotFound(new { message = $"Không thấy ID {id}" });
    return Ok(item);
}

[HttpPost]
public ActionResult<Category> Create([FromBody] Category newCat)
{
    newCat.CategoryId = _categories.Any() ? _categories.Max(c => c.CategoryId) + 1 : 1;
    _categories.Add(newCat);
    return CreatedAtAction(nameof(GetById), new { id = newCat.CategoryId }, newCat);
}

[HttpDelete("{id:int}")]
public IActionResult Delete(int id)
{
    var item = _categories.FirstOrDefault(c => c.CategoryId == id);
    if (item == null) return NotFound();
    _categories.Remove(item);
    return NoContent();
}
```

Phía WinForms đọc `response.StatusCode` để quyết định: 204 báo thành công, 404 báo không còn tồn tại, 401 về đăng nhập, 403 báo không có quyền.

### 4. Validation: hai tầng

Nguyên tắc: **"Never trust user input"**. Giá âm, tên rỗng làm sai hóa đơn, báo cáo, hoặc tràn cột `NVARCHAR`.

| Tầng | Vai trò | Hạn chế |
|---|---|---|
| Client (WinForms, web) | Báo lỗi ngay, giảm request thừa | Bị bỏ qua bằng Postman, cURL |
| Server (API) | Phòng thủ bắt buộc, áp dụng cho mọi client | |

### 5. Data Annotations

Các attribute trong `System.ComponentModel.DataAnnotations`, được kiểm tra lúc model binding, thay cho nhiều câu `if` trong controller.

| Attribute | Tác dụng |
|---|---|
| `[Required]` | Chặn null, chuỗi rỗng, chỉ khoảng trắng |
| `[StringLength(max, MinimumLength = n)]` | Giới hạn độ dài hai phía |
| `[MaxLength(n)]` | Độ dài tối đa |
| `[Range(min, max)]` | Khoảng giá trị số |
| `[EmailAddress]`, `[Phone]` | Kiểm tra định dạng |
| `[RegularExpression]` | Mẫu riêng, ví dụ SKU `^[A-Z]{2}-\d{4}$` |

Kiểu giá trị (`int`, `decimal`) thiếu trong JSON sẽ nhận 0, nên cần `[Range]` hoặc khai `decimal?`. Trong `ErrorMessage`, `{0}` là tên trường, `{1}`, `{2}` là tham số của attribute. Nên viết thông báo tiếng Việt rõ ràng.

### 6. DTO và Over-Posting

Không nhận thẳng Entity ở POST/PUT. **Over-Posting:** client tự chèn thêm trường như `"role": "Admin"`. **DTO** chỉ chứa trường được phép gửi hoặc xem, và cho phép quy tắc khác nhau giữa tạo mới và cập nhật.

```csharp
public class ProductCreateDto
{
    [Required(ErrorMessage = "Mã vạch không được để trống.")]
    [StringLength(13, MinimumLength = 8, ErrorMessage = "Mã vạch từ 8-13 ký tự.")]
    public string Barcode { get; set; } = string.Empty;

    [Required(ErrorMessage = "Tên sản phẩm là bắt buộc.")]
    [StringLength(150, MinimumLength = 2, ErrorMessage = "Tên từ 2-150 ký tự.")]
    public string ProductName { get; set; } = string.Empty;

    [Range(1000, 500000000, ErrorMessage = "Giá bán từ 1.000đ đến 500 triệu.")]
    public decimal SellingPrice { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "Tồn kho không được âm.")]
    public int StockQuantity { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Vui lòng chọn nhóm hàng hợp lệ.")]
    public int CategoryId { get; set; }
}
```

`CategoryCreateDto` gồm `CategoryName` (`[Required]`) và `Description?`.

### 7. ModelState và ProblemDetails

**Model Binding** chuyển JSON thành tham số C#; lỗi vi phạm được ghi vào `ModelState`; `ModelState.IsValid` cho biết có hợp lệ không.

```csharp
if (!ModelState.IsValid) return BadRequest(ModelState);   // chỉ cần khi không có [ApiController]
```

Có `[ApiController]` thì filter `ModelStateInvalidFilter` tự **ngắt mạch**: trả 400 trước khi vào thân Action. Lỗi theo chuẩn **ProblemDetails (RFC 7807)**:

```json
{
  "title": "One or more validation errors occurred.",
  "status": 400,
  "errors": {
    "Barcode": ["Mã vạch từ 8-13 ký tự."],
    "SellingPrice": ["Giá bán từ 1.000đ đến 500 triệu."]
  }
}
```

WinForms đọc `errors` để hiện bằng MessageBox hoặc ErrorProvider. Kiểm thử bằng cách cố gửi dữ liệu sai trên Swagger/Postman: phải nhận 400 và breakpoint trong Action không dừng.

### 8. Vòng đời request, Middleware và Filter

Giải quyết **cross-cutting concerns** (đo thời gian, bắt lỗi) mà không chép code vào từng Action.

```text
Request → Middleware (HTTPS, CORS, Routing, Authentication...)
        → Filter pipeline → Action → Result
        → Middleware → Response
```

| | Middleware | Filter |
|---|---|---|
| Tầng | HTTP, mọi request (cả file tĩnh, Swagger) | Trong MVC/API, sau định tuyến |
| Biết gì | URL, header, status code | Tên Controller, Action, tham số DTO, ModelState, kết quả |
| Dùng cho | CORS, nén, file tĩnh, xác thực chung | Đo tốc độ Action, validate tùy biến, định dạng kết quả |
| Logging | Lưu lượng mạng, tổng thời gian HTTP, cả 404 sai URL | Audit log nghiệp vụ (ai sửa giá gì) |

**5 loại filter:**

| Filter | Khi nào chạy | Ứng dụng |
|---|---|---|
| Authorization | Đầu tiên | Kiểm tra quyền, ngắt mạch nếu không đủ |
| Resource | Bao quanh phần còn lại | Caching |
| Action | Ngay trước và sau Action | Log, sửa tham số |
| Exception | Khi có ngoại lệ chưa bắt | Xử lý lỗi tập trung |
| Result | Trước và sau khi thực thi kết quả | Định dạng phản hồi |

Thứ tự (mô hình lồng nhau, "củ hành"):

```text
Authorization → Resource (trước) → Model Binding → Action (trước)
  → ACTION → Action (sau) → [Exception nếu có lỗi]
  → Result → Resource (sau)
```

**Action Filter** có `OnActionExecuting` (đọc/sửa `context.ActionArguments`, gán `context.Result` để chặn) và `OnActionExecuted` (đọc kết quả, lỗi). Tạo bằng cách kế thừa `ActionFilterAttribute` hoặc thực thi `IActionFilter`/`IAsyncActionFilter`.

### 9. ExecutionTimeFilter, GlobalExceptionFilter và phạm vi áp dụng

```csharp
public class ExecutionTimeFilter : ActionFilterAttribute
{
    public override void OnActionExecuting(ActionExecutingContext context)
        => context.HttpContext.Items["Timer"] = Stopwatch.StartNew();

    public override void OnActionExecuted(ActionExecutedContext context)
    {
        if (context.HttpContext.Items["Timer"] is Stopwatch sw)
        {
            sw.Stop();
            Console.WriteLine($"[PERF] {context.ActionDescriptor.DisplayName}: {sw.ElapsedMilliseconds} ms");
        }
    }
}

public class GlobalExceptionFilter : IExceptionFilter
{
    public void OnException(ExceptionContext context)
    {
        Console.WriteLine($"[ERROR] {context.Exception.Message}");
        context.Result = new ObjectResult(new
        {
            StatusCode = 500,
            Message = "Hệ thống đang gặp sự cố nội bộ. Vui lòng thử lại sau!"
        }) { StatusCode = 500 };
        context.ExceptionHandled = true;
    }
}
```

Không để lộ StackTrace ra client: ghi log chi tiết nội bộ, chỉ trả thông báo chung.

**3 phạm vi:** Action (một endpoint), Controller (mọi action trong lớp), Global (toàn dự án):

```csharp
builder.Services.AddControllers(options =>
{
    options.Filters.Add<GlobalExceptionFilter>();
    options.Filters.Add<ExecutionTimeFilter>();
});
```

Gắn trực tiếp bằng `[ExecutionTimeFilter]`; filter cần DI thì dùng `[ServiceFilter(typeof(...))]`.

**Chuẩn hóa đầu vào:** `TrimStringsActionFilter` duyệt `ActionArguments` trong `OnActionExecuting` và `.Trim()` các chuỗi (mã vạch, SKU dính khoảng trắng) trước khi vào Action.

### 10. Authentication và Authorization; Session và Token

| | Authentication (xác thực) | Authorization (phân quyền) |
|---|---|---|
| Câu hỏi | Bạn là ai? | Bạn được làm gì? |
| Căn cứ | Username, password, token | Role, permission |
| Thất bại | 401 | 403 |

| | Stateful (Session) | Stateless (JWT) |
|---|---|---|
| Server lưu | Session của từng user | Không lưu trạng thái đăng nhập |
| Mở rộng | Khó chia nhiều máy chủ | Dễ |
| Client | Phụ thuộc cookie, trình duyệt | Hợp WinForms, mobile |

### 11. Cấu trúc JWT

**JWT (RFC 7519)** là chuỗi `Header.Payload.Signature`. Tự chứa (ID, username, role, hạn dùng) và chống sửa nhờ chữ ký.

- **Header:** `{ "alg": "HS256", "typ": "JWT" }`. HS256 đối xứng, RS256 bất đối xứng.
- **Payload:** các **claim**. Claim chuẩn: `sub` (ID), `iss` (bên phát hành), `aud` (bên nhận), `exp` (hết hạn). Thêm tên và role.
- **Signature:** `HMACSHA256(base64Url(header) + "." + base64Url(payload), secretKey)`. Sửa payload (đổi role) thì chữ ký không khớp, server trả 401.

Header và payload chỉ **mã hóa Base64Url, không phải mã bí mật**: ai cũng đọc được, nên không đặt mật khẩu, mã PIN vào payload.

**SymmetricSecurityKey:** một khóa bí mật vừa ký vừa kiểm tra. HS256 cần khóa tối thiểu 256 bit (từ 32 ký tự). Lưu trong `appsettings.json` khi phát triển, biến môi trường hoặc Azure Key Vault khi chạy thật.

### 12. Luồng đăng nhập và cấu hình JWT

1. Client gửi `POST /api/auth/login` với username, password.
2. Server đối chiếu tài khoản, đúng thì tạo JWT.
3. Trả 200 kèm token.
4. WinForms giữ token (`SessionManager`).
5. Các request sau gửi `Authorization: Bearer <token>`.
6. Middleware kiểm tra chữ ký, hạn dùng rồi mới cho vào Controller.

```bash
dotnet add package Microsoft.AspNetCore.Authentication.JwtBearer --version 8.0.8
```

Phiên bản gói phải khớp TargetFramework (net8.0 dùng 8.x).

```json
{
  "Jwt": {
    "Key": "<khóa bí mật ít nhất 32 ký tự, không đưa lên Git>",
    "Issuer": "https://minisupermarket.api.local",
    "Audience": "https://minisupermarket.client.local",
    "DurationInHours": 8
  }
}
```

```csharp
public record LoginRequestDto(string Username, string Password);

[HttpPost("login")]
public IActionResult Login([FromBody] LoginRequestDto req)
{
    var user = FindAndVerifyUser(req);   // tên hàm minh họa: tra cứu và kiểm tra mật khẩu
    if (user == null) return Unauthorized(new { message = "Sai tài khoản hoặc mật khẩu!" });
    return Ok(new { Token = GenerateJwtToken(user), user.Username, user.Role });
}

private string GenerateJwtToken(User user)
{
    var claims = new[]
    {
        new Claim(JwtRegisteredClaimNames.Sub, user.UserId.ToString()),
        new Claim(ClaimTypes.Name, user.Username),
        new Claim(ClaimTypes.Role, user.Role)
    };
    var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
    var token = new JwtSecurityToken(
        issuer: _config["Jwt:Issuer"],
        audience: _config["Jwt:Audience"],
        claims: claims,
        expires: DateTime.UtcNow.AddHours(8),
        signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256));
    return new JwtSecurityTokenHandler().WriteToken(token);
}
```

```csharp
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!))
        };
    });
// pipeline: app.UseAuthentication(); phải đứng TRƯỚC app.UseAuthorization();
```

### 13. Phân quyền theo vai trò (RBAC)

Ba bộ phận: Admin (quản trị), Cashier (thu ngân), Warehouse (thủ kho).

| Chức năng | Admin | Cashier | Warehouse |
|---|---|---|---|
| Xem danh mục, sản phẩm | Có | Có | Có |
| Thêm/sửa/xóa nhóm hàng, nhân sự | Có | Không | Không |
| Bán hàng POS, lập hóa đơn | Có | Có | Không |
| Nhập kho, kiểm kho, cập nhật tồn | Có | Không | Có |
| Báo cáo doanh thu, lợi nhuận | Có | Không | Không |

Bộ dữ liệu thực hành có **15 tài khoản**: 3 Admin (`admin01`, `admin02`, `manager01`), 6 Cashier (`cashier01`-`cashier06`), 6 Warehouse (`kho01`-`kho06`). Mật khẩu mẫu xem trong slide gốc.

```csharp
[Authorize]                                   // cả controller phải đăng nhập
[Route("api/[controller]")]
[ApiController]
public class ProductsController : ControllerBase
{
    [HttpGet]
    [AllowAnonymous]                          // ngoại lệ công khai
    public IActionResult GetPublicCatalog() => Ok();

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public IActionResult Delete(int id) => NoContent();

    [HttpPut("{id}/stock")]
    [Authorize(Roles = "Admin,Warehouse")]    // dấu phẩy nghĩa là HOẶC
    public IActionResult UpdateStock(int id, int qty) => Ok();
}
```

Tên role trong attribute phải khớp chính xác (kể cả hoa thường) với claim trong token. `PosController` đặt `[Authorize(Roles = "Admin,Cashier")]`.

### 14. Swagger Bearer và kiểm thử

```csharp
builder.Services.AddSwaggerGen(c =>
{
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer",
        In = ParameterLocation.Header,
        Description = "Nhập: Bearer {token}"
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        { new OpenApiSecurityScheme { Reference = new OpenApiReference
            { Type = ReferenceType.SecurityScheme, Id = "Bearer" } }, Array.Empty<string>() }
    });
});
```

Kịch bản 4 bước: chưa đăng nhập gọi `GET /api/categories` nhận 401; đăng nhập `cashier01`, bấm Authorize dán `Bearer <token>`; gọi lại GET nhận 200; gọi `DELETE /api/categories/1` nhận 403.

### 15. WinForms: phiên đăng nhập và token hết hạn

```csharp
public static class SessionManager
{
    public static string? JwtToken { get; set; }
    public static string? Username { get; set; }
    public static string? Role { get; set; }
    public static bool IsLoggedIn => !string.IsNullOrEmpty(JwtToken);
    public static void Clear() => JwtToken = Username = Role = null;
}

client.DefaultRequestHeaders.Authorization =
    new AuthenticationHeaderValue("Bearer", SessionManager.JwtToken);
```

Bài tập mở rộng: đặt token sống 1 phút với `ClockSkew = TimeSpan.Zero` để thấy 401 sau 60 giây; WinForms gặp 401 thì `SessionManager.Clear()`, báo phiên hết hạn, mở lại `frmLogin`; tìm hiểu **Refresh Token**.

### Dễ bị hỏi vấn đáp

1. **401 khác 403?** 401 là chưa xác thực hoặc token không hợp lệ. 403 là đã xác thực nhưng không đủ quyền.
2. **Vì sao POST không idempotent?** Mỗi lần gọi có thể tạo thêm một bản ghi. PUT, DELETE gọi lại vẫn cho cùng trạng thái cuối.
3. **Bỏ `[ApiController]` thì còn tự trả 400 không?** Không. `ModelState` vẫn được ghi lỗi nhưng phải tự kiểm tra và trả `BadRequest(ModelState)`.
4. **Vì sao dùng DTO?** Tránh over-posting, tách quy tắc validate, không lộ cấu trúc bảng.
5. **Muốn audit log ai xóa sản phẩm id nào thì dùng gì?** Action Filter, vì đọc được `ActionArguments` và `HttpContext.User`.
6. **Vì sao không để mật khẩu trong payload JWT?** Payload chỉ là Base64Url, ai có token cũng giải mã được. Chữ ký chỉ chống sửa, không che nội dung.
7. **Đảo `UseAuthentication` và `UseAuthorization` thì sao?** Phân quyền chạy khi chưa biết người dùng, endpoint được bảo vệ trả 401 dù token đúng.
8. **Vì sao nên soft delete?** Giữ lịch sử kế toán và không phá tham chiếu từ hóa đơn cũ.

### Chỗ tài liệu sai hoặc cần cẩn thận

- Ví dụ gửi dữ liệu sai nói có **4 lỗi**, nhưng payload không có `categoryId` (mặc định 0, vi phạm `[Range]`) nên phải là **5**.
- `[ServiceFilter]` yêu cầu đăng ký filter vào DI (`builder.Services.AddScoped<ExecutionTimeFilter>()`); bài không nêu. Gắn cùng filter ở global, controller và action sẽ chạy lặp và ghi đè `Items["Timer"]`.
- Exception Filter **không** bắt lỗi ở middleware, resource filter, result filter hay lúc ghi kết quả. Không nên hiểu là bắt "mọi lỗi".
- Vì `[ApiController]` ngắt mạch sớm, request sai validation thường không đi qua ExecutionTimeFilter.
- `[Authorize]` ở controller và `[Authorize(Roles)]` ở action đều phải thỏa (VÀ); chỉ các role trong cùng chuỗi mới là HOẶC.
- Code login mẫu so sánh mật khẩu dạng thô; thực tế phải lưu và so sánh **hash** (Buổi 3 có cột `PasswordHash`). Code mẫu cũng lược phần khai báo `_config`, `_users`.
- Cấu hình có `DurationInHours` nhưng code ghi cứng `AddHours(8)`.
- Mặc định `ClockSkew` là 5 phút, nên token còn được chấp nhận thêm một lúc sau `exp`.
- Buổi 1 đặt tên section `JwtSettings:SecretKey`, Buổi 2 dùng `Jwt:Key`; chọn một và dùng nhất quán.
- Ví dụ HttpClient dùng cổng 7123; thay bằng cổng thật của API.

## Buổi 3: Tích hợp SQL Server và Entity Framework Core (Code-First)

Mục tiêu: chuyển dữ liệu từ RAM sang CSDL thật, dùng EF Core Code-First, quản lý cấu trúc bằng Migrations, truy vấn bất đồng bộ bằng LINQ.

### 1. Hạn chế của In-Memory và SQL Server

Dữ liệu trên RAM mất khi tắt API, không có khóa ngoại, không đảm bảo ACID khi giao dịch nhiều. **SQL Server** là hệ quản trị CSDL quan hệ của Microsoft, kho trung tâm của đồ án; quan sát bằng **SSMS**.

| Khái niệm | Ý nghĩa |
|---|---|
| Table | Tập dữ liệu gồm hàng (record) và cột (field) |
| Primary Key | Định danh duy nhất mỗi dòng |
| Foreign Key | Liên kết giữa các bảng |

### 2. Sơ đồ 6 bảng của đồ án

| Bảng | Cột chính | Vai trò |
|---|---|---|
| Users | UserId (PK), Username, PasswordHash, FullName, Role, IsActive | Nhân viên, phân quyền |
| Categories | CategoryId (PK), CategoryName (unique), Description | Nhóm hàng |
| Products | ProductId (PK), Barcode, ProductName, CategoryId (FK), CostPrice, SellingPrice, StockQuantity | Hàng hóa, tồn kho |
| Customers | CustomerId (PK), CustomerName, PhoneNumber (unique), Address, RewardPoints, MembershipRank | Khách thân thiết |
| Orders | OrderId (PK), OrderCode, CreatedDate, CashierUsername, CustomerId (FK), TotalItems, FinalAmount | Hóa đơn |
| OrderDetails | OrderDetailId (PK), OrderId (FK), ProductId (FK), Quantity, UnitPrice, LineTotal | Chi tiết hóa đơn |

### 3. ORM

**ORM (Object-Relational Mapping)** tự chuyển đổi giữa bảng quan hệ và đối tượng C#, giải quyết **Impedance Mismatch** (OOP dùng class, kế thừa, tham chiếu; CSDL dùng bảng, dòng, khóa ngoại).

Lợi ích: viết ít SQL, dễ bảo trì, tham số hóa truy vấn nên chống SQL Injection, dễ đổi hệ CSDL (SQL Server, MySQL, PostgreSQL).

### 4. Entity Framework Core

ORM mã nguồn mở chính thức của Microsoft, đa nền tảng. 4 tính năng chính:

- **Querying:** truy vấn bằng LINQ.
- **Change Tracking:** theo dõi đối tượng được thêm, sửa, xóa để sinh SQL.
- **Saving:** `SaveChanges()` / `SaveChangesAsync()`.
- **Migrations:** quản lý lịch sử cấu trúc CSDL bằng code.

| Cách tiếp cận | Mô tả |
|---|---|
| Database-First | Có CSDL trước, sinh ngược ra class |
| Model-First | Vẽ sơ đồ trực quan, sinh CSDL và code |
| Code-First (đồ án dùng) | Viết class C# trước, EF tạo CSDL |

Chọn Code-First vì hợp tư duy OOP, quản lý cấu trúc ngay trong Solution, không phải tạo bảng bằng tay.

**Quy trình 5 bước:** viết Model và annotations; viết DbContext; cấu hình chuỗi kết nối và đăng ký DI; `Add-Migration`; `Update-Database`.

| ADO.NET | EF Core |
|---|---|
| Tự viết SQL, tự mở đóng kết nối, tự đọc `SqlDataReader` | Làm việc với tập đối tượng |
| Dài, dễ lỗi | Ngắn, an toàn kiểu |

### 5. Entity và Data Annotations

**Entity** là lớp C# thường (POCO) đại diện cho một bảng; tên lớp số ít (`Category`), bảng số nhiều (`Categories`).

| Annotation | Tác dụng |
|---|---|
| `[Table("Categories")]` | Đặt tên bảng |
| `[Key]` | Khóa chính |
| `[DatabaseGenerated(DatabaseGeneratedOption.Identity)]` | Tự tăng |
| `[Column(TypeName = "decimal(18,2)")]` | Kiểu cột cho số tiền |
| `[Required]` | NOT NULL |
| `[StringLength(100)]` | Độ dài tối đa |
| `[Phone]`, `[EmailAddress]` | Kiểm tra định dạng |
| `[ForeignKey("CategoryId")]` | Chỉ khóa ngoại của navigation |
| `[JsonIgnore]` | Bỏ thuộc tính khi serialize |

```csharp
[Table("Categories")]
public class Category
{
    [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int CategoryId { get; set; }

    [Required, StringLength(100)]
    public string CategoryName { get; set; } = string.Empty;

    [StringLength(255)]
    public string? Description { get; set; }

    [JsonIgnore]
    public ICollection<Product> Products { get; set; } = new List<Product>();
}

[Table("Products")]
public class Product
{
    [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int ProductId { get; set; }

    [Required, StringLength(50)] public string Barcode { get; set; } = string.Empty;
    [Required, StringLength(150)] public string ProductName { get; set; } = string.Empty;
    [Column(TypeName = "decimal(18,2)")] public decimal SellingPrice { get; set; }
    public int StockQuantity { get; set; }

    public int CategoryId { get; set; }
    [ForeignKey("CategoryId")] public virtual Category? Category { get; set; }
}
```

### 6. Quan hệ

| Kiểu | Ví dụ |
|---|---|
| 1-1 | Một đối tượng gắn đúng một đối tượng khác |
| 1-N | Một nhóm hàng có nhiều sản phẩm (phổ biến nhất) |
| N-N | Sản phẩm và hóa đơn, qua bảng `OrderDetails` |

Trong quan hệ 1-N, phía "một" có `ICollection<Product>`, phía "nhiều" có khóa ngoại `CategoryId` và navigation `Category`. Hai navigation trỏ qua lại gây **vòng lặp khi serialize JSON**, nên đặt `[JsonIgnore]` ở phía tập hợp.

### 7. DbContext, chuỗi kết nối và đăng ký

**DbContext** đại diện một phiên làm việc với CSDL: quản lý kết nối, change tracking, thực thi truy vấn. `DbSet<T>` ứng với một bảng.

```csharp
public class SupermarketDbContext : DbContext
{
    public SupermarketDbContext(DbContextOptions<SupermarketDbContext> options)
        : base(options) { }

    public DbSet<Category> Categories { get; set; }
    public DbSet<Product> Products { get; set; }
}
```

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=MiniSupermarketDb;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

```csharp
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<SupermarketDbContext>(options =>
    options.UseSqlServer(connectionString));
```

Chuỗi kết nối gồm tên máy chủ (`Server`), tên CSDL (`Database`) và cách xác thực.

### 8. Data Seeding

Chèn dữ liệu mẫu khi chạy migration, khai báo trong `OnModelCreating`. Phải gán sẵn khóa chính.

```csharp
protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    base.OnModelCreating(modelBuilder);
    modelBuilder.Entity<Category>().HasData(
        new Category { CategoryId = 1, CategoryName = "Bánh kẹo", Description = "Snack" });
}
```

### 9. Migrations

**Migration** theo dõi và đồng bộ thay đổi của model vào CSDL: giữ code và CSDL khớp nhau, nâng cấp bảng giữ dữ liệu cũ, làm việc nhóm qua Git.

| Gói NuGet | Vai trò |
|---|---|
| `Microsoft.EntityFrameworkCore.SqlServer` | Provider cho SQL Server |
| `Microsoft.EntityFrameworkCore.Tools` | Lệnh trong Package Manager Console |
| `Microsoft.EntityFrameworkCore.Design` | Hỗ trợ lúc thiết kế, phân tích DbContext |

Mở PMC: Tools → NuGet Package Manager → Package Manager Console; kiểm tra **Default project** là project API.

```powershell
Add-Migration InitialCreateDatabase
Update-Database
```

Ngoài bài giảng, nếu không dùng Visual Studio thì lệnh CLI tương đương (cần công cụ `dotnet-ef`):

```bash
dotnet ef migrations add InitialCreateDatabase
dotnet ef database update
```

- **Add-Migration** so model hiện tại với snapshot, sinh file có `Up()` (tạo bảng, cột, khóa ngoại, `InsertData`) và `Down()` (hoàn tác).
- **Update-Database** đọc chuỗi kết nối, tạo CSDL nếu chưa có, chạy các migration chưa áp dụng.
- Bảng **`__EFMigrationsHistory`** ghi migration đã chạy để không chạy lại.
- **Khi đổi model:** sửa model/DbContext, `Add-Migration <Tên>`, `Update-Database`.
- **Kiểm tra:** SSMS → Databases → MiniSupermarketDb → Tables.

### 10. LINQ to Entities và bất đồng bộ

EF chuyển biểu thức LINQ thành SQL gửi xuống server. Đồng bộ thì luồng bị khóa khi chờ I/O; bất đồng bộ thì luồng phục vụ request khác.

| Hàm | Công dụng |
|---|---|
| `ToListAsync()` | Lấy danh sách |
| `FindAsync(id)` | Tìm theo khóa chính (xem đối tượng đang theo dõi trước, rồi mới truy vấn) |
| `FirstOrDefaultAsync(...)` | Dòng đầu tiên thỏa điều kiện |
| `SaveChangesAsync()` | Ghi thêm, sửa, xóa xuống CSDL |

**AsNoTracking()** bỏ theo dõi đối tượng, đọc nhanh và nhẹ hơn (bài giảng nêu 20-30%, chỉ là con số tham khảo). Dùng cho truy vấn chỉ đọc.

### 11. CRUD bất đồng bộ với EF Core

```csharp
private readonly SupermarketDbContext _context;
public CategoriesController(SupermarketDbContext context) => _context = context;

[HttpGet]
public async Task<IActionResult> GetAll()
    => Ok(await _context.Categories.AsNoTracking().ToListAsync());

[HttpGet("{id}")]
public async Task<IActionResult> GetById(int id)
{
    var cat = await _context.Categories.FindAsync(id);
    if (cat == null) return NotFound(new { message = "Không tìm thấy nhóm hàng!" });
    return Ok(cat);
}

[HttpGet("search")]
public async Task<IActionResult> Search([FromQuery] string keyword)
    => Ok(await _context.Categories
        .Where(c => c.CategoryName.Contains(keyword))   // thành LIKE trong SQL
        .ToListAsync());

[HttpPost]
public async Task<IActionResult> Create([FromBody] Category newCat)
{
    _context.Categories.Add(newCat);
    await _context.SaveChangesAsync();                  // SQL Server sinh ID
    return CreatedAtAction(nameof(GetById), new { id = newCat.CategoryId }, newCat);
}

[HttpPut("{id}")]
public async Task<IActionResult> Update(int id, [FromBody] Category updateCat)
{
    var cat = await _context.Categories.FindAsync(id);
    if (cat == null) return NotFound(new { message = "Không tìm thấy!" });
    cat.CategoryName = updateCat.CategoryName;
    cat.Description = updateCat.Description;
    await _context.SaveChangesAsync();
    return NoContent();
}

[HttpDelete("{id}")]
public async Task<IActionResult> Delete(int id)
{
    var cat = await _context.Categories.FindAsync(id);
    if (cat == null) return NotFound(new { message = "Không tìm thấy!" });
    _context.Categories.Remove(cat);
    await _context.SaveChangesAsync();
    return NoContent();
}
```

### 12. Entity States

| Trạng thái | Ý nghĩa |
|---|---|
| Added | Chờ INSERT |
| Modified | Chờ UPDATE |
| Deleted | Chờ DELETE |
| Unchanged | Vừa đọc lên, chưa sửa |
| Detached | DbContext không theo dõi (ví dụ đọc bằng `AsNoTracking`) |

### 13. Kiểm thử và kết nối WinForms

- Swagger: GET lấy từ SQL Server, POST trả 201, PUT trả 204, DELETE xóa đúng.
- Đối soát trong SSMS: `SELECT * FROM dbo.Categories;`
- WinForms giữ nguyên `HttpClient` và `System.Net.Http.Json`; chỉ cần `BaseAddress` đúng cổng API. Tắt mở lại ứng dụng dữ liệu vẫn còn. Đây là lợi ích của Client - Server.

### 14. Lỗi thường gặp

| Lỗi | Cách xử lý |
|---|---|
| `Cannot open database "MiniSupermarketDb"` | Kiểm tra tên Server/Instance (`localhost`, `.\SQLEXPRESS`), đã chạy `Update-Database` chưa, quyền đăng nhập |
| Lỗi chứng chỉ (certificate) | Thêm `TrustServerCertificate=True` (cho môi trường phát triển) |
| `Add-Migration is not recognized` | Cài `Microsoft.EntityFrameworkCore.Tools` |

**Toàn vẹn tham chiếu:** không thêm được sản phẩm với `CategoryId` không tồn tại. Việc xóa nhóm hàng còn sản phẩm phụ thuộc cấu hình delete behavior (xem phần cần cẩn thận).

### 15. Bài tập và tổng kết

- Chuyển `CategoriesController` sang EF Core, kiểm thử trên Swagger và WinForms.
- **Bài mở rộng Customers:** model `Customer`, `DbSet<Customer>`, migration, API CRUD, màn hình WinForms.
- Tiến trình môn: Buổi 1 Client-Server và CRUD trên RAM; Buổi 2 JWT và phân quyền; Buổi 3 lưu trữ bằng SQL Server. Buổi 4 là phân hệ Sản phẩm: liên kết Categories, **Eager Loading** (`Include`), ComboBox và tra cứu Barcode trên WinForms.

### Dễ bị hỏi vấn đáp

1. **Code-First khác Database-First?** Code-First viết class rồi EF tạo CSDL; Database-First có CSDL trước rồi sinh class.
2. **ORM là gì, chống SQL Injection ra sao?** Là ánh xạ đối tượng sang bảng. EF truyền giá trị bằng tham số thay vì nối chuỗi.
3. **`Up()` và `Down()` để làm gì?** `Up()` áp dụng thay đổi, `Down()` hoàn tác về phiên bản trước.
4. **Khi nào dùng `AsNoTracking()`?** Truy vấn chỉ đọc. Không dùng nếu định sửa đối tượng rồi gọi `SaveChanges`.
5. **`__EFMigrationsHistory` dùng làm gì?** Ghi các migration đã chạy để không chạy lại.
6. **Vì sao cần `[JsonIgnore]`?** Navigation trỏ vòng làm serialize JSON bị lỗi chu trình.
7. **Đã gọi `Remove()` mà CSDL chưa đổi, vì sao?** `Remove` chỉ đánh dấu trạng thái Deleted; phải gọi `SaveChangesAsync()`.
8. **Xóa nhóm hàng còn sản phẩm thì sao?** Mặc định EF Core xóa dây chuyền (cascade) vì quan hệ bắt buộc; muốn chặn phải cấu hình `Restrict`.

### Chỗ tài liệu sai hoặc cần cẩn thận

- **Quan trọng nhất:** bài nói không thể xóa nhóm hàng đang chứa sản phẩm. Với `CategoryId` kiểu `int` (bắt buộc), mặc định EF Core là **Cascade**: xóa nhóm sẽ xóa luôn sản phẩm. Muốn đúng như bài nói phải cấu hình thêm:

```csharp
modelBuilder.Entity<Product>()
    .HasOne(p => p.Category)
    .WithMany(c => c.Products)
    .HasForeignKey(p => p.CategoryId)
    .OnDelete(DeleteBehavior.Restrict);
```

- `CategoryName` và `PhoneNumber` được ghi là unique nhưng model mẫu không khai báo. Cần thêm, ví dụ `modelBuilder.Entity<Category>().HasIndex(c => c.CategoryName).IsUnique();`.
- Bài nói kiểm tra SSMS thấy Categories và Products có **5 dòng** mẫu, nhưng code seeding chỉ chèn 1 nhóm hàng, không có sản phẩm.
- Model `Product` mẫu thiếu `CostPrice`; model `Category` mẫu thiếu `ICollection<Product>` dù bài có nói đến.
- Bài nói 6 bảng đạt 3NF, nhưng `TotalItems`, `FinalAmount`, `LineTotal` là dữ liệu tính được (lưu lại có chủ đích thì phải giữ đồng bộ). `CashierUsername` không phải khóa ngoại tới `Users`.
- POST/PUT mẫu nhận thẳng Entity, trái khuyến nghị dùng DTO của Buổi 2.
- Lỗi vòng lặp JSON thường là ngoại lệ phát hiện chu trình khi serialize, không phải "tràn bộ nhớ" theo nghĩa hết RAM.
- Lỗi chứng chỉ xuất hiện vì thư viện kết nối SQL Server bản mới mặc định mã hóa và kiểm tra chứng chỉ, không phải do .NET 8 tự yêu cầu.
- Câu "WinForms không phải sửa gì" chỉ đúng với việc đổi nơi lưu trữ; nếu API đã bật JWT của Buổi 2 thì client phải đăng nhập và gửi token.

## Buổi 4: Kiến trúc Shell và điều hướng phân quyền trên WinForms

Dự án áp dụng: hệ thống quản lý bán lẻ và tồn kho siêu thị mini (MiniSupermarket), với ba vai trò Admin (quản trị), Cashier (thu ngân), Warehouse (thủ kho).

Mục tiêu: xây ứng dụng một cửa sổ, chia vùng bằng Dock, nhúng Form con động, ẩn hiện chức năng theo vai trò (RBAC).

### 1. Vấn đề của giao diện WinForms cổ điển

- `Show()` mở nhiều Form rời rạc: cửa sổ tràn lan, che khuất nhau.
- `ShowDialog()` mở hộp thoại modal: chặn thao tác ở cửa sổ khác cho tới khi đóng.
- Nhiều cửa sổ độc lập làm khó đồng bộ trạng thái đăng nhập.

Giải pháp là Single-Window Interface: toàn bộ phần mềm chạy trong một khung chính, giống Slack, Teams hay máy POS.

### 2. Kiến trúc Shell

Shell là "vỏ bọc" điều phối toàn ứng dụng, gồm:

- **Phần tĩnh (Static Shell):** menu trái và header, không bị tải lại.
- **Phần động (Workspace Host):** vùng trống để nạp màn hình nghiệp vụ theo yêu cầu.

| Vùng | Dock | Kích thước và màu | Nội dung |
|---|---|---|---|
| `panelSidebar` | Left | Width 230, RGB(24, 30, 48) | Logo ở đỉnh, nút nghiệp vụ, Đăng xuất ở đáy |
| `panelTopHeader` | Top | Height 60, trắng | `lblTitle` (đậm 14pt), `lblUserInfo` canh phải |
| `panelMainContent` | Fill | RGB(244, 245, 247) | Chứa Form con; không đặt sẵn control lúc thiết kế |

`lblUserInfo` hiển thị dạng `Nhân viên: [Tên] | Vai trò: [Role]`.

### 3. Dock, Anchor và thứ tự docking

- **Dock:** gắn control vào một cạnh của vùng chứa (Top, Bottom, Left, Right) hoặc lấp đầy (Fill).
- **Anchor:** giữ khoảng cách không đổi từ mép control tới cạnh vùng chứa khi co giãn.
- Ba panel chính phải dùng Dock, không dùng tọa độ tuyệt đối.

Thứ tự kéo thả trong Designer: `panelSidebar` (Left), rồi `panelTopHeader` (Top), cuối cùng `panelMainContent` (Fill). Sai thứ tự thì panel Fill đè lên Sidebar hoặc Header. Nguyên nhân là Z-order: WinForms dock theo thứ tự Z ngược, control nằm sau cùng được chia chỗ trước.

### 4. Cấu hình FormMainShell

```csharp
this.ClientSize = new Size(1280, 720);      // chuẩn HD cho màn hình quầy POS
this.MinimumSize = new Size(1024, 600);
this.StartPosition = FormStartPosition.CenterScreen;
this.Text = "Hệ thống Quản lý Bán lẻ & Tồn kho Siêu thị Mini";
```

### 5. Nút menu phẳng và hiệu ứng đang chọn

Quy cách nút: `FlatStyle = Flat`, `FlatAppearance.BorderSize = 0`, `Height = 45`, `TextAlign = MiddleLeft`, chữ trắng.

```csharp
private void HighlightActiveButton(Button activeButton)
{
    foreach (Control ctrl in panelSidebar.Controls)
        if (ctrl is Button btn && btn != btnLogout)
            btn.BackColor = Color.FromArgb(24, 30, 48);    // trả về màu gốc
    activeButton.BackColor = Color.FromArgb(41, 100, 180); // tô nút đang chọn
}
```

Đăng xuất đặt trong panel phụ (`Dock = Bottom`, `Height = 60`), tách khỏi nhóm nút nghiệp vụ để tránh bấm nhầm, và luôn hỏi xác nhận `MessageBoxButtons.YesNo`.

### 6. MDI cổ điển và Single Panel Workspace

| Tiêu chí | MDI (`IsMdiContainer = true`) | Single Panel Workspace |
|---|---|---|
| Cửa sổ con | Di chuyển lộn xộn, có viền | Phẳng, `Dock = Fill`, không viền |
| Hiển thị | Dễ bị thu nhỏ, che khuất | Chỉ một màn hình nghiệp vụ |
| Phù hợp | Kiểu cũ | POS, ERP hiện đại |

### 7. Vì sao nhúng được Form vào Panel

Cây kế thừa: `Object → MarshalByRefObject → Component → Control → ScrollableControl → ContainerControl → Form`. Form cũng là một `Control`, nên thêm được vào `Controls` của Panel như TextBox hay Button.

Bộ bốn thao tác:

| Thao tác | Tác dụng |
|---|---|
| `TopLevel = false` | Bỏ quyền cửa sổ cấp cao nhất; thiếu dòng này `Controls.Add` ném `ArgumentException` |
| `FormBorderStyle = None` | Bỏ thanh tiêu đề, viền, nút thu nhỏ và đóng |
| `Dock = Fill` | Tự co giãn theo vùng chứa |
| `BringToFront()` | Đưa lên lớp trên cùng |

### 8. Hàm điều hướng dùng chung OpenChildForm

```csharp
private Form? _activeForm;

private void OpenChildForm(Form childForm, string screenTitle, Button senderButton)
{
    _activeForm?.Close();                 // giải phóng màn hình cũ
    HighlightActiveButton(senderButton);
    _activeForm = childForm;
    childForm.TopLevel = false;
    childForm.FormBorderStyle = FormBorderStyle.None;
    childForm.Dock = DockStyle.Fill;
    panelMainContent.Controls.Clear();
    panelMainContent.Controls.Add(childForm);
    lblTitle.Text = screenTitle.ToUpper(); // đồng bộ tiêu đề (breadcrumb)
    childForm.BringToFront();
    childForm.Show();                     // quên dòng này sẽ thấy vùng trống
}

private void btnCategory_Click(object sender, EventArgs e) =>
    OpenChildForm(new FormCategoryManagement(), "Quản lý danh mục", btnCategory);
```

### 9. Vòng đời và rò rỉ bộ nhớ

- `Controls.Clear()` không giải phóng Form cũ; phải giữ tham chiếu `_activeForm` và gọi `Close()`. Với Form mở bằng `Show()`, `Close()` kéo theo `Dispose` (giải phóng handle GDI, bitmap, font).
- Hai nguyên nhân rò rỉ: đăng ký sự kiện static mà không hủy, và `Timer` hoặc thread nền chưa dừng.
- Quy tắc: hủy tác vụ ngầm trong `FormClosing` hoặc `Dispose`.

### 10. Form con và UserControl

| Form con | UserControl |
|---|---|
| Chạy thử độc lập được | Phải gắn vào một Form |
| Có `Load`, `FormClosing`, `Activated` | Nhẹ hơn về handle |
| Hợp với màn hình hoàn chỉnh (POS, Sản phẩm) | Hợp với khối dùng lại (card, ô tìm kiếm) |

### 11. Phím tắt và KeyPreview

Form con cần bắt Enter (quét mã) hay F9 (thanh toán) thì đặt `KeyPreview = true` để Form nhận phím trước control đang focus. Form cha chỉ bắt phím hệ thống chung (F1 trợ giúp, Ctrl+L khóa màn hình) để không "nuốt" phím của Form con.

### 12. RBAC và quản lý phiên

Phân quyền theo vai trò (Role-Based Access Control):

- Cashier: bán hàng và tra cứu điểm khách; không được xem giá nhập hay sửa sản phẩm.
- Warehouse: nhập hàng, kiểm kê, cập nhật danh mục; không được thu tiền.
- Admin: toàn quyền, gồm chiết khấu, tài khoản, doanh thu.

Lớp tĩnh giữ phiên đăng nhập suốt vòng đời ứng dụng:

```csharp
public static class SessionManager
{
    public static string JwtToken { get; set; } = string.Empty;
    public static string CurrentUsername { get; set; } = string.Empty;
    public static string CurrentFullName { get; set; } = string.Empty;
    public static string CurrentRole { get; set; } = string.Empty;
    public static bool IsLoggedIn => !string.IsNullOrEmpty(JwtToken);
}
```

Ma trận quyền:

| Nút | Admin | Cashier | Warehouse |
|---|---|---|---|
| `btnPOS` | Có | Có | Không |
| `btnCustomer` | Có | Có | Không |
| `btnCategory` | Có | Không | Có |
| `btnProduct` | Có | Không | Có |
| `btnReports` | Có | Không | Không |
| `btnUserManage` | Có | Không | Không |

### 13. Áp quyền và mở màn hình mặc định

`ApplyRolePermissions(role)` dùng `switch (role.ToUpper())` để đặt thuộc tính `Visible` cho từng nút; vai trò lạ thì gọi `HandleUnauthorizedAccess()`.

`OpenDefaultScreenByRole(role)`: Admin và Warehouse vào `FormCategoryManagement`, Cashier vào `FormCustomerManagement`.

```csharp
if (SessionManager.CurrentRole != "Admin")   // kiểm tra lại ngay trước khi mở
{
    MessageBox.Show("Bạn không có quyền xem dữ liệu tài chính!");
    return;
}
OpenChildForm(new FormQuickReport(), "Báo cáo doanh thu", btnReports);
```

### 14. Bảo mật hai lớp, JWT và mã lỗi

1. **Giao diện:** ẩn nút ngoài thẩm quyền.
2. **Logic:** kiểm tra `CurrentRole` trước khi nạp Form và gửi token lên API.

Ẩn giao diện không phải bảo mật: kẻ tấn công có thể gọi API bằng Postman. Backend bắt buộc bảo vệ bằng `[Authorize(Roles = "Admin,Warehouse")]`.

```csharp
_client.DefaultRequestHeaders.Authorization =
    new AuthenticationHeaderValue("Bearer", SessionManager.JwtToken);
```

| Mã | Ý nghĩa | Client xử lý |
|---|---|---|
| 401 Unauthorized | Chưa đăng nhập hoặc phiên hết hạn | Đưa về đăng nhập |
| 403 Forbidden | Đã đăng nhập, không đủ quyền | Báo "Bạn không có quyền truy cập tài nguyên này!" |

Đăng xuất: hỏi xác nhận, xóa thông tin trong `SessionManager`, ẩn shell, mở `FormLogin`.

### 15. Các màn hình nghiệp vụ

**FormPOS** (trái 65%, phải 35%):

- Trái: `txtBarcode`, `dgvCart` (Mã SP, Tên, Đơn giá, Số lượng, Thành tiền).
- Phải: `txtCustomerPhone`, tổng tiền chữ to, `txtCashReceived`, `lblChange`, `btnCheckout`.
- Súng quét hoạt động như bàn phím, gửi chuỗi số rồi Enter; quét xong phải sẵn sàng cho lượt kế.
- Phím tắt: F9 thanh toán và in, F3 ô số điện thoại, F2 ô mã vạch, Esc xóa giỏ (có xác nhận).

```csharp
private async void txtBarcode_KeyDown(object sender, KeyEventArgs e)
{
    if (e.KeyCode != Keys.Enter || string.IsNullOrWhiteSpace(txtBarcode.Text)) return;
    string barcode = txtBarcode.Text.Trim();
    txtBarcode.Clear();
    await AddProductToCartByBarcodeAsync(barcode);
}

public decimal TotalPrice => UnitPrice * Quantity;   // thuộc CartItemDto
decimal change = cashReceived - _cart.Sum(x => x.TotalPrice); // âm: "Chưa đủ tiền!"
```

Kiểm tồn tại client: nếu số lượng mới vượt `StockQuantity` thì cảnh báo; Backend vẫn phải dùng transaction.

**FormProductManagement:** tìm theo mã vạch, lọc theo nhóm, cập nhật giá, tồn kho và nhóm qua `PUT products/{id}`. Nạp ComboBox:

```csharp
cboCategory.DisplayMember = "CategoryName";  // giá trị hiển thị
cboCategory.ValueMember = "CategoryId";      // giá trị khóa
cboCategory.DataSource = await ApiClientService.Client
    .GetFromJsonAsync<List<CategoryDto>>("categories");
```

**FormUserManagement** (chỉ Admin): cấp tài khoản (`POST users`), chọn một trong ba vai trò, khóa hoặc mở bằng `IsActive`.

**FormQuickReport** (chỉ Admin): thẻ `lblTotalOrders`, `lblTotalRevenue`, `lblBestSeller`; `DateTimePicker` và `btnRunReport`.

### 16. Kiểm thử, bài mở rộng và nghiệm thu

Bộ dữ liệu có 15 tài khoản (admin01–02, cashier01–06, ware01–05, supervisor). Ba kịch bản: `cashier01` chỉ thấy POS và Khách hàng; `ware01` chỉ thấy Danh mục và Sản phẩm; `admin01` thấy đủ sáu nút.

Mười hai bài mở rộng:

1. Thu gọn Sidebar (230px còn 60px).
2. Đồng hồ và số phút ca trực bằng `Timer` 1000ms.
3. Tự khóa sau 5 phút không thao tác.
4. Hotkey: Ctrl+1 POS, Ctrl+2 Sản phẩm, Ctrl+L đăng xuất nhanh.
5. Huy hiệu đỏ đếm mặt hàng tồn dưới 10.
6. Hiệu ứng fade-in khi chuyển màn hình.
7. Nút Back bằng `Stack<Form>`.
8. Dark/Light mode.
9. Cảnh báo khi rời POS lúc giỏ còn hàng.
10. Xuất danh sách nhân viên ra CSV.
11. Biểu đồ doanh thu theo giờ.
12. Ghi `audit.log` (Username, Action, Timestamp) khi thêm, sửa, xóa.

Checklist nghiệm thu: không bật cửa sổ nào ngoài hộp thoại thông báo và `FormLogin`; menu đúng cho ba vai trò; header đồng bộ; chuyển Form 20 lần không tăng vọt RAM.

### Dễ bị hỏi vấn đáp

1. **Vì sao phải đặt `TopLevel = false`?** Form mặc định là cửa sổ cấp cao nhất, không thể làm con của Panel; thiếu dòng này sẽ có `ArgumentException`.
2. **Dock khác Anchor thế nào?** Dock bám trọn một cạnh hoặc lấp đầy; Anchor giữ khoảng cách tới cạnh khi co giãn.
3. **Vì sao gọi `Close()` trước `Controls.Clear()`?** `Clear()` chỉ gỡ control khỏi Panel; `Close()` mới giải phóng tài nguyên của Form.
4. **Form con khác UserControl thế nào?** Form con chạy độc lập và có đủ sự kiện vòng đời; UserControl phải nằm trong Form, hợp để tái sử dụng.
5. **Chỉ ẩn nút mà không bảo vệ API thì sao?** Người dùng vẫn gọi thẳng API để đọc hoặc sửa dữ liệu ngoài quyền.
6. **Quét mã vào giỏ không cần chuột bằng cách nào?** Giữ focus ở `txtBarcode`, bắt `KeyDown` phím Enter, gọi API, thêm vào giỏ rồi xóa ô.
7. **401 khác 403 thế nào?** 401 là chưa xác thực được; 403 là đã xác thực nhưng không đủ quyền.

### Chỗ tài liệu sai hoặc cần cẩn thận

- **Danh sách 15 tài khoản:** buổi 2 nêu `manager01`, `kho01`–`kho06`; buổi 4 nêu `ware01`–`ware05`, `supervisor`. Theo đúng dữ liệu seed của dự án mình.
- **Đăng xuất:** `this.Hide(); new FormLogin().ShowDialog(); this.Close();` đóng shell ngay cả khi đăng nhập lại thành công; nếu shell là form chính thì ứng dụng thoát. Mẫu cũng quên xóa `CurrentFullName`, và nên gỡ header `Authorization` cũ.
- **So sánh vai trò:** `ApplyRolePermissions` dùng `ToUpper()`, còn `btnReports_Click` so `!= "Admin"` phân biệt hoa thường.
- **Thứ tự Left, Top, Fill** là thứ tự kéo thả trong Designer. Nếu tự viết `Controls.Add` thì thêm ngược lại: Fill trước, Left sau cùng.
- **Ctrl+L** được mô tả là khóa màn hình ở slide 31 nhưng là đăng xuất nhanh ở bài 4.
- **Fade-in bằng `Opacity`** không có tác dụng với Form con `TopLevel = false`; cần cách khác.
- **`Stack<Form>`** xung đột với việc `Close()` Form cũ (Form đã dispose không hiện lại được). Nên lưu kiểu Form hoặc đừng đóng.
- **Tự khóa** chỉ che `panelMainContent` thì Sidebar vẫn bấm được.
- **Kiểm tra quyền ở client** không chống được người can thiệp bộ nhớ, trái với câu ở slide 38; chỉ kiểm tra ở server mới chắc.
- **Kiểm tồn mẫu** chỉ xét món đã có trong giỏ, cần kiểm cả lần thêm đầu.
- **Bắt 403:** `GetFromJsonAsync` ném `HttpRequestException`, phải bắt ngoại lệ và xem `StatusCode`. Các mẫu PUT/POST thiếu `try/catch`; mẫu tạo user báo "đã tồn tại" cho mọi lỗi.
- Slide định hướng nói buổi 5 dùng EF Core và in hóa đơn PDF, nhưng bài buổi 5 dùng ADO.NET và không có phần in.

## Buổi 5: ADO.NET nâng cao và giao dịch POS Checkout

Mục tiêu: truy cập SQL Server ở tầng thấp, chống SQL Injection, gọi Stored Procedure và chốt thanh toán POS bằng transaction chuẩn ACID.

### 1. Vì sao dùng ADO.NET ở quầy POS

Quầy POS có hàng trăm lượt quét mỗi phút, cần phản hồi dưới 100ms. Theo bài giảng, ORM nặng sinh SQL phức tạp, nạp cây đối tượng lớn và tốn RAM theo dõi thay đổi; ADO.NET chạy SQL trực tiếp nên gọn hơn.

### 2. Năm thành phần cốt lõi

| Đối tượng | Vai trò | Ví von |
|---|---|---|
| `SqlConnection` | Cầu nối tới SQL Server | Đường dây điện thoại |
| `SqlCommand` | Câu T-SQL hoặc tên Stored Procedure | Tờ đơn đặt hàng |
| `SqlParameter` | Truyền dữ liệu an toàn | Đọc đúng mã hàng |
| `SqlDataReader` | Luồng đọc một chiều, chỉ đọc | Băng chuyền |
| `DataTable` | Bảng trong RAM, dùng khi đã ngắt kết nối | Thùng hàng mang về |

Luồng xử lý: chuỗi kết nối, `Open()`, tạo command, gắn tham số, chọn phương thức thực thi, đọc kết quả (reader hoặc `SqlDataAdapter.Fill`), đóng kết nối.

Trong .NET hiện đại, các lớp này lấy từ gói `Microsoft.Data.SqlClient`.

### 3. Kết nối và Connection Pooling

Thông số chuỗi kết nối: `Server`, `Database`, `Trusted_Connection`, `TrustServerCertificate`.

```csharp
string connStr = "Server=localhost;Database=MiniSupermarketDb;" +
                 "Trusted_Connection=True;TrustServerCertificate=True;";
using (var conn = new SqlConnection(connStr))
{
    conn.Open();
}   // tự Close/Dispose, kể cả khi có ngoại lệ
```

Tạo kết nối vật lý rất tốn kém, nên .NET giữ kết nối rảnh trong pool để tái sử dụng. Quên đóng gây **connection leak**: pool cạn, ứng dụng treo. Luôn dùng `using`.

### 4. SQL Injection và SqlParameter

Cộng chuỗi là sai:

```csharp
// SAI: nhập ' OR '1'='1 làm WHERE luôn đúng
string sql = "SELECT * FROM Users WHERE Username = '" + txtUser.Text + "'";
```

Kẻ tấn công còn có thể chèn thêm lệnh như `; DROP TABLE Products;`.

```csharp
string sql = "SELECT * FROM Users WHERE Username = @User";
using var cmd = new SqlCommand(sql, conn);
cmd.Parameters.AddWithValue("@User", txtUser.Text.Trim());
```

Giá trị đi qua tham số `@` được xử lý thuần là dữ liệu, không bao giờ được thực thi như mã.

### 5. Ba phương thức thực thi

| Phương thức | Trả về | Dùng cho |
|---|---|---|
| `ExecuteScalar()` | Ô đầu tiên (dòng 1, cột 1), kiểu `object` | `COUNT`, `SUM`, lấy ID mới |
| `ExecuteNonQuery()` | Số dòng bị tác động (`int`) | `INSERT`, `UPDATE`, `DELETE` |
| `ExecuteReader()` | `SqlDataReader` | `SELECT` nhiều dòng, nhiều cột |

```csharp
int total = Convert.ToInt32(countCmd.ExecuteScalar());
int rows  = updateCmd.ExecuteNonQuery();
using SqlDataReader reader = selectCmd.ExecuteReader();
while (reader.Read())
{
    int id = Convert.ToInt32(reader["ProductId"]);
    decimal price = Convert.ToDecimal(reader["Price"]);
}
```

### 6. Connected và Disconnected

| Tiêu chí | `SqlDataReader` (Connected) | `DataTable` (Disconnected) |
|---|---|---|
| Kết nối | Phải mở suốt lúc đọc | Đóng ngay sau khi nạp |
| Truy cập | Chỉ tiến, chỉ đọc | Lọc, sắp xếp, duyệt tùy ý |
| RAM | Rất thấp | Cao hơn, giữ cả bảng |
| Phù hợp | Quét mã vạch, báo cáo lớn | Đổ DataGridView, làm việc ngoại tuyến |

Lỗi thường gặp: chạy command khác trên cùng kết nối khi reader còn mở gây `InvalidOperationException` ("There is already an open DataReader..."). Khắc phục bằng cách bọc reader trong `using` và đóng ngay khi đọc xong.

`DataTable` gồm `Columns` (cấu trúc) và `Rows` (dữ liệu). `SqlDataAdapter.Fill()` tự mở kết nối nếu đang đóng, nạp dữ liệu rồi tự đóng.

```csharp
var table = new DataTable("CachedProducts");
using var adapter = new SqlDataAdapter(
    "SELECT ProductId, Barcode, ProductName, Price, StockQuantity FROM Products", conn);
adapter.Fill(table);
```

### 7. API tra cứu mã vạch

`AdoProductController` (route `api/ado-products`) nhận `IConfiguration` để đọc chuỗi `DefaultConnection`. `ProductLookupDto` gồm `ProductId`, `Barcode`, `ProductName`, `Price`, `StockQuantity`.

```csharp
[HttpGet("barcode/{barcode}")]
public IActionResult GetProductByBarcode(string barcode)
{
    if (string.IsNullOrWhiteSpace(barcode)) return BadRequest();
    using var conn = new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));
    using var cmd = new SqlCommand(
        "SELECT ProductId, Barcode, ProductName, Price, StockQuantity " +
        "FROM Products WHERE Barcode = @Barcode", conn);
    cmd.Parameters.AddWithValue("@Barcode", barcode.Trim());
    conn.Open();
    using var reader = cmd.ExecuteReader();
    if (reader.Read()) return Ok(MapProduct(reader)); // MapProduct: gán vào DTO
    return NotFound(new { message = $"Không tìm thấy sản phẩm: {barcode}" });
}
```

Action `GET disconnected-cache` dùng `DataTable`, trả `{ total, data }`. Kiểm thử trên Swagger: mã có thật trả 200, mã lạ trả 404.

### 8. Stored Procedure

Là tập lệnh SQL có tên, lưu trên SQL Server, tái sử dụng kế hoạch thực thi trong Plan Cache. Bốn lợi ích: hiệu năng và ít băng thông; đổi công thức mà không build lại API; cấp quyền `EXECUTE` mà không cho xem bảng gốc; tham số có kiểu, giảm nguy cơ injection.

Bảng `Orders` phục vụ báo cáo: `OrderId` (PK), `OrderCode`, `CashierUsername`, `FinalAmount`, `RewardPoints`.

```sql
CREATE PROCEDURE sp_GetRevenueByCashier
AS
BEGIN
    SET NOCOUNT ON;  -- không gửi thông báo số dòng bị ảnh hưởng
    SELECT CashierUsername,
           COUNT(OrderId)    AS TotalOrders,
           SUM(FinalAmount)  AS TotalRevenue,
           SUM(RewardPoints) AS TotalPointsAwarded
    FROM Orders
    GROUP BY CashierUsername
    ORDER BY TotalRevenue DESC;
END
```

Chạy thử bằng `EXEC sp_GetRevenueByCashier;` trong SSMS.

| Thu ngân (theo doanh thu) | Số đơn | Doanh thu (đ) |
|---|---|---|
| cashier03 | 2 | 1.435.000 |
| cashier05 | 3 | 1.328.000 |
| cashier01 | 4 | 1.322.000 |
| cashier04 | 3 | 484.000 |
| cashier02 | 3 | 253.000 |

Tổng: 15 đơn, 4.822.000đ.

### 9. Gọi Stored Procedure từ C#

`ReportsController`, action `GET api/Reports/revenue-by-cashier`, trả `success`, `totalCashiers`, `grandTotalRevenue`, `data` (danh sách `CashierRevenueDto`).

```csharp
using var cmd = new SqlCommand("sp_GetRevenueByCashier", conn);
cmd.CommandType = CommandType.StoredProcedure;   // bắt buộc theo bài giảng
conn.Open();
using var reader = cmd.ExecuteReader();
while (reader.Read())
{
    int points = reader["TotalPointsAwarded"] != DBNull.Value
        ? Convert.ToInt32(reader["TotalPointsAwarded"]) : 0;
}
```

`SUM()` có thể trả `NULL`, ở C# là `DBNull.Value`; ép kiểu trực tiếp sẽ lỗi.

Thủ tục có tham số `sp_GetRevenueByDateRange(@FromDate, @ToDate)` lọc theo `CreatedDate`:

```csharp
cmd.CommandType = CommandType.StoredProcedure;
cmd.Parameters.AddWithValue("@FromDate", fromDate);
cmd.Parameters.AddWithValue("@ToDate", toDate);
```

### 10. Transaction và ACID

Rủi ro khi không có transaction: tạo đơn và chi tiết thành công nhưng trừ kho lỗi, để lại hóa đơn rác và lệch sổ. Transaction là một đơn vị công việc: tất cả thành công hoặc hoàn tác hết.

| Tính chất | Ý nghĩa | Ở quầy POS |
|---|---|---|
| Atomicity | Tất cả hoặc không gì cả | Trừ kho lỗi thì hủy cả đơn và chi tiết |
| Consistency | Từ trạng thái hợp lệ sang hợp lệ | Khóa ngoại khớp, tồn kho không âm, đơn phải có chi tiết |
| Isolation | Giao dịch đồng thời không thấy dữ liệu tạm của nhau | Tránh dirty read, lost update |
| Durability | Đã Commit thì không mất | Mất điện vẫn còn hóa đơn |

**Write-Ahead Logging:** thay đổi được ghi vào nhật ký `.ldf` trước, tệp `.mdf` cập nhật sau. Rollback dùng log để hoàn tác; khi khôi phục sau sự cố, giao dịch chưa Commit bị hủy.

### 11. Vòng đời SqlTransaction

`BeginTransaction()` trên kết nối đã mở, `Commit()` khi mọi lệnh thành công, `Rollback()` trong `catch`. Commit hoặc Rollback giải phóng khóa.

```csharp
conn.Open();
SqlTransaction tx = conn.BeginTransaction();
try
{
    using var cmd = new SqlCommand(sql, conn, tx); // hoặc cmd.Transaction = tx
    cmd.ExecuteNonQuery();
    tx.Commit();
}
catch
{
    tx.Rollback();
    throw;
}
```

Ba lỗi phổ biến: quên gán transaction cho command; quên Rollback; Commit hoặc Rollback hai lần ("This SqlTransaction has completed").

Thử nghiệm: trừ 5 đơn vị của sản phẩm 1 (tồn 150), cố tình ném ngoại lệ, Rollback, truy vấn lại vẫn thấy 150.

Tối ưu: kiểm tra dữ liệu trước, giữ transaction ngắn, không gọi API ngoài, gửi email hay đọc file chậm bên trong.

### 12. API thanh toán POS

Request: `CheckoutRequestDto` (`CashierUsername`, `CustomerId`, `Items`), mỗi `CartItemCheckoutDto` gồm `ProductId`, `Quantity`, `UnitPrice`. Giỏ rỗng trả 400.

Bốn bước trong một transaction, điểm thưởng 10.000đ = 1 điểm:

| Bước | Bảng | Việc làm |
|---|---|---|
| 1 | `Orders` | Tạo hóa đơn, lấy `OrderId` |
| 2 | `Products` | Kiểm tồn từng món, thiếu thì ném ngoại lệ |
| 3 | `OrderDetails`, `Products` | Ghi chi tiết, trừ kho |
| 4 | `Customers` | Cộng điểm nếu `rewardPoints > 0` |

```sql
INSERT INTO Orders (OrderCode, CreatedDate, CashierUsername, CustomerId,
                    TotalItems, FinalAmount, RewardPoints)
OUTPUT INSERTED.OrderId
VALUES (@OrderCode, GETDATE(), @Cashier, @CustId, @Items, @Amount, @Points);
```

```csharp
int orderId = (int)cmdOrder.ExecuteScalar();
// với mỗi item: SELECT StockQuantity; INSERT OrderDetails(... LineTotal);
// UPDATE Products SET StockQuantity = StockQuantity - @Qty WHERE ProductId = @Id
// cuối cùng cộng điểm Customers, rồi transaction.Commit()
```

Trong `catch`: gọi `Rollback()` (bọc `try` riêng, lỗi rollback trả 500), còn lại trả 400 kèm `errorDetail`.

Kiểm thử: 2 × 12.500 + 3 × 10.000 = 55.000đ, được 5 điểm, 5 sản phẩm. Mua 1 gói O'Star (hợp lệ) cùng 999 hộp Danisa (tồn 40) thì toàn bộ bị hủy, không trừ cả gói hợp lệ.

### 13. Hủy đơn và nghiệm thu

Bài mở rộng (`DELETE /api/checkout/cancel`), trong một transaction: đọc chi tiết, cộng trả kho, trừ điểm khách, xóa `OrderDetails` trước (vì khóa ngoại), xóa `Orders`, Commit.

Rubric bảy mục: dùng `using` và `SqlParameter`; API mã vạch dưới 100ms; tạo và gọi được Stored Procedure; trình bày ACID và `try-catch-rollback`; API checkout tạo đơn, trừ kho, tích điểm; kiểm chứng rollback; hủy đơn hoàn kho (mở rộng).

### Dễ bị hỏi vấn đáp

1. **Vì sao POS dùng ADO.NET với `SqlDataReader` thay vì EF Core?** Ít lớp trung gian, không theo dõi thay đổi, đọc theo luồng nên nhanh và nhẹ. EF Core dùng `AsNoTracking` cũng có thể đủ nhanh, cần đo thực tế.
2. **`OUTPUT INSERTED.OrderId` hơn `SCOPE_IDENTITY()` chỗ nào?** Trả khóa ngay trong câu INSERT, không cần lệnh thứ hai, dùng được khi chèn nhiều dòng. Lưu ý: nếu bảng có trigger thì `OUTPUT` phải kèm `INTO`.
3. **Không gán `cmd.Transaction` thì sao?** Trên cùng kết nối đang có transaction, command ném `InvalidOperationException` và không chạy. Trên kết nối khác thì lệnh tự commit, rollback không hoàn tác được.
4. **Hai thu ngân cùng bán món cuối thì xử lý thế nào?** Trừ kho có điều kiện `WHERE ... AND StockQuantity >= @Qty` rồi kiểm số dòng bị tác động, hoặc đọc tồn với `WITH (UPDLOCK)` trong transaction.
5. **Ba hàm Execute khác nhau thế nào?** Scalar lấy một giá trị, NonQuery trả số dòng bị ghi, Reader duyệt nhiều dòng.
6. **SqlParameter chống injection bằng cách nào?** Câu lệnh và dữ liệu được gửi tách nhau, dữ liệu không được phân tích như cú pháp SQL.
7. **Atomicity thể hiện ở đâu trong checkout?** Một món thiếu hàng thì đơn, chi tiết, tồn kho và điểm đều được hoàn tác.

### Chỗ tài liệu sai hoặc cần cẩn thận

- **Bán âm kho vẫn xảy ra:** code đọc tồn rồi mới `UPDATE`, ở mức cô lập mặc định (READ COMMITTED) khóa đọc không giữ tới cuối giao dịch. Câu "SQL Server tự động khóa" (slide 54) dễ gây hiểu lầm; dùng cách ở câu vấn đáp 4.
- **Tin dữ liệu client:** `UnitPrice` và `CashierUsername` lấy từ request, `Quantity` âm không bị chặn, các API không có `[Authorize]` (trái với buổi 4). Giá nên đọc từ CSDL, thu ngân lấy từ token.
- **`CustomerId` kiểu `int` bắt buộc:** khách vãng lai gửi 0 có thể vi phạm khóa ngoại; nên dùng `int?`.
- **Kiểm tra trước transaction:** slide 63 khuyên vậy nhưng code mẫu tạo đơn trước rồi mới kiểm tồn.
- **Thiếu `CommandType`:** tài liệu nói sẽ lỗi "Incorrect syntax near". Thực ra một batch chỉ gồm tên thủ tục thường vẫn chạy; lỗi hay gặp là thiếu tham số. Vẫn nên đặt `CommandType.StoredProcedure`.
- **`SUM` và bảng rỗng:** truy vấn có `GROUP BY` trên bảng rỗng trả 0 dòng, không phải dòng `NULL`.
- **Thủ tục theo ngày** không trả `TotalPointsAwarded`, dùng lại code đọc cũ sẽ lỗi. Điều kiện `<= @ToDate` với ngày không có giờ sẽ bỏ sót đơn trong ngày cuối.
- **"Biên dịch thành mã máy", "chống injection tuyệt đối":** nói quá. Procedure ghép SQL động vẫn bị injection; truy vấn inline có tham số cũng được cache plan.
- **"Chỉ ghi đĩa khi Commit"** (slide 51, 72): Commit bảo đảm log đã ghi bền; trang dữ liệu trong `.mdf` có thể được ghi trước hoặc sau đó.
- **Quên Rollback:** không hẳn khóa "vĩnh viễn" vì đóng kết nối sẽ hủy giao dịch đang treo, nhưng khóa vẫn bị giữ tới lúc đó.
- **`AddWithValue`** tự suy kiểu (chuỗi thành `nvarchar`); với cột `VARCHAR` có thể làm kém dùng index. Nên dùng `Parameters.Add` kèm kiểu và độ dài.
- **Route hủy đơn** thiếu `{id}` dù code cần `@Id`; xóa cứng hóa đơn cũng làm mất dấu vết kế toán.
- Mã đơn chỉ thêm 4 ký tự ngẫu nhiên, có thể trùng; trả `errorDetail` thô ra client dễ lộ thông tin nội bộ.

## Buổi 6: EF Core nâng cao và tích hợp Client - Server

Môn Lập trình ứng dụng .NET Core (mã 229162). Dự án xuyên suốt là MiniSupermarket. Buổi học có 5 tiết: nạp dữ liệu quan hệ, phân trang LINQ, API phân trang, HttpClient, tích hợp WinForms.

### Vì sao phải tối ưu

Khi kho có hơn 10.000 sản phẩm, trả toàn bộ JSON một lần làm nghẽn mạng, tốn RAM và treo giao diện WinForms. Cần truy vấn quan hệ hiệu quả và chia nhỏ dữ liệu ngay tại máy chủ.

### Ba chiến lược nạp dữ liệu quan hệ

| Chiến lược | Cách hoạt động | Ghi chú |
|---|---|---|
| Lazy Loading | Tự tải dữ liệu liên quan khi thuộc tính được truy cập | Dễ gây N+1 |
| Explicit Loading | Tải sau, bằng lệnh tường minh như `Entry().Reference().Load()` | Chủ động thời điểm tải |
| Eager Loading | Tải cùng lúc bằng `Include` | Được khuyên dùng cho API |

**Lỗi N+1 Query:** 1 câu lệnh lấy N sản phẩm, sau đó thêm N câu lệnh để lấy tên nhóm. Với 1.000 sản phẩm là 1.001 lượt xuống CSDL. Eager Loading gom lại thành một câu JOIN, một lượt đi về (single round-trip).

### Include và ThenInclude

`Include` nạp quan hệ cấp một, EF Core sinh LEFT JOIN hoặc INNER JOIN. `ThenInclude` đi tiếp xuống cấp sâu hơn.

```csharp
var products = await _context.Products
    .Include(p => p.Category)
    .ToListAsync();

var orders = await _context.Orders
    .Include(o => o.OrderDetails)
        .ThenInclude(od => od.Product)
    .ToListAsync();
```

### Vòng lặp tham chiếu JSON

`Category` chứa danh sách `Products`, mỗi `Product` lại trỏ về `Category`. `System.Text.Json` ném `JsonException: A possible object cycle was detected`. Có hai cách xử lý: trả DTO, hoặc cấu hình bỏ qua vòng lặp trong `Program.cs`.

```csharp
builder.Services.AddControllers().AddJsonOptions(o =>
    o.JsonSerializerOptions.ReferenceHandler =
        System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles);
```

### DTO và phép chiếu Select

DTO (Data Transfer Object) là lớp chỉ dùng để truyền dữ liệu qua mạng. Lợi ích:

- Không lộ trường nội bộ như giá vốn, khóa phụ.
- Làm phẳng dữ liệu: `Category.CategoryName` thành thuộc tính `CategoryName`.
- Giảm kích thước JSON và loại bỏ vòng lặp.

`ProductItemDto` gồm `ProductId`, `Barcode`, `ProductName`, `Price`, `StockQuantity`, `CategoryId`, `CategoryName`.

```csharp
var dtos = await _context.Products
    .Select(p => new ProductItemDto
    {
        ProductId = p.ProductId,
        ProductName = p.ProductName,
        Price = p.Price,
        CategoryName = p.Category != null ? p.Category.CategoryName : string.Empty
    })
    .ToListAsync();
```

SQL sinh ra chỉ SELECT đúng các cột cần dùng và LEFT JOIN sang `Categories`. Bài giảng dùng bộ 15 sản phẩm mẫu để kiểm thử.

### Phân trang phía Client và phía Server

| Tiêu chí | Client-side | Server-side |
|---|---|---|
| Dữ liệu tải về | Toàn bộ | Đúng một trang |
| Nơi cắt trang | RAM của WinForms | SQL Server |
| Hậu quả / lợi ích | Chậm, tốn RAM và băng thông | Nhanh (bài giảng nêu dưới 50ms), tiết kiệm |

### Công thức phân trang

- Tham số: `pageNumber` (bắt đầu từ 1) và `pageSize`.
- Số dòng bỏ qua: `(pageNumber - 1) * pageSize`. Trang 3, cỡ 5 thì bỏ 10 dòng.
- Tổng số trang: `(int)Math.Ceiling((double)totalItems / pageSize)`. 14 hay 15 dòng, cỡ 5, đều ra 3 trang.

`Skip(n)` bỏ qua n dòng, `Take(m)` lấy m dòng. Trên SQL Server 2012 trở lên, chúng được dịch thành `OFFSET ... ROWS FETCH NEXT ... ROWS ONLY`.

**Phải `OrderBy` trước `Skip`.** Không có thứ tự cố định thì dòng có thể bị lặp hoặc mất giữa các trang. Nên sắp theo cột duy nhất như `ProductId`.

### Tìm kiếm và chuẩn hóa từ khóa

`Contains` được dịch thành `LIKE N'%từ khóa%'`. Trước khi lọc cần kiểm tra rỗng, `Trim` và đưa về chữ thường. Tìm theo tên hoặc mã vạch, và tổng số trang phải tính lại theo kết quả lọc.

### IQueryable và thực thi trì hoãn

`IQueryable<T>` cho phép ghép điều kiện dần. SQL chỉ chạy khi gọi `ToListAsync` hoặc `CountAsync`.

```csharp
var query = _context.Products.AsQueryable();
if (!string.IsNullOrWhiteSpace(keyword))
{
    var search = keyword.Trim().ToLower();
    query = query.Where(p => p.ProductName.ToLower().Contains(search)
                          || p.Barcode.Contains(search));
}
if (categoryId > 0)
    query = query.Where(p => p.CategoryId == categoryId);
```

**Thực thi sớm:** `Products.ToList().Skip(5).Take(5)` kéo cả bảng về RAM rồi mới cắt. Phải để `ToListAsync` ở cuối chuỗi.

Thứ tự chuẩn: **lọc, đếm, sắp xếp, Skip, Take**.

### Kiểm soát tham số đầu vào

- `pageNumber < 1` thì gán 1 (nếu không, `Skip` nhận số âm và lỗi).
- `pageSize < 1` thì gán 5.
- Đặt trần, ví dụ 50, để chống yêu cầu quá lớn gây từ chối dịch vụ.

### API phân trang và metadata

Nếu chỉ trả mảng, Client không biết tổng số trang hay đang ở đâu. Vì vậy bọc dữ liệu trong lớp generic dùng chung cho mọi thực thể.

```csharp
public class PagedResult<T>
{
    public int CurrentPage { get; set; }
    public int PageSize { get; set; }
    public int TotalItems { get; set; }
    public int TotalPages { get; set; }
    public List<T> Items { get; set; } = new();
}
```

Endpoint mục tiêu là `GET /api/products/paged`, nhận `keyword`, `pageNumber`, `pageSize` qua `[FromQuery]`.

```csharp
if (pageNumber < 1) pageNumber = 1;
if (pageSize < 1) pageSize = 5;
if (pageSize > 50) pageSize = 50;
// query: AsNoTracking + lọc theo keyword
int total = await query.CountAsync();
var items = await query.OrderBy(p => p.ProductId)
    .Skip((pageNumber - 1) * pageSize).Take(pageSize)
    .Select(p => new ProductItemDto { ProductId = p.ProductId /* ... */ })
    .ToListAsync();
```

(Đoạn trần `pageSize` ở trên viết theo phần lý thuyết; code mẫu của slide khác, xem mục cuối.)

### Change Tracker và AsNoTracking

Khi truy vấn thực thể, EF Core lưu bản chụp (snapshot) để so sánh lúc `SaveChanges` và sinh UPDATE. Với truy vấn chỉ đọc, việc này tốn CPU và RAM. `AsNoTracking()` tắt theo dõi; bài giảng nêu tăng tốc 30% - 50% và yêu cầu dùng cho mọi `[HttpGet]` danh sách.

### Kiểm thử trên Swagger

Chạy API (F5), mở endpoint, "Try it out". Thử trang mặc định (15 sản phẩm, 3 trang), chuyển trang, và tìm kiếm có dấu / không dấu. Lỗi hay gặp: `NullReferenceException` khi sản phẩm không có nhóm; `Skip` âm khi `pageNumber = 0`.

### Bài tập mở rộng

- **6.1:** `GET api/customers/paged`, sắp xếp giảm dần theo `RewardPoints`.
- **6.2:** lọc sản phẩm phân trang theo `categoryId` (chỉ lọc khi lớn hơn 0).

### Kiến trúc Client - API - Database

Kiểu cũ: WinForms nối thẳng SQL Server, lộ chuỗi kết nối trên máy trạm, khó mở rộng. Kiểu mới: WinForms chỉ gửi HTTP/JSON, API kiểm tra quyền rồi mới thao tác CSDL.

Luồng đi: bấm nút, đính token, gửi request, API xác thực, EF Core truy vấn. Luồng về: dữ liệu, ánh xạ DTO, JSON 200 OK, giải mã thành `List<T>`, hiện lên `DataGridView`.

### HttpClient dùng chung

Các phương thức: `GetAsync`, `PostAsync`, `PutAsync`, `DeleteAsync`.

**Socket Exhaustion:** tạo `using (new HttpClient())` mỗi lần bấm nút khiến socket kẹt ở `TIME_WAIT` (bài giảng nêu tới 240 giây), dẫn đến `SocketException`. Giải pháp là một instance `static readonly`.

```csharp
public static class ApiClientService
{
    public static readonly HttpClient Client = new()
    {
        BaseAddress = new Uri("https://localhost:7123/api/"),
        Timeout = TimeSpan.FromSeconds(30)
    };

    public static void AttachToken(string token)
    {
        Client.DefaultRequestHeaders.Authorization = string.IsNullOrEmpty(token)
            ? null
            : new AuthenticationHeaderValue("Bearer", token);
    }
}
```

Cổng 7123 chỉ là ví dụ, phải khớp cổng thật của API. `BaseAddress` cho phép gọi bằng đường dẫn tương đối.

### Bearer JWT

Thu ngân đăng nhập qua `POST api/auth/login`, máy chủ trả JWT chứa Claims (`UserId`, `Username`, `Role`). Client giữ token trong biến phiên và gửi kèm header `Authorization: Bearer <token>`. Gọi `AttachToken` ngay sau khi đăng nhập thành công.

### Gọi API với System.Net.Http.Json

| Việc | Lệnh |
|---|---|
| Đọc | `GetFromJsonAsync<T>(url)` |
| Thêm | `PostAsJsonAsync("products", obj)` |
| Sửa | `PutAsJsonAsync("products/1", obj)` |
| Xóa | `DeleteAsync($"products/{id}")` |

Kiểm tra `IsSuccessStatusCode` sau các lệnh ghi. Từ khóa tiếng Việt hoặc có ký tự `&` phải qua `Uri.EscapeDataString`.

```csharp
string kw = Uri.EscapeDataString(txtSearch.Text.Trim());
var url = $"products/paged?keyword={kw}&pageNumber={_currentPage}&pageSize=5";
try
{
    var result = await ApiClientService.Client
        .GetFromJsonAsync<PagedViewResult<ProductItemViewDto>>(url);
}
catch (HttpRequestException)
{
    MessageBox.Show("Mất kết nối máy chủ API!");
}
```

| Mã lỗi | Ý nghĩa và cách báo |
|---|---|
| 400 | Dữ liệu sai (trùng mã vạch, giá âm): hiện chi tiết từ API |
| 401 | Chưa đăng nhập hoặc hết phiên: yêu cầu đăng nhập lại |
| 403 | Không đủ quyền |
| 500 | Lỗi máy chủ hoặc mất kết nối SQL Server |

### FormProductManagement

- Phần trên: `txtBarcode`, `txtProductName`, `cboCategory`, `nudPrice`, `nudStock`, nút Thêm / Sửa / Xóa.
- Phần dưới: `txtSearch`, `dgvProducts`, nút Trang trước / Trang sau, nhãn `lblPaging`.
- Client khai báo DTO riêng: `ProductItemViewDto`, `PagedViewResult<T>`.
- `Form_Load` (async) lần lượt `await` nạp ComboBox rồi nạp lưới.
- ComboBox: `DisplayMember = "CategoryName"`, `ValueMember = "CategoryId"`.
- `LoadProductsPagedAsync` là hàm trung tâm; nếu `TotalPages` bằng 0 thì hiện 1.
- `btnPrev.Enabled = _currentPage > 1;` và `btnNext.Enabled = _currentPage < _totalPages;`.
- Tìm kiếm mới phải đặt `_currentPage = 1`.
- Thêm xong hoặc xóa xong thì nạp lại lưới; xóa cần hộp thoại Yes/No.

Checklist phòng máy: metadata đúng; `CategoryName` không null; tìm kiếm tính lại số trang; chuyển trang không đơ; thêm / xóa cập nhật vào CSDL.

### Dễ bị hỏi vấn đáp

1. **Vì sao dùng `AsNoTracking` cho GET danh sách?** Dữ liệu chỉ để đọc, không cần snapshot theo dõi, nên đỡ tốn RAM và CPU.
2. **`Skip/Take` sau `ToList` thì sao?** Cả bảng bị tải về RAM rồi mới cắt, mất tác dụng phân trang phía server.
3. **`Include` dịch thành gì?** Mệnh đề JOIN (LEFT hoặc INNER tùy quan hệ).
4. **Lỗi N+1 là gì, sửa thế nào?** 1 câu lấy danh sách kèm N câu lấy dữ liệu con; sửa bằng Eager Loading hoặc chiếu `Select`.
5. **Làm sao WinForms tự gửi token?** Gán `DefaultRequestHeaders.Authorization` trên HttpClient dùng chung sau khi đăng nhập.
6. **Vì sao không tạo HttpClient mỗi lần gọi?** Socket không đóng ngay, dễ cạn cổng mạng.
7. **Công thức tổng số trang?** Làm tròn lên của `totalItems / pageSize`, ép kiểu `double` trước khi chia.

### Chỗ tài liệu sai hoặc cần cẩn thận

- **Trần `pageSize`:** lý thuyết nói ép về tối đa 50, code mẫu `if (pageSize < 1 || pageSize > 50) pageSize = 5;` lại ép về 5.
- **Thiếu `OrderBy`:** slide nói SQL Server ném lỗi cú pháp. Điều đó đúng với SQL viết tay; theo hiểu biết chung, EF Core tự thêm thứ tự giả nên không ném lỗi, chỉ cho kết quả không ổn định (chưa kiểm chứng bằng tài liệu).
- **`Include` đi cùng `Select`:** khi đã chiếu sang DTO, EF Core bỏ qua `Include`. Tương tự, kết quả không chứa thực thể thì vốn không được theo dõi, nên `AsNoTracking` gần như không thêm tác dụng.
- **Tìm "sua" ra 4 sản phẩm sữa:** với collation phân biệt dấu (mặc định thường gặp), "sua" không khớp "Sữa"; "Phô Mai Con Bò Cười" cũng không chứa "sữa" trong tên. `ToLower` không bỏ dấu.
- **Code gợi ý 6.1 và 6.2:** không chặn tham số, trả thẳng entity, trái quy tắc DTO.
- **PUT chỉ gửi một phần đối tượng** (`ProductId`, `Price`, `StockQuantity`) có thể làm mất trường khác hoặc bị 400, tùy cách API xử lý.
- **Thông báo xóa thất bại** luôn đổ cho "đã phát sinh hóa đơn", trong khi lỗi có thể là 401, 404 hay 500.
- Con số 30% - 50% và dưới 50ms phụ thuộc dữ liệu và máy, không nên coi là cam kết.

---

## Buổi 7: Bức tranh toàn cảnh (Big Picture)

Buổi tổng kết: kiến trúc hệ thống, seeding, bắt lỗi, đóng gói, báo cáo, cách chấm và bảo vệ đồ án.

### Kiến trúc tổng thể

| Tầng | Vai trò |
|---|---|
| WinForms Client (POS) | Single-Form Shell, gửi HTTP JSON |
| ASP.NET Core Web API | JWT stateless, phân quyền RBAC, kiểm tra dữ liệu, điều phối nghiệp vụ |
| Data Access Layer | EF Core Code-First và ADO.NET |
| SQL Server | 6 bảng nghiệp vụ, chuẩn 3NF |

Tài liệu gọi là "3 phân tầng" (Client, API, Database); DAL nằm trong phía máy chủ.

### EF Core và ADO.NET: dùng cái nào

| EF Core (Code-First) | ADO.NET |
|---|---|
| CRUD Categories, Products | Tra cứu barcode bằng `SqlDataReader` (dưới 100ms) |
| Phân trang Skip / Take | Báo cáo doanh thu ca bằng Stored Procedure |
| `AsNoTracking` cho truy vấn đọc | Thanh toán POS nhiều bảng trong `SqlTransaction` |

- Code-First: thiết kế lớp C# (POCO) kèm Data Annotations (`[Key]`, `[Required]`, `[ForeignKey]`), EF Core sinh CSDL. Quan hệ 1-N giữa Category và Product qua `CategoryId`.
- `SupermarketDbContext` được tiêm qua Dependency Injection, tự giải phóng sau mỗi request.
- `SqlDataReader` đọc một chiều, không qua bộ đệm ORM.
- Stored Procedure chạy trên SQL Server, giảm băng thông.
- `SqlTransaction` bảo đảm tính nguyên tử: thành công hết hoặc hoàn tác hết.

### Data Seeding bằng C#

Không nộp file `.sql` hay `.bak`: backup từ bản SQL Server mới không khôi phục được trên bản cũ, script dễ lỗi khóa ngoại, thứ tự chạy hoặc collation. Cấu trúc và dữ liệu mẫu phải nằm trong mã C# qua Migration.

```csharp
protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    base.OnModelCreating(modelBuilder);
    modelBuilder.Entity<Category>().HasData(
        new Category { CategoryId = 1, CategoryName = "Bánh kẹo & Đồ ăn vặt" });
    modelBuilder.Entity<Product>().HasData(
        new Product { ProductId = 1, Barcode = "893456789001",
            ProductName = "Snack Khoai Tây O'Star 60g",
            Price = 12500m, StockQuantity = 150, CategoryId = 1 });
}
```

Cần seed Categories, Products, Users (ba vai trò Admin, Cashier, Warehouse) và Customers (có `RewardPoints`). Mật khẩu tài khoản mẫu nên được băm, không lưu dạng chữ thô.

**Ba quy tắc của `HasData`:**

1. Phải gán khóa chính tường minh.
2. Khóa ngoại phải trỏ tới dữ liệu đã khai báo.
3. Chỉ gán khóa ngoại kiểu số, không gán thuộc tính điều hướng.

### Migration

```powershell
# Package Manager Console, Default Project: MiniSupermarket.API
Add-Migration AddInitialDataSeeding
Update-Database
```

Hoặc dùng CLI: `dotnet ef database update --project MiniSupermarket.API`. EF Core sinh lệnh `InsertData` trong phương thức `Up()`, và lệnh cập nhật sẽ tạo `MiniSupermarketDb`, bảng và dữ liệu mẫu.

### Bắt lỗi toàn cục

Không bắt lỗi tập trung có thể làm lộ đường dẫn, tên bảng, câu SQL, thông tin kết nối; Client nhận dữ liệu không phải JSON và có thể sập. Middleware đặt ở đầu pipeline, bọc mọi Controller, ghi log và trả JSON 500, nên không phải lặp `try/catch` trong từng action.

```csharp
app.UseExceptionHandler(errorApp => errorApp.Run(async context =>
{
    var feature = context.Features.Get<IExceptionHandlerPathFeature>();
    Console.WriteLine($"[ERROR] {feature?.Path}: {feature?.Error.Message}");
    context.Response.StatusCode = 500;
    await context.Response.WriteAsJsonAsync(new
    {
        success = false,
        message = "Máy chủ gặp sự cố xử lý dữ liệu!"
    });
}));
```

`IExceptionHandlerPathFeature` cho biết đường dẫn gây lỗi (`Path`) và ngoại lệ (`Error`).

### Cấu hình và tài nguyên

- Chuỗi kết nối đặt trong `appsettings.json`, không viết cứng trong code.
- `TrustServerCertificate=True` để bỏ qua kiểm tra chứng chỉ SSL khi chạy cục bộ.
- Dùng `Server=localhost` hoặc `Server=.` để chạy được trên máy chấm.
- Connection Pool tái sử dụng kết nối.
- WinForms dùng một `HttpClient` tĩnh qua `ApiClientService`, cấu hình `BaseAddress` và `Timeout` một lần.

### Quy định đóng gói và nộp bài

**Làm sạch:** Build, Clean Solution; đóng Visual Studio; xóa thư mục ẩn `.vs/`, và `bin/`, `obj/` ở cả hai project. Các thư mục này làm phình file nén và chứa đường dẫn máy cá nhân.

**Tuyệt đối giữ `Migrations/`**: mất thư mục này thì không sinh được CSDL, bài giảng nói bị điểm liệt phần Database.

```text
MiniSupermarket_Solution/
├── MiniSupermarket.sln
├── MiniSupermarket.API/        Controllers, Models, Data, Migrations,
│                               appsettings.json, Program.cs
└── MiniSupermarket.WinForms/   Forms, Services, Dtos, Program.cs
```

- Tên file: `[MSSV]_[HoTen]_DoAn_NetCore.zip`, ví dụ `22916201_NguyenVanTeo_DoAn_NetCore.zip`.
- Chỉ dùng `.zip`, không `.rar` hay `.7z`.

**Lỗi nhận điểm 0:** nén sai định dạng; thiếu file `.sln`; mất `Migrations/`; đặt mật khẩu file nén.

**Tự kiểm thử:** chép zip sang máy hoặc thư mục sạch, giải nén, mở `.sln`, chạy `dotnet ef database update`, chạy đồng thời API và WinForms, thanh toán thử một đơn POS.

**Môi trường demo:** Visual Studio 2022, .NET 8 SDK, SQL Server 2019/2022 (Developer hoặc Express), SSMS, Swagger trên trình duyệt, sạc và cáp máy chiếu.

### Báo cáo Word 6 chương

**Định dạng:** Times New Roman 13pt; giãn dòng 1.3 - 1.5; đoạn cách trước 0pt, sau 6pt; canh đều; lề trên và dưới 2.0 - 2.5cm, trái 3.0cm, phải 2.0cm. Có bìa chính và bìa phụ (logo, khoa, đề tài, giảng viên, họ tên, MSSV, lớp), mục lục tự động, danh mục bảng và hình, mọi hình bảng có caption.

| Chương | Nội dung |
|---|---|
| 1. Tổng quan và cơ sở lý thuyết | Đặt vấn đề, mục tiêu, .NET 8 và C#, RESTful API, so sánh EF Core và ADO.NET |
| 2. Phân tích và thiết kế | Phân hệ Admin, Cashier, Warehouse; sơ đồ 3 tầng; JWT; ERD 6 bảng; từ điển dữ liệu |
| 3. Backend | Cấu trúc thư mục, DbContext và `HasData`, JWT, bảng đặc tả API |
| 4. WinForms | Shell 3 panel, `OpenChildForm`, `ApiClientService`, RBAC, ảnh giao diện |
| 5. Kiểm thử | Môi trường; 401/403; barcode dưới 100ms và 404; ảnh Swagger; kịch bản rollback |
| 6. Kết luận | Kết quả, hạn chế (thanh toán trực tuyến, Dark Mode), hướng phát triển (VietQR, in hóa đơn nhiệt) |

**Sáu bảng:** `Users` (UserId, Username, PasswordHash, FullName, Role, IsActive), `Categories`, `Products` (Barcode, CostPrice, SellingPrice, StockQuantity), `Customers` (có RewardPoints), `Orders`, `OrderDetails`. Quan hệ 1-N: Categories - Products, Orders - OrderDetails.

Ví dụ từ điển dữ liệu bảng `Products`: `ProductId` INT khóa chính tự tăng; `Barcode` VARCHAR(50) không null, duy nhất; `SellingPrice` DECIMAL(18,2) không âm; `StockQuantity` INT mặc định 0; `CategoryId` INT khóa ngoại.

| Method | Route | Chức năng | Quyền | Mã |
|---|---|---|---|---|
| POST | `/api/auth/login` | Đăng nhập, cấp JWT | Public | 200/401 |
| GET | `/api/products/paging` | Hàng phân trang | Admin, Warehouse | 200 |
| GET | `/api/ado-products/barcode/{code}` | Tra barcode bằng ADO.NET | Cashier | 200/404 |
| POST | `/api/checkout` | Thanh toán có transaction | Cashier | 200/400 |
| GET | `/api/reports/revenue-by-cashier` | Doanh thu qua Stored Procedure | Admin | 200 |

**Lỗi bị trừ điểm:** ERD mờ, sai hoặc thiếu khóa ngoại; bảng API sơ sài; thiếu ảnh rollback; lỗi chính tả, tiêu đề mồ côi cuối trang, mục lục không cập nhật.

### Cách chấm (rubric 5 nhóm)

| Nhóm | Kiểm tra | Mức Giỏi (8.5 - 10) |
|---|---|---|
| I. Báo cáo Word | Hình thức, ERD, bảng API, ảnh UI và Swagger | Bìa chuẩn, mục lục tự động, đủ ERD 6 bảng, API rõ |
| II. Backend API | 2 project riêng, RESTful, DTO, async/await, bắt lỗi tập trung | DTO và async/await toàn bộ |
| III. CSDL và EF Core | Code-First, `HasData`, migration, Skip/Take, `AsNoTracking` | `Update-Database` tự sinh CSDL và dữ liệu |
| IV. Bảo mật và ADO.NET | JWT, `[Authorize]`, barcode ADO, Stored Procedure, transaction | Phân quyền Role, hết hàng tự rollback |
| V. WinForms và vấn đáp | Shell, HttpClient, demo, giải thích code | Giao diện mượt, demo thành công, đối soát SSMS, trả lời tốt |

Mã trạng thái cần dùng đúng: 200, 201, 204, 400, 401, 403, 404, 500. Bài giảng không cho biết điểm số của từng nhóm.

**Lỗi kỹ thuật bị trừ nặng:** dùng `.Result` / `.Wait()` làm đơ UI; cộng chuỗi SQL (SQL Injection) thay vì `SqlParameter`; quên `try/catch` hoặc `Rollback`; trả thẳng entity trong response.

### DTO, RBAC và transaction

Mỗi action nên có DTO riêng (`ProductDto`, `ProductCreateDto`, `CartItemDto`) để không lộ `PasswordHash`, `CostPrice`, tránh vòng lặp và giảm phụ thuộc vào CSDL.

RBAC hai lớp: Client ẩn/hiện nút theo vai trò cho tiện dùng; API chặn bằng `[Authorize]` mới là bảo vệ thật (sai quyền trả 403).

```csharp
// WinForms
btnReports.Visible = SessionManager.CurrentRole == "Admin";

// API
[Authorize(Roles = "Admin,Warehouse")]
[HttpPut("{id}")]
public async Task<IActionResult> UpdateProduct(int id, ProductUpdateDto dto) { /* ... */ }
```

Khung thanh toán ACID:

```csharp
await using var conn = new SqlConnection(connStr);
await conn.OpenAsync();
using var trans = conn.BeginTransaction();
try
{
    // 1. Tạo Order, lấy OrderId
    // 2. Kiểm tra tồn kho, hết hàng thì ném ngoại lệ
    // 3. Lưu OrderDetails, trừ StockQuantity
    // 4. Cộng RewardPoints
    trans.Commit();
}
catch
{
    trans.Rollback();
    throw;
}
```

Mọi `SqlCommand` trong khối phải gán cùng transaction (`cmd.Transaction = trans`).

### Self-Audit, slide và demo

**8 câu tự kiểm:** đã xóa `bin/obj`; `Migrations/` còn đủ seeding; `database update` chạy được trên máy sạch; báo cáo có ERD và bảng API; mọi lời gọi API dùng async/await; đã thử rollback; zip đúng tên; máy demo đủ công cụ.

**Slide (10 - 12):** 1 tên đề tài; 2-3 bài toán và mục tiêu; 4 kiến trúc; 5 ERD; 6-7 công nghệ; 8-9 giao diện; 10 kiểm thử; 11 kết luận.

| Phút | Nội dung demo |
|---|---|
| 1 | Chào, giới thiệu đề tài và kiến trúc |
| 2 | Đăng nhập thu ngân, nhận JWT; Shell chỉ hiện POS và Khách hàng |
| 3 | Nhập barcode, vào giỏ, tính tiền thối, thanh toán |
| 4 | Đối soát SSMS 4 bảng (Orders, OrderDetails, Products, Customers); thử mua 999 để thấy rollback |
| 5 | Vấn đáp trên mã nguồn |

**Sự cố:** lỗi kết nối CSDL thì kiểm tra dịch vụ SQL Server và Server Name; WinForms không gọi được API thì kiểm tra API đã chạy chưa và cổng trong `BaseAddress`. Chạy thử trước ít nhất 15 phút.

**Tác phong:** ăn mặc lịch sự, trả lời trung thực, chưa rõ thì xin hỏi lại, bình tĩnh đọc lỗi, nhóm phân vai thuyết trình, thao tác và giải thích code.

### Dễ bị hỏi vấn đáp

1. **Vì sao không nộp `.sql` / `.bak`?** Code-First với `HasData` và Migration tạo CSDL giống nhau trên mọi máy, tránh lệch phiên bản SQL Server.
2. **Vì sao POS dùng ADO.NET?** Cần tra mã vạch nhanh và kiểm soát trực tiếp transaction cho chuỗi thanh toán.
3. **JWT hoạt động thế nào?** API kiểm tra đăng nhập, ký token chứa UserId và Role; Client gửi lại trong header, middleware `JwtBearer` xác minh chữ ký và `[Authorize]` kiểm tra quyền.
4. **Chứng minh tính nguyên tử thế nào?** Mua vượt tồn kho, rồi đối soát SSMS thấy không có hóa đơn mới và tồn kho không đổi.
5. **Dependency Injection và Scoped là gì?** Framework cấp `DbContext` cho mỗi HTTP request và tự giải phóng khi request kết thúc.
6. **`async/await` lợi gì trên API?** Trả luồng về ThreadPool trong lúc chờ I/O, phục vụ được nhiều request đồng thời.
7. **Nhúng form con vào Panel ra sao?** `TopLevel = false`, `FormBorderStyle = None`, `Dock = Fill`, thêm vào panel rồi `Show`.
8. **Vai trò của DTO?** Tách dữ liệu truyền đi khỏi entity, chống lộ trường nhạy cảm và vòng lặp JSON.

### Chỗ tài liệu sai hoặc cần cẩn thận

- **Độ dài báo cáo mâu thuẫn:** phần Tiết 3 ghi 15 - 25 trang, phần rubric và checklist cuối ghi 55 - 75 trang. Phải hỏi giảng viên.
- **Tên endpoint và tham số lệch Buổi 6:** `paged` với `pageNumber` so với `paging`; code mẫu rubric dùng `page`, mặc định `pageSize = 10` và không chặn tham số.
- **Giá:** Buổi 6 và code seeding dùng `Price`, ERD Buổi 7 dùng `CostPrice`, `SellingPrice`. Nên thống nhất trước khi tạo migration.
- **Mật khẩu seed** trong slide đặt thẳng chuỗi thô vào `PasswordHash`; vấn đáp lại nói về mã hóa mật khẩu. Nên băm mật khẩu. JWT ký đối xứng không phải là cách mã hóa mật khẩu.
- **Lộ lỗi:** mẫu `UseExceptionHandler` đầu tiên trả `Error.Message`, mẫu transaction trả `ex.Message` cho client, trái yêu cầu che thông tin nội bộ. Nên chỉ ghi log ở server.
- **`TrustServerCertificate=True`** chỉ nên dùng cho môi trường cục bộ; việc bắt buộc xuất phát từ mặc định mã hóa của thư viện SqlClient, không riêng gì .NET 8.
- **Phân quyền tra cứu và phân trang:** bảng API chỉ cho Admin, Warehouse xem `paging`; cần bảo đảm Cashier vẫn có đường tra cứu hàng.
- **"Rubric 50 tiêu chí"** được nhắc ở Buổi 6 nhưng Buổi 7 chỉ trình bày 5 nhóm, không liệt kê đủ 50 tiêu chí hay trọng số.

## Mẫu báo cáo đồ án

**Lưu ý về nguồn:** mẫu chỉ có bìa, mục lục và tiêu đề các mục. Toàn bộ phần thân là văn bản giữ chỗ tiếng Anh mặc định của Word, không có nội dung lý thuyết, không có hình, bảng hay đoạn hướng dẫn viết. Vì vậy: yêu cầu từng chương suy từ tên mục; quy cách đọc từ định dạng của file `.docx` gốc; phần giải thích lý thuyết là kiến thức bổ sung, không phải lời của mẫu.

### 1. Bố cục báo cáo

**Phần đầu (theo thứ tự)**
- Bìa: "Đồ án môn học", "Lập trình ứng dụng C# .NET Core", tên đề tài, GVHD, họ tên và mã số sinh viên, tháng/năm.
- Lời cảm ơn và lời cam đoan.
- Phiếu nhận xét, đánh giá của giảng viên hướng dẫn.
- Mục lục.
- Danh mục hình ảnh, sơ đồ; danh mục thuật ngữ, từ viết tắt (SOA, RESTful, JWT, ORM, DTO, ACID, POS, EF Core, RDBMS); danh mục bảng biểu.

**Chương 1. Tổng quan đề tài và cơ sở lý thuyết**
- 1.1 Tổng quan: bối cảnh chuyển đổi số bán lẻ, lý do chọn đề tài, mục tiêu và chuẩn đầu ra, đối tượng và phạm vi.
- 1.2 .NET và C#. 1.3 SOA và RESTful API. 1.4 CSDL và truy xuất dữ liệu. 1.5 Bảo mật JWT. 1.6 Desktop client WinForms. (Chi tiết ở mục 3 dưới đây.)

**Chương 2. Phân tích yêu cầu và thiết kế**
- 2.1 Bốn luồng nghiệp vụ: phân quyền và đăng nhập (Admin, Cashier, Warehouse); nhóm hàng và tồn kho; POS (quét mã vạch, tính tiền, trừ kho, tích điểm); báo cáo doanh thu và hiệu suất ca trực.
- 2.2 Sơ đồ 3 lớp (WinForms → Web API → SQL Server) và sơ đồ dòng dữ liệu.
- 2.3 ERD 6 bảng, chi tiết Users, Categories và Products, Customers, Orders và OrderDetails; bảng tổng hợp ràng buộc PK, FK, Unique, Default.
- 2.4 Đặc tả API: quy chuẩn endpoint, header, JSON; `/api/auth`, `/api/categories`, `/api/products`, `/api/ado-products`, `/api/checkout`, `/api/reports`.

**Chương 3. Backend ASP.NET Core Web API**
- 3.1 Cấu trúc `MiniSupermarket.API` (Controllers, Data, Models, DTOs); chuỗi kết nối và khóa bảo mật trong `appsettings.json`; `Program.cs` (DI, middleware, CORS).
- 3.2 Model với Data Annotations; `MiniSupermarketDbContext` với Fluent API; Migrations và dữ liệu mẫu; CRUD; `Include()` và xử lý vòng lặp JSON; phân trang `Skip/Take` và `AsNoTracking`.
- 3.3 `AuthController` (mã hóa mật khẩu, cấp JWT); `AddJwtBearer`, `SymmetricSecurityKey`; `[Authorize]`, `[Authorize(Roles = "...")]`.
- 3.4 Tra mã vạch bằng ADO.NET (`SqlDataReader`); chống SQL Injection bằng `SqlParameter`; Stored Procedure `sp_GetRevenueByCashier`; `SqlTransaction` bọc 4 thao tác thanh toán.
- 3.5 Swagger (Swashbuckle) và nút "Authorize" nhận Bearer Token.

**Chương 4. Frontend WinForms POS**
- 4.1 Solution `MiniSupermarket.WinForms`; `ApiClientService.cs` với `static readonly HttpClient`; tự đính Bearer Token, dùng `System.Net.Http.Json`; `SessionManager.cs`.
- 4.2 Shell một Form: Sidebar, Top Header, Main Workspace; nhúng Form con (`TopLevel = false`, `Dock = Fill`); ẩn/hiện nút theo quyền.
- 4.3 Năm màn hình: `FormLogin`; `FormPOS` (mã vạch, giỏ hàng, tổng tiền, tiền thừa, checkout); `FormProductManagement` (ComboBox, DataGridView, Next/Prev); `FormCategoryManagement` (thêm, sửa, xóa, tìm); `FormReports` (bảng và biểu đồ).
- 4.4 `try ... catch` cho lời gọi mạng; thông báo riêng cho lỗi mạng, 401, 403.

**Chương 5. Kiểm thử và đánh giá**
- 5.1 Môi trường (máy trạm, máy chủ API, SQL Server); dữ liệu gồm 15 tài khoản và 15 mặt hàng.
- 5.2 Swagger/Postman: cấp token, 200/201; 401/403; thời gian phản hồi khi đổi `pageNumber`, `pageSize`.
- 5.3 ACID: kịch bản Commit (đối soát Orders, OrderDetails, Products, Customers trên SSMS) và Rollback (mua vượt tồn kho, không sinh hóa đơn rác).
- 5.4 Bán hàng trọn luồng không dùng chuột (máy quét, phím tắt); thêm/sửa/xóa từ client rồi kiểm tra dưới SQL Server.
- 5.5 Ưu điểm và hạn chế.

**Chương 6. Kết luận và hướng phát triển**
- 6.1 Mức hoàn thành so với đề cương; kiến thức, kỹ năng thu được.
- 6.2 VietQR/VNPay/MoMo; web đặt hàng và app kiểm kho bằng camera; AI dự báo nhập hàng, gợi ý bán kèm.

**Phần cuối**
- Tài liệu tham khảo: giáo trình, Microsoft Learn, chuẩn mã nguồn .NET.
- Phụ lục A: cấu hình SQL Server và lệnh Migrations. B: tài khoản mẫu và phân quyền. C: thống kê Controller và Form.
- Phụ lục chung: link GitHub, tài khoản demo, hướng dẫn cài đặt nhanh.

Mẫu có hai mục "Danh mục hình ảnh" gần trùng nhau và một phụ lục chung lặp ý với phụ lục A, B. Nên gộp lại, hoặc hỏi giảng viên.

### 2. Quy cách trình bày (đọc từ định dạng file mẫu)

| Hạng mục | Thiết lập |
|---|---|
| Khổ giấy | A4, dọc |
| Lề | trái 3 cm, phải 2 cm, trên và dưới 2,54 cm; header/footer 1,27 cm |
| Thân bài | cỡ 12, căn đều hai bên; không khai báo giãn dòng (mặc định đơn) |
| Phông | mục lục dùng Times New Roman 12; thân bài không khai báo phông |
| Heading 1 | Arial 15, đậm, màu tím |
| Heading 2 | Arial 14, đậm nghiêng, xanh dương; cách trên 12 pt, dưới 3 pt |
| Heading 3 | Arial 13, màu cam; cách trên 12 pt, dưới 3 pt |
| Header | "Đồ án Môn học Lập Trình Ứng Dụng C# NET CORE" và tên đề tài |
| Footer | mã sinh viên, họ tên, số trang |
| Trang bìa | không có header/footer |

Đánh số mục tối đa 3 cấp (1.1.1). Mục lục tự động từ Heading 1-3. Mục lục mẫu ghi phụ lục ở khoảng trang 74, nhưng con số này tính trên văn bản giữ chỗ nên không phải yêu cầu về độ dài.

### 3. Kiến thức ôn tập (theo các đề mục của mẫu)

**.NET và C#**
- **.NET Framework → .NET hiện đại:** .NET Framework chỉ chạy trên Windows; .NET Core và .NET 5+ đa nền tảng, mã nguồn mở, hiệu năng tốt hơn. WinForms vẫn chỉ chạy trên Windows.
- **CIL, JIT, CLR:** C# biên dịch ra mã trung gian CIL; khi chạy, JIT dịch CIL thành mã máy; CLR quản lý thực thi, bộ nhớ, ngoại lệ, kiểu.
- **Stack, Heap, GC:** Stack chứa khung lời gọi và biến cục bộ, tự giải phóng khi hàm kết thúc. Heap chứa đối tượng; GC thu hồi đối tượng không còn được tham chiếu, chia thế hệ 0, 1, 2. Tài nguyên như kết nối CSDL vẫn cần `using`.
- **Cú pháp:** auto-property (`{ get; set; }`); generics (`List<T>`, an toàn kiểu); nullable (`int?`, `string?`); `async/await` chờ I/O mà không treo giao diện.

**Kiến trúc và Web API**
- **Monolithic và SOA:** nguyên khối gói mọi chức năng trong một ứng dụng, đơn giản nhưng khó mở rộng riêng; SOA tách thành dịch vụ giao tiếp qua giao thức chuẩn, tái sử dụng được nhưng phức tạp hơn.
- **REST:** mỗi tài nguyên có URI, dùng danh từ số nhiều (`/api/products`); phi trạng thái nghĩa là mỗi request mang đủ thông tin, server không nhớ phiên.
- **HTTP:** GET đọc, POST tạo, PUT thay thế, DELETE xóa. GET, PUT, DELETE là idempotent, POST thì không. Mã: 200 thành công, 201 đã tạo, 204 không nội dung, 400 dữ liệu sai, 401 chưa xác thực, 403 không đủ quyền, 404 không thấy, 409 xung đột, 500 lỗi máy chủ.
- **JSON:** tuần tự hóa là đổi đối tượng thành chuỗi JSON; giải tuần tự là chiều ngược lại.
- **DI:** đăng ký dịch vụ rồi nhận qua constructor. Ba vòng đời: Transient (mỗi lần xin một mới), Scoped (một mỗi request, ví dụ DbContext), Singleton (một cho cả ứng dụng).
- **Middleware:** chuỗi xử lý request theo thứ tự khai báo; `UseCors` → `UseAuthentication` → `UseAuthorization`. CORS là cơ chế của trình duyệt, WinForms không bị ràng buộc bởi nó.

**Dữ liệu**
- **RDBMS và 3NF:** 1NF giá trị nguyên tố; 2NF không phụ thuộc một phần vào khóa ghép; 3NF không phụ thuộc bắc cầu giữa các cột không khóa.
- **ORM, EF Core:** ánh xạ lớp thành bảng, LINQ thành SQL. `DbContext` là phiên làm việc, `DbSet` là bảng, `SaveChanges` ghi thay đổi.
- **Code-First:** viết lớp trước. `Add-Migration` (hoặc `dotnet ef migrations add`) chỉ sinh file; `Update-Database` (`dotnet ef database update`) mới áp dụng vào CSDL.
- **Data Annotations và Fluent API:** cấu hình bằng thuộc tính trên lớp, hoặc bằng mã trong `OnModelCreating`.
- **Deferred execution:** ghép `Where`, `OrderBy` chưa chạy SQL; truy vấn chỉ chạy khi duyệt kết quả hoặc gọi `ToList`, `Count`, `Single`.
- **Include, vòng lặp, phân trang:** `Include` nạp dữ liệu liên quan ngay; quan hệ hai chiều gây vòng lặp JSON, xử lý bằng DTO hoặc bỏ qua vòng lặp. Phân trang: `OrderBy` rồi `Skip((page-1)*size).Take(size)`. `AsNoTracking` bỏ theo dõi thay đổi, hợp cho truy vấn chỉ đọc.
- **ADO.NET:** hướng kết nối (`SqlConnection`, `SqlCommand`, `SqlDataReader`) giữ kết nối khi đọc; ngắt kết nối (`SqlDataAdapter`, `DataTable`) nạp về bộ nhớ rồi đóng.
- **Stored Procedure:** thủ tục SQL lưu sẵn trên server, gọi với tham số.
- **SQL Injection:** không nối chuỗi từ dữ liệu người dùng vào SQL; dùng `SqlParameter`.
- **ACID:** Atomicity (làm hết hoặc không làm gì), Consistency (giữ đúng ràng buộc), Isolation (giao dịch không phá nhau), Durability (đã commit thì không mất). Lỗi ở bất kỳ bước nào phải `Rollback`.

**Bảo mật và Desktop client**
- **Session và JWT:** session lưu trạng thái ở server; JWT tự chứa thông tin, server chỉ cần kiểm chữ ký, đổi lại khó thu hồi trước hạn.
- **Cấu trúc JWT:** `Header.Payload.Signature` mã Base64Url. Payload chứa claims và **không được mã hóa**, không để thông tin bí mật trong đó.
- **HMAC SHA-256 và RBAC:** cùng một khóa bí mật để ký và kiểm; quyền xét theo claim vai trò. Mật khẩu lưu dạng băm một chiều có salt.
- **HttpClient và Socket Exhaustion:** tạo mới cho mỗi request sẽ làm cạn cổng; dùng chung một instance static/singleton, đặt `PooledConnectionLifetime` nếu cần cập nhật DNS.
- **Shell một Form:** Form con đặt `TopLevel = false`, không viền, `Dock = Fill`, thêm vào Panel; đóng Form cũ trước. Ẩn nút chỉ là trải nghiệm, bảo mật thật nằm ở `[Authorize]` phía API.

### 4. Chỗ mẫu khác hoặc lệch với thiết kế CSDL

**Khớp nhau:** 6 bảng; 3 vai trò; checkout động tới Orders, OrderDetails, Products, Customers; ràng buộc `StockQuantity >= 0` phù hợp kịch bản Rollback.

**Lệch hoặc thiếu:**
1. **Khách hàng:** thiết kế CSDL nói dùng EF Core CRUD khách hàng, nhưng mẫu không có `/api/customers` hay màn hình khách hàng.
2. **Khách vãng lai:** `Orders.CustomerId` là NOT NULL, trong khi mẫu mô tả bán lẻ POS và không nhắc đến trường hợp khách không là thành viên. Cần một khách mặc định hoặc cho phép NULL (sẽ khác thiết kế).
3. **Thu ngân không có khóa ngoại:** `Orders.CashierUsername` không tham chiếu `Users`, nên ERD "hoàn chỉnh" và bảng ràng buộc ở 2.3 không có quan hệ Users - Orders.
4. **Ca trực:** mẫu yêu cầu báo cáo theo ca (2.1.4, 3.4.3, 4.3.5), CSDL không có bảng hay cột ca; chỉ suy được từ `CreatedDate` và `CashierUsername`.
5. **Tiền khách đưa, tiền thừa:** mẫu yêu cầu tính trên `FormPOS`, `Orders` không có cột lưu, cũng không có phương thức thanh toán (liên quan hướng VietQR ở 6.2).
6. **3NF:** thiết kế tự nhận đạt 3NF, nhưng `LineTotal`, `TotalItems`, `FinalAmount` là dữ liệu dẫn xuất (`LineTotal` = `Quantity` × `UnitPrice`); `MembershipRank` có thể suy từ điểm nếu hạng tính theo điểm. Nên giải thích trong báo cáo là phi chuẩn hóa có chủ ý để lưu lịch sử và truy vấn nhanh.
7. **Vai trò Warehouse:** cả hai tài liệu nêu vai trò này nhưng không có bảng phiếu nhập kho; mẫu cũng không có màn hình nhập hàng riêng.
8. **Quản lý người dùng:** bảng `Users` có `IsActive`, mẫu chỉ có đăng nhập, không có API hay màn hình quản lý tài khoản.
9. **Dữ liệu mẫu:** mẫu đòi 15 tài khoản và 15 mặt hàng; thiết kế CSDL không quy định số lượng.

---

# Phần B. Tiến độ hiện tại

> **Cập nhật 24/12/2026, sau khi làm buổi 5** (nhánh `feat/buoi-5-ado-net-checkout`, chưa commit). Đã build, áp migration và chạy kịch bản trên Azure SQL Edge; chưa thử trên SQL Server thật, Windows hay WinForms. Bảng "Buổi 5 và 6" và "Lỗi đã biết" bên dưới mô tả `buoi-4` trước khi làm, trừ chỗ ghi khác.
>
> **Buổi 5 đã xong:** `AdoProductController`, `ReportsController` và 3 stored procedure (qua migration), `CheckoutController` (thanh toán, huỷ đơn), 4 bài console, khách vãng lai ID 15. **Còn lại của đợt 1:** `FormPOS` chưa gọi API mới và chưa tra được tên khách.

**Đề tài:** Siêu thị Mini Mẹ & Bé *Baby Care Store* (theo danh sách phân công trong file Excel).

## Các nhánh git

| Nhánh | Nội dung |
|---|---|
| `master` | Bản buổi 1 (dữ liệu trong RAM). **Không phải bản mới nhất** |
| `Buoi-2`, `buoi-3`, `buoi-3-final` | Các mốc buổi 2 và 3 |
| `buoi-4` | **Bản mới nhất.** Làm tiếp từ nhánh này |

## Buổi 1–4: đã làm được gì

| Buổi | Đã có | Còn thiếu so với bài giảng |
|---|---|---|
| 1 | API CRUD và tìm kiếm, Swagger, WinForms | Không thiếu gì đáng kể |
| 2 | JWT, `AuthController`, `[Authorize(Roles)]`, Swagger có nút Authorize, DataAnnotations | `ExecutionTimeFilter`, `GlobalExceptionFilter`; DTO mới dùng một phần |
| 3 | SQL Server, EF Core Code-First, migration, seed (15 nhóm, 20 sản phẩm, 15 khách, 15 tài khoản, 15 hoá đơn) | Cột `CostPrice`, `Unit` có trong tài liệu thiết kế nhưng model chưa có |
| 4 | Shell sidebar, nhúng form, ẩn nút theo quyền, đăng xuất, POS, sản phẩm, tài khoản | Form báo cáo còn trống; `SessionManager` thiếu `CurrentFullName`, `IsLoggedIn`; POS mới có phím F9; chưa thấy các bài mở rộng như thu gọn sidebar, đồng hồ, chế độ tối |

## Buổi 5 và 6: chưa làm

| Hạng mục | Tình trạng trong `buoi-4` |
|---|---|
| `AdoProductController` | Chưa có (mới có `GET api/products/barcode/{barcode}` bằng EF Core) |
| `ReportsController`, stored procedure | Chưa có |
| `CheckoutController` dùng `SqlTransaction` | Chưa có (mới có `POST api/orders/checkout` bằng EF Core) |
| API huỷ đơn | Chưa có |
| `GET api/products/paged`, `GET api/customers/paged` | Chưa có |
| Phân trang trên WinForms | Chưa có (đang tải hết rồi lọc tại máy khách) |
| Thêm/Sửa/Xoá sản phẩm trên WinForms | **Đã có** |

## Lỗi đã biết (đọc từ code)

1. **Khách vãng lai không thanh toán được:** `CustomerId = customerId ?? 0`, không có khách nào mang ID 0 nên vi phạm khoá ngoại.
2. **POS không hiện tên khách:** gọi `customers/phone/{sđt}` là endpoint không tồn tại, lại đọc trường `fullName` trong khi API trả `customerName`.
3. **Xoá nhóm hàng xoá luôn sản phẩm** chưa từng bán (cascade); nhóm có sản phẩm đã bán thì API báo lỗi 500.
4. **Bán âm kho khi hai quầy cùng bán:** đọc tồn kho rồi mới trừ.
5. **Chạy demo:** WinForms gọi `https://localhost:7066`, nên API phải chạy bằng profile `https`.
6. **Chuỗi kết nối** đang trỏ tới một máy cụ thể (`D20836\MISASME2026`).
7. **Bảo mật:** khoá bí mật JWT nằm trong code và `appsettings.json` đã commit; các tài khoản mẫu dùng chung một mật khẩu, được ghi trong README.

8. **ID khách hàng mẫu bị âm (cố ý, có ghi chú trong code, để dành ID dương cho dữ liệu tự tăng):** chỉ 3 khách đầu mang ID 1–3, 12 khách còn lại mang ID -4 đến -15, và cả 15 hoá đơn mẫu đều trỏ vào các ID âm đó. Chạy vẫn được nhưng dễ bị hỏi khi bảo vệ; nên chuẩn bị giải thích khi bảo vệ.

## 50 tiêu chí chấm cuối khoá (đánh giá tạm)

Ký hiệu: ✅ đạt, 🟡 một phần, ❌ chưa có, ❔ cần chạy thử, 📄 không chấm được từ code.

| # | Tiêu chí | Trạng thái | Ghi chú / làm ở đợt |
|---|---|---|---|
| 1 | Trình bày báo cáo Word đúng mẫu | 📄 | Đợt 4 |
| 2 | Chương 1: tổng quan và cơ sở lý thuyết | 📄 | Đợt 4 |
| 3 | Chương 2: phân tích, thiết kế | 📄 | Đợt 4 |
| 4 | Chương 3: backend | 📄 | Đợt 4 |
| 5 | Chương 4: desktop client | 📄 | Đợt 4 (ô mô tả có vẻ dán nhầm) |
| 6 | Chương 5: kiểm thử | 📄 | Đợt 4 (ô mô tả trống) |
| 7 | Chương 6: đánh giá, hướng phát triển | 📄 | Đợt 4 (ô mô tả trống) |
| 8 | Phụ lục, mã nguồn, tài liệu tham khảo | 📄 | Đợt 4 (ô mô tả trống) |
| 9 | Git có ít nhất 5 commit theo tiến độ | ✅ | Tiếp tục commit theo từng buổi |
| 10 | README, `.gitignore`, không có `bin`/`obj` | ✅ | |
| 11 | Đúng 2 project; `Program.cs` có Swagger, CORS | 🟡 | Thiếu CORS. Đợt 3 |
| 12 | Chuỗi kết nối trong `appsettings.json` | ✅ | |
| 13 | Controller tách file, route danh từ số nhiều | ✅ | |
| 14 | Đúng HTTP verb và mã trạng thái | ✅ | |
| 15 | Dùng DTO, không trả entity | 🟡 | Đợt 3 |
| 16 | Controller dùng `async`/`await` | 🟡 | Tiêu chí đòi **toàn bộ** hàm: còn `GetAdminDashboard`, `GetStaffPos` (Categories) và `WeatherForecastController` viết đồng bộ. Đợt 3 |
| 17 | Chạy được trên Swagger | ❔ | Cần chạy thử |
| 18 | Đủ 6 class model | ✅ | |
| 19 | DbContext và khoá ngoại | ✅ | Nên đổi cascade của nhóm hàng |
| 20 | Ràng buộc dữ liệu entity | 🟡 | Giá đang cho bằng 0, tiêu chí yêu cầu > 0. Đợt 3 |
| 21 | Tạo CSDL bằng migration | ✅ | |
| 22 | Seed tối thiểu 15 sản phẩm, 5 nhóm | ✅ | |
| 23 | CRUD qua EF Core | ✅ | |
| 24 | Tìm và lọc bằng LINQ | 🟡 | API chưa có. Đợt 2 |
| 25 | Phân trang server `Skip`/`Take` | ❌ | Đợt 2 |
| 26 | `.Include` tên nhóm hàng | 🟡 | Đợt 2 |
| 27 | `AsNoTracking` | ✅ | |
| 28 | Đăng nhập cấp JWT | ✅ | |
| 29 | Chưa đăng nhập trả 401 | ✅ | API mới của buổi 5 cũng phải có `[Authorize]` |
| 30 | Phân quyền theo vai trò | ✅ | |
| 31 | Gắn token trên Swagger | ✅ | |
| 32 | Tra mã vạch bằng ADO.NET | ✅ | `GET api/ado-products/barcode/{barcode}` |
| 33 | `SqlDataReader`, chống SQL Injection | ✅ | Mọi tham số đi qua `SqlParameter` |
| 34 | Stored procedure báo cáo | ✅ | `sp_GetRevenueByCashier` và 2 thủ tục bài tập |
| 35 | Thanh toán bằng `SqlTransaction`, rollback | ✅ | `POST api/checkout`; `FormPOS` vẫn gọi API cũ |
| 36 | Shell phân vùng cố định | ✅ | |
| 37 | Nhúng form con | ✅ | |
| 38 | Đăng nhập lưu token | ✅ | |
| 39 | Ẩn/hiện nút theo quyền | ✅ | Thu ngân đang thấy POS và Khách hàng (đúng bài giảng buổi 4); ô tiêu chí ghi "chỉ thấy nút POS" |
| 40 | Gọi API tập trung qua `ApiClientService` | 🟡 | Form Nhóm hàng, Khách hàng tự tạo `HttpClient`. Đợt 2 |
| 41 | DataGridView sản phẩm, Thêm/Sửa/Xoá | ✅ | |
| 42 | POS đầy đủ, báo lỗi thân thiện | 🟡 | Khách vãng lai đã sửa; còn lỗi tra tên khách |
| 43 | Tô màu hàng tồn ≤ 10 | ❌ | Đợt 2 (làm cùng lưới sản phẩm) |
| 44 | 4 thẻ số liệu tổng quan | ❌ | Đợt 3 |
| 45 | Biểu đồ cột doanh thu | ❌ | Đợt 3 |
| 46 | Top 5 sản phẩm bán chạy | 🟡 | Đã có API (stored procedure), chưa có giao diện; ô tiêu chí ghi dùng LINQ `GroupBy` |
| 47 | Đổi điểm thưởng trừ tiền | ❌ | Đợt 3 |
| 48 | Xuất Excel/CSV | ❌ | Đợt 3 |
| 49 | Demo trơn tru | 📄 | Đợt 4 |
| 50 | Vấn đáp | 📄 | Đợt 4 |

**Tổng:** 24 đạt (khoảng 48 điểm), 9 một phần, 6 chưa có, 1 cần chạy thử, 10 không chấm được từ code.

---

# Phần C. Kế hoạch làm tiếp

## Chuẩn bị

- Tạo nhánh mới từ `buoi-4` (ví dụ `feat/buoi-5`, sau đó `feat/buoi-6`), commit riêng từng buổi.
- Cần **Windows** để chạy WinForms, **SQL Server** để chạy API, **.NET 8 SDK** để build. Máy Mac đang dùng chưa cài `dotnet`.
- Trước khi sửa: chạy `buoi-4`, ghi lại kết quả các API đang có trên Swagger để so sánh sau khi sửa.

## Chỗ bài thực hành khác với dự án của bạn

Đọc bảng này trước khi chép code mẫu.

| Bài thực hành viết | Dự án của bạn | Nên làm |
|---|---|---|
| 15 sản phẩm tạp hoá, mã vạch `893456789001…` | 20 sản phẩm Mẹ & Bé, mã `893500000001…` | Giữ dữ liệu của bạn, đổi ví dụ khi kiểm thử |
| Báo cáo ra 5 thu ngân, tổng 4.822.000đ | 7 thu ngân, tổng 4.596.000đ | Kết quả khác là đúng. `cashier07` có hoá đơn nhưng không có tài khoản, nên sửa seed |
| Khách vãng lai gửi `CustomerId = 15` | Không có khách nào mang ID 15 | Seed một khách "Khách vãng lai" riêng, không cộng điểm cho khách này |
| Cổng `7123` | Cổng `7066` | Giữ `7066` |
| Tạo `Services/ApiClientService.cs` | Đã có `ApiClientService` trong `SessionManager.cs` | Dùng lại, đừng tạo class trùng tên |
| `POST api/checkout` | `POST api/orders/checkout` | Thêm API mới, chuyển `FormPOS` sang, bỏ đường cũ |
| Client gửi `unitPrice`, server dùng luôn | Server tự lấy giá từ CSDL | **Giữ cách của bạn**, không chép |
| Action viết đồng bộ (`IActionResult`, `Open()`, `ExecuteReader()`) | Tiêu chí 16 đòi mọi hàm đều `async` | Viết `async Task<IActionResult>` với `OpenAsync`, `ExecuteReaderAsync`, `ExecuteScalarAsync`, `ExecuteNonQueryAsync`, `CommitAsync`, `RollbackAsync` |
| Không có `[Authorize]` | Các controller đều có | Thêm `[Authorize]` cho 3 controller mới |
| Lấy `CashierUsername` từ body | Cũng lấy từ body | Nên lấy từ token (`User.Identity.Name`) |
| Đọc tồn kho rồi mới trừ | Cũng vậy | `UPDATE ... WHERE ProductId = @Id AND StockQuantity >= @Qty`, không có dòng nào đổi thì rollback |
| Trả `ex.Message` cho client | | Ghi log, trả thông báo chung |
| Tạo stored procedure bằng SSMS | | Đưa vào **EF migration** (`migrationBuilder.Sql`), vì bài nộp không kèm file `.sql` mà phải có `Migrations/` |
| Bài console ở Tiết 1 và 4 | Solution cần đúng 2 project | Làm ở thư mục riêng, **không thêm vào `.sln`** |
| `FormProductManagement` mẫu thiếu xử lý nút Sửa | Form của bạn đã có | Giữ form cũ, chỉ thêm phân trang |

## Đợt 1: Buổi 5 (tiêu chí 32–35, 42)

| Bước | Việc | File |
|---|---|---|
| 1 | Sửa khách vãng lai và lỗi tra tên khách ở POS (thêm `GET api/customers/phone/{phone}`) | `OrdersController`, `CustomersController`, `FormPOS`, seed |
| 2 | 3 bài console: `ExecuteScalar`, `ExecuteNonQuery`, `ExecuteReader` | Thư mục riêng |
| 3 | `GET api/ado-products/barcode/{barcode}` và `disconnected-cache` | `AdoProductController`, `ProductLookupDto` |
| 4 | Bài tập 2.1 (`filter-stock`), 2.2 (đếm theo nhóm bằng `DataTable`) | `AdoProductController` |
| 5 | `sp_GetRevenueByCashier` và `GET api/reports/revenue-by-cashier` | Migration, `ReportsController`, `CashierRevenueDto` |
| 6 | Bài tập 3.1 (`sp_GetRevenueByDateRange`), 3.2 (`sp_GetTop5SellingProducts`) | Migration, `ReportsController` |
| 7 | Bài console mô phỏng rollback | Thư mục riêng |
| 8 | `POST api/checkout` bằng `SqlTransaction`; chuyển `FormPOS` sang | `CheckoutController`, `CheckoutDtos`, `FormPOS` |
| 9 | `DELETE api/checkout/cancel/{orderId}` (chỉ Admin) | `CheckoutController` |

**Nghiệm thu buổi 5:** tra mã vạch dưới 100ms; mã sai trả 404; báo cáo khớp `SELECT ... GROUP BY` trên SSMS; thanh toán đúng thì tạo hoá đơn, trừ kho, cộng điểm; mua quá tồn thì trả 400 và CSDL không đổi.

## Đợt 2: Buổi 6 (tiêu chí 24–26, 40, 43)

| Bước | Việc | File |
|---|---|---|
| 1 | `ProductItemDto`, `PagedResult<T>` | `Models` hoặc `DTOs` |
| 2 | `GET api/products/paged` (keyword, categoryId, pageNumber, pageSize tối đa 50), `Include`, `AsNoTracking`, `OrderBy` trước `Skip`/`Take` | `ProductsController` |
| 3 | Kiểm tra trên Swagger, xem SQL có `OFFSET ... FETCH NEXT` | |
| 4 | Chuyển mọi form sang `ApiClientService.Client` | Form Nhóm hàng, Khách hàng |
| 5 | Phân trang trên `FormProductManagement`: nút trước/sau, nhãn trang, ComboBox lọc nhóm | `FormProductManagement`, `Dtos.cs` |
| 6 | Tô màu dòng tồn ≤ 10 (`CellFormatting`) | `FormProductManagement` |
| 7 | Bài tập 6.1: `GET api/customers/paged`, giảm dần theo `RewardPoints` | `CustomersController` |

**Nghiệm thu buổi 6:** trang 1 với `pageSize=5` có `totalItems=20`, `totalPages=4`; có `categoryName`; tìm kiếm tính lại số trang; chuyển trang không treo; Thêm/Sửa/Xoá ghi vào CSDL.

**Lưu ý tìm kiếm:** collation mặc định của SQL Server thường không phân biệt hoa thường nhưng **có phân biệt dấu**, nên gõ "sua" sẽ không ra "Sữa".

## Đợt 3: tiêu chí còn sót

| Tiêu chí | Cách làm |
|---|---|
| 44 | `GET api/reports/dashboard-summary` (doanh thu hôm nay, số hoá đơn, khách mới, hàng tồn ≤ 10); 4 thẻ trên `FormQuickReport`. Model `Customer` chưa có ngày đăng ký, cần thêm cột để đếm khách mới |
| 45 | Stored procedure `GROUP BY CAST(CreatedDate AS DATE)`; biểu đồ cột (`Chart`). Trên .NET 8, `Chart` không có sẵn trong WinForms, cần tìm gói phù hợp trước khi làm |
| 46 | Tiêu chí ghi dùng LINQ `GroupBy` + `OrderByDescending` + `Take(5)`; bài 3.2 dùng stored procedure. Làm API theo LINQ |
| 47 | Thêm tuỳ chọn dùng điểm vào `POST api/checkout`, trừ điểm và tiền trong cùng `SqlTransaction` |
| 48 | Xuất CSV từ WinForms (UTF-8 có BOM để Excel đọc đúng tiếng Việt) |
| 11 | Thêm CORS |
| 15 | DTO cho các API còn trả entity |
| 16 | Đổi 2 action đồng bộ sang `async`, xoá `WeatherForecastController` còn sót |
| 20 | Giá bán phải > 0 |
| Buổi 2 | Thêm `ExecutionTimeFilter`, `GlobalExceptionFilter` |

## Đợt 4: báo cáo và bảo vệ (tiêu chí 1–8, 49, 50)

- Viết báo cáo theo mục "Mẫu báo cáo đồ án". Hỏi giảng viên **độ dài** vì bài giảng buổi 7 ghi hai mức khác nhau.
- Chuẩn bị slide, kịch bản demo (đăng nhập → bán một đơn → xem trong CSDL → báo cáo).
- Ôn các mục "Dễ bị hỏi vấn đáp" ở Phần A.
- Nộp `MSSV_HoTen_DoAn_NetCore.zip`: có `.sln` và `Migrations/`, không có `bin`/`obj`, không đặt mật khẩu, không dùng RAR/7Z.

## Câu nên hỏi giảng viên

1. Báo cáo dài 15–25 trang hay 55–75 trang?
2. Ô mô tả tiêu chí 5–8 trong file điểm đang trống hoặc dán nhầm, yêu cầu cụ thể là gì?
3. Định dạng báo cáo: file mẫu dùng cỡ chữ 12, giãn dòng đơn; bài giảng buổi 7 ghi Times New Roman 13, giãn dòng 1.3–1.5. Theo bên nào?
4. Thu ngân được thấy những nút nào: chỉ POS (ô tiêu chí 39) hay cả Khách hàng (bài giảng buổi 4)?
5. Có bắt buộc `Products` có `CostPrice`, `SellingPrice`, `Unit` như tài liệu thiết kế không, hay chỉ cần `Price` như bài thực hành?

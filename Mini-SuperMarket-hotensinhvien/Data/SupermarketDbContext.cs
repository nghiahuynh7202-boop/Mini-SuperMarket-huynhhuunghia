using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Data
{
    // DbContext đại diện cho phiên làm việc với cơ sở dữ liệu SQL Server
    public class SupermarketDbContext : DbContext
    {
        public SupermarketDbContext(DbContextOptions<SupermarketDbContext> options) : base(options) { }

        // Khai báo các bảng dữ liệu ánh xạ từ Model
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Order> Orders { get; set; }               // [MỚI] Hóa đơn bán lẻ
        public DbSet<OrderDetail> OrderDetails { get; set; }   // [MỚI] Chi tiết hóa đơn

        // Cấu hình dữ liệu mồi ban đầu (Data Seeding)
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Tên nhóm hàng là duy nhất.
            modelBuilder.Entity<Category>()
                .HasIndex(c => c.CategoryName)
                .IsUnique();

            // Nạp sẵn 15 nhóm hàng (siêu thị mini mẹ và bé)
            modelBuilder.Entity<Category>().HasData(
                new Category { CategoryId = 1, CategoryName = "Sữa bột công thức", Description = "Sữa bột cho bé 0-6 tháng, 6-12 tháng, trên 1 tuổi" },
                new Category { CategoryId = 2, CategoryName = "Sữa tươi & Sữa chua cho bé", Description = "Sữa tươi tiệt trùng, sữa chua, phô mai que" },
                new Category { CategoryId = 3, CategoryName = "Bỉm & Tã trẻ em", Description = "Bỉm dán, bỉm quần, tã vải sơ sinh" },
                new Category { CategoryId = 4, CategoryName = "Khăn giấy & Khăn ướt", Description = "Khăn ướt không mùi, khăn giấy khô, bông gòn" },
                new Category { CategoryId = 5, CategoryName = "Đồ ăn dặm & Bột ăn dặm", Description = "Bột ăn dặm, cháo tươi, cháo ăn liền cho bé" },
                new Category { CategoryId = 6, CategoryName = "Bánh & Snack cho bé", Description = "Bánh ăn dặm, bánh gạo, bánh quy tan chảy" },
                new Category { CategoryId = 7, CategoryName = "Vitamin & Thực phẩm bổ sung", Description = "Vitamin D3, men vi sinh, siro ăn ngon, DHA" },
                new Category { CategoryId = 8, CategoryName = "Bình sữa & Núm ti", Description = "Bình sữa, núm ti, ti giả, bình tập uống" },
                new Category { CategoryId = 9, CategoryName = "Máy hút sữa & Phụ kiện", Description = "Máy hút sữa, túi trữ sữa, phễu hút, miếng lót thấm sữa" },
                new Category { CategoryId = 10, CategoryName = "Tắm gội & Chăm sóc da bé", Description = "Sữa tắm gội, kem chống hăm, phấn rôm, dầu massage" },
                new Category { CategoryId = 11, CategoryName = "Đồ dùng vệ sinh cho bé", Description = "Chậu tắm, khăn tắm, bấm móng tay, nhiệt kế" },
                new Category { CategoryId = 12, CategoryName = "Quần áo & Phụ kiện sơ sinh", Description = "Bodysuit, bao tay chân, mũ, tả lót, khăn quấn" },
                new Category { CategoryId = 13, CategoryName = "Đồ chơi & Học tập", Description = "Xúc xắc, sách vải, đồ chơi gặm nướu, đồ chơi xếp hình" },
                new Category { CategoryId = 14, CategoryName = "Dinh dưỡng cho mẹ bầu & sau sinh", Description = "Sữa bầu, vitamin bầu, trà lợi sữa, ngũ cốc lợi sữa" },
                new Category { CategoryId = 15, CategoryName = "Chăm sóc mẹ sau sinh", Description = "Đai nịt bụng, băng vệ sinh sau sinh, kem trị rạn da" }
            );

            // Mã vạch sản phẩm là duy nhất
            modelBuilder.Entity<Product>()
                .HasIndex(p => p.Barcode)
                .IsUnique();

            // Nạp sẵn 20 sản phẩm. Dùng ID âm cho các mẫu mới để tránh trùng với ID tự tăng của dữ liệu đã có.
            modelBuilder.Entity<Product>().HasData(
                new Product { ProductId = 1, Barcode = "893500000001", ProductName = "Sữa bột công thức số 1 hộp 800g", Price = 485000m, StockQuantity = 40, CategoryId = 1 },
                new Product { ProductId = 2, Barcode = "893500000002", ProductName = "Sữa tươi tiệt trùng cho bé hộp 110ml (lốc 4)", Price = 28000m, StockQuantity = 120, CategoryId = 2 },
                new Product { ProductId = 3, Barcode = "893500000003", ProductName = "Bỉm dán sơ sinh size NB bịch 66 miếng", Price = 235000m, StockQuantity = 60, CategoryId = 3 },
                new Product { ProductId = 4, Barcode = "893500000004", ProductName = "Khăn ướt không mùi gói 100 tờ", Price = 32000m, StockQuantity = 200, CategoryId = 4 },
                new Product { ProductId = 5, Barcode = "893500000005", ProductName = "Bột ăn dặm rau củ hộp 200g", Price = 68000m, StockQuantity = 90, CategoryId = 5 },
                new Product { ProductId = 6, Barcode = "893500000006", ProductName = "Bánh gạo ăn dặm vị táo gói 40g", Price = 35000m, StockQuantity = 150, CategoryId = 6 },
                new Product { ProductId = 7, Barcode = "893500000007", ProductName = "Vitamin D3 dạng nhỏ giọt chai 10ml", Price = 195000m, StockQuantity = 55, CategoryId = 7 },
                new Product { ProductId = 8, Barcode = "893500000008", ProductName = "Bình sữa cổ rộng PPSU 240ml", Price = 165000m, StockQuantity = 45, CategoryId = 8 },
                new Product { ProductId = 9, Barcode = "893500000009", ProductName = "Túi trữ sữa mẹ 200ml hộp 30 túi", Price = 98000m, StockQuantity = 80, CategoryId = 9 },
                new Product { ProductId = 10, Barcode = "893500000010", ProductName = "Sữa tắm gội toàn thân cho bé chai 500ml", Price = 125000m, StockQuantity = 70, CategoryId = 10 },
                new Product { ProductId = 11, Barcode = "893500000011", ProductName = "Nhiệt kế điện tử đo trán", Price = 320000m, StockQuantity = 25, CategoryId = 11 },
                new Product { ProductId = 12, Barcode = "893500000012", ProductName = "Bộ bodysuit cotton sơ sinh (set 3 cái)", Price = 150000m, StockQuantity = 50, CategoryId = 12 },
                new Product { ProductId = 13, Barcode = "893500000013", ProductName = "Xúc xắc gặm nướu silicone", Price = 72000m, StockQuantity = 85, CategoryId = 13 },
                new Product { ProductId = 14, Barcode = "893500000014", ProductName = "Sữa bầu hương vani hộp 400g", Price = 310000m, StockQuantity = 35, CategoryId = 14 },
                new Product { ProductId = 15, Barcode = "893500000015", ProductName = "Đai nịt bụng sau sinh size M", Price = 185000m, StockQuantity = 30, CategoryId = 15 },
                new Product { ProductId = -16, Barcode = "893500000016", ProductName = "Sữa chua uống vị dâu lốc 4 chai", Price = 26000m, StockQuantity = 100, CategoryId = 2 },
                new Product { ProductId = -17, Barcode = "893500000017", ProductName = "Bỉm quần cho bé size M bịch 48 miếng", Price = 219000m, StockQuantity = 45, CategoryId = 3 },
                new Product { ProductId = -18, Barcode = "893500000018", ProductName = "Khăn giấy mềm cho bé hộp 150 tờ", Price = 39000m, StockQuantity = 85, CategoryId = 4 },
                new Product { ProductId = -19, Barcode = "893500000019", ProductName = "Cháo tươi thịt gà và bí đỏ gói 240g", Price = 29000m, StockQuantity = 90, CategoryId = 5 },
                new Product { ProductId = -20, Barcode = "893500000020", ProductName = "Kem chống hăm cho bé tuýp 50g", Price = 108000m, StockQuantity = 65, CategoryId = 10 }
            );

            // Số điện thoại khách hàng là duy nhất
            modelBuilder.Entity<Customer>()
                .HasIndex(c => c.PhoneNumber)
                .IsUnique();

            // Nạp sẵn 15 khách hàng mẫu. Dùng ID âm cho các mẫu mới để dành ID dương cho dữ liệu tự tăng.
            modelBuilder.Entity<Customer>().HasData(
                new Customer { CustomerId = 1, CustomerName = "Nguyễn Văn A", PhoneNumber = "0901122334", Address = "45 Đồng Khởi, Phường Sài Gòn, TP. Hồ Chí Minh", MembershipRank = "Vàng", RewardPoints = 150 },
                new Customer { CustomerId = 2, CustomerName = "Trần Thị B", PhoneNumber = "0918877665", Address = "128 Lê Lai, Phường Bến Thành, TP. Hồ Chí Minh", MembershipRank = "Bạc", RewardPoints = 50 },
                new Customer { CustomerId = 3, CustomerName = "Lê Văn C", PhoneNumber = "0983344556", Address = "212 Hai Bà Trưng, Phường Tân Định, TP. Hồ Chí Minh", MembershipRank = "Chuẩn", RewardPoints = 10 },
                new Customer { CustomerId = -4, CustomerName = "Phạm Hồng Nhung", PhoneNumber = "0000000004", Address = "364 Nguyễn Đình Chiểu, Phường Bàn Cờ, TP. Hồ Chí Minh", MembershipRank = "Bạch Kim", RewardPoints = 520 },
                new Customer { CustomerId = -5, CustomerName = "Võ Thành Nam", PhoneNumber = "0000000005", Address = "57 Châu Văn Liêm, Phường Chợ Lớn, TP. Hồ Chí Minh", MembershipRank = "Chuẩn", RewardPoints = 80 },
                new Customer { CustomerId = -6, CustomerName = "Đỗ Thị Mỹ Duyên", PhoneNumber = "0000000006", Address = "90 Phan Đăng Lưu, Phường Gia Định, TP. Hồ Chí Minh", MembershipRank = "Bạc", RewardPoints = 210 },
                new Customer { CustomerId = -7, CustomerName = "Hoàng Quốc Bảo", PhoneNumber = "0000000007", Address = "245 Nguyễn Thị Thập, Phường Tân Hưng, TP. Hồ Chí Minh", MembershipRank = "Chuẩn", RewardPoints = 15 },
                new Customer { CustomerId = -8, CustomerName = "Bùi Lan Hương", PhoneNumber = "0000000008", Address = "18 Phan Đình Phùng, Phường Cầu Kiệu, TP. Hồ Chí Minh", MembershipRank = "Vàng", RewardPoints = 410 },
                new Customer { CustomerId = -9, CustomerName = "Đặng Tuấn Kiệt", PhoneNumber = "0000000009", Address = "402 Cộng Hòa, Phường Tân Bình, TP. Hồ Chí Minh", MembershipRank = "Chuẩn", RewardPoints = 95 },
                new Customer { CustomerId = -10, CustomerName = "Ngô Thanh Vân", PhoneNumber = "0000000010", Address = "76 Võ Văn Ngân, Phường Thủ Đức, TP. Hồ Chí Minh", MembershipRank = "Bạch Kim", RewardPoints = 650 },
                new Customer { CustomerId = -11, CustomerName = "Trương Đình Trọng", PhoneNumber = "0000000011", Address = "153 Lê Văn Việt, Phường Tăng Nhơn Phú, TP. Hồ Chí Minh", MembershipRank = "Chuẩn", RewardPoints = 30 },
                new Customer { CustomerId = -12, CustomerName = "Lý Mỹ Lệ", PhoneNumber = "0000000012", Address = "35 Mai Chí Thọ, Phường An Khánh, TP. Hồ Chí Minh", MembershipRank = "Bạc", RewardPoints = 180 },
                new Customer { CustomerId = -13, CustomerName = "Vũ Đức Thịnh", PhoneNumber = "0000000013", Address = "210 Cách Mạng Tháng Tám, Phường Thủ Dầu Một, TP. Hồ Chí Minh", MembershipRank = "Bạc", RewardPoints = 290 },
                new Customer { CustomerId = -14, CustomerName = "Phan Bích Thủy", PhoneNumber = "0000000014", Address = "88 Trần Hưng Đạo, Phường Dĩ An, TP. Hồ Chí Minh", MembershipRank = "Vàng", RewardPoints = 480 },
                new Customer { CustomerId = -15, CustomerName = "Dương Gia Huy", PhoneNumber = "0000000015", Address = "124 Lê Hồng Phong, Phường Vũng Tàu, TP. Hồ Chí Minh", MembershipRank = "Chuẩn", RewardPoints = 0 },
                new Customer { CustomerId = Customer.WalkInId, CustomerName = "Khách vãng lai", PhoneNumber = "0000000000", MembershipRank = "Chuẩn", RewardPoints = 0 }
            );

            // [MỚI] Tên đăng nhập là duy nhất
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Username)
                .IsUnique();

            // [MỚI] Nạp sẵn 15 tài khoản nhân viên
            // Mật khẩu gốc: Admin = Admin@123 | Cashier = Cashier@123
            //               Warehouse = Warehouse@123 | staff_lock = Locked@123 (bị khóa)
            modelBuilder.Entity<User>().HasData(
             new User { UserId = 1, Username = "admin01", PasswordHash = "$2b$11$wJb69wJzxA/YzQV0xIkGWucXJcOhmawPW91gXQY9/5PlYl.qkaVda", FullName = "Nguyễn Quản Trị", Role = "Admin", IsActive = true },
             new User { UserId = 2, Username = "admin02", PasswordHash = "$2b$11$wJb69wJzxA/YzQV0xIkGWucXJcOhmawPW91gXQY9/5PlYl.qkaVda", FullName = "Trần Giám Đốc", Role = "Admin", IsActive = true },
             new User { UserId = 3, Username = "cashier01", PasswordHash = "$2b$11$wJb69wJzxA/YzQV0xIkGWucXJcOhmawPW91gXQY9/5PlYl.qkaVda", FullName = "Lê Thu Ngân", Role = "Cashier", IsActive = true },
             new User { UserId = 4, Username = "cashier02", PasswordHash = "$2b$11$wJb69wJzxA/YzQV0xIkGWucXJcOhmawPW91gXQY9/5PlYl.qkaVda", FullName = "Phạm Bán Hàng", Role = "Cashier", IsActive = true },
             new User { UserId = 5, Username = "cashier03", PasswordHash = "$2b$11$wJb69wJzxA/YzQV0xIkGWucXJcOhmawPW91gXQY9/5PlYl.qkaVda", FullName = "Hoàng Thu Ngân", Role = "Cashier", IsActive = true },
             new User { UserId = 6, Username = "cashier04", PasswordHash = "$2b$11$wJb69wJzxA/YzQV0xIkGWucXJcOhmawPW91gXQY9/5PlYl.qkaVda", FullName = "Vũ Thị Quầy", Role = "Cashier", IsActive = true },
             new User { UserId = 7, Username = "cashier05", PasswordHash = "$2b$11$wJb69wJzxA/YzQV0xIkGWucXJcOhmawPW91gXQY9/5PlYl.qkaVda", FullName = "Đỗ Bán Lẻ", Role = "Cashier", IsActive = true },
             new User { UserId = 8, Username = "ware01", PasswordHash = "$2b$11$wJb69wJzxA/YzQV0xIkGWucXJcOhmawPW91gXQY9/5PlYl.qkaVda", FullName = "Ngô Quản Kho", Role = "Warehouse", IsActive = true },
             new User { UserId = 9, Username = "ware02", PasswordHash = "$2b$11$wJb69wJzxA/YzQV0xIkGWucXJcOhmawPW91gXQY9/5PlYl.qkaVda", FullName = "Bùi Kiểm Kê", Role = "Warehouse", IsActive = true },
             new User { UserId = 10, Username = "ware03", PasswordHash = "$2b$11$wJb69wJzxA/YzQV0xIkGWucXJcOhmawPW91gXQY9/5PlYl.qkaVda", FullName = "Dương Thủ Kho", Role = "Warehouse", IsActive = true },
             new User { UserId = 11, Username = "ware04", PasswordHash = "$2b$11$wJb69wJzxA/YzQV0xIkGWucXJcOhmawPW91gXQY9/5PlYl.qkaVda", FullName = "Lý Nhập Hàng", Role = "Warehouse", IsActive = true },
             new User { UserId = 12, Username = "admin_backup", PasswordHash = "$2b$11$wJb69wJzxA/YzQV0xIkGWucXJcOhmawPW91gXQY9/5PlYl.qkaVda", FullName = "Đặng Hỗ Trợ", Role = "Admin", IsActive = true },
             new User { UserId = 13, Username = "cashier06", PasswordHash = "$2b$11$wJb69wJzxA/YzQV0xIkGWucXJcOhmawPW91gXQY9/5PlYl.qkaVda", FullName = "Hồ Ca Chiều", Role = "Cashier", IsActive = true },
             new User { UserId = 14, Username = "ware05", PasswordHash = "$2b$11$wJb69wJzxA/YzQV0xIkGWucXJcOhmawPW91gXQY9/5PlYl.qkaVda", FullName = "Trương Vận Chuyển", Role = "Warehouse", IsActive = true },
             new User { UserId = 15, Username = "supervisor", PasswordHash = "$2b$11$wJb69wJzxA/YzQV0xIkGWucXJcOhmawPW91gXQY9/5PlYl.qkaVda", FullName = "Mai Giám Sát", Role = "Admin", IsActive = true }
         );

            // [MỚI] Mã hóa đơn là duy nhất
            modelBuilder.Entity<Order>()
                .HasIndex(o => o.OrderCode)
                .IsUnique();

            // Giữ lịch sử hóa đơn khi có yêu cầu xóa khách hàng hoặc sản phẩm.
            modelBuilder.Entity<Order>()
                .HasOne(o => o.Customer)
                .WithMany(c => c.Orders)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<OrderDetail>()
                .HasOne(d => d.Product)
                .WithMany(p => p.OrderDetails)
                .OnDelete(DeleteBehavior.NoAction);

            // Nạp sẵn 15 hóa đơn cho các khách hàng mẫu mới, với thu ngân cashier01-07.
            // FinalAmount = tổng LineTotal | TotalItems = tổng Quantity | RewardPoints = FinalAmount / 10.000
            modelBuilder.Entity<Order>().HasData(
                new Order { OrderId = 1, OrderCode = "HD20261201-001", CreatedDate = new DateTime(2026, 12, 1, 15, 13, 0), CustomerId = -4, CashierUsername = "cashier01", TotalItems = 3, FinalAmount = 88000m, RewardPoints = 8 },
                new Order { OrderId = 2, OrderCode = "HD20261201-002", CreatedDate = new DateTime(2026, 12, 1, 12, 26, 0), CustomerId = -5, CashierUsername = "cashier01", TotalItems = 1, FinalAmount = 485000m, RewardPoints = 48 },
                new Order { OrderId = 3, OrderCode = "HD20261202-001", CreatedDate = new DateTime(2026, 12, 2, 9, 39, 0), CustomerId = -6, CashierUsername = "cashier02", TotalItems = 3, FinalAmount = 299000m, RewardPoints = 29 },
                new Order { OrderId = 4, OrderCode = "HD20261202-002", CreatedDate = new DateTime(2026, 12, 2, 16, 52, 0), CustomerId = -7, CashierUsername = "cashier02", TotalItems = 4, FinalAmount = 243000m, RewardPoints = 24 },
                new Order { OrderId = 5, OrderCode = "HD20261203-001", CreatedDate = new DateTime(2026, 12, 3, 13, 5, 0), CustomerId = -8, CashierUsername = "cashier03", TotalItems = 2, FinalAmount = 320000m, RewardPoints = 32 },
                new Order { OrderId = 6, OrderCode = "HD20261203-002", CreatedDate = new DateTime(2026, 12, 3, 10, 18, 0), CustomerId = -9, CashierUsername = "cashier03", TotalItems = 1, FinalAmount = 165000m, RewardPoints = 16 },
                new Order { OrderId = 7, OrderCode = "HD20261204-001", CreatedDate = new DateTime(2026, 12, 4, 17, 31, 0), CustomerId = -10, CashierUsername = "cashier04", TotalItems = 4, FinalAmount = 194000m, RewardPoints = 19 },
                new Order { OrderId = 8, OrderCode = "HD20261204-002", CreatedDate = new DateTime(2026, 12, 4, 14, 44, 0), CustomerId = -11, CashierUsername = "cashier04", TotalItems = 1, FinalAmount = 310000m, RewardPoints = 31 },
                new Order { OrderId = 9, OrderCode = "HD20261205-001", CreatedDate = new DateTime(2026, 12, 5, 11, 57, 0), CustomerId = -12, CashierUsername = "cashier05", TotalItems = 3, FinalAmount = 372000m, RewardPoints = 37 },
                new Order { OrderId = 10, OrderCode = "HD20261205-002", CreatedDate = new DateTime(2026, 12, 5, 8, 10, 0), CustomerId = -13, CashierUsername = "cashier05", TotalItems = 2, FinalAmount = 348000m, RewardPoints = 34 },
                new Order { OrderId = 11, OrderCode = "HD20261206-001", CreatedDate = new DateTime(2026, 12, 6, 15, 23, 0), CustomerId = -14, CashierUsername = "cashier06", TotalItems = 2, FinalAmount = 283000m, RewardPoints = 28 },
                new Order { OrderId = 12, OrderCode = "HD20261206-002", CreatedDate = new DateTime(2026, 12, 6, 12, 36, 0), CustomerId = -15, CashierUsername = "cashier06", TotalItems = 5, FinalAmount = 208000m, RewardPoints = 20 },
                new Order { OrderId = 13, OrderCode = "HD20261207-001", CreatedDate = new DateTime(2026, 12, 7, 9, 49, 0), CustomerId = -4, CashierUsername = "cashier07", TotalItems = 1, FinalAmount = 235000m, RewardPoints = 23 },
                new Order { OrderId = 14, OrderCode = "HD20261207-002", CreatedDate = new DateTime(2026, 12, 7, 16, 2, 0), CustomerId = -5, CashierUsername = "cashier07", TotalItems = 4, FinalAmount = 477000m, RewardPoints = 47 },
                new Order { OrderId = 15, OrderCode = "HD20261208-001", CreatedDate = new DateTime(2026, 12, 8, 13, 15, 0), CustomerId = -6, CashierUsername = "cashier01", TotalItems = 4, FinalAmount = 569000m, RewardPoints = 56 }
            );

            // [MỚI] Nạp sẵn 28 dòng chi tiết (UnitPrice = giá trong bảng Products)
            modelBuilder.Entity<OrderDetail>().HasData(
                new OrderDetail { OrderDetailId = 1, OrderId = 1, ProductId = 2, Quantity = 2, UnitPrice = 28000m, LineTotal = 56000m },
                new OrderDetail { OrderDetailId = 2, OrderId = 1, ProductId = 4, Quantity = 1, UnitPrice = 32000m, LineTotal = 32000m },
                new OrderDetail { OrderDetailId = 3, OrderId = 2, ProductId = 1, Quantity = 1, UnitPrice = 485000m, LineTotal = 485000m },
                new OrderDetail { OrderDetailId = 4, OrderId = 3, ProductId = 3, Quantity = 1, UnitPrice = 235000m, LineTotal = 235000m },
                new OrderDetail { OrderDetailId = 5, OrderId = 3, ProductId = 4, Quantity = 2, UnitPrice = 32000m, LineTotal = 64000m },
                new OrderDetail { OrderDetailId = 6, OrderId = 4, ProductId = 5, Quantity = 2, UnitPrice = 68000m, LineTotal = 136000m },
                new OrderDetail { OrderDetailId = 7, OrderId = 4, ProductId = 6, Quantity = 1, UnitPrice = 35000m, LineTotal = 35000m },
                new OrderDetail { OrderDetailId = 8, OrderId = 4, ProductId = 13, Quantity = 1, UnitPrice = 72000m, LineTotal = 72000m },
                new OrderDetail { OrderDetailId = 9, OrderId = 5, ProductId = 7, Quantity = 1, UnitPrice = 195000m, LineTotal = 195000m },
                new OrderDetail { OrderDetailId = 10, OrderId = 5, ProductId = 10, Quantity = 1, UnitPrice = 125000m, LineTotal = 125000m },
                new OrderDetail { OrderDetailId = 11, OrderId = 6, ProductId = 8, Quantity = 1, UnitPrice = 165000m, LineTotal = 165000m },
                new OrderDetail { OrderDetailId = 12, OrderId = 7, ProductId = 9, Quantity = 1, UnitPrice = 98000m, LineTotal = 98000m },
                new OrderDetail { OrderDetailId = 13, OrderId = 7, ProductId = 4, Quantity = 3, UnitPrice = 32000m, LineTotal = 96000m },
                new OrderDetail { OrderDetailId = 14, OrderId = 8, ProductId = 14, Quantity = 1, UnitPrice = 310000m, LineTotal = 310000m },
                new OrderDetail { OrderDetailId = 15, OrderId = 9, ProductId = 12, Quantity = 2, UnitPrice = 150000m, LineTotal = 300000m },
                new OrderDetail { OrderDetailId = 16, OrderId = 9, ProductId = 13, Quantity = 1, UnitPrice = 72000m, LineTotal = 72000m },
                new OrderDetail { OrderDetailId = 17, OrderId = 10, ProductId = 11, Quantity = 1, UnitPrice = 320000m, LineTotal = 320000m },
                new OrderDetail { OrderDetailId = 18, OrderId = 10, ProductId = 2, Quantity = 1, UnitPrice = 28000m, LineTotal = 28000m },
                new OrderDetail { OrderDetailId = 19, OrderId = 11, ProductId = 15, Quantity = 1, UnitPrice = 185000m, LineTotal = 185000m },
                new OrderDetail { OrderDetailId = 20, OrderId = 11, ProductId = 9, Quantity = 1, UnitPrice = 98000m, LineTotal = 98000m },
                new OrderDetail { OrderDetailId = 21, OrderId = 12, ProductId = 6, Quantity = 4, UnitPrice = 35000m, LineTotal = 140000m },
                new OrderDetail { OrderDetailId = 22, OrderId = 12, ProductId = 5, Quantity = 1, UnitPrice = 68000m, LineTotal = 68000m },
                new OrderDetail { OrderDetailId = 23, OrderId = 13, ProductId = 3, Quantity = 1, UnitPrice = 235000m, LineTotal = 235000m },
                new OrderDetail { OrderDetailId = 24, OrderId = 14, ProductId = 10, Quantity = 2, UnitPrice = 125000m, LineTotal = 250000m },
                new OrderDetail { OrderDetailId = 25, OrderId = 14, ProductId = 7, Quantity = 1, UnitPrice = 195000m, LineTotal = 195000m },
                new OrderDetail { OrderDetailId = 26, OrderId = 14, ProductId = 4, Quantity = 1, UnitPrice = 32000m, LineTotal = 32000m },
                new OrderDetail { OrderDetailId = 27, OrderId = 15, ProductId = 1, Quantity = 1, UnitPrice = 485000m, LineTotal = 485000m },
                new OrderDetail { OrderDetailId = 28, OrderId = 15, ProductId = 2, Quantity = 3, UnitPrice = 28000m, LineTotal = 84000m }
            );
        }
    }
}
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

        // Cấu hình dữ liệu mồi ban đầu (Data Seeding)
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Nạp sẵn 15 nhóm hàng (siêu thị mini mẹ và bé) vào SQL Server ngay khi tạo bảng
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

            // Số điện thoại khách hàng là duy nhất (không cho phép trùng ở mức CSDL)
            modelBuilder.Entity<Customer>()
                .HasIndex(c => c.PhoneNumber)
                .IsUnique();

            // Nạp sẵn 3 khách hàng mẫu vào SQL Server khi chạy Migration
            modelBuilder.Entity<Customer>().HasData(
                new Customer { CustomerId = 1, CustomerName = "Nguyễn Văn A", PhoneNumber = "0901122334", MembershipRank = "Vàng", RewardPoints = 150 },
                new Customer { CustomerId = 2, CustomerName = "Trần Thị B", PhoneNumber = "0918877665", MembershipRank = "Bạc", RewardPoints = 50 },
                new Customer { CustomerId = 3, CustomerName = "Lê Văn C", PhoneNumber = "0983344556", MembershipRank = "Chuẩn", RewardPoints = 10 }
            );
        }
    }
}
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Mini_SuperMarket_hotensinhvien.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreateDatabase : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    CategoryId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CategoryName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.CategoryId);
                });

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    ProductId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Barcode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ProductName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    StockQuantity = table.Column<int>(type: "int", nullable: false),
                    CategoryId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.ProductId);
                    table.ForeignKey(
                        name: "FK_Products_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "CategoryId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "CategoryId", "CategoryName", "Description" },
                values: new object[,]
                {
                    { 1, "Sữa bột công thức", "Sữa bột cho bé 0-6 tháng, 6-12 tháng, trên 1 tuổi" },
                    { 2, "Sữa tươi & Sữa chua cho bé", "Sữa tươi tiệt trùng, sữa chua, phô mai que" },
                    { 3, "Bỉm & Tã trẻ em", "Bỉm dán, bỉm quần, tã vải sơ sinh" },
                    { 4, "Khăn giấy & Khăn ướt", "Khăn ướt không mùi, khăn giấy khô, bông gòn" },
                    { 5, "Đồ ăn dặm & Bột ăn dặm", "Bột ăn dặm, cháo tươi, cháo ăn liền cho bé" },
                    { 6, "Bánh & Snack cho bé", "Bánh ăn dặm, bánh gạo, bánh quy tan chảy" },
                    { 7, "Vitamin & Thực phẩm bổ sung", "Vitamin D3, men vi sinh, siro ăn ngon, DHA" },
                    { 8, "Bình sữa & Núm ti", "Bình sữa, núm ti, ti giả, bình tập uống" },
                    { 9, "Máy hút sữa & Phụ kiện", "Máy hút sữa, túi trữ sữa, phễu hút, miếng lót thấm sữa" },
                    { 10, "Tắm gội & Chăm sóc da bé", "Sữa tắm gội, kem chống hăm, phấn rôm, dầu massage" },
                    { 11, "Đồ dùng vệ sinh cho bé", "Chậu tắm, khăn tắm, bấm móng tay, nhiệt kế" },
                    { 12, "Quần áo & Phụ kiện sơ sinh", "Bodysuit, bao tay chân, mũ, tả lót, khăn quấn" },
                    { 13, "Đồ chơi & Học tập", "Xúc xắc, sách vải, đồ chơi gặm nướu, đồ chơi xếp hình" },
                    { 14, "Dinh dưỡng cho mẹ bầu & sau sinh", "Sữa bầu, vitamin bầu, trà lợi sữa, ngũ cốc lợi sữa" },
                    { 15, "Chăm sóc mẹ sau sinh", "Đai nịt bụng, băng vệ sinh sau sinh, kem trị rạn da" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Products_CategoryId",
                table: "Products",
                column: "CategoryId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "Categories");
        }
    }
}

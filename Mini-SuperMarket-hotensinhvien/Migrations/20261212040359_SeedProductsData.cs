using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Mini_SuperMarket_hotensinhvien.Migrations
{
    /// <inheritdoc />
    public partial class SeedProductsData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "ProductId", "Barcode", "CategoryId", "Price", "ProductName", "StockQuantity" },
                values: new object[,]
                {
                    { 1, "893500000001", 1, 485000m, "Sữa bột công thức số 1 hộp 800g", 40 },
                    { 2, "893500000002", 2, 28000m, "Sữa tươi tiệt trùng cho bé hộp 110ml (lốc 4)", 120 },
                    { 3, "893500000003", 3, 235000m, "Bỉm dán sơ sinh size NB bịch 66 miếng", 60 },
                    { 4, "893500000004", 4, 32000m, "Khăn ướt không mùi gói 100 tờ", 200 },
                    { 5, "893500000005", 5, 68000m, "Bột ăn dặm rau củ hộp 200g", 90 },
                    { 6, "893500000006", 6, 35000m, "Bánh gạo ăn dặm vị táo gói 40g", 150 },
                    { 7, "893500000007", 7, 195000m, "Vitamin D3 dạng nhỏ giọt chai 10ml", 55 },
                    { 8, "893500000008", 8, 165000m, "Bình sữa cổ rộng PPSU 240ml", 45 },
                    { 9, "893500000009", 9, 98000m, "Túi trữ sữa mẹ 200ml hộp 30 túi", 80 },
                    { 10, "893500000010", 10, 125000m, "Sữa tắm gội toàn thân cho bé chai 500ml", 70 },
                    { 11, "893500000011", 11, 320000m, "Nhiệt kế điện tử đo trán", 25 },
                    { 12, "893500000012", 12, 150000m, "Bộ bodysuit cotton sơ sinh (set 3 cái)", 50 },
                    { 13, "893500000013", 13, 72000m, "Xúc xắc gặm nướu silicone", 85 },
                    { 14, "893500000014", 14, 310000m, "Sữa bầu hương vani hộp 400g", 35 },
                    { 15, "893500000015", 15, 185000m, "Đai nịt bụng sau sinh size M", 30 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Products_Barcode",
                table: "Products",
                column: "Barcode",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Products_Barcode",
                table: "Products");

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 15);
        }
    }
}

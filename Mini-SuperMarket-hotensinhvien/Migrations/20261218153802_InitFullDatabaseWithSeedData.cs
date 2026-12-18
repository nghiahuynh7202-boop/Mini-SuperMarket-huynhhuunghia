using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Mini_SuperMarket_hotensinhvien.Migrations
{
    /// <inheritdoc />
    public partial class InitFullDatabaseWithSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    OrderId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CustomerId = table.Column<int>(type: "int", nullable: false),
                    CashierUsername = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    TotalItems = table.Column<int>(type: "int", nullable: false),
                    FinalAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    RewardPoints = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.OrderId);
                    table.ForeignKey(
                        name: "FK_Orders_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customers",
                        principalColumn: "CustomerId");
                });

            migrationBuilder.CreateTable(
                name: "OrderDetails",
                columns: table => new
                {
                    OrderDetailId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderId = table.Column<int>(type: "int", nullable: false),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    UnitPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    LineTotal = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderDetails", x => x.OrderDetailId);
                    table.ForeignKey(
                        name: "FK_OrderDetails_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "OrderId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OrderDetails_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "ProductId");
                });

            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "CustomerId", "Address", "CustomerName", "MembershipRank", "PhoneNumber", "RewardPoints" },
                values: new object[,]
                {
                    { -15, null, "Dương Gia Huy", "Chuẩn", "0000000015", 0 },
                    { -14, null, "Phan Bích Thủy", "Vàng", "0000000014", 480 },
                    { -13, null, "Vũ Đức Thịnh", "Bạc", "0000000013", 290 },
                    { -12, null, "Lý Mỹ Lệ", "Bạc", "0000000012", 180 },
                    { -11, null, "Trương Đình Trọng", "Chuẩn", "0000000011", 30 },
                    { -10, null, "Ngô Thanh Vân", "Bạch Kim", "0000000010", 650 },
                    { -9, null, "Đặng Tuấn Kiệt", "Chuẩn", "0000000009", 95 },
                    { -8, null, "Bùi Lan Hương", "Vàng", "0000000008", 410 },
                    { -7, null, "Hoàng Quốc Bảo", "Chuẩn", "0000000007", 15 },
                    { -6, null, "Đỗ Thị Mỹ Duyên", "Bạc", "0000000006", 210 },
                    { -5, null, "Võ Thành Nam", "Chuẩn", "0000000005", 80 },
                    { -4, null, "Phạm Hồng Nhung", "Bạch Kim", "0000000004", 520 }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "ProductId", "Barcode", "CategoryId", "Price", "ProductName", "StockQuantity" },
                values: new object[,]
                {
                    { -20, "893500000020", 10, 108000m, "Kem chống hăm cho bé tuýp 50g", 65 },
                    { -19, "893500000019", 5, 29000m, "Cháo tươi thịt gà và bí đỏ gói 240g", 90 },
                    { -18, "893500000018", 4, 39000m, "Khăn giấy mềm cho bé hộp 150 tờ", 85 },
                    { -17, "893500000017", 3, 219000m, "Bỉm quần cho bé size M bịch 48 miếng", 45 },
                    { -16, "893500000016", 2, 26000m, "Sữa chua uống vị dâu lốc 4 chai", 100 }
                });

            migrationBuilder.InsertData(
                table: "Orders",
                columns: new[] { "OrderId", "CashierUsername", "CreatedDate", "CustomerId", "FinalAmount", "OrderCode", "RewardPoints", "TotalItems" },
                values: new object[,]
                {
                    { 1, "cashier01", new DateTime(2026, 12, 1, 15, 13, 0, 0, DateTimeKind.Unspecified), -4, 88000m, "HD20261201-001", 8, 3 },
                    { 2, "cashier01", new DateTime(2026, 12, 1, 12, 26, 0, 0, DateTimeKind.Unspecified), -5, 485000m, "HD20261201-002", 48, 1 },
                    { 3, "cashier02", new DateTime(2026, 12, 2, 9, 39, 0, 0, DateTimeKind.Unspecified), -6, 299000m, "HD20261202-001", 29, 3 },
                    { 4, "cashier02", new DateTime(2026, 12, 2, 16, 52, 0, 0, DateTimeKind.Unspecified), -7, 243000m, "HD20261202-002", 24, 4 },
                    { 5, "cashier03", new DateTime(2026, 12, 3, 13, 5, 0, 0, DateTimeKind.Unspecified), -8, 320000m, "HD20261203-001", 32, 2 },
                    { 6, "cashier03", new DateTime(2026, 12, 3, 10, 18, 0, 0, DateTimeKind.Unspecified), -9, 165000m, "HD20261203-002", 16, 1 },
                    { 7, "cashier04", new DateTime(2026, 12, 4, 17, 31, 0, 0, DateTimeKind.Unspecified), -10, 194000m, "HD20261204-001", 19, 4 },
                    { 8, "cashier04", new DateTime(2026, 12, 4, 14, 44, 0, 0, DateTimeKind.Unspecified), -11, 310000m, "HD20261204-002", 31, 1 },
                    { 9, "cashier05", new DateTime(2026, 12, 5, 11, 57, 0, 0, DateTimeKind.Unspecified), -12, 372000m, "HD20261205-001", 37, 3 },
                    { 10, "cashier05", new DateTime(2026, 12, 5, 8, 10, 0, 0, DateTimeKind.Unspecified), -13, 348000m, "HD20261205-002", 34, 2 },
                    { 11, "cashier06", new DateTime(2026, 12, 6, 15, 23, 0, 0, DateTimeKind.Unspecified), -14, 283000m, "HD20261206-001", 28, 2 },
                    { 12, "cashier06", new DateTime(2026, 12, 6, 12, 36, 0, 0, DateTimeKind.Unspecified), -15, 208000m, "HD20261206-002", 20, 5 },
                    { 13, "cashier07", new DateTime(2026, 12, 7, 9, 49, 0, 0, DateTimeKind.Unspecified), -4, 235000m, "HD20261207-001", 23, 1 },
                    { 14, "cashier07", new DateTime(2026, 12, 7, 16, 2, 0, 0, DateTimeKind.Unspecified), -5, 477000m, "HD20261207-002", 47, 4 },
                    { 15, "cashier01", new DateTime(2026, 12, 8, 13, 15, 0, 0, DateTimeKind.Unspecified), -6, 569000m, "HD20261208-001", 56, 4 }
                });

            migrationBuilder.InsertData(
                table: "OrderDetails",
                columns: new[] { "OrderDetailId", "LineTotal", "OrderId", "ProductId", "Quantity", "UnitPrice" },
                values: new object[,]
                {
                    { 1, 56000m, 1, 2, 2, 28000m },
                    { 2, 32000m, 1, 4, 1, 32000m },
                    { 3, 485000m, 2, 1, 1, 485000m },
                    { 4, 235000m, 3, 3, 1, 235000m },
                    { 5, 64000m, 3, 4, 2, 32000m },
                    { 6, 136000m, 4, 5, 2, 68000m },
                    { 7, 35000m, 4, 6, 1, 35000m },
                    { 8, 72000m, 4, 13, 1, 72000m },
                    { 9, 195000m, 5, 7, 1, 195000m },
                    { 10, 125000m, 5, 10, 1, 125000m },
                    { 11, 165000m, 6, 8, 1, 165000m },
                    { 12, 98000m, 7, 9, 1, 98000m },
                    { 13, 96000m, 7, 4, 3, 32000m },
                    { 14, 310000m, 8, 14, 1, 310000m },
                    { 15, 300000m, 9, 12, 2, 150000m },
                    { 16, 72000m, 9, 13, 1, 72000m },
                    { 17, 320000m, 10, 11, 1, 320000m },
                    { 18, 28000m, 10, 2, 1, 28000m },
                    { 19, 185000m, 11, 15, 1, 185000m },
                    { 20, 98000m, 11, 9, 1, 98000m },
                    { 21, 140000m, 12, 6, 4, 35000m },
                    { 22, 68000m, 12, 5, 1, 68000m },
                    { 23, 235000m, 13, 3, 1, 235000m },
                    { 24, 250000m, 14, 10, 2, 125000m },
                    { 25, 195000m, 14, 7, 1, 195000m },
                    { 26, 32000m, 14, 4, 1, 32000m },
                    { 27, 485000m, 15, 1, 1, 485000m },
                    { 28, 84000m, 15, 2, 3, 28000m }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Categories_CategoryName",
                table: "Categories",
                column: "CategoryName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OrderDetails_OrderId",
                table: "OrderDetails",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderDetails_ProductId",
                table: "OrderDetails",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_CustomerId",
                table: "Orders",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_OrderCode",
                table: "Orders",
                column: "OrderCode",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OrderDetails");

            migrationBuilder.DropTable(
                name: "Orders");

            migrationBuilder.DropIndex(
                name: "IX_Categories_CategoryName",
                table: "Categories");

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: -15);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: -14);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: -13);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: -12);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: -11);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: -10);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: -9);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: -8);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: -7);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: -6);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: -5);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: -4);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: -20);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: -19);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: -18);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: -17);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: -16);
        }
    }
}

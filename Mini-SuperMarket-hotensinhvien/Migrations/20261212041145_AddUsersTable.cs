using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Mini_SuperMarket_hotensinhvien.Migrations
{
    /// <inheritdoc />
    public partial class AddUsersTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Username = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Role = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.UserId);
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "UserId", "FullName", "IsActive", "PasswordHash", "Role", "Username" },
                values: new object[,]
                {
                    { 1, "Nguyễn Quản Trị", true, "$2b$11$Bz8.jgP56ftoIdjVYW6RB.Uc3C5q6.ZV0tOE2VpSjs1M3KAlDI1uG", "Admin", "admin" },
                    { 2, "Trần Cửa Hàng Trưởng", true, "$2b$11$Bz8.jgP56ftoIdjVYW6RB.Uc3C5q6.ZV0tOE2VpSjs1M3KAlDI1uG", "Admin", "manager01" },
                    { 3, "Lê Thu Ngân 1", true, "$2b$11$g1vFYOuHHTLsko5WK2n2tOLlJUfjbPmqSFP6PWmgcgn7KcQpt06.G", "Cashier", "cashier01" },
                    { 4, "Phạm Thu Ngân 2", true, "$2b$11$g1vFYOuHHTLsko5WK2n2tOLlJUfjbPmqSFP6PWmgcgn7KcQpt06.G", "Cashier", "cashier02" },
                    { 5, "Hoàng Thu Ngân 3", true, "$2b$11$g1vFYOuHHTLsko5WK2n2tOLlJUfjbPmqSFP6PWmgcgn7KcQpt06.G", "Cashier", "cashier03" },
                    { 6, "Vũ Thu Ngân 4", true, "$2b$11$g1vFYOuHHTLsko5WK2n2tOLlJUfjbPmqSFP6PWmgcgn7KcQpt06.G", "Cashier", "cashier04" },
                    { 7, "Đỗ Thu Ngân 5", true, "$2b$11$g1vFYOuHHTLsko5WK2n2tOLlJUfjbPmqSFP6PWmgcgn7KcQpt06.G", "Cashier", "cashier05" },
                    { 8, "Ngô Thu Ngân 6", true, "$2b$11$g1vFYOuHHTLsko5WK2n2tOLlJUfjbPmqSFP6PWmgcgn7KcQpt06.G", "Cashier", "cashier06" },
                    { 9, "Bùi Thu Ngân 7", true, "$2b$11$g1vFYOuHHTLsko5WK2n2tOLlJUfjbPmqSFP6PWmgcgn7KcQpt06.G", "Cashier", "cashier07" },
                    { 10, "Đặng Thủ Kho 1", true, "$2b$11$RTEaUp0.ISm.UGuDQ7hP1Oo6T8Q2cRvRtvqy/y5FHCXHbbcJJeizq", "Warehouse", "warehouse01" },
                    { 11, "Trương Thủ Kho 2", true, "$2b$11$RTEaUp0.ISm.UGuDQ7hP1Oo6T8Q2cRvRtvqy/y5FHCXHbbcJJeizq", "Warehouse", "warehouse02" },
                    { 12, "Lý Kiểm Kê", true, "$2b$11$RTEaUp0.ISm.UGuDQ7hP1Oo6T8Q2cRvRtvqy/y5FHCXHbbcJJeizq", "Warehouse", "warehouse03" },
                    { 13, "Mai Thu Ngân 8", true, "$2b$11$g1vFYOuHHTLsko5WK2n2tOLlJUfjbPmqSFP6PWmgcgn7KcQpt06.G", "Cashier", "cashier08" },
                    { 14, "Dương Thu Ngân 9", true, "$2b$11$g1vFYOuHHTLsko5WK2n2tOLlJUfjbPmqSFP6PWmgcgn7KcQpt06.G", "Cashier", "cashier09" },
                    { 15, "Hồ Nhân Viên Nghỉ Việc", false, "$2b$11$YsQKOAPo7PpzGnGCfPfhAuJofX1NHeABv28rzpgPl7evVYKAn0yIK", "Cashier", "staff_lock" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Users_Username",
                table: "Users",
                column: "Username",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}

using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Mini_SuperMarket_hotensinhvien.Migrations
{
    /// <inheritdoc />
    public partial class UpdateUsersData15Taikhoan : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1,
                columns: new[] { "PasswordHash", "Username" },
                values: new object[] { "$2b$11$wJb69wJzxA/YzQV0xIkGWucXJcOhmawPW91gXQY9/5PlYl.qkaVda", "admin01" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 2,
                columns: new[] { "FullName", "PasswordHash", "Username" },
                values: new object[] { "Trần Giám Đốc", "$2b$11$wJb69wJzxA/YzQV0xIkGWucXJcOhmawPW91gXQY9/5PlYl.qkaVda", "admin02" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 3,
                columns: new[] { "FullName", "PasswordHash" },
                values: new object[] { "Lê Thu Ngân", "$2b$11$wJb69wJzxA/YzQV0xIkGWucXJcOhmawPW91gXQY9/5PlYl.qkaVda" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 4,
                columns: new[] { "FullName", "PasswordHash" },
                values: new object[] { "Phạm Bán Hàng", "$2b$11$wJb69wJzxA/YzQV0xIkGWucXJcOhmawPW91gXQY9/5PlYl.qkaVda" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 5,
                columns: new[] { "FullName", "PasswordHash" },
                values: new object[] { "Hoàng Thu Ngân", "$2b$11$wJb69wJzxA/YzQV0xIkGWucXJcOhmawPW91gXQY9/5PlYl.qkaVda" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 6,
                columns: new[] { "FullName", "PasswordHash" },
                values: new object[] { "Vũ Thị Quầy", "$2b$11$wJb69wJzxA/YzQV0xIkGWucXJcOhmawPW91gXQY9/5PlYl.qkaVda" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 7,
                columns: new[] { "FullName", "PasswordHash" },
                values: new object[] { "Đỗ Bán Lẻ", "$2b$11$wJb69wJzxA/YzQV0xIkGWucXJcOhmawPW91gXQY9/5PlYl.qkaVda" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 8,
                columns: new[] { "FullName", "PasswordHash", "Role", "Username" },
                values: new object[] { "Ngô Quản Kho", "$2b$11$wJb69wJzxA/YzQV0xIkGWucXJcOhmawPW91gXQY9/5PlYl.qkaVda", "Warehouse", "ware01" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 9,
                columns: new[] { "FullName", "PasswordHash", "Role", "Username" },
                values: new object[] { "Bùi Kiểm Kê", "$2b$11$wJb69wJzxA/YzQV0xIkGWucXJcOhmawPW91gXQY9/5PlYl.qkaVda", "Warehouse", "ware02" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 10,
                columns: new[] { "FullName", "PasswordHash", "Username" },
                values: new object[] { "Dương Thủ Kho", "$2b$11$wJb69wJzxA/YzQV0xIkGWucXJcOhmawPW91gXQY9/5PlYl.qkaVda", "ware03" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 11,
                columns: new[] { "FullName", "PasswordHash", "Username" },
                values: new object[] { "Lý Nhập Hàng", "$2b$11$wJb69wJzxA/YzQV0xIkGWucXJcOhmawPW91gXQY9/5PlYl.qkaVda", "ware04" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 12,
                columns: new[] { "FullName", "PasswordHash", "Role", "Username" },
                values: new object[] { "Đặng Hỗ Trợ", "$2b$11$wJb69wJzxA/YzQV0xIkGWucXJcOhmawPW91gXQY9/5PlYl.qkaVda", "Admin", "admin_backup" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 13,
                columns: new[] { "FullName", "PasswordHash", "Username" },
                values: new object[] { "Hồ Ca Chiều", "$2b$11$wJb69wJzxA/YzQV0xIkGWucXJcOhmawPW91gXQY9/5PlYl.qkaVda", "cashier06" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 14,
                columns: new[] { "FullName", "PasswordHash", "Role", "Username" },
                values: new object[] { "Trương Vận Chuyển", "$2b$11$wJb69wJzxA/YzQV0xIkGWucXJcOhmawPW91gXQY9/5PlYl.qkaVda", "Warehouse", "ware05" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 15,
                columns: new[] { "FullName", "IsActive", "PasswordHash", "Role", "Username" },
                values: new object[] { "Mai Giám Sát", true, "$2b$11$wJb69wJzxA/YzQV0xIkGWucXJcOhmawPW91gXQY9/5PlYl.qkaVda", "Admin", "supervisor" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1,
                columns: new[] { "PasswordHash", "Username" },
                values: new object[] { "$2b$11$Bz8.jgP56ftoIdjVYW6RB.Uc3C5q6.ZV0tOE2VpSjs1M3KAlDI1uG", "admin" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 2,
                columns: new[] { "FullName", "PasswordHash", "Username" },
                values: new object[] { "Trần Cửa Hàng Trưởng", "$2b$11$Bz8.jgP56ftoIdjVYW6RB.Uc3C5q6.ZV0tOE2VpSjs1M3KAlDI1uG", "manager01" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 3,
                columns: new[] { "FullName", "PasswordHash" },
                values: new object[] { "Lê Thu Ngân 1", "$2b$11$g1vFYOuHHTLsko5WK2n2tOLlJUfjbPmqSFP6PWmgcgn7KcQpt06.G" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 4,
                columns: new[] { "FullName", "PasswordHash" },
                values: new object[] { "Phạm Thu Ngân 2", "$2b$11$g1vFYOuHHTLsko5WK2n2tOLlJUfjbPmqSFP6PWmgcgn7KcQpt06.G" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 5,
                columns: new[] { "FullName", "PasswordHash" },
                values: new object[] { "Hoàng Thu Ngân 3", "$2b$11$g1vFYOuHHTLsko5WK2n2tOLlJUfjbPmqSFP6PWmgcgn7KcQpt06.G" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 6,
                columns: new[] { "FullName", "PasswordHash" },
                values: new object[] { "Vũ Thu Ngân 4", "$2b$11$g1vFYOuHHTLsko5WK2n2tOLlJUfjbPmqSFP6PWmgcgn7KcQpt06.G" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 7,
                columns: new[] { "FullName", "PasswordHash" },
                values: new object[] { "Đỗ Thu Ngân 5", "$2b$11$g1vFYOuHHTLsko5WK2n2tOLlJUfjbPmqSFP6PWmgcgn7KcQpt06.G" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 8,
                columns: new[] { "FullName", "PasswordHash", "Role", "Username" },
                values: new object[] { "Ngô Thu Ngân 6", "$2b$11$g1vFYOuHHTLsko5WK2n2tOLlJUfjbPmqSFP6PWmgcgn7KcQpt06.G", "Cashier", "cashier06" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 9,
                columns: new[] { "FullName", "PasswordHash", "Role", "Username" },
                values: new object[] { "Bùi Thu Ngân 7", "$2b$11$g1vFYOuHHTLsko5WK2n2tOLlJUfjbPmqSFP6PWmgcgn7KcQpt06.G", "Cashier", "cashier07" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 10,
                columns: new[] { "FullName", "PasswordHash", "Username" },
                values: new object[] { "Đặng Thủ Kho 1", "$2b$11$RTEaUp0.ISm.UGuDQ7hP1Oo6T8Q2cRvRtvqy/y5FHCXHbbcJJeizq", "warehouse01" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 11,
                columns: new[] { "FullName", "PasswordHash", "Username" },
                values: new object[] { "Trương Thủ Kho 2", "$2b$11$RTEaUp0.ISm.UGuDQ7hP1Oo6T8Q2cRvRtvqy/y5FHCXHbbcJJeizq", "warehouse02" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 12,
                columns: new[] { "FullName", "PasswordHash", "Role", "Username" },
                values: new object[] { "Lý Kiểm Kê", "$2b$11$RTEaUp0.ISm.UGuDQ7hP1Oo6T8Q2cRvRtvqy/y5FHCXHbbcJJeizq", "Warehouse", "warehouse03" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 13,
                columns: new[] { "FullName", "PasswordHash", "Username" },
                values: new object[] { "Mai Thu Ngân 8", "$2b$11$g1vFYOuHHTLsko5WK2n2tOLlJUfjbPmqSFP6PWmgcgn7KcQpt06.G", "cashier08" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 14,
                columns: new[] { "FullName", "PasswordHash", "Role", "Username" },
                values: new object[] { "Dương Thu Ngân 9", "$2b$11$g1vFYOuHHTLsko5WK2n2tOLlJUfjbPmqSFP6PWmgcgn7KcQpt06.G", "Cashier", "cashier09" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 15,
                columns: new[] { "FullName", "IsActive", "PasswordHash", "Role", "Username" },
                values: new object[] { "Hồ Nhân Viên Nghỉ Việc", false, "$2b$11$YsQKOAPo7PpzGnGCfPfhAuJofX1NHeABv28rzpgPl7evVYKAn0yIK", "Cashier", "staff_lock" });
        }
    }
}

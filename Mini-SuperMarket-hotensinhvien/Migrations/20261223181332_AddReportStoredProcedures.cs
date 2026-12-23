using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Mini_SuperMarket_hotensinhvien.Migrations
{
    /// <inheritdoc />
    public partial class AddReportStoredProcedures : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Buổi 5 - Tiết 3: doanh thu theo thu ngân
            migrationBuilder.Sql(@"
CREATE OR ALTER PROCEDURE sp_GetRevenueByCashier
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        CashierUsername,
        COUNT(OrderId) AS TotalOrders,
        SUM(FinalAmount) AS TotalRevenue,
        SUM(RewardPoints) AS TotalPointsAwarded
    FROM Orders
    GROUP BY CashierUsername
    ORDER BY TotalRevenue DESC;
END");

            // Bài tập 3.1: doanh thu theo khoảng ngày
            migrationBuilder.Sql(@"
CREATE OR ALTER PROCEDURE sp_GetRevenueByDateRange
    @FromDate DATETIME,
    @ToDate DATETIME
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        CashierUsername,
        COUNT(OrderId) AS TotalOrders,
        SUM(FinalAmount) AS TotalRevenue
    FROM Orders
    WHERE CreatedDate >= @FromDate AND CreatedDate <= @ToDate
    GROUP BY CashierUsername;
END");

            // Bài tập 3.2: 5 sản phẩm bán chạy nhất
            migrationBuilder.Sql(@"
CREATE OR ALTER PROCEDURE sp_GetTop5SellingProducts
AS
BEGIN
    SET NOCOUNT ON;
    SELECT TOP 5
        p.ProductId,
        p.Barcode,
        p.ProductName,
        SUM(d.Quantity) AS TotalQuantitySold,
        SUM(d.LineTotal) AS TotalRevenue
    FROM OrderDetails d
    INNER JOIN Products p ON p.ProductId = d.ProductId
    GROUP BY p.ProductId, p.Barcode, p.ProductName
    ORDER BY TotalQuantitySold DESC, TotalRevenue DESC;
END");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS sp_GetRevenueByCashier");
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS sp_GetRevenueByDateRange");
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS sp_GetTop5SellingProducts");
        }
    }
}

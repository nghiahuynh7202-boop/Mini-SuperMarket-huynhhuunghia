// Họ tên sinh viên: Huỳnh Hữu Nghĩa
// Mã sinh viên: 2124110154
// Ngày tạo: 24/12/2026
// Tiết 1 - Bài tập 1: Đếm tổng số mặt hàng bằng ExecuteScalar()
using Microsoft.Data.SqlClient;

namespace ThucHanhAdoNet_Tiet1
{
    internal static class BaiTap1
    {
        public static void Run()
        {
            Console.WriteLine("=== BÀI TẬP 1: ĐẾM TỔNG SỐ LƯỢNG MẶT HÀNG ===");

            // using tự động Close() và Dispose() kết nối
            using (SqlConnection connection = new SqlConnection(CauHinh.ConnectionString))
            {
                try
                {
                    string query = "SELECT COUNT(*) FROM Products";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        connection.Open();
                        Console.WriteLine("-> Đã kết nối thành công tới SQL Server!");

                        // ExecuteScalar() trả về object, cần ép kiểu sang int
                        object result = command.ExecuteScalar();
                        int totalCount = Convert.ToInt32(result);
                        Console.WriteLine($"-> Tổng số mặt hàng hiện có trong kho siêu thị: {totalCount} sản phẩm.");
                    }
                }
                catch (SqlException ex)
                {
                    Console.WriteLine($"[LỖI SQL]: Không thể truy vấn CSDL. Chi tiết: {ex.Message}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[LỖI HỆ THỐNG]: {ex.Message}");
                }
            }
        }
    }
}

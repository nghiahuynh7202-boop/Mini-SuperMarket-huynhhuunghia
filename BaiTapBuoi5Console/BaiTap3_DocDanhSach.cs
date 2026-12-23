// Họ tên sinh viên: Huỳnh Hữu Nghĩa
// Mã sinh viên: 2124110154
// Ngày tạo: 24/12/2026
// Tiết 1 - Bài tập 3: Đọc danh sách sản phẩm bằng SqlDataReader
using Microsoft.Data.SqlClient;

namespace ThucHanhAdoNet_Tiet1
{
    internal static class BaiTap3
    {
        public static void Run()
        {
            Console.WriteLine("=== BÀI TẬP 3: DUYỆT DANH SÁCH BẰNG SQLDATAREADER ===");

            using (SqlConnection connection = new SqlConnection(CauHinh.ConnectionString))
            {
                try
                {
                    string query = @"SELECT ProductId, Barcode, ProductName, Price, StockQuantity
                                     FROM Products
                                     ORDER BY ProductId ASC";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            string line = new string('-', 95);
                            Console.WriteLine(line);
                            Console.WriteLine(string.Format("{0,-6} | {1,-14} | {2,-45} | {3,12} | {4,8}",
                                "MÃ SP", "MÃ VẠCH", "TÊN SẢN PHẨM", "ĐƠN GIÁ", "TỒN KHO"));
                            Console.WriteLine(line);

                            // Read() trả về false khi hết dữ liệu (chỉ đi tới, không lùi được)
                            int stt = 0;
                            while (reader.Read())
                            {
                                stt++;
                                int id = Convert.ToInt32(reader["ProductId"]);
                                string barcode = reader["Barcode"].ToString() ?? "";
                                string name = reader["ProductName"].ToString() ?? "";
                                decimal price = Convert.ToDecimal(reader["Price"]);
                                int stock = Convert.ToInt32(reader["StockQuantity"]);
                                Console.WriteLine(string.Format("{0,-6} | {1,-14} | {2,-45} | {3,10:N0} đ | {4,8}",
                                    id, barcode, name, price, stock));
                            }

                            Console.WriteLine(line);
                            Console.WriteLine($"-> Tổng cộng đã đọc thành công: {stt} mặt hàng từ SQL Server.");
                        }
                    }
                }
                catch (SqlException ex)
                {
                    Console.WriteLine($"[LỖI SQL]: {ex.Message}");
                }
            }
        }
    }
}

// Họ tên sinh viên: Huỳnh Hữu Nghĩa
// Mã sinh viên: 2124110154
// Ngày tạo: 24/12/2026
// Tiết 1 - Bài tập 2: Cập nhật tồn kho bằng ExecuteNonQuery() và SqlParameter
using Microsoft.Data.SqlClient;

namespace ThucHanhAdoNet_Tiet1
{
    internal static class BaiTap2
    {
        public static void Run()
        {
            Console.WriteLine("=== BÀI TẬP 2: CẬP NHẬT TỒN KHO AN TOÀN VỚI SQLPARAMETER ===");

            // Giả lập thông tin do nhân viên nhập từ bàn phím
            int maSanPhamCanSua = 1;
            int soLuongTonKhoMoi = 250;

            using (SqlConnection connection = new SqlConnection(CauHinh.ConnectionString))
            {
                try
                {
                    // Tuyệt đối không cộng chuỗi: giá trị đi qua tham số @Stock và @Id
                    string updateSql = @"UPDATE Products
                                         SET StockQuantity = @Stock
                                         WHERE ProductId = @Id";
                    using (SqlCommand command = new SqlCommand(updateSql, connection))
                    {
                        command.Parameters.AddWithValue("@Stock", soLuongTonKhoMoi);
                        command.Parameters.AddWithValue("@Id", maSanPhamCanSua);
                        connection.Open();

                        int rowsAffected = command.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            Console.WriteLine($"-> THÀNH CÔNG: Đã cập nhật tồn kho cho Sản phẩm ID = {maSanPhamCanSua} thành {soLuongTonKhoMoi} đơn vị.");
                            Console.WriteLine($"-> Số dòng dữ liệu bị ảnh hưởng: {rowsAffected} dòng.");
                        }
                        else
                        {
                            Console.WriteLine($"-> CẢNH BÁO: Không tìm thấy sản phẩm có ID = {maSanPhamCanSua} để cập nhật.");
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

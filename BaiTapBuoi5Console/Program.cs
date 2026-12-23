// Họ tên sinh viên: Huỳnh Hữu Nghĩa
// Mã sinh viên: 2124110154
// Ngày tạo: 24/12/2026
// Menu chạy 4 bài console: dotnet run (chọn số) hoặc dotnet run -- 1
string? choice = args.Length > 0 ? args[0] : null;
if (choice == null)
{
    Console.OutputEncoding = System.Text.Encoding.UTF8;
    Console.WriteLine("1. ExecuteScalar  - Đếm số mặt hàng");
    Console.WriteLine("2. ExecuteNonQuery - Cập nhật tồn kho");
    Console.WriteLine("3. SqlDataReader  - Đọc danh sách sản phẩm");
    Console.WriteLine("4. SqlTransaction - Mô phỏng Rollback");
    Console.Write("Chọn bài (1-4): ");
    choice = Console.ReadLine();
}
Console.OutputEncoding = System.Text.Encoding.UTF8;

switch (choice)
{
    case "1": ThucHanhAdoNet_Tiet1.BaiTap1.Run(); break;
    case "2": ThucHanhAdoNet_Tiet1.BaiTap2.Run(); break;
    case "3": ThucHanhAdoNet_Tiet1.BaiTap3.Run(); break;
    case "4": ThucHanhTransaction_Tiet4.MoPhongRollback.Run(); break;
    default: Console.WriteLine("Không có bài này."); break;
}

if (!Console.IsInputRedirected)
{
    Console.WriteLine("-> Nhấn phím bất kỳ để kết thúc...");
    Console.ReadKey();
}

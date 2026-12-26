// Họ tên sinh viên: Huỳnh Hữu Nghĩa
// Mã sinh viên: 2124110154
// Ngày tạo: 24/12/2026
// Menu điều hướng chạy các bài thực hành ADO.NET (Tiết 1 & Tiết 4)
using System;
using Lab05_Tiet1_AdoNet.Exercises;

Console.OutputEncoding = System.Text.Encoding.UTF8;

// Giống DefaultConnection trong appsettings.json của API.
// Máy khác đổi Server (vd. localhost, .\SQLEXPRESS) hoặc đặt biến môi trường MINIMART_CONNECTION.
string connString =
    Environment.GetEnvironmentVariable("MINIMART_CONNECTION")
    ?? "Server=D20836\\MISASME2026;Database=HuynhHuuNghiaMiniSupermarketDb;Trusted_Connection=True;TrustServerCertificate=True;";

while (true)
{
    Console.WriteLine("\n--- THỰC HÀNH ADO.NET - BUỔI 5 ---");
    Console.WriteLine("1. Bài 1: Đếm sản phẩm (ExecuteScalar)");
    Console.WriteLine("2. Bài 2: Cập nhật tồn kho (ExecuteNonQuery + SqlParameter)");
    Console.WriteLine("3. Bài 3: Đọc danh sách (SqlDataReader)");
    Console.WriteLine("4. Tiết 4: Mô phỏng Rollback (SqlTransaction)");
    Console.WriteLine("0. Thoát");
    Console.Write("Chọn bài: ");

    string? choice = Console.ReadLine()?.Trim();
    switch (choice)
    {
        case "1": Bai1_DemSanPham_Scalar.Run(connString); break;
        case "2": Bai2_CapNhatTonKho_NonQuery.Run(connString); break;
        case "3": Bai3_DocDanhSach_DataReader.Run(connString); break;
        case "4": Tiet4_MoPhongRollback.Run(connString); break;
        case "0": return;
        default: Console.WriteLine("Lựa chọn không hợp lệ."); break;
    }
}

// Họ tên sinh viên: Huỳnh Hữu Nghĩa
// Mã sinh viên: 2124110154
// Ngày tạo: 24/12/2026
// Chuỗi kết nối dùng chung cho các bài console của Buổi 5
internal static class CauHinh
{
    // Giống DefaultConnection trong appsettings.json của API. Máy khác thì đổi Server
    // (vd. localhost, .\\SQLEXPRESS) hoặc đặt biến môi trường MINIMART_CONNECTION
    public static readonly string ConnectionString =
        Environment.GetEnvironmentVariable("MINIMART_CONNECTION")
        ?? "Server=D20836\\MISASME2026;Database=HuynhHuuNghiaMiniSupermarketDb;Trusted_Connection=True;TrustServerCertificate=True;";
}

using System;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public partial class FormLogin : Form
    {
        public FormLogin()
        {
            InitializeComponent();
        }

        // Sự kiện khi người dùng bấm nút Đăng nhập
        private async void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUser.Text.Trim();
            string password = txtPass.Text.Trim();

            // Kiểm tra ràng buộc cơ bản phía Client
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ tài khoản và mật khẩu!", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Gọi API đăng nhập (lưu Token và Role vào SessionManager bên trong hàm này)
                bool success = await ApiClientService.LoginAsync(username, password);

                if (success)
                {
                    // [SỬA] Mở FormMainShell (khung Sidebar) thay vì mở thẳng FormCategoryManagement
                    this.Hide();
                    FormMainShell shell = new FormMainShell();
                    shell.ShowDialog();
                    this.Close(); // Đóng hẳn ứng dụng khi Shell đóng (đăng xuất thoát luôn hoặc được Shell tự mở lại FormLogin)
                }
                else
                {
                    MessageBox.Show("Sai tài khoản hoặc mật khẩu!", "Đăng nhập thất bại",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối đến Server: " + ex.Message, "Lỗi hệ thống",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
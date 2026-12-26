using System;
using System.Drawing;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public partial class FormLogin : Form
    {
        private readonly TextBox txtUser = new() { PlaceholderText = "Nhập tài khoản" };
        private readonly TextBox txtPass = new() { PlaceholderText = "Nhập mật khẩu", UseSystemPasswordChar = true };
        private readonly RoundedButton btnLogin = new() { Text = "ĐĂNG NHẬP" };
        private readonly RoundedButton btnShowPass = new() { Text = "Hiện", Kind = ButtonKind.Soft };
        private readonly Label lblMessage = new() { TextAlign = ContentAlignment.MiddleCenter };

        public FormLogin()
        {
            InitializeComponent();
            BuildUI();
            UiTheme.ScaleForDpi(this);
        }

        private void BuildUI()
        {
            BackColor = UiTheme.Page;
            Font = UiTheme.Font(9F);

            // ---- Cột trái: tên siêu thị và ảnh (x: 0 -> 320) ----
            var brand = new Panel { Bounds = new Rectangle(0, 0, 320, 460), BackColor = Color.White };
            brand.Controls.Add(new Label
            {
                Text = "MiniMart POS",
                Font = UiTheme.Font(20F, FontStyle.Bold),
                ForeColor = UiTheme.PrimaryDark,
                TextAlign = ContentAlignment.MiddleCenter,
                Bounds = new Rectangle(0, 30, 320, 44)
            });
            brand.Controls.Add(new Label
            {
                Text = "Quản lý bán lẻ và tồn kho siêu thị mini",
                Font = UiTheme.Font(9.5F),
                ForeColor = UiTheme.Muted,
                TextAlign = ContentAlignment.MiddleCenter,
                Bounds = new Rectangle(0, 76, 320, 24)
            });
            brand.Controls.Add(new PictureBox
            {
                Bounds = new Rectangle(0, 120, 320, 340),
                SizeMode = PictureBoxSizeMode.Zoom,
                Image = LoadEmbeddedImage("login1234.jpg")
            });

            // ---- Cột phải: ô đăng nhập (x: 376 -> 724, form rộng 780) ----
            var title = new Label
            {
                Text = "Đăng nhập",
                Font = UiTheme.Font(17F, FontStyle.Bold),
                ForeColor = UiTheme.Ink,
                Bounds = new Rectangle(376, 62, 348, 40)
            };

            var lblUser = new Label
            {
                Text = "Tài khoản",
                Font = UiTheme.Font(9.5F, FontStyle.Bold),
                Bounds = new Rectangle(376, 122, 348, 20)
            };
            var userBox = UiTheme.Box(txtUser, 11F);
            userBox.Bounds = new Rectangle(376, 144, 348, 42);

            var lblPass = new Label
            {
                Text = "Mật khẩu",
                Font = UiTheme.Font(9.5F, FontStyle.Bold),
                Bounds = new Rectangle(376, 200, 348, 20)
            };
            var passBox = UiTheme.Box(txtPass, 11F);
            passBox.Bounds = new Rectangle(376, 222, 280, 42);

            btnShowPass.Bounds = new Rectangle(662, 222, 62, 42);
            btnShowPass.Click += (s, e) =>
            {
                txtPass.UseSystemPasswordChar = !txtPass.UseSystemPasswordChar;
                btnShowPass.Text = txtPass.UseSystemPasswordChar ? "Hiện" : "Ẩn";
            };

            lblMessage.ForeColor = UiTheme.Danger;
            lblMessage.Font = UiTheme.Font(9.5F, FontStyle.Bold);
            lblMessage.Bounds = new Rectangle(376, 274, 348, 44);

            btnLogin.Bounds = new Rectangle(376, 324, 348, 46);
            btnLogin.Click += btnLogin_Click;
            AcceptButton = btnLogin;

            var hint = new Label
            {
                Text = "Nhấn Enter để đăng nhập",
                ForeColor = UiTheme.Muted,
                TextAlign = ContentAlignment.MiddleCenter,
                Bounds = new Rectangle(376, 378, 348, 22)
            };

            Controls.AddRange(new Control[]
            {
                brand, title, lblUser, userBox, lblPass, passBox, btnShowPass, lblMessage, btnLogin, hint
            });

            txtUser.TabIndex = 0;
            ActiveControl = userBox;
            Shown += (s, e) => txtUser.Focus();
        }

        // Ảnh được nhúng vào file exe (xem EmbeddedResource trong .csproj)
        private static Image? LoadEmbeddedImage(string name)
        {
            using var stream = typeof(FormLogin).Assembly.GetManifestResourceStream(name);
            if (stream == null) return null;
            using var image = Image.FromStream(stream);
            return new Bitmap(image);
        }

        // Sự kiện khi người dùng bấm nút Đăng nhập
        private async void btnLogin_Click(object? sender, EventArgs e)
        {
            string username = txtUser.Text.Trim();
            string password = txtPass.Text.Trim();

            // Kiểm tra ràng buộc cơ bản phía Client
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                lblMessage.Text = string.IsNullOrEmpty(username) ? "Bạn chưa nhập tài khoản." : "Bạn chưa nhập mật khẩu.";
                (string.IsNullOrEmpty(username) ? txtUser : txtPass).Focus();
                return;
            }

            lblMessage.Text = string.Empty;
            btnLogin.Enabled = false;
            btnLogin.Text = "Đang đăng nhập...";
            bool success = false;

            try
            {
                // Gọi API đăng nhập (lưu Token, Role, Username vào SessionManager bên trong hàm này)
                success = await ApiClientService.LoginAsync(username, password);

                if (!success)
                {
                    lblMessage.Text = "Sai tài khoản hoặc mật khẩu. Kiểm tra rồi thử lại.";
                    txtPass.SelectAll();
                    txtPass.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối đến Server: " + ex.Message, "Lỗi hệ thống",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnLogin.Enabled = true;
                btnLogin.Text = "ĐĂNG NHẬP";
            }

            if (success)
            {
                // Mở FormMainShell (khung Sidebar), đóng form đăng nhập khi Shell đóng
                this.Hide();
                FormMainShell shell = new FormMainShell();
                shell.ShowDialog();
                this.Close();
            }
        }
    }
}
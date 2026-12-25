using System;
using System.Collections.Generic;
using System.Drawing;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public partial class FormUserManagement : Form
    {
        private DataGridView dgvUsers = null!;
        private TextBox txtUsername = null!, txtFullName = null!, txtPassword = null!;
        private ComboBox cboRole = null!;
        private RoundedButton btnAddUser = null!, btnResetPassword = null!, btnToggleLock = null!;

        public FormUserManagement()
        {
            InitializeComponent();
            BuildUI();
            UiTheme.ScaleForDpi(this);

            cboRole.Items.AddRange(new object[] { "Admin", "Cashier", "Warehouse" });
            cboRole.SelectedIndex = 1;

            this.Load += FormUserManagement_Load;
        }

        // =====================================================
        // 1. DỰNG GIAO DIỆN BẰNG CODE
        // =====================================================
        private void BuildUI()
        {
            txtUsername = new TextBox();
            txtFullName = new TextBox();
            txtPassword = new TextBox { UseSystemPasswordChar = true };
            cboRole = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };

            btnAddUser = new RoundedButton { Text = "Thêm tài khoản" };
            btnResetPassword = new RoundedButton { Text = "Đặt lại mật khẩu (123456)", Kind = ButtonKind.Soft };
            btnToggleLock = new RoundedButton { Text = "Khóa / Mở khóa", Kind = ButtonKind.Danger };
            btnAddUser.Click += btnAddUser_Click;
            btnResetPassword.Click += btnResetPassword_Click;
            btnToggleLock.Click += btnToggleLock_Click;

            dgvUsers = new DataGridView
            {
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            UiTheme.BuildCrud(this, Array.Empty<Control>(), dgvUsers,
                new (string, Control)[]
                {
                    ("Tên đăng nhập", txtUsername), ("Họ và tên", txtFullName),
                    ("Mật khẩu", txtPassword), ("Vai trò", cboRole)
                },
                new[] { btnAddUser, btnResetPassword, btnToggleLock });
        }

        // =====================================================
        // 2. NẠP DANH SÁCH
        // =====================================================
        private async void FormUserManagement_Load(object? sender, EventArgs e)
        {
            await LoadUsersAsync();
        }

        private async Task LoadUsersAsync()
        {
            try
            {
                var users = await ApiClientService.Client.GetFromJsonAsync<List<UserDto>>("users");
                dgvUsers.DataSource = users;
                SetColumnHeaders();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lấy danh sách tài khoản: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetColumnHeaders()
        {
            if (dgvUsers.Columns.Count == 0) return;
            SetHeader("UserId", "Mã");
            SetHeader("Username", "Tên đăng nhập");
            SetHeader("FullName", "Họ và tên");
            SetHeader("Role", "Vai trò");
            SetHeader("IsActive", "Đang hoạt động");
        }

        private void SetHeader(string column, string header)
        {
            if (dgvUsers.Columns.Contains(column))
                dgvUsers.Columns[column]!.HeaderText = header;
        }

        private UserDto? SelectedUser => dgvUsers.CurrentRow?.DataBoundItem as UserDto;

        // =====================================================
        // 3. THÊM TÀI KHOẢN (theo đề)
        // =====================================================
        private async void btnAddUser_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Tên đăng nhập và mật khẩu không được trống!", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var newUser = new
            {
                Username = txtUsername.Text.Trim(),
                Password = txtPassword.Text.Trim(),
                FullName = txtFullName.Text.Trim(),
                Role = cboRole.SelectedItem?.ToString() ?? "Cashier"
            };

            try
            {
                var res = await ApiClientService.Client.PostAsJsonAsync("users", newUser);
                if (res.IsSuccessStatusCode)
                {
                    MessageBox.Show("Tạo tài khoản mới thành công!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadUsersAsync();
                    txtUsername.Clear();
                    txtPassword.Clear();
                    txtFullName.Clear();
                }
                else
                {
                    MessageBox.Show("Tên đăng nhập đã tồn tại!", "Thất bại",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối Server: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // =====================================================
        // 4. ĐẶT LẠI MẬT KHẨU & KHÓA / MỞ KHÓA
        //    (giả định API: PUT users/{id}/reset-password và PUT users/{id}/toggle-lock)
        // =====================================================
        private async void btnResetPassword_Click(object? sender, EventArgs e)
        {
            var user = SelectedUser;
            if (user == null)
            {
                MessageBox.Show("Vui lòng chọn một tài khoản trong danh sách!", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show($"Đặt lại mật khẩu của '{user.Username}' về 123456?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            try
            {
                var res = await ApiClientService.Client
                    .PutAsJsonAsync($"users/{user.UserId}/reset-password", new { NewPassword = "123456" });

                MessageBox.Show(
                    res.IsSuccessStatusCode ? "Đã đặt lại mật khẩu về 123456." : "Thất bại! Kiểm tra API reset-password.",
                    "Thông báo", MessageBoxButtons.OK,
                    res.IsSuccessStatusCode ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối Server: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnToggleLock_Click(object? sender, EventArgs e)
        {
            var user = SelectedUser;
            if (user == null)
            {
                MessageBox.Show("Vui lòng chọn một tài khoản trong danh sách!", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Không cho tự khóa chính mình
            if (string.Equals(user.Username, SessionManager.CurrentUsername, StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Bạn không thể khóa tài khoản đang đăng nhập!", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string action = user.IsActive ? "Khóa" : "Mở khóa";
            if (MessageBox.Show($"{action} tài khoản '{user.Username}'?", "Xác nhận", MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;

            try
            {
                var res = await ApiClientService.Client.PutAsync($"users/{user.UserId}/toggle-lock", null);
                if (res.IsSuccessStatusCode)
                    await LoadUsersAsync();
                else
                    MessageBox.Show("Thất bại! Kiểm tra API toggle-lock.", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối Server: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
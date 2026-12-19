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
        private Button btnAddUser = null!, btnResetPassword = null!, btnToggleLock = null!;

        public FormUserManagement()
        {
            InitializeComponent();
            BuildUI();

            cboRole.Items.AddRange(new object[] { "Admin", "Cashier", "Warehouse" });
            cboRole.SelectedIndex = 1;

            this.Load += FormUserManagement_Load;
        }

        // =====================================================
        // 1. DỰNG GIAO DIỆN BẰNG CODE
        // =====================================================
        private void BuildUI()
        {
            this.BackColor = Color.FromArgb(244, 245, 247);

            // Khu vực nhập liệu bên phải
            var right = new TableLayoutPanel
            {
                Dock = DockStyle.Right,
                Width = 320,
                ColumnCount = 1,
                Padding = new Padding(10)
            };

            txtUsername = new TextBox();
            txtFullName = new TextBox();
            txtPassword = new TextBox { UseSystemPasswordChar = true };
            cboRole = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };

            AddField(right, "Tên đăng nhập:", txtUsername);
            AddField(right, "Họ và tên:", txtFullName);
            AddField(right, "Mật khẩu:", txtPassword);
            AddField(right, "Vai trò:", cboRole);

            btnAddUser = MakeButton("Thêm tài khoản", Color.FromArgb(22, 120, 60));
            btnResetPassword = MakeButton("Đặt lại mật khẩu (123456)", Color.FromArgb(41, 100, 180));
            btnToggleLock = MakeButton("Khóa / Mở khóa", Color.FromArgb(192, 57, 43));

            btnAddUser.Click += btnAddUser_Click;
            btnResetPassword.Click += btnResetPassword_Click;
            btnToggleLock.Click += btnToggleLock_Click;

            foreach (var b in new[] { btnAddUser, btnResetPassword, btnToggleLock })
            {
                b.Dock = DockStyle.Fill;
                b.Margin = new Padding(0, 4, 0, 4);
                right.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                right.Controls.Add(b);
            }

            // Lưới danh sách nhân viên
            dgvUsers = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                BackgroundColor = Color.White,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            // Control Fill thêm TRƯỚC, control Right thêm SAU
            this.Controls.Add(dgvUsers);
            this.Controls.Add(right);
        }

        private static Button MakeButton(string text, Color color)
        {
            var b = new Button
            {
                Text = text,
                Height = 38,
                BackColor = color,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            b.FlatAppearance.BorderSize = 0;
            return b;
        }

        private static void AddField(TableLayoutPanel panel, string label, Control input)
        {
            panel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            panel.Controls.Add(new Label { Text = label, AutoSize = true, Margin = new Padding(0, 6, 0, 0) });
            input.Dock = DockStyle.Fill;
            panel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            panel.Controls.Add(input);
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
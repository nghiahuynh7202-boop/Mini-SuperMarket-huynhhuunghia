using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

namespace MiniSupermarket.WinForms
{
    public partial class FormCustomerManagement : Form
    {
        // Địa chỉ gốc của Web API (port phải khớp với Swagger: https://localhost:7066)
        private const string ApiBaseUrl = "https://localhost:7066/api/";

        public FormCustomerManagement()
        {
            InitializeComponent();
            AddNavigationButton();
        }

        // Tạo nút chuyển sang trang Quản lý Nhóm hàng (đặt ngay dưới nút Xóa, góc dưới bên phải)
        private void AddNavigationButton()
        {
            var btnCategories = new Button
            {
                Name = "btnCategories",
                Text = "← Quản lý Nhóm hàng",
                Size = new Size(200, 32),
                UseVisualStyleBackColor = true
            };
            btnCategories.Location = new Point(btnDelete.Right - btnCategories.Width, btnDelete.Bottom + 15);
            btnCategories.Click += btnCategories_Click;

            // Đặt cùng khung chứa với các nút Thêm mới / Cập nhật / Xóa
            btnDelete.Parent!.Controls.Add(btnCategories);
            btnCategories.BringToFront();
        }

        // Chuyển sang trang Quản lý Nhóm hàng
        private void btnCategories_Click(object? sender, EventArgs e)
        {
            // Nếu form này được mở từ form Nhóm hàng thì chỉ cần đóng lại để quay về
            if (this.Owner is FormCategoryManagement)
            {
                this.Close();
                return;
            }

            // Nếu form này được mở trực tiếp thì mở form Nhóm hàng
            this.Hide();
            using (var categoryForm = new FormCategoryManagement())
            {
                categoryForm.ShowDialog(this);
            }
            this.Show();
        }

        // Tạo HttpClient có gắn sẵn Bearer Token lấy từ SessionManager
        private HttpClient GetAuthenticatedClient()
        {
            var client = new HttpClient
            {
                BaseAddress = new Uri(ApiBaseUrl)
            };

            // Đính kèm Token vào Header theo chuẩn Bearer Authentication
            if (!string.IsNullOrEmpty(SessionManager.JwtToken))
            {
                client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", SessionManager.JwtToken);
            }
            return client;
        }

        // Tự động tải danh sách khách hàng khi mở Form + phân quyền giao diện
        private async void FormCustomerManagement_Load(object sender, EventArgs e)
        {
            // Phân quyền giao diện: Chỉ Admin mới được phép thao tác nút Xóa khách hàng
            if (SessionManager.CurrentRole != "Admin")
            {
                btnDelete.Enabled = false;
                btnDelete.Text = "Xóa (Admin)";
            }

            // Hiển thị vai trò đang đăng nhập trên tiêu đề Form
            this.Text = $"Quản lý Khách hàng - Quyền hiện tại: {SessionManager.CurrentRole}";

            await LoadCustomersAsync();
        }

        // Gọi API GET lấy danh sách khách hàng đổ lên DataGridView
        private async Task LoadCustomersAsync()
        {
            try
            {
                using var client = GetAuthenticatedClient();
                var customers = await client.GetFromJsonAsync<List<CustomerDto>>("customers");
                dgvCustomers.DataSource = customers;
                SetColumnHeaders();
            }
            catch (Exception ex)
            {
                ShowServerError(ex);
            }
        }

        // Thông báo lỗi gọn gàng (phân biệt lỗi quyền và lỗi kết nối)
        private void ShowServerError(Exception ex)
        {
            if (ex is HttpRequestException httpEx && httpEx.StatusCode == HttpStatusCode.Unauthorized)
            {
                MessageBox.Show("Phiên đăng nhập hết hạn hoặc chưa đăng nhập!", "Lỗi xác thực",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (ex is HttpRequestException httpEx2 && httpEx2.StatusCode == HttpStatusCode.Forbidden)
            {
                MessageBox.Show("Bạn không có quyền thực hiện thao tác này!", "Lỗi phân quyền",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show(
                "Không kết nối được Server. Hãy kiểm tra API đã chạy và port đúng chưa.\n\nChi tiết: " + ex.Message,
                "Lỗi kết nối", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        // Đọc phản hồi lỗi từ API: 401, 403, 400 (liệt kê lỗi Data Annotations), 409...
        private static async Task<string> GetErrorMessageAsync(HttpResponseMessage response, string defaultMessage)
        {
            switch (response.StatusCode)
            {
                case HttpStatusCode.Unauthorized:
                    return "Phiên đăng nhập hết hạn hoặc chưa đăng nhập!";
                case HttpStatusCode.Forbidden:
                    return "Bạn không có quyền thực hiện thao tác này!";
                case HttpStatusCode.BadRequest:
                case HttpStatusCode.Conflict:
                    try
                    {
                        string json = await response.Content.ReadAsStringAsync();
                        using var doc = JsonDocument.Parse(json);

                        // Lỗi Data Annotations: { "errors": { "PhoneNumber": ["..."] } }
                        if (doc.RootElement.TryGetProperty("errors", out var errors))
                        {
                            var sb = new StringBuilder();
                            foreach (var field in errors.EnumerateObject())
                            {
                                foreach (var msg in field.Value.EnumerateArray())
                                {
                                    sb.AppendLine("- " + msg.GetString());
                                }
                            }
                            if (sb.Length > 0) return sb.ToString();
                        }

                        // Lỗi nghiệp vụ: { "message": "..." }
                        if (doc.RootElement.TryGetProperty("message", out var message))
                        {
                            return message.GetString() ?? defaultMessage;
                        }
                    }
                    catch
                    {
                        // Không đọc được nội dung lỗi thì dùng thông báo mặc định
                    }
                    return defaultMessage;
                default:
                    return defaultMessage;
            }
        }

        // Đặt tiêu đề cột tiếng Việt (chỉ đổi HeaderText, không đổi Name)
        private void SetColumnHeaders()
        {
            if (dgvCustomers.Columns.Count == 0) return;
            dgvCustomers.Columns["CustomerId"].HeaderText = "Mã KH";
            dgvCustomers.Columns["CustomerName"].HeaderText = "Tên KH";
            dgvCustomers.Columns["PhoneNumber"].HeaderText = "Số ĐT";
            dgvCustomers.Columns["Address"].HeaderText = "Địa chỉ";
            dgvCustomers.Columns["RewardPoints"].HeaderText = "Điểm";
            dgvCustomers.Columns["MembershipRank"].HeaderText = "Hạng thẻ";
        }

        // Nút Tải lại danh sách
        private async void btnLoad_Click(object sender, EventArgs e)
        {
            await LoadCustomersAsync();
        }

        // Click một dòng: hiển thị dữ liệu lên các ô nhập
        private void dgvCustomers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvCustomers.Rows[e.RowIndex];
                txtCustomerId.Text = row.Cells["CustomerId"].Value?.ToString() ?? string.Empty;
                txtCustomerName.Text = row.Cells["CustomerName"].Value?.ToString() ?? string.Empty;
                txtPhoneNumber.Text = row.Cells["PhoneNumber"].Value?.ToString() ?? string.Empty;
                txtAddress.Text = row.Cells["Address"].Value?.ToString() ?? string.Empty;
                txtRewardPoints.Text = row.Cells["RewardPoints"].Value?.ToString() ?? "0";
                cboMembershipRank.Text = row.Cells["MembershipRank"].Value?.ToString() ?? "Chuẩn";
            }
        }

        // Nút THÊM MỚI (CREATE)
        private async void btnAdd_Click(object sender, EventArgs e)
        {
            int.TryParse(txtRewardPoints.Text, out int points);

            var newCustomer = new
            {
                CustomerName = txtCustomerName.Text.Trim(),
                PhoneNumber = txtPhoneNumber.Text.Trim(),
                Address = txtAddress.Text.Trim(),
                RewardPoints = points,
                MembershipRank = string.IsNullOrWhiteSpace(cboMembershipRank.Text) ? "Chuẩn" : cboMembershipRank.Text
            };

            try
            {
                using var client = GetAuthenticatedClient();
                var response = await client.PostAsJsonAsync("customers", newCustomer);
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Thêm khách hàng mới thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadCustomersAsync();
                    ClearInputs();
                }
                else
                {
                    string msg = await GetErrorMessageAsync(response, "Thêm mới thất bại!");
                    MessageBox.Show(msg, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                ShowServerError(ex);
            }
        }

        // Nút CẬP NHẬT (UPDATE)
        private async void btnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtCustomerId.Text))
            {
                MessageBox.Show("Vui lòng chọn khách hàng cần sửa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = int.Parse(txtCustomerId.Text);
            int.TryParse(txtRewardPoints.Text, out int points);

            var updateCustomer = new
            {
                CustomerId = id,
                CustomerName = txtCustomerName.Text.Trim(),
                PhoneNumber = txtPhoneNumber.Text.Trim(),
                Address = txtAddress.Text.Trim(),
                RewardPoints = points,
                MembershipRank = string.IsNullOrWhiteSpace(cboMembershipRank.Text) ? "Chuẩn" : cboMembershipRank.Text
            };

            try
            {
                using var client = GetAuthenticatedClient();
                var response = await client.PutAsJsonAsync($"customers/{id}", updateCustomer);
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Cập nhật khách hàng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadCustomersAsync();
                    ClearInputs();
                }
                else
                {
                    string msg = await GetErrorMessageAsync(response, "Cập nhật thất bại!");
                    MessageBox.Show(msg, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                ShowServerError(ex);
            }
        }

        // Nút XÓA (DELETE)
        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtCustomerId.Text))
            {
                MessageBox.Show("Vui lòng chọn khách hàng cần xóa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = int.Parse(txtCustomerId.Text);
            var confirm = MessageBox.Show($"Bạn có chắc muốn xóa khách hàng ID = {id}?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            try
            {
                using var client = GetAuthenticatedClient();
                var response = await client.DeleteAsync($"customers/{id}");
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Xóa khách hàng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadCustomersAsync();
                    ClearInputs();
                }
                else
                {
                    string msg = await GetErrorMessageAsync(response, "Xóa thất bại!");
                    MessageBox.Show(msg, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                ShowServerError(ex);
            }
        }

        // Nút TÌM KIẾM (theo Tên hoặc Số điện thoại)
        private async void btnSearch_Click(object sender, EventArgs e)
        {
            string keyword = txtKeyword.Text.Trim();
            if (string.IsNullOrEmpty(keyword))
            {
                await LoadCustomersAsync();
                return;
            }

            try
            {
                using var client = GetAuthenticatedClient();
                var result = await client.GetFromJsonAsync<List<CustomerDto>>($"customers/search?keyword={Uri.EscapeDataString(keyword)}");
                dgvCustomers.DataSource = result;
                SetColumnHeaders();
            }
            catch (Exception ex)
            {
                ShowServerError(ex);
            }
        }

        // Xóa trắng các ô nhập liệu
        private void ClearInputs()
        {
            txtCustomerId.Text = "";
            txtCustomerName.Text = "";
            txtPhoneNumber.Text = "";
            txtAddress.Text = "";
            txtRewardPoints.Text = "0";
            cboMembershipRank.SelectedIndex = 0;
        }
    }

    // DTO hứng dữ liệu JSON từ Server
    public class CustomerDto
    {
        public int CustomerId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string? Address { get; set; }
        public int RewardPoints { get; set; }
        public string MembershipRank { get; set; } = "Chuẩn";
    }
}
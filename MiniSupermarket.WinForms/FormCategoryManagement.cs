using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace MiniSupermarket.WinForms
{
    public partial class FormCategoryManagement : Form
    {
        // Địa chỉ gốc của Web API (port phải khớp với Swagger: https://localhost:7066)
        private const string ApiBaseUrl = "https://localhost:7066/api/";

        public FormCategoryManagement()
        {
            InitializeComponent();
            //AddNavigationButton();
        }

        // Tạo nút chuyển sang trang Quản lý Khách hàng (đặt ngay dưới nút Xóa, góc dưới bên phải)
        private void AddNavigationButton()
        {
            var btnCustomers = new Button
            {
                Name = "btnCustomers",
                Text = "Quản lý Khách hàng →",
                Size = new Size(200, 32),
                UseVisualStyleBackColor = true
            };
            btnCustomers.Location = new Point(btnDelete.Right - btnCustomers.Width, btnDelete.Bottom + 15);
            btnCustomers.Click += btnCustomers_Click;

            // Đặt cùng khung chứa với các nút Thêm mới / Cập nhật / Xóa
            btnDelete.Parent!.Controls.Add(btnCustomers);
            btnCustomers.BringToFront();
        }

        // Chuyển sang trang Quản lý Khách hàng
        private void btnCustomers_Click(object? sender, EventArgs e)
        {
            this.Hide(); // Ẩn form Nhóm hàng
            using (var customerForm = new FormCustomerManagement())
            {
                customerForm.ShowDialog(this); // Mở form Khách hàng, chờ đến khi đóng
            }
            this.Show(); // Quay lại form Nhóm hàng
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

        // Thông báo lỗi theo mã trạng thái HTTP
        private static string GetErrorMessage(HttpStatusCode status, string defaultMessage)
        {
            return status switch
            {
                HttpStatusCode.Unauthorized => "Phiên đăng nhập hết hạn hoặc chưa đăng nhập!",
                HttpStatusCode.Forbidden => "Bạn không có quyền thực hiện thao tác này!",
                _ => defaultMessage
            };
        }

        // Form vừa bật lên: phân quyền giao diện và tải dữ liệu từ API lên bảng
        private async void FormCategoryManagement_Load(object sender, EventArgs e)
        {
            // Chỉ Admin mới được thao tác nút Xóa
            if (SessionManager.CurrentRole != "Admin")
            {
                btnDelete.Enabled = false;
                btnDelete.Text = "Xóa (Admin)";
            }

            this.Text = $"Quản lý Nhóm hàng - Quyền hiện tại: {SessionManager.CurrentRole}";
            await LoadDataAsync();
        }

        // Hàm dùng chung: GET danh sách và đổ lên DataGridView
        private async Task LoadDataAsync()
        {
            try
            {
                using var client = GetAuthenticatedClient(); // Client đã gắn Bearer Token
                var categories = await client.GetFromJsonAsync<List<CategoryDto>>("categories");
                dgvCategories.DataSource = categories;
                SetColumnHeaders();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi quyền truy cập hoặc mất kết nối: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Đặt tiêu đề cột tiếng Việt (chỉ đổi HeaderText, không đổi Name)
        private void SetColumnHeaders()
        {
            if (dgvCategories.Columns.Count == 0) return;
            dgvCategories.Columns["CategoryId"].HeaderText = "Mã ID";
            dgvCategories.Columns["CategoryName"].HeaderText = "Tên Nhóm hàng";
            dgvCategories.Columns["Description"].HeaderText = "Mô Tả";
        }

        // Nút Tải lại
        private async void btnLoad_Click(object sender, EventArgs e)
        {
            await LoadDataAsync();
        }

        // Click một dòng: đưa dữ liệu lên các ô nhập
        private void dgvCategories_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvCategories.Rows[e.RowIndex];
                txtId.Text = row.Cells["CategoryId"].Value?.ToString() ?? string.Empty;
                txtCategoryName.Text = row.Cells["CategoryName"].Value?.ToString() ?? string.Empty;
                txtDescription.Text = row.Cells["Description"].Value?.ToString() ?? string.Empty;
            }
        }

        // THÊM MỚI (CREATE)
        private async void btnAdd_Click(object sender, EventArgs e)
        {
            var newCat = new
            {
                CategoryName = txtCategoryName.Text.Trim(),
                Description = txtDescription.Text.Trim()
            };

            try
            {
                using var client = GetAuthenticatedClient();
                var response = await client.PostAsJsonAsync("categories", newCat);
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Thêm mới thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadDataAsync();
                    ClearInputs();
                }
                else
                {
                    MessageBox.Show(GetErrorMessage(response.StatusCode, "Thêm mới thất bại!"), "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối Server: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // CẬP NHẬT (UPDATE)
        private async void btnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtId.Text))
            {
                MessageBox.Show("Vui lòng chọn nhóm hàng cần sửa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = int.Parse(txtId.Text);
            var updateCat = new
            {
                CategoryId = id,
                CategoryName = txtCategoryName.Text.Trim(),
                Description = txtDescription.Text.Trim()
            };

            try
            {
                using var client = GetAuthenticatedClient();
                var response = await client.PutAsJsonAsync($"categories/{id}", updateCat);
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Cập nhật thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadDataAsync();
                    ClearInputs();
                }
                else
                {
                    MessageBox.Show(GetErrorMessage(response.StatusCode, "Cập nhật thất bại!"), "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối Server: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // XÓA (DELETE)
        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtId.Text))
            {
                MessageBox.Show("Vui lòng chọn nhóm hàng cần xóa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = int.Parse(txtId.Text);
            var confirm = MessageBox.Show($"Bạn có chắc muốn xóa nhóm hàng ID = {id}?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes)
            {
                try
                {
                    using var client = GetAuthenticatedClient();
                    var response = await client.DeleteAsync($"categories/{id}");
                    if (response.IsSuccessStatusCode)
                    {
                        MessageBox.Show("Xóa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        await LoadDataAsync();
                        ClearInputs();
                    }
                    else
                    {
                        MessageBox.Show(GetErrorMessage(response.StatusCode, "Xóa thất bại!"), "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi kết nối Server: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // TÌM KIẾM (SEARCH)
        private async void btnSearch_Click(object sender, EventArgs e)
        {
            string keyword = txtKeyword.Text.Trim();
            if (string.IsNullOrEmpty(keyword))
            {
                await LoadDataAsync();
                return;
            }

            try
            {
                using var client = GetAuthenticatedClient();
                var result = await client.GetFromJsonAsync<List<CategoryDto>>($"categories/search?keyword={Uri.EscapeDataString(keyword)}");
                dgvCategories.DataSource = result;
                SetColumnHeaders();
            }
            catch (Exception)
            {
                MessageBox.Show("Không tìm thấy kết quả phù hợp!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // Xóa trắng các ô nhập
        private void ClearInputs()
        {
            txtId.Text = "";
            txtCategoryName.Text = "";
            txtDescription.Text = "";
        }
    }

    // DTO hứng dữ liệu JSON từ Server
    public class CategoryDto
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public string? Description { get; set; }
    }
}
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public partial class FormProductManagement : Form
    {
        private List<ProductDto> _allProducts = new();
        private Dictionary<int, string> _categoryNames = new();

        // ===== Thanh trên =====
        private TextBox txtSearchBarcode = null!;
        private ComboBox cboFilterCategory = null!;
        private RoundedButton btnSearch = null!;

        // ===== Lưới trung tâm =====
        private DataGridView dgvProducts = null!;

        // ===== Khu vực chi tiết bên phải =====
        private TextBox txtId = null!, txtBarcode = null!, txtProductName = null!;
        private NumericUpDown nudPrice = null!, nudStock = null!;
        private ComboBox cboCategory = null!;
        private RoundedButton btnLoad = null!, btnAdd = null!, btnUpdate = null!, btnDelete = null!;

        public FormProductManagement()
        {
            InitializeComponent();
            BuildUI();
            UiTheme.ScaleForDpi(this);
            this.Load += FormProductManagement_Load;
        }

        // =====================================================
        // 1. DỰNG GIAO DIỆN BẰNG CODE (bảng bên trái, ô nhập bên phải)
        // =====================================================
        private void BuildUI()
        {
            txtSearchBarcode = new TextBox { PlaceholderText = "Tìm theo tên hoặc mã vạch..." };
            cboFilterCategory = new ComboBox { Width = 220, DropDownStyle = ComboBoxStyle.DropDownList };
            btnSearch = new RoundedButton { Text = "Tìm", Width = 90 };
            btnSearch.Click += btnSearch_Click;
            btnLoad = new RoundedButton { Text = "Tải lại", Width = 90, Kind = ButtonKind.Soft };
            btnLoad.Click += btnLoad_Click;

            dgvProducts = new DataGridView
            {
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AutoGenerateColumns = false
            };
            AddColumn("ProductId", "Mã SP", 45);
            AddColumn("Barcode", "Mã vạch", 100);
            AddColumn("ProductName", "Tên sản phẩm", 220);
            AddColumn("Price", "Đơn giá", 70, DataGridViewContentAlignment.MiddleRight);
            AddColumn("StockQuantity", "Tồn kho", 55, DataGridViewContentAlignment.MiddleRight);
            AddColumn("CategoryId", "Nhóm hàng", 110);
            dgvProducts.CellFormatting += dgvProducts_CellFormatting;
            dgvProducts.CellClick += dgvProducts_CellClick;

            txtId = new TextBox { ReadOnly = true };
            txtBarcode = new TextBox();
            txtProductName = new TextBox();
            nudPrice = new NumericUpDown { Maximum = 1_000_000_000, DecimalPlaces = 0, ThousandsSeparator = true };
            nudStock = new NumericUpDown { Maximum = 1_000_000 };
            cboCategory = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };

            btnAdd = new RoundedButton { Text = "Thêm" };
            btnUpdate = new RoundedButton { Text = "Cập nhật", Kind = ButtonKind.Soft };
            btnDelete = new RoundedButton { Text = "Xóa", Kind = ButtonKind.Danger };
            btnAdd.Click += btnAdd_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;

            UiTheme.BuildCrud(this, new Control[] { txtSearchBarcode, cboFilterCategory, btnSearch, btnLoad }, dgvProducts,
                new (string, Control)[]
                {
                    ("ID", txtId), ("Mã vạch", txtBarcode), ("Tên sản phẩm", txtProductName),
                    ("Đơn giá", nudPrice), ("Tồn kho", nudStock), ("Nhóm hàng", cboCategory)
                },
                new[] { btnAdd, btnUpdate, btnDelete });
        }

        private void AddColumn(string name, string header, float weight,
            DataGridViewContentAlignment alignment = DataGridViewContentAlignment.MiddleLeft)
        {
            var column = new DataGridViewTextBoxColumn
            {
                Name = name, DataPropertyName = name, HeaderText = header, FillWeight = weight
            };
            column.DefaultCellStyle.Alignment = alignment;
            dgvProducts.Columns.Add(column);
        }

        // Hiện giá có dấu phân cách và tên nhóm hàng thay cho mã số
        private void dgvProducts_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            string column = dgvProducts.Columns[e.ColumnIndex].Name;
            if (column == "Price" && e.Value is decimal price)
            {
                e.Value = UiTheme.Money(price);
                e.FormattingApplied = true;
            }
            else if (column == "CategoryId" && e.Value is int id && _categoryNames.TryGetValue(id, out var name))
            {
                e.Value = name;
                e.FormattingApplied = true;
            }
        }

        // =====================================================
        // 2. NẠP DỮ LIỆU
        // =====================================================
        private async void FormProductManagement_Load(object? sender, EventArgs e)
        {
            await LoadCategoriesToComboAsync();
            await LoadProductsAsync();
        }

        private async Task LoadCategoriesToComboAsync()
        {
            try
            {
                var categories = await ApiClientService.Client
                    .GetFromJsonAsync<List<CategoryDto>>("categories") ?? new List<CategoryDto>();

                _categoryNames = categories.ToDictionary(c => c.CategoryId, c => c.CategoryName);

                // Combo lọc: thêm mục "Tất cả" ở đầu (dùng danh sách riêng)
                var filterList = new List<CategoryDto>
                {
                    new CategoryDto { CategoryId = 0, CategoryName = "-- Tất cả nhóm hàng --" }
                };
                filterList.AddRange(categories);
                cboFilterCategory.DataSource = filterList;
                cboFilterCategory.DisplayMember = "CategoryName";
                cboFilterCategory.ValueMember = "CategoryId";

                // Combo chọn nhóm hàng cho form chi tiết (danh sách riêng để 2 combo không đồng bộ nhau)
                cboCategory.DataSource = new List<CategoryDto>(categories);
                cboCategory.DisplayMember = "CategoryName";
                cboCategory.ValueMember = "CategoryId";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi nạp danh mục: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task LoadProductsAsync()
        {
            try
            {
                _allProducts = await ApiClientService.Client
                    .GetFromJsonAsync<List<ProductDto>>("products") ?? new List<ProductDto>();
                ApplyFilter();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi nạp sản phẩm: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Lọc theo tên hoặc mã vạch và nhóm hàng (lọc ngay trên dữ liệu đã tải)
        private void ApplyFilter()
        {
            IEnumerable<ProductDto> query = _allProducts;

            string keyword = txtSearchBarcode.Text.Trim();
            if (keyword.Length > 0)
                query = query.Where(p => p.Barcode.Contains(keyword, StringComparison.OrdinalIgnoreCase)
                    || p.ProductName.Contains(keyword, StringComparison.CurrentCultureIgnoreCase));

            if (cboFilterCategory.SelectedValue is int categoryId && categoryId > 0)
                query = query.Where(p => p.CategoryId == categoryId);

            dgvProducts.DataSource = query.ToList();
        }

        // =====================================================
        // 3. SỰ KIỆN
        // =====================================================
        private void btnSearch_Click(object? sender, EventArgs e) => ApplyFilter();

        private async void btnLoad_Click(object? sender, EventArgs e)
        {
            txtSearchBarcode.Clear();
            if (cboFilterCategory.Items.Count > 0) cboFilterCategory.SelectedIndex = 0;
            await LoadProductsAsync();
        }

        private void dgvProducts_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvProducts.Rows[e.RowIndex];
            txtId.Text = row.Cells["ProductId"].Value?.ToString();
            txtBarcode.Text = row.Cells["Barcode"].Value?.ToString();
            txtProductName.Text = row.Cells["ProductName"].Value?.ToString();
            nudPrice.Value = Math.Clamp(Convert.ToDecimal(row.Cells["Price"].Value ?? 0), nudPrice.Minimum, nudPrice.Maximum);
            nudStock.Value = Math.Clamp(Convert.ToInt32(row.Cells["StockQuantity"].Value ?? 0), (int)nudStock.Minimum, (int)nudStock.Maximum);

            if (row.Cells["CategoryId"].Value is int cid && cid > 0)
                cboCategory.SelectedValue = cid;
        }

        private async void btnAdd_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtProductName.Text) || cboCategory.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng nhập tên sản phẩm và chọn nhóm hàng!", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var newProd = new
            {
                Barcode = txtBarcode.Text.Trim(),
                ProductName = txtProductName.Text.Trim(),
                Price = nudPrice.Value,
                StockQuantity = (int)nudStock.Value,
                CategoryId = (int)cboCategory.SelectedValue
            };

            try
            {
                var res = await ApiClientService.Client.PostAsJsonAsync("products", newProd);
                if (res.IsSuccessStatusCode)
                {
                    MessageBox.Show("Thêm mới sản phẩm thành công!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadProductsAsync();
                    ClearInputs();
                }
                else
                {
                    MessageBox.Show("Thêm mới thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối Server: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnUpdate_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtId.Text) || cboCategory.SelectedValue == null) return;
            int id = int.Parse(txtId.Text);

            var updateProd = new
            {
                ProductId = id,
                Barcode = txtBarcode.Text.Trim(),
                ProductName = txtProductName.Text.Trim(),
                Price = nudPrice.Value,
                StockQuantity = (int)nudStock.Value,
                CategoryId = (int)cboCategory.SelectedValue
            };

            try
            {
                var res = await ApiClientService.Client.PutAsJsonAsync($"products/{id}", updateProd);
                if (res.IsSuccessStatusCode)
                {
                    MessageBox.Show("Cập nhật thành công!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadProductsAsync();
                }
                else
                {
                    MessageBox.Show("Cập nhật thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối Server: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnDelete_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtId.Text)) return;
            int id = int.Parse(txtId.Text);

            if (MessageBox.Show($"Xác nhận xóa sản phẩm ID = {id}?", "Xác nhận",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
            {
                try
                {
                    var res = await ApiClientService.Client.DeleteAsync($"products/{id}");
                    if (res.IsSuccessStatusCode)
                    {
                        MessageBox.Show("Đã xóa sản phẩm!", "Thông báo",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        await LoadProductsAsync();
                        ClearInputs();
                    }
                    else
                    {
                        MessageBox.Show("Xóa thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi kết nối Server: " + ex.Message, "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void ClearInputs()
        {
            txtId.Clear();
            txtBarcode.Clear();
            txtProductName.Clear();
            nudPrice.Value = 0;
            nudStock.Value = 0;
        }
    }
}